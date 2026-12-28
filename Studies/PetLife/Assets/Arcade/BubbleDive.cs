using UnityEngine;
using static UnityEngine.Mathf;

namespace AlienPet.Abyss
{
    // An upward swim. Everything is expressed in portrait points; the camera
    // follows the middle of the swimmer and the course passes beneath it.
    internal sealed partial class BubbleDive : PetArcade
    {
        internal override float FootLift=>20;
        const float Mouth = 478, Pitch = 231, Left = 50, Right = 340, ReturnTime=.48f;
        const string Ready = "Drag left or right to catch bubbles";
        readonly float[] trail = new float[10];
        readonly bool mirror;
        readonly int variant,tier;
        readonly float[] lanes;
        float idle, water, travel, target = 195, air = 1, slim, yaw, burst, hurt, wake, slow;
        float swimX,climb;
        float pulseX, burstY, breath, swimCooldown,pressX,rebound;
        int row, streak, misses;
        bool moving, holding, gold, steering;
        float RowY(int n) => 268 + travel - Pitch*n;
        int Remix=>tier<0?0:Clamp(Seed,0,3);
        // The wide rings need a relaxed swimmer. They alternate with the
        // gold pinches so that squeezing continuously is no longer optimal.
        bool Inflate(int n)=>tier==3&&(n==2||n==6||n==10||n==13);
        float FlowTime(int n)=>(1.95f+.09f*Remix)*water+n*1.5f+variant;
        float Current(int n,float distance){
            if(!Sweeping(n))return 0;
            float pull=(tier==3?84:65)+Remix*4;
            return pull*Cos(FlowTime(n))*(mirror?-1:1)*SmoothStep(1,0,distance/210);
        }
        // In training a missed pearl bobs back into view. The next obstacle
        // and its current stay attached to the next pearl throughout recovery.
        float HalfGap(int n){
            switch(tier){
                case 0:return 0;
                case 1:return n==0?0:n<3?75:n<5?59:n==5?48:30;
                case 2:return n==0?0:n<4?59:Golden(n)?30:48;
                case 3:return Golden(n)?30:Inflate(n)?72:n<4?59:45;
                default:return n<3?0:n<7?75:n<11?59:n%4==3?30:48;
            }
        }
        bool Golden(int n) => n%4==3 || (tier>=0 && n==Goal-1);
        bool Sweeping(int n) => tier<0 ? n>=7 && n%3!=0 :
            tier==2 ? n>=2 && n%3!=0 : tier==3 && n>0 && n%5!=0;
        // Both the mouth and its pearl travel with the same visible current.
        static readonly float[] Path = {
            -.67f,.03f,.74f,.26f, -.69f,-.1f,.72f,-.45f,
             .30f,.75f,-.27f,-.85f, .18f,.75f,-.70f,.28f
        };
        static readonly float[][] Courses={
            new[]{-.70f,.29f,-.57f,.75f},
            new[]{.75f,-.14f,-.75f,.07f,.74f,-.51f,.27f},
            new[]{-.59f,.52f,-.29f,.70f,.06f,-.68f,.56f,-.20f,-.77f,.78f,-.43f},
            Path
        };
        static readonly float[] LaunchSpeed={100,106,115,126},TopSpeed={116,138,156,175};
        float Centre(int n){
            float lane=lanes[n%Goal];
            float swing=Sweeping(n) ? 29*Sin(FlowTime(n)) : 0;
            float bend=n>0 ? Sin((variant+1)*1.7f*n)*13 : 0;
            float reach=Min(126,153-HalfGap(n));
            float offset=Clamp(lane*131+bend+swing,-reach,reach);
            return 195+(mirror?-offset:offset);
        }

        public BubbleDive(int seed,int tier=-1):base(seed){
            this.tier=tier;
            lanes=tier<0?Path:Courses[tier];
            Goal=lanes.Length; Hint=Ready;
            mirror=(seed&1)!=0;
            variant=(seed>>1)&7;
            Y=Mouth+31; Size=.44f; LookUp=.8f;
            for(int i=0;i<trail.Length;i++)trail[i]=X;
        }

        public override void Cancel(){
            holding=steering=false;
            moving=false; target=X;
            swimX=climb=yaw=0;
            if(!Won)Hint=Ready;
        }

        void Pass(float offset){
            // Width is a gameplay quantity, shared with the squeeze pose.
            // No artist asset, rig scale or evolution can change this test.
            float half=HalfGap(row);
            bool rim=half>0 && Abs(offset)+Lerp(31,16,slim)>half;
            bool tooThin=Inflate(row)&&slim>.36f;
            bool taken=!rim && !tooThin && Abs(offset)<=42-8*slim;
            if(taken){
                streak++; Progress++; misses=0;
                air=Min(1,air+.27f);
                gold=Golden(row);
                Score+=(gold?200:Inflate(row)?150:100)+10*Min(8,streak-1);
                EarnAt(new Vector2(X,Mouth),gold?PetUI.Gold:Inflate(row)?PetUI.Lilac:PetUI.Mint,gold);
                pulseX=X; burstY=Mouth; burst=1;
                Cue(gold?"combo":"star");
                Won=Progress>=Goal;
                if(Won){moving=false;holding=false;Hint="A sparkling swim!";return;}
            } else {
                streak=0; misses++; hurt=.68f;
                air=Max(0,air-(rim?.22f:.075f));
                Hint=tooThin?"Lift your finger to fill the ring":rim?"Try again! Hold to squeeze":"Aim for the bubble";
                Cue("miss");
            }
            if(tier<0 || taken)row++;
            else {
                // A cushioned hit on one jaw deflects the swimmer inwards.
                if(rim)swimX=Clamp(swimX*.2f-Sign(offset)*155,-220,220);
                rebound=ReturnTime;
            }
            // This recovery never clears progress, and is not tied to
            // real-world time, care stats, game energy, or rewarded ads.
            if(air<=0){
                holding=moving=false;breath=.78f;
                Hint="Take a breath";
            }
        }

