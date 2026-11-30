using UnityEngine;

namespace GravityBox.Venom
{
    /// <summary>Authored air volume. Geometrically similar fragments expose area proportional to mass^(2/3).
    /// Drag is applied only to immersed tissue, with equal force law for all groups. No movement commands,
    /// mass changes, gravity overrides, captures, or pose/velocity assignments.</summary>
    public sealed class COgheSlimeBodyDraft : COgheMechanism
    {
        [Tooltip("Air volume in component-local metres; local +Y is the wind direction.")]
        public Vector3 Size=new Vector3(.20f,.50f,.20f);
        [Min(.001f)] public float WindSpeed=2.5f;
        [Min(0)] public float ForceAtRest=.86f;
        [Min(.001f)] public float ReferenceMass=.096f;
        public Vector3 AppliedForce {get;private set;}
        public int ImmersedParticles {get;private set;}
        private readonly float[] masses=new float[CohesiveOrganism.ParticleCount];
        private Rigidbody carrier;
        public override void InitializeMechanism(VenomCampaign game){carrier=game.Root.GetComponent<Rigidbody>();}
        public override void ResetMechanism(VenomCampaign game){AppliedForce=Vector3.zero;ImmersedParticles=0;}
        public bool Contains(Vector3 point)
        {
            Vector3 p=transform.InverseTransformPoint(point);
            return Mathf.Abs(p.x)<=Size.x*.5f&&Mathf.Abs(p.y)<=Size.y*.5f&&Mathf.Abs(p.z)<=Size.z*.5f;
        }
        public override void StepMechanism(VenomCampaign game,float dt)
        {
            AppliedForce=Vector3.zero;ImmersedParticles=0;
            if(!isActiveAndEnabled||game.Home||game.Owner.Lost||game.Owner.Completed||WindSpeed<=0||ReferenceMass<=0||ForceAtRest<=0)return;
            System.Array.Clear(masses,0,masses.Length);
            var matter=game.Matter;
            for(int i=0;i<32;i++)if(!matter.Escaped[i])masses[matter.Groups[i]]+=matter.Bodies[i].mass;
            Vector3 wind=transform.up*WindSpeed;
            for(int i=0;i<32;i++)
            {
                var body=matter.Bodies[i];
                if(matter.Escaped[i]||!Contains(body.position)||game.MechanismSuppressesMotion(i)||game.IsFlowing(i))continue;
                float mass=masses[matter.Groups[i]];if(mass<=0)continue;
                Vector3 relative=wind-(body.linearVelocity-(carrier!=null?carrier.GetPointVelocity(body.position):Vector3.zero));
                float area=Mathf.Pow(mass/ReferenceMass,2f/3f);
                Vector3 force=relative*relative.magnitude*(ForceAtRest*area*body.mass/(mass*WindSpeed*WindSpeed));
                // A finite bound also covers high-speed entry from another mechanism.
                force=Vector3.ClampMagnitude(force,ForceAtRest*area*body.mass/mass*4);
                body.AddForce(force);AppliedForce+=force;ImmersedParticles++;
            }
        }
    }
}
