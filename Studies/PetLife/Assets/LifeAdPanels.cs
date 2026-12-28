using UnityEngine;
using static UnityEngine.Mathf;
using static AlienPet.Abyss.PetUI;

namespace AlienPet.Abyss
{
    public sealed partial class LifeGame
    {
#if !PET_PLAY
        // A fictional creative. All art is drawn locally by the game's normal
        // UI mesh. There is no ad click target, deep link or native purchase.
        void OrbitBloom(float x,float y,float size,float t){
            float pulse=1+.05f*Sin(3*t);
            ui.Glow(x,y,size*1.8f,C(0x6c67fc,.64f));
            ui.Arc(x,y,.96f*size,2,0,2*PI,Alpha(White,.24f));
            for(int i=0;i<7;i++){
                float a=t*.75f+i*PI*2/7;
                ui.Dot(x+Cos(a)*size*.96f,y+Sin(a)*size*.96f,size*(i%2==0?.071f:.043f),i%2==0?Gold:Mint);
            }
            for(int i=0;i<6;i++){
                float a=-t*.63f+i*PI/3;
                float w=size*.46f*pulse;
                ui.Orb(x+Cos(a)*w,y+Sin(a)*w,size*.31f,White,i%2==0?C(0x46ddb6):C(0x67abff));
            }
            ui.Orb(x,y,size*.45f,C(0xffdd8b),C(0xff8947));
            for(int i=-1;i<=1;i+=2){
                ui.Dot(x+size*.16f*i,y-size*.04f,size*.082f,Navy);
                ui.Dot(x+size*(.16f*i-.02f),y-size*.078f,size*.025f,White);
            }
            ui.Arc(x,y+size*.07f,.09f*size,Max(1,size*.032f),.17f,PI-.17f,Navy);
        }

        void DrawAdBanner(){
            float y=ui.BannerY;
            ui.Box(-900,y-10,2190,2700,0,C(0x061a29));
            ui.Gradient(4,y,382,51,13,C(0x413f95),C(0x242658));
            OrbitBloom(37,y+25,21,d.Reduced?0:time);
            ui.Text("Orbit Bloom",72,y+18,16,White,true,TextAnchor.MiddleLeft);
            ui.Text("Grow your own galaxy",72,y+36,12,C(0xcbd6ff),false,TextAnchor.MiddleLeft);
            ui.Box(288,y+13,84,25,8,Alpha(Navy,.68f));
            ui.Text("DEMO AD",330,y+25,12,Mint,true);
            if(page==Page.Win && pendingAd!=null){
                ui.Box(74,817,242,25,12,Navy);
                ui.Text("Short ad after this screen",195,829,13,Mint,true);
            }
        }

        void DrawAdPanel(){
            ui.Shade(.92f);
            if(adPanel==AdPanel.Gift){DailyGiftPanel();return;}
            if(adPanel is AdPanel.Rewards or AdPanel.PreviewBoost or AdPanel.PreviewVideo){
                if(!AdAudience){CloseAdPanel();return;}
                if(adPanel==AdPanel.Rewards)RewardVideos();
                else if(adPanel==AdPanel.PreviewBoost){Card(16,147,358,554);BoostDialog();}
                else AdCreative();
                return;
            }
            if(adPanel is AdPanel.Video or AdPanel.Interstitial){AdCreative();return;}
            if(adPanel==AdPanel.Dismissed){
                // The old touch must be gone before the one-time offer is shown.
                if(adReleased){
                    if(ads.Invite())OpenAdPanel(AdPanel.Remove);
                    else CloseAdPanel();
                }
                return;
            }
            if(adPanel==AdPanel.Desk){AdDesk();return;}
            if(adPanel==AdPanel.Entry){
                Card(14,125,362,584);
                ui.Badge("evolve",195,203,81);
                ui.Text("Ad Lab",195,286,31,White,true);
                Caption("Simulated ads and purchases only",341,Mint);
                Caption("No charges or tracking",370);
                Caption("Your regular save stays separate",396);
                if(Button(AdRoomLabel,41,455,308,60,AquaUI)){
                    SeedAdLab();CloseAdPanel();Go(Page.Home);return;
                }
                if(Button("Play the demo from birth",41,531,308,56)){
                    CloseAdPanel();Go(Page.Hatch);return;
                }
                if(Button("Back",100,614,190,48)||back){
                    d.Age=0;m.Save();CloseAdPanel();Go(Page.Age);
                }
                return;
            }
            Card(16,147,358,554);
            if(adPanel is AdPanel.Boost or AdPanel.Resume){BoostDialog();return;}
            bool reset=adPanel==AdPanel.Reset,confirm=adPanel==AdPanel.Confirm;
            ui.Glow(195,242,75,Alpha(Mint,.34f));
            ui.Orb(195,242,50,White,Mint);
            ui.Icon("shield",195,242,57,Navy);
            ui.Icon("spark",240,204,26,Gold);
            ui.Text(reset?"Reset the test?":confirm?"Confirm demo":"Remove ads",195,324,28,White,true);
            Caption(reset?"Reset limits and demo purchases":confirm?"One-time purchase   ·   $2.99":"No more banners or ad breaks",393);
            Caption(reset?"Your pet and progress stay safe":confirm?"This will not charge you":"Reward videos stay optional",424);
            Caption("DEMO ONLY   ·   NO PAYMENT",472,Mint);
            if(Button(reset?"Reset demo":confirm?"Simulate purchase":"Remove ads   ·   $2.99",41,515,308,60,Mint)){
                if(reset){ads.Reset();ResetVideoCounts();adNote=ResetStudio()?"Limits and purchases reset":"Check local demo storage";OpenAdPanel(AdPanel.Desk);}
                else if(!confirm)OpenAdPanel(AdPanel.Confirm);
                else if(ads.Purchase()){Sound("game_win");CloseAdPanel();}
                else CloseAdPanel();
                return;
            }
            ui.Line(322,177,338,193,3,White);
            ui.Line(322,193,338,177,3,White);
            if(Button(reset || confirm?"Cancel":"Not now",41,592,308,55) || Hit(305,160,50,50)||back)
                CloseAdPanel();
        }

