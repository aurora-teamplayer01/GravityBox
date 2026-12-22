using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;

namespace AlienPet.Abyss
{
    internal sealed partial class HybridSkin
    {
        static readonly int SoilId=Shader.PropertyToID("_Soil");
        float soil;
        internal float Soil{
            get=>soil;
            set{if(value!=soil){soil=value;ink.SetFloat(SoilId,value);}}
        }
        // Follow today's deforming hull, including squash, orbit and skin
        // colour changes. The attachment points never enter the solver.
        internal Vector3 MantlePoint(Vector3 axis){
            Vector3 direction=FaceRotation*Vector3.Scale(axis.normalized,FaceScale);
            float lo=0,hi=1.16f;
            for(int i=0;i<7;i++){
                float t=(lo+hi)*.5f;
                if(field.Sample(FaceOrigin+t*direction)>field.Threshold)lo=t;else hi=t;
            }
            return FaceOrigin+direction*lo;
        }

        // Track the same face-space coordinates as the cheek patch in Skin.
        internal Vector3 CheekSpot(){
            Vector3 at=FaceOrigin+FaceRotation*Vector3.Scale(new Vector3(.47f,-.32f,0),FaceScale);
            var z=FaceRotation*Vector3.forward*FaceScale.z;
            float lo=-1.32f,hi=0;
            if(field.Sample(at)<field.Threshold)return MantlePoint(new Vector3(.47f,-.32f,-.59f));
            for(int i=0;i<7;i++){
                float f=(lo+hi)*.5f;
                if(field.Sample(at+z*f)>field.Threshold)hi=f;else lo=f;
            }
            return at+z*lo;
        }
    }

    public sealed partial class LifeGame
    {
        // Dirt belongs to the living pet. Never bake it into stored
        // portraits, the next form or a custom ink.
        float Grime=>d.Need[1]>=30?0:.69f+.31f*Clamp01(1-(float)d.Need[1]/30);
        float lickDirt, scratchDirt;
        void Uncomfortable(ref Pose q){
            lickDirt=scratchDirt=0;
            float grime=Grime;
            if(page==Page.Bath && grime>0){
                if(d.Bath==1)grime*=Foam();
                else if(d.Bath==2)grime=0;
            }
            pet.Soil=OrbitRoom||page is Page.Arcade or Page.Exercise?grime:0;
            if(grime<=0||d.Reduced||d.Sleeping||drag>=0||p.Held||orbitDrag||
                (page!=Page.Home&&page!=Page.Rest&&page!=Page.Kitchen)||
                time-actedAt<1.65f&&acting!=Act.None)return;
            float f=Repeat(clock,8.3f);
            float notice=HoldPose(f,.24f,.59f,2.82f,3.26f);
            if(notice<=0)return;
            float itch=HoldPose(f,.56f,.78f,1.42f,1.68f);
            float look=HoldPose(f,1.53f,1.81f,2.66f,3.05f);
            float lick=HoldPose(f,1.82f,2.19f,2.35f,2.7f);
            float shiver=itch*Sin(25*f);
            scratchDirt=shiver;
            lickDirt=lick;
            q.gaze=Lerp(q.gaze,.77f-.03f*itch,notice);
            q.up=Lerp(q.up,.5f-look*1.33f,notice);
            q.smile=Lerp(q.smile,-.8f+.55f*lick,notice);
            // Turn the dirty cheek outwards, including during a crawl.
            q.twist=Lerp(q.twist,12,look);
            q.lean+=3*shiver;q.roll+=6*shiver+2*look;
            q.squash-=.11f*itch;q.nod-=4*itch;
            q.tip+=.055f*shiver+.041f*look;q.rise+=.039f*look;
            q.lids=Max(q.lids,Max(itch,.87f*lick));
            q.joy*=1-notice;
            q.gape=Lerp(q.gape,.2f+.55f*lick,notice);
            q.purse=.37f*look;q.emotion-=notice;
        }
    }

