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
            {new(-56,-205), new(16,-186), new(117,-211), new(225,-215), new(260,-60), new(280,67)}, // Glass House
            {new(-706,-253),new(-616,-254),new(233,-254),new(396,-68),   new(787,-139),new(872,-140)}, // Narrow Passage
            {new(-308,640), new(-139,708), new(394,440), new(394,304), new(235,-173), new(365,-117)}, // Spring Room
            {new(-488,235), new(-589,290), new(215,316), new(286,262), new(345,-101), new(451,-163)}, // Bank & Slide
            {new(-128,-118), new(73,38), new(-100,544), new(74,640), new(-117,1042), new(90,1158)}, // Glass Well
            {new(-930,132), new(-774,170), new(-593,-62), new(-474,-15), new(316,264), new(620,260)}, // Tailwind
            {new(-158,-131), new(-220,-35), new(-424,205), new(-223,207), new(349,846), new(-81,845)}  // Updraft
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
