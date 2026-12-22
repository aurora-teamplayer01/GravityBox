using System;

namespace AlienPet.Abyss
{
    // Catalogue IDs are one-based, zero denotes an empty channel. The four
    // weights of each of the original 32 body particles travel with the pet.
    internal sealed class PetInkMix
    {
        public const int Slots=4, Sites=32, Bottles=12;
        public readonly int[] Inks=new int[Slots];
        public readonly float[] Amount=new float[Sites*Slots];
        public bool Empty=>Inks[0]==0 && Inks[1]==0 && Inks[2]==0 && Inks[3]==0;
        public void Clear(){
            Array.Clear(Inks,0,Inks.Length);
            Array.Clear(Amount,0,Amount.Length);
        }
        public PetInkMix Copy(){
            var other=new PetInkMix();
            Inks.CopyTo(other.Inks,0);
            Amount.CopyTo(other.Amount,0);
            return other;
        }
        public bool SameAs(PetInkMix other){
            if(other==null)return false;
            for(int i=0;i<Slots;i++)if(Inks[i]!=other.Inks[i])return false;
            for(int i=0;i<Amount.Length;i++)if(Amount[i]!=other.Amount[i])return false;
            return true;
        }
        public bool Valid {
            get {
                int used=0;
                for(int i=0;i<Slots;i++){
                    int id=Inks[i];
                    if(id==0)continue;
                    if((uint)id>Bottles || (used&(1<<id))!=0)return false;
                    used|=1<<id;
                }
                for(int i=0;i<Amount.Length;i+=Slots){
                    float sum=0;
                    for(int j=0;j<Slots;j++){
                        float a=Amount[i+j];
                        if(!(a>=0 && a<=1) || (Inks[j]==0 && a!=0))return false;
                        sum+=a;
                    }
                    if(sum>1.00001f)return false;
                }
                return true;
            }
        }
    }
}
