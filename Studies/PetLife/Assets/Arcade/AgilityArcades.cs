using System;
using UnityEngine;
using static UnityEngine.Mathf;
using static AlienPet.Abyss.PetUI;

namespace AlienPet.Abyss
{
    // Stable game numbers belong to the new agility shelf. Candy Vault and
    // the original four arcade records retain their existing identifiers.
    internal static class AgilityArcades
    {
        public static readonly string[] Names={"Achoo!","Snack Snap","Tentacle Beat","Jelly Juggle","Freeze Flash"};
        public static readonly string[] Tips={"Hold, then spring","Tap a snack in reach","Swipe to the beat","Slide to bounce","Tap to pose"};
        public static PetArcade Create(int game,int seed,int tier)=>game switch{
            0=>new Achoo(seed,tier),
            1=>new SnackSnap(seed,tier),
            2=>new TentacleBeat(seed,tier),
            3=>new JellyJuggle(seed,tier),
            4=>new FreezeFlash(seed,tier),
            _=>throw new ArgumentOutOfRangeException(nameof(game))
        };
    }

    // One uncapped retry loop per exercise. Missing breaks the streak but
    // never removes an earned point or asks the household for another fee.
    internal abstract class ReflexGame : PetArcade
    {
        protected readonly int Rank;
        protected int Streak;
        protected float Time;
        protected float ArtTime=>Reduced?0:Time;
        protected int Variant(int step,int n)=>(int)(((uint)Seed+(uint)step)%n);
        protected static readonly Color Coral=C(0xff9098),Sky=C(0x81deff);

        protected ReflexGame(int seed,int tier):base(seed){
            Rank=Clamp(tier,0,3);
            Goal=3+2*Rank;
        }
        protected static bool Press(PetTouch p)=>p.Down&&p.In(0,134,390,590);
        public sealed override void Step(float dt,PetTouch p){
            if(Won)return;
            dt=Clamp(dt,0,.125f);
            Time+=dt;
            Play(dt,p);
        }
        protected abstract void Play(float dt,PetTouch p);
        protected void Point(float x,float y,bool perfect=false){
            Streak++;
            Score+=100+Min(5,Streak-1)*10+(perfect?25:0);
            Progress++;
            Won=Progress>=Goal;
            EarnAt(new Vector2(x,y),this switch {
                Achoo=>Mint,SnackSnap=>Coral,TentacleBeat=>Lilac,JellyJuggle=>Sky,_=>Gold
            },perfect||Streak>=3);
            Cue(Streak>=3||perfect?"combo":"star");
        }
        protected void Miss(){
            Streak=0;
            Cue("miss");
        }
        protected static void Halo(PetUI u,float x,float y,float radius,Color tint,float f){
            u.Arc(x,y,radius,2,0,PI*2,Alpha(tint,.55f));
            for(int i=0;i<3;i++){
                float a=f*2+i*2*PI/3;
                u.Arc(x,y,radius+3,3,a,a+.71f,tint);
            }
        }
        protected static void Arrow(PetUI u,float x,float y,int dir,float size,Color tint){
            float dx=dir*size,dy=(Abs(dir)-1)*size;
            u.Line(x-dx,y-dy,x+.5f*dx,y+.5f*dy,Max(3,.38f*size),tint);
            u.Tri(new(x+dx,y+dy),new(x-.12f*dx+.69f*dy,y-.12f*dy-.69f*dx),
                new(x-.12f*dx-.69f*dy,y-.12f*dy+.69f*dx),tint);
        }
        protected void TapCue(PetUI u,float x,float y){
            float v=Reduced?.33f:Repeat(Time*1.4f,1);
            u.Arc(x,y,10+17*v,3,0,PI*2,Alpha(White,1-v));
            u.Dot(x,y,8,Alpha(InkUI,.7f));u.Dot(x,y,5,White);
        }
        protected static void Landing(PetUI u,float x,float y,float span,Color tint){
            u.Box(x-span,y+3,span*2,11,5,Navy);
            u.Gradient(x-span,y,span*2,9,4,White,tint);
            u.Box(x-10,y+10,20,3,1,tint);
        }
        public sealed override void Paint(PetUI u)=>Draw(u);
        protected abstract void Draw(PetUI u);
    }
}
