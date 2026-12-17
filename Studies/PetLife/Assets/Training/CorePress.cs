using UnityEngine;
using static UnityEngine.Mathf;

namespace AlienPet.Abyss
{
    internal sealed partial class PetExercise
    {
        // A pair of pressure lobes that may share, alternate or counterbalance
        // a load. One-way notches keep earned distance after a short push.
        int side;
        float grip,error;
        bool TwoPads=>level!=0 && level!=2;
        int RequiredSide{
            get{
                if(!TwoPads)return 0;
                if(rank==0)return round%2==0?-1:1;
                // Alternate paws at first. Later one paw can get a second
                // accent in a row, indicated on the load and on its key.
                int repeat=rank>=2 && Step>=2 && (cleared%3)!=0?1:0;
                return ((Step+(cleared&1)+repeat)&1)==0?-1:1;
            }
        }
        float LeftPowerGoal=>rank==0?.42f+.10f*round:.36f+.038f*(cue%5);
        float PowerGoal{
            get{
                if(rank!=0){
                    if(level==2)return side<0?LeftPowerGoal:LeftPowerGoal+.33f;
                    return .39f+.055f*(cue%9);
                }
                if(level==0)return round==0?.57f:round==1?.71f:.81f;
                if(level==2)return side<0?LeftPowerGoal:.84f-.13f*round;
                return round%2==0?.49f+.043f*level:.83f-.036f*level;
            }
        }
        float PowerWidth=>(level==0?.145f:level<3?.112f:.098f)-.005f*precision;
        float Power(float held)=>PingPong(held*(1+.03f*rank)/(level>=6?1.42f:2.08f),1);
        bool Aligned=>RequiredSide==0 || side==RequiredSide;
        float CoreX=>152+161*(round+(Celebrate?SmoothStep(0,1,Transition):0))/Target;
        float BalanceWidth=>47-2*precision;
        float BalanceX{
            get{
                if(rank==0)return 195+(78+4*round)*Sin(1.38f*t+round)+19*Sin(2.2f*t+.6f);
                // Change both the start side and when the smaller sway catches
                // the main one. The entire band stays inside the 37..353 rail.
                float phase=cue%8*(PI*.25f);
                float sway=Sin(t*(1.38f+.044f*rank)+phase);
                return 195+(78+3*round)*sway+19*Sin(2.2f*t+.76f*(cue%5));
            }
        }

        void PushInput(PetTouch p){
            if(!p.Up)return;
            bool onBeat=Abs(Power(elapsed)-PowerGoal)<=PowerWidth;
            Resolve(Aligned && onBeat,!Aligned ? (RequiredSide<0?"Use the left pad":"Use the right pad") :
                    onBeat?"One notch closer!": Power(elapsed)<PowerGoal?"A little more power":"Gently, a little less");
        }

        void CarryInput(PetTouch p,float dt){
            aim=Clamp(p.X,37,353);
            bool steady=Abs(aim-BalanceX)<=BalanceWidth;
            if(steady){grip+=dt;error=0;}else error+=dt;
            if(grip>=CarryLength)Resolve(true,"Steady paws!");
            else if(error>.92f)Resolve(false,"Follow the weight");
            else if(p.Up)Resolve(false,"Keep holding to lift");
        }

        float CarryLength=>(level>=6?2.9f:2.15f)+.085f*rank;
        float BeamAngle=>Clamp((aim-BalanceX)/120,-.7f,.7f);
        float BeamY=>350-Min(1,grip/CarryLength)*86;

        void CorePose(){
            if(kind==ActionKind.Carry){
                X=195+(aim-195)*.24f;Y=477-Min(1,grip/CarryLength)*66;
                Scale=.45f;Tilt=-BeamAngle*13;Stretch=1+.12f*grip/CarryLength;
            }else{
                float effort=pressed?Power(elapsed):0;
                X=CoreX-84-effort*4+(Celebrate?8*Kick:0);
                Y=449;Scale=.42f;
                Tilt=-11*effort+(Celebrate?-12*Kick:0);
                Stretch=1-.30f*effort+(Celebrate?.28f*Kick:0);
            }
        }

    }
}
