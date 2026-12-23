using System;
using System.IO;
using System.Runtime.CompilerServices;
using AlienPet.Abyss;

static class PetDays
{
    const string Seed="0123456789abcdef0123456789abcdef";
    static long now=1000000;
    static int checks;

    static void Check(bool ok,[CallerLineNumber]int line=0){
        if(!ok)throw new Exception("PetDays.cs line "+line+" at "+now);
        checks++;
    }
    static PetLifeModel New(string dir=null){
        var m=new PetLifeModel(dir,()=>now,Seed);
        m.Data.Age=4;m.Data.Intro=true;
        Check(m.Save()&&m.Data.PetDay==1);
        return m;
    }

    static void Timers(){
        for(int level=1;level<=90;level++){
            var m=New();var p=m.Data;
            p.XP=PetLifeModel.FloorXP(level);
            int seconds=Math.Min(3600,30+60*(level-1));
            Check(p.Level==level && m.SleepSeconds==seconds && m.Sleep());
            Check(m.Remaining==seconds && !m.Sleep() && !m.CanTrain);
            long id=p.SleepId;
            now+=seconds-1;m.Tick();
            Check(m.Remaining==1 && p.PetDay==1 && p.Sleeping);
            now++;
            // A delayed reward arrives exactly when the timer expires.
            Check(!m.SkipSleepForTest(id) && p.PetDay==2 && !p.Sleeping && p.Need[2]==100);
            Check(!m.Wake() && !m.SkipSleepForTest(id) && p.PetDay==2);
        }
    }

    static void Relaunch(string dir){
        var m=New(dir);
        // Two campaign rooms and a full dose of sunshine cross Lv2 together.
        Check(m.Begin(1,0) && m.Win() && m.Reward() && m.Data.XP==3);
        Check(m.Begin(1,1) && m.Win() && m.Reward() && m.Data.XP==9);
        m.Data.Need[2]=25;
        Check(!m.Sunbathe(6) && m.Data.Sun==6 && m.Save());
        m=new PetLifeModel(dir,()=>now,Seed);
        Check(m.Sunbathe(6) && m.SunLeft==0 && m.Data.Need[2]==55);
        Check(m.Data.XP==11 && m.Sleep() && m.Remaining==90);
        long cancelled=m.Data.SleepId;
        now+=37;
        m=new PetLifeModel(dir,()=>now,Seed);
        Check(m.Remaining==53 && m.Data.SleepId==cancelled && m.Wake());
        Check(!m.SkipSleepForTest(cancelled) && m.Data.Need[2]==55 && m.Data.PetDay==1 && !m.CanSun);
        Check(m.Sleep());
        long id=m.Data.SleepId;
        Check(!m.SkipSleepForTest(cancelled) && m.CanSkipSleep);
        string block=Path.Combine(dir,"coghe-life-"+((m.Data.Revision+1)&1)+".sav.tmp");
        Directory.CreateDirectory(block);
        try{Check(!m.SkipSleepForTest(id) && m.Error!=null);}
        finally{Directory.Delete(block);}
        Check(m.Data.PetDay==1 && m.Data.Sleeping && m.SunLeft==0 && m.Data.Need[2]==55);
        Check(m.SkipSleepForTest(id) && m.Error==null && m.Data.PetDay==2 && m.Data.Now==now);
        long xp=m.Data.XP;
        m=new PetLifeModel(dir,()=>now,Seed);
        Check(m.Data.Need[2]==100 && m.SunLeft==30 && !m.CanSun && !m.SkipSleepForTest(id));
        Check(m.Data.XP==xp && m.Data.PetDay==2 && m.Data.SleepCredit==45);
        Check(m.Begin(0) && m.Abandon() && m.Sunbathe(12));
        Check(m.Data.Need[2]==100 && m.SunLeft==0 && m.Sleep());
        long end=m.Data.SleepEnd;
        now=end+24*3600;
        m=new PetLifeModel(dir,()=>now,Seed);
        Check(!m.Data.Sleeping && m.Data.PetDay==3 && m.SunLeft==30 && m.CanSun);
        Check(!m.Sunbathe(5) && m.Sleep());
        long nextMorning=m.Data.SleepEnd;now=nextMorning;
        m=new PetLifeModel(dir,()=>now,Seed);
        Check(m.Data.PetDay==4 && m.Data.Sun==0 && m.Data.Need[2]==100);
        now-=3600;
        Check(!m.SkipSleepForTest(m.Data.SleepId) && m.Data.PetDay==4 && m.Data.Now==nextMorning);
    }

    static void Gates(){
        int[] days={1,1,1,2,3,5,8,12,17,23,30};
        var m=New();var p=m.Data;
        Check(days.Length==PetLifeModel.MaxStage+1);
        for(int i=1;i<days.Length;i++){
            var g=m.Goal;
            p.XP=g.XP;p.Wins=g.Fresh;p.Drops=g.Drops;p.Crystals=g.Crystals;
            for(int k=0;k<4;k++){p.Stats[k]=Math.Max(g.Min,p.Stats[k]);p.Need[k]=100;}
            p.Stats[0]+=Math.Max(0L,g.Total-m.Total);
            // Meet the campaign gate with a real clear before isolating the
            // date requirement. E8 opens the second chapter.
            for(int room=0;room<(i==1?3:1);room++){
                int next=m.NextCampaign;
                Check(m.Begin(1,next) && m.Win() && m.Reward() && m.LastCampaignXP>0);
            }
            Check(!m.NeedsCampaign && p.Wins==g.Fresh);
            long earned=p.XP;
            for(int k=0;k<4;k++)p.Need[k]=100;
            Check(m.NextMoltDay==days[i]);
            while(p.PetDay<days[i]){
                int before=p.PetDay;
                Check(!m.Ready && !m.Evolve() && p.Crystals==g.Crystals && p.Drops==g.Drops);
                // No energy grinding required when only the day gate remains.
                Check(m.Sleep() && m.SkipSleepForTest(p.SleepId));
                Check(p.PetDay==before+1 && p.XP==earned && now==p.Now);
            }
            Check(m.Ready && m.Evolve() && p.Stage==i && p.PetDay==days[i]);
        }
        Check(!m.Ready && !m.CanStartSleep);
    }
    static void Main(string[] args){
        Timers();Relaunch(args[0]);Gates();
        Console.WriteLine("PET_DAYS_MODEL_PASS "+checks+" checks, Lv1-90, E0-10, offline, save rollback and stale rewards");
    }
}
