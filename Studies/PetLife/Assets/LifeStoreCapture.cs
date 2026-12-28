#if PET_PLAY_QA
using System;
using System.Collections;
using GravityBox.Venom;
using UnityEngine;

namespace AlienPet.Abyss
{
    // The emulator-only QA activity accepts a capture intent. Render the same
    // rooms, pet and HUD as Play, with no player files, ads, analytics or overlays.
    public sealed partial class LifeGame
    {
        static int storeRoom,storeFamily;
        IEnumerator storeSequence;
        void BeginStoreCapture(int room,int stage,int family){
            storeFamily=family>=0 && family<LifeAtlasSamples.Counts[LifeAtlasSamples.Families]?family:-1;
            storeRoom=Mathf.Clamp(room,0,PetLifeModel.CampaignLength);
            stage=Mathf.Clamp(stage,0,PetLifeModel.MaxStage);
            testStep=-1;
            m=new PetLifeModel(null,null,"0123456789abcdef0123456789abcdef");
            d.Age=4;d.Intro=true;d.Paced=true;d.Opening=8;
            for(int i=0;i<4;i++)d.Need[i]=95;
            while(d.Stage<stage){
                var goal=m.Goal;
                d.XP=goal.XP;d.Wins=goal.Fresh;d.Drops=goal.Drops;d.Crystals=goal.Crystals;
                d.PetDay=m.NextMoltDay;
                for(int k=0;k<4;k++)d.Stats[k]=Math.Max(d.Stats[k],goal.Min);
                d.Stats[d.Stage%4]+=Math.Max(0L,goal.Total-m.Total);
                d.CampaignThisStage=true;
                if(d.Stage==1){
                    for(int r=0;r<=m.OpeningTarget;r++)d.SetCampaignClears(r,1);
                    d.CampaignWins=m.OpeningTarget+1;d.TrainingWins=7;
                }
                if(!m.Evolve())throw new InvalidOperationException("Store form E"+d.Stage);
            }
            d.XP+=stage==0?22:13;
            for(int r=0;r<(stage<2?3:6);r++)d.SetCampaignClears(r,1);
            d.CampaignWins=stage<2?3:6;
            d.Need[0]=48;d.Need[1]=61;d.Need[2]=92;d.Need[3]=87;
            d.Drops=56+stage*12;d.Crystals=3+stage;
            if(storeRoom>0)PetCampaignTrial.UnlockAll(d);
            if(storeFamily>=0){
                m=LifeAtlasSamples.Grown(storeFamily);
                d.Opening=8;d.Paced=true;
                d.Need[0]=58;d.Need[1]=81;
                storeRoom=0;
            }
            ads=new PetAdPolicy(null,d.Seed,true);
            PetLive.StartFixture(d);
            PetLive.SaveChoice(d,true,false,false);
            TickAdPolicy(0);
            next=Page.Home;
            Time.captureFramerate=30;
            Debug.Log($"PET_STORE_CAPTURE start E{d.Stage} room {storeRoom} family {storeFamily} {Screen.width}x{Screen.height}");
        }
        void StoreGesture(){
            storeSequence??=StoreFrames();
            if(storeSequence.MoveNext() && storeSequence.Current is PetTouch input)p=input;
        }
        void StoreFrame(string name){
            string file=$"pet-E{d.Stage}-R{storeRoom}-{name}.png";
            ScreenCapture.CaptureScreenshot(file);
            Debug.Log("PET_STORE_CAPTURE "+file+" "+page);
        }
        static PetTouch StorePress(float x,float y,bool first=false)=>new(){X=x,Y=y,Held=true,Down=first};
        static PetTouch StoreRelease(float x,float y)=>new(){X=x,Y=y,Up=true};
        // Use the real Ink Lab, then open the player's album. All pigments
        // result from player-accessible strokes, including the blend at the seam.
        IEnumerator StorePortraits(){
            int[] baseColour={8,1,7,3,4,2,10,1,5,7,4,8};
            int[] highlight={4,7,10,0,8,5,5,6,10,1,3,2};
            string key="wild-"+storeFamily+"-";
            for(int f=0;f<10;f++)yield return null;
            Go(Page.Dye);
            for(int f=0;f<22;f++)yield return null;
            for(int i=0;i<2;i++){
                int ink=i==0?baseColour[storeFamily]:highlight[storeFamily];
                float x=i==0?163:237,y=i==0?408:368;
                for(int j=0;j<8&&!pet.InkContact(world.View,ui,x,y,out _);j++){
                    x=Mathf.Lerp(x,195,.32f);y=Mathf.Lerp(y,424,.42f);
                }
                yield return StorePress(50+58*(ink%6),614+67*(ink/6),true);
                for(int f=0;f<50;f++){
                    if(f==31)StoreFrame(key+"paint-"+i);
                    yield return StorePress(x,y);
                }
                yield return StoreRelease(x,y);
                for(int f=0;f<21;f++)yield return null;
                StoreFrame(key+"dye-"+i);
                yield return null;
            }
            yield return StorePress(294,765,true);
            yield return StoreRelease(294,765);
            for(int f=0;f<50;f++){
                if(f==42)StoreFrame(key+"home");
                yield return null;
            }
            if(d.Ink.Empty)throw new InvalidOperationException("No Ink Lab strokes applied");
            Go(Page.Album);
            for(int f=0;f<20;f++)yield return null;
            StoreFrame(key+"album");yield return null;
            OpenPortrait();
            for(int f=0;f<54;f++){
                if(f==23||f==48)StoreFrame(key+"solo-"+f);
                yield return null;
            }
            yield return StorePress(280,43,true);
            yield return StoreRelease(280,43);
            for(int f=0;f<45;f++){
                if(f==32)StoreFrame(key+"pair");
                yield return null;
            }
            Go(Page.Kitchen);
            for(int f=0;f<25;f++)yield return null;
            yield return StorePress(76,573,true);
            for(int f=0;f<27;f++){
                if(f==19)StoreFrame(key+"apple");
                yield return StorePress(76+3*f,573-7*f);
            }
            yield return StoreRelease(165,414);
            for(int f=0;f<24;f++)yield return null;
            StoreFrame(key+"meal");yield return null;
        }
        IEnumerator StoreFrames(){
            if(storeFamily>=0){
                var portraits=StorePortraits();
                while(portraits.MoveNext())yield return portraits.Current;
            }else if(storeRoom>0){
                if(!campaign){
                    for(int i=0;i<6;i++)yield return null;
                    skill=1;lesson=storeRoom-1;
                    if(!m.Begin(1,lesson))throw new InvalidOperationException("Store chamber "+storeRoom);
                    OpenLesson();yield break;
                }
                for(int f=0;f<55;f++){
                    if(f==30)StoreFrame("glass-"+f);
                    yield return null;
                }
                var s=campaign.Slime;
                var view=campaign.Owner.View;
                var origin=s.Centre()+new Vector3(0,.14f,0);
                var start=ui.Local(view.WorldToScreenPoint(origin));
                float angle=start.x>195 ? 125:55;
                var direction=Quaternion.Euler(0,0,angle)*Vector3.right;
                var tip=ui.Local(view.WorldToScreenPoint(origin-direction*COgheSlimeControl.MaxPull));
                yield return StorePress(start.x,start.y,true);
                for(int i=1;i<=22;i++){
                    var at=Vector2.Lerp(start,tip,Mathf.Min(1,i/14f));
                    if(i==20 && s.Pulling)StoreFrame("aim");
                    yield return StorePress(at.x,at.y);
                }
                yield return StoreRelease(tip.x,tip.y);
                for(int f=0;f<56;f++){
                    if(f==6||f==14||f==25||f==42)StoreFrame("leap-"+f);
                    yield return null;
                }
            }else{
                for(int f=0;f<80;f++){
                    if(f==36||f==72)StoreFrame("home-"+f);
                    yield return null;
                }
                Go(Page.Kitchen);
                for(int f=0;f<26;f++)yield return null;
                yield return StorePress(76,573,true);
                for(int f=0;f<28;f++){
                    if(f==16||f==24)StoreFrame("apple-"+f);
                    yield return StorePress(76+3*f,573-7*f);
                }
                yield return StoreRelease(165,414);
                for(int f=0;f<46;f++){
                    if(f==12||f==33)StoreFrame("meal-"+f);
                    yield return null;
                }
                Go(Page.Bath);
                for(int f=0;f<230&&Warming;f++){
                    if(f==76)StoreFrame("soak");
                    yield return StorePress(195,748,f==0);
                }
                yield return StoreRelease(195,748);
                yield return null;
                for(int s=0;s<2;s++){
                    yield return StorePress(153+84*s,642,true);
                    float elapsed=0;
                    for(int f=1;f<=320&&!bathDone&&d.Bath==s;f++){
                        elapsed+=dt;
                        float t=elapsed,a=(t-.29f)*Mathf.PI;
                        float x=t<.29f?Mathf.Lerp(153+84*s,127,t/.29f):195-72*Mathf.Cos(a*(s==1?1.15f:1.86f));
                        float y=t<.29f?Mathf.Lerp(642,s==1?270:431,t/.29f):s==1?272:421+71*Mathf.Sin(a*1.07f);
                        if(f==31||f==55||f==80||f==119)StoreFrame("wash-"+s+"-"+f);
                        yield return StorePress(x,y);
                    }
                    yield return StoreRelease(195,430);
                }
                Go(Page.Dye);
                for(int f=0;f<32;f++)yield return null;
                int vial=(d.Stage+1)%6;
                yield return StorePress(50+58*vial,614,true);
                for(int f=0;f<47;f++){
                    if(f==22||f==43)StoreFrame("ink-"+f);
                    yield return StorePress(195,417);
                }
                yield return StoreRelease(195,417);
                for(int f=0;f<44;f++)yield return null;
                StoreFrame("color");yield return null;
                Go(Page.Album);
                for(int f=0;f<26;f++)yield return null;
                StoreFrame("album");yield return null;
                OpenPortrait(d.Stage>0);
                for(int f=0;f<40;f++)yield return null;
                StoreFrame("portrait");yield return null;
                if(d.Stage>0){
                    Go(Page.Album);BeginReveal(true);
                    for(int f=0;f<750;f++){
                        if(f==160||f==223||f==266||f==301||f==338||f==375)StoreFrame("rise-"+f);
                        if(clock>=RevealDone+.4f)break;
                        yield return null;
                    }
                    StoreFrame("form");yield return null;
                    Go(Page.Train);
                    for(int f=0;f<27;f++)yield return null;
                    StoreFrame("training");yield return null;
                    skill=0;lesson=0;agilityGame=-1;OpenGame();
                    for(int f=0;f<28;f++)yield return null;
                    yield return StorePress(195,294,true);
                    for(int f=1;f<=15;f++)yield return StorePress(195,294+f*7);
                    yield return StoreRelease(195,399);
                    for(int f=0;f<44;f++){
                        if(f==5||f==9||f==14||f==19)StoreFrame("smash-"+f);
                        yield return null;
                    }
                }
            }
            for(int f=0;f<15;f++)yield return null;
            Debug.Log("PET_STORE_CAPTURE done");
        }
    }
}
#endif
