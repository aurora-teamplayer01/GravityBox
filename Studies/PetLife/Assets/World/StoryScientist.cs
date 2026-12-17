using UnityEngine;
using static UnityEngine.Mathf;

namespace AlienPet.Abyss
{
    // Cinematic rig only. The portrait is built in the camera plane, with the
    // bridge of the nose at local y = 0. All meshes live on the story stage.
    internal sealed class StoryScientist
    {
        const int Skin=0xffb987, Ink=0x301c2a, Hair=0x452534, Ivory=0xf3f9f8;
        readonly Transform head, tail, mouth, lashes;
        readonly Transform[] eyes=new Transform[2], irises=new Transform[2], brows=new Transform[2];
        static Vector3 V(float x,float y,float z)=>new Vector3(x,y,z);
        static float Sq(float a)=>a*a;
        static float Bell(float x,float y)=>Exp(-x*x-y*y);
        static int Tint(int a,int b,float t) =>
            (RoundToInt(Lerp(a>>16,b>>16,t))<<16) |
            (RoundToInt(Lerp((a>>8)&255,(b>>8)&255,t))<<8) |
             RoundToInt(Lerp(a&255,b&255,t));

        internal StoryScientist(StoryStage stage,Transform parent)
        {
            head=stage.Pivot(parent,"Researcher");
            var face=new StoryMesh();
            var closed=new StoryMesh();
            Sculpt(face);
            for(int i=0;i<2;i++){
                int s=i*2-1;
                face.Ball(V(85*s,-16,-1),V(13,20,12),0xe48b6a,0,18,11);
                face.Ball(V(89*s,-14,-10),V(7,13,4),0xbb6153,0,14,9);
                face.Ball(V(89*s,-30,-14),V(6,6,5),0xe6ae53,.89f,16,9);
                face.Ball(V(89*s,-30,-18),V(4,4,3),0x52dcc7,.6f,12,7);
                for(int j=0;j<5;j++){
                    float x=(39+j*4.4f)*s, y=-22+Sin(2.3f*j+i)*3;
                    face.Ball(V(x,y,Front(x,y)-.25f),Vector3.one*(j%2==0?1.05f:.75f),0xb96954,0,8,5);
                }
                float a=5.8f*s;
                face.Ball(V(a,-26,Front(a,-26)-.7f),V(2.4f,.93f,1.05f),0x9d4c44,0,12,7,Quaternion.Euler(0,0,-13*s));
                Eye(stage,i,s,closed);
            }
            lashes=stage.Part(head,"Resting lashes",closed);
            Style(face);
            stage.Part(head,"Cheeks and swept fringe",face);
            tail=stage.Pivot(head,"Ponytail");
            tail.localPosition=V(-57,74,90);
            var hair=new StoryMesh();
            hair.Ball(Vector3.zero,V(35,36,36),0x1b8788,.5f,20,12);
            Lock(hair,Hair,38,31,V(-8,9,12),V(-47,3,10),V(-67,-47,7),V(-59,-102,7),V(-72,-146,1),V(-48,-195,0));
            Lock(hair,0x613341,26,18,V(-10,2,-2),V(-60,-7,-12),V(-81,-54,-17),V(-73,-106,-14),V(-89,-153,-21));
            Lock(hair,0x542a36,34,23,V(-6,5,-18),V(-47,-18,-25),V(-49,-73,-31),V(-58,-127,-46),V(-39,-164,-48));
            stage.Part(tail,"Tied locks",hair);
            mouth=stage.Pivot(head,"Smile");
            mouth.localPosition=V(0,-51,0);
            Lips(stage);
            Coat(stage,parent);
            Pose(0,0,0,0,0);
        }

