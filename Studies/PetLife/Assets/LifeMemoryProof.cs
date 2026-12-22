#if UNITY_STANDALONE
using System.Collections;
using UnityEngine;
using System.IO;
using static UnityEngine.Mathf;

namespace AlienPet.Abyss
{
    public sealed partial class LifeGame
    {
        void CheckPortraitBounds(HybridSkin subject,string label){
            Vector2 lo=Vector2.one*100,hi=-lo;
            CheckSight(subject.Root.GetComponentsInChildren<MeshFilter>(true),ref lo,ref hi);
            float size=Screen.height/(2*world.View.orthographicSize);
            Vector2 c=new Vector2(Screen.width,Screen.height)*.5f;
            var low=ui.Local(c+new Vector2(lo.x,hi.y)*size);
            var high=ui.Local(c+new Vector2(hi.x,lo.y)*size);
            Check(low.x>=2&&high.x<=388&&low.y>192&&high.y<532&&high.x>low.x,
                label+" clipped "+low+" / "+high);
        }
        IEnumerator MemoryProof(){
            d.Age=4;d.Intro=true;m.Save();
            Go(Page.Album);yield return Press(350,48);yield return Release(350,48);
            yield return Press(276,43);yield return Release(276,43);
            Check(!pairedPhoto&&earlierPet==null&&album==0,"no future");
            Go(Page.Home);
            for(int i=0;i<2;i++){PrepareMolt();Check(m.Evolve(),"reach E2");}
            d.Need[0]=53;d.Credit[0]=14;d.XPTime[4]=d.XPTime[5]=d.Now+1-75600;
            yield return null;
            Shot("home");yield return Press(69,44);yield return Release(69,44);
            Check(page==Page.Rest,"care details");Shot("care");yield return null;
            d.Need[0]=79;d.Need[2]=70;
            yield return Press(195,772);yield return Release(195,772);
            yield return Press(190,640);yield return Press(190,421,false);yield return Release(190,421);
            yield return Press(195,750);yield return Release(195,750);
            Check(d.Sleeping,"tucked in");
            yield return Press(195,763);yield return Release(195,763);
            Check(page==Page.Wake,"wake dialog");
            fake+=m.Remaining;m.Tick();yield return null;
            Check(page==Page.Home&&!d.Sleeping,"sleep ends in background");
            d.Recovery=1;d.Soothed=true;d.Need[0]=70;
            Go(Page.Rest);yield return Press(195,718);yield return Release(195,718);
            yield return Press(190,640);yield return Press(190,421,false);yield return Release(190,421);
            yield return Press(195,750);yield return Release(195,750);
            Check(d.Sleeping&&d.Recovery==2,"rest together");
            fake+=3600;m.Tick();yield return null;
            Check(page==Page.Rest&&d.Recovery==3,"second care visit");
            d.Recovery=0;
            PrepareMolt();d.Stats[1]+=d.Stats[0];d.Stats[0]=0;
            Go(Page.Home);yield return null;
            Shot("hint");yield return null;yield return Press(195,215);yield return Release(195,215);
            Check(page==Page.GamePath&&skill==0,"home to missing skill");
            Go(Page.Evolve);yield return null;
            Shot("gate");yield return null;yield return Press(195,752);yield return Release(195,752);
            Check(page==Page.GamePath&&skill==0,"gate to missing skill");
            Go(Page.Evolve);yield return Press(195,790);yield return Release(195,790);
            yield return Press(234,505);yield return Release(234,505);
            Check(page==Page.GamePath&&skill==2,"direct to selected skill");
            Go(Page.Train);yield return Press(344,48);yield return Release(344,48);
            Check(page==Page.Records,"training records");
            yield return Press(195,275);yield return Release(195,275);
            Check(page==Page.Exercise&&skill==0&&lesson==0&&d.Run==null,"records start");
            Go(Page.Records);d.Need[0]=21;yield return Press(195,275);yield return Release(195,275);
            Check(page==Page.Kitchen&&returnToLesson&&d.Run==null,"records respect care");
            d.Need[0]=77;
            yield return Press(188,132);yield return Release(188,132);
            Check(page==Page.Exercise&&skill==0&&lesson==0,"care resume");
            long trialClock=1217376000;
            var preview=LifeAtlasSamples.Grown(clock:()=>trialClock);
            Check(preview.Sleep(),"grown sample nap");
            trialClock+=preview.Remaining;preview.Tick();
            Check(!preview.Data.Sleeping&&preview.Data.Need[2]==100,"grown sample clock");
            m=LifeAtlasSamples.Grown();Go(Page.Home);
            yield return null;Shot("grown");yield return null;
            yield return Press(195,210);yield return Release(195,210);
            Check(pairedPhoto&&earlier==0&&album==PetLifeModel.MaxStage,"grown pet shortcut");
            for(int i=0;i<22;i++)yield return null;
            Shot("then");yield return null;
            int paid=d.Drops;
            string previous=PetPhotoFile.LastPath;
            yield return Press(290,728);yield return Release(290,728);
            for(int i=0;i<20&&previous==PetPhotoFile.LastPath;i++)yield return null;
            string png=PetPhotoFile.LastPath;
            Check(png!=previous&&File.Exists(png),"saved local image");
            var photo=new Texture2D(2,2);
            Check(photo.LoadImage(File.ReadAllBytes(png))&&photo.height*2==photo.width*3,"photo aspect");
            Destroy(photo);
            File.Copy(png,Path.Combine(qa,"export.png"),true);
            yield return Press(42,731);yield return Release(42,731);
            Check(earlier==d.Stage-1&&earlierForm==d.Album[earlier].Body,"last earlier memory");
            for(int i=0;i<152;i++)yield return null;
            Shot("two");yield return null;yield return Press(118,48);yield return Release(118,48);
            Check(!pairedPhoto&&!earlierPet.Root.gameObject.activeSelf,"one specimen");
            Shot("solo");yield return null;
            yield return Press(36,47);yield return Release(36,47);
            Check(page==Page.Album&&album==PetLifeModel.MaxStage&&d.Drops==paid&&earlierPet==null,"cleanup");
            d.Dye=4;
            yield return Press(350,48);yield return Release(350,48);
            Check(ViewedTint()==Pigment(4),"fresh pigment");
            yield return Press(103,797);yield return Release(103,797);
            Check(ViewedTint()==Pigment(d.Album[d.Stage].Dye)&&d.Dye==4,"keep original");
            Go(Page.Evolve);yield return null;
            Shot("apex");yield return Press(195,750);yield return Release(195,750);
            Check(page==Page.Records,"apex records");Shot("records");yield return null;
            yield return Press(39,48);yield return Release(39,48);
            Check(page==Page.Train,"return");Shot("training");yield return null;
            for(int i=0;i<d.Clears.Length;i++)d.Clears[i]=Ranks.Length;
            d.Lessons=int.MaxValue;
            for(int room=PetLifeModel.FirstCampaignLength;room<PetLifeModel.CampaignLength;room++)
                d.SetCampaignClears(room,Ranks.Length);
            d.Rotation=PetLifeModel.CampaignLength-1;
            var campaignTrack=TrackFor(1);
            Check(campaignTrack.Mastered==PetLifeModel.CampaignLength &&
                campaignTrack.Next==PetLifeModel.CampaignLength-1,"all campaign ranks in records");
            Go(Page.Records);yield return null;Shot("mastered");yield return null;
            for(int i=0;i<12;i++){
                m=LifeAtlasSamples.Grown(i);
                Go(Page.Album);OpenPortrait(true);
                for(int j=0;j<6;j++)yield return null;
                Shot("pair-"+i);yield return null;
                for(int former=0;former<=d.Stage;former++){
                    FramePhoto(former<d.Stage,former);
                    for(int angle=0;angle<360;angle+=45){
                        poseAngle=DeltaAngle(0,angle);
                        yield return null;
                        CheckPortraitBounds(pet,"E10 family "+i+" angle "+angle);
                        if(pairedPhoto)CheckPortraitBounds(earlierPet,"E"+former+" family "+i+" angle "+angle);
                    }
                }
                Go(Page.Home);yield return null;
            }
            Debug.Log("PET_MEMORIES_PASS growth XP, recovery, training records, E10, album, PNG, 1056 views");
        }
    }
}
#endif
