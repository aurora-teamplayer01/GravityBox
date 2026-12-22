using System;
using UnityEngine;

namespace AlienPet.Abyss
{
    // Read-only observations for replay QA. Compare what players actually
    // see, not a seed or rank which could change without affecting a task.
    internal sealed partial class PetExercise
    {
        internal (int,int,float,float) ProofCue(){
            int id=(int)kind;
            switch(kind){
                case ActionKind.Push:return (id,(int)Load,StrokeLength,Brake?1:0);
                case ActionKind.Run:return (id,(int)Foot,Interval,Uphill?1:0);
                case ActionKind.Leap:return (id,0,LaunchX,PadX(LeapTime));
                default:return (id,LabSignature(),0,0);
            }
        }
        internal float ProofWidth=>StrokeMargin;
        internal float ProofTravel=>Travel;
        internal float ProofGate=>GateX;
        internal int ProofStreak=>streak;
        internal int ProofRound=>round;
        internal float ProofGrip=>GripZone;
        internal bool ProofStarCaught=>starCaught;
        internal float ProofWind=>Wind;
        internal float FuturePad(float dt)=>PadX(t+dt+LeapTime);
        internal float ProofCamera=>CameraHeight;
        internal float ProofAltitude=>FootLine+CameraHeight-Y;
        internal float ProofFloor=>heights[Progress];
        internal bool ProofRiding=>!flying && block<=0 && !Won && Math.Abs(X-RiderX)<.01f;
        internal bool ProofCandy=>Won && LastPad && positive && Math.Abs(Y-ScreenY(Target))<.01f;

    }

    // Input-only solve + recoverability suite. Nothing in a replay sets a
    // checkpoint, unlock, cooldown, award, evolution parameter or save field.
    internal static partial class PetExerciseProof
    {
        static PetTouch Down(float x,float y)=>new PetTouch {X=x,Y=y,Down=true,Held=true};
        static PetTouch Up(float x,float y)=>new PetTouch {X=x,Y=y,Up=true};
        static bool Accept()=>true;
        static bool Deny()=>false;
        static void Require(bool valid,string description){
            if(!valid)throw new InvalidOperationException("Pet exercise: "+description);
        }

        public static string TestAll(){
            int lessons=0,replays=0;
            var random=new System.Random(682107);
            foreach(int skill in new[]{0,2,3}){
                for(int l=0;l<7;l++){
                    lessons++;
                    CheckRotation(skill,l);
                    foreach(int cleared in new[]{0,1,2,3,4,5,11,2520,int.MaxValue})
                    foreach(int fps in new[]{15,30,60,120})
                    foreach(bool wander in new[]{false,true}){
                        var exercise=new PetExercise(skill,l,cleared);
                        string name=PetExercise.Title(skill,l)+" win="+cleared+" @"+fps+" Hz";
                        float dt=1f/fps;
                        int debits=0,successes=0,failures=0;
                        Func<bool> onStart=()=>{debits++;return true;};
                        exercise.Feedback=ok=>{if(ok)successes++;else failures++;};
                        // Outside presses, a denied start and a spurious
                        // release must not get silently replayed as an action.
                        exercise.Draw(null,dt,Down(190,814),false,onStart);
                        exercise.Draw(null,dt,exercise.Demo(dt),false,Deny);
                        exercise.Draw(null,dt,Up(195,621),false,onStart);
                        Require(debits==0 && exercise.Progress==0 && exercise.Misses==0,name+" ghost input");
                        if(wander){
                            for(int i=0;i<65;i++){
                                float x=random.Next(-20,410),y=random.Next(160,750);
                                exercise.Draw(null,dt,Down(x,y),false,onStart);
                                exercise.Draw(null,dt,new PetTouch{X=390-x,Y=y,Held=true},false,onStart);
                                exercise.Draw(null,dt,Up(x,y),false,onStart);
                                if(i%9==0)exercise.Cancel();
                            }
                            exercise.Cancel();
                        }
                        int step=0,checkedRound=-1,actions=0;
                        while(!exercise.Won && step++<120*fps){
                            if(!wander && exercise.ProofRound!=checkedRound){
                                checkedRound=exercise.ProofRound;
                                Require(exercise.ProofPuzzle(),name+" invalid puzzle "+checkedRound);
                            }
                            // Reverse puzzle solving order and test both
                            // dragging and tapping a symbol into its slot.
                            bool alternate=fps==15 || fps==120;
                            var touch=exercise.Demo(dt,alternate);
                            if(touch.Down)actions++;
                            exercise.Draw(null,dt,touch,wander,onStart);
                            Require(exercise.X>=0 && exercise.X<=390 && exercise.Y>=140 && exercise.Y<=680
                                && exercise.Scale>0 && exercise.Stretch>0 && !float.IsNaN(exercise.Tilt),"invalid pose");
                        }
                        Require(exercise.Won,name+" did not finish");
                        if(skill!=2&&!wander)Require(actions==exercise.Target,name+" wrong stroke count "+actions);
                        if(skill==2&&!wander)Require(actions==ProofMoves(l,cleared),name+" wrong gesture count "+actions);
                        Require(wander||exercise.Misses==0,name+" clean replay missed");
                        exercise.Draw(null,dt,Down(120,630),false,onStart);
                        Require(successes==exercise.Target && exercise.Misses==failures && debits==1,name+" payment or score");
                        replays++;
                    }
                }
            }
            CheckGestures();
            CheckRelief();
            foreach(int fps in new[]{15,30,60,120})CheckPhysics(fps);
            Require(lessons==21,"unexpected training lesson count");
            return lessons+" non-Slime lessons, "+replays+" solves at 15/30/60/120 Hz including all ranks, wander, cancel and re-entry";
        }

