using UnityEngine;
using static UnityEngine.Mathf;

namespace AlienPet.Abyss
{
    internal sealed partial class PetExercise
    {
        // Only the display model grows here. Input, targets and foot positions
        // remain in the same space at every stage of the animal's life.
        public int PetStage{get;set;}
        public bool Reduced{get;set;}
        public float DisplayScale{
            get{
                float young=(.37f-.08f*Clamp01(PetStage))*(1-SmoothStep(0,1,PetStage/5f));
                bool overhead=Puzzle || (kind==ActionKind.Push && Raising);
                float clearance=overhead?.1f*SmoothStep(0,1,(PetStage-5)/4f):0;
                return Scale*(1+young-clearance);
            }
        }
        static Color C(int hex,float a=1)=>PetUI.C(hex,a);
        static Color Fade(Color c,float a){c.a=a;return c;}
        static readonly Color Ink=C(0x071b2b), Ocean=C(0x163549), Rim=C(0x426c7d),
            White=C(0xf0faf6), Soft=C(0xaecbd2), Mint=C(0x78f5ce), Silver=C(0x7f9ba9),
            Gold=C(0xffce82), Coral=C(0xff927e), Ice=C(0x7bd8ff), Plum=C(0xdab2ff);

        Color Accent=>kind==ActionKind.Push?Coral:Puzzle?Plum:
            kind==ActionKind.Leap?Ice:Gold;
        float Pulse=>Reduced?.5f:.5f+.5f*Sin(t*4f);

        static void Gem(PetUI g,float x,float y,float r,Color color){
            var a=new Vector2(x-r,y);
            var b=new Vector2(x,y-r*1.28f);
            var c=new Vector2(x+r,y);
            var d=new Vector2(x,y+r*1.28f);
            var e=new Vector2(x+r*.16f,y-r*.18f);
            g.Tri(a,b,e,Color.Lerp(color,White,.45f));
            g.Tri(b,c,e,color);
            g.Tri(a,d,e,Color.Lerp(color,Ink,.18f));
            g.Tri(e,d,c,Color.Lerp(color,Ink,.35f));
        }
        static void Halo(PetUI g,float x,float y,float r,Color color){
            g.Glow(x,y,r*2.18f,Fade(color,.34f));
        }
        static void Star(PetUI g,float x,float y,float r,Color color){
            Halo(g,x,y,r,color);
            g.Dot(x,y+1.5f,r+1,Ink);
            g.Dot(x,y,r,color);
            g.Orb(x,y,r*.83f,Ocean,Ink);
            g.Icon("star",x,y,r*1.29f,color);
            g.Arc(x,y,r-.7f,1.4f,3.5f,4.86f,White);
        }
        static void Rail(PetUI g,float x,float y,float w,Color color,float height=18){
            g.Box(x,y+3,w,height,6,Ink);
            g.Gradient(x,y,w,height,6,White,Silver);
            g.Gradient(x+2,y+2,w-4,height-3,5,Ocean,Ink);
            g.Box(x+6,y+3,w-12,3,1.5f,color);
            g.Box(x+6,y+height-4,w-12,1,0,Silver);
        }

        // A glossy optical fibre and its bearing. Kept separate from the
        // turquoise light strips marking the true release windows.
        static void Cable(PetUI g,float x,float y,float u,float v,float width,Color c){
            // Rounded joins keep the strand continuous at tight bends.
            g.Dot(x,y,width*.5f,Ink);
            g.Line(x,y,u,v,width,Ink);
            g.Dot(x-1,y-1,width*.165f,c);
            g.Line(x-1,y-1,u-1,v-1,width*.33f,c);
        }
        static void Bearing(PetUI g,float x,float y,float r,Color c){
            g.Dot(x,y+1,r+1,Ink);
            g.Orb(x,y,r,White,Silver);
            g.Dot(x,y,r*.77f,Ocean);
            g.Dot(x,y,r*.43f,c);
        }
        static void Chevron(PetUI g,float x,float y,float dx,float size,Color c){
            g.Line(x-size*dx,y-size,x,y,2.7f,c);
            g.Line(x-size*dx,y+size,x,y,2.7f,c);
        }

