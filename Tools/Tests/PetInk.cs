using System;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using AlienPet.Abyss;

internal static class PetInkChecks
{
    static int checks;
    static void Check(bool ok,[CallerLineNumber]int line=0){
        if(!ok)throw new Exception("PetInk.cs line "+line);
        checks++;
    }
    static PetInkMix Mix(int offset){
        var mix=new PetInkMix();
        for(int k=0;k<4;k++)mix.Inks[k]=1+(offset+k)%12;
        for(int i=0;i<32;i++){
            float a=(float)(i+offset)/(32+offset);
            mix.Amount[4*i]=a*.62f;mix.Amount[4*i+1]=(1-a)*.62f;
            mix.Amount[4*i+2]=.15f;mix.Amount[4*i+3]=.23f;
        }
        return mix;
    }
    static void Main(string[] args){
        var model=new PetLifeModel(args[0],()=>1900000000);
        var d=model.Data;
        Check(!model.SetInk(Mix(0)));
        d.Age=1;d.Intro=true;d.Dye=3;
        Check(model.Save());
        Check(!model.SetInk(null));
        var bad=Mix(0);
        bad.Amount[59]=float.NaN;
        Check(!model.SetInk(bad));
        bad.Amount[59]=float.PositiveInfinity;
        Check(!model.SetInk(bad));
        bad.Amount[59]=-.01f;
        Check(!model.SetInk(bad));
        bad.Amount[59]=1;
        Check(!model.SetInk(bad));
        foreach(int id in new[]{0,2,13,-1}){
            bad=Mix(0);bad.Inks[0]=id;
            Check(!model.SetInk(bad));
        }
        Check(d.Ink.Empty && d.Dye==3 && d.Album[0].Body.Classic);
        for(int stage=1;stage<=10;stage++){
            var mix=Mix(stage);
            var old=d.Revision;
            Check(model.SetInk(mix) && d.Revision==old+1 && d.Dye==0);
            mix.Clear();
            Check(d.Ink.SameAs(Mix(stage)) && !d.Ink.Empty);
            var g=model.Goal;
            d.XP=g.XP;d.PetDay=model.NextMoltDay;
            d.Drops=g.Drops;d.Crystals=g.Crystals;d.Wins=g.Fresh;
            d.CampaignThisStage=stage>2;
            if(stage==2){
                for(int i=0;i<4;i++){
                    int s=PetLifeModel.LessonIndex(1,i);
                    d.Clears[s]=1;d.Lessons|=1<<s;
                }
                d.CampaignWins=4;
            }
            for(int i=0;i<4;i++){
                d.Need[i]=95;
                d.Stats[i]=Math.Max(d.Stats[i],g.Min);
            }
            d.Stats[stage%4]+=Math.Max(0L,g.Total-model.Total);
            Check(model.Evolve() && d.Stage==stage);
            var genes=model.Dna.Freeze();
            model=new PetLifeModel(args[0],()=>1900000000);
            d=model.Data;
            Check(d.Stage==stage && d.Ink.SameAs(Mix(stage)));
            Check(genes.SequenceEqual(model.Dna.Freeze()));
            for(int i=0;i<=stage;i++){
                var page=d.Album[i];
                Check(page.Form.CareKind==page.Body.CareKind && page.Form.CareBond==page.Body.CareBond);
                Check(page.Body.Classic==(i==0) && page.Body.PlayCoat);
                Check(page.Body.Stage==Math.Max(i-1,0) && page.Form.Stage==i);
                Check(i<2 || page.Body.Previous==d.Album[i-1].Body);
                Check(i==0?page.Ink.Empty:page.Ink.SameAs(Mix(i)));
            }
        }
        Check(!model.Ready && !model.Evolve() && d.Stage==10);
        Check(model.SetInk(new PetInkMix()));
        Check(d.Ink.Empty && d.Album[10].Ink.SameAs(Mix(10)));
        Check(model.SetInk(Mix(11)));
        var path=Path.Combine(args[0],"coghe-life-"+(d.Revision&1)+".sav");
        var raw=File.ReadAllBytes(path);
        Check(raw.Length<16384);
        Array.Resize(ref raw,raw.Length-1);
        File.WriteAllBytes(path,raw);
        var backup=new PetLifeModel(args[0],()=>1900000000).Data;
        Check(backup.Stage==10 && backup.Ink.Empty && backup.Album[10].Ink.SameAs(Mix(10)));
        Console.WriteLine("PET_INK_MODEL_PASS {0} checks, E0-E10, 12 inks, {1} bytes, fallback OK",checks,raw.Length+1);
    }
}
