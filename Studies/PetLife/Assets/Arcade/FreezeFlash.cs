using UnityEngine;
using static UnityEngine.Mathf;
using static AlienPet.Abyss.PetUI;

namespace AlienPet.Abyss
{
    // Keep dancing through the countdown. A tap fixes the *current* pose.
    // Each shutter consumes the pose, including the frames of a burst.
    internal sealed class FreezeFlash : ReflexGame
    {
        internal override float FootLift=>554-Y;
        const float HopPeriod=.63f;
        float age,hold,print,dance,landing;
        int origin,poseSide;
        bool still,good,warn;
        int Lens=>Rank<2?0:Variant(Progress*2+Progress/3,3)-1;
        bool Sides=>Rank>=2;
        int MovingTo=>print>0?origin:Lens;
        float Truck{
            get{
                if(!Sides||Reduced||print>0)return MovingTo;
                float v=SmoothStep(0,1,Clamp01(age/(Interval-Window-.08f)));
                // The final burst swings toward the opposite mark before
                // returning. It always locks before the green signal.
                float pass=Rank==3&&Progress%3==2?.52f*Sin(v*PI):0;
                return Lerp(Lerp(origin,MovingTo,v),MovingTo==1?-1:1,pass);
            }
        }
        float Interval=>Rank==0?2.5f:Rank==3?1.35f+.15f*Variant(Progress*3,4):
            Rank==2?(Progress%3==0?1.94f:1.63f):Progress%3==0?2.14f:1.69f;
        float Window=>1.12f-.14f*Rank;
        float Until=>Interval-age;
        bool Light=>Until<=Window;
        public FreezeFlash(int seed,int tier):base(seed,tier){
            Size=.94f;Pose();
        }
        public override void Cancel(){
            if(print>0)return;
            still=warn=false;age=0;
            Pose();
        }
        protected override void Play(float dt,PetTouch p){
            if(print>0){
                landing=Min(HopPeriod,landing+dt);
                print=Max(0,print-dt);
                if(print<=0){still=false;age=0;warn=false;}
                Pose();return;
            }
            if(Press(p)&&StartMove()){
                int side=!Sides?0:p.X<143?-1:p.X>247?1:0;
                // A mistap on the wrong column can be corrected up to the shot.
                still=!still||poseSide!=side;poseSide=side;hold=0;
                Cue(still?"click":"swim");
            }
            age+=dt;
            if(still){
                hold+=dt;
                landing=Min(HopPeriod,landing+dt);
            }else{dance+=dt;landing=Repeat(landing+dt,HopPeriod);}
            if(Light&&!warn){Cue("stretch");warn=true;}
            if(Until<=0){
                if(Started){
                    origin=Lens;
                    good=still&&hold<=Window+.10f&&poseSide==Lens;
                    print=Rank==0?.76f:.53f;
                    Cue("click");
                    if(good)Point(X,Y-123,hold<.31f);
                    else Miss();
                }else{age=0;warn=false;}
            }
            Pose();
        }
        void Pose(){
            float t=dance*4.5f;
            float side=Sin(t);
            // Lock the expression but carry the vertical momentum to the
            // floor. A camera tap never leaves the pet floating in a pose.
            float phase=Clamp01(landing/HopPeriod);
            float hop=4*phase*(1-phase);
            float squash=Sin(PI*Clamp01(phase/.21f));
            X=195+(Reduced?13:56)*side;
            Y=554-(Reduced?6:39)*hop;
            Tilt=(Reduced?5:21)*side;
            Stretch=1+(Reduced?.06f:.18f)*Sin(t*2)-(Reduced?0:.19f*squash);
            Look=still?poseSide*.85f:-side*.8f;LookUp=.74f;
            Hint=print>0?(good?"Picture perfect!":"Tap when the lens turns green"):
                still&&hold+Until>Window+.10f?"Too early! Tap again to dance":
                Sides&&Light&&(!still||poseSide!=Lens)?
                    (Lens<0?"Tap the left camera!":Lens>0?"Tap the right camera!":"Tap the middle camera!"):
                Sides&&!still?"Wait, then match the camera position":
                still?"Hold that pose!":Light?"Tap now to freeze!":"Dance until the light turns green";
        }
        void Camera(PetUI u,float x,float y,bool lit){
            Color color=lit?Mint:HoneyUI;
            u.Box(x-21,y-35,42,18,7,Dim);
            u.Enamel(x-48,y-25,96,59,16,IvoryUI);
            u.Dot(x,y+6,26,Navy);
            u.Orb(x,y+6,20,Sky,InkUI);
            u.Dot(x,y+6,14,InkUI);
            u.Dot(x-5,y,4,White);
            u.Arc(x,y+6,18,3,.18f,1.7f,color);
            u.Glow(x+33,y-12,21,color);u.Dot(x+33,y-12,6,color);
            if(print>0){
                if(!Reduced)u.Glow(x+33,y-12,84,Alpha(White,print*.81f));
                return;
            }
            u.Arc(x,y+5,57,4,-PI/2,PI*1.5f,Alpha(White,.24f));
            u.Arc(x,y+5,57,5,-PI/2,PI*1.5f-2*PI*age/Interval,color);
            if(lit){
                u.Glow(x,y+5,82,Alpha(Mint,.29f));
                u.Icon("pause",x,y+6,18,White);
            }
        }
        protected override void Draw(PetUI u){
            bool shot=print>0;
            bool lit=Light&&!shot;
            Color tone=shot?(good?Mint:Coral):lit?Mint:White;
            float rail=225,offset=Truck*103;
            u.Box(52,rail-7,286,14,7,Navy);
            u.Box(59,rail-2,272,4,2,Dim);
            for(int i=-1;i<=1;i++)u.Dot(195+i*103,rail,6,InkUI);
            Camera(u,195+offset,rail,lit);
            for(int side=-1;side<=1;side+=2)for(int up=-1;up<=1;up+=2){
                float x=195+157*side,y=454+134*up;
                u.Line(x,y,x-31*side,y,5,tone);
                u.Line(x,y+up*2,x,y-31*up,5,tone);
                if(shot){
                    u.Line(x,y,195,y,4,tone);u.Line(x,y,x,454,4,tone);
                }
            }
            if(shot){
                u.Enamel(121,609,148,43,21,tone);
                u.Icon(good?"heart":"close",195,630,26,InkUI);
                return;
            }
            float f=ArtTime;
            for(int i=-1;i<=1;i+=2){
                if(!still)u.Icon("note",195+i*117,381+i*17*Sin(f*5),24,i<0?Lilac:Gold);
                if(lit)u.Glow(195+i*150,451,46,Alpha(Mint,.45f));
            }
            for(int i=Sides?-1:0;i<=(Sides?1:0);i++){
                float x=195+i*103;
                bool now=lit&&i==Lens,locked=still&&poseSide==i;
                u.Enamel(x-45,630,90,54,26,now?Mint:locked?Coral:IvoryUI);
                u.Icon(locked?"pause":"camera",x,657,29,InkUI);
                if(now&&!locked)TapCue(u,x+24,662);
            }
        }
#if UNITY_STANDALONE
        bool lift;
        public override PetTouch Demo(float dt){
            if(lift){lift=false;return Finger(195+poseSide*103,659,false,true);}
            if(print>0||still||Until>.34f)return default;
            lift=true;
            return Finger(195+Lens*103,659,true);
        }
#endif
    }
}
