using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;

namespace AlienPet.Abyss
{
    // The body already supplies a damped acceleration response. Carry it
    // through three successive sections of soft tissue without adding energy.
    // These are the exact low-pass cascade steps for a constant input over dt.
    internal struct AppendageWave
    {
        Vector2 baseBend,midBend,tipBend;

        public void Step(Vector3 inertia,float dt,float rate){
            if(dt<=0)return;
            if(inertia.z<=0||dt>.12f){this=default;return;}
            Vector2 target=new(inertia.x,inertia.y);
            float h=rate*dt, decay=Exp(-h);
            var a=baseBend-target;
            var b=midBend-target;
            tipBend=target+decay*(tipBend-target+h*(b+.5f*h*a));
            midBend=target+decay*(b+h*a);
            baseBend=target+decay*a;
        }

        public Vector2 Along(float t){
            float s=1-t;
            return s*s*baseBend+2*s*t*midBend+t*t*tipBend;
        }
    }

    // Pairs emerge from the ink skirt. Crown supplies the common fold and
    // Slime clearance transform. No physical sites or contacts live here.
    internal sealed class InkArms
    {
        // The leading pair curls out and up. The next two pairs crawl on
        // the glass at different depths. The last pair fans out behind.
        const int Knots=9, Rows=(Knots-1)*3, Sides=8, Cups=4, Lip=7, MaxArms=8;
        static readonly Vector3[,] paths={
            {new(.01f,.45f,.06f),new(.47f,.58f,-.15f),new(.89f,.42f,-.69f),
             new(1.32f,.29f,-.87f),new(1.64f,.41f,-.89f),new(1.72f,.70f,-.88f),
             new(1.49f,.95f,-.83f),new(1.26f,.82f,-.90f),new(1.37f,.59f,-.99f)},
            {new(.015f,.26f,.02f),new(.27f,.318f,-.28f),new(.48f,.29f,-.60f),
             new(.60f,.20f,-.99f),new(.78f,.145f,-1.22f),new(1.01f,.13f,-1.27f),
             new(1.18f,.22f,-1.23f),new(1.23f,.37f,-1.16f),new(1.13f,.52f,-1.13f)},
            {new(.01f,.225f,.04f),new(.10f,.24f,-.37f),new(.145f,.19f,-.80f),
             new(.20f,.15f,-1.06f),new(.32f,.138f,-1.26f),new(.49f,.104f,-1.43f),
             new(.64f,.11f,-1.45f),new(.72f,.21f,-1.42f),new(.65f,.33f,-1.41f)},
            {new(.04f,.46f,.02f),new(.44f,.66f,.09f),new(.75f,.84f,.06f),
             new(.96f,1.09f,-.05f),new(1.12f,1.39f,-.14f),new(1.45f,1.52f,-.26f),
             new(1.71f,1.42f,-.31f),new(1.73f,1.22f,-.32f),new(1.58f,1.16f,-.38f)}
        };
        const int Tube=(Rows+1)*Sides, Stride=Tube+Cups*Lip*2;
        const int Indices=(Rows*Sides+Cups*Lip)*6;
        readonly Vector3[] vertices=new Vector3[MaxArms*Stride], normals=new Vector3[MaxArms*Stride];
        readonly Vector2[] circle=new Vector2[Sides], lip=new Vector2[Lip];
        readonly int[] triangles=new int[MaxArms*Indices];
        readonly Vector3[] knots=new Vector3[Knots], spine=new Vector3[Rows+1];
        readonly Mesh mesh;
        readonly GameObject root;
        readonly Material ink;
        int rank, count;
        Color pigment;
        Vector3 follow;
        public Vector3 PetInertia;
        AppendageWave trailing;