        internal void Pose(float seconds,float smile,float blink,float gazeX,float gazeY)
        {
            float shut=SmoothStep(0,1,InverseLerp(.59f,.92f,blink));
            lashes.localScale=V(1,.001f+shut,1);
            lashes.localPosition=V(0,-3f*shut,24*(1-shut));
            float breath=Sin(2.7f*seconds), lift=Sin(1.8f*seconds);
            head.localPosition=V(4*gazeX,166+2*breath-3*smile,275);
            head.localRotation=Quaternion.Euler(-3+4*gazeY-2*smile+1.2f*breath,-7*gazeX,2+4*smile+lift);
            tail.localRotation=Quaternion.Euler(0,0,-3*lift-4*gazeX-5*smile);
            mouth.localScale=V(.86f+.14f*smile,.38f+.62f*smile,1);
            for(int i=0;i<2;i++){
                int s=i*2-1;
                float h=Lerp(1-.07f*smile,.003f,blink);
                eyes[i].localScale=V(1,h,1);
                eyes[i].localPosition=V(0,-2*blink,31*shut);
                float dx=4.8f*gazeX,dy=2.6f*gazeY;
                irises[i].localPosition=V(dx,dy,.35f*s*dx+.04f*dy);
                irises[i].localScale=V(1,1-.4f*blink,1);
                brows[i].localPosition=V(0,3*(1-smile)-1.8f*blink+1.4f*s*lift,0);
                brows[i].localRotation=Quaternion.Euler(0,0,s*(2*smile-2));
            }
        }

        // Continuous jaw, sockets, cheek pads, tip and bridge, with gradients
        // painted into the vertices. Depth remains registered to the eyelids.
        static float Radius(float y){
            float h=(y-5)/109;
            return 88*Sqrt(Max(.0001f,1-h*h))*(1-.12f*SmoothStep(0,1,InverseLerp(-25,-91,y)));
        }
        static float Depth(float y)=>87*Sqrt(Max(.0001f,1-Sq((y-5)/109)));
        static float Offset(float y)=>-33*SmoothStep(0,1,InverseLerp(-35,-104,y));
        static float Relief(float x,float y){
            float u=Abs(x);
            return 4*Bell((u-34)/26,y/18)-5*Bell((u-40)/29,(y+24)/20)
                -11*Bell(x/10,(y+19)/29)-9*Bell(x/11,(y+22)/8)-3*Bell((u-8)/6,(y+23)/6)
                -3*Bell(x/22,(y+49)/17)-3*Bell(x/26,(y+81)/14);
        }
        static float Front(float x,float y)=>Offset(y)-Depth(y)*Sqrt(Max(.001f,1-Sq(x/Radius(y))))+Relief(x,y);
        static Vector3 Point(float a,float y){
            float x=Radius(y)*Sin(a), k=Cos(a);
            return V(x,y,Offset(y)-Depth(y)*k+Relief(x,y)*Clamp01(k*2));
        }
        static void Sculpt(StoryMesh m){
            const int cols=84, rows=65;
            for(int j=0;j<=rows;j++){
                float t=(float)j/rows,y=-104+218*t;
                for(int i=0;i<=cols;i++){
                    float a=(i/(float)cols-.5f)*2*PI;
                    // More samples near the bridge of the nose.
                    a-=.65f*Sin(a);
                    var v=Point(a,y);
                    var n=Vector3.Cross(Point(a,y+.15f)-Point(a,y-.15f),Point(a+.002f,y)-Point(a-.002f,y)).normalized;
                    float x=Abs(v.x);
                    int c=Tint(Skin,0xb96558,Clamp01(.63f*(1-Cos(a))+.5f*InverseLerp(-67,-106,y)));
                    c=Tint(c,0xfc6e6e,.64f*Bell((x-47)/20,(y+22)/11)+.4f*Bell(x/12,(y+19)/9));
                    c=Tint(c,0x984449,.72f*Bell((x-38)/23,(y-8)/13)+.48f*Bell(x/10,(y+28)/5)+.35f*Bell(x/17,(y+61)/5));
                    c=Tint(c,0xb35748,.48f*SmoothStep(0,1,InverseLerp(39,65,y)));
                    int k=m.Vertex(v,n,c,.035f);
                    if(j>0 && i>0){
                        int prev=k-cols-1;
                        m.Face(prev-1,k-1,k);m.Face(prev-1,k,prev);
                    }
                }
            }
        }

