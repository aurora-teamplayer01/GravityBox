using System;
using System.IO;
using System.Collections;
using System.Text;
using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.Mathf;
using static AlienPet.Abyss.PetUI;
using static AlienPet.Abyss.LifeAtlasSamples;

namespace AlienPet.Abyss
{
    public sealed partial class LifeGame
    {
        // Always open a disposable atlas. No code in the shipping game references this study.
        bool LaunchContactStudy()=>true;
        int wetStyle=1;
        bool movingShot, countParts, freezeSole;
        partial void PreviewSole(){
            pet.Wet.Enabled &= wetStyle!=0;
            pet.Wet.Compact=wetStyle==1;
            pet.Audit=countParts;
        }
        void SelectSole(){
            var key=Keyboard.current;
            for(int i=0;i<3;i++){
                if(Button(i==0?"A   Original":i==1?"B   Liquid":"C   Deep",22+116*i,569,112,38,wetStyle==i?Mint:default)
                || (key!=null && key[(Key)((int)Key.Digit1+i)].wasPressedThisFrame))
                    wetStyle=i;
            }
            if(key?.aKey.wasPressedThisFrame==true)wetStyle=0;
            if(key?.bKey.wasPressedThisFrame==true)wetStyle=1;
            if(key?.cKey.wasPressedThisFrame==true)wetStyle=2;
            if(key?.spaceKey.wasPressedThisFrame==true)React(Act.Joy);
        }

        // Only benchmark synchronous skin generation. No image encoding, UI,
        // topology audit, presentation rate or graphics wait in these timings.
        bool probeField;
        double fieldMs;
        long fieldAlloc;
        void TimeField(int stage,Lineage dna){
            long bytes=GC.GetAllocatedBytesForCurrentThread();
            long start=System.Diagnostics.Stopwatch.GetTimestamp();
            pet.Paint(stage,lifeTime,dt,dna,true);
            fieldMs=(System.Diagnostics.Stopwatch.GetTimestamp()-start)*(1000.0/System.Diagnostics.Stopwatch.Frequency);
            fieldAlloc=GC.GetAllocatedBytesForCurrentThread()-bytes;
        }

