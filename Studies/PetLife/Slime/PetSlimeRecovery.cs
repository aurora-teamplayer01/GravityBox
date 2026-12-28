using UnityEngine;

namespace GravityBox.Venom
{
    // Compiled alongside the pinned Slime controller by build-pet-life.py only.
    public sealed partial class COgheSlimeControl
    {
        // A fixed window per chamber. Size the projection before camera
        // smoothing and backdrop placement, never halfway through a drag.
        public Vector3 PetViewWindow=FollowWindow;
        public System.Func<Vector3,Vector3,Vector3> PetWater;
        public bool PetGuideOwnsPower { get; set; }

        // A safety pan translates the view during a hold. Keep both finger
        // coordinates in screen space, including the original press. Reproject
        // together so a stationary finger cannot add force or change direction.
        public void ReprojectPetPull(){
            if(!Pulling || !ToLane(screenStart,out var origin) || !ToLane(screenNow,out var tip))return;
            pullStart=origin;
            pullNow=tip;
            Refresh();
        }

#if UNITY_STANDALONE
        // Independent check of the live input state before the next MovePull.
        public bool PetAimMatchesTouch(){
            if(!Pulling || !ToLane(screenStart,out var a) || !ToLane(screenNow,out var b))return false;
            Vector3 expected=Vector3.ClampMagnitude(Vector3.ProjectOnPlane(a-b,game.Root.forward),MaxPull);
            return (a-pullStart).sqrMagnitude<1e-8f && (b-pullNow).sqrMagnitude<1e-8f &&
                (expected-PullVector).sqrMagnitude<1e-8f;
        }
#endif
        // Each pull tick writes the entire active prefix before reading it.
        readonly Vector3[] petChargeForces=new Vector3[CohesiveOrganism.ParticleCount];

        // The motion solver sees the soft skin up to 34 mm from a surface.
        // The recovery probes work at the actual 9 mm particle radius.
        const float ProbePeriod=.075f, PeelSeconds=.65f, PeelSpeed=.32f;
        Vector3 restSpot,peelDirection;
        float stillTime,nextPeelCheck,peelUntil,slideTime;
        bool CanPushOff=>slideTime>=.5f || holdingEdge;
        float lastHeldGrip;
        Vector3 heldAt;
        bool holdingEdge;
        int corner=-1;
        readonly Collider[] cornerHits=new Collider[40];
        readonly RaycastHit[] peelHits=new RaycastHit[40];

        void ResetPetRecovery()
        {
            corner=-1;
            lastHeldGrip=-10;
            holdingEdge=false;
            restingGripless=stillTime=nextPeelCheck=peelUntil=slideTime=0;
            peelDirection=Vector3.zero;
        }

        // Motion.Step has already computed all 32 contacts for this tick. A
        // single jittering foot must not keep restarting the one-second wait.
        void StepPetRecovery(float dt,int grips,int contacts,Vector3 centre,Vector3 velocity)
        {
            if(game.Matter.EscapedCount!=0 || game.ExitAssisting(Anchor)){
                ResetPetRecovery();
                return;
            }
            float now=game.Matter.SimulationTime;
            float r=game.Matter.Profile.ParticleRadius;
            if(stillTime==0 || (centre-restSpot).sqrMagnitude>7*r*r){
                restSpot=centre;
                stillTime=0;
            }
            stillTime+=dt;
            // A horizontal slick can take several seconds to coast to rest.
            // Allow a push against the real floor, without claiming a grip,
            // braking, or sticking to a wall. Never carry this into the air.
            slideTime=grips<2 && contacts>=2 && now>=launchedAt+DetachSeconds &&
                Mathf.Abs(velocity.y)<.045f && velocity.sqrMagnitude<.18f*.18f &&
                OnFloor(r) ? slideTime+dt : 0;
            // At a lip the charge can unweight the last two gripping nodes
            // in the release frame. Honour that same drag for at most 45 ms,
            // only within one particle radius and with two supports left.
            if(Pulling && grips>=2){lastHeldGrip=now;heldAt=centre;}
            else if(contacts<2 || (!Pulling && !pending.HasValue))lastHeldGrip=-10;
            holdingEdge=grips<2 && contacts>=2 && (Pulling || pending.HasValue) &&
                lastHeldGrip>=pullBeganAt && now-lastHeldGrip<=.045f &&
                (centre-heldAt).sqrMagnitude<=r*r;
            restingGripless=grips<2 && contacts>=2 && velocity.sqrMagnitude<.05f*.05f?restingGripless+dt:0;
            if(grips<2 && contacts>0 && stillTime>=RestingLaunchSeconds && TouchingFace(r))
                restingGripless=RestingLaunchSeconds;

            // EndPull already validated this exact release and the run may
            // already be paid. A thin rim can lose a grip during the one
            // simulation step between release and launch. Honour that input
            // only while still on the face. CancelPull clears pending.
            if(grips<2 && pending.HasValue && pendingRecord!=null &&
               now-pendingRecord.Time<=dt*1.1f && contacts>0 &&
               (game.Root.TransformPoint(pendingRecord.From)-centre).sqrMagnitude<4*r*r &&
               (holdingEdge || TouchingFace(r)))restingGripless=RestingLaunchSeconds;

            // A launch can thread a bond around the rim of a shelf. One or
            // two particles over the lip then pin the rest underneath it,
            // even after the body appears to land. Confirm the obstruction
            // before attempting to slide out, including when it has grip.
            if(Pulling || pending.HasValue || now<launchedAt+DetachSeconds)return;
            if(now>=nextPeelCheck){
                nextPeelCheck=now+ProbePeriod;
                corner=stillTime>=.16f?FindCorner(centre,r):-1;
                if(now>=peelUntil){
                    peelDirection=Vector3.zero;
                    if(stillTime>=.12f && FindPin(centre,r,out peelDirection))peelUntil=now+PeelSeconds;
                }else if(!Pinned(centre,r,out _,out _,out _)){
                    peelDirection=Vector3.zero;
                }
            }
            // On a convex edge a particle can physically touch two panes
            // outside both support rectangles. Dampen just this particle's
            // relative rebound, including the queued spring forces. Editing
            // its current velocity alone leaves the next impulse untouched.
            if(corner>=0){
                var b=game.Matter.Bodies[corner];
                var velocityNext=b.linearVelocity+b.GetAccumulatedForce(dt)*(dt/b.mass);
                var relative=velocityNext-velocity;
                b.AddForce(Vector3.ClampMagnitude(relative,.7f)-relative,ForceMode.VelocityChange);
            }
            if(peelDirection==Vector3.zero || now>=peelUntil)return;
            // Bounded tangential acceleration only. Keep all CCD contacts,
            // locks, launch inputs, original gravity and grip rules live.
            float accel=Mathf.Clamp((PeelSpeed-Vector3.Dot(velocity,peelDirection))*44f,0,10);
            foreach(int i in group)game.Matter.Bodies[i].AddForce(peelDirection*accel,ForceMode.Acceleration);
        }

