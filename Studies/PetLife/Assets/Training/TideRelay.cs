using UnityEngine;
using static UnityEngine.Mathf;

namespace AlienPet.Abyss
{
    internal sealed partial class PetExercise
    {
        int stage;
        bool Twin=>level==3 || level==6;
        bool CrossCurrent=>level==2;
        float ShortBeat=>rank==0?1.32f:1.14f+.095f*(cue%6);
        float LongBeat=>rank==0?2.62f:2.28f+.13f*(cue%5);
        float PulseDuration(int leg){
            if(CrossCurrent)return side<0?ShortBeat:LongBeat;
            if(rank==0){
                if(level==0)return 1.62f+.37f*round;
                return (round+leg)%2==0?1.41f:2.81f;
            }
            if(level==0)return 1.28f+.19f*(cue%8);
            bool shortFirst=((cleared&1)+Step+leg)%2==0;
            return shortFirst?ShortBeat:LongBeat;
        }
        float BeatLength=>PulseDuration(stage/2);
        float BeatWindow=>(level==0?.46f:level<4?.35f:.275f)-.012f*precision;
        float WaveLength=>Twin?106:218;
        float WaveStart=>84+WaveLength*(stage/2);
        float Crest=>BeatLength*24;
        float WaveY(float f)=>448-4*f-Crest*Sin(PI*f);
        bool Floating=>stage%2==1;
        float Relax=>Floating?Min(elapsed/.9f,1):0;
        float Tension=>pressed && !Floating?Min(elapsed/BeatLength,1):0;
        float SwingPhase(float seconds)=>Sin(seconds*((level>=6?2.45f:1.85f)+.03f*rank)-PI*.5f)*.68f;
        float SwingX(float seconds)=>195+194*Sin(SwingPhase(seconds));
        float SwingAngle=>SwingPhase(elapsed);
        float BobX=>SwingX(elapsed);
        float BobY=>232+194*Cos(SwingAngle);
        float PostX=>rank==0?(round%2==0?277:107):
            195+(((cleared&1)+Step)%2==0?1:-1)*(38+9*(cue%5));
        float CatchWidth=>(level>=6?31:41)-precision;

        void TideInput(PetTouch p,float dt){
            if(Floating){
                if(pressed){Resolve(false,"Rest between pulses");return;}
                elapsed+=dt;
                if(elapsed>=.9f){
                    if(!Twin || stage==3)Resolve(true,"Star delivered!");
                    else {stage=2;elapsed=0;side=0;}
                }
                return;
            }
            if(!pressed)return;
            if(!p.Down)elapsed+=dt;
            if(elapsed>BeatLength+BeatWindow){
                Resolve(false,"Release a little sooner");
            }else if(p.Up){
                if(elapsed<BeatLength-BeatWindow){
                    Resolve(false,"Hold through the current");return;
                }
                pressed=false;
                stage++;
                elapsed=0;
            }
        }

        void SwingInput(PetTouch p){
            if(!p.Up)return;
            bool caught=Abs(BobX-PostX)<=CatchWidth;
            Resolve(caught,caught?"Ring caught!":"Release over the cradle",.71f);
        }

        void FerryPose(){
            if(kind==ActionKind.Swing){
                float f=Celebrate?SmoothStep(0,1,Transition):0;
                X=Lerp(BobX,PostX,f);
                Y=Lerp(BobY+52,502,f);
                Tilt=-SwingAngle*22*(1-f);
                Scale=.38f;
                Stretch=1.05f+.15f*Abs(Cos(SwingAngle*2.25f));
            }else{
                float f=SmoothStep(0,1,Relax);
                X=WaveStart+WaveLength*f-Tension*5;
                Y=WaveY(f)-48*Sin(PI*f);
                Scale=.398f;
                Tilt=-8*Tension-15*Sin(2*PI*f);
                Stretch=1-.29f*Tension+.26f*Sin(PI*f);
            }
        }

    }
}
