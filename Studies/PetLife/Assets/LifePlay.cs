using System;
using UnityEngine;
using static AlienPet.Abyss.PetUI;

namespace AlienPet.Abyss
{
    public sealed partial class LifeGame
    {
        // Share pacing, progression and entitlements for free play. The lab's
        // fake creative, test console and mock purchases never ship on Play.
#if PET_PLAY
        const bool Offers=true;
        bool InterAvailable=>PetLive.Inter && !PetLive.Showing;
        bool RewardAvailable=>PetLive.Reward && !PetLive.Showing;
        bool StudioAudience=>d.Age==3 && m.Error==null && !d.Guided && !m.PracticeOnly;
        int AudienceAge=>PetLive.Advertise && m.Error==null?d.Age:0;
        const string PolicyUrl="https://cj.suri.house/alien-pet-privacy";
        static readonly string[] placements={"boost","campaign_win","training_win","energy","sleep","daily_gift","revive","incubator"};
        bool privacyMeasure,privacyAds,privacyIntro;
        string interTicket,livePlacement;
        bool realShown;
        float focusedSeconds;
        int livePage=-1;
        string livePageName;
        static bool restoring;

        void StartPlayProfile(){
            // The existing Escape Puzzle files remain in the original location.
            // Only the new pet writes here. Consent is never inferred from the
            // previous release's analytics or from a prior test profile.
            string dir=System.IO.Path.Combine(Application.persistentDataPath,"PetLife");
#if PET_PLAY_QA
            if(StartServicesTest())return;
#endif
            m=new PetLifeModel(dir);
            ads=new PetAdPolicy(dir,d.Seed,true);
            restoring=d.Run!=null && !d.Run.Won;
            PetLive.StartSession(d,m.Error==null);
            TickAdPolicy(0);
        }
        void PrivacyPanel(bool first){
            privacyIntro=first;
            int proposed=PetConsent.Draft(d.Age,m.Error==null,first,PetLive.Measure,PetLive.Advertise);
            privacyMeasure=(proposed&1)!=0;
            privacyAds=(proposed&2)!=0;
            OpenAdPanel(AdPanel.Privacy);
        }
        void SavePrivacy(){
            PetLive.SaveChoice(d,m.Error==null,privacyMeasure,privacyAds);
            TickAdPolicy(0);
            CloseAdPanel();
            if(privacyIntro)Go(Page.Hatch);
            if((privacyMeasure && !PetLive.Measure) || (privacyAds && !PetLive.Advertise))
                Say("Services unavailable. Playing offline.","creature_hm",false);
        }
        void DrawPrivacy(){
            bool adult=d.Age==3 && m.Error==null;
            Card(14,81,362,681,32);
            ui.Glow(195,140,46,Alpha(Mint,.24f));
            ui.Dot(195,140,33,InkUI);
            ui.Icon("shield",195,140,43,Mint);
            ui.Text("Your privacy",195,205,27,White,true);
            if(adult){
                if(!privacyIntro && privacyMeasure && PetLive.UpdateSuggested)
                    Caption("Check for Play services updates.",248,HoneyUI);
                else Caption(privacyIntro?"Nothing starts until you allow it.":"Both choices are optional.",248,Mint);
                if(SettingSwitch("Gameplay analytics",278,privacyMeasure))privacyMeasure=!privacyMeasure;
                Caption("Share game progress and events",359);
                Caption("with Google Firebase to improve play.",381);
                if(SettingSwitch("Non-personalized ads",411,privacyAds))privacyAds=!privacyAds;
                if(privacyAds && PetLive.PrivacyBlocked){
                    Caption("Google privacy settings",492);
                    Caption("are keeping ads off.",514,Mint);
                }else{
                    Caption("Allow Google AdMob ads, including",492);
                    Caption("optional videos for extra rewards.",514);
                }
                if(PetLive.Options && privacyAds && Button("Google ad privacy",40,538,310,47)){
                    PetLive.PrivacyOptions();return;
                }
            }else{
                Caption("Your pet is saved on this device.",332);
                Caption("Ads and analytics are off.",372,Mint);
            }
            if(Button("Privacy policy",40,privacyIntro?542:598,310,49)){
                Application.OpenURL(PolicyUrl);return;
            }
            if(privacyIntro){
                // Age selection, tapping Back or opening the policy never
                // grants permission. Both optional services can be declined
                // in a single tap, just as easily as allowing both.
                if(back || !adult){
                    privacyMeasure=privacyAds=false;
                    SavePrivacy();return;
                }
                bool any=privacyMeasure||privacyAds;
                if(Button(PetConsent.AllowLabel(privacyMeasure,privacyAds),40,any?607:641,310,56,Mint)){
                    SavePrivacy();return;
                }
                if(any && Button("Decline both",40,676,310,56,Mint)){
                    privacyMeasure=privacyAds=false;
                    SavePrivacy();
                }
                return;
            }
            if(Button("Done",40,662,310,60,Mint)){SavePrivacy();return;}
            if(back)CloseAdPanel();
        }

