using System.IO;
using UnityEngine;
using static UnityEngine.Mathf;
using static AlienPet.Abyss.PetUI;

namespace AlienPet.Abyss
{
    public sealed partial class LifeGame
    {
        bool albumCamera,studioOpen,studioConfirm,studioCoral;
        int studioSet,studioOwned,studioMock;
        float studioAt;
        bool StudioAllowed=>albumCamera && StudioAudience && d.Stage>=2 && !d.Incubating && !d.HatchReveal;
        bool StudioUnlocked=>studioSet==0 || (studioOwned&studioSet)!=0;
        static readonly string[] Scenes={"Original","First Light","Tide"};

#if !PET_PLAY
        // Two local demo flags only. There is no receipt, account or real purchase.
        // Separate files mean a failed second unlock cannot damage the first.
        bool ResetStudio()=>StudioFiles(false,true);
        bool StudioFiles(bool add,bool reset=false){
            if(reset?!AdAudience:!StudioAllowed)return false;
            try{
                if(qa!=null){
                    if(reset)studioMock=0;
                    else if(add)studioMock|=studioSet;
                    studioOwned=studioMock;
                }else{
                    string dir=Path.Combine(Application.persistentDataPath,"AdLab");
                    if(add)Directory.CreateDirectory(dir);
                    int known=0;
                    for(int i=1;i<=2;i++){
                        string path=Path.Combine(dir,i==1?"firstlight.demo":"tide.demo");
                        if(reset && File.Exists(path))File.Delete(path);
                        else if(add && studioSet==i)File.WriteAllText(path,"demo");
                        if(File.Exists(path) && File.ReadAllText(path)=="demo")known|=i;
                    }
                    studioOwned=known;
                }
                return !add || StudioUnlocked;
            }catch(System.Exception ex) when(ex is IOException or System.UnauthorizedAccessException){
                studioOwned=0;
                return false;
            }
        }

#endif
        // Freeze the stage clock and the live mesh together. A frozen portrait
        // can still turn around its vertical axis for framing before export.
        bool frozenStudio,tideKiss;
        float studioAge,sceneBeat,heldAngle;
        Quaternion heldRotation;
        bool InStudio=>page==Page.Portrait && studioOpen && studioSet>0;

        void OpenStudio(){
            studioSet=1;studioOpen=true;studioConfirm=studioCoral=tideKiss=false;
            StudioGreeting();
#if !PET_PLAY
            if(!StudioFiles(false))Say("Could not load local demo sets.","creature_hm",false);
#endif
        }
        void StudioGreeting(){
            studioAt=time;
            studioAge=sceneBeat=0;
            frozenStudio=false;
            if(studioSet==0){React(Act.Peek);return;}
            Sound(studioSet==2?(tideKiss?"creature_curious_1":"creature_hi"):studioCoral?"mbox_7":"mbox_4",.31f);
        }
        void FreezeStudio(){
            frozenStudio=!frozenStudio;
            if(frozenStudio){
                heldAngle=poseAngle;
                heldRotation=pet.Root.localRotation;
            }else studioAt=time-studioAge;
        }
        void StudioControls(){
#if !PET_PLAY
            if(studioConfirm){
                Title(studioSet==1?"First Light   ·   $1.99":"Tide   ·   $3.99");
                Caption("Demo only   ·   Keep locally   ·   No charge",725,LabelUI);
                if(Button("Unlock demo",16,770,175,50,HoneyUI)){
                    studioConfirm=false;
                    if(StudioFiles(true))Sound("creature_hi",.34f);
                    else Say("Not saved. Try again.","creature_hm",false);
                }
                if(Button("Cancel",202,770,172,50))studioConfirm=false;
                return;
            }
#endif
            if(InStudio && !d.Reduced){
                if(Button(frozenStudio?"Play":"Freeze",76,22,131,50,frozenStudio?Mint:default))FreezeStudio();
            }else ui.Text("Studio",145,46,23,LabelUI,true);
#if PET_PLAY
            if(InStudio)ui.Text("Preview",292,47,17,LabelUI,true);
#else
            if(Button("Restore local",222,22,151,50)){
                if(!StudioFiles(false))Say("Could not restore.","creature_hm",false);
                else Say(studioOwned==0?"No demo sets on this device.":"Local demo sets restored.");
            }
#endif
            ui.Text(InStudio&&!d.Reduced?"Tap to replay   ·   Drag to turn":"Drag to turn",195,84,13,White,true);
            for(int i=0;i<3;i++)
                if(Button(Scenes[i],14+123*i,702,115,49,i==studioSet?Mint:default)){
                    studioSet=i;StudioGreeting();
                }
            string alternate=studioSet switch{
                1=>studioCoral?"Star chase":"Heart nova",
                2=>tideKiss?"Reef dance":"Bubble kiss",
                _=>"Face front"
            };
            if(Button(alternate,14,770,142,50)){
                if(studioSet==1)studioCoral=!studioCoral;
                else if(studioSet==2){tideKiss=!tideKiss;poseAngle=0;}
                else poseAngle=0;
                StudioGreeting();
            }
            if(StudioUnlocked){
                if(Button("Save photo",167,770,208,50,HoneyUI)){
                    takingPhoto=true;StartCoroutine(PrintPhoto());
                }
            }
#if PET_PLAY
            else if(Button("Original portrait",167,770,208,50,HoneyUI)){studioSet=0;StudioGreeting();}
#else
            else if(Button(studioSet==1?"Demo   ·   $1.99":"Demo   ·   $3.99",167,770,208,50))
                studioConfirm=true;
#endif
        }
        void StudioFrame(){
            bool tide=studioSet==2;
            if(!frozenStudio){
                float previous=studioAge;
                studioAge=Max(0,time-studioAt);
                if(!d.Reduced && !studioConfirm){
                    if(previous<.58f && studioAge>=.58f)Sound(tide?"creature_pop":studioCoral?"mbox_4":"mbox_7",.26f);
                    if(previous<1.37f && studioAge>=1.37f)Sound(tide||studioCoral?"creature_hi":"creature_happy",.34f);
                    if(tide && tideKiss && previous<2.14f && studioAge>=2.14f)Sound("creature_pop",.28f);
                }
            }
            sceneBeat=d.Reduced?1.35f:studioAge;
            float t=sceneBeat;
            float gleam=Wave(t,.35f,1.39f,2.42f);
            float hold=HoldPose(t,.27f,1.12f,1.66f,2.93f);
            float heading=Sin(poseAngle*Deg2Rad);
            float space=1-.45f*Ramp(album,4,10);
            float bob=d.Reduced?0:Sin(t*2.3f)*(tide?8:3);
            py=485-(tide?10:0)-bob;
            px=195+(tide?-1:1)*space*(12*hold+4*Sin(t*2.1f));
            factor*=1+.036f*hold;
            world.Studio(studioSet,new Vector4(t,heading,gleam,tide?2:studioCoral?1:0),
                new Vector4(px-195,74-19*gleam,.64f-.44f*gleam,hold));
            if(tide)ReefShow(t,gleam,heading);
            else SunriseShow(t,gleam,heading);
            PrintStudioTrim(t,tide);
        }

