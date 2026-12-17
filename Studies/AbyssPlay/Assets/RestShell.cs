using UnityEngine;
using static UnityEngine.Mathf;
using System.Collections.Generic;

namespace AlienPet.Abyss
{
    // The light-producing tissue, eyes and the two halves of the feeding beak
    // share a face coordinate system. Port of the original room study using local coordinates. No mesh here can impart forces.
    internal sealed class RestShell
    {
        readonly List<Mesh> meshes = new();
        readonly List<Material> materials=new();
        readonly Transform skull;
        readonly Material ink,mask,lip,oral,enamel;
        readonly Surface neck,cranium,throat;
        readonly Surface[] lobes=new Surface[2];
        readonly Transform[] teeth=new Transform[18];
        readonly Shader shader;
        const int Radial=80,Rows=40;
        readonly float[] blend=new float[(Radial+1)*(Rows+1)*32];
        readonly Vector3[] residual=new Vector3[32];
        static readonly Vector3[] rest=MakeRest();
        public Vector3 Head {get;private set;}
        public Vector3 Scale {get;private set;}
        public Vector3 Foot {get;private set;}
        public Quaternion Rotation {get;private set;}
        public Vector3 Mouth=>skull.TransformPoint(new Vector3(0,-.36f,-.805f));
        static Vector3[] MakeRest(){
            var v=new Vector3[32]; int i=0;
            for(int y=0;y<4;y++)for(int z=0;z<4;z++)for(int x=0;x<4;x++){
                Vector3 p=new(x-1.5f,y-1.5f,z-1.5f);
                if(p.sqrMagnitude<=2.75f)v[i++]=p/1.5f;
            }
            return v;
        }
        Material Paint(string name,int kind){
            var m=new Material(shader){name=name};
            m.SetFloat("_Kind",kind);materials.Add(m);return m;
        }
        sealed class Surface {
            readonly Mesh mesh;
            readonly int segments,steps;
            readonly bool loop;
            public readonly Vector3[] verts;
            readonly Vector3[] normals;
            public readonly Transform obj;
            public Surface(RestShell pet,Transform parent,string name,Material mat,int around,int rings,bool wrap=true){
                segments=around;steps=rings;loop=wrap;
                var part=new GameObject(name,typeof(MeshFilter),typeof(MeshRenderer));
                obj=part.transform;obj.SetParent(parent,false);
                mesh=new Mesh(){name=name};mesh.MarkDynamic();pet.meshes.Add(mesh);
                verts=new Vector3[(around+1)*(rings+1)];
                normals=new Vector3[verts.Length];var uv=new Vector2[verts.Length];
                int[] tris=new int[around*rings*6];
                int t=0;
                for(int j=0;j<=rings;j++)for(int i=0;i<=around;i++){
                    int k=j*(around+1)+i;
                    uv[k]=new((float)i/around,(float)j/rings);
                    if(j<rings&&i<around){
                        tris[t++]=k;tris[t++]=k+around+1;tris[t++]=k+1;
                        tris[t++]=k+1;tris[t++]=k+around+1;tris[t++]=k+around+2;
                    }
                }
                mesh.vertices=verts;mesh.uv=uv;mesh.triangles=tris;
                part.GetComponent<MeshFilter>().sharedMesh=mesh;
                var render=part.GetComponent<MeshRenderer>();render.sharedMaterial=mat;
                render.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
                render.receiveShadows=false;
            }
            public void Flush(){
                int w=segments+1;
                for(int y=0;y<=steps;y++)for(int x=0;x<=segments;x++){
                    int k=y*w+x;
                    int l=x==0?(loop?k+segments-1:k):k-1;
                    int r=x==segments?(loop?k-segments+1:k):k+1;
                    var up=verts[y==steps?k:k+w]-verts[y==0?k:k-w];
                    var n=Vector3.Cross(up,verts[r]-verts[l]);
                    float n2=n.sqrMagnitude;
                    normals[k]=n2>1e-16f?n/Sqrt(n2):Vector3.back;
                }
                mesh.vertices=verts;mesh.normals=normals;mesh.RecalculateBounds();
            }
        }
        public RestShell(Transform root,Shader shell){
            shader=shell;
            ink=Paint("Pelagic ink",0);mask=Paint("Crown and iris",1);
            lip=Paint("Petal",2);oral=Paint("Mouth",3);enamel=Paint("Ivory",4);
            skull=new GameObject("Facial frame").transform;skull.SetParent(root,false);
            neck=new Surface(this,root,"Liquid mantle",ink,Radial,Rows);
            cranium=new Surface(this,skull,"Orbital carapace",mask,112,64);
            throat=new Surface(this,skull,"Throat",oral,16,22,false);
            for(int k=0;k<2;k++)lobes[k]=new Surface(this,skull,"Petal "+k,lip,28,28,false);
            for(int k=0;k<teeth.Length;k++){
                var fang=new Surface(this,skull,"Fang "+k,enamel,9,5);
                for(int row=0;row<=5;row++)for(int p=0;p<=9;p++){
                    float f=row/5f,a=PI*2*p/9,w=.19f*Pow(1.001f-f,1.13f);
                    fang.verts[row*10+p]=new Vector3(f,w*Sin(a)-.18f*f*f,w*Cos(a)+.09f*f*f);
                }
                fang.Flush();teeth[k]=fang.obj;
            }
            // Fixed rest-coordinate weights attach skin to *individual* exposed
            // particles as well as the gross squash and lean. No re-binding on drag.
            for(int j=0;j<=Rows;j++)for(int i=0;i<=Radial;i++){
                float theta=i*2*PI/Radial,h=j/(float)Rows;
                Vector3 u=new(Sin(theta),Lerp(-1f,.86f,h),-Cos(theta));
                float sum=0;int ix=(j*(Radial+1)+i)*32;
                for(int b=0;b<32;b++){
                    float w=Exp(-2.1f*(u-rest[b]).sqrMagnitude);
                    blend[ix+b]=w;sum+=w;
                }
                for(int b=0;b<32;b++)blend[ix+b]/=sum;
            }
            Crown();
        }
        void Crown(){
            for(int j=0;j<=64;j++)for(int i=0;i<=112;i++){
                float t=j/64f,b=PI*(t-.5f)*.9998f;
                float a=(i/112f-.5f)*2*PI;
                float u=Sin(a),f=Cos(a),r=Cos(b);
                float y=.606f*Sin(b)+.055f;
                float x=.836f*u*r*(1-.18f*y);
                float ax=Abs(x);
                float socketY=.095f+.44f*(ax-.36f);
                float orbit=Exp(-Pow((ax-.37f)*4.2f,2)-Pow((y-socketY)*7,2));
                float brow=Exp(-Pow((y-socketY-.15f)*8,2))*Exp(-Pow((ax-.37f)*3,2));
                float crest=Exp(-ax*11)*Exp(-Pow((y-.16f)*3.2f,2));
                float side=Exp(-Pow((y-.015f)*5,2))*Pow(Abs(u),6);
                x*=1+.064f*side;
                float z=-.713f*r*f+.035f+.14f*y;
                z+=Max(0,f)*(.058f*orbit-.118f*brow-.159f*crest);
                cranium.verts[j*113+i]=new(x,y,z);
            }
            cranium.Flush();
        }
        static float S(float a,float b,float v)=>SmoothStep(0,1,InverseLerp(a,b,v));
        public void Pose(Cloud core,float age,float t,float chew,float yaw,float look,float blink) {
            var c=core.Center;var r=core.Radii;
            float breath=Sin(t*2.18f)*.018f;
            float lift=age<1?1.105f:age==1?1.414f:1.59f;
            Vector3 upper=default,lower=default;
            var half=Vector3.Max(Vector3.one*.12f,r-Vector3.one*.212f);
            for(int i=0;i<32;i++){
                var d=core.Points[i]-c-Vector3.Scale(half,rest[i]);residual[i]=d;
                if(i>=28)upper+=d*.25f;
                if(i<4)lower+=d*.25f;
            }
            float lean=Clamp((upper.x-lower.x)*.6f,-.29f,.29f);
            float strain=Clamp(r.y/.836f,.58f,1.8f);
            float widen=Clamp(r.x/.836f,.6f,1.6f);
            Foot=new Vector3(c.x*.42f+lower.x*.16f,Max(0,c.y-r.y)*.65f,c.z*.55f);
            Head=new Vector3(c.x+.51f*lean+(age==2?.112f:.182f)+Sin(t*1.19f)*.026f,
                Max(.72f,lift+(c.y-.84f)*.88f+.24f*(strain-1)+breath-.068f*chew),c.z-.072f-.093f*chew);
            Scale=new Vector3(1+.47f*(widen-1)-.19f*(strain-1)-breath+.035f*chew,
                1+.49f*(strain-1)-.18f*(widen-1)+breath-.047f*chew,1-.18f*(strain+widen-2));
            Rotation=Quaternion.Euler(-3-7*chew+1.8f*Sin(t*1.59f),yaw-27-4*look+2*Sin(t*1.1f),
                -lean*48+Sin(t*1.23f)*2-4*chew-4.8f);
            skull.SetLocalPositionAndRotation(Head,Rotation);skull.localScale=Scale;
            mask.SetVector("_Gaze",new Vector4(look,blink,chew,t));
            RenderNeck(t,age,widen);
        }
        void RenderNeck(float t,float age,float wide){
            float growth=age*.5f;
            for(int j=0;j<=Rows;j++){
                float h=(float)j/Rows, pool=S(0,.32f,h), high=S(.27f,1,h);
                float y=.008f+.102f*pool+(Head.y-Foot.y-.11f)*Pow(high,1.15f);
                float rising=S(.15f,.86f,h);
                Vector3 core=Vector3.Lerp(Foot,Head,high);
                core.y=Foot.y+y;
                core.x-=(.322f+.19f*growth)*Sin(PI*high);
                core.z+=.11f+.075f*Sin(PI*high);
                float radius= .42f-.075f*growth+.131f*Cos(PI*2*high)+.12f*high;
                float rim=1.09f+.21f*growth+.16f*(wide-1);
                float baseWidth=Lerp(rim-.04f,rim,S(0,.045f,h))-(rim-radius)*S(.045f,.46f,h);
                radius=Lerp(baseWidth,radius,S(.26f,.50f,h));
                for(int i=0;i<=Radial;i++){
                    int index=j*(Radial+1)+i;
                    float a=i*2*PI/Radial,n=a+.79f*high;
                    float ripple=.118f*Sin(n*5+t*.54f)+.078f*Sin(n*8-t*.43f)+.064f*Sin(n*3+1);
                    float g=(1-.72f*rising);
                    float width=radius*(1+ripple*g)+.028f*Sin(9*a+high*5+t*.41f)+.029f*Sin(12*a+7*h-3*Sin(a*3+t*.34f))*(1-rising)+.022f*Sin(a*4-high*8)+.019f*Sin(a*6+high*10);
                    Vector3 offset=default;
                    for(int k=0;k<32;k++)offset+=residual[k]*blend[index*32+k];
                    Vector3 d=new(Sin(a)*width*(1+(wide-1)*.4f),ripple*.155f*Sin(PI*h),-Cos(a)*width*.9f);
                    d.x+=offset.x*.55f;d.z+=offset.z*.55f;d.y+=offset.y*.46f*pool;
                    neck.verts[index]=new Vector3(core.x+d.x,Max(.006f,core.y+d.y),core.z+d.z);
                }
            }
            neck.Flush();
        }