        static float EyeFront(float u,float y)=>-87+.42f*u+.013f*u*u+.015f*y*y;
        void Eye(StoryStage stage,int i,int s,StoryMesh closed){
            var eye=new StoryMesh();
            var iris=new StoryMesh();
            var brow=new StoryMesh();
            var hinge=eyes[i]=stage.Pivot(head,"Blink");
            const int steps=24;
            var upper=new Vector3[steps+1];
            var lower=new Vector3[steps+1];
            var arch=new Vector3[steps+1];
            var curve=new Vector3[steps+1];
            var widths=new float[steps+1];
            var thin=new float[steps+1];
            var pencil=new float[steps+1];
            for(int j=0;j<=steps;j++){
                float t=j/(float)steps;
                float u=-23+46*t,x=s*(35+u),bulge=Pow(Max(0,Sin(PI*t)),.71f);
                float a=3*(t-.5f), high=a+15.5f*bulge, low=a-13.8f*bulge;
                curve[j]=V(x,3+a-5*bulge,EyeFront(u,0)-8f);
                upper[j]=V(x,high,EyeFront(u,high)-2.2f);
                lower[j]=V(x,low,EyeFront(u,low)-1.3f);
                widths[j]=.54f+2.13f*bulge*(.43f+t);
                thin[j]=.6f+.44f*bulge;
                float bx=(14+48*t)*s, by=27+8*Sin(PI*t)-5*t;
                arch[j]=V(bx,by,Front(bx,by)-2);
                pencil[j]=.25f+4*Pow(Max(.001f,Sin(PI*t)),.35f)*(1-.67f*t);
                for(int k=0;k<=10;k++){
                    float y=Lerp(low,high,k*.1f);
                    int idx=eye.Vertex(V(x,y,EyeFront(u,y)),V(s*(.42f+.026f*u),.03f*y,-1).normalized,
                        Tint(0xfff8ec,0xa58f96,Pow(k*.1f,5)),.08f);
                    if(k>0 && j>0){eye.Face(idx-12,idx-11,idx);eye.Face(idx-12,idx,idx-1);}
                }
            }
            closed.Tube(curve,widths,Ink,0,8);
            eye.Tube(upper,widths,Ink,0,8);
            eye.Tube(lower,thin,0x873e3b,0,6);
            eye.Tube(new[]{upper[20],upper[22],V(59*s,6,-74),V(66*s,11,-69)},new[]{2.1f,2.7f,2.3f,.05f},Ink);
            brow.Tube(arch,pencil,0x4c2830,.02f,10);
            brows[i]=stage.Part(head,"Brows",brow);
            stage.Part(hinge,"Upper lid and lashes",eye);

            // Hazel irises under a glassy dark rim, warm lower crescent and
            // two separate studio highlights following the same gaze.
            const int seg=32;
            for(int r=0;r<=9;r++){
                float f=r/9f;
                for(int k=0;k<=seg;k++){
                    float a=2*PI*k/seg, u=-2.2f+12.2f*f*Cos(a), y=12.25f*f*Sin(a);
                    int c=r>=8?0x251522:r<5?0x160f21:Tint(0x4e2430,0xd58c44,.42f-.52f*Sin(a));
                    int idx=iris.Vertex(V((35+u)*s,y,EyeFront(u,y)-4+2*f*f),V(s*(.33f+.49f*f*Cos(a)),f*Sin(a)*.55f,-1).normalized,c,.1f);
                    if(k>0 && r>0){iris.Face(idx-seg-2,idx-seg-1,idx);iris.Face(idx-seg-2,idx,idx-1);}
                }
            }
            iris.Ball(V(33*s-3,4.2f,-94),V(2.9f,3.2f,1.4f),0xffffff,2,12,7);
            iris.Ball(V(33*s+3.7f,-3,-92),Vector3.one*1.32f,0xafe8ff,2,10,6);
            irises[i]=stage.Part(hinge,"Gaze",iris);
        }

        void Lips(StoryStage stage){
            var lip=new StoryMesh();
            const int count=24;
            Vector3[] top=new Vector3[count+1], bottom=new Vector3[count+1];
            float[] r=new float[count+1], w=new float[count+1];
            for(int j=0;j<=count;j++){
                float u=j*2f/count-1,x=u*24,t=1-u*u,z=-88.6f+.007f*x*x;
                float a=5-4*t-1.3f*Bell(u*6,0),b=5-15*t;
                top[j]=V(x,a,z-1);
                bottom[j]=V(x,b,z-1);
                r[j]=.5f+1.65f*t;
                w[j]=.35f+2.23f*t;
                for(int k=0;k<=5;k++){
                    var p=V(x,Lerp(b,a,k*.2f),z);
                    int index=lip.Vertex(p,Vector3.back,k<3?0x571827:0xffeae0);
                    if(j>0&&k>0){lip.Face(index-7,index-6,index);lip.Face(index-7,index,index-1);}
                }
            }
            lip.Tube(top,r,0xaf3944,.04f,8);
            lip.Tube(bottom,w,0xed5e59,.14f,8);
            stage.Part(mouth,"Lips",lip);
        }