        static void CheckRotation(int skill,int lesson){
            var first=new PetExercise(skill,lesson);
            var last=first.ProofCue();
            for(int n=0;n<=32;n++){
                var next=new PetExercise(skill,lesson,n);
                var cue=next.ProofCue();
                string label=PetExercise.Title(skill,lesson)+" after "+n;
                int extra=skill==2 && lesson>=3 && lesson<6?0:Math.Min(4,n);
                Require(next.Target==first.Target+extra,label+" extra checkpoints");
                Require(n==0 ? cue==last : cue!=last,label+" first task did not rotate");
                Require(new PetExercise(skill,lesson,n).ProofCue()==cue,label+" retry changed the task");
                last=cue;
            }
        }

        static void CheckRelief(){
            const float dt=1/30f;
            var push=new PetExercise(0,0,4);
            float width=push.ProofWidth;
            var goal=push.ProofCue();
            for(int n=1;n<=3;n++){
                push.Draw(null,dt,Down(290,620),false,Accept);
                push.Draw(null,dt,Up(290,620),false,Accept);
                for(int i=0;i<30;i++)push.Draw(null,dt,default,false,Accept);
                Require(push.Misses==n && push.Progress==0 && push.ProofCue()==goal,"moving retry target");
                Require(n==1?push.ProofWidth==width:push.ProofWidth>width,"no recovery band");
            }
            Require(push.ProofWidth==new PetExercise(0,0).ProofWidth,"recovery did not return to first band");
            for(int i=0;i<180 && push.Progress==0;i++)push.Draw(null,dt,push.Demo(dt),false,Accept);
            for(int i=0;i<30;i++)push.Draw(null,dt,default,false,Accept);
            Require(push.Progress==1 && push.ProofWidth==width,"recovery persisted after checkpoint");
        }

        static void CheckGestures(){
            const float dt=1/30f;
            var push=new PetExercise(0,0);
            while(push.Progress==0 && push.Misses==0){
                push.Draw(null,dt,push.Demo(dt),false,Accept);
            }
            for(int i=0;i<30;i++)push.Draw(null,dt,default,false,Accept);
            push.Draw(null,dt,Down(290,620),false,Accept);
            push.Draw(null,dt,Up(290,620),false,Accept);
            Require(push.Progress==1 && push.Misses==1,"miss must retain ratchet");
            CheckPuzzles();
            CheckAthletics();
        }

        // Historical controls only. The ten active campaign rooms all use
        // Slime physics and are exercised separately by LifeSlimeProof.
        internal static void TestArchivedPads(){
            CheckStarLeaps();
            CheckClimb();
        }

