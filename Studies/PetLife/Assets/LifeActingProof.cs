#if UNITY_STANDALONE
using System;
using System.Collections;
using System.IO;
using UnityEngine;
using static UnityEngine.Mathf;

namespace AlienPet.Abyss
{
    // Capture real frames on a disposable profile. A normal game never sets PET_QA.
    public sealed partial class LifeGame
    {
        int sampleIndex,mark;
        bool IsActingTest=>qa.EndsWith("reel")||qa.EndsWith("acting");
        double previous;
        float[] timings;
        int samples;
        string segment;
        Vector3 lastFeet;
        float peakStep;
        void RecordActing(){
            if(segment==null)return;
            if(qa.EndsWith("reel")){
                ScreenCapture.CaptureScreenshot(Path.Combine(qa,$"take-{sampleIndex:D5}.png"));
            }else{
                double now=Time.realtimeSinceStartupAsDouble;
                if(previous>0&&sampleIndex-mark>6&&samples<timings.Length)
                    timings[samples++]=(float)((now-previous)*1000);
                previous=now;
            }
            var root=pet.Root;
            var pos=world.View.WorldToScreenPoint(root.position);
            Check(float.IsFinite(pos.x+pos.y+root.localScale.y)&&root.localScale.y>0&&pet.Vertices>0,"invalid pose");
            if(sampleIndex-mark>2)peakStep=Max(peakStep,Vector3.Distance(pos,lastFeet)/ui.Unit);
            lastFeet=pos;
            sampleIndex++;
        }
        void ShotStart(string s){
            if(segment!=null)Debug.Log($"ACT_END {segment} peakFootStep={peakStep:F2}");
            mark=sampleIndex;peakStep=0;segment=s;
            Debug.Log($"ACT_START {s} {sampleIndex} E{d.Stage}");
        }
        void PrepareMolt(){
            SeedMoltRoute(d);
            d.PetDay=System.Math.Max(d.PetDay,m.NextMoltDay);
            var g=m.Goal;
            d.XP=g.XP;d.Drops=g.Drops;d.Crystals=g.Crystals;d.Wins=g.Fresh;
            for(int k=0;k<4;k++){d.Stats[k]=Math.Max(g.Min,d.Stats[k]);d.Need[k]=95;}
            int skill=qa.EndsWith("growth-reel")?2:d.Stage==0?0:d.Stage<=2&&qa.EndsWith("reel")?1:2;
            d.Stats[skill]+=Math.Max(0L,g.Total-m.Total);
        }
        IEnumerator CheckMotion(){
            d.Age=4;d.Intro=true;
            Go(Page.Hatch);
            for(int i=0;i<90;i++){
                yield return null;
                Check(pet.Vertices>0 && float.IsFinite(pet.Root.position.y),"birth pose");
            }
            Go(Page.Home);
            for(int i=0;i<45;i++){
                if((i&1)==0) yield return Press(i%4==0?125:270,373);
                else yield return Release(214,376);
                Check(pet.PetSkull.sqrMagnitude<490 && Abs(pet.PetSkull.x)<=.17f,"interrupted reaction");
            }
            for(int stage=1;stage<=PetLifeModel.MaxStage;stage++){
                PrepareMolt();Go(Page.Evolve);
                yield return null;
                yield return Press(195,748);
                for(int i=0;i<31;i++)yield return Press(195,748,false);
                Check(d.Stage==stage&&page==Page.Reveal,"stage advance");
                int money=d.Drops,stones=d.Crystals;
                bool resurfaced=false,sealedOld=false,sealedNew=false,unfurl=false;
                float angleAtFold=0;
                int k=0;
                while(clock<RevealDone){
                    Check(pet.Vertices>0 && pet.Root.localScale.y>0,"empty skin");
                    if(clock>3.70f&&clock<3.94f){
                        Check(ViewedStage()==stage-1&&pet.PetGesture.w==0,"old silhouette after rupture");
                        resurfaced=true;
                    }
                    if(Abs(clock-RevealAt)<.091f){
                        Check(pet.PetGesture.w>.999f&&!incubator.Visible,"shared liquid core");
                        angleAtFold=world.View.transform.forward.x;
                        if(ViewedStage()==stage)sealedNew=true;else sealedOld=true;
                    }
                    if(clock>5.47f && clock<5.82f){
                        Check(ViewedStage()==stage && pet.PetGesture.w>.2f && pet.PetGesture.w<.8f,"new anatomy forming");
                        Check(angleAtFold*world.View.transform.forward.x<0,"counter-angle on the new body");
                        unfurl=true;
                    }
                    if(stage==1||stage==PetLifeModel.MaxStage){
                        if(k==16||k==64||k==94||k==110||k==137||k==156||k==176||k==195||k==235)Shot($"molt-E{stage}-{k}");
                    }
                    if(++k>CeilToInt((RevealDone+.5f)*Time.captureFramerate))throw new Exception("reveal timeout");
                    yield return null;
                }
                Check(resurfaced&&sealedOld&&sealedNew&&unfurl,"both forms share one folded drop");
                yield return Press(105,747);
                yield return null;
                Check(page==Page.Album && album==stage,"album");
                yield return Press(105,747);
                // Interrupt the intro, shake, rupture and new body's landing.
                int pause=(stage%4) switch { 0=>14, 1=>61, 2=>89, _=>226 };
                for(int i=0;i<pause;i++)yield return null;
                Check(Performing&&ViewedStage()==(clock<RevealAt?stage-1:stage),"replay generation");
                if(pause==61||pause==89)Check(incubator.Visible,"replay egg");
                yield return Press(333,46);yield return null;
                Check(!Performing&&ViewedStage()==stage&&Cocoon==0&&!incubator.Visible,"skip pose");
                Check(Abs(world.View.transform.forward.x)<.001f,"skip resets camera");
                yield return Press(105,747);yield return null;
                d.Reduced=true;
                yield return Press(105,747);yield return null;
                Check(page==Page.Reveal&&clock>=RevealDone&&pet.PetGesture.w==0&&!incubator.Visible,"reduced");
                Check(money==d.Drops&&stones==d.Crystals&&d.Stage==stage,"no double payment");
                d.Reduced=false;
            }
            Go(Page.Kitchen);d.Drops=1000;
            for(int i=0;i<6;i++){
                int before=d.Drops;d.Need[0]=40;
                yield return Press(75+(i%3)*118,593+(i/3)*122);
                yield return Release(140+i*20,453);
                Check(acting==Act.Bite&&taste==i&&d.Drops==before-PetLifeModel.FoodCost[i],"meal");
                Check(gainNeed==0&&time-gainTime<.15f,"food gain visible on bite");
                for(int j=0;j<57;j++){
                    yield return null;
                    if(j==35)Shot("meal-"+i);
                    Check(float.IsFinite(pet.PetMouth.sqrMagnitude)&&pet.PetMouth.x<=1.001f,"mouth");
                }
            }
            d.Need[0]=100;
            for(int treat=1;treat<=PetLifeModel.MaxExtraMeals;treat++){
                yield return Press(75,593);yield return Release(187,429);
                Check(acting==Act.Bite&&d.ExtraMeals==treat,"accepted extra meal");
                for(int j=0;j<34;j++)yield return null;
                Check(pet.PetTorso.x>.58f,"round belly");
                if(treat==3)Shot("belly");
            }
            int unspent=d.Drops;
            yield return Press(191,594);yield return Release(187,429);
            Check(acting==Act.No&&unspent==d.Drops,"full refusal");
            for(int i=0;i<40;i++)yield return null;
            Go(Page.Home);
            for(int i=0;i<580;i++){
                yield return null;
                Check(pet.Vertices>0 && pet.PetGesture.w==0,"resting pose");
            }
            Debug.Log("PET_MOTION_PASS hatch, interrupt, 10 reveals, replay/skip/reduced, 6 foods, full, E10 idle");
        }
        IEnumerator DailyScenes(int fps,bool reel){
            if(reel){
                Go(Page.Hatch);ShotStart("birth");
                for(int i=0;i<fps*3;i++)yield return null;
                yield return Press(195,692);
                Check(page==Page.Home,"hatch");
                for(int i=0;i<fps;i++)yield return null;
            }
            ShotStart("hello");
            for(int i=0;i<fps*3;i++){
                if(i==fps/3)yield return Press(254,413);
                else if(i==fps/3+3)yield return Release(254,413);
                else if(i>=fps*3/2&&i<=2*fps){
                    float q=(i-1.5f*fps)*2/fps;
                    var e=Press(126+136*q,389-34*Sin(q*PI),q==0);
                    e.DX=272f/fps;yield return e;
                }else if(i==fps*2+1)yield return Release(262,389);
                else yield return null;
            }
            Go(Page.Kitchen);ShotStart("apple");
            for(int i=0;i<fps*3;i++){
                float u=SmoothStep(0,1,InverseLerp(.14f,1.04f,i/(float)fps));
                if(i==fps/6)yield return Press(74,602);
                else if(i>fps/6&&i<fps*11/10)yield return Press(74+120*u,602-177*u-55*Sin(u*PI),false);
                else if(i==fps*11/10)yield return Release(194,426);
                else yield return null;
            }
            Check(d.Need[0]==80,"bite");
            Go(Page.Toys);ShotStart("catch");
            for(int i=0;i<fps*3;i++){
                if(i==fps/4)yield return Press(195,600);
                else if(i>fps/4&&i<fps/2)yield return Press(195,600-(i-fps/4)*530f/fps,false);
                else if(i==fps/2)yield return Release(195,470);
                else yield return null;
            }
            Go(Page.Bath);ShotStart("bubbles");
            for(int i=0;i<3;i++){
                var wash=WashGesture(i);
                while(wash.MoveNext())yield return wash.Current;
                for(int j=0;j<fps/2;j++)yield return null;
            }
            Check(d.Need[1]==100,"washing");
            if(reel)for(int i=0;i<fps;i++)yield return null;
            Go(Page.Sleep);ShotStart("nap");
            for(int i=0;i<fps*3;i++){
                if(i==fps/5)yield return Press(195,629);
                else if(i>fps/5&&i<fps)yield return Press(195,Lerp(629,404,i/(float)fps),false);
                else if(i==fps)yield return Release(195,404);
                else if(i==fps+4)yield return Press(195,750);
                else yield return null;
            }
            if(reel)for(int i=0;i<fps*2;i++)yield return null;
            Check(d.Sleeping,"nap");fake+=m.Remaining;m.Tick();
        }
        IEnumerator Acting(){
            int fps=Time.captureFramerate;
            timings=new float[60*60];d.Age=4;d.Intro=true;m.Save();Go(Page.Home);
            for(int k=0;k<12;k++)yield return null;
            bool reel=qa.EndsWith("reel"),full=qa.EndsWith("growth-reel");
            if(qa.EndsWith("response-reel") || qa.EndsWith("training-reel")){
                var extra=ResponseScenes(fps);
                while(extra.MoveNext())yield return extra.Current;
                ShotStart(null);
                Debug.Log("PET_ACT_PASS frames="+sampleIndex);
                yield break;
            }
            if(!full){
                var prologue=DailyScenes(fps,reel);
                while(prologue.MoveNext())yield return prologue.Current;
            }else{
                ShotStart("home0");
                for(int i=0;i<fps*2;i++)yield return null;
            }
            for(int stage=1;stage<=PetLifeModel.MaxStage;stage++){
                PrepareMolt();
                if(!full&&stage!=1&&stage!=3&&stage!=PetLifeModel.MaxStage){Check(m.Evolve(),"fixture");continue;}
                Go(Page.Evolve);ShotStart("molt"+stage);yield return null;
                for(int i=0;i<fps;i++)yield return Press(195,747,i==0);
                yield return Press(195,747,false);
                Check(page==Page.Reveal&&d.Stage==stage,"evolve");
                for(int i=0;i<CeilToInt(fps*(RevealDone+.5f));i++)yield return null;
                yield return Press(284,751);Check(page==Page.Home,"reveal exit");
                ShotStart("home"+stage);
                for(int i=0;i<fps*2;i++){
                    if(reel&&stage==PetLifeModel.MaxStage&&i==6)yield return Press(110,382);
                    else if(reel&&stage==PetLifeModel.MaxStage&&i==7){var swipe=Press(209,377,false);swipe.DX=99;yield return swipe;}
                    else if(reel&&stage==PetLifeModel.MaxStage&&i==8)yield return Release(209,377);
                    else yield return null;
                }
            }
            ShotStart(null);
            if(samples>0){
                Array.Sort(timings,0,samples);
                Debug.Log($"ACT_TIME n={samples} p50={timings[samples/2]:F2} p95={timings[samples*95/100]:F2} p99={timings[samples*99/100]:F2}");
            }
            Debug.Log("PET_ACT_PASS frames="+sampleIndex);
        }
    }
}
#endif
