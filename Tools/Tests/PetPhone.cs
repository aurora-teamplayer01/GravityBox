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
        enum Pass { settle, home, reveal, touch, repeat, end }
        bool phoneRun,phoneInterrupted,phoneApex;
        Pass phonePass;
        int branch,trialStage,phoneContact;
        double since,frameStart,paintStart,paintCost;
        int[] kinds={3,2,0,1};
        int variant;
        string testRoot;
        void PhoneInit(){
            var mode=Environment.GetEnvironmentVariable("PET_PHONE_TEST");
            foreach(var a in Environment.GetCommandLineArgs())if(a.StartsWith("petPhone=",StringComparison.Ordinal))mode=a.Substring(9);
            if(mode!="full"&&mode!="apex")return;
            phoneRun=true;phoneApex=mode=="apex";
            Screen.sleepTimeout=SleepTimeout.NeverSleep;
            testRoot=Path.Combine(Application.temporaryCachePath,"pet-timing-"+Guid.NewGuid().ToString("N"));
            PetStart(Screen.width,Screen.height,AbyssBudget.PortraitPixels,phoneApex?1:0);
            PhoneProfile();
        }
        void PhoneProfile(){
            branch=kinds[variant];
            m=new PetLifeModel(Path.Combine(testRoot,"line"+branch),null,"0123456789abcdef0123456789abcde"+branch);
            d.Age=4;d.Intro=true;
            if(phoneApex)while(d.Stage<9)PhoneGrow();
            trialStage=d.Stage;
            Go(Page.Home);
            PhoneEnter(Pass.settle);
        }
        void PhoneGrow(){
            var g=m.Goal;
            d.XP=g.XP;d.Drops=g.Drops;d.Crystals=g.Crystals;d.Wins=g.Fresh;
            for(int k=0;k<4;k++){d.Stats[k]=Math.Max(g.Min,d.Stats[k]);d.Need[k]=95;}
            d.Stats[branch]+=Math.Max(0L,g.Total-m.Total);
            if(!m.Evolve()||!string.IsNullOrEmpty(m.Error))throw new InvalidOperationException("Failed test evolution "+m.Error);
        }
        void PhoneEnter(Pass nextPass){
            phonePass=nextPass;since=PetNow();phoneContact=-1;
            if(nextPass==Pass.settle)PetMark(d.Stage,branch);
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
            switch(phonePass){
                case Pass.settle:
                    if(elapsed>(variant==0&&(d.Stage==0||phoneApex)?3.0:1.2))
                        PhoneEnter(Pass.home);
                    break;
                case Pass.home:
                    if(elapsed<(phoneApex?4:5.5))break;
                    if(d.Stage==9){PhoneEnter(Pass.touch);break;}
                    // Includes the real save + first frame of the new animation.
                    PhoneGrow();trialStage=album=d.Stage;BeginReveal(false);PhoneEnter(Pass.reveal);
                    break;
                case Pass.touch:
                    if(elapsed>=(phoneApex?9:18)){
                        if(phoneApex){album=9;BeginReveal(true);PhoneEnter(Pass.repeat);}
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
        }
        void PhoneSample(){
            PetFrame((int)phonePass,trialStage,branch,clock,frameStart,paintCost,pet.Vertices,
                Application.targetFrameRate,AbyssBudget.Economy?1:0,GC.CollectionCount(0));
        }
    }
}
