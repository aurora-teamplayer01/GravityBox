using UnityEngine;

namespace AlienPet.Abyss
{
    public sealed partial class TankChamber
    {
        // A timed bay starts filling on a real contact. The same Surface
        // feeds the force, aim dots, breath test, fish and meniscus. It
        // freezes with simulation and returns to Water on chamber retry.
        public int RiseAfter;
        public float HighWater,RiseSeconds;
        internal bool Rising=>RiseSeconds>0 && current.Pressed>=RiseAfter && Surface<HighWater;

        void AdvanceWater(int completed,float dt){
            // The original roof raft still follows its two physical valves.
            if(!current.Free && Number==20)Surface=Mathf.MoveTowards(Surface,FloodLevel(completed),.56f*dt);
            else if(Rising)Surface=Mathf.MoveTowards(Surface,HighWater,(HighWater-Water)*dt/RiseSeconds);
        }
    }
}
