using UnityEngine;

namespace AlienPet.Abyss
{
    public sealed partial class FreeGlass
    {
        // Zero-based physical surfaces, independent of switch order. A
        // missing socket (-1) does not allocate an item or reserve a bit.
        public int PowerPad=-1, ShieldPad=-1, OxygenPad=-1, BeaconPad=-1;
        public int[] LaserPads=System.Array.Empty<int>();
        // Stars and wildlife use lane metres, just like circuit.Points.
        public Vector2[] Stars=System.Array.Empty<Vector2>(), Fishes=System.Array.Empty<Vector2>(),
            Bugs=System.Array.Empty<Vector2>(), Pills=System.Array.Empty<Vector2>();

#if UNITY_EDITOR
        internal void CheckSupplies(GlassCircuit c){
            int room=c.Tank.Number;
            if(Stars.Length!=3 || Fishes.Length>3 || Bugs.Length>3 || Pills.Length>2 ||
                c.Points.Length>64 || c.Points.Length<Required)
                throw new System.InvalidOperationException($"C{room} invalid free-room supplies");
            ulong used=0;
            void Reserve(int i,string reason){
                if(i<0 || i>=c.Points.Length || ((used>>i)&1)!=0 || c.Normals[i].y<.99f)
                    throw new System.InvalidOperationException($"C{room} pad {i} unsafe {reason}");
                used|=1UL<<i;
            }
            if(PowerPad>=0)Reserve(PowerPad,"power");
            if(ShieldPad>=0)Reserve(ShieldPad,"shield");
            if(OxygenPad>=0)Reserve(OxygenPad,"oxygen");
            Reserve(BeaconPad,"checkpoint");
            foreach(int i in LaserPads)Reserve(i,"laser");
            Debug.Log($"PET_FIELD C{room} locks={Required} pads={c.Points.Length} recall={BeaconPad+1} sockets=ok");
        }
#endif
    }
}