        static void CheckClimb(){
            foreach(int fps in new[]{15,30,60,120})
            foreach(int cleared in new[]{0,4,9})
            for(int lesson=7;lesson<=9;lesson++){
                float dt=1f/fps;
                var jump=new PetExercise(1,lesson,cleared);
                int ledges=0;
                float floor=0;
                for(int frame=0;frame<fps*40 && !jump.Won;frame++){
                    var action=jump.Demo(dt);
                    if(action.Down){
                        Require(jump.ProofRiding && Math.Abs(jump.ProofAltitude-floor)<.01f,"not riding the previous pad");
                        ledges++;
                    }
                    float prevX=jump.X,prevY=jump.Y,cam=jump.ProofCamera;
                    jump.Draw(null,dt,action,false,Accept);
                    // Focus can be lost after release. The shot is committed
                    // already and must not reset to the departing ledge.
                    if(action.Up)jump.Cancel();
                    Require(jump.ProofCamera>=cam && jump.ProofCamera-cam<dt*400,"discontinuous climb");
                    Require(Math.Abs(jump.X-prevX)<dt*420 && Math.Abs(jump.Y-prevY)<dt*725,$"jump pose snapped ({jump.X-prevX:f2},{jump.Y-prevY:f2}) x{fps}Hz at floor {ledges}");
                    if(jump.ProofFloor!=floor){
                        Require(jump.ProofFloor-floor>=142 && Math.Abs(jump.ProofAltitude-jump.ProofFloor)<.01f,"wrong landing");
                        floor=jump.ProofFloor;
                    }
                    Require(!jump.ProofCandy || jump.Progress==jump.Target,"early candy");
                }
                Require(jump.ProofCandy && ledges==jump.Target && jump.Misses==0,"missing summit candy");
                for(int frame=0;frame<fps;frame++){
                    jump.Draw(null,dt,default,false,Accept);
                    Require(jump.ProofCandy && Math.Abs(jump.ProofAltitude-floor)<.01f,"fell off final ledge");
                }
            }
        }

        static void CheckStarLeaps(){
            foreach(int fps in new[]{15,30,60,120}){
                float dt=1f/fps;
                for(int lesson=7;lesson<=9;lesson++){
                    var jump=new PetExercise(1,lesson);
                    Require(jump.Target==lesson+4,"jump count");
                    Require((jump.ProofWind!=0)==(lesson==9),"air current scope");
                    float original=jump.ProofGrip;
                    for(int trial=0;trial<(lesson==7?1:2);trial++){
                        jump.Draw(null,dt,Down(195,620),true,Accept);
                        // Opposite edge, still on the mint landing. A clean
                        // landing earns nothing without the mid-flight pickup.
                        float x=jump.FuturePad(dt)-jump.ProofWind;
                        float edge=jump.Demo(dt).X<x?34:-34;
                        jump.Draw(null,dt,Up(x+edge,620),true,Accept);
                        for(int i=0;i<fps*2;i++)jump.Draw(null,dt,default,true,Accept);
                        Require(lesson==7?jump.Progress==1:jump.Progress==0&&jump.Misses==trial+1,"midpoint star bypass");
                    }
                    if(lesson!=7)Require(jump.ProofGrip>original,"miss did not widen landing");
                    for(int i=0;i<fps*3&&jump.Progress==0;i++)jump.Draw(null,dt,jump.Demo(dt),true,Accept);
                    Require(jump.Progress==1,"could not recover jump");
                }
                var edgeJump=new PetExercise(1,9);
                for(int i=0;i<fps;i++)edgeJump.Draw(null,dt,default,true,Accept);
                edgeJump.Draw(null,dt,Down(195,620),true,Accept);
                float target=edgeJump.FuturePad(dt)-edgeJump.ProofWind;
                // Cross the star but drop just beyond the landing strip.
                float overshoot=edgeJump.Demo(dt).X<target?-41:41;
                edgeJump.Draw(null,dt,Up(target+overshoot,620),true,Accept);
                for(int i=0;i<fps;i++)edgeJump.Draw(null,dt,default,true,Accept);
                Require(edgeJump.ProofStarCaught && edgeJump.Misses==1 && edgeJump.Progress==0,"star bypassed pad");
            }
        }

