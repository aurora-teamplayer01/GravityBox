using System;
using System.Diagnostics;
using System.IO;

namespace AlienPet.Abyss
{
    // A read-only view of one need's rolling XP window. ToNext rounds the
    // missing fraction up. EarnNow only counts free care, without a nap.
    internal readonly struct CareProgressInfo
    {
        public readonly int ToNext, AwardsLeft, WaitSeconds;
        public readonly bool EarnNow;
        public CareProgressInfo(int toNext,int awardsLeft,int waitSeconds,bool earnNow){
            ToNext=toNext;AwardsLeft=awardsLeft;WaitSeconds=waitSeconds;EarnNow=earnNow;
        }
    }

    // All mutations happen on the game thread. Time, progression and appearance
    // are independent of animation duration, screen changes and physics ticks.
    internal sealed partial class PetLifeModel
    {
        public static readonly int[] FoodLevel={1,3,6,9,12,17};
        public static readonly int[] FoodCost={0,2,3,3,4,5};
        public static readonly int[] FoodGain={35,50,55,60,65,75};
        public static readonly int[] ToyLevel={1,4,7,10,14,18,24,34,44};
        public static readonly int[] ToyCost={0,0,8,0,10,0,14,0,20};
        static readonly int[] OrdinaryLevels={2,6,11,17,25,34,44};
        static readonly int[] LegacyAgilityLevels={2,6,9,11,14,17,25,25,34,44};
        public const int MaxStage=Lineage.LastPetStage, FirstCampaignLength=10, CampaignLength=50, AgilityGames=5;
        // Layout selection only. All live force, seal and recovery checks
        // dispatch through the components installed on the chamber.
        public static bool FreeLayout(int lesson)=>lesson>=FirstCampaignLength && lesson<CampaignLength;
        // PetFoundry/BALANCE.md. Every official replay is worth exactly one third.
        static readonly int[] RoomAwards=new int[CampaignLength]{
            3,6,15,21,27,33,39,45,54,66,
            78,90,105,123,144,168,195,225,261,303,
            351,405,468,540,624,720,831,957,1101,1269,
            1461,1683,1938,2229,2565,2952,3396,3906,4494,5169,
            5946,6840,7866,9048,10407,11970,13767,15834,18210,20943
        };
        public static int FirstCampaignXP(int lesson)=>(uint)lesson<CampaignLength?RoomAwards[lesson]:0;
        static readonly int[] Partners={2,3,1,0};
        static readonly double[] Rates={3,1.5,1,2};
        static readonly PetGate[] Gates={
            new PetGate(3,1,0),new PetGate(3,5,1,50),new PetGate(6,12,5),
            new PetGate(11,24,12),new PetGate(17,46,24),new PetGate(25,78,46),
            new PetGate(34,122,78),new PetGate(49,181,122),new PetGate(70,260,181),
            new PetGate(86,358,260)
        };
        // Lifetime XP is visible and is never spent. E2 is exactly reachable
        // with the starter 30, C04–06 (81) and seven training wins (14).
        // Before each campaign lock the accessible first clears suffice.
        // E9/E10 extend the path with replays, still at one third XP.
        internal const int FirstDrills=7;
        static PetGate GrowthGate(int xp,int units,int previous)=>
            new PetGate(LevelForXP(xp),units,previous,xp);
        static readonly PetGate[] GrowthGates={
            GrowthGate(30,1,0),GrowthGate(125,9,1),GrowthGate(700,20,9),
            GrowthGate(1900,38,20),GrowthGate(4100,66,38),GrowthGate(16000,108,66),
            GrowthGate(65000,168,108),GrowthGate(140000,248,168),GrowthGate(285000,350,248),
            GrowthGate(365000,480,350)
        };
        static readonly PetGate[] LegacyGates={
            new PetGate(3,2,0),new PetGate(6,10,2),new PetGate(11,25,10),
            new PetGate(17,45,25),new PetGate(25,70,45),new PetGate(34,100,70),
            new PetGate(44,142,100),new PetGate(56,194,142),new PetGate(70,260,194),
            new PetGate(86,358,260)
        };
        const int Hour=3600, Day=24*Hour, CareStep=30, FoodFull=90;
        internal const int SunLimit=100, SunDose=30, SunBudget=SunDose, TrainingXP=2, TrainingCost=6, CareXP=2;
        // A pet day advances only with completed sleep. Reward XP slots and
        // neglect use elapsed time, never the player's in-game day counter.
        static readonly int[] GrowthDays={1,1,1,2,3,5,8,12,17,23,30};
        internal static int DayForStage(int stage)=>GrowthDays[stage];
        static readonly int[] BondDays={1,1,2,4,7,11,16,23,32,43,56};
        internal int NextMoltDay=>(Data.Paced?BondDays:GrowthDays)[Math.Min(MaxStage,Data.Stage+1)];
        internal int FirstDrillsLeft=>Data.Paced && Data.Stage==1 && !PracticeOnly?
            Math.Max(0,FirstDrills-Data.TrainingWins):0;
        const double CareEpsilon=1e-8;
        readonly Func<long> clock;
        readonly PetArchive store;
        long anchorSeconds, anchorTicks;
        bool protectedSave;
        public string Error {get;private set;}
        public PetState Data {get;private set;}
        public Lineage At(int stage)=>Data.Album[stage].Form;
        public Lineage Dna=>At(Data.Stage);
        public int Remaining=>(int)Math.Max(0,Data.SleepEnd-Data.Now);
        internal static int SleepTimeAt(int level)=>Math.Min(Hour,30+60*(Math.Min(61,Math.Max(1,level))-1));
        internal int SleepSeconds=>Data.Sleeping?(int)(Data.SleepEnd-Data.SleepStarted):
            Data.Recovery==1?Hour:SleepTimeAt(Data.Level);
        internal bool CanStartSleep {
            get {
                var p=Data;
                if(!Awake || p.Guided || PracticeOnly)return false;
                if(p.Recovery==1)return p.Soothed && p.Need[0]>=60;
                if(p.Recovery==3)return p.Need[2]<60;
                return p.Recovery==0 && (p.Need[2]<100 || p.SunStart!=0 || p.PetDay<NextMoltDay);
            }
        }
        internal bool CanSkipSleep=>Home && Data.Sleeping && Data.Recovery==0 && Remaining>0;
        public long Total=>Data.Stats[0]+Data.Stats[1]+Data.Stats[2]+Data.Stats[3];
        public PetGate Goal{
            get{
                if(Data.Stage>=MaxStage)return default(PetGate);
                if(Data.Paced)return GrowthGates[Data.Stage];
                // Old C4 was a drill. A migrated player who already cleared
                // or paid for it keeps E2's old 30 XP threshold.
                if(Data.Stage==1 && (Data.CampaignAccess&(1L<<3))!=0 && !Data.CampaignThisStage && Cleared(1,3))
                    return new PetGate(3,3,1);
                // Free-care saves that predate the guided opening keep their original ladder.
                if(Data.Opening==0 && !Data.LegacyLadder){
                    if(Data.Stage==1)return new PetGate(3,3,1,50);
                    if(Data.Stage==2)return new PetGate(6,10,3);
                    if(Data.Stage==3)return new PetGate(11,24,10);
                }
                return (Data.LegacyLadder?LegacyGates:Gates)[Data.Stage];
            }
        }
        internal int OpeningTarget=>Data.Paced?5:3;
        public bool NeedsCampaign=>Data.Stage==1 ? !Cleared(1,OpeningTarget) :
            Data.Stage>=2 && Data.Stage<MaxStage && !Data.CampaignThisStage;
        bool Home=>Data.Intro && Data.Age>=1 && Data.Age<=4 && !protectedSave;
        bool Awake=>Home && !Data.Sleeping && Data.Run==null && !Data.Incubating && !Data.HatchReveal;
        bool Healthy=>Data.Need[0]>=60 && Data.Need[1]>=60 && Data.Need[2]>=60 && Data.Need[3]>=60;
        public bool Ready {
            get {
                if(Data.Guided || !Awake || Data.Stage>=MaxStage || NeedsCampaign || Data.Recovery!=0 ||
                   !Healthy || Data.PetDay<NextMoltDay)return false;
                var g=Goal;
                if(Data.XP<g.XP || Total<g.Total || Data.Wins<g.Fresh ||
                   Data.Drops<g.Drops || Data.Crystals<g.Crystals)return false;
                for(int i=0;i<4;i++)if(Data.Stats[i]<g.Min)return false;
                return true;
            }
        }
        public bool CanCampaign=>!Data.Guided && Awake && Data.Recovery==0 &&
            Data.Need[0]>=25 && Data.Need[2]>=TrainingCost;
        public bool CanTrain=>CanCampaign && Data.Level>=2;

