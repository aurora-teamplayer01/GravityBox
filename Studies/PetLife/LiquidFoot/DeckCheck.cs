namespace AlienPet.Abyss
{
    // Only called in the instrumented survey and hop, after Connectivity ran.
    // Some animals have orbiting eyes and disconnected coloured motes. Test
    // that the *main mass*, not just one of those, actually touches the deck.
    internal sealed partial class LiquidField
    {
        internal float BodyBottom(out int extraTouch){
            extraTouch=0;
            if(!CheckConnectivity || vertices.Length==0)return -1;
            int body=0;
            for(int i=1;i<=vertices.Length;i++)
                if(ids[i]<0 && density[i]>=0 && (body==0||ids[i]<ids[body]))body=i;
            float bottom=100;
            for(int i=1;i<=vertices.Length;i++){
                float height=vertices[i-1].p.y;
                if(height>=bottom && height>.006f)continue;
                int id=i;
                while(ids[id]>0)id=ids[id];
                if(id==body)bottom=UnityEngine.Mathf.Min(height,bottom);
                else if(height<=.006f && density[id]>=0)extraTouch++;
            }
            return bottom;
        }
    }
    internal sealed partial class HybridSkin
    {
        internal string BodyCheck(){
            float y=field.BodyBottom(out var other);
            return System.FormattableString.Invariant($"{BaseParts}\t{y:F4}\t{other}");
        }
    }
}
