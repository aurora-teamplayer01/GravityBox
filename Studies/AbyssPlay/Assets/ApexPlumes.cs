using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;

namespace AlienPet.Abyss
{
    // Each pair grows from the skull. Four free samples per side, one pinned
    // root. These secondary particles have inertia but cannot push the Slime.
    // Each profile describes a swept bone in the frontal plane (relative to
    // the skull), from root through two handles to its tip, on the right side.
    internal sealed class ApexPlumes
    {
        readonly struct Spine
        {
            public readonly Vector2 a,b,c,d;
            public readonly float radius, blade,depth;
            public Spine(float x,float y,float u,float v,float m,float n,float w,float h,
                float width,float flat=0,float z=.64f){
                a=new(x,y);b=new(u,v);c=new(m,n);d=new(w,h);radius=width;blade=flat;depth=z;
            }
            public Vector2 At(float t){
                float s=1-t;
                return (s*s*s)*a+(3*t*s*s)*b+(3*s*t*t)*c+(t*t*t)*d;
            }
        }
        // Ordered by body frame. The lab pet holds this frame through its
        // lineage. The original Abyss trial still uses the E7–E9 sequence.
        static readonly Spine[,] Styles={
            { // Knuckle walker • curled ram horns and cheek guards
              new(.34f,.26f,1.35f,.77f,1.63f,1.91f,.69f,2.55f,.34f,0,.08f),
              new(.36f,.28f,.12f,1.15f,.99f,1.64f,.12f,2.15f,.21f),
              new(.39f,.07f,1.42f,.34f,2.05f,.64f,2.26f,1.62f,.21f,.28f),
              new(.46f,-.20f,1.67f,-.45f,2.13f,-.48f,2.39f,.31f,.19f,.32f,-.02f) },
            { // Ray • swept scythes, trailing feelers
              new(.26f,.13f,1.64f,.43f,2.12f,.63f,2.38f,1.89f,.22f,1),
              new(.28f,.01f,1.53f,-.26f,2.39f,.16f,2.39f,.62f,.17f,.86f),
              new(.13f,.18f,.70f,.69f,.45f,1.14f,1.53f,1.68f,.16f,.99f),
              new(.33f,-.08f,1.99f,-.36f,1.08f,-1.42f,2.18f,-1.68f,.085f,.62f) },
            { // Seer • a budding lotus with a pair of dangling hooks
              new(.07f,.35f,.93f,1.13f,.29f,1.78f,.03f,2.21f,.24f,.95f),
              new(.24f,.22f,1.85f,.66f,1.02f,1.28f,1.74f,1.75f,.28f,1),
              new(.38f,0,1.24f,.08f,2.11f,.25f,2.24f,1.11f,.23f,1),
              new(.29f,-.08f,2.44f,.44f,2.64f,-1.69f,1.71f,-1.72f,.13f,.47f) },
            { // Bastion • two high buttresses, nested plates, lateral shields
              new(.18f,.23f,.72f,1.1f,.65f,2.36f,.12f,3.23f,.48f,.86f,1.63f),
              new(.34f,.14f,1.28f,1.01f,1.63f,1.94f,1.26f,2.39f,.51f,.90f,1.43f),
              new(.29f,0,1.41f,.06f,2.18f,.74f,2.14f,1.47f,.38f,.93f,.92f),
              new(.42f,-.03f,1.48f,-.48f,1.75f,-.25f,2.22f,.01f,.23f,.58f,.35f) },
            { // Stag • open antler forks
              new(.17f,.29f,.57f,.94f,1.39f,1.19f,.92f,2.53f,.16f,0,.19f),
              new(.26f,.29f,.74f,1.36f,1.86f,.81f,2.18f,1.97f,.13f,0,.22f),
              new(.16f,.27f,.27f,.98f,.73f,1.54f,.17f,2.01f,.13f,.03f),
              new(.32f,.12f,.95f,.04f,1.63f,.70f,2.31f,.31f,.16f,.89f) },
            { // Fiddler • high inner pincer and recurved outer claw
              new(.34f,.11f,1.06f,.77f,.31f,1.92f,1.09f,2.70f,.25f,.20f),
              new(.24f,.14f,1.56f,1.2f,2.73f,1.57f,1.73f,2.88f,.26f,.42f),
              new(.07f,.04f,.61f,.88f,.03f,1.63f,.16f,2.18f,.13f,.52f),
              new(.37f,-.13f,.97f,-.88f,2.47f,-.22f,2.44f,1.37f,.16f,.07f) },
            { // Rhino • forward tusks and swept back spikes
              new(.44f,-.17f,1.34f,-.78f,2.22f,.27f,1.65f,1.70f,.21f,.04f,-.39f),
              new(.23f,.24f,.82f,1.23f,.79f,1.68f,1.32f,2.49f,.33f,.45f),
              new(.10f,.24f,.51f,.89f,.28f,1.58f,.05f,2.26f,.18f),
              new(.33f,.16f,1.03f,.51f,1.66f,1.04f,2.26f,1.07f,.14f,.62f) },
            { // Moth • upper vanes, split trailing tails
              new(.17f,.05f,.57f,1.27f,1.28f,1.12f,1.73f,2.49f,.29f,1),
              new(.24f,.04f,1.82f,.51f,2.12f,1.23f,2.41f,1.71f,.22f,.97f),
              new(.23f,.01f,1.83f,-.20f,2.64f,-.83f,1.51f,-1.53f,.23f,.89f),
              new(.22f,.19f,.13f,.92f,.71f,1.23f,.05f,2.21f,.16f,.78f) },
            { // Swimmer • long tapering twin tails
              new(.28f,.02f,1.97f,.21f,.71f,1.74f,2.21f,1.75f,.23f,.94f),
              new(.21f,-.07f,2.60f,-.13f,.86f,-1.64f,2.04f,-1.97f,.16f,.81f),
              new(.14f,.27f,.66f,1.02f,.20f,1.40f,.54f,2.04f,.17f,.83f),
              new(.33f,.02f,2.07f,.08f,1.73f,.93f,2.37f,.57f,.14f,1) },
            { // Spiral • shell keels like a curling wave
              new(.13f,.29f,1.06f,1.34f,1.19f,2.87f,.08f,3.19f,.26f,.66f,1.29f),
              new(.34f,.08f,2.43f,.85f,2.09f,1.89f,1.31f,2.58f,.34f,.72f,1.29f),
              new(.23f,.17f,.18f,1.29f,2.09f,1.57f,1.82f,3.06f,.17f,.38f,1.34f),
              new(.31f,0,1.08f,-.55f,2.34f,.29f,2.36f,1.29f,.22f,.69f,.71f) },
            { // Eclipse • orbital sickles
              new(.17f,-.10f,2.54f,-.88f,2.99f,2.49f,.29f,2.44f,.18f,.28f),
              new(.09f,.23f,.37f,1.03f,.27f,1.47f,.03f,2.72f,.18f,.96f),
              new(.32f,.01f,1.02f,.84f,1.89f,1.79f,2.24f,1.85f,.19f,1),
              new(.19f,-.10f,1.41f,-.78f,2.41f,-1.13f,2.37f,.21f,.16f,.60f) }
        };

