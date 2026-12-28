using System;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using AlienPet.Abyss;

// Run with Tools/Tests/PetLife.sh. Only the test's own temporary saves are touched.
static class PetLifeChecks
{
    const int Hour=3600, Day=Hour*24;
    static long clock;
    static string folder;
    static int checks;
    static void Check(bool ok,[CallerLineNumber] int line=0){
        if(!ok)throw new Exception("Check failed at PetLife.cs line "+line+", test clock "+clock);
        checks++;
    }
    static PetLifeModel New(string dir=null,bool guided=false){
        clock=1_000_000;
        var m=new PetLifeModel(dir,()=>clock,"0123456789abcdef0123456789abcdef");
        Check(!m.CanTrain && !m.Feed(0) && m.Data.Age==0 && !m.Data.Intro);
        m.Data.Age=4;
        if(guided)Check(PetArchiveFixture.StartPriorHousehold(m));
        else {m.Data.Intro=true;Check(m.Save());}
        return m;
    }
    static PetLifeModel Reload(string dir){
        var m=new PetLifeModel(dir,()=>clock);
        Check(m.Error==null && m.Data.Age==4 && m.Data.Seed=="0123456789abcdef0123456789abcdef" && m.Data.Intro);
        return m;
    }
    static void Time(PetLifeModel m,long secs){clock+=secs;m.Tick();}
    static void Bath(PetLifeModel m){
        Check(!m.Wash(1,0) && !m.Wash(0,3));
        for(int i=0;i<3;i++)for(int j=0;j<(i==2?2:3);j++)
            Check(m.Wash(i,j,true) && !m.Wash(i,j));
        Check(m.Data.Need[1]==100);
    }
    static void Care(PetLifeModel m){
        var p=m.Data;
        // A nap takes real simulated time. Resolve it before topping up the
        // other needs, which keep decaying while the pet sleeps.
        if(p.Need[2]+m.SunLeft<75){
            Check(m.Sleep());
            Time(m,m.Remaining);
            Check(!p.Sleeping && p.Need[2]==100);
        }
        if(p.Need[2]<75)Check(m.CanSun && m.Sunbathe(12));
        Check(p.Need[2]>=75);
        while(p.Need[0]<75)Check(m.Feed(0));
        if(p.Need[1]<75)Bath(m);
        while(p.Need[3]<75)Check(m.Play(0,true));
    }
    static void Clear(PetLifeModel m,int skill){
        Check(skill==1 && m.Data.Stage>=1 ? m.BeginArcade(1,0) : m.Begin(skill));
        string id=m.Data.Run.Id;
        Check(m.Win(id) && m.Reward(-1,id) && !m.Reward(-1,id));
    }
    static void Hatch(PetLifeModel m){
        Check(m.Data.Level==1 && !m.CanTrain && !m.Unlocked(0,0));
        // Existing free-play fixture. Current onboarding is tested in Opening.
        m.Data.XP=24;
        Check(m.Feed(0,true) && m.Data.Level==2 && m.CanTrain);
        Bath(m);
        Check(m.Play(0,true) && m.Data.XP==30 && m.Data.Level==3);
        Check(m.Data.Need.SequenceEqual(new double[]{80,100,90,85}));
        Check(m.Data.Care.SequenceEqual(new long[]{0,0,1,0,1,0,1,0}));
        Check(!m.Ready && !m.Evolve() && m.Data.Reserved==0);
        Clear(m,2);
        Check(m.Data.Need.SequenceEqual(new double[]{76,97,84,85}));
        Check(m.Ready && m.Data.Drops==5 && m.Data.Reserved==3 && m.Data.Crystals==1);
    }
    static void ExtraMeals(){
        string dir=Path.Combine(folder,"extra-meals");
        var m=New(dir);
        m.Data.XP=30;m.Data.Drops=7;m.Data.Reserved=5;m.Data.Need[0]=88;
        Check(m.Feed(0) && m.PendingGain[0]==12 && !m.FullRefusal && m.Data.ExtraMeals==0);
        Check(m.Feed(1) && m.Data.ExtraMeals==1 && m.Data.Drops==5 && m.PendingGain[0]==12);
        Check(!m.Feed(1) && m.Data.ExtraMeals==1 && m.Feed(0));
        m=Reload(dir);
        Check(m.PendingGain[0]==0 && m.Data.ExtraMeals==2 && m.Feed(0) && m.FullRefusal);
        m=Reload(dir);
        Check(m.FullRefusal && !m.Feed(0) && !m.Feed(1,false,true));
        Check(m.Data.Drops==5 && m.Data.Need[0]==100 && m.Data.Credit[0]==12 &&
              m.Data.XP==30 && m.Data.Care.Sum()==1 && m.PendingGain[0]==0);
        Time(m,4*Hour);
        Check(!m.BellyFull && !m.FullRefusal && m.Feed(0) && m.Data.ExtraMeals==0);
        Check(m.BellyFull && !m.FullRefusal && m.Feed(0) && m.Data.ExtraMeals==1);
        var cared=New();
        cared.Data.Need[1]=63;cared.Data.Need[3]=96;
        Bath(cared);
        Check(cared.PendingGain[1]==37 && cared.Play(0) && cared.PendingGain[3]==4);
        Check(cared.Play(0) && cared.PendingGain[3]==4);
    }
    static void FirstSession(){
        var m=New(); Hatch(m);
        m.Data.Dye=3;
        Check(m.Evolve() && !m.Evolve());
        var p=m.Data;
        Check(p.Drops==2 && p.Crystals==0 && p.Reserved==0 && p.Stage==1 && p.Wins==0);
        Check(p.Dye==0 && p.PreviousDye==3 && p.Album[1].Dye==0);
        Check(p.Care.Sum()==0 && p.Album[1].Care.Sum()==3 && p.Album[1].Stats.Sum()==5);
        Check(p.Album[1].Skill==2 && p.Album[1].Toy==0 && p.Favorite==0);
        Check(p.Level==3 && m.Feed(1) && p.Drops==0 && p.Need[0]==100);
        Check(!m.Feed(1) && p.Drops==0 && !m.Feed(-1) && !m.Feed(6));
        for(int i=0;i<6;i++)Check(m.Play(0));
        Check(p.ToyPlays[0]==3 && p.Care[3]==2 && p.Album[1].ToyPlays[0]==1);
        Time(m,1800);
        Check(m.Play(0) && p.ToyPlays[0]==4 && p.Care[3]==3);
        Check(!m.BuyToy(2) && !m.Play(2));
        p.XP=PetLifeModel.FloorXP(77);p.Drops=15;p.Reserved=12;
        Check(!m.BuyToy(2) && m.BuyToy(2,true) && !m.BuyToy(2) && m.Play(2));
        Check(p.Drops==7 && p.Reserved==7);
        p.Need[0]=0;
        Check(!m.Feed(1) && m.Feed(1,false,true) && p.Drops==5 && p.Reserved==5);
        Check(!m.Feed(2) && m.Feed(0) && p.Drops==5 && p.Need[0]==85);
        Check(p.Toys[3]==1 && p.Toys[8]==0);
    }
    // Model a possible session, not a measurement of human play time.
    // The only clock manipulation is elapsed time. The model earns every
    // point and pays every fee through its regular public actions.
    static void Graduate(PetLifeModel m,bool timed=false){
        for(int i=0;i<3;i++){
            if(timed)Time(m,45);
            Check(m.CompleteGlassRoom(i));
        }
        Check(m.NoticeHunger() && m.Data.XP==24 && m.Total==0);
        if(timed)Time(m,35);
        Check(m.Feed(0));
        if(timed)Time(m,45);
        Bath(m);
        if(timed)Time(m,30);
        Check(m.Play(0,true) && m.Ready && m.Data.XP==30);
        Check(m.Data.Need.SequenceEqual(new double[]{79,100,84,85}));
    }
    static void Pass(PetLifeModel m,int lesson){
        long xp=m.Data.XP;int award=m.CampaignXP(lesson);
        Check(award>0 && m.Begin(1,lesson) && m.Win() && m.Reward());
        Check(m.Data.XP==xp+award && m.LastTrainingUnits==0);
    }
    static void Opening(){
        const int meet=25;
        int cases=0;
        long first=0,second=0;
        for(int skill=0;skill<4;skill++)for(int bonus=-1;bonus<4;bonus++){
            if(bonus==skill)continue;
            string dir=bonus<0?Path.Combine(folder,"opening-"+skill):null;
            var m=New(dir,true);
            long start=clock-meet;
            Check(m.Goal.Level==3 && m.Goal.Fresh==1 && m.Goal.Min==0);
            Check(!m.Play(1) && !m.Play(3));
            Graduate(m,true);
            Time(m,20);Check(m.Evolve() && !m.Evolve());
            Time(m,10);first=clock-start;Check(first<=300);
            if(dir!=null)m=Reload(dir);
            Check(m.Data.Stage==1 && m.Data.Album.Count==2 && m.Data.Wins==0);
            Check(m.Data.Drops==2 && m.Data.Crystals==0 && m.Goal.XP==50);
            Check(m.Goal.Level==3 && m.Goal.Fresh==4 && m.Goal.Min==1);
            Check(m.Data.Toys[1]==1 && m.Play(1) && !m.BuyToy(1) && !m.Play(3));
            Check(m.Data.ToyPlays[1]==1 && m.Data.Drops==2);
            Time(m,46);
            Check(m.BeginArcade(skill,0));
            string id=m.Data.Run.Id;
            Time(m,72);Check(m.Win(id) && !m.Evolve());
            if(dir!=null)m=Reload(dir);
            Check(m.Reward(bonus,id) && !m.Reward(bonus,id));
            Check(m.Data.Wins==2 && m.Data.Need.Min()>=60 && !m.Ready && !m.Evolve());
            Time(m,72);Pass(m,3);
            Check(m.Data.Wins==2 && m.Data.Drops==12 && m.Data.Reserved==6 && m.Data.Crystals==2);
            Check(m.Data.Need.SequenceEqual(new double[]{71,94,72,100}) && !m.Ready);
            for(int k=0;k<2;k++){
                Time(m,72);
                Check(!m.Evolve() && m.BeginArcade(skill,0) && m.Win() && m.Reward(bonus));
            }
            Check(m.Ready && m.Data.Wins==4 && m.Total==25 && m.Data.Drops==22);
            Time(m,28);
            for(int i=1;i<=12;i++){
                Time(m,1);
                Check(m.Sunbathe(1)==(i==12) && m.Ready);
            }
            Check(m.Data.Level==3 && m.Data.Need[2]==90 && m.SunLeft==0);
            Time(m,20);Check(m.Evolve() && !m.Evolve());
            Time(m,10);second=clock-start;Check(second>600 && second<=840);
            if(dir!=null)m=Reload(dir);
            var p=m.Data;
            Check(p.Stage==2 && p.Album.Count==3 && p.Album[2].Care[0]==30 && p.Album[2].Toy==1);
            Check(m.Dna.SpeciesSkill==skill);
            Check(!p.LegacyLadder && p.Drops==10 && p.Crystals==0 && p.Reserved==0 && p.Wins==0);
            Check(p.Toys[1]==1 && p.Toys[3]==1 && m.Play(3) && !m.BuyToy(3));
            Check(p.ToyPlays[3]==1 && p.Drops==10 && !m.Play(2));
            for(int other=0;other<4;other++){
                Check(m.ArcadeUnlocked(other,1)==(other==skill));
                if(other!=skill)Check(!m.BeginArcade(other,1));
            }
            Check(m.Goal.Level==6 && m.Goal.Fresh==7 && !m.Ready && !m.ArcadeUnlocked(skill,2));
            if(dir!=null){
                Check(m.BeginArcade(skill,1));
                id=p.Run.Id;
                m=Reload(dir);
                Check(m.Data.Level==3 && m.Data.Run.Id==id && m.BeginArcade(skill,1));
                Check(m.Data.Need[2]==84 && m.Win(id));
                m=Reload(dir);
                Check(m.Data.Run.Won && m.Reward(-1,id) && !m.Reward(-1,id));
                m=Reload(dir);
                Check(m.ArcadeClears(skill,1)==1 && m.Total==40 && m.Data.Drops==25 &&
                    m.Data.Crystals==3 && m.Data.Wins==3 && m.Data.Need[2]==84);
            }
            cases++;
        }
        Console.WriteLine($"Opening: {cases} single-sport routes with default and fixed bonus. Model budget including meet and reveals: E1 {first}s, E2 {second}s.");
    }
    static void Timers(){
        var waiting=new PetLifeModel(null,()=>clock);
        clock+=5*Day;
        waiting.Data.Age=1;waiting.Data.Intro=true;
        Check(waiting.Save() && waiting.Data.Born==clock && waiting.Data.LastCare==clock);
        Time(waiting,600);
        Check(waiting.Data.Need[0]==45 && waiting.Data.Recovery==0);
        var m=New(); var p=m.Data;
        Time(m,600); Check(p.Need[2]==90);
        Time(m,Hour);
        Check(p.Need.SequenceEqual(new double[]{42,43.5,89,43}));
        Time(m,-60); Time(m,60);
        Check(p.Need.SequenceEqual(new double[]{42,43.5,89,43}));
        Check(m.CanSun && p.Need[2]==89 && p.Care[0]==0 && p.Sun==0);
        p.Need[2]=0;
        Check(!m.Sunbathe(float.NaN) && !m.Sunbathe(float.PositiveInfinity));
        Check(!m.Sunbathe(11.8f) && m.Sunbathe(.2f) && p.Need[2]==30 && p.Care[0]==30);
        p.Need[2]=0;
        Check(m.Sleep() && m.Remaining==30 && !m.Feed(0) && !m.Sunbathe(12) && !m.Play(0));
        long id=p.SleepId;
        Time(m,m.Remaining-1);
        Check(m.Remaining==1 && m.Wake() && p.Need[2]==0 && !p.Sleeping && p.PetDay==1 && m.SunLeft==0);
        Check(m.Sleep() && p.SleepId!=id);
        Time(m,m.Remaining+1800);
        Check(!p.Sleeping && p.Need[2]==99.5 && p.Care[1]==100 && !m.Wake());
        m.Tick(); Check(p.Need[2]==99.5 && p.Care[1]==100);
        m=New(); p=m.Data;
        // All eight care awards must share the same timestamp in this test.
        p.Need[2]=40;
        Check(m.Sleep());Time(m,m.Remaining);
        for(int j=0;j<7;j++){Array.Clear(p.Need,0,4);p.Need[2]=100;Care(m);}
        Check(p.XP==16 && p.Credit.All(v=>v>=0 && v<30));
        Time(m,Day-1);Care(m);Check(p.XP==16);
        Time(m,1);Array.Clear(p.Need,0,4);Care(m);
        Check(p.XP==32);
    }
    static void SunBudget(){
        string dir=Path.Combine(folder,"daily-sun");
        var m=New(dir);
        m.Data.Need[2]=100;
        Check(m.SunLeft==30 && !m.CanSun && !m.Sunbathe(12));
        Time(m,60);
        m.Data.Need[2]=79.25;
        Check(m.CanSun && !m.Sunbathe(3));
        Time(m,60);
        m=Reload(dir);
        Check(m.SunLeft==30 && m.Data.Sun==3);
        string block=Path.Combine(dir,"coghe-life-"+((m.Data.Revision+1)&1)+".sav.tmp");
        Directory.CreateDirectory(block);
        Check(!m.Sunbathe(9) && m.Error!=null && m.SunLeft==30 && m.Data.Sun==3 && m.Data.Need[2]==79.25);
        Directory.Delete(block);
        Check(m.PendingGain[2]==0);
        Check(m.Sunbathe(9) && m.SunLeft==0 && m.Data.Need[2]==100 && !m.CanSun);
        Check(m.PendingGain[2]==20.75);
        m=Reload(dir);
        Check(m.Data.XP==0 && m.Data.SunCredit==20.75 && m.Data.Credit[2]==20.75 && m.Data.Care[0]==21);
        Check(!m.Sunbathe(999) && m.Data.Sun==0 && m.SunLeft==0);
        Time(m,-5);
        m=Reload(dir);
        Check(m.SunLeft==0 && !m.Sunbathe(12));
        Time(m,Day+5);
        Check(m.Data.PetDay==1 && m.Data.Need[2]<80 && m.SunLeft==0 && !m.Sunbathe(12));
        Check(m.Sleep() && m.Remaining==30);
        clock+=m.Remaining;
        m=Reload(dir);
        Check(m.Data.PetDay==2 && m.Data.Need[2]==100 && !m.CanSun && m.SunLeft==30);
        while(m.Data.Need[0]<90)Check(m.Feed(0));
        Bath(m); Check(m.Play(0));
        for(int i=0;i<16;i++)Clear(m,i%4);
        Check(m.Data.Need[2]==4 && m.Data.Need[0]>=25 && !m.CanTrain && !m.Begin(0));
        Check(m.CanSun && m.Sunbathe(12) && m.CanTrain);
        m=Reload(dir);
        Check(m.SunLeft==0 && m.Data.Need[2]==34 && m.Data.SunCredit==50.75 && !m.Sunbathe(12));
        Console.WriteLine("Sun budget passed: actual gains, reload, failed write, completed sleep, 16 wins and 24 h boundary.");
    }
    static void CareGuidance(){
        string dir=Path.Combine(folder,"care-progress");
        var m=New(dir);
        var p=m.Data;
        long revision=p.Revision;
        for(int need=0;need<4;need++){
            var hint=m.CareProgress(need);
            Check(hint.ToNext==30 && hint.WaitSeconds==0 && hint.AwardsLeft==2);
            Check(hint.EarnNow==(need!=2));
        }
        Check(p.Revision==revision && p.XP==0 && m.NextLevelXP==10);
        // Stagger the two rewards. Once both slots are used, keep the real
        // care gain and fractional credit but don't promise more XP.
        p.Need[0]=70;
        Check(m.Feed(0) && p.XP==2 && m.NextLevelXP==10);
        Check(m.CareProgress(0).AwardsLeft==1 && !m.CareProgress(0).EarnNow);
        Time(m,60);
        p.Need[0]=70;
        Check(m.Feed(0) && p.XP==4 && m.CareProgress(0).WaitSeconds==Day-60);
        p.Need[0]=65;
        Check(!m.CareProgress(0).EarnNow && m.CareProgress(0).AwardsLeft==0);
        Check(m.Feed(0) && p.XP==4 && p.Need[0]==100 && m.CareProgress(0).ToNext==25);
        Check(m.CareProgress(1).AwardsLeft==2);
        Time(m,Day-61);
        m=Reload(dir);p=m.Data;
        Check(m.CareProgress(0).WaitSeconds==1 && !m.CareProgress(0).EarnNow);
        Time(m,1);
        Check(m.CareProgress(0).WaitSeconds==0 && m.CareProgress(0).AwardsLeft==1);
        Check(m.CareProgress(0).EarnNow && m.Feed(0) && p.XP==6 && m.NextLevelXP==10);
        Check(m.CareProgress(0).ToNext==20 && m.CareProgress(0).WaitSeconds==60);
        Time(m,60);
        Check(m.CareProgress(0).EarnNow && m.Feed(0) && p.XP==8);
        Check(m.CareProgress(0).WaitSeconds==Day-60);

        // Small restores count only the actual gain. A full need should
        // never prompt a player to repeat care for an impossible reward.
        m=New();p=m.Data;
        p.Need[1]=98.25;
        Bath(m);
        Check(p.XP==0 && m.CareProgress(1).ToNext==29 && !m.CareProgress(1).EarnNow);
        p.Need[1]=71.76;
        Check(!m.CareProgress(1).EarnNow);
        p.Need[1]=71.75;
        Check(m.CareProgress(1).EarnNow);
        Bath(m);
        Check(p.XP==2 && m.CareProgress(1).ToNext==30);
        p.Credit[0]=29.9;p.Need[0]=90;
        Check(!m.CareProgress(0).EarnNow && m.CareProgress(0).ToNext==1 && m.Feed(0) && p.Credit[0]==29.9 && p.XP==2);
        p.Need[0]=89.99;
        Check(m.CareProgress(0).EarnNow && m.Feed(0) && p.XP==4);
        p.Need[2]=70.01;
        Check(!m.CareProgress(2).EarnNow);
        p.Need[2]=70;
        Check(m.CareProgress(2).EarnNow && m.Sunbathe(12));
        Check(m.CareProgress(2).ToNext==30 && !m.CareProgress(2).EarnNow && p.XP==6);
        p.Need[2]=80;
        Check(!m.Sunbathe(12) && !m.CareProgress(2).EarnNow);
        Check(m.Sleep() && !m.CareProgress(3).EarnNow);
        Time(m,m.Remaining);
        // Inside the initial grace period the nap restores exactly 20.
        Check(m.CareProgress(3).EarnNow && m.CareProgress(2).ToNext==10);
        Check(m.Begin(1) && !m.CareProgress(3).EarnNow && m.Abandon());
        Check(m.Play(0) && p.XP==8);
    }
    static void Recovery(bool late){
        string dir=Path.Combine(folder,late?"late":"return");
        var m=New(dir); Care(m);
        Time(m,3*Day-1); Check(m.Data.Recovery==0);
        Time(m,1); Check(m.Data.Recovery==1 && !m.CanTrain && !m.Begin(1));
        Check(!m.Sleep() && !m.Play(0) && !m.Wash(0,0) && !m.Sunbathe(12));
        Check(m.Feed(0) && !m.Sleep() && m.Feed(0) && !m.Sleep());
        Check(m.Soothe() && m.Sleep() && m.Remaining==Hour && !m.Wake() && !m.Sleep());
        Check(!m.CanSkipSleep && !m.SkipSleepForTest(m.Data.SleepId));
        Time(m,Hour-1);m=Reload(dir);
        Check(m.Data.Recovery==2 && m.Remaining==1 && !m.Play(0));
        clock+=late?7*Day+1:1;
        m=Reload(dir);
        Check(m.Data.Recovery==3 && !m.CanTrain && !m.Wake());
        Check(m.Data.Need[2]==(late?0:100));
        Check(m.Play(0) && !m.CanTrain);
        m=Reload(dir);
        Check(m.Data.Recovery==3 && m.Data.Played && !m.Data.Washed);
        // Reload the second visit mid-wash and after every section. No owner
        // should lose a completed region or collect its XP a second time.
        for(int step=0;step<3;step++)for(int part=0;part<(step==2?2:3);part++){
            Check(m.Wash(step,part,true));
            long xp=m.Data.XP;
            m=Reload(dir);
            Check(m.Data.XP==xp && !m.Wash(step,part,true) && !m.CanTrain);
        }
        Check(m.Data.Recovery==3 && m.Data.Washed && m.Data.Played);
        while(m.Data.Need[3]<60)Check(m.Soothe());
        while(m.Data.Need[0]<60)Check(m.Feed(0));
        if(late){
            Check(m.Soothe()); // leave room for joy decay
            Check(m.Sunbathe(12) && !m.Sunbathe(12));
            Check(m.Data.Need[2]==30 && !m.CanTrain && m.Sleep() && !m.CanSkipSleep);
            Time(m,m.Remaining-1);
            m=Reload(dir);
            Check(m.Data.Sleeping && m.Remaining==1 && !m.CanTrain && m.Data.Washed && m.Data.Played);
            clock++;
            m=Reload(dir);
            Check(m.Data.Need[2]==100 && m.SunLeft==30 && !m.Data.Sleeping);
        }
        Check(m.CanTrain && m.Data.Recovery==0 && m.Data.Need.Min()>=60);
        Check(m.Data.ToyPlays[0]==1 && !m.Data.Soothed && !m.Data.Played && !m.Data.Washed);
        m=Reload(dir);Check(m.CanTrain && m.Data.Recovery==0);
    }
    static void Training(){
        string dir=Path.Combine(folder,"runs");
        var m=New(dir);Care(m);var p=m.Data;
        p.Need[0]=24;Check(!m.Begin(1));
        p.Need[0]=25;p.Need[2]=5;Check(!m.CanTrain);
        p.Need[2]=6;p.Need[1]=1;Check(m.Begin(1));
        var id=p.Run.Id;
        Check(!m.Feed(0) && !m.Play(0) && !m.Sleep() && !m.Begin(2) && !m.Begin(1,1));
        Check(!m.Reward(-1,id) && !m.Win("old") && !m.Refund("old"));
        m=Reload(dir);
        Check(m.Begin(1) && m.Data.Run.Id==id && m.Data.Need.SequenceEqual(new double[]{21,0,0,85}));
        Check(m.Data.Run.EnergyCost==6 && m.Refund(id) && !m.Refund(id) && m.Data.Need.SequenceEqual(new double[]{25,1,6,85}));
        Check(m.Begin(1) && !m.Win(id) && m.Abandon() && !m.Abandon());
        Check(m.Total==0 && !m.CanTrain && !m.Cleared(1,0));
        Care(m);Check(m.Begin(2));
        id=m.Data.Run.Id;
        Check(m.Win(id) && !m.Abandon(id) && !m.Refund(id) && !m.Win(id));
        m=Reload(dir);
        Check(m.Data.Run.Won && !m.Begin(2) && !m.Reward(2) && !m.Reward(4));
        Check(m.Reward(1,id) && !m.Reward(1,id));
        m=Reload(dir);
        Check(m.Total==5 && m.Data.Stats[2]==4 && m.Data.Stats[1]==1 && m.Cleared(2,0));
        Check(m.Data.Drops==5 && m.Data.Reserved==3 && m.Data.Crystals==1 && m.Data.Wins==1);
        Check(m.Data.Run==null && !m.Reward() && !m.Refund());
    }
    static PetLifeModel RaiseToE2(string dir){
        var m=New(dir,true);Graduate(m);
        Check(m.Data.XP==30 && m.TrainingXPLeft==0 && m.Evolve());
        Clear(m,0);Pass(m,3);
        Check(m.Data.XP==51 && m.LastTrainingXP==0 && m.Sunbathe(12) && !m.Ready);
        Clear(m,2);Clear(m,3);
        Check(m.Evolve());
        m=Reload(dir);
        Check(m.Data.Stage==2 && m.Data.XP==51 && m.TrainingXPLeft==4 && m.TrainingXPWait==0);
        Check(m.SunLeft==0 && m.Data.SunCredit==0); // a molt only resets pigment history
        return m;
    }
    static void TrainingAwards(){
        string dir=Path.Combine(folder,"training-awards");
        var m=RaiseToE2(dir);
        Check(m.Begin(0) && m.Refund() && m.TrainingXPLeft==4);
        Check(m.Begin(0));
        string id=m.Data.Run.Id;
        Check(m.Begin(0) && m.Data.Need[2]==82 && m.Win(id));
        m=Reload(dir);
        Check(!m.Reward(0,id) && !m.Reward(-1,"different") && m.Data.XP==51);
        string block=Path.Combine(dir,"coghe-life-"+((m.Data.Revision+1)&1)+".sav.tmp");
        Directory.CreateDirectory(block);
        Check(!m.Reward(-1,id) && m.Error!=null && m.TrainingXPLeft==4 && m.LastTrainingXP==0);
        Check(m.Data.Run.Won && m.Data.XP==51 && m.Data.Drops==10 && m.Total==25);
        Directory.Delete(block);
        Check(m.Reward(-1,id) && m.LastTrainingXP==2 && !m.Reward(-1,id));
        m=Reload(dir);
        Check(m.Data.XP==53 && m.TrainingXPLeft==3 && m.Data.Drops==25 && m.Total==40);
        for(int i=1;i<=3;i++){
            Time(m,60);
            Clear(m,i);
            Check(m.Data.XP==53+2*i && m.TrainingXPLeft==3-i);
        }
        Check(m.TrainingXPWait==Day-180);
        Check(m.Begin(0) && m.UseOriginal() && m.Win() && m.Reward());
        Check(m.LastTrainingXP==0 && m.Data.XP==59 && m.Data.Drops==45 && m.Data.Crystals==7 && m.Total==60);
        Check(m.Begin(0) && m.Abandon() && m.Data.XP==59 && m.TrainingXPLeft==0);
        Time(m,Day-m.SleepSeconds-181);
        Check(m.Sleep());clock+=m.Remaining;
        m=Reload(dir);
        Check(m.TrainingXPWait==1 && m.TrainingXPLeft==0);
        Care(m);
        long xp=m.Data.XP;
        Check(m.Begin(0) && m.Win() && m.TrainingXPLeft==0);
        clock++; // award time, not Begin or Win, owns this slot
        Check(m.Reward() && m.LastTrainingXP==2 && m.Data.XP==xp+2);
        Check(m.TrainingXPLeft==0 && m.TrainingXPWait==60);
        Time(m,-30);
        Check(m.TrainingXPWait==60);
        Time(m,89);
        Clear(m,1);
        Check(m.LastTrainingXP==0 && m.Data.XP==xp+2 && m.TrainingXPWait==1);
        Time(m,1);
        Check(m.TrainingXPLeft==1 && m.TrainingXPWait==0);
        Pass(m,4);Care(m);
        m.Data.XP=m.Goal.XP;
        Check(m.Evolve() && m.TrainingXPLeft==1);
        m=Reload(dir);
        Check(m.Data.Stage==3 && m.TrainingXPLeft==1);
        m.Data.XP=PetLifeModel.FloorXP(18)-2; // A drill unlocks the free toy.
        Check(m.Data.Toys[5]==0);
        Clear(m,2);
        Check(m.Data.XP==PetLifeModel.FloorXP(18) && m.Data.Level==18 && m.Data.Toys[5]==1 && m.Data.Toys[4]==0 && m.TrainingXPWait==60);
        Console.WriteLine("Training XP passed: grant on claim, duplicate and failed writes, staggered 24 h expiry, level-up and molt.");
    }
    static void Lessons(){
        var m=New(); m.Data.XP=PetLifeModel.FloorXP(77);
        Check(!m.Unlocked(1,1) && !m.Unlocked(4,0) && !m.Unlocked(1,-1) && !m.Unlocked(0,7));
        for(int s=0;s<4;s++)for(int l=0;l<(s==1?PetLifeModel.CampaignLength:7);l++){
            if(s==1)m.Data.CampaignAccess|=1L<<l; // old rights, one room at a time
            Care(m);Check(m.Unlocked(s,l) && !m.Cleared(s,l));
            for(int next=l+1;next<(s==1?PetLifeModel.CampaignLength:7);next++){
                Check(m.MissingLesson(s,next)==l && !m.Unlocked(s,next) && !m.Begin(s,next));
            }
            Check(m.Begin(s,l) && m.Win());
            var r=m.Data.Run;
            if(r.Paired)Check(!m.Reward((r.Bonus+1)%4));
            Check(m.Reward() && m.Cleared(s,l));
        }
        Check(m.Data.Lessons==int.MaxValue && m.Total==105);
        // Old saves could take a side route. Keep replay rights and the paid run.
        var old=New();old.Data.XP=PetLifeModel.FloorXP(77);Care(old);
        old.Data.Lessons=1<<PetLifeModel.LessonIndex(2,4);
        Check(old.Unlocked(2,4)&&!old.Unlocked(2,5)&&old.MissingLesson(2,5)==0);
        Check(old.Begin(2,4));old.Data.Lessons=0;
        Check(old.Unlocked(2,4)&&old.Begin(2,4)&&old.Win()&&old.Reward());
        Check(PetLifeModel.LessonLevel(1,7)==3 && m.CampaignMin(9)==30);
    }
    static void Ranks(){
        string dir=Path.Combine(folder,"ranks");
        var m=New(dir); m.Data.XP=PetLifeModel.FloorXP(77);m.Data.CampaignAccess=(1L<<PetLifeModel.CampaignLength)-1;
        for(int s=0;s<4;s++)for(int l=0;l<(s==1?PetLifeModel.CampaignLength:7);l++){
            Check(m.Clears(s,l)==0 && m.Begin(s,l));
            Check(!m.UseOriginal() && m.Abandon() && !m.Cleared(s,l));Care(m);
            for(int i=0;i<6;i++){
                Check(m.Rank(s,l)==Math.Min(4,i) && m.Clears(s,l)==i);
                Check(m.Begin(s,l));
                var id=m.Data.Run.Id;
                double energy=m.Data.Need[2];
                Check(m.Begin(s,l) && m.Data.Need[2]==energy);
                Check(m.Win(id) && m.Clears(s,l)==i && !m.UseOriginal());
                Check(m.Reward(-1,id) && !m.Reward(-1,id) && m.Clears(s,l)==i+1);
                Care(m);
            }
            Check(m.Begin(s,l) && m.UseOriginal() && !m.UseOriginal());
            m=Reload(dir);
            Check(m.Data.Run.Original && m.Win() && m.Reward() && m.Clears(s,l)==6);
            Care(m);
        }
        Check(m.Data.Lessons==int.MaxValue && m.Total==21*35);
        Check(m.Clears(1,PetLifeModel.CampaignLength)==0 && m.Clears(4,1)==0 && m.Clears(0,-1)==0);
        Check(m.Evolve() && m.Data.Clears.All(x=>x==6));
        m=Reload(dir);
        Check(m.Data.Clears.All(x=>x==6) && m.Data.Wins==0);
        Check(m.Begin(1,0));m.Data.Run.Lights=5;Check(m.Save());
        m=Reload(dir);
        Check(m.Data.Run.Lights==5 && m.UseOriginal() && m.Data.Run.Lights==0);
        PetArchiveFixture.KeepOriginalRooms(m.Data);
        WriteOldSave(dir,m.Data,1);
        var seed=m.Data.Seed;var points=m.Total;int coins=m.Data.Drops;
        m=Reload(dir);
        Check(m.Data.Stage==1&&m.Data.Seed==seed&&m.Data.Clears.All(x=>x==1));
        Check(m.Data.Run.Original && m.Total==points && m.Data.Drops==coins);
        Check(m.Win() && m.Reward() && m.Clears(1,0)==1);
        m=Reload(dir);Check(m.Data.Drops==coins+5 && m.Total==points+5);
    }
    // v4 adds the opening chapter after v3's ladder and v2's ranks.
    // Re-create the shorter, signed envelope, keeping its original revision.
    static int[] LegacyRecipe(int[] genes,int version){
        if(version>=8 || version>=5 && genes[0]<3)return genes;
        var legacy=genes.Take(version<5?Lineage.RecipeSize:Lineage.PetRecipeSize).ToArray();
        legacy[0]=version<5?1:2;
        return legacy;
    }
    static void WriteOldSave(string dir,PetState p,int version){
        string path=Path.Combine(dir,"coghe-life-"+(p.Revision&1)+".sav");
        // v5 retains the v1-4 page layout when writing pre-existing pages.
        // Downgrade new recipes to the unmodified legacy fields for the fixture.
        var savedGenes=p.Album.Select(page=>page.Genes).ToArray();
        foreach(var page in p.Album)page.Genes=LegacyRecipe(page.Genes,version);
        new PetArchive(dir).Write(p);
        for(int i=0;i<p.Album.Count;i++)p.Album[i].Genes=savedGenes[i];
        var saved=PetArchiveFixture.OldXP(File.ReadAllBytes(path),p,version);
        Check(BitConverter.ToInt32(saved,4)==16 && version>=1 && version<=8);
        Check(p.Ink.Empty && p.Album.All(page=>page.Ink.Empty));
        // v11: one empty marker for the live pet and each unpainted page.
        int trailer=11+2+5*PetArchiveFixture.LegacyRooms+1+p.Album.Count+197+(p.Run==null?0:5);
        // v9 appends the pet day, sleep start and active run's energy cost.
        int remove=trailer+sizeof(int)+sizeof(long)+(p.Run==null?0:sizeof(int));
        // v8 appends the elapsed care seconds and four need integrals.
        if(version<8)remove+=sizeof(long)+4*sizeof(double);
        // v7 appends 16 clear counts, 16 high scores, and an active run's track and score.
        if(version<7)remove+=32*sizeof(int)+(p.Run==null?0:5);
        // v6 appends four training timestamps, first sunlight timestamp and actual gain.
        if(version<6)remove+=5*sizeof(long)+sizeof(double);
        remove+=version>=4?0:version==3?1:2+(version==1?31*4+(p.Run==null?0:5):0);
        var old=saved.Take(saved.Length-remove).ToArray();
        BitConverter.GetBytes(version).CopyTo(old,4);
        using(var hash=System.Security.Cryptography.SHA256.Create())
            hash.ComputeHash(old,0,old.Length-32).CopyTo(old,old.Length-32);
        File.WriteAllBytes(path,old);
    }
    static void Migration(int format){
        string dir=Path.Combine(folder,"legacy-"+format);
        var m=New(dir);
        m.Data.XP=24;Care(m);Clear(m,0);Clear(m,3);
        m.Data.Reserved=6; // the old first gate reserved six of ten
        Check(m.Save());
        WriteOldSave(dir,m.Data,format);
        m=Reload(dir);
        Check(!m.Data.LegacyLadder && m.Data.Stage==0 && m.Goal.Fresh==1 && m.Goal.Drops==3);
        Check(m.Data.Reserved==3 && m.Data.Drops==10 && m.Data.Wins==2 && m.Ready);
        Check(m.At(0).Freeze().SequenceEqual(Lineage.Birth(m.Data.Seed).Freeze()));
        if(format==4){
            Check(m.Evolve());
            WriteOldSave(dir,m.Data,4);
            m=Reload(dir);
            var e1=m.Dna.Freeze();
            Check(m.Dna.Species==-1 && m.Dna.Hybrid==-1 && m.Dna.Mutation==0 && m.Dna.MemoryToy==-1);
            Check(e1.SequenceEqual(Lineage.Birth(m.Data.Seed).Grow(m.Data.Stats,m.Data.Album[1].Care).Freeze()));
            Care(m);Clear(m,0);Clear(m,0);Care(m);
            for(int k=0;k<4;k++){Care(m);Pass(m,k);}
            Care(m);
            Check(m.Evolve() && m.Dna.Species>=0);
            var e2=m.Dna.Freeze();
            m=Reload(dir);
            Check(m.Data.Stage==2 && m.At(1).Freeze().SequenceEqual(e1) && m.At(2).Freeze().SequenceEqual(e2));
            Console.WriteLine("v4 migrated: old pages byte-identical, E2 uses the new plan.");
            return;
        }
        if(format==3){
            Check(m.Data.Opening==0 && !m.Data.Guided && m.Evolve());
            Clear(m,0);
            Check(m.Begin(2,0));
            WriteOldSave(dir,m.Data,3);
            var v3=Reload(dir);
            Check(v3.Data.Run.Skill==2 && v3.Data.Stage==1 && v3.Data.Opening==0 && v3.Data.Wins==2);
            Console.WriteLine("v3 migrated: kept free play, E1 and active training.");
            return;
        }
        Check(m.Evolve());
        // Fixture only: reproduce the wallet and inventory of an E1 save
        // that had already paid six Drops and two crystals before the update.
        m.Data.Drops=4;m.Data.Crystals=0;m.Data.Toys[1]=0;
        Check(m.Save());
        WriteOldSave(dir,m.Data,format);
        m=Reload(dir);
        Check(!m.Data.LegacyLadder && m.Data.Stage==1 && m.Goal.Fresh==2 && m.Goal.Level==3);
        Check(m.Data.Toys[1]==1 && m.Data.Toys[3]==0 && m.Data.Drops==4 && m.Data.Crystals==0);
        string blocked=Path.Combine(dir,"coghe-life-"+((m.Data.Revision+1)&1)+".sav.tmp");
        Directory.CreateDirectory(blocked);
        Check(!m.Save() && m.Data.Stage==1 && m.Data.Toys[1]==1 && m.Data.Toys[3]==0 && m.Data.Drops==4);
        Directory.Delete(blocked);
        for(int n=0;n<8;n++){Care(m);Clear(m,(n+2)%4);}
        Care(m);
        for(int k=0;k<4;k++){Care(m);Pass(m,k);}
        Care(m);
        m.Data.XP=PetLifeModel.FloorXP(6);
        Check(m.Evolve());
        // Old E2 required another eight wins. Simulate one subsequent
        // training win and a replay which was interrupted during a launch.
        m.Data.Drops=20;m.Data.Crystals=0;m.Data.Toys[3]=0;
        // Reconstruct the prior single-unit reward and four room clears
        // without playing the newer triple-reward training system.
        m.Data.Drops+=5;m.Data.Stats[1]+=4;m.Data.Stats[0]++;
        m.Data.Crystals=m.Data.Wins=1;m.Data.Reserved=3;
        m.Data.Clears[PetLifeModel.LessonIndex(1,0)]=4;
        Care(m);m.Data.XP=PetLifeModel.FloorXP(6);
        Check(m.Begin(1,0));
        string id=m.Data.Run.Id;
        if(format==2)m.Data.Run.Lights=1;
        Check(m.Save());
        WriteOldSave(dir,m.Data,format);
        m=Reload(dir);
        Check(m.Data.Stage==2 && m.Data.LegacyLadder && m.Data.Toys[3]==1);
        Check(m.Data.Drops==25 && m.Data.Crystals==1 && m.Data.Wins==1 && m.Data.Reserved==3);
        Check(m.Data.Run.Id==id && m.Data.Run.Original==(format==1) && m.Data.Run.Lights==format-1);
        Check(m.Clears(1,0)==(format==1?1:4));
        Check(m.Win(id) && m.Reward(-1,id) && !m.Reward(-1,id));
        int[] level={11,17,25,34,44,56,70,86}, wins={25,45,70,100,142,194,260,358};
        int previous=10;
        for(int i=0;i<wins.Length;i++){
            m=Reload(dir);
            var g=m.Goal;
            int fresh=wins[i]-previous;
            Check(m.Data.LegacyLadder && m.Data.Stage==i+2 && g.Level==level[i] && g.XP==PetLifeModel.FloorXP(level[i]));
            Check(g.Fresh==fresh && g.Total==5*wins[i] && g.Min==wins[i]/4 &&
                g.Crystals==fresh && g.Drops==fresh*3);
            // Check the original transaction at each old threshold and
            // reload the migrated save before checking the next one.
            var p=m.Data;
            p.PetDay=PetLifeModel.DayForStage(i+3);
            p.XP=g.XP;p.Drops=g.Drops;p.Crystals=g.Crystals;p.Wins=g.Fresh;p.CampaignThisStage=true;
            for(int k=0;k<4;k++){p.Need[k]=100;p.Stats[k]=g.Total;}
            Check(m.Evolve() && p.Drops==0 && p.Crystals==0 && p.Wins==0 && !m.Evolve());
            previous=wins[i];
        }
        m=Reload(dir);
        Check(m.Data.LegacyLadder && m.Data.Stage==10 && m.Data.Album.Count==11 && !m.Ready);
        Console.WriteLine($"v{format} migrated: E0/E1 new prices, E2-E9 kept old goals, prices and pending run, E10 reachable.");
    }
    static void MigrationV5(){
        string dir=Path.Combine(folder,"legacy-5");
        var m=RaiseToE2(dir);
        var genes=LegacyRecipe(m.Dna.Freeze(),5);
        Check(m.Begin(0) && m.Win());
        string id=m.Data.Run.Id;
        WriteOldSave(dir,m.Data,5);
        m=Reload(dir);
        Check(m.Data.XP==50 && m.Data.Run.Won && m.Data.Run.Id==id && m.Dna.Freeze().SequenceEqual(genes));
        Check(m.SunLeft==30 && m.TrainingXPLeft==4 && m.Data.Album[2].Care[0]==28);
        Check(m.Reward(-1,id) && m.Data.XP==52 && m.Data.Credit[2]==28);
        Check(m.Sunbathe(12)); // Eighteen more energy crosses the old save's care threshold.
        m=Reload(dir);
        Check(m.Data.XP==54 && m.Data.Credit[2]==16 && !m.Reward(-1,id) && m.TrainingXPLeft==3 && m.SunLeft==0);
        Check(m.Dna.Freeze().SequenceEqual(genes) && m.Data.Drops==15 && m.Data.Crystals==1);
        Console.WriteLine("v5 migrated: frozen E2, unclaimed win, fresh allowances and v10 reload.");
    }
    static void MigrationV6(){
        string dir=Path.Combine(folder,"legacy-6");
        var m=RaiseToE2(dir);
        Clear(m,1);
        var genes=LegacyRecipe(m.Dna.Freeze(),6);
        var records=m.Data.Clears.ToArray();
        WriteOldSave(dir,m.Data,6);
        m=Reload(dir);
        Check(m.Data.Run==null && m.Data.XP==52 && m.TrainingXPLeft==3 && m.SunLeft==0);
        Check(m.Begin(1,0,true) && m.Data.Run.Original);
        string id=m.Data.Run.Id;
        WriteOldSave(dir,m.Data,6);
        m=Reload(dir);
        Check(!m.Data.Run.Arcade && m.Data.Run.Original && !m.BeginArcade(1,0));
        Check(m.Begin(1) && !m.Win(id,125) && m.Win(id) && m.Reward(-1,id));
        m=Reload(dir);
        Check(m.Data.ArcadeClears.All(x=>x==0) && m.Data.ArcadeBest.All(x=>x==0) && m.Data.Clears.SequenceEqual(records));
        Check(m.Data.XP==54 && m.TrainingXPLeft==2 && m.SunLeft==0 && m.Dna.Freeze().SequenceEqual(genes));
        Console.WriteLine("v6 migrated: kept the paid classic replay, XP window, sun quota, form and records.");
    }
    static void MigrationV8(){
        string dir=Path.Combine(folder,"legacy-8");
        var m=RaiseToE2(dir);
        var genes=m.Dna.Freeze();
        // A v8 player had already paid twelve energy. Carry the old cost
        // through a second save in v9, and only refund it once.
        m.Data.Need[2]=74;
        Time(m,60);
        Check(m.BeginArcade(1,0));
        var id=m.Data.Run.Id;
        m.Data.Need[2]=62;
        m.Data.SunUsed=40;
        WriteOldSave(dir,m.Data,8);
        m=Reload(dir);
        Check(m.Data.PetDay==2 && m.Data.CareSeconds==60 && m.Data.CareIntegral[2]==74*60);
        Check(m.Data.SunUsed==40 && m.SunLeft==0 && m.Dna.Freeze().SequenceEqual(genes));
        Check(m.Data.Run.Id==id && m.Data.Run.EnergyCost==12 && m.BeginArcade(1,0) && m.Save());
        m=Reload(dir);
        Check(m.Data.Need[2]==62 && m.Refund(id) && !m.Refund(id) && m.Data.Need[2]==74);
        Check(m.BeginArcade(1,0) && m.Data.Need[2]==68 && m.Data.Run.EnergyCost==6);
        m=Reload(dir);
        Check(m.Refund() && m.Data.Need[2]==74 && m.Data.PetDay==2 && m.SunLeft==0);

        // Existing one-hour sleep must keep its original deadline. Preserve
        // the old rolling sun allowance exactly on either side of 24 hours.
        foreach(int age in new[]{Day-1,Day}){
            dir=Path.Combine(folder,"v8-nap-"+age);
            m=New(dir);
            Time(m,2*Day);
            m.Data.SunStart=clock+1-age;
            m.Data.SunUsed=20;
            Check(m.Sleep());
            m.Data.SleepEnd=clock+Hour;
            WriteOldSave(dir,m.Data,8);
            clock+=60;
            m=Reload(dir);
            Check(m.Data.PetDay==3 && m.Remaining==Hour-60 && m.SleepSeconds==Hour);
            Check(m.SunLeft==(age==Day?30:0) && m.Save());
            clock+=Hour-60;
            m=Reload(dir);
            Check(m.Data.PetDay==4 && !m.Data.Sleeping && m.Data.Need[2]==100 && m.SunLeft==30);
        }
        Console.WriteLine("v8 migrated: form, integrals, old/new refunds, sun expiry, sleep deadline and pet day.");
    }
    static void ArcadeTransactions(){
        string dir=Path.Combine(folder,"arcade-save");
        var m=RaiseToE2(dir);
        var records=m.Data.Clears.ToArray();
        int lessons=m.Data.Lessons;
        void FailWrite(Func<bool> operation){
            string block=Path.Combine(dir,"coghe-life-"+((m.Data.Revision+1)&1)+".sav.tmp");
            Directory.CreateDirectory(block);
            try{Check(!operation() && m.Error!=null);}
            finally{Directory.Delete(block);}
        }
        Check(!m.ArcadeUnlocked(-1,0) && !m.ArcadeUnlocked(4,0) && !m.BeginArcade(0,-1) && !m.BeginArcade(0,4));
        Check(!m.BeginArcade(0,1) && m.Cleared(0,0) && m.ArcadeClears(4,0)==0);
        FailWrite(()=>m.BeginArcade(0,0));
        Check(m.Data.Run==null && m.Data.Need[2]==88 && m.BeginArcade(0,0));
        string id=m.Data.Run.Id;
        Check(!m.UseOriginal() && !m.Begin(0) && !m.BeginArcade(1,0) && !m.Reward());
        m=Reload(dir);
        Check(m.Data.Run.Arcade && m.BeginArcade(0,0) && m.Data.Run.Id==id && m.Data.Need[2]==82);
        Check(!m.Win(id,-1) && !m.Win("stale",100));
        FailWrite(()=>m.Win(id,125));
        Check(!m.Data.Run.Won && m.Data.Run.ArcadeScore==0 && m.Win(id,125) && !m.ArcadeUnlocked(0,1));
        m=Reload(dir);
        Check(m.Data.Run.Arcade && m.Data.Run.Won && !m.BeginArcade(0,0) && !m.Abandon() && !m.Refund());
        Check(m.Data.Run.ArcadeScore==125 && m.ArcadeBest(0,0)==0 && !m.Win(id,250));
        Check(!m.Reward(0,id) && !m.Reward(1,"stale"));
        FailWrite(()=>m.Reward(1,id));
        Check(m.Data.Run.Won && m.ArcadeClears(0,0)==0 && m.Total==25 && m.Data.XP==51 && m.Data.Drops==10);
        Check(m.Data.Run.ArcadeScore==125 && m.ArcadeBest(0,0)==0);
        Check(m.Reward(1,id) && !m.Reward(1,id));
        m=Reload(dir);
        Check(m.ArcadeClears(0,0)==1 && m.ArcadeUnlocked(0,1) && !m.ArcadeUnlocked(1,1));
        Check(m.ArcadeBest(0,0)==125 && m.ArcadeBest(0,1)==0 && m.ArcadeBest(1,0)==0);
        Check(m.Data.Wins==3 && m.Total==40 && m.Data.Drops==25 && m.Data.Crystals==3 && m.Data.Reserved==9);
        Check(m.Data.XP==53 && m.TrainingXPLeft==3 && m.Data.Clears.SequenceEqual(records) && m.Data.Lessons==lessons);
        Check(m.BeginArcade(0,1) && !m.Win(id) && m.Refund() && m.Data.Need[2]==82);
        Check(m.BeginArcade(0,1) && m.Abandon() && m.Data.Need[2]==76 && m.ArcadeClears(0,1)==0);
        Clear(m,0);
        foreach(int score in new[]{100,175,130}){
            int best=Math.Max(score,m.ArcadeBest(0,0));
            Check(m.BeginArcade(0,0) && m.Win(arcadeScore:score) && m.Reward());
            m=Reload(dir);
            Check(m.ArcadeBest(0,0)==best);
        }
        Check(m.ArcadeBest(0,0)==175 && m.Data.Drops==45 && m.Data.Crystals==7 && m.Total==60);
        Check(m.LastTrainingXP==0 && m.Data.XP==59 && m.TrainingXPLeft==0 && m.ArcadeClears(0,0)==4);
        Check(m.Data.Need[2]==52);
        m.Data.Need[2]=5;
        Check(!m.BeginArcade(0,0) && m.Sleep() && !m.BeginArcade(0,0));
        Time(m,3*Day+Hour);Check(m.Data.Recovery==1 && !m.BeginArcade(0,0));
        Console.WriteLine("Arcade: separate records, common XP cap, interruption, failed writes, retry, refund and single payout passed.");
    }
    static void ArcadeTiers(){
        string dir=Path.Combine(folder,"arcade-tiers");
        var m=New(dir,true);Graduate(m);
        for(int tier=0;tier<4;tier++){
            // Advance only through real care/training actions on a simulated clock.
            while(m.Data.Wins<m.Goal.Fresh){
                int sport=m.Data.Wins%4;
                Care(m);Check(m.BeginArcade(sport,tier-1) && m.Win() && m.Reward());
            }
            for(int day=0;!m.Ready && day<16;day++){
                Care(m);
                if(m.NeedsCampaign || m.Data.XP<m.Goal.XP)Pass(m,m.NextCampaign);
                if(m.Data.PetDay<m.NextMoltDay){Check(m.Sleep());Time(m,m.Remaining);}
                if(!m.Ready){Time(m,Day);Care(m);}
            }
            Check(m.Evolve() && m.Data.Stage==tier+1);
            for(int s=0;s<4;s++){
                Care(m);
                Check(m.ArcadeUnlocked(s,tier) && m.BeginArcade(s,tier) && !m.Data.Run.Paired);
                Check(m.Win(arcadeScore:10*(tier+1)+s) && m.Reward((s+1)%4));
                m=Reload(dir);
                Check(m.ArcadeClears(s,tier)==1 && !m.ArcadeUnlocked(s,tier+1));
            }
        }
        Check(m.Data.Clears.Where((n,i)=>i<7 || i>=17).All(x=>x==0) && m.Data.ArcadeClears.All(x=>x>0));
        for(int t=0;t<4;t++)for(int s=0;s<4;s++)Check(m.ArcadeBest(s,t)==10*(t+1)+s);
        Console.WriteLine("All 16 arcade challenges claimed and restored at E1–E4 without advancing classic lessons.");
    }
    static void Forms(){
        // Every family is reachable with only free care and introductory games.
        int families=0;
        for(int i=0;i<4;i++)for(int j=i;j<4;j++){
            var m=New(null,true); Graduate(m);
            Check(m.Evolve());Pass(m,3);
            Check(m.BeginArcade(i,0) && m.Win() && m.Reward((i+1)%4));
            for(int n=0;n<2;n++)Check(m.BeginArcade(j,0) && m.Win() && m.Reward((j+1)%4));
            Care(m);Check(m.Evolve());
            families|=1<<m.Dna.Family;
            var record=m.Dna.Freeze();
            long[] total=m.Dna.Total;
            var saved=new Lineage(m.Data.Seed,2,m.Dna.Family,total,record,m.At(1));
            record[7]=90;total[0]=123;
            Check(saved.Freeze().SequenceEqual(m.Dna.Freeze()) && saved.Total.SequenceEqual(m.Dna.Total));
            bool invalid=false;
            try{new Lineage(m.Data.Seed,2,m.Dna.Family,total,record,m.At(1));}
            catch(ArgumentException){invalid=true;}
            Check(invalid);
        }
        var x=New(null,true);Graduate(x);Check(x.Evolve());Pass(x,3);
        for(int i=0;i<4;i++)for(int n=0;n<(i==0?1:2);n++){
            Care(x);Check(x.BeginArcade(i,0) && x.Win() && x.Reward((i+1)%4));
        }
        Care(x);Check(x.Evolve() && x.Dna.Family==10);
        families|=1<<x.Dna.Family;
        Check(families==2047);
    }
    static void GuidedSpecialists(){
        // Real onboarding transaction sequence. No score, XP, clear, inventory,
        // care, unlock or wallet edits. Reload across both evolution gates.
        int[] sport={0,1,2,2,0,0,3,1,2,1,3,3};
        int unlocked=0, routes=0;
        for(int i=1;i<=32 && unlocked!=4095;i++){
            string seed=i.ToString("x32");
            for(int skill=0;skill<4;skill++){
                string dir=Path.Combine(folder,"specialist-"+i+"-"+skill);
                long now=1_000_000;
                PetLifeModel ReloadPet()=>new PetLifeModel(dir,()=>now,seed);
                var m=ReloadPet();
                m.Data.Age=1;
                Check(PetArchiveFixture.StartPriorHousehold(m));
                for(int room=0;room<3;room++)Check(m.CompleteGlassRoom(room));
                Check(m.NoticeHunger() && m.Feed(0));
                Bath(m);
                Check(m.Play(0) && m.Ready && m.Evolve());
                m=ReloadPet();
                Check(m.Error==null && m.Data.Opening==8 && m.Data.Stage==1 && m.Dna.MemoryToy==0);
                Check(m.Data.Stats.SequenceEqual(new long[]{1,2,1,1}));
                Check(m.CanTrain && m.Unlocked(1,3));
                for(int k=0;k<4;k++)Check(m.Unlocked(k,0));
                Check(m.Begin(1,3) && m.Win() && m.Reward());
                Check(m.BeginArcade(skill,0) && m.Win() && m.Reward());
                for(int j=0;j<2;j++)Check(!m.Evolve() && m.BeginArcade(skill,0) && m.Win() && m.Reward());
                Check(m.Ready && m.Sunbathe(12) && m.Ready);
                m=ReloadPet();
                Check(m.Error==null && m.Ready && m.Evolve());
                m=ReloadPet();
                Check(m.Error==null && m.Data.Stage==2);
                int winner=sport[m.Dna.Species];
                Check(winner==skill);
                Check(m.Data.Drops==10 && m.Data.Crystals==0 && m.Total==25);
                unlocked|=1<<m.Dna.Species;
                routes++;
            }
        }
        Check(unlocked==4095);
        Console.WriteLine($"Guided onboarding: all 12 species reached via {routes} fresh profiles, room 4 then a free choice, default bonuses and save reloads.");
    }
    static void TipPigment(){
        int[] centres={9,170,282,47};
        var care=new long[8];
        var toys=new int[9];
        for(int main=0;main<4;main++){
            var shades=new System.Collections.Generic.HashSet<float>();
            for(int i=1;i<=64;i++){
                var e0=Lineage.HatchPet(i.ToString("x32"));
                var e1=e0.GrowPet(new long[]{1,2,1,1},care,toys);
                Check(e0.PetBody().Classic && !e1.PetBody().Classic && e1.PetBody().Stage==0);
                long[] stats={2,3,2,2};
                stats[main]+=14;
                var e2=e1.GrowPet(stats,care,toys);
                var body=e2.PetBody();
                var hue=body.AccentDegrees;
                Check(body.PlayCoat && body.Stage==1 && body.Main==main);
                Check(hue>=0 && hue<360 && Math.Abs((hue-centres[main]+540)%360-180)<17);
                shades.Add(hue);
                stats[(main+1)%4]+=100;
                var e3=e2.GrowPet(stats,care,toys);
                Check(e3.PetBody().AccentDegrees!=hue && e2.PetBody().AccentDegrees==hue);
            }
            Check(shades.Count>=16);
        }
    }
    static void PetHistories(){
        TipPigment();
        // Run the real opening and gate-sized award batches. Two specialists
        // can end on identical totals by swapping the order of their first
        // four free exercises. From E3 onwards both train the same circuit.
        int[] wins={0,1,3,10,24,46,78,122,181,260,358};
        int[] sport={0,1,2,2,0,0,3,1,2,1,3,3};
        int[] mutations=new int[7], cross=new int[12];
        int firstForms=0, pairs=0, count=0, ties=0;
        Lineage Raise(string seed,int first,int second){
            var page=Lineage.HatchPet(seed);
            Check(page.Species==-1 && page.MemoryToy==-1 && page.Hybrid==-1 && page.Mutation==0);
            var restored=new Lineage(seed,0,page.Family,page.Total,page.Freeze());
            long[] stats={1,2,1,1};
            for(int stage=1;stage<=PetLifeModel.MaxStage;stage++){
                if(stage>1)for(int i=wins[stage-1];i<wins[stage];i++){
                    int skill=i<=2?first:i<=4?second:i%4;
                    stats[skill]+=4;stats[(skill+1)%4]++;
                }
                var toys=new int[9];
                if(stage==1)toys[0]=1;
                if(stage==4)toys[2]=2;
                if(stage==8){toys[2]=1;toys[1]=1;}
                long[] care={0,0,1,0,1,0,1,0};
                var before=page;
                page=page.GrowPet(stats,care,toys);
                var recipe=page.Freeze();
                Check(recipe.Length==Lineage.PetRecipeSize && recipe[0]==2);
                Check(restored.GrowPet(stats,care,toys).Freeze().SequenceEqual(recipe));
                restored=new Lineage(seed,stage,page.Family,stats,recipe,restored);
                Check(restored.Freeze().SequenceEqual(recipe));
                if(stage>=2)Check(page.PetBody().AccentDegrees==restored.PetBody().AccentDegrees);
                Check(page.MemoryToy==(stage<4?0:2));
                Check(page.Mutation==before.Mutation || before.Mutation==0 && (stage==5 || stage==8));
                Check(stage<6?page.Hybrid==-1:page.Hybrid==second);
                if(stage==1)firstForms|=1<<page.Species;
                if(stage>=2)Check(sport[page.Species]==first);
                if(stage>=3)Check(before.Species==page.Species);
            }
            count++;
            mutations[page.Mutation]++;
            cross[page.Species]|=1<<page.Hybrid;
            return page;
        }
        for(int i=0;i<384;i++){
            string seed=(i+1).ToString("x32");
            int a=i%4,b=(a+1+(i/4)%3)%4;
            var x=Raise(seed,a,b);var y=Raise(seed,b,a);
            Check(x.Species!=y.Species && x.Hybrid!=y.Hybrid && x.Total.SequenceEqual(y.Total));
            if(x.Species==0 && y.Species==1)pairs++;
            // Room 4 followed by the first creativity puzzle, default
            // bonuses. The adjacent disciplines each earned four points.
            var e1=Lineage.HatchPet(seed).GrowPet(new long[]{1,2,1,1},new long[8],new int[9]);
            var tie=e1.GrowPet(new long[]{2,6,5,2},new long[8],new int[9]);
            Check(sport[tie.Species]==1 || sport[tie.Species]==2);
            if(sport[tie.Species]==2)ties++;
        }
        Check(ties>150 && ties<234);
        Console.WriteLine($"Room 4 + Creativity ties: {384-ties} Agility / {ties} Creativity.");
        Check(firstForms==4095 && pairs>0);
        for(int id=0;id<12;id++)Check(cross[id]==(15^(1<<sport[id])));
        Check(mutations.Min()>0 && mutations[0]>count*0.82 && mutations[0]<count*0.96);
        var hatch=Lineage.HatchPet("0123456789abcdef0123456789abcdef");
        var opening=new long[]{1,2,1,1};var toy=new int[9];
        var high=hatch.GrowPet(opening,new long[]{0,0,1,0,1,0,1,0},toy);
        var low=hatch.GrowPet(opening,new long[]{0,0,0,1,1,0,1,0},toy);
        Check(high.Species!=low.Species && high.MemoryToy==-1);
        var damaged=high.Freeze();damaged[25]=12;
        bool rejected=false;
        try{new Lineage(hatch.Seed,1,high.Family,opening,damaged,hatch);}
        catch(ArgumentException){rejected=true;}
        Check(rejected);
        Console.WriteLine($"{count} guided histories, all 12 species × 3 secondary sports, {pairs} Titan/Leviathan pairs with identical final stats. Mutations 0–6 [{string.Join(",",mutations)}]");
    }
    static void CheckGrowth(PetAnatomy old,PetAnatomy next,int stage){
        // Reach physically drives the width of the frame and pendant organs.
        Check(next.ReachPercent>old.ReachPercent && next.ReachPercent<=100);
        Check(next.Muscle>=old.Muscle && next.Stride>=old.Stride && next.Curl>=old.Curl && next.Plate>=old.Plate);
        Check(Math.Abs(next.Muscle+next.Stride+next.Curl+next.Plate-stage*10000)<=2*stage);
        Check(next.Arms>=old.Arms && next.Gills>=old.Gills && next.Antlers>=old.Antlers);
        Check(next.Spines>=old.Spines && next.Plumes>=old.Plumes && (!old.Tails||next.Tails));
        if(stage>1)Check(old.Build==next.Build && old.Eyes<=next.Eyes);
        if(stage<6)Check(next.Features<=1);
        if(stage==9)Check(next.ReachPercent==100);
    }
    static void SameTraining(){
        // Identical lesson sequences must still allow distinct silhouettes.
        // Include all six two-sport families and the all-rounder.
        var sports=new[]{"0","1","2","3","01","02","03","12","13","23","0123"};
        for(int family=0;family<sports.Length;family++){
            var builds=new System.Collections.Generic.HashSet<int>();
            var looks=new System.Collections.Generic.HashSet<int>();
            int[] eyes=new int[5], groups=new int[3];
            for(int seed=1;seed<=96;seed++){
                var lineage=Lineage.Birth(seed.ToString("x32"));
                var stats=new long[4];var care=new long[8];
                var previous=new PetAnatomy(lineage);
                for(int stage=1;stage<=9;stage++){
                    foreach(char ch in sports[family])stats[ch-'0']+=100;
                    lineage=lineage.Grow(stats,care);
                    var a=new PetAnatomy(lineage);
                    Check(lineage.Family==family);
                    CheckGrowth(previous,a,stage);
                    if(stage==9){
                        eyes[a.Eyes-1]++;groups[a.Features]++;
                        builds.Add(a.Build);looks.Add(a.Shape*5+a.Eyes-1);
                    }
                    previous=a;
                }
            }
            Check(builds.Count>=4 && looks.Count>=20);
            Check(eyes.Min()>0 && groups[1]>0 && groups[2]>0);
            Console.WriteLine($"Family {family}, 96 identical training histories: {builds.Count} frames, {looks.Count} body + eye + organ combinations");
        }
    }
    static void AnatomyAndCosts(){
        SameTraining();
        var rng=new Random(1245);var id=new byte[16];
        var unique=new System.Collections.Generic.HashSet<int>();
        var visits=new int[4];
        var adultEyes=new int[5];
        var mixtures=new int[3];
        var adults=new System.Collections.Generic.HashSet<int>();
        var bodies=new System.Collections.Generic.HashSet<int>();
        for(int i=0;i<512;i++){
            rng.NextBytes(id);
            var form=Lineage.Birth(BitConverter.ToString(id).Replace("-","").ToLowerInvariant());
            var last=new PetAnatomy(form);
            var restored=new Lineage(form.Seed,0,form.Family,form.Total,form.Freeze());
            var points=new long[4];var care=new long[8];
            for(int stage=1;stage<=9;stage++){
                points[i%3==0?i%4:rng.Next(4)]+=80;
                points[(i+1)%4]+=17;care[rng.Next(8)]++;
                form=form.Grow(points,care);
                var a=new PetAnatomy(form);
                restored=new Lineage(form.Seed,stage,form.Family,form.Total,form.Freeze(),restored);
                var copy=new PetAnatomy(restored);
                Check(a.Shape==copy.Shape && a.Eyes==copy.Eyes && a.Tails==copy.Tails && a.Feelers==copy.Feelers);
                Check(a.Features<=2 && a.Eyes>0 && a.Eyes<=5 && a.Plumes>=0 && a.Plumes<=4);
                Check(a.Arms<=3 && a.Antlers<=3 && a.Gills<=3 && a.Spines<=3);
                if(a.Tails)Check(a.Arms==0&&stage>=6);
                if(a.Plumes>0)Check(stage>=2 && a.Antlers+a.Gills+a.Spines==0);
                CheckGrowth(last,a,stage);
                Check(a.ExtraEyes>=0 && a.ExtraEyes<=3);
                if(stage==1)Check(a.Features==0);
                if(stage==9){
                    adultEyes[a.Eyes-1]++;
                    mixtures[a.Features]++;
                    adults.Add(a.Shape*5+a.Eyes-1);
                    bodies.Add(a.Build);
                    if(a.Arms==0)visits[3]++;
                }
                if(a.Arms>0)visits[0]++;
                if(a.Antlers>0)visits[1]++;
                if(a.Gills>0)visits[2]++;
                unique.Add(a.Shape*5+a.Eyes-1);last=a;
            }
        }
        Check(visits.Take(3).Min()>256 && unique.Count>100);
        Check(visits[3]>256&&visits[3]<510);
        Check(adultEyes.Min()>0 && adultEyes[0]+adultEyes[1]>256);
        Check(mixtures.Min()>0 && bodies.Count==11 && adults.Count>70);
        Console.WriteLine($"E9: {adults.Count} combinations, {bodies.Count} body plans; 1-5 eyes [{string.Join(",",adultEyes)}], 0-2 accents [{string.Join(",",mixtures)}], {visits[3]} without octopus arms");
        Console.WriteLine("512 histories, "+unique.Count+" body, eye and organ combinations before variation of proportions");
        var m=New();var p=m.Data;
        int money=0,wins=0;
        for(int j=1;j<=PetLifeModel.MaxStage;j++){
            var g=m.Goal;
            Check(g.Fresh>wins&&g.Drops>money&&g.Crystals==g.Fresh);
            p.PetDay=PetLifeModel.DayForStage(j);
            if(j==2){
                int index=PetLifeModel.LessonIndex(1,3);
                p.Lessons|=1<<index;p.Clears[index]=1;
            }
            if(j>2)p.CampaignThisStage=true;
            p.XP=g.XP; p.Drops=g.Drops;p.Crystals=g.Crystals;p.Wins=g.Fresh-1;
            for(int k=0;k<4;k++){p.Stats[k]=g.Total;p.Need[k]=100;}
            Check(!m.Ready && !m.Evolve());
            p.Wins++;p.Crystals--;Check(!m.Ready);p.Crystals++;p.Drops--;Check(!m.Ready);p.Drops++;
            Check(m.Evolve()&&p.Drops==0&&p.Crystals==0&&p.Wins==0);
            money=g.Drops;wins=g.Fresh;
        }
    }
    static void Career(bool mono,int failEvery){
        var m=New(null,true);var p=m.Data;
        Graduate(m);Check(m.Evolve());Pass(m,3);for(int k=0;k<3;k++)Clear(m,1);Check(m.Evolve());
        int attempts=0;
        long next=clock;
        int[] days=new int[PetLifeModel.MaxStage];days[0]=days[1]=1;
        for(int day=1;day<=140 && p.Stage<PetLifeModel.MaxStage;day++){
            for(int j=0;j<4 && p.Stage<PetLifeModel.MaxStage;j++){
                if(j%2==0 || !m.CanTrain)Care(m);
                bool campaign=j%2==0 && m.Unlocked(1,m.NextCampaign);
                Check(campaign ? m.Begin(1,m.NextCampaign) :
                    m.BeginArcade(mono?1:p.TrainingWins%4,0));
                attempts++;
                if(failEvery!=0 && attempts%failEvery==0)Check(m.Abandon());
                else Check(m.Win() && m.Reward());
                if(p.Wins>=m.Goal.Fresh){
                    if(p.Need.Min()<60)Care(m);
                    if(m.Ready){Check(m.Evolve());days[p.Stage-1]=day;}
                }
                if(j%2==1){
                    // Two visits a day. Tuck the pet in at the end of the
                    // second one so a real night also advances its pet day.
                    if(j==3 && p.Stage<PetLifeModel.MaxStage && m.CanStartSleep)Check(m.Sleep());
                    next+=Hour*12;
                    Check(clock<=next);
                    Time(m,next-clock);
                }
            }
        }
        Console.WriteLine("Single sport "+mono+", fail every "+failEvery+" -> day "+string.Join("/",days));
        Check(days[8]>=60 && days[8]<=100 && days.First()==1);
        Check(p.Stage==10 && days[9]>days[8] && days[9]<=140);
        Check(!m.Ready && !m.Evolve() && m.Total>=1790 && p.Stats.Min()>=89);
        Check(p.Drops==m.Total-1074 && p.Crystals==m.Total/5-358 && p.Level>=86 && p.Album.Count==11);
        Time(m,Day);Care(m);
        long xp=p.XP;int gems=p.Crystals,coins=p.Drops;
        long total=m.Total;
        Clear(m,0);
        Check(p.Drops==coins+15 && p.Crystals==gems && m.Total==total+15 && p.XP==xp+2);
        string dir=Path.Combine(folder,"final-"+mono+"-"+failEvery);
        new PetArchive(dir).Write(p);m=Reload(dir);
        Check(m.Data.Stage==10 && m.Total==total+15);
        for(int i=0;i<=m.Data.Stage;i++){
            var a=p.Album[i];var b=m.Data.Album[i];
            Check(m.At(i).Stage==i && b.Genes.SequenceEqual(a.Genes) && b.Genes.SequenceEqual(m.At(i).Freeze()));
            Check(a.Body.Classic==(i==0) && b.Body.Classic==(i==0));
            Check(a.Body.Stage==Math.Max(0,i-1) && b.Body.Stage==a.Body.Stage);
            var before=new PetAnatomy(a.Body);var after=new PetAnatomy(b.Body);
            Check(before.Shape==after.Shape && before.Eyes==after.Eyes && before.ReachPercent==after.ReachPercent);
            Check(m.At(i).Previous==(i==0?null:m.At(i-1)));
            Check(before.Muscle==after.Muscle && before.Stride==after.Stride && before.Curl==after.Curl && before.Plate==after.Plate);
            Check(a.Care.SequenceEqual(b.Care) && a.Stats.SequenceEqual(b.Stats) && a.ToyPlays.SequenceEqual(b.ToyPlays));
        }
    }
    static void Storage(){
        string dir=Path.Combine(folder,"archive");
        var m=New(dir);Hatch(m);
        string path=Path.Combine(dir,"coghe-life-");
        string next=path+((m.Data.Revision+1)&1)+".sav";
        Directory.CreateDirectory(next+".tmp");
        Check(!m.Evolve() && m.Error!=null && m.Ready && m.Data.Stage==0 && m.Data.Drops==5);
        Check(m.Data.Toys[1]==0 && !m.ToyAvailable(1));
        Directory.Delete(next+".tmp");
        Check(m.Evolve() && m.Error==null);
        m=Reload(dir);
        Check(m.Data.Stage==1 && !m.Evolve() && m.Data.Drops==2 && m.Data.Toys[1]==1);
        File.WriteAllBytes(next,new byte[]{1,2});
        m=Reload(dir);
        Check(m.Data.Stage==0 && m.Data.Drops==5 && m.Ready && m.Data.Toys[1]==0);
        string other=path+(m.Data.Revision&1)+".sav";
        var broken=File.ReadAllBytes(other);broken[24]^=1;File.WriteAllBytes(other,broken);
        m=new PetLifeModel(dir,()=>clock);
        Check(m.Error!=null && !m.Save() && !m.Feed(0) && File.ReadAllBytes(other).SequenceEqual(broken));
        dir=Path.Combine(folder,"care");
        m=New(dir);m.Data.Reduced=true;m.Data.Sound=false;m.Data.Need[2]=50;
        Check(m.Wash(0,2,true) && !m.Sunbathe(4.5f));
        m=Reload(dir);
        Check(m.Data.Reduced && !m.Data.Sound && m.Data.Sun==4.5f && m.Data.BathMask==4 && !m.Wash(0,2));
    }
    static void TrainingPreview(){
        var lab=PetLifeModel.TrainingLab();
        Check(lab.PracticeOnly && lab.CanTrain && lab.Data.Lessons==0);
        // Try the last level first in every skill. Leaving and replaying
        // must not require food, energy, previous wins or a save file.
        for(int s=0;s<4;s++){
            int count=s==1?PetLifeModel.CampaignLength:7;
            Check(!lab.Unlocked(s,count));
            for(int i=count-1;i>=0;i--){
                Check(lab.Unlocked(s,i) && !lab.Cleared(s,i) && lab.Rank(s,i)==0);
                Check(lab.Begin(s,i) && lab.Abandon());
                Check(lab.Begin(s,i) && lab.Win() && lab.Reward());
                Check(lab.Rank(s,i)==1 && lab.Cleared(s,i) && lab.CanTrain);
                Check(lab.Data.Need.All(n=>n>99));
            }
        }
        Check(lab.Data.Wins==0 && lab.Total==0 && lab.Data.Drops==500 && !lab.Evolve());
        long xp=lab.Data.XP;
        Clear(lab,0);
        Check(lab.Data.Stage==0 && lab.Data.XP==xp && lab.Data.Need[2]==100);
        Check(!lab.ArcadeUnlocked(0,0) && !lab.BeginArcade(0,0));
        Check(!New().PracticeOnly);
    }
    static void Main(){
        folder=Path.Combine(Path.GetTempPath(),"PetLife-"+Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(folder);
        try{
            ExtraMeals();FirstSession();Opening();Timers();SunBudget();CareGuidance();Recovery(false);Recovery(true);Training();TrainingAwards();Lessons();Ranks();TrainingPreview();
            Migration(1);Migration(2);Migration(3);Migration(4);MigrationV5();MigrationV6();MigrationV8();ArcadeTransactions();ArcadeTiers();
            Forms();GuidedSpecialists();PetHistories();Storage();AnatomyAndCosts();
            Career(false,0);Career(true,0);Career(false,4);Career(true,4);
            Console.WriteLine("PASS "+checks+" Pet Life assertions");
        }finally{Directory.Delete(folder,true);}
    }
}
