#if PET_PLAY
using System;
using UnityEngine;
using UnityEngine.Scripting;

namespace AlienPet.Abyss
{
    // A single receiver survives the trip from Home to glass scenes and back.
    // SDK callbacks carry both a consent revision and a display serial. No
    // payment, age, GAID, player name, device ID or saved seed enters the bridge.
    [Preserve]
    internal sealed class PetLive : MonoBehaviour
    {
        [Serializable,Preserve]
        sealed class Reply {
            public string kind="",text="";
            public int value=0,revision=0,serial=0;
        }
        static AndroidJavaClass services;
        static int revision, nextSerial, lastWidth, lastBottom, lastPage=-1, lastHeight;
        static string privacyKey,privateFile;
#if PET_PLAY_QA
        static bool fixture;
#endif
        static bool configured;
        static readonly PetAdPlayback playback=new();
        static Action<string,bool> onPlayback;
        internal static bool Measure {get;private set;}
        internal static bool UpdateSuggested {get;private set;}
        internal static bool Advertise {get;private set;}
        internal static bool Options {get;private set;}
        internal static bool PrivacyBlocked {get;private set;}
        internal static bool Inter {get;private set;}
        internal static bool Reward {get;private set;}
        internal static int Height {get;private set;}
        internal static bool Showing=>playback.Showing;
        internal static readonly PetMetrics Metrics=new(SendEvent);

        internal static void StartSession(PetState data,bool healthy){
            var host=new GameObject("PetLive");
            DontDestroyOnLoad(host);
            host.AddComponent<PetLive>();
            privacyKey="PetLife.Privacy.v1."+data.Seed;
            int bits=healthy && data.Age==3?PlayerPrefs.GetInt(privacyKey,0):0;
            Apply(data,healthy,bits==0?0:PetConsent.Bind(LocalFile(),privacyKey,bits,false),false);
        }

        static string LocalFile(){
            if(privateFile!=null)return privateFile;
            try{
                using var player=new AndroidJavaClass("com.unity3d.player.UnityPlayer");
                using var activity=player.GetStatic<AndroidJavaObject>("currentActivity");
                using var dir=activity.Call<AndroidJavaObject>("getNoBackupFilesDir");
                if(dir==null)return null;
                privateFile=System.IO.Path.Combine(dir.Call<string>("getAbsolutePath"),"pet-privacy-v1");
                return privateFile;
            }catch(AndroidJavaException){return null;}
        }

#if PET_PLAY_QA
        internal static void StartFixture(PetState data){
            fixture=true;
            StartSession(data,true);
        }
#endif

        internal static void SaveChoice(PetState data,bool healthy,bool measure,bool advertise){
            Apply(data,healthy,(measure?1:0)|(advertise?2:0),true);
        }

        static void Apply(PetState data,bool healthy,int bits,bool save){
            bool adult=healthy && data.Age==3;
            bits=PetConsent.Choices(data.Age,healthy,bits);
            bool persist=save;
#if PET_PLAY_QA
            persist&=!fixture;
#endif
            if(persist){
                bits=PetConsent.Bind(LocalFile(),privacyKey,bits,true);
                try{
                    PlayerPrefs.SetInt(privacyKey,bits);
                    PlayerPrefs.Save();
                }catch(PlayerPrefsException){
                    bits=0;
                    PetConsent.Bind(LocalFile(),privacyKey,0,true);
                }
            }
            if(configured && Measure==((bits&1)!=0) && Advertise==((bits&2)!=0))return;
            Measure=(bits&1)!=0;
            Advertise=(bits&2)!=0;
            Metrics.Enable(Measure);
            var interrupted=Showing?onPlayback:null;
            playback.Cancel();
            onPlayback=null;
            PrivacyBlocked=UpdateSuggested=Options=Reward=Inter=false;
            Height=lastWidth=lastBottom=lastHeight=0;lastPage=-1;
            revision++;
            interrupted?.Invoke("closed",false);
            // A child, unknown age, or declined profile needs no Java SDK call.
            if(!configured && !Measure && !Advertise)return;
            configured=true;
            try{
                services??=new AndroidJavaClass("house.suri.pet.Services");
                services.CallStatic("configure",revision,adult,Measure,Advertise);
            }catch(AndroidJavaException){Unavailable();}
        }
        static void Unavailable(){
            Measure=Advertise=Options=Reward=Inter=false;
            Height=0;
            Metrics.Enable(false);
            Debug.LogWarning("Play services unavailable. Continuing offline.");
        }
        static void SendEvent(string name,string json){
            if(!Measure || services==null)return;
            try{services.CallStatic("event",revision,name,json);}
            catch(AndroidJavaException){Measure=false;Metrics.Enable(false);}
        }

