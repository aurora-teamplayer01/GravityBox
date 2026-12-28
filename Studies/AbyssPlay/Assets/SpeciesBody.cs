using UnityEngine;
using static UnityEngine.Mathf;

namespace AlienPet.Abyss
{
    // Anatomy for Pet Life recipe 2. Everything below deposits into the original
    // ink field in local space. No transforms, meshes or colliders per appendage.
    internal sealed partial class SpeciesBody
    {
        readonly Lineage d;
        readonly int species, branch;
        readonly float season, apex, sail, crest;
        // The way the pet was handled at E3 sets the bias of its skeleton.
        // The E6 cross-discipline bends it further. Keep both through E9.
        float Tilt=>branch==0?-season:branch==1?0:season;
        readonly float growth, span, bulk, bend, side, handed, stage, reach;
        readonly bool floats;
        public readonly Vector3 Face;
        public readonly Vector4 Features;
        public readonly float Lift, Offset, Depth;
        public readonly Color Glow;
        public readonly int ExtraEyes;

        // Shoulder height, skull proportions, base colour. The authored strokes
        // use adult coordinates. Young keep a big face relative to their limbs.
        readonly struct Build
        {
            public readonly float height,x,y,z;
            public readonly int color;
            public Build(float height,float x,float y,float z,int color){
                this.height=height;this.x=x;this.y=y;this.z=z;this.color=color;
            }
        }
        static readonly Build[] Builds={
            new(1.04f,1.02f,.94f,-.43f,0xff8628), // Titan
            new(1.50f,.94f,.91f,-.23f,0x13fbe1), // Leviathan
            new(1.36f,.98f,1.05f,-.13f,0xbb69ff), // Eclipse
            new(1.66f,.96f,1.22f,-.17f,0xff4378), // Kraken
            new(2.03f,.84f,1.03f,-.27f,0xb0ff40), // Mantis
            new(1.00f,1.17f,.94f,-.60f,0xff5436), // Behemoth
            new(2.21f,.95f,1.15f,-.14f,0x62c3ff), // Spectre
            new(1.62f,.89f,1.02f,-.36f,0xffca47), // Stag
            new(1.36f,1.14f,1.19f,-.23f,0x5cffba), // Watcher
            new(1.24f,1.01f,.81f,-.36f,0x418bff), // Manta
            new(2.25f,.88f,.95f,-.24f,0xff6681), // Hydra
            new(1.63f,.92f,.91f,-.16f,0x8c88ff), // Swarm
        };
        internal float FloorDrop {get;set;}
        public SpeciesBody(Lineage dna){
            d=dna;
            species=d.Species;
            var b=Builds[species];
            var youth=d;
            while(youth.Stage>3 && youth.Previous!=null)youth=youth.Previous;
            branch=(youth.Crest+2*youth.Mantle+youth.Curve+youth.CatchStyle)%3;
            season=SmoothStep(0,1,InverseLerp(2,7,d.Stage));
            apex=d.Stage<7?0:d.Stage==7?.32f:d.Stage==8?.60f:1;
            // Growth grade 1 (Pet Life E2) is the common hatchling.
            stage=d.Stage/9f;
            // Genetic spread and training since the last molt tune the mature
            // contour continuously, even between two animals of the same cross.
            sail=season*(.68f*d.Spread/18f+.42f*d.Side/8f)
                +apex*(.36f*(d.CatchStyle*2-1)+.59f*(d.Weights[1]-d.Weights[3])/10000f);
            crest=season*(d.Antenna-2)*.46f+apex*(d.Weights[2]-d.Weights[0])*.000065f;
            growth=d.Stage==1?.55f:.56f+.44f*stage;
            span=1+d.Spread*.008f+(d.Hybrid==1?.05f:0);
            bulk=1+(d.Frame-1.5f)*.052f+(d.Hybrid==0?.16f:0)+d.Weights[0]*.000011f;
            reach=1+(d.Hybrid==3?.075f:0)+d.Weights[3]*.00001f;
            side=d.Side/8f;
            bend=d.Bend/15f;
            handed=d.Stance<2?-1:1;
            floats=d.Stage>1 && (species is 1 or 2 or 6 or 9 or 11) && !(species==1 && d.Hybrid==0);
            float shape=d.Stage<2?0:Min(1,.56f+stage*.55f);
            if(d.PlayCoat)shape*=SmoothStep(0,1,InverseLerp(1,5,d.Stage));
            Face=new Vector3(Lerp(.92f,b.x,shape)+.032f*(d.Frame-1.5f),
                Lerp(.97f,b.y,shape)+.05f*bend,1f+.035f*side);
            if(d.CareKind>=0){
                // Size varies even on a tie. All proportions stay in the visual
                // field and leave the 32 physics particles and reach unchanged.
                bulk*=.90f+.002f*d.Resonance(0)+(d.CareKind==0?.12f:0);
                span*=.94f+.0011f*d.Resonance(3);
                Face=Vector3.Scale(Face,d.CareKind switch{
                    0=>new(1.13f,.94f,1.06f),1=>new(.95f,1.04f,1),
                    2=>new(.92f,1.09f,.97f),3=>new(1.06f,1.03f,1),_=>Vector3.one});
            }
            Lift=d.Stage==1?1.03f:Lerp(.86f,b.height,stage)+.12f*(1-stage);
            if(species==1 && d.Stage>=2)Lift=d.Hybrid==0?1.96f+.31f*stage:1.03f+.46f*stage;
            if(species==6)Lift+=.19f*Tilt;
            if(species==10)Lift+=.27f*Tilt;
            if(species==7)Lift-=.12f*Tilt;
            if(species==11)Lift+=.13f*Tilt;
            if(species==9)Lift+=.155f*apex+.072f*crest;
            if(species==0)Lift+=.13f*Tilt;
            if(species==4)Lift+=.15f*Tilt;
            Offset=species==1 && d.Stage>1 ? (d.Hybrid==0?.5f:1.04f)*handed*growth : .07f*side-.065f;
            Depth=Lerp(-.07f,b.z,shape);
            int eyes=species switch{ 8=>2,1 or 4 or 9=>1,2 or 6 or 11=>4, _=>0 };
            int jaw=species switch{ 0 or 5 or 10=>1, 2 or 6 or 8=>2, _=>0 };
            Features=new Vector4(d.Stage==1?0:eyes,d.Stage==1?0:jaw,.28f+.72f*stage,stage);
            ExtraEyes=species==8 && d.Stage>=5 ? (d.Stage<8?2:4) : 0;
            var color=new Color32((byte)(b.color>>16),(byte)(b.color>>8),(byte)b.color,255);
            Color.RGBToHSV(color,out float h,out float s,out _);
            Glow=Color.HSVToRGB(Repeat(h+(d.Hue*1.6f+.31f*(d.Warm-50)+Tilt*8f)/360f,1),s,1);
            if(d.CareKind>=0)Glow=CarePigment(h);
        }
        public float Hover(float time)=>floats?.081f*Sin(2.45f*time+side):0;

