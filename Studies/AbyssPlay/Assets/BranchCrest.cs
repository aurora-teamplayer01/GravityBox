using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;

namespace AlienPet.Abyss
{
    // All coordinates are local to the crown. The parent scales and folds the
    // gills and antlers with the same drop as the rest of the animal.
    internal sealed class BranchCrest
    {
        const int BeamSteps=13, TineSteps=6, LeafSteps=14;
        readonly Sweep antlers,gills;
        int rack,fanCount;
        Vector3 response;
        Color prior;
        public Vector3 PetInertia;
        AppendageWave trailing;

        public BranchCrest(Transform parent,Shader ornaments){
            antlers=new Sweep(parent,ornaments,"Antlers",2*(BeamSteps+1+4*(TineSteps+1)),false);
            gills=new Sweep(parent,ornaments,"Cheek fans",8*(LeafSteps+1),true);
        }

        public void Configure(BodyPlan plan){
            rack=plan?.organs.Antlers??0;
            fanCount=plan?.organs.Gills??0;
            antlers.Enable(rack>0);
            gills.Enable(fanCount>0);
            prior=Color.clear;
            response=default;
            trailing=default;
        }

        public void Draw(BodyPlan plan,Vector3 head,Quaternion rotation,float fan,float time,float dt,Vector4 gesture,Color color){
            if(rack==0 && fanCount==0)return;
            if(prior!=color){
                prior=color;
                // Dark keratin with pearl tips. Soft tissue follows the
                // inherited vein colour and stays distinct from the ink.
                antlers.Palette(Color.Lerp(color,new Color(1,.66f,.28f),.56f),new Color(1,.85f,.61f));
                var contrast=plan.dna.Main switch {
                    0=>new Color(.15f,.96f,.84f),1=>new Color(1,.46f,.20f),
                    2=>new Color(1,.26f,.57f),_=>new Color(.22f,.66f,1)
                };
                gills.Palette(Color.Lerp(contrast,color,.21f),Color.Lerp(contrast,plan.vein,.26f));
            }
            response=Vector3.Lerp(response,gesture,1-Exp(-17*dt));
            trailing.Step(PetInertia,dt,36);
            antlers.Begin();
            gills.Begin();
            var cant=Quaternion.Slerp(Quaternion.identity,rotation,.52f);
            float phase=time*(2.42f+.067f*plan.dna.Frame)+.83f*plan.dna.Mark;
            for(int sign=-1;sign<=1;sign+=2){
                float pulse=Sin(phase+.28f*sign);
                if(rack>0)Stag(plan,head,cant,sign,fan,pulse);
                if(fanCount>0)Feathers(plan,head,cant,sign,fan,pulse);
            }
            if(rack>0)antlers.Upload();
            if(fanCount>0)gills.Upload();
        }

        // Each tine starts on the moving beam, with an independent radius
        // and arc. Extra forks grow on the brow and outside of a mature rack.
        void Stag(BodyPlan p,Vector3 head,Quaternion cant,int sign,float fan,float pulse){
            var d=p.dna;
            bool bulky=p.organs.Build is 0 or 3 or 5 or 6 or 9;
            var basePoint=head+cant*new Vector3(.28f*sign*p.face.x,.23f*p.face.y,bulky?-.26f:.025f);
            // Each family keeps the same beam profile from its first bud.
            // Grow a tall lyre, a wide fork or a swept stag coronet.
            int profile=(d.Mark+2*d.Antenna+d.Frame)%3;
            float age=p.organs.ReachPercent*.01f;
            float spread=profile==0?.76f:profile==1?1.17f:1;
            float arch=profile==0?1.12f:profile==1?.83f:1;
            float flare=.11f*response.z+.08f*response.x+.035f*pulse;
            float span=(.99f+.19f*rack+.008f*d.Spread+flare)*fan*spread*(.18f+.82f*age);
            float length=(1.18f+.31f*rack+.06f*d.Crest-.17f*flare+(bulky?.42f:0))*
                (.72f+.28f*fan)*(.21f+.79f*age)*arch;
            float room=(d.Stage>=6?3.89f:3.47f)-basePoint.y;
            length=Min(length,Max(.84f,room));
            float width=(.123f+.029f*rack)*(.96f+.047f*d.Frame)*fan*(bulky?1.16f:1)*(.55f+.45f*age);
            float curve=.05f*d.Antenna+.004f*d.Bend;
            float sway=sign*(.05f*response.y+.005f*d.Side)*age;
            // Rotate the hard rack at its socket, keeping the forks rigid.
            var bend=trailing.Along(0);
            float pivot=age*fan*(.032f*bend.x-.021f*sign*bend.y);
            Vector3 Point(float x,float y,float z){
                var pos=basePoint+cant*new Vector3(sign*(x*span+sway*y),y*length,z*length);
                pos.x+=pivot*y*length;
                pos.y-=pivot*sign*(x*span+sway*y);
                pos.x-=head.x*Min(1,x)*.58f*age;
                pos.x=Limit(pos.x,1.76f,.19f);
                pos.y=Limit(pos.y,d.Stage>=6?3.72f:3.27f,.24f);
                return pos;
            }
            float point=profile==0?.40f:profile==1?.96f:.71f;
            var beam=new Arc(basePoint,Point(.17f,.51f,-.019f),Point(profile==0?1.17f:.96f,.36f,-.02f),
                Point(point+.64f*curve,1,.03f+.018f*d.Mantle));
            antlers.Add(beam,BeamSteps,width);
            if(d.Stage==2)return;
            // Inner fork and forward-facing brow tine.
            var a=beam.At(.33f);
            antlers.Add(new Arc(a,a+cant*new Vector3(.10f*sign,.16f,-.04f),
                Point(.13f,.62f,-.09f),Point(.10f+.65f*curve,.73f+.035f*d.Crest,-.08f)),TineSteps,width*.73f);
            if(d.Stage==3)return;
            var b=beam.At(.57f);
            antlers.Add(new Arc(b,Point(.70f,.53f,.03f),Point(.97f,.52f,0),
                Point(profile==1?.98f:1.12f,.68f+.09f*d.Curve,-.07f)),TineSteps,width*.64f);
            if(rack>1){
                var c=beam.At(.64f);
                antlers.Add(new Arc(c,Point(.61f,.64f,.12f),Point(.42f,.70f,.095f),
                    Point((profile==0?.83f:.46f)+.40f*curve,.88f+.025f*d.Edge,.04f)),TineSteps,width*.62f);
            }
            if(rack>2){
                var e=beam.At(.41f);
                antlers.Add(new Arc(e,Point(.55f,.34f,-.08f),Point(.83f,.31f,-.14f),
                    Point(d.Stage==9?1.19f:.91f,.44f+.003f*d.Bend,-.17f)),TineSteps,width*.68f);
            }
        }

