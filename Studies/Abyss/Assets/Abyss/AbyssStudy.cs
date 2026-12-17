using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.Mathf;
using System;

namespace AlienPet.Abyss
{
    // This lab is a sandbox. No saves, progression, ads, telemetry or puzzle services.
    public sealed partial class AbyssStudy : MonoBehaviour
    {
        public Shader skin,habitat,fronds,xrayShader,appleShader;
        public Texture2D backdrop;
        AbyssCore core;
        Fronds fins;
        Habitat room;
        Apple apple;
        Mantle body;
        AbyssHud hud;
        Camera cam;
        GameObject model;
        int stage=3,bites;
        bool muted,folded,xray,hidden,lean,front;
        Vector2 pressScreen;
        float sensitivity,pan,zoom,trace;
        enum Grab { None,Body,Tip,Food,Glass,Arm }
        Grab hand;
        Vector3 origin,tipStart,fruit,carry,point;
        float radius,time,yaw,look,display=1,age=1,feeding=-1,moveTime,chew;
        bool available,fromHand;
        Vector3 response,stamp;
        float printLife;
        AudioSource audioFx;
        readonly AudioClip[] sounds=new AudioClip[8];
        static float Ramp(float v,float a,float b)=>SmoothStep(0,1,InverseLerp(a,b,v));