        public InkArms(Transform parent,Shader ornaments){
            root=new GameObject("Ink skirt",typeof(MeshFilter),typeof(MeshRenderer));
            root.transform.SetParent(parent,false);
            root.layer=parent.gameObject.layer;
            ink=new Material(ornaments){name="Octopus • glossy ink",renderQueue=2014};
            ink.SetFloat("_LabPet",1);
            ink.SetFloat("_Kind",4);
            mesh=new Mesh{name="Spiral arms and suckers"};
            mesh.MarkDynamic();
            root.GetComponent<MeshFilter>().sharedMesh=mesh;
            var view=root.GetComponent<MeshRenderer>();
            view.sharedMaterial=ink;
            view.shadowCastingMode=ShadowCastingMode.Off;
            view.receiveShadows=false;
            for(int j=0;j<Sides;j++)circle[j]=new Vector2(Cos(2*PI*j/Sides),Sin(2*PI*j/Sides));
            for(int j=0;j<Lip;j++)lip[j]=new Vector2(Cos(2*PI*j/Lip),Sin(2*PI*j/Lip));
            var uv=new Vector2[vertices.Length];
            int cursor=0;
            void Quad(int a,int b,int stride){
                triangles[cursor++]=a;triangles[cursor++]=b;triangles[cursor++]=a+stride;
                triangles[cursor++]=b;triangles[cursor++]=b+stride;triangles[cursor++]=a+stride;
            }
            for(int arm=0;arm<MaxArms;arm++){
                int first=arm*Stride;
                for(int r=0;r<=Rows;r++)for(int j=0;j<Sides;j++){
                    int k=first+r*Sides+j;
                    uv[k]=new Vector2(.66f*r/Rows,.18f+.64f*Abs(circle[j].x));
                    if(r<Rows)Quad(k,k-j+(j+1)%Sides,Sides);
                }
                // A raised pearl lip around a recess. The original wet tube
                // is visible through the centre, even with the camera tilted.
                for(int c=0;c<Cups;c++)for(int j=0;j<Lip;j++){
                    int k=first+Tube+2*c*Lip+j;
                    uv[k]=new Vector2(.76f,.11f);
                    uv[k+Lip]=new Vector2(.99f,.01f);
                    Quad(k,k-j+(j+1)%Lip,Lip);
                }
            }
            mesh.vertices=vertices;mesh.normals=normals;mesh.uv=uv;
            mesh.bounds=new Bounds(new Vector3(0,1,0),new Vector3(4.4f,3.7f,4.6f));
            root.SetActive(false);
        }

        public void Configure(BodyPlan plan){
            rank=plan==null?0:plan.organs.Arms;
            count=rank==0?0:Min(MaxArms,2*(rank+1));
            follow=default;
            trailing=default;
            root.SetActive(count>0);
            if(count==0)return;
            mesh.SetIndices(triangles,0,count*Indices,MeshTopology.Triangles,0,false);
            pigment=plan.tint;
            ink.SetFloat("_Age",plan.dna.Stage);
            ink.SetVector("_Tint",pigment);
            ink.SetVector("_Vein",plan.vein);
        }

