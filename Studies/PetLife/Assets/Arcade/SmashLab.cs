using UnityEngine;
using static UnityEngine.Mathf;
using static AlienPet.Abyss.PetUI;

namespace AlienPet.Abyss
{
    // A stack only loses its top tile. The y sweep stops at every surface,
    // including the one after a turbo tile, even on a long frame.
    internal sealed class SmashLab : PetArcade
    {
        internal override float FootLift=>stage is Phase.Ready or Phase.Hit ? 0:20;
        enum Tile { Ice, Shield, Burst, Boost, Cracked, Spring }
        enum Phase { Ready, Drop, Hit, Bounce, Rise }
        enum Wave { Ice, Pair, Blast, Boost, Spark, Armor, Citadel }
        static readonly Wave[] Lab={Wave.Ice,Wave.Spark,Wave.Armor};
        static readonly Wave[][] Lessons={
            new[]{Wave.Ice},
            new[]{Wave.Pair,Wave.Blast},
            new[]{Wave.Boost,Wave.Spark},
            new[]{Wave.Spark,Wave.Armor,Wave.Citadel}
        };
        readonly Wave[] waves;
        Wave Current=>waves[section];
        const float Perch=245,Pitch=52,Floor=668,Windup=.11f,Gravity=1730,ReturnGravity=4200;
        readonly Tile[,] bricks=new Tile[3,6];
        readonly int[] count=new int[3];
        readonly float[] pulse=new float[3];
        Phase stage;
        float time,age,gripY,pressure,fall,releaseX,releaseY,launch,impact;
        bool holding,bonus;
        int section,lane=1,energy,chain;
        const string Pull="Drag down in a lane to squash COghe";
        static float LaneX(int a)=>195+(a-1)*104;
        float Top(int a)=>Floor-count[a]*Pitch;
        int Power=>pressure<.19f?0:pressure<.54f?1:pressure<.9f?2:3;
        bool Timed=>Current==Wave.Spark||Current==Wave.Armor||Current==Wave.Citadel;
        int Remix=>waves==Lab?0:Clamp(Seed,0,3);
        float Pearl=>195+115*Sin(((Current==Wave.Spark?2.15f:2.85f)+.10f*Remix)*time+(Seed%7));
        float Window=>36-2*Remix;
        bool Charged=>Timed&&Abs(Pearl-LaneX(lane))<Window;
        int EmptyLane=>Current==Wave.Pair?(Seed&1)*2:-1;
        bool Coil(int a)=>count[a]>0 && bricks[a,count[a]-1]==Tile.Spring;
        const string CoilHint="One bar on a spring for an extra punch";
        string Prompt=>Coil(lane)?CoilHint:Current==Wave.Ice?Pull:
            Current==Wave.Pair||Current==Wave.Blast?"Smash orange tiles to blast nearby stacks":
            Current==Wave.Boost?"Hit a lightning tile for two extra hits":
            Current==Wave.Spark&&waves==Lab?"Smash orange tiles to blast nearby stacks":
            "Catch the moving spark for extra power";

        public SmashLab(int seed,int tier=-1):base(seed){
            waves=tier<0?Lab:Lessons[tier];
            Goal=waves.Length*3-(Current==Wave.Pair?1:0);
            Size=.51f;
            Load();
            X=LaneX(lane);Y=Perch;
        }

