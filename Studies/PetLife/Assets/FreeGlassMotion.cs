using System;
using GravityBox.Venom;
using UnityEngine;
using static UnityEngine.Mathf;

namespace AlienPet.Abyss
{
    public enum FreeKind { Glass, Slick, Belly, Wind, Bounce, Gate, Brittle, Belt, Pin, Pole, Vortex,
                           Spring, Rotor, Rail, Gel, Shuttle, Orbit, Sweep }

    // Position and force vectors are in the chamber frame. Size is measured
    // before turning the unit by Angle. Period and Phase use simulation seconds.
    [Serializable]
    public sealed class FreeUnit
    {
        public FreeKind Kind;
        public Vector2 Centre,Size,Force,Travel;
        public float Angle,Period,Phase,Window;
        public BoxCollider Box;
        public CapsuleCollider Drum;

        [NonSerialized] public int Hits,Chain;
        [NonSerialized] public float HitTime,Open,WindScale;
        [NonSerialized] public Vector2 HitPoint,HitVelocity,HitNormal;
        [NonSerialized] public Vector2 Offset,Velocity;
        [NonSerialized] internal float MotionTime;
        public Vector2 Position=>Centre+Offset;
        public float Cycle=>Period>0?Max(.8f,Period):2.4f;
        // Fully open interval in turns, shared with the shutter dial.
        public float OpenStart=>Window>0?.65f-Min(.37f,.5f*Window/Cycle):.5f;
        public float OpenEnd=>Window>0?.65f+Min(.37f,.5f*Window/Cycle):.84f;
        [NonSerialized] public bool Shutting;
        [NonSerialized] internal Vector2 X,Y,Half;
        [NonSerialized] internal Vector3 BoxOrigin,BoxSize;
        [NonSerialized] internal bool Contact;
        [NonSerialized] internal float AirSpeed;
        [NonSerialized] internal int PoweredShot;
        internal bool Mobile=>Kind is FreeKind.Shuttle or FreeKind.Orbit;
        internal bool Round=>Kind is FreeKind.Pin or FreeKind.Rotor || Mobile;
        internal bool Rebound=>Round || Kind is FreeKind.Bounce or FreeKind.Spring;
        internal bool Field=>Kind is FreeKind.Wind or FreeKind.Pole or FreeKind.Vortex or FreeKind.Belt
                                   or FreeKind.Rail or FreeKind.Gel or FreeKind.Sweep;
        internal bool Fixture=>Rebound || Kind is FreeKind.Brittle or FreeKind.Gate or FreeKind.Belt;

        internal Vector2 Local(Vector2 p){
            p-=Position;
            return new Vector2(Vector2.Dot(p,X),Vector2.Dot(p,Y));
        }
    }

    // No target coordinates or route information are available to this
    // solver. Grip and slide use the authored VenomSurfacePatch faces.
    public sealed class FreeGlassMotion
    {
        FreeUnit[] air=Array.Empty<FreeUnit>(),fixtures=Array.Empty<FreeUnit>();
        readonly Vector2[] nodes=new Vector2[CohesiveOrganism.ParticleCount];
        Vector2 prior;
        int lastShot;
        float radius;
        public int Chain {get;private set;}
        public int BestChain {get;private set;}

        public void Reset(VenomCampaign game,FreeUnit[] units)=>Reset(game.Matter,units);

        internal void Reset(CohesiveOrganism matter,FreeUnit[] units){
            prior=default;
            lastShot=Chain=BestChain=0;
            radius=matter.Profile.ParticleRadius;
            int wind=0,solid=0;
            foreach(var u in units){
                if(u.Field)wind++;
                if(u.Fixture)solid++;
            }
            if(air.Length!=wind)air=new FreeUnit[wind];
            if(fixtures.Length!=solid)fixtures=new FreeUnit[solid];
            wind=solid=0;
            foreach(var u in units){
                u.Hits=u.Chain=0;
                u.PoweredShot=-1;
                u.HitTime=-10;
                u.HitPoint=u.HitVelocity=u.HitNormal=default;
                u.Offset=u.Velocity=default;
                u.MotionTime=0;
                u.Contact=u.Shutting=false;
                u.X=new Vector2(Cos(u.Angle*Deg2Rad),Sin(u.Angle*Deg2Rad));
                u.Y=new Vector2(-u.X.y,u.X.x);
                u.Half=.5f*u.Size;
                if(u.Mobile || u.Kind==FreeKind.Sweep)
                    u.Offset=Track(u,0,out u.Velocity);
                if(u.Field){
                    u.AirSpeed=u.Force.magnitude;
                    u.WindScale=WindAt(u,0);
                    air[wind++]=u;
                }
                if(!u.Fixture)continue;
                fixtures[solid++]=u;
                if(u.Round){
                    if(!u.Drum)throw new InvalidOperationException("Missing pin drum");
                    if(u.Mobile)SetDrum(u);
                    u.Drum.enabled=true;
                    continue;
                }
                if(!u.Box)throw new InvalidOperationException($"Missing collider on {u.Kind}");
                u.Box.enabled=true;
                if(u.Kind!=FreeKind.Gate)continue;
                // Keep the authored envelope through resets partway through a cycle.
                if(u.BoxSize==Vector3.zero){
                    u.BoxOrigin=u.Box.center;
                    u.BoxSize=u.Box.size;
                }
                u.Open=-1;
                SetOpening(u,GateTarget(u,0));
            }
        }

