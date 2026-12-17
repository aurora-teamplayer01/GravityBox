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
        public static readonly int[] Rooms={1,5,6,13,4,11,18};
        enum Page { Age,Hatch,Home,Settings,Kitchen,Bath,Sleep,Sun,Toys,Shop,Purchase,Wake,
            Train,Map,Exercise,Slime,Pause,Bonus,Win,Evolve,Reveal,Album,Dye,Rest,Understand,Portrait,Records }
        static PetLifeModel m;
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
                if(qa!=null)InitProof();
#if UNITY_IOS && PET_EVOLUTION_LAB
                else StartAtlas();
#else
                else if(LaunchTrainingLab()){
                    m=PetLifeModel.TrainingLab();
                    next=Page.Train;
                    int available=0;
                    for(int s=0;s<4;s++)for(int i=0;i<10;i++)
                        if(m.CanTrain && m.Unlocked(s,i))available++;
                    Debug.Log($"PET_TRAINING_LAB lessons={available} temporary={m.PracticeOnly} clears={d.Lessons}");
                }
#if UNITY_STANDALONE_OSX
                else if(Array.IndexOf(Environment.GetCommandLineArgs(),"-pet-evolution-preview")>=0){
                    StartAtlas();
                }
                else if(Array.IndexOf(Environment.GetCommandLineArgs(),"-pet-grown-preview")>=0){
                    m=LifeAtlasSamples.Grown();
                    Debug.Log("PET_PREVIEW E9 Home, temporary household");
                }
                else if(Array.IndexOf(Environment.GetCommandLineArgs(),"-pet-care-preview")>=0){
                    m=new PetLifeModel();
                    d.Age=4;d.Intro=true;d.XP=2500;d.Drops=500;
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
            }
            m.Tick();ui=new PetUI();
            voice=gameObject.AddComponent<AudioSource>();
            music=gameObject.AddComponent<AudioSource>();music.loop=true;music.volume=.075f;
            if(!FindAnyObjectByType<AudioListener>())gameObject.AddComponent<AudioListener>();
            if(d.Sound&&qa==null)PlayMusic();
            cloud=new Cloud(campaign){Center=Vector3.up};
            pet=new HybridSkin(cloud,transform,skin,fins,true);
            if(campaign){
                campaign.AutoAdvance=false;
                campaign.Owner.View.cullingMask|=1<<GameSkin.LiquidLayer;
                COgheSlimeControl.ReservedTop=0;
                foreach(var r in campaign.Matter.GetComponentsInChildren<Renderer>(true))r.forceRenderingOff=true;
                var hud=campaign.Owner.View.transform.Find("Slime HUD (camera space)");
                if(hud)foreach(var r in hud.GetComponentsInChildren<Renderer>(true))r.forceRenderingOff=true;
                if(glassShader){
                    glass=new GlassHouse(campaign,glassShader);
                    circuit=campaign.Owner.Apparatus.GetComponentInChildren<GlassCircuit>();
                    if(circuit)circuitArt=new GlassCircuitArt(campaign,circuit,glassShader);
                    guide=new GlassGuide(campaign);
                }
                original=d.Run?.Original??false;
                if(PriorClears>0)trail=new StarTrail(lesson,PriorClears,d.Run?.Lights??0);
                Go(Page.Slime);
            }else{
                world=new PetWorld(transform,habitat);
                tongue=new TasteRibbon(pet.Root,tasteShader);
                if(d.Guided){
                    ResumeGlassStory();
                }else if(d.Run!=null){
                    skill=d.Run.Skill;lesson=d.Run.Lesson;
                    if(d.Run.Won)Go(Page.Bonus);
                    else OpenLesson();
                }else{
                    Go(next??(d.Age==0?Page.Age:!d.Intro?Page.Hatch:d.Sleeping?Page.Sleep:d.Recovery==3?Page.Rest:Page.Home));
                    if(page==Page.Home)Sound("creature_hi");
                }
                next=null;
            }
            active=true;
        }
        void Go(Page target){
            if(page==Page.Bath)pet?.Polish(0,0,0);
            if(page==Page.Portrait && target!=page)ClosePortrait();
            orbitDrag=false;
            ResetAct();page=target; if(target==Page.Bonus&&d.Run!=null)bonus=d.Run.Bonus; clock=0; p=default;back=false;drag=-1;travel=0;tilt=0;petTurn=0;
            until=0;hold=0;ResetCare();
            if(page==Page.Album)album=d.Stage;
            if(page==Page.Hatch)BeginSignal();
        }
        void Travel(int index,Page destination){
            if(loading)return;
            loading=true;next=destination;
            m.Save();
            SceneManager.LoadScene(index);
        }
        void OnApplicationPause(bool paused){
            if(!active)return;
            if(paused){CancelInput();m.Save();}
            else m.Tick();
        }
        void OnApplicationFocus(bool focus){if(active&&!focus){CancelInput();m.Save();}}
        void CancelInput(){
            orbitDrag=false;
            drag=-1;hold=0;exercise?.Cancel();if(page==Page.Toys&&span==0&&toy!=0)ClearToys();
            if(campaign)campaign.CancelPointer();
        }
        void OnApplicationQuit(){if(active)m.Save();}
        void OnDestroy(){active=false;ClosePortrait();signal?.Dispose();circuitArt?.Dispose();glass?.Dispose();incubator?.Dispose();tongue?.Dispose();pet?.Dispose();basin?.Dispose();world?.Dispose();ui?.Dispose();}
        AudioClip Clip(string s){
            if(!clips.TryGetValue(s,out var clip))clips[s]=clip=Resources.Load<AudioClip>("COgheAudio/"+s);
            return clip;
        }
        void PlayMusic(){music.clip=Clip("music_lab_loop");if(music.clip)music.Play();}
        void Sound(string s,float volume=.6f){
#if UNITY_STANDALONE
            if(qa!=null&&!filmDone&&(qa.EndsWith("reel") || (qa.EndsWith("relay-reel-slime") && lesson==2)))Debug.Log($"ACT_CUE {(ContactFilm?contactFrames:sampleIndex)} {s} {volume:F2}");
#endif
            if(!d.Sound||qa!=null)return;
            var c=Clip(s);if(c)voice.PlayOneShot(c,volume);
        }
        void Say(string s,string clip="creature_happy",bool good=true){
            message=s;until=time+2.2f;Sound(clip);
            React(good?Act.Joy:Act.No);
        }
        void LateUpdate(){
            if(!active||loading)return;
            ui.Begin();dt=qa!=null?Time.deltaTime:Min(.08f,Time.unscaledDeltaTime);time+=dt;clock+=dt;petTurn=0;
            tick-=dt;if(tick<=0){m.Tick();tick=1;}
            p=ui.Input();if(ui.Interrupted)CancelInput();back=Keyboard.current?.escapeKey.wasPressedThisFrame==true;
            if(campaign && d.Opening!=4)glass?.Follow(ui,dt,d.Reduced,page==Page.Pause);
            if(qa!=null){Drive();if(loading)return;}
            if(p.Down){firstX=p.X;firstY=p.Y;travel=0;}
            if(p.Held)travel+=Sqrt(p.DX*p.DX+p.DY*p.DY);
            OrbitInput();

            room=0;px=195;py=516;turn=0;factor=stretch=1;visible=true;
            int xp=d.XP;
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
                case Page.Map:Map();break;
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
            if(xp<d.XP && page!=Page.Win){message=(time<until?message+"   ":"")+"+"+(d.XP-xp)+" XP";until=time+1.9f;}
            if(!loading)Paint();
            if(!loading)OrbitDial();
            if(p.Up)drag=-1;
            if(page==Page.Album&&drag<0&&p.Held&&p.Y>121&&p.Y<520)
                tilt=Clamp(tilt+p.DX*.006f,-1,1);
            if(ResumeVisible&&Button("Resume lesson",106,111,178,46,Mint)){
                returnToLesson=false;OpenLesson();
            }
            if(!takingPhoto && (time<until||!string.IsNullOrEmpty(m.Error))){
                ui.Plate(15,113,360,42,20,Rim,Navy);
                ui.Text(!string.IsNullOrEmpty(m.Error)?"Save issue. Check available storage.":message,195,134,14,Gold,true);
            }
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
            pet.Dye=ViewedTint();
            if(campaign){
                float step=page==Page.Pause?0:dt;
                cloud.Read(step,true);
                SlimeFace();
                pet.Paint(stage,lifeTime,step,dna);
                if(page==Page.Slime && finishAt==0 && !campaign.Owner.Completed && !campaign.Owner.Lost)
                    if(d.Opening!=4)guide?.Draw(ui,pet.Liquid,d.Reduced,!SeekingPad && (trail==null||trail.Complete),!d.Guided && !SeekingPad);
                circuitArt?.Draw(ui,step,d.Reduced,page==Page.Slime&&d.Opening!=4);
                if(circuit && indicated!=circuit.Pressed){
                    if(circuit.Pressed>indicated)Sound(circuit.ExitUnlocked?"mbox_7":"mbox_4",.56f);
                    indicated=circuit.Pressed;
                }
                return;
            }
            float deck=page==Page.Exercise?621:page==Page.Train?376:page==Page.Reveal?RevealDeck:page==Page.Evolve&&d.Stage<9?331:page==Page.Bonus?401:
                page==Page.Win?450:page==Page.Toys?473:page==Page.Album?463:page==Page.Portrait?portraitEdge:516;
            room=page switch{
                Page.Train or Page.Records or Page.Map or Page.Exercise or Page.Win or Page.Bonus or Page.Pause=>6,
                Page.Evolve or Page.Reveal or Page.Dye or Page.Album or Page.Portrait=>7,
                Page.Sleep or Page.Wake=>3,
                _=>room
            };
            world.Draw(room,d.Reduced?time*.2f:time,tilt,beam,Foam(),d.Sleeping,deck,Cocoon,OrbitRoom);
            DrawBasin();
            signal?.Frame(clock);
            pet.Root.gameObject.SetActive(visible);
            if(Performing)incubator??=new Incubator(transform,shellShader);
            incubator?.Draw(Performing?clock:0,album/9f,eggGlow);
            if(!visible)return;
            if(page==Page.Portrait && pairedPhoto)PaintEarlier();
            AnimatePet(dna);
#if UNITY_STANDALONE
            // Retain the exact E9 floor contact for the atlas reference plate.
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
        bool Hit(float x,float y,float w,float h){
            if(!p.Down||!p.In(x,y,w,h))return false;
            p.Down=false;Sound("ui_tap",.32f);return true;
        }
        void Card(float x,float y,float w,float h,float r=20)=>ui.Plate(x,y,w,h,r,Rim,Panel);
        bool Button(string label,float x,float y,float w,float h,Color tint=default){
            bool selected=tint.a>0;
            ui.Plate(x,y,w,h,Min(h*.44f,22),selected?Alpha(White,.8f):Rim,selected?tint:Panel);
            ui.Text(label,x+w*.5f,y+h*.5f,w<110?14:16,selected?Navy:White,true);
            return Hit(x,y,w,h);
        }
        bool Round(string icon,float x,float y,Color c=default){
            Card(x-23,y-23,46,46,23);ui.Icon(icon,x,y,22,c.a>0?c:White);
            return Hit(x-23,y-23,46,46);
        }
        void Caption(string s,float y,Color c=default){
            if((page==Page.Kitchen||page==Page.Bath||page==Page.Sun||page==Page.Sleep||page==Page.Rest||page==Page.Hatch)&&y>=175&&y<=198)
                ui.Box(23,y-21,344,42,21,Alpha(Navy,.78f));
            ui.Text(s,195,y,15,c.a>0?c:Dim,true);
        }
        void Title(string s,float y=48)=>ui.Text(s,195,y,25,White,true);
        void Meter(float x,float y,float w,float f,Color c,float h=7){
            ui.Box(x,y,w,h,h*.5f,C(0x304454));
            if(f>0)ui.Box(x,y,Max(h,w*Clamp01(f)),h,h*.5f,c);
        }
        void Wallet(float y=96){
            ui.Icon("drop",117,y,18,Mint);ui.Text(d.Drops.ToString(),145,y,16,White,true);
            ui.Icon("crystal",222,y,18,Lilac);ui.Text(d.Crystals.ToString(),250,y,16,White,true);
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
            visible=false;ui.Shade(.64f);
            LabSeal();
            Title("COghe Lab",211);
            Caption("Choose your age group",277,White);
            for(int i=0;i<4;i++)if(Button(AgeChoices[i],42,327+i*75,306,58)){
                d.Age=i+1;
                if(m.Save()){Go(Page.Hatch);Sound("creature_pop");}
                return;
            }
            ui.Icon("shield",195,681,25,Mint);
            Caption("Saved only on this device",718);
            Caption("Offline play  ·  No ads or tracking",748,Mint);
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
            if(Round("book",284,56,Lilac)){Go(Page.Album);return;}
            if(Round("settings",346,56)){Go(Page.Settings);return;}
            if(Hit(19,21,222,72)){Go(Page.Rest);return;}
            int aim=Thought();
            HomeInvitation(aim);
            if(page!=Page.Home)return;
            Monitor();
            if(page!=Page.Home)return;
            LabAction(19,"care","Care",Mint,Page.Rest);
            LabAction(140,"train","Train",Gold,Page.Train);
            LabAction(261,"evolve",d.Stage==9?"E9":"Evolve",Lilac,Page.Evolve);
            if(d.Recovery==0 && Round("heart",344,189,Peach)){guess=aim;wrong=0;Go(Page.Understand);return;}
            if(page!=Page.Home)return;
            // Test the last visible pose before advancing the walk. Only an
            // actual touch stops COghe; turning the lens preserves the gait.
            TouchPet();
            RoamDeck();
        }
        void Settings(){
            ui.Shade();if(Top("Settings"))return;
            Title("This COghe lives here",221);Caption("Your progress is saved on this device.",263);
            if(Button("Sound    "+(d.Sound?"On":"Off"),36,335,318,58)){
                d.Sound=!d.Sound;m.Save();if(d.Sound)PlayMusic();else{voice.Stop();music.Stop();}
            }
            if(Button("Reduced motion    "+(d.Reduced?"On":"Off"),36,412,318,58)){d.Reduced=!d.Reduced;m.Save();}
            Caption("Age group  ·  "+AgeChoices[d.Age-1],565);
            Caption("No ads, accounts or analytics",601,Mint);
            if(Button("Back home",62,702,266,58,Mint))Go(Page.Home);
        }
    }
}