        void Load(){
            lane=1;
            int variant=((Seed%3)+3)%3;
            for(int a=0;a<3;a++){
                int b=(a+variant)%3;
                if(a==EmptyLane){count[a]=0;continue;}
                if(Current==Wave.Ice)count[a]=3+(a==variant?Min(2,Remix):0);
                else if(Current==Wave.Pair||Current==Wave.Blast)
                    count[a]=a==1?3:4+(Current==Wave.Blast&&Remix>0&&a==2*(Seed&1)?1:0);
                else if(Current==Wave.Boost||Current==Wave.Spark)count[a]=4+(b&1);
                else count[a]=6;
                for(int j=0;j<count[a];j++)bricks[a,j]=Tile.Ice;
                if(Current==Wave.Ice)continue;
                if(Current==Wave.Pair||Current==Wave.Blast){
                    if(a==1)bricks[a,2]=Tile.Burst;
                    continue;
                }
                bricks[a,count[a]-1-b%2]=b==1?Tile.Boost:Tile.Burst;
                if(Current==Wave.Armor){
                    bricks[a,3]=Tile.Shield;
                    bricks[a,1]=b==1?Tile.Burst:Tile.Boost;
                    if(b!=1)bricks[a,0]=Tile.Shield;
                }else if(Current==Wave.Citadel){
                    // Punch through the outer shells to expose the center blast.
                    bricks[a,5]=Tile.Shield;
                    bricks[a,4]=a==1?Tile.Burst:Tile.Boost;
                    bricks[a,2]=Tile.Shield;
                    bricks[a,1]=b==0?Tile.Boost:Tile.Burst;
                }
                // The first spring is directly under the starting perch.
                // Later, read the spring before lining up the travelling spark.
                if((Current==Wave.Boost && a==1)||(Current==Wave.Spark && waves!=Lab && a==variant)||
                    (Current==Wave.Armor && waves!=Lab && b==1))
                    bricks[a,count[a]-1]=Tile.Spring;
            }
            Hint=Prompt;
        }

        public override void Cancel(){
            if(!holding)return;
            holding=false;pressure=0;
            Hint=Prompt;
        }

        public override void Step(float dt,PetTouch p){
            if(Won)return;
            time+=dt;
            for(int i=0;i<3;i++)pulse[i]=Max(0,pulse[i]-dt);
            if(stage==Phase.Ready){
                age+=dt;
                if(p.Down&&p.In(0,135,390,589)){
                    holding=true;gripY=p.Y;Cue("grab");
                }
                if(holding){
                    int last=Power;
                    pressure=Clamp01((p.Y-gripY)/100);
                    int aim=Clamp(FloorToInt((p.X-39)/104),0,2);
                    if(aim==EmptyLane)aim=1;
                    if(lane!=aim)Cue("click");
                    lane=aim;
                    if(Coil(lane)?last!=1&&Power==1:last<3&&Power==3)Cue("stretch");
                    Hint=count[lane]==0?"Slide across to another stack":Power==0?"Pull down a little farther":
                         Coil(lane)?Power==1?"Release now for a spring boost!":"Ease back to one bar":
                         Power<3?"Pull farther for a bigger hit":Charged?"Supercharged! Release now":"Let go to smash!";
                    if(p.Up){
                        holding=false;
                        if(Power==0||count[lane]==0){
                            Hint=Power==0?Pull:"Pick a stack with tiles left";
                            pressure=0;Cue("miss");
                        }else if(StartMove()){
                            bonus=Charged;
                            energy=Power+(bonus?2:0);
                            chain=0;releaseX=X;releaseY=Perch+pressure*37;
                            launch=0;fall=555+330*pressure+(bonus?125:0);
                            stage=Phase.Drop;age=0;
                            Hint=bonus?"Super smash!":"Here we go!";
                            Cue("release");
                        }else pressure=0;
                    }
                }
                if(stage==Phase.Ready){
                    float drift=LaneX(lane)-X;
                    X+=drift*(1-Exp(-18*dt));
                    Y=Perch+pressure*37;
                    Tilt=Reduced?0:Clamp(-drift*.14f,-14,14);
                    Stretch=1-pressure*.41f+(holding?0:Sin(2*PI*age*1.4f)*.025f);
                    Look=Clamp(drift/58,-1,1);LookUp=-.7f;
                    return;
                }
            }
            // Advance in short, bounded slices for reliable ripples and rebounds.
            while(dt>0&&stage!=Phase.Ready){
                float step=Min(dt,.008f);
                dt-=step;
                Advance(step);
            }
        }