        IEnumerator Footage(){
            string action=Environment.GetEnvironmentVariable("WET_ACTION")??"proof";
            string variants=Environment.GetEnvironmentVariable("WET_VARIANTS")??"012";
            int specimen=int.Parse(Environment.GetEnvironmentVariable("WET_INDEX")??"7");
            int stage=int.Parse(Environment.GetEnvironmentVariable("WET_STAGE")??"10");
            float angle=float.Parse(Environment.GetEnvironmentVariable("WET_ANGLE")??"0",System.Globalization.CultureInfo.InvariantCulture);
            Time.captureFramerate=30;
            for(int i=0;i<7;i++)yield return null;
            Check(page==Page.Portrait,"open temporary atlas");
            atlas.Clean=action!="ui";
            countParts=action is "proof" or "survey" or "sample" or "population" or "sweep";
            movingShot=action is "home" or "orbit" or "action";
            var rows=new StringBuilder("sample\tstage\tstyle\tangle\tspecies\tvertices\tsites\tparts\tminY\tdeckArea\toriginalParts\tbodyBottom\totherVerticesOnDeck\n");
            int n=0;
            if(action=="home-reel"){
                movingShot=true;
                rows.Clear().Append("line\tstyle\tframe\tx\tspread\tcontact\tload\tdrag\tvertices\n");
                int limit=int.Parse(Environment.GetEnvironmentVariable("WET_COUNT")??"12");
                for(int line=specimen;line<Min(12,specimen+limit);line++){
                    foreach(char v in variants){
                        wetStyle=v-'0';
                        m=Grown(line,()=>fake);d.Intro=true;d.Age=4;d.Sound=false;
                        Go(Page.Home);
                        time=lifeTime=0;breathPhase=metabolism=0;
                        eyes=mouth=body=skull=lure=inkPose=ribs=default;
                        lastSpecimen=null;
                        roam=default;tick=1;
                        string folder=Path.Combine(qa,$"p{line:D2}-{v}");
                        Directory.CreateDirectory(folder);
                        for(int i=0;i<152;i++){
                            if(i==106)React(Act.Joy);
                            ScreenCapture.CaptureScreenshot(Path.Combine(folder,$"f{i:D4}.png"));
                            yield return null;
                            Check(page==Page.Home&&d.Stage==10&&m.Dna.Species==line,"E10 Home");
                            rows.Append(FormattableString.Invariant($"{line}\t{v}\t{i}\t{roam.X:F3}\t{roam.Spread:F3}\t{pet.Wet.Ground:F3}\t{pet.Wet.Load:F3}\t{pet.Wet.Trail.x:F3}\t{pet.Vertices}\n"));
                            n++;
                        }
                        Debug.Log($"WET_SHOT {line} {v}");
                        for(int i=0;i<4;i++)yield return null;
                    }
                }
            }else if(action=="stress"){
                countParts=true;
                movingShot=true;
                rows.Clear().Append("line\tstage\tframe\tstyle\tload\tcontact\tbaseParts\tparts\tbottom\toriginalParts\tbodyBottom\totherVerticesOnDeck\n");
                int misses=0;
                for(int line=0;line<12;line++){
                    AtlasSelect(Families,line,stage);
                    foreach(char variant in variants){
                        wetStyle=variant-'0';
                        time=lifeTime=0;
                        ResetAct();
                        for(int j=0;j<61;j++){
                            if(j==14)React(Act.Joy);
                            atlas.CameraArc=84*Sin(j*.082f);
                            yield return null;
                            if(pet.Parts>pet.BaseParts)misses++;
                            rows.Append(FormattableString.Invariant($"{line}\t{stage}\t{j}\t{wetStyle}\t{pet.Wet.Load:F3}\t{pet.Wet.Ground:F3}\t{pet.BaseParts}\t{pet.Parts}\t{pet.Lowest:F4}\t{pet.BodyCheck()}\n"));
                            n++;
                        }
                    }
                }
                Debug.Log($"SOLES_AUDIT {n} added-parts={misses}");
            }else if(action=="bench"){
                movingShot=true;
                rows.Clear().Append("line\tstyle\tframe\tvertices\tms\tbytes\n");
                for(int line=0;line<12;line++){
                    AtlasSelect(Families,line,stage);
                    for(int pass=0;pass<variants.Length;pass++){
                        wetStyle=variants[(pass+line)%variants.Length]-'0';
                        time=lifeTime=0;
                        ResetAct();
                        for(int i=0;i<18;i++)yield return null;
                        probeField=true;
                        for(int i=0;i<42;i++){
                            yield return null;
                            rows.Append(FormattableString.Invariant($"{line}\t{wetStyle}\t{i}\t{pet.Vertices}\t{fieldMs:F5}\t{fieldAlloc}\n"));
                            n++;
                        }
                        probeField=false;
                    }
                }
            }else if(movingShot){
                rows.Clear().Append("frame\tx\tspread\tcontact\tload\tdrag\tvertices\n");
                wetStyle=variants[0]-'0';
                AtlasSelect(Families,specimen,stage);
                if(action=="home"){
                    m=Grown(specimen,()=>fake);d.Intro=true;d.Age=4;d.Sound=false;
                    Go(Page.Home);
                }
                int frames=int.Parse(Environment.GetEnvironmentVariable("WET_FRAMES")??"180");
                for(int i=0;i<frames;i++){
                    if(i==103||i==142)React(Act.Joy);
                    if(action=="orbit")atlas.CameraArc=angle+360*i/(float)frames;
                    if(action=="action")atlas.CameraArc=angle+35*Sin(i*2*PI/frames);
                    ScreenCapture.CaptureScreenshot(Path.Combine(qa,$"f{i:D4}.png"));
                    yield return null;
                    if(action=="home")Check(page==Page.Home,"real Home");
                    rows.Append(FormattableString.Invariant($"{i}\t{roam.X:F3}\t{roam.Spread:F3}\t{pet.Wet.Ground:F3}\t{pet.Wet.Load:F3}\t{pet.Wet.Trail.x:F3}\t{pet.Vertices}\n"));
                    n++;
                }
            }else if(action=="ui"){
                for(int i=0;i<20;i++)yield return null;
                Shot("controls");yield return null;
                yield return Press(72,589);yield return Release(72,589);
                Check(wetStyle==0,"A button");
                yield return Press(310,589);yield return Release(310,589);
                Check(wetStyle==2,"C button");
                yield return Press(194,589);yield return Release(194,589);
                Check(wetStyle==1,"B button");
                yield return Press(350,108);yield return Release(350,108);
                Check(atlas.Index==1,"next species");
                yield return Press(35,712);yield return Release(35,712);
                Check(album==0,"select E0");
            }else{
                int count=action=="population"?100:action=="sample"?1:12;
                atlas.CameraArc=angle;
                for(int index=0;index<count;index++){
                    int id=action=="sample"?specimen:index;
                    for(int step=action=="survey"?0:action=="sweep"?2:stage;step<=(action=="survey"||action=="sweep"?PetLifeModel.MaxStage:stage);step++){
                        AtlasSelect(action=="population"?Population:Families,id,step);
                        freezeSole=false;for(int i=0;i<13;i++)yield return null;freezeSole=true;
                        foreach(char variant in variants){
                            wetStyle=variant-'0';
                            string file=$"p{id:D2}-e{step:D2}-{variant}";
                            if(action!="population" && action!="sweep")ScreenCapture.CaptureScreenshot(Path.Combine(qa,file+".png"));
                            yield return null;
                            Check(pet.Vertices>30 && d.XP==0 && d.Drops==0,"live field on disposable profile");
                            int species=m.At(step).Species;
                            if(step>=2 && action!="population")Check(species==id,"same family");
                            rows.Append(FormattableString.Invariant($"{id}\t{step}\t{wetStyle}\t{angle:F0}\t{species}\t{pet.Vertices}\t{pet.InkSites}\t{pet.Parts}\t{pet.Lowest:F4}\t{pet.DeckArea():F4}\t{pet.BodyCheck()}\n"));
                            if(step>=2 && wetStyle>0)Check(pet.Lowest<.01f,"sole intersects floor");
                            n++;
                        }
                    }
                }
            }
            for(int i=0;i<7;i++)yield return null;
            File.WriteAllText(Path.Combine(qa,"contact.tsv"),rows.ToString());
            Debug.Log($"WET_PASS {action} frames={n}");
        }
    }
}