        static float WindAt(FreeUnit u,float t){
            if(u.Period<=0 || u.Kind==FreeKind.Sweep)return 1;
            float wave=Cos((t+u.Phase)*(2*PI/u.Period));
            return u.Kind==FreeKind.Wind?.55f+.45f*wave:wave;
        }

        // Travel is the signed half excursion in room axes. Both pose and
        // derivative use the simulation clock, including on a fresh retry.
        static Vector2 Track(FreeUnit u,float t,out Vector2 speed){
            float w=u.Period>0?2*PI/u.Period:0;
            float a=(t+u.Phase)*w,c=Cos(a),s=Sin(a);
            if(u.Kind==FreeKind.Orbit){
                speed=new Vector2(-s*u.Travel.x,c*u.Travel.y)*w;
                return new Vector2(c*u.Travel.x,s*u.Travel.y);
            }
            speed=-s*w*u.Travel;
            return c*u.Travel;
        }

        static void SetDrum(FreeUnit u){
            u.Drum.center=new Vector3(Vector2.Dot(u.Offset,u.X),Vector2.Dot(u.Offset,u.Y),0);
        }

        // Static PhysX shapes have no continuous motion of their own. Sweep
        // the disc against the 32 nodes before moving its collider, stopping
        // at the first skin contact. A trapped tail can back out, and after
        // a stall we catch up along the track rather than jumping ahead.
        void MoveDrum(FreeUnit u,float now,float dt){
            float t=Min(now,u.MotionTime+dt*1.5f);
            var next=Track(u,t,out var speed);
            var delta=next-u.Offset;
            float length2=delta.sqrMagnitude;
            if(length2>1e-12f){
                // Stop one quarter of a particle radius before contact.
                // The compressed skin can still move during the following
                // PhysX step, even where the strand itself is restrained.
                // This stays inside Touch's 3 mm impulse band.
                float extent=u.Half.x+radius+Min(.0024f,.25f*radius);
                float limit=1;
                var centre=u.Position;
                foreach(var p in nodes){
                    Vector2 d=p-centre;
                    float along=Vector2.Dot(d,delta);
                    if(along<=0)continue;
                    float gap=d.sqrMagnitude-extent*extent;
                    if(gap<=0){limit=0;break;}
                    float disc=along*along-length2*gap;
                    if(disc>=0)limit=Min(limit,gap/(along+Sqrt(disc)));
                }
                if(limit<1){
                    t=Lerp(u.MotionTime,t,limit);
                    next=Track(u,t,out speed);
                }
            }
            u.MotionTime=t;
            u.Velocity=speed;
            if(u.Offset.Equals(next))return;
            u.Offset=next;
            SetDrum(u);
        }

        // Force.x is signed acceleration. A pole acts along the radius,
        // a vortex rotates it through 90 degrees, with optional radial drift.
        // Both have a soft core and taper continuously to zero at the rim.
        static Vector2 Circular(FreeUnit u,Vector2 at,Vector2 speed){
            Vector2 d=at-u.Centre;
            float r=u.Half.x;
            float square=d.sqrMagnitude;
            if(square>=r*r || square<1e-12f)return default;
            float distance=Sqrt(square);
            Vector2 n=d/distance;
            float gain=Clamp01(distance/(.2f*r))*SmoothStep(0,1,(r-distance)/(.33f*r));
            Vector2 axis=u.Kind==FreeKind.Pole?n:new Vector2(-n.y,n.x);
            Vector2 field=(axis*(u.Force.x*u.WindScale)+n*u.Force.y)*gain;
            // When the pet slows inside a field, reduce the lift below
            // gravity so an attractive pole cannot hold it suspended.
            if(field.y>6)field.y=Lerp(6,field.y,SmoothStep(0,1,speed.sqrMagnitude/1.44f));
            // Limit energy added to fast launches, without changing
            // orthogonal steering or braking the pet.
            if(speed.sqrMagnitude>16){
                float component=Vector2.Dot(field,speed);
                if(component>0)field-=speed*(component*Clamp01((speed.sqrMagnitude-16)/9)/speed.sqrMagnitude);
            }
            return field;
        }

