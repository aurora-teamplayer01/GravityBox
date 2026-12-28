using UnityEngine;
using static UnityEngine.Mathf;
using static AlienPet.Abyss.PetUI;

namespace AlienPet.Abyss
{
    // The air front crosses COghe at the end of a compression. At higher
    // ranks the first cloud clears a short opening before the second gust.
    internal sealed class Achoo : ReflexGame
    {
        internal override float FootLift=>Deck-Y;
        enum Mode { Ready, Duck, Spring, Splat, Land }
        Mode mode;
        float age,release;
        bool between,passed;
        const float Deck=605,Pastry=308;
        int Side=>Variant(Progress,2)==0?-1:1;
        float First=>Rank==0?1.4f:(Rank==3?.78f:1.08f)+.10f*Variant(Progress,3);
        bool Double=>Rank==1||Rank==3;
        float Last=>First+(Rank==1?.74f:Rank==3?.58f:0);
        float Window=>Rank==0?1.62f:Rank==1?1.18f:Rank==2?.88f:High?.58f:.72f;
        bool High=>Rank==3&&Variant(Progress,3)!=0;
        float JetY=>High?509:552;
        static float Hop(float s)=>4*s*(1-s);
        float Charge=>1-Clamp01(Abs(release-.4f*Window)/(.6f*Window));
        float AirTime=>.78f+.062f*Charge;
        public Achoo(int seed,int tier):base(seed,tier){Size=.73f;Pose();}
        void Reset(){
            mode=Mode.Ready;age=0;between=passed=false;
        }
        public override void Cancel(){
            if(mode==Mode.Duck){Reset();Pose();}
        }
        protected override void Play(float dt,PetTouch p){
            age+=dt;
            if(mode==Mode.Ready && Press(p) && StartMove()){
                age=0;mode=Mode.Duck;Cue("stretch");
            }
            if(mode==Mode.Duck){
                if(Double&&!passed&&age>=First){passed=true;Cue("swim");}
                if(age>=Last&&!between){between=true;Cue("link");}
                if(p.Up || age>Last+Window){
                    release=age-Last;age=0;
                    if(release>=-.085f&&release<=Window){
                        mode=Mode.Spring;Cue("release");
                    }else{mode=Mode.Splat;Miss();}
                }
            }else if(mode==Mode.Spring&&age>=AirTime){
                mode=Mode.Land;age=0;
                Point(195,Deck-55,Abs(release-Window*.4f)<.17f);
            }else if(mode==Mode.Land&&age>.38f || mode==Mode.Splat&&age>.92f)Reset();
            Pose();
        }
        void Pose(){
            float elapsed=mode==Mode.Spring?Clamp01(age/AirTime):0;
            // Stored compression changes launch speed, not gravity.
            float h=Hop(elapsed);
            float peel=mode==Mode.Splat?Sin(PI*Clamp01(age/.92f)):0;
            float press=mode==Mode.Duck?SmoothStep(0,1,age/.20f):
                mode==Mode.Spring?1-SmoothStep(0,1,elapsed/.16f):0;
            float wake=mode==Mode.Duck&&!Reduced?Sin(PI*Clamp01((age-First)/.28f)):0;
            float land=mode==Mode.Land?Sin(PI*Clamp01(age/.38f)):0;
            X=195-Side*(94*peel+11*wake);
            Y=Deck-(374*AirTime*AirTime)*h-111*peel;
            Size=.72f+(Reduced?0:.19f*peel);
            Stretch=1-.66f*press+.24f*h-.34f*land-.48f*peel-.065f*wake;
            Tilt=Reduced?0:Side*(21*peel+7*h);
            Look=Side*(1-h)*(1-peel);LookUp=.3f+h*.7f;
            Hint=mode==Mode.Ready?(Rank==3?"Hold for two, then beat the third puff":"Hold down to duck under the wind"):
                mode==Mode.Splat?"Oops! Wait for the green light":
                mode!=Mode.Duck?"Boing!":between?"Release now!":
                Double?"Keep holding through both puffs":"Keep holding…";
        }
        void Puff(PetUI u,float eta,float offset){
            if(eta>1.12f||eta<-.56f)return;
            float x=195+Side*eta*187;
            for(int i=-1;i<=1;i++){
                float y=JetY+i*13+offset;
                float reach=Side*(i==0?69:45);
                u.Line(x,y,x+reach,y,5,Alpha(Sky,.73f));
                u.Dot(x,y,3,White);
                u.Line(x,y-1,x+reach,y-1,1.4f,White);
            }
        }
        protected override void Draw(PetUI u){
            float f=ArtTime;
            bool ready=mode==Mode.Duck&&between;
            float x=195+Side*134,y=JetY+(mode==Mode.Ready?6*Sin(4*f):0);
            // Cleaning drone with turbine, a status visor and an optical stalk.
            u.Box(x-5,187,10,435,5,Alpha(InkUI,.49f));
            u.Box(x-1,193,2,418,1,Alpha(Sky,.44f));
            u.Line(x,y-19,x,y-40,4,Navy);
            Color light=ready?Mint:Coral;
            u.Glow(x,y-42,25,light);u.Dot(x,y-42,6,light);
            u.Enamel(x-31,y-32,62,57,23,IvoryUI);
            u.Box(x-23,y-23,46,16,8,InkUI);
            for(int i=-1;i<=1;i+=2)u.Dot(x+i*9-Side*3,y-15,4,light);
            u.Orb(x,y+10,14,InkUI,Dim);
            u.Icon("sun",x,y+10,17,Sky);
            if(mode==Mode.Duck){
                Puff(u,First-age,0);
                if(Double)Puff(u,Last-age,0);
                if(Rank>=2)Puff(u,Last+Window-age,High?34:0);
            }
            if(Double&&mode==Mode.Duck&&!between){
                u.Dot(186,642,4,passed?Mint:Gold);u.Dot(204,642,4,Gold);
            }
            bool eaten=mode==Mode.Land||mode==Mode.Spring&&age>AirTime*.38f;
            if(!eaten){
                float by=Pastry+4*Sin(3*f);
                u.Glow(195,by,72,Alpha(Gold,.54f));
                u.Badge("cake",195,by,76);
                Halo(u,195,by,47,ready?Mint:Gold,f);
            }
            Landing(u,195,Deck,91,ready?Mint:Sky);
            if(mode==Mode.Splat){
                float slide=SmoothStep(0,1,age/.92f);
                for(int i=-1;i<=1;i+=2){
                    u.Box(X+i*12-4,Y-8,8,42*slide,4,C(0x112736,.65f));
                    u.Dot(X+i*12,Y-8+slide*42,4,InkUI);
                }
            }
            if(mode==Mode.Ready||mode==Mode.Duck){
                float v=ready?1-Clamp01((age-Last)/Window):Clamp01(age/Last);
                u.Enamel(119,650,152,40,20,ready?Mint:IvoryUI);
                if(mode==Mode.Ready)TapCue(u,195,670);
                else{
                    u.Box(136,666,118,8,4,Navy);
                    u.Box(136,666,118*v,8,4,ready?White:HoneyUI);
                    if(ready)Arrow(u,195,628,0,11,Mint);
                }
            }
        }
#if UNITY_STANDALONE
        public override PetTouch Demo(float dt){
            if(mode==Mode.Ready&&age>.40f)return Finger(195,670,true);
            return mode==Mode.Duck?Finger(195,670,false,age+dt>=Last+.31f):default;
        }
#endif
    }
}