        void Advance(float h){
            launch+=h;
            Tilt=0;Look=0;
            if(stage==Phase.Drop){
                if(launch<Windup){
                    float f=launch/Windup;
                    X=SmoothStep(releaseX,LaneX(lane),f);
                    // Elastic recoil. The derivative at the end is exactly
                    // the launch velocity passed to the free-fall phase.
                    Y=releaseY-fall*Windup*f*(1-f);
                    Stretch=SmoothStep(1-pressure*.41f,1.28f,f);
                    return;
                }
                if(launch-h<Windup){Y=releaseY;h=launch-Windup;}
                X=LaneX(lane);
                Stretch=1+Min(.34f,fall*.00031f);
                Y+=(fall+.5f*Gravity*h)*h;
                fall+=Gravity*h;
                if(Y<Top(lane))return;
                Y=Top(lane);
                impact=Clamp01(fall/1280);
                if(count[lane]==0 || energy<=0){Rebound();return;}
                var t=bricks[lane,count[lane]-1];
                if(t==Tile.Spring&&Power!=1){
                    // Overloading the coil bends it. A second hit can still
                    // break through, even if the player missed the hint.
                    bricks[lane,count[lane]-1]=Tile.Cracked;
                    Hint="Spring bent! Try one bar next time";Cue("hit");
                    pulse[lane]=.24f;Rebound();return;
                }
                if(t==Tile.Shield&&energy==1){
                    bricks[lane,count[lane]-1]=Tile.Cracked;
                    Hint="Armor cracked! Hit it again";Cue("hit");
                    pulse[lane]=.24f;Rebound();return;
                }
                energy-=t==Tile.Shield?2:1;
                Break(lane);
                if(t==Tile.Burst){
                    for(int a=0;a<3;a++)if(Abs(a-lane)==1&&count[a]>0)Break(a);
                    Cue("combo");
                }else if(t==Tile.Spring){energy+=3;Cue("combo");}
                else if(t==Tile.Boost){energy+=2;Cue("star");}
                else Cue(chain==3?"combo":"crack");
                // Carry momentum through each impact. An armored plate absorbs
                // more speed, a spring or booster adds its own impulse.
                fall=Min(1270,fall*(t==Tile.Shield?.48f:.74f)+(t==Tile.Spring?660:t==Tile.Boost?425:0));
                Hint=t==Tile.Spring?"Spring boost!":t==Tile.Burst?"Shock wave!":t==Tile.Boost?"Power boost!":chain>2?"Smash combo!":"Crushed!";
                Stretch=1-.35f*impact;
                stage=Phase.Hit;age=0;
                return;
            }
            if(stage==Phase.Hit){
                age+=h;
                Stretch=SmoothStep(1-.35f*impact,1+fall*.00031f,age/.064f);
                if(age>=.064f)stage=Phase.Drop;
                return;
            }
            if(stage==Phase.Bounce){
                age+=h;
                Y+=(fall+.5f*ReturnGravity*h)*h;
                fall+=ReturnGravity*h;
                Stretch=1-.4f*impact*Exp(-age*30)+.23f*Sin(28*age)*Exp(-age*6);
                LookUp=Clamp01(-fall/950);
                if(fall<0 || Y<Perch)return;
                Y=Perch;
                Stretch=1;
                age=0;
                if(Progress==Goal){Won=true;Hint="Lab cleared!";return;}
                if(count[0]+count[1]+count[2]==0){
                    section++;
                    Load();
                    stage=Phase.Rise;
                    age=0;
                }else{
                    if(count[lane]==0)lane=count[1]>0?1:count[0]>0?0:2;
                    stage=Phase.Ready;
                    if(chain>0)Hint=Current==Wave.Armor||Current==Wave.Citadel?
                        "Pull all the way to break armor":waves==Lab?Pull:Prompt;
                }
                return;
            }
            age+=h;
            X=Lerp(X,195,1-Exp(-12*h));
            if(age>=.45f)stage=Phase.Ready;
        }