        // Only the top layer of the moving rubber transmits shear.
        // A departing node is free as soon as it leaves the contact skin.
        bool OnBelt(FreeUnit u,Vector2 q)=>Abs(q.x)<=u.Half.x &&
            q.y>=u.Half.y && q.y<=u.Half.y+radius+.0015f;

        // A rail drives along its own axis (metres/second). The side
        // suspension damps crosswise velocity and centres a glancing entry.
        // It releases at the end of the painted zone, without snapping the
        // particles to the axis or steering towards a particular destination.
        static Vector2 RailDrive(FreeUnit u,float offset,Vector2 velocity){
            float motor=u.Force.x*u.WindScale;
            float drive=Clamp((motor-Vector2.Dot(velocity,u.X))*24,-49,49);
            float centre=Clamp(-offset*240-Vector2.Dot(velocity,u.Y)*24,-38,38);
            // Release the transverse spring along with the drive as the
            // polarity reverses, so there is no stationary catch in mid-air.
            return (u.X*drive+u.Y*centre)*Abs(u.WindScale);
        }

        // Both the preview and the force pass call this function. Each
        // particle gets the fraction of the jet that crosses its own skin.
        public Vector2 Acceleration(Vector2 at,Vector2 speed){
            Vector2 flow=default;
            foreach(var u in air){
                if(u.Kind is FreeKind.Pole or FreeKind.Vortex){
                    flow+=Circular(u,at,speed);
                    continue;
                }
                var p=u.Local(at);
                if(u.Kind==FreeKind.Belt){
                    if(OnBelt(u,p)){
                        float difference=u.Force.x*u.WindScale-Vector2.Dot(speed,u.X);
                        flow+=u.X*Clamp(42*difference,-55,55);
                    }
                    continue;
                }
                float edge=Min(u.Half.x-Abs(p.x),u.Half.y-Abs(p.y));
                if(edge<=0 || u.AirSpeed<=0)continue;
                float ramp=SmoothStep(0,1,edge/.028f);
                if(u.Kind==FreeKind.Rail){
                    flow+=RailDrive(u,p.y,speed)*ramp;
                    continue;
                }
                if(u.Kind==FreeKind.Gel){
                    // Linear viscosity (1/s) slows traversals. Partial lift
                    // leaves a downward terminal velocity even at rest.
                    flow+=(Vector2.up*5.9f-speed*Clamp(u.Force.x,0,12))*ramp;
                    continue;
                }
                // Moving with the air reduces its push. Never brake a faster
                // boosted launch simply because it is crossing the column.
                float along=Vector2.Dot(speed,u.Force)/u.AirSpeed;
                float strength=Clamp01((4.5f-along)/1.8f)*ramp;
                flow+=u.Force*(strength*u.WindScale);
            }
            return flow;
        }

        public void Step(VenomCampaign game,float dt)=>Step(game,dt,default);
        internal void Step(VenomCampaign game,float dt,PetCampaignTrial.Training training)=>Step(game.Matter,game.Root,
            game.Slime.Launches,game.Slime.PetExtraSpeed>PetCampaignTrial.MaxTrainedBonus && game.Slime.History.Count>0 &&
            game.Slime.History[^1].Speed>COgheSlimeControl.MaxSpeed*1.055f,dt,training);