        void AdDesk(){
            Card(12,32,366,782);
            ui.Text("Ad Lab",195,87,27,White,true);
            Caption("Offline simulation   ·   No charges",126,Mint);
            DeskRow(176,"Ad breaks   ·   session",ads.SessionInterstitials+" / 4");
            DeskRow(215,"Ad breaks   ·   24 hours",ads.DayInterstitials+" / 10");
            DeskRow(254,"Boost videos   ·   session",ads.SessionBoosts+" / 3");
            DeskRow(293,"All videos   ·   24 hours",ads.DayVideos+" / 8");
            DeskRow(332,"Training wins",ads.TrainingCount+" / 2");
            DeskRow(371,"Break remaining",ads.ActiveWait+" s   ·   "+ads.ActionsNeeded+" actions");
            ui.Box(32,402,326,47,13,Navy);
            ui.Text(adNote??(noFill?"No ad available":ads.Reason),195,425,15,Gold,true);
            if(Button(noFill?"Fill   ·   Off":"Fill   ·   On",33,475,152,50)){noFill=!noFill;adNote=null;}
            if(Button("Video   ·   "+videoDuration+" s",199,475,157,50)){
                videoDuration=videoDuration==15?30:videoDuration==30?6:15;
                adNote="Rewarded video length";
            }
            if(!ads.Removed){
                if(Button("Remove ads   ·   $2.99 demo",33,540,323,53,Mint))OpenAdPanel(AdPanel.Remove);
            }else Caption("Ad breaks and banners removed",565,Mint);
            if(Button("Restore",33,610,152,50))adNote=ads.Restore()?"Demo purchase restored":"No demo purchase yet";
            if(Button("Reset demo",199,610,157,50))OpenAdPanel(AdPanel.Reset);
            if(AdAudience && Button("Reward videos",33,671,323,49))OpenAdPanel(AdPanel.Rewards);
            if(Button("Done",33,734,323,52,AquaUI)||back)CloseAdPanel();
        }


        // The right column counts real offers opened / earned since launch.
        // Previews never change the ledger, remaining quota or pet save.
        void RewardVideos(){
            Card(12,32,366,782);
            ui.Text("Reward videos",195,81,27,White,true);
            Caption("Tap to preview   ·   No rewards or charges",121,Mint);
            DeskRow(162,"This launch","Played / earned");
            for(int i=0;i<slotNames.Length;i++){
                int y=184+i*60;
                ui.Box(29,y,332,53,13,Navy);
                ui.Icon("play",54,y+26,19,noFill?Dim:Gold);
                ui.Text(slotNames[i],78,y+17,16,White,true,TextAnchor.MiddleLeft);
                ui.Text(slotExamples[i],78,y+37,13,Mint,false,TextAnchor.MiddleLeft);
                ui.Text(opened[i]+" / "+earned[i],339,y+26,16,White,true,TextAnchor.MiddleRight);
                if(noFill || !Hit(29,y,332,53))continue;
                previewSlot=(RewardSlot)i;adNote=null;
                if(previewSlot==RewardSlot.Boost)OpenAdPanel(AdPanel.PreviewBoost);
                else{music.Pause();OpenAdPanel(AdPanel.PreviewVideo);}
                return;
            }
            Caption(noFill?"Turn Fill on in Ad Lab to preview":adNote??"Previews do not count",686,Gold);
            if(Button("Back to Ad Lab",33,720,323,55)||back){
                adNote=null;OpenAdPanel(AdPanel.Desk);
            }
        }

