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
        int PhraseStep=>(round+cleared%Courses[level].Length)%Courses[level].Length;
        Stride Foot=>level==1?((round+cleared%2)%2==0?Stride.Left:Stride.Right):
            (Stride)StepKeys.IndexOf(Courses[level][PhraseStep]);
        int Lanes=>level==0?1:level<3?2:level==3?3:4;
        float LaneWidth=>348f/Lanes;
        int StepLane=>Foot==Stride.Left||Foot==Stride.Step?0:Foot==Stride.Right?Lanes-1:Foot==Stride.Jump?1:2;
        float StepX(int lane)=>21+LaneWidth*(lane+.5f);
        Stride KeyAt(int lane)=>level==0?Stride.Step:lane==0?Stride.Left:lane==Lanes-1?Stride.Right:lane==1?Stride.Jump:Stride.Duck;
        int tappedLane;
        bool Uphill=>level>=5 && PhraseStep>=Courses[level].Length/2;
        float Interval{
            get{
                float change=level<2?0:(PhraseStep%3==1?.24f:-.03f);
                return 1.15f-level*.062f+.034f*(cue%5)-rank*.035f+change-(Uphill?.08f:0);
            }
        }
        float RunWindow=>.39f-level*.023f-precision*.012f+(consecutiveMisses>=2?.095f:0);
        float Speed=>172/Interval;
        float BeatX=>198+(Interval-pace)*Speed;
        bool OnBeat=>Abs(pace-Interval)<=RunWindow;
        // Same screen units per metre as Orbit Ball. The belt traverses
        // the distance to the pet in one half flight, even on an early tap.
        const float Gravity=9.81f*240;
        float belt,grade;
        int streak;
        float RunTime=>Foot==Stride.Jump?.59f:Foot==Stride.Duck?.46f:.25f;
        float RunAge=>Celebrate||Won?wait-block:0;
        float RunPhase=>Clamp01(RunAge/RunTime);
        float RunArc=>4*RunPhase*(1-RunPhase);
        float RunHeight=>Foot==Stride.Duck?0:.5f*Gravity*RunAge*Max(0,RunTime-RunAge);
        float GateLead=>330-156*Clamp01(pace/(Interval+RunWindow));
        const float RunnerX=96;
        float CrossingSpeed=>2*(GateLead-RunnerX)/RunTime;
        float GateX=>GateLead-CrossingSpeed*RunAge;
        float TrackY(float x)=>444-(x-85)*grade;
        void AdvanceBelt(float dt){
            if(block<=0)grade=MoveTowards(grade,Uphill?.155f:0,dt*.52f);
            if(Reduced||Won&&!Celebrate)return;
            float speed=Celebrate?CrossingSpeed:block>0?0:156/(Interval+RunWindow);
            belt=Repeat(belt+dt*speed,32);
        }

        bool RunPad(PetTouch p){
            if(!p.In(21,583,348,88))return false;
            tappedLane=Min((int)((p.X-21)/LaneWidth),Lanes-1);
            return true;
        }

        void RunInput(float dt){
            if(pressed){
                bool footOK=tappedLane==StepLane;
                bool perfect=footOK && Abs(pace-Interval)<=RunWindow*.32f;
                streak=perfect?streak+1:0;
                if(OnBeat && footOK){
                    string beat=Foot==Stride.Jump?"creature_whoosh":Foot==Stride.Duck?"creature_swing":
                        Foot==Stride.Right||Foot==Stride.Step&&(round&1)!=0?"drum_hi":"drum_lo";
                    Sfx?.Invoke(beat,.42f,1+.025f*Min(streak,4));
                }
                Resolve(OnBeat && footOK,!footOK?"Tap the lit key":!OnBeat?pace<Interval?"Wait for the star":"A little sooner":
                    streak>=3?"Perfect streak!":perfect?"Perfect!":Foot==Stride.Jump?"Over!":Foot==Stride.Duck?"Under!":"In stride!",RunTime+.09f);
                return;
            }
            // Before a first tap or after a miss, let the target cycle
            // indefinitely. Once running a missed beat stops at its checkpoint.
            pace+=dt;
            if(pace<=Interval+RunWindow)return;
            if(active && consecutiveMisses==0){streak=0;Resolve(false,"Catch the next beat");}
            else pace=0;
        }

        void RunPose(){
            float step=Reduced||Celebrate?0:Abs(Sin(PI*pace/Interval));
            float kick=RunArc;
            bool jump=Foot==Stride.Jump, duck=Foot==Stride.Duck;
            float land=Reduced||duck?0:Sin(PI*Clamp01((RunAge-RunTime)/.09f));
            X=RunnerX;
            Y=TrackY(X)-RunHeight;
            Scale=.405f;
            Stretch=.94f+.13f*step+(duck?-.38f:jump?.22f:.09f)*kick-(jump?.22f:.11f)*land;
            Tilt=-6-step*5-(duck?16:4)*kick;
        }

        PetTouch RunDemo(bool alternate){
            if(Abs(Interval-pace)>(alternate?.07f:.04f))return default;
            return Touch(StepX(StepLane),626,false);
        }
    }
}