        void Rebound(){
            // The return spring supplies enough work to reach the perch.
            // Residual speed controls how far the creature overshoots it.
            float residual=fall*.31f;
            fall=-Sqrt(2*ReturnGravity*(Y-Perch)+residual*residual);
            stage=Phase.Bounce;age=pressure=0;
            Stretch=1-.4f*impact;
        }
        struct Burst {
            public float x,y,at,kick;
            public Tile tile;
        }
        readonly Burst[] bursts=new Burst[12];
        int next;
        void Break(int a){
            EarnAt(new Vector2(LaneX(a),Top(a)+24),Hue(bricks[a,count[a]-1]),chain>1);
            bursts[next++%bursts.Length]=new Burst{x=LaneX(a),y=Top(a)+24,at=time,kick=.57f+.6f*impact,tile=bricks[a,count[a]-1]};
            pulse[a]=.22f;
            if(--count[a]==0)Progress++;
            Score+=10+chain*5+(bonus?5:0);
            chain++;
        }

#if UNITY_STANDALONE
        public override PetTouch Demo(float dt){
            if(stage!=Phase.Ready||Won)return default;
            int a=count[1]>0?1:count[0]>0?0:2;
            for(int i=0;i<3;i++)if(Coil(i))a=i;
            if(!holding)return Finger(LaneX(a),294,true);
            float amount=Coil(a)?36:100;
            float pull=Min(amount,100*pressure+Max(1,dt*235));
            return Finger(LaneX(a),gripY+pull,false,pull>=amount);
        }
#endif

        static readonly Color Alloy=C(0xaccdd5),Dark=C(0x0c2b40),Aqua=C(0x50bfcd),Tangerine=C(0xff8950);
        static Color Hue(Tile t)=>t==Tile.Spring?Lilac:t==Tile.Burst?Tangerine:t==Tile.Boost?Gold:t==Tile.Ice?Aqua:Alloy;

        public override void Paint(PetUI u){
            bool ready=stage==Phase.Ready;
            bool landing=stage==Phase.Drop||stage==Phase.Hit;
            float emergence=stage==Phase.Rise?1-SmoothStep(0,1,age/.45f):0;
            float pulseGlow=Reduced?.5f:.5f+.5f*Sin(time*6);
            for(int a=0;a<3;a++){
                if(a==EmptyLane)continue;
                float x=LaneX(a);
                bool selected=a==lane && (ready||landing);
                Color light=selected?holding?Gold:Mint:Alloy;
                // The floor absorbs the load and lights once the lane is clear.
                u.Gradient(x-48,339,96,Floor-339,12,Alpha(light,selected?.15f:.035f),Alpha(Dark,.28f));
                u.Gradient(x-49,Floor,98,15,5,Alloy,Dark);
                u.Box(x-46,Floor+3,92,9,4,Navy);
                u.Box(x-32,Floor+5,64,4,2,count[a]==0?Mint:Alpha(light,.45f));
                for(int j=0;j<count[a];j++){
                    float y=Floor-(j+1)*Pitch;
                    float scale=1-emergence;
                    if(scale>0){
                        int mark=u.VertexMark;
                        Slab(u,x,y,bricks[a,j],selected,j==count[a]-1?pulse[a]:0);
                        if(scale<1)u.ShrinkAfter(mark,x,Floor,scale);
                    }
                }
                if(count[a]==0 && !landing && stage!=Phase.Bounce){
                    u.Dot(x,Floor-30,15,Alpha(Mint,.12f));
                    u.Line(x-8,Floor-30,x-2,Floor-24,3,Mint);
                    u.Line(x-3,Floor-24,x+9,Floor-36,3,Mint);
                }
            }
            if(ready){
                float x=LaneX(lane);
                if(count[lane]>0){
                    for(int j=0;j<3;j++){
                        float y=297+j*10+(Reduced?0:4*pulseGlow);
                        Color c=Alpha(Power==3?Gold:Mint,j<Power?1:j==0?.85f:.45f);
                        u.Line(x-9,y-4,x+1,y+2,3,c);
                        u.Line(x-1,y+2,x+9,y-4,3,c);
                    }
                    for(float y=361;y<Top(lane)-6;y+=15)u.Dot(x,y,2,Alpha(Mint,.55f));
                }
                if(Timed){
                    float dot=Pearl;
                    u.Line(73,340,317,340,7,Navy);
                    u.Line(x-Window,340,x+Window,340,5,Charged?Gold:Alloy);
                    u.Glow(dot,340,24,Alpha(Gold,.6f));
                    Spark(u,dot,340,11,Gold);
                    Spark(u,dot,340,6,White);
                }
                PerchArt(u);
            }
            if(landing&&launch>=Windup){
                Color c=bonus?Gold:Mint;
                for(int s=-1;s<2;s+=2){
                    float x=X+s*32;
                    u.Line(x,Y-26,x+s*5,Max(142,Y-93),3,Alpha(c,.53f));
                    u.Line(x+s*7,Y-51,x+s*10,Max(145,Y-77),2,Alpha(c,.35f));
                }
            }
            Shards(u);
            u.Plate(100,689,190,31,14,Alpha(Alloy,.55f),Navy);
            string label=Current==Wave.Ice?"Ice":Current==Wave.Boost?"Power boost":
                Current==Wave.Armor?"Armor":Current==Wave.Citadel?"Fortress":
                Current==Wave.Spark&&waves!=Lab?"Power spark":"Chain reaction";
            u.Text(label,173,704,14,White,true);
            for(int i=0;i<waves.Length;i++){
                float x=240+i*16;
                if(i<=section)u.Dot(x,704,4.3f,i==section?Gold:Mint);
                else u.Arc(x,704,4.2f,1.2f,0,2*PI,Dim);
            }
        }

