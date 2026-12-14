using System;
using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.Mathf;
using static AlienPet.Comic.InkShapes;

namespace AlienPet.Comic
{
    /// <summary>Independent art study. It never reads or writes a campaign or pet save.</summary>
    public sealed partial class ComicPetDemo : MonoBehaviour
    {
        public bool particleLab;
        public Shader kitchenShader,gymShader,inkShader,shadowShader;
        Camera lens;
        InkShapes art;
        InkSnack snack;
        InkPet pet;
        ComicHud hud;
        PushGym gym;
        AudioSource voice;
        Transform kitchen;
        bool training,paused,muted,drag,rotating,blocking;
        float elapsed,adult,age=1,chew,happy,hunger=1,satiety=.72f,orbit,initialAngle;
        int mode,form=1,meals;
        Vector2 startPoint;
        Vector3 grab,apple;
        readonly Transform[] bubbles=new Transform[13];
        string evidence;
        int take;
        bool video, perf;
        readonly float[] samples=new float[1200];
        int count;
        void Awake()
        {
            Application.targetFrameRate=60;Application.runInBackground=true;
            lens=Group(transform,"Portrait").gameObject.AddComponent<Camera>();
            lens.nearClipPlane=.05f;lens.farClipPlane=45;
            lens.clearFlags=CameraClearFlags.SolidColor;lens.backgroundColor=new Color(.98f,.81f,.6f);
            QualitySettings.antiAliasing=4;lens.allowMSAA=true;lens.allowHDR=false;
            lens.gameObject.AddComponent<AudioListener>();
            voice=gameObject.AddComponent<AudioSource>();voice.playOnAwake=false;
            art=new InkShapes(inkShader,shadowShader);
            kitchen=Group(transform,"Kitchen");
            Kitchen.Build(kitchen);
            pet=new InkPet(transform,art);snack=new InkSnack(kitchen,art);
            gym=Group(transform,"Strength").gameObject.AddComponent<PushGym>();gym.Init();
            gym.gameObject.SetActive(false);
            for(int i=0;i<bubbles.Length;i++){
                bubbles[i]=art.Oval(kitchen,"Bubble",default,Vector3.one,art.Paint(i%2==0?"A4E5FF":"D6EFFF",.76f,.4f));
            }
            hud=gameObject.AddComponent<ComicHud>();hud.Init();
            if(particleLab)gel=new ParticleBody(transform,art);
            evidence=Environment.GetEnvironmentVariable("COMIC_PET_CAPTURE");
            video=Environment.GetEnvironmentVariable("COMIC_PET_VIDEO")=="1";
            perf=Environment.GetEnvironmentVariable("COMIC_PET_PERF")=="1";
            if(!string.IsNullOrEmpty(evidence)){
                Directory.CreateDirectory(evidence);
                if(!perf)Time.captureFramerate=30;
                StartCoroutine(particleLab?ParticleRecord():Record());
            }
        }
        void OnDestroy(){gel?.Dispose();art?.Dispose();}
        void Sound(string key)
        {
            if(muted)return;
            var clip=Resources.Load<AudioClip>("COgheAudio/"+key);
            if(clip)voice.PlayOneShot(clip,.45f);
        }
        void SetMode(int index)
        {
            gel?.Release();
            mode=index;
            if(index==3)Sound("creature_snore");
            if(index==1)Sound("balloon_pop");
            drag=false;rotating=false;orbit=0;
        }
        void SetTraining(bool enabled)
        {
            gel?.Gym(enabled);
            training=enabled;paused=false;
            kitchen.gameObject.SetActive(!enabled);
            gym.gameObject.SetActive(enabled);
            SetMode(0);
        }
        void Eat()
        {
            if(chew>0)return;
            grab=apple;chew=.38f;drag=false;
        }
        void Grow(int n){form=n;SetMode(0);Sound("creature_merge");}
        void Update()
        {
            float dt=Min(.05f,Time.unscaledDeltaTime);
            var pointer=Pointer.current;var key=Keyboard.current;
            Vector2 pos=pointer==null?Vector2.zero:pointer.position.ReadValue();
            bool down=pointer!=null&&pointer.press.wasPressedThisFrame,held=pointer!=null&&pointer.press.isPressed,
                up=pointer!=null&&pointer.press.wasReleasedThisFrame;
            if(particleLab&&!string.IsNullOrEmpty(evidence)){
                if(!perf)dt=1/30f;
                ParticleInput(ref pos,ref down,ref held,ref up);
            }else if(!string.IsNullOrEmpty(evidence)){
                pos=Vector2.zero;down=held=up=false;
                if(perf){
                    if(take==150)ReportGeometry();
                    if(take==520)Grow(2);
                    if(take==580)ReportGeometry();
                    if(take==920)SetTraining(true);
                    if(take>=920){
                        int tick=(take-920)%86;
                        down=tick==0;held=tick<45;up=tick==45;
                    }
                    if(take==975)ReportGeometry();
                    if(take>=120&&take<1320)samples[count++]=Time.unscaledDeltaTime*1000;
                }else{
                    dt=1/30f;
                    // Reuse the public-facing pixel gesture path for feed and push captures.
                    if(take>=36&&take<=56){
                        pos=lens.WorldToScreenPoint(Vector3.Lerp(InkSnack.Perch,pet.Mouth,Clamp01((take-36)/19f)));
                        down=take==36;held=take<56;up=take==56;
                    }
                    if(take==90)Grow(0);
                    if(take==112)Grow(1);
                    if(take==134)Grow(2);
                    if(take==224)Grow(1);
                    if(take==255 || take==256){
                        pos=DockPoint(4);
                        down=take==255;up=take==256;
                    }
                    if(take>=260&&take<=383){int t=(take-260)%42;down=t==0;held=t>=0&&t<22;up=t==22;}
                    if(take>=158&&take<=223)orbit=24*Sin(2*PI*(take-158)/65);
                    if(take>=384&&!video){
                        int tick=take-384;
                        int control=tick/8;
                        if (control<9){
                            int index=control switch {0=>5,1=>5,2=>4,3=>1,4=>2,5=>3,6=>0,7=>5,_=>5};
                            pos=DockPoint(index);down=tick%8==0;up=tick%8==1;
                        }
                    }
                }
            }else if(key!=null){
                if(key.tKey.wasPressedThisFrame||key.tabKey.wasPressedThisFrame)SetTraining(!training);
                if(key.escapeKey.wasPressedThisFrame){if(training)SetTraining(false);else SetMode(0);}
                if(!training&&particleLab)LabKeys(key);
                else if(!training){
                    if(key.eKey.wasPressedThisFrame)Grow((form+1)%3);
                    if(key.digit1Key.wasPressedThisFrame)Grow(0);
                    if(key.digit2Key.wasPressedThisFrame)Grow(1);
                    if(key.digit3Key.wasPressedThisFrame)Grow(2);
                    if(key.spaceKey.wasPressedThisFrame&&mode==0&&form!=2&&happy<.42f)Eat();
                }
            }
            if(down){
                int id=hud.Hit(pos);
                blocking=id>=0;
                if(particleLab&&id>=6)LabAction(id);
                if(id==4)SetTraining(!training);
                if(id==5){if(training)paused=!paused;else{muted=!muted;voice.mute=muted;}}
                if(id>=0&&id<4){
                    SetMode(id);
                    if(particleLab&&id==0){
                        if(gel.Xray)gel.Toggle();
                        showMeal=true;
                    }
                }
            }
            if(blocking){down=held=up=false;}
            if(!paused)elapsed+=dt;
            Vector3 pivot=new(0,training?.91f:1.12f,0);
            if(particleLab&&!training)pivot.y+=(viewScale-1)*.88f;
            if(training)orbit=0;
            lens.transform.position=pivot+Quaternion.Euler(0,orbit,0)*(new Vector3(0,2.95f,-7.8f)-pivot);
            lens.transform.LookAt(pivot);
            if(particleLab){
                float target=training||gel.Stage==0?1:gel.Stage==1?1.13f:1.24f;
                viewScale=MoveTowards(viewScale,target,dt*.84f);
            }
            lens.fieldOfView=2*Rad2Deg*Atan(Tan(19.9f*Deg2Rad)*Max(1,.555f/lens.aspect)*viewScale);
            if(training){
                if(!paused){
                    int old=gym.Pushes;
                    gym.Tick(dt,down,held,up);
                    if(old!=gym.Pushes){Sound("creature_land");gel?.Bounce();}
                    if(down)Sound("creature_grab");
                    if(up)Sound("creature_swing");
                    pet.root.localPosition=new(gym.X-.06f,0,0);
                    pet.root.localScale=Vector3.one*.622f;
                    pet.Pose(elapsed,0,gym.Bounce,0,1,false,true,gym.Effort,0,Vector2.right);
                    if(particleLab){gel.Push(gym.Effort);gel.Render(pet,gym.X);}
                }
            }else Care(dt,pos,down,held,up);
            hud.Show(training,satiety,gym.Pushes,gym.Force,training?paused:muted,!showMeal&&mode==0?-1:mode);
            if(particleLab&&!training)hud.Evolution(gel.Stage,gel.Seed,gel.Xray,gel.Holding);
        }
        Vector2 DockPoint(int button)
        {
            Rect r=Screen.safeArea;
            float scale=Min(r.width/470f,r.height/836f);
            if(button>=4)return new Vector2(r.center.x+(button==4?-189:189)*scale,r.yMax-46*scale);
            return new Vector2(r.center.x+(button*100-150)*scale,r.yMin+73*scale);
        }

