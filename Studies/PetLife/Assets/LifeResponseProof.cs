#if UNITY_STANDALONE
using System.Collections;
using static UnityEngine.Mathf;

namespace AlienPet.Abyss
{
    public sealed partial class LifeGame
    {
        // Short real-time excerpts for comparing acting across rooms. As in
        // the other film fixtures, the level, inventory and profile are local.
        IEnumerator ResponseScenes(int fps){
            bool advanced=qa.EndsWith("training-reel");
            if(!advanced){
                var daily=SunAndHorn(fps);
                while(daily.MoveNext())yield return daily.Current;
            }
            var drills=ExerciseShots(fps,advanced);
            while(drills.MoveNext())yield return drills.Current;
        }

        IEnumerator SunAndHorn(int fps){
            d.Need[2]=49;Go(Page.Sun);ShotStart("sun");
            for(int i=0;i<4*fps;i++){
                if(i<fps || i>fps*3)yield return null;
                else if(i==fps*3)yield return Release(px,430);
                else {
                    float target=195+109*Sin(.7f*clock);
                    float x=Lerp(195,target,SmoothStep(0,1,(i-fps)*2f/fps));
                    var touch=Press(x,430,i==fps);
                    touch.DX=x-px;
                    yield return touch;
                }
            }
            d.Toys[2]=1;toy=2;Go(Page.Toys);ShotStart("horn");
            for(int i=0;i<4*fps;i++){
                if(i<fps/4||i>fps)yield return null;
                else if(i==fps)yield return Release(293,575);
                else yield return Press(97+196*InverseLerp(fps/4,fps-1,i),575,i==fps/4);
            }
            Check(span>0 || playWait>0 || d.ToyPlays[2]>0,"horn reply");
        }

        // Seed only the prerequisites of this training shot. Campaign tickets
        // and the glass scene loader must never be touched by these reels.
        void OpenTrainingTake(int sport,int index,bool advanced){
            Check(sport!=1&&d.Run==null,"training take");
            skill=sport;lesson=index;
            for(int i=0;i<=lesson;i++){
                int bit=PetLifeModel.LessonIndex(skill,i);
                d.Clears[bit]=i<lesson?1:advanced?4:0;
                if(d.Clears[bit]>0)d.Lessons|=1<<bit;
                else d.Lessons&=~(1<<bit);
            }
            Check(m.CanTrain&&m.Unlocked(skill,lesson),"unlocked training take");
            OpenLesson();
            Check(page==Page.Exercise,"training controller");
        }

        IEnumerator ExerciseShots(int fps,bool advanced){
            // Seven training interactions across strength, creativity and endurance.
            for(int i=0;i<3;i++){PrepareMolt();Check(m.Evolve(),"demo growth");}
            foreach(var take in new[]{(0,0),(0,4),(2,0),(2,4),(0,3),(3,0),(3,4)}){
                d.XP=1670;
                for(int i=0;i<4;i++)d.Need[i]=95;
                OpenTrainingTake(take.Item1,take.Item2,advanced);
                ShotStart("task-"+skill+"-"+lesson);
                // Include multiple beats of the advanced endurance drills.
                int duration=advanced && skill==3 ? 5:3;
                for(int i=0;i<fps*duration && page==Page.Exercise;i++){
                    if(i<fps/3)yield return null;
                    else yield return exercise.Demo(dt);
                    Check(float.IsFinite(pet.PetSkull.sqrMagnitude+pet.PetMouth.sqrMagnitude),"exercise pose");
                }
                Check(exercise.Progress>0,"exercise gesture");
                if(d.Run!=null){
                    if(d.Run.Won)Check(m.Reward(),"demo win");
                    else m.Abandon();
                }
            }
        }
    }
}
#endif
