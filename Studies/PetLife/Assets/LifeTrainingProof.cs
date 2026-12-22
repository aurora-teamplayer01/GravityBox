#if UNITY_STANDALONE
using System.Collections;
using UnityEngine;

namespace AlienPet.Abyss
{
    public sealed partial class LifeGame
    {
        // Replay the menus and a standard attempt via the real input path.
        // Only the initial collection is seeded in a disposable QA profile.
        IEnumerator TrainingTour(){
            d.Age=4; d.Intro=true; d.XP=1670;
            for(int k=0;k<4;k++)d.Need[k]=100;
            int[] counts={5,4,3,2,1,0,0,4,3,2,1,2,1,0,0,0,0};
            for(int k=0;k<counts.Length;k++)if(counts[k]>0){
                d.Clears[k]=counts[k]; d.Lessons|=1<<k;
            }
            m.Save();Go(Page.Train);
            for(int i=0;i<8;i++)yield return null;
            Shot("bay");
            Go(Page.Home);yield return null;
            yield return Press(195,761);yield return Release(195,761);
            Check(page==Page.Map && skill==1,"campaign map on legacy profile");
            Shot("agility");yield return null;
            Go(Page.Train);
            foreach(var touch in PickTraining(ShelfPackStart))yield return touch;
            Check(page==Page.Map && skill==0,"strength map");
            Shot("strength");yield return null;
            yield return Press(187,177);yield return Release(187,177);
            Check(page==Page.Exercise && lesson==0 && PriorClears==5,"start mix");
            for(int f=0;f<60&&d.Run==null;f++)yield return exercise.Demo(dt);
            Check(d.Run!=null && d.Need[2]==94,"charge mix");
            string id=d.Run.Id;
            yield return Press(352,47);yield return Release(352,47);
            Check(d.Run?.Id==id && PriorClears==5,"paid mix retry");
            yield return Press(37,47);yield return Release(37,47);
            Check(page==Page.Pause,"pause");
            Shot("pause");yield return null;
            yield return Press(195,578);yield return Release(195,578);
            Check(page==Page.Exercise && PriorClears==0 && d.Run?.Id==id && d.Run.Original,"reset to original");
            for(int f=0;f<1600&&page==Page.Exercise;f++)yield return exercise.Demo(dt);
            Check(page==Page.Bonus && d.Need[2]==94 && d.Run.Id==id,"no double charge");
            yield return Press(195,685);
            for(int k=0;k<90;k++)yield return Press(195,685,false);
            yield return Release(195,685);
            Check(page==Page.Win && d.Run==null && m.Total==5 && m.Clears(0,0)==5,"practice payout");
            Shot("practice-win");yield return null;
            Debug.Log("PET_TOUR_PASS paid retry, play original, normal prize, rank saved");
        }
    }
}
#endif
