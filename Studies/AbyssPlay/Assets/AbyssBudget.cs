using System;
using System.IO;
using System.Diagnostics;
using UnityEngine;
using GravityBox.Venom;
using Debug=UnityEngine.Debug;

namespace AlienPet.Abyss
{
    // Only the visual study reads these switches. A downgrade is applied at a
    // stable pose, never between a player's press and the end of a launch.
    internal static class AbyssBudget
    {
        public static bool Baseline,Mobile,Economy,Testing,InspectTopology;
        public static string Run;
        static int frames,late,slow,good;
        static bool paced;
        public static int PortraitPixels=>Baseline?864:Mobile?Mathf.Clamp((Screen.width/32)*32,384,640):864;
        public static void Init(bool evolution,bool qa){
            Run=evolution?Environment.GetEnvironmentVariable("ABYSS_BENCH"):null;
#if UNITY_IOS && !UNITY_EDITOR
            if(evolution && string.IsNullOrEmpty(Run)){
                foreach(string arg in Environment.GetCommandLineArgs())
                    if(arg.StartsWith("abyssBench=",StringComparison.Ordinal))Run=arg.Substring(11);
            }
#elif UNITY_ANDROID && !UNITY_EDITOR
            if(evolution){
                using var player=new AndroidJavaClass("com.unity3d.player.UnityPlayer");
                using var activity=player.GetStatic<AndroidJavaObject>("currentActivity");
                using var intent=activity.Call<AndroidJavaObject>("getIntent");
                Run=intent.Call<string>("getStringExtra","abyssBench");
            }
#endif
            Testing=Run is "before" or "after" or "mobile" or "eco" or "soak" or "auto";
            Baseline=!evolution || Run=="before" || Environment.GetEnvironmentVariable("ABYSS_BUDGET")=="before";
            Mobile=!Baseline && (Application.isMobilePlatform || Run is "mobile" or "eco" || Environment.GetEnvironmentVariable("ABYSS_BUDGET") is "mobile" or "eco");
            Economy=Mobile && (Run=="eco" || Environment.GetEnvironmentVariable("ABYSS_BUDGET")=="eco");
            InspectTopology=qa || Baseline;
            frames=late=slow=good=0;
            paced=false;
        }
        public static void Observe(float seconds,bool atRest){
            if(!Mobile||InspectTopology||Testing&&Run!="auto"&&Run!="soak")return;
            if(seconds<=0 || seconds>.25f || !Application.isFocused)return;
            frames++;
            if(seconds>(paced?.035f:.020f))late++;
            if(frames<120 || !atRest)return;
            bool stressed=late*20>frames, steady=late*100<frames;
            slow=stressed?slow+1:0;
            good=steady?good+1:0;
            if(!Economy && slow>=2){Economy=true;slow=good=0;}
            else if(Economy && !paced && slow>=3){
                // Keep input and solver cadence intact. Pace presentation at an
                // integer divisor of the native refresh rate if 60 is unstable.
                Application.targetFrameRate=30; paced=true;slow=good=0;
            }else if(Economy && !paced && good>=12){Economy=false;good=0;}
            frames=late=0;
        }
    }

