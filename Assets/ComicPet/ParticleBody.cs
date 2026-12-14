using UnityEngine;
using GravityBox.Venom;
using static UnityEngine.Mathf;

namespace AlienPet.Comic
{
    // This isolated room uses the same 32 rigid bodies, contacts, springs and
    // plastic bond solver as the puzzle rooms. Only the hand and support differ.
    internal sealed class ParticleBody
    {
        public const int Count = CohesiveOrganism.ParticleCount;
        const float Scale=22.45f, Height=.0376f;
        readonly CohesiveOrganism matter;
        readonly VenomProfile profile;
        readonly PhysicsMaterial contact;
        readonly Vector3[] rest=new Vector3[Count], grip=new Vector3[Count];
        readonly float[] weight=new float[Count];
        readonly Vector3 home=new(0,Height,0);
        readonly EvolutionFronds extensions;
        readonly ParticleLinks links;
        readonly Transform debug, ornaments;
        readonly Transform[] dots=new Transform[64];
        readonly Vector3[] points=new Vector3[Count];
        Vector3 hand,tipOrigin;
        public bool PullingTip=>extensions.Held>=0;
        float pulse, effort;
        bool training;
        int seed=480, stage;
        public int Stage=>stage;
        public int Seed=>seed;
        public bool Holding {get;private set;}
        public bool Xray {get;private set;}
        public Vector3 Center {get;private set;}
        public Vector3 Radii {get;private set;}
        public int Extra=>extensions.Count;
        public float Stress=>extensions.MaxStretch;
        public int Groups=>matter.TotalFragmentCount;
        public int Bones=>matter.Bonds.Count;
        public float Lowest {get;private set;}
        public float PeakBond {get;private set;}
        public Vector3 At(int n)=>n<Count?points[n]:extensions.Point(n-Count);
        public ParticleBody(Transform parent,InkShapes art)
        {
            // The simulation is in metres. Never scale its Transform to fit the camera.
            var sim=InkShapes.Group(parent,"Slime • metres");
            var origin=InkShapes.Group(sim,"Spawn",home);
            profile=ScriptableObject.CreateInstance<VenomProfile>();
            contact=new PhysicsMaterial("Lab gel"){dynamicFriction=.1f,staticFriction=.12f,bounciness=.02f,
                    frictionCombine=PhysicsMaterialCombine.Multiply,bounceCombine=PhysicsMaterialCombine.Average};
            profile.Contact=contact;
            var table=InkShapes.Group(sim,"Table",Vector3.down*.025f).gameObject.AddComponent<BoxCollider>();
            table.size=new(.7f,.05f,.7f);table.contactOffset=.0003f;table.sharedMaterial=contact;
            matter=sim.gameObject.AddComponent<CohesiveOrganism>();
            matter.Initialize(profile,origin,null);
            for(int i=0;i<Count;i++)rest[i]=matter.Bodies[i].position-home;
            ornaments=InkShapes.Group(parent,"Living appendages");
            extensions=new EvolutionFronds(ornaments,art);
            debug=InkShapes.Group(parent,"Particle view");
            links=new ParticleLinks(debug,art);
            for(int i=0;i<dots.Length;i++){
                var mat=art.Paint(i>=Count?"F273D0":i<16?"38F6EF":"FFD254",.6f,1,.26f);
                dots[i]=art.Oval(debug,"Node "+i,default,Vector3.one*(i<Count?.116f:.052f),mat);
            }
            debug.gameObject.SetActive(false);
            Change(0,seed);Reset();
        }
        public void Dispose(){Object.Destroy(profile);Object.Destroy(contact);}
        public void Change(int next,int code){
            Release();stage=Clamp(next,0,2);seed=code;
            extensions.SetSeed(seed,stage*16);
        }
        public void Reset(){
            Release();pulse=effort=0;
            matter.ResetMatter();
            for(int i=0;i<Count;i++)matter.SetFlow(i,.12f);
            extensions.Reset();
            Sample(false,out var c,out var r);Center=c;Radii=r;
        }
        public void Gym(bool on){
            Release();training=on;effort=0;extensions.Reset();
            ornaments.gameObject.SetActive(!on);debug.gameObject.SetActive(!on&&Xray);
        }
        public void Toggle(){Xray=!Xray;debug.gameObject.SetActive(!training&&Xray);}
        public void Push(float value)=>effort=value;
        public void Bounce()=>pulse=1;
        public bool Grab(Vector3 p)
        {
            var loc=new Vector3((p.x-Center.x)/Radii.x,(p.y-Center.y)/Radii.y,0);
            if(loc.sqrMagnitude>.98f){
                float best=.19f*.19f;
                int pick=-1;
                for(int i=0;i<Extra;i++){
                    var delta=extensions.Point(i)-p;delta.z=0;
                    if(delta.sqrMagnitude<best){best=delta.sqrMagnitude;pick=i;}
                }
                if(pick>=0){
                    extensions.Held=pick;
                    extensions.Target=tipOrigin=extensions.Point(pick);
                }else if(loc.sqrMagnitude>1.27f)return false;
            }
            // Catch a patch of material, never a replacement collider. The grab
            // survives leaving the silhouette and keeps the original node IDs.
            var n=new Vector3(loc.x,loc.y,-Sqrt(Max(.05f,1-loc.sqrMagnitude))).normalized;
            for(int i=0;i<Count;i++){
                grip[i]=matter.Bodies[i].position;
                var q=points[i]-Center;
                float facing=Vector3.Dot(n,q.normalized);
                weight[i]=SmoothStep(0,1,InverseLerp(.15f,.86f,facing));
            }
            hand=Vector3.zero;Holding=true;return true;
        }
        public void Drag(Vector3 delta){
            if(PullingTip){
                extensions.Target=tipOrigin+Vector3.ClampMagnitude(delta,1.68f);
                delta*=.52f;
            }
            hand=Vector3.ClampMagnitude(delta/Scale,.091f);
            hand.z=Clamp(hand.z,-.012f,.012f);
            hand.x=stage==0?Clamp(hand.x,-.058f,.075f):Clamp(hand.x,-.047f,.047f);
            if(stage>0)hand.y=Min(hand.y,.068f);
        }
        public void Release(){extensions.Held=-1;Holding=false;hand=Vector3.zero;}
        public void Step(float dt)
        {
            matter.Step(dt);
            float h=stage*.5f;
            int family=seed&3;
            float width=1+h*(family==0?.17f:family==1?.07f:family==2?-.13f:-.03f);
            float tall=1+h*(family==0?-.1f:family==1?-.055f:family==2?.21f:.13f);
            float low=float.PositiveInfinity;
            for(int i=0;i<Count;i++){
                var rb=matter.Bodies[i];
                var p=rb.position;var v=rb.linearVelocity;
                low=Min(low,p.y-profile.ParticleRadius);
                var shape=rest[i];
                // A weak elastic memory lets a stretched animal find its idle
                // pose after a release, without undoing local spring motion.
                shape.x*=width*(1+2.8f*h*shape.y)*(1+.12f*effort);
                shape.y=(shape.y+.02775f)*tall*(1-.28f*effort)-.02775f;
                var a=(home+shape-p)*385f-v*12.2f;
                a.y+=9.15f;
                a.z-=v.z*5;
                if(pulse>0)a.y+=pulse*(9+210*rest[i].y);
                if(Holding){
                    var f=grip[i]+hand-p;
                    // A finger can leave the viewport. Keep the grab but
                    // don't try to tow any particle through the tabletop.
                    f.y=Max(f.y,profile.ParticleRadius+.0004f-p.y);
                    a+=weight[i]*Vector3.ClampMagnitude(1750*f-34*v,94);
                    // The lower skin grips the table while the opposite side is pulled.
                    if(rest[i].y<-.02f)a+=(1-weight[i])*((home+rest[i]-p)*970-v*23);
                }
                // Unload the grab near contact. Let the collider resolve impact.
                if(p.y<profile.ParticleRadius+.004f)
                    a.y=Max(a.y,((profile.ParticleRadius+.0003f-p.y)*1640-v.y*46));
                // Include springs and gravity already queued by the original solver.
                // Project only an approaching normal force, never rewrite a position.
                if(p.y<profile.ParticleRadius+.015f){
                    float yAccel=rb.GetAccumulatedForce(dt).y/rb.mass+a.y;
                    float nextY=p.y+dt*(v.y+dt*yAccel);
                    float deficit=profile.ParticleRadius+.00005f-nextY;
                    if(deficit>0)a.y+=deficit/(dt*dt);
                }
                rb.AddForce(a,ForceMode.Acceleration);
            }
            Lowest=low;
            pulse=MoveTowards(pulse,0,dt*11);
            if(!training&&extensions.Count>0){
                Sample(false,out var c,out var r);
                extensions.Step(dt,c,r);
            }
        }
        // Separate the interpolated presentation from the fixed simulation. The
        // renderer cannot feed poses back into physics or alter the bond graph.
        void Sample(bool display,out Vector3 center,out Vector3 radius)
        {
            var lo=Vector3.one*100;var hi=-lo;
            var offset=new Vector3(-.235f+.096f*stage,0,0);
            for(int i=0;i<Count;i++){
                var rb=matter.Bodies[i];
                Vector3 p=(display?rb.transform.position:rb.position)*Scale+offset;
                if(display)points[i]=p;
                lo=Vector3.Min(lo,p);hi=Vector3.Max(hi,p);
            }
            center=(lo+hi)*.5f;
            radius=(hi-lo)*.5f+Vector3.one*(Scale*profile.ParticleRadius+.012f);
            radius.y=Min(radius.y,Max(.15f,center.y-.002f));
        }
        public float MeasureLinks(){
            PeakBond=0;
            var bonds=matter.Bonds;
            for(int k=0;k<bonds.Count;k++){
                var b=bonds[k];
                PeakBond=Max(PeakBond,Vector3.Distance(points[b.A],points[b.B])/(Scale*b.Rest));
            }
            return PeakBond;
        }
        public void Render(InkPet pet,float gymX=0)
        {
            Sample(true,out var center,out var radius);
            Center=center;Radii=radius;
            if(!training)extensions.Draw(center,radius);
            bool reveal=!training&&Xray;
            if(reveal){
                var bonds=matter.Bonds;
                for(int j=0;j<bonds.Count;j++){
                    var b=bonds[j];
                    if(b.Rest<.024f)links.Add(points[b.A],points[b.B],.009f);
                }
                for(int n=0;n<Extra;n++)
                    links.Add(n%4==0?extensions.Socket(n/4):extensions.Point(n-1),extensions.Point(n),.012f);
                links.Finish();
                for(int i=0;i<dots.Length;i++){
                    bool live=i<Count+Extra;
                    dots[i].gameObject.SetActive(live);
                    if(live)dots[i].localPosition=At(i);
                }
            }
            ornaments.gameObject.SetActive(!reveal&&!training);
            pet.root.gameObject.SetActive(!reveal);
            if(reveal)return;
            Vector3 anchor=center;
            if(training){
                anchor.x=(gymX-.06f)/.622f+.82f-radius.x;
                anchor.z=0;
            }
            pet.Wrap(points,center,radius,anchor,training?.622f:1f,stage,training);
        }
    }
}
