using System;
using UnityEngine;

namespace AlienPet.Abyss
{
    public sealed partial class TankChamber
    {
        // Chamber-local metres. Positive pulls, negative pushes. Target is
        // the zero-based destination whose relay closes the circuit.
        [Serializable] public struct Pole {
            public Vector2 Centre;
            public float Radius,Strength;
            public int Target;
        }
        public Pole[] Poles;
        int[] poleOffsets;

        void IndexFields(){
            if(Poles==null || Poles.Length==0)return;
            // Sorted once at authoring. The same lookup works on land, on
            // the return from a miss and immediately after restoring a save.
            poleOffsets??=new int[Marks.Length+2];
            int next=0;
            for(int i=0;i<poleOffsets.Length;i++){
                while(next<Poles.Length && Poles[next].Target<i)next++;
                poleOffsets[i]=next;
            }
        }

        // Multiplier of the radial vector, shared with the indicator. Its
        // length times this weight peaks at one when r/R = 1/sqrt(5).
        internal static float FieldWeight(float distanceSq){
            float t=1-distanceSq;
            return t>0?3.493856f*t*t:0;
        }

        internal bool HasField=>poleOffsets!=null && poleOffsets[current.Pressed]!=poleOffsets[current.Pressed+1];

        internal Vector2 MagnetAcceleration(Vector2 at){
            int i=current.Pressed;
            int first=poleOffsets[i],end=poleOffsets[i+1];
            if(first==end)return Vector2.zero;
            Vector2 sum=Vector2.zero;
            for(int j=first;j<end;j++){
                ref readonly var pole=ref Poles[j];
                var q=(pole.Centre-at)/pole.Radius;
                float weight=FieldWeight(q.sqrMagnitude);
                if(weight>0)sum+=q*(weight*pole.Strength);
            }
            // A pair cannot cancel gravity in dry air.
            return end-first>1?Vector2.ClampMagnitude(sum,8.4f):sum;
        }

        string FieldHint(int target){
            if(poleOffsets==null || target>=Marks.Length || Number==40)return null;
            int first=poleOffsets[target],end=poleOffsets[target+1];
            if(first==end)return null;
            if(end-first>1)return "Watch both fields";
            return Poles[first].Strength>0?"Blue pulls in":"Red pushes out";
        }
    }
}
