#if UNITY_STANDALONE
using UnityEngine;
using System.Collections;

namespace AlienPet.Abyss
{
    public sealed partial class LifeGame
    {
        int adFrames;
        void AdProof(){
            p=default;back=false;
            try{
                Check(++adFrames<3200,"Ad lab timed out "+adPanel);
                if(Application.isBatchMode)Application.targetFrameRate=-1;
                script??=qa.EndsWith("placements-ads")?CheckPlacements():qa.EndsWith("studio-ads")?CheckStudio():qa.EndsWith("entry-ads")?CheckAdEntry():CheckAdJourney();
                if(!script.MoveNext()){Application.Quit(0);return;}
                if(script.Current is PetTouch touch)p=touch;
            }catch(System.Exception e){
                Debug.LogError("PET_AD_FAIL "+e);
                Application.Quit(1);
            }
        }

        IEnumerator CheckAdEntry(){
            for(int i=0;i<6;i++)yield return null;
            Check(page==Page.Age && !ShowBanner,"separate age screen");
            yield return Press(195,504);yield return Release(195,504);
            yield return null;yield return null;
            Check(adPanel==AdPanel.Entry,"choose a demo");
            Shot("entry");yield return null;
            yield return Press(195,481);yield return Release(195,481);
            yield return null;yield return null;
            Check(d.Stage==4 && page==Page.Home && m.Ready && m.Error==null,"seeded pet");
            string folder=System.IO.Path.Combine(qa,"sandbox");
            var reopened=new PetLifeModel(folder,()=>fake);
            Check(reopened.Error==null && reopened.Ready && reopened.Data.Age==3,"E4 reopen");
            for(int i=0;i<PetLifeModel.CampaignLength;i++)
                Check(m.Unlocked(1,i) && reopened.Unlocked(1,i),"demo room "+(i+1));
            Shot("home");yield return null;
            Check(!ads.Removed && ShowBanner,"banner on");
            noFill=true;
            Check(!ShowBanner && !CanWatchMolt,"no fill");noFill=false;
            foreach(int code in new[]{0,1,2,4}){
                d.Age=code;yield return null;
                Check(!ShowBanner && !AdAudience && !CanWatchBoost && !CanWatchMolt,"protected audience");
                OpenAdPanel(AdPanel.Rewards);yield return null;
                Check(adPanel==AdPanel.None,"no video preview for protected profiles");
            }
            Debug.Log("PET_AD_ENTRY_PASS local E4, "+PetLifeModel.CampaignLength+" rooms, protected ages, no fill");
        }

