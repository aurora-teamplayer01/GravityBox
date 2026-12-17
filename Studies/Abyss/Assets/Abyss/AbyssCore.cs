using GravityBox.Venom;
using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;

namespace AlienPet.Abyss
{
    // Thirty-two material particles. The resting anatomy supplies forces, not
    // display offsets. All skin sources and the X-ray read the very same positions.
    internal sealed class AbyssCore
    {
        public const int Count = CohesiveOrganism.ParticleCount;
        const float Scale = 22.45f;
        static readonly Vector3 Home = new(0, .0376f, 0);
        readonly VenomProfile profile;
        readonly PhysicsMaterial contact;
        readonly CohesiveOrganism matter;
        readonly Vector3[] rest = new Vector3[Count], grip = new Vector3[Count];
        readonly float[] weight = new float[Count];
        readonly Structure structure;
        Vector3 hand;
        float pulse,clock,tilt,eat,compression,spread;
        int age;
        bool fresh;
        public float Compression=>compression;
        public float Height=>Anatomy.Lift(age);
        readonly uint[] neighbours=new uint[Count];
        public bool IsLinked(int i,int j)=>(neighbours[i]&(1u<<j))!=0;
        public void Intent(float angle,float bite){tilt=angle;eat=bite;}

        public Vector3[] Points { get; } = new Vector3[Count];
        public Vector3 Center { get; private set; }
        public Vector3 Radii { get; private set; }
        public int Groups => matter.TotalFragmentCount;
        public int Bones => matter.Bonds.Count;
        public float Lowest { get; private set; }
        public bool Holding { get; private set; }
        public float PeakBond { get; private set; }

        static Transform Child(Transform parent, string name, Vector3 position = default)
        {
            var t = new GameObject(name).transform;
            t.SetParent(parent, false);
            t.localPosition = position;
            return t;
        }

        public AbyssCore(Transform parent, Shader xrayShader)
        {
            // PhysX stays in metres. Only the read-only render samples are enlarged.
            var room = Child(parent, "Ink core (metres)");
            var spawn = Child(room, "Origin", Home);
            profile = ScriptableObject.CreateInstance<VenomProfile>();
            contact = new PhysicsMaterial("Basin contact") {
                dynamicFriction = .1f, staticFriction = .12f, bounciness = .02f,
                frictionCombine = PhysicsMaterialCombine.Multiply, bounceCombine = PhysicsMaterialCombine.Average
            };
            profile.Contact = contact;
            profile.ParticleRadius = .097f/Scale;
            profile.FusionSeconds = .17f;
            profile.FlowPlasticity=14f;
            profile.Viscosity=.005f;
            profile.FlowStiffness=.112f;
            var table = Child(room, "Basin", Vector3.down * .025f).gameObject.AddComponent<BoxCollider>();
            table.size = new(.7f, .05f, .7f);
            table.contactOffset = .0003f;
            table.sharedMaterial = contact;
            matter = room.gameObject.AddComponent<CohesiveOrganism>();
            matter.Initialize(profile, spawn, null);
            // Re-seed the bonds from spatial neighbours when the specimen changes.
            structure = new Structure(parent, xrayShader);
            Reset();
        }

        public void Dispose()
        {
            structure.Dispose();
            Object.Destroy(matter.gameObject);
            Object.Destroy(profile);
            Object.Destroy(contact);
        }

        Vector3 Goal(int i,Vector3 pivot,Quaternion pose){
            Vector3 r=rest[i];
            if(i<10){
                float swell=spread*(i<8?.44f:.72f)+.025f*Sin(2.15f*clock+i*2.5f);
                return new Vector3(r.x*(1+swell),r.y,r.z*(1+swell*.84f));
            }
            if(i<16){
                r.x+=.028f*Sin(2*clock+r.y*4f);
                r.y*=1-.29f*spread;
                return r;
            }
            float breathe=.031f*Sin(2.2f*clock);
            r.x*=1+breathe+.34f*spread;
            r.y*=1-breathe-.25f*spread;
            if(i>=28){
                r.x+=Sign(r.x)*eat*(i>=30?.122f:.071f);
                r.y-=eat*.035f;
            }
            return pivot+pose*r;
        }

