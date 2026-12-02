using UnityEngine;

namespace GravityBox.Venom
{
    /// <summary>Slime campaign (S9 onward): a shutter driven by a crate pad. It generalises S3's fan guard (which is tied to its
    /// fan): <see cref="Shutter"/> holds the shutter's surfaces (colliders) and is active while the door is closed. By default
    /// the door is CLOSED until <see cref="Pad"/> is loaded (a crate rammed onto it opens it); <see cref="OpensWhenLoaded"/>
    /// false gives the inverse (open until the pad is loaded). Opening removes the colliders at once (it never pushes a body
    /// that rests on or against it: there is nothing left to push with). Closing waits while any particle is inside the
    /// shutter's volume (<see cref="Centre"/>, <see cref="HalfSize"/>, box-local), so it never closes into the body. Retry
    /// restores the start state. Presentation: <see cref="Leaf"/> (no collider) slides up into its housing when open.</summary>
    public sealed class COgheSlimeDoor : COgheMechanism
    {
        public COgheSlimePad Pad;
        public bool OpensWhenLoaded=true;
        public GameObject Shutter;
        public Vector3 Centre,HalfSize;
        /// <summary>Presentation only: the visible leaf, scaled from closed (1) to open (<see cref="OpenScale"/>) toward its top.</summary>
        public Transform Leaf;
        public float OpenScale=.08f;
        /// <summary>The pad says open (the shutter may still be waiting to close, see <see cref="Closed"/>).</summary>
        public bool WantsOpen=>Pad!=null&&(OpensWhenLoaded?Pad.Loaded:!Pad.Loaded);
        public bool Closed=>Shutter!=null&&Shutter.activeSelf;
        /// <summary>Ticks a close was held back because the body was in the doorway (tests).</summary>
        public int HeldOpen {get;private set;}
        public int Opened {get;private set;}
        private Vector3 leafScale,leafPosition;private bool leafCaptured;private float shown=1;
        public override void InitializeMechanism(VenomCampaign game){CaptureLeaf();}
        public override void ResetMechanism(VenomCampaign game)
        {
            // the start state: the crate is back at its start, so the pad is unloaded
            bool closed=OpensWhenLoaded;HeldOpen=0;Opened=0;
            if(Shutter!=null&&Shutter.activeSelf!=closed){Shutter.SetActive(closed);game.Motion.BuildGraph(true);}
            shown=closed?1:0;ShowLeaf();
        }
        public override void StepMechanism(VenomCampaign game,float dt)
        {
            if(Shutter==null)return;bool closed=!WantsOpen;
            if(Shutter.activeSelf==closed)return;
            if(closed&&BodyInDoorway(game)){HeldOpen++;return;}
            Shutter.SetActive(closed);if(!closed)Opened++;game.Motion.BuildGraph(true);
        }
        private bool BodyInDoorway(VenomCampaign game)
        {
            float r=game.Matter.Profile.ParticleRadius+.004f;var root=game.Root;
            for(int i=0;i<CohesiveOrganism.ParticleCount;i++)
            {
                if(game.Matter.Escaped[i])continue;Vector3 p=root.InverseTransformPoint(game.Matter.Bodies[i].position)-Centre;
                if(Mathf.Abs(p.x)<HalfSize.x+r&&Mathf.Abs(p.y)<HalfSize.y+r&&Mathf.Abs(p.z)<HalfSize.z+r)return true;
            }
            return false;
        }
        private void CaptureLeaf(){if(Leaf==null||leafCaptured)return;leafScale=Leaf.localScale;leafPosition=Leaf.localPosition;leafCaptured=true;}
        private void ShowLeaf()
        {
            if(Leaf==null)return;CaptureLeaf();float s=Mathf.Lerp(OpenScale,1,shown);
            // shrink toward the leaf's top edge (the housing), so the doorway clears from the floor up
            Leaf.localScale=new Vector3(leafScale.x,leafScale.y*s,leafScale.z);Leaf.localPosition=leafPosition+Vector3.up*leafScale.y*(1-s)*.5f;
        }
        private void Update()
        {
            float target=Closed?1:0;if(Mathf.Approximately(shown,target))return;
            shown=Mathf.MoveTowards(shown,target,Time.deltaTime*4);ShowLeaf();
        }
    }
}