        void StudioPose(ref Pose q){
            float t=sceneBeat;
            bool sea=studioSet==2;
            float aim=HoldPose(t,.03f,.38f,1.35f,2.26f);
            float wind=Wave(t,.05f,.39f,.68f);
            float reach=Wave(t,.42f,.77f,1.21f);
            float beat=Wave(t,1.04f,1.40f,1.94f);
            float cheer=Wave(t,1.56f,1.96f,2.39f);
            float side=sea?1:-1;
            // A loaded crouch, ballistic leap and damped landing for the sky.
            // In the reef the upward stroke continues into a buoyant glide.
            float jump=Clamp01((t-.52f)/1.26f);
            float air=4*jump*(1-jump);
            float land=Wave(t,1.68f,1.86f,2.14f);
            float drift=Sin(t*2.64f);
            float high=1-.49f*Ramp(album,4,10);
            float target=sea?.91f:Clamp((CometPoint(t,studioCoral).x-195)*.008f,-1,1);
            q.gaze=Lerp(q.gaze*.3f,target,aim);
            q.up=.22f+.66f*aim-.42f*land;
            q.nod=6*beat-7*wind;
            q.roll=side*(8*aim-11*cheer+2*drift);
            q.twist=side*(10*reach-8*cheer);
            q.tip=side*.047f*aim;
            q.gape=.1f+.32f*aim+.32f*beat;
            q.swell=.62f*wind+.56f*land;
            q.flare=.27f+.72f*Max(reach,beat);
            q.Squeeze(.25f*wind+.98f*cheer);
            q.Beam(.47f*aim+.32f*cheer);
            if(sea){
                q.jump=high*(Wave(t,.43f,1.28f,2.47f)*38-9*wind);
                q.lean=5*drift+5*aim;
                q.squash=.07f*reach-.084f*wind+.052f*drift;
                if(tideKiss){
                    q.purse=HoldPose(t,.54f,.82f,1.38f,1.72f);
                    q.cheeks=.87f*q.purse;q.gape*=1-.79f*q.purse;
                    q.smile*=1-q.purse;
                }
            }else if(studioCoral){
                // A bashful double take, rosy cheeks and two little skips.
                float skip=Wave(t,.3f,.63f,.96f);
                float leap=Wave(t,.98f,1.41f,1.92f);
                float snuggle=Wave(t,1.64f,2.02f,2.59f);
                q.jump=high*(22*skip+49*leap);
                q.roll=12*skip-12*leap+10*snuggle;
                q.twist=18*skip-13*leap;
                q.squash=.09f*skip-.16f*Wave(t,.77f,.98f,1.17f)+.06f*leap-.12f*snuggle;
                q.nod=7*skip-6*leap-11*snuggle;
                q.blush=Clamp01(.68f*skip+leap+snuggle);
                q.cheeks=.67f*snuggle+.42f*leap;
                q.gape=.08f+.62f*leap;
                q.Squeeze(.94f*skip+snuggle);
            }else{
                q.jump=high*(55*air+9*Wave(t,1.93f,2.1f,2.31f));
                q.lean=-7*reach+7*beat-3*land;
                q.squash=-.20f*wind+.14f*reach-.15f*land+.045f*Wave(t,1.92f,2.1f,2.44f);
            }
        }
    }
}
