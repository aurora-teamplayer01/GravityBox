#if UNITY_STANDALONE
using System.Collections;
using UnityEngine;

namespace AlienPet.Abyss
{
    public sealed partial class LifeGame
    {
        void CheckVaultAndBridge(){
            foreach(int hz in new[]{30,60,120}){
                float step=1f/hz;
                int paid=0,relays=0;
                var g=new CandyVault(0,3);
                g.Pay=()=>++paid==1;
                g.Feedback=cue=>{if(cue=="relay")relays++;};
                g.Step(step,Press(180,250));
                g.Step(step,Press(120,332,false));g.Cancel();
                g.Step(step,Release(30,820));
                Check(!g.Started&&g.Progress==0&&paid==0,"cancelled launch");
                for(int f=0;f<65*hz&&!g.Won;f++){
                    int old=g.Progress;
                    g.Step(step,g.Demo(step));
                    if(g.Progress!=old){
                        Check(relays>0,"drum lock bypass");relays=0;
                    }
                }
                Check(g.Won&&paid==1,"multi-shot lock recovery");
                var bridge=new LivingBridge(0,2);
                paid=0;
                bridge.Pay=()=>++paid==1;
                void Tap(int x,int y){
                    bridge.Step(step,Press(x,y));bridge.Step(step,Release(x,y));
                }
                Tap(310,535);
                Check(paid==0 && bridge.Hint.Contains("bolt"),"unpowered fork");
                Tap(70,535);
                Tap(335,658);
                Tap(310,535);
                Check(paid==1 && bridge.Hint.Contains("bolt"),"undo must relock");
                for(int f=0;f<65*hz&&!bridge.Won;f++)bridge.Step(step,bridge.Demo(step));
                Check(bridge.Won && paid==1,"relay recovery");
            }
            Debug.Log("PET_LINKS_PASS cancel, drum locks, wrong fork, undo and recovery at 30/60/120 Hz");
        }

#if UNITY_STANDALONE_OSX
        // This route uses the same isolated model as the Mac launcher. Open
        // every type of card and play the last challenge with real touches.
        IEnumerator MiniLabProof(){
            m=PetLifeModel.MiniGameLab();Go(Page.Train);
            bool film=qa.EndsWith("mini-reel");
            int checkedCount=0;
            for(int card=0;card<ShelfCount;card++){
                yield return null;
                foreach(var touch in PickTraining(card))yield return touch;
                yield return null;
                bool game=page==Page.GamePath;
                int count=game?PetLifeModel.ArcadeTiers:7;
                Check(game||page==Page.Map,"mini lab card "+card);
                for(int j=0;j<count;j++)Check(game?GameUnlocked(j):m.Unlocked(skill,j),"all slots enabled");
                checkedCount+=count;
                Shot($"card-{card}");yield return null;
                float y=game?621:759;
                yield return Press(178,y);yield return Release(178,y);
                Check(page==(game?Page.Arcade:Page.Exercise),"start from catalogue "+card);
                int take=0;
                for(int f=0;f<70*Time.captureFramerate && (page==Page.Arcade||page==Page.Exercise);f++){
                    if(film){
                        int start=card switch{0=>220,1=>14,2=>5,3=>65,6=>27,7=>25,8=>50,_=>10};
                        if(f>=start && take<126)Shot($"mini-{card}-{take++:D4}");
                    }else if(f==50||f==165||f==350||f==600)Shot($"play-{card}-{f}");
                    yield return game?arcade.Demo(dt):exercise.Demo(dt);
                }
                Check(page==Page.Win && d.Run==null && d.Need[2]==100,"practice finish "+card);
                yield return null;
                yield return Press(195,724);yield return Release(195,724);
                Check(page==Page.Train,"back to catalogue "+card);
                Debug.Log($"PET_LAB_CARD {card} passed");
            }
            Check(checkedCount==57,"complete Mini games shelf");
            Debug.Log("PET_LAB_PASS 57 open, 12 playable finals, isolated rewards and return");
        }
#endif
    }
}
#endif
