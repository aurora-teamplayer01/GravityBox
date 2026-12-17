using System;
using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;

namespace AlienPet.Abyss
{
    // One-way coupling: read the soft body's pose, never feed the ornamental limbs
    // into its mass, spring graph or contact solver. Coordinates in visual space.
    internal sealed class Fronds : IDisposable
    {
        const int Steps=4;
        readonly int TubeRows, Sides, WebRows, Arc, Lat, PanelSize;
        readonly GameObject root;
        readonly Chain[] chains=new Chain[8];
        readonly Surface[] ribbons=new Surface[2], lures=new Surface[2], lanterns=new Surface[2],
            glows=new Surface[2], whips=new Surface[2];
        readonly Material skin, fin, flame, haze;
        readonly Vector2[] around;
        Lineage form;
        // A rib spans the inner edge (usually buried in the skull) to the rim.
        // A bowed rib can make a hooked horn or a tendril, not just a radial fan.
        struct Rib {
            public Vector2 start,end,bow;
            public float pleat;
        }
        Vector3[] pattern;
        readonly float[] ripple;
        int stage;
        float clock;
        bool initialize=true;
        // Expression, sideways follow-through, fan accent and cocoon closure.
        // The two response times also animate hatchlings with no simulated links.
        public Vector4 PetGesture;
        // Pet Life can use the same links and dynamic buffers as the older
        // fronds. Only the surface topology, colour and pose are different.
        bool labPet;
        public bool LabPet {
            get=>labPet;
            set {
                if(value==labPet)return;
                labPet=value;
                skin.SetFloat("_LabPet",value?1:0);
                fin.SetFloat("_LabPet",value?1:0);
                fin.SetFloat("_Depth",value?1:0);
                fin.renderQueue=value?2012:2980;
                for(int i=0;i<2;i++){
                    lanterns[i].obj.SetActive(!value);
                    glows[i].obj.SetActive(!value);
                }
                SetStage(stage);
            }
        }
        public bool HideFeelers, PetTails;
        public int PetSpines,PetBuild;
        bool Lures=>!LabPet||!HideFeelers;
        bool Whips=>Full&&(!LabPet||PetTails);
        int Spines=>LabPet?PetSpines:0;
        Vector3 lead, trail;
        bool gesturing, tucked;
        public int Held {get;set;}=-1;
        public Vector3 Target {get;set;}
        public int Count {get;private set;}
        public float Left {get;private set;}
        public float Right {get;private set;}
        public float MaxStretch {get;private set;}=1;
        Vector3[] Pose(int chain)=>chain<Count/Steps?chains[chain].pos:chains[chain].rest;
        public Vector3 Socket(int chain)=>Pose(chain)[0];
        public Vector3 Point(int i)=>Pose(i/Steps)[1+i%Steps];

        // Retract the entire ornament (including tips and glow) around the
        // moving skull. Keep simulating at full size during the form change.
        internal static void Retract(Transform ornament,Vector3 head,float closure,ref bool tucked)
        {
            if(!tucked && closure<=0)return;
            tucked=closure>0;
            float t=.999f*SmoothStep(0,1,closure);
            ornament.localPosition=head*t;
            ornament.localScale=Vector3.one*(1-t);
        }

        void FollowGesture(float dt)
        {
            Vector3 goal=PetGesture;
            if(!gesturing && goal.sqrMagnitude==0)return;
            lead=initialize?goal:Vector3.Lerp(lead,goal,1-Exp(-32*dt));
            trail=initialize?goal:Vector3.Lerp(trail,lead,1-Exp(-13*dt));
            gesturing=lead.sqrMagnitude+trail.sqrMagnitude>1e-8f;
            if(!gesturing)lead=trail=default;
        }

        sealed class Surface
        {
            public readonly Vector3[] v, n;
            public readonly GameObject obj;
            readonly Mesh mesh;
            public Bounds Bounds=>mesh.bounds;
            public Surface(Transform parent, Material mat,string label,int w,int h)
            {
                obj=new GameObject(label,typeof(MeshFilter),typeof(MeshRenderer));
                obj.transform.SetParent(parent,false);
                var renderer=obj.GetComponent<MeshRenderer>();
                renderer.sharedMaterial=mat;
                renderer.shadowCastingMode=ShadowCastingMode.Off;
                renderer.receiveShadows=false;
                renderer.lightProbeUsage=LightProbeUsage.Off;
                renderer.reflectionProbeUsage=ReflectionProbeUsage.Off;
                mesh=new Mesh{name=label}; mesh.MarkDynamic();
                obj.GetComponent<MeshFilter>().sharedMesh=mesh;
                v=new Vector3[(w+1)*(h+1)]; n=new Vector3[v.Length];
                var uv=new Vector2[v.Length];
                int[] tri=new int[w*h*6];
                int index=0;
                for(int r=0;r<=h;r++)for(int c=0;c<=w;c++){
                    int k=r*(w+1)+c;
                    uv[k]=new Vector2(c/(float)w,r/(float)h);
                    if(c==w||r==h)continue;
                    tri[index++]=k; tri[index++]=k+w+1;tri[index++]=k+1;
                    tri[index++]=k+1;tri[index++]=k+w+1;tri[index++]=k+w+2;
                }
                mesh.vertices=v; mesh.uv=uv; mesh.triangles=tri;
            }

