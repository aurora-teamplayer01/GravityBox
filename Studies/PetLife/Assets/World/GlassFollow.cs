using UnityEngine;
using static UnityEngine.Mathf;

namespace AlienPet.Abyss
{
    internal sealed partial class GlassHouse
    {
        // The campaign rig still chooses scale, pitch, depth and clipping.
        // Track a point in its right/up plane. Corrections never accumulate
        // on the camera transform or touch the chamber and its rigidbodies.
        bool framed;
        Vector2 focus,velocity,previous,lead,extent;
        Vector3 origin,right,up;
        bool windExit;
        Vector2 port;

        public void ResetFollow()=>framed=false;
        Vector2 Project(Vector3 point){
            var delta=point-origin;
            return new Vector2(Vector3.Dot(delta,right),Vector3.Dot(delta,up));
        }

        void FrameRoom(Camera lens){
            right=lens.transform.right;
            up=lens.transform.up;
            var min=game.Slime.RoomMin;
            var max=game.Slime.RoomMax;
            origin=game.Root.TransformPoint((min+max)*.5f);
            // A horizontal current can carry the pet directly through the
            // outlet. Identify the last stretch from the room geometry once.
            port=Project(game.Owner.Outlet.position);
            windExit=false;
            if(fan)foreach(var zone in fan.Zones){
                if(zone.Flow.x*exit.x>0 && Abs(zone.Centre.y-exit.y*.001f)<zone.HalfSize.y)
                    windExit=true;
            }
            extent=default;
            for(int i=0;i<8;i++){
                var corner=new Vector3((i&1)==0?min.x:max.x,(i&2)==0?min.y:max.y,(i&4)==0?min.z:max.z);
                extent=Vector2.Max(extent,Project(game.Root.TransformPoint(corner)));
            }
        }

        // Start easing towards the next ledge even in the bottom half of
        // a shaft. At the walls, retain enough of the room to plan the
        // return shot. A narrow room only drifts a little inside its frame.
        static float Pan(float value,float halfRoom,float halfView,float edgeWeight){
            float bounded=Clamp(value,-halfRoom,halfRoom);
            float travel=Max(0,halfRoom-halfView);
            return Lerp(Clamp(bounded,-travel,travel),bounded,edgeWeight);
        }

        // Called after the legacy rig, before the controller maps any screen
        // points into the lane. Keep the view still during normal aiming.
        public void Follow(PetUI ui,float dt,bool reduced,bool paused,Vector3? arrival=null,GlassCircuit route=null){
            bool reproject=false;
            var lens=game.Owner.View;
            if(!framed)FrameRoom(lens);
            var safe=Screen.safeArea;
            float metres=2*lens.orthographicSize/Max(1,Screen.height);
            var view=new Vector2(safe.width,ui.Pixel(195,98).y-ui.Pixel(195,728).y)*(.5f*metres);
            var centre=Project(arrival??(game.Matter.EscapedCount>0?game.Owner.Outlet.position:game.Slime.Centre()));
            bool held=paused || game.Slime.Pulling || game.Owner.Lost;
            if(!framed || !held){
                // A short, filtered prediction along the *observed* flight
                // suppresses direction flicker on springs and at the apex.
                float step=Clamp(dt,0,.08f);
                if(framed && !reduced && step>0){
                    var ahead=Vector2.ClampMagnitude((centre-previous)*(.065f/step),.115f);
                    lead=Vector2.Lerp(lead,ahead,1-Exp(-step*22));
                }else lead=default;
                var desired=centre+lead;
                // Long Foundry jumps can otherwise put the *centre* of the
                // next switch just outside a portrait screen. Frame both
                // ends, keeping COghe dominant and the pull projection fixed.
                if(route && !route.Free && arrival==null && route.Tank && route.Tank.Number>=21){
                    int k=route.Pressed;
                    var t=route.Tank;
                    Vector2 aim=route.Door;
                    if(k<route.Points.Length){
                        aim=route.Points[k];
                        if(t.HasAlt(k)&&t.RouteOpen(k,true))
                            aim=t.RouteOpen(k,false)?(aim+t.AltPoints[k])*.5f:t.AltPoints[k];
                    }
                    var delta=Project(game.Root.TransformPoint(aim))-centre;
                    // Ease toward the midpoint on long throws so both the
                    // pet and the receiving switch stay in a phone frame.
                    float weight=Lerp(.35f,.49f,InverseLerp(.37f,.52f,Abs(delta.x)));
                    desired.x+=Clamp(delta.x*weight,-view.x*.80f,view.x*.80f);
                    desired.y+=Clamp(delta.y*.18f,-view.y*.2f,view.y*.2f);
                }
                float xWeight=extent.x<=view.x?.04f:.24f;
                float yWeight=extent.y<=view.y?.15f:.32f;
                var target=new Vector2(Pan(desired.x,extent.x,view.x,reduced?0:xWeight),
                                       Pan(desired.y,extent.y,view.y,reduced?0:yWeight));
                if(windExit && fan.enabled){
                    // Lead the last gust so the opening is already on screen
                    // before a touch freezes the view at the landing.
                    float gap=port.x-centre.x;
                    float weight=InverseLerp(.30f,.08f,Abs(port.y-centre.y))*
                        InverseLerp(3*view.x,1.35f*view.x,Abs(gap));
                    if(weight>0)target.x=Lerp(target.x,centre.x+Sign(gap)*
                        Min(.61f*view.x,Abs(gap)*.5f),weight);
                }
                if(!framed){focus=target;velocity=default;framed=true;}
                else if(step>0)focus=Vector2.SmoothDamp(focus,target,ref velocity,reduced?.19f:.095f,Infinity,step);
                // A fast fall must not outrun the frame even on a slow
                // device. Allow headroom on the first frame after retry too.
                focus.x=Clamp(focus.x,centre.x-.80f*view.x,centre.x+.80f*view.x);
                // In long shafts leave headroom before the next pull freezes
                // the aim. Reserve it progressively, only on rapid climbs/falls.
                float lag=.78f;
                if(route && route.Free && route.Tank && route.Tank.Number>=30 && step>0)
                    lag=Lerp(lag,.35f,InverseLerp(1.35f,3.15f,Abs(centre.y-previous.y)/step));
                focus.y=Clamp(focus.y,centre.y-lag*view.y,centre.y+lag*view.y);
            }else{
                velocity=lead=default;
                // A glancing grip on a moving surface can disappear while
                // the finger is down. Move only the overshoot beyond the
                // usual safe bounds. No prediction, zoom or recentering.
                if(!paused && !game.Owner.Lost && game.Slime.Pulling && arrival==null &&
                   route && route.Free && route.Tank && route.Tank.Number>=30){
                    var old=focus;
                    focus.x=Clamp(old.x,centre.x-.80f*view.x,centre.x+.80f*view.x);
                    focus.y=Clamp(old.y,centre.y-.78f*view.y,centre.y+.78f*view.y);
                    reproject=old.x!=focus.x || old.y!=focus.y;
                }
            }
            previous=centre;
            var pixel=ui.Pixel(195,413);
            var offset=(pixel-new Vector2(Screen.width*.5f,Screen.height*.5f))*metres;
            var correction=focus-offset-Project(lens.transform.position);
            lens.transform.position+=right*correction.x+up*correction.y;
            if(reproject)game.Slime.ReprojectPetPull();
        }
    }
}
