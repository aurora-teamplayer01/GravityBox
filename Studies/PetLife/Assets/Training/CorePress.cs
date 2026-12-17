using UnityEngine;
using static UnityEngine.Mathf;

namespace AlienPet.Abyss
{
    internal sealed partial class PetExercise
    {
        // Each notch needs a fresh stroke. A stroke can begin on the rig
        // itself or in the thumb area, never on the help text or menu.
        enum Stroke { Right, Left, Lift, Pull, RiseRight, RiseLeft }
        static readonly Stroke[][] Loads={
            new[]{Stroke.Right,Stroke.Right,Stroke.Right},
            new[]{Stroke.Right,Stroke.Left,Stroke.Right,Stroke.Left},
            new[]{Stroke.Lift,Stroke.Right,Stroke.Lift,Stroke.Left,Stroke.Lift},
            new[]{Stroke.Pull,Stroke.Lift,Stroke.Right,Stroke.Pull,Stroke.Left,Stroke.Lift},
            new[]{Stroke.RiseRight,Stroke.RiseLeft,Stroke.Pull,Stroke.RiseLeft,Stroke.Lift,Stroke.Right,Stroke.RiseRight},
            new[]{Stroke.Right,Stroke.Left,Stroke.Lift,Stroke.RiseRight,Stroke.Pull,Stroke.Left,Stroke.Lift,Stroke.Right},
            new[]{Stroke.Lift,Stroke.RiseRight,Stroke.Left,Stroke.Pull,Stroke.RiseLeft,Stroke.Right,Stroke.Lift,Stroke.Pull,Stroke.RiseRight}
        };
        Vector2 strokeOrigin;
        float distance,skew;
        Stroke Load{
            get{
                var row=Loads[level];
                int offset=cleared%row.Length;
                return row[(offset+round)%row.Length];
            }
        }
        bool Sloped=>Load==Stroke.RiseRight||Load==Stroke.RiseLeft;
        bool Raising=>Load==Stroke.Lift;
        bool Pulley=>Load==Stroke.Pull;
        bool Brake=>level>=5 && (level==6 || (round&1)==0);
        float Facing=>Load==Stroke.Left||Load==Stroke.RiseLeft?-1:1;
        Vector2 Direction=>Raising?Vector2.down:Pulley?Vector2.up:
            Sloped?new Vector2(.8f*Facing,-.6f):new Vector2(Facing,0);
        // Replays change the physical length and weight, not a hidden timer.
        float StrokeLength=>68+level*4+rank*2+(cue%5)*6;
        float StrokeMargin=>(level>=6?23:29)-precision*1.5f;
        bool InLine=>skew<=Max(20,distance*(Sloped?.58f:.68f)-precision);
        bool StrongEnough=>distance>=StrokeLength-StrokeMargin;
        bool TooFar=>Brake && distance>StrokeLength+StrokeMargin;
        bool Seated=>InLine && StrongEnough && !TooFar;
        float Travel=>Celebrate?1:Clamp(distance/StrokeLength,0,Brake?1.28f:1);
        float CoreX=>195+Facing*(-19+Travel*83);
        float CoreY=>413-(Sloped?Travel*62:0);
        float BeamY=>344-Travel*79;
        float RopeY=>288+104*Travel;
        Vector2 GuideOrigin=>new Vector2(195,584)-Direction*(StrokeLength*.5f);

        void PushInput(PetTouch p){
            Vector2 here=new Vector2(p.X,p.Y);
            if(p.Down)strokeOrigin=here;
            Vector2 delta=here-strokeOrigin;
            Vector2 dir=Direction;
            distance=Vector2.Dot(delta,dir);
            skew=Abs(delta.x*dir.y-delta.y*dir.x);
            if(!p.Up)return;
            Resolve(Seated,Seated?Brake?"Locked in!":Pulley?"Hoisted!":Raising?"Lifted!":"Good push!":
                distance<0 || !InLine?"Follow the arrow":TooFar?"Pull back into the socket":"Drag a little farther",.45f);
        }

        void CorePose(){
            float pull=Travel,hit=Celebrate && !Reduced?Kick:0;
            if(Raising){
                X=195;Y=466;
                Scale=.40f;Stretch=1+.15f*pull-.08f*hit;
            }else if(Pulley){
                X=101;Y=444;
                Scale=.40f;Tilt=7*pull;Stretch=1-.22f*pull+.08f*hit;
            }else{
                // The core rolls uphill, but the feet brace on the flat
                // deck. Let the working arm extend for the last part.
                X=Sloped?195+Facing*Min(-43,-105+83*pull):CoreX-Facing*86;
                Y=451;
                Scale=.40f;Tilt=-Facing*(11*pull+6*hit);
                Stretch=1+(Sloped?.11f:-.21f)*pull+.18f*hit;
            }
        }

        PetTouch PushDemo(float dt,bool alternate){
            Vector2 origin=pressed?strokeOrigin:GuideOrigin;
            float f=pressed?Min(1,(elapsed+dt)/.54f):0;
            var v=origin+Direction*(f*(StrokeLength+(alternate?9:0)));
            return Touch(v.x,v.y,f>=1);
        }
    }
}
