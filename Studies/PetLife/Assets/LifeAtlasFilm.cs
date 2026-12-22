#if UNITY_STANDALONE
using System.Collections;
using System.IO;
using UnityEngine;
using static AlienPet.Abyss.PetUI;
using static AlienPet.Abyss.LifeAtlasSamples;
using static UnityEngine.Mathf;

namespace AlienPet.Abyss
{
    public sealed partial class LifeGame
    {
        // QA-only portrait reel. The subject is still the interactive Atlas
        // model. A real press and release trigger its greeting in each E10 shot.
        void AtlasFilmTitle(){
            Card(55,27,280,89,24);
            ui.Text("COghe    ·    "+atlas.Counter,195,52,14,Mint,true);
            ui.Text(atlas.Title,195,85,25,White,true);
            ui.Line(93,663,297,663,2,Rim);
            for(int i=0;i<3;i++){
                int stage=atlas.Jumps[i+1];
                bool active=album==stage;
                float x=93+i*102;
                ui.Dot(x,663,active?8:5,stage<=album?Mint:Dim);
                ui.Text("E"+stage,x,635,active?20:16,active?Mint:Dim,true);
            }
            Card(14,701,362,85);
            AtlasScores(730);
        }

        IEnumerator AtlasTurntable(){
            Check(page==Page.Portrait,"turntable camera");
            int n=0,gestures=0;
            for(int index=0;index<Counts[Families];index++){
                foreach(int stage in new[]{2,5,10}){
                    AtlasSelect(Families,index,stage);
                    Check(m.At(stage).Species==index,"turntable family");
                    // Settle the face before the cut. No intermediate pose is
                    // written to the recording and each shot starts in focus.
                    atlas.CameraArc=stage==2?-27:stage==5?0:27;
                    for(int k=0;k<8;k++)yield return null;
                    int frames=stage==PetLifeModel.MaxStage?70:30;
                    for(int k=0;k<frames;k++){
                        float q=k/(frames-1f);
                        atlas.CameraArc=stage==2?-27*Cos(q*PI*.5f):stage==5?27*Sin(q*PI*.5f):
                            q<.7f?27*Cos(q*PI/.7f):SmoothStep(-27,0,(q-.7f)/.3f);
                        if(stage==PetLifeModel.MaxStage&&k==2){
                            Check(acting==Act.Poke,"E10 greeting");
                            gestures++;
                        }
                        ScreenCapture.CaptureScreenshot(Path.Combine(qa,$"frame-{n++:D4}.png"));
                        if(stage==PetLifeModel.MaxStage&&k==0)yield return Press(195,440);
                        else if(stage==PetLifeModel.MaxStage&&k==1)yield return Release(195,440);
                        else yield return null;
                    }
                }
            }
            for(int k=0;k<6;k++)yield return null;
            Check(n==1560&&gestures==12,"turntable frame count");
            Debug.Log($"PET_TURNTABLE_PASS {n} fps=30 greetings={gestures}");
        }
    }
}
#endif