    // An opt-in replay, with no captureFramerate override, screenshots or
    // changes to the user's saved specimen. Results reflect actual wall time.
    internal sealed class AbyssTiming
    {
        static readonly int[] Course={3,0,2,7,3,3};
        static readonly int[] Stage={9,9,9,9,6,9};
        const int Warm=90, Samples=300;
        readonly double[] frames=new double[Samples],cpu=new double[Samples];
        static readonly double ToMs=1000.0/Stopwatch.Frequency;
        readonly EvolutionLab lab;
        readonly SpecimenSet specimens;
        readonly Action toggle;
        readonly VenomCampaign game;
        int shot,drag,liquidFrames;
        Vector2 start,end;
        float released;
        readonly string path;
        long prev,begin,first;
        int step,index=-Warm,collection,over33,over50;
        double total,max;
        bool done;
        public AbyssTiming(SpecimenSet set,EvolutionLab view,Action toggleLab,VenomCampaign campaign){
            game=campaign;
            specimens=set;lab=view;toggle=toggleLab;
            path=Path.Combine(Application.persistentDataPath,"AbyssTiming.log");
            File.WriteAllText(path,"");
            first=Stopwatch.GetTimestamp();
            Log($"ABYSS_TIMING run={AbyssBudget.Run} device={SystemInfo.deviceModel} cpu={SystemInfo.processorCount} gpu={SystemInfo.graphicsDeviceName} size={Screen.width}x{Screen.height} texture={AbyssBudget.PortraitPixels} target={Application.targetFrameRate}");
            Next();
        }
        void Log(string line){Debug.Log(line);File.AppendAllText(path,line+"\n");}
        void Next(){
            specimens.Number=3;specimens.Stage=Stage[step];specimens.Course=Course[step];specimens.Care=0;
            lab.Change();
            if((step==Stage.Length-1)==AbyssPlay.InLab)toggle();
            prev=0;index=-Warm;total=max=0;over33=over50=0;
        }
        // Actual S1 controls at real wall time. The first launch sticks to
        // the far wall; the next one passes through the opening. No teleport.
        void Replay(){
            if(AbyssBudget.Run=="soak" || step!=Stage.Length-1 || index<0 || shot>=2)return;
            if(drag>0){
                game.MovePointer(Vector2.Lerp(start,end,drag/8f));
                if(++drag>8){
                    game.EndPointer(end);drag=0;shot++;
                    released=game.Matter.SimulationTime;
                }
                return;
            }
            var slime=game.Slime;
            if(!slime.Anchored||index<12||shot>0&&game.Matter.SimulationTime-released<1.6f)return;
            float a=(shot==0?40:90)*Mathf.Deg2Rad;
            float length=Mathf.Lerp(COgheSlimeControl.DeadZone+.0005f,COgheSlimeControl.MaxPull,shot==0?.55f:.70f);
            start=COgheSlimeControl.Layout(new Rect(0,0,Screen.width,Screen.height)).Play.center;
            if(!slime.ToLane(start,out var w))return;
            end=game.Owner.View.WorldToScreenPoint(w-game.Root.TransformDirection(new Vector3(Mathf.Cos(a),Mathf.Sin(a),0)*length));
            game.BeginPointer(start);
            if(slime.Pulling)drag=1;
        }
        public void Begin(){
            if(done)return;
            Replay();
            long stamp=Stopwatch.GetTimestamp();
            if(index==0)collection=GC.CollectionCount(0);
            if(index>=0){
                double elapsed=(stamp-prev)*ToMs;
                frames[index]=elapsed;
                total+=elapsed;max=Math.Max(max,elapsed);
                if(elapsed>33.3334)over33++;
                if(elapsed>50)over50++;
            }
            prev=stamp;
            begin=Stopwatch.GetTimestamp();
        }
        public float Yaw=>24f*Mathf.Sin((index+Warm)*.021f);
        public void End(HybridSkin pet){
            if(done)return;
            if(index>=0)cpu[index]=(Stopwatch.GetTimestamp()-begin)*ToMs;
            if(index>=0 && !AbyssPlay.InLab && pet.Liquid>.85f)liquidFrames++;
            if(++index<Samples)return;
            int gc=GC.CollectionCount(0)-collection;
            Array.Sort(frames);Array.Sort(cpu);
            double F(double[] a,int p)=>a[(p*Samples+99)/100-1];
            Log(FormattableString.Invariant($"ABYSS_MEASURE run={AbyssBudget.Run} step={step} lab={AbyssPlay.InLab} stage={Stage[step]} family={Course[step]} points={32+pet.Chains} eco={AbyssBudget.Economy} target={Application.targetFrameRate} n={Samples} fps={1000*Samples/total:F2} p50={F(frames,50):F3} p95={F(frames,95):F3} p99={F(frames,99):F3} max={max:F3} gt33={over33} gt50={over50} cpu50={F(cpu,50):F3} cpu95={F(cpu,95):F3} gc={gc} allocMB={UnityEngine.Profiling.Profiler.GetTotalAllocatedMemoryLong()/1048576} verts={pet.Vertices}"));
            if(step==Stage.Length-1)Log($"ABYSS_TRIAL shots={game.Slime.Launches} escaped={game.Matter.EscapedCount} liquidFrames={liquidFrames}");
            step++;
            if(step==Stage.Length && AbyssBudget.Run=="soak"&&(Stopwatch.GetTimestamp()-first)*ToMs<1200000)step=0;
            if(step<Stage.Length){Next();return;}
            done=true;
            Log("ABYSS_TIMING_DONE");
            Screen.sleepTimeout=SleepTimeout.SystemSetting;
#if !UNITY_IOS
            Application.Quit();
#endif
        }
    }
}