        void Care(float dt,Vector2 pos,bool down,bool held,bool up)
        {
            age=MoveTowards(age,form==0?0:1,dt*2);
            adult=MoveTowards(adult,form==2?1:0,dt*1.38f);
            float f=SmoothStep(0,1,adult);
            pet.root.localPosition=new(-.27f+.22f*f,0,0);
            pet.root.localScale=Vector3.one*(1-.43f*f);
            if(down){
                startPoint=pos;initialAngle=orbit;
                float dist=Vector2.Distance(pos,lens.WorldToScreenPoint(apple));
                if(showMeal&&form!=2&&mode==0&&happy<.42f&&dist<Screen.height*.104f&&chew<=0&&!(particleLab&&gel.Xray)){drag=true;Sound("creature_grab");}
                else if(particleLab&&gel.Grab(HandPoint(pos))){rotating=false;Sound("creature_grab");}
                else rotating=true;
            }
            if(particleLab&&gel.Holding){
                if(held)gel.Drag(HandPoint(pos)-HandPoint(startPoint));
                if(up||!held){gel.Release();Sound("creature_swing");}
            }
            if(rotating&&held)orbit=Clamp(initialAngle-(pos.x-startPoint.x)*65f/Screen.width,-24,24);
            if(up&&rotating){
                if(!particleLab&&(startPoint-pos).sqrMagnitude<100&&Vector2.Distance(pos,lens.WorldToScreenPoint(pet.Mouth))<Screen.height*.17f)Grow((form+1)%3);
                rotating=false;
            }
            if(mode==2&&!rotating)orbit=Sin(elapsed*1.07f)*24;
            if(!rotating&&mode!=2&&string.IsNullOrEmpty(evidence))orbit=MoveTowards(orbit,0,dt*36);
            if(drag){
                var ray=lens.ScreenPointToRay(pos);
                apple=ray.GetPoint((-1.05f-ray.origin.z)/ray.direction.z);
                if(up){
                    if(Vector2.Distance(pos,lens.WorldToScreenPoint(pet.Mouth))<Screen.height*.14f || (startPoint-pos).sqrMagnitude<100)Eat();
                    drag=false;
                }
            }
            happy=Max(0,happy-dt*1.38f);
            if(chew>0){
                chew-=dt;
                if(chew<=0){meals++;happy=1;gel?.Bounce();Sound("creature_gulp");satiety=Min(1,satiety+.15f);}
            }
            bool ready=showMeal&&mode==0&&happy<.1f&&form!=2;
            hunger=MoveTowards(hunger,ready?1:0,dt*9);
            Vector2 gaze=mode==0&&ready?new Vector2(.73f,.67f):new Vector2(Sin(elapsed),.06f);
            if(drag)gaze=Vector2.ClampMagnitude((Vector2)apple-new Vector2(-.25f,.9f),1);
            if(particleLab){
                if(gel.Holding)gaze=Vector2.ClampMagnitude((pos-startPoint)/100,1);
                pet.Pose(elapsed,hunger,happy,0,gel.Stage==0?1:0,mode==3,false,0,0,gaze);
                gel.Render(pet);
            }else pet.Pose(elapsed,hunger,happy,f,age,mode==3,false,0,0,gaze);
            if(chew>0)apple=Vector3.Lerp(grab,pet.Mouth,SmoothStep(0,1,1-chew/.38f));
            else if(!drag)apple=InkSnack.Perch+new Vector3(.023f*Sin(elapsed*2),.055f*Sin(elapsed*3),0);
            var size=chew>0?SmoothStep(0,1,Clamp01(chew/.24f)):SmoothStep(0,1,Clamp01(1-happy*2.35f));
            snack.root.gameObject.SetActive(showMeal&&mode==0&&f<.1f&&(!particleLab||(!gel.Xray&&!gel.Holding)));
            snack.Tick(elapsed,apple,size,ready&&!drag&&chew<=0,happy,pet.root.localPosition+Vector3.up);
            for(int j=0;j<bubbles.Length;j++){
                float t=Repeat(j*.371f+elapsed*.28f,1);
                var b=bubbles[j];
                b.gameObject.SetActive(mode==1);
                b.localPosition=new(1.07f*Sin(j*51.34f+.45f*Sin(elapsed+j)),t*2.9f,-.69f-.29f*Sin(j*3.42f));
                b.localScale=Vector3.one*(.035f+.109f*Sin(PI*t));
            }
        }
        void OnApplicationFocus(bool active){if(!active){gel?.Release();drag=false;rotating=false;blocking=false;}}
        void ReportGeometry(){
            int triangles=0,renderers=0;
            foreach(var mesh in GetComponentsInChildren<MeshFilter>()){
                if(!mesh.sharedMesh)continue;
                triangles+=(int)(mesh.sharedMesh.GetIndexCount(0)/3);renderers++;
            }
            Debug.Log($"COMIC_GEOMETRY frame={take} active 3D triangles={triangles} renderers={renderers}");
        }
        IEnumerator Record()
        {
            var end=new WaitForEndOfFrame();
            while(true){
                yield return end;
                if(perf){
                    if(count>=samples.Length){
                        for(int i=0;i<3;i++){
                            var m=new float[400];Array.Copy(samples,i*400,m,0,400);Array.Sort(m);
                            float sum=0;int slow=0;
                            foreach(var sample in m){sum+=sample;if(sample>33.33f)slow++;}
                            Debug.Log($"COMIC_FRAME group={i} fps={400000/sum:F2} p50={m[199]:F2} p95={m[379]:F2} p99={m[395]:F2} peak={m[399]:F2} over33={slow} {SystemInfo.graphicsDeviceName} {Screen.width}x{Screen.height}");
                        }
                        break;
                    }
                }else{
                    if(video||take==413||take==429||take==76||take==92||take==134||take==200||take==365||take==24||take==54||take==70||take==109||take==157||take==174||take==207||take==281||take==301||take==355||take==375){
                        var tex=ScreenCapture.CaptureScreenshotAsTexture();
                        File.WriteAllBytes(Path.Combine(evidence,$"{take:0000}.png"),tex.EncodeToPNG());
                        Destroy(tex);
                    }
                    if(take==24||take==174||take==281)ReportGeometry();
                    if(take==383){
                        Debug.Log($"COMIC_CAPTURE_DONE meals={meals} pushes={gym.Pushes}");
                        if(!training||meals!=1||gym.Pushes!=3)Debug.LogError("Demo sequence did not finish");
                        if(video)break;
                    }
                }
                if(!perf&&!video&&take>=384&&(take-384)%8==4){
                    int test=(take-384)/8;
                    bool ok=test switch {
                        0=>training&&paused, 1=>training&&!paused,2=>!training,
                        3=>mode==1,4=>mode==2,5=>mode==3,6=>mode==0,7=>muted,8=>!muted,_=>false
                    };
                    if(!ok)Debug.LogError("HUD check failed "+test);
                    else Debug.Log("COMIC_HUD_PASS "+test);
                    if(test==8)break;
                }
                take++;
            }
            Application.Quit();
        }
    }
}