        // Keep the feeding petals distinct through the last portion of the mouth.
        static float Gap(float f,float opening)=>.003f+opening*(.154f*Pow(Max(.0001f,Sin(PI*f)),.78f)+.129f*f*f);
        static float Depth(float f)=>-.757f-.108f*Sin(PI*f)-.114f*f;
        public void Jaw(float open){
            for(int j=0;j<=22;j++){
                float f=j/22f;
                for(int i=0;i<=16;i++){
                    float x=i/8f-1;
                    throat.verts[j*17+i]=new(x*(Gap(f,open)+.006f)*(1-S(.925f,1,f)),.052f-.787f*f+.116f*f*f*f*S(.08f,.52f,open)*(1-.34f*x*x),
                        Depth(f)+.013f+.076f*(1-x*x)*open);
                }
            }
            throat.Flush();
            for(int k=0;k<2;k++){
                int s=k*2-1;
                var plate=lobes[k];
                for(int j=0;j<=28;j++){
                    float f=j/28f;
                    float mid=Sin(f*PI);
                    float gap=Gap(f,open);
                    float w=(.73f+.27f*mid)*Pow(Max(.00006f,1-f),.94f);
                    for(int i=0;i<=28;i++){
                        float u=i/28f;
                        float bend=Sin(u*PI);
                        float x=gap*(1-u*.21f)+u*w+.003f*bend;
                        float y=.052f-.787f*f-.019f*open*f+(.057f*u-.156f*bend)*(1-f)-.063f*u*mid+
                            .062f*Sin(2*PI*u)*mid;
                        float z=Depth(f)-.025f*Sin(PI*f)+(.438f*u*u+.201f*Pow(u,6))*(1-f)+.28f*u*u*mid-
                            .067f*bend*mid+.222f*Pow(1-f,5)*S(0,.38f,u)+.066f*f*u;
                        plate.verts[j*29+i]=new(s*x,y,z);
                    }
                }
                plate.Flush();
                for(int j=0;j<9;j++){
                    float f=.141f+j*.087f+.021f*k;
                    float length=Min(Gap(f,open)*.74f,(.039f+.054f*Sin(f*PI))*(j%3==1?1:.79f));
                    var tooth=teeth[k*9+j];
                    if(tooth.gameObject.activeSelf!=(open>.095f))tooth.gameObject.SetActive(open>.095f);
                    if(open<=.095f)continue;
                    tooth.localPosition=new(s*(Gap(f,open)+.002f),.052f-.787f*f,Depth(f)+.007f);
                    tooth.localScale=new(-s*length,length*1.23f,length*.84f);
                }
            }
        }

        public void Dispose(){
            foreach(var item in meshes) Object.Destroy(item);
            foreach(var item in materials) Object.Destroy(item);
        }
    }
}
