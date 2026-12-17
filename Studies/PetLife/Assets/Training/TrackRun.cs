using static UnityEngine.Mathf;

namespace AlienPet.Abyss
{
    internal sealed partial class PetExercise
    {
        // Each entry is one step on the moving track. A rhythm input is a
        // new tap, never a held press or a release into a power gauge.
        enum Stride { Step, Left, Right, Jump, Duck }
        const string StepKeys="SLRJD";
        static readonly string[] Courses={
            "SSSS","LRLRL","LRLRLR","LRJLRJL","LRJDLRDJ","LRJLLDRRJ","LRJJDRRDLJ"
        };
        float pace;
        Stride Foot=> (Stride)StepKeys.IndexOf(Courses[level][(round+cleared%Target)%Target]);
        int Lanes=>level==0?1:level<3?2:level==3?3:4;
        float LaneWidth=>348f/Lanes;
        int StepLane=>Foot==Stride.Left||Foot==Stride.Step?0:Foot==Stride.Right?Lanes-1:Foot==Stride.Jump?1:2;
        float StepX(int lane)=>21+LaneWidth*(lane+.5f);
        Stride KeyAt(int lane)=>level==0?Stride.Step:lane==0?Stride.Left:lane==Lanes-1?Stride.Right:lane==1?Stride.Jump:Stride.Duck;
        int tappedLane;
        bool Uphill=>level>=5 && (round+cleared%Target)%Target>=Target/2;
        float Interval{
            get{
                float change=level<2?0:((round+cleared%Target)%3==1?.24f:-.03f);
                return 1.15f-level*.062f+.034f*(cue%5)-rank*.035f+change-(Uphill?.08f:0);
            }
        }
        float RunWindow=>.39f-level*.023f-precision*.012f+(consecutiveMisses>=2?.095f:0);
        float Speed=>172/Interval;
        float BeatX=>198+(Interval-pace)*Speed;
        bool OnBeat=>Abs(pace-Interval)<=RunWindow;
        float RunArc=>Celebrate?Sin(PI*Transition):0;
        float TrackY(float x)=>444-(Uphill?(x-85)*.155f:0);

        bool RunPad(PetTouch p){
            if(!p.In(21,583,348,88))return false;
            tappedLane=Min((int)((p.X-21)/LaneWidth),Lanes-1);
            return true;
        }

        void RunInput(float dt){
            if(pressed){
                bool footOK=tappedLane==StepLane;
                Resolve(OnBeat && footOK,!footOK?"Tap the lit key":!OnBeat?pace<Interval?"Wait for the star":"A little sooner":
                    Foot==Stride.Jump?"Over!":Foot==Stride.Duck?"Under!":"In stride!",Foot==Stride.Jump||Foot==Stride.Duck?.47f:.32f);
                return;
            }
            // Before a first tap or after a miss, let the target cycle
            // indefinitely. Once running a missed beat stops at its checkpoint.
            pace+=dt;
            if(pace<=Interval+RunWindow)return;
            if(active && consecutiveMisses==0)Resolve(false,"Catch the next beat");
            else pace=0;
        }

        void RunPose(){
            float step=Reduced?0:Abs(Sin(PI*pace/Interval));
            float kick=RunArc;
            bool jump=Foot==Stride.Jump, duck=Foot==Stride.Duck;
            X=96+17*kick;
            Y=TrackY(X)-step*8-(jump?98:duck?0:19)*kick;
            Scale=.405f;
            Stretch=.94f+.13f*step+(duck?-.38f:jump?.22f:.09f)*kick;
            Tilt=-6-step*5-(duck?16:4)*kick;
        }

        PetTouch RunDemo(bool alternate){
            if(Abs(Interval-pace)>(alternate?.07f:.04f))return default;
            return Touch(StepX(StepLane),626,false);
        }
    }
}
