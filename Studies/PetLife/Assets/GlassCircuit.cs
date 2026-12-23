using GravityBox.Venom;
using UnityEngine;

namespace AlienPet.Abyss
{
    // The room owns the shutter, not the controls. A pad closes its circuit
    // when the creature is supported by that particular section of glass.
    // It never captures a finger, changes velocity or suspends the solver.
    public sealed class GlassCircuit : COgheMechanism
    {
        public Vector2[] Points,Normals;
        public float[] Widths;
        public Vector2 Door;
        public float Height;
        public BoxCollider Leaf;
        public TankChamber Tank;
        public FreeGlass Free;
        public COgheSlimeFan Fan;
        public int StartFanAt;
        public BoxCollider Duct;
        public int Pressed {get;private set;}
        public override bool ControlsExit=>true;
        public override bool ExitUnlocked=>Free?Free.Open:Pressed==Points.Length && (!Tank || !Tank.Moving);
        public void ResumeAirStop(VenomCampaign game,byte completed){
            if(!Tank || !Tank.Restore(game,this,completed))return;
            Pressed=Free?Free.Count:completed;
            Leaf.enabled=!ExitUnlocked;
        }
        public override void ResetMechanism(VenomCampaign game){
            Pressed=0;
            if(Tank)Tank.ResetRoom(game,this);
            Leaf.enabled=true;
            if(Fan)Fan.enabled=false;
            if(Duct)Duct.enabled=true;
        }
        public override void StepMechanism(VenomCampaign game,float dt){
            if(!game.Owner.CanControl)return;
            if(Tank){Tank.Step(game,this,dt);if(Tank.Exhausted)return;}
            if(ExitUnlocked || Tank && Tank.Moving)return;
            if(Free){
                Free.Scan(game,this);
                Pressed=Free.Count;
                Leaf.enabled=!ExitUnlocked;
                return;
            }
            if(Tank && Tank.Number>=21)Pressed=Tank.RevisitFork(game,this);
            Vector2 normal=Normals[Pressed],pt=Points[Pressed];
            float half=Widths[Pressed]*.5f;
            bool alternate=false;
            if(!Supported(game,pt,normal,half)){
                if(!Tank || !Tank.HasAlt(Pressed) || !Supported(game,Tank.AltPoints[Pressed],normal,half))return;
                alternate=true;
            }
            if(Tank && Tank.Number>=21 && !Tank.Accept(Pressed,alternate))return;
            Pressed++;
            if(Tank)Tank.Trip(this);
            if(Pressed==StartFanAt){
                if(Fan)Fan.enabled=true;
                if(Duct)Duct.enabled=false;
            }
            if(ExitUnlocked)Leaf.enabled=false;
        }
        internal static bool Supported(VenomCampaign game,Vector2 pt,Vector2 normal,float half){
            var root=game.Root;
            Vector2 body=(Vector2)root.InverseTransformPoint(game.Slime.Centre())-pt;
            if(Mathf.Abs(Vector2.Dot(body,normal))>.075f ||
               Mathf.Abs(body.x*normal.y-body.y*normal.x)>half+.044f)return false;
            int hits=0;
            for(int i=0;i<game.Matter.Bodies.Length;i++){
                if(!game.Motion.Support(i,out _,out var world,out var contactNormal))continue;
                if(Vector3.Dot(root.InverseTransformDirection(contactNormal),normal)<.96f)continue;
                Vector2 v=(Vector2)root.InverseTransformPoint(world)-pt;
                if(Mathf.Abs(Vector2.Dot(v,normal))>.01f || Mathf.Abs(v.x*normal.y-v.y*normal.x)>half)continue;
                if(++hits>=2)return true;
            }
            return false;
        }
    }
}
