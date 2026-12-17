using GravityBox.Venom;
using UnityEngine;
using static UnityEngine.Mathf;

namespace AlienPet.Abyss
{
    // A read-only sample of the Slime game. Neither drawing gets to step or
    // rescale the underlying PhysX bodies. Local +Y is away from the glass.
    internal sealed class Cloud
    {
        public const float Unit=.034f;
        public Vector3[] Points=new Vector3[32];
        public Vector3 Center,Radii,Base;
        public Quaternion Rotation=Quaternion.identity;
        public float Look,Power,Compression,Flight;
        public Vector3 Velocity;
        public int Grips;
        public bool SettledFrame;
        public readonly VenomCampaign Game;
        public Cloud(VenomCampaign game){Game=game;}
        public Vector3 Mid=>Base+Rotation*(Center*Unit);
        public void Read(float dt,bool preserveNormal=false)
        {
            var m=Game.Matter;
            Vector3 dir=default,mean=default;
            Grips=0;
            for(int i=0;i<32;i++){
                var b=m.Bodies[i];
                Points[i]=b.transform.position;
                mean+=b.linearVelocity;
                if(Game.Motion.HasGrip(i)&&Game.Motion.Support(i,out _,out _,out var normal)){dir+=normal;Grips++;}
            }
            var q=Game.Root.rotation;
            var inward=Quaternion.Inverse(q)*dir;
            inward.z=0;
            if(inward.sqrMagnitude>1)
                q*=Quaternion.AngleAxis(Atan2(-inward.x,inward.y)*Rad2Deg,Vector3.forward);
            Velocity=mean/32;
            if(!preserveNormal || Grips>=2 || Game.Owner.Completed) Rotation=Quaternion.RotateTowards(Rotation,q,dt*630);
            SettledFrame=Quaternion.Angle(Rotation,q)<5;
            var inv=Quaternion.Inverse(Rotation);
            Vector3 lo=Vector3.one*1000,hi=-lo;
            for(int i=0;i<32;i++){
                Vector3 p=inv*Points[i];lo=Vector3.Min(lo,p);hi=Vector3.Max(hi,p);
            }
            var baseLocal=(lo+hi)*.5f;
            baseLocal.y=lo.y-m.Profile.ParticleRadius;
            Base=Rotation*baseLocal;
            Center=((lo+hi)*.5f-baseLocal)/Unit;
            Radii=(.5f*(hi-lo)+Vector3.one*m.Profile.ParticleRadius)/Unit;
            for(int i=0;i<32;i++)Points[i]=(inv*Points[i]-baseLocal)/Unit;
            var slime=Game.Slime;
            float speed=(inv*mean).x/32;
            float aim=(inv*slime.PreviewVelocity).x;
            float ease=1-Exp(-dt*12);
            Look=Lerp(Look,slime.Pulling?Clamp(aim,-1,1):Abs(speed)>.12f?Clamp(speed,-1,1):.43f,ease);
            Flight=Lerp(Flight,slime.Flying?1:0,ease);
            Power=Lerp(Power,slime.Pulling?slime.Power:0,ease);
            Compression=1-SmoothStep(0,1,InverseLerp(.48f,.91f,Radii.y));
        }
    }

    internal sealed class GameSkin
    {
        public const int ShellLayer=28, LiquidLayer=29;
        readonly Transform root,shape,organ;
        readonly RestShell old;
        readonly Fronds fronds;
        readonly LiquidField field;
        readonly Material liquid;
        readonly Cloud core;
        readonly Renderer[] surfaces;
        int stage=-1, lastPaint=-1;
        public int Parts=>field?.Components??1;
        public int Layer=>old==null?LiquidLayer:ShellLayer;
        public int Vertices=>field?.VertexCount??0;
        public GameSkin(Cloud c,Transform parent,Shader skin,Shader membrane,bool useField)
        {
            core=c;
            root=new GameObject(useField?"B • Particle field":"A • Rest skin").transform;
            root.SetParent(parent,false);
            shape=new GameObject("Body").transform;
            shape.SetParent(root,false);
            if(useField){
                liquid=new Material(skin);
                liquid.SetFloat("_Kind",1);
                field=new LiquidField(shape,liquid){Cell=.064f};
            }else old=new RestShell(shape,skin);
            organ=new GameObject("Folding display").transform;
            organ.SetParent(shape,false);
            fronds=new Fronds(organ,membrane);
            foreach(var t in root.GetComponentsInChildren<Transform>(true))t.gameObject.layer=Layer;
            surfaces=root.GetComponentsInChildren<Renderer>(true);
        }

        // The silhouettes can be taller than the cloud, especially on a wall.
        public void Fit(Vector3 center,Vector3 right,Vector3 up,ref Vector2 lo,ref Vector2 hi){
            foreach(var surface in surfaces){
                if(!surface.enabled||!surface.gameObject.activeInHierarchy)continue;
                var bounds=surface.bounds;
                var d=bounds.center-center;
                var e=bounds.extents;
                var p=new Vector2(Vector3.Dot(d,right),Vector3.Dot(d,up));
                var h=new Vector2(Abs(right.x)*e.x+Abs(right.y)*e.y+Abs(right.z)*e.z,
                                  Abs(up.x)*e.x+Abs(up.y)*e.y+Abs(up.z)*e.z);
                lo=Vector2.Min(lo,p-h);hi=Vector2.Max(hi,p+h);
            }
        }

