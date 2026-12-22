using UnityEngine;
using static UnityEngine.Mathf;

namespace AlienPet.Abyss
{
    // Displacements are in body lengths. A change in the velocity of the
    // support produces relative velocity in the tissue, not a force in PhysX.
    // Integrate the damped oscillator exactly between samples (no Euler jitter).
    internal struct BodySpring
    {
        Vector2 offset, velocity;
        public Vector2 Sample(Vector2 impulse,float frequency,float damping,float dt){
            if(dt<=0)return offset;
            velocity+=impulse;
            float drag=frequency*damping;
            float w=frequency*Sqrt(1-damping*damping);
            float fade=Exp(-drag*dt), sin=Sin(w*dt)/w, cos=Cos(w*dt);
            Vector2 start=offset;
            offset=fade*(start*cos+(velocity+drag*start)*sin);
            velocity=fade*(velocity*cos-(drag*velocity+frequency*frequency*start)*sin);
            return offset;
        }
    }

    internal struct BodyTravel
    {
        BodySpring neck, mantle;
        Vector2 previous, speed;
        bool started;
        internal Vector2 Upper, Tips;
        internal float Effort;
        public void Sample(Vector2 position,float units,float age,float dt){
            if(dt<=0)return;
            Vector2 distance=position-previous;
            if(!started||dt>.12f||distance.sqrMagnitude>Max(70,dt*1750)*Max(70,dt*1750)){
                this=default;
                previous=position;started=true;
                return;
            }
            previous=position;
            // Limit the velocity, not the delta-V. In particular, an identical
            // landing spread over two frames must give the same recoil.
            Vector2 next=Vector2.ClampMagnitude(distance/(dt*units),13);
            Vector2 kick=speed-next;
            speed=next;
            Effort=Clamp01(speed.magnitude*.17f);
            // Older pets take longer to gather the same mass. Two different
            // frequencies give a shoulder which settles before the soft ends.
            float rate=1-.18f*age;
            Upper=Vector2.ClampMagnitude(neck.Sample(kick*.82f,25*rate,.55f,dt),.165f);
            Tips=Vector2.ClampMagnitude(mantle.Sample(kick*2.4f,16.5f*rate,.48f,dt),1);
        }
    }

    public sealed partial class LifeGame
    {
        BodyTravel travelBody;
        float breathPhase, metabolism;
        // A relatively quick inhalation, a loose exhalation and a rest.
        // Exertion decays across screens, even when the feet have already stopped.
        float Respire(float elapsed,float age,bool asleep,float exertion){
            metabolism=Lerp(metabolism,exertion,1-Exp(-(exertion>metabolism?4f:.52f)*elapsed));
            float tired=1-Ramp((float)d.Need[2],5,38);
            float pace=asleep?.247f:.376f-age*.061f+.26f*metabolism+.044f*tired;
            float variation=1+.08f*Sin(lifeTime*.84f)+.042f*Sin(lifeTime*1.73f);
            breathPhase=Repeat(breathPhase+elapsed*pace*variation,1);
            return (Wave(breathPhase,0,.36f,.91f)*2-1)*(asleep?.68f:1+metabolism*.33f);
        }

