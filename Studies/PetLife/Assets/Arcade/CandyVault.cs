using UnityEngine;
using static UnityEngine.Mathf;
using static AlienPet.Abyss.PetUI;

namespace AlienPet.Abyss
{
    // Soft anchor, one continuous launch, a magnet on contact. Preview uses
    // the flight integrator too, including the curved bounce off a buffer.
    internal sealed class CandyVault : PetArcade
    {
        internal override float FootLift=>shot||Back?20:0;
        readonly struct Gate {
            public readonly Vector2 Sweet,DrumA,DrumB;
            public readonly float Sway;
            public Gate(float x,float y,float sway=0,Vector2 drumA=default,Vector2 drumB=default){
                Sweet=new Vector2(x,y);Sway=sway;DrumA=drumA;DrumB=drumB;
            }
        }
        static readonly Gate[] Lab={
            new(282,414),new(122,239),new(258,586,0,new(195,407)),new(283,247,33,new(272,407)),
            new(92,541,33,new(214,407)),new(118,233,33,new(118,407),new(253,356)),
            new(295,534,33,new(206,407),new(121,473)),new(166,312,59,new(257,407),new(99,356))
        };
        static readonly Gate[][] Lessons={
            new[]{Lab[0],Lab[1]},
            new Gate[]{
                new(278,296),new(238,579,0,new(262,434)),
                new(99,240,0,new(177,405)),new(123,524,0,new(113,388))
            },
            new Gate[]{
                new(237,345,39),new(101,244,25),
                new(260,574,31,new(153,399)),new(126,250,35,new(186,418)),
                new(138,536,44,new(133,402)),new(225,234,62,new(208,360))
            },
            new Gate[]{
                new(269,272,34,new(211,410)),new(132,576,48,new(177,433)),
                new(241,235,27,new(118,398),new(271,441)),new(240,548,56,new(138,387),new(261,367)),
                new(128,256,39,new(111,429),new(263,364)),new(263,569,44,new(197,374),new(106,466)),
                new(124,254,41,new(168,467),new(241,355)),new(194,525,78,new(110,384),new(260,391))
            }
        };
        readonly Gate[] gates;
        ref readonly Gate Current=>ref gates[Min(Progress,Goal-1)];
        const float MaxPull=131,Tick=1/120f,Speed=6.85f,Radius=39;
        readonly Vector2[] trail=new Vector2[13];
        int trails,ricochets,misses,charged;
        readonly int tier;
        readonly float[] springAge={1,1};
        const float Recoil=.225f,Windup=PI*.5f*Recoil/Speed;
        float launchAge;
        Vector2 sling;
        // The specified drum must actually be hit. A wall never charges it.
        // Keep its charge after a miss to allow a two-stroke solution.
        int Locks=>tier switch{
            1=>Progress==1||Progress==3?1:0,
            2=>Progress==2||Progress>=4?1:0,
            3=>Progress<2?1:Progress==3||Progress>=6?3:1<<((Progress+Seed)&1),
            _=>0
        };
        int Missing=>Locks&~charged;
        bool grabbed,shot,armed;
        Vector2 origin,pull,seat,pos,v,from,glint;
        float t,flight,accumulator,launchTime,catchAge=1,backAge=1,flash=1;
        static readonly Color Pink=C(0xff7097),Teal=C(0x54e3cb);
        bool Back=>backAge<.44f;
        bool Free=>!Won&&!Back&&!shot&&catchAge>=.36f;
        float Grip=>Radius+Min(3,misses)*4;
        int Bumpers=>Current.DrumA.x==0?0:Current.DrumB.x==0?1:2;
        bool Mirror=>(Seed&1)!=0;
        Vector2 Layout(Vector2 pt){
            if(Mirror)pt.x=390-pt.x;
            return pt;
        }
        Vector2 Target(float at){
            var gate=Current;
            var pos=Layout(gate.Sweet);
            if(gate.Sway>0){
                float w=Sin((1.45f+.086f*Progress)*at+Seed);
                pos.x+=w*gate.Sway;
            }
            return pos;
        }
        Vector2 Bumper(int i)=>Layout(i==0?Current.DrumA:Current.DrumB);
        public CandyVault(int seed,int tier=-1):base(seed){
            this.tier=tier;gates=tier<0?Lab:Lessons[tier];
            Goal=gates.Length;Size=.455f;
            seat=pos=Layout(new Vector2(92,584));Pose();
        }
        public override void Cancel(){
            if(!grabbed)return;
            grabbed=armed=false;pull=Vector2.zero;
            pos=seat;Pose();
        }
        int Integrate(ref Vector2 at,ref Vector2 speed,float dt){
            speed.y+=616*dt;at+=speed*dt;
            int hit=0;
            if(at.x<43||at.x>347){
                at.x=Clamp(at.x,43,347);
                if((at.x<195)==(speed.x<0)){speed.x*=-.93f;hit=1;}
            }
            if(at.y<183){speed.y=Abs(speed.y)*.93f;at.y=183;hit=1;}
            for(int j=0;j<Bumpers;j++){
                Vector2 disk=Bumper(j),n=at-disk;
                if(n.sqrMagnitude>49*49)continue;
                n.Normalize();
                at=disk+49*n;
                float dot=Vector2.Dot(speed,n);
                if(dot<0){speed-=2.06f*dot*n;hit|=2<<j;}
            }
            return hit;
        }
        void Flight(float dt){
            // A stretched slingshot accelerates to the saved launch speed
            // at the anchor. Advance the ballistic clock only after release.
            if(launchAge<Windup){
                float advance=Min(Windup-launchAge,dt);
                launchAge+=advance;dt-=advance;
                pos=seat-Recoil*sling*Cos(PI*.5f*launchAge/Windup);
            }
            accumulator+=dt;
            while(accumulator>=Tick){
                accumulator-=Tick;
                flight+=Tick;
                int hit=Integrate(ref pos,ref v,Tick);
                if(hit!=0){
                    ricochets++;glint=pos;flash=0;
                    int drums=hit>>1;
                    bool unlocked=(Missing&drums)!=0;
                    charged|=drums;
                    for(int j=0;j<2;j++)if((drums&(1<<j))!=0)springAge[j]=0;
                    Cue(unlocked?"relay":drums!=0?"drum":"hit");
                }
                var target=Target(launchTime+flight);
                if(Missing==0&&(pos-target).sqrMagnitude<=Grip*Grip){
                    from=pos;catchAge=0;seat=target;glint=target;flash=0;
                    Score+=100+Min(3,ricochets)*25+(misses==0?30:0);
                    EarnAt(target,Pink,ricochets>0);
                    Progress++;shot=false;misses=charged=0;Won=Progress==Goal;
                    Cue(ricochets>0?"combo":"star");
                    return;
                }
                if(pos.y>678||flight>1.84f){
                    shot=false;misses++;backAge=0;from=pos;
                    Cue("miss");return;
                }
            }
            for(int j=trail.Length-1;j>0;j--)trail[j]=trail[j-1];
            trail[0]=pos;trails=Min(trails+1,trail.Length);
        }
        public override void Step(float dt,PetTouch p){
            if(Won)return;
            dt=Clamp(dt,0,.125f);
            t+=dt;catchAge+=dt;backAge+=dt;flash+=dt;
            springAge[0]+=dt;springAge[1]+=dt;
            if(shot)Flight(dt);
            else if(Free){
                if(p.Down&&p.In(0,135,390,589)){
                    origin=new Vector2(p.X,p.Y);grabbed=true;armed=false;Cue("grab");
                }
                if(grabbed){
                    if(p.Held||p.Up)pull=Vector2.ClampMagnitude(origin-new Vector2(p.X,p.Y),MaxPull);
                    if(!armed&&pull.magnitude>45){Cue("stretch");armed=true;}
                    if(p.Up){
                        grabbed=false;
                        if(pull.magnitude>13 && StartMove()){
                            shot=true;launchTime=t+Windup;launchAge=accumulator=flight=0;trails=ricochets=0;
                            sling=pull;v=sling*Speed;pos=seat-Recoil*sling;Cue("release");
                        }
                        pull=Vector2.zero;
                    }
                }
            }
            Pose();
        }
        void Pose(){
            float kick=Sin(Clamp01(catchAge/.43f)*PI);
            if(!shot){
                if(Back)pos=Vector2.Lerp(from,seat,SmoothStep(0,1,backAge/.44f));
                else if(catchAge<.22f)pos=Vector2.Lerp(from,seat,SmoothStep(0,1,catchAge/.22f));
                else pos=seat-pull*Recoil;
            }
            Stretch=shot?1+Min(.39f,Abs(v.y)*.00048f):1-.38f*pull.magnitude/MaxPull-.27f*kick;
            if(shot&&!Reduced){
                float extension=Clamp01(launchAge/Windup);
                Stretch=Lerp(1-.38f*sling.magnitude/MaxPull,Stretch,extension);
                if(flash<.18f)Stretch-=.22f*Sin(PI*flash/.18f);
            }
            Tilt=shot?Clamp(-v.x*.028f,-22,22):pull.x*.15f;
            X=pos.x;Y=pos.y+26*Stretch;
            Vector2 look=(Target(t)-pos).normalized;
            Look=look.x;LookUp=-look.y;
            Hint=Won?"Sweet finish!":
                Missing!=0?(Missing==3?"Bounce on both bolts to free the candy":"Hit the glowing drum to unlock the candy"):
                Back&&charged!=0?"Unlocked! Aim for the candy":Back?"Almost! Try another angle":shot?"Catch the candy!":
                grabbed?(gates==Lab?"Release to spring!":"Release when the star appears"):misses>0?"Guide the dots through the candy":
                gates!=Lab&&Current.Sway>0?"Lead the candy, then release on the star":
                Bumpers>0?"Bounce off the gold drums for bonus points":"Pull away from the candy, then release";
        }