        static void CheckAthletics(){
            const float dt=1/30f;
            for(int lesson=0;lesson<7;lesson++){
                var lift=new PetExercise(0,lesson);
                var run=new PetExercise(3,lesson);
                Require(lift.Target==lesson+3 && run.Target==lesson+4,"training ramp");
                lift.Draw(null,dt,Down(170,600),false,Accept);
                for(int i=0;i<80;i++)lift.Draw(null,dt,new PetTouch{X=170,Y=600,Held=true},false,Accept);
                lift.Draw(null,dt,Up(170,600),false,Accept);
                Require(lift.Misses==1 && lift.Progress==0,"holding moved a load");
                for(int i=0;i<90;i++)run.Draw(null,dt,default,false,Accept);
                Require(run.Progress==0 && run.Misses==0,"idle track charged a miss");
                for(int i=0;i<120 && run.Progress==0;i++)run.Draw(null,dt,run.Demo(dt),false,Accept);
                for(int i=0;i<100;i++)run.Draw(null,dt,new PetTouch{X=195,Y=626,Held=true},false,Accept);
                Require(run.Progress==1 && run.Misses==1,"no fresh step or lost checkpoint");
            }
            var dock=new PetExercise(0,5);
            dock.Draw(null,dt,Down(100,620),false,Accept);
            dock.Draw(null,dt,Up(380,620),false,Accept);
            Require(dock.Progress==0 && dock.Misses==1,"overran the dock");
            var step=new PetExercise(3,1);
            for(int i=0;i<120;i++){
                if(step.Demo(dt).Down){
                    step.Draw(null,dt,Down(288,625),false,Accept);
                    break;
                }
                step.Draw(null,dt,default,false,Accept);
            }
            Require(step.Progress==0 && step.Misses==1,"wrong foot advanced");
        }

        // Read motion produced by the same touches as the UI, including the
        // first two free-fall samples and the gate position at take-off.
        static void CheckPhysics(int fps){
            float dt=1f/fps;
            var lift=new PetExercise(0,2);
            float y=610-lift.ProofCue().Item3*.5f;
            lift.Draw(null,dt,Down(195,610),false,Accept);
            var hold=new PetTouch {X=195,Y=y,Held=true};
            lift.Draw(null,dt,hold,false,Accept);
            Require(lift.ProofTravel>0 && lift.ProofTravel<.5f,"weight snapped to finger");
            for(int i=0;i<fps;i++)lift.Draw(null,dt,hold,false,Accept);
            float start=lift.ProofTravel;
            lift.Draw(null,dt,Up(195,y),false,Accept);
            float first=lift.ProofTravel;
            lift.Draw(null,dt,default,false,Accept);
            float g=(2*first-start-lift.ProofTravel)*79/(240*dt*dt);
            Require(Math.Abs(start-.5f)<.001f && Math.Abs(g-9.81f)<.04f,"barbell gravity "+g);
            for(int i=0;i<fps;i++)lift.Draw(null,dt,default,false,Accept);
            Require(lift.Misses==1 && lift.Progress==0 && lift.ProofTravel==0,"missed lift did not reset");

            var run=new PetExercise(3,3);
            for(int i=0;i<12*fps && run.Progress<3;i++){
                float gate=run.ProofGate;
                run.Draw(null,dt,run.Demo(dt),false,Accept);
                if(run.Progress==3)Require(Math.Abs(run.ProofGate-gate)<.01f,"hurdle snapped on jump");
            }
            Require(run.Progress==3 && run.ProofStreak==3,"missed perfect streak");
            float floor=run.Y;
            run.Draw(null,dt,default,false,Accept);
            first=run.Y;
            run.Draw(null,dt,default,false,Accept);
            g=(floor-2*first+run.Y)/(240*dt*dt);
            Require(Math.Abs(g-9.81f)<.04f,"runner gravity "+g);
            int crossing=0;
            for(int i=2;i<Math.Ceiling(.61*fps);i++){
                if(Math.Abs(run.ProofGate-run.X)<39){
                    Require(floor-run.Y>54,"hurdle clipped the runner");
                    crossing++;
                }
                run.Draw(null,dt,default,false,Accept);
            }
            Require(crossing>0 && Math.Abs(run.Y-floor)<.01f,"missed hurdle or landing");
        }
    }
}
