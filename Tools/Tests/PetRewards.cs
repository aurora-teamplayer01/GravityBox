using System;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using AlienPet.Abyss;

internal static class RewardChecks
{
    static long now=1800000000;
    static string root,folder;
    static int checks;
    static int rooms;
    static int Expected(int legacy)=>rooms==50?20:rooms==40?19:legacy;
    static void Check(bool ok,[CallerLineNumber]int line=0){
        if(!ok)throw new Exception("PetRewards.cs line "+line);
        checks++;
    }
    static PetLifeModel Load(){
        var m=new PetLifeModel(folder,()=>now);
        Check(m.Error==null);
        return m;
    }
    static PetLifeModel Fresh(string name,int age=3){
        folder=Path.Combine(root,name);
        var m=Load();
        PetCampaignTrial.Prepare(m,age);
        m.Data.CampaignAccess=(1L<<rooms)-1; // Simulate each Ad Lab catalog.
        Check(m.Save() && Version(m)==Expected(16));
        return m;
    }
    static string Slot(long revision)=>Path.Combine(folder,"coghe-life-"+(revision&1)+".sav");
    static int Version(PetLifeModel m)=>BitConverter.ToInt32(File.ReadAllBytes(Slot(m.Data.Revision)),4);
    static void BlockWrite(PetLifeModel m,Func<bool> action){
        long revision=m.Data.Revision;
        string path=Slot(revision+1)+".tmp";
        Directory.CreateDirectory(path);
        try{Check(!action() && m.Data.Revision==revision);}
        finally{Directory.Delete(path);}
    }
    static string Finish(PetLifeModel m){
        string id=m.Data.Run.Id;
        Check(!m.DoubleWin(id) && m.Win(id) && !m.DoubleWin(id));
        Check(m.Reward(id:id) && !m.Reward(id:id));
        return id;
    }
    static void Wins(){
        var m=Fresh("victory");
        for(int room=0;room<4;room++){
            Check(m.Begin(1,room));
            m.Data.Run.Lights=room==3?3:7;
            Check(!m.DoubleWin(Finish(m)));
        }
        Check(m.Begin(1,3));
        int drops=m.Data.Drops;
        m.Data.Run.Lights=7;
        string id=Finish(m);
        Check(m.CanDoubleWin(id) && !m.DoubleWin(null) && !m.DoubleWin("stale"));
        Check(m.BonusDrops==3 && m.BonusCrystals==0 && m.Data.Drops==drops+3);
        long xp=m.Data.XP;
        int wins=m.Data.CampaignWins;
        BlockWrite(m,()=>m.DoubleWin(id));
        Check(m.Data.Drops==drops+3 && m.CanDoubleWin(id));
        Check(m.DoubleWin(id) && !m.DoubleWin(id));
        m=Load();
        Check(!m.DoubleWin(id) && m.Data.Drops==drops+6 && m.Data.XP==xp &&
            m.Data.CampaignWins==wins && m.Data.BestStars[3]==3 && Version(m)==Expected(16));
        Check(m.Begin(1,3,true));
        m.Data.Run.Lights=7;
        Check(!m.DoubleWin(Finish(m)));

        // Test both the first x3 and the regular training grants with real receipts.
        m=Fresh("training");
        foreach(int units in new[]{3,1}){
            drops=m.Data.Drops;
            int crystals=m.Data.Crystals;
            Check(units==3?m.BeginArcade(1,0,0):m.Begin(0));
            id=Finish(m);
            xp=m.Data.XP;
            int reserved=m.Data.Reserved;
            wins=m.Data.TrainingWins;
            var stats=m.Data.Stats.ToArray();
            Check(m.BonusDrops==5*units && m.BonusCrystals==units);
            Check(m.DoubleWin(id) && !m.DoubleWin(id));
            m=Load();
            Check(!m.DoubleWin(id) && m.Data.Drops==drops+10*units &&
                m.Data.Crystals==crystals+2*units && m.Data.Reserved==reserved &&
                m.Data.TrainingWins==wins && m.Data.XP==xp && m.Data.Stats.SequenceEqual(stats));
        }
        Check(m.BeginArcade(0,0));
        id=Finish(m);
        BlockWrite(m,()=>m.BeginArcade(0,0));
        Check(m.CanDoubleWin(id));
        m.Data.Age=4;
        Check(!m.CanDoubleWin(id) && !m.DoubleWin(id));
        m.Data.Age=3;
        Check(m.CanDoubleWin(id) && m.BeginArcade(0,0) && m.Abandon() && !m.DoubleWin(id));
        Check(m.BeginArcade(0,0));
        id=Finish(m);
        Check(m.CanDoubleWin(id) && !Load().DoubleWin(id));
    }
    static void Daily(){
        var m=Fresh("daily");
        long day=m.RewardDay,xp=m.Data.XP;
        int drops=m.Data.Drops;
        Check(!m.DoubleGift(day));
        BlockWrite(m,m.ClaimGift);
        Check(m.CanClaimGift && m.Data.Drops==drops && m.ClaimGift() && !m.ClaimGift());
        m=Load();
        Check(Version(m)==Expected(18) && m.Data.Drops==drops+10 && !m.DoubleGift(day-1));
        BlockWrite(m,()=>m.DoubleGift(day));
        Check(m.DoubleGift(day) && !m.DoubleGift(day));
        m.Data.Need[2]=PetLifeModel.TrainingCost;
        Check(!m.RefillEnergy(day));
        m.Data.Need[2]=5;
        Check(m.Save() && !m.RefillEnergy(day+1));
        BlockWrite(m,()=>m.RefillEnergy(day));
        Check(m.Data.Need[2]==5 && m.RefillEnergy(day) && m.Data.Need[2]==35 && m.Data.XP==xp);
        m.Data.Need[2]=0;
        Check(m.Save());
        m=Load();
        Check(m.Data.Drops==drops+20 && !m.ClaimGift() && !m.DoubleGift(day) && !m.RefillEnergy(day));
        long saved=now;
        now-=86400;
        m=Load();
        Check(!m.CanClaimGift && !m.CanRefillEnergy);
        now=saved+86400;
        m=Load();
        Check(m.RewardDay==day+1 && !m.RefillEnergy(day) && m.RefillEnergy(day+1));
        Check(m.ClaimGift() && !m.DoubleGift(day) && m.DoubleGift(day+1) && m.Data.Drops==drops+40);
    }
    static void Sleep(){
        var m=Fresh("sleep");
        int start=m.Data.PetDay;
        m.Data.Need[2]=5;
        Check(m.Sleep() && !m.CanRefillEnergy && !m.CanClaimGift);
        long sleep=m.Data.SleepId;
        Check(m.CanRewardSleep && !m.RewardSleep(sleep-1));
        Check(m.RewardSleep(sleep) && !m.RewardSleep(sleep) && m.Data.PetDay==start+1);
        m.Data.Need[2]=25;
        Check(m.Sleep() && !m.RewardSleep(sleep));
        sleep=m.Data.SleepId;
        now+=m.Remaining+1;
        Check(!m.RewardSleep(sleep) && !m.Data.Sleeping && m.Data.PetDay==start+2);
        m=Load();
        Check(!m.RewardSleep(sleep) && m.Data.PetDay==start+2);
    }
    static void Revive(){
        var m=Fresh("revive");
        Check(m.Begin(1,rooms==30?15:rooms-1));
        var r=m.Data.Run;
        byte stop=(byte)(rooms==50?129:1);
        r.Booster=1;r.Lights=5;r.AirStop=stop;
        string id=r.Id;
        double energy=m.Data.Need[2];
        Check(!m.Revive(id) && m.FailDive(1) && !m.Revive("stale"));
        BlockWrite(m,()=>m.Revive(id));
        Check(!m.Data.Run.Revived && m.Data.Run.Defeat==1 && m.Data.Run.AirStop==stop);
        Check(m.Revive(id) && !m.Revive(id));
        m=Load();
        r=m.Data.Run;
        Check(Version(m)==Expected(18) && r.Revived && r.Defeat==0 && r.Id==id && r.AirStop==stop &&
            r.Lights==5 && r.Booster==1 && m.Data.Need[2]==energy);
        Check(m.FailDive(2) && !m.Revive(id) && m.ResetChamber() && m.FailDive(2) && !m.Revive(id));
        Check(m.Abandon(id) && m.Begin(1,11) && m.FailDive(3));
        Check(!m.Revive(id) && m.Revive(m.Data.Run.Id));
        Check(Load().Data.Run.Revived && m.Data.Run.AirStop==0);
    }
    static void Protection(){
        folder=Path.Combine(root,"intro");
        var m=Load();
        Check(!m.CanClaimGift);
        m.Data.Age=3;
        Check(m.StartGlassStory() && !m.CanClaimGift);
        Check(!PetLifeModel.TrainingLab().CanClaimGift);
        foreach(int age in new[]{1,2,4}){
            m=Fresh("age"+age,age);
            Check(m.ClaimGift() && !m.DoubleGift(m.RewardDay));
            Check(m.BeginArcade(0,0) && !m.DoubleWin(Finish(m)));
            Check(m.Begin(1,15) && m.FailDive(2) && !m.Revive(m.Data.Run.Id) && m.Abandon());
            m.Data.Need[2]=2;
            Check(!m.RefillEnergy(m.RewardDay) && m.Sleep() && !m.RewardSleep(m.Data.SleepId));
        }
    }
    static void Ready(PetLifeModel m){
        var p=m.Data;
        var g=m.Goal;
        p.XP=g.XP;p.Wins=g.Fresh;p.Drops=g.Drops+50;p.Crystals=g.Crystals;
        p.PetDay=m.NextMoltDay;p.CampaignThisStage=true;
        for(int i=0;i<4;i++)p.Stats[i]=Math.Max(g.Min,p.Stats[i]);
        p.Stats[1]+=Math.Max(0L,g.Total-m.Total);
        Check(m.Ready);
    }
    static void Incubation(){
        var m=Fresh("egg");
        Ready(m);
        Check(m.ClaimGift() && m.BeginIncubation());
        m=Load();
        Check(Version(m)==Expected(18) && m.Data.Incubating && !m.CanDoubleGift);
        now+=m.IncubationLeft;
        Check(m.Hatch());
        m=Load();
        Check(m.Data.HatchReveal && !m.CanDoubleGift && m.AcknowledgeHatch());
        Check(!m.ClaimGift() && m.DoubleGift(m.RewardDay) && !Load().CanDoubleGift);
    }
    static void MaxStage(){
        var m=Fresh("endgame");
        Check(m.ClaimGift() && m.BeginArcade(2,0));
        string old=Finish(m);
        Check(m.CanDoubleWin(old));
        while(m.Data.Stage<PetLifeModel.MaxStage){
            Ready(m);
            Check(m.Evolve() && !m.DoubleWin(old));
        }
        m=Load();
        Check(Version(m)==Expected(18) && m.Data.Stage==PetLifeModel.MaxStage && m.BeginArcade(2,0));
        int crystals=m.Data.Crystals;
        string id=Finish(m);
        Check(m.BonusCrystals==0 && m.BonusDrops==5 && m.DoubleWin(id) && Load().Data.Crystals==crystals);
    }
    public static void Main(string[] args){
        foreach(int catalog in new[]{30,40,50}){
            rooms=catalog;
            root=Path.Combine(args[0],rooms.ToString());
            Wins();Daily();Sleep();Revive();Protection();Incubation();MaxStage();
        }
        Console.WriteLine("PET_REWARDS_PASS "+checks+" checks");
    }
}
