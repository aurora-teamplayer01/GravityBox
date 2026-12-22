#if UNITY_STANDALONE
using UnityEngine;

namespace AlienPet.Abyss
{
    public sealed partial class LifeGame
    {
        // Drive the same touch paths as the player. In particular, check that
        // ignoring a new mechanic gives meaningful feedback and can be fixed
        // in the same run, with no additional cost.
        void CheckImpactWater(){
            foreach(int hz in new[]{30,60,120}){
                float step=1f/hz;
                foreach(bool soft in new[]{true,false}){
                    var g=new SmashLab(0,2);
                    int charges=0;
                    g.Pay=()=>++charges==1;
                    g.Step(step,Press(195,250));
                    g.Step(step,Release(195,soft?286:350));
                    for(int i=0;i<2*hz;i++)g.Step(step,default);
                    Check(g.Started && g.Progress==(soft?1:0) && (g.Score>0)==soft,
                        "a light hit loads the spring, a heavy one bends it");
                    for(int i=0;i<35*hz&&!g.Won;i++)g.Step(step,g.Demo(step));
                    Check(g.Won && charges==1,"recover from spring overload");
                }
                var glide=new BubbleDive(0,0);
                glide.Step(step,Press(190,670));
                for(int i=0;i<hz/10;i++)glide.Step(step,Press(50,670,false));
                float x=glide.X;
                glide.Step(step,Press(340,670,false));
                Check(x<195 && glide.X<x,"swimmer keeps momentum when reversing");
                for(int i=0;i<hz/3;i++)glide.Step(step,Press(340,670,false));
                Check(glide.X>x,"swimmer turns after braking");
                glide.Cancel();
                x=glide.X;
                for(int i=0;i<hz;i++)glide.Step(step,default);
                Check(glide.X==x && glide.Progress==0,"paused swimmer stays put");
                var dive=new BubbleDive(0,3);
                int tickets=0,misses=0;
                dive.Pay=()=>++tickets==1;
                dive.Feedback=cue=>{if(cue=="miss")misses++;};
                for(int i=0;i<10*hz;i++){
                    var p=dive.Demo(step);
                    if(p.Up)p=Press(p.X,p.Y,false);
                    dive.Step(step,p);
                }
                Check(dive.Progress==2 && misses>0,"held swimmer cannot skip an inflation ring");
                for(int i=0;i<40*hz&&!dive.Won;i++)dive.Step(step,dive.Demo(step));
                Check(dive.Won && tickets==1,"release after missing a wide ring and recover");
            }
            Debug.Log("PET_IMPACT_WATER_PASS spring overload, inertia, ring recovery and one charge at 30/60/120 Hz");
        }
    }
}
#endif
