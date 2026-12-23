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
            {new(-56,-205), new(16,-186), new(73,-202), new(225,-215), new(260,-60), new(280,67)}, // Glass House
            {new(-706,-253),new(-616,-254),new(233,-254),new(396,-68),   new(787,-139),new(872,-140)}, // Narrow Passage
            {new(-308,640), new(-139,708), new(394,440), new(394,304), new(235,-173), new(365,-117)}, // Spring Room
            {new(-488,235), new(-589,290), new(215,316), new(286,262), new(345,-101), new(451,-163)}, // Bank & Slide
            {new(-128,-118), new(73,38), new(-100,544), new(74,640), new(-117,1042), new(90,1158)}, // Glass Well
            {new(-930,132), new(-774,170), new(-593,-62), new(-474,-15), new(316,264), new(620,260)}, // Tailwind
            {new(-158,-131), new(-220,-35), new(-424,205), new(-223,207), new(349,846), new(-81,845)}, // Updraft
            {new(135,105),new(252,206),new(-265,279),new(-140,418),new(-240,956),new(-111,1011)}, // Twin Spires
            {new(-470,-107),new(-743,-74),new(957,198),new(953,385),new(-952,551),new(-957,889)}, // Cargo Climb
            {new(-1461,-564),new(-1463,-466),new(122,-757),new(283,-757),new(770,680),new(779,975)} // Reactor Run
        };

        internal readonly Vector2[] At;
        internal readonly float[] HitTime;
        internal int Mask{get;private set;}
        internal int Count=>At.Length;
        internal bool Complete=>Mask==7;
        internal int Collected=>(Mask&1)+((Mask>>1)&1)+((Mask>>2)&1);
        internal bool Has(int i)=>(Mask&(1<<i))!=0;
        readonly float reach;
        Vector2 last;
        bool armed;
        void Clear(){Mask=0;for(int i=0;i<Count;i++)HitTime[i]=-10;}
        internal static string Describe(int clears)=> "3 stars   ·   +3 Drops";

        public StarTrail(int index,int clears,int saved,Vector2[] landings=null,Vector2[] normals=null){
            const int count=3;
            Mask=saved&((1<<count)-1);
            reach=clears<2?.073f:clears<4?.066f:.059f;
            At=new Vector2[count];
            HitTime=new float[count];
            // All three are optional on every visit. Change the arc, not the
            // number required for a payout. Keep the layout stable on retry.
            int mix=clears>=4?(clears-4+index*3)&7:clears==0?0:(clears*3+index)&7;
            for(int i=0;i<count;i++){
                int spot=2*i+((mix>>i)&1);
                if(index<Points.GetLength(0))At[i]=Points[index,spot]*.001f;
                else{
                    // Sample the rest position of the landing, *after* any prior switch.
                    int pad=Clamp(i==0?1:i==1?landings.Length/2:landings.Length-2,0,landings.Length-1);
                    var n=normals[pad];
                    At[i]=landings[pad]+n*.057f;
                    // The first C16 jet carries the pet towards the left edge
                    // of this stop. Keep both layouts inside its landing arc.
                    float downstream=index==15 && i==0?-.048f:0;
                    At[i]+=new Vector2(n.y,-n.x)*(downstream+((spot&1)==0?-.014f:.014f));
                }
                HitTime[i]=-10;
            }
        }

        // Optional collectibles in C11–20 are authored in lane space.
        // Their positions never depend on lock order or the last checkpoint.
        internal void UseRoomStars(Vector2[] stars){
            if(stars.Length!=Count)throw new System.ArgumentException("Expected three room stars");
            System.Array.Copy(stars,At,Count);
        }

        internal void Disarm()=>armed=false;
        internal void Retry(){
            armed=false;
            Clear();
        }

        // Sweep the actual centre from the previous sample. A quick shot
        // still hits between displayed frames. Never sweep across a reset.
        internal bool Sample(Vector2 point,bool launched,float now){
            Vector2 a=armed?last:point;
            last=point;armed=true;
            if(!launched || Complete)return false;
            float radius=reach;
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
