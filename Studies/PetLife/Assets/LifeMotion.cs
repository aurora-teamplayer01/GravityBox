using UnityEngine;
using static UnityEngine.Mathf;
using static AlienPet.Abyss.PetUI;

namespace AlienPet.Abyss
{
    public sealed partial class LifeGame
    {
        // Poses exist only between input and painting. A movement never owns
        // the pointer, holds a reward, or changes a training coordinate.
        enum Act { None, Poke, Cuddle, Peek, Bite, Soap, Rinse, Dry, Joy, No, Hit, Miss, Win }
        Act acting;
        float actedAt,contact,lifeTime;
        struct Pose
        {
            internal float gaze,up,focus,lids,joy,gape,smile,blush,purse;
            internal float tip,rise,nod,roll,twist,squash,jump,lean;
            internal float flare,swell,cheeks,emotion;
            internal void Beam(float a){
                smile+=a;blush+=.7f*a;emotion+=a;focus+=.4f*a;
            }
            internal void Squeeze(float a){
                joy=Max(joy,a);lids=Max(lids,a);Beam(a);
            }
        }

        // Critical damping evaluated analytically. A new expression picks up
        // the velocity of the old one even when interrupted mid-bite.
        struct Follow
        {
            Vector4 value,speed;
            public Vector4 To(Vector4 goal,float rate,float seconds){
                Vector4 delta=value-goal;
                Vector4 step=(speed+rate*delta)*seconds;
                float fade=Exp(-rate*seconds);
                speed=(speed-rate*step)*fade;
                return value=goal+(delta+step)*fade;
            }
        }
        Follow eyes,mouth,skull,ribs,body,lure;
        void ResetAct(){acting=Act.None;contact=0;travelBody=default;indentation=nuzzle=default;}
        void React(Act a){
            acting=a;actedAt=time;
            contact=p.X<1?0:Clamp((p.X-195)/83,-1,1);
        }
        static float Ramp(float t,float a,float b)=>SmoothStep(0,1,InverseLerp(a,b,t));
        static float Wave(float t,float a,float peak,float b)=>Ramp(t,a,peak)*(1-Ramp(t,peak,b));
        static float HoldPose(float t,float a,float hi,float lo,float b)=>Ramp(t,a,hi)*(1-Ramp(t,lo,b));