            // Split the old continuous sheet into round, independent sweeps.
            // Change the index count only on stage changes, never per frame.
            int[] sweepIndices;
            int sweeping;
            public void Sweeps(int w,int h,int sides,int count){
                if(sweeping==count)return;
                sweeping=count;
                sweepIndices??=new int[w*h*6];
                int k=0;
                for(int rib=0;rib<Max(1,count);rib++)
                    for(int r=0;r<h;r++)for(int c=0;c<(count>0?sides:w);c++){
                        int j=r*(w+1)+rib*(sides+1)+c;
                        sweepIndices[k++]=j;sweepIndices[k++]=j+w+1;sweepIndices[k++]=j+1;
                        sweepIndices[k++]=j+1;sweepIndices[k++]=j+w+1;sweepIndices[k++]=j+w+2;
                    }
                mesh.SetIndices(sweepIndices,0,k,MeshTopology.Triangles,0,false);
            }
            public void Update(bool normalFromSurface=false)
            {
                mesh.vertices=v;
                if(normalFromSurface)mesh.RecalculateNormals();else mesh.normals=n;
                mesh.RecalculateBounds();
            }
            public void Dispose()=>UnityEngine.Object.Destroy(mesh);
        }
        sealed class Chain
        {
            public readonly Vector3[] pos=new Vector3[5], prev=new Vector3[5],
                rest=new Vector3[5], render=new Vector3[5];
            public readonly float[] lengths=new float[5];
            public Vector3 Evaluate(float t)
            {
                var p=render;
                float f=Clamp01(t)*Steps;
                int k=Min(Steps-1,(int)f);
                float u=f-k;
                Vector3 b=p[k],c=p[k+1],a=k==0?2*b-c:p[k-1],d=k==Steps-1?2*c-b:p[k+2];
                Vector3 v=(c-a)*.5f,w=(d-b)*.5f;
                return b+u*(v+u*(3*(c-b)-2*v-w+u*(2*(b-c)+v+w)));
            }
            // Tangents at the crown of the curl and its returning tip are
            // independent: four free points can trace a complete spiral.
            public Vector3 Spiral(float t,int sign){
                float f=Clamp01(t)*Steps;
                int k=Min(Steps-1,(int)f);
                float u=f-k;
                Vector3 b=render[k], c=render[k+1];
                Vector3 Tangent(int j){
                    switch(j){
                        case 0:return new Vector3(.77f*sign,-.04f,-.02f);
                        case 1:return new Vector3(.80f*sign,.09f,-.02f);
                        case 2:return new Vector3(.16f*sign,.64f,.16f);
                        case 3:return new Vector3(-.54f*sign,-.04f,-.07f);
                        default:return new Vector3(.30f*sign,.23f,-.09f);
                    }
                }
                float tension=Min((c-b).magnitude*2.32f,sign<0?.83f:1.13f);
                Vector3 v=Tangent(k)*tension,w=Tangent(k+1)*tension;
                return b+u*(v+u*(3*(c-b)-2*v-w+u*(2*(b-c)+v+w)));
            }
        }
        public Fronds(Transform parent,Shader shader,bool compact=false,bool mobile=false)
        {
            // The Slime board shows small fins. Preserve the simulation and
            // the birth profile; sample the same curves with fewer triangles.
            TubeRows=mobile?24:compact?36:60;
            Sides=mobile?8:compact?12:16;
            WebRows=mobile?10:compact?16:24;
            Arc=mobile?54:compact?72:108;
            Lat=mobile?10:compact?14:20;
            PanelSize=(Arc+1)*(WebRows+1);
            around=new Vector2[Sides+1];
            ripple=new float[Arc+1];
            root=new GameObject("Abyss • living membranes");
            root.transform.SetParent(parent,false);
            Material Make(string label,int kind,int order){
                var m=new Material(shader){name=label,renderQueue=order};
                m.SetFloat("_Kind",kind);m.SetFloat("_Depth",order<2500?1:0);
                return m;
            }
            skin=Make("Ink filaments",0,2010);
            fin=Make("Tidal gills",1,2980);
            flame=Make("Light organs",2,2015);
            haze=Make("Light diffusion",3,3010);
            for(int i=0;i<=Sides;i++)around[i]=new Vector2(Cos(2*PI*i/Sides),Sin(2*PI*i/Sides));
            for(int i=0;i<8;i++)chains[i]=new Chain();
            var t=root.transform;
            for(int i=0;i<2;i++){
                ribbons[i]=new Surface(t,fin,"Fin membrane",Arc,WebRows);
                lures[i]=new Surface(t,skin,"Lure",Sides,TubeRows);
                lanterns[i]=new Surface(t,flame,"Lantern",Sides,Lat);
                glows[i]=new Surface(t,haze,"Lustre",1,1);
                whips[i]=new Surface(t,skin,"Puddle curl",Sides,TubeRows);
            }
            SetStage(0);
        }
        public void Dispose()
        {
            foreach(var grid in new[]{ribbons,lures,lanterns,glows,whips})
                foreach(var s in grid)s.Dispose();
            foreach(var m in new[]{skin,fin,flame,haze})UnityEngine.Object.Destroy(m);
            UnityEngine.Object.Destroy(root);
        }
        // Shape and simulation budget are independent. Simulated chains always
        // form a prefix: first the two lures, then upper ribs, lower ribs, tails.
        bool Full=>stage>=(form==null?9:6);
        int VisibleChains=>Full?8:stage>=3?4:2;
        public void Recolor(Color color,Color edge){
            skin.SetVector("_Tint",color); fin.SetVector("_Tint",color);
            flame.SetVector("_Tint",color); haze.SetVector("_Tint",color);
        }
        public void SetForm(Lineage next,Color tint,Color vein)
        {
            clock=0;
            if(next==form)return;
            form=next;
            Vector4 pigment=next==null?Vector4.zero:new Vector4(tint.r,tint.g,tint.b,1);
            foreach(var material in new[]{skin,fin,flame,haze}){
                material.SetVector("_Tint",pigment);
                material.SetVector("_Vein",vein);
            }
            if(form==null||LabPet)return;
            float rays=form.Stage==0?2:2+form.Edge+form.Stage/3;
            fin.SetFloat("_Rays",rays);
            pattern??=new Vector3[2*PanelSize];
            for(int side=0;side<2;side++)for(int col=0;col<=Arc;col++){
                var rib=GrowRib(side,col/(float)Arc,rays);
                for(int row=0;row<=WebRows;row++){
                    float u=row/(float)WebRows;
                    float arch=Sin(PI*u);
                    Vector2 p=Vector2.Lerp(rib.start,rib.end,u)+rib.bow*arch;
                    float x=p.x>0?Tip(p.x,form.Family==1?1.50f:1.45f):-Tip(-p.x,.18f);
                    float y=p.y>0?Tip(p.y,form.Family==9?2.12f:1.55f):-Tip(-p.y,.98f);
                    pattern[side*PanelSize+row*(Arc+1)+col]=new Vector3(x,y,(.22f+rib.pleat)*u+.35f*arch);
                }
            }
        }
        public void SetStage(int value,bool lean=false)
        {
            stage=value;
            Count=Full?(lean?16:32):value>=3&&!lean?16:0;
            initialize=true; MaxStretch=1; Held=-1;
            fin.SetFloat("_Age",stage);
            foreach(var part in whips)part.obj.SetActive(Whips);
            foreach(var stalk in lures)stalk.obj.SetActive(Lures);
            foreach(var web in ribbons){
                web.obj.SetActive(!LabPet||Spines>0);
                web.Sweeps(Arc,WebRows,Sides,LabPet?Spines:0);
            }
        }