        // External gills open from cheek to tip as COghe breathes. A different
        // depth and bend per frond lets the blades separate during a head turn.
        void Feathers(BodyPlan p,Vector3 head,Quaternion cant,int sign,float fan,float pulse){
            var d=p.dna;
            float breathe=.11f*pulse+.21f*response.z+.16f*response.x-.10f*sign*response.y;
            float age=p.organs.ReachPercent*.01f;
            // Short lower fans give a glider an upward sweep. Long lower
            // blades and short upper ones frame the neck like a veil.
            int profile=(d.Mark+d.Tail+d.Mantle)%3;
            float bias=(profile-1)*age;
            float spread=(.41f+fanCount*.155f+.022f*d.Mantle)*(1+breathe)*fan*(.19f+.88f*age);
            float arch=.105f+.033f*d.Tail+.096f*breathe;
            float tilt=.10f*(d.Frame-1.5f)+bias*.43f;
            for(int j=0;j<=fanCount;j++){
                float angle=1-2*j/(float)fanCount;
                float height=angle*spread;
                float reach=(1.14f+.15f*fanCount+.006f*d.Spread+.047f*d.Edge-.16f*Abs(angle)
                    +.10f*breathe+.28f*bias*angle)*fan*(.35f+.65f*age);
                var start=head+cant*new Vector3(sign*.34f*p.face.x,(-.10f+.125f*angle)*p.face.y,-.17f);
                // A gill deflects across its blade more readily than it
                // stretches lengthwise. The lower lobes trail the upper ones.
                var axis=new Vector2(sign*reach,height+tilt).normalized;
                float flex=.21f*age*fan*(1-.2f*angle);
                Vector3 Point(float t,float y,float z){
                    var pos=start+cant*new Vector3(sign*reach*t,y,z-.13f*t*response.z);
                    float u=Min(t,1);
                    var lag=trailing.Along(u*(.86f-.14f*angle));
                    var bend=(lag-.72f*Vector2.Dot(lag,axis)*axis)*(flex*u*u);
                    pos.x+=bend.x;
                    pos.y+=bend.y;
                    pos.x-=head.x*t*.60f*age;
                    pos.x=Limit(pos.x,1.73f,.19f);
                    pos.y=Max(.16f,Limit(pos.y,3.53f,.25f));
                    return pos;
                }
                float back=.075f*pulse+.06f*angle-.05f*d.Cheek;
                var arc=new Arc(start,Point(.40f,.57f*height-arch,-.20f),
                    Point(.92f,.63f*height+tilt-arch,-.32f+back),
                    Point(.95f+.03f*d.Curve,height+.14f+tilt+.17f*breathe,back-.17f));
                float width=(.164f+.011f*d.Edge+.009f*fanCount)*(1+.46f*breathe)*fan*(.47f+.53f*age);
                gills.Add(arc,LeafSteps,width);
            }
        }