        int PlayDock(){
            if(livePage!=(int)page){
                livePage=(int)page;
                livePageName=page.ToString().ToLowerInvariant();
            }
            return PetLive.Banner(ShowBanner && !loading && !adBackground && Application.isFocused,livePage,livePageName);
        }

        void ShowNative(bool video){
            realShown=false;focusedSeconds=0;
            livePlacement=video?placements[(int)activeReward]:campaignWon?"campaign_break":"training_break";
            if(!PetLive.Show(video,livePlacement,NativeResult))NativeResult("closed",false);
        }
        void NativeResult(string message,bool ok){
            if(!this || loading || adPanel is not (AdPanel.Video or AdPanel.Interstitial))return;
            bool video=adPanel==AdPanel.Video;
            if(message=="shown"){
                if(realShown)return;
                realShown=true;
                if(video){
                    if(activeReward==RewardSlot.Boost)ads.ShowBoost(videoTicket);
                    else ads.ShowReward();
                    opened[(int)activeReward]++;
                }else ads.ShowInterstitial(interTicket);
                return;
            }
            if(message=="earned"){
                if(!video || !realShown || videoDone)return;
                FinishAdVideo();
                if(videoEarned && PetLive.Measure){
                    int amount=activeReward switch {
                        RewardSlot.Gift=>PetLifeModel.DailyDrops,
                        RewardSlot.Campaign or RewardSlot.Training=>m.BonusDrops,
                        RewardSlot.Boost=>upgradePips,
                        RewardSlot.Energy=>PetLifeModel.EnergyRefill,
                        RewardSlot.Molt=>PetLifeModel.MoltReduction,
                        _=>1
                    };
                    PetLive.Metrics.Event("rewarded_earned","type","rewarded","placement",livePlacement,
                        "amount",amount,"crystals",activeReward==RewardSlot.Training?m.BonusCrystals:0);
                    if(activeReward is RewardSlot.Gift or RewardSlot.Campaign or RewardSlot.Training)
                        MetricDrops("reward_"+livePlacement,amount);
                    if(activeReward==RewardSlot.Gift)
                        PetLive.Metrics.Event("daily_gift","amount",amount,"rewarded",1);
                }
                return;
            }
            if(message!="closed")return;
            PetLive.Metrics.Event(!ok?"ad_fail":video && videoEarned?"ad_complete":"ad_closed",
                "type",video?"rewarded":"interstitial","placement",livePlacement);
            if(video)LeaveVideo();
            else CloseAdPanel();
        }
        void DrawPlayPanel(){
            ui.Shade(.92f);
            switch(adPanel){
                case AdPanel.Privacy:DrawPrivacy();break;
                case AdPanel.Gift:DailyGiftPanel();break;
                case AdPanel.Boost:case AdPanel.Resume:
                    BoostDialog();break;
                case AdPanel.Video:case AdPanel.Interstitial:
                    Caption("Ad break",416,White);
                    if(!adBackground && Application.isFocused)focusedSeconds+=dt;
                    else focusedSeconds=0;
                    if(focusedSeconds>8)PetLive.Recover();
                    break;
                default:CloseAdPanel();break;
            }
        }

        static int NextAttempt(string id){
            string key="coghe.attempt.v1.pet."+id;
            int number=Math.Max(1,PlayerPrefs.GetInt(key,0)+1);
            PlayerPrefs.SetInt(key,number);
            PlayerPrefs.Save();
            return number;
        }

