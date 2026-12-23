using System;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using AlienPet.Abyss;

// All archives live in the shell runner's temporary directory.
static class PetCareHistory
{
    const string Seed="0123456789abcdef0123456789abcdef";
    const int Hour=3600;
    static long now;
    static int checks;
    static void Check(bool ok,[CallerLineNumber] int line=0){
        if(!ok)throw new Exception("PetCareHistory.cs line "+line+", clock "+now);
        checks++;
    }
    static void Near(double actual,double expected){
        Check(Math.Abs(actual-expected)<1e-7*Math.Max(1,expected));
    }
    static PetLifeModel New(string dir=null){
        now=1000000;
        var m=new PetLifeModel(dir,()=>now,Seed);
        m.Data.Age=4;m.Data.Intro=true;
        Check(m.Save());
        return m;
    }
    static PetLifeModel Reload(string dir){
        var m=new PetLifeModel(dir,()=>now);
        Check(m.Error==null && m.Data.Seed==Seed && m.Data.Intro);
        return m;
    }
    static void Bath(PetLifeModel m){
        for(int i=0;i<3;i++)for(int j=0;j<(i==2?2:3);j++)Check(m.Wash(i,j,true));
    }
    static void Guided(int freeSeconds){
        now=-42;
        var m=new PetLifeModel(null,()=>now,Seed);
        Check(m.Data.Now==0);
        now=1000000;
        m.Data.Age=4;
        Check(m.StartGlassStory());
        for(int i=0;i<3;i++){
            now+=90*Hour;
            m.Tick();
            Check(m.CompleteGlassRoom(i));
        }
        Check(m.NoticeHunger() && m.Feed(0));
        Bath(m);
        now+=100*Hour;
        Check(m.Play(0) && m.Ready && m.Data.Recovery==0);
        Check(m.Data.CareSeconds==0 && m.Data.CareAverages().SequenceEqual(new[]{50,50,50,50}));
        now+=freeSeconds;m.Tick();
        if(freeSeconds==1)Check(m.Data.CareAverages().SequenceEqual(new[]{87,87,87,87}));
        if(freeSeconds==60)Check(m.Data.CareAverages().SequenceEqual(new[]{79,100,84,85}));
        var expected=m.Dna.GrowPet(m.Data.Stats,m.Data.Care,m.Data.PeriodPlays,m.Data.CareAverages());
        Check(m.Evolve() && m.Dna.CareKind==(freeSeconds==60?1:4) && m.Dna.Freeze().SequenceEqual(expected.Freeze()));
    }
    static void Intervals(){
        var m=New();
        now+=600+97*Hour;
        m.Tick();
        var p=m.Data;
        Check(p.CareSeconds==600+97*Hour && p.Recovery==1);
        double[] emptyHours={15,30,90,22.5};
        for(int i=0;i<4;i++)Near(p.CareIntegral[i],(i==2?90:45)*(600+0.5*Hour*emptyHours[i]));
        // A long offline interval and foreground ticking agree even after
        // each need hits zero at a different time.
        var live=New();
        for(int i=0;i<p.CareSeconds;i++){now++;live.Tick();}
        for(int i=0;i<4;i++)Near(live.Data.CareIntegral[i],p.CareIntegral[i]);
        Check(live.Data.CareAverages().SequenceEqual(p.CareAverages()));
        now-=48*Hour;
        live.Tick();
        Check(live.Data.CareSeconds==p.CareSeconds);
        // The 10-minute grace period straddles the second tick.
        m=New();now+=300;m.Tick();
        Check(m.Feed(0));
        now+=300+Hour;m.Tick();
        Near(m.Data.CareIntegral[0],300*45+300*80+Hour*78.5);
        Check(!m.Evolve() && m.Data.CareSeconds==600+Hour);
        m=New();Check(m.Feed(0) && m.Begin(1,0) && m.Data.Run.Campaign);
        now+=200;
        Check(m.Refund() && m.Data.Need[0]==80 && m.Data.CareAverages()[0]==76);
    }
    static void Sleep(string dir){
        var m=New(dir);
        Check(m.Sleep() && m.Remaining==30);
        now+=2*Hour;
        m=Reload(dir);
        Check(!m.Data.Sleeping && m.Data.PetDay==2 && m.Data.CareSeconds==2*Hour);
        // The Lv1 nap finishes inside the ten minutes of grace. Decay
        // starts only once that grace expires, even on one offline Tick.
        double decay=2*Hour-600;
        Near(m.Data.Need[2],100-decay/Hour);
        Near(m.Data.CareIntegral[2],90*30+100*(2*Hour-30)-0.5*decay*decay/Hour);
        var area=m.Data.CareIntegral.ToArray();
        for(int j=0;j<5;j++){
            now-=60;m=Reload(dir);
            Check(m.Save() && m.Data.CareSeconds==2*Hour && m.Data.CareIntegral.SequenceEqual(area));
        }
        now+=300;m.Tick();
        Check(m.Data.CareIntegral.SequenceEqual(area));
    }
    static void Prepare(PetLifeModel m,bool early){
        for(int room=0;room<3;room++)
            Check(m.Begin(1,room) && m.Win() && m.Reward() && m.LastCampaignXP==PetLifeModel.FirstCampaignXP(room));
        if(!early)now+=400;
        Check(m.Feed(0));Bath(m);Check(m.Play(0,true));
        if(early)now+=400;
        Check(m.Begin(0) && m.Win() && m.Reward() && m.Ready);
    }
    static void FiveOutcomes(){
        // Same seed, three campaign clears, three drills and the same final needs. Change
        // only which action comes before the wait. All five outcomes are
        // reachable without assigning scores directly to the profile.
        int[] baseline=null;
        for(int kind=0;kind<5;kind++){
            var m=New();
            for(int room=0;room<2;room++)Check(m.Begin(1,room) && m.Win() && m.Reward());
            Check(m.Sleep() && m.SkipSleepForTest(m.Data.SleepId));
            Check(m.Feed(0));
            Check(m.Begin(1,2) && m.Win() && m.Reward());
            for(int i=0;i<3;i++)Check(m.Begin(0) && m.Win() && m.Reward());
            for(int pass=0;pass<2;pass++){
                if(pass==1)now+=400;
                for(int i=0;i<4;i++){
                    if((kind==i || kind==4)!=(pass==0))continue;
                    if(i==0)Check(m.Feed(0));
                    if(i==1)Bath(m);
                    if(i==2)Check(m.Sunbathe(12));
                    if(i==3)Check(m.Play(0));
                }
            }
            m.Tick();
            Check(m.Data.Need.SequenceEqual(new double[]{91,100,100,85}));
            var averages=m.Data.CareAverages();
            Check(m.Evolve() && m.Dna.CareKind==kind);
            var recipe=m.Dna.Freeze();
            if(baseline==null)baseline=recipe.Take(Lineage.PetRecipeSize).ToArray();
            Check(recipe.Take(Lineage.PetRecipeSize).SequenceEqual(baseline));
            Check(recipe.Skip(Lineage.PetRecipeSize).SequenceEqual(averages));
        }
    }
    static void Molt(string dir){
        var early=New();Prepare(early,true);
        var late=New(dir);Prepare(late,false);
        var p=late.Data;
        Check(early.Data.Need.SequenceEqual(p.Need) && early.Data.Care.SequenceEqual(p.Care) &&
            early.Data.Stats.SequenceEqual(p.Stats) && early.Data.ToyPlays.SequenceEqual(p.ToyPlays));
        Check(early.Data.CareAverages().SequenceEqual(new[]{68,100,72,85}));
        Check(p.CareAverages().SequenceEqual(new[]{33,36,72,45}));
        var expected=late.Dna.GrowPet(p.Stats,p.Care,p.PeriodPlays,p.CareAverages()).Freeze();
        string block=Path.Combine(dir,"coghe-life-"+((p.Revision+1)&1)+".sav.tmp");
        Directory.CreateDirectory(block);
        Check(!late.Evolve() && late.Error!=null && late.Data.Stage==0);
        Directory.Delete(block);
        late=Reload(dir);
        Check(late.Data.CareSeconds==400 && late.Data.CareAverages().SequenceEqual(new[]{33,36,72,45}));
        Check(early.Evolve() && late.Evolve() && late.Data.CareSeconds==0 && late.Data.CareIntegral.All(x=>x==0));
        Check(expected[0]==3 && expected.Length==33 && late.Dna.Freeze().SequenceEqual(expected));
        Check(!early.Dna.Freeze().SequenceEqual(expected));
        now+=100;
        late=Reload(dir);
        Check(late.Data.CareSeconds==100 && late.Data.CareAverages().SequenceEqual(new[]{64,97,66,85}));
        Check(late.Feed(0) && Reload(dir).At(1).Freeze().SequenceEqual(expected));
    }
    static void Upgrade(string dir){
        var m=New(dir);Prepare(m,true);
        Check(m.Evolve());
        // Rebuild the v7 layout with a frozen species recipe and active arcade run.
        Check(m.BeginArcade(1,0));
        var p=m.Data;
        var legacy=p.Album[1].Genes.Take(Lineage.PetRecipeSize).ToArray();
        legacy[0]=2;p.Album[1].Genes=legacy;
        var store=new PetArchive(dir);
        store.Write(p);
        const int v8=sizeof(long)+4*sizeof(double);
        const int v9=sizeof(int)+sizeof(long)+sizeof(int); // day, sleep start, active run cost
        const int v10=5*sizeof(int)+2*sizeof(long)+sizeof(bool) // campaign counters, rotation and access
            +2*5*4*sizeof(int)+sizeof(bool)+sizeof(int); // agility records and active run
        Check(BitConverter.ToInt32(store.Previous,4)==16 && p.Ink.Empty && p.Album.All(page=>page.Ink.Empty));
        int v11=1+p.Album.Count;
        const int v12=1+5*PetArchiveFixture.LegacyRooms;
        var v14=PetArchiveFixture.OldXP(store.Previous,p,7);
        var raw=v14.Take(v14.Length-v8-v9-v10-v11-v12-sizeof(byte)-11).ToArray();
        BitConverter.GetBytes(7).CopyTo(raw,4);
        using(var hash=System.Security.Cryptography.SHA256.Create())
            hash.ComputeHash(raw,0,raw.Length-32).CopyTo(raw,raw.Length-32);
        File.WriteAllBytes(Path.Combine(dir,"coghe-life-"+(p.Revision&1)+".sav"),raw);
        m=Reload(dir);
        Check(m.Dna.Freeze().SequenceEqual(legacy) && m.Data.CareSeconds==0 && m.Data.Run.Id==p.Run.Id);
        Check(m.Data.Run.EnergyCost==12 && m.Data.Run.Legacy && m.Data.CampaignWins==3);
        now+=60;
        Check(m.Win() && m.Reward() && m.LastTrainingUnits==1 && m.Begin(0) && m.Win() && m.Reward());
        Check(m.NeedsCampaign && m.Begin(1,3) && m.Win() && m.Reward() && m.LastCampaignXP==21);
        Check(m.Feed(0) && m.Sunbathe(12));
        Check(m.Data.CareSeconds==60 && m.Evolve());
        m=Reload(dir);
        Check(m.At(1).Freeze().SequenceEqual(legacy) && m.At(2).Freeze()[0]==3);
        m.Data.CareIntegral[0]=double.NaN;
        Check(!m.Save() && m.Data.Stage==2);
        m.Data.CareIntegral[2]=1;
        Check(!m.Save() && m.Data.CareIntegral[2]==0);
        m.Data.CareSeconds=1;
        Check(!m.Save() && m.Data.CareSeconds==0);
    }
    static void RestoreAllStages(){
        // Alternate the winning habit every molt. A tie or five-point lead is
        // balanced. At six points the leading habit is expressed.
        var form=Lineage.HatchPet(Seed);
        var restored=form;
        for(int stage=1;stage<=PetLifeModel.MaxStage;stage++){
            int lead=(stage-1)%4;
            int[] means={71,71,71,71};
            var totals=new long[]{10*stage,8*stage,9*stage,4*stage};
            means[lead]+=5;
            Check(form.GrowPet(totals,new long[8],new int[9],means).CareKind==4);
            means[lead]++;
            var before=form.Freeze();
            var next=form.GrowPet(totals,new long[8],new int[9],means);
            means[lead]=0;
            Check(next.CareKind==lead && next.CareLevel(lead)==77 && form.Freeze().SequenceEqual(before));
            var genes=next.Freeze();
            restored=new Lineage(Seed,stage,next.Family,totals,genes,restored);
            Check(restored.CareKind==lead && restored.CareBond==next.CareBond && genes.SequenceEqual(restored.Freeze()));
            for(int i=0;i<4;i++){
                Check(restored.CareLevel(i)==next.CareLevel(i));
                Check(restored.Resonance(i)==next.Resonance(i) && (uint)next.Resonance(i)<=100);
            }
            genes[Lineage.PetRecipeSize+lead]=101;
            bool rejected=false;
            try{new Lineage(Seed,stage,next.Family,totals,genes,restored.Previous);}
            catch(ArgumentException){rejected=true;}
            Check(rejected && restored.CareLevel(lead)==77);
            form=next;
        }
    }
    public static void Main(string[] args){
        Guided(0);Guided(1);Guided(60);Intervals();
        FiveOutcomes();RestoreAllStages();
        Sleep(Path.Combine(args[0],"nap"));
        Molt(Path.Combine(args[0],"molt"));
        Upgrade(Path.Combine(args[0],"upgrade"));
        Console.WriteLine("Pet care history: "+checks+" checks passed (guided intro, decay, naps, rollback, v7 upgrade, mixed album).");
    }
}