        // Recessed control surfaces share the glass chamber's satin edges.
        static void Dial(PetUI g,float x,float y,float w,float h){
            g.Box(x,y+3,w,h,20,Fade(Ink,.62f));
            g.Gradient(x,y,w,h,20,Soft,Rim);
            g.Gradient(x+1,y+1,w-2,h-2,19,Ocean,Ink);
            g.Line(x+22,y+1,x+w-22,y+1,1,Fade(White,.58f));
        }
        static void ScaleTrack(PetUI g,float left,float y,float right){
            g.Box(left-5,y-6,right-left+10,12,6,Rim);
            g.Box(left-4,y-6,right-left+8,10,5,Ink);
            for(int j=1;j<10;j++){
                float x=Lerp(left,right,j*.1f);
                g.Line(x,y-3,x,y+(j==5?4:2),1.2f,Silver);
            }
        }
        static void Window(PetUI g,float center,float y,float radius,float halfH,bool lit,bool preview=false){
            // Absolute bounds match the hit test, even when a missed attempt
            // increases the width or a new replay changes the beat.
            var c=preview?Soft:Mint;
            var a=Fade(c,preview?.19f:lit?.91f:.51f);
            var b=Fade(c,preview?.09f:lit?.62f:.24f);
            float from=center-radius;
            g.Gradient(from,y-halfH,2*radius,2*halfH,6,a,b);
            for(int i=-1;i<=1;i+=2){
                float x=center+i*(radius-1);
                g.Line(x,y-halfH+3,x,y+halfH-3,2,c);
                g.Line(x,y+halfH-1,x-5*i,y+halfH-1,2,c);
                g.Line(x,y-halfH+1,x-5*i,y-halfH+1,2,c);
            }
            Gem(g,center,y-halfH-8,4.5f,c);
        }
        void Paint(PetUI g){
            // A check is tied to a completed checkpoint, never to a tween.
            float space=Min(32f,310f/Max(1,Target-1)),first=195-(Target-1)*space*.5f;
            g.Plate(first-22,94,(Target-1)*space+44,35,16,Silver,Ink);
            g.Line(first,112,390-first,112,2,Rim);
            for(int i=0;i<Target;i++){
                float x=first+i*space;
                if(i==Progress)g.Dot(x,112,13,Fade(Accent,.14f+.09f*Pulse));
                g.Dot(x,112,9,i<Progress?Mint:i==Progress?Accent:Rim);
                if(i<Progress)g.Icon("check",x,112,13,Ink);
                else {
                    g.Dot(x,112,7,Ink);
                    if(i==Progress)Gem(g,x,112,4,Accent);
                }
            }
            string text,tip;
            if(Puzzle)PaintShape(g,out text,out tip);
            else if(kind==ActionKind.Run)PaintTrack(g,out text,out tip);
            else if(kind==ActionKind.Leap)PaintLeap(g,out text,out tip);
            else PaintCore(g,out text,out tip);

            if(Celebrate && !Reduced){
                // Celebrate the successful target, not a fixed point on
                // the mascot. The next cue stays clear for fast footsteps.
                Vector2 contact=kind switch{
                    ActionKind.Run=>new Vector2(StepX(tappedLane),623),
                    ActionKind.Shape=>new Vector2(stampX,stampY),
                    ActionKind.Push when Raising=>new Vector2(195,BeamY),
                    ActionKind.Push when Pulley=>new Vector2(151,RopeY),
                    ActionKind.Push=>new Vector2(CoreX,CoreY),
                    _=>new Vector2(X,Y)
                };
                float k=Transition;
                PracticeLight.Flare(g,contact.x,contact.y,k,Accent,Won);
                float pin=first+(Progress-1)*space,flash=Sin(k*PI);
                g.Glow(pin,112,21,Fade(Mint,.50f*flash));
                PracticeLight.Glint(g,pin+9,102,8*flash,White);
            }
            bool responding=block>0||Won;
            Color status=responding?(positive?Mint:Coral):Accent;
            g.Plate(22,142,346,46,21,Fade(Soft,.54f),Ink);
            g.Dot(45,165,10,Fade(status,.18f));
            if(responding)g.Icon(positive?"check":"close",45,165,14,status);
            else Gem(g,45,165,5,status);
            g.Text(responding?notice:text,204,165,16,responding?status:White,true);
            g.Box(18,687,354,44,18,Fade(Ink,.76f));
            g.Text(tip,195,709,14,showHelp?White:Soft);
        }
    }
}
