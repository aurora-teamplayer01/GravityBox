using UnityEngine;

namespace AlienPet.Abyss
{
    internal sealed partial class HybridSkin
    {
        internal bool Audit;
        internal int InkSites=>field.SourceCount;
        internal int BaseParts;
        partial void AuditSole(){
            field.CheckConnectivity=Audit;
            if(Audit){field.Build();BaseParts=field.Components;}
        }
        internal float Lowest=>field.Low.y;
        internal float DeckArea(){
            // Actual sub-centimetre slice of the field, in model units.
            int n=0;
            for(float z=-2.4f;z<2.4f;z+=.08f)
                for(float x=-3.2f;x<3.2f;x+=.08f)
                    if(field.Sample(new Vector3(x,.014f,z))>=field.Threshold)n++;
            return n*.0064f;
        }
    }

}
