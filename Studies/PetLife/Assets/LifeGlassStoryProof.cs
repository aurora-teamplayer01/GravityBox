#if UNITY_STANDALONE
using System.Collections;
using System.IO;
using UnityEngine;

namespace AlienPet.Abyss
{
    public sealed partial class LifeGame
    {
        // 60 Hz input including Slime. Save every other frame from the
        // finished view. The sample counter spans all Unity scenes.
        static int contactFrames,contactTicks;
        static bool filmDone;
        bool ContactFilm=>!filmDone && qa!=null && qa.EndsWith("glass-story-reel");
        void RecordContact(){
            if(loading || d.Stage>=1 && page==Page.Slime)return;
            if(contactFrames>3100 || contactTicks++%2!=0)return;
            ScreenCapture.CaptureScreenshot(Path.Combine(qa,$"take-{contactFrames++:D5}.png"));
        }
        IEnumerator GlassStoryProof(){
            bool skip=qa.EndsWith("-skip");
            bool cuts=qa.EndsWith("-cuts");
            bool earlyExit=qa.EndsWith("-release") || qa.EndsWith("-lab");
            bool reduced=qa.EndsWith("-reduced");
            if(page==Page.Age){
                for(int i=0;i<45;i++)yield return null;
                Shot("age");yield return null;
                if(reduced)d.Reduced=true;
                yield return Press(195,skip?347:577);
                yield return Release(195,577);
                Check(page==Page.Hatch&&!d.Intro,"arrival");
                Check((signal!=null)==!reduced,"first signal resources");
                for(int f=0;f<1060;f++){
                    if(!reduced){
                        if(f<626)Check(signal!=null,"set ended before release");
                        if(f>660)Check(signal==null,"set not released");
                        if(f>254&&f<=630)Check(visible&&pet.Vertices>0,"lost pet");
                        if(cuts && f>=575 && f<658 && f%4==0)Shot("hand-"+f);
                        if(cuts && f==478)Shot("turn");
                    }
                    if(f==54)Shot("streak");
                    if(f==117)Shot("impact");
                    if(f==184)Shot("ship");
                    if(f==294)Shot("found");
                    if(f==381)Shot("catch");
                    if(f==428)Shot("smile");
                    if(f==544)Shot("lab");
                    if(f==599)Shot("tilt");
                    if(f==635)Shot("drop");
                    if(f==687)Shot("scan");
                    if(f==798)Shot("hello");
                    if(f==901)Shot("portal");
                    if(f==969)Shot("leap");
                    if(skip && f==43 || earlyExit && f==(qa.EndsWith("-lab")?552:619))yield return Press(325,50);
                    else yield return null;
                }
                Check(false,"arrival timeout");yield break;
            }
            if(page==Page.Slime){
                Check(skill==1,"glass");
                if(cuts||reduced||earlyExit){
                    Check(d.Intro && signal==null && lesson==0 && d.Opening==1,"new game handoff");
                    for(int i=0;i<40;i++)yield return null;
                    Check(!campaign.Slime.Pulling&&campaign.Slime.Launches==0,"tap leaked to Slime");
                    Shot("first");
                    Debug.Log("PET_CUT_PASS "+Path.GetFileName(qa)+" arrived once, no accidental throw");
                    yield break;
                }
                if(d.Opening==4){
                    Check(d.Need[0]==24 && d.Need[2]==78 && d.XP==0 && d.Wins==1 && d.Drops==5 && d.Crystals==1,"arrival at fourth gate");
                    for(int f=0;f<80;f++)yield return null;
                    Shot("before-hunger");yield return null;
                    yield return Press(194,442);
                    for(int f=0;f<26;f++){
                        if(f==16)Shot("shake");
                        yield return Press(194-3*f,442+2*f,false);
                    }
                    yield return Release(85,519);
                    for(int f=0;f<80;f++){if(f==16)Shot("close");yield return null;}
                    Check(refusedAt>0 && refusedAt<3 && campaign.Slime.Launches==0 && !campaign.Slime.Pulling&&d.Run==null,"refused unpaid drag");
                    Shot("hungry");yield return null;
                    yield return Press(196,766);
                    Check(false,"kitchen transition");yield break;
                }
                bool repeat=d.Stage==1;
                Check(repeat?lesson==3&&d.Opening==8:lesson==d.Opening-1,"order");
                if(skip && lesson==0){
                    yield return Press(37,47);yield return Release(37,47);
                    Check(page==Page.Pause,"pause");yield return Press(195,472);
                    yield return Release(195,472);Check(d.Need[0]==45&&d.Run==null,"free reset");
                }
                Debug.Log($"CONTACT_ROOM {lesson} frame={contactFrames} stage={d.Stage}");
                for(int i=0;i<86;i++){
                    if(i==50)Shot("room-"+lesson);
                    yield return null;
                }
                int count=0;
                for(int f=0;f<60*48;f++){
                    if(!repeat)Check(d.Run==null,"no bonus UI in the opening");
                    if(campaign.Slime.Launches>count){
                        count=campaign.Slime.Launches;
                        Shot($"launch-{lesson}-{count}");
                    }
                    yield return PilotGesture();
                }
                Check(false,"glass timeout / "+lesson);yield break;
            }
            if(page==Page.Kitchen){
                Check(d.Opening==5 && d.Need[0]==24,"kitchen");
                for(int f=0;f<116;f++){if(f==84)Shot("meal");yield return null;}
                if(skip){
                    yield return Press(195,604);yield return Release(71,270);
                    Check(d.XP==0&&d.Opening==5,"dropped apple");
                }
                yield return Press(195,599);
                for(int i=0;i<31;i++)yield return Press(195,600-6*i,false);
                yield return Release(195,413);
                Check(d.XP==10 && d.Opening==6 && d.Need[0]==79 && !m.CanTrain,"apple");
                for(int i=0;i<118;i++){if(i==65)Shot("fed");yield return null;}
                yield return Press(195,719);yield return Release(195,719);
                Check(page==Page.Bath,"wash next");
                if(skip){
                    yield return Press(195,763);yield return Release(195,763);
                    Check(page==Page.Bath&&d.Opening==6,"guided controls only");
                }
                for(int i=0;i<3;i++){
                    for(int f=0;f<62;f++){if(f==59)Shot("wash-"+i);yield return null;}
                    var wash=WashGesture(i);
                    while(wash.MoveNext())yield return wash.Current;
                }
                Check(d.Opening==7&&d.XP==20&&bathDone,"dry");
                for(int i=0;i<80;i++)yield return null;
                Shot("clean");yield return null;
                yield return Press(195,757);yield return Release(195,757);
                Check(page==Page.Toys&&toy==0,"ball");
                for(int f=0;f<60;f++)yield return null;
                for(int j=0;j<3;j++){
                    yield return Press(195,600);yield return Release(195,420);
                    for(int k=0;k<119;k++){if(k==34&&j==0)Shot("ball");yield return null;}
                }
                Check(d.Opening==8&&d.XP==30&&m.Ready&&showGraduation&&m.Unlocked(1,3)&&!m.Unlocked(1,4),"graduation");
                for(int i=0;i<150;i++){if(i==55)Shot("unlock");yield return null;}
                yield return Press(195,715);yield return Release(195,715);
                Check(page==Page.Evolve,"to E1");
                for(int i=0;i<60;i++)yield return null;
                Shot("ready");yield return null;
                for(int f=0;f<62;f++)yield return Press(195,750,f==0);
                yield return Release(195,750);
                Check(d.Stage==1&&d.Drops==2&&d.Crystals==0,"E1");
                for(int i=0;i<465;i++){if(i==436)Shot("E1");yield return null;}
                yield return Press(226,615);yield return Release(226,615);
                Check(page==Page.Toys&&toy==1&&Starter()==1,"try drum");
                for(int i=0;i<45;i++)yield return null;
                yield return Press(119,589);yield return Release(119,589);
                for(int i=0;i<20;i++)yield return null;
                yield return Press(274,589);yield return Release(274,589);
                for(int i=0;i<143;i++){if(i==70)Shot("drum");yield return null;}
                if(ContactFilm){
                    Debug.Log($"PET_ACT_PASS frames={contactFrames}");
                    filmDone=true;
                }
                yield return Press(252,764);
                Check(false,"back to room 4");yield break;
            }
            Check(page==Page.Bonus && d.Stage==1 && d.Run.Won && d.Run.Lesson==3,"paid win");
            for(int pass=0;pass<2;pass++){
                for(int j=0;j<86;j++)yield return Press(195,690,j==0);
                yield return Release(195,690);
                Check(page==Page.Win && d.Run==null&&d.Wins==pass+1,"claim");
                Shot("paid-"+pass);yield return null;
                yield return Press(195,710);yield return Release(195,710);
                if(pass==1)break;
                Check(page==Page.Train && m.CanTrain,"free choice after room 4");
                for(int k=0;k<4;k++)Check(m.Unlocked(k,0),"starter discipline "+k);
                Shot("choose-drill");yield return null;
                yield return Press(100,510);yield return Release(100,510);
                Check(page==Page.Map && skill==0,"strength map");
                yield return Press(195,170);yield return Release(195,170);
                Check(page==Page.Exercise&&skill==0&&lesson==0,"core");
                for(int f=0;f<3600 && page==Page.Exercise;f++)yield return exercise.Demo(dt);
                Check(page==Page.Bonus&&d.Run.Won,"core win");
            }
            Check(page==Page.Sun&&d.Need[2]==54,"sun");
            for(int i=0;i<780&&!m.Ready;i++)yield return Press(195+109*Mathf.Sin(clock*.7f),490,i==0);
            yield return Release(195,490);
            Check(m.Ready&&d.Need[2]==74,"ready for E2");
            yield return Press(195,747);yield return Release(195,747);
            for(int f=0;f<64;f++)yield return Press(195,750,f==0);
            yield return Release(195,750);
            Check(d.Stage==2 && d.Drops==6 && m.Total==15 && d.Toys[3]==1,"E2");
            for(int i=0;i<423;i++)yield return null;
            Shot("E2");
            for(int i=0;i<6;i++)yield return null;
            Debug.Log($"PET_CONTACT_PASS skip={skip} S1+S5+S6 hunger refused apple soak wash play E1 drums S13 Core Push sun E2 drops={d.Drops} needs={string.Join(",",d.Need)}");
        }
    }
}
#endif