        // State for the current extraction, reused without per-frame allocations.
        LiquidField field;
        TissuePose tissue;
        Vector3 head;
        Quaternion rotation;
        Vector4 left,right;
        float size,mass,time,flare,sway,stretch,fold,close,space,breath;
        static readonly int BreedId=Shader.PropertyToID("_Species");
        static readonly int LeftId=Shader.PropertyToID("_SatelliteA");
        static readonly int RightId=Shader.PropertyToID("_SatelliteB");

        public void Draw(LiquidField f,Material ink,Vector3 skull,Quaternion rot,float scale,float weight,
                         float flow,float folding,float room,float t,Vector4 gesture,Vector4 torso,float coil,TissuePose pose){
            tissue=pose;
            field=f;head=skull;rotation=rot;size=scale;time=t;
            mass=weight*(1-SmoothStep(0,1,InverseLerp(.18f,.90f,flow)));
            close=SmoothStep(0,1,flow);
            fold=SmoothStep(0,1,folding);
            space=Lerp(.60f,1,room);
            flare=Clamp(gesture.z+coil*.62f,-.3f,1.3f);
            sway=Sin(t*2.1f+side)*.067f+gesture.y*.10f+torso.w;
            stretch=1+.14f*flare+.06f*Sin(t*1.67f);
            breath=1+torso.z+.027f*(pose.Active?pose.Breath:Sin(t*2.28f))+.12f*torso.x;
            left=right=Vector4.zero;
            if(mass>.001f){
                if(d.Stage==1)Hatchling();
                else {
                    switch(species){
                        case 0:Titan();break;
                        case 1:Leviathan();break;
                        case 2:Eclipse();break;
                        case 3:Kraken();break;
                        case 4:Mantis();break;
                        case 5:Behemoth();break;
                        case 6:Spectre();break;
                        case 7:Stag();break;
                        case 8:Watcher();break;
                        case 9:Manta();break;
                        case 10:Hydra();break;
                        case 11:Swarm();break;
                    }
                    Signature();
                }
                if(d.PlayCoat && d.Stage<=(d.CareKind==4?2:4))Sprouts();
                if(d.CareKind>=0)CareAnatomy();
            }
            ink.SetVector(BreedId,new Vector4(species+1,d.Mutation,(1-close)*(1-fold)*stage,d.Hybrid));
            ink.SetVector(LeftId,left);
            ink.SetVector(RightId,right);
        }

