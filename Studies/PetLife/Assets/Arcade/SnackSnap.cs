using UnityEngine;
using static UnityEngine.Mathf;
using static AlienPet.Abyss.PetUI;

namespace AlienPet.Abyss
{
    internal sealed class SnackSnap : ReflexGame
    {
        static readonly string[] Snacks={"apple","pie","candy","lemon","cake","icecream"};
        const float Mouth=550;
        float Reach=>202-Rank*6;
        float flight,age,trayAge=1;
        bool licking,hit,decoy;
        Vector2 caught;
        int Path=>Rank==0?Variant(0,2):Variant(Progress,2);
        int Pick=>Variant(Progress,Snacks.Length);
        float Transit=>Rank==0?3.1f:Rank==1?2.52f:Rank==2?2.32f:2.12f;
        bool Tray=>Rank>=2;
        float Bounce=>Variant(Progress/2,3)*.035f+.35f;
        const float CatchY=394;
        public SnackSnap(int seed,int tier):base(seed,tier){Size=.85f;Y=610;Pose();}
        Vector2 Food(float f,bool other=false){
            float x=Lerp(-25,415,f);
            if((Path==1)!=other)x=390-x;
            // Screen Y increases downwards. The flight is a toss in the
            // opening rounds. Later, the snack drops onto a sprung tray.
            // In normalized time z, both sides of the impact have equal
            // acceleration and the launch speed has half the incoming size.
            float y=610-(other?147:Rank==0?184:209)*4*f*(1-f);
            if(Tray&&!other){
                float z=(f-Bounce)/Bounce;
                y=CatchY+134*z*(z<0?z+2:z-1);
            }
            return new Vector2(x,y);
        }
        bool Reachable(Vector2 snack)=>(snack-new Vector2(195,Mouth)).sqrMagnitude<=Reach*Reach;
        bool CanCatch(Vector2 snack)=>Reachable(snack)&&(!Tray||flight>=Bounce);
        public override void Cancel(){}
        protected override void Play(float dt,PetTouch p){
            age+=dt;trayAge+=dt;
            if(licking){
                if(age>=.65f){
                    if(hit)Point(195,Mouth,Abs(flight-.5f)<.095f);
                    licking=false;age=flight=0;
                }
            }else{
                Vector2 snack=Food(flight);
                if(Press(p)&&StartMove()){
                    float distance=p.Distance(snack.x,snack.y);
                    var wrong=Food(flight,true);
                    decoy=Rank==3&&p.Distance(wrong.x,wrong.y)<=40&&p.Distance(wrong.x,wrong.y)<distance;
                    hit=!decoy&&CanCatch(snack)&&distance<=45;
                    caught=hit?snack:decoy?wrong:new Vector2(195,Mouth)+
                        Vector2.ClampMagnitude(new Vector2(p.X-195,p.Y-Mouth),Reach);
                    licking=true;age=0;
                    Cue("release");
                    if(!hit)Miss();
                }else{
                    bool prior=CanCatch(snack);
                    float previous=flight;
                    flight+=dt/Transit;
                    if(Tray&&previous<Bounce&&flight>=Bounce){
                        trayAge=(flight-Bounce)*Transit;
                        Cue("hit");
                    }
                    else if(!prior&&CanCatch(Food(flight)))Cue("link");
                    if(flight>=1){
                        if(Started)Miss();
                        flight=0;
                    }
                }
            }
            Pose();
        }
        void Pose(){
            Vector2 aim=licking?caught:Food(flight);
            float bite=licking?Sin(PI*Clamp01((age-.25f)/.40f)):0;
            Look=Clamp((aim.x-X)/140,-1,1);LookUp=1-bite;
            Tilt=Reduced?0:-Look*7;
            Stretch=1-.32f*bite+(licking?.24f*Sin(PI*Clamp01(age/.31f)):.035f*Sin(6*ArtTime));
            Hint=licking?(hit?"Yum!":decoy?"Check the snack at the top":"Almost! Tap inside the arc"):
                Tray&&flight<Bounce?"Wait for the bounce":
                Rank==3?"Catch only the snack shown above":
                CanCatch(aim)?"Tap the glowing snack!":Tray?"Catch it as it bounces":"Tap the snack when it glows";
        }
        void Tongue(PetUI u){
            float t=Clamp01(age/.43f),s=Sin(PI*t);
            // Keep the food moving until the tongue actually intercepts it.
            Vector2 tip=hit?Food(flight+Min(age,.215f)/Transit):caught;
            if(s<.04f){if(hit&&t<.5f)u.Badge(Snacks[Pick],tip.x,tip.y,61);return;}
            Vector2 start=new(195,Y-30*Stretch),end=Vector2.Lerp(start,tip,s);
            Vector2 a=start;
            for(int i=1;i<=12;i++){
                float k=i/12f;
                Vector2 b=Vector2.Lerp(start,end,k);
                b.x+=Sin(k*PI)*s*(hit?12:38);
                float w=12-6*k;
                u.Line(a.x,a.y,b.x,b.y,w+3,InkUI);
                u.Line(a.x,a.y,b.x,b.y,w,Coral);
                u.Dot(b.x,b.y,w*.5f,Coral);
                a=b;
            }
            if(hit){
                Vector2 bite=t<.5f?tip:end;
                u.Badge(Snacks[Pick],bite.x,bite.y,61*(t<.5f?1:s));
            }
        }
        protected override void Draw(PetUI u){
            float f=ArtTime;
            Landing(u,195,Y,86,Coral);
            if(Won)return;
            Vector2 snack=Food(flight);
            bool active=CanCatch(snack)&&!licking;
            u.Arc(195,Mouth,Reach,4,PI+.56f,2*PI-.56f,active?Mint:Alpha(White,.54f));
            for(int i=0;i<17;i++){
                float a=PI+.56f+i*(PI-1.12f)/16;
                u.Dot(195+Cos(a)*(Reach-9),Mouth+Sin(a)*(Reach-9),1.6f,White);
            }
            if(Tray){
                float x=Food(Bounce).x;
                float push=Reduced?0:10*Sin(PI*Clamp01(trayAge/.22f));
                u.Box(x-8,CatchY+34,16,29,4,Navy);
                u.Box(x-3,CatchY+36+push,6,22-push,2,Gold);
                Landing(u,x,CatchY+26+push,39,HoneyUI);
            }
            u.Enamel(145,163,100,68,30,IvoryUI);
            u.Badge(Snacks[Pick],195,197,52);
            if(licking){
                float follow=flight+age/Transit;
                if(!hit&&follow<1){
                    var missed=Food(follow);
                    u.Badge(Snacks[Pick],missed.x,missed.y,61);
                }
                if(Rank==3&&follow<1){
                    var wrong=Food(follow,true);
                    u.Badge(Snacks[(Pick+3)%Snacks.Length],wrong.x,wrong.y,52);
                }
                if(age<.43f)Tongue(u);
                if(hit&&age>.29f)u.Icon("heart",249,480-32*age,26,Coral);
                return;
            }
            if(Rank==3){
                Vector2 other=Food(flight,true);
                if(active&&Reachable(other))Halo(u,other.x,other.y,34,Mint,f);
                u.Badge(Snacks[(Pick+3)%Snacks.Length],other.x,other.y,52);
            }
            for(int i=1;i<=6;i++){
                Vector2 trail=Food(Max(0,flight-i*.018f));
                u.Dot(trail.x,trail.y,7-i,Alpha(Gold,.63f-.095f*i));
            }
            if(active){
                u.Glow(snack.x,snack.y,64,Alpha(Mint,.68f));
                Halo(u,snack.x,snack.y,36,Mint,f);
                if(Progress==0)TapCue(u,snack.x+24,snack.y+28);
            }
            u.Badge(Snacks[Pick],snack.x,snack.y,61);
        }
#if UNITY_STANDALONE
        bool lift;
        public override PetTouch Demo(float dt){
            Vector2 a=Food(flight);
            if(lift){lift=false;return Finger(a.x,a.y,false,true);}
            if(licking||flight<(Tray?Bounce+.07f:.38f)||!CanCatch(a))return default;
            lift=true;
            return Finger(a.x,a.y,true);
        }
#endif
    }
}
