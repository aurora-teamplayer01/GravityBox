using System;

namespace AlienPet.Abyss
{
    // Optional grants are committed only after the caller has verified
    // completion. Base rewards, paid attempts and free gifts stand alone.
    internal sealed partial class PetLifeModel
    {
        internal const int DailyDrops=10, EnergyRefill=30;
        internal long RewardDay=>Data.Now/Day;
        bool RewardsOpen=>Home && !Data.Guided && !PracticeOnly && Data.Recovery==0;
        bool AdultRewards=>RewardsOpen && Data.Age==3;

        // The result page lives only for the current session. Neither
        // reopening a save nor returning from a new run recreates its offer.
        string winReceipt;
        int winStage;
        internal int BonusDrops {get;private set;}
        internal int BonusCrystals {get;private set;}
        void RememberAward(PetRun run,int beforeDrops,int beforeCrystals){
            winReceipt=null;
            BonusDrops=BonusCrystals=0;
            if(!AdultRewards || run.Original || run.Legacy || (run.Campaign && run.Lesson<3))return;
            BonusDrops=Data.Drops-beforeDrops;
            BonusCrystals=run.Campaign?0:Data.Crystals-beforeCrystals;
            if(BonusDrops==0 && BonusCrystals==0)return;
            winStage=Data.Stage;
            winReceipt=run.Id;
        }
        internal bool CanDoubleWin(string id)=>AdultRewards && Awake && winReceipt!=null &&
            id==winReceipt && Data.Stage==winStage && Data.Drops<=int.MaxValue-BonusDrops &&
            Data.Crystals<=int.MaxValue-BonusCrystals;
        internal bool DoubleWin(string id){
            if(!CanDoubleWin(id))return false;
            Data.Drops+=BonusDrops;
            Data.Crystals+=BonusCrystals;
            if(!Save())return false;
            winReceipt=null;
            return true;
        }

        internal bool CanClaimGift=>RewardsOpen && Awake && Data.GiftDay<RewardDay &&
            Data.Drops<=int.MaxValue-DailyDrops;
        internal bool ClaimGift(){
            Tick();
            if(!CanClaimGift)return false;
            Data.GiftDay=RewardDay;
            Data.GiftDoubled=false;
            Data.Drops+=DailyDrops;
            return Save();
        }
        internal bool CanDoubleGift=>AdultRewards && Awake && Data.GiftDay==RewardDay &&
            !Data.GiftDoubled && Data.Drops<=int.MaxValue-DailyDrops;
        internal bool DoubleGift(long day){
            Tick();
            if(day!=RewardDay || !CanDoubleGift)return false;
            Data.GiftDoubled=true;
            Data.Drops+=DailyDrops;
            return Save();
        }

        internal bool CanRefillEnergy=>AdultRewards && Awake && Data.EnergyDay<RewardDay &&
            Data.Need[2]<TrainingCost;
        internal bool RefillEnergy(long day){
            Tick();
            if(day!=RewardDay || !CanRefillEnergy)return false;
            // Energy alone. Do not simulate a care action or a night's sleep.
            Data.Need[2]=Math.Min(100,Data.Need[2]+EnergyRefill);
            Data.EnergyDay=day;
            return Save();
        }
        internal bool CanRewardSleep=>AdultRewards && CanSkipSleep;
        internal bool RewardSleep(long sleepId)=>CanRewardSleep && SkipSleepForTest(sleepId);

        internal bool CanRevive(string id){
            var run=Data.Run;
            return AdultRewards && run!=null && run.Id==id && run.Campaign && !run.Original &&
                !run.Won && run.Defeat!=0 && !run.Revived;
        }
        internal bool Revive(string id){
            if(!CanRevive(id))return false;
            var run=Data.Run;
            run.Revived=true;
            run.Defeat=0;
            return Save();
        }
    }
}