        IEnumerator CheckAdJourney(){
            for(int i=0;i<12;i++)yield return null;
            Check(d.Age==3 && AdAudience && d.Stage==4 && m.Ready && ShowBanner,"eligible demo E4");
            Shot("home");yield return null;
            Go(Page.Settings);yield return null;
            Shot("settings");yield return null;
            yield return Press(275,510);yield return Release(275,510);
            Check(adPanel==AdPanel.Rewards && FreeBoostAvailable && !d.Incubating,"preview from settings");
            yield return null;Shot("rewards");yield return null;
            yield return Press(312,210);yield return Release(312,210);
            Check(adPanel==AdPanel.PreviewBoost,"preview shield");
            while(adClock<5.1f)yield return null;
            Check(adPanel==AdPanel.PreviewBoost,"preview needs opt-in");
            yield return Press(195,545);yield return Release(195,545);
            Check(adPanel==AdPanel.PreviewVideo && previewSlot==RewardSlot.Boost,"preview playback");
            while(adClock<videoDuration+.1f)yield return null;
            Shot("preview");yield return null;
            yield return Press(195,740);yield return Release(195,740);yield return null;
            Check(adPanel==AdPanel.Rewards,"preview returns to reward options");
            yield return Press(195,630);yield return Release(195,630);yield return null;
            Check(adPanel==AdPanel.PreviewVideo && previewSlot==RewardSlot.Molt,"preview incubator");
            yield return Press(195,740);yield return Release(195,740);yield return null;
            Check(adPanel==AdPanel.Rewards && ads.DayVideos==0 && ads.SessionBoosts==0 &&
                ads.ActiveWait==0 && FreeBoostAvailable && !d.Incubating && d.Run==null && d.MoltSkips==0,
                "preview changed limits or pet");
            noFill=true;
            yield return Press(195,630);yield return Release(195,630);yield return null;
            Check(adPanel==AdPanel.Rewards,"preview respects no fill");
            noFill=false;
            yield return Press(195,740);yield return Release(195,740);yield return null;
            Check(adPanel==AdPanel.Desk,"return to ad lab");
            yield return Press(195,754);yield return Release(195,754);yield return null;
            yield return Press(108,510);yield return Release(108,510);
            Check(adPanel==AdPanel.Desk,"dashboard");
            yield return null;Shot("desk");yield return null;
            yield return Press(195,740);yield return null;
            Go(Page.Home);yield return null;
            CampaignMap();yield return null;
            Shot("map");yield return null;
            for(int i=1;i<=NextChapter.Length;i++){
                yield return Press(333,48);yield return Release(333,48);yield return null;
                int start=i*RoomsPerChapter%PetLifeModel.CampaignLength;
                Check(chapterStart==start && featuredRoom==start && heroObjective==Actions[1][start],"chapter "+(start+1));
                if(start==FluxStart){
                    Check(CampaignTitle(start)=="Moon Bounce" && CampaignTitle(start+9)=="Supernova","Flux Lab titles");
                    Shot("flux-map");yield return null;
                }
            }
            for(int i=0;i<4;i++){
                lesson=i;skill=1;
                Check(m.Begin(1,i) && m.Win(),"paid campaign receipt");
                Go(Page.Bonus);yield return null;
                Check(page==Page.Win && (i<3?pendingAd==null:pendingAd!=null),"campaign slot "+i);
                for(int j=0;j<45;j++)yield return null;
                if(i==3){Shot("receipt");yield return null;yield return null;}
                yield return Press(195,778);yield return Release(195,778);
                if(i<3)Check(page==Page.Map && adPanel==AdPanel.None,"protected room");
            }
            while(adClock<1)yield return null;
            Check(adPanel==AdPanel.Interstitial && ads.SessionInterstitials==1,"interstitial on receipt exit");
            Shot("interstitial");
            while(adClock<5.1f)yield return null;
            yield return Press(195,740);yield return Release(195,740);
            for(int i=0;i<5;i++)yield return null;
            Check(adPanel==AdPanel.Remove,"invitation after dismissal");
            Shot("remove");yield return null;
            yield return Press(195,621);yield return Release(195,621);
            Check(adPanel==AdPanel.None && page==Page.Map && !ads.Removed,"continue after decline");
            for(int i=0;i<2;i++){
                skill=i==0?0:1;lesson=0;agilityGame=-1;arcadeIndex=skill;arcadeTier=0;
                if(i==0){
                    OpenGame();
                    for(int j=0;j<4;j++)TickAdPolicy(1);
                    Check(ads.ActiveWait==90,"pre-start cannot advance ad break");
                }
                Check(m.BeginArcade(skill,0),"training ticket");
                if(i==0){
                    PauseArcade();
                    for(int j=0;j<4;j++)TickAdPolicy(1);
                    Check(ads.ActiveWait==90,"paused mini game cannot advance ad break");
                    arcadePaused=false;
                    // The QA player can be behind another test window. Drive
                    // both focus states explicitly while simulating elapsed time.
                    bool background=adBackground;
                    adBackground=true;
                    TickAdPolicy(1);
                    Check(ads.ActiveWait==90,"background must not count as gameplay");
                    adBackground=false;
                    for(int j=0;j<90;j++)TickAdPolicy(1);
                    adBackground=background;
                    Check(ads.ActiveWait==0,"active mini game advances ad break");
                    PickArcade();
                }
                Check(m.Win(arcadeScore:1),"training win");
                ads.Action();Go(Page.Bonus);yield return null;
                for(int j=0;j<65 && page==Page.Bonus;j++)yield return Press(195,681,j==0);
                yield return Release(195,681);
                Check(page==Page.Win && ads.TrainingCount==1-i,"training credit");
                yield return Press(90,784);yield return Release(90,784);
                Check(i==0?adPanel==AdPanel.None:adPanel==AdPanel.Interstitial,"2 mini games");
            }
            while(adClock<5.1f)yield return null;
            yield return Press(195,740);yield return Release(195,740);
            for(int j=0;j<6;j++)yield return null;
            Check(page==Page.Train && adPanel==AdPanel.None,"no duplicate invite");
            Shot("training");yield return null;
            Go(Page.Settings);OpenAdPanel(AdPanel.Remove);
            yield return null;yield return null;
            yield return Press(195,545);yield return Release(195,545);
            Check(!ads.Removed && adPanel==AdPanel.Confirm,"confirm payment");
            yield return null;Shot("purchase");yield return null;
            yield return Press(195,545);yield return Release(195,545);
            Go(Page.Home);yield return null;
            Check(!ShowBanner && ads.Removed && ads.Restore(),"ad-free");
            Shot("after-purchase");yield return null;
            for(int i=0;i<4;i++)d.Need[i]=100;
            Check(m.Ready && m.BeginIncubation(),"prepare E5");
            Go(Page.Evolve);yield return null;
            Check(d.Incubating && d.Stage==4 && m.IncubationLeft==360 && CanWatchMolt,"incubation");
            Shot("egg");yield return null;
            yield return Press(195,692);yield return Release(195,692);yield return null;
            Check(adPanel==AdPanel.Video && !videoDone,"molt ad");
            yield return Press(195,740);yield return Release(195,740);
            Check(d.MoltSkips==0 && adPanel==AdPanel.None,"unearned");
            yield return Press(195,692);yield return Release(195,692);
            while(!videoDone)yield return null;
            Check(videoEarned && d.MoltSkips==1 && m.IncubationLeft==60,"reward 300s");
            Shot("earned");yield return null;
            yield return Press(195,740);yield return Release(195,740);
            fake+=60;m.Tick();yield return null;
            Shot("hatch");yield return null;
            yield return Press(195,692);yield return Release(195,692);
            Check(page==Page.Reveal && d.Stage==5,"hatch once");
            Debug.Log("PET_AD_PASS C1–4, training pair, optional purchase, earned vs skip, E4–5");
        }
    }
}
#endif
