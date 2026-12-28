#if PET_PLAY_QA
using UnityEngine;

namespace AlienPet.Abyss
{
    // Only compiled into the local test-unit APK. Explicit emulator fixtures
    // run on a fresh in-memory pet. No save, store receipt or live ad traffic.
    public sealed partial class LifeGame
    {
        static string servicesCase;
        static int testStep,initialDrops;
        static float waitUntil;
        static bool testAdvanced;
        bool StartServicesTest(){
            using var system=new AndroidJavaClass("android.os.Build");
            string hardware=system.GetStatic<string>("HARDWARE");
            if(hardware!="ranchu" && hardware!="goldfish")return false;
            using var player=new AndroidJavaClass("com.unity3d.player.UnityPlayer");
            using var activity=player.GetStatic<AndroidJavaObject>("currentActivity");
            using var intent=activity.Call<AndroidJavaObject>("getIntent");
            servicesCase=intent.Call<string>("getStringExtra","pet_case");
            if(servicesCase=="store"){
                BeginStoreCapture(intent.Call<int>("getIntExtra","store_room",0),
                    intent.Call<int>("getIntExtra","store_stage",2),
                    intent.Call<int>("getIntExtra","store_family",-1));
                return true;
            }
            if(servicesCase is not ("child" or "teen" or "unknown" or "off" or "analytics" or "adsonly" or
                "reward" or "inter" or "banner" or "revoke" or "room" or "arcade" or "winbonus" or "privacy" or
                "energy" or "sleep" or "molt" or "training" or "booster" or "revive")){
                servicesCase=null;
                return false;
            }
            int age=servicesCase switch { "child"=>1,"teen"=>2,"unknown"=>4,_=>3 };
            m=new PetLifeModel();
            PetCampaignTrial.Prepare(m,age);
            ads=new PetAdPolicy(null,d.Seed,true);
            PetLive.StartFixture(d);
            bool events=servicesCase is not ("off" or "adsonly" or "privacy");
            bool adsEnabled=servicesCase is not ("off" or "analytics" or "room" or "arcade" or "privacy");
            PetLive.SaveChoice(d,true,events,adsEnabled);
            TickAdPolicy(0);
            next=Page.Home;
            testStep=0;
            waitUntil=Time.realtimeSinceStartup+2;
            Debug.Log("PET_PLAY_TEST "+servicesCase+" analytics="+PetLive.Measure+" ads="+PetLive.Advertise+" fixture=E"+d.Stage);
            return true;
        }

        // These scenarios stage the offer, then wait for real taps. They
        // cannot simulate a completion or call the reward implementation.
        void OfferFixture(){
            if(!PetLive.Reward)return;
            bool started=true;
            testStep=11;
            initialDrops=d.Drops;
            switch(servicesCase){
                case "energy":
                    d.Need[2]=3;
                    OpenRestChoice();
                    break;
                case "sleep":
                    d.Need[2]=3;
                    started=m.Sleep();
                    Go(Page.Sleep);
                    break;
                case "molt":
                    var g=m.Goal;
                    d.XP=g.XP;d.Wins=g.Fresh;d.Crystals=g.Crystals;d.Drops=g.Drops+50;
                    d.PetDay=m.NextMoltDay;d.CampaignThisStage=true;
                    for(int i=0;i<4;i++)d.Stats[i]=System.Math.Max(g.Min,d.Stats[i]);
                    d.Stats[1]+=System.Math.Max(0L,g.Total-m.Total);
                    started=m.BeginIncubation();
                    Go(Page.Evolve);
                    break;
                case "training":
                    skill=0;lesson=0;agilityGame=-1;arcadeIndex=0;arcadeTier=0;
                    started=m.BeginArcade(skill,0);
                    if(started){
                        StartMetric();
                        started=m.Win(arcadeScore:1);
                        if(started){MetricEnd(true,"complete");Go(Page.Bonus);}
                    }
                    break;
                case "booster":case "revive":
                    skill=1;lesson=11;
                    started=m.Begin(skill,lesson,false);
                    if(started){
                        testStep=10;
                        waitUntil=Time.realtimeSinceStartup+2;
                        OpenLesson();
                    }
                    break;
            }
            if(!started){testStep=-1;Debug.LogError("PET_PLAY_TEST cannot stage "+servicesCase);}
            else Debug.Log("PET_PLAY_TEST fixture "+servicesCase+" page="+page+" energy="+d.Need[2]+
                " drops="+d.Drops+" crystals="+d.Crystals+" xp="+d.XP+" incubation="+m.IncubationLeft);
        }

