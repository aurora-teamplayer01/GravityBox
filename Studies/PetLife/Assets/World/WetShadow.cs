using UnityEngine;

namespace AlienPet.Abyss
{
    internal sealed partial class PetWorld
    {
        static readonly int WetFoot=Shader.PropertyToID("_WetFoot");
        static readonly int WetAxis=Shader.PropertyToID("_WetAxis");
        readonly Vector4[] footprints=new Vector4[4];
        internal void WetShadow(HybridSkin pet){
            var form=pet.Outline;
            if(!pet.Wet.Active||form==null||form.prints==0){
                return;
            }
            var direction=solid.transform.InverseTransformDirection(pet.Root.right).normalized;
            var size=pet.Root.localScale*Pixels;
            for(int i=0;i<4;i++){
                var print=form.skids[i];
                footprints[i]=i<form.prints?new Vector4(print.x*size.x,print.y*size.z,
                    1/(print.z*size.x*1.18f+6),1/(print.w*size.z*1.17f+8)):default;
            }
            paint.SetVectorArray(WetFoot,footprints);
            paint.SetVector(WetAxis,new Vector4(direction.x,direction.z,0,pet.Wet.Ground));
        }
    }
}
