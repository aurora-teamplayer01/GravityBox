#if UNITY_STANDALONE
using System.Collections;
using UnityEngine;
using static UnityEngine.Mathf;

namespace AlienPet.Abyss
{
    public sealed partial class LifeGame
    {
        // Thirty real player frames per second. Jump cuts between chapters,
        // normal controls inside each chapter. Never open the user's archive.
        IEnumerator CircuitReel(){
            d.Age=4;d.Intro=true;Go(Page.Home);
            for(int i=0;i<10;i++)yield return null;
            while(d.Stage<3){PrepareMolt();Check(m.Evolve(),"reel stage");}
            d.Need[1]=45;d.XP=2500;d.Lessons=int.MaxValue;
            for(int i=0;i<18;i++)yield return null;
            ShotStart("home");
            for(int i=0;i<30;i++)yield return null;
            for(int turn=0;turn<2;turn++){
                yield return Press(84,121);
                for(int i=1;i<=84;i++)yield return Press(84+200f*SmoothStep(0,1,i/84f),121,false);
                yield return Release(284,121);
                for(int i=0;i<10;i++)yield return null;
            }
            Check(Abs(DeltaAngle(0,tilt))<1,"full orbit");
            ShotStart("bath");
            yield return Press(151,612);yield return Release(151,612);
            Check(page==Page.Bath,"tap clean");
            for(int i=0;i<21;i++)yield return null;
            for(int i=0;i<3;i++){
                var tool=WashGesture(i,true);
                while(tool.MoveNext())yield return tool.Current;
                for(int j=0;j<17;j++)yield return null;
            }
            Check(bathDone,"wash after orbit");
            for(int j=0;j<50;j++)yield return null;
            foreach(var shot in new[]{(0,2,112),(0,3,103),(3,3,161),(2,0,97),(2,1,95),(2,4,118),(1,9,1200)}){
                skill=shot.Item1;lesson=shot.Item2;
                for(int j=0;j<4;j++)d.Need[j]=98;
                OpenLesson();ShotStart($"lesson-{skill}-{lesson+1}");
                for(int i=0;i<shot.Item3 && page==Page.Exercise;i++){
                    if(i<19 || skill==2&&i%9<4)yield return null;
                    else yield return exercise.Demo(dt);
                }
                if(skill==1)Check(d.Run!=null && d.Run.Won,"summit and candy");
                Check(exercise.Progress>0 && d.Run!=null,"demo action");
                if(d.Run.Won)Check(m.Reward(),"win on camera");else m.Abandon();
            }
            ShotStart(null);
            Debug.Log("PET_ACT_PASS frames="+sampleIndex);
        }
    }
}
#endif
