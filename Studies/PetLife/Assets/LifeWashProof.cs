#if UNITY_STANDALONE
using UnityEngine;
using System.Collections;
using static UnityEngine.Mathf;

namespace AlienPet.Abyss
{
    public sealed partial class LifeGame
    {
        // These are screen-space player strokes. No calls to Wash or direct
        // edits to the task bits; changes to the camera affect these tests.
        IEnumerator WashGesture(int step,bool gallery=false){
            int fps=Time.captureFramerate;
            if(step==0 && Warming){
                double before=d.Need[1];long xp=d.XP;
                for(int i=0;i<fps*4&&Warming;i++){
                    if(i==fps*3/2 && gallery)Shot("soak");
                    yield return Press(195,748,i==0);
                }
                yield return Release(195,748);
                Check(!Warming && d.XP==xp && d.Need[1]==before && d.BathMask==0,"soak before soap");
                if(qa.EndsWith("wash-checks")){
                    yield return Press(195,415);
                    for(int i=0;i<fps/2;i++)yield return Press(195,415,false);
                    yield return Release(195,415);
                    Check(d.BathMask==0 && Foam()==0,"holding soap still");
                    Shot("soap-start-"+d.Stage);
                }
                yield return null;
            }
            float x=153+84*step,y=642;
            yield return Press(x,y);
            float t=0;
            for(int i=1;i<=fps*5 && !bathDone && d.Bath==step;i++){
                t=i/(float)fps;
                if(t<.29f){
                    x=Lerp(153+84*step,127,t/.29f);y=Lerp(642,step==1?270:431,t/.29f);
                }else{
                    float phase=(t-.29f)*PI;
                    x=195-72*Cos(phase*(step==1?1.15f:1.86f));
                    y=step==1?272:421+71*Sin(phase*1.07f);
                }
                if(gallery && (i==fps*2/3||i==fps*4/3))Shot($"pass-{step}-{i}");
                yield return Press(x,y,false);
            }
            yield return Release(x,y);
            Debug.Log($"WASH {step} t={t:F2}s next={d.Bath} mask={d.BathMask}");
            Check(step==2?bathDone:d.Bath==step+1,"tool step "+step);
        }
        IEnumerator WashProof(){
            bool reel=qa.EndsWith("care-reel");
            d.Age=4;d.Intro=true;
            for(int i=0;i<4;i++)d.Need[i]=95;
            int fps=Time.captureFramerate;
            Go(Page.Home);
            if(reel){
                ShotStart("home");
                for(int f=0;f<fps*12;f++)yield return null;
            }
            for(int pass=0;pass<(reel?1:3);pass++){
                if(pass==1)while(d.Stage<PetLifeModel.MaxStage){PrepareMolt();Check(m.Evolve(),"grow for bath");}
                d.Reduced=pass==2;
                long xp=d.XP;
                d.Need[1]=70;Go(Page.Bath);
                if(reel)ShotStart("bath");
                for(int i=0;i<3;i++){
                    for(int f=0;f<fps;f++)yield return null;
                    Shot($"ready-{pass}-{i}");yield return null;
                    if(!reel){
                        yield return Press(i==0?29:68,613);
                        for(int k=0;k<12;k++)yield return Press(49,500-k*15,false);
                        yield return Release(49,303);
                        Check(d.BathMask==0 && d.Bath==i && d.Need[1]==70,"empty strokes");
                        if(i==0){
                            yield return Press(190,421);
                            for(int k=0;k<fps;k++)yield return Press(190,421,false);
                            CancelInput();yield return null;
                            Check(Foam()==0&&d.BathMask==0&&fill==0,"sponge before soak");
                            for(int k=0;k<fps/2;k++)yield return Press(195,748,k==0);
                            CancelInput();float partial=fill;
                            for(int k=0;k<8;k++)yield return null;
                            Check(fill>0&&fill<1&&fill==partial&&d.Bath==0,"pause filling");
                        }
                        Go(Page.Home);yield return null;Go(Page.Bath);yield return null;
                        Check(i==1?Foam()>.95f:i==2?wetAmount>.95f:Foam()==0,"resumed coat");
                    }
                    var gesture=WashGesture(i,pass==0);
                    while(gesture.MoveNext())yield return gesture.Current;
                    if(i<2)Check(d.XP==xp && d.Need[1]==70,"early XP");
                }
                for(int f=0;f<fps*3;f++){
                    if(f==fps*2/3||f==fps*5/3)Shot($"clean-{pass}-{f}");
                    yield return null;
                }
                long cleanXP=xp+(pass<2?PetLifeModel.CareXP:0);
                Check(d.Need[1]==100&&d.XP==cleanXP&&Foam()==0&&wetAmount==0,"clean reward");
                yield return Press(161,420);yield return Release(246,464);
                Check(d.Bath==0&&d.BathMask==0&&d.XP==cleanXP,"single clean reward");
            }
            if(reel){
                d.XP=PetLifeModel.FloorXP(64);d.Drops=500;
                for(int j=0;j<3;j++){
                    int meal=j==0?2:j==1?3:4;
                    d.Need[0]=31;Go(Page.Kitchen);yield return null;
                    ShotStart("snack-"+meal);
                    float x=76+118*(meal%3),y=578+122*(meal/3);
                    for(int i=0;i<fps/2;i++)yield return Press(Lerp(x,195,2f*i/fps),Lerp(y,427,2f*i/fps),i==0);
                    yield return Release(195,427);
                    for(int i=0;i<fps*2.5f;i++)yield return null;
                    Check(d.Need[0]>31,"meal");
                }
                foreach(int k in new[]{3,1,2}){
                    d.Toys[k]=1;d.Need[3]=38;toy=k;
                    Go(Page.Toys);ShotStart("toy-"+k);
                    for(int i=0;i<fps/3;i++)yield return null;
                    var reply=ToyTouches(k,0);
                    while(reply.MoveNext())yield return reply.Current;
                    Check(span>0,"response on film");
                    while(span>0&&clock<8)yield return null;
                    for(int i=0;i<fps/2;i++)yield return null;
                }
                d.Need[2]=37;Go(Page.Sleep);ShotStart("nap");
                yield return Press(195,628);
                for(int i=0;i<fps;i++)yield return Press(195,Lerp(628,400,i/(float)fps),false);
                yield return Release(195,400);
                for(int i=0;i<fps/3;i++)yield return null;
                yield return Press(195,752);yield return Release(195,752);
                for(int i=0;i<fps*3;i++)yield return null;
                Check(d.Sleeping,"nap on film");
                Debug.Log($"PET_ACT_PASS frames={sampleIndex}");
            }
            Debug.Log("PET_WASH_PASS "+qa);
        }
    }
}
#endif
