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
        float distance,skew,strokeSpeed,travel,loadSpeed;
        bool loaded;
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
        bool Brake=>level==6 || level==5 && (round&1)==0 || rank>=2 && round>=Target-(rank-1);
        float Facing=>Load==Stroke.Left||Load==Stroke.RiseLeft?-1:1;
        Vector2 Direction=>Raising?Vector2.down:Pulley?Vector2.up:
            Sloped?new Vector2(.8f*Facing,-.6f):new Vector2(Facing,0);
        // Replays change the physical length and weight, not a hidden timer.
        float StrokeLength=>68+level*4+rank*2+(cue%5)*6;
        float StrokeMargin=>(level>=6?23:29)-precision*1.5f;
        bool InLine=>skew<=Max(20,distance*(Sloped?.58f:.68f)-precision);
        // A little run-out is useful on a free rail. In a docking exercise
        // the illuminated bead includes the same run-out as the hit test.
        float Coast=>Clamp(strokeSpeed*(Sloped?.015f:Raising||Pulley?.010f:.023f),-6,6);
        float Reach=>distance+Coast;
        bool StrongEnough=>Reach>=StrokeLength-StrokeMargin;
        bool TooFar=>Brake && Reach>StrokeLength+StrokeMargin;
        bool Seated=>InLine && StrongEnough && !TooFar;
        float Travel=>travel;
        float CoreX=>195+Facing*(-19+Travel*83);
        float CoreY=>413-(Sloped?Travel*62:0);
        float BeamY=>344-Travel*79;
        float RopeY=>288+104*Travel;
        Vector2 GuideOrigin=>new Vector2(195,584)-Direction*(StrokeLength*.5f);

        void ResetLoad(){travel=loadSpeed=strokeSpeed=0;}

        // The thumb stretches the tether, not the load itself. Travel is in
        // rail lengths. A missed lift falls under its own weight until it
        // meets the bottom stop. On a grade only the downhill component acts.
        void MoveLoad(float dt){
            if(!pressed && block<=0 && !Won)return;
            bool locked=positive && (block>0 || Won);
            float stop=Brake?1.28f:1;
            float to=pressed?Clamp(distance/StrokeLength,0,stop):locked?1:0;
            float gravity=Raising?1:Pulley?.65f:Sloped?.6f:0;
            float weight=1+.055f*level+.04f*rank;
            int parts=Max(1,CeilToInt(dt*120));
            float h=dt/parts;
            for(int i=0;i<parts;i++){
                if(!pressed && !locked && gravity>0){
                    float span=Raising?79:104;
                    loadSpeed-=h*gravity*9.81f*240/span;
                }else{
                    float spring=locked?625:pressed?1225:256;
                    float drag=locked?34:pressed?53:24;
                    loadSpeed+=h*((to-travel)*spring-loadSpeed*drag)/weight;
                }
                travel+=h*loadSpeed;
                if(travel>stop){travel=stop;loadSpeed=-.12f*loadSpeed;}
                if(travel<0){
                    travel=0;
                    loadSpeed=loadSpeed<-.6f?-.19f*loadSpeed:0;
                }
            }
        }

        void PushInput(PetTouch p,float dt){
            Vector2 here=new Vector2(p.X,p.Y);
            if(p.Down){strokeOrigin=here;loaded=false;}
            Vector2 delta=here-strokeOrigin;
            Vector2 dir=Direction;
            float last=distance;
            distance=Vector2.Dot(delta,dir);
            // Keep the last displayed stopping point on a stationary Up.
            if(dt>0 && (!p.Up || distance!=last))
                strokeSpeed=Lerp(strokeSpeed,(distance-last)/dt,1-Exp(-dt*21));
            skew=Abs(delta.x*dir.y-delta.y*dir.x);
            if(!p.Up){
                if(!loaded && InLine && distance>=StrokeLength*.33f){
                    loaded=true;
                    Cue(Pulley?"mech_gear_mesh":"creature_grab",.33f,Sloped?.96f:1.08f);
                }
                return;
            }
            if(Seated)Sfx?.Invoke(Brake?"mech_latch":Raising?"mech_lift_ding":Pulley?"mech_arrive":"creature_pop",
                .42f,1f+.035f*(round%4));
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
