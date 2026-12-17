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
    internal sealed class PetLifeModel
    {
        public static readonly int[] FoodLevel={1,3,6,9,12,17};
        public static readonly int[] FoodCost={0,2,3,3,4,5};
        public static readonly int[] FoodGain={35,50,55,60,65,75};
        public static readonly int[] ToyLevel={1,4,7,10,14,18,24,34,44};
        public static readonly int[] ToyCost={0,0,8,0,10,0,14,0,20};
        static readonly int[] OrdinaryLevels={2,6,11,17,25,34,44};
        static readonly int[] AgilityLevels={2,6,9,11,14,17,25,25,34,44};
        static readonly int[] Partners={2,3,1,0};
        static readonly double[] Rates={3,1.5,1,2};
        static readonly PetGate[] Gates={
            new PetGate(3,1,0),new PetGate(3,3,1),new PetGate(6,10,3),
            new PetGate(11,24,10),new PetGate(17,46,24),new PetGate(25,78,46),
            new PetGate(34,122,78),new PetGate(49,181,122),new PetGate(70,260,181)
        };
        static readonly PetGate[] LegacyGates={
            new PetGate(3,2,0),new PetGate(6,10,2),new PetGate(11,25,10),
            new PetGate(17,45,25),new PetGate(25,70,45),new PetGate(34,100,70),
            new PetGate(44,142,100),new PetGate(56,194,142),new PetGate(70,260,194)
        };
        const int Hour=3600, Day=24*Hour, CareStep=30, FoodFull=90;
        internal const int SunLimit=80, SunBudget=40, SunDose=20, TrainingXP=2;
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
        public long Total=>Data.Stats[0]+Data.Stats[1]+Data.Stats[2]+Data.Stats[3];
        public PetGate Goal=>Data.Stage>=9?default(PetGate):(Data.LegacyLadder?LegacyGates:Gates)[Data.Stage];
        bool Home=>Data.Intro && Data.Age>=1 && Data.Age<=4 && !protectedSave;
        bool Awake=>Home && !Data.Sleeping && Data.Run==null;
        bool Healthy=>Data.Need[0]>=60 && Data.Need[1]>=60 && Data.Need[2]>=60 && Data.Need[3]>=60;
        public bool Ready {
            get {
                if(Data.Guided || !Awake || Data.Stage>=9 || Data.Recovery!=0 || !Healthy)return false;
                var g=Goal;
                if(Data.XP<g.XP || Total<g.Total || Data.Wins<g.Fresh ||
                   Data.Drops<g.Drops || Data.Crystals<g.Crystals)return false;
                for(int i=0;i<4;i++)if(Data.Stats[i]<g.Min)return false;
                return true;
            }
        }
        public bool CanTrain=>!Data.Guided && Awake && Data.Recovery==0 && Data.Level>=2 && Data.Need[0]>=25 && Data.Need[2]>=12;

        // Never attach a training session to an archive. Access is separate
        // from clears so the first attempt still has hints and the base rank.
        public bool PracticeOnly {get;private set;}
        public static PetLifeModel TrainingLab(){
            var lab=new PetLifeModel{PracticeOnly=true};
            var p=lab.Data;
            p.Age=4;p.Intro=true;p.XP=2500;p.Drops=500;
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
            return Save();
        }
        public bool CompleteGlassRoom(int lesson){
            var p=Data;
            if(!Awake || (uint)lesson>=3 || p.Opening!=lesson+1 || Cleared(1,lesson))return false;
            p.Clears[LessonIndex(1,lesson)]=1;
            p.Lessons|=LessonBit(1,lesson);
            p.Need[0]-=7;p.Need[1]-=1;p.Need[2]-=4;
            p.Drops+=lesson==2?3:1;
            p.Reserved++;
            if(lesson==2){
                // Push off, squeeze, bounce. One point per discipline with
                // an extra point in agility, the focus of the glass rooms.
                for(int i=0;i<4;i++)p.Stats[i]+=i==1?2:1;
                p.Wins++;p.Crystals++;p.LastSkill=1;
            }
            p.Opening++;
            return Save();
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
            long start=now==null?Utc():now();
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
            // with the original grants, even after a long absence.
            if(p.Guided){p.Now=t;return;}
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
            long elapsed=t-Math.Max(p.Now,p.Born+600);
            if(elapsed>0)for(int i=0;i<4;i++){
                double after=p.Need[i]-Rates[i]*elapsed/Hour;
                // Snap only floating point noise at exact integer thresholds.
                p.Need[i]=Math.Max(0,Math.Abs(after-Math.Round(after))<1e-8?Math.Round(after):after);
            }
            p.Now=t;
        }

        internal int NextLevelXP=>Data.Level==1?10:30+40*(Data.Level-2);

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
        // The lamp has one daily allowance anchored at the first real gain.
        // Evolution can reset SunCredit (colour history), never this allowance.
        internal double SunLeft=>SecondsLeft(Data.SunStart)==0?SunBudget:SunBudget-Data.SunUsed;
        internal int SunWait=>SunLeft>0?0:SecondsLeft(Data.SunStart);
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

        double Restore(int i,double amount,int limit=100,bool manual=true){
            var p=Data;
            double actual=Math.Min(amount,limit-p.Need[i]);
            if(actual<=0)return 0;
            p.Need[i]+=actual;
            if(manual)p.LastCare=p.Now;
            double bank=p.Credit[i]+actual;
            int whole=(int)Math.Floor((bank+CareEpsilon)/CareStep);
            p.Credit[i]=Math.Max(0,bank-CareStep*whole);
            for(int slot=2*i;slot<2*i+2 && whole>0;slot++){
                if(WaitForAward(slot)==0){
                    p.XPTime[slot]=p.Now+1;
                    p.XP+=10; whole--;
                }
            }
            UnlockFreeToys();
            return actual;
        }

        void UnlockFreeToys(){
            for(int toy=0;toy<ToyLevel.Length;toy++)
                if(ToyCost[toy]==0 && Data.Level>=ToyLevel[toy])Data.Toys[toy]=1;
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

        public bool Feed(int i,bool far=false,bool spendReserve=false){
            Tick();
            var p=Data;
            if(!Awake || (p.Guided && (p.Opening!=5 || i!=0)) || (uint)i>=FoodCost.Length || p.Level<FoodLevel[i] || p.Need[0]>=FoodFull ||
                (p.Recovery!=0 && i!=0) || !Spend(FoodCost[i],spendReserve))return false;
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
            var gain=Restore(2,Math.Min(SunDose,SunLeft),SunLimit);
            if(SecondsLeft(p.SunStart)==0){
                p.SunStart=p.Now+1;
                p.SunUsed=0;
            }
            p.SunUsed=Math.Min(SunBudget,p.SunUsed+gain);
            if(p.Recovery==0){
                p.SunCredit+=gain;
                p.Care[0]=(long)Math.Round(p.SunCredit,MidpointRounding.AwayFromZero);
            }
            return CareDone();
        }

        public bool Sleep(){
            Tick();
            var p=Data;
            if(!Awake || p.Guided || (p.Recovery==3 && p.Need[2]>=60))return false;
            if(p.Recovery==1){
                if(!p.Soothed || p.Need[0]<60)return false;
                p.Recovery=2;
            }
            else if(p.Need[2]>=100)return false;
            p.SleepId=p.Revision+1;
            p.SleepEnd=p.Now+Hour;
            return Save();
        }

        void FinishSleep(){
            var p=Data;
            double gain=Restore(2,100,100,false);
            if(p.Recovery==2)p.Recovery=3;
            else if(p.Recovery==3)CheckRecovery();
            else{
                p.LastCare=Math.Max(p.LastCare,p.SleepEnd-Hour);
                p.SleepCredit+=gain;
                p.Care[1]=(long)Math.Round(p.SleepCredit,MidpointRounding.AwayFromZero);
            }
            p.SleepEnd=0;
        }

        public bool Wake(){
            Tick();
            if(!Home || !Data.Sleeping || Data.Recovery!=0)return false;
            Data.SleepEnd=0;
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
            if(p.Opening==7)p.Opening=8;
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
            var levels=skill==1?AgilityLevels:OrdinaryLevels;
            return (uint)skill>=4 || (uint)lesson>=levels.Length?int.MaxValue:levels[lesson];
        }
        internal static int LessonIndex(int skill,int lesson)=>skill==0?lesson:
            skill==1?7+lesson:skill==2?17+lesson:24+lesson;
        static int LessonBit(int skill,int lesson)=>1<<LessonIndex(skill,lesson);
        public int Clears(int skill,int lesson)=>LessonLevel(skill,lesson)==int.MaxValue?0:
            Data.Clears[LessonIndex(skill,lesson)];
        public int Rank(int skill,int lesson)=>Math.Min(4,Clears(skill,lesson));
        public bool Cleared(int skill,int lesson)=>LessonLevel(skill,lesson)!=int.MaxValue &&
            (Data.Lessons&LessonBit(skill,lesson))!=0;
        public int MissingLesson(int skill,int lesson){
            if(LessonLevel(skill,lesson)==int.MaxValue)return -1;
            // Teach every component before its combination. Respect a legacy
            // clear or paid attempt even if the old branching path skipped one.
            if(PracticeOnly || Cleared(skill,lesson) || (Data.Run?.Skill==skill && Data.Run.Lesson==lesson))return -1;
            for(int i=0;i<lesson;i++)if(!Cleared(skill,i))return i;
            return -1;
        }
        // E2 opens the second track early, still requiring the first clear.
        internal static int RequiredLevel(int skill,int lesson,int stage,int opening=0)=>
            opening==8 && skill==1 && (uint)lesson<4 ? 3 :
            stage>=2 && lesson==1 && (uint)skill<4 ? 3 : LessonLevel(skill,lesson);
        public bool Unlocked(int skill,int lesson)=>!Data.Guided && Data.Level>=RequiredLevel(skill,lesson,Data.Stage,Data.Opening) &&
            MissingLesson(skill,lesson)<0;
        public int Weakest(int skill){
            int next=skill==0?1:0;
            for(int i=0;i<4;i++)if(i!=skill && Data.Stats[i]<Data.Stats[next])next=i;
            return next;
        }
        public bool Begin(int skill,int lesson=0,bool original=false){
            Tick();
            var p=Data;
            if(p.Run!=null)return !p.Run.Won && p.Run.Skill==skill && p.Run.Lesson==lesson;
            if(!CanTrain || !Unlocked(skill,lesson))return false;
            var run=new PetRun{Id=Guid.NewGuid().ToString("N"),Skill=skill,Lesson=lesson,CleanCost=Math.Min(3,p.Need[1])};
            run.Original=original && Cleared(skill,lesson);
            run.Bonus=run.Paired?Partners[skill]:Weakest(skill);
            if(!PracticeOnly){
                p.Need[0]-=4;
                p.Need[1]-=run.CleanCost;
                p.Need[2]-=12;
            }
            p.Run=run;
            return Save();
        }

        bool Pending(string id)=>Data.Run!=null && (id==null || id==Data.Run.Id);
        // A relaxed replay is the original lesson in the same paid attempt.
        // Keep the usual training rewards, but leave the next challenge intact.
        public bool UseOriginal(){
            var run=Data.Run;
            if(run==null || run.Won || run.Original || !Cleared(run.Skill,run.Lesson))return false;
            run.Original=true;
            run.Lights=0;
            return Save();
        }

        public bool Win(string id=null){
            if(!Pending(id) || Data.Run.Won)return false;
            Data.Run.Won=true;
            return Save();
        }
        public bool Abandon(string id=null){
            if(!Pending(id) || Data.Run.Won)return false;
            Data.Run=null;
            return Save();
        }
        public bool Refund(string id=null){
            if(!Pending(id) || Data.Run.Won)return false;
            var p=Data;
            p.Need[0]=Math.Min(100,p.Need[0]+4);
            p.Need[1]=Math.Min(100,p.Need[1]+p.Run.CleanCost);
            p.Need[2]=Math.Min(100,p.Need[2]+12);
            p.Run=null;
            return Save();
        }
        public bool Reward(int bonus=-1,string id=null){
            if(!Pending(id) || !Data.Run.Won)return false;
            Tick();
            var p=Data;
            var run=p.Run;
            if(bonus==-1)bonus=run.Bonus;
            if((uint)bonus>=4 || bonus==run.Skill || (run.Paired && bonus!=run.Bonus))return false;
            int index=LessonIndex(run.Skill,run.Lesson);
            if(!run.Original && p.Clears[index]<int.MaxValue)p.Clears[index]++;
            p.Lessons|=LessonBit(run.Skill,run.Lesson);
            p.LastSkill=run.Skill;
            p.Stats[run.Skill]+=4;
            p.Stats[bonus]++;
            p.Wins++;
            p.Drops+=5;
            int earned=0;
            if(p.Stage>=2 && !PracticeOnly){
                for(int slot=0;slot<p.TrainingXPTime.Length;slot++){
                    if(SecondsLeft(p.TrainingXPTime[slot])!=0)continue;
                    p.TrainingXPTime[slot]=p.Now+1;
                    earned=TrainingXP;
                    p.XP+=earned;
                    UnlockFreeToys();
                    break;
                }
            }
            if(p.Stage<9){
                p.Crystals++;
                p.Reserved=Math.Min(Goal.Drops,p.Reserved+3);
            }
            p.Run=null;
            // One transaction for XP, wallet, challenge rank and consumed run.
            if(!Save())return false;
            LastTrainingXP=earned;
            return true;
        }

        public bool Evolve(){
            Tick();
            if(!Ready)return false;
            var p=Data;
            var cost=Goal;
            var form=Dna.GrowPet(p.Stats,p.Care,p.PeriodPlays);
            p.Drops-=cost.Drops;
            p.Crystals-=cost.Crystals;
            p.Reserved=p.Wins=0;
            p.PreviousDye=p.Dye;
            p.Dye=0;
            p.Album.Add(new PetMemory(p,form));
            UnlockMilestones();
            Array.Clear(p.Care,0,p.Care.Length);
            Array.Clear(p.PeriodPlays,0,p.PeriodPlays.Length);
            p.SunCredit=p.SleepCredit=0;
            return Save();
        }
    }
}