        void DeskRow(float y,string key,string value){
            ui.Text(key,35,y,14,Dim,true,TextAnchor.MiddleLeft);
            ui.Text(value,355,y,14,White,true,TextAnchor.MiddleRight);
        }

#endif
        bool MoltVideoButton(int y)=>Button("Watch video ad   ·   −5 min",39,y,312,66,Mint);

        void BoostDialog(){
#if PET_PLAY
            Card(16,147,358,554);
#endif
            bool resume=adPanel==AdPanel.Resume;
            bool preview=adPanel==AdPanel.PreviewBoost;
            bool free=!preview && FreeBoostAvailable;
            BoostToken(new Vector2(195,255),preview?Aid.Shield:(Aid)upgradeKind,40);
            ui.Arc(195,255,64,4,-PI/2,1.5f*PI,Mint);
            ui.Text(preview?BoostName(Aid.Shield):upgradeTitle,195,366,27,White,true);
            Caption(preview?BoostBenefit(Aid.Shield):resume?adNote:upgradeBenefit,409,Mint);
            Caption(preview?"Preview only":resume || free?"This run only":"One video ad   ·   This run only",441);
            if(resume){
                if(Button("Resume",41,515,308,60,Mint)||back)CloseAdPanel();
                return;
            }
            bool both=free && CanOfferReward(RewardSlot.Boost);
            if(Button(free?"Use free charge":"Watch video ad",41,both?477:515,308,60,Mint)){
                if(preview){music.Pause();OpenAdPanel(AdPanel.PreviewVideo);return;}
                if(d.Run?.Id!=upgradeRun){CloseAdPanel();return;}
                if(free && ads.SpendFree(upgradeRun,upgradeKind,upgradePips)){
                    ApplyBoostUpgrade();adNote=upgradeBenefit;OpenAdPanel(AdPanel.Resume);
                }else if(!free && CanOfferReward(RewardSlot.Boost))StartReward(RewardSlot.Boost);
                else CloseAdPanel();
                return;
            }
            if(both && VideoButton("Video ad   ·   Save charge",41,551,308,54)){
                StartReward(RewardSlot.Boost);return;
            }
            if(Button("Keep basic boost",41,both?619:592,308,55)||back){
                if(preview){OpenAdPanel(AdPanel.Rewards);return;}
                ads.Decline(upgradeRun);CloseAdPanel();
            }
        }

        int adSecond=-1;
#if !PET_PLAY
        string adCountdown;
        void AdCreative(){
            bool preview=adPanel==AdPanel.PreviewVideo;
            bool reward=adPanel==AdPanel.Video || preview;
            int duration=reward?videoDuration:5;
            float elapsed=Min(duration,adClock);
            if(adPanel==AdPanel.Video && !videoDone && elapsed>=duration)FinishAdVideo();
            ui.Gradient(-900,-900,2190,2644,0,C(0x272450),C(0x0b1732));
            ui.Box(18,22,97,34,11,Navy);
            ui.Text("DEMO AD",67,39,13,Mint,true);
            ui.Text(preview?"REWARD PREVIEW":reward?"REWARD VIDEO":"AD BREAK",365,39,13,Dim,true,TextAnchor.MiddleRight);
            float t=d.Reduced?0:adClock;
            for(int i=0;i<24;i++){
                float phase=i*2.4f+t*.13f;
                ui.Icon("spark",195+Cos(phase)*166,302+Sin(phase)*159,6+i%4*3,Alpha(White,.35f));
            }
            OrbitBloom(195,300,127,t);
            ui.Text("Orbit Bloom",195,501,40,White,true);
            Caption("Grow your own galaxy",548,Mint);
            ui.Box(36,611,318,7,3,Alpha(White,.18f));
            ui.Box(36,611,318*elapsed/duration,7,3,Mint);
            bool done=elapsed>=duration;
            int left=CeilToInt(duration-elapsed);
            if(!done && left!=adSecond){
                adSecond=left;
                adCountdown=(reward?"Reward in ":"Close in ")+left+" s";
            }
            string result=preview?slotExamples[(int)previewSlot]:videoBenefit;
            if(reward)Caption(result,578,Gold);
            Caption(done?(preview?"Preview complete":reward?(videoEarned?"Reward earned":"No reward applied"):"Break complete"):adCountdown,651);
            if(done || reward){
                if(Button(done?"Close":"Leave without reward",39,710,312,60,done?Mint:default)||back){
                    if(preview){
                        adNote=done?"Preview   ·   "+result:"Preview stopped   ·   No reward";
                        if(d.Sound)music.UnPause();
                        OpenAdPanel(AdPanel.Rewards);
                    }else if(reward)LeaveVideo();
                    else OpenAdPanel(AdPanel.Dismissed);
                }
            }
        }
#endif
    }
}
