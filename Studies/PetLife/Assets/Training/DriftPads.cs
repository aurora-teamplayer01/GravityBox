using UnityEngine;
using static UnityEngine.Mathf;

namespace AlienPet.Abyss
{
    internal sealed partial class PetExercise
    {
        const float LeapTime=.73f;
        float aim,flight;
        bool flying;
        float LaunchX=>(rank==0?round:cue)%2==0?107:283;
        float PadX(float time){
            float speed=level>=6?1.48f:1.04f;
            if(rank==0)return 195+93*Sin(time*speed+round*2.5f);
            // Alternate the longer and shorter half of the sweep. AdvanceLeap
            // and the predictive guide both evaluate this exact same curve.
            float phase=time*(speed+.023f*rank)+cue%8*(PI*.25f);
            phase+=.056f*rank*Sin(phase+(cue%3)*(2*PI/3));
            return 195+93*Sin(phase);
        }
        float GripZone=>(level==4?53:level==5?48:39)-1.25f*precision;
        float LandingY=>330-(rank==0?(round%2)*32:(cue%3)*16);

        void LeapInput(PetTouch p){
            aim=Clamp(p.X,44,346);
            if(p.Up){
                pressed=false;
                flying=true;
                flight=0;
            }
        }

        void AdvanceLeap(float dt){
            flight+=dt;
            if(flight<LeapTime)return;
            flying=false;
            float delta=Abs(aim-PadX(t-(flight-LeapTime)));
            bool hit=delta<=GripZone;
            Resolve(hit,hit?"Stuck the landing!":delta<=81?"The purple edge is slick":"Aim ahead of the pad");
        }

        void LeapPose(){
            float f=flying?Clamp01(flight/LeapTime):block>0?1:0;
            float h=pressed?Min(elapsed*3,1):0;
            Tilt=pressed?(aim-195)*-.085f:-8*Sin(PI*f)*Sign(aim-LaunchX);
            X=Lerp(LaunchX,aim,f);
            Y=Lerp(519,LandingY,f)-93*Sin(PI*f);
            Stretch=1-.28f*h+.22f*Sin(PI*f);
            Scale=.36f;
            if(block>0){
                if(positive){X=PadX(t)+(aim-PadX(t-blockOffset))*(1-Transition);Stretch-=.19f*Kick;}
                else {Y+=201*Transition*Transition;Stretch+=.23f*Kick;}
            }
        }

        float blockOffset=>wait-block;

    }
}
