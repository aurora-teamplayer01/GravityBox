using UnityEngine;
using static UnityEngine.Mathf;
using static AlienPet.Abyss.PetUI;

namespace AlienPet.Abyss
{
    // The liquid arms cue the same directions as the player's swipe.
    // The shrinking halo is authoritative even if the speaker is muted.
    internal sealed class TentacleBeat : ReflexGame
    {
        internal override float FootLift=>564-Y;
        int Direction=>Rank==0?Progress-1:
            Rank==1?(Progress%2==0?-1:1)*(Variant(0,2)==0?1:-1):
            Rank==2?Variant(Progress*2+Progress/3*2,3)-1:
            Variant(Progress+Progress/4*2,4)-1;
        float Rest=>Rank>=2&&Progress%3==2?.67f:0;
        float Beat=>Rest+(Rank==0?1.43f:Rank==1?1.17f:Rank==2?1.07f:Progress%3==0?1.04f:.76f);
        float Window=>.54f-Rank*.073f;
        float age,feedback;
        int struck;
        bool down,bad,pulse;
        Vector2 origin;
        static Vector2 Pad(int i)=>i==2?new(76,540):new(195+119*i,i==0?229:382);
        static int Horizontal(int dir)=>dir==2?0:dir;
        static int Vertical(int dir)=>dir==2?1:dir==0?-1:0;
        // Elastic drum skin. The displacement decays to zero before the
        // next prompt. Pulling the arm back uses this same contact point.
        float Bounce(int i){
            if(Reduced||feedback<=0||i!=struck||bad)return 0;
            float t=.43f-feedback;
            return 16*Sin(32*t)*Exp(-8*t);
        }
        static Color Tone(int i)=>i==2?Coral:i==0?Mint:i<0?Lilac:Gold;
        public TentacleBeat(int seed,int tier):base(seed,tier){
            Size=.74f;Y=564;Pose();
        }
        public override void Cancel(){down=false;}
        void Resolve(bool correct){
            struck=Direction;
            if(correct){
                var pad=Pad(struck);
                Point(pad.x,pad.y,Abs(age-Beat)<.12f);
            }else Miss();
            bad=!correct;feedback=.43f;down=false;
            age=0;pulse=false;
        }
        protected override void Play(float dt,PetTouch p){
            if(feedback>0){
                feedback=Max(0,feedback-dt);
                Pose();return;
            }
            age+=dt;
            if(!pulse&&age>=Beat-Window){pulse=true;Cue("hit");}
            if(Press(p)){down=true;origin=new Vector2(p.X,p.Y);}
            if(down&&(p.Held||p.Up)){
                Vector2 delta=new Vector2(p.X,p.Y)-origin;
                if(delta.sqrMagnitude>=26*26){
                    down=false;
                    if(StartMove()){
                        int dir=Abs(delta.x)>Abs(delta.y)?(delta.x<0?-1:1):delta.y<0?0:2;
                        Resolve(dir==Direction&&Abs(age-Beat)<=Window);
                    }
                }
                if(p.Up)down=false;
            }
            if(age>Beat+Window){
                if(Started)Resolve(false);
                else{age=0;pulse=false;down=false;}
            }
            Pose();
        }
        void Pose(){
            int dir=feedback>0?struck:Direction;
            int side=dir==2?-1:dir;
            float kick=Sin(PI*feedback/.43f);
            Tilt=Reduced?0:side*(-8+kick*16);
            Stretch=1+(bad?-.18f:.18f)*kick+.04f*Sin(ArtTime*6);
            Y=564-(bad||Reduced?0:29*4*feedback*(.43f-feedback)/(.43f*.43f));
            Look=side*.77f;LookUp=dir==2?-.44f:side==0?.97f:.42f;
            Hint=feedback>0?(bad?"Follow the arrow as it lights up":"On beat!"):
                age<Rest?"Rest one beat…":!pulse?"Wait for the ring to close":
                dir==2?"Swipe down!":side<0?"Swipe left!":side>0?"Swipe right!":"Swipe up!";
        }
        void Arm(PetUI u,int dir,bool current){
            float t=ArtTime;
            float dance=Reduced?0:Sin(PI*feedback/.43f);
            Vector2 basePos=new(195+(dir==2?-35:dir*35),Y-26);
            Vector2 end=Pad(dir);end.y+=Bounce(dir);
            float reach=current?.8f+.18f*(pulse?1:0):.38f;
            if(feedback>0)reach=dir==struck?(bad?.61f:.38f+.62f*SmoothStep(0,1,feedback/.32f)):.38f;
            // The upward arm curls around the cheek rather than past the eyes.
            Vector2 from=dir==0?new Vector2(132,Y-55):basePos;
            Color color=Tone(dir);
            for(int i=1;i<=14;i++){
                float k=i/14f,a=k*reach;
                var to=Vector2.Lerp(dir==0?new Vector2(132,Y-55):basePos,end,a);
                float sine=Sin(PI*k);
                to.x+=sine*(dir==0?-48:dir==2?-5:dir*28)+9*Sin(4*t+dir+7*k)*(1-a)+dance*16*Cos(6*k);
                to.y+=sine*(dir==2?33:0)+sine*Sin(t*3+dir*3+6*k)*16;
                float w=21-11*k;
                u.Line(from.x,from.y,to.x,to.y,w,InkUI);
                u.Dot(to.x,to.y,w*.5f,InkUI);
                u.Line(from.x-2,from.y,to.x-2,to.y,w*.18f,Alpha(color,.64f));
                if(i%3==2)u.Dot(to.x+4,to.y,2.4f,color);
                from=to;
            }
            u.Dot(from.x,from.y,6,color);
        }
        protected override void Draw(PetUI u){
            float f=ArtTime;
            Landing(u,195,566,77,GrapeUI);
            for(int i=-1;i<=(Rank==3?2:1);i++){
                Vector2 a=Pad(i);a.y+=Bounce(i);
                bool current=i==Direction&&age>=Rest&&feedback<=0;
                Color tint=Tone(i);
                Arm(u,i,current);
                if(current){
                    float gap=Clamp01((Beat-age-Window)/(Beat-Rest-Window));
                    u.Arc(a.x,a.y,39+36*gap,3,0,PI*2,pulse?White:tint);
                    u.Glow(a.x,a.y,70,Alpha(tint,.8f));
                }
                u.Dot(a.x,a.y+5,34,Navy);
                u.Orb(a.x,a.y,33,current?White:InkUI,current?tint:Navy);
                if(feedback>0&&i==struck)u.Icon(bad?"close":"check",a.x,a.y,32,bad?Coral:Mint);
                else if(i==2){
                    float r=pulse&&current?21:16;
                    Color ink=current?InkUI:tint;
                    u.Line(a.x,a.y-r,a.x,a.y+5,6,ink);
                    u.Tri(new(a.x,a.y+r),new(a.x-12,a.y+2),new(a.x+12,a.y+2),ink);
                }else Arrow(u,a.x,a.y,i,pulse&&current?21:16,current?InkUI:tint);
            }
            for(int i=-5;i<=5;i++){
                float v=8+11*(1+Sin(i*.8f+f*7));
                u.Box(190+i*21,691-v,10,v,4,Alpha(Tone(i),.76f));
            }
            if(age<Rest&&feedback<=0)u.Icon("pause",195,324,38,White);
            else if(Progress==0&&feedback<=0){
                float a=Reduced?.75f:Repeat(1.7f*f,1);
                int i=Direction;
                float dx=67*Horizontal(i),dy=67*Vertical(i);
                u.Line(195,622,195+dx,622+dy,4,Alpha(White,.48f));
                TapCue(u,195+dx*a,622+dy*a);
            }
        }
#if UNITY_STANDALONE
        public override PetTouch Demo(float dt){
            if(feedback>0)return default;
            if(down)return Finger(195+Horizontal(Direction)*68,635+Vertical(Direction)*68,false,true);
            return age+2*dt>=Beat?Finger(195,635,true):default;
        }
#endif
    }
}
