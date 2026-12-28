#if UNITY_STANDALONE
using System.Collections;
using System.IO;
using UnityEngine;

namespace AlienPet.Abyss
{
    internal sealed partial class StoryStage
    {
        // Inspect the animated joints in camera space, including the reflection
        // of the full left arm. Local rotations alone miss a reversed glove.
        internal void CheckHands(int frame){
            CheckArm(right,-1,frame);
            CheckArm(left,1,frame);
        }

        void CheckArm(Arm arm,int side,int frame){
            Vector3 Point(Transform node,Vector3 offset=default) =>
                closeup.InverseTransformPoint(node.TransformPoint(offset));
            void Require(bool ok,string joint){
                if(!ok)throw new System.Exception($"{arm.Root.name}, frame {frame}: {joint}");
            }
            Vector3 wrist=Point(arm.Hand,Wrist), shoulder=Point(arm.Upper);
            Vector3 elbow=Point(arm.Forearm,Vector3.up*ForearmLength);
            Vector3 palm=arm.Hand.TransformVector(Vector3.up).normalized;
            Vector3 along=(Point(arm.Fingers[1])-wrist).normalized;
            Vector3 radial=(Point(arm.Fingers[0])-Point(arm.Fingers[3])).normalized;
            Vector3 forearm=(wrist-elbow).normalized;
            Vector3 flexion=Vector3.ProjectOnPlane(shoulder-elbow,forearm).normalized;
            Require(shoulder.x*side>0 && wrist.x*side>0,"crossed arm");
            Require((wrist-Point(arm.Forearm)).magnitude<.05f &&
                    (elbow-Point(arm.Upper,Vector3.up*UpperLength)).magnitude<.05f,"disconnected arm");
            Require(Vector3.Dot(Vector3.Cross(palm,along),radial)*side<-.85f,"reversed fingers");
            Require((Point(arm.Thumb)-Point(arm.Fingers[3])).x*side>0,"inward thumb");
            Require(Vector3.Dot(palm,flexion)>.80f && Vector3.Dot(along,forearm)>.76f,"twisted wrist");
            var pad=Point(arm.Fingers[3],V(68.4f,9.648f));
            float radius=9*arm.Hand.localScale.x;
            Require(side*pad.x>=radius,"overlapping little fingers");
            if(vessel.gameObject.activeSelf){
                Vector3 d=pad-vessel.localPosition;
                float scale=vessel.localScale.x;
                float width=Mathf.Max(0,new Vector2(d.x,d.z).magnitude-100*scale);
                float height=Mathf.Max(0,d.y-10*scale);
                Require(new Vector2(width,height).magnitude>=radius+14,"little finger through tube");
            }
        }
    }