        void Start(){
            QualitySettings.vSyncCount=0;
            Application.targetFrameRate=60;
            Time.fixedDeltaTime=1f/120;
            Time.maximumDeltaTime=.08f;
            cam=new GameObject("Window",typeof(Camera),typeof(AudioListener)).GetComponent<Camera>();
            cam.orthographic=true;
            cam.clearFlags=CameraClearFlags.SolidColor;
            cam.backgroundColor=new Color(.014f,.034f,.045f);
            cam.allowHDR=false;
            cam.nearClipPlane=.01f;
            cam.farClipPlane=32;
            audioFx=gameObject.AddComponent<AudioSource>();
            string[] names={"happy","gulp","pop","land","merge","ack_1","grab","curious_1"};
            for(int i=0;i<names.Length;i++)sounds[i]=Resources.Load<AudioClip>("COgheAudio/creature_"+names[i]);
            muted=!string.IsNullOrEmpty(Environment.GetEnvironmentVariable("ABYSS_CAPTURE"))||
                Environment.GetEnvironmentVariable("ABYSS_PERF")=="1";
            room=new Habitat(transform,cam,habitat,backdrop);
            core=new AbyssCore(transform,xrayShader);
            model=new GameObject("Ink and light");
            model.transform.SetParent(transform,false);
            body=new Mantle(model.transform,skin);
            apple=new Apple(model.transform,appleShader);
            fins=new Fronds(model.transform,fronds);
            hud=gameObject.AddComponent<AbyssHud>();hud.Init();
            Stage(3);
            Present();
            ProofInit();
        }
        void Sound(int id,float strength=.42f){
            if(!muted&&sounds[id])audioFx.PlayOneShot(sounds[id],strength);
        }
        void Stage(int next){
            Cancel();
            stage=next;
            age=stage==0?0:stage==3?1:2;
            available=stage==3;fromHand=false;display=1;folded=false;feeding=-1;
            moveTime=0;chew=0;trace=0;printLife=0;carry=default;response=new(1.11f,.788f,-.72f);yaw=look=0;
            lean=false;pan=zoom=0;
            fins.SetStage(stage);core.Reset(stage);body.Arm.Reset();
            body.Pose(core,age,time,0,0,0,0);
            CameraPose();
            Sound(2);
        }
        float BaseWidth=>age==0?1.465f:age==1?1.73f:2.25f;
        void CameraPose(){
            float size=BaseWidth;
            float center=age==0?1.36f:age==1?1.50f:1.76f;
            size+=zoom;
            cam.orthographicSize=Max(size/cam.aspect,size*1.53f);
            Quaternion q=Quaternion.Euler(9,0,0);
            cam.transform.SetPositionAndRotation(new Vector3(pan+(age==0?.059f:0f),center+.17f*zoom,0)-q*Vector3.forward*9,q);
        }
        float Fan=>display*(1-.82f*body.Flatten);
        void FixedUpdate(){
            if(core==null)return;
            float dt=Time.fixedDeltaTime;
            core.Intent(yaw-4*look,chew);
            core.Step(dt);
            fins.Step(dt,body.Head,body.Scale,body.Rotation,body.Foot,Fan,chew,fruit);
        }
        void Update(){
            float dt=Time.deltaTime;
            time+=dt;
            if(!ProofInput())ReadInput();
            if(hand==Grab.None)moveTime=Max(0,moveTime-dt);
            if(hand!=Grab.Glass)trace=Max(0,trace-dt);
            printLife=Max(0,printLife-dt);
            display=MoveTowards(display,folded?0:1,dt*1.16f);
            float align=front?27:0;
            yaw=Lerp(yaw,hand==Grab.Glass?Clamp(align-34*(point.x-origin.x),-19,66):align,1-Exp(-dt*6));
            look=Lerp(look,moveTime>0?Clamp(point.x-body.Head.x,-1,1):.22f*Sin(time*1.4f),1-Exp(-dt*10));
            if(feeding>=0){
                float next=feeding+dt;
                if(feeding<1.20f&&next>=1.20f){
                    bites++; Sound(1,.70f); core.Bounce();
                }
                feeding=next<1.86f?next:-1;
            }
        }
        void LateUpdate(){
            Present();
            ProofEnd();
        }
        void Present(){
            core.Sample();
            float follow=1-Exp(-15*Time.deltaTime);
            chew=Ramp(feeding,.46f,.99f)*(1-Ramp(feeding,1.03f,1.45f));
            float blink=Pow(Max(0,Cos(time*1.36f+2.13f)),255)*(hand==Grab.Body?.04f:1);
            blink=Max(blink,Ramp(feeding,1.13f,1.22f)*(1-Ramp(feeding,1.22f,1.54f)));
            body.Pose(core,age,time,chew,yaw,look,blink);
            fins.Draw(body.Head,body.Scale,body.Rotation,body.Foot,Fan,chew,fruit);
            // Follow the actual fluid and lamp silhouette. Screen deltas still
            // use the press-time scale, even when the viewport widens.
            float left=Min(fins.Left,body.Low.x),right=Max(fins.Right,body.High.x);
            float bias=age==0?.059f:0;
            pan=Lerp(pan,.37f*core.Center.x+.16f*(right+left),follow);
            float extra=Max(right-pan-bias,pan+bias-left)-BaseWidth;
            float view=Max(core.Compression*.27f,Abs(core.Center.x)*.69f+(core.Radii.y-.795f)*.44f-.125f);
            zoom=Max(extra+.023f,Lerp(zoom,Max(view,extra+.119f),follow));
            CameraPose();
            room.Render(body.Foot,body.Head,cam.orthographicSize*cam.aspect,time,age,Clamp(core.Radii.x/.836f,.6f,1.6f));
            Surface();
            core.Xray(xray,fins,body.Arm);
            if(model.activeSelf==xray)model.SetActive(!xray);
            hud.Show(stage,AbyssCore.Count+fins.Count,xray,muted,folded);
        }
        void Surface(){
            float idle=stage==3?.616f+.062f*Sin(2.91f*time):.002f;
            float opening=Lerp(idle,1,chew)*(1-Ramp(feeding,1.07f,1.23f)*(1-Ramp(feeding,1.28f,1.72f)));
            body.Jaw(opening);
            Vector3 ready=body.Foot+new Vector3(age==0?.88f:1.075f,.56f+.039f*Sin(time*2),-.74f);
            Vector3 target=body.Mouth+body.Rotation*Vector3.back*.058f;
            float presence=(available||(fromHand&&feeding>=0))?1:Ramp(feeding,0,.24f);
            float grasp=presence*(1-Ramp(feeding,1.18f,1.83f));
            if(hand!=Grab.Food&&feeding<0)carry=Vector3.Lerp(carry,Vector3.zero,.13f);
            float lift=Ramp(feeding,.34f,1.04f)*(1-Ramp(feeding,1.22f,1.79f));
            fruit=Vector3.Lerp(ready+carry,target,lift)+Vector3.up*(.147f*Sin(PI*lift));
            radius=.254f*presence*(1-Ramp(feeding,.95f,1.208f));
            var tip=body.Foot+new Vector3(1.12f+.07f*Sin(time*1.25f),.75f+.068f*Cos(time*2),-.71f);
            if(stage!=0)tip.y*=.59f;
            if(stage==9)tip=body.Foot+new Vector3(.58f,.019f,-.36f);
            if(trace>0&&stage==0){
                Vector3 delta=Vector3.ClampMagnitude(point-body.Foot,2.7f);
                var reach=new Vector3(delta.x,Max(.16f,delta.y+.192f),-1.29f);
                tip=Vector3.Lerp(tip,body.Foot+reach,Clamp01(2*trace));
            }
            if(feeding>=0&&feeding>1.13f)fruit+=Vector3.right*(.40f*Ramp(feeding,1.13f,1.46f));
            response=Vector3.Lerp(response,tip,1-Exp(-Time.deltaTime*10));
            if(stage==0&&trace>.52f&&grasp<.01f&&(response-tip).sqrMagnitude<.0036f&&(body.Arm.Point(7)-tip).sqrMagnitude<.014f){
                printLife=1.29f;
                stamp=tip+new Vector3(0,0,-.035f);
            }
            body.InkPrint(stamp,.083f*Ramp(printLife,0,.72f));
            body.Arm.Draw(body.Foot,fruit,grasp,stage==0?response:tip,Time.deltaTime,body.Flatten);
            apple.Render(fruit,radius,time);
        }
        void Feed(){
            if(feeding>=0)return;
            fromHand=available;available=false;feeding=0;xray=false;Sound(7);
        }
        void Action(int id){
            if(hand!=Grab.None)return;
            Cancel();
            switch(id){
                case 0:Stage(0);break;
                case 1:Stage(3);break;
                case 2:Stage(9);break;
                case 3:xray=!xray;Sound(5);break;
                case 4:Feed();break;
                case 5:Stage(stage);break;
                case 6:muted=!muted;if(muted)audioFx.Stop();else Sound(5);break;
                case 7:if(stage==9){folded=!folded;Sound(4);}break;
                case 8:if(stage!=0){lean=!lean;fins.SetStage(stage,lean);Sound(5);}break;
            }
        }
        Vector3 World(Vector2 screen){
            var ray=cam.ScreenPointToRay(screen);
            return ray.GetPoint(-ray.origin.z/ray.direction.z);
        }
        void Down(Vector2 screen){
            int id=hud.Hit(screen);
            if(id>=0){Action(id);return;}
            pressScreen=screen;origin=point=World(screen);
            moveTime=1f;
            float size=2*cam.orthographicSize/Screen.height;
            sensitivity=size;
            float Dist(Vector3 p)=>size*Vector2.Distance(cam.WorldToScreenPoint(p),screen);
            if(!xray&&available&&Dist(fruit)<radius+.06f){
                hand=Grab.Food;Sound(6);return;
            }
            float close=.305f;
            int pick=-1;
            for(int i=0;i<fins.Count;i++){
                float d=Dist(fins.Point(i));
                if(i==3||i==7)d=Min(d,Dist(fins.Point(i)-Vector3.up*.16f));
                if(d<close&&(i<8||Dist(body.Head)>.74f||xray)){close=d;pick=i;}
            }
            if(Dist(body.Head)<.34f){
                hand=Grab.Body;core.Grab(origin);Sound(6);return;
            }
            int arm=-1;
            for(int i=2;i<body.Arm.Count;i++){
                float d=Dist(body.Arm.Point(i));
                if(d<Min(.108f,close)){close=d;arm=i;}
            }
            if(arm>=0){
                hand=Grab.Arm;tipStart=body.Arm.Target=body.Arm.Point(arm);
                body.Arm.Held=arm;core.Grab(body.Arm.Root);Sound(6);return;
            }
            if(pick!=-1){
                hand=Grab.Tip;
                tipStart=fins.Target=fins.Point(pick);fins.Held=pick;
                core.Grab(fins.Socket(pick/4));
                Sound(7,.36f);
            }else if(Dist(body.Head)<.98f||Dist(core.Center)<.95f||Dist(body.Foot)<1.16f){
                hand=Grab.Body;core.Grab(origin);Sound(6);
            }else {hand=Grab.Glass;trace=1f;}
        }
        void Move(Vector2 screen){
            Vector3 delta=(Vector3)((screen-pressScreen)*sensitivity);
            point=origin+delta;
            if(hand==Grab.Body)core.Drag(delta);
            else if(hand==Grab.Tip){
                fins.Target=tipStart+Vector3.ClampMagnitude(delta,1.72f);core.Drag(delta*.36f);
            }else if(hand==Grab.Arm){
                body.Arm.Target=tipStart+Vector3.ClampMagnitude(delta,1.4f);core.Drag(delta*.26f);
            }
            else if(hand==Grab.Food){
                carry=Vector3.ClampMagnitude(delta,1.29f);carry.y=Max(-.22f,carry.y);
            }
        }
        void Up(){
            if(hand==Grab.Food&&((point-origin).magnitude<.1f||Vector2.Distance(point,body.Mouth)<.56f))Feed();
            if(hand==Grab.Body||hand==Grab.Tip){
                if((point-origin).sqrMagnitude<.012f)core.Bounce();
                Sound(0,.32f);
            }
            Cancel();
        }
        void Cancel(){
            core.Release();fins.Held=-1;body.Arm.Held=-1;hand=Grab.None;
        }
        void OnApplicationFocus(bool active){
            if(!active&&core!=null&&hand!=Grab.None)Cancel();
        }
        void ReadInput(){
            var keys=Keyboard.current;
            if(keys!=null){
                if(keys.digit1Key.wasPressedThisFrame)Action(0);
                if(keys.digit2Key.wasPressedThisFrame)Action(1);
                if(keys.digit3Key.wasPressedThisFrame)Action(2);
                if(keys.xKey.wasPressedThisFrame)Action(3);
                if(keys.spaceKey.wasPressedThisFrame)Action(4);
                if(keys.rKey.wasPressedThisFrame)Action(5);
                if(keys.mKey.wasPressedThisFrame)Action(6);
                if(keys.fKey.wasPressedThisFrame)Action(7);
                if(keys.bKey.wasPressedThisFrame)Action(8);
                if(keys.cKey.wasPressedThisFrame)front=!front;
                if(keys.hKey.wasPressedThisFrame){hidden=!hidden;hud.Visible(!hidden);}
            }
            var mouse=Pointer.current;
            if(mouse==null)return;
            Vector2 p=mouse.position.ReadValue();
            if(mouse.press.wasPressedThisFrame)Down(p);
            if(hand!=Grab.None)Move(p);
            if(mouse.press.wasReleasedThisFrame||hand!=Grab.None&&!mouse.press.isPressed)Up();
        }
        void OnDestroy(){
            core?.Dispose();fins?.Dispose();body?.Dispose();room?.Dispose();apple?.Dispose();
        }
    }
}