        internal void Step(CohesiveOrganism matter,Transform root,int launches,bool boosted,float dt,
                           PetCampaignTrial.Training training=default){
            float now=matter.SimulationTime;
            foreach(var u in air){
                u.WindScale=WindAt(u,now);
                if(u.Kind==FreeKind.Sweep)u.Offset=Track(u,now,out u.Velocity);
            }
            if(fixtures.Length==0 || matter.EscapedCount!=0)return;
            var bodies=matter.Bodies;
            var into=root.worldToLocalMatrix;
            // CohesiveOrganism assigns the same Profile.ParticleMass to all 32 nodes.
            Vector3 sum=default;
            for(int i=0;i<bodies.Length;i++){
                var b=bodies[i];
                nodes[i]=into.MultiplyPoint3x4(b.position);
                sum+=b.linearVelocity;
            }
            Vector2 velocity=into.MultiplyVector(sum/bodies.Length);
            if(lastShot!=launches){
                lastShot=launches;
                prior=velocity;
                Chain=0;
            }
            foreach(var u in fixtures){
                if(u.Kind==FreeKind.Belt){
                    BeltContact(u,velocity,now);
                    continue;
                }
                if(u.Kind==FreeKind.Gate){
                    Slide(u,now,dt,velocity,training);
                    continue;
                }
                if(u.Kind==FreeKind.Brittle && u.Hits>=2)continue;
                if(u.Mobile)MoveDrum(u,now,dt);
                if(!Touch(u,prior,out var point,out var n)){
                    u.Contact=false;
                    continue;
                }
                // One impulse per distinct hit. The 32 individual particles
                // often reach a panel over several consecutive fixed ticks.
                if(u.Contact || now-u.HitTime<.075f)continue;
                var incoming=Vector2.Dot(velocity,n)<Vector2.Dot(prior,n)?velocity:prior;
                float closing=-Vector2.Dot(incoming-u.Velocity,n);
                bool powered=u.Kind is FreeKind.Spring or FreeKind.Rotor;
                bool rebound=u.Rebound;
                if(closing<(powered?.55f:rebound?.34f:.60f))continue;
                u.Contact=true;
                u.HitPoint=point;
                u.HitNormal=n;
                u.HitVelocity=incoming;
                u.HitTime=now;
                u.Hits++;
                if(rebound){
                    u.Chain=++Chain;
                    BestChain=Max(Chain,BestChain);
                }
                // The panel absorbs energy on fracture. A boosted shot
                // punches straight through, preserving most of its speed.
                bool broken=!rebound && (u.Hits>=2 || boosted || (launches>0 && training.CanShatter(closing)));
                if(broken){u.Hits=2;u.Box.enabled=false;}
                float outgoing=closing*(rebound?.97f:broken?-.82f:.33f);
                if(u.Kind==FreeKind.Pin)outgoing=Min(5.5f,closing*1.12f);
                if(u.Mobile){
                    // Reflect the relative normal velocity in the moving
                    // surface frame. Leave glancing motion untouched.
                    float slide=Vector2.Dot(velocity,new Vector2(-n.y,n.x));
                    float capacity=Sqrt(Max(0,36-slide*slide));
                    outgoing=Clamp(outgoing+Vector2.Dot(u.Velocity,n),-capacity,capacity);
                }
                // Each launcher can supply work once per player flick. A
                // return to that same unit is passive and loses energy,
                // so a pair of opposing devices cannot sustain a loop.
                Vector2 tangentKick=default;
                if(powered){
                    if(launches<=0 || u.PoweredShot==launches)outgoing=.48f*closing;
                    else if(u.Kind==FreeKind.Spring){
                        if(Abs(Vector2.Dot(n,u.Y))>.7f){
                            u.PoweredShot=launches;
                            outgoing=Min(5.85f,Max(0,u.Force.x)+.18f*closing);
                        }
                    }else{
                        u.PoweredShot=launches;
                        // Signed rim speed. Positive is counter-clockwise.
                        Vector2 tangent=new Vector2(-n.y,n.x);
                        float sliding=Vector2.Dot(velocity,tangent);
                        float transfer=Clamp((u.Force.x-sliding)*.78f,-3.6f,3.6f);
                        float along=Clamp(sliding+transfer,-5.5f,5.5f);
                        outgoing=Min(Max(1.2f,outgoing),Sqrt(36-along*along));
                        tangentKick=tangent*(along-sliding);
                    }
                }
                // Use the measured centre of mass after the PhysX collision.
                // Apply only the missing normal impulse. Tangential and
                // relative particle velocities, gravity and bonds stay live.
                float impulse=outgoing-Vector2.Dot(velocity,n);
                Vector2 change=n*impulse+tangentKick;
                Vector3 delta=root.TransformDirection(change);
                foreach(var b in bodies)b.AddForce(delta,ForceMode.VelocityChange);
                velocity+=change;
                prior=velocity;
            }
            prior=velocity;
        }

