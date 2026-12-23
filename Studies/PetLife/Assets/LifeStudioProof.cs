#if UNITY_STANDALONE
using System.Collections;
using System.IO;
using UnityEngine;

namespace AlienPet.Abyss
{
    public sealed partial class LifeGame
    {
        // PET_QA=.../studio-ads uses a 30 Hz clock. PET_STUDIO_FILM=1 also
        // records each finished 2:3 card, starting on the tap release.
        const int StudioFrames=105;
        int studioRecorded;
        IEnumerator RecordStudio(string look){
            string folder=Path.Combine(qa,look);
            Directory.CreateDirectory(folder);
            var center=ui.Pixel(195,388.5f);
            int w=2*Mathf.FloorToInt(195*ui.Unit),h=w/2*3;
            var crop=new Rect(Mathf.RoundToInt(center.x-w*.5f),Mathf.RoundToInt(center.y-h*.5f),w,h);
            var frame=new Texture2D(w,h,TextureFormat.RGB24,false);
            var end=new WaitForEndOfFrame();
            try{
                for(studioRecorded=0;studioRecorded<StudioFrames;studioRecorded++){
                    yield return end;
                    frame.ReadPixels(crop,0,0,false);
                    File.WriteAllBytes(Path.Combine(folder,$"take-{studioRecorded:D5}.png"),frame.EncodeToPNG());
                }
            }finally{Destroy(frame);}
        }

        IEnumerable StudioTake(string look){
            bool film=System.Environment.GetEnvironmentVariable("PET_STUDIO_FILM")=="1";
            float before=studioAt;
            yield return Press(195,390);
            if(film)StartCoroutine(RecordStudio(look));
            yield return Release(195,390);
            Check(studioAt>before && Mathf.Approximately(time,studioAt) && studioOpen,"tap replays "+look);
            for(int f=1;f<StudioFrames;f++){
                if(f==12)Shot(look+"-early");
                if(f==42)Shot(look);
                if(f==72)Shot(look+"-late");
                yield return null;
            }
            Check(!film || studioRecorded==StudioFrames,"complete film "+look);
        }