        void PerchArt(PetUI u){
            float y=Y+1;
            Color lamp=Coil(lane)?Power==1?Lilac:Power>1?Tangerine:Mint:Power==3?Gold:Mint;
            for(int s=-1;s<=1;s+=2){
                float pin=195+s*166;
                u.Line(pin,Perch,X+s*39,y,4,Navy);
                u.Line(pin,Perch,X+s*39,y,1.8f,Alpha(lamp,.82f));
                u.Dot(pin,Perch,7,Navy);
                u.Dot(pin,Perch,4,Alloy);
                u.Dot(pin,Perch,2,Navy);
            }
            u.Gradient(X-46,y,92,14,7,White,Alloy);
            u.Box(X-43,y+2,86,10,5,Navy);
            for(int j=0;j<3;j++){
                float x=X-38+j*26;
                u.Box(x,y+4,24,6,3,j<Power?lamp:C(0x355869));
                if(j<Power)u.Glow(x+12,y+7,14,Alpha(lamp,.35f));
            }
        }

        static void Spark(PetUI u,float x,float y,float r,Color c){
            for(int i=-1;i<=1;i+=2)for(int j=-1;j<=1;j+=2)
                u.Tri(new Vector2(x,y),new Vector2(x+i*r,y),new Vector2(x,y+j*r),c);
        }

