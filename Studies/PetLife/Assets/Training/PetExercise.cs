using System;
using UnityEngine;
using static UnityEngine.Mathf;

namespace AlienPet.Abyss
{
    // A single attempt. All coordinates are 390 × 844 top-left logical units.
    // Input goes through one owner until release. The room owns persistence,
    // awards, pause and retry. The exercise only reports the final success.
    internal sealed partial class PetExercise
    {
        enum ActionKind { Push, Carry, Shape, Bridge, Tide, Swing, Leap }
        static readonly string[,] Names={
            {"Core Push","Twin Cores","Counterweight","Switch Press","Lab Freight","Mold & Move","Vault Run"},
            {"Glass House","Narrow Passage","Spring Room","Bank & Slide","Glass Well","Tailwind","Updraft"},
            {"Shadow Print","Bent Ink","Mirror Gate","Echo Walls","Living Bridge","Shape & Leap","Ink Circuit"},
            {"Star Shuttle","Long Pulses","Pulse Shift","Twin Stars","Ring Swing","Star Press","Pulse Relay"}
        };
        static readonly string[] Flight={"Drift Pads","Star Catch","Slipstream"};

        public static string Title(int skill,int lesson){
            if(skill==1 && lesson>=7 && lesson<=9)return Flight[lesson-7];
            return skill>=0 && skill<4 && lesson>=0 && lesson<7 ? Names[skill,lesson] : "Training";
        }

        readonly int skill, level, cleared, rank;
        // Rotate the phrase only after a paid-out victory in this lesson.
        // A retry, pause or relaunch keeps the same goals and order.
        int cue, precision;
        int Step=>level>=5 ? round/2:round;
        bool Alternate=>level==5 && rank>=2 && (cleared&1)==0;
        public int Target {get;}
        public int Progress {get;private set;}
        public int Misses {get;private set;}
        public bool Won=>Progress>=Target;
        public float X {get;private set;}
        public float Y {get;private set;}
        public float Scale {get;private set;}
        public float Stretch {get;private set;}
        public float Tilt {get;private set;}
        public bool Visible=>true;
        public Action<bool> Feedback;
        bool active, pressed, showHelp;
        int round, consecutiveMisses;
        float t, elapsed, block, wait, impulse;
        string notice;
        bool positive;
        ActionKind kind;

        public PetExercise(int skill,int lesson,int cleared=0){
            if(skill<0 || skill>3 || (skill==1 ? lesson<7||lesson>9 : lesson<0||lesson>6))
                throw new ArgumentOutOfRangeException(nameof(lesson));
            this.skill=skill;
            this.cleared=Max(0,cleared);
            rank=Min(4,this.cleared);
            level=skill==1 ? lesson-3 : lesson;
            Target=level==6 ? 5 : level==3 || level==5 ? 4 : 3;
            BeginRound();
            Pose();
        }

        ActionKind Choose(){
            // Mixed exercises can lead with the second familiar gesture.
            bool odd=(round%2==1)^Alternate;
            switch(skill){
                case 0:
                    if(level==4 || (level==6 && odd))return ActionKind.Carry;
                    if(level==5 && !odd)return ActionKind.Shape;
                    return ActionKind.Push;
                case 1:
                    if(level==5 && odd)return ActionKind.Tide;
                    return ActionKind.Leap;
                case 2:
                    if(level==4 || (level==6 && odd))return ActionKind.Bridge;
                    if(level==5 && odd)return ActionKind.Leap;
                    return ActionKind.Shape;
                default:
                    if(level==4 || (level==6 && odd))return ActionKind.Swing;
                    if(level==5 && odd)return ActionKind.Push;
                    return ActionKind.Tide;
            }
        }

        void BeginRound(){
            round=Progress;
            // Coprime steps walk the small hand-authored decks. Reduce the
            // count before arithmetic so even a saturated counter is stable.
            cue=(cleared%2520)*13+level*5+skill*11+round*7;
            precision=rank;
            kind=Choose();
            elapsed=0;
            pressed=false;
            grip=0; error=0; side=0;
            aim=195; flying=false;
            stage=0;
            if(Puzzle)SetPattern();
        }

        // The scene owner calls this on a focus loss or cancelled touch.
        // Checkpoint progress and all previously shaped cells are retained.
        public void Cancel(){
            pressed=false;
            if(block>0)return;
            elapsed=grip=error=0;
            side=stage=0;flying=false;
            lastCell=-1;
            drawing=false;
        }

