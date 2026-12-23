#if UNITY_STANDALONE
using System.Collections;
using UnityEngine;
using static UnityEngine.Mathf;

namespace AlienPet.Abyss
{
    public sealed partial class LifeGame
    {
        // Drive the real Home frame, its camera, touch ownership and care ledger.
        // PET_QA uses an isolated model with a fixed clock and no disk save.
        IEnumerator RoamProof(){
            d.Age=4;d.Intro=true;m.Save();
            foreach(int stage in new[]{0,PetLifeModel.MaxStage}){
                while(d.Stage<stage){PrepareMolt();Check(m.Evolve(),"test evolution");}
                d.Need[3]=47;
                Go(Page.Home);
                float left=195,right=195,last=195,peak=0;
                bool leftTurn=false,rightTurn=false,huntSeen=false,tongueSeen=false,sneezeSeen=false;
                bool rearGrip=false,frontGrip=false,extension=false;
                long xp=d.XP;
                for(int i=0;i<60*14;i++){
                    yield return null;
                    var foot=ui.Local(world.View.WorldToScreenPoint(pet.Root.position));
                    var face=ui.Local(world.View.WorldToScreenPoint(pet.Root.TransformPoint(pet.MouthLocal)));
                    Check(page==Page.Home&&pet.Vertices>0&&pet.Root.localScale.y>0,"home model");
                    Check(Abs(foot.y-516)<1&&Abs(foot.x-px)<1,"foot and input agree");
                    Check(face.x>32&&face.x<358&&face.y>260&&face.y<546,"face safe zone");
                    float step=Abs(px-last);
                    peak=Max(step,peak);
                    Check(step<150*dt+.2f,"abrupt displacement");
                    if(!roam.Walking)Check(step<.01f,"drifting at rest");
                    if(roam.Walking){
                        float phase=roam.Phase,index=Floor(roam.Stride);
                        float pull=(roam.To-roam.From)/roam.Steps;
                        Check(CrawlSpread>=0&&CrawlSpread<=.13f,"sole stretch bounded");
                        if(phase>.1f&&phase<.25f){
                            float tail=roam.X-roam.Side*roam.Spread;
                            Check(Abs(tail-(roam.From+index*pull))<.01f,"rear grip planted");
                            rearGrip=true;
                        }
                        if(phase>.75f&&phase<.9f){
                            float lead=roam.X+roam.Side*roam.Spread;
                            Check(Abs(lead-(roam.From+(index+1)*pull))<.01f,"front grip planted");
                            frontGrip=true;
                        }
                        if(phase>.44f&&phase<.56f&&CrawlSpread>.05f)extension=true;
                    }else Check(CrawlSpread==0,"no residual spread at stop");
                    left=Min(left,px);right=Max(right,px);last=px;
                    // Drive runs after petTurn has reset for the next frame.
                    // Read the rendered model's -Z facing relative to the lens.
                    float facing=Vector3.Dot(-pet.Root.forward,world.View.transform.right);
                    if(roam.Walking&&roam.Phase>.35f&&roam.Phase<.5f&&facing*roam.Side>Sin(19*Deg2Rad)){
                        if(!leftTurn&&!rightTurn)Shot($"e{stage}-pull");
                        if(roam.Side<0)leftTurn=true;else rightTurn=true;
                    }
                    if(!huntSeen&&roam.Hunting&&roam.Time>.97f){
                        Shot($"e{stage}-hunt");huntSeen=true;
                    }
                    if(!tongueSeen&&roam.Hunting&&symbiosis.z>.79f){
                        Shot($"e{stage}-taste");tongueSeen=true;
                    }
                    if(!sneezeSeen&&roam.Hunting&&roam.Time>3.47f&&pet.ClosedEyes>.65f){
                        Shot($"e{stage}-sneeze");sneezeSeen=true;
                    }
                    if(roam.Act==PauseAct.Listen&&!roam.Walking&&roam.Time>.74f)break;
                }
                float extent=stage==0?77:30;
                Check(left<=195-extent&&right>=195+extent,"crawl both ways");
                Check(leftTurn&&rightTurn,"face into both directions of travel");
                Check(rearGrip&&frontGrip&&extension,"separate grips and extension");
                Check(huntSeen&&tongueSeen&&sneezeSeen,"focus, taste, sneeze");
                Check(d.Need[3]==47&&d.XP==xp&&d.Run==null,"animation must not earn care");
                Shot($"e{stage}-listen");yield return null;
                Debug.Log($"PET_ROAM E{stage} left={left:F1} right={right:F1} peak={peak:F2}");

                // Touch during an active pull. The tip comes to the finger and
                // exactly one stroke is credited even with a long follow-through.
                for(int i=0;i<300&&!roam.Walking;i++)yield return null;
                for(int i=0;i<80&&roam.Stride<.56f;i++)yield return null;
                Check(roam.Walking,"interruptible crossing");
                float x=px,dir=Sign(195-px),spread=CrawlSpread;
                yield return Press(x,432);
                Check(acting==Act.Poke&&drag==Stroking&&px==x&&d.Need[3]==47,"tap on moving pet");
                Check(CrawlSpread>0&&CrawlSpread<spread,"extended sole recoils gradually after touch");
                for(int i=1;i<=20;i++){
                    var move=Press(x+dir*i*6,432,false);
                    move.DX=dir*6;
                    yield return move;
                    Check(Abs(px-x)<.01f&&Abs(tilt)<.001f,"anchored petting");
                }
                Check(CrawlSpread==0,"interrupted pull fully relaxed");
                Check(acting==Act.Cuddle&&drag==Hugged&&d.Need[3]==67,"single cuddle");
                Shot($"e{stage}-cuddle");yield return Release(x+dir*120,432);
                Check(drag==-1&&d.Need[3]==67,"release");
                for(int i=0;i<37;i++)yield return null;
                Check(gainNeed==3 && gainText=="Joy  +20" && pet.PetFace.w>.65f,"cuddle smile and actual gain");
                Shot($"e{stage}-happy");
                yield return Press(8,350);
                var turnRoom=Press(48,350,false);turnRoom.DX=40;yield return turnRoom;
                Check(tilt>.1f&&drag<0&&acting==Act.Cuddle,"empty space turns lab");
                yield return Release(48,350);

                // One long scratch crossing from one cheek to the other.
                // Follow the hand without moving the root or paying per pass.
                Go(Page.Home);d.Need[3]=41;
                for(int i=0;i<8;i++)yield return null;
                yield return Press(145,423);
                var across=Press(249,423,false);across.DX=104;
                yield return across;
                for(int i=0;i<90;i++)yield return Press(249,423,false);
                Check(pet.PetSkull.x>.052f&&px==195,"leans into right cheek");
                for(int i=0;i<94;i++)yield return Press(141,423,false);
                Check(pet.PetSkull.x<-.052f&&d.Need[3]==61&&px==195,"follows left, no repeat award");
                yield return Release(141,423);
                for(int i=0;i<42;i++)yield return null;
                Check(pet.PetSkull.y>.035f&&pet.Tissue.Pressure.magnitude<.005f,"chin lifts after release");

                d.Reduced=true;Go(Page.Home);
                for(int i=0;i<200;i++){
                    yield return null;
                    Check(px==195&&!roam.Walking&&!roam.Hunting&&CrawlSpread==0&&pet.Coil==0&&pet.Reach==0,"reduced motion");
                }
                d.Reduced=false;
            }
            d.Recovery=1;Go(Page.Home);
            for(int i=0;i<210;i++){
                yield return null;
                Check(px==195&&!roam.Walking&&!roam.Hunting,"recovering pet rests");
            }
            Shot("tired");yield return null;
            d.Recovery=0;d.Need[3]=9;Go(Page.Home);
            for(int i=0;i<300;i++){
                yield return null;
                if(roam.Act==PauseAct.Chase&&roam.Time>1.14f)break;
            }
            Check(!roam.Hunting&&pet.PetTorso.y>.7f&&pet.PetMouth.y<0,"lonely pet pouts");
            Shot("lonely");yield return null;
            yield return Press(60,610);
            Check(page==Page.Kitchen,"meter still works");
            Debug.Log("PET_ROAM_PASS E0/E10 left and right, foot, hunt, touch, cuddle, camera, rest and mood");
        }
    }
}
#endif
