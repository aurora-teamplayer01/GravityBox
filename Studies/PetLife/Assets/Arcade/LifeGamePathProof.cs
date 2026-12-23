#if UNITY_STANDALONE
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace AlienPet.Abyss
{
    public sealed partial class LifeGame
    {
        // Only use real touch input. Scrolling to a card and opening it
        // should neither charge a training attempt nor launch a run.
        IEnumerable<PetTouch> BrowseTo(int card){
            Check(page==Page.Train && d.Run==null && card>=0 && card<ShelfCount,"catalog entry");
            double energy=d.Need[2];
            float target=Mathf.Clamp(RowStep*(card/2)-128,0,ShelfLimit);
            for(int n=0;n<8 && Mathf.Abs(target-shelfOffset)>1;n++){
                float delta=Mathf.Clamp(target-shelfOffset,-395,395);
                float start=delta>0?576:177;
                yield return Press(145,start);
                yield return Release(145,start-delta);
                Check(page==Page.Train && d.Run==null && d.Need[2]==energy,"swipe does not launch");
            }
            Check(CardTop(card)>=ShelfTop && CardTop(card)+CardHeight<=ShelfBottom,"card visible");
        }
        IEnumerable<PetTouch> PickTraining(int card){
            foreach(var touch in BrowseTo(card))yield return touch;
            float x=CardLeft(card)+86,y=CardTop(card)+86;
            yield return Press(x,y);
            Check(page==Page.Train && d.Run==null,"no navigation on touch down");
            yield return Release(x,y);
        }
        void CheckMiniSolves(){
            CheckImpactWater();
            CheckVaultAndBridge();
            int count=0;
            for(int s=0;s<4;s++){
                int lastGoal=0;
                float previousMax=0;
                for(int t=0;t<PetLifeModel.ArcadeTiers;t++){
                    var denied=MakeArcade(s,0,t);
                    Check(denied.Goal>lastGoal,"ascending challenges");
                    lastGoal=denied.Goal;
                    int rejected=0;
                    denied.Pay=()=>{rejected++;return false;};
                    for(int k=0;k<300 && rejected==0;k++)denied.Step(dt,denied.Demo(dt));
                    Check(rejected>0&&!denied.Started&&denied.Progress==0,"no free action after a blocked start");
                    int low=int.MaxValue,high=0;
                    float shortest=1000,longest=0;
                    foreach(int hz in new[]{13,15,30,60,90,120})for(int seed=0;seed<32;seed++){
                        var g=MakeArcade(s,seed,t);
                        g.Reduced=seed%2!=0;
                        int charges=0;
                        g.Pay=()=>++charges==1;
                        float delta=1f/hz;
                        int actions=0,k=0;
                        for(;k<65*hz && !g.Won;k++){
                            var finger=g.Demo(delta);
                            if(finger.Down)actions++;
                            g.Step(delta,finger);
                            Check(float.IsFinite(g.X+g.Y+g.Size+g.Stretch)&&g.Size>0&&g.Stretch>0,"valid pose");
                        }
                        if(!g.Won||g.Progress!=g.Goal||charges!=1||g.Score<=0)
                            Check(false,$"minigame {s} tier={t} hz={hz} seed={seed} got={g.Progress}/{g.Goal} charges={charges}");
                        count++;
                        low=Mathf.Min(low,actions);high=Mathf.Max(high,actions);
                        shortest=Mathf.Min(shortest,k*delta);longest=Mathf.Max(longest,k*delta);
                    }
                    Check(shortest>previousMax,$"planned route got shorter in {ArcadeNames[s]} rank {t+1}");
                    previousMax=longest;
                    Debug.Log($"PET_STEPS {ArcadeNames[s]} rank={t+1} goals={lastGoal} presses={low}-{high} seconds={shortest:F2}-{longest:F2}");
                }
            }
            Debug.Log($"PET_MINI_SOLVED {count} solves across all 32 replay seeds at six frame rates");
        }

        // Drive the normal character, stage locks, fallbacks and payout UI
        // on a throwaway profile. Advance the fixture only between evolutions.
        IEnumerator MiniProof(){
            CheckMiniSolves();
#if UNITY_STANDALONE_OSX
            var saved=m;
            m=MiniPreview();Go(Page.Train);yield return null;
            Check(d.Stage==1&&d.Opening==8&&d.Drops==2&&d.Need[2]==84&&m.CanTrain,"E1 test shortcut");
            for(int i=0;i<12;i++)yield return null;
            Shot("first-games");yield return null;
            double food=d.Need[0];d.Need[0]=24;
            yield return Press(193,672);yield return Release(193,672);
            Check(page==Page.Kitchen&&!returnToLesson&&d.Run==null,"fix low food without selecting or paying for a game");
            d.Need[0]=food;Go(Page.Train);
            // Training first still earns its two units. It cannot replace
            // the fourth campaign win, even with enough XP for E2.
            yield return Press(275,286);yield return Release(275,286);
            Check(page==Page.GamePath&&skill==1&&!Reflex,"direct Candy Vault");
            yield return Press(195,282);yield return Release(195,282);
            Check(page==Page.Arcade&&arcadeIndex==1&&arcadeTier==0&&!Reflex,"Candy Vault");
            for(int f=0;f<1800&&page==Page.Arcade;f++)yield return arcade.Demo(dt);
            Check(page==Page.Bonus&&d.Run.Won,"intro bonus");
            for(int f=0;f<45;f++)yield return Press(195,684,f==0);
            yield return Release(195,684);
            Check(page==Page.Win&&d.Wins==2&&m.Total==15&&d.XP==30&&d.Drops==12&&d.Crystals==2,"first game double reward");
            d.XP=m.Goal.XP;
            Check(m.NeedsCampaign&&m.Unlocked(1,3)&&!m.Cleared(1,3)&&!m.Evolve(),"E2 needs C4");
            Debug.Log("PET_MINI_FIRST E1 Candy Vault granted two training units, E2 waits for campaign C4");
            m=saved;
#endif
            d.Age=4;d.Intro=true;m.Save();
            for(int t=0;t<PetLifeModel.ArcadeTiers;t++){
                PrepareMolt();Check(m.Evolve(),"molt");
                album=d.Stage;BeginReveal(false);
                for(int i=0;i<12;i++)yield return null;
                yield return Press(329,48);yield return Release(329,48);
                yield return null;Shot("reveal-"+t);yield return null;
                yield return Press(195,750);yield return Release(195,750);
                for(int s=0;s<4;s++){
                    if(s>0)Go(Page.Train);
                    for(int i=0;i<6;i++)yield return null;
                    Check(page==Page.Train,"early entry");
                    if(s==0){Shot("bay-"+t);yield return null;}
                    if(s==0&&t==0){
                        double before=d.Need[2];
                        yield return Press(110,277);yield return Press(110,201,false);yield return Release(110,277);
                        Check(page==Page.Train && d.Run==null && shelfOffset==0,"swipe back is not a tap");
                        yield return Press(100,275);CancelInput();yield return Release(100,275);
                        Check(page==Page.Train && d.Run==null,"interrupted tap");
                        yield return Press(100,275);yield return Release(100,784);
                        Check(page==Page.Train && d.Run==null,"release over care");
                        foreach(var touch in BrowseTo(ShelfCount-1))yield return touch;
                        Check(shelfOffset==ShelfLimit,"last card reachable");
                        Shot("games-bottom");yield return null;
                        foreach(var touch in PickTraining(ShelfCount-1))yield return touch;
                        Check(page==Page.Train && d.Run==null && d.Need[2]==before,"late game locked");
                        for(int pack=0;pack<PackSkills.Length;pack++){
                            foreach(var touch in PickTraining(ShelfPackStart+pack))yield return touch;
                            Check(page==Page.Map && skill==PackSkills[pack] && d.Run==null,"lesson pack "+pack);
                            Shot("pack-"+pack);yield return null;
                            float offset=shelfOffset;
                            yield return Press(39,48);yield return Release(39,48);
                            Check(page==Page.Train && shelfOffset==offset && d.Need[2]==before,"back at same scroll position");
                        }
                        foreach(var touch in BrowseTo(0))yield return touch;
                    }
                    float x=104+s%2*181,y=286+s/2*191;
                    yield return Press(x,y);yield return Release(x,y);
                    Check(page==Page.GamePath&&skill==s,"game card");
                    yield return null;Shot($"path-{s}-{t}");yield return null;
                    if(t<3){
                        yield return Press(191,282+(t+1)*113);yield return Release(191,282+(t+1)*113);
                        Check(page==Page.GamePath&&d.Run==null,"locked");
                    }
                    float cy=282+t*113;
                    if(s==0&&t==0){
                        d.Need[0]=24;
                        yield return Press(185,cy);yield return Release(185,cy);
                        Check(page==Page.Kitchen&&d.Run==null&&resumeGame,"care shortcut");
                        d.Need[0]=95;
                        for(int i=0;i<80;i++)yield return null;
                        Check(ResumeVisible,"return after feeding");
                        yield return Press(185,132);yield return Release(185,132);
                    }else{
                        yield return Press(185,cy);yield return Release(185,cy);
                    }
                    Check(page==Page.Arcade&&arcadeTier==t&&d.Run==null,"free entry");
                    long xp=d.XP;int coins=d.Drops,crystals=d.Crystals,prior=d.Lessons;
                    double energy=d.Need[2];
                    long stat=d.Stats[s];
                    yield return Press(41,43);yield return Release(41,43);
                    Check(arcadePaused&&d.Run==null,"pause before action");
                    yield return Press(190,544);yield return Release(190,544);
                    for(int i=0;i<120&&d.Run==null;i++)yield return arcade.Demo(dt);
                    Check(d.Run!=null&&d.Run.Arcade&&d.Need[2]==energy-6,"charge once");
                    string id=d.Run.Id;
                    CancelInput();yield return null;
                    Check(arcadePaused,"lost focus");
                    yield return Press(192,618);yield return Release(192,618);
                    Check(!arcadePaused&&arcade.Progress==0&&d.Run.Id==id,"retry");
                    int cues=audioCount;
                    arcadePeak=0;
                    bool sawImpact=false;
                    for(int i=0;i<2100&&page==Page.Arcade;i++){
                        if(!sawImpact&&arcade.ImpactVisible){
                            sawImpact=true;
                            if(t==0)Shot("award-"+s);
                        }
                        if(i==12||i==50||i==132||i==256||i==439||i==567)Shot($"play-{s}-{t}-{i}");
                        yield return arcade.Demo(dt);
                    }
                    Check(sawImpact!=d.Reduced,"score feedback "+s+"/"+t);
                    Check(page==Page.Bonus&&d.Run.Won&&d.Run.Id==id&&d.Run.ArcadeScore>0,"win");
                    Check(arcadePeak>500&&arcadePeak<64000&&audioCount>cues,"render and audio");
                    Check(m.ArcadeBest(s,t)==0&&m.ArcadeClears(s,t)==0,"bonus pending");
                    if(s==0&&t==0){Shot("bonus");yield return null;}
                    for(int i=0;i<43;i++){
                        if(s==0&&t==0&&i==29)Shot("charging");
                        yield return Press(195,690,i==0);
                    }
                    yield return Release(195,690);
                    Check(page==Page.Win&&gameWon&&d.Run==null&&!m.Reward(-1,id),"one payout");
                    int units=s==0&&t<2?t+2:1;
                    Check(d.Need[2]==energy-6&&d.Stats[s]==stat+4*units&&d.Drops==coins+5*units&&d.Crystals==crystals+units,"economy");
                    Check(d.XP==xp+(t==1?2:0)&&d.Lessons==prior&&m.ArcadeClears(s,t)==1&&m.ArcadeBest(s,t)>0,"record and XP");
                    if(s==0&&t==0)for(int i=0;i<8;i++)yield return null;
                    Shot($"won-{s}-{t}");yield return null;
                    Debug.Log($"PET_MINI_PATH {s}/{t} best={m.ArcadeBest(s,t)} vertices={arcadePeak} cues={audioCount-cues}");
                }
            }
            Go(Page.Train);yield return Press(275,286);yield return Release(275,286);
            yield return Press(191,282);yield return Release(191,282);
            Check(arcadeSeed==1&&arcadeTier==0,"remix");
            for(int i=0;i<120&&d.Run==null;i++)yield return arcade.Demo(dt);
            Check(d.Run!=null,"remix started");
            yield return Press(41,43);yield return Release(41,43);
            yield return Press(190,712);yield return Release(190,712);
            Check(page==Page.GamePath&&d.Run==null&&m.ArcadeClears(1,0)==1,"leave");
            yield return null;Shot("completed");yield return null;
            Go(Page.Records);yield return null;Shot("records");yield return null;
            yield return Press(195,792);yield return Release(195,792);
            Check(page==Page.Train,"games from records");
            Debug.Log("PET_MINI_PASS all 16 challenges, care, restart, audio, unlocks, rewards, remix and exit");
        }
    }
}
#endif
