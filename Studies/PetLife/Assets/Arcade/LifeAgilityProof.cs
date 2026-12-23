#if UNITY_STANDALONE
using System.Collections;
using UnityEngine;

namespace AlienPet.Abyss
{
    public sealed partial class LifeGame
    {
        // Feed a deliberately bad gesture through each final challenge.
        // One ticket must cover the miss, recovery and eventual success.
        void CheckReflexMiss(int game,int hz){
            var g=AgilityArcades.Create(game,0,3);
            int misses=0,fees=0;
            g.Feedback=cue=>{if(cue=="miss")misses++;};
            g.Pay=()=>++fees==1;
            float step=1f/hz;
            // Short duck / wrong snack / wrong drum / stationary head /
            // middle button when the camera is on the left.
            float wait=game==1||game==4?1:game==2?.88f:0;
            for(int f=0;f<Mathf.RoundToInt(wait*hz);f++)g.Step(step,default);
            float y=game==1?463:640;
            g.Step(step,Press(195,y));
            g.Step(step,Release(game==2?264:195,y));
            for(int f=0;f<hz*3&&misses==0;f++)g.Step(step,default);
            Check(misses==1&&fees==1&&g.Progress==0&&g.Score==0,"miss not registered "+game);
            for(int f=0;f<hz*65&&!g.Won;f++)g.Step(step,g.Demo(step));
            Check(g.Won&&fees==1&&misses==1,"recovering after miss "+game);
        }