        // The same swept volumes build the broad fringe and the narrow flyaways.
        // Keep the closed section elliptical so the ridges follow a real surface.
        static void Lock(StoryMesh m,int color,float width,float depth,params Vector3[] p){
            const int steps=21, sides=12;
            Vector3 Curve(float u){
                float t=Clamp01(u)*(p.Length-1);
                int k=Min(p.Length-2,(int)t);
                t-=k;
                Vector3 a=p[Max(k-1,0)],b=p[k],c=p[k+1],d=p[Min(k+2,p.Length-1)];
                return .5f*(2*b+(c-a)*t+(2*a-5*b+4*c-d)*t*t+(3*b-a-3*c+d)*(t*t*t));
            }
            for(int j=0;j<=steps;j++){
                float t=j/(float)steps;
                Vector3 mid=Curve(t),along=(Curve(t+.002f)-Curve(t-.002f)).normalized;
                Vector3 across=Vector3.Cross(Vector3.back,along).normalized;
                Vector3 outward=Vector3.Cross(along,across);
                float f=Pow(Max(.00001f,Sin(PI*t)),.58f)*(1.17f-.56f*t);
                for(int k=0;k<=sides;k++){
                    float a=2*PI*k/sides;
                    Vector3 normal=across*(Cos(a)/width)+outward*(Sin(a)/depth);
                    Vector3 v=mid+f*(across*(width*Cos(a))+outward*(depth*Sin(a)));
                    int rgb=Tint(color,0x25172a,.45f*Sq(Cos(a))+.4f*t*t);
                    int b=m.Vertex(v,normal.normalized,rgb,.16f);
                    if(j>0 && k>0){m.Face(b-sides-2,b-sides-1,b);m.Face(b-sides-2,b,b-1);}
                }
            }
        }

        static void Style(StoryMesh m){
            m.Ball(V(0,29,29),V(101,102,90),Hair,.14f,32,18);
            m.Ball(V(-9,66,7),V(89,73,75),0x492335,.13f,28,14);
            // Back comb, part and long face-framing strands.
            Lock(m,0x442134,34,28,V(44,105,20),V(91,66,7),V(85,-1,15),V(68,-56,48),V(27,-74,74));
            Lock(m,0x392031,33,30,V(-18,116,5),V(-85,76,1),V(-85,0,4),V(-77,-46,17),V(-49,-105,38));
            Lock(m,0x5a2a34,28,23,V(9,98,-26),V(47,103,-46),V(76,74,-60),V(87,33,-45),V(92,-3,-8));
            Lock(m,0x663239,23,15,V(10,98,-48),V(50,81,-70),V(73,49,-70),V(93,12,-46),V(91,-20,-27));
            Lock(m,0x73383a,3,4,V(14,95,-66),V(44,80,-82),V(65,58,-83),V(83,32,-62));
            Lock(m,0x532535,11,9,V(23,92,-71),V(37,65,-83),V(65,47,-71),V(85,16,-54),V(78,-17,-54),V(86,-47,-45));
            Lock(m,0x542935,31,27,V(43,103,-11),V(-16,107,-59),V(-75,69,-47),V(-92,21,-18),V(-87,-14,-6));
            Lock(m,0x60303a,24,19,V(27,96,-37),V(-20,85,-76),V(-67,57,-74),V(-93,19,-33),V(-87,-6,-25));
            Lock(m,0x6a3837,4,5,V(12,105,-64),V(-23,92,-91),V(-62,68,-85),V(-88,39,-49));
            Lock(m,0x602d33,14,11,V(26,97,-65),V(7,74,-86),V(-35,56,-90),V(-74,34,-64),V(-84,-7,-57),V(-76,-51,-50));
            Lock(m,0x874039,4,4,V(25,93,-76),V(-6,64,-99),V(-39,52,-97),V(-67,37,-74));
            Lock(m,0x512435,4,4,V(22,77,-76),V(4,55,-83),V(-11,48,-87),V(-23,39,-88));
            Lock(m,0x552c39,4,4,V(-64,67,-68),V(-101,45,-59),V(-107,11,-34),V(-98,-6,-24));
            Lock(m,0x703b3b,3,3,V(-50,89,-54),V(-75,112,-67),V(-63,130,-28),V(-24,134,-18),V(8,118,-27));
        }

