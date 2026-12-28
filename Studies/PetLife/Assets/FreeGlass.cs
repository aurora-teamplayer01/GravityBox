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
                var b=bodies[i];
                if(game.Matter.Escaped[i]){
                    var velocity=b.linearVelocity;
                    if(velocity.sqrMagnitude>.49f)
                        b.linearVelocity=Vector3.Lerp(Vector3.ClampMagnitude(velocity,.7f),velocity,decay);
                    continue;
                }
                // Only a real crossing starts capture. A glancing hit can
                // leave a captured node outside the 25 cm assist radius.
                bool pulling=game.ExitAssisting(i);
                // Keep the complete connected tail under tension, including
                // nodes still outside capture. Those retain all collisions
                // until the normal outlet solver accepts them.
                // Centre the tail on the inside first. The ordinary outlet
                // alone draws it through the bore and validates every crossing.
                var mouth=game.Owner.Outlet;
                var local=mouth.InverseTransformPoint(b.position);
                float depth=local.x*local.x+local.y*local.y>.0004f?-.022f:.040f;
                var target=mouth.TransformDirection(Vector3.ClampMagnitude(
                    (Vector3.forward*depth-local)*10f,.52f));
                // Step runs before the queued forces are integrated. Bound
                // both velocity and spring impulse, otherwise a stretched
                // bond can launch a disabled particle through the floor.
                b.linearVelocity=Vector3.MoveTowards(Vector3.ClampMagnitude(b.linearVelocity,.7f),target,dt*32);
                var impulse=b.GetAccumulatedForce(dt)*(dt/b.mass);
                if(pulling)impulse+=Vector3.up*(9.81f*dt); // EvaluateExit cancels gravity.
                b.AddForce(Vector3.ClampMagnitude(impulse,.08f)-impulse,ForceMode.VelocityChange);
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