        // Never attach a training session to an archive. Access is separate
        // from clears so the first attempt still has hints and the base rank.
        public bool PracticeOnly {get;private set;}
        public bool MiniLab {get;private set;}
#if UNITY_STANDALONE_OSX || (UNITY_IOS && PET_MINI_LAB)
        public static PetLifeModel MiniGameLab(){
            var lab=TrainingLab();
            lab.MiniLab=true;
            return lab;
        }
#endif
        public static PetLifeModel TrainingLab(){
            var lab=new PetLifeModel{PracticeOnly=true};
            var p=lab.Data;
            p.Age=4;p.Intro=true;p.XP=FloorXP(64);p.Drops=500;
            for(int i=0;i<p.Need.Length;i++)p.Need[i]=100;
            lab.Save();
            return lab;
        }

        // Three chambers, one training set. Charge at a successful exit,
        // not at launch. Leaving the app or retrying cannot charge twice.
        public bool StartGlassStory(){
            var p=Data;
            if(p.Intro || p.Age<1 || p.Age>4 || p.Opening!=0 || p.Run!=null || protectedSave)return false;
            p.Intro=true;
            p.Opening=1;
            p.Paced=true;
            return Save();
        }
        public bool CompleteGlassRoom(int lesson,int stars=0){
            var p=Data;
            if(!Awake || (uint)stars>3 || (uint)lesson>=3 || p.Opening!=lesson+1 || Cleared(1,lesson))return false;
            p.SetCampaignClears(lesson,1);
            p.Need[0]-=7;p.Need[1]-=1;p.Need[2]-=TrainingCost/3;
            int xp=FirstCampaignXP(lesson);
            p.XP+=xp;
            int bonus=FinishStars(p,lesson,stars);
            p.CampaignWins++;
            UnlockFreeToys();
            p.Opening++;
            if(!Save())return false;
            LastCampaignXP=xp;LastStars=stars;LastStarDrops=bonus;
            LastTrainingUnits=LastTrainingXP=0;
            return true;
        }
        public bool NoticeHunger(){
            if(Data.Opening!=4 || !Awake)return false;
            Data.Opening=5;
            return Save();
        }

        public PetLifeModel(string directory=null,Func<long> now=null,string seed=null){
            clock=now;
            if(directory!=null){
                store=new PetArchive(directory);
                try { Data=store.Read(); }
                catch(Exception e){
                    // Never overwrite an unreadable or unsupported profile with an empty hatch.
                    protectedSave=true; Error=e.Message;
                }
            }
            anchorTicks=Stopwatch.GetTimestamp();
            long start=Math.Max(0,now==null?Utc():now());
            anchorSeconds=Math.Max(start,Data?.Now??0);
            if(Data==null){
                Data=new PetState{Seed=seed??Guid.NewGuid().ToString("N"),Now=start,Born=-1,LastCare=start};
                Data.Album.Add(new PetMemory(Data,Lineage.HatchPet(Data.Seed)));
                Save();
            }
            else {
                UnlockMilestones();
                Tick();
            }
        }

        static long Utc()=>DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        long Time(){
            if(clock!=null)return Math.Max(Data.Now,clock());
            // Foreground monotonic time still advances if wall time is set
            // back. An offline interval is consumed once by advancing Now.
            var stamp=Stopwatch.GetTimestamp();
            long elapsed=(stamp-anchorTicks)/Stopwatch.Frequency;
            long wall=Utc();
            if(wall>anchorSeconds+elapsed){
                anchorSeconds=wall;anchorTicks=stamp;
                return wall;
            }
            return Math.Max(Data.Now,anchorSeconds+elapsed);
        }

