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
                script??=qa.EndsWith("growth-ads")?CheckGrowthJourney():
                    qa.EndsWith("placements-ads")?CheckPlacements():qa.EndsWith("studio-ads")?CheckStudio():qa.EndsWith("entry-ads")?CheckAdEntry():CheckAdJourney();
                if(!script.MoveNext()){Application.Quit(0);return;}
                if(script.Current is PetTouch touch)p=touch;
            }catch(System.Exception e){
                Debug.LogError("PET_AD_FAIL "+e);
                Application.Quit(1);
            }
        }

        // Use the same offline egg, release buttons and chamber scene as a
        // protected profile. No ads, purchases or live saves are involved.
        IEnumerator CheckGrowthJourney(){
            if(campaign){
                Check(page==Page.Slime && lesson==6 && d.Stage==2 && m.Unlocked(1,6) && d.Run==null,"room 7 entry");
                for(int i=0;i<30;i++)yield return null;
                Shot("room-07");yield return null;
                Debug.Log("PET_GROWTH_UI_PASS seventh win, XP receipt, E2 incubation, Room 07");
                yield break;
            }
            m=new PetLifeModel(null,()=>fake,"0123456789abcdef0123456789abcdef");
            d.Age=4;
            ads=new PetAdPolicy(null,d.Seed);
            Check(m.StartGlassStory(),"opening");
            for(int i=0;i<3;i++)Check(m.CompleteGlassRoom(i),"room "+i);
            Check(m.NoticeHunger() && m.Feed(0),"first meal");
            for(int s=0;s<3;s++)for(int j=0;j<(s==2?2:3);j++)Check(m.Wash(s,j),"bath");
            Check(m.Play(0) && m.Evolve(),"first form");
            for(int i=0;i<6;i++){
                if(i==0 || i==1 || i==3){
                    int room=m.NextCampaign;
                    Check(m.Begin(1,room) && m.Win() && m.Reward(),"campaign win "+room);
                }
                Check(m.BeginArcade(i%4,0) && m.Win() && m.Reward(),"practice "+i);
            }
            Check(m.Feed(0) && m.Sleep(),"recover");
            fake+=m.Remaining;m.Tick();
            Check(d.PetDay==2 && d.TrainingWins==6 && !m.Ready && m.FirstDrillsLeft==1 && !m.Unlocked(1,6),"seventh win needed");
            CampaignMap();yield return null;
            yield return Press(195,211);yield return Release(195,211);
            Check(page==Page.Evolve && moltWinGoal=="One more win!","room 7 names the outstanding win");
            Shot("last-win-needed");yield return null;
            yield return Press(195,718);yield return Release(195,718);
            Check(page==Page.Train && !AdAudience,"free training path");
            yield return Press(100,286);yield return Release(100,286);
            Check(page==Page.GamePath && skill==0,"Smash Lab");
            yield return Press(195,282);yield return Release(195,282);
            Check(page==Page.Arcade && lesson==0,"first tier");
            // The standalone player can lose focus while a second build opens.
            // Exercise the real pause/continue controls without granting a win.
            int resumes=0;
            for(int f=0;f<1800 && page==Page.Arcade;f++){
                if(arcadePaused){
                    Check(++resumes<=3,"repeated focus loss");
                    Debug.Log("PET_GROWTH_RESUME arcade");
                    yield return Press(190,544);yield return Release(190,544);
                    Check(!arcadePaused,"resume last drill");
                }else yield return arcade.Demo(dt);
            }
            Check(page==Page.Bonus && d.Run!=null && d.Run.Won,"seventh win");
            long xp=d.XP;
            for(int i=0;i<46 && page==Page.Bonus;i++)yield return Press(195,690,i==0);
            yield return Release(195,690);
            Check(page==Page.Win && d.XP==xp+2 && trainingReceipt=="+2 XP" && m.Ready,"receipt unlocks E2");
            for(int i=0;i<36;i++)yield return null;
            Shot("paid-drill");yield return null;
            yield return Press(195,717);yield return Release(195,717);
            Check(page==Page.Evolve && m.Ready && !m.Unlocked(1,6),"evolution before room 7");
            Shot("ready");yield return null;
            for(int i=0;i<34;i++)yield return Press(195,718,i==0);
            yield return Release(195,718);
            Check(d.Incubating && m.IncubationLeft==30 && !CanWatchMolt,"incubate without video");
            fake+=30;m.Tick();yield return null;
            Check(m.IncubationLeft==0 && d.Stage==1,"hatch on tap only");
            yield return Press(195,692);yield return Release(195,692);
            Check(page==Page.Reveal && d.Stage==2 && d.XP==xp+2 && m.Unlocked(1,6),"E2 unlocks room 7");
            while(clock<RevealDone+.2f)yield return null;
            Shot("e2");yield return null;
            yield return Press(195,750);
            Check(false,"enter room 7 from reveal");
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
                if(start==TempoStart){
                    Check(CampaignTitle(start)=="Turnstile" && CampaignTitle(start+9)=="Midnight Run","Tempo Lab titles");
                    Shot("tempo-map");yield return null;
                }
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