        // The rim and cross-section are sampled once per generation. No two
        // families need separate meshes or their own simulation budget.
        Rib Profile(int family,float v)
        {
            float arc=Max(0,Sin(PI*v)), z=2*v-1;
            Vector2 end, bow=default,start=default;
            switch(family){
                case 0: // Serrated fins facing outwards over the shoulders.
                    end=new(.56f+1.08f*v,.89f-.68f*v+.18f*Sin(3*PI*v));
                    bow=new(.12f,-.28f);
                    break;
                case 1: // Horizontal swept blades with a thin secondary tip.
                    end=new(1.91f-1.21f*v+.22f*arc+.16f*Cos(4*PI*v),
                            .54f-1.52f*v-.14f*arc);
                    bow=new(.11f,-.46f+.28f*v);
                    break;
                case 2: // Crown of radial petals above the bell, open beneath it.
                    int petals=2+(form.Stage>=5?1:0)+(form.Weights[2]>6500?1:0)+form.Mantle%2;
                    float r=.69f+.90f*Pow(Abs(Sin(PI*v*petals)),.56f);
                    float a=1.82f-(1.66f+.32f*form.Edge)*v;
                    end=new(r*Cos(a),r*Sin(a));
                    bow=new(.24f*Sin(a),-.22f*Cos(a));
                    break;
                case 3: // Outer edges of the shell curve over its back.
                    end=new(-.33f+1.82f*Sin(1.76f*v),2.10f*Cos(1.76f*v)+.10f);
                    bow=new(.23f*arc,.25f);
                    break;
                case 4:
                    end=new(.52f+1.11f*arc,.71f-1.76f*v-.51f*Pow(arc,.62f));
                    bow=new(-.27f,.07f);
                    break;
                case 5: // A frill rises in the gap between the claws.
                    end=new(-.28f+1.17f*v,1.48f-.61f*v+.19f*Cos(v*PI*5));
                    bow=new(.09f,-.18f);
                    break;
                case 6:
                    end=new(.57f+1.29f*v,1.38f-1.68f*v+.22f*Cos(v*PI*4));
                    bow=new(.26f,.047f);
                    break;
                case 7:
                    float sweep=.89f-1.59f*v;
                    float cut=2.06f-.67f*Pow(Abs(Sin(PI*3*v)),.56f)-.18f*v;
                    end=new(cut*Cos(sweep),cut*Sin(sweep));
                    bow=new(-.12f,.21f);
                    break;
                case 8: // Blade-shaped ears, swept back from the swimmer's head.
                    end=new(.42f+1.21f*(1-v),.72f-1.32f*v-.18f*arc);
                    bow=new(.28f,-.15f);
                    break;
                case 9: // Asymmetric scroll, tall on the far side of the head.
                    float theta=v*5.27f-.69f;
                    Vector2 radial=new Vector2(Sin(theta),Cos(theta));
                    end=new Vector2(.54f,.78f)+radial*Lerp(.98f,.33f,v);
                    start=new Vector2(.54f,.78f)+radial*Lerp(.57f,.09f,v);
                    start*=SmoothStep(0,1,v*3);
                    break;
                default: // Broken eclipse, with open space behind the temples.
                    float angle=.10f+2.04f*v;
                    end=new(-.29f+1.86f*Sin(angle),1.78f*Cos(angle));
                    start=end*(.94f-.12f*arc-.15f*v*v);
                    start*=1-SmoothStep(0,1,(v-.86f)*8);
                    break;
            }
            return new Rib{start=start,end=end,bow=bow};
        }

        Rib GrowRib(int side,float v,float rays)
        {
            int age=form.Stage, sign=side==0?-1:1, family=form.Family;
            if(age==0)return new Rib{end=Edge(hatchlingEdge,v*2)-new Vector2(.30f,0)};
            float ridge=Pow(Abs(Sin(v*rays*PI)),form.Curve==1?1.72f:.57f);
            Rib rib=Profile(family,v);
            if(form.Echo>=0 && form.Echo!=family){
                Rib old=Profile(form.Echo,v);
                rib.end=Vector2.Lerp(rib.end,old.end,.105f*v*v);
                rib.bow=Vector2.Lerp(rib.bow,old.bow,.11f*v*v);
            }
            float power=InverseLerp(2500,8000,form.Weights[form.Main]);
            float size=(.45f+.061f*age)*(family<4?.42f+.58f*power:1);
            float spread=Deg2Rad*(form.Spread*.65f+(form.CatchStyle==1?6:-5));
            float notch=(form.Edge-1.5f)*.043f;
            var ratio=family switch {
                0=>new Vector2(.85f,.95f), 1=>new(1.14f,1.06f), 2=>new(.95f,1.05f),
                3=>new(.97f,1.01f), 4=>new(.78f,.78f), 5=>new(.92f,.93f),
                6=>new(.92f,.85f), 7=>new(1.16f,1.10f), 8=>new(.74f,.68f),
                9=>sign==(form.Stance is 1 or 2?1:-1)?new(1.19f,1.29f):new(.63f,.68f),
                _=>new(.92f,.98f)
            };
            if(family==7)spread+=.54f*(.50f-v);
            if(family==10||family==3||family==9)spread*=.39f;
            if(family==10)ratio.x*=.82f+.09f*form.Edge;
            if(family==1){
                spread=spread*.93f+.36f*(power-.67f);
                if(form.Edge==0)ratio.y*=1.16f;
                if(form.Edge==1)ratio.y*=.84f;
                if(form.Edge==2)spread-=.15f;
                if(form.Edge==3)ratio.y*=1.26f;
            }
            if(family==2)spread+=.25f*(form.Frame-1.5f);
            if(family==4){spread+=.21f*(form.Frame-1.5f);ratio.x*=.91f+.112f*form.Mantle;}
            if(family==5)ratio.y*=.71f+.22f*form.Edge;
            if(family==7)spread+=.07f*(form.Frame-1.5f);
            if(family==3){
                ratio.x*=.75f+.124f*form.Crest;
                ratio.y*=.82f+.078f*form.Frame;
            }
            if(family==9)spread+=.13f*(form.Frame-1.5f);
            if(family==6)spread+=.21f*(form.Frame-1.5f);
            if(form.Frame==0)ratio.y*=.92f;
            if(form.Frame==1)ratio.x*=.90f;
            float reach=1+notch*ridge+.064f*Sin((2+form.Edge)*PI*v);
            if(age==4||age==7)reach-=.27f*Exp(-68*(v-.52f)*(v-.52f));
            if(age==8){ratio.x*=.87f;ratio.y*=1.10f;}
            float mature=size*(1+sign*form.Side*.008f);
            Vector2 Orient(Vector2 p){
                float x=p.x*Cos(spread)-p.y*Sin(spread), y=p.y*Cos(spread)+p.x*Sin(spread);
                return Vector2.Scale(new Vector2(x,y),ratio)*mature;
            }
            rib.end=Orient(rib.end)*reach;
            rib.bow=Orient(rib.bow)*reach;
            rib.start=Orient(rib.start)*reach;
            rib.pleat=(.08f+.12f*form.Weights[3]/10000)*ridge;
            return rib;
        }
        // The sockets stay inside the head. The broad adult mantle has a less
        // pronounced twist so that the far half stays legible as it rotates.
        static Vector3 WebOrigin(Vector3 h,Vector3 scale,Quaternion q,int side)
            =>h+q*Vector3.Scale(new Vector3(side*.30f,.02f,.28f),scale);

