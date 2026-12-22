#if UNITY_STANDALONE
using System.Collections;
using UnityEngine;

namespace AlienPet.Abyss
{
    public sealed partial class LifeGame
    {
        // Exercise live screen hit testing and normal touch handlers. The
        // simulation pass deliberately has no camera, pet, sounds or HUD.
        int arcadePeak;
        IEnumerator ArcadeProof(){
            Check(page==Page.Arcade && arcade==null,"preview boot");
            for(int i=0;i<8;i++)yield return null;
            Shot("menu");yield return null;
            foreach(var group in new[]{Chirps,Melody,Effects})foreach(var name in group){
                var clip=Clip(name);
                Check(clip&&clip.samples>0&&clip.loadState==AudioDataLoadState.Loaded,"clip "+name);
            }
            yield return Press(191,222);yield return Release(191,222);
            Check(audioCount>1,"pet sound");
            yield return Press(349,43);yield return Release(349,43);
            int muted=audioCount;
            yield return Press(191,222);yield return Release(191,222);
            Check(!d.Sound&&audioCount==muted,"muted touch");
            yield return Press(349,43);yield return Release(349,43);
            Check(d.Sound&&audioCount>muted,"unmute");
            int tests=0;
            for(int n=0;n<4;n++){
                foreach(int hz in new[]{13,15,30,60,90,120})for(int seed=0;seed<(n==1?40:8);seed++){
                    float delta=1f/hz;
                    var g=MakeArcade(n,seed);
                    g.Reduced=(seed&1)!=0;
                    if(seed%2==1 && n!=1){
                        g.Step(delta,Press(168,365));
                        g.Cancel();g.Step(delta,Release(386,803));
                        Check(g.Progress==0,"cancel cannot grant progress");
                    }
                    int progress=0;
                    for(int tick=0;tick<hz*65&&!g.Won;tick++){
                        var input=g.Demo(delta);
                        g.Step(delta,input);
                        Check(g.Progress>=progress&&g.Progress<=g.Goal&&g.Score>=0,"progress");
                        Check(float.IsFinite(g.X+g.Y+g.Size+g.Stretch)&&g.Size>0&&g.Stretch>0,"pose");
                        progress=g.Progress;
                    }
                    Check(g.Won&&g.Progress==g.Goal&&g.Score>0,$"solver {n} {hz} seed={seed} got={g.Progress}");
                    tests++;
                }
                float x=100+n%2*182,y=420+n/2*176;
                yield return Press(x,y);yield return Release(x,y);
                Check(arcade!=null&&arcadeIndex==n,"card "+n);
                yield return null;Shot("open-"+n);yield return null;
                yield return Press(183,458);
                CancelInput();
                yield return Release(307,630);
                Check(arcadePaused&&!arcade.Won,"interrupt");
                yield return Press(192,545);yield return Release(192,545);
                Check(!arcadePaused,"continue");
                var prior=arcade;
                yield return Press(200,807);yield return Release(200,807);
                Check(arcade!=prior&&arcade.Progress==0,"reset");
                yield return Press(41,43);yield return Release(41,43);
                Check(arcadePaused,"pause");
                yield return Press(196,618);yield return Release(196,618);
                Check(!arcadePaused && arcade.Progress==0,"pause restart");
                arcadePeak=0;
                int samples=0,cues=audioCount;
                for(int tick=0;tick<2000&&!arcade.Won;tick++){
                    if(tick==10||tick==27||tick==59||tick==141||tick==330||tick==436||tick==573)
                        Shot("game-"+n+"-"+tick);
                    yield return arcade.Demo(dt);
                    samples++;
                }
                Check(arcade.Won&&arcadeBest[n]==arcade.Score&&audioCount>cues+2,"win "+n);
                Check(arcadePeak>500&&arcadePeak<64000,"canvas budget");
                Debug.Log($"PET_ARCADE_GAME {n} points={arcade.Score} frames={samples} cues={audioCount-cues} maxUI={arcadePeak}");
                for(int tick=0;tick<38;tick++)yield return null;
                Shot("win-"+n);yield return null;
                if(n==0){
                    yield return Press(195,620);yield return Release(195,620);
                    Check(arcadeIndex==1&&arcade.Progress==0,"next game");
                    yield return Press(41,43);yield return Release(41,43);
                    yield return Press(200,708);yield return Release(200,708);
                    Check(arcade==null,"next to lobby");
                    continue;
                }
                yield return Press(195,548);yield return Release(195,548);
                Check(arcadeSeed==1 && arcade.Score==0,"remix");
                yield return Press(41,43);yield return Release(41,43);
                yield return Press(195,706);yield return Release(195,706);
                Check(arcade==null,"lobby");
            }
            Check(d.Wins==0&&d.XP==0&&d.Run==null&&d.Age==0&&d.Need[2]==90,"no save or energy");
            Shot("best");yield return null;
            Debug.Log($"PET_ARCADE_PASS {tests} solves + four player paths, audio, mute, cancel, pause, restart and remix");
        }
    }
}
#endif
