using System;

namespace AlienPet.Abyss
{
    internal static class PetCampaignTrial
    {
        // The existing aiming range, guides and opening chambers stay calibrated.
        // The bonus is only reachable by continuing past full extension.
        internal const float MaxTrainedBonus=.18f;
        // Lesson indices are zero based. Keep C01–29 and the first 26
        // training points identical to the original campaign.
        static float Mastery(int lesson,long stat)=>
            lesson<29 || lesson>=PetLifeModel.CampaignLength || stat<=26 ? 0 : Math.Min(stat-26,134L)/134f;

        internal static float ExtraSpeed(int room,long agility){
            if(room<3 || room>=PetLifeModel.CampaignLength || agility<=2)return 0;
            return .05f*Math.Min(24L,agility-2)/24f+(MaxTrainedBonus-.05f)*Mastery(room,agility);
        }

        // Sample once when entering a chamber. A default value leaves the
        // solver unassisted, including deterministic route replays.
        internal readonly struct Training
        {
            internal readonly float ExtraAir;
            readonly float breakSpeed,lookAhead;
            internal Training(int lesson,long strength,long endurance,long creativity){
                ExtraAir=3f*Mastery(lesson,endurance);
                float force=Mastery(lesson,strength);
                breakSpeed=force>0 ? 3.6f-1.3f*force : 0;
                lookAhead=.06f*Mastery(lesson,creativity);
            }
            internal bool CanShatter(float normalSpeed)=>breakSpeed>0 && normalSpeed>=breakSpeed;
            // Predict just the approaching edge of a closing gate. Cap the
            // distance even on a very fast Power shot.
            internal float GateLead(float speed)=>Math.Max(-.14f,Math.Min(.14f,speed*lookAhead));
        }

#if PET_CAMPAIGN_LAB || UNITY_STANDALONE || PET_AD_LAB || PET_PLAY_QA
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
