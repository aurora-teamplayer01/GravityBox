// New-profile milestones. Supply the same room / drill callbacks as gameplay.
// The tests never touch an installed app or synthesize an ad completion.
using System;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using AlienPet.Abyss;

internal sealed class PetGrowth {
    static int checks;
    long now=1000000;
    PetLifeModel m;
    PetState d=>m.Data;
    readonly string dir;
    const string Seed="d4b3ac6701024906a3a44510e5d1bce0";
    static void Check(bool ok,[CallerLineNumber]int line=0){
        if(!ok)throw new Exception("PetGrowth assertion at "+line);
        checks++;
    }
    PetGrowth(string folder){
        dir=folder;Reload();d.Age=3;
        Check(m.StartGlassStory() && d.Paced && m.Goal.XP==30);
        for(int i=0;i<3;i++)Check(m.CompleteGlassRoom(i));
        Check(m.NoticeHunger() && m.Feed(0));
        Bath();
        Check(m.Play(0) && m.Ready && m.Goal.Fresh==1 && d.Level==3);
        Hatch();
    }
    void Reload(){
        m=new PetLifeModel(dir,()=>now,Seed);
        Check(m.Error==null && d.Seed==Seed);
    }
    void Bath(){
        for(int i=0;i<3;i++)for(int j=0;j<(i==2?2:3);j++)Check(m.Wash(i,j));
    }
    void Hatch(){
        int old=d.Stage,coins=d.Drops-m.Goal.Drops,gems=d.Crystals-m.Goal.Crystals;
        Check(m.Ready && m.BeginIncubation() && !m.Ready);
        long xp=d.XP;
        Reload();
        Check(d.Incubating && m.IncubationLeft==PetLifeModel.IncubationTime(old+1));
        Check(!m.Hatch() && !m.BeginIncubation());
        now+=m.IncubationLeft;
        Check(d.XP==xp && m.Hatch() && !m.Hatch());
        Reload();
        Check(d.HatchReveal && d.Stage==old+1 && d.XP==xp && d.Wins==0 && !m.Ready);
        Check(d.Drops==coins && d.Crystals==gems);
        Check(m.AcknowledgeHatch() && !m.AcknowledgeHatch());
    }
    void Home(){
        if(d.Need[0]<65)Check(m.Feed(0));
        if(d.Need[1]<65)Bath();
        if(d.Need[3]<65)Check(m.Play(0));
    }
    void Nap(){
        Check(m.Sleep());
        long before=d.XP;
        now+=m.Remaining;m.Tick();
        Check(!d.Sleeping && d.XP>=before && d.XP-before<=2*PetLifeModel.CareXP);
    }
    void Round(bool room,int index){
        Check(room?m.Begin(1,index):m.BeginArcade(index,0));
        string token=d.Run.Id;
        Check(m.Win(token));
        long before=d.XP;
        Check(m.Reward(-1,token) && !m.Reward(-1,token));
        Check(d.XP-before==(room?m.LastCampaignXP:m.LastTrainingXP));
        if(!room && d.Stage==1)Check(m.LastTrainingXP==(d.TrainingWins<=7?2:0));
    }
    // Reconstruct a v21 household from this test save. The old layout has
    // an eight-byte timer before the optional checkpoint and no E1 XP bonus.
    // Keep the live test run untouched and open the upgraded file twice.
    void Upgrade21(int credit){
        Check(!d.Incubating && !d.HatchReveal && d.XP>=credit);
        string copy=Path.Combine(dir,"legacy-"+d.Revision);
        var archive=new PetArchive(copy);
        long bank=d.XP;
        try{d.XP-=credit;archive.Write(d);}
        finally{d.XP=bank;}
        byte[] fresh=archive.Previous;
        Check(BitConverter.ToInt32(fresh,4)==22);
        int trailer=d.Run?.AirStop>0?1:0;
        int pos=fresh.Length-32-trailer;
        byte[] old=new byte[fresh.Length+8];
        Array.Copy(fresh,old,pos);
        BitConverter.GetBytes(21).CopyTo(old,4);
        BitConverter.GetBytes(332d).CopyTo(old,pos);
        Array.Copy(fresh,pos,old,pos+8,trailer);
        using(var hash=SHA256.Create())hash.ComputeHash(old,0,old.Length-32).CopyTo(old,old.Length-32);
        File.WriteAllBytes(Path.Combine(copy,"coghe-life-"+(d.Revision&1)+".sav"),old);
        for(int i=0;i<2;i++){
            var updated=new PetLifeModel(copy,()=>now,Seed);
            var u=updated.Data;
            Check(updated.Error==null && u.Paced && u.XP==bank && u.Stage==d.Stage && u.PetDay==d.PetDay);
            Check(u.Drops==d.Drops && u.Crystals==d.Crystals && u.TrainingWins==d.TrainingWins);
            Check(u.Run?.AirStop==d.Run?.AirStop && updated.Ready==m.Ready && updated.Save());
        }
    }
    void Test(){
        Check(m.Goal.XP==125 && m.Goal.Fresh==8 && m.Goal.Level==4 && m.NextMoltDay==2);
        Check(m.Unlocked(1,3) && m.RoomStage(5)==1 && m.RoomStage(6)==2);
        Check(m.Save());now+=3600;Reload();
        Check(d.Paced && d.XP==30 && m.FirstDrillsLeft==7 && !m.Ready);
        Round(true,3);Check(!m.Unlocked(1,4) && m.GrowthRoom==3);
        Round(false,0);Check(m.Unlocked(1,4) && m.GrowthRoom==4);
        Upgrade21(2);
        Round(true,4);Check(!m.Unlocked(1,5));
        Round(false,1);Round(false,2);
        Check(m.Unlocked(1,5) && m.NeedsCampaign && !m.Evolve());
        for(int i=0;i<4;i++)Round(false,i);
        Check(d.Wins==8 && d.Crystals==8 && !m.Ready && d.Stats.Min()>=2);
        Home();Nap();
        Check(!m.BeginIncubation() && m.NeedsCampaign);
        Round(true,5);Check(!m.Unlocked(1,6) && !m.NeedsCampaign);
        Home();Check(d.Need.Min()>=60 && d.PetDay==2);
        Check(m.Save());Reload();
        Check(m.Ready && d.XP>=125 && m.FirstDrillsLeft==0 && m.TrainingXPLeft==0 && m.GrowthRoom==5);
        Upgrade21(14);
        Round(false,2);
        Home();if(d.Need[2]<60)Nap();
        Check(m.Ready && m.LastTrainingXP==0 && d.TrainingWins==8);
        Upgrade21(14);
        CheckXPBoundary();
        Hatch();
        Check(m.TrainingXPLeft==4 && m.Unlocked(1,6));
        // The thresholds fit in the rooms available to the previous form.
        int[] goals={0,30,125,700,1900,4100,16000,65000,140000,285000,365000};
        int[] units={0,1,8,11,18,28,42,60,80,102,130};
        int[] days={1,1,2,4,7,11,16,23,32,43,56};
        int drill=0;
        for(int stage=3;stage<=10;stage++){
            Check(m.Goal.XP==goals[stage] && m.Goal.Level==PetLifeModel.LevelForXP(m.Goal.XP) && m.NextMoltDay==days[stage]);
            Check(m.Goal.Fresh==units[stage] && m.Goal.Crystals==units[stage] && m.Goal.Drops==3*units[stage]);
            Check(m.NeedsCampaign && !m.Ready);
            for(int guard=0;guard<500;guard++){
                Home();if(d.Need[2]<12)Nap();
                if(m.Unlocked(1,m.NextCampaign) && (!m.Cleared(1,m.NextCampaign)||m.NeedsCampaign||d.XP<m.Goal.XP)){
                    if(m.NextCampaign==10){
                        Check(m.Begin(1,10));d.Run.AirStop=129;Check(m.Save());Reload();
                        Check(d.Run.AirStop==129 && d.Paced);
                        Upgrade21(0);
                    }
                    Round(true,m.NextCampaign);
                }else Round(false,drill++%4);
                if(!m.NeedsCampaign && d.Wins>=m.Goal.Fresh && d.XP>=m.Goal.XP && d.Stats.Min()>=m.Goal.Min)break;
            }
            Home();
            while(d.PetDay<m.NextMoltDay || d.Need[2]<60)Nap();
            Home();
            Check(m.Ready && d.Wins>=units[stage] && !m.NeedsCampaign);
            CheckXPBoundary();
            Hatch();
        }
        Check(d.Stage==10 && d.Album.Count==11 && m.FirstDrillsLeft==0);
        Check(!m.Ready && !m.Evolve() && m.Cleared(1,49) && m.GrowthRoom==49);
        Console.WriteLine("PET_GROWTH_PASS "+checks+" checks. All 50 room awards, E0–E10, day, XP gates, save, checkpoint, egg and hatch.");
    }
    void CheckXPBoundary(){
        long bank=d.XP;
        int goal=m.Goal.XP;
        Check(bank>=goal && m.Ready);
        d.XP=goal-1;
        Check(!m.Ready && !m.BeginIncubation());
        d.XP=goal;
        Check(m.Ready);
        d.XP=bank;
    }
    public static void Main(string[] args){new PetGrowth(args[0]).Test();}
}
