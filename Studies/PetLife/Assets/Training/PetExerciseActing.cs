using static UnityEngine.Mathf;

namespace AlienPet.Abyss
{
    internal sealed partial class PetExercise
    {
        // Sample only what the player can see now. No look-ahead to the
        // landing point, solution pattern or timing of a successful release.
        internal struct Attention
        {
            internal float look, up, brace, lift, worry, balance;
            internal float study, trim, air, landing, swing;
            internal bool responding, tracing;
        }

        internal Attention Watch(){
            Attention a=default;
            if(block>0 || Won){
                a.responding=true;
                if(Puzzle){
                    a.look=(stampX-X)/190;
                    a.up=.78f;
                }else if(kind==ActionKind.Leap && positive){
                    // Catch sight of the next ledge while settling, or track
                    // the candy down to the mouth on the last landing.
                    a.look=Clamp((PadX(t,Won?round:round+1)-X)/150,-1,1);
                    a.up=Won?1-SmoothStep(0,1,Transition/.55f):.8f*Transition;
                }
                return a;
            }
            switch(kind){
                case ActionKind.Push:
                    a.look=Raising?0:Facing*.85f;
                    a.up=Raising||Pulley?.88f:Sloped?.46f:0;
                    if(pressed){
                        if(Raising)a.lift=Clamp01(Travel);
                        else a.brace=Clamp01(Travel);
                        if(!InLine||TooFar||distance<0)a.worry=.73f;
                    }
                    break;
                case ActionKind.Run:
                    a.look=.78f;
                    a.up=Foot==Stride.Jump?.53f:Foot==Stride.Duck?-.32f:0;
                    a.swing=.35f*Abs(Sin(PI*pace/Interval));
                    a.brace=Clamp01(pace/Interval)*.63f;
                    a.balance=(Foot==Stride.Left?-1:1)*Sin(PI*pace/Interval)*.50f;
                    break;
                case ActionKind.Shape:
                    a.tracing=true;
                    a.look=Clamp((stampX-X)/146,-1,1);
                    a.up=Clamp01((Y-73-stampY)/232);
                    a.study=pressed ? 1 : .35f+.53f*StampPulse;
                    a.trim=PipeLab?StampPulse:0;
                    a.worry=turned>=0?.53f:0;
                    break;
                case ActionKind.Leap:
                    float f=flying ? Clamp01(flight/LeapTime) : 0;
                    a.look=Clamp(((pressed?aim:PadX(t))-X)/108,-1,1);
                    a.brace=pressed ? Min(1,elapsed*3) : 0;
                    a.air=Sin(PI*f);
                    a.landing=InverseLerp(.64f,.98f,f);
                    a.up=Lerp(.92f,-.81f,InverseLerp(.17f,.71f,f));
                    break;
            }
            return a;
        }
    }
}