    public sealed partial class LifeGame
    {
        // 60 Hz input including Slime. Save every other frame from the
        // finished view. The sample counter spans all Unity scenes.
        static int contactFrames,contactTicks;
        int OpeningDrops{
            get{
                int value=0;
                for(int i=0;i<4;i++)if(d.BestStars[i]==3)value+=PetLifeModel.StarBonus;
                return value;
            }
        }
        static bool filmDone,contactTapped;
        bool ContactFilm=>!filmDone && qa!=null && qa.EndsWith("glass-story-reel");
        void RecordContact(){
            if(loading || d.Stage>=1 && page==Page.Slime)return;
            if(contactFrames>3100 || contactTicks++%2!=0)return;
            ScreenCapture.CaptureScreenshot(Path.Combine(qa,$"take-{contactFrames++:D5}.png"));
        }
        IEnumerator GlassStoryProof(){
            bool skip=qa.EndsWith("-skip");
            bool cuts=qa.EndsWith("-cuts");
            bool earlyExit=qa.EndsWith("-release") || qa.EndsWith("-lab") || qa.EndsWith("-tube");
            bool reduced=qa.EndsWith("-reduced");
            if(page==Page.Age){
                for(int i=0;i<45;i++)yield return null;
                Shot("age");yield return null;
                if(reduced)d.Reduced=true;
                yield return Press(195,skip?347:577);
                yield return Release(195,577);
                Check(page==Page.Hatch&&!d.Intro,"arrival");
                Check((signal!=null)==!reduced,"first signal resources");
                contactTapped=false;
                int skipAt=skip?43:qa.EndsWith("-lab")?552:qa.EndsWith("-release")?619:qa.EndsWith("-tube")?688:-1;
                int launch=reduced?150:skipAt>=0?skipAt+130:1220;
                for(int f=0;f<launch+100;f++){
                    if(skipAt>=0 && f>skipAt && f<launch){
                        Check(signal==null&&page==Page.Hatch&&!d.Intro&&portalAt<0,"skip waits for a new tap");
                        if(f==skipAt+54)Shot("skip-wait");
                        yield return f==skipAt+1?Release(325,50):default(PetTouch);
                        continue;
                    }
                    if(!reduced && (skipAt<0 || f<=skipAt)){
                        if(f<626)Check(signal!=null,"set ended before release");
                        if(f>660)Check(signal==null,"set not released");
                        if(f>254&&f<=630)Check(visible&&pet.Vertices>0,"lost pet");
                        if(cuts && f>=352 && signal!=null)signal.CheckHands(f);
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
                    if(skipAt<0 && !reduced && f==836){Check(symbiosis.z>.6f,"lick");Shot("lick");}
                    if(!reduced && f==914){Check(py<480,"hop");Shot("hop");}
                    if(!reduced && f==1016)Shot("squint");
                    if(f==launch){
                        Check(page==Page.Hatch && !d.Intro && portalAt<0,"wait for player");
                        contactTapped=true;
                        Debug.Log("PET_TUBE_WAIT "+f+" frames, jumping on tap");
                        yield return Press(28,584);
                        yield return Release(28,584);
                        continue;
                    }
                    if(f==launch+36)Shot("leap");
                    if(f==skipAt)yield return Press(325,50);
                    else yield return null;
                }
                Check(false,"arrival timeout");yield break;
            }
            if(page==Page.Slime){
                Check(skill==1,"glass");
                if(lesson==0){
                    Check(d.Paced,"new journey uses the XP growth ladder");
                    // Exercise the original three-drill route separately on
                    // the same in-memory state a pre-v21 save would load.
                    if(qa.EndsWith("-legacy"))d.Paced=false;
                    Check(contactTapped,"no automatic launch after film or Skip");
                    var s=campaign.Slime;
                    float high=campaign.Root.InverseTransformPoint(s.Centre()).y;
                    float low=high,returnHeight=0;
                    for(int i=0;i<48;i++){
                        float y=campaign.Root.InverseTransformPoint(s.Centre()).y;
                        low=Mathf.Min(low,y);
                        returnHeight=Mathf.Max(returnHeight,y-low);
                        if(i==8)Shot("fall");
                        Check(pet.Liquid<.05f,"keep face through landing");
                        if(i==19)Shot("floor-contact");
                        if(i==26)Shot("rebound");
                        yield return null;
                    }
                    Debug.Log($"PET_GLASS_DROP fall={high-low:F3} rebound={returnHeight:F3} impact={glass.Drop.ImpactAt:F3} anchored={s.Anchored}");
                    Check(high-low>.35f && returnHeight>.035f && glass.Drop.ImpactAt>0 && !GlassLanding && s.Anchored,"arrival physics");
                    Check(!s.Pulling && s.Launches==0 && d.Run==null,"unpaid landing");
                }
                if(cuts||reduced||earlyExit){
                    Check(d.Intro && signal==null && lesson==0 && d.Opening==1,"new game handoff");
                    for(int i=0;i<40;i++)yield return null;
                    Check(!campaign.Slime.Pulling&&campaign.Slime.Launches==0,"tap leaked to Slime");
                    Shot("first");
                    Debug.Log("PET_CUT_PASS "+Path.GetFileName(qa)+" arrived once, no accidental throw");
                    yield break;
                }
                if(d.Opening==4){
                    Check(d.Need[0]==24 && d.Need[2]==84 && d.XP==24 && d.CampaignWins==3,"arrival at fourth gate");
                    Check(d.Wins==0 && d.Drops==OpeningDrops && d.Crystals==0 && m.Total==0,"starter kit is still locked");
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
                if(lesson==4 && d.Paced){
                    Check(d.Stage==1 && d.CampaignWins==4 && d.Wins==2 && d.Run==null &&
                        m.Total==15 && !m.Unlocked(1,5) && !m.Ready && d.XP<m.Goal.XP,
                        "first elective opens room 5 on E1 without auto-paying");
                    for(int i=0;i<80;i++)yield return null;
                    Shot("room-4");yield return null;
                    for(int i=0;i<60*48;i++)yield return PilotGesture();
                    Check(false,"room 5 timeout");yield break;
                }
                bool repeat=d.Stage==1;
                Check(repeat?lesson==3&&d.Opening==8:lesson==d.Opening-1,"order");
                Check(d.CampaignWins==lesson && d.XP==(repeat?30:lesson==0?0:lesson==1?3:9),"campaign XP before room "+(lesson+1));
                if(skip && lesson==0){
                    yield return Press(37,47);yield return Release(37,47);
                    Check(page==Page.Pause,"pause");
                    yield return Press(351,48);yield return Release(351,48);
                    Check(!d.Sound,"mute with note");
                    int oldFx=fxIndex;
                    TrainingSound("glass_tok");
                    Check(fxIndex==oldFx&&!glide.isPlaying,"silent when muted");
                    yield return Press(351,48);yield return Release(351,48);
                    Check(d.Sound,"restore with note");
                    yield return Press(195,472);
                    yield return Release(195,472);Check(d.Need[0]==45&&d.Run==null,"free reset");
                }
                Debug.Log($"CONTACT_ROOM {lesson} frame={contactFrames} stage={d.Stage}");
                for(int i=0;i<86;i++){
                    if(i==50)Shot("room-"+lesson);
                    yield return null;
                }
                int count=0;
                for(int f=0;f<60*48;f++){
                    if(!repeat && finishAt>0 && clock>finishAt+.15f){
                        Check(openingWon && d.BestStars[lesson]==trail.Collected && m.LastStars==trail.Collected && d.CampaignWins==lesson+1 && d.XP==(lesson==0?3:lesson==1?9:24),"one opening award");
                        Shot("through-"+lesson);
                        yield return null;
                        yield return Press(195,703);
                        continue;
                    }
                    if(!repeat)Check(d.Run==null,"no bonus UI in the opening");
                    if(campaign.Slime.Launches>count){
                        count=campaign.Slime.Launches;
                        if(lesson<2 && count==1){
                            // Replay is independent of the tutorial. Compare
                            // the recorded release to what the glove shows.
                            var first=campaign.Slime.History[0];
                            var cue=GlassMove(first.From);
                            var v=campaign.Root.InverseTransformDirection(first.Velocity);
                            var swipe=first.ScreenEnd-first.ScreenStart;
                            Check(swipe.x<0 && (lesson==0?swipe.y<0:swipe.y>0) &&
                                  (lesson==0?v.y>0:v.y<0) && Vector3.Dot(v.normalized,cue.Direction)>.999f &&
                                  Mathf.Abs(first.Power-cue.Power)<.01f,"wrong opening swipe "+lesson);
                        }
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
                    Check(d.XP==24&&d.Opening==5,"dropped apple");
                }
                yield return Press(195,599);
                for(int i=0;i<31;i++)yield return Press(195,600-6*i,false);
                yield return Release(195,413);
                Check(d.XP==26 && d.Opening==6 && d.Need[0]==79 && !m.CanTrain,"apple");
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
                Check(d.Opening==7&&d.XP==28&&bathDone&&m.Total==0,"dry");
                for(int i=0;i<80;i++)yield return null;
                Shot("clean");yield return null;
                yield return Press(195,757);yield return Release(195,757);
                Check(page==Page.Toys&&toy==0,"ball");
                for(int f=0;f<60;f++)yield return null;
                for(int j=0;j<3;j++){
                    yield return Press(195,600);yield return Release(195,420);
                    for(int k=0;k<119;k++){if(k==34&&j==0)Shot("ball");yield return null;}
                }
                Check(d.Opening==8&&d.XP==30&&m.Ready&&showGraduation&&!m.Unlocked(1,3),"graduation");
                Check(d.Drops==5+OpeningDrops && d.Crystals==1 && d.Wins==1 && m.Total==5 && d.Stats[1]==2,"care starter kit");
                for(int i=0;i<150;i++){if(i==55)Shot("unlock");yield return null;}
                yield return Press(195,715);yield return Release(195,715);
                Check(page==Page.Evolve,"to E1");
                for(int i=0;i<60;i++)yield return null;
                Shot("ready");yield return null;
                for(int f=0;f<62;f++)yield return Press(195,750,f==0);
                yield return Release(195,750);
                Check(d.Stage==1&&d.Drops==2+OpeningDrops&&d.Crystals==0&&m.Unlocked(1,3)&&!m.Unlocked(1,4),"E1");
                while(clock<RevealDone+.45f)yield return null;
                Shot("E1");yield return null;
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
            if(d.Paced && page==Page.Bonus && d.Run.Lesson==4){
                Check(d.Stage==1 && d.Run.Won && d.Run.Campaign,"C5 saved win");
                string fifth=d.Run.Id;
                yield return null;
                Check(page==Page.Win && d.Run==null && !m.Reward(id:fifth) &&
                    d.CampaignWins==5 && d.XP==80 && m.LastCampaignXP==27 &&
                    d.Wins==2 && m.Total==15 && !m.Unlocked(1,5) && !m.Ready,
                    "room 5 on E1 grants XP once and needs training for room 6");
                for(int i=0;i<67;i++)yield return null;
                Shot("paid-c05");yield return null;
                yield return Press(195,717);yield return Release(195,717);
                Check(page==Page.Train && d.Stage==1 && m.CanTrain,"more training after room 5");
                Debug.Log($"PET_CONTACT_PASS skip={skip} E1 drums C04 Smash Lab C05 train again E2 locked");
                yield break;
            }
            Check(page==Page.Bonus && d.Stage==1 && d.Run.Won && d.Run.Campaign && d.Run.Lesson==3,"C4 saved win");
            string campaignId=d.Run.Id;
            yield return null;
            Check(page==Page.Win && d.Run==null && !m.Reward(id:campaignId) && d.CampaignWins==4,"C4 paid automatically once");
            Check(d.XP==51 && m.LastCampaignXP==21 && d.Wins==0 && d.Drops==2+OpeningDrops && d.Crystals==0 && m.Total==5,"C4 XP and earned stars");
            for(int i=0;i<67;i++)yield return null;
            Shot("paid-0");yield return null;
            yield return Press(195,717);yield return Release(195,717);
            Check(page==Page.Train && m.CanTrain,"free choice after room 4");
            for(int k=0;k<4;k++)Check(k==1?m.AgilityUnlocked(0,0):m.ArcadeUnlocked(k,0),"starter discipline "+k);
            Shot("choose-drill");yield return null;
            yield return Press(100,286);yield return Release(100,286);
            Check(page==Page.GamePath && skill==0,"Smash Lab after Room 4");
            yield return Press(195,282);yield return Release(195,282);
            Check(page==Page.Arcade&&skill==0&&lesson==0&&d.Run==null,"first free aim");
            for(int f=0;f<3600 && page==Page.Arcade;f++)yield return arcade.Demo(dt);
            Check(page==Page.Bonus&&d.Run.Arcade&&d.Run.Won,"Smash Lab win");
            for(int j=0;j<86;j++)yield return Press(195,690,j==0);
            yield return Release(195,690);
            Check(page==Page.Win && d.Run==null && d.Wins==2 && d.TrainingWins==1 && d.XP==(d.Paced?53:51),"one drill, two units");
            Check(m.Total==15 && d.Drops==12+OpeningDrops && d.Crystals==2 && d.Stats[0]==9,"training stats and resources");
            Shot("paid-1");yield return null;
            if(d.Paced){
                Check(E1RoomReady && NextStep()==Page.Map && m.NextCampaign==4 && !m.Ready &&
                    m.Goal.Fresh==8 && m.Goal.XP==125,"next room, not a second evolution");
                yield return Press(195,717);
                Check(false,"launch room 5 after the first drill");yield break;
            }
            yield return Press(195,717);yield return Release(195,717);
            for(int extra=0;extra<2;extra++){
                Check(page==(extra==0?Page.Exercise:Page.Arcade) && skill==0 && d.Run==null,"next strength activity is free until first touch");
                for(int f=0;f<3600&&(page==Page.Exercise||page==Page.Arcade);f++)
                    yield return page==Page.Exercise?exercise.Demo(dt):arcade.Demo(dt);
                Check(page==Page.Bonus && d.Run.Won,"next drill "+extra);
                for(int j=0;j<86;j++)yield return Press(195,690,j==0);
                yield return Release(195,690);
                Check(page==Page.Win && d.Run==null && d.Wins==3+extra && d.XP==51 && m.Ready==(extra==1),"training milestone "+extra);
                Shot("paid-"+(2+extra));yield return null;
                yield return Press(195,717);yield return Release(195,717);
            }
            Check(page==Page.Sun&&d.Need[2]==60,"sun");
            for(int i=0;i<780&&m.CanSun;i++)yield return Press(195+109*Mathf.Sin(clock*.7f),490,i==0);
            yield return Release(195,490);
            Check(m.Ready&&d.Need[2]==90&&m.SunLeft==0,"ready for E2");
            yield return Press(195,747);yield return Release(195,747);
            for(int f=0;f<64;f++)yield return Press(195,750,f==0);
            yield return Release(195,750);
            Check(d.Stage==2 && d.Drops==10+OpeningDrops && m.Total==25 && d.Toys[3]==1,"E2");
            while(clock<RevealDone+.45f)yield return null;
            Shot("E2");
            for(int i=0;i<6;i++)yield return null;
            Debug.Log($"PET_CONTACT_PASS skip={skip} S1+S5+S6 hunger refused apple soak wash play E1 drums S13 Smash Lab + two drills sun E2 drops={d.Drops} needs={string.Join(",",d.Need)}");
        }
    }
}
#endif