        static void Coat(StoryStage stage,Transform parent){
            var m=new StoryMesh();
            const int steps=36;
            void Ring(float y,float width,float depth,float center,int color,bool first=false){
                for(int k=0;k<=steps;k++){
                    float a=k*2*PI/steps;
                    int b=m.Vertex(V(width*Sin(a),y,center-depth*Cos(a)),V(Sin(a),.08f,-Cos(a)).normalized,color,.08f);
                    if(!first&&k>0){m.Face(b-steps-2,b-steps-1,b);m.Face(b-steps-2,b,b-1);}
                }
            }
            Ring(132,40,46,274,0xab534a,true); Ring(50,31,35,270,0xbd6352);
            Ring(18,45,50,257,0xe9986e);Ring(-20,86,59,244,0xf1aa7b);
            Ring(-75,110,65,242,0xd78868);
            Ring(12,83,72,262,0x215668,true); Ring(-27,160,92,255,0x256576);
            Ring(-92,172,110,248,0x21878b); Ring(-170,180,110,245,0x247a86);
            Ring(-380,165,103,240,0x225261); Ring(-555,196,109,239,0x152d48);
            for(int s=-1;s<=1;s+=2){
                // Sleeve, lapel and collar, each folded toward the key light.
                if(s>0)m.Ball(V(193*s,-302,293),V(83,299,120),0xc0dae6,.06f,18,14,Quaternion.Euler(0,0,7*s));
                Vector3 P(float x,float y,float z)=>V(s*x,y,z);
                var a=P(38,26,202);var b=P(165,-9,235);var c=P(210,-64,187);
                var d=P(232,-260,137);var e=P(226,-570,152);var f=P(37,-570,105);
                var g=P(40,-255,111);var h=P(65,-80,125);
                var i=P(75,-10,157);
                m.Quad(a,b,c,i,Ivory);
                m.Quad(i,c,d,h,0xe0ecef);
                m.Quad(h,d,e,g,0xd4e6ee);
                m.Quad(g,e,P(209,-571,154),f,0xc4d8e2);
                var collar=P(69,48,192);
                var fold=P(118,-32,133);
                var tip=P(88,-59,125);
                var corner=P(118,-72,118);
                var lower=P(36,-248,100);
                var inner=P(56,-26,134);
                var inside=P(40,37,207);
                var join=P(60,-74,116);
                m.Quad(inside,collar,fold,inner,0xedf5fc);
                m.Quad(inside,inner,join,P(49,-31,157),0xabbdce);
                m.Quad(inner,fold,tip,join,0xfaf8f2);
                m.Quad(join,tip,corner,lower,Ivory);
                m.Quad(corner,P(123,-77,151),P(45,-266,109),lower,0x9fb6c6);
                m.Quad(lower,P(45,-266,109),P(44,-570,114),P(37,-570,101),0xf2fbfc);
                m.Quad(join,lower,P(40,-256,123),P(79,-77,144),0xd8e6ed);
                // Teal piping runs from the back of the neck to the lapel.
                m.Tube(new[]{P(40,37,204),P(69,48,190),P(118,-32,130),P(88,-59,123)},
                    new[]{2f,2.6f,2f,1f},0x80c0c7,.25f,8);
                // Layer the scrub top over a high-neck undershirt.
                m.Quad(P(0,15,168),P(44,17,168),P(33,-26,151),P(0,-65,134),0x25647a);
                m.Tube(new[]{P(43,14,167),P(35,-26,149),P(9,-64,133),P(0,-68,132)},
                    new[]{5f,5f,5f,5f},0x104455,.11f,9);
            }
            // A small access pass, inset indicator, and enamel orbital emblem.
            void Card(float x,float y,float z,float w,float h,int c,float shine=0){
                x+=9;
                m.Quad(V(x-w,y+h,z),V(x+w,y+h,z),V(x+w,y-h,z),V(x-w,y-h,z),c,shine);
            }
            Card(135,-123,116,40,24,0x27475c,.3f);
            Card(135,-123,114,37,21,0xc2ebea,.1f);
            Card(135,-102,112,8,9,0x506d79,.7f);
            Card(135,-102,110,4,3,0x6affed,2);
            Card(149,-118,111,13,2,0x308b90);
            Card(144,-126,111,8,1.5f,0x69959d);
            m.Ball(V(126,-123,110),V(10,10,2),0x087783,.23f,18,8);
            m.Ball(V(126,-123,107),V(15,1.85f,1),0x9affe4,2,14,6,Quaternion.Euler(0,0,24));
            stage.Part(parent,"Research coat",m);
        }
    }
}