        public bool Save(){
            if(protectedSave)return false;
            var p=Data;
            if(Home && p.Born<0){
                p.Born=p.Now=p.LastCare=Time();
                p.Album[0].When=p.Now;
            }
            p.Revision++;
            if(store==null)return true;
            try { store.Write(p); Error=null; return true; }
            catch(Exception e){
                Array.Clear(PendingGain,0,PendingGain.Length);
                // Do not animate a purchase, reward or molt that did not commit.
                Error=e.Message;
                if(store.Previous!=null){
                    Data=PetArchive.Decode(store.Previous);
                    UnlockMilestones();
                }
                else p.Revision--;
                return false;
            }
        }

        public void Tick(){
            var p=Data;
            if(!Home)return;
            if(p.Born<0){Save();return;}
            long t=Time();
            // A returning novice must be able to finish the current action
            // with the original grants. Scripted needs don't count as history.
            if(p.Guided){p.Now=t;return;}
            if(p.Incubating && p.Now<p.MoltEnd){
                // Skip exactly the protected interval, even after a cold launch.
                // Any absence AFTER the timer ends still counts as normal.
                long protectedUntil=Math.Min(t,p.MoltEnd);
                p.LastCare+=protectedUntil-p.Now;
                p.Now=protectedUntil;
                if(t<=p.MoltEnd)return;
            }
            bool changed=false;
            if(p.Sleeping && t>=p.SleepEnd){
                Decay(p.SleepEnd);
                FinishSleep();
                changed=true;
            }
            Decay(t);
            if(p.Run==null && !p.Sleeping && p.Recovery==0 && t-p.LastCare>=72*Hour){
                int empty=0;
                for(int i=0;i<4;i++)if(p.Need[i]<=0)empty++;
                if(empty>=2){
                    p.Recovery=1;
                    p.Soothed=p.Washed=p.Played=false;
                    changed=true;
                }
            }
            if(changed)Save();
        }

        void Decay(long t){
            var p=Data;
            if(t<=p.Now)return;
            // Keep the introductory care buffer while learning the controls.
            int grace=p.Opening==8?900:600;
            long duration=t-p.Now, elapsed=Math.Max(0,t-Math.Max(p.Now,p.Born+grace));
            p.CareSeconds+=duration;
            for(int i=0;i<4;i++){
                // Flat for the initial grace period, linear until empty, zero
                // thereafter. One offline tick covers the same area as many.
                double before=p.Need[i], after=before-Rates[i]*elapsed/Hour;
                double active=Math.Min(elapsed,before*Hour/Rates[i]);
                p.CareIntegral[i]+=before*(duration-elapsed)+(before+Math.Max(0,after))*0.5*active;
                if(elapsed==0)continue;
                // Snap only floating point noise at exact integer thresholds.
                p.Need[i]=Math.Max(0,Math.Abs(after-Math.Round(after))<1e-8?Math.Round(after):after);
            }
            p.Now=t;
        }

        // Closed form of the two rising price bands. The long tail is linear.
        public static long FloorXP(int level){
            if(level<=3)return level<=1?0:level==2?10:30;
            if(level<=13){
                int n=level-3;
                return 30+n*(40+10*(n-1));
            }
            if(level<=86)return 1330+240*(level-13);
            if(level<=96){
                int n=level-86;
                return 18850+120*n*(n+1);
            }
            return 32050+2400L*(level-96);
        }
        public static int LevelForXP(long xp){
            if(xp<30)return xp<10?1:2;
            if(xp>=32050)return (int)Math.Min(int.MaxValue-1,96+(xp-32050)/2400);
            if(xp>=1330 && xp<18850)return 13+(int)(xp-1330)/240;
            int low=xp<1330?3:86,high=low+10;
            while(low+1<high){
                int mid=(low+high)/2;
                if(xp<FloorXP(mid))high=mid;
                else low=mid;
            }
            return low;
        }
        internal long NextLevelXP=>FloorXP(Data.Level+1);

        int SecondsLeft(long earned){
            return earned==0?0:(int)Math.Max(0,Day-(Data.Now+1-earned));
        }
        int WaitForAward(int slot)=>SecondsLeft(Data.XPTime[slot]);

        internal int LastTrainingXP { get; private set; }
        internal int TrainingXPLeft {
            get {
                if(Data.Stage<2 || PracticeOnly)return 0;
                int left=0;
                foreach(long earned in Data.TrainingXPTime)if(SecondsLeft(earned)==0)left++;
                return left;
            }
        }
        internal int TrainingXPWait {
            get {
                if(Data.Stage<2 || PracticeOnly)return 0;
                int wait=Day;
                foreach(long earned in Data.TrainingXPTime)wait=Math.Min(wait,SecondsLeft(earned));
                return wait;
            }
        }
        // One completed lamp session, even if the energy bar had little room.
        // Neither a molt, an interrupted gesture nor wall-clock midnight resets it.
        internal double SunLeft=>Data.SunStart==0?SunDose:0;
        internal bool CanSun=>Awake && !Data.Guided && Data.Recovery!=1 &&
            Data.Need[2]<SunLimit && SunLeft>0;

        internal CareProgressInfo CareProgress(int need){
            var p=Data;
            int first=WaitForAward(2*need),second=WaitForAward(2*need+1);
            int left=(first==0?1:0)+(second==0?1:0);
            double missing=CareStep-p.Credit[need]-CareEpsilon;
            int cap=need==2?SunLimit:100;
            bool guidedCare=p.Opening==5 && need==0 || p.Opening==6 && need==1 || p.Opening==7 && need==3;
            bool allowed=Awake && (!p.Guided || guidedCare) &&
                (need!=0 || p.Need[0]<FoodFull) && (p.Recovery!=1 || need==0 || need==3);
            bool canEarn=allowed && left>0 && cap-p.Need[need]>=missing && (need!=2 || SunLeft>=missing);
            return new CareProgressInfo(Math.Max(1,(int)Math.Ceiling(missing)),left,
                Math.Min(first,second),canEarn);
        }

        // Frame-local receipt for the portrait. No XP, counters or gestures
        // are inferred from a changing bar (decay and refunds also affect it).
        internal readonly double[] PendingGain=new double[4];
        double Restore(int i,double amount,int limit=100,bool manual=true){
            var p=Data;
            double actual=Math.Min(amount,limit-p.Need[i]);
            if(actual<=0)return 0;
            p.Need[i]+=actual;
            PendingGain[i]+=actual;
            if(manual)p.LastCare=p.Now;
            double bank=p.Credit[i]+actual;
            int whole=(int)Math.Floor((bank+CareEpsilon)/CareStep);
            p.Credit[i]=Math.Max(0,bank-CareStep*whole);
            for(int slot=2*i;slot<2*i+2 && whole>0;slot++){
                if(WaitForAward(slot)==0){
                    p.XPTime[slot]=p.Now+1;
                    p.XP+=CareXP; whole--;
                }
            }
            UnlockFreeToys();
            return actual;
        }