        int FindCorner(Vector3 centre,float r)
        {
            foreach(int i in group){
                var b=game.Matter.Bodies[i];
                if((b.position-centre).sqrMagnitude<40*r*r || game.Motion.Support(i,out _,out _,out _))continue;
                int count=Physics.OverlapSphereNonAlloc(b.position,r*1.2f,cornerHits,~0,QueryTriggerInteraction.Ignore);
                for(int k=0;k<count;k++)if(!cornerHits[k].TryGetComponent<VenomContact>(out _))return i;
            }
            return -1;
        }

        bool TouchingFace(float radius)
        {
            foreach(int i in group)
                if(game.Motion.Support(i,out var shape,out var point,out _) && shape && shape.enabled &&
                   (game.Matter.Bodies[i].position-point).sqrMagnitude<1.6f*radius*radius)return true;
            return false;
        }

        bool OnFloor(float r)
        {
            int feet=0;
            foreach(int i in group)
                if(game.Motion.Support(i,out var shape,out var point,out var normal) && shape && shape.enabled &&
                   normal.y>.95f && (game.Matter.Bodies[i].position-point).sqrMagnitude<1.6f*r*r && ++feet==2)
                    return true;
            return false;
        }

        bool Pinned(Vector3 centre,float r,out Collider face,out Vector3 contact,out Vector3 normal)
        {
            foreach(int i in group){
                Vector3 node=game.Matter.Bodies[i].position;
                if((node-centre).sqrMagnitude<36*r*r ||
                   !game.Motion.Support(i,out face,out contact,out normal) || !face || !face.enabled ||
                   Vector3.Dot(normal,contact-centre)<r*3 || (node-contact).sqrMagnitude>2.25f*r*r)continue;
                if(face.Raycast(new Ray(node,centre-node),out _,(centre-node).magnitude))return true;
            }
            face=null;
            contact=normal=default;
            return false;
        }

        bool FindPin(Vector3 centre,float r,out Vector3 direction)
        {
            direction=Vector3.zero;
            if(!Pinned(centre,r,out var face,out var contact,out var normal))return false;
            Vector3 tangent;
            if(Mathf.Abs(normal.y)>.99f)tangent=Vector3.right;
            else if(Mathf.Abs(normal.x)>.99f)tangent=Vector3.down;
            else return false;
            var bounds=face.bounds;
            float half=Vector3.Scale(bounds.extents,tangent).magnitude;
            float offset=Vector3.Dot(contact-bounds.center,tangent);
            // Never climb a wall automatically. For a horizontal shelf, try
            // the nearer open end first. Reject an end that meets a wall.
            if(tangent.x!=0 && offset<0){tangent=-tangent;offset=-offset;}
            Vector3 start=contact+normal*(r*1.4f);
            if(ClearLip(start,tangent,half-offset,r))direction=tangent;
            else if(tangent.x!=0 && ClearLip(start,-tangent,half+offset,r))direction=-tangent;
            return direction!=Vector3.zero;
        }

        bool ClearLip(Vector3 start,Vector3 direction,float distance,float r)
        {
            if(distance>.21f)return false;
            int n=Physics.SphereCastNonAlloc(start,r,direction,peelHits,distance+2*r,~0,QueryTriggerInteraction.Ignore);
            if(n==peelHits.Length)return false;
            for(int i=0;i<n;i++)
                if(!peelHits[i].collider.TryGetComponent<VenomContact>(out _))return false;
            return true;
        }
    }
}
