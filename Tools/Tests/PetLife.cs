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
    static PetLifeModel New(string dir=null){
        clock=1_000_000;
        var m=new PetLifeModel(dir,()=>clock,"0123456789abcdef0123456789abcdef");
        Check(!m.CanTrain && !m.Feed(0) && m.Data.Age==0 && !m.Data.Intro);
        m.Data.Age=4;
        m.Data.Intro=true;
        Check(m.Save());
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
        while(p.Need[0]<75)Check(m.Feed(0));
        if(p.Need[1]<75)Bath(m);
        while(p.Need[2]<75)Check(m.Sunbathe(12));
        while(p.Need[3]<75)Check(m.Play(0,true));
    }
    static void Clear(PetLifeModel m,int skill){
        Check(m.Begin(skill));
        string id=m.Data.Run.Id;
        Check(m.Win(id) && m.Reward(-1,id) && !m.Reward(-1,id));
    }
    static void Hatch(PetLifeModel m){
        Check(m.Data.Level==1 && !m.CanTrain && !m.Unlocked(0,0));
        Check(m.Feed(0,true) && m.Data.Level==2 && m.CanTrain);
        Bath(m);
        Check(m.Play(0,true) && m.Data.XP==30 && m.Data.Level==3);
        Check(m.Data.Need.SequenceEqual(new double[]{80,100,90,85}));
        Check(m.Data.Care.SequenceEqual(new long[]{0,0,1,0,1,0,1,0}));
        Check(!m.Ready && !m.Evolve() && m.Data.Reserved==0);
        Clear(m,2);
        Check(m.Data.Need.SequenceEqual(new double[]{76,97,78,85}));
        Check(m.Ready && m.Data.Drops==5 && m.Data.Reserved==3 && m.Data.Crystals==1);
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
        p.XP=3000;p.Drops=15;p.Reserved=12;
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
    static void Opening(){
        const int meet=25;
        int cases=0;
        long first=0,second=0;
        for(int skill=0;skill<4;skill++)for(int bonus=-1;bonus<4;bonus++){
            if(bonus==skill)continue;
            string dir=bonus<0?Path.Combine(folder,"opening-"+skill):null;
            var m=New(dir);
            long start=clock-meet;
            Check(m.Goal.Level==3 && m.Goal.Fresh==1 && m.Goal.Min==0);
            Check(!m.Play(1) && !m.Play(3));
            Time(m,35);Check(m.Feed(0));
            Time(m,45);Bath(m);
            Time(m,35);Check(m.Play(0,true));
            Check(m.Data.XP==30 && !m.Ready);
            for(int game=0;game<3;game++){
                Check(m.Begin(skill));
                string id=m.Data.Run.Id;
                Time(m,72);Check(m.Win(id) && !m.Evolve());
                Time(m,18);Check(m.Reward(bonus,id) && !m.Reward(bonus,id));
                Check(m.Total==5*(game+1) && m.Data.Stats[skill]==4*(game+1));
                if(bonus>=0)Check(m.Data.Stats[bonus]==game+1);
                Check(m.Clears(skill,0)==game+1 && !m.Unlocked(skill,1));
                if(game==0){
                    Check(m.Ready && m.Data.Need.SequenceEqual(new double[]{76,97,78,85}));
                    Time(m,20);Check(m.Evolve() && !m.Evolve());
                    Time(m,7);first=clock-start;Check(first<=300);
                    if(dir!=null)m=Reload(dir);
                    Check(m.Data.Stage==1 && m.Data.Album.Count==2 && m.Dna.Main==skill);
                    Check(m.Data.Drops==2 && m.Data.Crystals==0 && m.Data.Wins==0);
                    Check(m.Goal.Level==3 && m.Goal.Fresh==2 && m.Goal.Min==0);
                    Check(m.Data.Toys[1]==1 && m.Play(1) && !m.BuyToy(1) && !m.Play(3));
                    Check(m.Data.ToyPlays[1]==1 && m.Data.Drops==2);
                    Time(m,46);
                }else if(game==1){
                    Check(m.Data.Wins==1 && m.Data.Need.Min()>=60 && !m.Ready && !m.Evolve());
                }
            }
            Check(m.Data.Wins==2 && m.Data.Drops==12 && m.Data.Reserved==6 && m.Data.Crystals==2);
            Check(m.Data.Need.SequenceEqual(new double[]{68,91,54,100}) && !m.Ready && !m.Evolve());
            Time(m,28);
            for(int i=1;i<=12;i++){
                Time(m,1);
                Check(m.Sunbathe(1)==(i==12) && m.Ready==(i==12));
            }
            Check(m.Data.Level==3 && m.Data.Need[2]==74);
            Time(m,20);Check(m.Evolve() && !m.Evolve());
            Time(m,7);second=clock-start;Check(second<=600);
            if(dir!=null)m=Reload(dir);
            var p=m.Data;
            Check(p.Stage==2 && p.Album.Count==3 && p.Album[2].Care[0]==20 && p.Album[2].Toy==1);
            Check(!p.LegacyLadder && p.Drops==6 && p.Crystals==0 && p.Reserved==0 && p.Wins==0);
            Check(p.Toys[1]==1 && p.Toys[3]==1 && m.Play(3) && !m.BuyToy(3));
            Check(p.ToyPlays[3]==1 && p.Drops==6 && !m.Play(2));
            for(int other=0;other<4;other++){
                Check(m.Unlocked(other,1)==(other==skill));
                if(other!=skill)Check(m.MissingLesson(other,1)==0 && !m.Begin(other,1));
            }
            Check(m.Goal.Level==6 && m.Goal.Fresh==7 && !m.Ready && !m.Unlocked(skill,2));
            if(dir!=null){
                // A new second lesson is valid from Lv3 at E2. Closing and
                // reopening before or after winning must not double charge.
                Check(m.Begin(skill,1));
                string id=p.Run.Id;
                m=Reload(dir);
                Check(m.Data.Level==3 && m.Data.Run.Id==id && m.Begin(skill,1));
                Check(m.Data.Need[2]==62 && m.Win(id));
                m=Reload(dir);
                Check(m.Data.Run.Won && m.Reward(-1,id) && !m.Reward(-1,id));
                m=Reload(dir);
                Check(m.Clears(skill,1)==1 && m.Total==20 && m.Data.Drops==11 &&
                    m.Data.Crystals==1 && m.Data.Wins==1 && m.Data.Need[2]==62);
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
        Check(m.Sunbathe(12) && p.Need[2]==89 && p.Care[0]==0);
        p.Need[2]=0;
        Check(!m.Sunbathe(float.NaN) && !m.Sunbathe(float.PositiveInfinity));
        Check(!m.Sunbathe(11.8f) && m.Sunbathe(.2f) && p.Need[2]==20 && p.Care[0]==20);
        p.Need[2]=0;
        Check(m.Sleep() && m.Remaining==Hour && !m.Feed(0) && !m.Sunbathe(12) && !m.Play(0));
        long id=p.SleepId;
        Time(m,Hour-1);
        Check(m.Remaining==1 && m.Wake() && p.Need[2]==0 && !p.Sleeping);
        Check(m.Sleep() && p.SleepId!=id);
        Time(m,5400);
        Check(!p.Sleeping && p.Need[2]==99.5 && p.Care[1]==100 && !m.Wake());
        m.Tick(); Check(p.Need[2]==99.5 && p.Care[1]==100);
        m=New(); p=m.Data;
        for(int j=0;j<7;j++){Array.Clear(p.Need,0,4);Care(m);}
        Check(p.XP==80 && p.Credit.All(v=>v>=0 && v<30));
        Time(m,Day-1);Care(m);Check(p.XP==80);
        Time(m,1);Array.Clear(p.Need,0,4);Care(m);
        Check(p.XP==160);
    }
    static void Recovery(bool late){
        string dir=Path.Combine(folder,late?"late":"return");
        var m=New(dir); Care(m);
        Time(m,3*Day-1); Check(m.Data.Recovery==0);
        Time(m,1); Check(m.Data.Recovery==1 && !m.CanTrain && !m.Begin(1));
        Check(!m.Sleep() && !m.Play(0) && !m.Wash(0,0) && !m.Sunbathe(12));
        Check(m.Feed(0) && !m.Sleep() && m.Feed(0) && !m.Sleep());
        Check(m.Soothe() && m.Sleep() && !m.Wake() && !m.Sleep());
        Time(m,Hour-1);m=Reload(dir);
        Check(m.Data.Recovery==2 && m.Remaining==1 && !m.Play(0));
        clock+=late?7*Day+1:1;
        m=Reload(dir);
        Check(m.Data.Recovery==3 && !m.CanTrain && !m.Wake());
        Check(m.Data.Need[2]==(late?0:100));
        Check(m.Play(0) && !m.CanTrain);
        Bath(m);
        Check(!m.CanTrain);
        while(m.Data.Need[3]<60)Check(m.Soothe());
        while(m.Data.Need[0]<60)Check(m.Feed(0));
        while(m.Data.Need[2]<60)Check(m.Sunbathe(12));
        Check(m.CanTrain && m.Data.Recovery==0 && m.Data.Need.Min()>=60);
        Check(m.Data.ToyPlays[0]==1 && !m.Data.Soothed && !m.Data.Played && !m.Data.Washed);
        m=Reload(dir);Check(m.CanTrain && m.Data.Recovery==0);
    }
    static void Training(){
        string dir=Path.Combine(folder,"runs");
        var m=New(dir);Care(m);var p=m.Data;
        p.Need[0]=24;Check(!m.Begin(1));
        p.Need[0]=25;p.Need[2]=11;Check(!m.CanTrain);
        p.Need[2]=12;p.Need[1]=1;Check(m.Begin(1));
        var id=p.Run.Id;
        Check(!m.Feed(0) && !m.Play(0) && !m.Sleep() && !m.Begin(2) && !m.Begin(1,1));
        Check(!m.Reward(-1,id) && !m.Win("old") && !m.Refund("old"));
        m=Reload(dir);
        Check(m.Begin(1) && m.Data.Run.Id==id && m.Data.Need.SequenceEqual(new double[]{21,0,0,85}));
        Check(m.Refund(id) && !m.Refund(id) && m.Data.Need.SequenceEqual(new double[]{25,1,12,85}));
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
    static void Lessons(){
        var m=New(); m.Data.XP=3000;
        Check(!m.Unlocked(1,1) && !m.Unlocked(4,0) && !m.Unlocked(1,-1) && !m.Unlocked(0,7));
        for(int s=0;s<4;s++)for(int l=0;l<(s==1?10:7);l++){
            Care(m);Check(m.Unlocked(s,l) && !m.Cleared(s,l));
            Check(m.Begin(s,l) && m.Win());
            var r=m.Data.Run;
            if(r.Paired)Check(!m.Reward((r.Bonus+1)%4));
            Check(m.Reward() && m.Cleared(s,l));
        }
        Check(m.Data.Lessons==int.MaxValue && m.Total==155);
        Check(PetLifeModel.LessonLevel(1,7)==25 && PetLifeModel.LessonLevel(1,9)==44);
    }
    static void Ranks(){
        string dir=Path.Combine(folder,"ranks");
        var m=New(dir); m.Data.XP=3000;
        for(int s=0;s<4;s++)for(int l=0;l<(s==1?10:7);l++){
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
        Check(m.Data.Lessons==int.MaxValue && m.Total==31*35);
        Check(m.Clears(1,10)==0 && m.Clears(4,1)==0 && m.Clears(0,-1)==0);
        Check(m.Evolve() && m.Data.Clears.All(x=>x==6));
        m=Reload(dir);
        Check(m.Data.Clears.All(x=>x==6) && m.Data.Wins==0);
        Check(m.Begin(1,0));m.Data.Run.Lights=5;Check(m.Save());
        m=Reload(dir);
        Check(m.Data.Run.Lights==5 && m.UseOriginal() && m.Data.Run.Lights==0);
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
    static void WriteOldSave(string dir,PetState p,int version){
        string path=Path.Combine(dir,"coghe-life-"+(p.Revision&1)+".sav");
        var saved=File.ReadAllBytes(path);
        Check(BitConverter.ToInt32(saved,4)==4 && (version==1 || version==2 || version==3));
        int remove=version==3?1:2+(version==1?31*4+(p.Run==null?0:5):0);
        var old=saved.Take(saved.Length-remove).ToArray();
        BitConverter.GetBytes(version).CopyTo(old,4);
        using(var hash=System.Security.Cryptography.SHA256.Create())
            hash.ComputeHash(old,0,old.Length-32).CopyTo(old,old.Length-32);
        File.WriteAllBytes(path,old);
    }
    static void Migration(int format){
        string dir=Path.Combine(folder,"legacy-"+format);
        var m=New(dir);
        Care(m);Clear(m,0);Clear(m,1);
        m.Data.Reserved=6; // the old first gate reserved six of ten
        Check(m.Save());
        WriteOldSave(dir,m.Data,format);
        m=Reload(dir);
        Check(!m.Data.LegacyLadder && m.Data.Stage==0 && m.Goal.Fresh==1 && m.Goal.Drops==3);
        Check(m.Data.Reserved==3 && m.Data.Drops==10 && m.Data.Wins==2 && m.Ready);
        if(format==3){
            Check(m.Data.Opening==0 && !m.Data.Guided && m.Evolve());
            Clear(m,0);
            Check(m.Begin(2,0));
            WriteOldSave(dir,m.Data,3);
            var v3=Reload(dir);
            Check(v3.Data.Run.Skill==2 && v3.Data.Stage==1 && v3.Data.Opening==0 && v3.Data.Wins==1);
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
        m.Data.XP=150;
        Check(m.Evolve());
        // Old E2 required another eight wins. Simulate one subsequent
        // training win and a replay which was interrupted during a launch.
        m.Data.Drops=20;m.Data.Crystals=0;m.Data.Toys[3]=0;
        Care(m);Clear(m,1);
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
        int[] level={11,17,25,34,44,56,70}, wins={25,45,70,100,142,194,260};
        int previous=10;
        for(int i=0;i<wins.Length;i++){
            m=Reload(dir);
            var g=m.Goal;
            int fresh=wins[i]-previous;
            Check(m.Data.LegacyLadder && m.Data.Stage==i+2 && g.Level==level[i] && g.XP==30+(level[i]-3)*40);
            Check(g.Fresh==fresh && g.Total==5*wins[i] && g.Min==wins[i]/4 &&
                g.Crystals==fresh && g.Drops==fresh*3);
            // Check the original transaction at each old threshold and
            // persist as v3, then load that v3 before checking the next one.
            var p=m.Data;
            p.XP=g.XP;p.Drops=g.Drops;p.Crystals=g.Crystals;p.Wins=g.Fresh;
            for(int k=0;k<4;k++){p.Need[k]=100;p.Stats[k]=g.Total;}
            Check(m.Evolve() && p.Drops==0 && p.Crystals==0 && p.Wins==0 && !m.Evolve());
            previous=wins[i];
        }
        m=Reload(dir);
        Check(m.Data.LegacyLadder && m.Data.Stage==9 && m.Data.Album.Count==10 && !m.Ready);
        Console.WriteLine($"v{format} migrated: E0/E1 new prices, existing E2-E9 kept old goals, prices and pending run.");
    }
    static void Forms(){
        // Every family is reachable with only free care and introductory games.
        int families=0;
        for(int i=0;i<4;i++)for(int j=i;j<4;j++){
            var m=New(); Care(m);
            Check(m.Begin(i) && m.Win() && m.Reward((i+1)%4));
            Check(m.Begin(j) && m.Win() && m.Reward((j+1)%4));
            Check(m.Evolve());
            families|=1<<m.Dna.Family;
            var record=m.Dna.Freeze();
            long[] total=m.Dna.Total;
            var saved=new Lineage(m.Data.Seed,1,m.Dna.Family,total,record);
            record[7]=90;total[0]=123;
            Check(saved.Freeze().SequenceEqual(m.Dna.Freeze()) && saved.Total.SequenceEqual(m.Dna.Total));
            bool invalid=false;
            try{new Lineage(m.Data.Seed,1,m.Dna.Family,total,record);}
            catch(ArgumentException){invalid=true;}
            Check(invalid);
        }
        var x=New(); Care(x);
        for(int i=0;i<4;i++)Check(x.Begin(i) && x.Win() && x.Reward((i+1)%4));
        Care(x);Check(x.Evolve() && x.Dna.Family==10);
        families|=1<<x.Dna.Family;
        Check(families==2047);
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
        for(int j=1;j<=9;j++){
            var g=m.Goal;
            Check(g.Fresh>wins&&g.Drops>money&&g.Crystals==g.Fresh);
            p.XP=g.XP; p.Drops=g.Drops;p.Crystals=g.Crystals;p.Wins=g.Fresh-1;
            for(int k=0;k<4;k++){p.Stats[k]=g.Total;p.Need[k]=100;}
            Check(!m.Ready && !m.Evolve());
            p.Wins++;p.Crystals--;Check(!m.Ready);p.Crystals++;p.Drops--;Check(!m.Ready);p.Drops++;
            Check(m.Evolve()&&p.Drops==0&&p.Crystals==0&&p.Wins==0);
            money=g.Drops;wins=g.Fresh;
        }
    }
    static void Career(bool mono,int failEvery){
        var m=New();var p=m.Data;
        int attempts=0;
        int[] days=new int[9];
        for(int day=1;day<=120 && p.Stage<9;day++){
            for(int j=0;j<4 && p.Stage<9;j++){
                if(j%2==0 || !m.CanTrain)Care(m);
                Check(m.Begin(mono?1:(int)(m.Total/5%4)));
                attempts++;
                if(failEvery!=0 && attempts%failEvery==0)Check(m.Abandon());
                else Check(m.Win() && m.Reward());
                if(p.Wins>=m.Goal.Fresh){
                    if(p.Need.Min()<60)Care(m);
                    if(m.Ready){Check(m.Evolve());days[p.Stage-1]=day;}
                }
                if(j%2==1)Time(m,Hour*12);
            }
        }
        Console.WriteLine("Single sport "+mono+", fail every "+failEvery+" -> day "+string.Join("/",days));
        Check(p.Stage==9 && days.Last()==(failEvery==4?87:65) && days.First()==1);
        Check(!m.Ready && !m.Evolve() && m.Total==1300 && p.Stats.Min()>=65);
        Check(p.Drops==520 && p.Crystals==0 && p.Level>=70 && p.Album.Count==10);
        Care(m);Clear(m,0);Check(p.Drops==525 && p.Crystals==0 && m.Total==1305);
        string dir=Path.Combine(folder,"final-"+mono+"-"+failEvery);
        new PetArchive(dir).Write(p);m=Reload(dir);
        Check(m.Data.Stage==9 && m.Total==1305);
        for(int i=0;i<10;i++){
            var a=p.Album[i];var b=m.Data.Album[i];
            Check(m.At(i).Stage==i && b.Genes.SequenceEqual(a.Genes) && b.Genes.SequenceEqual(m.At(i).Freeze()));
            var before=new PetAnatomy(a.Form);var after=new PetAnatomy(b.Form);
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
        m=New(dir);m.Data.Reduced=true;m.Data.Sound=false;
        Check(m.Wash(0,2,true) && !m.Sunbathe(4.5f));
        m=Reload(dir);
        Check(m.Data.Reduced && !m.Data.Sound && m.Data.Sun==4.5f && m.Data.BathMask==4 && !m.Wash(0,2));
    }
    static void Main(){
        folder=Path.Combine(Path.GetTempPath(),"PetLife-"+Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(folder);
        try{
            FirstSession();Opening();Timers();Recovery(false);Recovery(true);Training();Lessons();Ranks();
            Migration(1);Migration(2);Migration(3);Forms();Storage();AnatomyAndCosts();
            Career(false,0);Career(true,0);Career(false,4);Career(true,4);
            Console.WriteLine("PASS "+checks+" Pet Life assertions");
        }finally{Directory.Delete(folder,true);}
    }
}