        void UnlockFreeToys()=>UnlockFreeToys(Data);
        internal static void UnlockFreeToys(PetState pet){
            for(int toy=0;toy<ToyLevel.Length;toy++)
                if(ToyCost[toy]==0 && pet.Level>=ToyLevel[toy])pet.Toys[toy]=1;
        }
        void CheckRecovery(){
            var p=Data;
            if(p.Recovery==3 && p.Washed && p.Played && Healthy){
                p.LastCare=p.Now;
                p.Recovery=0;
                p.Soothed=p.Washed=p.Played=false;
            }
        }
        bool CareDone(){
            CheckRecovery();
            return Save();
        }

        bool Spend(int cost,bool spendReserve){
            if(cost>Data.Drops-(spendReserve?0:Data.Reserved))return false;
            Data.Drops-=cost;
            Data.Reserved=Math.Min(Data.Drops,Data.Reserved);
            return true;
        }

        internal const int MaxExtraMeals=3;
        internal bool BellyFull=>Data.Need[0]>=FoodFull;
        internal bool FullRefusal=>BellyFull && Data.ExtraMeals>=MaxExtraMeals;
        public bool Feed(int i,bool far=false,bool spendReserve=false){
            Tick();
            var p=Data;
            if(!Awake || (p.Guided && (p.Opening!=5 || i!=0)) || (uint)i>=FoodCost.Length || p.Level<FoodLevel[i] || FullRefusal ||
                (p.Recovery!=0 && i!=0) || !Spend(FoodCost[i],spendReserve))return false;
            // The next three treats get a real bite and belly reaction. They
            // cannot farm XP, reset neglect, or bias this period's care traits.
            if(BellyFull){
                p.ExtraMeals++;
                return Save();
            }
            p.ExtraMeals=0;
            Restore(0,p.Opening==5?55:FoodGain[i]);
            if(p.Opening==5)p.Opening=6;
            if(p.Recovery==0)p.Care[far?4:5]++;
            return CareDone();
        }

        public bool Wash(int step,int region,bool swirl=false){
            Tick();
            var p=Data;
            if(!Awake || (p.Guided && p.Opening!=6) || p.Recovery==1 || step!=p.Bath || region<0 || region>=(step<2?3:2))return false;
            int mask=1<<region;
            if((p.BathMask&mask)!=0)return false;
            p.BathMask|=mask;
            if(step==0 && swirl)p.BathSwirls++;
            if(p.BathMask==(step==2?3:7)){
                p.BathMask=0;
                if(++p.Bath==3){
                    p.Bath=0;
                    p.Parasites=0;
                    double gain=Restore(1,100);
                    if(p.Opening==6)p.Opening=7;
                    if(p.Recovery==3)p.Washed=true;
                    else if(gain>0)p.Care[p.BathSwirls>=2?6:7]++;
                    p.BathSwirls=0;
                }
            }
            return CareDone();
        }

        public bool Sunbathe(float seconds){
            if(!(seconds>0) || float.IsInfinity(seconds))return false;
            Tick();
            var p=Data;
            if(!CanSun)return false;
            int before=(int)p.Sun;
            // At most one completed round per gesture. Progress is also
            // flushed on backgrounding, not synchronously on every frame.
            p.Sun=Math.Min(12,p.Sun+seconds);
            if(p.Sun<11.9999f){
                if((int)p.Sun!=before)Save();
                return false;
            }
            p.Sun=0;
            var gain=Restore(2,SunDose,SunLimit);
            p.SunStart=p.Now+1;
            p.SunUsed=gain;
            if(p.Recovery==0){
                p.SunCredit+=gain;
                p.Care[0]=(long)Math.Round(p.SunCredit,MidpointRounding.AwayFromZero);
            }
            return CareDone();
        }

        public bool Sleep(){
            Tick();
            var p=Data;
            if(!CanStartSleep)return false;
            int duration=SleepSeconds;
            if(p.Recovery==1)p.Recovery=2;
            p.SleepId=p.Revision+1;
            p.SleepStarted=p.Now;
            p.SleepEnd=p.Now+duration;
            return Save();
        }

        void FinishSleep(){
            var p=Data;
            if(!p.Sleeping)return;
            if(p.PetDay<int.MaxValue)p.PetDay++;
            p.SunStart=0;p.SunUsed=0;p.Sun=0;
            double gain=Restore(2,100,100,false);
            if(p.Recovery==2)p.Recovery=3;
            else if(p.Recovery==3)CheckRecovery();
            else{
                p.LastCare=Math.Max(p.LastCare,p.SleepStarted);
                p.SleepCredit+=gain;
                p.Care[1]=(long)Math.Round(p.SleepCredit,MidpointRounding.AwayFromZero);
            }
            p.SleepEnd=p.SleepStarted=0;
        }

        // Test reward only. A future ad completion must carry the id captured
        // when the user opted in. Never advance real time or grant it twice.
        public bool SkipSleepForTest(long sleepId){
            Tick();
            if(!CanSkipSleep || sleepId!=Data.SleepId)return false;
            FinishSleep();
            return Save();
        }

        public bool Wake(){
            Tick();
            if(!Home || !Data.Sleeping || Data.Recovery!=0)return false;
            Data.SleepEnd=Data.SleepStarted=0;
            return Save();
        }

        public bool Soothe(){
            Tick();
            if(!Awake || Data.Guided)return false;
            if(Restore(3,20)<=0 && Data.Recovery!=1)return false;
            if(Data.Recovery==1)Data.Soothed=true;
            return CareDone();
        }

        public bool BuyToy(int i,bool spendReserve=false){
            Tick();
            if(!Awake || Data.Guided || Data.Recovery!=0 || (uint)i>=ToyLevel.Length || Data.Toys[i]!=0 ||
               Data.Level<ToyLevel[i] || !Spend(ToyCost[i],spendReserve))return false;
            Data.Toys[i]=1;
            return Save();
        }