    // Three fruiting bodies, a single material and a single draw. Their
    // stalks are embedded in the current mantle, with no new gameplay bodies.
    internal sealed class SporeCaps
    {
        const int Count=3, Sides=12, Rows=10;
        const int Block=Sides*Rows;
        readonly Vector3[] vertices=new Vector3[Count*Block], normals=new Vector3[Count*Block];
        readonly Mesh mesh;
        readonly MeshRenderer renderer;
        // Radius, height and surface normal angle of the lathed contour.
        static readonly Vector3[] profile={
            new(.31f,-.40f,-.3f),new(.24f,.35f,0),new(.23f,.69f,.05f),
            new(.35f,.82f,-1),new(.89f,.68f,-1.36f),new(1,.76f,-.23f),
            new(.88f,1.08f,.53f),new(.62f,1.36f,.93f),new(.31f,1.49f,1.34f),new(0,1.53f,1.57f)
        };
        internal SporeCaps(Transform parent,Material mat){
            var go=new GameObject("COghe • spores",typeof(MeshFilter),typeof(MeshRenderer)){layer=GameSkin.LiquidLayer};
            go.transform.SetParent(parent,false);
            renderer=go.GetComponent<MeshRenderer>();
            renderer.sharedMaterial=mat;
            renderer.shadowCastingMode=ShadowCastingMode.Off;
            renderer.receiveShadows=false;
            mesh=new Mesh{name="Skin sprouts"};
            mesh.MarkDynamic();
            go.GetComponent<MeshFilter>().sharedMesh=mesh;
            var uv=new Vector2[vertices.Length];
            var tri=new int[Count*Sides*(Rows-1)*6];
            int index=0;
            for(int cap=0;cap<Count;cap++)for(int i=0;i<Rows;i++)for(int j=0;j<Sides;j++){
                int k=cap*Block+i*Sides+j, b=cap*Block+i*Sides+(j+1)%Sides;
                uv[k]=new Vector2(2+i*.1f,Cos(j*2*PI/Sides));
                if(i==Rows-1)continue;
                tri[index++]=k;tri[index++]=k+Sides;tri[index++]=b;
                tri[index++]=b;tri[index++]=k+Sides;tri[index++]=b+Sides;
            }
            mesh.vertices=vertices;mesh.uv=uv;mesh.triangles=tri;
            mesh.bounds=new Bounds(Vector3.up,Vector3.one*6);
        }
        internal void Draw(HybridSkin pet,float t,float scratch){
            bool visible=pet.Soil>.02f;
            if(renderer.enabled!=visible)renderer.enabled=visible;
            if(!visible)return;
            Grow(0,pet,new Vector3(.51f,.42f,-.18f),.156f,t,scratch);
            Grow(1,pet,new Vector3(.44f,.60f,.02f),.093f,t+.9f,scratch);
            Grow(2,pet,new Vector3(-.55f,.27f,-.25f),.125f,t+2,-scratch);
            mesh.vertices=vertices;mesh.normals=normals;
        }
        void Grow(int cap,HybridSkin pet,Vector3 site,float radius,float t,float scratch){
            Vector3 basePos=pet.MantlePoint(site);
            var axis=site.normalized;
            axis.x+=.17f*scratch+.052f*Sin(t*3);
            if(cap==1)axis.x-=.31f;
            var rotation=pet.FaceRotation*Quaternion.FromToRotation(Vector3.up,axis);
            var up=rotation*Vector3.up;
            radius*=pet.FaceScale.x*(.73f+.27f*pet.Soil)*SmoothStep(0,1,pet.Soil*2);
            for(int j=0;j<Sides;j++){
                float a=j*2*PI/Sides;
                var radial=rotation*new Vector3(Cos(a),0,Sin(a));
                for(int i=0;i<Rows;i++){
                    var p=profile[i];
                    int k=cap*Block+i*Sides+j;
                    vertices[k]=basePos+radius*(radial*p.x+up*p.y);
                    normals[k]=radial*Cos(p.z)+up*Sin(p.z);
                }
            }
        }
        internal void Dispose(){Object.Destroy(mesh);}
    }
}
