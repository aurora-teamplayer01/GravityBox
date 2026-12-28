using System;
using UnityEngine;

namespace AlienPet.Abyss
{
    public sealed partial class LifeGame
    {
        // Shared only within this launch of the offline Ad Lab. The rolling
        // caps live in PetAdPolicy. Neither previews nor free pickups count.
        enum RewardSlot { Boost, Campaign, Training, Energy, Sleep, Gift, Revive, Molt }
        static readonly string[] slotNames={
            "Booster pad", "Campaign win", "Mini game win", "Low energy",
            "Sleep pod", "Daily gift", "Safe return", "Incubator"
        };
        static readonly string[] slotExamples={
            "+3 shield hits", "3 to 6 Drops", "Double loot", "+30 energy",
            "Finish sleep", "10 to 20 Drops", "Last safe ledge", "−5 minutes"
        };
        static readonly int[] opened=new int[slotNames.Length], earned=new int[slotNames.Length];
        static void ResetVideoCounts(){
            Array.Clear(opened,0,opened.Length);
            Array.Clear(earned,0,earned.Length);
        }

        RewardSlot activeReward,previewSlot;
        string receiptTicket,videoTicket,videoBenefit;
        long rewardStamp;
        bool receiptDoubled;

        bool CanOfferReward(RewardSlot slot){
            if(!AdAudience || !RewardAvailable || !ads.CanReward || d.Recovery!=0)return false;
            if((slot==RewardSlot.Gift || slot==RewardSlot.Energy) && d.Now%86400+videoDuration>=86400)return false;
            return slot switch {
                RewardSlot.Boost=>CanWatchBoost && upgradeRun==d.Run.Id,
                RewardSlot.Campaign or RewardSlot.Training=>page==Page.Win &&
                    campaignWon==(slot==RewardSlot.Campaign) && m.CanDoubleWin(receiptTicket),
                RewardSlot.Gift=>m.CanDoubleGift,
                RewardSlot.Energy=>m.CanRefillEnergy,
                RewardSlot.Sleep=>m.CanRewardSleep && m.Remaining>videoDuration,
                RewardSlot.Molt=>m.CanShortenMolt,
                RewardSlot.Revive=>CanReviveHere,
                _=>false
            };
        }

        string DoublePayout=>m.BonusCrystals>0
            ?"+"+m.BonusDrops+" Drops   +"+m.BonusCrystals+" Crystals"
            :"+"+m.BonusDrops+" Drops";

        // Only an explicit tap on the labelled video button opens a creative.
        // Bind completion to what the player saw before play, never to a later
        // attempt, day, nap or egg. Cancel any queued interstitial on opening.
        void StartReward(RewardSlot slot){
            if(!CanOfferReward(slot) || loading || (qa==null && adBackground))return;
            var origin=slot switch {
                RewardSlot.Boost=>AdPanel.Boost,RewardSlot.Gift=>AdPanel.Gift,_=>AdPanel.None
            };
            if(adPanel!=origin)return;
#if !PET_PLAY
            if(slot==RewardSlot.Boost ? !ads.ShowBoost(upgradeRun) : !ads.ShowReward())return;
#endif
            pendingAd=null;
            activeReward=slot;
            videoTicket=d.Run?.Id??receiptTicket;
            rewardStamp=slot==RewardSlot.Sleep?d.SleepId:m.RewardDay;
            if(slot==RewardSlot.Molt){
                moltId=d.MoltId;moltSkips=d.MoltSkips;moltAccepted=d.Now;
            }
            videoBenefit=slot switch{
                RewardSlot.Boost=>upgradeBenefit,
                RewardSlot.Campaign or RewardSlot.Training=>DoublePayout,
                RewardSlot.Gift=>"+"+PetLifeModel.DailyDrops+" Drops",
                _=>slotExamples[(int)slot]
            };
#if !PET_PLAY
            opened[(int)slot]++;
#endif
            videoDone=videoEarned=false;
            music.Pause();
            OpenAdPanel(AdPanel.Video);
#if PET_PLAY
            ShowNative(true);
#endif
        }
        void FinishAdVideo(){
            if(videoDone || adPanel!=AdPanel.Video)return;
            videoDone=true;
            if(!AdAudience || d.Recovery!=0)return;
            switch(activeReward){
                case RewardSlot.Boost:
                    if(d.Run?.Id==videoTicket && ads.EarnBoost(videoTicket,upgradeKind,upgradePips)){
                        ApplyBoostUpgrade();videoEarned=true;
                    }
                    break;
                case RewardSlot.Campaign:
                case RewardSlot.Training:
                    videoEarned=page==Page.Win && receiptTicket==videoTicket && m.DoubleWin(videoTicket);
                    if(videoEarned)receiptDoubled=true;
                    break;
                case RewardSlot.Energy:videoEarned=m.RefillEnergy(rewardStamp);break;
                case RewardSlot.Gift:videoEarned=m.DoubleGift(rewardStamp);break;
                case RewardSlot.Sleep:
                    videoEarned=m.RewardSleep(rewardStamp);
                    break;
                case RewardSlot.Molt:videoEarned=m.ShortenMolt(moltId,moltSkips,moltAccepted);break;
                case RewardSlot.Revive:videoEarned=d.Run?.Id==videoTicket && GrantRevive();break;
            }
            if(videoEarned)earned[(int)activeReward]++;
        }
        void LeaveVideo(){
            if(activeReward==RewardSlot.Boost){
                adNote=videoEarned?upgradeBenefit:"Your original boost is still active";
                OpenAdPanel(AdPanel.Resume);
            }else if(activeReward==RewardSlot.Gift){
                if(d.Sound)music.UnPause();
                OpenAdPanel(AdPanel.Gift);
            }else{
                CloseAdPanel();
                if(activeReward==RewardSlot.Sleep && !d.Sleeping)AfterNap();
                else if(videoEarned && activeReward==RewardSlot.Energy)Say("+30 energy!","creature_hi");
                else if(videoEarned && receiptDoubled && page==Page.Win)Sound("mbox_7",.4f);
            }
        }
    }
}
