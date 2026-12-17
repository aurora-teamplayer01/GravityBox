using UnityEngine;
using static UnityEngine.Mathf;

namespace AlienPet.Abyss
{
    // Family defines the load-bearing shape, inheritance varies it, and the
    // strength of the training signal determines how far each organ develops.
    // All dimensions are in model space. Nothing here writes to the solver.
    internal sealed class BodyPlan
    {
        // Shared by the skin, the 32 core sites and the living tendrils.
        internal static readonly Vector3 FoldCenter=new Vector3(0,1.02f,0);
        public readonly Lineage dna;
        public readonly SpeciesBody monster;
        public readonly Vector3 face;
        public readonly float offset,lift,bite,adult,depth;
        public readonly Color tint,vein;
        public readonly Vector4 visage;
        readonly float foot,girth,curve,mature,intensity,lean,branch,width,reach;
        readonly int kind;
        static readonly Color[] Cool = {
            new(.97f,.10f,.29f),new(.03f,.69f,1f),new(.42f,.20f,1f),new(.99f,.48f,.05f)
        };
        static readonly Color[] Sun = {
            new(1f,.34f,.11f),new(.025f,1f,.68f),new(.96f,.25f,.88f),new(1f,.88f,.23f)
        };
        // Head height, width, height, spinal thickness, spread at contact,
        // forward reach, curve. The weight of the skull sits over different
        // parts of the support polygon for a runner, swimmer and burrower.
        readonly struct Frame
        {
            public readonly float y,w,h,neck,baseWidth,z,sweep;
            public Frame(float y,float w,float h,float neck,float floor,float z,float sweep){
                this.y=y;this.w=w;this.h=h;this.neck=neck;baseWidth=floor;this.z=z;this.sweep=sweep;
            }
        }
        static readonly Frame[] Frames={
            new(1.39f,1.23f,1.09f,1.49f,.84f,-.48f,.06f), // knuckle walker
            new(2.11f,.81f,.84f,.75f,.59f,-.10f,1.11f),   // gliding ray
            new(2.13f,1.05f,1.29f,.71f,.53f,-.08f,.16f),  // bell and arms
            new(.94f,1.02f,.85f,1.48f,1.06f,-.87f,0),     // plated shell
            new(1.76f,.80f,1.19f,1.05f,.68f,-.24f,.45f),  // running stag
            new(1.11f,1.15f,.93f,1.28f,.87f,-.36f,.12f),  // high pincer
            new(1.28f,1.19f,1.00f,1.66f,1.12f,-.59f,0),   // spined rhino
            new(1.72f,.98f,.94f,.87f,.60f,-.14f,.76f),   // night glider
            new(2.32f,.80f,.86f,.85f,.93f,-.16f,1.36f),  // coiled swimmer
            new(1.03f,.87f,1.02f,1.18f,.87f,-.54f,.61f), // spiral shell
            new(1.76f,.95f,1.00f,.88f,.68f,-.14f,.48f)   // eclipse
        };
        public readonly PetAnatomy organs;
        readonly bool lab;
        public BodyPlan(Lineage d,bool labPet=false){
            lab=labPet;
            if(lab)organs=new PetAnatomy(d);
            dna=d;
            if(lab&&d.Species>=0){
                monster=new SpeciesBody(d);
                adult=d.Stage/9f;
                tint=monster.Glow;
                vein=tint;
                visage=monster.Features;
                lift=monster.Lift;
                depth=monster.Depth;
                offset=monster.Offset;
                face=monster.Face;
                bite=.12f+.27f*adult;
                return;
            }
            kind=lab&&d.Stage>0?organs.Build:d.Family;
            adult=d.Stage/9f;
            mature=lab?organs.ReachPercent*.01f:d.Stage==0?0:.48f+.52f*Sqrt(adult);
            // A specialist's share rises from the balanced 25% to 80%. In a
            // dual lineage the pair can earn 80% combined. Avoid saturating early.
            intensity=d.Family<4?InverseLerp(2500,8000,d.Weights[d.Main]):
                d.Family<10?InverseLerp(5000,8000,d.Weights[d.Main]+d.Weights[d.Second]):.62f;
            // A change in sport can steer the new growth without collapsing
            // last season's shoulders or shrinking a mature carapace.
            if(lab)intensity=.80f+.20f*intensity;
            float power=d.Weights[0]*.000125f, agility=d.Weights[1]*.000125f;
            float spark=d.Weights[2]*.000125f, shell=d.Weights[3]*.000125f;
            float warm=Clamp01((d.Warm-10)/80f);
            Color Hue(int i)=>Color.Lerp(Cool[i],Sun[i],warm);
            Color Shift(Color col,float angle){
                Color.RGBToHSV(col,out var h,out var s,out var v);
                return Color.HSVToRGB(Repeat(h+angle/360f,1f),s,v);
            }
            Color baseTint=d.Family==10?Color.Lerp(new(.19f,.73f,1),new(.95f,.51f,.26f),warm):Hue(d.Main);
            tint=Shift(d.Stage==0?new(.07f,.90f,.89f):baseTint,d.Hue*.77f);
            vein=Shift(d.Stage==0?new(1,.54f,.09f):d.Family==10?Hue(d.Mark%4):
                (d.Family<4?Color.Lerp(tint,Hue(d.Second),.39f):Hue(d.Second)),-d.Hue*.56f);

            float born=d.Frame switch{0=>1,1=>-1,2=>.45f,_=>-.27f};
            float rise=d.Stance switch{0=>.11f,1=>-.08f,2=>.04f,_=>-.12f};
            lean=d.Stance is 1 or 2?-1:1;
            branch=Clamp01(.5f+d.Spread/44f+.13f*(d.CatchStyle-.5f));
            var f=Frames[kind];
            float identity=mature*(.56f+.44f*intensity);
            float a=1-identity;
            float Mix(float first,float last)=>a*first+identity*last;
            float broad=.108f*born+.10f*(d.Cheek-.5f);
            face=new Vector3(Mix(.96f,f.w)+broad+.06f*(power-.35f),
                Mix(1,f.h)-.084f*born,1+.09f*(power+spark-.46f));
            lift=Max(.86f,Mix(1.02f+.48f*mature,f.y)+rise*(kind==3?.44f:.87f)
                +.075f*(d.CatchStyle-.5f)+.09f*(agility-shell)*adult);
            offset=kind==8?.48f*identity*lean:kind==9?.43f*identity*lean:
                kind==1?.14f*identity*lean:.11f*lean*(d.Stance==2?.5f:1);
            depth=Mix(-.069f,f.z);
            foot=Mix(.88f,f.baseWidth)-.44f*rise+.043f*born;
            girth=Mix(1,f.neck)-rise*.52f+.052f*born;
            curve=lean*Mix(.46f,f.sweep)*(d.Curve==1?1.10f:.86f);
            bite=Clamp(.023f+.22f*mature+.14f*adult+.48f*power+.072f*agility-.17f*spark,.022f,.84f);
            width=mature*(.42f+.56f*intensity)*(.96f+.06f*born);
            reach=mature*(.27f+.73f*intensity);
            // Eye type, jaw type, active phase and organ strength.
            int eyes=kind switch {2 or 9=>2,1 or 4 or 7=>1,3 or 6=>3,5 or 10=>4,_=>0};
            if(lab && d.Stage>0){
                if(organs.Eyes==1)eyes=2;
                else if(eyes==2 && organs.Eyes!=5)eyes=0;
            }
            int jaw=kind switch {0 or 5 or 6=>1,2 or 9=>2,3 or 8=>3,_=>0};
            visage=new Vector4(eyes,jaw,mature,intensity);
            if(lab){
                // An elastic, heavy nape grows directly out of the ink pool.
                // The first form is a low, broad puddle with an oversized head.
                if(d.Stage==0){
                    face=Vector3.Scale(face,new Vector3(1.17f,1.03f,.99f));
                    lift=1.01f+rise*.44f;
                    depth=-.19f;
                    girth=1.25f;
                    offset*=.50f;
                    foot*=1.12f;
                }else{
                    face=Vector3.Scale(face,new Vector3(kind==2?1.09f:1.045f,.988f,1.06f));
                    girth*=1.14f;
                    lift*=kind==1||kind==8?.94f:1;
                    depth-=.079f;
                    // Long legs hoist the bell, antlers lower the brow, gills
                    // broaden the collar. Keep the feet on the original plane.
                    if(organs.Arms>0){
                        lift=Max(lift,1.31f+.063f*organs.Arms);
                        foot*=.85f;
                        girth*=.93f;
                    }
                    if(organs.Antlers>0)lift=Min(lift,2.18f+.036f*d.Stage);
                    if(organs.Gills>0)girth*=1+.036f*organs.Gills;
                    if(d.Stage>=2){
                        // Leave room for cheek fans and the emerging crown.
                        if(kind==0||kind==3||kind==6||kind==9){
                            float ridge=organs.Gills>0?.76f:.86f;
                            width*=ridge;
                            reach*=.80f;
                            lift+=.15f+adult*.19f;
                        }
                        float growth=InverseLerp(2,9,d.Stage);
                        face*=1+growth*.085f;
                    }
                    if(d.Stage>=4){
                        // Body mass moves to the base on a low stance and up
                        // the neck on a tall one. Keep room for a crown.
                        float pose=(d.Frame-1.5f)*.108f*InverseLerp(3,8,d.Stage);
                        girth*=1-pose;
                        foot*=1-pose*.87f;
                        face=Vector3.Scale(face,new Vector3(1-.55f*pose,1+.54f*pose,1));
                        lift=Max(1.02f,lift+pose*1.42f);
                        if(organs.Features==0){
                            // Brawlers and shells put their final growth into the
                            // trunk, shoulders and jaw instead of a headdress.
                            float heavy=InverseLerp(5,9,d.Stage);
                            width*=1+.16f*heavy;
                            reach*=1+.16f*heavy;
                            face*=1+.12f*heavy;
                            girth*=1+.2f*heavy;
                        }
                    }
                    // The head is large compared to the shoulders on a juvenile.
                    // A pet's own bone span and habits remain visible after a dye.
                    float shoulder=(d.Spread/18f)*.090f+power*.043f;
                    width*=1+shoulder*mature;
                    reach*=1+(.05f*agility+.04f*shell-.025f)*mature;
                    face*=.945f+.055f*mature;
                    girth*=.80f+.20f*mature;
                    // Read one cumulative contribution per molt. Long-term
                    // changes of training survive even if the last sport is tied.
                    girth*=1+(.13f*organs.Muscle+.07f*organs.Plate)/90000;
                    lift+=.18f*organs.Stride/90000;
                    curve*=1+.46f*organs.Curl/90000;
                    foot*=1+.11f*organs.Plate/90000;
                    if(organs.ExtraEyes>0)face=Vector3.Scale(face,new Vector3(1.06f,1.045f,1));
                }
            }
        }
        public void Shape(Vector3[] seeds,int age){
            for(int j=0;monster==null&&j<8;j++){
                var p=seeds[j];
                float theta=j*PI/4f;
                float toe=.13f*Sin((2+dna.Tail%3)*theta+dna.Bend*.1f);
                p.x*=foot*(1+toe);p.z*=foot*(1+toe*.84f);
                seeds[j]=p;
            }
            for(int j=10;monster==null&&j<16;j++){
                var p=seeds[j];
                p.y*=lift/Anatomy.Lift(age);
                float h=Clamp01(p.y/lift);
                p.x=p.x*curve+dna.Side*.006f*Sin(PI*h)+offset*h;
                p.z+=depth*h*.86f;
                seeds[j]=p;
            }
            for(int j=16;j<32;j++){
                var p=seeds[j];
                if(j==16||j==17)p.x*=.92f+.105f*dna.Cheek;
                if(j==18||j==19)p.y+=.052f*(dna.Frame==1?2:dna.Frame==3?-1:0);
                if(lab){
                    // A blunt, rounded muzzle keeps the mouth on a continuous
                    // expanse of skin even on faces with a narrow jaw.
                    if(j>=28){
                        p.x*=j>=30?1.51f:1.6f;
                        p.y+=j>=30?.078f:0;
                        p.z+=.102f;
                    }
                    if(j==26||j==27)p.y-=.054f;
                }
                seeds[j]=Vector3.Scale(p,face);
            }
        }
        public Vector3 Radius(int i,Vector3 r){
            if(i<10)return Vector3.Scale(r,new Vector3(.68f+.32f*foot,1,.75f+.25f*foot));
            if(i<16)return Vector3.Scale(r,new Vector3(girth,Max(1,lift/1.26f),girth));
            if(lab&&i>=28)r.x*=i>=30?1.31f:1.13f;
            return Vector3.Scale(r,face);
        }

