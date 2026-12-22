using UnityEngine;
using static UnityEngine.Mathf;

namespace AlienPet.Abyss
{
    internal sealed partial class PetUI
    {
        // Spin the existing sewn panels in place, flattening only the axis
        // of contact. No extra sprite or change to the gesture hit area.
        internal void Ball(float x,float y,float diameter,float spin,float compress){
            int first=VertexMark;
            Badge("ball",x,y,diameter);
            if(spin==0&&compress==0)return;
            float c=Cos(spin),s=Sin(spin);
            Vector3 centre=Pixel(x,y);
            for(int i=first;i<sheet.points.Count;i++){
                var v=sheet.points[i];
                Vector3 d=v.position-centre;
                v.position=centre+new Vector3((c*d.x-s*d.y)*(1+compress*.6f),
                    (s*d.x+c*d.y)*(1-compress),d.z);
                sheet.points[i]=v;
            }
        }
    }
}
