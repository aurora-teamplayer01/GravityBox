using System;
using System.IO;
using UnityEngine;
using static UnityEngine.Mathf;
using static AlienPet.Abyss.PetUI;

namespace AlienPet.Abyss
{
    // No network, identifiers, ad SDK, store or revenue events. Only an explicit
    // lab launch can access these files, and never the player's live save.
    public sealed partial class LifeGame
    {
        enum AdPanel { None, Privacy, Entry, Desk, Reset, Interstitial, Dismissed, Remove, Confirm, Boost, Video, Resume,
            Gift, Rewards, PreviewBoost, PreviewVideo }
        static bool AdLab;
        static PetAdPolicy ads;
        static bool noFill;
        static int videoDuration;
        AdPanel adPanel;
        float adClock;
        bool adReleased,ownsPause,videoEarned,videoDone,adBackground;
        string pendingAd,upgradeRun,upgradeTitle,upgradeBenefit,adNote;
        int upgradeKind,upgradePips,moltSkips;
        long moltId,moltAccepted;
        Action afterAd;

        static void InitAdLab(){
            AdLab=false;ads=null;noFill=false;videoDuration=15;
            ResetVideoCounts();
#if PET_AD_LAB
            AdLab=true;
#elif UNITY_STANDALONE_OSX
            AdLab=Array.IndexOf(Environment.GetCommandLineArgs(),"-pet-ad-lab")>=0;
#endif
#if UNITY_STANDALONE
            if(qa!=null)AdLab=qa.EndsWith("-ads",StringComparison.Ordinal);
#endif
        }

        void StartAdLab(){
#if PET_AD_LAB || UNITY_STANDALONE
            string dir=Path.Combine(Application.persistentDataPath,"AdLab");
#if UNITY_STANDALONE
            if(qa!=null){
                InitProof();dir=null;
                Time.captureFramerate=30;
                if(qa.EndsWith("entry-ads")){
                    dir=Path.Combine(qa,"sandbox");
                    m=new PetLifeModel(dir,()=>fake);
                }else SeedAdLab();
            }else
#endif
            m=new PetLifeModel(dir);
            // Only the previous all-rooms sandboxes had every access bit set.
            // A hatchling playing the normal tutorial keeps its own gates.
            if(m.Error==null && (d.CampaignAccess==(1L<<30)-1 || d.CampaignAccess==(1L<<40)-1))PetCampaignTrial.UnlockAll(d);
            ads=new PetAdPolicy(dir,d.Seed);
            TickAdPolicy(0);
            if(!d.Intro && d.Age==3 && m.Error==null)adPanel=AdPanel.Entry;
#endif
        }

        void SeedAdLab(){
#if PET_AD_LAB || UNITY_STANDALONE
            // Give the tester a ready E4 in the separate sandbox. The regular
            // tutorial option below remains available with a fresh hatchling.
            PetCampaignTrial.Prepare(m,3);
            var g=m.Goal;
            d.XP=g.XP;d.Wins=g.Fresh;d.Crystals=g.Crystals;d.Drops=g.Drops+50;
            d.PetDay=m.NextMoltDay;d.CampaignThisStage=true;
            for(int i=0;i<4;i++)d.Stats[i]=Math.Max(g.Min,d.Stats[i]);
            d.Stats[1]+=Math.Max(0L,g.Total-m.Total);
            if(!m.Save())Debug.LogError("Unable to save the separate Ad Lab pet.");
#endif
        }

        bool AdAudience=>Offers && ads!=null && ads.Adult && d.Age==3 && m.Error==null && !d.Guided && !m.PracticeOnly;
        bool CanWatchMolt=>CanOfferReward(RewardSlot.Molt);
        bool CanWatchBoost=>AdAudience && RewardAvailable && d.Run!=null &&
            (!FreeBoostAvailable || BoostRoom>=6) && ads.CanBoost(d.Run.Id);
        bool FreeBoostAvailable=>Offers && m.Error==null && ads.FreeCharge;

        bool ShowBanner {
            get {
                if(!AdAudience || !ads.Banner || noFill || d.Stage<1 || adPanel!=AdPanel.None ||
                   d.Incubating || d.HatchReveal || takingPhoto || d.Sleeping || d.Recovery!=0)return false;
                if(page==Page.Win && campaignWon && lesson<3)return false;
                if(page is not (Page.Home or Page.Album or Page.Train or Page.GamePath or Page.Map or
                    Page.Agility or Page.Records or Page.Win or Page.Kitchen or Page.Shop))return false;
                var rect=Screen.safeArea;
                return rect.width>0 && rect.height>=rect.width*1.15f && rect.height>=630;
            }
        }