        const int Max=8, Seg=4, Rows=12, Sides=8, Stride=(Rows+1)*Sides;
        readonly Vector3[] links=new Vector3[Max*5], velocity=new Vector3[Max*5],
            v=new Vector3[Max*Stride], normal=new Vector3[Max*Stride];
        readonly Vector2[] circle=new Vector2[Sides];
        // Per-pair scale, outward cant and width for long-lived shell plates.
        readonly Vector4[] plate=new Vector4[4];
        readonly int[] indices=new int[Max*Rows*Sides*6];
        readonly Mesh mesh;
        readonly Material ink;
        readonly GameObject root;
        int pairs;
        bool reset,tucked;
        public Vector4 PetGesture;
        bool labPet;
        public bool LabPet {
            get=>labPet;
            set {
                if(value==labPet)return;
                labPet=value;
                ink.SetFloat("_LabPet",value?1:0);
            }
        }
        public int Count=>pairs*2*Seg;
        public ApexPlumes(Transform parent,Shader shader){
            ink=new Material(shader){name="Aurora • growth",renderQueue=2013};
            ink.SetFloat("_Kind",4);
            root=new GameObject("Apex • living crown",typeof(MeshFilter),typeof(MeshRenderer));
            root.transform.SetParent(parent,false);
            mesh=new Mesh{name="Apex vanes"};mesh.MarkDynamic();
            root.GetComponent<MeshFilter>().sharedMesh=mesh;
            var rend=root.GetComponent<MeshRenderer>();
            rend.sharedMaterial=ink;rend.shadowCastingMode=ShadowCastingMode.Off;rend.receiveShadows=false;
            var uv=new Vector2[v.Length];
            for(int j=0;j<Sides;j++)circle[j]=new(Cos(j*2*PI/Sides),Sin(j*2*PI/Sides));
            int k=0;
            for(int f=0;f<Max;f++)for(int r=0;r<=Rows;r++)for(int j=0;j<Sides;j++){
                int i=f*Stride+r*Sides+j;
                uv[i]=new(r/(float)Rows,circle[j].x);
                if(r==Rows)continue;
                int next=i-j+(j+1)%Sides;
                indices[k++]=i; indices[k++]=next; indices[k++]=i+Sides;
                indices[k++]=i+Sides; indices[k++]=next; indices[k++]=next+Sides;
            }
            mesh.vertices=v;mesh.normals=normal;mesh.uv=uv;
            mesh.bounds=new Bounds(new(0,2,0),new(7,6,6));
            root.SetActive(false);
        }
        public void Recolor(Color shade)=>ink.SetVector("_Tint",shade);
        public void Configure(BodyPlan plan){
            int n=plan?.dna.Stage switch {7=>1,8=>2,9=>4,_=>0};
            if(LabPet && plan!=null)n=plan.organs.Plumes;
            if(n!=pairs){
                root.SetActive(n>0);
                if(n>0)mesh.SetIndices(indices,0,n*2*Rows*Sides*6,MeshTopology.Triangles,0,false);
                pairs=n;
            }
            if(n==0)return;
            var d=plan.dna;
            if((LabPet?plan.organs.Build:d.Family)==3){
                // Independent inherited traits keep a large shield from
                // erasing all variation in the silhouette underneath it.
                float lean=d.Bend/15f, split=d.Spread/18f;
                plate[0]=new(1,.69f+.077f*d.Crest,.13f*d.Antenna+.08f*lean,.70f+.10f*d.Frame);
                plate[1]=new(.89f+.11f*split,.68f+.143f*d.Mantle,.15f*d.Frame-.16f,.64f+.10f*d.Cheek+.05f*d.Edge);
                plate[2]=new(.78f+.052f*d.Antenna,1+.30f*lean+.18f*split,.12f*(d.Crest-1),.65f+.09f*d.Mantle);
                plate[3]=new(.78f+.085f*d.Frame,1,.09f*lean,.62f+.105f*d.Edge);
            }
            ink.SetFloat("_Age",d.Stage);
            ink.SetFloat("_Rays",LabPet?plan.organs.Build:plan.dna.Family);
            ink.SetVector("_Tint",plan.tint);
            ink.SetVector("_Vein",plan.vein);
            reset=true;
        }
        public void Fold()=>reset=true;

