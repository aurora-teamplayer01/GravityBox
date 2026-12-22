using GravityBox.Venom;
using UnityEngine;

namespace AlienPet.Abyss
{
    // First contact with the floor of Glass House. The pet falls under normal
    // gravity. Return a fraction of the impact speed to its whole soft body
    // once, then hand all subsequent grip and launches back to Slime.
    public sealed class GlassDrop : COgheMechanism
    {
        public bool Settled {get; private set;}
        public float ImpactAt {get; private set;}
        float descent;
        bool sprung;

        public override void ResetMechanism(VenomCampaign game){
            ImpactAt=-1;
            descent=0;
            sprung=false;
            Settled=false;
        }

        public override void StepMechanism(VenomCampaign game,float dt){
            if(Settled || !game.Owner.CanControl)return;
            float t=game.Matter.SimulationTime;
            var s=game.Slime;
            if(s.Launches>0 || t>.9f || (ImpactAt>=0 && t>ImpactAt+.16f && s.Anchored)){
                Settled=true;
                return;
            }
            if(sprung)return;
            var bodies=game.Matter.Bodies;
            var average=Vector3.zero;
            foreach(var body in bodies)average+=body.linearVelocity;
            average/=bodies.Length;
            var up=game.Root.up;
            descent=Mathf.Max(descent,-Vector3.Dot(average,up));
            if(ImpactAt<0){
                if(game.Root.InverseTransformPoint(s.Centre()).y>s.RoomMin.y+.066f || s.GripCount()<2)return;
                ImpactAt=t;
            }
            // Keep contact for a few fixed ticks so the compression reads
            // even at 30 Hz, then recover once from the stored impact speed.
            if(t-ImpactAt<.04f)return;
            sprung=true;
            game.Motion.Detach(s.Anchor,.15f);
            var bounce=up*Mathf.Min(1.36f,descent*.46f);
            foreach(var body in bodies)body.linearVelocity=bounce+.18f*(body.linearVelocity-average);
        }
    }
}
