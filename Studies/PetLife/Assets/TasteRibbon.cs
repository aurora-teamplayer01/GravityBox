using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;

namespace AlienPet.Abyss
{
    // A muscular, notched tasting organ. The root is sampled from the changing
    // particle surface. All sections are updated in one reusable mesh.
    internal sealed class TasteRibbon
    {
        const int Rows=21,Sides=12;
        readonly Vector3[] vertices=new Vector3[Rows*Sides];
        readonly Vector3[] normals=new Vector3[Rows*Sides];
        readonly Mesh mesh;
        readonly MeshRenderer renderer;
        readonly Material material;
        readonly Transform mount;
        public TasteRibbon(Transform root,Shader shader){
            var go=new GameObject("COghe • taste",typeof(MeshFilter),typeof(MeshRenderer)){layer=GameSkin.LiquidLayer};
            mount=go.transform;
            mount.SetParent(root,false);
            renderer=go.GetComponent<MeshRenderer>();
            renderer.sharedMaterial=material=new Material(shader);
            renderer.shadowCastingMode=ShadowCastingMode.Off;
            renderer.receiveShadows=false;
            renderer.enabled=false;
            mesh=new Mesh{name="Flexible taste ribbon"};
            mesh.MarkDynamic();
            go.GetComponent<MeshFilter>().sharedMesh=mesh;
            var triangles=new int[(Rows-1)*Sides*6];
            var coords=new Vector2[vertices.Length];
            int n=0;
            for(int i=0;i<Rows;i++)for(int j=0;j<Sides;j++){
                int a=i*Sides+j,b=i*Sides+(j+1)%Sides;
                coords[a]=new Vector2(i/(Rows-1f),Cos(2*PI*j/Sides));
                if(i==Rows-1)continue;
                triangles[n++]=a;triangles[n++]=b;triangles[n++]=a+Sides;
                triangles[n++]=a+Sides;triangles[n++]=b;triangles[n++]=b+Sides;
            }
            mesh.vertices=vertices;mesh.uv=coords;mesh.triangles=triangles;
            mesh.bounds=new Bounds(Vector3.back*.42f,Vector3.one*2.65f);
        }

        SporeCaps caps;
        public void Draw(HybridSkin pet,float reach,float side,float time,float clean,float scratch){
            if(pet.Soil>0)caps??=new SporeCaps(pet.Root,material);
            caps?.Draw(pet,time,scratch);
            if(clean>.001f)reach=clean;
            if(reach<.025f || pet.PetMouth.x<.082f || pet.PetGesture.w>.04f){
                renderer.enabled=false;
                return;
            }
            renderer.enabled=true;
            mount.localPosition=pet.LipSurface();
            mount.localRotation=pet.FaceRotation;
            mount.localScale=pet.FaceScale;
            Vector3 stain=default;
            if(clean>0){
                // Sweep a flexible tip over the right cheek. Anchor both ends
                // to the moving surface instead of a screen-space offset.
                var target=pet.CheekSpot();
                stain=mount.InverseTransformPoint(pet.Root.TransformPoint(target));
            }
            Vector3 At(float t){
                if(clean>0){
                    float u=t*reach,arc=Sin(PI*u);
                    return u*stain+new Vector3(.035f*arc,-.12f*arc,.045f-.07f*u-.238f*arc);
                }
                float w=t*t;
                float tip=SmoothStep(0,1,InverseLerp(.63f,1,t));
                float pulse=Sin(10.4f*time-6.2f*t);
                return new Vector3(side*w*(.415f+.12f*pulse)+.056f*t*Sin(time*9-7*t),
                    -.562f*w+.338f*tip+.097f*w*pulse,-.464f*t-.17f*Sin(t*PI)-.09f*tip)*reach
                    +Vector3.forward*(.064f-.084f*t);
            }
            Vector3 across=Vector3.right;
            for(int i=0;i<Rows;i++){
                float f=i/(Rows-1f), angle=(7*Sin(f*5.3f-8*time)+side*26)*f;
                var pos=At(f);
                var tangent=(At(f+.001f)-At(f-.001f)).normalized;
                across=Vector3.ProjectOnPlane(across,tangent).normalized;
                Vector3 x=Quaternion.AngleAxis(angle,tangent)*across;
                var y=Vector3.Cross(x,tangent);
                float end=SmoothStep(0,1,InverseLerp(.81f,1,f));
                float width=(.12f+.045f*Sin(PI*f))*(1-.84f*end)*Sqrt(reach);
                for(int j=0;j<Sides;j++){
                    float a=2*PI*j/Sides,c=Cos(a),s=Sin(a);
                    int k=i*Sides+j;
                    float notch=1-c*c;
                    vertices[k]=pos+width*(c*x+s*(.37f-.10f*notch)*y)
                        -tangent*(.052f*reach*notch*SmoothStep(0,1,InverseLerp(.77f,.95f,f)));
                    normals[k]=(c*x+.37f*c*notch*x+2.15f*s*y+2*end*tangent).normalized;
                }
            }
            mesh.vertices=vertices;
            mesh.normals=normals;
        }

        public void Dispose(){
            caps?.Dispose();
            Object.Destroy(material);
            Object.Destroy(mesh);
        }
    }
}