        // Direction and strength of a fingertip in pet-local coordinates.
        // Use the last *rendered* centre so it also works in a side view.
        Follow indentation;
        Vector3 FingerPressure(float radius){
            Vector3 push=default;
            bool hand=page==Page.Home&&drag is Stroking or Hugged;
            bool bar=page==Page.Bath&&drag is 0 or 2;
            if((hand||bar)&&p.Held&&clock>dt){
                var camera=world.View;
                var screen=ui.Local(camera.WorldToScreenPoint(pet.Root.TransformPoint(pet.FaceOrigin)));
                var at=new Vector2(p.X-screen.x,screen.y-p.Y)/radius;
                float light=1-Ramp(at.sqrMagnitude,.62f,1.85f);
                var normal=new Vector3(at.x,at.y,-Sqrt(Max(.08f,1-at.sqrMagnitude))).normalized;
                push=pet.Root.InverseTransformDirection(camera.transform.TransformDirection(normal))
                    *light*(hand?1:.78f*washContact);
            }
            return indentation.To(push,32,dt);
        }
        void BodyPhysics(Lineage dna,Vector4 torso,bool asleep,float breath){
            bool active=page is Page.Home or Page.Rest or Page.Toys or Page.Kitchen
                or Page.Bath or Page.Sleep or Page.Wake or Page.Sun or Page.Exercise or Page.Win
                ||page==Page.Arcade&&arcade!=null&&!ArcadeSummary;
            if(!active||d.Reduced||Performing||signal!=null){
                travelBody=default;indentation=default;pet.Tissue=default;
                return;
            }
            // At Home use the actual deck coordinate. Screen motion from the
            // orbiting camera must never kick a stationary pet.
            Vector2 foot=page==Page.Home?new Vector2(roam.X,0):new Vector2(px,-py);
            if(page!=Page.Exercise&&page!=Page.Arcade)foot.y+=torso.w;
            float radius=(1600*Cloud.Unit)*Max(.38f,factor);
            // Passing a load through the spine also displaces tissue when the
            // foot is planted, for example during a bite, a tap or a towel rub.
            var head=pet.PetSkull;
            foot.x+=radius*(.63f*head.x-.012f*(turn+torso.x)-.004f*head.w);
            foot.y+=radius*(.54f*head.y+.78f*torso.y+.31f*(stretch-1));
            travelBody.Sample(foot,radius,dna.Stage/9f,dt);
            Vector3 right=Quaternion.Euler(0,-(petTurn+torso.z),0)*Vector3.right;
            Vector2 u=travelBody.Upper, f=travelBody.Tips;
            // The belly is fixed at the deck while the upper mass
            // slides over it. Do not amplify high-speed training shots.
            if(page==Page.Home){
                u.x=Clamp(u.x*2.05f,-.14f,.14f);
                f=Vector2.ClampMagnitude(f*1.82f,1);
            }
            float load=Clamp(-u.y*6.3f-.95f*torso.y,-.53f,1);
            // Existing mini games already stretch along the flight axis.
            // Limit extra vertical motion there so aiming guides stay accurate.
            float amount=asleep?.30f:page==Page.Arcade?.68f:1;
            // While grounded, bend at the neck rather than rotating the
            // entire sole through the floor. Release the root on takeoff.
            float grounded=OrbitRoom?1-Ramp(torso.w,0,10):0;
            var pressure=FingerPressure(radius*(1+.027f*dna.Stage));
            pet.Tissue=new TissuePose{
                GroundRoll=torso.x*grounded,Pressure=pressure,
                Active=true,Across=right,Spread=CrawlSpread,
                Head=amount*(right*u.x+Vector3.up*u.y)-.043f*pressure,
                Fringe=amount*(right*f.x+Vector3.up*f.y),
                Breath=breath,Compress=amount*load+.22f*pressure.y
            };
        }
        Vector3 incoming;
        float contactSpeed,reformAge;
        void GlassWeight(bool landedNow,float elapsed){
            pet.SkullLook=null;
            if(elapsed<=0)return;
            if(d.Reduced||d.Opening==4||campaign.Owner.Completed||campaign.Owner.Lost){
                pet.Tissue=default;incoming=default;contactSpeed=0;
                return;
            }
            // The wall normal turns with the support frame. Keep a short
            // velocity history up to impact, then project it once the new
            // frame has turned into place. A slide has little normal impulse.
            if(landedNow){contactSpeed=0;reformAge=0;}
            if(campaign.Slime.Flying){
                incoming=Vector3.Lerp(incoming,cloud.Velocity,1-Exp(-elapsed*29));
                contactSpeed=0;
            }else if(slimeBeat-landing<1.2f){
                // Spend the spring response while the shoulder reforms.
                // The solver owns the complete flight and the first splat.
                if(reformAge==0)
                    contactSpeed=InverseLerp(.14f,2.6f,-Vector3.Dot(incoming,cloud.Rotation*Vector3.up));
                if(pet.Liquid<.54f)reformAge+=elapsed;
            }else contactSpeed=0;
            float t=reformAge;
            float give=Wave(t,.025f,.16f,.29f)-.30f*Wave(t,.24f,.35f,.55f);
            float force=give*contactSpeed;
            pet.Tissue=new TissuePose{
                Active=true,Compress=force,
                Head=Vector3.down*(.098f*force),
                Fringe=Vector3.down*(.8f*contactSpeed*Wave(t,.17f,.32f,.56f)),
                Breath=Respire(elapsed,d.Stage/9f,false,Max(cloud.Power,cloud.Flight))
            };
        }
    }
}
