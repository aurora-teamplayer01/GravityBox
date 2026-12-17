using UnityEngine;
using static UnityEngine.Mathf;

namespace AlienPet.Abyss
{
    // Home and training use the same proportions. These are appearance data only.
    internal static class Anatomy
    {
        public static float Lift(int age)=>age==0?1.015f:age==1?1.344f:1.535f;
        // Anatomical rest sites, in display units. The lowest ten spread across
        // the glass, three pairs support the throat, the remaining sixteen are
        // pressure points for the cheeks, dome, muzzle and two feeding lobes.
        public static void Seed(Vector3[] rest,int age){
            float Height=Lift(age);
            for(int i=0;i<8;i++){
                float a=i*PI/4+.16f;
                float w=(.706f+.057f*age)*(1+.185f*Sin(3*a+.71f)+.067f*Cos(4*a));
                rest[i]=new(Sin(a)*w,.103f,.073f-.97f*w*Cos(a));
            }
            rest[8]=new(-.219f,.116f,.13f);
            rest[9]=new(.154f,.113f,.016f);
            for(int j=0;j<3;j++){
                float h=j==0?.258f:j==1?.474f:.698f;
                float x=.146f*h-(.292f+.113f*age)*Sin(h*PI);
                float y=Height*h+.049f;
                rest[10+j*2]=new(x-.11f,y,.006f);
                rest[11+j*2]=new(x+.083f,y+.029f,.246f);
            }
            void Pair(int id,float x,float y,float z){
                rest[id]=new Vector3(-x,y,z);
                rest[id+1]=new Vector3(x,y,z);
            }
            Pair(16,.436f,.011f,.004f);
            Pair(18,.169f,.292f,.036f);
            Pair(20,.177f,.047f,.286f);
            Pair(22,.289f,.054f,-.281f);
            Pair(24,.136f,.255f,-.252f);
            Pair(26,.336f,-.164f,-.265f);
            Pair(28,.144f,-.213f,-.488f);
            Pair(30,.147f,-.472f,-.555f);
        }

        public static Vector3 Size(int i,float age){
            if(i<8)return new Vector3(.716f+.043f*age,.201f,.631f+.037f*age);
            if(i<10)return new Vector3(.84f,.38f,.79f);
            if(i<12)return new Vector3(.742f,.679f,.669f);
            if(i<16)return new Vector3(.532f,.607f,.53f);
            return (i/2) switch {
                8=>new(.795f,.696f,.785f), 9=>new(.739f,.676f,.729f),
                10=>new(.73f,.673f,.676f), 11=>new(.71f,.61f,.715f),
                12=>new(.723f,.671f,.647f), 13=>new(.657f,.562f,.621f),
                14=>new(.575f,.583f,.55f), _=>new(.342f,.515f,.453f)
            };
        }
        public static Vector2 Pigment(int i)=>new(i<16?0:1,i<26?0:1);
    }
}
