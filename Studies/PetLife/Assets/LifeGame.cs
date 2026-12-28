using System;
using System.Collections.Generic;
using GravityBox.Venom;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using static AlienPet.Abyss.PetUI;
using static UnityEngine.Mathf;

namespace AlienPet.Abyss
{
    [DefaultExecutionOrder(500)]
    public sealed partial class LifeGame : MonoBehaviour
    {
        public Shader skin,fins,habitat;
        public Shader tasteShader,shellShader,glassShader;
        GlassHouse glass;
        GlassCircuit circuit;
        GlassCircuitArt circuitArt;
        bool SeekingPad=>circuit && !circuit.ExitUnlocked;
        int indicated;
        GlassGuide guide;
        Incubator incubator;
        TasteRibbon tongue;
        public VenomCampaign campaign;
        public static readonly int[] Rooms=new int[PetLifeModel.CampaignLength]{1,5,6,13,4,11,18,16,17,20,111,112,113,114,115,116,117,118,119,120,121,122,123,124,125,126,127,128,129,130,131,132,133,134,135,136,137,138,139,140,141,142,143,144,145,146,147,148,149,150};
        enum Page { Age,Hatch,Home,Settings,Kitchen,Bath,Sleep,Sun,Toys,Shop,Purchase,Wake,
            Train,Map,Exercise,Slime,Pause,Bonus,Win,Evolve,Reveal,Album,Dye,Rest,Understand,Portrait,Records,Arcade,GamePath,Agility }
        static PetLifeModel m;
#if PET_CAMPAIGN_LAB || UNITY_STANDALONE_OSX
        static bool realProfile;
        static bool CampaignTrial {
            get {
#if PET_CAMPAIGN_LAB
                return true;
#else
                return Array.IndexOf(Environment.GetCommandLineArgs(),"-pet-campaign-preview")>=0;
#endif
            }
        }
        static bool PreviewPet;
        static PetLifeModel previewPet;
        void SwapCampaignPet(){
            if(loading || !m.Save())return;
            realProfile=!realProfile;
            active=false;loading=true;
            PreviewPet=!realProfile;
            m=realProfile?new PetLifeModel(Application.persistentDataPath):previewPet;
            next=null;
            SceneManager.LoadScene(0);
        }
#endif
        PetState d=>m.Data;
        static Page? next;
        Page page;
        static int lesson,skill;
        int album;
        PetUI ui;
        PetTouch p;
        HybridSkin pet;
        Cloud cloud;
        PetWorld world;
        float dt,clock,time,tick,tilt,px,py,factor,stretch,turn,beam,petTurn;
        int room,drag=-1;
        float travel,firstX,firstY;
        bool visible,loading,active,back;
        string message;
        float until;
        AudioSource voice,music;
        readonly Dictionary<string,AudioClip> clips=new();
        static readonly Color Panel=C(0x112b40,.97f),Rim=C(0xc7f4ff,.43f),Peach=C(0xff9c82);
        static readonly Color[] tones={C(0xffac85),Mint,Lilac,Gold};
        static readonly string[] needs={"Food","Clean","Energy","Joy"},symbols={"apple","bubble","bolt","heart"};
        static readonly string[] skills={"Strength","Agility","Creativity","Endurance"},marks={"power","arrow","draw","shield"};
        static readonly string[] AgeChoices={"Under 13","13 to 17","18 or older","Prefer not to say"};
        static string qa;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Boot(){
            VenomCampaignSave.PersistenceEnabled=false;
            QualitySettings.vSyncCount=0;Application.targetFrameRate=60;
#if UNITY_STANDALONE
            qa=Environment.GetEnvironmentVariable("PET_QA");
#endif
            InitAdLab();
            AbyssBudget.Init(true,false);
        }
        static bool LaunchTrainingLab(){
#if UNITY_IOS && PET_TRAINING_LAB
            return true;
#elif UNITY_STANDALONE_OSX
            return Array.IndexOf(Environment.GetCommandLineArgs(),"-pet-training-preview")>=0;
#else
            return false;
#endif
        }
        void Start(){
            if(m==null){
#if PET_PLAY
                StartPlayProfile();
#else
                if(AdLab)StartAdLab();
                else if(qa!=null)InitProof();
#if UNITY_IOS && PET_EVOLUTION_LAB
                else StartAtlas();
#elif UNITY_IOS && PET_MINI_LAB
                else {
                    m=PetLifeModel.MiniGameLab();
                    next=Page.Train;
                    Debug.Log("PET_MINI_LAB 36 challenges + 21 lessons, temporary profile");
                }
#else
#if PET_CAMPAIGN_LAB || UNITY_STANDALONE_OSX
                else if(CampaignTrial && !realProfile){
                    PreviewPet=true;
                    m=previewPet??(previewPet=PetCampaignTrial.Preview());
                    next=Page.Home;
                    Debug.Log("COGHE_CAMPAIGN_READY "+PetLifeModel.CampaignLength+" rooms, 5 Agility games, separate E4 session");
                }
#endif
                else if(LaunchArcade()){
                    m=new PetLifeModel();
                    next=Page.Arcade;
                    Debug.Log("COGHE_ARCADE_READY four games, session profile");
                }
                else if(LaunchTrainingLab()){
                    m=PetLifeModel.TrainingLab();
                    next=Page.Train;
                    int available=0;
                    for(int s=0;s<4;s++)for(int i=0;i<Actions[s].Length;i++)
                        if(m.CanTrain && m.Unlocked(s,i))available++;
                    Debug.Log($"PET_TRAINING_LAB lessons={available} temporary={m.PracticeOnly} clears={d.Lessons}");
                }
#if UNITY_STANDALONE_OSX
                else if(Array.IndexOf(Environment.GetCommandLineArgs(),"-pet-mobile-preview")>=0){
                    m=MobilePreview();
                    next=Page.Home;
                    Debug.Log("PET_PREVIEW E2 Mobile UI, temporary household");
                }
                else if(Array.IndexOf(Environment.GetCommandLineArgs(),"-pet-mini-lab")>=0){
                    m=PetLifeModel.MiniGameLab();
                    next=Page.Train;
                    Debug.Log("PET_MINI_LAB 36 challenges + 21 lessons, temporary profile");
                }
                else if(Array.IndexOf(Environment.GetCommandLineArgs(),"-pet-mini-preview")>=0){
                    m=MiniPreview();
                    next=Page.Train;
                    Debug.Log("PET_PREVIEW E1 Mini games, temporary household");
                }
                else if(Array.IndexOf(Environment.GetCommandLineArgs(),"-pet-evolution-preview")>=0){
                    StartAtlas();
                }
                else if(Array.IndexOf(Environment.GetCommandLineArgs(),"-pet-grown-preview")>=0){
                    m=LifeAtlasSamples.Grown();
                    Debug.Log("PET_PREVIEW E10 Home, temporary household");
                }
                else if(Array.IndexOf(Environment.GetCommandLineArgs(),"-pet-day-preview")>=0){
                    m=new PetLifeModel();
                    StartDayPreview();
                    next=Page.Sleep;
                    Debug.Log("PET_PREVIEW Day 1, Level 1, temporary sleep lab");
                }
                else if(Array.IndexOf(Environment.GetCommandLineArgs(),"-pet-ink-preview")>=0){
                    m=new PetLifeModel();
                    d.Age=4;d.Intro=true;m.Save();
                    next=Page.Dye;inkFromHome=true;
                    Debug.Log("PET_PREVIEW Ink lab, temporary E0");
                }
                else if(Array.IndexOf(Environment.GetCommandLineArgs(),"-pet-care-preview")>=0){
                    m=new PetLifeModel();
                    d.Age=4;d.Intro=true;d.XP=PetLifeModel.FloorXP(64);d.Drops=500;
                    d.Need[0]=21;d.Need[1]=32;d.Need[3]=73;
                    for(int i=0;i<d.Toys.Length;i++)d.Toys[i]=1;
                    Debug.Log("PET_PREVIEW Care lab, temporary session");
                }
                else if(Array.IndexOf(Environment.GetCommandLineArgs(),"-pet-preview")>=0){
                    m=new PetLifeModel();
                    Debug.Log("PET_PREVIEW Fresh E0, temporary session");
                }
#endif
                else m=new PetLifeModel(Application.persistentDataPath);
#endif
#endif
            }
            m.Tick();ui=new PetUI();
            voice=gameObject.AddComponent<AudioSource>();
            music=gameObject.AddComponent<AudioSource>();music.loop=true;music.volume=.075f;
            var listener=FindAnyObjectByType<AudioListener>();
            if(!listener){
                var ears=new GameObject("Pet listener");
                ears.transform.SetParent(transform,false);
                listener=ears.AddComponent<AudioListener>();
            }
            listener.enabled=true;
#if UNITY_STANDALONE
            CheckTrainingMix(listener);
#endif
            if(d.Sound&&!SilentReplay)PlayMusic();
            cloud=new Cloud(campaign){Center=Vector3.up};
            pet=new HybridSkin(cloud,transform,skin,fins,true);
            if(campaign){
                campaign.AutoAdvance=false;
                campaign.Owner.View.cullingMask|=1<<GameSkin.LiquidLayer;
                COgheSlimeControl.ReservedTop=0;
                foreach(var r in campaign.Matter.GetComponentsInChildren<Renderer>(true))r.forceRenderingOff=true;
                var hud=campaign.Owner.View.transform.Find("Slime HUD (camera space)");
                if(hud)foreach(var r in hud.GetComponentsInChildren<Renderer>(true))r.forceRenderingOff=true;
                circuit=campaign.Owner.Apparatus.GetComponentInChildren<GlassCircuit>();
                if(circuit && circuit.Tank){
                    circuit.Tank.Tune(d.Stats[0],d.Stats[3],d.Stats[2]);
                    if(circuit.Free)m.PrepareFreeChamber();
                    if(d.Run?.AirStop>0)circuit.ResumeAirStop(campaign,d.Run.AirStop);
                }
                if(glassShader){
                    glass=new GlassHouse(campaign,glassShader);
                    if(circuit)circuitArt=new GlassCircuitArt(campaign,circuit,glassShader);
                    guide=new GlassGuide(campaign);
                }
                original=d.Run?.Original??(lesson==m.CampaignFallback);
                if(d.Opening!=4){
                    Vector2[] landings=null;
                    if(circuit && circuit.Tank){
                        // Replay stars belong at the stop of each moving platform.
                        landings=new Vector2[circuit.Points.Length];
                        for(int i=0;i<landings.Length;i++){
                            landings[i]=circuit.Tank.Landing(circuit,i);
#if UNITY_STANDALONE
                            if(qa!=null && (qa.EndsWith("-route-slime") || qa.EndsWith("campaign-slime"))){
                                var n=circuit.Normals[i];
                                Debug.Log(FormattableString.Invariant($"ROOM_PAD {Rooms[lesson]} {i} {landings[i].x:R} {landings[i].y:R} {n.x:R} {n.y:R}"));
                            }
#endif
                        }
                    }
                    trail=new StarTrail(lesson,PriorClears,d.Run?.Lights??0,landings,circuit?.Normals);
                    if(circuit && circuit.Free)FreeStars();
                    else if(lesson>=20)FoundryStars(landings);
                }
                PrepareTrainingAudio();
                Go(Page.Slime);
                StartReef();
            }else{
                world=new PetWorld(transform,habitat);
                if(StudioAudience && d.Stage>=2)world.PrepareStudio();
                tongue=new TasteRibbon(pet.Root,tasteShader);
                if(d.Incubating || d.HatchReveal)Go(Page.Evolve);
                else if(d.Guided){
                    ResumeGlassStory();
                }else if(d.Run!=null){
                    skill=d.Run.Skill;lesson=d.Run.Lesson;agilityGame=d.Run.AgilityGame;
                    if(d.Run.Won)Go(Page.Bonus);
                    else if(d.Run.Arcade)OpenGame();
                    else OpenLesson();
                }else{
                    Go(next??(d.Age==0?Page.Age:!d.Intro?Page.Hatch:d.Sleeping?Page.Sleep:d.Recovery==3?Page.Rest:Page.Home));
                    if(page==Page.Home)Sound("creature_hi");
                    if(page==Page.Arcade)StartArcadeSound();
                }
                next=null;
            }
            active=true;
        }
        void Go(Page target){
            if(target==Page.Home && (d.Incubating || d.HatchReveal))target=Page.Evolve;
            showMoltDetails=false;
            if(target==Page.Pause||page==Page.Exercise)QuietTraining();
            if(page==Page.Bath)pet?.Polish(0,0,0);
            if(page==Page.Portrait && target!=page)ClosePortrait();
            orbitDrag=false;
            ResetAct();page=target; if(target==Page.Bonus&&d.Run!=null)bonus=d.Run.Bonus; clock=0; p=default;back=false;drag=-1;travel=0;tilt=0;petTurn=0;
            until=0;hold=0;careHelped=false;ResetCare();
            if(page==Page.Album)album=d.Stage;
            if(page==Page.Dye)BeginInking();
            if(page==Page.GamePath)PrepareGamePath();
            if(page==Page.Map && skill==1){chapterStart=MapStart();PrepareCampaign();}
            if(page==Page.Hatch)BeginSignal();
        }
        // Control, simulation and UI are updated in different phases.
        // A suspension or scene change may occur after landing and before
        // the normal end-of-frame save reads the newly activated seal.
        void SaveTransition(){
            if(FreePickups && campaign && d.Run?.Lesson==lesson && d.Run.Campaign && page==Page.Slime)
                StageFieldSave();
            m.Save();
        }
        void Travel(int index,Page destination){
            if(loading)return;
#if PET_PLAY
            PetLive.Banner(false,-1,"");
#endif
            loading=true;next=destination;
            SaveTransition();
            SceneManager.LoadScene(index);
        }
        void OnApplicationPause(bool paused){
            adBackground=paused;
            if(!active)return;
            if(paused){CancelInput();QuietTraining();SaveTransition();ads?.Flush();}
            else {m.Tick();ResumeGlassInput();}
        }
        void OnApplicationFocus(bool focus){adBackground=!focus;if(active&&!focus){CancelInput();QuietTraining();SaveTransition();ads?.Flush();}else if(active)ResumeGlassInput();}
        void CancelInput(){
            CancelRecallHold();ForgetBoostSweep();
            ui?.ResetPointer();
            orbitDrag=false;
            drag=-1;hold=0;exercise?.Cancel();PauseArcade();if(page==Page.Toys&&span==0&&toy!=0)ClearToys();
            if(campaign)campaign.CancelPointer();
        }
        void OnApplicationQuit(){if(active){MetricExit("quit");m.Save();ads?.Flush();}}
        void OnDestroy(){EndAdOverlay();active=false;ClosePortrait();signal?.Dispose();circuitArt?.Dispose();glass?.Dispose();incubator?.Dispose();tongue?.Dispose();pet?.Dispose();basin?.Dispose();world?.Dispose();ui?.Dispose();}
        AudioClip Clip(string s){
            if(!clips.TryGetValue(s,out var clip))clips[s]=clip=Resources.Load<AudioClip>("COgheAudio/"+s);
            return clip;
        }
        bool SilentReplay {
            get {
#if UNITY_STANDALONE
                return qa!=null && !listenProof;
#else
                return false;
#endif
            }
        }
        void PlayMusic(){music.clip=Clip("music_lab_loop");if(music.clip)music.Play();}
        // Keep a rapid series of taps from stacking identical transients.
        string priorCue;
        float priorCueAt=-1, lastVoiceAt=-1;
        void Sound(string s,float volume=.6f){
#if UNITY_STANDALONE
            if(qa!=null&&!filmDone&&(qa.EndsWith("reel") || (qa.EndsWith("relay-reel-slime") && lesson==2)))Debug.Log($"ACT_CUE {(ContactFilm?contactFrames:sampleIndex)} {s} {volume:F2}");
#endif
            if(!d.Sound||SilentReplay || (s==priorCue && time-priorCueAt<.075f))return;
            var c=Clip(s);
            if(!c)return;
            priorCue=s;priorCueAt=time;
            float trim=time-lastVoiceAt<.095f?.55f:.9f;
            voice.PlayOneShot(c,Min(.72f,volume)*trim);
            lastVoiceAt=time;
        }
        void Say(string s,string clip="creature_happy",bool good=true){
            message=s;until=time+2.2f;Sound(clip);
            React(good?Act.Joy:Act.No);
        }
        void LateUpdate(){
            if(!active||loading)return;
#if PET_PLAY
            int height=PlayDock();
            ui.Begin(height>0,height);
            TickMetrics();
#if PET_PLAY_QA
            ServicesTestFrame();
            if(loading)return;
#endif
#else
            bool dock=ShowBanner;
            ui.Begin(dock);
#endif
            dt=qa==null?Min(.08f,Time.unscaledDeltaTime):(DiveLost||Recalling)?1f/Max(1,Time.captureFramerate):Time.deltaTime;petTurn=0;
            tick-=dt;if(tick<=0){m.Tick();tick=1;}
            p=ui.Input();if(ui.Interrupted)CancelInput();back=Keyboard.current?.escapeKey.wasPressedThisFrame==true;
            if(Offers && RunAdFrame())return;
#if PET_PLAY_QA
            if(servicesCase=="store"){
                StoreGesture();
                if(loading)return;
            }
#endif
            time+=dt;clock+=dt;
            if(campaign && page==Page.Slime)StepRecall(dt);
            if(campaign && d.Opening!=4)glass?.Follow(ui,dt,d.Reduced,page==Page.Pause,
                (DiveLost||Recalling)?campaign.Slime.Centre()+floatOffset:(Vector3?)null,circuit);
            if(qa!=null && !AdLab){Drive();if(loading)return;}
            if(p.Down){firstX=p.X;firstY=p.Y;travel=0;}
            if(p.Held)travel+=Sqrt(p.DX*p.DX+p.DY*p.DY);
            OrbitInput();

            room=0;px=195;py=516;turn=0;factor=stretch=1;visible=true;
            long xp=d.XP;
            if(page is Page.Home or Page.Train or Page.Map or Page.Evolve or Page.Agility or Page.GamePath
                or Page.Dye or Page.Settings or Page.Album or Page.Rest or Page.Understand or Page.Records
                or Page.Kitchen or Page.Bath or Page.Sun or Page.Sleep or Page.Toys or Page.Shop)LabLight();
            switch(page){
                case Page.Age:Age();break;
                case Page.Hatch:Hatch();break;
                case Page.Home:Home();break;
                case Page.Settings:Settings();break;
                case Page.Kitchen:Kitchen();break;
                case Page.Bath:Bath();break;
                case Page.Sleep:Sleep();break;
                case Page.Sun:Sun();break;
                case Page.Toys:ToysAndNext();break;
                case Page.Shop:Shop();break;
                case Page.Purchase:Purchase();break;
                case Page.Wake:Wake();break;
                case Page.Train:Train();break;
                case Page.Records:Records();break;
                case Page.Arcade:ArcadeRoom();break;
                case Page.GamePath:GamePath();break;
                case Page.Map:if(skill==1)Journey();else Map();break;
                case Page.Agility:AgilityMenu();break;
                case Page.Exercise:Exercise();break;
                case Page.Slime:Slime();break;
                case Page.Pause:Pause();break;
                case Page.Bonus:Bonus();break;
                case Page.Win:Win();break;
                case Page.Evolve:Evolution();break;
                case Page.Reveal:Reveal();break;
                case Page.Album:Album();break;
                case Page.Portrait:
#if UNITY_STANDALONE || (UNITY_IOS && PET_EVOLUTION_LAB)
                    if(atlas!=null){Atlas();break;}
#endif
                    Portrait();break;
                case Page.Dye:Dye();break;
                case Page.Understand:Understand();break;
                case Page.Rest:Rest();break;
            }
            if(xp<d.XP && page!=Page.Win && !openingWon){message=(time<until?message+"   ":"")+"+"+(d.XP-xp)+" XP";until=time+1.9f;}
#if UNITY_STANDALONE
            // Death owns a modal Retry button. The headless replay still needs its input path.
            if(qa!=null && Application.isBatchMode && !DiveLost && (qa.EndsWith("controls-slime")||qa.EndsWith("wander-slime")||
                ((qa.EndsWith("-route-slime") || qa.EndsWith("campaign-slime"))&&page==Page.Slime))){ui.End();return;}
#endif
            if(!loading)Paint();
            if(!loading && InStudio && studioSet==2 && tideKiss)KissBubble();
            if(!loading && DiveLost && page==Page.Slime)DivePopup();
            if(!loading)OrbitDial();
#if UNITY_STANDALONE
            if(qa!=null&&page==Page.Arcade)arcadePeak=Mathf.Max(arcadePeak,ui.VertexMark);
#endif
            if(p.Up)drag=-1;
            if(page==Page.Album&&drag<0&&p.Held&&p.Y>121&&p.Y<520)
                tilt=Clamp(tilt+p.DX*.006f,-1,1);
            if(ResumeVisible&&Button(!resumeGame&&skill==1?"Resume room":"Resume lesson",106,111,178,46,Mint)){
                returnToLesson=false;
                if(resumeGame)OpenGame();else OpenLesson();
            }
            if(!takingPhoto && (time<until||!string.IsNullOrEmpty(m.Error))){
                float bannerY=page==Page.Home?115:113;
                ui.Plate(15,bannerY,360,42,20,Rim,Navy);
                ui.Text(!string.IsNullOrEmpty(m.Error)?"Save issue. Check available storage.":message,195,bannerY+21,14,Gold,true);
            }
            if(!loading){
                for(int i=0;i<4;i++)if(m.PendingGain[i]>0)careHelped=true;
                DrawCareGain();
            }
            ClickRing();
#if PET_PLAY
            if(loading || !ShowBanner)PetLive.Banner(false,-1,"");
            if(page==Page.Win && pendingAd!=null && InterAvailable && adPanel==AdPanel.None)
                ui.Text("Short ad after this screen",195,829,13,Mint,true);
#else
            if(dock && !loading && adPanel==AdPanel.None)DrawAdBanner();
#endif
            ui.End();
#if UNITY_STANDALONE
            if(qa!=null && qa.EndsWith("relay-reel-slime") && page==Page.Slime && lesson==2 && !loading){
                if(relayTick++%2==0)ScreenCapture.CaptureScreenshot(System.IO.Path.Combine(qa,$"take-{sampleIndex++:D5}.png"));
            }else if(ContactFilm)RecordContact();
            else if(qa!=null&&IsActingTest)RecordActing();
#endif
        }
        void Paint(){
            bool relaxed=!campaign||(!campaign.Slime.Flying&&!campaign.Slime.Pulling);
            AbyssBudget.Observe(Time.unscaledDeltaTime,relaxed);
            Lineage dna=ViewedForm();
            int stage=dna.Stage;
            var mix=ViewedInk();
            pet.Dye=pet.InkTint(mix,ViewedTint());
            if(campaign){
                float step=page==Page.Pause?0:dt;
                cloud.Read(step,true);
                if(Recalling)PoseRecall();
                GlassSounds();
                SlimeFace();
                if(DiveLost)PoseDiveLoss();
                pet.Paint(stage,lifeTime,step,dna);
                pet.ApplyInk(mix);
                if(page==Page.Slime && !DiveLost && !Recalling && finishAt==0 && !campaign.Owner.Completed && !campaign.Owner.Lost)
                    if(d.Opening!=4 && !GlassLanding)guide?.Draw(ui,pet.Liquid,d.Reduced,!SeekingPad && !(circuit && circuit.Free),!d.Guided && !SeekingPad && !(circuit && circuit.Free));
                if(!openingWon && page==Page.Slime){
                    circuitArt?.Draw(ui,step,d.Reduced,d.Opening!=4 && !DiveLost && !Recalling,trail);
                    if(d.Opening!=4 && !campaign.Owner.Completed && !campaign.Owner.Lost){
                        DrawReef();
                        if(!DiveLost && !GlassLanding)DrawBoost();
                        if(!DiveLost && !GlassLanding)DrawStars();
                        DrawLaserBurst();
                        if(holdingFreeMap && p.Held && !DiveLost && !Recalling && circuit && circuit.Free)
                            DrawFreeMap(true);
                        if(!DiveLost && !GlassLanding && checkpointOn)DrawRecall();
                    }
                }
                if(circuit && indicated!=circuit.Pressed){
                    if(circuit.Pressed>indicated)TrainingSound(circuit.ExitUnlocked?"mbox_7":"mbox_4",.56f);
                    indicated=circuit.Pressed;
                }
                return;
            }
            float deck=page==Page.Arcade?(arcade==null?293:ArcadeSummary?345:750):page==Page.Exercise?621:page==Page.Train?376:page==Page.Reveal?RevealDeck:page==Page.Evolve&&d.Stage<PetLifeModel.MaxStage?(FirstSteps?331:302):page==Page.Bonus?401:
                page==Page.Win?450:(page==Page.Toys||page==Page.Shop)?473:page==Page.Dye?InkDeck:page==Page.Album?463:page==Page.Portrait?portraitEdge:516;
            room=page switch{
                Page.Arcade or Page.Agility or Page.GamePath or Page.Train or Page.Records or Page.Map or Page.Exercise or Page.Win or Page.Bonus or Page.Pause=>6,
                Page.Evolve or Page.Reveal or Page.Dye or Page.Album or Page.Portrait=>7,
                Page.Sleep or Page.Wake=>3,
                _=>room
            };
            FrameWetDeck(dna,ref deck);
            world.Draw(room,d.Reduced?time*.2f:time,tilt,beam,Foam(),d.Sleeping,deck,Cocoon,OrbitRoom,page==Page.Arcade&&arcade!=null&&!ArcadeSummary,ui.Content);
            DrawBasin();
            signal?.Frame(clock);
            pet.Root.gameObject.SetActive(visible);
            if(Performing)incubator??=new Incubator(transform,shellShader);
            incubator?.Draw(Performing?clock:0,album/(float)PetLifeModel.MaxStage,eggGlow);
            if(!visible)return;
            if(page==Page.Portrait && pairedPhoto)PaintEarlier();
            if(InStudio && frozenStudio){
                pet.Root.localRotation=Quaternion.AngleAxis(DeltaAngle(heldAngle,poseAngle),Vector3.up)*heldRotation;
                world.WetShadow(pet);
                return;
            }
            AnimatePet(dna);
            pet.ApplyInk(mix);
            if(d.Parasites>0 && InCareRoom)DrawHitchhikers();
#if UNITY_STANDALONE
            // Retain the exact E10 floor contact for the atlas reference plate.
            if(atlas?.Empty==true)pet.Root.gameObject.SetActive(false);
#endif
            if(page==Page.Bath)DrawWash();
        }
        void Stars(float x,float y,float a,Color c){
            if(d.Reduced)return;
            for(int j=0;j<11;j++){
                float q=j*2.4f,r=75+100*a;
                ui.Icon(j%3==0?"heart":"star",x+Cos(q)*r,y+Sin(q)*r-a*45,7+9*Sin(a*PI),Alpha(c,1-a));
            }
        }
        float clickedAt=-10,clickX,clickY;
        bool Hit(float x,float y,float w,float h){
            if(!p.Down||!p.In(x,y,w,h))return false;
            clickedAt=time;clickX=p.X;clickY=p.Y;
            p.Down=false;Sound("ui_tap",.32f);return true;
        }
        void ClickRing(){
            float t=(time-clickedAt)/.2f;
            if(d.Reduced||t<0||t>=1||takingPhoto||page==Page.Slime)return;
            ui.Arc(clickX,clickY,10+19*t,3-t*2,0,PI*2,Alpha(White,.68f*(1-t)));
            ui.Glow(clickX,clickY,30,Alpha(Mint,.32f*(1-t)));
        }
        void Card(float x,float y,float w,float h,float r=20)=>ui.Station(x,y,w,h,Min(r,20));
        bool Button(string label,float x,float y,float w,float h,Color tint=default){
            if((label=="Evolve" || label.StartsWith("Evolve to E",StringComparison.Ordinal)) && m.Ready){
                EvolutionSeal(label,x,y,w,h);
                return Hit(x,y,w,h);
            }
            bool primary=tint.a>0 && tint!=IvoryUI && tint!=Dim && tint!=White;
            float lip=p.Held && p.In(x,y,w,h) && drag<0 && !d.Reduced?2:0;
            ui.Station(x,y+lip,w,h-lip,Min(h*.38f,18),primary);
            float font=Min(w<110?15:18,(w-14)/Max(1,label.Length*.565f));
            ui.Text(label,x+w*.5f,y+h*.5f+lip,font,primary?InkUI:LabelUI,true);
            return Hit(x,y,w,h);
        }
        bool Round(string icon,float x,float y,Color c=default){
            ui.Station(x-24,y-24,48,48,16);
            ui.Icon(icon,x,y,icon=="back"?29:25,icon=="note"&&d.Sound?SignalUI:LabelUI);
            return Hit(x-24,y-24,48,48);
        }
        void Caption(string s,float y,Color c=default){
            if((page==Page.Kitchen||page==Page.Bath||page==Page.Sun||page==Page.Sleep||page==Page.Rest||page==Page.Hatch)&&y>=175&&y<=198)
                ui.Box(23,y-21,344,42,21,Alpha(Navy,.78f));
            ui.Text(s,195,y,15,c.a>0?c:Dim,true);
        }
        void Title(string s,float y=48){
            ui.Text(s,195,y,s.Length>15?22:28,LabelUI,true);
        }
        void Meter(float x,float y,float w,float f,Color c,float h=7){
            ui.Box(x,y,w,h,h*.5f,C(0x304454));
            if(f>0)ui.Box(x,y,Max(h,w*Clamp01(f)),h,h*.5f,c);
        }
        void Wallet(float y=96){
            ui.Box(78,y-18,234,36,17,DeckUI);
            ui.Badge("drop",117,y,23);ui.Text(d.Drops.ToString(),145,y,16,White,true);
            ui.Badge("crystal",222,y,23);ui.Text(d.Crystals.ToString(),250,y,16,White,true);
        }
        bool Top(string text,Page parent=Page.Home){
            Title(text);
            if(d.Guided){
                OpeningSound();
                return false;
            }
            if(Round("back",39,48)||back){Go(parent);return true;}
            return false;
        }
        void Age(){
            visible=false;ui.Shade(.38f);
            Card(22,158,346,619,38);
            LabSeal();
            Title("COghe Lab",211);
            Caption("Choose your age group",277,White);
            for(int i=0;i<4;i++)if(Button(AgeChoices[i],42,327+i*75,306,58,IvoryUI)){
                d.Age=i+1;
                if(m.Save()){
#if PET_PLAY
                    if(d.Age==3)PrivacyPanel(true);else Go(Page.Hatch);
#else
                    if(AdLab && d.Age==3)OpenAdPanel(AdPanel.Entry);else Go(Page.Hatch);
#endif
                    Sound("creature_pop");
                }
                return;
            }
#if PET_PLAY
            ui.Icon("shield",195,642,25,Mint);
            Caption("Saved only on this device",673);
            if(Button("Privacy policy",97,700,196,48))Application.OpenURL(PolicyUrl);
#else
            ui.Icon("shield",195,681,25,Mint);
            Caption("Saved only on this device",718);
            Caption(AdLab?"Offline demo   ·   No tracking":"Offline play  ·  No ads or tracking",748,Mint);
#endif
        }
        void Hatch(){
            if(signal!=null && clock>=TransferTime){
                EndSignal();
                enteringTube=true;
                clock-=ReleaseTime;
            }
            if(signal!=null){
                if(!SignalFrame())return;
            }else{
                if(overture && clock>=1.82f && !music.isPlaying && d.Sound)music.UnPause();
                if(!FirstContact())return;
            }
            if(overture){overture.Stop();music.UnPause();}
            if(d.Intro)Go(Page.Home);
            else BeginGlassStory();
        }
        void Home(){
            if(d.Sleeping){Go(Page.Sleep);return;}
            IdentityPlate();
            if(!d.Guided && Round("palette",226,56)){inkFromHome=true;Go(Page.Dye);return;}
            if(Round("book",284,56,Lilac)){Go(Page.Album);return;}
            if(Round("settings",346,56)){Go(Page.Settings);return;}
            if(Hit(10,15,183,78)){Go(Page.Rest);return;}
            int aim=Thought();
            HomeInvitation(aim);
            if(page!=Page.Home)return;
            ToolShelf(aim);
            if(page!=Page.Home)return;
            if(LabActions() || DailyGiftButton())return;
            if(d.Recovery==0 && Round("bond",348,225)){guess=aim;wrong=0;Go(Page.Understand);return;}
            // Test the last visible pose before advancing the walk. Only an
            // actual touch stops COghe; turning the lens preserves the gait.
            TouchPet();
            RoamDeck();
        }
        bool SettingSwitch(string label,float y,bool active){
            ui.Box(36,y,318,58,16,BaseUI);
            ui.Text(label,51,y+29,17,LabelUI,true,TextAnchor.MiddleLeft);
            ui.Text(active?"On":"Off",276,y+29,16,active?SignalUI:SubUI,true,TextAnchor.MiddleRight);
            ui.Box(287,y+14,53,30,15,active?SignalUI:EdgeUI);
            ui.Dot(active?325:302,y+29,11,active?DeckUI:LabelUI);
            return Hit(36,y,318,58);
        }
        void Settings(){
            visible=false;ui.Shade(.45f);if(Top("Settings"))return;
            Card(18,171,354,476,29);
#if PET_CAMPAIGN_LAB || UNITY_STANDALONE_OSX
            if(CampaignTrial){
                if(Button(PreviewPet?"Return to my pet":TrialRoomLabel,36,489,318,54,Mint)){
                    SwapCampaignPet();return;
                }
            }
            if(PreviewPet){
                Title("Campaign trial",221);Caption("Temporary pet   ·   Resets on quit",263);
            }else
#endif
            {Title("This COghe lives here",221);Caption("Your progress is saved on this device.",263);}
            if(SettingSwitch("Sound",335,d.Sound)){
                d.Sound=!d.Sound;m.Save();if(d.Sound)PlayMusic();else{voice.Stop();music.Stop();QuietTraining();}
            }
            if(SettingSwitch("Reduced motion",412,d.Reduced)){d.Reduced=!d.Reduced;m.Save();}
            Caption("Age group  ·  "+AgeChoices[d.Age-1],565);
#if PET_PLAY
            if(Button("Privacy",36,489,318,54,Mint))PrivacyPanel(false);
            Caption(d.Age==3?"Change your choices at any time":"Ads and analytics are off",601,Mint);
#else
            if(AdLab && ads.Adult){
                if(Button("Ad Lab",36,489,AdAudience?144:318,54,Mint))OpenAdPanel(AdPanel.Desk);
                if(AdAudience && Button("Reward videos",190,489,164,54,Mint))OpenAdPanel(AdPanel.Rewards);
                Caption("Mock ads only   ·   No real purchases",601,Mint);
            }else Caption("No ads, accounts or analytics",601,Mint);
#endif
            if(Button("Back home",62,702,266,58,Mint))Go(Page.Home);
        }
    }
}