        // Evolution grants early access to existing toys. Never charge again
        // on a replay, or relock a toy earned through ordinary care.
        internal static int Gift(int stage)=>stage==1?1:stage==2?3:-1;
        void UnlockMilestones(){
            for(int stage=1;stage<=Math.Min(2,Data.Stage);stage++)
                Data.Toys[Gift(stage)]=1;
            Data.Reserved=Math.Min(Data.Reserved,Goal.Drops);
        }
        internal bool ToyAvailable(int i)=>Data.Level>=ToyLevel[i] ||
            Data.Stage>=1 && i==Gift(1) || Data.Stage>=2 && i==Gift(2);

        public bool Play(int toy,bool high=false,bool swirl=false){
            Tick();
            var p=Data;
            if(!Awake || (p.Guided && (p.Opening!=7 || toy!=0)) || p.Recovery==1 || (uint)toy>=ToyLevel.Length || !ToyAvailable(toy) ||
               p.Toys[toy]==0)return false;
            Restore(3,40);
            if(p.Opening==7){
                // Completing care grants the starting kit exactly once. A
                // v9 hatch may already have earned all or part in the rooms.
                if(p.Wins==0){
                    for(int i=0;i<4;i++)p.Stats[i]+=i==1?2:1;
                    p.Wins=1;
                    int earned=0;
                    for(int i=0;i<3;i++)if(p.BestStars[i]==3)earned+=StarBonus;
                    p.Drops=Math.Max(5+earned,p.Drops);
                    p.Reserved=Math.Max(3,p.Reserved);
                    p.Crystals=Math.Max(1,p.Crystals);
                }
                p.Opening=8;
            }
            p.LastCare=p.Now;
            p.LastToy=toy;
            if(p.Recovery==3)p.Played=true;
            else{
                if(p.Now-p.LastPlay>=1800)Array.Clear(p.VisitPlays,0,p.VisitPlays.Length);
                p.LastPlay=p.Now;
                if(p.VisitPlays[toy]<3){
                    p.VisitPlays[toy]++;
                    p.PeriodPlays[toy]++;
                    p.ToyPlays[toy]++;
                    if(toy==0)p.Care[high?2:3]++;
                }
            }
            return CareDone();
        }

        public static int LessonLevel(int skill,int lesson){
            if(skill==1)return (uint)lesson>=CampaignLength?int.MaxValue:lesson<3?1:3;
            return (uint)skill>=4 || (uint)lesson>=OrdinaryLevels.Length?int.MaxValue:OrdinaryLevels[lesson];
        }
        // Legacy lesson bits stop at 30. Additional rooms have distinct UI
        // indices, but always access their progress through CampaignClears.
        internal static int LessonIndex(int skill,int lesson)=>skill==0?lesson:
            skill==1?(lesson<FirstCampaignLength?7+lesson:31+lesson-FirstCampaignLength):skill==2?17+lesson:24+lesson;
        static int LessonBit(int skill,int lesson)=>1<<LessonIndex(skill,lesson);
        public int Clears(int skill,int lesson)=>LessonLevel(skill,lesson)==int.MaxValue?0:
            skill==1?Data.CampaignClears(lesson):Data.Clears[LessonIndex(skill,lesson)];
        public int Rank(int skill,int lesson)=>Math.Min(4,Clears(skill,lesson));
        public bool Cleared(int skill,int lesson)=>LessonLevel(skill,lesson)!=int.MaxValue &&
            (skill==1?Data.CampaignClears(lesson)>0:(Data.Lessons&LessonBit(skill,lesson))!=0);
        public int MissingLesson(int skill,int lesson){
            if(LessonLevel(skill,lesson)==int.MaxValue)return -1;
            // Teach every component before its combination. Respect a legacy
            // clear or paid attempt even if the old branching path skipped one.
            if(PracticeOnly || Cleared(skill,lesson) || (skill==1 && (Data.CampaignAccess&(1L<<lesson))!=0) ||
                (Data.Run?.Skill==skill && !Data.Run.Arcade && Data.Run.Lesson==lesson))return -1;
            for(int i=0;i<lesson;i++)if(!Cleared(skill,i))return i;
            return -1;
        }
        // The campaign is sequential. Its fourth room follows E1 instead of
        // requiring the former training ladder's level 11.
        internal static int RequiredLevel(int skill,int lesson,int stage,int opening=0)=>
            skill!=1 && stage>=2 && lesson==1 && (uint)skill<4 ? 3 : LessonLevel(skill,lesson);
        // C31 and C41 continue immediately after a chapter. From C21 onward use the
        // standard molt totals so the campaign never adds another stat grind.
        public static int CampaignStage(int lesson)=>lesson<3?0:lesson==3?1:lesson<15?2:
            lesson<20?3:lesson<25?4:lesson<35?5:lesson<45?6:7;
        // E1 alternates C04, training, C05, training and C06. The training
        // floors still apply. Old households retain their existing unlocks.
        internal int RoomStage(int lesson)=>Data.Paced && lesson>=4 && lesson<=OpeningTarget?1:CampaignStage(lesson);
        public int CampaignMin(int lesson)=>lesson<4?0:lesson==4?15:lesson<7?25:
            lesson<15?30:lesson<20?50:Gates[CampaignStage(lesson)-1].Total;
        public bool Unlocked(int skill,int lesson){
            var p=Data;
            if(p.Guided || LessonLevel(skill,lesson)==int.MaxValue || MissingLesson(skill,lesson)>=0)return false;
            if(skill==1){
                if(PracticeOnly || Cleared(1,lesson) || (p.CampaignAccess&(1L<<lesson))!=0)return true;
                if(p.Stage<RoomStage(lesson) || Total<CampaignMin(lesson))return false;
            }
            return p.Level>=RequiredLevel(skill,lesson,p.Stage,p.Opening);
        }

        // Legacy campaign indices are never recycled. Existing clears already
        // represent paid rewards. A saved v9 run can finish on its old terms.
        internal static void MigrateCampaign(PetState p){
            if(p.Run!=null)p.Run.Legacy=true;
            bool prior=true;
            for(int i=0;i<FirstCampaignLength;i++){
                int count=p.CampaignClears(i);
                int level=(p.Opening==8 && i<4) || (p.Stage>=2 && i==1) ? 3 : LegacyAgilityLevels[i];
                bool paid=p.Run!=null && !p.Run.Arcade && p.Run.Skill==1 && p.Run.Lesson==i;
                if(count>0 || paid || (!p.Guided && p.Intro && prior && p.Level>=level))
                    p.CampaignAccess|=1L<<i;
                prior&=count>0;
                if(count>0)p.CampaignWins++;
            }
            if(p.Guided){
                // No additional wallet payment. Finish the same opening at
                // level 3 even if this save straddled the XP rate change.
                int done=Math.Min(3,p.Opening-1);
                p.XP=Math.Max(p.XP,8*done+CareXP*Math.Max(0,p.Opening-5));
            }
            // Do not add a new gate to a molt already in progress.
            p.CampaignThisStage=p.Stage>=2;
        }

