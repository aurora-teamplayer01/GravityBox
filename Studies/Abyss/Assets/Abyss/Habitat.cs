using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;

namespace AlienPet.Abyss
{
    /// A camera-aligned distant chamber, and a solid rolled metal plinth at
    /// y=0. The art follows the body but never adds contact shapes to the lab.
    internal sealed class Habitat
    {
        readonly Camera camera;
        readonly Transform chamber;
        readonly Material paint;
        readonly Texture2D grain;
        readonly Mesh backdrop, plinth;
        readonly GameObject room;
        static readonly int Foot = Shader.PropertyToID("_Foot");
        static readonly int Head = Shader.PropertyToID("_Head");
        static readonly int Frame = Shader.PropertyToID("_Frame");
        readonly float backdropAspect;
        const float HalfWidth = 1.01f;
        public Habitat(Transform parent, Camera camera, Shader shader, Texture2D backdrop)
        {
            this.camera=camera;
            room=new GameObject("Pelagic observation bay");
            room.transform.SetParent(parent,false);
            paint=new Material(shader) { name="Glasshouse / oxidized steel" };
            backdropAspect=backdrop ? (float)backdrop.width/backdrop.height : .5625f;
            paint.SetTexture("_Chamber", backdrop ? backdrop : Texture2D.blackTexture);
            grain=Weathering();
            paint.SetTexture("_Grain",grain);
            plinth=RollEdge();
            Model("Wet bench",plinth);
            this.backdrop=new Mesh { name="Chamber plate" };
            this.backdrop.vertices=new[]{new Vector3(-HalfWidth,-HalfWidth,0),new Vector3(-HalfWidth,HalfWidth,0),
                new Vector3(HalfWidth,-HalfWidth,0),new Vector3(HalfWidth,HalfWidth,0)};
            this.backdrop.uv=new[]{Vector2.zero,Vector2.up,Vector2.right,Vector2.one};
            this.backdrop.triangles=new[]{0,1,3,0,3,2};
            this.backdrop.UploadMeshData(true);
            chamber=Model("Porthole",this.backdrop);
        }

        Transform Model(string title,Mesh mesh)
        {
            var go=new GameObject(title,typeof(MeshFilter),typeof(MeshRenderer));
            go.transform.SetParent(room.transform,false);
            go.GetComponent<MeshFilter>().sharedMesh=mesh;
            var mr=go.GetComponent<MeshRenderer>();
            mr.sharedMaterial=paint;
            mr.receiveShadows=false;
            mr.shadowCastingMode=ShadowCastingMode.Off;
            mr.lightProbeUsage=LightProbeUsage.Off;
            mr.reflectionProbeUsage=ReflectionProbeUsage.Off;
            return go.transform;
        }
        public void Render(Vector3 foot,Vector3 head,float size,float time,float age=1,float wide=1)
        {
            Transform view=camera.transform;
            float h=camera.orthographicSize,w=h*camera.aspect;
            float depth=Min(camera.farClipPlane-.04f,view.InverseTransformPoint(Vector3.zero).z+4.5f);
            chamber.SetPositionAndRotation(view.position+view.forward*depth,view.rotation);
            chamber.localScale=new Vector3(w,h,1);
            // Approximate the fluid footprint and lateral stretch. Only the
            // projected silhouette changes, no extra camera or reflection pass.
            float radius=1.09f+.105f*age+.16f*(wide-1);
            paint.SetVector(Foot,new Vector4(foot.x,foot.y,foot.z,radius));
            paint.SetVector(Head,new Vector4(head.x,head.y,head.z,1+.4f*(wide-1)));
            paint.SetVector(Frame,new Vector4(time,Max(.1f,size),camera.aspect,backdropAspect));
        }
        public void Dispose()
        {
            Object.Destroy(room);Object.Destroy(backdrop);Object.Destroy(plinth);
            Object.Destroy(paint);Object.Destroy(grain);
        }

        static Mesh RollEdge()
        {
            // Top, rolled front bevel, brass seam, dark substrate.
            // xy is the yz profile, z carries the lighting tilt at the rim.
            Vector3[] profile={
                new(0,2.35f,0), new(0,-2.54f,0), new(-.003f,-2.556f,.22f),
                new(-.012f,-2.57f,.45f), new(-.026f,-2.58f,.69f),new(-.044f,-2.583f,.9f),
                new(-.065f,-2.583f,1),new(-.182f,-2.583f,1),new(-.195f,-2.575f,1.25f),
                new(-.202f,-2.555f,1.41f),new(-.21f,-2.545f,1.4f),new(-.218f,-2.545f,1),
                new(-.225f,-2.563f,.74f),new(-.24f,-2.566f,.96f),new(-.252f,-2.55f,1.3f),
                new(-.3f,-2.51f,1.4f), new(-6,-2.51f,1)
            };
            var points=new Vector3[profile.Length*2];
            var uv=new Vector2[points.Length];
            var tris=new int[(profile.Length-1)*6];
            for(int i=0;i<profile.Length;i++){
                var v=profile[i];
                int k=2*i;
                points[k]=new(-24,v.x,v.y);
                points[k+1]=new(24,v.x,v.y);
                uv[k]=uv[k+1]=new Vector2(2,v.z);
                if(i==0)continue;
                int j=(i-1)*6;
                tris[j]=k-2;tris[j+1]=k-1;tris[j+2]=k;
                tris[j+3]=k;tris[j+4]=k-1;tris[j+5]=k+1;
            }
            var mesh=new Mesh { name="Rolled metal sill", vertices=points, uv=uv, triangles=tris };
            mesh.UploadMeshData(true);
            return mesh;
        }

        // One seamless tile shared by the wet top and the worn enamel. R and G
        // store relief and micro-grain, BA is a signed height gradient for light streaks.
        static Texture2D Weathering()
        {
            const int n=256;
            var data=new float[n*n];
            var random=new System.Random(47325);
            var lattice=new float[n*n];
            for(int i=0;i<lattice.Length;i++)lattice[i]=(float)random.NextDouble();
            for(int step=32;step>=1;step/=2){
                float strength=.17f*Pow(step,.27f);
                for(int y=0;y<n;y++){
                    int iy=y/step*step,jy=(iy+step)%n;
                    float v=SmoothStep(0,1,(float)(y-iy)/step);
                    for(int x=0;x<n;x++){
                        int ix=x/step*step,jx=(ix+step)%n;
                        float u=SmoothStep(0,1,(float)(x-ix)/step);
                        float a=Lerp(lattice[iy*n+ix],lattice[iy*n+jx],u);
                        float b=Lerp(lattice[jy*n+ix],lattice[jy*n+jx],u);
                        data[y*n+x]+=strength*(Lerp(a,b,v)-.5f);
                    }
                }
            }
            var pixels=new Color32[data.Length];
            for(int y=0;y<n;y++)for(int x=0;x<n;x++){
                int k=y*n+x;
                float dx=data[y*n+(x+1)%n]-data[y*n+(x+n-1)%n];
                float dz=data[(y+1)%n*n+x]-data[(y+n-1)%n*n+x];
                pixels[k]=new Color(.5f+data[k],lattice[k],.5f+dx,.5f+dz);
            }
            var texture=new Texture2D(n,n,TextureFormat.RGBA32,true,true){
                name="Bathysphere patina", wrapMode=TextureWrapMode.Repeat,
                filterMode=FilterMode.Trilinear, anisoLevel=3
            };
            texture.SetPixels32(pixels);texture.Apply(true,true);
            return texture;
        }
    }
}