        // Smooth extra density strokes use the same liquid field as the 32 rest sites.
        // The root, the contact footprint and the visible head drive every endpoint.
        // Pigment (0,t) belongs to the body. Only the head gets facial coordinates.
        public void Sculpt(LiquidField field,Vector3 head,Quaternion rot,float size,float mass,
                           float flow,float space,float time,Vector4 gesture=default){
            if(mass<=0)return;
            float fold=lab?gesture.w:0;
            float close=SmoothStep(0,1,InverseLerp(0,.75f,flow));
            float wide=Lerp(.59f,1,space);
            float phase=1-close;
            var skull=head/size;
            float scale=size*(1-.32f*close)*(1-.85f*fold);
            void Ink(Vector3 p,Vector3 r,float stripe=0){
                p.x*=wide;
                p=Vector3.Lerp(p,skull,close);
                if(fold>0)p=Vector3.Lerp(p,FoldCenter,fold);
                field.Add(p*size,r*scale,mass,new Vector2(0,stripe));
            }
            void Pearl(Vector3 p,float r,float stripe=0)=>Ink(p,Vector3.one*r,stripe);
            void Stem(Vector3 start,Vector3 control,Vector3 tip,float root,float end,int count,float glow){
                // Use extra samples on long, thin tips so even a hooked taper
                // stays joined when the field grid moves under a breathing pose.
                float tipStep=(tip-control).magnitude*2;
                float baseStep=(control-start).magnitude*2;
                count=Max(count,CeilToInt(Max(tipStep/end,baseStep/root)*1.70f));
                for(int j=0;j<=count;j++){
                    float u=j/(float)count;
                    var p=Vector3.Lerp(start,control,u)*(1-u)+Vector3.Lerp(control,tip,u)*u;
                    Pearl(p,Lerp(root,end,u),glow*(.24f+.76f*u));
                }
            }
            void Horn(Vector3 p,Vector3 mid,Vector3 end,float r,float point,int n){
                if(organs.Antlers>0 || (lab && (organs.Plumes>0 || (organs.Gills>0 && kind!=6))))return;
                if(lab){
                    float bud=.32f+.68f*mature;
                    mid=p+(mid-p)*bud;end=p+(end-p)*bud;
                    r*=.51f+.49f*mature;point*=.51f+.49f*mature;
                }
                Vector3 World(Vector3 local)=>skull+rot*Vector3.Scale(local,face);
                Stem(World(p),World(mid),World(end),r,point,n,.86f);
            }
            if(lab){
                // Two asymmetric streams run from the supporting puddle up to
                // the nape. Multiply their amplitude by the expressed pose.
                float curl=.035f+.095f*gesture.z+.068f*Abs(gesture.y);
                for(int s=-1;s<=1;s+=2){
                    float spread=(.46f+.16f*adult)*foot;
                    var a=new Vector3(spread*s,.123f,.057f);
                    var b=skull+rot*new Vector3(s*.47f,-.09f,.13f);
                    var crook=new Vector3(s*(spread+.076f+curl*Sin(time*3.9f+s*1.4f)),
                        skull.y*.43f,.19f-.115f*gesture.x);
                    Stem(a,crook,b,.40f,.28f,6,.62f);
                }
            }
            if(dna.Stage==0){
                for(int s=-1;s<=1;s+=2)Pearl(skull+rot*new Vector3(s*.50f,.26f,.04f),.41f);
                return;
            }
            float liftY=skull.y;
            float bodyY=liftY/lift;
            float arch=.82f+.25f*branch;
            float massScale=lab?.32f+.68f*mature:1;
            float spanScale=lab?.16f+.84f*mature:1;
            // A central stroke carries the neck as it sweeps away from the base.
            for(int j=1;j<9;j++){
                float h=j*.1f;
                float bend=.146f*h-(.292f+.113f*(dna.Stage<6?1:2))*Sin(h*PI);
                var p=new Vector3(skull.x*h+bend*curve,liftY*h,depth*h+.096f);
                Pearl(p,.39f+.10f*girth,.45f);
            }
            if(kind==3 || kind==6 || kind==9){
                float high=(kind==3?1.16f+.51f*branch:kind==6?1.12f+.15f*dna.Frame:1.08f+.16f*dna.Crest)*reach;
                float dome=(kind==9?.92f:kind==3?1.02f:1.34f)*width;
                // The back rises behind the head, leaving the eyes forward of the armour.
                for(int k=0;k<3;k++){
                    float u=k*.5f;
                    Ink(new Vector3(-offset*u,.46f+high*u*.88f,.24f+.12f*u),
                        new Vector3((.89f+dome)*(1-.21f*u),1.04f+.39f*high,1.31f-.14f*u)*(.57f+.43f*massScale),.26f+.32f*k);
                }
            }
            if(kind==2)
                Ink(skull+new Vector3(0,.35f*reach,.11f),new Vector3(.96f,1.25f*width,.94f),.68f);
            if(kind==6&&(!lab || dna.Crest%2==0))
                Horn(new(0,.25f,-.32f),new(0,.7f,-.66f),new(0,.3f+1.22f*reach,-.73f),.56f,.21f,10);
            for(int s=-1;s<=1;s+=2){
                float wobble=.052f*Sin(2*time+s)*phase;
                if(lab)wobble+=phase*(gesture.x*.055f+gesture.z*.11f*Sin(time*4+s));
                float variant=((lab?dna.Mantle:dna.Edge)-1.5f)/3;
                float sideSize=1+s*dna.Side*.014f;
                if(lab && (kind==0||kind==5)){
                    // A dominant raised claw or fist grows on the same side
                    // after every molt. A low guard keeps two heavy hands.
                    float sign=dna.Side<0?-1:1;
                    float bias=(.05f+.012f*Abs(dna.Side))*SmoothStep(0,1,InverseLerp(4,9,dna.Stage));
                    sideSize*=1+sign*s*bias;
                }
                float bulk=Lerp(.59f,1,intensity)*(.91f+.17f*branch);
                if(lab&&kind==0)bulk*=massScale*(organs.Features==0?.95f:.85f)*(.64f+.36f*sideSize);
                float w=width*sideSize, h=reach*(.76f+.42f*branch);
                if(lab&&kind==0)h*=sideSize;
                if(lab){
                    w*=1+.056f*gesture.z+.025f*s*gesture.y;
                    h*=1+.09f*gesture.z+.047f*gesture.x;
                }
                if(kind==6||kind==3){w=Min(w,1.03f);h=Min(h,1.06f);}
                float horn=.80f+.085f*dna.Crest;
                var shoulder=new Vector3(.35f*s,.65f*liftY,.042f);
                var low=new Vector3(.42f*s,.26f,.084f);
                switch(kind){
                    case 0: // A broad chest, weighted knuckles and upswept tusks.
                        float apex=.57f+(.60f+.33f*branch)*h*bodyY;
                        var elbow=new Vector3(s*(.50f+.72f*w),apex+.19f+wobble,.04f);
                        var fist=new Vector3(s*(.48f+(.94f+.21f*variant)*w),.40f*bulk,-.43f);
                        // A high guard and a grounded fist must read differently
                        // even with the same eye count and the same coat.
                        bool guard=lab && (dna.Stance==1 || dna.Stance==3);
                        if(guard){
                            elbow=new Vector3(s*(.65f+.63f*w),.47f*bulk,.08f);
                            fist=new Vector3(s*(.45f+.39f*spanScale+.58f*w),.29f+.40f*spanScale+.91f*h+wobble,-.26f);
                        }
                        Stem(shoulder,new Vector3(s*.94f,elbow.y+.48f*w,.12f),elbow,.91f*bulk,1.02f*bulk,6,.45f);
                        Stem(elbow,elbow+new Vector3(.34f*s,guard?.47f:-.23f,-.25f),fist,.86f*bulk,.73f*bulk,8,.72f);
                        Ink(fist,new Vector3(.89f,.75f,.88f)*bulk,.78f);
                        for(int k=-1;k<=1;k++)
                            Ink(fist+new Vector3(k*.228f,guard?.24f:-.11f,-.35f)*bulk,new Vector3(.31f,.46f,.39f)*bulk,.55f+k*.18f);
                        if(intensity>.34f && (!lab||(dna.Stage>=4 && !guard && dna.Crest%2==0))){
                            float flare=dna.Crest switch {1=>.24f,2=>.82f,3=>.18f,_=>.53f};
                            float tipH=dna.Crest==2?.64f:1.14f;
                            Horn(new(s*.43f,.16f,0),new(s*(.54f+.76f*w),.19f,.11f),
                                new(s*(.49f+flare*w),.42f+tipH*h*horn,.11f),.52f,.27f,16);
                        }
                        if(!guard && intensity>.67f && dna.Crest!=2 && dna.Stage>=5)
                            Stem(elbow,elbow+new Vector3(.13f*s,.54f,.06f),
                                elbow+new Vector3((.39f+.31f*variant)*s,.47f+.38f*branch,.16f),.44f,.195f,7,.87f);
                        break;
                    case 1: // Streamlined fins folded back from the temples.
                        Horn(new(.42f*s,.14f,.03f),new(.72f*s,.24f,.36f),
                            new(s*(.47f+.65f*w),.25f+(.49f+.41f*variant)*h,.79f),.36f,.22f,10);
                        if(intensity>.67f && dna.Crest!=3)
                            Horn(new(.16f*s,.24f,.12f),new(.11f*s,.68f,.54f),
                                new((.10f+.44f*branch)*s,.85f+.27f*horn,.89f),.4f,.19f,9);
                        break;
                    case 2: // A bell with paired, rippling tendrils hanging below.
                        if(lab)break;
                        for(int k=0;k<(intensity>.42f?2:1);k++){
                            float span=(.70f+(.56f+.26f*variant)*k)*w;
                            var anchor=skull+new Vector3(.43f*s,-.14f,.10f);
                            var tip=new Vector3(s*(.39f+span+wobble),.35f+(.40f+.47f*variant)*k+wobble,-.27f+.42f*k);
                            Stem(anchor,new Vector3(s*(.45f+span*1.23f),liftY*.69f,.34f-k*.48f),tip,
                                .34f,.216f,15,.76f);
                            Stem(tip,tip+new Vector3(-s*.07f,-.21f,.02f),
                                tip+new Vector3(-(.26f+.30f*branch)*s,.12f,.13f),.22f,.18f,5,.92f);
                        }
                        break;
                    case 3: // Shell, four short feet and a scalloped crest.
                    case 6:
                    case 9:
                        for(int k=0;k<2;k++){
                            float x=(.43f+(k==0?.56f:.86f)*w)*s;
                            var toe=new Vector3(x,.235f,k==0?-.59f:.48f);
                            Stem(low,toe+new Vector3(s*.17f,.56f,.04f),toe,.54f*massScale,.48f*massScale,6,.54f);
                            Ink(toe,new Vector3(.67f,.43f,.65f)*massScale,.83f);
                        }
                        if(kind==9)break;
                        if(lab&&kind==6&&(dna.Crest%2)==1){
                            // Wide cheek shields with two upturned tusks,
                            // alternative to the central nasal horn.
                            var tusk=new Vector3(s*(.39f+.43f*spanScale+.61f*w),.48f,-.39f);
                            Stem(low,new Vector3(1.22f*s*spanScale,.60f,-.17f),tusk,.7f*massScale,.56f*massScale,7,.68f);
                            Stem(tusk,tusk+new Vector3(.62f*s,.35f,-.10f),
                                 tusk+new Vector3(.26f*s,.59f*spanScale+.92f*h,-.11f),.55f*massScale,.19f*massScale,8,.95f);
                            break;
                        }
                        if(kind==3 && dna.Stage>=4){
                            // Each row adds a pair of thicker outer shell scutes.
                            var center=new Vector3(0,.62f,.22f);
                            for(int k=0;k<1+(dna.Stage>=6?1:0)+(dna.Stage>=8?1:0);k++){
                                var edge=new Vector3(s*(.77f+.40f*k)*w,.49f+(.81f-.26f*k)*h,-.13f);
                                Stem(center,(center+edge)*.5f+new Vector3(0,.22f,0),edge,.61f,.63f,5,.64f);
                            }
                        }
                        if(lab&&dna.Stage<3)break;
                        int rows=kind==6?(2+dna.Mantle%2):(intensity>.65f?2+dna.Edge%2:intensity>.34f?2:1);
                        for(int k=0;k<rows;k++){
                            float a=kind==6?.26f+1.17f*k/(rows-1):.23f+1.20f*(k+.08f)/Max(1,rows-1);
                            var dir=new Vector3(s*Sin(a),Cos(a),0);
                            var from=new Vector3(0,.75f,.37f)+dir*(.27f+.6f*w);
                            var up=from+dir*(.32f+(.63f+.12f*k)*h);
                            if(kind==3){
                                float bulge=1.03f+.31f*variant+.20f*Sin(dna.Mantle*2.7f+k*2.1f);
                                up=from+dir*(.18f+.77f*h*bulge);
                                up.y+=(.17f+.09f*dna.Crest)*h;
                                up.x*=1+.09f*(dna.Frame-1.5f);
                                up.z-=.40f;
                            }else{
                                up.y+=.73f*variant+.06f*dna.Crest;
                                up.x+=.43f*s*variant;
                            }
                            Stem(from,Vector3.Lerp(from,up,.55f)+new Vector3(0,.15f,.12f),up,
                                .70f*massScale,(kind==3?.69f:.24f)*massScale,8,.82f);
                        }
                        break;
                    case 4: // A sprinter with raised branching prongs.
                        var root=new Vector3(.30f*s,.27f,.12f);
                        var fork=new Vector3(s*(.35f+(.52f+.40f*branch)*w),.37f+(.40f+.14f*dna.Mantle)*h,.15f);
                        Horn(root,new(.75f*s,.40f,.20f),fork,.40f,.31f,8);
                        Horn(fork,fork+new Vector3(.44f*s,.12f,.14f),fork+new Vector3((.34f+.40f*branch)*s,(.59f-.27f*variant)*h,.09f),.32f,.18f,6);
                        Horn(fork,fork+new Vector3(-.31f*s,.23f,.13f),fork+new Vector3(-.26f*s,(.48f+.45f*variant)*h,.16f),.30f,.19f,6);
                        Stem(shoulder,new Vector3(1.16f*s*spanScale,.99f,.28f),new Vector3(.82f*s*spanScale,.18f,-.22f),.52f*massScale,.33f*massScale,8,.66f);
                        break;
                    case 5: // Two open claws on raised elbows.
                        var bend=new Vector3(s*(.47f+(.94f+.21f*variant)*w),.44f,.16f);
                        var claw=new Vector3(bend.x,.42f+.76f*spanScale+.30f*reach,-.08f);
                        Stem(low,bend-new Vector3(0,.29f,.02f),bend,.43f*massScale,.44f*massScale,6,.45f);
                        Stem(bend,bend+new Vector3(s*.47f,.38f,.08f),claw,.47f*massScale,.64f*massScale,7,.59f);
                        for(int k=-1;k<=1;k+=2)
                            Stem(claw,claw+new Vector3((.62f+.37f*variant)*s*k,.51f,.04f)*spanScale,
                                claw+new Vector3((.14f+.24f*branch)*s*k,(.38f*spanScale+.77f*h)*(k==1?1.19f:.86f)*sideSize,.06f),.59f*massScale,.21f*massScale,9,.91f);
                        break;
                    case 7:
                        Horn(new(.39f*s,.21f,0),new(s*.62f,.55f,.13f),
                            new(s*(.50f+(.29f+.38f*variant)*w),.4f+.68f*h*horn,.16f),.4f,.22f,9);
                        break;
                    case 8: // Low curled flippers under a high, arched neck.
                        var upturn=new Vector3(s*(.45f+1.07f*w),.23f,.14f);
                        Stem(low,upturn-new Vector3(0,.15f,.02f),upturn,.65f*massScale,.40f*massScale,7,.82f);
                        Stem(upturn,upturn+new Vector3(.62f*s,.41f,.24f),upturn+new Vector3(s*(.03f+.53f*variant),1.32f*h*sideSize,.21f),.44f*massScale,.23f*massScale,13,.94f);
                        break;
                    default:
                        Horn(new(.42f*s,.18f,.034f),new(.79f*s,.6f,.14f),new((.21f+.24f*variant)*s,(.79f+.11f*dna.Crest)*arch,.27f),.34f,.19f,8);
                        break;
                }
            }
        }
    }
}
