#if UNITY_STANDALONE
using System.Collections;
using UnityEngine;

namespace AlienPet.Abyss
{
    public sealed partial class LifeGame
    {
        // Legacy free-care household carrying the four room clears of an
        // older save. Fresh installs follow LifeGlassStoryProof instead.
        IEnumerator FirstOuting(){
            int fps=Time.captureFramerate;
            Check(page==Page.Age && d.XP==0 && d.Stage==0,"newborn");
            yield return Press(195,577);yield return Release(195,577);
            for(int i=0;i<fps;i++)yield return null;
            d.Intro=true;d.XP=44;d.Need[2]=84;d.CampaignWins=4;
            for(int room=0;room<4;room++){
                int index=PetLifeModel.LessonIndex(1,room);
                d.Clears[index]=1;d.Lessons|=1<<index;
            }
            m.Save();
            yield return Press(195,685);yield return Release(195,685);
            for(int i=0;i<fps*3;i++)yield return null;
            Shot("home");yield return null;
            yield return Press(195,225);yield return Release(195,225);
            Check(page==Page.Kitchen,"kitchen nudge");
            yield return Press(72,600);yield return Press(134,451,false);yield return Release(195,395);
            for(int i=0;i<fps;i++)yield return null;
            Check(d.XP==46,"apple");Shot("apple");yield return null;
            yield return Press(195,189);yield return Release(195,189);
            Check(page==Page.Bath,"bath nudge");
            for(int i=0;i<3;i++){
                var wash=WashGesture(i);
                while(wash.MoveNext())yield return wash.Current;
                for(int k=0;k<fps/2;k++)yield return null;
            }
            Check(d.XP==48&&bathDone,"washed");
            Shot("washed");yield return null;
            yield return Press(195,753);yield return Release(195,753);
            Check(page==Page.Toys&&toy==0,"play nudge");
            for(int j=0;j<3;j++){
                yield return Press(195,600);yield return Release(195,420);
                for(int k=0;k<fps*2+4;k++)yield return null;
            }
            Check(d.XP==50&&d.Need[3]==85,"three catches");
            Shot("play");yield return null;
            yield return Press(251,759);yield return Release(251,759);
            for(int stage=1;stage<=2;stage++){
                if(stage==2){
                    Check(page==Page.Train,"choose a drill");
                    foreach(var touch in PickTraining(ShelfPackStart+1))yield return touch;
                    yield return Press(195,177);yield return Release(195,177);
                }
                {
                    int expected=stage==1?0:2;
                    Check(page==Page.Exercise && skill==expected && lesson==0 && d.Run==null,"suggested exercise");
                    Shot("try-"+expected);yield return null;
                    for(int f=0;f<fps*60 && page==Page.Exercise;f++)yield return exercise.Demo(dt);
                    Check(page==Page.Bonus && d.Run.Won,"win");
                    yield return Press(195,685);
                    for(int f=0;f<fps*1.5f;f++)yield return Press(195,685,false);
                    yield return Release(195,685);
                    Check(page==Page.Win && d.Run==null && d.Wins==stage,"training units paid once");
                    Shot($"win-{stage}");yield return null;
                    yield return Press(195,713);yield return Release(195,713);
                }
                if(stage==2){
                    Check(page==Page.Sun&&d.Need[2]==72&&m.Ready,"sun nudge");
                    for(int i=0;i<fps*13&&m.CanSun;i++){
                        if(i==fps*7)Shot("sun");
                        yield return Press(195+109*Mathf.Sin(clock*.7f),490,i==0);
                    }
                    yield return Release(195,490);
                    Check(d.Need[2]==100&&m.SunLeft==0 && m.Ready && !d.Sleeping,"free sunlight");
                    Shot("charged");yield return null;
                    yield return Press(195,747);yield return Release(195,747);
                }
                Check(page==Page.Evolve && m.Ready,"evolve link");
                ShotStart("ready-"+stage);
                for(int i=0;i<fps;i++)yield return null;
                Shot("ready-"+stage);
                for(int i=0;i<fps+2;i++)yield return Press(195,750,i==0);
                yield return Release(195,750);
                Check(page==Page.Reveal&&d.Stage==stage,"committed");
                for(int i=0;i<Mathf.CeilToInt(fps*(RevealDone+1.2f));i++){
                    if(i==fps*2)Shot("egg-"+stage);
                    if(i==fps*6)Shot("emerge-"+stage);
                    if(i==Mathf.CeilToInt(fps*(RevealDone+.6f)))Shot("gift-"+stage);
                    yield return null;
                }
                Check(d.Crystals==0&&d.Drops==(stage==1?2:6)&&m.Total==(stage==1?5:15)&&d.XP==50,"costs");
                Debug.Log($"PET_EARLY_MOLT E{stage} XP={d.XP} statTotal={m.Total} drops={d.Drops} crystals={d.Crystals} needs={string.Join(",",d.Need)}");
                yield return Press(226,615);yield return Release(226,615);
                Check(page==Page.Toys&&toy==PetLifeModel.Gift(stage)&&d.Toys[toy]==1,"gift opens");
                for(int k=0;k<fps/2;k++)yield return null;
                if(stage==1){
                    yield return Press(119,589);yield return Release(119,589);
                    for(int k=0;k<fps/3;k++)yield return null;
                    yield return Press(274,589);yield return Release(274,589);
                }else{
                    for(int k=0;k<fps;k++)yield return Press(195,574,k==0);
                    yield return Release(195,574);
                }
                for(int k=0;k<fps*3;k++){if(k==fps)Shot("toy-"+stage);yield return null;}
                Check(d.ToyPlays[toy]==1,"gift playable");
                ShotStart(null);
                if(stage==1){yield return Press(252,764);yield return Release(252,764);}
            }
            yield return Press(351,48);yield return Release(351,48);
            Check(page==Page.Home&&d.Stage==2&&d.Level==3,"E2 home");
            yield return Press(100,688);yield return Release(100,688);
            foreach(var touch in PickTraining(ShelfPackStart))yield return touch;
            Check(page==Page.Map&&m.Unlocked(0,1)&&m.Unlocked(2,1)&&!m.Unlocked(3,1),"only cleared skills");
            Shot("new-drill");yield return null;
            yield return Press(211,264);yield return Release(211,264);
            Check(page==Page.Exercise&&lesson==1,"tier two access");
            yield return Press(105,625);
            Check(d.Run!=null&&d.Run.Lesson==1,"new drill accepts input");
            Debug.Log("PET_OPENING_PASS legacy E0 to E2 with two drills, one sun, both gifts and new drill");
            Debug.Log("PET_ACT_PASS frames="+sampleIndex);
        }
    }
}
#endif