        // Use each real particle as a field source, in a rigid local frame.
        // No second anatomical arrangement or home-scene spring goals here.
        public static void Deposit(Cloud core,LiquidField field,float weight,Vector2 pigment){
            var profile=core.Game.Matter.Profile;
            float h=profile.SkinSupport/Cloud.Unit;
            var size=Vector3.one*h;
            for(int i=0;i<32;i++)field.Add(core.Points[i],size,weight,pigment);
            var links=core.Game.Matter.Bonds;
            for(int k=0;k<links.Count;k++){
                var link=links[k];
                Vector3 a=core.Points[link.A],b=core.Points[link.B];
                float length=(a-b).magnitude;
                if(length<=h*1.03f)continue;
                int n=Min(12,CeilToInt(length/(h*.39f)));
                float r=Clamp(h*h*.72f/length,.34f,.48f);
                float w=.88f*SmoothStep(0,1,InverseLerp(1.03f,1.21f,length/h));
                for(int j=1;j<n;j++)field.Add(Vector3.Lerp(a,b,(float)j/n),Vector3.one*r,w*weight,pigment);
            }
        }

        public void Paint(int next,float t,float dt)
        {
            if(stage!=next || lastPaint!=Time.frameCount-1){stage=next;fronds.SetStage(stage);}
            lastPaint=Time.frameCount;
            root.SetPositionAndRotation(core.Base,core.Rotation);
            root.localScale=Vector3.one*Cloud.Unit;
            float age=stage==0?0:stage==3?1:2;
            var r=core.Radii;
            float blink=Pow(Max(0,Cos(t*1.59f)),260);
            float open=Clamp01((stage==3?.55f:.12f)+core.Power*.63f+core.Flight*.21f);
            float squash=core.Compression;
            Vector3 head,scale,basePoint;
            Quaternion rot;
            if(old!=null){
                // Same sculpted cranium and rest rings as the first Abyss study,
                // fitted to the envelope of the real gameplay body.
                old.Pose(core,age,t,0,27-13*core.Look,core.Look,blink);
                old.Jaw(open);
                head=old.Head;rot=old.Rotation;scale=old.Scale;basePoint=old.Foot;
                float high=Max(.45f,head.y+.65f*scale.y);
                shape.localScale=new Vector3(Clamp(r.x/(1.08f+.09f*age),.54f,1.42f),
                    2*r.y/high,Clamp(r.z/1.17f,.52f,1.42f));
            }else{
                field.Begin();
                Deposit(core,field,1,Vector2.one);
                field.Build();
                // Express the face in the frame of the actual frontmost cloud.
                // Weight dense regions so an isolated trailing bead cannot
                // drag the eyes away from the largest volume of ink.
                Vector3 focus=default;
                float sum=0;
                for(int i=0;i<32;i++){
                    var p=core.Points[i];
                    float weight=1/(.62f+p.x*p.x+.54f*Pow(p.y-r.y,2)+Max(-.26f,p.z*.34f));
                    focus+=p*weight;sum+=weight;
                }
                focus/=sum;
                float x=Clamp(r.x*.97f,.54f,1.48f);
                float y=Clamp(r.y*1.09f,.43f,1.53f);
                head=new Vector3(focus.x,Clamp(focus.y+.04f*r.y,.50f*r.y,1.42f*r.y),.055f*focus.z);
                rot=Quaternion.Euler(-6,-10*core.Look,-4*core.Look);
                scale=new(x,y,Clamp(r.z,.55f,1.48f));
                basePoint=Vector3.zero;
                liquid.SetMatrix("_ToFace",Matrix4x4.TRS(head,rot,scale).inverse);
                liquid.SetVector("_JawCentre",new Vector4(0,-.38f,0,0));
                liquid.SetVector("_Gaze",new Vector4(core.Look,blink,core.Power,t));
                liquid.SetFloat("_Flatten",squash*.47f);
                liquid.SetFloat("_Opening",open);
            }
            // Keep ornaments out of the collision contract. They tuck towards
            // the body when the physical cloud enters a narrow passage.
            float fan=(1-.80f*squash)*(1-.24f*core.Flight);
            float tuck=1-.76f*squash;
            organ.localScale=new Vector3(1,tuck,1);
            organ.localPosition=Vector3.up*head.y*(1-tuck);
            if(dt>0){
                int steps=Clamp(CeilToInt(dt*120),1,10);
                for(int i=0;i<steps;i++)fronds.Step(dt/steps,head,scale,rot,basePoint,fan,0,default);
            }
            fronds.Draw(head,scale,rot,basePoint,fan,0,default);
        }
        public void Dispose(){fronds.Dispose();old?.Dispose();field?.Dispose();if(liquid)Object.Destroy(liquid);}
    }
}
