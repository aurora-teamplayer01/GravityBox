using System;

namespace AlienPet.Abyss
{
    internal static class PetCampaignTrial
    {
        // The existing aiming range, guides and opening chambers stay calibrated.
        // The bonus is only reachable by continuing past full extension.
        internal static float ExtraSpeed(int room,long agility)=>
            room<3 || room>=PetLifeModel.CampaignLength || agility<=2 ? 0 : .05f*Math.Min(24L,agility-2)/24f;

#if PET_CAMPAIGN_LAB || UNITY_STANDALONE || PET_AD_LAB
        // No directory, no archive and no previous ranks. Unlock access only.
        // Use real molts so the E4 player can also test care, games and rewards.
        internal static PetLifeModel Preview(){
            var sample=new PetLifeModel(null,null,"eadec0ffee1111222233334444555566");
            Prepare(sample,4);
            return sample;
        }

        internal static void UnlockAll(PetState p)=>p.CampaignAccess=(1L<<PetLifeModel.CampaignLength)-1;

        // Ad Lab can only seed a separate, explicitly selected preview save.
        internal static void Prepare(PetLifeModel sample,int age){
            var p=sample.Data;
            p.Age=age;p.Intro=true;
            for(int i=0;i<p.Need.Length;i++)p.Need[i]=100;
            while(p.Stage<4){
                var g=sample.Goal;
                p.XP=g.XP;p.Wins=g.Fresh;p.Drops=g.Drops;p.Crystals=g.Crystals;
                p.PetDay=sample.NextMoltDay;
                for(int i=0;i<4;i++)p.Stats[i]=Math.Max(p.Stats[i],g.Min);
                p.Stats[1]+=Math.Max(0L,g.Total-sample.Total);
                if(p.Stage==1){
                    for(int i=0;i<4;i++)p.SetCampaignClears(i,1);
                }
                p.CampaignThisStage=true;
                if(!sample.Evolve())throw new InvalidOperationException("Cannot create campaign trial");
            }
            Array.Clear(p.Clears,0,p.Clears.Length);
            p.Lessons=p.CampaignWins=0;
            UnlockAll(p);
            p.Stats[2]=Math.Max(p.Stats[2],12); // Preserve prior Campaign Lab attributes for comparisons.
        }
#endif
    }
}
