using UnityEngine;
using static UnityEngine.Mathf;
using static AlienPet.Abyss.PetUI;

namespace AlienPet.Abyss
{
    // The landing marker belongs to the ball, the sliding pad to the pet.
    // Strike the ball off-centre to steer its rebound into the bell.
    internal sealed class JellyJuggle : ReflexGame
    {
        internal override float FootLift=>Feet-Y;
        const float Contact=518,Feet=614,Floor=667,Gravity=650,Left=32,Right=358;
        enum Phase { Ready, Drop, Rebound, Rolled }
        Phase phase;
        float age,steer=195,from,launch,hitX,hitAge=2,speed,drift;
        bool perfect,offTarget;
        bool drag;
        Vector2 ball;
        float offset,nextOffset;
        int SideFor(int point)=>Variant(point,2)==0?1:-1;
        int Side=>SideFor(Progress);
        float LandingAt(int point,float shift)=>195+SideFor(point)*(Rank==0?65:67+Variant(point/2,4)*9)+shift;
        float Land=>LandingAt(Progress,offset);
        float Bell=>195-Side*(56+Variant(Progress,3)*13);
        float Sweet=>Rank==3?Land+(Land-Bell)/5:Land;
        float Apex(int point)=>Rank<2||point==Goal?260:Variant(point,3)==1?327:243;
        float FallTime(int point)=>Sqrt(2*(Contact-Apex(point))/Gravity);
        bool BanksAt(int point)=>Rank==1||Rank>=2&&Variant(point,3)!=0;
        bool Bank=>BanksAt(Progress);
        float Wall=>Side>0?Right:Left;
        float DestinationAt(int point,float shift){
            float x=LandingAt(point,shift);
            return BanksAt(point)?2*(SideFor(point)>0?Right:Left)-x:x;
        }
        float Destination=>DestinationAt(Progress,offset);
        float CatchRadius=>54-3*Rank;
        float Aim(float x)=>Land+(Land-x)*5;
        static float Reflect(float x)=>x>Right?2*Right-x:x<Left?2*Left-x:x;
        public JellyJuggle(int seed,int tier):base(seed,tier){
            Size=.69f;Y=Feet;
            Reset();
            Pose();
        }
        void Reset(){
            offset=nextOffset=0;
            age=0;phase=Phase.Ready;from=195-Side*53;
            ball=new Vector2(from,Apex(Progress));drag=false;
        }
        public override void Cancel(){drag=false;steer=X;speed=0;}
        void Slide(float dt){
            // Limited acceleration and braking distance, even for a tap from
            // one side to the other. Short steps keep 13 Hz inputs playable.
            while(dt>0){
                float t=Min(dt,1/120f);dt-=t;
                float dx=steer-X;
                float v=Sign(dx)*Min(650,Sqrt(2*4650*Abs(dx)));
                speed=MoveTowards(speed,v,t*4800);
                X=Clamp(X+speed*t,52,338);
                if(Abs(steer-X)<.5f&&Abs(speed)<105){X=steer;speed=0;}
                if(X<=52||X>=338)speed=0;
            }
            Tilt=Reduced?0:-speed*.015f;
        }
        protected override void Play(float dt,PetTouch p){
            if(Press(p)&&StartMove()){
                drag=true;
                if(phase==Phase.Ready){phase=Phase.Drop;age=0;Cue("grab");}
            }
            if(drag){
                if(p.Held||p.Up)steer=Clamp(p.X,52,338);
                if(p.Up)drag=false;
            }
            // Sample the head where the two bodies touch, not at frame end.
            float contact=FallTime(Progress);
            float before=phase==Phase.Drop?Clamp(contact-age,0,dt):dt;
            Slide(before);
            hitAge+=dt;age+=dt;
            switch(phase){
                case Phase.Drop:
                    float v=Clamp01(age/contact);
                    float raw=Lerp(from,Destination,v);
                    if(Bank&&Side*(raw-Wall)>=0&&Side*(Lerp(from,Destination,(age-dt)/contact)-Wall)<0)Cue("click");
                    ball.x=Reflect(raw);
                    ball.y=Min(Contact,Apex(Progress)+.5f*Gravity*age*age);
                    if(age>=contact){
                        float error=X-Land;
                        age-=contact;hitX=Land;
                        if(Abs(error)<=CatchRadius){
                            hitAge=age;Cue("hit");
                            perfect=Abs(X-Sweet)<8;
                            // Compute one uninterrupted arc in mirrored space. Only
                            // the bell in the last challenge can redirect it at the apex.
                            nextOffset=Rank==3?0:Clamp(-.85f*error,-23,23);
                            launch=Rank==3?Clamp(Aim(X),Left,Right):
                                (hitX+DestinationAt(Progress+1,nextOffset))*.5f;
                            offTarget=Rank==3&&Abs(launch-Bell)>50;
                            phase=Phase.Rebound;
                        }else{
                            drift=(Destination-from)/contact*(Bank?-1:1);
                            phase=Phase.Rolled;Miss();
                        }
                    }
                    break;
                case Phase.Rebound:
                    float rise=FallTime(Progress+1);
                    float lift=Clamp01(age/rise);
                    ball.x=Reflect(Lerp(hitX,launch,lift));
                    ball.y=Apex(Progress+1)+.5f*Gravity*Pow(Max(0,rise-age),2);
                    if(age>=rise){
                        if(offTarget){
                            Miss();age=0;phase=Phase.Rolled;
                            drift=(launch-hitX)/rise;hitX=ball.x;
                        }else{
                            Point(ball.x,ball.y,perfect);
                            offset=nextOffset;
                            from=ball.x;age-=rise;phase=Phase.Drop;
                        }
                    }
                    break;
                case Phase.Rolled:
                    float y=offTarget?Apex(Progress+1):Contact;
                    float impact=Sqrt(2*(Floor-Apex(offTarget?Progress+1:Progress))/Gravity);
                    float drop=impact-(offTarget?0:contact);
                    float roll=Max(0,age-drop);
                    float tFall=Min(age,drop);
                    ball.y=y+Gravity*tFall*((offTarget?0:contact)+.5f*tFall);
                    // A deadened bounce off the floor, then roll to a stop.
                    if(roll>0)ball.y=Floor-Min(40,Max(0,Gravity*roll*(.25f*impact-.5f*roll)));
                    ball.x=Reflect(hitX+drift*(tFall+.32f*(1-Exp(-3*roll))));
                    if(roll>.65f){offTarget=false;Reset();}
                    break;
            }
            if(before<dt)Slide(dt-before);
            Pose();
        }
        void Pose(){
            float profile=Clamp01(hitAge/.5f);
            Stretch=1-.28f*Sin(profile*2*PI)*(1-profile);
            Y=Feet-(Reduced?0:16*Sin(PI*profile));
            Look=Clamp((ball.x-X)/92,-1,1);LookUp=Clamp01((Contact+35-ball.y)/85);
            Hint=Won?"Great juggling!":phase==Phase.Rolled?"Try the glowing mark":
                Rank==3?"Aim the dotted bounce at the bell":
                Bank?"Bank shot! Follow the landing light":
                phase==Phase.Ready?"Slide COghe under the ball":"Follow the landing light";
        }
        protected override void Draw(PetUI u){
            u.Box(28,Feet,334,13,6,InkUI);
            for(int i=0;i<15;i++)u.Dot(41+i*22,Feet+6,2,Dim);
            Landing(u,X,Feet,47,Mint);
            if(!Won&&phase!=Phase.Rolled){
                float aim=phase==Phase.Rebound?hitX:Sweet;
                if(Bank&&phase!=Phase.Rebound){
                    float t=FallTime(Progress)*(Wall-from)/(Destination-from);
                    float y=Apex(Progress)+.5f*Gravity*t*t;
                    float hit=Reduced?0:Clamp01(1-Abs(age-t)/.18f);
                    float wx=Wall+Side*(23+4*hit);
                    u.Box(wx-5,y-38,10,76,5,Navy);
                    u.Box(wx-4,y-34,8,68,4,hit>0?White:Sky);
                    for(int i=-1;i<=1;i++)u.Dot(wx,y+14*i,2,InkUI);
                }
                if(phase!=Phase.Rebound){
                    u.Glow(aim,Feet+20,49,Alpha(HoneyUI,.58f));
                    u.Tri(new(aim,Feet+11),new(aim-11,Feet+25),new(aim+11,Feet+25),HoneyUI);
                    for(int i=0;i<2;i++)u.Line(aim-17,Feet+32+i*5,aim+17,Feet+32+i*5,2,Gold);
                }
                if(Rank==3){
                    float bx=phase==Phase.Rebound?launch:Clamp(Aim(X),Left,Right);
                    float dy=Apex(Progress+1)-260;
                    bool on=Abs(bx-Bell)<=50&&(phase==Phase.Rebound||Abs(Land-X)<=CatchRadius);
                    u.Line(Bell,151,Bell,199+dy,4,Dim);
                    u.Glow(Bell,214+dy,54,Alpha(on?Mint:Gold,.56f));
                    u.Dot(Bell,238+dy,8,HoneyUI);
                    u.Gradient(Bell-23,188+dy,46,44,22,IvoryUI,HoneyUI);
                    u.Enamel(Bell-31,222+dy,62,10,5,on?Mint:Gold);
                    if(phase!=Phase.Rebound){
                        for(int i=1;i<10;i++){
                            float f=i/10f;
                            float x=Lerp(Land,bx,f);
                            if(x>22&&x<368)u.Dot(x,Lerp(Contact,Apex(Progress+1),f*(2-f)),3,on?Mint:Dim);
                        }
                    }
                }
            }
            float x0=ball.x,y0=ball.y;
            u.Glow(x0,y0,51,Alpha(Coral,.64f));
            u.Badge("ball",x0,y0,59);
            u.Arc(x0,y0,28,2,ArtTime*4,ArtTime*4+1.6f,White);
            if(!Won&&phase==Phase.Ready){
                float v=Reduced?.75f:Repeat(ArtTime*.8f,1);
                u.Line(195,683,Sweet,683,3,Alpha(White,.6f));
                TapCue(u,Lerp(195,Sweet,v),683);
            }
        }
#if UNITY_STANDALONE
        public override PetTouch Demo(float dt){
            if(phase==Phase.Rolled)return default;
            if(!drag)return Finger(X,685,true);
            return Finger(Sweet,685);
        }
#endif
    }
}