        // Born traits. Each row describes four successive points from the root.
        static readonly Vector2[,] LureShape={
            {new(.10f,.85f),new(.40f,1.36f),new(.77f,1.33f),new(.93f,.90f)},
            {new(.23f,.67f),new(.72f,.93f),new(1.05f,1.09f),new(1.23f,1.35f)},
            {new(.04f,.68f),new(.09f,1.06f),new(.30f,1.39f),new(.52f,1.48f)},
            {new(.50f,.63f),new(.78f,1.02f),new(.62f,1.36f),new(.38f,1.20f)},
            {new(.56f,.42f),new(.94f,.76f),new(1.22f,.72f),new(1.30f,.36f)}
        };
        // The first molt flexes the same two soft feelers into the pose of
        // the inherited frame. Each row follows the four existing links.
        static readonly Vector2[,] YoungLures={
            {new(.15f,.21f),new(.25f,.48f),new(.22f,.72f),new(.065f,.86f)}, // pincers
            {new(.18f,.21f),new(.43f,.38f),new(.68f,.36f),new(.88f,.18f)}, // swept
            {new(.01f,.29f),new(.07f,.59f),new(.26f,.83f),new(.49f,.76f)}, // shepherd's crook
            {new(.17f,.15f),new(.41f,.24f),new(.61f,.41f),new(.71f,.67f)}  // upturned
        };
        static readonly Vector2[,] TailShape={
            {new(.67f,.08f),new(1.55f,.43f),new(1.31f,.80f),new(.96f,.45f)},
            {new(.55f,.09f),new(.98f,.15f),new(1.27f,.32f),new(1.63f,.95f)},
            {new(.59f,.13f),new(.93f,.40f),new(1.32f,.52f),new(1.65f,.27f)},
            {new(.55f,.22f),new(.88f,.67f),new(.91f,1.14f),new(1.24f,1.53f)},
            {new(.60f,.10f),new(1.12f,.13f),new(1.56f,.36f),new(1.35f,1.02f)}
        };
        void Targets(Vector3 head,Vector3 scale,Quaternion rotation,Vector3 foot,float display,float eat)
        {
            bool grown=Full;
            float show=Clamp01(display), curl=1-show;
            var fanRot=Quaternion.Slerp(Quaternion.identity,rotation,grown?.28f:.76f);
            int pose=PetBuild switch {0 or 5 or 6=>0,1 or 7 or 8=>1,2 or 9 or 10=>2,_=>3};
            float flex=stage==1?.97f:stage==2?.37f:0;
            for(int i=0;i<2;i++){
                int s=i==0?-1:1;
                float t=clock*1.85f+.69f*i;
                float w=(i==0?.66f:1)*(stage==0?.84f:1);
                float lift=(i==0?.62f:1)*(stage==0?.88f:1)*(1-.10f*eat);
                if(form!=null){
                    w=(1+s*form.Side*.01f)*(stage==0?.84f:1)*(1-.57f*curl);
                    lift=(form.Side*s>=0?1:.81f)*(stage==0?.82f:1)*(1-.14f*curl);
                }
                float sway=.044f*Sin(t)+.017f*Sin(2.7f*t);
                var a=chains[i].rest;
                a[0]=head+rotation*Vector3.Scale(new Vector3(.19f*s,.34f,.026f),scale);
                for(int j=1;j<=4;j++){
                    float f=.25f*j;
                    float x=j==1?.092f:j==2?.41f:j==3?.782f:.914f;
                    float y=j==1?.84f:j==2?1.39f:j==3?1.32f:.82f;
                    if(form!=null){
                        var point=LureShape[form.Antenna,j-1];
                        x=point.x;y=point.y;
                        if(stage>0)switch(form.Family){
                            case 0: x*=.54f;y*=.72f;break;
                            case 1: x=(.83f+.14f*form.Antenna)*f;y=(.38f+.1f*form.Frame)*Sin(PI*f)+.16f*f;break;
                            case 2: x=(.76f+.12f*form.Antenna)*f;y=-1.32f*f+.19f*Sin(f*PI);break;
                            case 3: x=(.64f+.15f*form.Antenna)*f;y=(.56f+.16f*form.Frame)*Sin(f*PI)+(.22f+.23f*form.Edge)*f;break;
                            case 4: x*=.45f;y*=.64f;break;
                            case 5: x*=.64f;y*=.68f;break;
                            case 6: x*=1.05f;y*=.64f;break;
                            case 8: x*=.5f;y*=.58f;break;
                            case 9: x*=.78f;y*=.91f;break;
                            case 10: x*=.60f;y*=.67f;break;
                        }
                    }
                    float z=j==1?.03f:j==2?-.014f:j==3?-.17f:-.31f;
                    var d=new Vector3(s*x*w+f*sway,y*lift+.050f*f*Cos(t*1.25f),z+.041f*f*Sin(t*.75f));
                    if(LabPet){
                        // Twin oily feelers grow out of the scalp. A wave travels
                        // into each tip, with a slightly different tempo per side.
                        float length=stage==0?0:Clamp01(stage*.14f);
                        float arc=Sin(PI*f);
                        float angle=t*(1+.053f*i)-f*3.1f;
                        float born=(form?.Antenna??2)*.035f;
                        float reach=.36f+born+.043f*s;
                        float up=.626f+.017f*s+.008f*(form?.Side??0)*s;
                        float dx=reach*f-.076f*arc, dy=up*f+.166f*arc;
                        if(flex>0 && form!=null){
                            // At E2 the tips fold back to clear the new bud.
                            var p=YoungLures[pose,j-1];
                            dx+=flex*(p.x*(1+born+.008f*s*form.Side)-dx);
                            dy+=flex*(p.y*(1+.006f*s*form.Side)-dy);
                        }
                        var baby=new Vector3(s*(dx+.047f*f*Cos(angle)),
                            dy+.045f*f*Sin(angle),.08f*arc-.034f*f);
                        // Transform long stalks into tapered S-shaped streamers
                        // at maturity. Keep the moving tips behind the eyes.
                        d.z=.11f+.16f*arc+.083f*f*Sin(angle);
                        d.x+=s*f*(.17f*arc+.07f*Cos(angle));
                        d.y+=.082f*f*Sin(angle);
                        d=Vector3.Lerp(baby,d,.86f*length);
                        d.x*=.38f+.62f*show;
                        d.y*=.43f+.57f*show;
                    }
                    if(gesturing){
                        // Lift from the base first, then let the lanterns catch
                        // up. The falling side of a sway folds in slightly.
                        var g=Vector3.Lerp(lead,trail,f*f)*show;
                        float arch=f*(1-f);
                        d.x+=f*f*(.25f*g.y+s*(.16f*g.z+.08f*g.x));
                        d.y+=f*(.30f*g.x+.13f*g.z-.12f*s*g.y)+arch*(.36f*g.z-.17f*g.x);
                        d.z-=f*f*(.13f*g.z+.09f*s*g.y);
                    }
                    a[j]=a[0]+rotation*Vector3.Scale(d,Vector3.Lerp(Vector3.one,scale,.36f));
                }
                if(stage==0)continue;
                Vector3 socket=WebOrigin(head,scale,rotation,s);
                Vector3 extent=Vector3.Lerp(Vector3.one,scale,.3f);
                for(int k=0;k<(grown?2:1);k++){
                    var p=chains[i+2+2*k].rest;
                    p[0]=socket;
                    for(int j=1;j<=4;j++){
                        float u=j*.25f;
                        float x=grown?(k==0?1.16f:1.56f):1.17f;
                        float y=grown?(k==0?1.59f:.34f):.57f;
                        float h=(i==0?1:.93f)*(1-.08f*eat);
                        var d=new Vector3(s*(x*(1-.58f*curl)*u+.12f*Sin(PI*u)),
                            (y*h-(k==0?1.02f:.80f)*curl)*u+.10f*Sin(PI*u),
                            .23f*u+.1f*Sin(PI*u)+curl*(k==0?.35f:-.68f)*u);
                        d.z+=u*(.12f*Sin(t+u*2+k)+.08f*Cos(t*.64f+k));
                        d.y+=u*.065f*Sin(t+u*2+k);
                        if(!grown&&i==1){d.x*=.70f;d.y*=.56f;}
                        if(grown&&curl>0){
                            float v=k==0?1f/3:2f/3;
                            var tucked=Wrap(Edge(cloak,v*6),u,v,s,0);
                            d=Vector3.Lerp(d,tucked,SmoothStep(0,1,curl));
                        }
                        p[j]=p[0]+fanRot*Vector3.Scale(d,extent);
                    }
                }
                if(!grown)continue;
                var tail=chains[6+i].rest;
                tail[0]=foot+new Vector3(s*.20f,.038f,.051f);
                for(int j=1;j<=4;j++){
                    float x=j==1?.67f:j==2?1.55f:j==3?1.31f:.965f;
                    float y=j==1?.076f:j==2?.43f:j==3?.795f:.446f;
                    float u=j*.25f;
                    if(form!=null){
                        var point=TailShape[form.Tail,j-1];
                        float length=Lerp(.72f,1,(stage-6)/3f);
                        x=point.x*length;
                        y=Max(.085f,(point.y+form.Bend*.016f*u)*length);
                        if(form.Family==0||form.Family==3||form.Family==5||form.Family==6){x*=.63f;y*=.33f;}
                        if(form.Family==2){x*=.78f;y*=.65f;}
                        if(form.Family==8){x*=.68f;y*=.46f;}
                        x*=.48f+.52f*show;
                    }
                    var d=new Vector3(s*x*(i==0?.89f:1)+.066f*Sin(t+2*u)*u,
                        y*(i==0?.71f:1)+u*.085f*Cos(t+u),
                        (i==0?.10f:-.28f)*Sin(u*PI*.86f)+u*.125f*Sin(t+u));
                    if(gesturing){
                        var g=Vector3.Lerp(lead,trail,u)*show;
                        d.x+=u*(s*(.21f*g.z-.13f*u*g.x)+.19f*u*g.y);
                        d.y+=u*u*(.22f*g.x+.26f*g.z-.09f*s*g.y);
                        d.z+=u*(1-u)*(.46f*g.x-.61f*g.z);
                    }
                    if(LabPet){
                        float sweep=t*1.83f-4.17f*u+i*.54f;
                        d.y+=u*u*(.145f+.102f*Sin(sweep));
                        d.x+=s*u*(.095f*Cos(sweep)+.064f);
                        d.z+=u*.148f*Cos(t-u*3.14f);
                    }
                    float tuck=SmoothStep(0,1,curl);
                    tail[j]=tail[0]+Vector3.Scale(d,new Vector3(1-.49f*tuck,1-.74f*tuck,1));
                }
            }
        }
        public void Step(float dt,Vector3 head,Vector3 scale,Quaternion rotation,Vector3 foot,float display,float eat,Vector3 apple)
        {
            if(dt<=0)return;
            clock+=dt;
            FollowGesture(dt);
            Targets(head,scale,rotation,foot,display,eat);
            MaxStretch=1;
            float damping=Exp(-dt*10.2f);
            for(int i=0;i<Count/4;i++){
                var a=chains[i];
                var p=a.pos;
                var r=a.rest;
                p[0]=r[0];
                for(int j=1;j<=4;j++){
                    if(initialize)a.prev[j]=p[j]=r[j];
                    a.lengths[j]=Max(.01f,(r[j]-r[j-1]).magnitude);
                    var velocity=(p[j]-a.prev[j])*damping;
                    a.prev[j]=p[j];
                    float strength=(i<2?190:i<6?285:155)*(1.34f-.112f*j);
                    var force=(r[j]-p[j])*strength;
                    if(Held==i*4+j-1){
                        force+=Vector3.ClampMagnitude(Target-p[j],.90f)*1620;
                        velocity*=.76f;
                    }
                    p[j]+=velocity+force*(dt*dt);
                }
                for(int pass=0;pass<4;pass++)for(int j=4;j>0;j--){
                    var v=p[j]-p[j-1];float length=v.magnitude;
                    if(length<1e-5f)continue;
                    var error=v*(1-a.lengths[j]/length);
                    p[j]-=j==1?error:.5f*error;
                    if(j>1)p[j-1]+=.5f*error;
                }
                for(int j=1;j<=4;j++){
                    float len=a.lengths[j];
                    var u=p[j]-p[j-1];
                    if(u.sqrMagnitude<1e-8f)u=r[j]-r[j-1];
                    u=u.normalized*len;
                    if(j>1){
                        var preceding=(p[j-1]-p[j-2]).normalized;
                        if(Vector3.Dot(preceding,u)<-.54f*len)
                            u=Vector3.RotateTowards(preceding*len,u,2.14f,0);
                    }
                    // The light drop hangs beneath the end of the stalk.
                    float ground=i>=6?.085f:!LabPet&&i<2&&j==4?(i==0?.215f:.27f):.047f;
                    if(p[j-1].y+u.y<ground){
                        float height=Clamp(ground-p[j-1].y,-len,len);
                        u.y=0;
                        if(u.sqrMagnitude<1e-8f)u=Vector3.right;
                        u=u.normalized*Sqrt(Max(0,len*len-height*height));u.y=height;
                    }
                    p[j]=p[j-1]+u;
                    MaxStretch=Max(MaxStretch,u.magnitude/len);
                }
            }
            initialize=false;
        }

