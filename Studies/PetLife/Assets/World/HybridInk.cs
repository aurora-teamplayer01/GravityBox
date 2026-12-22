using GravityBox.Venom;
using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;

namespace AlienPet.Abyss
{
    // Pigment belongs to the 32 persistent droplets. The surface and even the
    // species may change without remapping a texture or altering the solver.
    internal sealed partial class HybridSkin
    {
        const int Drops=PetInkMix.Sites, Channels=PetInkMix.Slots;
        static readonly int DyeOnId=Shader.PropertyToID("_DyeOn"),
            SitesId=Shader.PropertyToID("_DyeSites"), MassId=Shader.PropertyToID("_DyeMass"),
            ColorsId=Shader.PropertyToID("_DyeColors"), AccentsId=Shader.PropertyToID("_DyeAccents"),
            FinishesId=Shader.PropertyToID("_DyeFinishes"), EffectsId=Shader.PropertyToID("_DyeEffects");
        readonly Vector3[] inkSites=new Vector3[Drops];
        readonly Vector4[] sites=new Vector4[Drops], mass=new Vector4[Drops];
        readonly int[] catalogIds=new int[Channels];
        readonly Vector4[] colors=new Vector4[Channels], accents=new Vector4[Channels],
            finishes=new Vector4[Channels], effects=new Vector4[Channels];
        readonly float[] spreadNext=new float[Drops*Channels];
        PetInkMix spreading;
        float spreadLeft;
        bool hasPigment, transparent;
        Color oldInk;
        static readonly int DstBlend=Shader.PropertyToID("_DstBlend"), TintInk=Shader.PropertyToID("_TintInk");
        internal bool ClearSurface=>transparent;
        void Transparency(bool clear){
            if(transparent==clear)return;
            transparent=clear;
            ink.SetFloat(DstBlend,clear?(float)BlendMode.OneMinusSrcAlpha:0);
            ink.renderQueue=clear?(int)RenderQueue.Transparent:(int)RenderQueue.Geometry;
            ink.SetOverrideTag("RenderType",clear?"Transparent":"Opaque");
        }

        partial void InkSite(int index,Vector3 point)=>inkSites[index]=point;

        // March only while a needle is in use. Test the same signed deposits
        // as the live mesh, including spaces between the legs and below the jaw.
        public bool InkContact(Camera view,PetUI ui,float x,float y,out Vector3 local)
        {
            local=default;
            if(!view || field.VertexCount==0 || !root.gameObject.activeInHierarchy)return false;
            Ray r=view.ScreenPointToRay(ui.Pixel(x,y));
            Ray body=new Ray(root.InverseTransformPoint(r.origin),root.InverseTransformVector(r.direction).normalized);
            Vector3 size=field.High-field.Low;
            var bounds=new Bounds((field.High+field.Low)*.5f,size);
            if(!bounds.IntersectRay(body,out float enter))return false;
            float step=field.Cell*.65f, end=enter+size.magnitude;
            for(float t=enter;t<=end;t+=step){
                Vector3 hit=body.GetPoint(t);
                if(field.Sample(hit)<field.Threshold)continue;
                local=hit;
                return true;
            }
            return false;
        }

        // Match the Google Play needle and diffusion radii in metres. A
        // projecting horn can be far from its parent droplet. Subtracting the
        // nearest squared distance preserves the falloff and a full first drop.
        public void InjectInk(PetInkMix mix,int slot,Vector3 local,float dt,float held)
        {
            if(mix==null || (uint)slot>=Channels || mix.Inks[slot]<=0 || dt<=0)return;
            float radius=(.016f+.022f*Clamp01(held/2.5f))/Cloud.Unit;
            float nearest=float.PositiveInfinity;
            for(int i=0;i<Drops;i++)nearest=Min(nearest,(inkSites[i]-local).sqrMagnitude);
            var a=mix.Amount;
            for(int i=0;i<Drops;i++){
                float weight=Exp((nearest-(inkSites[i]-local).sqrMagnitude)/(radius*radius));
                if(weight<.01f)continue;
                int offset=i*Channels;
                float dose=Min(1,a[offset+slot]+1.3f*dt*weight);
                float others=0;
                for(int k=0;k<Channels;k++)if(k!=slot)others+=a[offset+k];
                if(others>1-dose){
                    float dilute=(1-dose)/others;
                    for(int k=0;k<Channels;k++)if(k!=slot)a[offset+k]*=dilute;
                }
                a[offset+slot]=dose;
            }
            spreading=mix;
            spreadLeft=1.6f;
        }

