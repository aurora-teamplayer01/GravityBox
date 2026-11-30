using UnityEngine;

namespace GravityBox.Venom
{
    /// <summary>Slime Trial S6/S8: a green bounce band. Its faces are slick (no grip) and carry a restitutive physics material
    /// (bounciness 0.9, combine Maximum, no friction), so PhysX rebounds each particle that hits it; the soft body as a whole
    /// comes back with about 0.65 of its speed into the band (probe 27/11/2026, Docs/LevelDesign/COghe/SlimeTrial/S6.md).
    /// COgheSlimeControl counts the bounces (<see cref="COgheSlimeControl.Bounces"/>) and calls <see cref="Flash"/>.</summary>
    public sealed class COgheSlimeBounce : MonoBehaviour
    {
        public Collider[] Shapes=System.Array.Empty<Collider>();
        public Renderer[] Glow=System.Array.Empty<Renderer>();
        public Color Idle=new Color(.20f,.78f,.36f,.55f),Lit=new Color(.55f,1f,.55f,.95f);
        private float flashUntil=-1;private MaterialPropertyBlock block;
        public void Flash(){flashUntil=Time.unscaledTime+.18f;}
        private void LateUpdate()
        {
            block=block??new MaterialPropertyBlock();Color c=Time.unscaledTime<flashUntil?Lit:Idle;block.SetColor("_Color",c);block.SetColor("_BaseColor",c);
            foreach(var r in Glow)if(r!=null)r.SetPropertyBlock(block);
        }
    }
}
