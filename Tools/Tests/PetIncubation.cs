using System;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using AlienPet.Abyss;

internal static class IncubationChecks
{
    static int checks;
    static long now=1900000000;
    static string folder;
    static int[] durations={0,15,30,90,180,360,600,900,1500,2400,3600};
    static int[] limits={0,0,0,0,0,1,2,3,3,3,3};
    static int biggest;

    static void Check(bool value,[CallerLineNumber]int line=0){
        if(!value)throw new Exception("PetIncubation.cs line "+line);
        checks++;
    }
    static PetLifeModel Load(){
        var model=new PetLifeModel(folder,()=>now);
        Check(model.Error==null);
        return model;
    }
    static string FileName(long revision)=>Path.Combine(folder,"coghe-life-"+(revision&1)+".sav");
    static int Version(PetLifeModel model){
        var bytes=File.ReadAllBytes(FileName(model.Data.Revision));
        biggest=Math.Max(biggest,bytes.Length);
        return BitConverter.ToInt32(bytes,4);
    }
    static void Prepare(PetLifeModel m){
        var d=m.Data;
        d.Age=3;d.Intro=true;
        if(d.Stage==1)for(int i=0;i<4;i++)d.SetCampaignClears(i,1);
        var g=m.Goal;
        d.CampaignThisStage=true;
        d.XP=g.XP;d.PetDay=m.NextMoltDay;
        d.Drops=g.Drops+8;d.Reserved=g.Drops;
        d.Crystals=g.Crystals+4;d.Wins=g.Fresh;
        for(int i=0;i<4;i++){
            d.Need[i]=95;
            d.Stats[i]=Math.Max(d.Stats[i],g.Min);
        }
        d.Stats[d.Stage%4]+=Math.Max(0L,g.Total-m.Total);
        var ink=new PetInkMix();
        for(int i=0;i<ink.Inks.Length;i++)ink.Inks[i]=1+i;
        for(int i=0;i<ink.Amount.Length;i++)ink.Amount[i]=.25f;
        Check(m.SetInk(ink) && m.Ready);
        Check(Version(m)==16);
    }
    static void Journey(){
        long previous=0;
        int reductions=0;
        for(int n=1;n<=10;n++){
            var m=Load();
            Prepare(m);
            var g=m.Goal;
            var d=m.Data;
            var expected=m.Dna.GrowPet(d.Stats,d.Care,d.PeriodPlays,d.CareAverages()).Freeze();
            var needs=(double[])d.Need.Clone();
            long xp=d.XP;
            int day=d.PetDay;
            var ink=d.Ink.Copy();
            Check(m.BeginIncubation() && !m.BeginIncubation() && !m.Evolve());
            Check(Version(m)==17);
            long id=d.MoltId;
            Check(id>previous && d.Incubating && !d.HatchReveal && d.Stage==n-1);
            Check(d.Drops==8 && d.Crystals==4 && d.Reserved==0);
            Check(d.MoltDrops==g.Drops && d.MoltCrystals==g.Crystals);
            Check(!m.Hatch() && m.IncubationLeft==durations[n]);
            Check(!m.Feed(0) && !m.Soothe() && !m.Play(0) && !m.Sleep() && !m.Sunbathe(12));
            Check(!m.SetInk(new PetInkMix()) && !m.Begin(1,0) && !m.BeginArcade(0,0));
            Check(!m.CanCampaign && !m.CanTrain && !m.Ready);
            Check(!m.ShortenMolt(previous,0,now));
            // Eligible at offer time. The final callback arrives 8 seconds later.
            for(int i=0;i<limits[n];i++){
                m=Load();d=m.Data;
                Check(d.MoltId==id && d.MoltSkips==i && m.CanShortenMolt);
                foreach(int age in new[]{1,2,4}){
                    d.Age=age;
                    Check(!m.CanShortenMolt && !m.ShortenMolt(id,i,now));
                }
                d.Age=3;
                long accepted=now;
                if(i+1==limits[n])now+=8;
                Check(m.ShortenMolt(id,i,accepted));
                Check(!m.ShortenMolt(id,i,accepted));
                reductions++;
            }
            m=Load();d=m.Data;
            Check(!m.CanShortenMolt && !m.ShortenMolt(id,d.MoltSkips,now));
            Check(d.MoltSkips==limits[n]);
            Check(m.IncubationLeft==Math.Max(0,durations[n]-limits[n]*300-(limits[n]>0?8:0)));
            now+=m.IncubationLeft;
            m=Load();d=m.Data;
            Check(d.Need.SequenceEqual(needs) && d.PetDay==day && d.XP==xp);
            Check(d.Stage==n-1 && d.Incubating && m.IncubationLeft==0 && !m.Ready);
            if(n<=2)Check(d.Toys[PetLifeModel.Gift(n)]==0);
            Check(m.Hatch() && !m.Hatch() && d.Album.Count==n+1);
            Check(d.HatchReveal && !d.Incubating && d.Drops==8 && d.Crystals==4);
            Check(Version(m)==17);
            m=Load();d=m.Data;
            Check(d.HatchReveal && d.Stage==n && !m.Hatch());
            Check(d.Album[n].Genes.SequenceEqual(expected) && ink.SameAs(d.Album[n].Ink));
            if(n<=2)Check(d.Toys[PetLifeModel.Gift(n)]==1);
            Check(m.AcknowledgeHatch() && !m.AcknowledgeHatch());
            Check(Version(m)==16);
            Check(!Load().Data.HatchReveal);
            previous=id;
        }
        Check(reductions==15 && biggest<=16384);
    }
    static void Absence(){
        var m=Load();
        Prepare(m);
        now+=900; m.Tick();
        double food=m.Data.Need[0];
        Check(m.BeginIncubation());
        now-=400;
        m.Tick();
        Check(m.IncubationLeft==15);
        now+=400+15+3600;
        m=Load();
        Check(Math.Abs(m.Data.Need[0]-(food-3))<1e-6);
        now+=4*86400;
        m=Load();
        Check(m.Data.Recovery==1 && m.Hatch() && m.Data.Stage==1);
        Check(m.AcknowledgeHatch() && m.Data.Recovery==1);
    }
    static void Recovery(){
        var m=Load();
        Prepare(m);
        int drops=m.Data.Drops;
        string block=FileName(m.Data.Revision+1)+".tmp";
        Directory.CreateDirectory(block);
        Check(!m.BeginIncubation() && !m.Data.Incubating && m.Data.Drops==drops);
        Directory.Delete(block);
        Check(m.BeginIncubation());
        long id=m.Data.MoltId;
        Check(m.Save());
        File.WriteAllText(FileName(m.Data.Revision),"torn");
        m=Load();
        Check(m.Data.MoltId==id && m.Data.Drops==8);
        now+=15;
        block=FileName(m.Data.Revision+1)+".tmp";
        Directory.CreateDirectory(block);
        Check(!m.Hatch() && m.Data.Incubating && m.Data.Stage==0);
        Directory.Delete(block);
        Check(m.Hatch() && m.Data.Stage==1 && m.Data.Drops==8);
    }
    static void Main(string[] args){
        folder=Path.Combine(args[0],"journey");Journey();
        folder=Path.Combine(args[0],"absence");Absence();
        folder=Path.Combine(args[0],"io");Recovery();
        Console.WriteLine("PET_INCUBATION_PASS {0} checks E1-E10, 15 earned, peak {1} bytes",checks,biggest);
    }
}