        void ServicesTestFrame(){
            if(servicesCase==null || testStep<0 || Time.realtimeSinceStartup<waitUntil || adBackground || !Application.isFocused)return;
            if(testStep==10){
                if(!campaign || !Pool || campaign.Owner.Paused || !PetLive.Reward)return;
                testStep=11;
                if(servicesCase=="booster"){
                    OpenBoostOffer((int)Aid.Shield,3,BoostName(Aid.Shield),BoostBenefit(Aid.Shield));
                }else{
                    for(int i=0;i<circuit.Free.Required;i++){
                        circuit.Free.Unpack((byte)(1<<i));
                        if(FindRevivePad()>=0)break;
                    }
                    EndDive(3);
                    if(revivePad<0)Debug.LogError("PET_PLAY_TEST no safe landing");
                }
                Debug.Log("PET_PLAY_TEST offer "+servicesCase+" panel="+adPanel+" pad="+revivePad);
                return;
            }
            if(testStep==11){
                if(!videoDone || PetLive.Showing || adPanel==AdPanel.Video)return;
                Debug.Log("PET_PLAY_TEST checked "+servicesCase+" reward="+videoEarned+" videos="+ads.DayVideos+
                    " breaks="+ads.DayInterstitials+" page="+page+" energy="+d.Need[2]+" asleep="+d.Sleeping+
                    " drops="+d.Drops+" crystals="+d.Crystals+" xp="+d.XP+" skips="+d.MoltSkips+
                    " incubation="+m.IncubationLeft+" revived="+d.Run?.Revived+" shields="+shields+" extra="+sparePlates);
                testStep=-1;
                return;
            }
            if(testStep==0){
                if(servicesCase is "energy" or "sleep" or "molt" or "training" or "booster" or "revive"){
                    OfferFixture();return;
                }
                if(servicesCase=="privacy"){
                    testStep=-1;Go(Page.Settings);PrivacyPanel(false);return;
                }
                if(servicesCase=="room"){
                    testStep=-1;skill=1;lesson=3;
                    if(m.Begin(skill,lesson,false))OpenLesson();
                    else Debug.LogError("PET_PLAY_TEST failed room entry");
                    return;
                }
                if(servicesCase=="arcade"){
                    testStep=-1;skill=0;lesson=0;agilityGame=-1;
                    if(m.BeginArcade(0,0))OpenGame();
                    else Debug.LogError("PET_PLAY_TEST failed mini entry");
                    return;
                }
                if(servicesCase is "child" or "teen" or "unknown" or "off" or "analytics"){
                    testStep=-1;
                    skill=1;lesson=3;
                    if(!m.Begin(1,3,false)){Debug.LogError("PET_PLAY_TEST failed level fixture");return;}
                    StartMetric();
                    PetLive.Metrics.Tick(2.5f,true);
                    MetricEnd(false,"laser");
                    MetricRetry();
                    StartMetric();
                    PetLive.Metrics.Tick(5f/2,true);
                    if(m.Win())MetricEnd(true,"complete");
                    CollectCampaign(d.Run);
                    Debug.Log("PET_PLAY_TEST result analytics="+PetLive.Measure+" audience="+AdAudience+
                        " eligible="+ShowBanner+" watch="+CanOfferReward(RewardSlot.Campaign)+" pending="+(pendingAd!=null));
                    return;
                }
                if(PetLive.Height<=0 && servicesCase is "adsonly" or "revoke" or "banner")return;
                if(servicesCase=="banner" || servicesCase=="adsonly"){
                    testStep=-1;Debug.Log("PET_PLAY_TEST banner active pixels="+PetLive.Height);return;
                }
                if(servicesCase=="revoke"){
                    PetLive.SaveChoice(d,true,false,false);
                    TickAdPolicy(0);
                    MetricCare("should_not_log");
                    Debug.Log("PET_PLAY_TEST revoked ads="+PetLive.Advertise+" analytics="+PetLive.Measure+" banner="+PetLive.Height);
                    testStep=-1;return;
                }
                if(servicesCase=="reward"){
                    if(!PetLive.Reward)return;
                    if(!m.ClaimGift()){Debug.LogError("PET_PLAY_TEST missing gift");testStep=-1;return;}
                    OpenAdPanel(AdPanel.Gift);
                }else{
                    if(servicesCase=="inter"?!PetLive.Inter:!PetLive.Reward)return;
                    skill=1;lesson=3;
                    if(!m.Begin(1,3,false)){Debug.LogError("PET_PLAY_TEST missing ticket");testStep=-1;return;}
                    StartMetric();
                    d.Run.Lights=7;
                    if(m.Win())MetricEnd(true,"complete");
                    CollectCampaign(d.Run);
                }
                initialDrops=d.Drops;
                testStep=1;waitUntil=Time.realtimeSinceStartup+2.5f;
                Debug.Log("PET_PLAY_TEST ready "+servicesCase+" drops="+initialDrops+" pending="+(pendingAd!=null));
                return;
            }
            if(testStep==1){
                testStep=2;waitUntil=Time.realtimeSinceStartup+1;
                if(servicesCase=="inter")LeaveReceipt(()=>{testAdvanced=true;Go(Page.Home);});
                else StartReward(servicesCase=="reward"?RewardSlot.Gift:RewardSlot.Campaign);
                return;
            }
            if(PetLive.Showing || adPanel is AdPanel.Interstitial or AdPanel.Video)return;
            Debug.Log("PET_PLAY_TEST result "+servicesCase+" delta="+(d.Drops-initialDrops)+
                " reward="+videoEarned+" videos="+ads.DayVideos+" breaks="+ads.DayInterstitials+
                " advanced="+testAdvanced+" pending="+(pendingAd!=null)+" page="+page);
            testStep=-1;
        }
    }
}
#endif
