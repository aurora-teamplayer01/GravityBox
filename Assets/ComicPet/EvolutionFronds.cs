using UnityEngine;
using static UnityEngine.Mathf;

namespace AlienPet.Comic
{
    // Secondary tissue. Only the sockets follow the core. Every other joint
    // carries its own momentum and projects its links against the table.
    internal sealed class EvolutionFronds
    {
        const int Links = 4, Limbs = 8, Rings = 16, Sides = 12;
        readonly Limb[] limbs = new Limb[Limbs];
        readonly Material[] hues, accents;

        float time;
        bool reset = true;
        public int Held=-1;
        public Vector3 Target;
        public int Count { get; private set; }
        public float MaxStretch { get; private set; }
        public Vector3 Socket(int i) => limbs[i].p[0];
        public Vector3 Point(int i) => limbs[i / Links].p[i % Links + 1];

        sealed class Limb
        {
            public readonly Vector3[] p = new Vector3[Links+1], old = new Vector3[Links+1],
                                      rest = new Vector3[Links+1];
            public readonly float[] length = new float[Links+1], radius = new float[Rings+1];
            readonly Vector3[] skin = new Vector3[(Rings+1)*(Sides+1)], stripe = new Vector3[(Rings+1)*3];
            readonly Vector3[] normals = new Vector3[(Rings+1)*(Sides+1)], stripeNormals = new Vector3[(Rings+1)*3];
            readonly Mesh mesh, band;
            readonly MeshRenderer shell, trim;
            readonly Transform holder, pearl;
            public Vector3 socket;
            public float phase, bulb, extension;
            public int family;
            public int sign, pair;

            public Limb(Transform parent, InkShapes art, Material dark, Material light)
            {
                holder = InkShapes.Group(parent, "Growing tendril");
                mesh = art.Grid(Sides,Rings,Blank);
                band = art.Grid(2,Rings,Blank,false);
                mesh.MarkDynamic();
                band.MarkDynamic();
                shell = art.Model(holder,"Flesh",mesh,dark).GetComponent<MeshRenderer>();
                trim = art.Model(holder,"Streak",band,light).GetComponent<MeshRenderer>();
                pearl = art.Oval(holder,"Pearl",default,Vector3.one*.08f,light);
                holder.gameObject.SetActive(false);
            }
            static Vector3 Blank(float x,float y) => new Vector3(x,y,0);