        internal static void Sweet(PetUI u,float x,float y,float s){
            u.Glow(x,y,36*s,Alpha(Pink,.51f));
            for(int i=-1;i<=1;i+=2){
                u.Tri(new(x+i*s*10,y),new(x+i*s*26,y-11*s),new(x+i*s*26,y+11*s),C(0xffa657));
                u.Line(x+i*13*s,y,x+i*24*s,y-6*s,2*s,Gold);
                u.Line(x+i*13*s,y+3*s,x+i*24*s,y+7*s,2*s,Pink);
            }
            u.Orb(x,y,16*s,White,White);u.Orb(x,y,14.5f*s,Pink,C(0xd42864));
            u.Icon("heart",x,y+1*s,17*s,White);
            u.Arc(x,y,12*s,2*s,3.63f,4.71f,Alpha(White,.75f));
        }
        void Drum(PetUI u,int index,float t){
            Vector2 b=Bumper(index);
            int mask=1<<index;
            bool live=(Missing&mask)!=0;
            bool done=(Locks&charged&mask)!=0;
            float x=b.x,y=b.y;
            float age=springAge[index];
            float compression=Reduced||age>.33f?0:6*Exp(-10*age)*Sin(38*age);
            if(live){
                u.Glow(x,y,48,Alpha(Gold,.51f));
                u.Arc(x,y,34+2*Sin(t*3),2.5f,0,2*PI,Gold);
            }
            u.Glow(x,y,40,Alpha(Gold,.23f));
            u.Orb(x,y+4,27,Navy,Navy);
            u.Orb(x,y,27-compression,done?Mint:Gold,done?Teal:C(0xf99249));
            u.Arc(x,y,26-compression,2,3.32f,5.8f,White);
            u.Orb(x,y,19-compression,C(0x5a4745),C(0x243048));
            u.Icon(done?"check":"bolt",x,y,23-compression,done?Mint:live?White:Gold);
            u.Arc(x,y,31,2,t,t+1.3f,Gold);u.Arc(x,y,31,2,t+PI,t+PI+1.3f,Gold);
        }
        void Preview(PetUI u){
            var a=seat;var speed=pull*Speed;
            int hits=0,need=Missing;
            for(int i=1;i<=221;i++){
                int hit=Integrate(ref a,ref speed,Tick);
                hits|=hit;
                if((need&(hit>>1))!=0){
                    need&=~(hit>>1);
                    u.Icon("spark",a.x,a.y,22,Gold);
                }
                if(need==0&&(a-Target(t+Windup+i*Tick)).sqrMagnitude<=Grip*Grip){
                    u.Glow(a.x,a.y,36,Alpha(Mint,.57f));
                    u.Icon("spark",a.x,a.y,26,White);
                    return;
                }
                if(a.y>678)return;
                if(i%5==0)u.Dot(a.x,a.y,3.5f-i*.009f,Alpha(hits>0?Gold:White,1-i*.004f));
            }
        }
        public override void Paint(PetUI u){
            float f=Reduced?0:t;
            for(int i=0;i<2;i++){
                float x=i==0?20:370;
                u.Box(x-4,158,8,521,4,Alpha(Navy,.7f));
                u.Box(x-2,165,4,505,2,Alpha(Teal,.53f));
                for(int j=0;j<10;j++)u.Box(x-4,183+j*52,8,3,1,Alpha(White,.62f));
            }
            for(int i=0;i<Bumpers;i++)Drum(u,i,f*1.63f);
            if(shot&&!Reduced)for(int j=1;j<trails;j++)u.Dot(trail[j].x,trail[j].y,11-j*.74f,Alpha(Teal,.26f-.018f*j));
            if(!shot){
                u.Arc(seat.x,seat.y,43,2,-PI,PI,Alpha(Teal,.37f));
                for(int i=-1;i<=1;i+=2){
                    float x=seat.x+i*36,y=seat.y+23;
                    u.Orb(x,y,6,White,Teal);
                    if(grabbed||Back){
                        u.Line(x,y,pos.x+i*15,pos.y+12,6,Navy);
                        u.Line(x,y-1,pos.x+i*15,pos.y+11,1.7f,Teal);
                    }
                }
                if(!Won&&!Back&&Progress==0&&!grabbed&&(gates==Lab||Current.Sway==0)){
                    float a=Repeat(f*.78f,1);
                    // Demonstrate a real launch at the stationary first candy.
                    // The more advanced courses ask the player to aim unaided.
                    float rise=gates==Lab?57:gates==Lessons[0]?75:113;
                    float x=195+(Mirror?59:-59)*a,y=601+rise*a;
                    u.Line(195,601,x,y,3,Alpha(White,.55f));
                    u.Dot(195,601,3.4f,Mint);
                    u.Arc(x,y,10,2,0,2*PI,Alpha(White,1-a));
                    u.Dot(x,y,6,Alpha(White,1-a));
                }
            }
            if(!Won){
                Vector2 target=Target(t);
                u.Arc(target.x,target.y,Grip,1.6f,0,PI*2,Alpha(Mint,.64f));
                for(int i=0;i<3;i++){
                    float ang=f*1.5f+2*PI*i/3;
                    u.Arc(target.x,target.y,Grip+3,3,ang,ang+.62f,Mint);
                }
                Sweet(u,target.x,target.y,1+.06f*Sin(f*4));
                if(Missing!=0){
                    u.Arc(target.x,target.y,31,3,0,2*PI,Gold);
                    u.Dot(target.x,target.y+25,13,Navy);
                    u.Icon("lock",target.x,target.y+25,19,Gold);
                }
                if(grabbed&&pull.sqrMagnitude>169)Preview(u);
            }
            if(shot && flash<.42f&&!Reduced){
                float r=flash/.42f;
                for(int i=0;i<9;i++){
                    float a=i*2.4f;
                    u.Icon("spark",glint.x+Cos(a)*(32+38*r),glint.y+Sin(a)*(32+38*r),13*(1-r),Gold);
                }
            }
        }

#if UNITY_STANDALONE
        Vector2 ai;
        float wait;
        PetTouch AimDrum(Vector2 goal,float send){
            // Search pulls, not contact flags. Prefer a shot banking into a
            // sweet. Otherwise pick a quick return with one more lock open.
            int best=-1;
            for(int i=0;i<21;i++){
                float delay=.35f+.013f*(i%5);
                var velocity=(goal-seat+Vector2.right*((i-10)*5))/delay-Vector2.up*(308*delay);
                if(velocity.magnitude>MaxPull*Speed)continue;
                var aim=velocity/Speed;
                Vector2 point=seat;
                int need=Missing;
                for(int n=1;n<=221;n++){
                    need&=~(Integrate(ref point,ref velocity,Tick)>>1);
                    if(need==0&&(point-Target(send+n*Tick)).sqrMagnitude<25*25){
                        ai=aim;return Finger(195,423,true);
                    }
                    if(point.y>678||n==221){
                        if(need==Missing)break;
                        int value=(need==0?500:250)-n;
                        if(value>best){best=value;ai=aim;}
                        break;
                    }
                }
            }
            return best>=0?Finger(195,423,true):default;
        }
        // Simulate deliberate human strokes through the normal input path.
        // Never changes flight, position, score or the current target.
        public override PetTouch Demo(float dt){
            if(!Free)return default;
            if(!grabbed){
                wait=0;
                float send=t+(1+Ceil(.40f/dt))*dt+Windup;
                if(Missing!=0){
                    // Aim at a lit drum first. The rebound may collect the
                    // candy on this stroke, otherwise keep its charge.
                    var goal=Bumper((Missing&1)!=0?0:1);
                    return AimDrum(goal,send);
                }
                for(int i=0;i<22;i++){
                    float delay=.32f+i*.042f;
                    Vector2 delta=Target(send+delay)-seat;
                    var velocity=delta/delay-Vector2.up*(308*delay);
                    if(velocity.magnitude>MaxPull*Speed)continue;
                    var point=seat;bool bank=false;
                    for(int n=0;n<RoundToInt(delay/Tick);n++)if(Integrate(ref point,ref velocity,Tick)>0){bank=true;break;}
                    if(!bank){ai=(delta/delay-Vector2.up*(308*delay))/Speed;return Finger(195,423,true);}
                }
                // Find a bank shot around a bumper using visible geometry.
                for(int i=0;i<96;i++){
                    float a=2*PI*i/96;
                    Vector2 point=seat,velocity=new Vector2(Cos(a),Sin(a))*800;
                    for(int n=1;n<186;n++){
                        Integrate(ref point,ref velocity,Tick);
                        if(point.y>679)break;
                        if((point-Target(send+n*Tick)).sqrMagnitude<27*27){
                            ai=new Vector2(Cos(a),Sin(a))*800/Speed;return Finger(195,423,true);
                        }
                    }
                }
                return default;
            }
            wait+=dt;
            return Finger(195-ai.x*Clamp01(wait/.4f),423-ai.y*Clamp01(wait/.4f),false,wait+1e-5f>=.4f);
        }
#endif
    }
}