        IEnumerator CheckStudio(){
            for(int i=0;i<8;i++)yield return null;
            int drops=d.Drops,crystals=d.Crystals;
            string previous=PetPhotoFile.LastPath;
            Go(Page.Album);yield return null;
            yield return Press(350,48);yield return Release(350,48);
            Check(page==Page.Portrait && StudioAllowed && !studioOpen && !ShowBanner,"free portrait");
            d.PendingMolt=d.Album[album];
            Check(!StudioAllowed && !StudioFiles(true),"no studio during incubation");
            d.PendingMolt=null;d.HatchReveal=true;
            Check(!StudioAllowed && !StudioFiles(true),"no studio during reveal");
            d.HatchReveal=false;
            yield return Press(157,730);yield return Release(157,730);
            Check(studioOpen && !StudioUnlocked && studioSet==1 && !studioCoral,"studio preview");
            foreach(var input in StudioTake("first-light"))yield return input;
            yield return Press(71,791);yield return Release(71,791);
            Check(studioCoral,"second frame");
            foreach(var input in StudioTake("coral"))yield return input;
            float played=studioAt;
            yield return Press(195,390);yield return Press(135,390,false);yield return Release(135,390);
            Check(Mathf.Abs(poseAngle)>30 && !poseHeld && studioAt==played,"drag turns without replay");
            yield return Press(135,390);yield return Press(195,390,false);yield return Release(195,390);
            Check(Mathf.Abs(poseAngle)<1,"turn back to front");
            yield return Press(263,795);yield return Release(263,795);
            Check(studioConfirm && !StudioUnlocked,"first light confirmation");
            Shot("studio-confirm");yield return null;
            yield return Press(273,795);yield return Release(273,795);
            Check(!studioConfirm && !StudioUnlocked && PetPhotoFile.LastPath==previous,"cancel keeps locked");
            for(int i=1;i<=2;i++){
                yield return Press(68+i*123,726);yield return Release(68+i*123,726);
                Check(studioSet==i && !StudioUnlocked,"independent sets");
                yield return Press(263,795);yield return Release(263,795);
                yield return Press(94,795);yield return Release(94,795);
                Check(StudioUnlocked && !studioConfirm,"local demo unlock");
            }
            foreach(var input in StudioTake("tide"))yield return input;
            Check(PetPhotoFile.LastPath==previous && !takingPhoto,"no implicit save");
            played=studioAt;
            yield return Press(71,791);yield return Release(71,791);
            Check(studioAt>played && tideKiss && Mathf.Abs(poseAngle)<1,"bubble kiss");
            foreach(var input in StudioTake("kiss"))yield return input;
            yield return Press(195,390);yield return Release(195,390);
            for(int i=0;i<41;i++)yield return null;
            yield return Press(135,45);yield return Release(135,45);
            var held=pet.Root.localRotation;
            var place=pet.Root.position;
            float beat=sceneBeat;
            for(int i=0;i<10;i++)yield return null;
            Check(frozenStudio && sceneBeat==beat && pet.Root.position==place && pet.Root.localRotation==held,"still frame");
            yield return Press(195,390);yield return Press(135,390,false);yield return Release(135,390);
            Check(frozenStudio && sceneBeat==beat && Quaternion.Angle(held,pet.Root.localRotation)>30,"frozen turn");
            yield return Press(135,390);yield return Press(195,390,false);yield return Release(195,390);
            Check(frozenStudio && sceneBeat==beat && Mathf.Abs(poseAngle)<1,"framing restored");
            Shot("freeze");yield return null;
            yield return Press(263,795);yield return Release(263,795);
            for(int i=0;i<20 && previous==PetPhotoFile.LastPath;i++)yield return null;
            string png=PetPhotoFile.LastPath;
            Check(png!=previous && File.Exists(png) && Path.GetDirectoryName(png)==Path.Combine(qa,"COghe"),"local studio PNG");
            var photo=new Texture2D(2,2);
            try{
                Check(photo.LoadImage(File.ReadAllBytes(png)) && photo.width==2*Mathf.FloorToInt(195*ui.Unit)
                    && photo.height*2==photo.width*3,"cropped 2:3 studio card");
            }finally{Destroy(photo);}
            File.Copy(png,Path.Combine(qa,"export.png"),true);
            while(time<until)yield return null;
            yield return Press(135,45);yield return Release(135,45);
            Check(!frozenStudio && sceneBeat>beat,"resume");
            d.Reduced=true;
            yield return Press(195,390);yield return Release(195,390);
            for(int i=0;i<41;i++)yield return null;
            Shot("tide-reduced");yield return null;
            d.Reduced=false;
            yield return Press(70,725);yield return Release(70,725);
            yield return Press(71,791);yield return Release(71,791);
            Check(studioSet==0 && StudioUnlocked && tideKiss && studioCoral,"free portrait keeps variants");
            studioOwned=0;
            yield return Press(280,41);yield return Release(280,41);
            Check(studioOwned==3,"restore both sets");
            yield return Press(39,48);yield return Release(39,48);
            Check(page==Page.Portrait && !studioOpen,"back to free portrait");
            yield return Press(157,730);yield return Release(157,730);
            Check(studioOpen && StudioUnlocked && studioSet==1,"reopen owned studio");
            foreach(int age in new[]{0,1,2,4}){
                d.Age=age;yield return null;
                yield return Press(157,730);yield return Release(157,730);
                Check(!studioOpen && !StudioAllowed && !StudioFiles(true) && !ShowBanner,"protected profile "+age);
            }
            d.Age=3;yield return null;
            yield return Press(39,48);yield return Release(39,48);
            Check(page==Page.Album && !StudioAllowed && d.Drops==drops && d.Crystals==crystals,"free album return");
            while(d.Stage<PetLifeModel.MaxStage){
                SeedMoltRoute(d);
                var g=m.Goal;d.PetDay=m.NextMoltDay;d.XP=g.XP;d.Drops=g.Drops;d.Crystals=g.Crystals;d.Wins=g.Fresh;
                for(int k=0;k<4;k++){d.Stats[k]=System.Math.Max(g.Min,d.Stats[k]);d.Need[k]=95;}
                d.Stats[1]+=System.Math.Max(0L,g.Total-m.Total);
                Check(m.Evolve(),"grow for portrait");
            }
            foreach(int level in new[]{0,2,PetLifeModel.MaxStage}){
                album=level;
                OpenPortrait();yield return null;
                OpenStudio();yield return null;
                for(int i=0;i<42;i++)yield return null;
                Shot("dawn-E"+level);yield return null;
                yield return Press(318,726);yield return Release(318,726);
                for(int i=0;i<42;i++)yield return null;
                Shot("reef-E"+level);yield return null;
                BackToAlbum();yield return null;
            }
            Go(Page.Home);until=0;yield return null;
            Debug.Log("PET_STUDIO_PASS preview, cancel, 2 local unlocks, restore, replay, freeze, turn, export, protected profiles, E0/E2/E4/E10");
        }
    }
}
#endif
