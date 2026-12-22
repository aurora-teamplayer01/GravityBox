using static UnityEngine.Mathf;

namespace AlienPet.Abyss
{
    internal sealed partial class PetExercise
    {
        const float LeapTime=.73f,FootLine=519;
        float aim,flight,starX,takeoffX,landingOffset;
        bool flying,starCaught;

        // Positions are in shaft space, measured up from the first ledge.
        // The pet rides the very same pad before and after each hand-off.
        // Stepping the camera never moves the controls or changes a hit test.
        readonly float[] heights;
        float Rise=>heights[round+1]-heights[round];
        bool LastPad=>round+1==Target;
        float CameraHeight{
            get{
                float offset=0;
                if(flying)offset=SmoothStep(0,.78f,flight/LeapTime);
                else if(Won)offset=SmoothStep(.78f,.56f,block>0?Transition:1);
                else if(block>0)offset=SmoothStep(.78f,positive?1:0,Transition);
                return heights[round]+offset*Rise;
            }
        }
        float ScreenY(int index)=>FootLine+CameraHeight-heights[index];
        float LaunchX=>flying?takeoffX:RiderX;
        float RiderX=>round==0?(rank==0||cue%2==0?107:283):PadX(t,round-1);
        float PadX(float time)=>PadX(time,round);
        float PadX(float time,int step){
            float speed=level>=6?1.48f:1.04f;
            if(rank==0)return 195+93*Sin(time*speed+step*2.5f);
            // AdvanceLeap and the predictive guide evaluate the same curve.
            int seed=CueFor(step);
            float phase=time*(speed+.023f*rank)+seed%8*(PI*.25f);
            phase+=.056f*rank*Sin(phase+(seed%3)*(2*PI/3));
            return 195+93*Sin(phase);
        }

        bool StarLeap=>level>=5;
        bool Assisted=>consecutiveMisses>=2;
        float BaseGrip=>(level==4?53:level==5?48:39)-1.25f*rank;
        float GripZone=>BaseGrip+1.25f*(rank-precision)+(Assisted?5:0);
        float Wind=>level<6?0:((cue&1)==0?1:-1)*(22+2*(cue%5));
        float ArcX(float x,float f)=>Lerp(LaunchX,x,f)+Wind*f*f;
        float ArcY(float f)=>ScreenY(round)-Rise*f-(StarLeap?106:93)*Sin(PI*f);
        float Touchdown=>ArcX(aim,1);

        // Pick a point *within* the future grip strip, then put a star on
        // that path. An off-centre landing can miss it. The pickup freezes
        // at release and is tested on crossing, not on a particular frame.
        float StarReach=>(level==5?15:13)-.5f*precision+(Assisted?6:0);
        float BestAim(float arrival){
            float side=cue%4<2?1:-1;
            return PadX(arrival)-Wind+(StarLeap?side*17:0);
        }
        float PickupX=>flying||block>0?starX:ArcX(BestAim(t+LeapTime),.5f);
        bool PassesStar=>Abs(ArcX(aim,.5f)-PickupX)<=StarReach;
        void AimBand(out float center,out float radius){
            float ideal=PadX(t+LeapTime)-Wind;
            float low=Max(44,ideal-GripZone),high=Min(346,ideal+GripZone);
            if(StarLeap){
                float best=BestAim(t+LeapTime);
                low=Max(low,best-2*StarReach);
                high=Min(high,best+2*StarReach);
            }
            center=(low+high)*.5f;
            radius=(high-low)*.5f;
        }

        void LeapInput(PetTouch p){
            aim=Clamp(p.X,44,346);
            if(p.Up){
                pressed=false;
                takeoffX=RiderX;
                starX=PickupX;
                starCaught=false;
                flying=true;
                flight=0;
                Sfx?.Invoke("creature_whoosh",.42f,1.03f+.035f*(round%4));
            }
        }

        void AdvanceLeap(float dt){
            float previous=flight;
            flight+=dt;
            if(StarLeap && previous<LeapTime*.5f && flight>=LeapTime*.5f){
                starCaught=PassesStar;
                if(starCaught)Cue(Notes[3+round%3],.36f);
            }
            if(flight<LeapTime)return;
            flying=false;
            landingOffset=Touchdown-PadX(t-(flight-LeapTime));
            float delta=Abs(landingOffset);
            bool missStar=StarLeap&&!starCaught;
            bool hit=delta<=GripZone&&!missStar;
            if(hit)Sfx?.Invoke("creature_land",.42f,LastPad?1.17f:1.02f);
            Resolve(hit,hit?LastPad?"Candy collected!":StarLeap?"Star and landing!":"Stuck the landing!":
                missStar?"Pass through the star first":delta<=81?"The purple edge is slick":"Aim ahead of the pad",
                LastPad?.75f:.54f);
        }

        void LeapPose(){
            float f=flying?Clamp01(flight/LeapTime):block>0||Won?1:0;
            float h=pressed?Min(elapsed*3,1):0;
            Tilt=pressed?(aim-195)*-.085f:-8*Sin(PI*f)*Sign(Touchdown-LaunchX);
            X=ArcX(aim,f);
            Y=ArcY(f);
            Stretch=1-.28f*h+.22f*Sin(PI*f);
            Scale=.36f;
            if(block>0||Won){
                float settle=block>0?Transition:1;
                if(positive){
                    X=PadX(t)+landingOffset*(1-SmoothStep(0,1,settle));
                    Stretch-=.19f*Kick;
                }else{
                    // Slip back to the checkpoint as the camera descends.
                    // The launch pad has kept moving during the attempt.
                    float back=SmoothStep(0,1,settle);
                    X=Lerp(Touchdown,RiderX,back);
                    Y+=Rise*back;
                    Stretch+=.23f*Kick;
                }
            }
        }
    }
}
