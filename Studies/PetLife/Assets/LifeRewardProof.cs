#if UNITY_STANDALONE
using System.Collections;
using UnityEngine;

namespace AlienPet.Abyss
{
    public sealed partial class LifeGame
    {
        // The sandbox supplies the outcomes. All claims and dismissals go
        // through the regular UI, with the full simulated video duration.
        IEnumerator CheckPlacements(){
            for(int i=0;i<12;i++)yield return null;
            Check(page==Page.Home && AdAudience && ads.DayVideos==0,"placements sandbox");
            // Start on the first eligible result, before a prior reward can
            // put interstitials on cooldown. A video must replace that break.
            CampaignMap();yield return null;
            skill=1;lesson=3;
            Check(m.Begin(skill,lesson),"C04 ticket");
            d.Run.Lights=7;
            Check(m.Win(),"C04 win");
            Go(Page.Bonus);yield return null;
            Check(page==Page.Win && campaignWon && pendingAd!=null && m.LastStars==3 &&
                m.BonusDrops==m.LastStarDrops && m.BonusDrops>0 && m.BonusCrystals==0,"C04 offer");
            for(int i=0;i<48;i++)yield return null;
            Shot("campaign");yield return null;
            foreach(var touch in WatchPlacement(RewardSlot.Campaign,620))yield return touch;
            Check(receiptDoubled && page==Page.Win,"double campaign receipt");
            Shot("campaign-paid");yield return null;
            yield return Press(195,778);yield return Release(195,778);
            Check(page==Page.Map && adPanel==AdPanel.None && ads.SessionInterstitials==0,"double break");

            skill=0;lesson=0;agilityGame=-1;arcadeIndex=0;arcadeTier=0;
            Check(m.BeginArcade(skill,0) && m.Win(arcadeScore:1),"mini game win");
            Go(Page.Bonus);yield return null;
            for(int i=0;i<65 && page==Page.Bonus;i++)yield return Press(195,681,i==0);
            yield return Release(195,681);
            Check(page==Page.Win && !campaignWon && m.BonusDrops>0 && m.BonusCrystals>0,"training offer");
            for(int i=0;i<36;i++)yield return null;
            Shot("training");yield return null;
            foreach(var touch in WatchPlacement(RewardSlot.Training,628))yield return touch;
            Check(receiptDoubled && page==Page.Win,"double training receipt");
            Shot("training-paid");yield return null;
            yield return Press(90,784);yield return Release(90,784);
            Check(page==Page.Train && adPanel==AdPanel.None,"leave training");

            Go(Page.Home);
            for(int i=0;i<24;i++)yield return null;
            Check(m.CanClaimGift && !m.CanDoubleGift,"gift availability");
            int wallet=d.Drops;
            Shot("home");yield return null;
            yield return Press(42,220);yield return Release(42,220);
            for(int i=0;i<8;i++)yield return null;
            Check(adPanel==AdPanel.Gift && d.Drops==wallet,"gift panel");
            Shot("gift");yield return null;
            yield return Press(195,545);yield return Release(195,545);
            Check(adPanel==AdPanel.Gift && d.Drops==wallet+PetLifeModel.DailyDrops &&
                !m.CanClaimGift && m.CanDoubleGift && ads.DayVideos==2,"free gift without ad");
            Shot("gift-offer");yield return null;
            foreach(var touch in WatchPlacement(RewardSlot.Gift,545))yield return touch;
            Check(adPanel==AdPanel.Gift && d.Drops==wallet+2*PetLifeModel.DailyDrops,"gift x2");
            for(int i=0;i<5;i++)yield return null;
            yield return Press(195,620);yield return Release(195,620);
            Check(adPanel==AdPanel.None && page==Page.Home,"close gift");

            d.Need[2]=3;
            OpenRestChoice();
            for(int i=0;i<24;i++)yield return null;
            Shot("energy");yield return null;
            foreach(var touch in WatchPlacement(RewardSlot.Energy,780))yield return touch;
            Check(d.Need[2]==3+PetLifeModel.EnergyRefill && !m.CanRefillEnergy,"energy once");
            Check(m.Sleep(),"start nap");
            Go(Page.Sleep);
            for(int i=0;i<30;i++)yield return null;
            Shot("sleep");yield return null;
            foreach(var touch in WatchPlacement(RewardSlot.Sleep,686))yield return touch;
            Check(page==Page.Home && !d.Sleeping && d.Need[2]==100,"sleep wake");
            Check(ads.DayVideos==5 && ads.SessionInterstitials==0 && ads.SessionBoosts==0,"ad counters");
            for(int i=0;i<16;i++)yield return null;
            Shot("morning");yield return null;
            Debug.Log("PET_PLACEMENTS_PASS campaign, training, gift, energy, sleep; 5 videos, 0 interstitials");
        }

        IEnumerable WatchPlacement(RewardSlot slot,float y){
            int index=(int)slot,drops=d.Drops,crystals=d.Crystals,day=d.PetDay;
            long xp=d.XP,stats=m.Total;
            double energy=d.Need[2];
            bool result=slot==RewardSlot.Campaign || slot==RewardSlot.Training;
            int extra=result?m.BonusDrops:slot==RewardSlot.Gift?PetLifeModel.DailyDrops:0;
            int gems=result?m.BonusCrystals:0;
            Check(CanOfferReward(slot) && opened[index]==0 && earned[index]==0,"eligible "+slot);
            yield return Press(195,y);yield return Release(195,y);
            Check(adPanel==AdPanel.Video && activeReward==slot && !videoDone && pendingAd==null &&
                opened[index]==1,"open "+slot);
            while(!videoDone){
                Check(earned[index]==0 && d.Drops==drops && d.Crystals==crystals && d.PetDay==day &&
                    d.Need[2]==energy && !videoEarned,"early payment "+slot);
                yield return null;
            }
            FinishAdVideo(); // a duplicate completion callback must be harmless
            Check(videoEarned && earned[index]==1 && d.Drops==drops+extra && d.Crystals==crystals+gems &&
                d.PetDay==day+(slot==RewardSlot.Sleep?1:0) && !CanOfferReward(slot),"pay once "+slot);
            if(result)Check(d.XP==xp && m.Total==stats,"duplicated progression "+slot);
            if(slot==RewardSlot.Campaign){Shot("earned");yield return null;}
            yield return Press(195,740);yield return Release(195,740);
            Check(pendingAd==null && ads.SessionInterstitials==0 && !CanOfferReward(slot),"dismiss "+slot);
        }
    }
}
#endif