        int FirstUncleared{
            get{
                for(int i=0;i<CampaignLength;i++)if(!Cleared(1,i))return i;
                return -1;
            }
        }
        public int NextCampaign{
            get{
                int next=FirstUncleared;
                return next>=0?next:Data.Rotation;
            }
        }
        // A suggestion only. Seven visits every room in a 10, 20, 30, 40 or 50 room loop.
        int CompletedRoomsInChapters{
            get{
                int next=FirstUncleared;
                return next<0?CampaignLength:next/FirstCampaignLength*FirstCampaignLength;
            }
        }
        // Always suggest a payable room when the next chapter is locked
        // for growth, even before the first 10-room rotation is available.
        internal int GrowthRoom {
            get {
                int next=FirstUncleared;
                if(next>=0 && Unlocked(1,next))return next;
                for(int i=(next<0?CampaignLength:next)-1;i>=0;i--)
                    if(Cleared(1,i) && Unlocked(1,i) && CampaignXP(i)>0)return i;
                return -1;
            }
        }
        public int CampaignReplay{
            get{
                int count=CompletedRoomsInChapters;
                return count==0?-1:Data.Rotation%count;
            }
        }
        int FollowingRoom=>(Data.Rotation+7)%Math.Max(FirstCampaignLength,CompletedRoomsInChapters);
        public int CampaignFallback{
            get{
                int next=CampaignReplay;
                if(next<0)return -1;
                for(int i=0;i<3;i++){
                    int room=(next+i)%3;
                    if(room!=next && room!=Data.LastRevisit && room!=FollowingRoom)return room;
                }
                return -1;
            }
        }
        public int CampaignXP(int lesson,bool original=false){
            if((uint)lesson>=CampaignLength || PracticeOnly || Data.Run?.Legacy==true)return 0;
            int xp=FirstCampaignXP(lesson);
            if(Data.Guided)return Data.Opening==lesson+1 && lesson<3?xp:0;
            if(!Unlocked(1,lesson))return 0;
            // Original mode preserves rank, not the first-clear award.
            return Cleared(1,lesson)?xp/3:xp;
        }
        public int LastCampaignXP {get;private set;}
        public const int StarBonus=3;
        public int LastStars {get;private set;}
        public int LastStarDrops {get;private set;}
        int FinishStars(PetState p,int room,int count){
            if(PracticeOnly)return 0;
            if(count>p.BestStars[room])p.BestStars[room]=(byte)count;
            int drops=count==3?Math.Min(StarBonus,int.MaxValue-p.Drops):0;
            p.Drops+=drops;
            return drops;
        }
        public bool BlockParasite(int bug)=>ApplyParasite(bug,true);
        public bool SetParasites(int bug)=>ApplyParasite(bug,false);
        bool ApplyParasite(int bug,bool blocked){
            var run=Data.Run;
            if(run==null || !run.Campaign || run.Won || run.Defeat!=0)return false;
            if(bug==-1 && !blocked){
                if(Data.Parasites==0)return false;
                Data.Parasites=0;
            }else{
                if((uint)bug>2 || (run.SpentBugs&(1<<bug))!=0 || (!blocked && Data.Parasites>=3))return false;
                run.SpentBugs|=(byte)(1<<bug);
                if(!blocked)Data.Parasites++;
            }
            return Save();
        }
        public bool FailDive(byte reason){
            var run=Data.Run;
            if(run==null || !run.Campaign || run.Lesson<(reason==3?11:15) || run.Won || run.Defeat!=0 || reason<1 || reason>3)return false;
            run.Defeat=reason;
            return Save();
        }
        // Earlier free-layout chapters and Magnet Lab used a 1-based
        // station cursor. A legacy landing must not become a seal bit.
        // Keep the paid attempt and earned records, not the old layout's
        // positions. Tagged tickets can be restored repeatedly as-is.
        public void PrepareFreeChamber(){
            var run=Data.Run;
            if(run==null || !run.Campaign || run.Won || !FreeLayout(run.Lesson) || run.AirStop>=128)return;
            run.AirStop=128;
            run.Lights=run.Booster=run.SpentBugs=0;
            Save();
        }
        public bool ResetChamber(){
            var run=Data.Run;
            if(run==null)return true;
            if(!run.Campaign || run.Won)return false;
            run.Lights=run.AirStop=run.Defeat=0;
            run.Booster=0;
            return Save();
        }
        public int LastTrainingUnits {get;private set;}
        public int TrainingUnits=>PracticeOnly || Data.Run?.Campaign==true ? 0 : Data.Run?.Legacy==true ? 1 :
            Data.Stage==1 && Data.Wins==0?2:Data.Stage>=2 && SecondsLeft(Data.LastTriple)==0?3:1;

        // Each sport teaches its own first move at E1. Going up one tier
        // requires both the next evolution and a claimed win in that sport.
        public const int ArcadeTiers=4;
        static int ArcadeIndex(int skill,int tier)=>4*tier+skill;
        static bool ArcadeSlot(int skill,int tier)=>(uint)skill<4 && (uint)tier<ArcadeTiers;
        internal static bool ArcadeEligible(PetState p,int skill,int tier)=>
            ArcadeSlot(skill,tier) && p.Stage>tier &&
            (tier==0 || p.ArcadeClears[ArcadeIndex(skill,tier-1)]>0);
        public int ArcadeClears(int skill,int tier)=>ArcadeSlot(skill,tier)?
            Data.ArcadeClears[ArcadeIndex(skill,tier)]:0;
        public int ArcadeBest(int skill,int tier)=>ArcadeSlot(skill,tier)?
            Data.ArcadeBest[ArcadeIndex(skill,tier)]:0;
        public bool ArcadeUnlocked(int skill,int tier)=>MiniLab ? ArcadeSlot(skill,tier) :
            !PracticeOnly && !Data.Guided && ArcadeEligible(Data,skill,tier);