        // Check the full seed space in isolation, then play the real pages.
        // The latter catches gestures rejected by reserved HUD regions.
        IEnumerator AgilityProof(){
            const int games=5,tiers=4;
            Check(PetLifeModel.AgilityGames==games && PetLifeModel.ArcadeTiers==tiers,"agility catalogue");
            int solved=0;
            float previousMax=0;
            for(int game=0;game<games;game++)for(int tier=0;tier<tiers;tier++){
                var denied=AgilityArcades.Create(game,0,tier);
                int refused=0;
                denied.Pay=()=>{refused++;return false;};
                for(int frame=0;frame<300 && refused==0;frame++)denied.Step(dt,denied.Demo(dt));
                Check(refused>0 && !denied.Started && denied.Progress==0,"blocked agility gesture "+game);
                float shortest=65,longest=0;
                foreach(int hz in new[]{13,15,30,60,90,120})for(int seed=0;seed<32;seed++){
                    var g=AgilityArcades.Create(game,seed,tier);
                    Check(g.Goal==3+2*tier,"agility goals");
                    int charges=0;
                    g.Pay=()=>++charges==1;
                    g.Reduced=(seed&1)==1;
                    float step=1f/hz;
                    int f=0;
                    for(;f<hz*65&&!g.Won;f++){
                        g.Step(step,g.Demo(step));
                        Check(float.IsFinite(g.X+g.Y+g.Size+g.Stretch) && g.Size>0 && g.Stretch>0,"finite agility pose");
                    }
                    Check(g.Won && g.Progress==g.Goal && g.Score>0 && charges==1,
                        $"agility {game}/{tier} seed={seed} hz={hz} goal={g.Progress}/{g.Goal} charges={charges}");
                    shortest=Mathf.Min(shortest,f*step);
                    longest=Mathf.Max(longest,f*step);
                    solved++;
                }
                Check(tier==0||shortest>previousMax,"regressed action time "+game+"/"+tier);
                previousMax=longest;
                if(tier==3){CheckReflexMiss(game,30);CheckReflexMiss(game,60);}
                Debug.Log($"PET_REFLEX_LIMITS game={game} tier={tier} duration={shortest:F2}..{longest:F2}");
                yield return null;
            }
            Debug.Log($"PET_AGILITY_SOLVED {solved} simulations at 13,15,30,60,90,120 Hz");
            d.Age=4;d.Intro=true;
            for(int stage=1;stage<=4;stage++){
                PrepareMolt();Check(m.Evolve(),"agility fixture E"+stage);
                for(int g=0;g<games;g++)Check(m.AgilityUnlocked(g,0)==(g<=stage),"agility unlock "+g);
            }
            int route=d.CampaignWins,completed=0;
            for(int game=0;game<games;game++){
                // Restore food and energy once per game. No seeded scores.
                for(int i=0;i<4;i++)d.Need[i]=100;
                for(int tier=0;tier<tiers;tier++){
                    Go(Page.Train);yield return null;
                    int card=ArcadeNames.Length+game+(game>=2?PackSkills.Length:0);
                    foreach(var touch in BrowseTo(card))yield return touch;
                    if(completed==0){Shot("agility-menu");yield return null;}
                    foreach(var touch in PickTraining(card))yield return touch;
                    Check(page==Page.GamePath&&skill==1&&agilityGame==game,"agility game "+game);
                    if(tier==0){
                        Shot($"tiers-{game}");yield return null;
                        yield return Press(195,395);yield return Release(195,395);
                        Check(page==Page.GamePath&&d.Run==null&&!m.AgilityUnlocked(game,1),"tier prerequisite");
                    }
                    long xp=d.XP;int coins=d.Drops,crystals=d.Crystals;
                    long points=d.Stats[1];
                    double energy=d.Need[2];
                    float cy=282+113*tier;
                    yield return Press(195,cy);yield return Release(195,cy);
                    Check(page==Page.Arcade&&arcadeIndex==1&&arcadeTier==tier&&arcade.Goal==3+2*tier&&d.Run==null,"free aim");
                    for(int f=0;f<300&&d.Run==null;f++)yield return arcade.Demo(dt);
                    Check(d.Run!=null && d.Run.Arcade && d.Run.AgilityGame==game && d.Need[2]==energy-6,"committed gesture");
                    string id=d.Run.Id;
                    if(tier==0){
                        CancelInput();yield return null;
                        Check(arcadePaused,"agility interrupted");
                        yield return Press(195,619);yield return Release(195,619);
                        Check(!arcadePaused && arcade.Progress==0 && d.Run.Id==id,"agility free retry");
                    }
                    int sounds=audioCount;
                    arcadePeak=0;
                    bool sawImpact=false;
                    for(int f=0;f<2100&&page==Page.Arcade;f++){
                        if(!sawImpact&&arcade.ImpactVisible){
                            sawImpact=true;
                            if(tier==0)Shot("award-"+game);
                        }
                        if((tier==0||tier==3)&&(f==12||f==45||f==90))Shot($"play-{game}-{tier}-{f}");
                        yield return arcade.Demo(dt);
                    }
                    Check(sawImpact!=d.Reduced,"hit feedback "+game+"/"+tier);
                    Check(page==Page.Bonus && d.Run.Won && d.Run.Id==id && d.Run.ArcadeScore>0,$"agility win {game}/{tier}");
                    Check(arcadePeak>500 && arcadePeak<64000 && audioCount>sounds,"paint and sound");
                    int score=d.Run.ArcadeScore;
                    Check(m.AgilityClears(game,tier)==0&&m.AgilityBest(game,tier)==0,"unclaimed");
                    for(int f=0;f<44;f++)yield return Press(195,686,f==0);
                    yield return Release(195,686);
                    int units=completed==0?3:1;
                    Check(page==Page.Win && d.Run==null && !m.Reward(id:id),"claim once");
                    Check(m.AgilityClears(game,tier)==1 && m.AgilityBest(game,tier)==score,"agility records");
                    Check(d.Need[2]==energy-6 && d.Stats[1]==points+4*units && d.Drops==coins+5*units &&
                        d.Crystals==crystals+units && d.XP==xp+(completed<4?2:0),"agility economy");
                    Check(d.CampaignWins==route && d.TrainingWins==completed+1,"campaign unaffected");
                    Debug.Log($"PET_AGILITY_GAME game={game} tier={tier} score={score} vertices={arcadePeak} sounds={audioCount-sounds}");
                    if(tier==3){Shot($"won-{game}");yield return null;}
                    completed++;
                }
            }
            Go(Page.Train);yield return null;
            foreach(var touch in BrowseTo(ShelfCount-1))yield return touch;
            Shot("agility-complete");yield return null;
            Debug.Log($"PET_AGILITY_PASS {completed} live stages, {solved} solves, gates, input, retries, audio and rewards");
        }
    }
}
#endif