        void Resolve(bool success,string message,float duration=.54f){
            pressed=false;
            positive=success;
            notice=message;
            block=wait=success?duration:.56f;
            impulse=1;
            if(success){Progress++;consecutiveMisses=0;}
            else {Misses++;consecutiveMisses++;}
            Feedback?.Invoke(success);
        }

        // Empty taps, UI controls and inspection buttons cannot debit a run.
        bool Accept(PetTouch p){
            if(Puzzle)return CanShape(p);
            if(kind==ActionKind.Push){
                if(p.In(25,589,165,83)||p.In(200,589,165,83))return true;
                return !TwoPads && (p.In(17,499,356,80)||p.In(CoreX-137,324,178,135));
            }
            if(kind==ActionKind.Swing)return p.In(15,216,360,448);
            if(kind==ActionKind.Leap)return p.In(15,212,360,452);
            return p.In(15,270,360,394);
        }

        public void Draw(PetUI ui,float dt,PetTouch touch,bool hints,Func<bool> start){
            dt=Clamp(dt,0,.1f);
            t+=dt;
            impulse=Max(0,impulse-dt*2.2f);
            if(block>0){
                block=Max(0,block-dt);
                if(block==0 && !Won){
                    if(positive)BeginRound();
                    else if(!Puzzle){
                        Cancel();
                        // Only widen the visible hit band between attempts.
                        // Keep the phase, phrase and trajectory predictable.
                        if(consecutiveMisses>=2)precision=Max(0,rank-2*(consecutiveMisses-1));
                    }
                }
            }
            showHelp=hints || consecutiveMisses>=2;
            if(flying)AdvanceLeap(dt);
            else if(!Won && block==0){
                if(touch.Down && !pressed && Accept(touch)){
                    if(!active && !start())return;
                    active=true;
                    pressed=true;
                    elapsed=0;
                    side=touch.X<195 ? -1:1;
                }
                if(Puzzle)ShapeInput(touch);
                else if(kind==ActionKind.Tide)TideInput(touch,dt);
                else if(pressed){
                    if(!touch.Down)elapsed+=dt;
                    switch(kind){
                        case ActionKind.Push:PushInput(touch);break;
                        case ActionKind.Carry:CarryInput(touch,dt);break;
                        case ActionKind.Leap:LeapInput(touch);break;
                        case ActionKind.Swing:SwingInput(touch);break;
                    }
                }
            }
            Pose();
            if(ui!=null)Paint(ui);
        }

        bool Celebrate=>block>0 && positive;
        float Transition=>block>0 ? 1-block/wait:0;
        float Kick=>Sin(PI*impulse);
        bool Puzzle=>kind==ActionKind.Shape || kind==ActionKind.Bridge;

        void Pose(){
            Scale=.49f;
            Stretch=1;
            Tilt=0;
            if(Puzzle)ShapePose();
            else if(kind==ActionKind.Tide || kind==ActionKind.Swing)FerryPose();
            else if(kind==ActionKind.Leap)LeapPose();
            else CorePose();
            if(block>0 && !positive)Tilt+=Sin(impulse*PI*4)*6*impulse;
        }

        // A training assistant calls this only in opt-in QA replays. It
        // returns an ordinary gesture, never mutates a rule or advances time.
        public PetTouch Demo(float dt,bool alternateInput=false){
            if(Won||block>0||flying)return default;
            if(Puzzle)return ShapeDemo(alternateInput);
            if(kind==ActionKind.Push){
                float x=RequiredSide<0 || (!TwoPads && alternateInput)?95:288;
                return Touch(x,628,pressed && Abs(Power(elapsed+dt)-PowerGoal)<.045f);
            }
            if(kind==ActionKind.Carry)return Touch(BalanceX,626,false);
            if(kind==ActionKind.Tide){
                if(Floating)return default;
                return Touch(CrossCurrent && alternateInput?95:195,621,pressed && elapsed+dt>=BeatLength);
            }
            if(kind==ActionKind.Swing)return Touch(195,621,pressed && Abs(SwingX(elapsed+dt)-PostX)<12 && elapsed>.25f);
            return Touch(PadX(t+LeapTime),620,pressed && elapsed>.65f);
        }

        PetTouch Touch(float x,float y,bool release){
            return new PetTouch {X=x,Y=y,Down=!pressed,Held=!release,Up=release};
        }
    }
}
