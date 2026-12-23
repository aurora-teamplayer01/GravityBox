#if UNITY_STANDALONE
using System.Collections;
using UnityEngine;
namespace AlienPet.Abyss
{
    public sealed partial class LifeGame
    {
        IEnumerator ContinuityProof(){
            m=MobilePreview(()=>fake);
            d.Opening=8;
            for(int i=0;i<5;i++)d.SetCampaignClears(i,1);
            skill=1;lesson=4;campaignWon=true;
            Go(Page.Win);PrepareAward();
            d.Need[0]=20;d.Need[2]=2;
            Check(m.Unlocked(1,5) && !m.CanCampaign,"next room unlocked but too hungry");
            yield return Press(195,717);yield return Release(195,717);
            Check(page==Page.Kitchen && returnToLesson && lesson==5,"go straight to food");
            yield return Press(72,600);yield return Press(134,451,false);yield return Release(195,395);
            for(int i=0;i<165;i++)yield return null;
            Check(NextCare()==Page.Sun && d.Need[0]>=25 && !ResumeVisible,"still too tired");
            yield return Press(195,188);yield return Release(195,188);
            Check(page==Page.Sun && returnToLesson,"next need sunlight");
            for(int i=0;i<800 && m.CanSun;i++)yield return Press(195+109*Mathf.Sin(clock*.7f),490,i==0);
            yield return Release(195,490);
            for(int i=0;i<160;i++)yield return null;
            Check(ResumeVisible && lesson==5 && d.Run==null && d.Need[2]==32,"room ready, no charge");
            Shot("return-to-room");yield return null;
            // Trigger a real training victory and continue into the next tier.
            m=MobilePreview(()=>fake);
            returnToLesson=false;
            skill=0;lesson=0;agilityGame=-1;
            ChooseLesson(skill,lesson,true);
            for(int f=0;f<3600 && page==Page.Arcade;f++)yield return arcade.Demo(dt);
            Check(page==Page.Bonus && d.Run.Won,"smash win");
            for(int i=0;i<90;i++)yield return Press(195,690,i==0);
            yield return Release(195,690);
            double energy=d.Need[2];
            long xp=d.XP;int drops=d.Drops;
            Check(page==Page.Win && d.Run==null && GameUnlocked(1),"can continue to tier 2");
            yield return Press(195,717);yield return Release(195,717);
            Check(page==Page.Arcade && lesson==1 && d.Run==null && d.Need[2]==energy && d.XP==xp && d.Drops==drops,"next tier without double payment");
#if UNITY_STANDALONE_OSX
            m=MiniPreview();Go(Page.Win);campaignWon=false;gameWon=true;
            yield return Press(258,776);yield return Release(258,776);
            Check(page==Page.Dye,"dye during E1 training");
            yield return Press(39,47);yield return Release(39,47);
            Check(page==Page.Train && !inkFromTraining,"back to training from ink");
#endif
            Debug.Log("PET_CONTINUITY_PASS food to sun to C06, first gesture free, next challenge, E1 Ink Lab");
        }
    }
}
#endif