        // Simultaneous diffusion fades to a stop, leaving recognisable patches
        // on the saved pet. Do not diffuse a bookmarked or a cancelled draft.
        public void SpreadInk(PetInkMix mix,float dt)
        {
            if(spreadLeft<=0 || mix==null || mix!=spreading || dt<=0)return;
            float fraction=.5f*Clamp01(.9f*Min(dt,spreadLeft));
            spreadLeft=Max(0,spreadLeft-dt);
            if(spreadLeft==0)spreading=null;
            var a=mix.Amount;
            const float scale=Cloud.Unit*Cloud.Unit;
            for(int i=0;i<Drops;i++){
                int offset=i*Channels;
                float total=0;
                Vector4 sum=default;
                for(int j=0;j<Drops;j++){
                    if(j==i)continue;
                    float d2=(inkSites[j]-inkSites[i]).sqrMagnitude*scale;
                    if(d2>.045f*.045f)continue;
                    float w=Exp(-d2/(.024f*.024f));
                    total+=w;
                    int p=j*Channels;
                    sum+=new Vector4(a[p],a[p+1],a[p+2],a[p+3])*w;
                }
                for(int k=0;k<Channels;k++)
                    spreadNext[offset+k]=total>0?Lerp(a[offset+k],sum[k]/total,fraction):a[offset+k];
            }
            System.Array.Copy(spreadNext,a,spreadNext.Length);
        }

        // Separate ornamental meshes share one coherent tint. Their lineage
        // colour remains visible where the body is only lightly injected.
        public Color InkTint(PetInkMix mix,Color original)
        {
            if(mix==null || mix.Empty)return original;
            Color dye=Color.clear;
            float total=0;
            var catalog=COgheInks.Catalog;
            for(int k=0;k<Channels;k++){
                int id=mix.Inks[k]-1;
                if((uint)id>=catalog.Length)continue;
                float sum=0;
                for(int i=0;i<Drops;i++)sum+=mix.Amount[i*Channels+k];
                dye+=catalog[id].Color*sum;
                total+=sum;
            }
            if(total<=0)return original;
            float weight=Clamp01(2*total/Drops);
            float opacity=weight+(1-weight)*original.a;
            Color tint=Color.Lerp(original,dye/total,weight/opacity);
            tint.a=opacity;
            return tint;
        }

        // Called after Paint so both the upright and flowing body use this
        // frame's locations. Only upload a new palette or weights on change.
        public void ApplyInk(PetInkMix mix)
        {
            int mask=0;
            if(mix!=null)for(int k=0;k<Channels;k++)
                if((uint)(mix.Inks[k]-1)<COgheInks.Catalog.Length)mask|=1<<k;
            var legacy=mask==0?Dye:Color.clear;
            if(legacy!=oldInk){
                ink.SetVector(TintInk,legacy.linear);
                oldInk=legacy;
            }
            if(mask==0){
                Transparency(false);
                if(hasPigment)ink.SetFloat(DyeOnId,0);
                hasPigment=false;
                return;
            }
            bool paletteChanged=!hasPigment;
            for(int k=0;k<Channels;k++){
                int id=(mask&(1<<k))!=0?mix.Inks[k]:0;
                if(catalogIds[k]==id)continue;
                catalogIds[k]=id;
                paletteChanged=true;
                if(id==0){
                    colors[k]=accents[k]=finishes[k]=effects[k]=Vector4.zero;
                    continue;
                }
                COgheInk bottle=COgheInks.Catalog[id-1];
                colors[k]=bottle.Color.linear; accents[k]=bottle.Accent.linear;
                finishes[k]=bottle.Surface; effects[k]=bottle.Fx;
            }
            if(paletteChanged){
                ink.SetVectorArray(ColorsId,colors);
                ink.SetVectorArray(AccentsId,accents);
                ink.SetVectorArray(FinishesId,finishes);
                ink.SetVectorArray(EffectsId,effects);
            }
            bool changed=paletteChanged;
            var a=mix.Amount;
            for(int i=0;i<Drops;i++){
                sites[i]=Vector3.Lerp(inkSites[i],c.Points[i],Liquid);
                int p=i*Channels;
                Vector4 dose=new Vector4((mask&1)!=0?a[p]:0,(mask&2)!=0?a[p+1]:0,
                    (mask&4)!=0?a[p+2]:0,(mask&8)!=0?a[p+3]:0);
                if(!mass[i].Equals(dose))changed=true;
                mass[i]=dose;
            }
            ink.SetVectorArray(SitesId,sites);
            if(changed){
                ink.SetVectorArray(MassId,mass);
                Vector4 totals=Vector4.zero;
                for(int i=0;i<Drops;i++)totals+=mass[i];
                float clarity=0;
                for(int k=0;k<Channels;k++)clarity+=totals[k]*finishes[k].w;
                Transparency(clarity/Drops>.02f);
            }
            if(!hasPigment)ink.SetFloat(DyeOnId,1);
            hasPigment=true;
        }
    }
}