        Vector3 Site(Vector3 p){
            p=tissue.Flex(p,head);
            p.x*=space;
            p=Vector3.Lerp(p,head,close);
            return Vector3.Lerp(p,BodyPlan.FoldCenter,fold)*size;
        }
        // Radius here is a visible radius. All deposits use the same cubic
        // falloff; a solitary site needs a larger support than a dense chain.
        void Blob(Vector3 p,Vector3 radius,float dye=.12f,float tag=0){
            field.Add(Site(p),radius*(1.77f*size*(1-fold*.70f)),1.63f*mass,new Vector2(tag,dye));
        }
        void Pearl(Vector3 p,float r,float dye=2)=>Blob(p,Vector3.one*r,dye);
        Vector3 OnHead(float x,float y,float z)=>head+rotation*Vector3.Scale(new Vector3(x,y,z),Face);
        void Arc(Vector3 a,Vector3 b,Vector3 c,Vector3 e,float root,float tip,int n,float dye=.87f){
            // Stretch support along the local tangent to keep tapered filaments
            // continuous even on the coarse mobile grid.
            for(int j=0;j<=n;j++){
                float u=(float)j/n;
                if(tip<.11f)u*=1.33f-.33f*u;
                float v=1-u;
                var p=a*(v*v*v)+b*(3*u*v*v)+c*(3*u*u*v)+e*(u*u*u);
                var axis=((b-a)*(v*v)+(c-b)*(2*u*v)+(e-c)*(u*u))*((tip<.11f?1.33f-.66f*j/n:1f)*3f/n);
                float r=Max(.11f,Lerp(root,tip,u)*1.5f);
                // The 3D diagonal between two sites can be longer than the
                // individual axis projections. Cover their midpoint even in a turn.
                axis*=1.48f;
                var h=new Vector3(Sqrt(r*r+axis.x*axis.x),Sqrt(r*r+axis.y*axis.y),Sqrt(r*r+axis.z*axis.z));
                // Reserve high pigment tags for the ends of fine anatomy.
                // Never tint an entire load-bearing arm, neck or trunk.
                float pigment=dye*(.15f+.85f*u);
                if(d.PlayCoat && tip<.096f && dye>=.7f && u>.75f)
                    pigment=Max(pigment,1+4.8f*(u-.75f));
                field.Add(Site(p),h*(size*(1-fold*.7f)),1.62f*mass,new Vector2(0,pigment));
            }
        }
        void Companion(Vector3 p,float radius,int sign,bool eye=false){
            Blob(p,Vector3.one*radius,.18f,-1);
            var c=Site(p);
            var v=new Vector4(c.x,c.y,c.z,(eye?-1:1)*radius*size);
            if(sign<0)left=v;else right=v;
        }
        void Hatchling(){
            Blob(new(0,.24f,.09f),new(.76f,.30f,.66f));
            Blob((head+new Vector3(0,.22f,.05f))*.5f,new(.48f,.52f,.48f));
            for(int s=-1;s<=1;s+=2){
                Blob(new(s*.56f,.15f,-.36f),new(.29f,.16f,.31f),.52f);
                if(d.PlayCoat)continue;
                var a=OnHead(s*.35f,.42f,0);
                var b=OnHead(s*(.52f+.17f*bend+.12f*side*s)+sway,.79f+.13f*stretch+.09f*(d.CatchStyle*2-1),.08f);
                Arc(a,a+Vector3.up*.21f,b-Vector3.up*.08f,b,.13f,.062f,4);
                Pearl(b,.098f);
            }
        }
        // E1's arch and ear buds grow from the same skull sites. As the
        // family crown takes over, the feelers tuck in alongside it.
        void Sprouts(){
            float youth=(5-d.Stage)*.25f;
            for(int s=-1;s<=1;s+=2){
                float flick=.063f*Sin(time*2.7f+s)+.029f*Sin(time*4.3f+s*2.7f);
                float h=.60f+.36f*youth+.09f*flare+.045f*s+flick;
                var tip=OnHead(s*(.33f+(.33f+.07f*bend)*youth+flick)+sway,h,-.08f);
                Arc(OnHead(s*.25f,.28f,0),OnHead(s*.24f,h+.09f,0),
                    OnHead(s*.37f+sway,h+.17f,-.04f),tip,.103f,.058f,8,1.72f);
                Pearl(tip,.068f+.019f*youth);
                if(d.Stage!=1 || d.CareKind is >=0 and <4)continue;
                float flap=.074f*Sin(time*3.3f+s*.4f)+.14f*flare;
                float sweep=.45f+flap+.15f*(d.Weights[1]-d.Weights[3])*.0001f;
                Arc(OnHead(s*.47f,.09f,.11f),OnHead(s*.73f,.12f,.12f),
                    OnHead(s*.86f,sweep-.17f,.14f),OnHead(s*(1.02f+.08f*side*s),sweep,.17f),
                    .18f+.06f*d.Weights[0]*.0001f,.055f,5);
            }
        }
    }
}
