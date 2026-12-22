using UnityEngine;
using static UnityEngine.Mathf;

namespace AlienPet.Abyss
{
    internal sealed partial class PetUI
    {
        public static readonly Color DeckUI=C(0x102d3c), EdgeUI=C(0x355663),
            LabelUI=C(0xf6fffe), SubUI=C(0xb1d4de), SignalUI=C(0x73f7d8),
            BaseUI=C(0x071c2b);

        // All surface layers share the same atlas as the room symbols. The
        // outer line stays visible where the panel crosses the bright glass.
        public void Station(float x,float y,float w,float h,float r=17,bool primary=false){
            r=Min(r,Min(w,h)*.5f);
            if(primary){
                Box(x,y+4,w,h,r,C(0x147b7e));
                Gradient(x,y,w,h,r,C(0x95ffe0),C(0x4adfce));
                return;
            }
            Gradient(x,y,w,h,r,C(0x497180),C(0x254958));
            Gradient(x+1.25f,y+1.25f,w-2.5f,h-2.5f,r-1.25f,C(0x173c4c),C(0x0d2333));
        }
    }
}
