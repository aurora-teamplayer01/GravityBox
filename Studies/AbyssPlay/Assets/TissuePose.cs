using UnityEngine;
using static UnityEngine.Mathf;

namespace AlienPet.Abyss
{
    // Local offsets in units of the rest shape. This is a sample, never a
    // simulation input. Default leaves the old studies and print poses intact.
    internal struct TissuePose
    {
        public bool Active;
        public Vector3 Head, Fringe, Across, Pressure;
        public float Breath, Spread, Compress, GroundRoll;
        public Vector3 LegacyDrag=>Active?new Vector3(Fringe.x,Fringe.y,1):default;

        // Gel gives way under a fingertip, pushing material sideways.
        // Keep the teeth and muzzle attached to the original jaw.
        public static Vector3 Dent(Vector3 p,Vector3 press){
            float facing=Clamp01(.35f+Vector3.Dot(p,press)*2);
            return p-press*(.104f*facing*facing)+p*(.064f*facing*press.sqrMagnitude);
        }

        // The planted edge stays at ground height. The pad opens as the
        // shoulder transfers weight onto it, then gathers under the ribcage.
        public Vector3 Pad(Vector3 p){
            float ground=Clamp01(1.21f-p.y*1.55f);
            float width=ground*(.095f*Compress+.026f*Breath);
            float lead=Clamp(Vector3.Dot(Across,p)*2.38f,-1,1);
            p+=Across*(lead*Spread*ground);
            p.x*=1+width;
            p.z*=1+width*.73f;
            return p;
        }

        // Apply the same continuous bend to the joints, their ends and the
        // satellite eye centres. Weight by distance from the head so the
        // surface immediately around the face stays rigid. No per-site timers.
        public Vector3 Flex(Vector3 p,Vector3 skull){
            if(!Active)return p;
            Vector3 r=p-skull;
            float free=Clamp01((r.sqrMagnitude-.24f)*.54f);
            float support=Clamp01((p.y-.12f)*1.62f);
            Vector3 tip=Fringe*(.19f*free*support);
            // Damped torsion of the two sides as the head turns.
            tip.y+=.061f*free*support*Fringe.x*Clamp(r.x,-1,1);
            return Pad(p)+tip;
        }
    }
}
