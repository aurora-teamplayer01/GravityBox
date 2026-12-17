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
                case ActionKind.Push:return (id,RequiredSide,PowerGoal,0);
                case ActionKind.Carry:return (id,0,BalanceX,0);
                case ActionKind.Swing:return (id,0,PostX,0);
                case ActionKind.Tide:return (id,0,BeatLength,Twin?PulseDuration(1):0);
                case ActionKind.Leap:return (id,0,LaunchX,PadX(LeapTime));
                default:return (id,pattern,0,0);
            }
        }
        internal float ProofWidth=>PowerWidth;
        internal int ProofRound=>round;

        static int CountBits(int mask){
            int count=0;
            for(;mask!=0;mask&=mask-1)count++;
            return count;
        }
        internal bool ProofStencil(){
            if(!Puzzle)return true;
            if(!Connected(pattern) || (pattern&(1<<Root))==0)return false;
            if(Bridge){
                if((pattern&(1<<14))==0)return false;
                // A loop or shortcut would break the travelling pearl.
                for(int i=0;i<25;i++)if((pattern&(1<<i))!=0){
                    int degree=CountBits(NextTo(1<<i)&pattern);
                    if(degree!=(i==Root||i==14?1:2))return false;
                }
            }else if(rank>0){
                if(CountBits(pattern)!=(level==0?3:7)+rank+round)return false;
                if(level==3 && (round&1)==1)
                    return CountBits(cells&~pattern)==1 && CountBits(pattern&~cells)==2;
            }
            return true;
        }
    }

    // Input-only solve + recoverability suite. Nothing in a replay sets a
    // checkpoint, unlock, cooldown, award, evolution parameter or save field.
    internal static class PetExerciseProof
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
            for(int skill=0;skill<4;skill++){
                for(int l=skill==1?7:0;l<=(skill==1?9:6);l++){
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
                        int step=0,checkedRound=-1;
                        while(!exercise.Won && step++<120*fps){
                            if(!wander && exercise.ProofRound!=checkedRound){
                                checkedRound=exercise.ProofRound;
                                Require(exercise.ProofStencil(),name+" invalid stencil "+checkedRound);
                            }
                            // Cover both valid shoulders, short/long currents
                            // and mirrored stencils including reflected echoes.
                            bool alternate=fps==15 || fps==120;
                            exercise.Draw(null,dt,exercise.Demo(dt,alternate),wander,onStart);
                            Require(exercise.X>=0 && exercise.X<=390 && exercise.Y>=140 && exercise.Y<=680
                                && exercise.Scale>0 && exercise.Stretch>0 && !float.IsNaN(exercise.Tilt),"invalid pose");
                        }
                        Require(exercise.Won,name+" did not finish");
                        Require(wander||exercise.Misses==0,name+" clean replay missed");
                        exercise.Draw(null,dt,Down(120,630),false,onStart);
                        Require(successes==exercise.Target && exercise.Misses==failures && debits==1,name+" payment or score");
                        replays++;
                    }
                }
            }
            CheckGestures();
            CheckRelief();
            return lessons+" non-Slime lessons, "+replays+" solves at 15/30/60/120 Hz including all ranks, wander, cancel and re-entry";
        }

        static void CheckRotation(int skill,int lesson){
            var first=new PetExercise(skill,lesson);
            var last=first.ProofCue();
            for(int n=0;n<=32;n++){
                var next=new PetExercise(skill,lesson,n);
                var cue=next.ProofCue();
                string label=PetExercise.Title(skill,lesson)+" after "+n;
                Require(next.Target==first.Target,label+" extra checkpoints");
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
            var ink=new PetExercise(2,0);
            ink.Draw(null,dt,Down(195,364),false,Accept);
            ink.Draw(null,dt,new PetTouch{X=299,Y=364,Held=true},false,Accept);
            Require(ink.Progress==1,"fast trace skipped a cell");
            for(int i=0;i<27;i++)ink.Draw(null,dt,default,false,Accept);
            // Aim a quarter turn counter-clockwise, then turn as one piece.
            foreach(var node in new[]{11,13,8}){
                float x=91+node%5*52,y=260+node/5*52;
                ink.Draw(null,dt,Down(x,y),false,Accept);
                ink.Draw(null,dt,Up(x,y),false,Accept);
            }
            ink.Draw(null,dt,Down(179,575),false,Accept);
            Require(ink.Progress==2,"quarter turn");
            var tide=new PetExercise(3,0);
            tide.Draw(null,dt,Down(200,630),false,Accept);
            for(int i=0;i<72;i++)tide.Draw(null,dt,new PetTouch{X=200,Y=630,Held=true},false,Accept);
            Require(tide.Misses==1 && tide.Progress==0,"overstretched ferry");
        }
    }
}