        void StartMetric(){
            var metrics=PetLive.Metrics;
            if(!metrics.Enabled || metrics.Active || d.Opening==4 || DiveLost || openingWon)return;
            bool story=d.Guided && d.Opening>=1 && d.Opening<=3 && page==Page.Slime;
            var run=d.Run;
            if(!story && (run==null || run.Won))return;
            bool room=story || run.Campaign;
            bool game=!room && run.Arcade;
            int order=story?lesson+1:run.Lesson+1;
            string title=game?GameName:PetExercise.Title(room?1:run.Skill,order-1);
            string code=room?"C":game?(run.AgilityGame>=0?"G1_"+run.AgilityGame+"_":"G"+run.Skill+"_"):"T"+run.Skill+"_";
            string id="pet_"+code+order.ToString("00");
            string catalog=room?"pet_campaign":game?"pet_arcade":"pet_training";
            bool replay=!story && (game?GameClears(run.Lesson)>0:m.Cleared(run.Skill,run.Lesson));
            metrics.Begin(catalog,id,order,title,replay,NextAttempt(id));
            if(restoring){
                metrics.Event("pet_run_resume","level_id",id,"campaign",catalog);
                restoring=false;
            }
        }

        void TickMetrics(){
            if(m.Error!=null && (PetLive.Measure || PetLive.Advertise))
                PetLive.SaveChoice(d,false,false,false);
            var metrics=PetLive.Metrics;
            if(!metrics.Enabled)return;
            bool playing=page==Page.Slime && !DiveLost && !openingWon && d.Opening!=4 && !campaign.Owner.Paused ||
                page==Page.Exercise || page==Page.Arcade && arcade!=null && !ArcadeSummary;
            if(!playing || adBackground || adPanel!=AdPanel.None || !Application.isFocused)return;
            if(page==Page.Slime && campaign.Owner.Lost){metrics.Finish(false,"lost");return;}
            if(!metrics.Active)StartMetric();
            metrics.Tick(Time.unscaledDeltaTime,true);
        }
#else
        static bool Offers=>AdLab;
        bool RewardAvailable=>!noFill;
        bool InterAvailable=>!noFill;
        bool StudioAudience=>AdAudience;
        int AudienceAge=>m.Error==null?d.Age:0;
#endif

        [System.Diagnostics.Conditional("PET_PLAY")]
        void MetricEnd(bool won,string reason){
#if PET_PLAY
            if(won)StartMetric();
            PetLive.Metrics.Finish(won,reason);
#endif
        }
        [System.Diagnostics.Conditional("PET_PLAY")]
        void MetricRetry(string reason="retry"){
#if PET_PLAY
            PetLive.Metrics.Retry(reason);
#endif
        }
        [System.Diagnostics.Conditional("PET_PLAY")]
        void MetricExit(string reason){
#if PET_PLAY
            PetLive.Metrics.Abandon(reason);
#endif
        }
        [System.Diagnostics.Conditional("PET_PLAY")]
        void MetricDrops(string source,int amount){
#if PET_PLAY
            if(!PetLive.Measure || amount<=0)return;
            PetLive.Metrics.Event("drops_earn","source",source,"amount",amount,"balance",d.Drops);
            if(source=="daily_gift")PetLive.Metrics.Event("daily_gift","amount",amount,"rewarded",0);
#endif
        }
        [System.Diagnostics.Conditional("PET_PLAY")]
        void MetricSpend(string type,int index,int cost){
#if PET_PLAY
            if(!PetLive.Measure || cost<=0)return;
            string item=type+"_"+index;
            PetLive.Metrics.Event("item_buy","item",item,"price",cost,"currency","drops","balance",d.Drops);
            PetLive.Metrics.Event("drops_spend","item",item,"amount",cost,"balance",d.Drops);
#endif
        }
        [System.Diagnostics.Conditional("PET_PLAY")]
        void MetricCare(string action){
#if PET_PLAY
            if(!PetLive.Measure)return;
            PetLive.Metrics.Event("pet_care","action",action,"pet_level",d.Level,"stage",d.Stage);
#endif
        }
    }
}