        void TickAdPolicy(float elapsed){
            // No progress while paused, viewing an ad or waiting at a result.
            // Mini games keep their page while showing Pause. A lobby, a
            // pre-start screen and a finished round aren't active play.
            bool playing=page switch {
                Page.Arcade=>arcade!=null && !ArcadeSummary && !arcade.Won && d.Run!=null,
                Page.Slime or Page.Exercise=>d.Run!=null && !d.Run.Won,
                Page.Toys or Page.Sun or Page.Bath or Page.Kitchen=>true,
                _=>false
            };
            ads.Tick(d.Now,playing && !DiveLost && adPanel==AdPanel.None && !adBackground &&
                (!campaign || !campaign.Owner.Paused)?elapsed:0,AudienceAge);
        }

        bool CloseAdTicket(bool refund=false){
            var run=d.Run;
            if(run==null)return true;
            if(!(refund?m.Refund(run.Id):m.Abandon(run.Id)))return false;
            MetricExit(refund?"unavailable":"leave");
            ads?.EndTicket(run.Id);
            return true;
        }

        void RecordAdWin(PetRun run){
            pendingAd=receiptTicket=null;
            receiptDoubled=false;
            if(!Offers || run==null)return;
            if(run.Legacy || run.Original || m.PracticeOnly || d.Guided){
                ads.EndTicket(run.Id);
                return;
            }
            ads.Action();
            bool ready=ads.Complete(run.Id,run.Campaign,run.Lesson,InterAvailable,run.Revived);
            if(AdAudience && m.CanDoubleWin(run.Id))receiptTicket=run.Id;
            if(ready && InterAvailable && AdAudience)pendingAd=run.Id;
        }

        // Store the user's navigation choice. Never restart a win callback or
        // re-run Reward when closing an ad or the one-time simulated purchase.
        void LeaveReceipt(Action following){
            string id=pendingAd;pendingAd=null;
            if(id!=null && AdAudience && InterAvailable && (qa!=null || !adBackground)
#if !PET_PLAY
                && ads.ShowInterstitial(id)
#endif
            ){
                afterAd=following;
                music.Pause();OpenAdPanel(AdPanel.Interstitial);
#if PET_PLAY
                interTicket=id;
                ShowNative(false);
#endif
            }else following();
        }

        void OpenAdPanel(AdPanel to){
            adPanel=to;adClock=0;adReleased=false;adSecond=-1;
            p=default;back=false;drag=-1;ui?.ResetPointer();
        }
        void CloseAdPanel(){
            OpenAdPanel(AdPanel.None);
            adNote=null;
            var proceed=afterAd;afterAd=null;
            if(ownsPause){
                ownsPause=false;
                if(campaign && campaign.Owner.Paused)campaign.Owner.TogglePause();
                ForgetBoostSweep();
            }
            if(d.Sound)music.UnPause();
            proceed?.Invoke();
        }
        void EndAdOverlay(){
            if(ownsPause && campaign && campaign.Owner && campaign.Owner.Paused)campaign.Owner.TogglePause();
            ownsPause=false;
        }

        void OpenBoostOffer(int kind,int pips,string title,string benefit){
            if(!Offers || !campaign || campaign.Owner.Paused || d.Run==null || d.Guided ||
                ads.Offered(d.Run.Id) || (!FreeBoostAvailable && !CanWatchBoost))return;
            if(!m.Save())return;
            upgradeRun=d.Run.Id;upgradeKind=kind;upgradePips=pips;
            upgradeTitle=title;upgradeBenefit=benefit;
            CancelInput();campaign.Owner.TogglePause();ownsPause=true;
            OpenAdPanel(AdPanel.Boost);
        }
        // A separate frame owner keeps the rehearsal from advancing a fish,
        // breath timer, input gesture, level animation or laser behind a modal.
        bool RunAdFrame(){
            TickAdPolicy(qa==null?Time.unscaledDeltaTime:dt);
#if UNITY_STANDALONE
            if(qa!=null){
                if(qa.EndsWith("revive-ads"))ReviveProof();
                else if(qa.EndsWith("booster-ads"))BoostAdProof();
                else AdProof();
                if(loading)return true;
            }
#endif
            if(adPanel==AdPanel.None)return false;
            if(qa!=null || (!adBackground && Application.isFocused)){
                adClock+=qa==null ? dt : 1f/30;
                if(!adReleased){
                    if(!p.Held && !p.Down && !p.Up)adReleased=true;
                    p=default;back=false;
                }
            }else{p=default;back=false;adReleased=false;}
#if PET_PLAY
            DrawPlayPanel();
#else
            DrawAdPanel();
#endif
            ui.End();return true;
        }
    }
}
