using UnityEngine;

namespace GravityBox.Venom
{
    /// <summary>Optional elastic tissue for authored tap levels. Restitution belongs to the creature's colliders,
    /// not an impulse-producing pad. Bare glass still grips through ordinary locomotion; a slick landing face
    /// permits the physical rebound. Shared material assets are never modified.</summary>
    public sealed class COgheSlimeBodyElastic : COgheMechanism
    {
        [Range(0,1)] public float Restitution=.9f;
        private readonly Collider[] shapes=new Collider[CohesiveOrganism.ParticleCount];
        private readonly PhysicsMaterial[] originals=new PhysicsMaterial[CohesiveOrganism.ParticleCount];
        private readonly PhysicsMaterial[] elastic=new PhysicsMaterial[CohesiveOrganism.ParticleCount];
        private VenomCampaign owner;
        public override void InitializeMechanism(VenomCampaign game)
        {
            Restore();owner=game;if(!isActiveAndEnabled)return;
            for(int i=0;i<32;i++)
            {
                shapes[i]=game.Matter.Bodies[i].GetComponent<Collider>();
                if(shapes[i]==null)continue;
                originals[i]=shapes[i].sharedMaterial;
                elastic[i]=originals[i]!=null?new PhysicsMaterial(originals[i].name+" (elastic tissue)") : new PhysicsMaterial("Elastic tissue");
                if(originals[i]!=null){elastic[i].dynamicFriction=originals[i].dynamicFriction;elastic[i].staticFriction=originals[i].staticFriction;elastic[i].frictionCombine=originals[i].frictionCombine;}
                elastic[i].bounciness=Mathf.Clamp01(Restitution);elastic[i].bounceCombine=PhysicsMaterialCombine.Maximum;
                shapes[i].sharedMaterial=elastic[i];
            }
        }
        public override void ResetMechanism(VenomCampaign game)
        {if(owner!=game)InitializeMechanism(game);}
        public override void StepMechanism(VenomCampaign game,float dt) { }
        private void Restore()
        {
            for(int i=0;i<32;i++)
            {
                if(shapes[i]!=null&&shapes[i].sharedMaterial==elastic[i])shapes[i].sharedMaterial=originals[i];
                if(elastic[i]!=null)Destroy(elastic[i]);
                shapes[i]=null;originals[i]=null;elastic[i]=null;
            }
        }
        private void OnDisable(){Restore();}
        private void OnEnable(){if(owner!=null)InitializeMechanism(owner);}
        private void OnDestroy(){Restore();owner=null;}
    }
}
