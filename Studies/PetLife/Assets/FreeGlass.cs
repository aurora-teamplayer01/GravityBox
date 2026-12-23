using UnityEngine;
using GravityBox.Venom;

namespace AlienPet.Abyss
{
    // Only these terminals control the exit. Ordinary supports (including
    // supplies) are deliberately absent from the set. Consecutive contacts
    // on the same switch are idempotent, even after a save or a missed jump.
    public sealed partial class FreeGlass : MonoBehaviour
    {
        public int Required;
        public FreeUnit[] Units;
        public readonly FreeGlassMotion Motion=new();
        public int Mask {get;private set;}
        public bool Lit(int i)=>(Mask&(1<<i))!=0;
        internal bool Open=>Mask==(1<<Required)-1;
        internal int Count=>(Mask&1)+((Mask>>1)&1)+((Mask>>2)&1);
        internal void ResetRoom(VenomCampaign game){
            Mask=0;
            Motion.Reset(game,Units);
        }
        // Only after a real particle has cleared the unlocked bore.
        // The normal outlet assist temporarily disables the captured
        // tail's colliders. Bleed the remaining launch impulse there so
        // those particles cannot outrun its 25 cm capture radius.
        // VenomCampaign still validates all 32 crossings and connectivity.
        internal void DampExit(VenomCampaign game,float dt){
            var bodies=game.Matter.Bodies;
            float decay=Mathf.Exp(-27*dt);
            for(int i=0;i<bodies.Length;i++){
                if(!game.Matter.Escaped[i] && !game.ExitAssisting(i))continue;
                var b=bodies[i];
                var velocity=b.linearVelocity;
                if(velocity.sqrMagnitude>.49f)
                    b.linearVelocity=Vector3.Lerp(Vector3.ClampMagnitude(velocity,.7f),velocity,decay);
            }
        }
        internal void Scan(VenomCampaign game,GlassCircuit circuit){
            for(int i=0;i<Required;i++){
                if(!Lit(i) && GlassCircuit.Supported(game,circuit.Points[i],circuit.Normals[i],circuit.Widths[i]*.5f))
                    Mask|=1<<i;
            }
        }
        // Bit 7 distinguishes this layout from all of the old 1-based
        // station numbers. No restored bit teleports to a switch.
        internal byte Pack(bool beacon){
            int bits=128|Mask|(beacon?8:0);
            foreach(var u in Units)if(u.Kind==FreeKind.Brittle)
                bits|=u.Hits>=2?16:u.Hits>0?32:0;
            return (byte)bits;
        }
        internal void Unpack(byte bits){
            Mask=bits&((1<<Required)-1);
            foreach(var u in Units)if(u.Kind==FreeKind.Brittle){
                u.Hits=(bits&16)!=0?2:(bits&32)!=0?1:0;
                u.Box.enabled=u.Hits<2;
            }
        }
    }
}