        void Advance(float dt){
            float speed=Lerp(tier<0?106:LaunchSpeed[tier],tier<0?175:TopSpeed[tier],Progress/(Goal-1f))+Remix*2;
            slow=MoveTowards(slow,misses>=2?1:0,dt*2.3f);
            float rate=1-.32f*slow;
            water+=dt*rate;
            float before=RowY(row);
            float gap=Abs(before-Mouth);
            float aim=Centre(row);
            // The first open section demonstrates tap steering. Keeping a
            // finger down then lets the swimmer stretch through tighter rings.
            slim=MoveTowards(slim,holding?1:0,dt*5.8f);
            // Swim against fluid drag. The finger sets the target, not a
            // velocity. Braking and reversing take time, and a slimmer body
            // moves more easily than a relaxed one. Forces use portrait units.
            float thrust=Clamp((target-X)*12,-425,425);
            float flow=Current(row,gap)*rate;
            float previous=swimX;
            swimX+=((thrust+flow)-swimX)*(1-Exp(-(11+4*slim)*dt));
            X+=(previous+swimX)*.5f*dt;
            if(X<Left||X>Right){X=Clamp(X,Left,Right);swimX*=-.22f;}
            yaw=Lerp(yaw,Clamp(swimX/315,-1,1),1-Exp(-dt*10));
            Look=Clamp((aim-X)/105,-1,1);
            if(Abs(swimX)>155 && swimCooldown<=0){
                Cue("swim");swimCooldown=.72f;
            }
            // With each stroke, the trail follows the actual trajectory.
            wake+=dt;
            if(wake>=.045f){
                wake-=.045f;
                for(int i=trail.Length-1;i>0;i--)trail[i]=trail[i-1];
                trail[0]=X;
            }
            if(rebound>0){
                rebound=Max(0,rebound-dt);
                float t=rebound/ReturnTime;
                travel=Pitch*row+Mouth-268-134*(1-t*t);
                climb=-268*t/ReturnTime;
                return;
            }
            // Ease into the upward current, especially after being pushed
            // back from a gate. Relaxing slows the ascent without stopping it.
            float buoyancy=speed*rate*Lerp(.86f,1,slim);
            climb+=(buoyancy-climb)*(1-Exp(-7*dt));
            travel+=dt*climb;
            air=Max(0,air-.082f*dt*rate);
            if(hurt<=0)Hint=Inflate(row)?"Lift your finger to fill the ring":
                HalfGap(row)==30 || (gap<126 && HalfGap(row)>0)?"Hold to squeeze through the gap":
                Sweeping(row)?"Follow the moving bubbles":Golden(row)?"Gold bubbles score double":"Steer toward the next bubble";
            if(RowY(row)>=Mouth)Pass(X-aim);
        }

        public override void Step(float dt,PetTouch p){
            if(Won)return;
            if(!moving)idle+=dt;
            burst=Max(0,burst-dt*1.9f);
            hurt=Max(0,hurt-dt);
            swimCooldown-=dt;
            if(breath>0){
                breath=Max(0,breath-dt);
                air=1-breath/.78f;
                if(breath==0)Hint="Ready! Drag to swim again";
            }
            if(p.Down && p.In(0,135,390,589) && breath==0){
                pressX=p.X;
                steering=true;
            }
            // Inspecting the tank or grabbing the slider is free. Deliberately
            // tap the first pearl or move horizontally to begin the swim.
            if(steering && (p.Down||p.Held||p.Up) &&
                (tier<0 || Started || Abs(p.X-pressX)>=9 || p.Distance(Centre(row),RowY(row))<=34)){
                steering=false;
                if(!StartMove())return;
                if(!moving)Cue("splash");
                holding=moving=true;
            }
            if(holding && (p.Down||p.Held||p.Up))target=Clamp(p.X,Left,Right);
            if(p.Up)holding=steering=false;
            if(moving){
                // Even a low frame rate has several samples across a bubble.
                int steps=Max(1,CeilToInt(dt*100));
                for(int i=0;i<steps && moving;i++)Advance(dt/steps);
            }
            float kick=Reduced ? 0 : Sin(water*8.5f);
            float pop=Reduced ? 0 : Sin(PI*burst);
            float bump=Reduced ? 0 : Sin(PI*hurt/.68f);
            Stretch=1+.33f*slim+.043f*kick-.18f*pop-.19f*bump;
            Size=.44f-.054f*slim+.038f*pop;
            Tilt=Reduced ? 0 : -20*yaw+2.6f*kick;
            Y=Mouth+31+4*slim+2*kick-5*pop+7*bump;
        }

#if UNITY_STANDALONE
        public override PetTouch Demo(float dt){
            if(Won||breath>0)return default;
            if(moving && Inflate(row) && RowY(row)>Mouth-42)
                return holding?Finger(Centre(row),651,false,true):default;
            return Finger(Centre(row),tier<0 || Started?651:RowY(row),!holding,false);
        }
#endif
    }
}