        public int Weakest(int skill){
            int next=skill==0?1:0;
            for(int i=0;i<4;i++)if(i!=skill && Data.Stats[i]<Data.Stats[next])next=i;
            return next;
        }
        public bool Begin(int skill,int lesson=0,bool original=false)=>BeginRun(skill,lesson,false,original);
        static int AgilityIndex(int game,int tier)=>game*ArcadeTiers+tier;
        internal static int AgilityRequirement(int game,int tier)=>
            (uint)game>=AgilityGames || (uint)tier>=ArcadeTiers?int.MaxValue:Math.Max(Math.Max(1,game),tier+1);
        public int AgilityStage(int gameIndex,int tier)=>AgilityRequirement(gameIndex,tier);
        internal static bool AgilityEligible(PetState p,int game,int tier)=>
            p.Stage>=AgilityRequirement(game,tier) &&
            (tier==0 || p.AgilityClears[AgilityIndex(game,tier-1)]>0);
        public int AgilityClears(int gameIndex,int tier)=>AgilityStage(gameIndex,tier)==int.MaxValue?0:
            Data.AgilityClears[AgilityIndex(gameIndex,tier)];
        public int AgilityBest(int gameIndex,int tier)=>AgilityStage(gameIndex,tier)==int.MaxValue?0:
            Data.AgilityBest[AgilityIndex(gameIndex,tier)];
        public bool AgilityUnlocked(int gameIndex,int tier)=>MiniLab ? AgilityRequirement(gameIndex,tier)!=int.MaxValue :
            !PracticeOnly && !Data.Guided && AgilityEligible(Data,gameIndex,tier);
        public bool BeginArcade(int skill,int tier,int gameIndex=-1)=>BeginRun(skill,tier,true,false,gameIndex);
        bool BeginRun(int skill,int lesson,bool arcade,bool original,int gameIndex=-1){
            Tick();
            var p=Data;
            if(gameIndex < -1 || (gameIndex>=0 && (!arcade || skill!=1)))return false;
            if(p.Run!=null)return !p.Run.Won && p.Run.Arcade==arcade && p.Run.Skill==skill &&
                p.Run.Lesson==lesson && p.Run.AgilityGame==gameIndex;
            bool campaign=!arcade && skill==1;
            if(!(campaign?CanCampaign:CanTrain))return false;
            if(!(gameIndex>=0 ? AgilityUnlocked(gameIndex,lesson) :
                arcade?ArcadeUnlocked(skill,lesson):Unlocked(skill,lesson)))return false;
            var run=new PetRun{Id=Guid.NewGuid().ToString("N"),Skill=skill,Lesson=lesson,
                Arcade=arcade,AgilityGame=gameIndex,CleanCost=Math.Min(3,p.Need[1])};
            run.Original=original && Cleared(skill,lesson);
            run.Bonus=run.Paired?Partners[skill]:Weakest(skill);
            if(!PracticeOnly){
                p.Need[0]-=4;
                p.Need[1]-=run.CleanCost;
                p.Need[2]-=run.EnergyCost;
            }
            p.Run=run;
            if(!Save())return false;
            winReceipt=null;
            return true;
        }

        bool Pending(string id)=>Data.Run!=null && (id==null || id==Data.Run.Id);
        // A relaxed replay is the original lesson in the same paid attempt.
        // Keep the usual training rewards, but leave the next challenge intact.
        public bool UseOriginal(){
            var run=Data.Run;
            if(run==null || run.Arcade || run.Won || run.Original || !Cleared(run.Skill,run.Lesson))return false;
            run.Original=true;
            run.Lights=0;run.AirStop=0;
            return Save();
        }

        public bool Win(string id=null,int arcadeScore=0){
            var run=Data.Run;
            if(!Pending(id) || run.Won || run.Defeat!=0 || arcadeScore<0 || (!run.Arcade && arcadeScore!=0))return false;
            run.Won=true;
            run.ArcadeScore=arcadeScore;
            return Save();
        }
        public bool Abandon(string id=null){
            if(!Pending(id) || Data.Run.Won)return false;
            Data.Run=null;
            return Save();
        }
        public bool Refund(string id=null){
            if(!Pending(id) || Data.Run.Won)return false;
            Tick();
            var p=Data;
            p.Need[0]=Math.Min(100,p.Need[0]+4);
            p.Need[1]=Math.Min(100,p.Need[1]+p.Run.CleanCost);
            p.Need[2]=Math.Min(100,p.Need[2]+p.Run.EnergyCost);
            p.Run=null;
            return Save();
        }
        public bool Reward(int bonus=-1,string id=null){
            if(!Pending(id) || !Data.Run.Won || Data.Run.Defeat!=0)return false;
            Tick();
            var p=Data;
            var run=p.Run;
            // Read the objective against its pre-clear record. A first clear
            // that completes the map must never count as a replay as well.
            int beforeDrops=p.Drops,beforeCrystals=p.Crystals;
            int campaignXP=run.Campaign?CampaignXP(run.Lesson,run.Original):0;
            bool revisit=run.Campaign && Cleared(1,run.Lesson);
            if(bonus==-1)bonus=run.Bonus;
            if(!run.Campaign && ((uint)bonus>=4 || bonus==run.Skill || (run.Paired && bonus!=run.Bonus)))return false;
            if(run.Arcade){
                bool agility=run.AgilityGame>=0;
                int index=agility?AgilityIndex(run.AgilityGame,run.Lesson):ArcadeIndex(run.Skill,run.Lesson);
                var clears=agility?p.AgilityClears:p.ArcadeClears;
                var best=agility?p.AgilityBest:p.ArcadeBest;
                if(clears[index]<int.MaxValue)clears[index]++;
                best[index]=Math.Max(best[index],run.ArcadeScore);
            }else if(run.Skill==1){
                int count=p.CampaignClears(run.Lesson);
                if(!run.Original && count<int.MaxValue)p.SetCampaignClears(run.Lesson,count+1);
            }else{
                int index=LessonIndex(run.Skill,run.Lesson);
                if(!run.Original && p.Clears[index]<int.MaxValue)p.Clears[index]++;
                p.Lessons|=LessonBit(run.Skill,run.Lesson);
            }
            if(run.Campaign){
                if(!PracticeOnly && p.CampaignWins<int.MaxValue)p.CampaignWins++;
                if(campaignXP>0){
                    p.XP+=campaignXP;
                    // E1 explicitly needs C04. An incidental replay must not
                    // revoke the legacy C04 training credit in Goal.
                    if(p.Stage!=1 || (!revisit && run.Lesson==3))p.CampaignThisStage=true;
                    if(revisit && CampaignReplay>=0){
                        p.LastRevisit=run.Lesson;
                        p.Rotation=FollowingRoom;
                    }
                    UnlockFreeToys();
                }
                int lights=run.Lights;
                int stars=(lights&1)+((lights>>1)&1)+((lights>>2)&1);
                int drops=FinishStars(p,run.Lesson,stars);
                p.Run=null;
                if(!Save())return false;
                RememberAward(run,beforeDrops,beforeCrystals);
                LastCampaignXP=campaignXP;LastStars=stars;LastStarDrops=drops;
                LastTrainingUnits=LastTrainingXP=0;
                return true;
            }
            int units=TrainingUnits;
            if(units==3)p.LastTriple=p.Now+1;
            // Count one XP payout per claimed win, independent of training
            // units or doubled loot. Leave the E2+ daily XP pool untouched.
            bool firstDrill=FirstDrillsLeft>0;
            if(!PracticeOnly && p.TrainingWins<int.MaxValue)p.TrainingWins++;
            p.LastSkill=run.Skill;
            for(int i=0;i<units;i++){
                p.Stats[run.Skill]+=4;
                p.Stats[i==0?bonus:Weakest(run.Skill)]++;
            }
            p.Wins+=units;
            p.Drops+=5*units;
            int earned=firstDrill?TrainingXP:0;
            if(p.Stage>=2 && !PracticeOnly){
                for(int slot=0;slot<p.TrainingXPTime.Length;slot++){
                    if(SecondsLeft(p.TrainingXPTime[slot])!=0)continue;
                    p.TrainingXPTime[slot]=p.Now+1;
                    earned=TrainingXP;
                    break;
                }
            }
            if(earned>0){
                p.XP+=earned;
                UnlockFreeToys();
            }
            if(p.Stage<MaxStage){
                p.Crystals+=units;
                p.Reserved=Math.Min(Goal.Drops,p.Reserved+3*units);
            }
            p.Run=null;
            // One transaction for XP, wallet, challenge rank and consumed run.
            if(!Save())return false;
            RememberAward(run,beforeDrops,beforeCrystals);
            LastCampaignXP=0;
            LastTrainingUnits=units;
            LastTrainingXP=earned;
            return true;
        }