        void Tube(Surface g,Chain a,int sign=0)
        {
            bool tail=sign!=0;
            Vector3 across=Vector3.right;
            Vector3 Curve(float f)=>tail&&(form==null||(form.Tail==0 && (form.Family==7||form.Family==10)))?a.Spiral(f,sign):a.Evaluate(f);
            for(int row=0;row<=TubeRows;row++){
                float u=row/(float)TubeRows;
                var p=Curve(u);
                var dir=(Curve(u+.006f)-Curve(u-.006f)).normalized;
                var right=Vector3.Cross(dir,Vector3.forward);
                if(right.sqrMagnitude>.0001f)across=right.normalized;
                var front=Vector3.Cross(dir,across);
                float width;
                if(tail){
                    float shoulder=Exp(-Pow((u-.37f)*6f,2));
                    width= (.012f+.094f*SmoothStep(0,1,6*u)+.045f*shoulder)
                        * (.035f+.965f*SmoothStep(0,1,(1-u)*2.85f))*(sign>0?1:.68f);
                }else{
                    width=(.0155f+.033f*(1-u)+.355f*Pow(1-u,13)+.008f*Pow(u,7))
                            *(1-.73f*SmoothStep(0,1,25*u-24));
                }
                if(form!=null){
                    if(tail){
                        width*=.86f+.64f*form.Weights[0]/10000;
                        if(form.Tail==3 || form.Tail==4)
                            width+=.12f*Exp(-Pow((u-.73f)*8,2));
                        p.y=Max(width+.018f,p.y);
                    }else width*=1+.17f*form.Antenna*SmoothStep(0,1,u*5);
                }
                float slope=0;
                if(LabPet){
                    float v=1-u;
                    if(!tail){
                        // Build the drop into the last tube rings instead of
                        // attaching a second, articulated lantern.
                        float point=InverseLerp(0,6,stage);
                        float end=Clamp01((1-u)*6);
                        float bead=Sqrt(1-(end-1)*(end-1));
                        float thick=.16f+.018f*(form?.Cheek??0);
                        float taper=.031f+thick*v*v;
                        float tip=Exp(-89*(u-.924f)*(u-.924f));
                        float droplet=stage==1?.078f:stage==2?.056f:.045f;
                        width=(taper+droplet*tip)*bead*(1-point)
                            +(.006f+.082f*v+thick*v*v)*point;
                        slope=.23f*v+.38f*(1-bead);
                    }else{
                        width=(.004f+.18f*v*(1+.12f*Sin(6*u+clock)))
                            *(1+.18f*(form?.Mantle??1))*(sign>0?1:.78f);
                        p.y=Max(.017f+width,p.y);
                        slope=.104f;
                    }
                }
                if(tail)p.y=Max(.024f,p.y);
                for(int j=0;j<=Sides;j++){
                    var n=across*around[j].x+front*around[j].y;
                    int index=row*(Sides+1)+j;
                    g.v[index]=p+n*width;g.n[index]=LabPet?(n+dir*slope).normalized:n;
                }
            }
            g.Update();
        }
        // A pair of cubic handles plus a tip in skull coordinates. The first
        // spine is a defining silhouette even at the first evolution. Later
        // generations grow a shorter counter-curve and a lower, flexible barb.
        static void Bone(int family,int rib,out Vector2 first,out Vector2 second,out Vector2 tip){
            switch(family){
                case 0: // high, hooked shoulders
                    first=new(.54f,.07f);second=new(1.66f,.48f);tip=new(1.24f,1.45f);break;
                case 1: // two sweeps trailing a runner
                    first=new(.84f,-.37f);second=new(1.49f,-.18f);tip=new(1.95f,.81f);break;
                case 2: // an arch and a loose descending curl
                    first=new(.75f,.78f);second=new(2.28f,.25f);tip=new(1.4f,-.93f);break;
                case 3: // raised ribs either side of a short shell
                    first=new(.65f,.04f);second=new(1.28f,1.18f);tip=new(.86f,2.41f);break;
                case 4:
                    first=new(.54f,.83f);second=new(1.5f,.21f);tip=new(1.62f,1.53f);break;
                case 5:
                    first=new(1.24f,.20f);second=new(.40f,1.50f);tip=new(1.23f,2.06f);break;
                case 6:
                    first=new(.83f,-.38f);second=new(1.43f,-.07f);tip=new(1.87f,1.28f);break;
                case 7:
                    first=new(-.06f,.93f);second=new(1.06f,1.18f);tip=new(1.77f,1.48f);break;
                case 8:
                    first=new(1.02f,.44f);second=new(1.58f,-1.99f);tip=new(1.79f,-.58f);break;
                case 9:
                    first=new(1.65f,.06f);second=new(1.81f,1.77f);tip=new(.13f,2.22f);break;
                default:
                    first=new(1.88f,-1.32f);second=new(2.25f,1.21f);tip=new(1.26f,1.12f);break;
            }
            if(rib==1){
                first=new(.77f,first.y*.52f+.14f);
                second=new(1.57f,-.76f);
                tip=new(1.67f,-.27f);
                if(family is 1 or 7 or 8)tip.y=-.94f;
                if(family is 2 or 5 or 10){second.y=1.34f;tip=new(.91f,1.39f);}
                if(family is 3 or 6 or 9){second.y=.49f;tip=new(1.93f,1.03f);}
            }else if(rib==2){
                first=new(1.04f,-.29f);second=new(.49f,-.65f);
                tip=new(1.27f,-.98f);
                if(family is 3 or 6 or 9)tip.y=-.28f;
            }
        }
        readonly Vector3[] spinePath=new Vector3[25]; // up to 24 WebRows
        void LiquidSpines(int side,Vector3 head,Vector3 scale,Quaternion rotation,float display){
            int s=side==0?-1:1;
            var web=ribbons[side];
            var socket=WebOrigin(head,scale,rotation,s);
            var q=Quaternion.Slerp(Quaternion.identity,rotation,.36f);
            float show=Clamp01(display);
            // A single quill needs to break the outline even on a broad head.
            float reach=(stage==2?.38f:.12f+.100f*stage)*(1+form.Side*s*.008f);
            float power=form.Weights[0]*.0001f, speed=form.Weights[1]*.0001f;
            float wit=form.Weights[2]*.0001f, armour=form.Weights[3]*.0001f;
            float breadth=.91f+.12f*speed+.13f*wit+.005f*form.Spread+.02f*form.Crest;
            float height=.86f+.16f*armour+.095f*power+.042f*form.Frame;
            float radius=.14f+.19f*power+.24f*armour+.062f*wit+.009f*form.Edge;
            // The moth's first pair opens into short folded leaves before
            // straightening into the longer needles at E3. Keep the sockets
            // buried and leave the ear tips free to flick independently.
            bool mothBud=stage==2 && PetBuild==7;
            // Keep the first soft fork small, sweep it into a full barb,
            // then separate it before a third stem grows from the nape.
            var path=spinePath;
            for(int rib=0;rib<Spines;rib++){
                Bone(PetBuild,rib,out var first,out var second,out var tip);
                // Alternate a tall dorsal comb with side-facing swept blades.
                // Tips are inherited, not a universal third trailing tendril.
                if((form.Mantle&1)==0){
                    first=new(.33f,.31f-rib*.12f);
                    second=new(.57f+rib*.70f,1.22f-.28f*rib);
                    tip=new(.09f+.89f*rib,1.59f-.57f*rib+.08f*form.Crest);
                }
                if(mothBud){
                    first+=new Vector2(.30f,.16f);
                    second.y+=.22f;
                }
                if(stage==5 && rib==1){
                    first*=.84f;second*=.68f;tip*=.74f;
                }else if(stage==6 && rib==1){
                    second.y+=.38f;tip.y+=.30f;
                    second.x*=1.13f;tip.x-=.31f;
                }else if(stage>=5 && rib==2){
                    second.x+=.64f;tip.x+=.53f;
                    second.y-=.21f;
                }
                float phase=side*.69f+1.97f*rib+clock*(2.52f+.74f*speed);
                float arch=Sin(phase*.85f);
                second.y+=.012f*form.Bend+.116f*arch;
                second.x+=.048f*form.Mantle;
                tip.y+=.087f*(form.Edge-1.5f);
                tip.x+=.062f*(form.Antenna-2);
                var spring=chains[side+(Full&&rib>0?4:2)];
                for(int row=0;row<=WebRows;row++){
                    float u=row/(float)WebRows,v=1-u;
                    var bone=3*v*v*u*first+3*v*u*u*second+u*u*u*tip;
                    var g=Vector3.Lerp(lead,trail,u)*show;
                    float wave=Sin(phase-4.61f*u);
                    float x=bone.x*reach*breadth*(.33f+.67f*show)+u*u*(.09f*wave+.22f*g.z+.08f*s*g.y);
                    float y=bone.y*reach*height*(.52f+.48f*show)+u*u*(.15f*g.x-.09f*s*g.y+.08f*wave+.11f*g.z);
                    float z=u*(.36f+.16f*rib+.137f*wave-.19f*g.z)+.29f*Sin(PI*u);
                    var p=socket+q*new Vector3(s*x,y,z);
                    if(stage>=3){
                        int j=Min((int)(u*Steps),Steps-1);
                        Vector3 Drift(int k)=>spring.render[k]-spring.rest[k];
                        p+=Vector3.ClampMagnitude(Vector3.Lerp(Drift(j),Drift(j+1),u*Steps-j),.36f)*(.63f*show);
                    }
                    p.y=Clamp(p.y,.244f-.19f*u,4.17f);
                    // Fold a long outstretched tip gradually so the camera
                    // still sees a curve as the whole pet banks on screen.
                    p.x=Sign(p.x)*Tip(Abs(p.x),stage<6?1.45f:1.92f);
                    path[row]=p;
                }
                float thickness=radius*reach*(1-.21f*rib)*(.53f+.47f*show);
                thickness=Max(thickness,(.26f-.032f*rib)*reach);
                var across=Vector3.right;
                for(int row=0;row<=WebRows;row++){
                    float u=row/(float)WebRows;
                    var tangent=(path[Min(row+1,WebRows)]-path[Max(row-1,0)]).normalized;
                    var lateral=Vector3.Cross(tangent,Vector3.forward);
                    if(lateral.sqrMagnitude>1e-5f)across=lateral.normalized;
                    var front=Vector3.Cross(tangent,across);
                    float r=.002f+thickness*(1-u)*(1+(.22f+.70f*reach)*Sin(PI*u)+.09f*Sin(16*u-phase));
                    if(mothBud){
                        float leaf=4*u*(1-u);
                        r+=.60f*reach*show*u*leaf*leaf;
                    }
                    for(int j=0;j<=Sides;j++){
                        int k=row*(Arc+1)+rib*(Sides+1)+j;
                        var x=across*around[j].x;
                        var z=front*around[j].y;
                        web.v[k]=path[row]+r*(x+.78f*z);
                        web.n[k]=(.78f*x+z+.09f*tangent).normalized;
                    }
                }
            }
            web.Update();
        }

