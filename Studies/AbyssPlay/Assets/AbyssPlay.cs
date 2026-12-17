using System;
using System.IO;
using GravityBox.Venom;
using UnityEngine;
using UnityEngine.InputSystem;

namespace AlienPet.Abyss
{
    [DefaultExecutionOrder(500)]
    public sealed class AbyssPlay:MonoBehaviour
    {
        public VenomCampaign game;
        public Shader shell,liquid,fins,dots,plate;
        static SpecimenSet study;
        static string portraits;
        public static bool InLab {get;private set;}
        SpecimenLens lens;
        EvolutionLab lab;
        AbyssTiming timing;
        static string panelTest;
        static int stage=3,frame;
        static bool useLiquid=true,scan,details=true,hybrid;
        public static float LiquidWeight { get; private set; }
        public static bool Confined { get; private set; }
        HybridSkin pet;
        HybridPreview preview;
        GameSkin a,b;
        CompareBar bar;
        RoomHud hud;
        Cloud cloud;
        Nodes overlay;
        Observation monitor;
        string qa;
        bool movie;
        int baseMask;
        bool RoomCovered=>InLab && !AbyssBudget.Baseline;
        bool swapTest;
        int ticks,swaps,changed;
        Vector3[] probe;
        float clock;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Init(){
            VenomCampaignSave.PersistenceEnabled=false;
            bool evolution=Application.productName=="Abyss Evolution";
            portraits=evolution?Environment.GetEnvironmentVariable("ABYSS_PORTRAITS"):null;
            hybrid=evolution || Application.productName=="Abyss Shift";
            var automated=!string.IsNullOrEmpty(portraits)||!string.IsNullOrEmpty(Environment.GetEnvironmentVariable("ABYSS_PLAY_QA"));
            panelTest=evolution?Environment.GetEnvironmentVariable("ABYSS_LAB_PROOF"):null;
            AbyssBudget.Init(evolution,automated);
            study=evolution?new SpecimenSet(automated||AbyssBudget.Testing||!string.IsNullOrEmpty(panelTest)):null;
            InLab=COgheSlimeControl.Inspecting=evolution && !automated;
            useLiquid=Environment.GetEnvironmentVariable("ABYSS_PLAY_STYLE")!="A";
            scan=Environment.GetEnvironmentVariable("ABYSS_PLAY_XRAY")=="1";
            details=!AbyssBudget.Mobile && Environment.GetEnvironmentVariable("ABYSS_PLAY_SINGLE")!="1";
            if(int.TryParse(Environment.GetEnvironmentVariable("ABYSS_PLAY_STAGE"),out var s)&&(s==0||s==9))stage=s;
            if(study!=null)stage=study.Stage;
            Reserve();
        }
        static void Reserve()=>COgheSlimeControl.ReservedTop=hybrid ? HybridPreview.Reserved(details) :
            CompareBar.Height+(details?Observation.Height:0);
        void Start(){
            game.AutoAdvance=false;
            QualitySettings.vSyncCount=0;Application.targetFrameRate=60;
            qa=Environment.GetEnvironmentVariable("ABYSS_PLAY_QA");
            movie=Environment.GetEnvironmentVariable("ABYSS_PLAY_MOVIE")=="1";
            if(!string.IsNullOrEmpty(qa)){
                Directory.CreateDirectory(qa);
                probe=new Vector3[64];
                swapTest=Environment.GetEnvironmentVariable("ABYSS_PLAY_SWAP")=="1";
            }
            var normal=game.Matter.GetComponent<VenomSurface>();
            if(normal)normal.enabled=false;
            foreach(var r in game.Matter.GetComponentsInChildren<Renderer>(true))r.forceRenderingOff=true;
            baseMask=game.Owner.View.cullingMask&~((1<<GameSkin.ShellLayer)|(1<<GameSkin.LiquidLayer));
            hud=new RoomHud(game);
            cloud=new Cloud(game);
            LiquidWeight=0;Confined=false;
            if(hybrid){
                preview=new HybridPreview(transform,Select,study!=null);
                pet=new HybridSkin(cloud,transform,liquid,fins,study!=null);
            }else{
                bar=new CompareBar(Select);
                monitor=new Observation(transform);
                a=new GameSkin(cloud,transform,shell,fins,false);
                b=new GameSkin(cloud,transform,liquid,fins,true);
            }
            if(study!=null){
                bool audit=!string.IsNullOrEmpty(portraits);
                baseMask&=~(1<<SpecimenLens.PlateLayer);
                lens=new SpecimenLens(transform,plate,audit?
                    (Environment.GetEnvironmentVariable("ABYSS_POPULATION") is "1" or "peers"?96:400):AbyssBudget.PortraitPixels);
                if(audit)StartCoroutine(EvolutionProof.Run(portraits,pet,lens,cloud));
                else{
                    lab=new EvolutionLab(study,lens,ToggleLab);
                    lab.Open(InLab);
                    if(!string.IsNullOrEmpty(panelTest))StartCoroutine(PanelProof());
                }
                Debug.Log($"ABYSS_LINEAGE course={study.Course} care={study.Care} stage={stage} family={study.Pet.Family} index={study.Number}");
            }
            overlay=new Nodes(transform,dots);
            Show();
            if(AbyssBudget.Testing && lab!=null){
                Screen.sleepTimeout=SleepTimeout.NeverSleep;
                timing=new AbyssTiming(study,lab,ToggleLab,game);
            }
            Debug.Log($"ABYSS_COMPARE {game.Definition.Id} E{stage} style={(hybrid?"Shift":useLiquid?"B":"A")} n={game.Matter.Bodies.Length} fixed={Time.fixedDeltaTime}");
            PlayProof.Start(game,Capture);
        }
        void ToggleLab(){
            if(lab==null||game.Slime.Pulling||game.Slime.Flying)return;
            game.CancelPointer();
            InLab=COgheSlimeControl.Inspecting=!InLab;
            lab.Open(InLab);
            Show();
        }
        System.Collections.IEnumerator PanelProof(){
            Directory.CreateDirectory(panelTest);
            for(int i=0;i<11;i++){
                for(int j=0;j<24;j++)yield return null;
                bool labExpected=i!=5;
                int expectedMask=labExpected&&!AbyssBudget.Baseline?0:baseMask|(1<<GameSkin.LiquidLayer);
                if(InLab!=labExpected || lens.lens.enabled!=labExpected || game.Owner.View.cullingMask!=expectedMask){
                    Debug.LogError($"ABYSS_PANEL camera mismatch at view {i}, lab={InLab} mask={game.Owner.View.cullingMask}");
                    Application.Quit(1);
                    yield break;
                }
                ScreenCapture.CaptureScreenshot(Path.Combine(panelTest,"view-"+i+".png"));
                yield return null;
                if(i==0)lab.Change(number:1);
                if(i==1)lab.Change(courseBy:1);
                if(i==2){lab.Change(careBy:1);lab.Practice(0);}
                if(i==3)lab.Change(stageBy:1);
                if(i==4){lab.Change(stageBy:-1,courseBy:-1,careBy:-1,number:-1);ToggleLab();}
                if(i==5)Select(3);
                if(i==6)lab.Change(courseBy:-7);
                if(i==7 || i==8)lab.ChangeMix(-1);
                if(i==9){lab.ChangeMix(2);lab.Change(courseBy:7);}
                if(i==10){
                    bool pass=study.Mix==3 && InLab && study.Pet.Stage==9 && study.Number==0 && study.Course==7 && study.Care==0 && game.Slime.Launches==0;
                    Debug.Log("ABYSS_PANEL pass="+pass);
                    Application.Quit(pass?0:1);
                }
            }
        }
        void Select(int id){
            if(lab!=null && id>=2 && id<=4){
                if(id==3)ToggleLab();
                else lab.Change(stageBy:id==4?1:-1);
                return;
            }
            switch(id){
                case 0:case 1:useLiquid=id==1;break;
                case 2:case 3:case 4:stage=id==2?0:id==3?3:9;break;
                case 5:scan=!scan;break;
                case 6:if(!game.Slime.Pulling)details=!details;break;
            }
            Reserve();Show();
        }
        void Show(){
            // The opaque lab covers the room. URP still needs a camera resolving
            // to the display for the overlay when the portrait renders to an RT.
            int layer=hybrid?GameSkin.LiquidLayer:useLiquid?b.Layer:a.Layer;
            game.Owner.View.cullingMask=RoomCovered?0:baseMask|(1<<layer);
            hud.SetVisible(!RoomCovered);
            preview?.SetVisible(!RoomCovered);
            bar?.Show(useLiquid,stage,scan);
        }
        void Update(){
            Reserve();
            if(timing!=null)return;
            bool viewing=InLab;
            if(viewing)lab.Tick();
            else{bar?.Tick();preview?.Tick();}
            if(viewing!=InLab)return;
            var key=Keyboard.current;
            if(key==null)return;
            if(lab!=null){
                if(key.spaceKey.wasPressedThisFrame)ToggleLab();
                if(key.nKey.wasPressedThisFrame)lab.Change(number:1);
                if(key.bKey.wasPressedThisFrame)lab.Change(number:-1);
                if(key.fKey.wasPressedThisFrame)lab.Change(courseBy:key.shiftKey.isPressed?-1:1);
                if(InLab&&key.mKey.wasPressedThisFrame)lab.ChangeMix(key.shiftKey.isPressed?-1:1);
                if(key.cKey.wasPressedThisFrame)lab.Change(careBy:1);
                if(key.leftArrowKey.wasPressedThisFrame)lab.Change(stageBy:-1);
                if(key.rightArrowKey.wasPressedThisFrame||key.eKey.wasPressedThisFrame)lab.Change(stageBy:1);
                if(InLab)return;
            }
            if(!hybrid&&key.aKey.wasPressedThisFrame)Select(0);
            if(!hybrid&&key.bKey.wasPressedThisFrame)Select(1);
            if(key.xKey.wasPressedThisFrame)Select(5);
            if(key.vKey.wasPressedThisFrame)Select(6);
            if(lab==null && key.eKey.wasPressedThisFrame)Select(stage==0?3:stage==3?4:2);
        }
        void LateUpdate(){
            if(probe!=null){
                Snapshot(false);
                if(!hybrid && swapTest && game.Slime.Flying && ticks%7==0){
                    Select(useLiquid?0:1);swaps++;
                }
            }
            float dt=Time.deltaTime;
            if(game.Owner.Paused)dt=0;
            if(InLab)dt=Time.unscaledDeltaTime;
            if(study!=null)stage=study.Stage;
            timing?.Begin();
            if(study!=null)AbyssBudget.Observe(Time.unscaledDeltaTime,InLab||(!game.Slime.Pulling && !game.Slime.Flying && LiquidWeight<.01f && game.Slime.Anchored));
            clock+=dt;
            cloud.Read(dt,hybrid);
            if(hybrid){
                if(!string.IsNullOrEmpty(portraits))return;
                pet.Paint(stage,clock,dt,study?.Pet,InLab);
                LiquidWeight=pet.Liquid;
                Confined=pet.Confined;
                if(InLab){
                    if(timing!=null)lens.Aim(pet,timing.Yaw);else lab.Aim(pet);
                }
                if(!RoomCovered)preview.Draw(cloud,stage,scan,details && !InLab,LiquidWeight,pet.ExitOffset);
            }else{
                if(details||!useLiquid)a.Paint(stage,clock,dt);
                if(details||useLiquid)b.Paint(stage,clock,dt);
                monitor.Draw(cloud,a,b,useLiquid,details);
            }
            if(!RoomCovered){
                hud.Draw();
                bar?.Show(useLiquid,stage,scan);
                overlay.Draw(cloud,scan);
            }
            timing?.End(pet);
            if(probe!=null){Snapshot(true);ticks++;}
            if(movie&&!string.IsNullOrEmpty(qa))ScreenCapture.CaptureScreenshot(Path.Combine(qa,$"frame-{frame++:D5}.png"));
        }
        // QA only. Compare exact Rigidbody state in the same tick, including
        // the frames on which the visible layer changes in flight.
        void Snapshot(bool verify){
            var bodies=game.Matter.Bodies;
            for(int i=0;i<bodies.Length;i++){
                var p=bodies[i].position;
                var v=bodies[i].linearVelocity;
                if(!verify){probe[i]=p;probe[i+32]=v;}
                else if(!probe[i].Equals(p)||!probe[i+32].Equals(v)){
                    if(++changed==1)Debug.LogError("ABYSS_PLAY_MUTATION body "+i);
                }
            }
        }
        void Capture(string tag){
            if(movie)return;
            Debug.Log($"ABYSS_VIEW {tag} E{stage} scale={cloud.Radii} vertices={pet?.Vertices??b.Vertices} shells={pet?.Parts??b.Parts} liquid={LiquidWeight:F3} confined={Confined} mask={game.Owner.View.cullingMask}");
            ScreenCapture.CaptureScreenshot(Path.Combine(qa,tag+".png"));
        }
        void OnDestroy(){
            if(probe!=null)Debug.Log($"ABYSS_PLAY_COMPARE ticks={ticks} swaps={swaps} changed={changed}");
            lab?.Dispose();lens?.Dispose();
            pet?.Dispose();preview?.Dispose();a?.Dispose();b?.Dispose();bar?.Dispose();overlay?.Dispose();monitor?.Dispose();hud?.Dispose();
        }
    }
}
