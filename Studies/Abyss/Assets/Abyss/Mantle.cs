using UnityEngine;
using static UnityEngine.Mathf;

namespace AlienPet.Abyss
{
    // All thirty-two sources are sampled from simulation. Even the region carrying
    // the eyes and the jaw is part of the same implicit skin as the foot.
    internal sealed class Mantle
    {
        readonly LiquidField field;
        readonly Material ink, skin;
        readonly Transform mark;
        readonly Vector3[] sizes=new Vector3[32];
        readonly bool[] used=new bool[32];
        readonly float[] nearest=new float[32];
        readonly int[] neighbour=new int[32];
        public LiquidArm Arm {get;}
        public Vector3 Head {get;private set;}
        public Vector3 Scale {get;private set;}
        public Vector3 Foot {get;private set;}
        public Quaternion Rotation {get;private set;}
        public Vector3 Mouth {get;private set;}
        public float Flatten {get;private set;}
        public int Components=>field.Components;
        public int VertexCount=>field.VertexCount;
        public int SourceCount=>field.SourceCount;
        public Vector3 Low=>field.Low;
        public Vector3 High=>field.High;
        public Mantle(Transform root,Shader shell){
            ink=new Material(shell){name="Living ink"};
            skin=new Material(shell){name="Abyssal glass"};
            skin.SetFloat("_Kind",1);
            field=new LiquidField(root,skin);
            Arm=new LiquidArm(root,ink);
            // A small temporary imprint on the glass is separate from the body.
            mark=GameObject.CreatePrimitive(PrimitiveType.Sphere).transform;
            mark.name="Ink print";
            mark.SetParent(root,false);
            mark.GetComponent<Collider>().enabled=false;
            Object.Destroy(mark.GetComponent<Collider>());
            mark.GetComponent<MeshRenderer>().sharedMaterial=ink;
            mark.gameObject.SetActive(false);
        }
        public void InkPrint(Vector3 contact,float size){
            bool visible=size>.001f;
            if(mark.gameObject.activeSelf!=visible)mark.gameObject.SetActive(visible);
            if(!visible)return;
            mark.position=contact;
            mark.localRotation=Quaternion.Euler(9,0,0);
            mark.localScale=new Vector3(2,1.95f,.31f)*size;
        }
        static Vector3 Pair(Vector3[] p,int i)=>(p[i]+p[i+1])*.5f;
        // Estimate the facial frame from the current cheek, brow and nose
        // particles. This is read-only and used by pigment, fins and the apple.
        void ReadFrame(AbyssCore core,float yaw){
            var p=core.Points;
            Foot=Vector3.zero;
            for(int i=0;i<10;i++)Foot+=p[i]*.10f;
            Foot=new Vector3(Foot.x,Max(0,Foot.y-.107f),Foot.z-.08f);
            Vector3 right=((p[17]-p[16])+(p[23]-p[22])+(p[27]-p[26]))/2.066f;
            Vector3 forward=(Pair(p,20)-Pair(p,22))/.567f;
            Vector3 up=(Pair(p,18)-Pair(p,26)-forward*.249f)/.476f;
            Vector3 vertical=Vector3.Cross(forward,right);
            var normal=Quaternion.Euler(0,yaw-25,0);
            Rotation=vertical.sqrMagnitude>.0025f && vertical.y>.01f && forward.z>.03f
                ? Quaternion.RotateTowards(normal,Quaternion.LookRotation(forward,vertical),34f) : normal;
            float x=Clamp(right.magnitude,.65f,1.51f);
            float y=Clamp(Vector3.Dot(up,Rotation*Vector3.up),.255f,1.58f);
            float z=Clamp(forward.magnitude,.71f,1.42f);
            Flatten=core.Compression;
            Scale=new Vector3(x,Lerp(y,Min(.47f,y),Flatten),z);
            Head=(Pair(p,16)*2+Pair(p,18)+Pair(p,20)+Pair(p,22)+Pair(p,24))/6f
                -Rotation*Vector3.Scale(Scale,new Vector3(0,.11f,-.034f));
            Mouth=Vector3.Lerp(Pair(p,28),Pair(p,30),.44f)+Rotation*Vector3.back*.258f;
            var toFace=Matrix4x4.TRS(Head,Rotation,Scale).inverse;
            skin.SetMatrix("_ToFace",toFace);
            skin.SetVector("_JawCentre",toFace.MultiplyPoint3x4(Mouth));
        }
        // A narrow liquid bridge can be thinner than a grid cell during a
        // powerful pull. Only sample along actual overextended material bonds.
        void Bridge(AbyssCore core){
            var p=core.Points;
            for(int i=0;i<32;i++){used[i]=false;nearest[i]=float.MaxValue;}
            nearest[0]=0;
            for(int step=0;step<32;step++){
                int i=-1;float best=float.MaxValue;
                for(int k=0;k<32;k++)if(!used[k]&&nearest[k]<best){i=k;best=nearest[k];}
                if(i<0)break;
                used[i]=true;
                if(step>0 && best>1.00f){
                    int j=neighbour[i];
                    int slices=Clamp(CeilToInt(Vector3.Distance(p[i],p[j])/.22f),2,10);
                    float radius=Clamp(.44f/best,.228f,.395f);
                    for(int k=1;k<slices;k++){
                        float f=(float)k/slices;
                        var h=Vector3.Lerp(sizes[i],sizes[j],f);
                        var support=new Vector3(radius,Min(h.y,radius),radius);
                        field.Add(Vector3.Lerp(p[i],p[j],f),support,.85f*SmoothStep(0,1,InverseLerp(1f,1.19f,best)),Vector2.Lerp(Anatomy.Pigment(i),Anatomy.Pigment(j),f));
                    }
                }
                for(int k=0;k<32;k++){
                    if(used[k]||!core.IsLinked(i,k))continue;
                    Vector3 s=.5f*(sizes[i]+sizes[k]),d=p[i]-p[k];
                    float cost=new Vector3(d.x/s.x,d.y/s.y,d.z/s.z).magnitude;
                    if(cost<nearest[k]){neighbour[k]=i;nearest[k]=cost;}
                }
            }
        }
        public void Pose(AbyssCore core,float age,float t,float chew,float yaw,float look,float blink){
            ReadFrame(core,yaw);
            field.Begin();
            for(int i=0;i<32;i++){
                Vector3 p=core.Points[i];
                Vector3 size=Anatomy.Size(i,age);
                // An incompressible kernel widens as it reaches the tabletop.
                float flat=i<10?0:Flatten*SmoothStep(0,1,InverseLerp(.69f,.10f,p.y));
                float scale=1-.61f*flat;
                float width=1/Sqrt(scale);
                size=Vector3.Scale(size,new Vector3(width,scale,width));
                sizes[i]=size;
                field.Add(p,size,1,Anatomy.Pigment(i));
            }
            Bridge(core);
            // A meniscus between each pair of feeding lobes. Its position and
            // depth follow their actual separation, fading as the head flattens.
            float furrow=(1-Flatten)*(.57f+.22f*chew);
            for(int i=28;i<32;i+=2){
                var centre=Pair(core.Points,i)+Rotation*Vector3.back*(i==28?.324f:.253f);
                field.Add(centre,new Vector3(.204f,.276f,.209f),-furrow*Clamp01((core.Points[i+1]-core.Points[i]).magnitude*3.8f),Vector2.one);
            }
            field.Build();
            skin.SetVector("_Gaze",new Vector4(look,blink,chew,t));
            skin.SetFloat("_Flatten",Flatten);
        }
        public void Jaw(float open)=>skin.SetFloat("_Opening",open);
        public void Dispose(){
            Arm.Dispose();field.Dispose();
            Object.Destroy(ink);Object.Destroy(skin);
            Object.Destroy(mark.gameObject);
        }
    }
}