        internal static void PrivacyOptions(){
            if(!Advertise || !Options || Showing)return;
            try{services.CallStatic("privacy",revision);}
            catch(AndroidJavaException){Options=false;}
        }

        // First reserve the actual SDK height in Unity, then expose the view.
        // Avoid JNI, string conversions and layout changes in the steady state.
        internal static int Banner(bool allowed,int page,string placement){
            if(!Advertise || services==null)return 0;
            var area=Screen.safeArea;
            int width=allowed?Mathf.FloorToInt(area.width):0;
            int bottom=allowed?Mathf.CeilToInt(area.yMin):0;
            int height=allowed?Height:0;
            if(width==lastWidth && bottom==lastBottom && height==lastHeight && (width==0 || page==lastPage))return height;
            lastWidth=width;lastBottom=bottom;lastPage=page;lastHeight=height;
            try{services.CallStatic("banner",revision,width,bottom,placement,height>0);}
            catch(AndroidJavaException){Height=0;return 0;}
            return height;
        }

        internal static bool Show(bool reward,string placement,Action<string,bool> callback){
            if(!Advertise || services==null || !(reward?Reward:Inter) || Showing)return false;
            int serial=++nextSerial;
            if(!playback.Begin(revision,serial,reward))return false;
            onPlayback=callback;
            if(reward)Reward=false;else Inter=false;
            Banner(false,-1,"");
            try{
                services.CallStatic("show",revision,serial,reward,placement);
                return true;
            }catch(AndroidJavaException){
                playback.Cancel();
                onPlayback=null;
                return false;
            }
        }

        [Preserve] public void Receive(string json){
            var r=JsonUtility.FromJson<Reply>(json);
            if(r==null || r.revision!=revision)return;
            if(r.kind=="analytics"){
                if(r.value==0 && Measure){Measure=false;Metrics.Enable(false);}
                return;
            }
            if(r.kind=="update"){UpdateSuggested=Measure && r.value!=0;return;}
            if(!Advertise)return;
            switch(r.kind){
                case "consent":
                    PrivacyBlocked=r.value==0 && r.text=="privacy";
                    lastPage=-1;lastWidth=-1;break;
                case "options":Options=r.value!=0;break;
                case "reward":Reward=r.value!=0;break;
                case "inter":Inter=r.value!=0;break;
                case "banner":Height=Math.Max(0,r.value);break;
                case "shown":case "earned":case "closed":
                    if(!playback.Accept(revision,r.serial,r.kind))return;
                    var done=onPlayback;
                    if(!Showing)onPlayback=null;
                    done?.Invoke(r.kind,r.value!=0);
                    break;
            }
        }

        // A failed native handoff must never lock a player's win screen. This
        // fallback runs only with focus back in the game and never grants loot.
        internal static void Recover(){
            if(!Showing)return;
            var done=onPlayback;
            try{services?.CallStatic("recover",revision,playback.Serial,playback.Rewarded);}
            catch(AndroidJavaException){Inter=Reward=false;}
            playback.Cancel();onPlayback=null;
            done?.Invoke("closed",false);
        }

        void OnApplicationPause(bool paused){
            if(paused)Banner(false,-1,"");
        }

        void OnApplicationQuit(){
            playback.Cancel();onPlayback=null;
            services?.Dispose();
            services=null;
        }
    }
}
#endif
