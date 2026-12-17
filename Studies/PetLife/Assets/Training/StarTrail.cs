using UnityEngine;
using static UnityEngine.Mathf;

namespace AlienPet.Abyss
{
    // Local millimetres on the playable lane. Three pairs of clear spots
    // per room, verified on the normal touch replay. No trigger colliders or
    // particles in the physics solver. Any order, no reaction timer.
    internal sealed class StarTrail
    {
        static readonly Vector2[,] Points={
            {new(-71,-137),new(-42,-70),  new(13,7),     new(62,64),     new(141,133), new(191,163)}, // Glass House
            {new(-706,-253),new(-616,-254),new(233,-254),new(396,-68),   new(787,-139),new(872,-140)}, // Narrow Passage
            {new(-291,535),new(-175,469),  new(-68,109), new(-106,-39),  new(-288,-261),new(-406,-262)}, // Spring Room
            {new(-99,190),new(147,178),    new(460,61),  new(610,-32),   new(351,-261),new(-324,-265)}, // Bank & Slide
            {new(101,-81),new(193,34),     new(255,385), new(257,923),   new(66,1278), new(-92,1353)}, // Glass Well
            {new(-677,86),new(-530,194),   new(-80,239), new(335,237),   new(711,218), new(857,96)}, // Tailwind
            {new(547,-143),new(756,222),   new(536,841), new(58,835),    new(-436,576),new(-582,336)}  // Updraft
        };

        internal readonly Vector2[] At;
        internal readonly float[] HitTime;
        internal int Mask{get;private set;}
        internal int Count=>At.Length;
        internal bool Complete=>Mask==(1<<Count)-1;
        internal bool Has(int i)=>(Mask&(1<<i))!=0;
        readonly float reach;
        Vector2 last;
        bool armed;
        int restarts;
        internal static string Describe(int clears)=>clears==1?"Catch one star":
            clears<4?"Catch two stars":"Catch three stars";

        public StarTrail(int index,int clears,int saved){
            int count=clears==1?1:clears<4?2:3;
            Mask=saved&((1<<count)-1);
            reach=clears==1?.088f:clears==2?.076f:clears==3?.065f:.056f;
            At=new Vector2[count];
            HitTime=new float[count];
            // A first star before the main move, then a pair either side
            // of it. Rotate the three pairs at rank five, never on retry.
            int mix=clears>=4?(clears-4+index*3)&7:0;
            for(int i=0;i<count;i++){
                int spot=clears==1?0:clears==2?1+i*3:clears==3?2+i*3:2*i+((mix>>i)&1);
                At[i]=Points[index,spot]*.001f;
                HitTime[i]=-10;
            }
        }

        internal void Retry(){
            armed=false;
            restarts=Min(restarts+1,3);
        }

        // Sweep the actual centre from the previous sample. A quick shot
        // still hits between displayed frames. Never sweep across a reset.
        internal bool Sample(Vector2 point,bool launched,float now){
            Vector2 a=armed?last:point;
            last=point;armed=true;
            if(!launched || Complete)return false;
            float radius=reach+.012f*restarts;
            var path=point-a;
            float denominator=Max(.0000001f,path.sqrMagnitude);
            int old=Mask;
            for(int i=0;i<Count;i++){
                if(Has(i))continue;
                Vector2 near=a+path*Clamp01(Vector2.Dot(At[i]-a,path)/denominator);
                if((At[i]-near).sqrMagnitude>radius*radius)continue;
                Mask|=1<<i;
                HitTime[i]=now;
            }
            return old!=Mask;
        }
    }
}
