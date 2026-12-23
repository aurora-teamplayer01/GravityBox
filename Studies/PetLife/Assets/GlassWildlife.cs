using UnityEngine;
using static UnityEngine.Mathf;

namespace AlienPet.Abyss
{
    // Authored in the same lane as the 32 particles. A fish shoal owns a
    // particular bay. It cannot follow the player through a wall to the next.
    internal sealed class GlassWildlife
    {
        internal struct Crawler {
            public Vector2 Home, Axis;
            public Vector2 At(float seconds)=>Home+Axis*Sin(seconds*1.7f+Home.x*9);
        }
        internal readonly Crawler[] Bugs=new Crawler[3];
        internal readonly Vector2[] Pills=new Vector2[3];
        readonly int fixedPills;
        internal int BugCount, PillCount;
        internal struct Shoal {
            public Vector2 Home,Half,Target,Focus;
            public float Chase,Approach,Quiet;
            public bool Within(Vector2 at){
                var v=at-Home;
                return v.x*v.x/(Half.x*Half.x)+v.y*v.y/(Half.y*Half.y)<1;
            }
            public Vector2 Fish(float clock,int i){
                float phase=clock*2.5f+i*2.08f;
                var wander=Home+new Vector2(Half.x*.65f*Sin(phase),Half.y*.37f*Cos(phase*1.72f));
                var circle=Target+new Vector2(Cos(phase),Sin(phase))*.065f;
                return Vector2.Lerp(Vector2.Lerp(wander,circle,Min(.9f,Approach*1.6f)),Target,
                    SmoothStep(0,1,InverseLerp(.85f,1,Approach)));
            }
            public bool Step(Vector2 here,bool exposed,float clock,float dt,float grace){
                float desired=Quiet<=0 && exposed && Within(here)?1:0;
                Quiet=Max(0,Quiet-dt);
                Chase=desired>0?Min(1,Chase+dt/grace):0;
                Approach=MoveTowards(Approach,Chase,dt*1.72f);
                // Keep fish in their own region even while the target escapes.
                if(desired>0)Focus=here;
                Target=Vector2.MoveTowards(Target,Focus,dt*(Chase<.8f?.7f:1.55f));
                return Chase>=1 && (Fish(clock,0)-here).sqrMagnitude<=.038f*.038f;
            }
        }
        internal readonly Shoal[] Shoals;
        internal int ShoalCount;
        internal float Warning;
        internal float Clock;
        int mirror;
        float lo,half;
        void Crawl(float x){
            Bugs[BugCount++]=new Crawler{Home=new Vector2(mirror*x*.001f,lo+.024f),Axis=new Vector2(.039f,0)};
        }
        void Capsule(int x,int y)=>Pills[PillCount++]=new Vector2(mirror*x*.001f,y*.001f);
        // Authored room coordinates. Mirroring based on exit side would
        // put hazards in solid dividers when the exit is on the left.
        internal GlassWildlife(float width,Vector2[] fishes,Vector2[] bugs,Vector2[] pills){
            Shoals=new Shoal[fishes.Length];
            foreach(var p in fishes)
                Shoals[ShoalCount++]=new Shoal{Home=p,Half=new Vector2(.12f,.09f),Target=p,Focus=p};
            foreach(var p in bugs){
                var axis=Abs(p.x)>width*.5f-.04f?Vector2.up:Vector2.right;
                Bugs[BugCount++]=new Crawler{Home=p,Axis=axis*.055f};
            }
            foreach(var p in pills)Pills[PillCount++]=p;
            fixedPills=PillCount;
        }
        internal void Crossing(Vector2 a,Vector2 b,float surface){
            if(ShoalCount>=Shoals.Length)return;
            var p=(a+b)*.5f;
            p.y=Min(surface-.072f,p.y+.085f);
            var halfSize=new Vector2(Min(.135f,Abs(b.x-a.x)*.34f),.107f);
            if(halfSize.x<.05f)return;
            Shoals[ShoalCount++]=new Shoal{Home=p,Half=halfSize,Target=p,Focus=p};
        }
        internal GlassWildlife(int room,float floor,float width,bool flipped){
            Shoals=new Shoal[2];
            lo=floor; half=width*.5f;mirror=flipped?-1:1;
            switch(room){
                case 5:Crawl(145);Capsule(-207,425);break;
                case 6:Crawl(-340);Capsule(-648,-189);break;
                case 7:Crawl(-323);Crawl(634);Capsule(-356,-55);break;
                case 8:
                    // The floor is a mandatory two-way tunnel between towers.
                    // Patrol the right-hand pane above the first two shelves.
                    Bugs[BugCount++]=new Crawler{Home=new Vector2(half-.024f,.805f),Axis=new Vector2(0,.048f)};
                    Capsule(94,331);Capsule(305,1112);break;
            }
            fixedPills=PillCount;
        }
        // When a weight was carried over, put a cure in the first short hop.
        // Deliberately off the spawn so the player can choose to keep it.
        internal void Supply(Vector2 start,bool carrying){
            PillCount=fixedPills;
            if(!carrying)return;
            // A centred spawn uses the left lane, clear of the first bug.
            // Keep this reachable with the smallest, fully burdened jump.
            float inward=start.x>=-.01f?-1:1;
            Pills[PillCount++]=start+new Vector2(inward*.100f,.064f);
        }
        internal void Reset(){
            Warning=Clock=0;Threat=-1;
            for(int i=0;i<ShoalCount;i++){
                ref var s=ref Shoals[i];s.Approach=s.Chase=s.Quiet=0;s.Focus=s.Target=s.Home;
            }
        }
        internal int Threat=-1;
        internal bool Hunt(int room,Vector2 p,bool exposed,float dt){
            Warning=0;Threat=-1;
            float grace=Lerp(2.1f,1.44f,Clamp01((room-16)*.25f));
            for(int i=0;i<ShoalCount;i++){
                ref var s=ref Shoals[i];
                bool bitten=s.Step(p,exposed,Clock,dt,grace);
                if(s.Chase>Warning){Warning=s.Chase;Threat=i;}
                if(bitten)return true;
            }
            return false;
        }
    }
}
