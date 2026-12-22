// Only staged by build-pet-life.py --ios --phone-bench. The instrumented
// player starts normally unless the development launch supplies a test mode.
using System;
using System.IO;
using System.Runtime.InteropServices;
using UnityEngine;

namespace AlienPet.Abyss
{
    public sealed partial class LifeGame
    {
        [DllImport("__Internal")] static extern void PetStart(int width,int height,int texture,int mode);
        [DllImport("__Internal")] static extern double PetNow();
        [DllImport("__Internal")] static extern void PetFrame(int phase,int stage,int branch,float clock,double start,double cost,int vertices,int target,int economy,int gc);
        [DllImport("__Internal")] static extern void PetFlush(int status);
        [DllImport("__Internal")] static extern void PetMark(int stage,int branch);
        enum Pass { settle, home, reveal, touch, repeat, end, orbit, feed, egg, menu, smash, candy, bridge, dive, mini }
        bool phoneRun,phoneInterrupted,phoneApex;
        Pass phonePass;
        int branch,trialStage,phoneContact;
        double since,frameStart,paintStart,paintCost;
        int[] kinds={3,2,0,1};
        int variant;
        string testRoot;
        void PhoneInit(){
            if(m!=null)return; // The existing profile owns subsequent scene loads.
            var mode=Environment.GetEnvironmentVariable("PET_PHONE_TEST");
            foreach(var a in Environment.GetCommandLineArgs())if(a.StartsWith("petPhone=",StringComparison.Ordinal))mode=a.Substring(9);
#if PET_MINI_LAB
            if(mode!="mini")return;
            phoneRun=true;
            m=PetLifeModel.MiniGameLab();next=Page.Train;
            Screen.sleepTimeout=SleepTimeout.NeverSleep;
            PetStart(Screen.width,Screen.height,AbyssBudget.PortraitPixels,4);
            PhoneEnter(Pass.settle);mobileScript=PhoneMiniRoute();
#elif PET_EVOLUTION_LAB
            if(mode!="atlas")return;
            phoneRun=true;
            Screen.sleepTimeout=SleepTimeout.NeverSleep;
            StartAtlas();
            PetStart(Screen.width,Screen.height,AbyssBudget.PortraitPixels,2);
            AtlasStage(0,0);
#else
            if(mode=="preview"||mode=="mobile"){
                m=MobilePreview();next=Page.Home;
                if(mode=="preview"){Debug.Log("PET_PREVIEW E2 Mobile UI, temporary household");return;}
                phoneRun=true;trialStage=d.Stage;branch=2;
                Screen.sleepTimeout=SleepTimeout.NeverSleep;
                PetStart(Screen.width,Screen.height,AbyssBudget.PortraitPixels,3);
                PhoneEnter(Pass.settle);mobileScript=PhoneMobileRoute();
                return;
            }
            if(mode!="full"&&mode!="apex")return;
            phoneRun=true;phoneApex=mode=="apex";
            Screen.sleepTimeout=SleepTimeout.NeverSleep;
            testRoot=Path.Combine(Application.temporaryCachePath,"pet-timing-"+Guid.NewGuid().ToString("N"));
            PetStart(Screen.width,Screen.height,AbyssBudget.PortraitPixels,phoneApex?1:0);
            PhoneProfile();
#endif
        }
        void PhoneProfile(){
            branch=kinds[variant];
            m=new PetLifeModel(Path.Combine(testRoot,"line"+branch),null,"0123456789abcdef0123456789abcde"+branch);
            d.Age=4;d.Intro=true;
            if(phoneApex)while(d.Stage<PetLifeModel.MaxStage)PhoneGrow();
            trialStage=d.Stage;
            Go(Page.Home);
            PhoneEnter(Pass.settle);
        }
        void PhoneGrow(){
            d.PetDay=Math.Max(d.PetDay,m.NextMoltDay);
            SeedMoltRoute(d); // Same bench-only fixture as MobilePreview.
            var g=m.Goal;
            d.XP=g.XP;d.Drops=g.Drops;d.Crystals=g.Crystals;d.Wins=g.Fresh;
            for(int k=0;k<4;k++){d.Stats[k]=Math.Max(g.Min,d.Stats[k]);d.Need[k]=95;}
            d.Stats[branch]+=Math.Max(0L,g.Total-m.Total);
            if(!m.Evolve()||!string.IsNullOrEmpty(m.Error))throw new InvalidOperationException("Failed test evolution "+m.Error);
        }
        void PhoneEnter(Pass nextPass){
            phonePass=nextPass;since=PetNow();phoneContact=-1;
            if(nextPass==Pass.settle)PetMark(trialStage,branch);
        }
        void PhoneEnd(int status){
            phoneRun=false;PetFlush(status);
            Screen.sleepTimeout=SleepTimeout.SystemSetting;
        }
        void PhoneInput(){
            p=default;back=false;
            frameStart=PetNow();
            if(phoneInterrupted||!Application.isFocused){PhoneEnd(-1);return;}
            double elapsed=frameStart-since;
#if PET_EVOLUTION_LAB
            AtlasStep(elapsed);
#else
            if(mobileScript!=null){PhoneMobileFrame();return;}
            switch(phonePass){
                case Pass.settle:
                    if(elapsed>(variant==0&&(d.Stage==0||phoneApex)?3.0:1.2))
                        PhoneEnter(Pass.home);
                    break;
                case Pass.home:
                    if(elapsed<(phoneApex?4:5.5))break;
                    if(d.Stage==PetLifeModel.MaxStage){PhoneEnter(Pass.touch);break;}
                    // Includes the real save + first frame of the new animation.
                    PhoneGrow();trialStage=album=d.Stage;BeginReveal(false);PhoneEnter(Pass.reveal);
                    break;
                case Pass.touch:
                    if(elapsed>=(phoneApex?9:18)){
                        if(phoneApex){album=d.Stage;BeginReveal(true);PhoneEnter(Pass.repeat);}
                        else PhoneEnter(Pass.end);
                        break;
                    }
                    int sub=(int)(elapsed*60)%105;
                    if(sub<=25 && (int)(elapsed*60)>=15){
                        bool down=phoneContact<0||sub<phoneContact;
                        p=new PetTouch{X=130+6*sub,Y=398,DX=down?0:6*(sub-phoneContact),Held=true,Down=down};
                        phoneContact=sub;
                    }else if(phoneContact>=0){p=new PetTouch{X=276,Y=398,Up=true};phoneContact=-1;}
                    break;
                case Pass.repeat:
                case Pass.reveal:
                    if(clock<RevealDone+.3f)break;
                    if(phoneApex){
                        if(++variant<kinds.Length)PhoneProfile();else PhoneEnter(Pass.end);
                    }else {Go(Page.Home);PhoneEnter(Pass.settle);}
                    break;
                case Pass.end:
                    if(elapsed>.55)PhoneEnd(1);
                    break;
            }
#endif
        }
#if PET_EVOLUTION_LAB
        // Use the same portraits, controls, adaptation policy and realtime clock
        // as manual use. The only injected input is a sequence of screen gestures.
        void AtlasStage(int species,int stage){
            branch=species;trialStage=stage;
            PhoneEnter(Pass.settle);
            atlas.Yaw=0;
            AtlasSelect(LifeAtlasSamples.Families,species,stage);
            if(album!=stage || m.Dna.Species!=species || (stage>=2 && m.At(stage).Species!=species))
                throw new InvalidOperationException("Wrong specimen for phone test");
        }
        int atlasGreets;
        void AtlasStep(double elapsed){
            switch(phonePass){
                case Pass.settle:
                    if(elapsed>=(branch==0 && trialStage==0 ? 2.5 : .27))PhoneEnter(Pass.home);
                    break;
                case Pass.home:
                    if(elapsed<(trialStage==PetLifeModel.MaxStage ? 3.0 : 1.2))break;
                    if(trialStage==PetLifeModel.MaxStage)PhoneEnter(Pass.touch);
                    else AtlasStage(branch,trialStage+1);
                    break;
                case Pass.touch:
                    // Two opposite drags through the ordinary input path.
                    if(elapsed<3.6){
                        float q=(float)elapsed/3.6f;
                        float x=195+156*Mathf.Sin(2*Mathf.PI*q);
                        p=new PetTouch{Down=phoneContact<0,Held=true,X=x,Y=418,DX=phoneContact<0?0:x-phoneContact};
                        phoneContact=Mathf.RoundToInt(x);
                    }else if(phoneContact>=0){
                        p=new PetTouch{X=195,Y=418,Up=true};phoneContact=-2;
                    }else if(phoneContact==-2 && elapsed>=3.75){
                        p=new PetTouch{X=195,Y=440,Down=true,Held=true};phoneContact=-3;
                    }else if(phoneContact==-3){
                        p=new PetTouch{X=195,Y=440,Up=true};phoneContact=-4;
                    }else if(phoneContact==-4){
                        if(acting==Act.Poke)atlasGreets++;
                        phoneContact=-5;
                    }else if(elapsed>=6.3){
                        if(branch+1<LifeAtlasSamples.Counts[LifeAtlasSamples.Families])AtlasStage(branch+1,0);
                        else PhoneEnter(Pass.end);
                    }
                    break;
                case Pass.end:
                    if(elapsed>.65){
                        Debug.Log("PET_ATLAS_PHONE greetings="+atlasGreets);
                        PhoneEnd(atlasGreets==12?1:-1);
                    }
                    break;
            }
        }
#endif
        void PhoneSample(){
            PetFrame((int)phonePass,trialStage,branch,clock,frameStart,paintCost,pet.Vertices,
                Application.targetFrameRate,AbyssBudget.Economy?1:0,GC.CollectionCount(0));
        }
    }
}