        float lastSim,slimeBeat,landing=-10,refusal=-10;
        int landed,tinyPull;
        void SlimeFace(){
            pet.Soil=Grime;
            var s=campaign.Slime;
            var now=campaign.Matter.SimulationTime;
            if(now+.001f<lastSim||s.Landings<landed||s.Refusals<tinyPull){
                slimeBeat=0;landing=refusal=-10;incoming=default;contactSpeed=0;
                eyes=mouth=skull=body=lure=default;
            }
            lastSim=now;
            float elapsed=page==Page.Pause?0:dt;
            slimeBeat+=elapsed;
            lifeTime+=elapsed;
            if(s.Landings>landed)landing=slimeBeat;
            if(s.Refusals>tinyPull)refusal=slimeBeat;
            GlassWeight(s.Landings>landed,elapsed);
            pet.LandingPose=GlassLanding;
            if(pet.LandingPose && !d.Reduced)PoseGlassDrop(now);
            tinyPull=s.Refusals;landed=s.Landings;
            float pull=cloud.Power,fly=cloud.Flight;
            glass?.Draw(cloud,slimeBeat,d.Reduced,SeekingPad);
            if(d.Opening==4){HungryFace(elapsed);return;}
            if(d.Reduced){
                var face=eyes.To(new Vector4(0,.3f*fly-pull*.33f,fly-.55f*pull,Blinking()),45,elapsed);
                pet.PetFace=new Vector4(1,face.y,face.z,0);
                pet.ClosedEyes=face.w;
                pet.PetMouth=mouth.To(new Vector4(.09f+.56f*fly,.24f-pull*.85f,.3f*pull,fly),29,elapsed);
                return;
            }

            // Aim and reacquire the real outlet in the current support frame,
            // including when hanging from a wall. Pose only the skin above it.
            var target=(SeekingPad && !circuit.Free && circuit.Pressed<circuit.Points.Length?campaign.Root.TransformPoint(circuit.Points[circuit.Pressed]):campaign.Owner.Outlet.position)-cloud.Mid;
            var aim=Quaternion.Inverse(cloud.Rotation)*(s.Pulling?s.PreviewVelocity:target).normalized;
            float hurry=Max(fly,pull), idle=1-hurry;
            float scan=HoldPose(Repeat(slimeBeat,5.1f),.16f,.54f,1.38f,1.92f);
            float focus=Lerp(scan,1,hurry);
            float catchUp=slimeBeat-landing;
            float brace=Wave(catchUp,.10f,.28f,.48f)*idle;
            float relief=Wave(catchUp,.35f,.57f,1.04f)*idle;
            float miss=Wave(slimeBeat-refusal,0,.14f,.61f)*idle;
            float ready=campaign.Owner.Completed?1:0;
            float happy=Max(ready,relief);
            float roll=Sin(slimeBeat*2.8f);
            var eye=eyes.To(new Vector4(aim.x*focus+.1f*roll*idle,
                aim.y*focus-.45f*brace-.4f*miss, .46f*focus-.89f*pull+.4f*fly,
                Max(Max(Blinking()*(1-hurry),brace),happy*.85f)),47,elapsed);
            cloud.Look=eye.x;
            pet.PetFace=new Vector4(1,eye.y,eye.z,happy);
            pet.ClosedEyes=eye.w;
            pet.PetMouth=mouth.To(new Vector4(.07f+.12f*scan*idle+.61f*fly+.3f*miss+.27f*happy,
                Clamp(.29f+.67f*happy-.86f*pull-.68f*miss,-1,1),.34f*pull+.66f*happy,Max(fly,.73f*pull)),38,elapsed);
            float tuck=.97f*brace+.59f*pull;
            float sway=eye.x*.072f-aim.x*pull*.145f;
            pet.PetSkull=skull.To(new Vector4(sway,.04f*scan*idle-.119f*tuck+.09f*happy,
                10*eye.y-8*brace,roll*(2+5*scan)-8*aim.x*pull+11*miss),26,elapsed);
            pet.PetTorso=body.To(new Vector4(.95f*tuck,.84f*pull,.067f*tuck,.55f*sway),24,elapsed);
            pet.PetGesture=lure.To(new Vector4(happy-.65f*miss,6*(sway-pet.PetSkull.x),Max(fly,happy),0),19,elapsed);
        }
        void AnimatePet(Lineage dna){
            int stage=dna.Stage;
            float strength=Motion;
            lifeTime+=dt*(d.Reduced?.48f:1);
            float side=dna.Side==0?-1:1;
            float age=time-actedAt;
            bool asleep=d.Sleeping&&(page==Page.Sleep||page==Page.Wake);
            bool reveal=page==Page.Reveal;
            if(page==Page.Home)world.Reframe(.89f,anchorFeet:true);
            else if(Performing)FrameMetamorphosis();
            float breath=Respire(dt*strength,stage/9f,asleep,travelBody.Effort);
            Pose q=default;
            q.smile=.23f;
            if(asleep)Dream(ref q,breath);
            else if(Performing){
                q.gaze=RevealGaze;
                q.up=Beat(.08f,.51f,1.32f)*.94f-Beat(7.23f,7.52f,7.98f)*.8f;
                q.nod=q.up*9-12*Cocoon;
                q.lids=RevealLids;q.joy=RevealLids*RevealSmile;
                q.Beam(RevealSmile);
                q.flare=RevealLift;
                q.gape=.52f*Beat(.11f,.69f,1.19f)+.78f*Beat(5.86f,6.57f,7.65f)+.39f*RevealSmile;
                q.purse=Beat(.04f,.57f,1.1f);
                q.focus=1-Cocoon;
            }else{
                q.lids=Blinking();
                if(page==Page.Home||page==Page.Rest||page==Page.Kitchen||page==Page.Sleep||page==Page.Album)
                    AtRest(ref q,dna,side);
                if(page==Page.Portrait){
                    q.smile=.65f;q.focus=.51f;q.flare=.24f;
                    q.lids=0;q.gaze=poseAngle/95f;
                    q.roll=-side*(1.4f+dna.Crest*.8f);
                }
                if(page==Page.Understand){q.gaze=.67f;q.up=.8f;q.roll=-7;}
                if(page==Page.Toys)PlayFace(ref q);
                if(d.Reduced&&page==Page.Sun){
                    float dist=(195+109*beam-px)/105, warm=1-SmoothStep(0,1,Abs(dist)*1.9f);
                    q.gaze=dist;q.up=.91f;q.nod=11;q.Squeeze(warm*.96f);q.blush=warm;
                }
                if(p.Held&&p.Y>185&&p.Y<670&&page!=Page.Exercise&&page!=Page.Bonus&&page!=Page.Sun){
                    q.gaze=Clamp((p.X-px)/93,-1,1);
                    q.up=Clamp((py-105*factor-p.Y)/109,-1,1);
                    if(d.Reduced&&page==Page.Bath&&drag>=0){
                        q.roll=-q.gaze*11;q.lean=-q.gaze*3;q.Squeeze(.93f);
                        q.squash-=.076f;q.flare=.5f;
                    }
                    if(d.Reduced&&page==Page.Kitchen&&drag>=0){
                        q.gape=.35f+.47f*(1-Abs(q.gaze));q.purse=.52f;
                        q.focus=1;q.tip=q.gaze*.07f;q.rise=.068f;
                    }
                }
                bool petting=page==Page.Home&&acting==Act.Cuddle&&age-nuzzleHold<1.4f;
                if(acting!=Act.None&&(age<2.65f||petting))Reaction(ref q,age,side);
                if(page==Page.Home||page==Page.Win||page==Page.Toys)Signature(ref q,dna,side,age);
            }

            // The eyes find a moving target ahead of the snout. A delayed
            // second mass at the neck supplies both recoil and fin drag.
            float tuck=Cocoon;
            if(signal!=null){
                tuck=Max(1-Cue(4.05f,4.47f),Cue(9.93f,10.38f));
                SignalPose(ref q);
            }else if(page==Page.Hatch&&!d.Reduced){
                tuck=1-Cue(.48f,1.52f);
                q.lids=Max(q.lids,tuck+Beat(1.73f,1.93f,2.14f));
                q.focus=Beat(1.18f,1.53f,1.85f);
                q.gape=.58f*q.focus;
                q.Squeeze(Beat(1.95f,2.26f,2.84f));
                q.flare=Beat(1.28f,1.58f,2);
            }
            CareActing(ref q,dna,side);
            ExerciseActing(ref q,dna,side);
            if(page==Page.Arcade)ArcadeActing(ref q);
            Specimen(ref q,dna,age,side);
            Attend(ref q,dna);
            Temperament(ref q,dna);
            Uncomfortable(ref q);
            if(InStudio)StudioPose(ref q);
            var eye=eyes.To(new Vector4(Clamp(q.gaze,-1,1),Clamp(q.up,-1,1),
                Clamp(q.focus,-1,1),Clamp01(q.lids)),55,dt);
            cloud.Look=eye.x;
            cloud.Power=0;
            pet.ClosedEyes=eye.w;
            pet.PetFace=new Vector4(1,eye.y,eye.z,Clamp01(q.joy));
            pet.PetMouth=mouth.To(new Vector4(Clamp01(q.gape),Clamp(q.smile,-1,1),
                Clamp01(q.blush),Clamp01(q.purse)),36,dt);
            pet.PetSkull=skull.To(new Vector4(Clamp(q.tip+.079f*eye.x,-.165f,.165f),
                Clamp(q.rise+.018f*breath,-.145f,.135f),
                Clamp(q.nod+6*eye.y,-15,16),Clamp(q.roll-4*eye.x,-15,15))*strength,23,dt);
            var torso=body.To(new Vector4(Clamp(q.lean,-12,12),Clamp(q.squash+.012f*breath,-.31f,.20f),
                q.twist,q.jump)*strength,32,dt);
            var lag=ribs.To(new Vector4(pet.PetSkull.x,q.swell,q.cheeks,-torso.y),18,dt);
            pet.PetTorso=new Vector4(lag.y,lag.z,.42f*lag.w,lag.x);
            float whip=Clamp((lag.x-pet.PetSkull.x)*7.6f+(torso.x-q.lean)*.075f,-1,1);
            var fan=lure.To(new Vector4(Clamp(q.emotion,-1,1),whip,Clamp01(q.flare),0)*strength,24,dt);
            fan.w=tuck;
            pet.PetGesture=fan;
            BodyPhysics(dna,torso,asleep,breath);
            PrepareSole(dna,torso);
            pet.Paint(stage,lifeTime,dt,dna,true);
            if(!reveal){
                turn+=torso.x-pet.Tissue.GroundRoll;petTurn+=torso.z;
                stretch*=1+torso.y;
                if(asleep&&d.Reduced)stretch*=.77f;
            }
            float jump=reveal||page==Page.Exercise||page==Page.Arcade&&arcade!=null?0:torso.w;
            // Leave the upper tendrils room to open on a delighted hop.
            // Only the two care rooms have both a full-size pet and a low header.
            if((page==Page.Kitchen||page==Page.Bath)&&stage>=6){
                float crown=InverseLerp(5,9,stage);
                // The projected crest reaches higher in profile than head-on.
                factor*=1-(page==Page.Bath?.22f:.127f)*crown;
                jump*=1-.47f*crown;
            }
            // A high ball toss tilts an adult's antlers towards both the
            // instruction card and the side edge. Reserve the clearance for
            // the entire game, so catching never makes the pet pop in size.
            if(page==Page.Toys)factor*=1-(toy==0?.36f:.18f)*Ramp(stage,3,9);
            if(page==Page.Rest)factor*=1-.12f*Ramp(stage,4,9);
            bool volleyRoom=page==Page.Toys&&toy==0;
            if(signal!=null)signal.Place(pet.Root,px,py-jump);
            else if(volleyRoom&&volleyLift>0){
                // Keep the contact shadow on the deck while the whole pet
                // is in free flight. Camera looks slightly down at the deck.
                world.Place(pet.Root,px,py+volleyLift,factor*(1-volleyLift*.005f),HomeDepth);
                pet.Root.position+=Vector3.up*(volleyLift/(1600*Cos(11*Deg2Rad)));
            }
            else if(!GroundShadow(jump)) world.Place(pet.Root,px,py-jump,factor,HomeDepth);
            // Use the same gradual framing for every album page. A changed
            // training family must not reset the perceived size of the pet.
            float size=stage==0?.99f:1.019f+.027f*stage;
            stretch=Max(.25f,stretch);
            // Volume compensation on both transverse axes for the animated
            // squash. Keep deliberate changes of size in the game or ceremony.
            float depth=pet.Tissue.Active?1/Sqrt(1+torso.y):1;
            var dimensions=Cloud.Unit*Lerp(size,1.33f,tuck)*factor*new Vector3(1/Sqrt(stretch),stretch,depth);
            if(page==Page.Bath){
                float gather=BathGather(dna,dimensions);
                dimensions.x*=gather;
                dimensions.z*=gather;
            }
            pet.Root.localScale=dimensions;
            pet.Root.localRotation*=Quaternion.Euler(0,petTurn,turn);
            world.WetShadow(pet);
            if(volleyRoom){
                var brow=pet.MantlePoint(Vector3.up);
                VolleyContact(ui.Local(world.View.WorldToScreenPoint(pet.Root.TransformPoint(brow))));
            }
            tongue.Draw(pet,symbiosis.z,symbiosis.w,lifeTime,lickDirt,scratchDirt);
            if(!d.Reduced&&page==Page.Kitchen&&acting==Act.Bite&&age<.25f&&drag<0)SwallowSnack(age);
        }
    }
}