        void RestPose(out Vector3 head,out Quaternion pose){
            float a=Sin(clock*1.18f);
            head=new Vector3((age==2?.09f:.147f)+.045f*a,
                Height+.034f*Sin(2.2f*clock)-.134f*eat,-.057f-.091f*eat);
            pose=Quaternion.Euler(-3-8*eat+2*Sin(clock*1.62f),tilt-25+3*a,-3+2*Sin(clock*.96f));
        }
        public void Reset(int stage=3){
            age=stage==0?0:stage==3?1:2;
            Release();
            clock=pulse=tilt=eat=spread=compression=0;
            Anatomy.Seed(rest,age);
            RestPose(out var pivot,out var pose);
            // Drop the default cube links, then let the game's normal fusion
            // pass link actual neighbours in the new distribution, once.
            profile.BondReach=.00001f;
            matter.ResetMatter();
            profile.BondReach=.657f/Scale;
            profile.Spacing=.622f/Scale;
            for(int i=0;i<Count;i++){
                var b=matter.Bodies[i];
                b.position=Goal(i,pivot,pose)/Scale;
                b.transform.position=b.position;
                matter.SetFlow(i,.7f);
            }
            matter.Step(Time.fixedDeltaTime);
            // Only particles in physical contact form new bonds during compression.
            profile.Spacing=.171f/Scale;
            profile.BondReach=.538f/Scale;
            for(int i=0;i<Count;i++){
                var b=matter.Bodies[i];
                b.AddForce(-b.GetAccumulatedForce(Time.fixedDeltaTime),ForceMode.Force);
            }
            Lowest=.006f/Scale;
            ReadPose(false);fresh=true;
        }

        public void Bounce()=>pulse=1;
        public void Grab(Vector3 world){
            float best=float.PositiveInfinity;
            for(int i=0;i<Count;i++){
                grip[i]=matter.Bodies[i].position*Scale;
                var p=grip[i];
                float dx=p.x-world.x,dy=p.y+.158f*p.z-world.y;
                float d=dx*dx+dy*dy+(.8f+p.z)*.059f;
                weight[i]=d;best=Min(best,d);
            }
            // No re-selection while dragging. Nearby points share the load.
            for(int i=0;i<Count;i++)weight[i]=Exp(-(weight[i]-best)*6.32f);
            hand=Vector3.zero;
            Holding=true;
        }
        public void Drag(Vector3 delta){
            if(!Holding)return;
            hand=Vector3.ClampMagnitude(new Vector3(Clamp(delta.x,-1.48f,1.48f),
                Clamp(delta.y,-2.08f,1.70f),Clamp(delta.z,-.31f,.31f)),2.06f);
        }
        public void Release(){ Holding=false; hand=Vector3.zero; }

        public void Step(float dt){
            clock+=dt;
            var low=float.PositiveInfinity;
            float press=Holding?SmoothStep(0,1,InverseLerp(.07f,1.43f,-hand.y)):0;
            spread=Lerp(spread,press,1-Exp(-dt*(press>spread?11:5)));
            RestPose(out var pivot,out var pose);
            // Let stretched bonds yield and neighbours exchange. The material
            // keeps viscosity for a moment after the hand releases.
            float flow=Holding?.94f:Lerp(.58f,.98f,Max(spread,compression));
            for(int i=0;i<Count;i++)matter.SetFlow(i,flow);
            matter.Step(dt);
            for(int i=0;i<Count;i++){
                var b=matter.Bodies[i];
                var p=b.position*Scale;
                var v=b.linearVelocity*Scale;
                low=Min(low,p.y-profile.ParticleRadius*Scale);
                var goal=Goal(i,pivot,pose);
                float k=i<10?107:i<16?84:76;
                if(!Holding && i>=10)k+=34f*compression;
                float drag=i<10?10f:8.1f;
                var a=(goal-p)*(k*(1-.56f*press))-v*drag;
                // Buoyancy cancels most of the solver's gravity on a pet at rest.
                a.y+=9.81f*Scale-(i<10?3.65f:1.69f)+pulse*(i<10?14:52);
                if(Holding){
                    Vector3 push=grip[i]+hand;
                    push.y=Max(.105f,push.y);
                    float influence=weight[i];
                    if(press>0 && i>=10){
                        // Volume pushed towards the table escapes to either side.
                        float x=i>=16?rest[i].x:rest[i].x-.13f;
                        push.x+=press*Clamp(x*1.32f,-.46f,.46f);
                        push.z+=press*(p.z+.02f)*.31f;
                        influence=Max(influence,(i>=16?.30f:.175f)*press);
                    }
                    a+=influence*Vector3.ClampMagnitude((push-p)*592f-v*29f,568);
                }
                float yAccel=b.GetAccumulatedForce(dt).y*Scale/b.mass+a.y;
                float next=p.y+dt*(v.y+dt*yAccel);
                float gap=profile.ParticleRadius*Scale+.001f-next;
                if(gap>0)a.y+=gap/(dt*dt);
                b.AddForce(a/Scale,ForceMode.Acceleration);
            }
            Lowest=low/Scale;
            pulse=MoveTowards(pulse,0,dt*9);
        }

        public void Sample(){
            ReadPose(!fresh);fresh=false;
            float level=0;
            for(int i=16;i<26;i++)level+=Points[i].y*.1f;
            compression=Clamp01((Height+.08f-level)/(.78f*Height));
        }

