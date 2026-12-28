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
        enum ActionKind { Push, Run, Shape, Leap }
        static readonly string[,] Names={
            {"Core Push","Switchback","Barbell Lift","Pulley Press","Hill Freight","Dock Control","Power Circuit"},
            {"Glass House","Narrow Passage","Spring Room","Bank & Slide","Glass Well","Tailwind","Updraft"},
            {"Shadow Match","Missing Beat","Memory Lab","Echo Code","Ink Pipes","Twin Pipes","Lab Remix"},
            {"Track Steps","Twin Tracks","Pace Change","Hurdle Run","Low Clearance","Hill Climb","Lab Marathon"}
        };
        static readonly string[] Flight={"Twin Spires","Cargo Climb","Reactor Run","Low Road","Jet Stream","Underbelly","Bank Shot","Thin Ice",
            "Dive Bell","Cross Current","Pulse Gate","Ricochet","Storm Drain",
            "Slipstream","Pinwheel","Gravity Hook","Whirlpool","Counterflow","Undertow","Polarity","Bank Run","Maelstrom","Storm Core",
            "Moon Bounce","Spin Cycle","Sky Rail","Soft Landing","Double Take","Tidal Bore","Switchback","Cyclone","Deep Freeze","Supernova",
            "Turnstile","Cross Traffic","Flywheel","High Window","Double Clutch","Tide Lock","Counterweight","Overdrive","Undertow Express","Midnight Run"};

        public static string Title(int skill,int lesson){
            if(skill==1 && lesson>=7 && lesson<7+Flight.Length)return Flight[lesson-7];
            return skill>=0 && skill<4 && lesson>=0 && lesson<7 ? Names[skill,lesson] : "Training";
        }

        readonly int skill, level, cleared, rank;
        // Rotate the phrase only after a paid-out victory in this lesson.
        // A retry, pause or relaunch keeps the same goals and order.
        int cue, precision;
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
        public Action<string,float,float> Sfx;
        static readonly string[] Notes={"xylo_0","xylo_1","xylo_2","xylo_3","xylo_4","xylo_5"};
        // Only quiet intermediate cues are throttled. A fast release must
        // still land, lock or score, even after a cue on the previous frame.
        float nextCue;
        void Cue(string clip,float gain,float pitch=1){
            if(t<nextCue)return;
            nextCue=t+.095f;
            Sfx?.Invoke(clip,gain,pitch);
        }
        bool active, pressed, showHelp;
        int round, consecutiveMisses;
        float t, elapsed, block, wait, impulse;
        string notice;
        bool positive;
        ActionKind kind;
        internal float FootLift=>kind switch{
            ActionKind.Run=>RunHeight,
            ActionKind.Leap when flying=>96*Sin(PI*Clamp01(flight/LeapTime)),
            _=>0
        };

        public PetExercise(int skill,int lesson,int cleared=0){
            if(skill<0 || skill>3 || (skill==1 ? lesson<7||lesson>9 : lesson<0||lesson>6))
                throw new ArgumentOutOfRangeException(nameof(lesson));
            this.skill=skill;
            this.cleared=Max(0,cleared);
            rank=Min(4,this.cleared);
            level=skill==1 ? lesson-3 : lesson;
            if(skill==1){
                Target=lesson+4;
                heights=new float[Target+1];
                for(int i=0;i<Target;i++)
                    heights[i+1]=heights[i]+(StarLeap?142:189)+(rank==0?(i%2)*32:(CueFor(i)%3)*16);
            }
            if(skill==0)Target=Loads[level].Length+rank;
            if(skill==3)Target=Courses[level].Length+rank;
            if(skill==2)Target=PuzzleRounds;
            BeginRound();
            Pose();
        }

        ActionKind Choose(){
            switch(skill){
                case 0:return ActionKind.Push;
                case 1:return ActionKind.Leap;
                case 2:return ActionKind.Shape;
                default:return ActionKind.Run;
            }
        }

        int CueFor(int step)=>(cleared%2520)*13+level*5+skill*11+step*7;

        void BeginRound(){
            round=Progress;
            // Coprime steps walk the small hand-authored decks. Reduce the
            // count before arithmetic so even a saturated counter is stable.
            cue=CueFor(round);
            precision=rank;
            kind=Choose();
            elapsed=0;
            pressed=false;
            distance=skew=pace=0;
            if(kind==ActionKind.Push)ResetLoad();
            aim=195; flying=false;
            if(Puzzle)SetPattern();
        }

        // The scene owner calls this on a focus loss or cancelled touch.
        // Checkpoint progress and all previously solved pairs are retained.
        public void Cancel(){
            pressed=false;
            if(block>0||flying)return;
            elapsed=distance=skew=pace=0;
            if(kind==ActionKind.Push)ResetLoad();
            if(Puzzle)CancelStamp();
        }

        void Resolve(bool success,string message,float duration=.54f){
            pressed=false;
            positive=success;
            notice=message;
            block=wait=success?duration:.56f;
            impulse=1;
            if(success){Progress++;consecutiveMisses=0;}
            else {Misses++;consecutiveMisses++;}
            if(!success){
                bool slip=kind==ActionKind.Leap && Abs(landingOffset)>GripZone && Abs(landingOffset)<=81;
                Sfx?.Invoke(slip?"creature_slide":"creature_hm",.37f,.96f);
            }else if(Puzzle){
                Sfx?.Invoke(PipeLab?"tube_out":lab==LabRule.Memory?"creature_pop":Notes[3+round%3],.40f,1.04f);
            }
            Feedback?.Invoke(success);
        }

        // Empty taps, UI controls and inspection buttons cannot debit a run.
        bool Accept(PetTouch p){
            if(Puzzle)return CanShape(p);
            if(kind==ActionKind.Push)return p.In(17,498,356,176)||p.Distance(X,Y-30)<=65||
                (Pulley?p.In(129,237,190,226):Raising?p.In(91,BeamY-36,208,72):p.Distance(CoreX,CoreY)<=55);
            if(kind==ActionKind.Run)return RunPad(p);
            return kind==ActionKind.Leap && p.In(15,212,360,452);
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
                }
                if(Puzzle)ShapeInput(touch);
                else if(kind==ActionKind.Run)RunInput(dt);
                else if(pressed){
                    if(!touch.Down)elapsed+=dt;
                    switch(kind){
                        case ActionKind.Push:PushInput(touch,dt);break;
                        case ActionKind.Leap:LeapInput(touch);break;
                    }
                }
            }
            if(kind==ActionKind.Push)MoveLoad(dt);
            if(kind==ActionKind.Run)AdvanceBelt(dt);
            Pose();
            if(ui!=null)Paint(ui);
        }

        bool Celebrate=>block>0 && positive;
        float Transition=>block>0 ? 1-block/wait:0;
        float Kick=>Sin(PI*impulse);
        bool Puzzle=>kind==ActionKind.Shape;

        void Pose(){
            Scale=.49f;
            Stretch=1;
            Tilt=0;
            if(Puzzle)ShapePose();
            else if(kind==ActionKind.Run)RunPose();
            else if(kind==ActionKind.Leap)LeapPose();
            else CorePose();
            if(block>0 && !positive)Tilt+=Sin(impulse*PI*4)*6*impulse;
        }

        // A training assistant calls this only in opt-in QA replays. It
        // returns an ordinary gesture, never mutates a rule or advances time.
        public PetTouch Demo(float dt,bool alternateInput=false){
            if(Won||block>0||flying)return default;
            if(Puzzle)return ShapeDemo(alternateInput);
            if(kind==ActionKind.Push)return PushDemo(dt,alternateInput);
            if(kind==ActionKind.Run)return RunDemo(alternateInput);
            return Touch(BestAim(t+dt+LeapTime)+(alternateInput?5:0),620,pressed && elapsed>.24f);
        }

        PetTouch Touch(float x,float y,bool release){
            return new PetTouch {X=x,Y=y,Down=!pressed,Held=!release,Up=release};
        }
    }
}