            public void Activate(bool active,Material baseColor,Material trimColor)
            {
                holder.gameObject.SetActive(active);
                if(!active)return;
                shell.sharedMaterial=baseColor;
                trim.sharedMaterial=trimColor;
                pearl.GetComponent<MeshRenderer>().sharedMaterial=trimColor;
                pearl.gameObject.SetActive(bulb>0);
                pearl.localScale=Vector3.one*bulb;
            }
            // Interpolate the projected particle chain with a cubic curve,
            // reusing the same mesh and normal buffers in every pose.
            public void Render(Vector3 origin)
            {
                Vector3 offset=origin-p[0];
                Vector3 side=Vector3.right;
                for(int row=0;row<=Rings;row++){
                    int link=Min(Links-1,row/4);
                    float h=row*.25f-link;
                    Vector3 b=p[link],c=p[link+1];
                    Vector3 a=link==0?2*b-c:p[link-1],d=link==Links-1?2*c-b:p[link+2];
                    Vector3 v0=(c-a)*.5f,v1=(d-b)*.5f;
                    Vector3 j=3*(c-b)-2*v0-v1,k=2*(b-c)+v0+v1;
                    Vector3 center=b+((k*h+j)*h+v0)*h+offset*(1-row/(float)Rings);
                    Vector3 tangent=((3*k*h+2*j)*h+v0-offset*.25f).normalized;
                    Vector3 across=Vector3.Cross(tangent,Vector3.forward);
                    if(across.sqrMagnitude>.0001f)side=across.normalized;
                    Vector3 front=Vector3.Cross(tangent,side).normalized;
                    float width=radius[row],depth=width*.78f;
                    center.y=Max(center.y,width+.003f);
                    for(int n=0;n<=Sides;n++){
                        int idx=row*(Sides+1)+n;
                        Vector3 u=side*circle[n].x,v=front*circle[n].y;
                        skin[idx]=center+u*width+v*depth;
                        normals[idx]=(.78f*u+v).normalized;
                    }
                    // Tapered highlight hugs the convex face of the tube.
                    float half=.245f*Sin(PI*row/Rings);
                    for(int n=0;n<3;n++){
                        float x=.30f*sign+half*(n-1);
                        Vector3 u=side*x,v=front*Sqrt(1-x*x);
                        stripe[row*3+n]=center+u*width+v*(depth+.003f);
                        stripeNormals[row*3+n]=(.78f*u+v).normalized;
                    }
                }
                mesh.vertices=skin;mesh.normals=normals;mesh.RecalculateBounds();
                band.vertices=stripe;band.normals=stripeNormals;band.bounds=mesh.bounds;
                pearl.localPosition=p[Links];
            }
        }
        static readonly Vector2[] circle = Ring();
        static Vector2[] Ring(){
            var table=new Vector2[Sides+1];
            for(int j=0;j<=Sides;j++)table[j]=new Vector2(Sin(2*PI*j/Sides),Cos(2*PI*j/Sides));
            return table;
        }
        public EvolutionFronds(Transform parent, InkShapes art){
            hues=new[]{art.Paint("E85436",.56f,1,.85f),art.Paint("10ACBA",.58f,1,.80f),
                        art.Paint("885AE1",.63f,1,.7f),art.Paint("166670",.83f,1,.80f)};
            accents=new[]{art.Paint("FFD374",.35f,.35f),art.Paint("AEFFF7",.28f,.25f),
                           art.Paint("FFB7E9",.30f,.3f),art.Paint("BDFF7B",.45f,.52f)};
            for(int i=0;i<Limbs;i++)limbs[i]=new Limb(parent,art,hues[0],accents[0]);
        }
        static float Gene(int seed,int slot){
            unchecked{
                uint x=(uint)seed+0x9e3779b9u*(1u+(uint)slot);
                x=(x^(x>>16))*0x7feb352du;x=(x^(x>>15))*0x846ca68bu;x^=x>>16;
                return (x&65535)/65535f;
            }
        }
        public void SetSeed(int seed,int count)
        {
            Count=count>=32?32:count>=16?16:0;
            int parentFamily=seed&3;
            // First four button presses demonstrate the archetypes. Subsequent
            // rolls mix paired silhouettes and keep a coherent two-tone palette.
            bool hybrid=(uint)seed>=884u;
            int secondary=(parentFamily+1+(int)(Gene(seed,101)*2.99f))&3;
            for(int i=0;i<Limbs;i++){
                Limb l=limbs[i];
                int s=l.sign=i%2==0?-1:1;
                int pair=l.pair=i/2;
                bool inherits=hybrid&&(pair==1||pair==3&&Gene(seed,25)>.52f);
                int family=inherits?secondary:parentFamily;
                l.family=family;
                float theta=(pair switch {0=>54f,1=>14f,2=>-15f,_=>74f})+6*Gene(seed,pair)-3;
                theta*=Deg2Rad;
                l.socket=new Vector3(s*Cos(theta),Sin(theta),pair==2?.018f:.22f).normalized*.86f;
                l.phase=Gene(seed,i+8)*2*PI;
                l.extension=(.82f+.17f*Gene(seed,pair+16)+.06f*Gene(seed,i+32));
                if(hybrid)l.extension*=.76f+.41f*Gene(seed,pair+128);
                l.bulb=family==2?.085f:family==1?.051f:0;
                float wide=(.90f+.20f*Gene(seed,pair+41))*(pair==3?.77f:1);
                for(int n=0;n<=Rings;n++){
                    float u=n/(float)Rings;
                    float thickness=family switch {
                        0=>.183f*(1-u*u)*(.91f+.075f*Cos(6*PI*u)),
                        1=>.083f*(1-u)+.15f*Pow(Max(0,Sin(PI*u)),1.9f),
                        2=>.103f*(1-u)+.039f*u,
                        _=>.155f*(1-u)+.073f*Sin(u*PI)
                    };
                    l.radius[n]=Max(.002f,thickness*wide);
                }
                for(int n=1;n<=Links;n++){
                    float t=n/(float)Links,u=t*PI;
                    float x,y;
                    if(family==0){
                        // Swept scimitar crown, hooked cheek horns.
                        float a=(pair==0?2.63f:2.94f)*t;
                        x=(pair==3?.24f:.47f)*Sin(a);
                        y=(pair==1||pair==2?-.28f:.49f)*(1-Cos(a));
                        if(pair==1){y=-y*.72f;x+=t*.16f;}
                        if(pair==3){x=-.17f*Sin(a);y=1.17f*t;}
                    }else if(family==1){
                        x=(pair switch {0=>.67f,1=>.69f,2=>.56f,_=>.24f})*t;
                        y=(pair switch {0=>.82f,1=>.12f,2=>-.41f,_=>1.08f})*t-.13f*Sin(u);
                    }else if(family==2){
                        x=(pair==3?.10f:.52f)*t+.12f*Sin(2*u);
                        y=(pair switch {0=>1.05f,1=>.61f,2=>.34f,_=>1.36f})*t;
                        if(pair==2)x=.63f*Sin(u*.68f);
                    }else{
                        x=(pair switch {0=>.64f,1=>.64f,2=>.55f,_=>.25f})*t+.06f*Sin(u);
                        y=(pair switch {0=>.69f,1=>.14f,2=>-.29f,_=>.91f})*t+.19f*Sin(2*u);
                    }
                    l.rest[n]=l.extension*new Vector3(x*s,y,.11f*Sin(u+l.phase*.4f)+t*(pair%2==0?-.18f:.06f));
                    l.length[n]=Vector3.Distance(l.rest[n-1],l.rest[n]);
                }
                l.Activate(i*Links<Count,hues[family],accents[hybrid?secondary:family]);
            }
            Reset();
        }
        public void Reset(){time=0;reset=true;MaxStretch=1;}
        public void Step(float dt,Vector3 center,Vector3 radii)
        {
            if(Count==0||dt<=0)return;
            time+=dt;
            float damping=Exp(-10.5f*dt);
            float growth=Lerp(.22f,1,SmoothStep(0,1,time/.45f));
            MaxStretch=0;
            for(int i=0;i<Count/Links;i++){
                var l=limbs[i];
                var p=l.p;
                p[0]=center+Vector3.Scale(l.socket,radii);
                float size=Clamp((radii.x+radii.y+radii.z)/2.49f,.53f,1.03f)*growth;
                for(int n=1;n<=Links;n++){
                    float part=n/(float)Links;
                    Vector3 target=p[0]+size*(l.rest[n]+part*new Vector3(
                        .053f*Sin(time*2.9f+l.phase-part),.04f*Sin(time*3.6f+l.phase+part),.06f*Cos(time*3+l.phase)));
                    if(reset)l.old[n]=p[n]=target;
                    Vector3 velocity=(p[n]-l.old[n])*damping;
                    l.old[n]=p[n];
                    float strength=l.family==0?340:185;
                    if(Held==i*Links+n-1){
                        p[n]+=Vector3.ClampMagnitude(Target-p[n],.78f)*(dt*dt*1560);
                        velocity*=.7f;
                    }
                    p[n]+=velocity+dt*dt*((target-p[n])*(strength*(1.36f-.45f*part))+Vector3.down*3.5f);
                }
                // Project from the free end toward the socket, then solve outward.
                for(int pass=0;pass<4;pass++){
                    for(int n=Links;n>0;n--){
                        Vector3 d=p[n]-p[n-1];
                        float len=d.magnitude;
                        if(len<.000001f)continue;
                        Vector3 adjust=d*((len-size*l.length[n])/len);
                        if(n>1){p[n-1]+=adjust*.5f;p[n]-=adjust*.5f;}
                        else p[n]-=adjust;
                    }
                }
                for(int n=1;n<=Links;n++){
                    float length=size*l.length[n];
                    Vector3 d=p[n]-p[n-1];
                    if(d.sqrMagnitude<1e-9f)d=l.rest[n]-l.rest[n-1];
                    d=d.normalized*length;
                    float floor=Max(l.bulb,l.radius[n*4])+.003f;
                    if(p[n-1].y+d.y<floor){
                        float h=Min(length,floor-p[n-1].y);
                        d.y=0;
                        if(d.sqrMagnitude<1e-8f)d=Vector3.right*l.sign;
                        d=d.normalized*Sqrt(Max(0,length*length-h*h));
                        d.y=h;
                    }
                    p[n]=p[n-1]+d;
                    MaxStretch=Max(MaxStretch,d.magnitude/length);
                }
            }
            reset=false;
        }
        public void Draw(Vector3 center,Vector3 radii)
        {
            if(reset&&Count>0)Step(1f/120,center,radii);
            for(int i=0;i<Count/Links;i++){
                var l=limbs[i];
                l.Render(center+Vector3.Scale(l.socket,radii));
            }
        }
    }
}
