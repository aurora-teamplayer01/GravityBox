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
                // The bridge stays on screen while the pearl crosses it.
                if(Bridge && Celebrate){
                    a.look=.22f+.78f*Transition;
                    a.up=.76f;
                }
                return a;
            }
            switch(kind){
                case ActionKind.Push:
                    a.look=.85f;
                    if(pressed){
                        a.brace=Power(elapsed);
                        a.up=-.35f*a.brace;
                        if(!Aligned){a.look=RequiredSide;a.up=-.82f;a.worry=.85f;}
                    }
                    break;
                case ActionKind.Carry:
                    a.look=Clamp((BalanceX-aim)/74,-1,1);
                    a.up=.93f;
                    if(pressed){
                        a.lift=.32f+.68f*Clamp01(grip/CarryLength);
                        a.balance=BeamAngle;
                        a.worry=Clamp01(error/.72f);
                    }
                    break;
                case ActionKind.Shape:
                case ActionKind.Bridge:
                    a.tracing=true;
                    int cell=t<warn ? badCell : lastCell>=0 ? lastCell : Root;
                    a.look=(CellX(cell)-X)/245;
                    a.up=(Y-93-CellY(cell))/261;
                    a.study=pressed ? 1 : .38f;
                    a.trim=pressed && erase ? 1 : 0;
                    a.worry=Clamp01((warn-t)/.35f);
                    break;
                case ActionKind.Leap:
                    float f=flying ? Clamp01(flight/LeapTime) : 0;
                    a.look=Clamp(((pressed?aim:PadX(t))-X)/108,-1,1);
                    a.brace=pressed ? Min(1,elapsed*3) : 0;
                    a.air=Sin(PI*f);
                    a.landing=InverseLerp(.64f,.98f,f);
                    a.up=Lerp(.92f,-.81f,InverseLerp(.17f,.71f,f));
                    break;
                case ActionKind.Tide:
                    a.look=.81f;
                    a.brace=Tension;
                    a.up=.33f+.52f*Tension;
                    if(Floating){
                        a.air=Sin(PI*Relax);
                        a.up=.69f*Cos(PI*Relax);
                        a.landing=InverseLerp(.69f,.95f,Relax);
                    }
                    break;
                case ActionKind.Swing:
                    a.look=Clamp((PostX-X)/87,-1,1);
                    a.up=-.72f;
                    if(pressed){
                        // Peak velocity on the downstroke, a pause at either end.
                        a.swing=Clamp01(1-Abs(SwingAngle)/.68f);
                        a.balance=SwingAngle;
                    }
                    break;
            }
            return a;
        }
    }
}