        void Lantern(Surface bulb,Surface glow,Vector3 anchor,float radius)
        {
            anchor+=Vector3.up*radius*.48f;
            var bottom=anchor-Vector3.up*radius*1.91f;
            for(int row=0;row<=Lat;row++){
                float u=row/(float)Lat;
                float a=(.5f-u)*PI;
                float y=Sin(a);
                float width=Cos(a)*(.91f-.41f*y);
                float ny=Sin(a)*(.91f-.41f*y)+.41f*Cos(a)*Cos(a);
                var center=anchor-Vector3.up*(radius*(1-y)*1.43f);
                for(int j=0;j<=Sides;j++){
                    int k=row*(Sides+1)+j;
                    var radial=new Vector3(around[j].x,0,around[j].y);
                    bulb.n[k]=(radial*Cos(a)*1.43f+Vector3.up*ny).normalized;
                    bulb.v[k]=center+radius*width*radial;
                }
            }
            bulb.Update();
            for(int k=0;k<4;k++){
                glow.v[k]=bottom+new Vector3((k%2*2-1)*4.8f,(k/2*2-1)*4.8f,-1.05f)*radius;
                glow.n[k]=Vector3.back;
            }
            glow.Update();
        }

        // A cubic arc between successive radial ribs. The first adult arc hooks
        // inward like a crest, the last turns down past the jaw.
        static readonly Vector2[] mantleEdge={
            new(0,1.82f),
            new(.05f,1.30f), new(.84f,2.03f), new(.39f,2.105f),
            new(.71f,2.17f), new(1.08f,1.78f), new(1.32f,1.80f),
            new(1.48f,1.43f), new(1.51f,1.15f), new(1.83f,1.29f),
            new(1.71f,.96f), new(2.015f,.88f), new(1.985f,.33f),
            new(1.68f,.54f),new(1.88f,-.12f),new(1.59f,-.32f),
            new(1.38f,-.11f),new(.86f,-.46f),new(.70f,-.86f)
        };
        // The cloak travels around the shoulders and closes in front under the
        // chin. Both the simulated ribs and the membrane use this curved profile.
        static readonly Vector2[] cloak={
            new(0,.51f),
            new(.26f,.48f),new(.42f,.47f),new(.70f,.36f),
            new(.91f,.27f),new(1.13f,.025f),new(1.22f,-.19f),
            new(1.32f,-.39f),new(1.51f,-.70f),new(1.37f,-.84f),
            new(1.31f,-.71f),new(1.18f,-.87f),new(1.05f,-.97f),
            new(.93f,-.81f),new(.72f,-.86f),new(.55f,-.975f),
            new(.47f,-.85f),new(.20f,-.83f),new(.015f,-1.10f)
        };
        static Vector3 Wrap(Vector2 edge,float u,float v,int side,float flutter){
            float front=SmoothStep(0,1,(v-.32f)*1.56f);
            float arch=Sin(PI*u);
            return new Vector3(side*((edge.x-.30f)*u+(.195f+.43f*front)*arch),
                (edge.y+flutter)*u+(.19f-.046f*front)*arch,
                (.276f-1.39f*front+flutter*1.85f)*u+(.19f-.39f*front)*arch);
        }
        static readonly Vector2[] juvenileEdge={
            new(.68f,1.27f),
            new(1.05f,1.48f),new(.94f,.78f),new(1.26f,.99f),
            new(1.54f,.82f),new(1.39f,.57f),new(1.61f,.33f),
            new(1.29f,.52f),new(1.68f,-.05f),new(1.45f,-.37f),
            new(1.36f,-.12f),new(1.12f,-.46f),new(.91f,-.62f)
        };
        static readonly Vector2[] hatchlingEdge={
            new(.47f,.47f),
            new(.87f,.48f),new(1.10f,.25f),new(1.18f,-.075f),
            new(1.04f,.018f),new(.91f,-.25f),new(.89f,-.34f)
        };
        static Vector2 Edge(Vector2[] points,float f){
            int i=Min(points.Length-4,3*(int)f);
            float t=f-i/3, u=1-t;
            return (points[i]*u+3*points[i+1]*t)*u*u+(3*points[i+2]*u+points[i+3]*t)*t*t;
        }
        // Ease towards the glass clearance envelope without clipping the tips flat.
        static float Tip(float x,float edge){
            float over=Max(0,x-edge);
            return Min(x,edge)+over/(1+3.2f*over);
        }
        void LivingFin(int side,Vector3 head,Vector3 scale,Quaternion rotation,float display)
        {
            int s=side==0?-1:1;
            float show=Clamp01(display);
            var q=Quaternion.Slerp(Quaternion.identity,rotation,.29f);
            var socket=WebOrigin(head,scale,rotation,s);
            var web=ribbons[side];
            float width=Lerp(.23f,1,show)*Lerp(1,scale.x,.23f);
            float height=Lerp(.41f,1,show)*Lerp(1,scale.y,.22f);
            var upper=chains[side+2];
            var lower=chains[side+4];
            for(int col=0;col<=Arc;col++)ripple[col]=Sin(clock*1.84f+col*(5.22f/Arc)+side*.45f);
            for(int row=0;row<=WebRows;row++){
                float u=row/(float)WebRows;
                int j=Min((int)(u*4),3);
                float t=u*4-j;
                Vector3 Drift(Chain a)=>Vector3.Lerp(a.render[j]-a.rest[j],a.render[j+1]-a.rest[j+1],t);
                Vector3 up=stage>=3?Drift(upper):default;
                Vector3 down=Full?Drift(lower):up;
                // Curved fan from a fixed seam, with more flare on the leading
                // edge. Evaluate the gesture once per row, not per vertex.
                var g=Vector3.Lerp(lead,trail,u)*show*u;
                float span=width*(1+.06f*g.x+.082f*g.z+.05f*s*g.y);
                float raise=.17f*g.x+.14f*g.z-.095f*s*g.y;
                float curl=u*(.16f*g.x+.21f*g.z+.11f*s*g.y);
                for(int col=0;col<=Arc;col++){
                    int index=row*(Arc+1)+col;
                    var p=pattern[side*PanelSize+index];
                    float v=col/(float)Arc;
                    float swing=ripple[col]*u;
                    float x=p.x*span;
                    float y=(p.y+.046f*swing)*height+raise*x;
                    float z=p.z+.10f*swing-curl*(1.25f-v);
                    var sway=Vector3.Lerp(up,down,SmoothStep(0,1,(v-.32f)*2));
                    var point=socket+q*new Vector3(s*x,y,z)+sway*show;
                    point.y=Max(.019f,point.y);
                    web.v[index]=point;
                }
            }
            web.Update(true);
        }
        void Membrane(int side,Vector3 head,Vector3 scale,Quaternion rotation,float display,float eat)
        {
            int s=side==0?-1:1;
            var web=ribbons[side];
            var origin=WebOrigin(head,scale,rotation,s);
            bool grown=stage>=9;
            float show=Clamp01(display), fold=1-show;
            float wrap=grown?SmoothStep(0,1,fold):0;
            var q=Quaternion.Slerp(Quaternion.identity,rotation,grown?.28f:.76f);
            var span=Vector3.Lerp(Vector3.one,scale,.30f);
            var top=chains[side+2];var lower=chains[side+4];
            for(int col=0;col<=Arc;col++){
                float v=col/(float)Arc;
                float rays=grown?6:stage==0?2:4;
                float scallop=Pow(Abs(Sin(PI*v*rays)),.65f);
                float sweep=Sin(v*2.43f);
                Vector2 edge=Edge(grown?mantleEdge:stage==0?hatchlingEdge:juvenileEdge,v*rays);
                Vector2 tucked=wrap>0?Edge(cloak,v*6):default;
                float x=(edge.x-.30f)*(1-.58f*fold);
                float y=edge.y-fold*(grown?1.04f:stage==0?.23f:.68f)*(.94f-.59f*v);
                if(side==1){
                    if(grown)x*=.95f;
                    else if(stage==3){x*=.70f;y*=.56f;}
                    else x*=.84f;
                }
                float flutter=Cos(clock*1.90f+v*5.2f+.6f*side)*(.012f+.029f*sweep);
                y+=flutter;
                y*=1-.08f*eat;
                for(int row=0;row<=WebRows;row++){
                    float u=row/(float)WebRows;
                    int index=row*(Arc+1)+col;
                    float push=.085f*Sin(PI*u)+.055f*Sin(PI*v*rays)*u+flutter*u*2.5f;
                    var delta=new Vector3(s*(x*u+.13f*Sin(PI*u)*sweep),
                        y*u+.165f*Sin(PI*u)*sweep,
                        .22f*u+.105f*scallop*u+.21f*Sin(PI*u)+push+fold*(.4f-v)*u);
                    if(wrap>0)delta=Vector3.Lerp(delta,Wrap(tucked,u,v,s,flutter),wrap);
                    var p=origin+q*Vector3.Scale(delta,span);
                    if(grown){
                        // Pin the seam between both halves as the mantle opens.
                        float seal=1-SmoothStep(0,1,v*8);
                        float height=Lerp((1.82f-.978f*fold)*(1-.08f*eat),.51f,wrap);
                        Vector3 middle=head+q*new Vector3(0,.02f+u*height*span.y,
                                                             .28f+(delta.z-flutter*u*Lerp(2.5f,1.85f,wrap))*span.z);
                        p=Vector3.Lerp(p,middle,seal);
                    }
                    if(stage!=0){
                        int j=Min((int)(u*4),3);
                        float t=u*4-j;
                        Vector3 sway=Vector3.Lerp(top.render[j]-top.rest[j],top.render[j+1]-top.rest[j+1],t);
                        if(grown){
                            var flex=Vector3.Lerp(lower.render[j]-lower.rest[j],lower.render[j+1]-lower.rest[j+1],t);
                            sway=Vector3.Lerp(sway,flex,SmoothStep(0,1,(v-.33f)*2))*SmoothStep(0,1,v*6);
                        }
                        p+=sway;
                    }
                    p.y=Max(.013f,p.y);
                    web.v[index]=p;
                }
            }
            web.Update(true);
        }
        void Include(Surface surface)
        {
            var box=surface.Bounds;
            Left=Min(Left,box.min.x);
            Right=Max(Right,box.max.x);
        }
        public void Draw(Vector3 head,Vector3 scale,Quaternion rotation,Vector3 foot,float display,float eat,Vector3 apple)
        {
            if(initialize)Step(1f/120,head,scale,rotation,foot,display,eat,apple);
            Retract(root.transform,head,PetGesture.w,ref tucked);
            Targets(head,scale,rotation,foot,display,eat);
            for(int i=0;i<VisibleChains;i++){
                var a=chains[i];
                for(int j=0;j<=4;j++)
                    a.render[j]=i>=Count/Steps?a.rest[j]:a.pos[j]+(a.rest[0]-a.pos[0])*(1-.25f*j);
            }
            for(int i=0;i<2;i++){
                if(i==0)Left=Right=head.x;
                if(Lures)Tube(lures[i],chains[i]);
                if(LabPet && form!=null){
                    if(Spines>0){
                        LiquidSpines(i,head,scale,rotation,display);
                        Include(ribbons[i]);
                    }
                }else{
                    float radius=(i==0?.075f:.106f)*(stage==0?.94f:1);
                    if(form!=null)radius*=form.Family==9?1.41f:1+.22f*form.Cheek;
                    Lantern(lanterns[i],glows[i],chains[i].render[4],radius);
                    if(form!=null)LivingFin(i,head,scale,rotation,display);
                    else Membrane(i,head,scale,rotation,display,eat);
                    Include(lanterns[i]);
                    if(stage>0||i==0)Include(ribbons[i]);
                }
                if(Lures)Include(lures[i]);
                if(Whips){
                    Tube(whips[i],chains[i+6],i==0?-1:1);
                    Include(whips[i]);
                }
            }
        }
    }
}