        Vector3 Path(int a,float r){
            int i=Min((int)r,3);
            float t=r-i;
            var p=links[a+i];var q=links[a+i+1];
            var m=i==0?q-p:(q-links[a+i-1])*.5f;
            var n=i==3?q-p:(links[a+i+2]-p)*.5f;
            return p+t*(m+t*(3*(q-p)-2*m-n+t*(2*(p-q)+m+n)));
        }
        public void Draw(BodyPlan plan,Vector3 head,Quaternion rot,float fan,float time,float dt){
            if(pairs==0)return;
            Fronds.Retract(root.transform,head,PetGesture.w,ref tucked);
            var d=plan.dna;
            float emphasis=d.Family==10?.83f:InverseLerp(d.Family<4?2500:5000,8000,
                d.Weights[d.Main]+(d.Family<4?0:d.Weights[d.Second]));
            int body=LabPet?plan.organs.Build:d.Family;
            float age=LabPet?plan.organs.ReachPercent*.01f:1;
            float growth=(LabPet?age:.77f+.115f*(d.Stage-7))*(.97f+.02f*d.Frame)*(.80f+.20f*emphasis);
            float width=fan*(.94f+d.Spread*.003f);
            float bend=.006f*d.Bend;
            // An open, swept-back or upright fan from the same spine data.
            // Flare the tips most at the last molt, within the portrait.
            float flourish=LabPet?age*age:0;
            float crownTilt=((d.Mark+d.Mantle)%3-1)*.19f*flourish;
            if(LabPet)crownTilt+=(.11f*plan.organs.Stride-.15f*plan.organs.Curl)/90000;
            var q=Quaternion.Slerp(Quaternion.identity,rot,.19f);
            int sub=Clamp(CeilToInt(dt*60),1,4);
            float h=Min(dt,.06667f)/sub;
            for(int i=0;i<2*pairs;i++){
                var p=Styles[body,i/2];
                bool shield=body==3;
                var shape=plate[i/2];
                int a=5*i, sign=1-2*(i%2);
                float pulse=Sin(time*1.68f+.41f*i+d.Mark);
                // Spread the high horns outward and sweep low blades upward.
                // Keep the four-link springs responsible for tip follow-through.
                float accent=PetGesture.z*(.86f+.14f*pulse);
                float lift=fan*(.115f*PetGesture.x+.14f*accent-.066f*sign*PetGesture.y);
                float flare=fan*(.047f*PetGesture.x+.112f*accent);
                var anchor=head+q*new Vector3(sign*p.a.x,p.a.y,0);
                var prev=anchor;
                bool snap=reset||dt>.12f||(links[a]-anchor).sqrMagnitude>.05f;
                links[a]=anchor;
                for(int j=1;j<=Seg;j++){
                    float t=j*.25f;
                    var diff=(p.At(t)-p.a)*growth;
                    if(shield){
                        diff.x=diff.x*shape.x+shape.z*t*t;
                        diff.y*=shape.y;
                        if(i>=6)diff.y+=t*t*(.16f*d.Tail-.24f);
                    }
                    var offset=new Vector3(sign*(diff.x*width+t*t*(bend+.044f*pulse)),diff.y*(.68f+.32f*fan)+.032f*t*pulse,
                        p.depth*t+.16f*Sin(PI*t)+.058f*t*Cos(time*1.93f+i));
                    offset.x+=sign*t*flare*(.46f*t+Max(0,diff.y))+.16f*t*t*PetGesture.y*fan;
                    offset.y+=lift*t*(.43f*t+Max(0,diff.x));
                    offset.z-=t*t*(.23f*accent+.10f*sign*PetGesture.y)*fan;
                    if(LabPet){
                        // A crest grows out of the same liquid as the body.
                        // The quill base stays firm while its tip coils late.
                        float wave=Sin(time*(2.29f+.15f*(i/2))+i*.91f-3.8f*t);
                        float reach=t*t*fan*age;
                        float sweep=crownTilt*t;
                        float spread=Max(0,sign*offset.x);
                        offset.x+=sign*Abs(offset.y)*sweep;
                        offset.y-=sweep*spread;
                        // The paired high spires and the lateral shell spread
                        // differently even in a completely black silhouette.
                        if(shield){
                            float open=SmoothStep(0,1,InverseLerp(.35f,1,age));
                            if((d.Frame&1)==0){
                                offset.x+=sign*open*t*t*(i<2?.98f:.47f);
                                offset.y*=1-open*t*(i<2?.27f:.12f);
                                if(i>=4)offset.y+=.40f*open*Sin(t*PI);
                            }else{
                                offset.x*=1-.22f*open;
                                offset.y+=open*t*t*(i<2?.45f:-.31f);
                            }
                        }
                        offset.z=offset.z*age+t*.58f*flourish;
                        if(body==1||body==7)offset.x*=1-.07f*flourish;
                        if(i<4)offset.y+=.19f*t*flourish;
                        offset.y=Min(offset.y,Max(.65f,3.88f-anchor.y)*SmoothStep(0,1,t*1.9f)+.05f);
                        offset.x+=sign*reach*(.098f*wave+.16f*accent);
                        offset.y+=reach*(.077f*wave-.17f*(1-p.blade)*t);
                        offset.z+=reach*(.13f*pulse-.22f*wave);
                    }
                    var target=anchor+q*offset;
                    // Long flukes cross the centre on asymmetrical skulls.
                    // Aim toward the spine as they extend to retain clearance.
                    target.x-=head.x*t*(body is 8 or 9 ? .95f:.58f)*age;
                    if(LabPet){
                        // Ease the coronet back from the speech line even as
                        // it opens to celebrate or bends under a petting hand.
                        float dx=Max(0,Abs(target.x)-1.99f);
                        target.x=Sign(target.x)*(Min(Abs(target.x),1.99f)+dx/(1+3.7f*dx));
                        float dy=Max(0,target.y-3.37f);
                        target.y=Min(target.y,3.37f)+dy/(1+2.19f*dy);
                    }
                    target.x=Clamp(target.x,-2.42f,2.42f);
                    target.y=Clamp(target.y,.09f,4.33f);
                    int b=a+j;
                    if(snap){links[b]=target;velocity[b]=default;}
                    else if(dt>0){
                        // Spring follows inherited curvature. A parent distance
                        // constraint keeps the tip attached on sudden turns.
                        float omega=38f-4*j+4f*(1-p.blade);
                        var pos=links[b];var speed=velocity[b];
                        for(int s=0;s<sub;s++){
                            speed=(speed+(target-pos)*(omega*omega*h))/(1+1.52f*omega*h);
                            pos+=speed*h;
                        }
                        float len=(target-prev).magnitude;
                        var link=pos-links[b-1];
                        links[b]=links[b-1]+link.normalized*Clamp(link.magnitude,len*.86f,len*1.13f);
                        velocity[b]=speed;
                    }
                    prev=target;
                }
                for(int r=0;r<=Rows;r++){
                    float t=r/(float)Rows;
                    var center=Path(a,t*4);
                    var axis=(Path(a,Min(4,t*4+.08f))-Path(a,Max(0,t*4-.08f))).normalized;
                    var right=new Vector3(axis.y,-axis.x,0).normalized;
                    var front=Vector3.Cross(axis,right);
                    float taper=Lerp(1-t*t,Sin(PI*(.08f+.92f*t)),p.blade);
                    if(shield)taper=shape.w*Min(1,Min(t*2.1f+.19f,(1-t)*(2.35f+.56f*d.Edge)));
                    if(body==7)taper*=.88f+.12f*Cos(t*6*PI);
                    if(LabPet){
                        // Taper to a hooked point instead of a thin petal.
                        float shapePulse=1+.06f*Sin(t*PI*5+i*.81f-time*2.38f);
                        float ink=(1-t)*(1+.37f*Sin(PI*t))*(1.05f+.11f*d.Edge);
                        taper=Lerp(taper,ink,shield?.47f:.76f)*shapePulse;
                        if(shield && (d.Frame&1)==0)
                            taper*=1+flourish*(.24f*Sin(PI*t)-.23f*Sin(4*PI*t));
                    }
                    float radius=Max(.002f,p.radius*taper*growth*fan*(1+.08f*d.Cheek));
                    float thickness=LabPet?.82f-.13f*p.blade:.72f-.39f*p.blade;
                    for(int j=0;j<Sides;j++){
                        int k=i*Stride+r*Sides+j;
                        var x=right*circle[j].x;
                        var z=front*circle[j].y;
                        normal[k]=(x*thickness+z).normalized;
                        v[k]=center+radius*(x+z*thickness);
                    }
                }
            }
            reset=false;
            mesh.SetVertices(v,0,v.Length,MeshUpdateFlags.DontRecalculateBounds);
            mesh.SetNormals(normal,0,normal.Length,MeshUpdateFlags.DontRecalculateBounds);
        }
        public void Dispose(){Object.Destroy(ink);Object.Destroy(mesh);}
    }
}