        void ReadPose(bool interpolate)
        {
            var lo = Vector3.one * 100;
            var hi = -lo;
            for (int i = 0; i < Count; i++)
            {
                var rb = matter.Bodies[i];
                var p = (interpolate ? rb.transform.position : rb.position) * Scale;
                Points[i] = p;
                lo = Vector3.Min(lo, p);
                hi = Vector3.Max(hi, p);
            }
            Center = (lo + hi) * .5f;
            var r = (hi - lo) * .5f + Vector3.one * (Scale * profile.ParticleRadius + .012f);
            r.y = Min(r.y, Max(.15f, Center.y - .002f));
            Radii = r;
            float peak = 0;
            var links = matter.Bonds;
            System.Array.Clear(neighbours,0,Count);
            for (int i = 0; i < links.Count; i++)
            {
                var link = links[i];
                neighbours[link.A]|=1u<<link.B;neighbours[link.B]|=1u<<link.A;
                float len = Scale * link.Rest;
                if (len > 1e-6f)
                    peak = Max(peak, (Points[link.A] - Points[link.B]).sqrMagnitude / (len * len));
            }
            PeakBond = Sqrt(peak);
        }

        public void Xray(bool visible, Fronds fins, LiquidArm arm)
        {
            structure.Show(visible, Points, matter, fins,arm);
        }

        // One mesh for actual bonds, sockets and nodes. Local offsets are
        // expanded in view space by the shader, keeping the circles round.
        sealed class Structure
        {
            const int MaxQuads = Count * (Count - 1) / 2 + 32 + Count + 32 + 8 + 17;
            readonly Vector3[] position = new Vector3[MaxQuads * 4];
            readonly Vector3[] axis = new Vector3[MaxQuads * 4];
            readonly Vector2[] corners = new Vector2[MaxQuads * 4];
            readonly Color32[] tint = new Color32[MaxQuads * 4];
            readonly int[] triangles = new int[MaxQuads * 6];
            readonly Mesh mesh;
            readonly Material material;
            readonly MeshRenderer renderer;
            int quads;

            public Structure(Transform parent, Shader shader)
            {
                var go = Child(parent, "Living structure").gameObject;
                mesh = new Mesh { name = "Particle bonds and lights" };
                mesh.MarkDynamic();
                go.AddComponent<MeshFilter>().sharedMesh = mesh;
                renderer = go.AddComponent<MeshRenderer>();
                renderer.enabled = false;
                renderer.shadowCastingMode = ShadowCastingMode.Off;
                renderer.receiveShadows = false;
                material = new Material(shader);
                renderer.sharedMaterial = material;
                for (int i = 0; i < MaxQuads; i++)
                {
                    int v = i * 4, k = i * 6;
                    triangles[k] = v; triangles[k+1] = v+1; triangles[k+2] = v+2;
                    triangles[k+3] = v+2; triangles[k+4] = v+1; triangles[k+5] = v+3;
                    corners[v] = new(-1, -1); corners[v+1] = new(-1, 1);
                    corners[v+2] = new(1, -1); corners[v+3] = new(1, 1);
                }
                mesh.vertices = position;
                mesh.uv = corners;
                mesh.bounds = new Bounds(Vector3.up, Vector3.one * 12);
            }

            public void Dispose()
            {
                Object.Destroy(renderer.gameObject);
                Object.Destroy(mesh);
                Object.Destroy(material);
            }

            // Alpha is a type tag: 0 line, 1 filled centre, 2 open socket.
            void Add(Vector3 a, Vector3 b, Color32 color)
            {
                int v = quads++ * 4;
                position[v] = position[v+1] = a;
                position[v+2] = position[v+3] = b;
                for (int i = v; i < v+4; i++)
                {
                    tint[i] = color;
                    axis[i] = b - a;
                }
            }

            public void Show(bool visible, Vector3[] points, CohesiveOrganism core, Fronds fins, LiquidArm arm)
            {
                renderer.enabled = visible;
                if (!visible) return;
                quads = 0;
                var links = core.Bonds;
                for (int i = 0; i < links.Count; i++)
                {
                    var b = links[i];
                    Add(points[b.A], points[b.B], new Color32(37, 146, 167, 0));
                }
                for (int i = 0; i < fins.Count; i++)
                    Add(i % 4 == 0 ? fins.Socket(i/4) : fins.Point(i-1), fins.Point(i),
                        new Color32(199, 96, 250, 0));
                for (int i = 0; i < Count; i++)
                    Add(points[i], points[i], i < 16 ? new Color32(255, 136, 24, 127) : new Color32(12, 231, 200, 127));
                for (int i = 0; i < fins.Count; i++)
                {
                    if (i % 4 == 0) Add(fins.Socket(i/4), fins.Socket(i/4), new Color32(196, 155, 255, 255));
                    Add(fins.Point(i), fins.Point(i), new Color32(199, 79, 255, 127));
                }
                var root=arm.Root;
                for(int i=0;i<arm.Count;i++){
                    var p=arm.Point(i);
                    Add(root,p,new Color32(240,181,107,0));
                    Add(p,p,new Color32(255,224,138,127));
                    root=p;
                }
                mesh.vertices = position;
                mesh.normals = axis;
                mesh.colors32 = tint;
                mesh.SetTriangles(triangles, 0, 6 * quads, 0, false);
            }
        }
    }
}