        static float Limit(float x,float edge,float range){
            float beyond=Abs(x)-edge;
            return beyond<=0?x:Sign(x)*(edge+beyond/(1+beyond/range));
        }

        public void Dispose(){antlers.Dispose();gills.Dispose();}

        readonly struct Arc
        {
            readonly Vector3 start,a,b,c;
            public Arc(Vector3 from,Vector3 p,Vector3 q,Vector3 to){
                start=from;
                a=3*(p-from);
                b=3*(q-p)-a;
                c=to-start-a-b;
            }
            public Vector3 At(float t)=>start+t*(a+t*(b+t*c));
            public Vector3 Tangent(float t)=>a+t*(2*b+3*t*c);
        }

        // A single reusable batch per tissue. At most ten tapering branches
        // and eight feathered lobes. Only the active vertices change each frame.
        sealed class Sweep
        {
            const int Sides=8;
            const MeshUpdateFlags KeepBounds=MeshUpdateFlags.DontRecalculateBounds;
            readonly GameObject node;
            readonly Material ink;
            readonly Mesh mesh;
            readonly Vector2[] circle=new Vector2[Sides],radial=new Vector2[Sides],uv;
            readonly Vector3[] positions,normals;
            readonly int[] indices;
            readonly bool leaf;
            int next,index;
            bool topology;

            public Sweep(Transform parent,Shader shader,string label,int rings,bool soft){
                leaf=soft;
                int capacity=rings*Sides;
                positions=new Vector3[capacity];
                normals=new Vector3[capacity];
                uv=new Vector2[capacity];
                indices=new int[capacity*6];
                float flat=leaf?.38f:.91f;
                for(int j=0;j<Sides;j++){
                    float x=Cos(2*PI*j/Sides),z=Sin(2*PI*j/Sides);
                    circle[j]=new Vector2(x,flat*z);
                    radial[j]=new Vector2(x*flat,z).normalized;
                }
                node=new GameObject(label,typeof(MeshFilter),typeof(MeshRenderer));
                node.transform.SetParent(parent,false);
                node.layer=parent.gameObject.layer;
                mesh=new Mesh{name=label};
                mesh.MarkDynamic();
                node.GetComponent<MeshFilter>().sharedMesh=mesh;
                ink=new Material(shader){name=label,renderQueue=2014};
                ink.SetFloat("_Kind",4);
                ink.SetFloat("_Rays",soft?1:5);
                var renderer=node.GetComponent<MeshRenderer>();
                renderer.sharedMaterial=ink;
                renderer.shadowCastingMode=ShadowCastingMode.Off;
                renderer.receiveShadows=false;
                node.SetActive(false);
            }
            public void Palette(Color tint,Color vein){
                ink.SetVector("_Tint",tint);
                ink.SetVector("_Vein",vein);
            }
            public void Enable(bool on){
                node.SetActive(on);
                topology=true;
            }
            public void Begin(){next=0;index=0;}
            public void Add(Arc curve,int steps,float width){
                for(int i=0;i<=steps;i++){
                    float t=i/(float)steps;
                    Vector3 center=curve.At(t);
                    Vector3 axis=curve.Tangent(t).normalized;
                    var edge=new Vector3(axis.y,-axis.x,0).normalized;
                    var front=Vector3.Cross(axis,edge);
                    float r;
                    if(leaf){
                        // Alternating lobules and a single bright rib.
                        float groove=i%2==0?1:.73f;
                        r=width*Sin(PI*(.12f+.88f*t))*groove;
                    }else{
                        r=width*Sqrt(1-t)*(1-.19f*t);
                    }
                    r=Max(.001f,r);
                    for(int j=0;j<Sides;j++){
                        Vector2 q=circle[j];
                        positions[next]=center+r*(edge*q.x+front*q.y);
                        normals[next]=edge*radial[j].x+front*radial[j].y;
                        if(topology){
                            uv[next]=new Vector2(t,q.x);
                            if(i>0){
                                int k=next-Sides,k1=j+1==Sides?k-Sides+1:k+1;
                                indices[index++]=k;indices[index++]=k1;indices[index++]=next;
                                indices[index++]=next;indices[index++]=k1;indices[index++]=k1+Sides;
                            }
                        }
                        next++;
                    }
                }
            }
            public void Upload(){
                if(topology)mesh.Clear(false);
                mesh.SetVertices(positions,0,next,KeepBounds);
                mesh.SetNormals(normals,0,next,KeepBounds);
                if(!topology)return;
                mesh.SetUVs(0,uv,0,next,KeepBounds);
                mesh.SetIndices(indices,0,index,MeshTopology.Triangles,0,false);
                mesh.bounds=new Bounds(new Vector3(0,2,0),new Vector3(6,6,8));
                topology=false;
            }
            public void Dispose(){
                Object.Destroy(mesh);
                Object.Destroy(ink);
                Object.Destroy(node);
            }
        }
    }
}