        static void Slab(PetUI u,float x,float y,Tile t,bool selected,float hit){
            Color c=Hue(t);
            u.Box(x-47,y+1,94,50,9,Navy);
            u.Gradient(x-46,y+2,92,47,8,c,Color.Lerp(c,Navy,.48f));
            u.Gradient(x-44,y+2,88,40,7,Color.Lerp(c,White,.45f),Color.Lerp(c,Dark,.23f));
            u.Box(x-36,y+3,56,2,1,Alpha(White,.7f));
            u.Box(x-37,y+44,74,1,0,Alpha(Dark,.38f));
            if(t==Tile.Ice){
                // Faceted frost and a spar on each shoulder.
                var frost=Alpha(White,.19f);
                u.Tri(new Vector2(x-41,y+9),new Vector2(x-8,y+6),new Vector2(x-32,y+35),frost);
                u.Tri(new Vector2(x+7,y+39),new Vector2(x+41,y+12),new Vector2(x+36,y+36),frost);
                u.Line(x+13,y+9,x+8,y+18,2,frost);
                u.Line(x+8,y+18,x,y+20,2,frost);
                u.Line(x,y+20,x-6,y+30,2,frost);
                u.Line(x-5,y+28,x-18,y+26,1.5f,frost);
            }else if(t==Tile.Spring){
                u.Box(x-33,y+6,66,34,7,Dark);
                for(int j=0;j<4;j++){
                    float dx=j%2==0?-8:8;
                    u.Line(x-9+dx,y+11+j*6,x-9-dx,y+17+j*6,3,Lilac);
                }
                // One illuminated segment matches the perch gauge.
                u.Box(x+8,y+19,18,7,3,Lilac);
                u.Box(x+11,y+20,12,2,1,White);
            }else if(t==Tile.Shield || t==Tile.Cracked){
                u.Gradient(x-43,y+5,86,35,7,C(0x466b7e),C(0x2a495d));
                for(int s=-1;s<=1;s+=2){
                    u.Box(x+s*33-6,y+4,12,37,3,Alloy);
                    for(int i=0;i<2;i++)u.Dot(x+s*33,y+11+i*22,2.8f,Dark);
                }
                u.Line(x-11,y+13,x-11,y+26,3,White);
                u.Line(x+11,y+13,x+11,y+26,3,White);
                u.Line(x-12,y+13,x+12,y+13,3,White);
                u.Line(x-12,y+25,x+1,y+33,3,White);
                u.Line(x+12,y+25,x-1,y+33,3,White);
                if(t==Tile.Cracked){
                    u.Line(x+6,y+2,x-6,y+23,5,Navy);
                    u.Line(x-6,y+23,x+4,y+20,5,Navy);
                    u.Line(x+4,y+20,x-4,y+46,5,Navy);
                }
            }else{
                u.Dot(x,y+22,16,Alpha(White,.57f));
                u.Dot(x,y+22,14,Dark);
                if(t==Tile.Boost){
                    u.Tri(new Vector2(x+5,y+10),new Vector2(x-8,y+24),new Vector2(x+2,y+24),Gold);
                    u.Tri(new Vector2(x-4,y+35),new Vector2(x+8,y+20),new Vector2(x-2,y+20),Gold);
                }else{
                    Spark(u,x,y+22,10,c);Spark(u,x,y+22,6,White);
                    for(int s=-1;s<=1;s+=2){
                        u.Line(x+20*s,y+22,x+33*s,y+22,3,White);
                        u.Line(x+26*s,y+16,x+33*s,y+23,3,White);
                        u.Line(x+26*s,y+28,x+33*s,y+21,3,White);
                    }
                }
            }
            if(selected)u.Box(x-34,y+1,68,2,1,Alpha(White,.73f));
            if(hit>0)u.Box(x-44,y+2,88,40,7,Alpha(White,hit*1.55f));
        }

        void Shards(PetUI u){
            for(int i=0;i<bursts.Length;i++){
                Burst b=bursts[i];
                float age=time-b.at;
                if(b.x==0||age>.53f)continue;
                float k=age/.53f;
                Color c=Hue(b.tile);
                if(k<.48f){
                    float a=1-2*k;
                    u.Glow(b.x,b.y,61,Alpha(c,.46f*a));
                    u.Arc(b.x,b.y,12+53*k,3*a,0,2*PI,Alpha(White,.8f*a));
                }
                if(Reduced)continue;
                for(int j=0;j<10;j++){
                    float side=j%2==0?1:-1;
                    float x=b.x+side*(12+5*(j%4)+age*b.kick*(56+31*((i+j)%6)));
                    float y=b.y-15+age*(640*age-b.kick*(104+39*((j*3+i)%6)));
                    if(x<8||x>382||y>673)continue;
                    float a0=i+j*1.37f+age*side*9;
                    Vector2 p=new Vector2(x,y),e=new Vector2(Cos(a0),Sin(a0))*(1-k)*(6+j%4);
                    Vector2 n=new Vector2(-e.y,e.x)*.63f;
                    u.Tri(p-e,p+e,p+n,Alpha(j%3==0?White:c,1-k*k));
                    u.Tri(p-e,p+e,p-n,Alpha(c,1-k*k));
                }
            }
        }
    }
}
