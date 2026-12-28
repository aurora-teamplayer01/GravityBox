// Headless model checks. Wins are callbacks, not claims about solving physics.
// The schedules use only public actions. No live profile is read or written.
using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using AlienPet.Abyss;

sealed class PetCampaign {
    static int checks;
    static string temp;
    long now=1000000;
    PetLifeModel m;
    PetState d=>m.Data;
    readonly string dir;
    const string Seed="dfb3ac6701024906a3a44510e5d1bce0";
    const int Day=86400;
    static readonly int[] First={3,6,15,21,27,33,39,45,54,66,
        78,90,105,123,144,168,195,225,261,303,351,405,468,540,624,720,831,957,1101,1269,
        1461,1683,1938,2229,2565,2952,3396,3906,4494,5169,
        5946,6840,7866,9048,10407,11970,13767,15834,18210,20943};
    static int Replay(int lesson)=>First[lesson]/3;
    static void Check(bool condition,[CallerLineNumber]int line=0){
        if(!condition)throw new Exception("PetCampaign.cs line "+line);
        checks++;
    }
    PetCampaign(string key=null){
        dir=key==null?null:Path.Combine(temp,key);
        Reload();
        d.Age=4;
        Check(PetArchiveFixture.StartPriorHousehold(m));
    }
    void Reload(){
        m=new PetLifeModel(dir,()=>now,Seed);
        Check(m.Error==null);
    }
    void Advance(int seconds){
        now+=seconds;
        m.Tick();
    }
    void Bath(){
        for(int i=0;i<3;i++)for(int r=0;r<(i==2?2:3);r++)Check(m.Wash(i,r));
    }
    void Care(){
        while(d.Need[0]<75)Check(m.Feed(0));
        if(d.Need[1]<75)Bath();
        while(d.Need[3]<75)Check(m.Play(0));
    }
    void Opening(int to=8,bool migrated=false){
        long initial=d.XP-First.Take(Math.Min(3,d.Opening-1)).Sum()-2*Math.Max(0,d.Opening-5);
        while(d.Opening<to){
            int i=d.Opening;
            if(i<=3){
                Check(!m.Begin(1,i-1) && m.CampaignXP(i-1)==First[i-1]);
                Check(m.CompleteGlassRoom(i-1) && !m.CompleteGlassRoom(i-1));
                Check(d.XP==initial+First.Take(i).Sum() && m.LastCampaignXP==First[i-1] && m.Total==0);
                if(!migrated)Check(d.Drops==0 && d.Crystals==0 && d.Wins==0 && d.LastSkill==-1);
                Check(d.Need[0]==45-i*7 && d.Need[2]==90-i*2);
            }else if(i==4)Check(m.NoticeHunger());
            else if(i==5)Check(m.Feed(0) && d.XP==initial+26);
            else if(i==6){Bath();Check(d.XP==initial+28);}
            else Check(m.Play(0));
        }
        if(to!=8)return;
        Check(d.Stage==0 && m.Ready && d.XP==initial+30 && d.Level==3);
        Check(d.Drops==5 && d.Reserved==3 && d.Wins==1 && d.Crystals==1);
        Check(d.Stats.SequenceEqual(new long[]{1,2,1,1}));
        Check(d.CampaignWins==3 && d.TrainingWins==0);
        Check(m.Evolve() && !m.Evolve() && d.Stage==1);
    }
    void Room(int lesson,int amount,bool original=false){
        long xp=d.XP;int wins=d.Wins,drops=d.Drops,res=d.Reserved,gems=d.Crystals,skill=d.LastSkill;
        var stats=(long[])d.Stats.Clone();
        double energy=d.Need[2],food=d.Need[0];
        int successes=d.CampaignWins;
        Check(m.CampaignXP(lesson,original)==amount);
        Check(m.Begin(1,lesson,original) && m.Begin(1,lesson,original));
        Check(d.Run.Campaign && !d.Run.Paired && d.Need[2]==energy-6 && d.Need[0]==food-4);
        string id=d.Run.Id;
        Check(m.Win(id) && !m.Win(id) && !m.Refund(id) && !m.Reward(-1,"other"));
        Check(m.Reward(-1,id) && !m.Reward(-1,id));
        Check(d.XP==xp+amount && m.LastCampaignXP==amount && d.CampaignWins==successes+1);
        Check(d.Stats.SequenceEqual(stats) && d.LastSkill==skill && d.Drops==drops && d.Reserved==res);
        Check(d.Wins==wins && d.Crystals==gems && m.LastTrainingUnits==0 && m.LastTrainingXP==0);
    }
    void Drill(int skill,int units,int game=-1,int tier=0){
        long xp=d.XP;int wins=d.Wins,drops=d.Drops,gems=d.Crystals,played=d.TrainingWins;
        long total=m.Total,primary=d.Stats[skill];
        int reward=m.TrainingXPLeft>0?2:0;
        Check(m.TrainingUnits==units && m.BeginArcade(skill,tier,game));
        Check(!d.Run.Campaign && d.Run.AgilityGame==game && m.Win(null,123) && m.Reward());
        Check(!m.Reward() && m.LastTrainingUnits==units && m.LastCampaignXP==0);
        Check(d.TrainingWins==played+1 && d.Wins==wins+units && d.Drops==drops+5*units);
        Check(d.Crystals==gems+(d.Stage<PetLifeModel.MaxStage?units:0) && d.Stats[skill]==primary+4*units);
        Check(m.Total==total+5*units && d.XP==xp+reward && m.LastTrainingXP==reward);
    }
    void Start(int skill=0,bool drillFirst=false){
        Opening();
        Check(!m.Begin(1,4) && m.NeedsCampaign && m.NextCampaign==3);
        if(drillFirst)Drill(skill,2);
        Check(!m.Ready);
        Room(3,21);
        Check(!m.NeedsCampaign && !m.Unlocked(1,4));
        if(!drillFirst)Drill(skill,2);
        Check(m.Total==15 && d.XP==51 && d.Need[2]==72 && m.TrainingUnits==1);
        Check(!m.Ready && !m.Evolve());
        Drill(skill,1);
        Check(!m.Ready && !m.Evolve());
        Drill(skill,1);
        Check(d.TrainingWins==3 && d.Need[2]==60 && m.Total==25);
        Check(m.Ready && m.Evolve() && d.Stage==2 && m.Dna.SpeciesSkill==skill);
        Check(m.NeedsCampaign && m.NextCampaign==4 && m.Unlocked(1,4));
        Check(!m.Unlocked(1,5) && m.CampaignXP(4)==27 && m.TrainingUnits==3);
    }
    void Safety(){
        Start();
        Check(m.Begin(1,4));
        string id=d.Run.Id;
        Reload();
        Check(d.Run.Id==id && d.Run.Campaign && !m.BeginArcade(1,0));
        Check(m.Refund(id) && !m.Refund(id) && d.Need[2]==60 && d.Need[0]==63);
        Check(m.Begin(1,4) && m.Win());
        id=d.Run.Id;
        Reload();
        Check(d.Run.Id==id && d.Run.Won && d.Run.Campaign && d.XP==51);
        // A failed durable rename must never pay the player twice.
        var blocked=Path.Combine(dir,"coghe-life-"+((d.Revision+1)&1)+".sav.tmp");
        Directory.CreateDirectory(blocked);
        Check(!m.Reward(-1,id) && m.Error!=null);
        Directory.Delete(blocked);
        Check(d.Run.Won && d.XP==51 && m.Reward(-1,id) && d.XP==78);
        Reload();
        Check(!m.Reward(-1,id) && !m.NeedsCampaign && d.XP==78);
        Room(4,9);
        Check(m.Unlocked(1,5) && m.Total==25 && m.CampaignMin(5)==25);
        Drill(2,3);
        Check(m.Total==40 && m.Unlocked(1,5));
        for(int i=5;i<10;i++)Room(i,First[i]);
        Check(m.NextCampaign==10 && m.CampaignReplay==0 && m.CampaignFallback>=0);
        Care();
        Room(0,1,true);
        Room(0,1);
        Reload();
        Check(m.CampaignReplay==4 && m.CampaignXP(0)==1 && m.CampaignXP(3)==7);
        Check(m.Sunbathe(12));
        Room(m.CampaignFallback,Replay(m.CampaignFallback),true);
        Check(m.CampaignReplay==1 && m.CampaignXP(d.LastRevisit)==Replay(d.LastRevisit));
        Check(m.Sleep() && m.SkipSleepForTest(d.SleepId));
        Check(m.TrainingUnits==1 && m.CampaignXP(6)==13);
        Advance(Day-1);
        Check(m.TrainingUnits==1 && m.CampaignXP(6)==13);
        Advance(1);
        Check(m.TrainingUnits==3 && m.CampaignXP(6)==13);
        Care();
        Room(6,13);
        Drill(3,3);
        Drill(1,1);
        Check(m.Sleep());
        Advance(m.Remaining);
        Care();
        Check(m.Evolve() && d.Stage==3 && m.NeedsCampaign);
        Room(6,13);
        Check(!m.NeedsCampaign);
        Room(9,22);
        for(int pattern=0;pattern<4;pattern++){
            int seen=0;
            for(int turn=0;turn<10;turn++){
                if(d.Need[2]<6){Check(m.Sleep());Advance(m.Remaining);}
                Care();
                int main=m.CampaignReplay, fallback=m.CampaignFallback;
                Check((uint)fallback<3 && fallback!=main && (seen&(1<<main))==0);
                Check(m.CampaignXP(main)==Replay(main) && m.CampaignXP(fallback,true)==Replay(fallback));
                Check(m.CampaignXP(d.LastRevisit)==Replay(d.LastRevisit));
                seen|=1<<main;
                bool easy=(pattern&(1<<(turn%2)))!=0;
                Room(easy?fallback:main,Replay(easy?fallback:main),easy);
            }
            Check(seen==1023);
            Reload();
        }
    }
    // Change the serialized roster order without changing any clear counts.
    // A pending ticket follows its room ID, never a reused array index.
    void CheckRoster(){
        Check(m.Save());
        string path=Path.Combine(dir,"coghe-life-"+(d.Revision&1)+".sav");
        var raw=File.ReadAllBytes(path);
        int start=raw.Length-32-5*PetArchiveFixture.LegacyRooms;
        Check(raw[start-1]==30 && raw[start+50]==11 && raw[start+55]==12);
        raw[start+50]=12;raw[start+55]=11;
        using(var sha=SHA256.Create())sha.ComputeHash(raw,0,raw.Length-32).CopyTo(raw,raw.Length-32);
        var reordered=PetArchive.Decode(raw);
        Check(reordered.Run.Id==d.Run.Id && reordered.Run.Lesson==11);
        // Simulate duplicate IDs with a valid digest in the newer slot.
        // The previous generation still owns the same (already paid) ticket.
        raw[start+55]=12;
        using(var sha=SHA256.Create())sha.ComputeHash(raw,0,raw.Length-32).CopyTo(raw,raw.Length-32);
        File.WriteAllBytes(path,raw);
        Reload();
    }
    void ReefSave(){
        Start();
        Check(!m.SetParasites(1) && !m.FailDive(1));
        Check(m.Begin(1,4));
        int drops=d.Drops;
        string ticket=d.Run.Id;
        d.Run.Lights=3;
        Downgrade(13);
        Check(d.Run.Id==ticket && d.Run.Lights==3 && d.Parasites==0 && d.Run.Defeat==0);
        Check(!m.FailDive(2) && !m.SetParasites(-2) && !m.SetParasites(3));
        Check(m.SetParasites(0) && !m.SetParasites(0) && m.SetParasites(1));
        Check(d.Parasites==2 && m.SetParasites(-1) && !m.SetParasites(-1));
        Check(d.Parasites==0 && !m.SetParasites(0) && m.SetParasites(2));
        Check(m.Win(ticket) && !m.SetParasites(-1));
        Reload();
        Check(d.Parasites==1 && d.Run.SpentBugs==7 && m.Reward(-1,ticket));
        Check(d.Drops==drops && d.BestStars[4]==2 && m.LastStars==2 && !m.Reward(-1,ticket));
        Bath();Reload();
        Check(d.Parasites==0 && d.BestStars[4]==2);
        Check(m.Begin(1,4));
        d.Run.Lights=7; ticket=d.Run.Id;
        Check(m.Win(ticket));Reload();
        Check(m.Reward(-1,ticket) && m.LastStarDrops==3 && !m.Reward(-1,ticket));Reload();
        Check(d.BestStars[4]==3 && d.Drops==drops+3 && !m.Reward(-1,ticket));
        Check(m.Begin(1,4) && m.Win() && m.Reward());
        Check(d.BestStars[4]==3 && d.Drops==drops+3 && m.LastStars==0);
    }
    void ReefOpening(){
        Check(m.CompleteGlassRoom(0,3) && !m.CompleteGlassRoom(0,3) && d.Drops==3);
        Check(m.CompleteGlassRoom(1,1) && m.CompleteGlassRoom(2,3) && d.Drops==6);
        Check(m.NoticeHunger() && m.Feed(0));
        Bath(); Check(m.Play(0));Reload();
        Check(d.Drops==11 && d.BestStars[0]==3 && d.BestStars[1]==1 && d.BestStars[2]==3);
    }
    void FloodedChapter(){
        Start();
        Check(!m.Unlocked(1,10) && m.CampaignReplay<0 && m.CampaignFallback<0);
        Room(4,27);
        Drill(2,3);
        for(int i=5;i<10;i++)Room(i,First[i]);
        Check(d.Stage==2 && m.Total==40 && m.NextCampaign==10 && m.CampaignReplay==0);
        // A v11 player may be on a paid repeat with partially collected stars.
        Care();
        Room(0,1);
        Check(m.Begin(1,8));
        string repeat=d.Run.Id;
        d.Run.Lights=3;
        Downgrade(11);
        Check(d.Run.Id==repeat && d.Run.Lights==3 && d.Run.Lesson==8 && m.Refund(repeat));
        Check(m.CampaignReplay==7 && d.LastRevisit==0 && m.CampaignXP(3)==7);
        Check(m.NextCampaign==10 && m.CampaignXP(10)==78 && !m.Unlocked(1,11));
        Check(m.Sleep());Advance(m.Remaining);
        Care();
        long xp=d.XP;int bits=d.Lessons;
        double energy=d.Need[2];
        int[] fixedSlots=(int[])d.Clears.Clone();
        Check(m.Begin(1,10));
        string id=d.Run.Id;
        CheckRoster();
        Check(d.Run.Id==id && d.Run.Lesson==10 && m.Begin(1,10) && d.Need[2]==energy-6);
        Check(m.Win(id));
        Reload();
        Check(d.Run.Won && m.Reward(-1,id) && d.XP==xp+78);
        Reload();
        Check(m.Clears(1,10)==1 && m.Rank(1,10)==1 && !m.Reward(-1,id));
        for(int i=11;i<15;i++)Room(i,First[i]);
        Check(m.NextCampaign==15 && !m.Begin(1,15) && m.CampaignXP(15)==0);
        Check(m.CampaignXP(m.CampaignReplay)==Replay(m.CampaignReplay) && m.CampaignXP(m.CampaignFallback)==Replay(m.CampaignFallback));
        for(int k=0;k<4;k++)Drill(k,1);
        Check(m.Total==60 && m.CampaignMin(15)==50 && !m.Begin(1,15));
        Care();
        Check(m.Sunbathe(12) && m.Evolve() && d.Stage==3 && m.Unlocked(1,15));
        Check(m.Begin(1,15));
        double charged=d.Need[2];
        string dive=d.Run.Id;
        for(byte reason=1;reason<=3;reason++){
            d.Run.Lights=7;
            Check(m.FailDive(reason) && !m.FailDive(reason) && !m.Win() && !m.Reward());Reload();
            Check(d.Run.Defeat==reason && d.Run.Id==dive && !m.Win() && m.ResetChamber());Reload();
            Check(d.Run.Lights==0 && d.Run.Defeat==0 && d.Need[2]==charged && d.Run.Id==dive);
        }
        Check(m.Refund(dive));
        for(int i=15;i<20;i++){
            Check(m.NextCampaign==i && !m.Unlocked(1,i+1));
            Room(i,First[i]);
        }
        Reload();
        Check(d.Lessons==bits && d.Clears.SequenceEqual(fixedSlots) && m.NextCampaign==20);
        Check(m.CampaignReplay==7 && !m.Unlocked(1,20) && !m.Begin(1,20));
        int visited=0;
        for(int turn=0;turn<20;turn++){
            if(d.Need[2]<6){Check(m.Sleep());Advance(m.Remaining);}
            Care();
            int next=m.CampaignReplay,easy=m.CampaignFallback;
            Check(m.NextCampaign==20 && (uint)easy<3 && easy!=next);
            Check((visited&(1<<next))==0 && m.CampaignXP(easy,true)==Replay(easy));
            visited|=1<<next;
            Room(next,Replay(next));
            Reload();
        }
        Check(visited==(1<<20)-1 && m.CampaignReplay==7);
        for(int i=10;i<20;i++)Check(m.Clears(1,i)==2 && m.Rank(1,i)==2);
        // Spend some earned drops, leave for 72h, and return to the same
        // objective after recovery. No new claim or unlock for being away.
        int drops=d.Drops;
        Check(m.BuyToy(2,true) && d.Drops==drops-PetLifeModel.ToyCost[2]);
        Advance(3*Day);
        Reload();
        Check(d.Recovery==1 && !m.Begin(1,19) && d.Toys[2]==1);
        Check(m.Feed(0) && m.Feed(0) && m.Soothe() && m.Sleep());
        Advance(m.Remaining);
        Check(d.Recovery==3 && m.Play(2));
        Bath();
        while(d.Need[3]<60)Check(m.Soothe());
        Check(m.CanCampaign && m.CampaignReplay==7 && m.CampaignXP(3)==7);
        Check(m.Begin(1,19));
        // The last elevator in C20 supersedes the six-stop prototype.
        d.Run.AirStop=23;
        Check(m.Save());
        Reload();
        Check(d.Run.AirStop==23);
        d.Run.Lights=3;d.Run.AirStop=5;
        id=d.Run.Id;
        Check(m.Save());
        Reload();
        Check(d.Run.AirStop==5);
        Downgrade(12);
        Check(d.ExtraMeals==0);
        Check(m.Begin(1,19) && d.Run.Id==id && d.Run.Lights==3 && d.Run.AirStop==5);
        Check(m.Win(id) && m.Reward(-1,id) && m.Rank(1,19)==3 && m.LastCampaignXP==101);
        Check(m.CampaignXP(3)==7 && d.Drops==drops-PetLifeModel.ToyCost[2]);
        Console.WriteLine("C11-20: E2/E3 gates, v11 ticket, v12 remap, bad-slot fallback, XP and 20-room rotation passed.");
    }
    void Games(){
        Opening();
        Check(!m.BeginArcade(2,0,0) && !m.BeginArcade(1,0,5) && !m.BeginArcade(1,0,-2));
        Check(!m.AgilityUnlocked(0,1) && !m.AgilityUnlocked(2,0));
        Check(m.BeginArcade(1,0,0) && !m.BeginArcade(1,0,1) && !m.BeginArcade(1,0));
        Reload();
        Check(d.Run.AgilityGame==0 && m.Win(null,456));
        Reload();
        Check(m.Reward() && m.LastTrainingUnits==2 && m.AgilityBest(0,0)==456);
        Check(!m.Ready && m.NeedsCampaign && m.ArcadeClears(1,0)==0 && m.AgilityClears(1,0)==0);
        Drill(1,1,1);
        Check(!m.AgilityUnlocked(1,1) && m.AgilityBest(1,0)==123);
        Room(3,21);
        Check(!m.Evolve()); Drill(1,1,1);
        Check(m.Evolve() && m.AgilityUnlocked(1,1) && m.AgilityUnlocked(2,0));
        Drill(1,3,0,1);
        Drill(1,1,0);
        Drill(1,1);
        Reload();
        Check(m.AgilityClears(0,0)==2 && m.AgilityBest(0,0)==456 && m.ArcadeClears(1,0)==1);
        Check(m.AgilityClears(0,1)==1 && !m.AgilityUnlocked(0,2) && !m.AgilityUnlocked(3,0));
    }
    // v11 adds one marker per ink mix, after the v10 campaign trailer.
    // Materialize the older bytes, discard the newer generation, then reopen
    // with the production decoder. Only ever operates in the suite's sandbox.
    void Downgrade(int version=9,int? xp=null){
        Check(m.Save());
        string path=Path.Combine(dir,"coghe-life-"+(d.Revision&1)+".sav");
        byte[] raw=PetArchiveFixture.OldXP(File.ReadAllBytes(path),d,version,xp);
        Check(BitConverter.ToInt32(raw,4)==16 && version>=9 && version<=14);
        Check(d.Ink.Empty && d.Album.All(page=>page.Ink.Empty));
        int remove=11+2+5*PetArchiveFixture.LegacyRooms; // v13 extra bites and v12 roster
        if(version>=12){
            // v12 to v14 saved at most twenty room ID / win count pairs.
            int trailer=32+(d.Run?.AirStop>0?1:0);
            int header=raw.Length-trailer-5*PetArchiveFixture.LegacyRooms-1;
            Check(raw[header]==30);
            raw[header]=20;
            Array.Copy(raw,raw.Length-trailer,raw,header+101,trailer);
            Array.Resize(ref raw,header+101+trailer);
            remove-=50;
            // Keep the roster (and conditional checkpoint). v13 also has ExtraMeals.
            int bite=raw.Length-32-remove-(d.Run?.AirStop>0?1:0)+(version>=13?1:0);
            remove=version==14?0:version==13?11:12;
            Array.Copy(raw,bite+remove,raw,bite,raw.Length-bite-remove);
        }
        if(version<11)remove+=1+d.Album.Count;
        if(version==9)remove+=197+(d.Run==null?0:5);
        Array.Resize(ref raw,raw.Length-remove);
        BitConverter.GetBytes(version).CopyTo(raw,4);
        using(var sha=SHA256.Create())sha.ComputeHash(raw,0,raw.Length-32).CopyTo(raw,raw.Length-32);
        File.WriteAllBytes(path,raw);
        File.Delete(Path.Combine(dir,"coghe-life-"+(1-(d.Revision&1))+".sav"));
        Reload();
    }
    void V14Opening(int step){
        Opening(step);
        int done=Math.Min(3,step-1);
        int paid=8*done+2*Math.Max(0,step-5);
        Downgrade(14,paid);
        Check(d.XP==paid && d.Opening==step && d.CampaignWins==done);
        Opening(8,true);
        Reload();
        long expected=30+8*done-First.Take(done).Sum();
        Check(d.XP==expected && d.CampaignWins==3 && d.Drops==2 && d.Stage==1);
        Room(3,21);
        Check(d.XP==expected+21 && d.XP>=m.Goal.XP);
    }
    void V14Ticket(bool won){
        Start();
        for(int i=4;i<20;i++)d.SetCampaignClears(i,i==19?3:1);
        d.CampaignAccess=(1<<20)-1;
        d.BestStars[19]=3;
        d.Rotation=19;
        d.LastRevisit=17;
        Check(m.Begin(1,19));
        d.Run.Lights=3;
        d.Run.AirStop=23;
        Check(m.SetParasites(1));
        string id=d.Run.Id;
        if(won)Check(m.Win(id));
        double energy=d.Need[2];
        // Halfway from the previous Lv86 floor to Lv87.
        Downgrade(14,3370);
        Check(d.XP==18970 && d.Level==86 && d.Run.Id==id && d.Run.Won==won);
        Check(d.Run.Booster==0 && d.Run.Lights==3 && d.Run.AirStop==23);
        Check(d.Run.SpentBugs==2 && d.Parasites==1 && d.BestStars[19]==3);
        Check(d.Rotation==19 && d.LastRevisit==17 && m.Clears(1,19)==3);
        Check(m.NextCampaign==20 && !m.Unlocked(1,20));
        for(int i=20;i<PetLifeModel.CampaignLength;i++)Check(d.BestStars[i]==0 && m.Clears(1,i)==0);
        Check((won || m.Win(id)) && m.Reward(-1,id) && m.LastCampaignXP==101);
        Reload();
        Check(d.XP==19071 && !m.Reward(-1,id) && d.Need[2]==energy && m.Clears(1,19)==4);
        Check(m.Save());
        Reload();
        Check(d.XP==19071 && d.Level==86);
        Downgrade(14,int.MaxValue-1);
        Check(d.XP>int.MaxValue && d.Level==3+(int.MaxValue-31)/40 && m.Save());
        long xp=d.XP;
        Reload();
        Check(d.XP==xp && m.NextLevelXP>xp);
    }
    // The seal subset is not a stage number. A reload must distinguish
    // B-only from A-only, including a cracked or cleared C20 partition.
    void FreeTicket(int index){
        Start();
        for(int i=4;i<index;i++)d.SetCampaignClears(i,1);
        d.CampaignAccess=(1L<<PetLifeModel.CampaignLength)-1;
        Check(PetLifeModel.FreeLayout(index) && m.Begin(1,index));
        int seals=index==10?1:index>=18?3:2;
        var id=d.Run.Id;
        double energy=d.Need[2];
        // Exercise the handoff of old station saves to open-layout runs.
        if(index>=30 && index<40){
            long xp=d.XP;
            d.Run.AirStop=64;d.Run.Lights=3;d.Run.SpentBugs=1;d.Run.Booster=32;
            Check(m.Save());Reload();
            m.PrepareFreeChamber();Reload();
            Check(d.Run.Id==id && d.Run.Lesson==index && d.Run.AirStop==128 &&
                d.Run.Lights==0 && d.Run.SpentBugs==0 && d.Run.Booster==0 &&
                d.Need[2]==energy && d.XP==xp && m.NextCampaign==index);
        }
        foreach(int state in new[]{0,32,16}){
            if(state!=0 && index!=14 && index<18)continue;
            for(int mask=0;mask<(1<<seals);mask++)foreach(int beacon in new[]{0,8}){
                byte bits=(byte)(128|mask|beacon|state);
                d.Run.AirStop=bits;
                d.Run.Booster=beacon==8?32:0;
                d.Run.Lights=5;
                Check(m.Save());
                Reload();
                long prior=d.Revision;
                m.PrepareFreeChamber();
                Check(d.Revision==prior && d.Run.Id==id && d.Run.Lesson==index && d.Run.AirStop==bits &&
                    d.Run.Lights==5 && d.Run.Booster==(beacon==8?32:0) && d.Need[2]==energy);
            }
        }
        Check(m.ResetChamber());
        Reload();
        Check(d.Run.Id==id && d.Need[2]==energy && d.Run.AirStop==0 && d.Run.Lights==0 && d.Run.Booster==0);
    }
    void BoosterUpgrade(){
        Start();
        for(int i=4;i<20;i++)d.SetCampaignClears(i,1);
        d.CampaignAccess=(1<<20)-1;
        Check(m.Begin(1,19));
        var id=d.Run.Id;
        long xp=d.XP;
        double energy=d.Need[2];
        d.Run.AirStop=4;
        d.Run.Booster=1|2|32; // v15 alternate sight, never a beacon
        Check(m.Save());
        string path=Path.Combine(dir,"coghe-life-"+(d.Revision&1)+".sav");
        byte[] raw=File.ReadAllBytes(path);
        BitConverter.GetBytes(15).CopyTo(raw,4);
        using(var sha=SHA256.Create())sha.ComputeHash(raw,0,raw.Length-32).CopyTo(raw,raw.Length-32);
        File.WriteAllBytes(path,raw);
        Reload();
        Check(d.Run.Id==id && d.Run.AirStop==4 && d.Run.Booster==0 && d.Need[2]==energy && d.XP==xp);
        Check(m.ResetChamber());
    }
    void Foundry(){
        Start();
        for(int i=0;i<20;i++)d.SetCampaignClears(i,1);
        // Reach E4 on an isolated fixture, without granting access explicitly.
        while(d.Stage<4){
            var goal=m.Goal;
            d.XP=goal.XP;d.Drops=goal.Drops;d.Crystals=goal.Crystals;
            d.Wins=goal.Fresh;d.PetDay=m.NextMoltDay;d.CampaignThisStage=true;
            for(int j=0;m.Total<goal.Total;j++)d.Stats[j%4]++;
            Check(m.Evolve());
        }
        Check(m.CampaignMin(20)==120 && m.Total==120 && m.NextCampaign==20);
        for(int i=20;i<PetLifeModel.CampaignLength;i++){
            if(i==30){
                Check(d.Stage==5 && m.CampaignMin(i)==230 && m.CampaignXP(i)==First[i] && m.NextCampaign==i);
                VerifyReplayLoop(30);
                Check(m.Sleep());Advance(m.Remaining);Care();
                Room(29,423);
                Room(29,423,true);
                Reload();
                Check(m.Clears(1,29)==3 && d.BestStars[29]==3 && d.BestStars[20]==3);
            }
            if(i==40){
                Check(d.Stage==6 && m.CampaignMin(i)==390 && m.Unlocked(1,i));
                VerifyReplayLoop(40);
                Check(m.Sleep());Advance(m.Remaining);Care();
            }
            if(i==25 || i==35 || i==45){
                int stage=i==25?5:i==35?6:7;
                Check(!m.Begin(1,i) && m.CampaignMin(i)==(i==25?230:i==35?390:610) && PetLifeModel.CampaignStage(i)==stage);
                var g=m.Goal;
                d.Wins=g.Fresh;d.Drops=g.Drops;d.Crystals=g.Crystals;d.PetDay=m.NextMoltDay;
                for(int j=0;j<4;j++){d.Stats[j]=g.Total/4;d.Need[j]=100;}
                d.Stats[0]+=g.Total%4;
                Check(m.Evolve() && d.Stage==stage && m.Total==m.CampaignMin(i));
            }
            Care();
            Check(m.NextCampaign==i && m.Unlocked(1,i) && !m.Unlocked(1,i+1));
            Check(m.Begin(1,i));
            string id=d.Run.Id;
            double energy=d.Need[2];
            byte stop=(byte)(i<30?42:i<40?64:143);
            d.Run.Booster=255;d.Run.AirStop=stop;
            Check(!m.BlockParasite(-1) && m.BlockParasite(0) && !m.SetParasites(0) && !m.BlockParasite(0));
            Reload();
            Check(d.Run.Id==id && d.Run.Lesson==i && d.Run.Booster==255 && d.Run.AirStop==stop && d.Run.SpentBugs==1 && d.Parasites==0);
            Check(m.ResetChamber());
            Reload();
            Check(d.Run.AirStop==0 && d.Run.Booster==0 && d.Need[2]==energy);
            long xp=d.XP;
            int drops=d.Drops;
            d.Run.Lights=7;
            Check(m.Win(id));
            Reload();
            Check(m.Reward(-1,id) && m.LastCampaignXP==First[i] && d.XP==xp+First[i]);
            Reload();
            Check(!m.Reward(-1,id) && d.BestStars[i]==3 && d.Drops==drops+3 && d.Need[2]==energy);
        }
        Check(m.CampaignXP(50)==0 && m.CampaignXP(-1)==0 && !m.Begin(1,50));
        Check(d.BestStars.Take(8).All(n=>n==0) && d.BestStars.Skip(20).All(n=>n==3));
        VerifyReplayLoop(50);
        Console.WriteLine("C21–C50 gates, checkpoints, boosters, retries, XP, stars and 30/40/50-room rotations passed.");
    }
    void VerifyReplayLoop(int count){
        long seen=0;
        int first=m.CampaignReplay;
        for(int i=0;i<count;i++){
            if(d.Need[2]<6){Check(m.Sleep());Advance(m.Remaining);}
            Care();
            int room=m.CampaignReplay;
            Check((uint)room<count && m.NextCampaign==(count==PetLifeModel.CampaignLength?room:count) && (seen&(1L<<room))==0);
            seen|=1L<<room;
            Room(room,Replay(room));
            if(room>=30)Reload();
        }
        Check(seen==(1L<<count)-1 && m.CampaignReplay==first);
    }
    void ExpandedRoster(){
        Start();
        d.CampaignAccess=(1L<<30)-1;
        d.BestStars[0]=2;
        d.BestStars[7]=1;
        d.BestStars[29]=3;
        d.SetCampaignClears(29,2);
        Check(m.ClaimGift() && m.Begin(1,29));
        string id=d.Run.Id;
        long xp=d.XP,day=d.GiftDay;
        int drops=d.Drops;
        double energy=d.Need[2];
        byte[] raw=File.ReadAllBytes(Path.Combine(dir,"coghe-life-"+(d.Revision&1)+".sav"));
        Check(BitConverter.ToInt32(raw,4)==18);
        Reload();
        Check(d.Run.Id==id && d.Run.Lesson==29 && d.Need[2]==energy && m.CampaignXP(29)==423);
        Check(d.CampaignAccess==(1L<<30)-1 && d.BestStars.Skip(30).All(n=>n==0) && !m.Unlocked(1,30));
        Check(m.Abandon(id));
        d.CampaignAccess=(1L<<31)|(1L<<39);
        d.LastRevisit=32;d.Rotation=39;
        d.SetCampaignClears(32,5);d.BestStars[32]=3;
        Check(m.Begin(1,39) && !m.Unlocked(1,7));
        id=d.Run.Id;
        d.Run.AirStop=64;
        Check(m.Save());
        Reload();
        Check(d.CampaignAccess==((1L<<31)|(1L<<39)) && d.LastRevisit==32 && d.Rotation==39);
        Check(d.Run.Id==id && d.Run.Lesson==39 && d.Run.AirStop==64 && d.Need[2]==energy-6);
        Check(d.GiftDay==day && d.XP==xp && d.Drops==drops && !m.CanClaimGift);
        Check(d.BestStars[0]==2 && d.BestStars[7]==1 && d.BestStars[29]==3 && d.BestStars[32]==3 && d.BestStars[39]==0);
        Check(d.CampaignClears(29)==2 && d.CampaignClears(32)==5 && d.CampaignClears(39)==0);
        // Reorder C33/C40. The active ticket and both replay cursors follow
        // the stored room IDs. No shift wraps back onto C01 or C08.
        raw=File.ReadAllBytes(Path.Combine(dir,"coghe-life-"+(d.Revision&1)+".sav"));
        int roster=raw.Length-32-1-19-40*6; // digest, checkpoint, claim block, records
        Check(BitConverter.ToInt32(raw,4)==19 && raw[roster-1]==40);
        raw[roster+32*6]=40;
        raw[roster+39*6]=33;
        using(var hash=SHA256.Create())hash.ComputeHash(raw,0,raw.Length-32).CopyTo(raw,raw.Length-32);
        var swapped=PetArchive.Decode(raw);
        Check(swapped.Rotation==32 && swapped.LastRevisit==39 && swapped.Run.Lesson==32);
        Check(swapped.CampaignAccess==((1L<<31)|(1L<<32)));
        Check(swapped.BestStars[39]==3 && swapped.BestStars[32]==0 && swapped.CampaignClears(39)==5);
        foreach(int invalid in new[]{0,33,41}){
            raw[roster+32*6]=(byte)invalid;
            using(var hash=SHA256.Create())hash.ComputeHash(raw,0,raw.Length-32).CopyTo(raw,raw.Length-32);
            bool rejected=false;
            try{PetArchive.Decode(raw);}
            catch(InvalidDataException){rejected=true;}
            Check(rejected);
        }
        d.Run.AirStop=65;
        Check(!m.Save() && d.Run.AirStop==64);
        d.CampaignAccess|=1L<<50;
        Check(!m.Save() && d.CampaignAccess==((1L<<31)|(1L<<39)));

        // Moving v19 into v20 must not charge again for the open C40 ticket.
        d.CampaignAccess|=1L<<49;
        Check(m.Save());Reload();
        Check(d.Run.Id==id && d.Run.Lesson==39 && d.Run.AirStop==64 && d.Need[2]==energy-6);
        Check(d.CampaignClears(32)==5 && d.BestStars[32]==3 && d.BestStars.Skip(40).All(n=>n==0));
        Check(d.GiftDay==day && d.XP==xp && d.Drops==drops && !m.CanClaimGift);
        Check(m.Abandon(id) && m.Begin(1,49));
        id=d.Run.Id;
        d.Run.AirStop=142;d.Run.Lights=3;d.Run.Booster=32;
        d.LastRevisit=40;d.Rotation=49;d.SetCampaignClears(40,7);d.BestStars[40]=2;
        Check(m.Save());Reload();
        Check(d.Run.Id==id && d.Run.Lesson==49 && d.Run.AirStop==142 && d.Need[2]==energy-12);
        raw=File.ReadAllBytes(Path.Combine(dir,"coghe-life-"+(d.Revision&1)+".sav"));
        roster=raw.Length-32-1-19-50*6;
        Check(BitConverter.ToInt32(raw,4)==20 && raw[roster-1]==50);
        raw[roster+40*6]=50;
        raw[roster+49*6]=41;
        using(var hash=SHA256.Create())hash.ComputeHash(raw,0,raw.Length-32).CopyTo(raw,raw.Length-32);
        swapped=PetArchive.Decode(raw);
        Check(swapped.Rotation==40 && swapped.LastRevisit==49 && swapped.Run.Lesson==40 && swapped.Run.Id==id);
        Check(swapped.CampaignAccess==((1L<<31)|(1L<<39)|(1L<<40)));
        Check(swapped.BestStars[49]==2 && swapped.CampaignClears(49)==7 && swapped.CampaignClears(40)==0);
        Check(swapped.BestStars[0]==2 && swapped.BestStars[7]==1 && swapped.BestStars[32]==3);
        d.Run.AirStop=64;
        Check(!m.Save() && d.Run.AirStop==142);
        Check(m.Win(id) && m.Reward(-1,id) && m.LastCampaignXP==First[49]);
        Reload();
        Check(!m.Reward(-1,id) && d.CampaignClears(49)==1 && d.XP==xp+First[49]);
    }
    void OldOpening(int step){
        if(step>1 && step<8)Opening(step);
        if(step==8){
            Opening(7);
            Check(m.Play(0));
        }
        if(step<8){
            int chambers=Math.Min(3,step-1);
            d.XP=10*Math.Max(0,step-5);
            d.Drops=chambers==3?5:chambers;
            d.Reserved=chambers;
            if(chambers==3){
                d.Stats=new long[]{1,2,1,1};
                d.LastSkill=d.Crystals=d.Wins=1;
            }
        }
        Downgrade();
        Opening(8,true);
        Reload();
        Check(d.Stage==1 && d.Drops==2 && d.Crystals==0 && d.Wins==0 && m.Total==5);
    }
    void OldRun(bool won){
        Opening();
        Check(m.Begin(1,3) && (!won || m.Win()));
        string id=d.Run.Id;
        Downgrade();
        Check(d.Run.Legacy && d.Run.Id==id && !d.Run.Campaign && d.Run.Won==won);
        Check(m.Save());
        Reload();
        Check(d.Run.Legacy && (won || m.Win(id)) && m.Reward(-1,id));
        Check(d.Drops==7 && d.Crystals==1 && d.Wins==1 && d.XP==30 && m.Total==10);
        Check(!m.NeedsCampaign && m.Cleared(1,3) && m.LastTrainingUnits==1);
        Reload();
        Check(!m.Reward(-1,id) && m.CampaignXP(3)==7);
        Check(m.Goal.XP==30 && d.XP==30 && !m.Ready);
        Drill(0,1);
        Check(m.Ready && m.Evolve() && d.Stage==2 && m.Unlocked(1,4));
    }
    // v10 pad sessions saved the campaign slot and payment, not the controller
    // or a pad position. A still-open ticket now starts at the glass entrance.
    void PadTicket(int lesson,bool won){
        Start();
        Room(4,27);
        Drill(2,3);
        for(int i=5;i<lesson;i++)Room(i,First[i]);
        Check(m.NextCampaign==lesson && !m.Cleared(1,lesson));
        long xp=d.XP;int paid=d.CampaignWins,training=d.TrainingWins,drops=d.Drops,gems=d.Crystals;
        var stats=(long[])d.Stats.Clone();
        double food=d.Need[0],energy=d.Need[2];
        Check(m.Begin(1,lesson) && (!won || m.Win()));
        string id=d.Run.Id;
        Downgrade(10);
        Check(d.Level==PetLifeModel.LevelForXP(xp));
        xp=d.XP;
        Check(d.Ink.Empty && d.Album.All(page=>page.Ink.Empty));
        Check(d.Run.Id==id && d.Run.Lesson==lesson && d.Run.Campaign && !d.Run.Paired);
        Check(d.Run.Won==won && !d.Run.Original && d.Run.Lights==0);
        Check(!m.BeginArcade(1,0) && !m.Begin(1,lesson-1));
        Check(m.Begin(1,lesson)==!won && d.Run.Id==id && !m.UseOriginal());
        Check((won || m.Win(id)) && !m.Win(id) && m.Reward(-1,id));
        Reload();
        Check(d.Run==null && !m.Reward(-1,id) && d.XP==xp+First[lesson] && d.CampaignWins==paid+1);
        Check(d.Need[0]==food-4 && d.Need[2]==energy-6 && d.Stats.SequenceEqual(stats));
        Check(d.Drops==drops && d.Crystals==gems && d.TrainingWins==training);
        Check(m.Clears(1,lesson)==1 && m.NextCampaign==(lesson+1)%PetLifeModel.CampaignLength);

        // A ranked replay with a partially collected trail survives retry
        // and relaunch. Choosing the original room must not clear the rank.
        Care();
        if(d.Need[2]<24)Check(m.Sunbathe(12));
        long xpAfterCare=d.XP;
        for(int i=1;i<4;i++)Room(lesson,Replay(lesson));
        energy=d.Need[2];
        Check(m.Begin(1,lesson) && m.Rank(1,lesson)==4);
        id=d.Run.Id;
        d.Run.Lights=1;
        Check(m.Save());
        Reload();
        Check(m.Begin(1,lesson) && d.Run.Id==id && d.Run.Lights==1 && m.Rank(1,lesson)==4);
        Check(m.UseOriginal() && !m.UseOriginal());
        Reload();
        Check(d.Run.Id==id && d.Run.Original && d.Run.Lights==0 && m.Begin(1,lesson));
        Check(m.Win(id) && m.Reward(-1,id) && d.Need[2]==energy-6);
        Check(m.Clears(1,lesson)==4 && d.XP==xpAfterCare+4*Replay(lesson) && d.Stats.SequenceEqual(stats));
    }
    void OldFreePlay(){
        d.Opening=0;
        Downgrade();
        Check(!m.CanTrain && m.CanCampaign && !m.Unlocked(1,3));
        Room(0,3);
        Room(1,6);
        Check(!m.CanTrain);
        Room(2,15);
        Check(m.CanTrain);
        Care();
        Check(m.Begin(0) && m.Win() && m.Reward() && m.Evolve());
        Room(3,21);
        Check(m.Goal.XP==50);
        Drill(0,2);
        Care();
        Check(!m.Ready && m.Sunbathe(12) && m.Evolve() && m.Unlocked(1,4));
    }
    void Schedule(bool specialist){
        Start();
        int turn=0,xp=45,drills=0,lessons=0,forty=0,fifty=0;
        var days=new int[PetLifeModel.MaxStage+1];
        for(int day=1;day<=110 && d.Stage<PetLifeModel.MaxStage;day++){
            if(day>1)Advance(Day);
            Care();
            for(int i=0;i<4 && d.Stage<PetLifeModel.MaxStage;i++){
                if(d.Need[2]<60 && m.CanSun)Check(m.Sunbathe(12));
                if(m.Ready){
                    Check(m.Evolve());
                    days[d.Stage]=day;
                    // A v10 player at the former end of the ladder can
                    // continue to E10 with all nine prior molts intact.
                    if(specialist && d.Stage==9){
                        var frozen=d.Album.SelectMany(page=>page.Genes).ToArray();
                        var statsAtNine=(long[])d.Stats.Clone();
                        // The legacy replay loop had exactly ten destinations.
                        PetArchiveFixture.KeepOriginalRooms(d);
                        Downgrade(10);
                        Check(d.Stage==9 && d.Album.SelectMany(page=>page.Genes).SequenceEqual(frozen));
                        Check(d.Stats.SequenceEqual(statsAtNine) && !m.Ready && m.Goal.Fresh==98);
                    }
                    if(d.Stage==PetLifeModel.MaxStage)break;
                }
                if(d.Need[0]<25)Care();
                if(i%2==0){
                    int target=m.NextCampaign;
                    if(!m.Unlocked(1,target))target=m.CampaignReplay;
                    int award=m.CampaignXP(target);
                    Check(award==(m.Cleared(1,target)?Replay(target):First[target]));
                    Room(target,award);
                    if(target==39 && forty==0)forty=day;
                    if(target==49 && fifty==0)fifty=day;
                    xp+=award;
                    lessons++;
                }else{
                    Drill(specialist?0:(turn++%4),i==1?3:1);
                    drills++;
                }
            }
            if(d.Stage==PetLifeModel.MaxStage)break;
            Care();
            Check(m.Sleep());
        }
        Check(d.Stage==10 && d.Level>=86 && d.Stats.Min()>=89 && m.Total>=1790 && d.Album.Count==11);
        Check(days[9]>=60 && days[9]<=90 && xp>d.XP/2 && forty>=days[6] && forty<days[9]);
        Check(fifty>=days[7] && fifty<days[9]);
        Check(days[10]>days[9] && days[10]<=110);
        Check(d.TrainingWins==drills+3 && d.CampaignWins==lessons+4);
        Check(d.Drops==m.Total-1074 && d.Crystals==m.Total/5-358);
        int[] stats=d.CareAverages();
        Reload();
        Check(d.Stage==10 && d.CareAverages().SequenceEqual(stats));
        for(int game=0;game<5;game++)for(int tier=0;tier<4;tier++){
            if(d.Need[2]<6){Check(m.Sleep());Advance(m.Remaining);}
            Care();
            Check(m.AgilityUnlocked(game,tier));
            Drill(1,m.TrainingUnits,game,tier);
        }
        Reload();
        Check(d.AgilityClears.All(n=>n>0));
        Console.WriteLine("Days E0 to E10: "+string.Join(", ",days));
        Console.WriteLine($"2C+2T {(specialist?"Strength":"rotating")}: E3 day {days[3]}, E6 day {days[6]}, C40 day {forty}, C50 day {fifty}, E9 day {days[9]}, E10 day {days[10]}, {xp} campaign XP");
    }
    public static void Main(string[] args){
        CultureInfo.CurrentCulture=CultureInfo.InvariantCulture;
        temp=args[0];
        var preview=PetCampaignTrial.Preview();
        Check(preview.CanCampaign && preview.Data.Stage==4 && preview.Data.Album.Count==5);
        Check(PetLifeModel.FirstCampaignLength==10 && PetLifeModel.CampaignLength==50);
        for(int level=1;level<=110;level++){
            long xp=PetLifeModel.FloorXP(level);
            Check(PetLifeModel.LevelForXP(xp)==level && (level==1 || PetLifeModel.LevelForXP(xp-1)==level-1));
        }
        Check(PetLifeModel.FloorXP(3)==30 && PetLifeModel.FloorXP(86)==18850 && PetLifeModel.FloorXP(96)==32050);
        for(int i=0;i<PetLifeModel.CampaignLength;i++){
            Check(preview.Unlocked(1,i) && preview.Clears(1,i)==0);
            Check(preview.CampaignXP(i)==First[i]);
            Check(First[i]%3==0 && (i==0 || 100*First[i]>=115*First[i-1]));
            Check(PetCampaignTrial.ExtraSpeed(i,2)==0);
            Check(PetCampaignTrial.ExtraSpeed(i,14)==(i>=3?.025f:0));
            Check(PetCampaignTrial.ExtraSpeed(i,26)==(i>=3?.05f:0));
            Check(PetCampaignTrial.ExtraSpeed(i,long.MaxValue)==(i>=29?.18f:i>=3?.05f:0));
            var novice=new PetCampaignTrial.Training(i,26,26,26);
            Check(novice.ExtraAir==0 && novice.GateLead(5)==0 && !novice.CanShatter(10));
            var expert=new PetCampaignTrial.Training(i,long.MaxValue,long.MaxValue,long.MaxValue);
            if(i<29){
                Check(expert.ExtraAir==0 && expert.GateLead(5)==0 && !expert.CanShatter(10));
            }else{
                var mid=new PetCampaignTrial.Training(i,93,93,93);
                Check(PetCampaignTrial.ExtraSpeed(i,93)>.11f && PetCampaignTrial.ExtraSpeed(i,93)<.12f);
                Check(PetCampaignTrial.ExtraSpeed(i,160)==PetCampaignTrial.ExtraSpeed(i,long.MaxValue));
                Check(mid.ExtraAir==1.5f && expert.ExtraAir==3);
                Check(!mid.CanShatter(2.6f) && mid.CanShatter(3.1f));
                Check(expert.CanShatter(2.6f) && !expert.CanShatter(2));
                Check(mid.GateLead(1)==.03f && expert.GateLead(-1)==-.06f && expert.GateLead(0)==0);
                Check(expert.GateLead(10)==.14f && expert.GateLead(-10)==-.14f);
            }
        }
        for(int i=0;i<5;i++)Check(preview.AgilityUnlocked(i,0));
        Check(PetCampaignTrial.ExtraSpeed(-1,long.MaxValue)==0);
        Check(PetCampaignTrial.ExtraSpeed(PetLifeModel.CampaignLength,long.MaxValue)==0);
        foreach(bool first in new[]{false,true})for(int i=0;i<4;i++)new PetCampaign().Start(i,first);
        Check(!PetLifeModel.FreeLayout(9) && !PetLifeModel.FreeLayout(PetLifeModel.CampaignLength));
        for(int i=10;i<PetLifeModel.CampaignLength;i++)new PetCampaign("free-seals-"+i).FreeTicket(i);
        new PetCampaign("old-reef").ReefSave();
        new PetCampaign("reef-intro").ReefOpening();
        new PetCampaign("safety").Safety();
        new PetCampaign("flood").FloodedChapter();
        new PetCampaign("booster15").BoosterUpgrade();
        new PetCampaign("foundry").Foundry();
        new PetCampaign("expanded").ExpandedRoster();
        for(int step=1;step<=7;step++)new PetCampaign("v14"+step).V14Opening(step);
        foreach(bool won in new[]{true,false})new PetCampaign("ticket14"+won).V14Ticket(won);
        new PetCampaign("games").Games();
        for(int step=1;step<=8;step++)new PetCampaign("old"+step).OldOpening(step);
        new PetCampaign("free").OldFreePlay();
        foreach(bool won in new[]{false,true})new PetCampaign("run"+won).OldRun(won);
        for(int i=7;i<PetLifeModel.FirstCampaignLength;i++)
            foreach(bool won in new[]{false,true})new PetCampaign("pads"+i+won).PadTicket(i,won);
        foreach(bool specialist in new[]{false,true})new PetCampaign("growth"+specialist).Schedule(specialist);
        Console.WriteLine($"PetCampaign: {checks} checks passed");
    }
}