        void BeltContact(FreeUnit u,Vector2 velocity,float now){
            foreach(var p in nodes){
                var q=u.Local(p);
                if(!OnBelt(u,q))continue;
                if(!u.Contact){
                    u.Contact=true;
                    u.Hits++;
                    u.HitTime=now;
                    u.HitPoint=u.Centre+u.X*q.x+u.Y*u.Half.y;
                    u.HitNormal=u.Y;
                    u.HitVelocity=velocity;
                }
                return;
            }
            u.Contact=false;
        }

        // All units span the lane in Z. Resolve the closest point on the
        // oriented rectangle, including glancing hits on its rounded rim.
        bool Touch(FreeUnit u,Vector2 incoming,out Vector2 point,out Vector2 normal){
            point=normal=default;
            float best=float.PositiveInfinity;
            float reach=radius+(u.Contact?.012f:.003f);
            if(u.Round){
                float range=u.Half.x+reach;
                foreach(var p in nodes){
                    Vector2 d=p-u.Position;
                    float d2=d.sqrMagnitude;
                    if(d2>range*range || d2>=best || d2<1e-10f)continue;
                    if(u.Contact)return true;
                    best=d2;
                    normal=d;
                }
                if(best==float.PositiveInfinity)return false;
                normal/=Sqrt(best);
                point=u.Position+normal*u.Half.x;
                return true;
            }
            foreach(var p in nodes){
                var q=u.Local(p);
                if(Abs(q.x)>u.Half.x+reach || Abs(q.y)>u.Half.y+reach)continue;
                var nearest=new Vector2(Clamp(q.x,-u.Half.x,u.Half.x),Clamp(q.y,-u.Half.y,u.Half.y));
                var d=q-nearest;
                if(d.sqrMagnitude>reach*reach || d.sqrMagnitude<1e-10f)continue;
                if(u.Contact)return true;
                Vector2 n=(u.X*d.x+u.Y*d.y).normalized;
                float speed=Vector2.Dot(incoming,n);
                if(speed>=best)continue;
                best=speed;
                point=u.Centre+u.X*nearest.x+u.Y*nearest.y;
                normal=n;
            }
            return best<float.PositiveInfinity;
        }

        static float GateTarget(FreeUnit u,float now){
            float t=Repeat((now+u.Phase)/u.Cycle,1);
            if(u.Window>0){
                if(t<.15f)t+=1;
                float begin=u.OpenStart,end=u.OpenEnd;
                u.Shutting=t>=Lerp(begin,end,.56f);
                return SmoothStep(1,0,Max(begin-t,t-end)/.13f);
            }
            u.Shutting=t>=.69f;
            return t<.5f?SmoothStep(0,1,(t-.34f)/.16f):SmoothStep(1,0,(t-.84f)/.16f);
        }

        void Slide(FreeUnit u,float now,float dt,Vector2 velocity,PetCampaignTrial.Training training){
            float target=GateTarget(u,now);
            float next=MoveTowards(u.Open,target,dt*(u.Window>0?1.5f/.13f:9.375f)/u.Cycle);
            if(next<u.Open){
                // Hold at the last clear pose until even the tail passes.
                // A body resting against a gate can always retreat, and
                // the next opening still happens on its original beat.
                bool vertical=u.Size.y>=u.Size.x;
                Vector2 half=u.Half;
                Vector2 shift=vertical?new Vector2(0,half.y*next):new Vector2(half.x*next,0);
                half=half-shift+Vector2.one*(radius+.007f);
                // Extend the original safety box on the incoming side only.
                // No phase shift, no change to an empty chamber or a resting pet.
                float lead=.5f*training.GateLead(Vector2.Dot(velocity,vertical?u.X:u.Y));
                if(vertical){shift.x-=lead;half.x+=Abs(lead);}
                else {shift.y-=lead;half.y+=Abs(lead);}
                foreach(var p in nodes){
                    var q=u.Local(p)-shift;
                    if(Abs(q.x)<half.x && Abs(q.y)<half.y)return;
                }
            }
            SetOpening(u,next);
        }

        static void SetOpening(FreeUnit u,float next){
            var length=u.Size.y>=u.Size.x?Vector3.up*u.BoxSize.y:Vector3.right*u.BoxSize.x;
            if(next==u.Open)return;
            u.Open=next;
            // Retain the continuous progress even while the final 2 mm are
            // hidden. Rounding it to 1 would strand slow doors fully open.
            if((1-next)*Max(u.Size.x,u.Size.y)<.002f){u.Box.enabled=false;return;}
            u.Box.center=u.BoxOrigin+.5f*length*next;
            u.Box.size=u.BoxSize-length*next;
            if(!u.Box.enabled)u.Box.enabled=true;
        }
    }
}