        public void Draw(BodyPlan plan,Vector3 head,Quaternion rotation,float fan,float time,float dt,Vector4 gesture,Color color){
            if(count==0)return;
            if(color!=pigment){
                pigment=color;
                ink.SetVector("_Tint",color);
            }
            Lineage d=plan.dna;
            // Move the base with the neck and delay the curling tips. The
            // delayed wave is a pose filter, independent of the solver.
            Vector3 impulse=gesture;
            follow=Vector3.Lerp(follow,impulse,1-Exp(-12*dt));
            float lean=Clamp(head.x*.26f+(rotation*Vector3.up).x*.18f,-.19f,.19f);
            float tall=InverseLerp(1,2,head.y);
            float pitch=.75f+.25f*fan;
            // The young skirt keeps its roots on the floor while the curl
            // lengthens. One pair leads the display in the adult silhouette.
            float age=plan.organs.ReachPercent*.01f;
            trailing.Step(PetInertia,dt,Lerp(39,26,age));
            int leading=(d.Mark+2*d.Crest+d.Tail)%3;
            float growth=(.83f+.052f*rank+d.Spread*.0019f)*(.49f+.51f*age);
            float reach=.68f+.18f*rank+.011f*d.Bend+.18f*tall;
            float display=age*age*(plan.organs.Gills>0?.57f:1);
            float depth=.56f+.44f*age;
            for(int arm=0;arm<count;arm++){
                int pair=arm/2, sign=1-2*(arm%2);
                bool outer=pair==0||pair==3;
                // Grounded pairs have a shorter free end than the high hooks.
                float flex=(outer?.23f:.13f)*age*fan;
                float width=growth*fan*(1+sign*d.Side*.003f);
                float phase=time*(1.89f+.13f*pair+.072f*d.Tail)+d.Mark+arm*2.16f;
                float curl=Sin(phase+.65f);
                float side=1+sign*(d.Side*.018f+.12f*follow.y);
                float radius=pair switch{0=>.241f,1=>.201f,2=>.164f,_=>.172f};
                radius*=pitch*(.94f+.024f*d.Frame+.022f*rank)*(.56f+.44f*age);
                // Two high spirals, a tall back curl, or a single raised hook.
                // Open the negative space between the two pairs at full reach.
                float high=leading==0?.42f:leading==1?-.22f:sign==(d.Side<0?-1:1)?.53f:-.20f;
                float up=(pair==0?reach-.89f:.16f)*side+display*(pair==0?high:.57f-.69f*high);
                for(int j=0;j<Knots;j++){
                    float t=j/(Knots-1f), tip=t*t;
                    var p=paths[pair,j];
                    float wave=Sin(phase-5.3f*t);
                    float flare=gesture.z+(follow.z-gesture.z)*t;
                    float sway=Sin(phase*.67f-2*t);
                    p.x+=tip*(.090f*wave+.056f*flare+.032f*sign*follow.y);
                    p.x=p.x*sign*width+lean*(1-t)*(.66f+.34f*tall);
                    var lag=trailing.Along(outer?t:.77f*t)*(tip*flex);
                    p.x+=lag.x;
                    p.y+=lag.y*(outer?1:.55f);
                    float excess=Max(0,Abs(p.x)-1.57f);
                    p.x-=Sign(p.x)*(excess-excess/(1+3.6f*excess));
                    if(outer){
                        // Lift the whole hook rather than only the point.
                        // This keeps the turning radius open on a high flare.
                        float hook=SmoothStep(0,1,InverseLerp(.33f,.69f,t));
                        p.y+=hook*(up+.15f*curl+.24f*flare+.076f*follow.x);
                        p.y=Max(.10f,p.y+t*.061f*wave)*(.44f+.56f*age);
                        p.z-=Min(1,t*2)*(.13f*(1-tall)+.074f*sway);
                    }else{
                        p.y+=tip*(.12f*curl+.09f*flare)+.046f*t*wave;
                        p.z+=t*(.086f*sway-.095f*flare);
                    }
                    p.y*=pitch;
                    p.z*=depth;
                    knots[j]=p;
                }
                Sweep(arm,radius);
            }
            mesh.SetVertices(vertices,0,vertices.Length,MeshUpdateFlags.DontRecalculateBounds);
            mesh.SetNormals(normals,0,normals.Length,MeshUpdateFlags.DontRecalculateBounds);
        }

        void Sweep(int arm,float baseRadius){
            // Interpolate a smooth centreline through the moving bends.
            for(int i=0;i<Knots-1;i++){
                Vector3 a=knots[i], b=knots[i+1];
                var m=i==0?b-a:(b-knots[i-1])*.5f;
                var n=i==Knots-2?b-a:(knots[i+2]-a)*.5f;
                for(int j=0;j<3;j++){
                    float t=j/3f;
                    spine[3*i+j]=a+t*(m+t*(3*(b-a)-2*m-n+t*(2*(a-b)+m+n)));
                }
            }
            spine[Rows]=knots[Knots-1];
            int first=arm*Stride;
            for(int r=0;r<=Rows;r++){
                float t=r/(float)Rows;
                float rad=baseRadius*(1-t)*(1+.57f*t);
                Vector3 p=spine[r];
                p.y=Max(p.y,rad+.012f);
                var axis=(spine[Min(Rows,r+1)]-spine[Max(0,r-1)]).normalized;
                var up=new Vector3(-axis.y,axis.x,0).normalized;
                var front=Vector3.Cross(up,axis);
                for(int j=0;j<Sides;j++){
                    int k=first+r*Sides+j;
                    var normal=up*circle[j].x+front*circle[j].y;
                    vertices[k]=p+normal*rad;
                    normals[k]=normal;
                }
                if(r>=9 && r<=18 && r%3==0){
                    int i=first+Tube+2*Lip*(r/3-3);
                    for(int j=0;j<Lip;j++){
                        Vector3 rim=up*lip[j].x+axis*lip[j].y;
                        vertices[i+j]=p+rad*(.90f*front+.55f*rim);
                        normals[i+j]=.8f*rim+.6f*front;
                        vertices[i+j+Lip]=p+rad*(1.13f*front+.265f*rim);
                        normals[i+j+Lip]=front;
                    }
                }
            }
        }
        public void Dispose(){
            Object.Destroy(mesh);
            Object.Destroy(ink);
            Object.Destroy(root);
        }
    }
}