        public bool SetInk(PetInkMix mix){
            if(!Awake || Data.Guided || mix==null || !mix.Valid)return false;
            var p=Data;
            var previous=p.Ink;
            int dye=p.Dye;
            p.Ink=mix.Copy();
            p.Dye=0;
            if(Save())return true;
            p.Ink=previous;
            p.Dye=dye;
            return false;
        }

        static readonly int[] IncubationSeconds={0,15,30,90,180,360,600,900,1500,2400,3600};
        internal const int MoltReduction=300;
        internal static int IncubationTime(int stage)=>IncubationSeconds[stage];
        internal static int MoltLimit(int stage)=>Math.Min(3,IncubationTime(stage)/MoltReduction);
        internal int IncubationLeft=>Data.Incubating?(int)Math.Max(0,Data.MoltEnd-Data.Now):0;
        internal bool CanShortenMolt=>Data.Age==3 && IncubationLeft>=MoltReduction &&
            Data.MoltSkips<MoltLimit(Data.Stage+1);

        // A reward belongs to the egg and the exact charge selected at opt-in.
        // A timer at 5:00 when the clip starts can legitimately be shorter on return.
        internal bool ShortenMolt(long id,int charge,long acceptedAt){
            Tick();
            var p=Data;
            if(!p.Incubating || p.Age!=3 || p.MoltId!=id || p.MoltSkips!=charge ||
               charge>=MoltLimit(p.Stage+1) || acceptedAt<p.PendingMolt.When || acceptedAt>p.Now ||
               p.MoltEnd-acceptedAt<MoltReduction || IncubationLeft==0)return false;
            p.MoltEnd=Math.Max(p.Now,p.MoltEnd-MoltReduction);
            p.MoltSkips++;
            return Save();
        }

        // Legacy non-lab and fixture callers still use a single immediate transaction.
        public bool Evolve()=>PrepareMolt(false);
        internal bool BeginIncubation()=>PrepareMolt(true);
        bool PrepareMolt(bool incubate){
            Tick();
            if(!Ready)return false;
            var p=Data;
            var cost=Goal;
            var form=Dna.GrowPet(p.Stats,p.Care,p.PeriodPlays,p.CareAverages());
            var next=new PetMemory(p,form){Dye=0};
            p.Drops-=cost.Drops;
            p.Crystals-=cost.Crystals;
            p.Reserved=0;
            if(incubate){
                p.PendingMolt=next;
                p.MoltDrops=cost.Drops;
                p.MoltCrystals=cost.Crystals;
                p.MoltEnd=p.Now+IncubationTime(next.Stage);
                return Save();
            }
            return PublishMolt(next);
        }

        internal bool Hatch(){
            Tick();
            var p=Data;
            if(!p.Incubating || IncubationLeft>0)return false;
            var next=p.PendingMolt;
            p.PendingMolt=null;
            p.MoltEnd=p.MoltDrops=p.MoltCrystals=p.MoltSkips=0;
            p.HatchReveal=true;
            return PublishMolt(next);
        }
        internal bool AcknowledgeHatch(){
            if(!Data.HatchReveal)return false;
            Data.HatchReveal=false;
            return Save();
        }
        bool PublishMolt(PetMemory next){
            var p=Data;
            p.Wins=0;
            p.CampaignThisStage=false;
            p.PreviousDye=p.Dye;
            p.Dye=0;
            next.When=p.Now;
            next.Revision=p.Revision+1;
            p.Album.Add(next);
            UnlockMilestones();
            Array.Clear(p.Care,0,p.Care.Length);
            p.CareSeconds=0;
            Array.Clear(p.CareIntegral,0,p.CareIntegral.Length);
            Array.Clear(p.PeriodPlays,0,p.PeriodPlays.Length);
            p.SunCredit=p.SleepCredit=0;
            return Save();
        }
    }
}
