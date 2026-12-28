using UnityEngine;
using static UnityEngine.Mathf;
using static AlienPet.Abyss.PetUI;

namespace AlienPet.Abyss
{
    public sealed partial class LifeGame
    {
        // A private keepsake, built only from memories already earned in the
        // selected album entry. No account, birth key, device ID or network.
        static readonly string[] PortraitNames={
            "Titan","Manta","Oracle","Guardian","Stag","Sentinel",
            "Behemoth","Moth","Serpent","Nautilus","Eclipse"
        };
        static readonly string[] SpeciesNames={
            "Titan","Leviathan","Eclipse","Kraken","Mantis","Behemoth",
            "Spectre","Stag","Watcher","Manta","Hydra","Swarm"
        };
        internal static string SpeciesName(int species)=>
            (uint)species<SpeciesNames.Length?SpeciesNames[species]:"COghe";

        // The title describes an earned silhouette, never a predicted one.
        internal static string FormTitle(Lineage form){
            if(form.Stage==0)return form.Classic?"COghe":"Hatchling";
            if(form.Species>=0){
                // The first pair of buds can still develop into another
                // species during the owner's first free training period.
                if(form.Stage==1)return "Fledgling";
                string mark=form.Mutation switch{
                    1=>"Twin",2=>"Ember",3=>"Orbit",4=>"Inverse",5=>"Mirror",6=>"Umbra",
                    _=>form.Hybrid switch{0=>"Iron",1=>"Swift",2=>"Prism",3=>"Stone",_=>""}
                };
                string name=SpeciesName(form.Species);
                return mark.Length==0?name:mark+" "+name;
            }
            var o=new PetAnatomy(form);
            string epithet=o.Antlers>0&&o.Gills>0?"Reef":o.Arms>0&&o.Plumes>0?"Tempest":
                o.Arms>0&&o.Antlers>0?"Coral":o.Arms>0&&o.Gills>0?"Deep Sea":
                o.Antlers>0?"Crowned":o.Gills>0?"Tidal":o.Arms>0?"Abyssal":
                o.Spines>0?"Thorn":o.Plumes>0?"Aurora":form.Stance%2==1?"Rising":"Iron";
            return epithet+" "+PortraitNames[o.Build];
        }
        float poseAngle,startPose;
        // The existing gallery uses the full-height pedestal. The printed
        // area on personal portraits sits between the two strips of controls.
        float portraitEdge=544;
        bool poseHeld,pairedPhoto,currentGlow,takingPhoto;
        string formName,formStage,earlierName,earlierStage,photoDetail,photoHistory,portraitTitle,portraitThen;
        float growthSpan,earlierX,laterX;
        Color formColour;
        int earlier;
        HybridSkin earlierPet;
        Lineage earlierForm;

        void OpenPortrait(bool compare=false){
            albumCamera=page==Page.Album;
            Lineage form=d.Album[album].Body;
            formName=FormTitle(form);
            formStage="E"+album;
            formColour=album==0?Mint:tones[form.Main];
            currentGlow=album==d.Stage;
            poseAngle=0;poseHeld=false;
            portraitEdge=484;
            Go(Page.Portrait);
            FramePhoto(compare,0);
        }

        void FramePhoto(bool pair,int index){
            pairedPhoto=pair&&album>0;
            earlier=pairedPhoto?Clamp(index,0,album-1):0;
            if(earlierPet!=null)earlierPet.Root.gameObject.SetActive(pairedPhoto);
            earlierStage="E"+earlier;
            portraitTitle=pairedPhoto?"THEN   &   NOW":"EVOLUTION   /   "+formStage;
            portraitThen="Then  "+earlierStage;
            earlierName=FormTitle(d.Album[earlier].Body);
            growthSpan=Clamp01((album-earlier-1)/7f);
            earlierX=Lerp(104,80,growthSpan);
            laterX=Lerp(286,254,growthSpan);
            photoHistory=FormHistory(d,d.Album[album].Body);
            long days=System.Math.Max(0,d.Album[album].When-d.Album[earlier].When)/86400;
            photoDetail=pairedPhoto?
                (days>0?days+(days==1?" day apart":" days apart"):"Our first day together"):
                photoHistory??(album==0?"The day we met":"Growing together");
            if(pairedPhoto&&days==0&&d.Album[album].When-d.Album[0].When>=86400)photoDetail="Less than a day apart";
        }

        void ClosePortrait(){
            if(studioOpen)world?.Studio(0);
            studioOpen=studioConfirm=albumCamera=frozenStudio=false;
            poseHeld=pairedPhoto=currentGlow=false;
            portraitEdge=544;
            if(earlierPet==null)return;
            var go=earlierPet.Root.gameObject;
            go.SetActive(false);
            earlierPet.Dispose();
            Destroy(go);
            earlierPet=null;earlierForm=null;
        }

        // Build the earlier silhouette once per selection. Its mesh can be
        // inspected from both sides without running a second surface solver.
        void PaintEarlier(){
            var form=d.Album[earlier].Body;
            if(earlierForm!=form){
                earlierPet??=new HybridSkin(new Cloud(null){Center=Vector3.up,Look=.4f},transform,skin,fins,true);
                earlierPet.PetFace=new Vector4(1,.25f,.51f,0);
                earlierPet.PetMouth=new Vector4(.08f,.7f,.18f,0);
                earlierPet.PetGesture=new Vector4(.3f,0,.18f,0);
                var memory=d.Album[earlier];
                earlierPet.Dye=earlierPet.InkTint(memory.Ink,Pigment(memory.Dye));
                earlierPet.Wet=form.Stage>0 ? WetContact.Rest:default;
                earlierPet.Paint(form.Stage,.8f,1f/60f,form,true);
                earlierPet.ApplyInk(memory.Ink);
                earlierForm=form;
            }
            float scale=Lerp(.61f,.46f,earlier/8f)-.09f*growthSpan;
            world.Place(earlierPet.Root,earlierX,portraitEdge,scale,earlier:true);
            float bodyScale=form.Stage==0?.99f:1.019f+.027f*form.Stage;
            earlierPet.Root.localScale=Cloud.Unit*scale*bodyScale*Vector3.one;
            earlierPet.Root.localRotation*=Quaternion.Euler(0,petTurn-8,0);
        }

        float PhotoScale(int stage,bool pair)=>PhotoScale(d.Album[stage].Body,pair);
        float PhotoScale(Lineage form,bool pair){
            float scale=form.Stage==0?1.72f:Lerp(1.62f,.98f,form.Stage/9f);
            // Titan's forearms fan out on contact. Its widest view is on the
            // diagonal. Frame the full turn once, including the studio push-in.
            if(form.PlayCoat && form.Species==0)
                scale*=Lerp(1,.92f,InverseLerp(4,9,form.Stage));
            if(pair)return Min(.84f,scale*(.48f+.16f*growthSpan));
            // Leave clearance above the tallest fins even at a three-quarter
            // turn. Use the same framing for all care profiles of a species.
            if(form.CareKind>=0 && form.Stage>0 && form.Species is 4 or 6 or 10)
                scale*=.88f;
            return scale*.91f;
        }

        void Portrait(){
            if(!StudioAllowed)studioOpen=studioConfirm=false;
            if(!takingPhoto&&!PetPhotoFile.Busy){
                if(Round("back",36,47)||back){
                    if(studioConfirm)studioConfirm=false;
                    else if(studioOpen)studioOpen=false;
                    else {BackToAlbum();return;}
                    poseHeld=false;
                }
                if(studioOpen)StudioControls();
                else PortraitControls();
                if(p.Down&&p.In(0,96,390,585)){poseHeld=true;startPose=poseAngle;}
                if(poseHeld&&(p.Held||p.Up)){
                    poseAngle=DeltaAngle(0,startPose+(firstX-p.X)*.9f);
                    if(p.Up&&travel<9&&p.Distance(firstX,firstY)<9){
                        if(!studioOpen){BackToAlbum();return;}
                        if(!studioConfirm)StudioGreeting();
                    }
                }
                if(p.Up||ui.Interrupted)poseHeld=false;
            }
            petTurn=poseAngle;
            py=portraitEdge;
            factor=PhotoScale(album,pairedPhoto);
            if(pairedPhoto){px=laterX;petTurn+=4;}
            if(InStudio)StudioFrame();
            else{world.Studio(0);frozenStudio=false;ComposePhoto();}
        }

        void PortraitControls(){
            if(album>0){
                if(Button("Solo",76,22,112,50,pairedPhoto?default:AquaUI))FramePhoto(false,0);
                if(Button("Then & now",196,22,175,50,pairedPhoto?AquaUI:default))FramePhoto(true,earlier);
            }else Title("First portrait");
            if(pairedPhoto && album>1){
                if(Round("back",42,731))FramePhoto(true,(earlier+album-1)%album);
                if(Round("arrow",188,731))FramePhoto(true,(earlier+1)%album);
                ui.Box(71,711,88,40,15,DeckUI);
                ui.Text(portraitThen,115,731,15,LabelUI,true);
            }else if(StudioAllowed && !pairedPhoto){
                if(Button("Front",18,706,77,50))poseAngle=0;
                if(Button("Studio",104,706,105,50))OpenStudio();
            }else{
                if(Button("Face front",18,706,185,50))poseAngle=0;
            }
            if(Button("Save photo",220,706,151,50,HoneyUI)){
                takingPhoto=true;
                StartCoroutine(PrintPhoto());
            }
            if(album==d.Stage&&(d.Dye!=d.Album[album].Dye || !d.Ink.SameAs(d.Album[album].Ink))){
                if(Button(currentGlow?"Show original":"Show my colour",18,774,185,48))currentGlow=!currentGlow;
                ui.Box(220,778,151,40,15,DeckUI);
                ui.Text(currentGlow?(d.Ink.Empty && (uint)d.Dye<InkNames.Length?InkNames[d.Dye]:"My ink"):"Original",295,798,15,White,true);
            }else{
                ui.Box(52,778,286,40,15,DeckUI);
                ui.Icon("rotate",79,798,20,AquaUI);
                ui.Text("Drag to turn   ·   Tap to return",210,798,15,White,true);
            }
        }

        void BackToAlbum(){
            int shown=album;
            Go(Page.Album);album=shown;
        }

        void ComposePhoto(){
            var accent=Color.Lerp(formColour,White,.24f);
            ui.Gradient(0,96,390,167,0,Alpha(Navy,.97f),Alpha(Navy,0));
            ui.Gradient(0,504,390,177,0,Alpha(Navy,0),Navy);
            ui.Box(0,565,390,116,0,Alpha(Navy,.90f));
            ui.Station(118,111,154,47);
            ui.Icon("pet",149,133,25,SignalUI);
            ui.Text("COghe",211,134,23,LabelUI,true);
            ui.Icon("spark",94,133,21,Gold);
            ui.Icon("spark",296,133,21,Gold);
            ui.Text(portraitTitle,195,180,14,SignalUI,true);
            if(pairedPhoto){
                if(photoHistory!=null){
                    ui.Box(32,210,326,38,19,Alpha(Navy,.78f));
                    ui.Text(photoHistory,195,229,14,White,true);
                }
                for(int i=0;i<5;i++){
                    float x=70+61*i,y=294+17*Sin(4.2f*i);
                    ui.Glow(x,y,13,Alpha(White,.29f));
                    ui.Icon("spark",x,y,7+i%2*5,Alpha(White,.84f));
                }
                LabelSpecimen(100,earlierStage,earlierName,Mint);
                LabelSpecimen(290,formStage,formName,Gold);
                ui.Dot(195,546,12,Slate);
                ui.Icon("arrow",195,546,16,Mint);
            }else ui.Text(formName,195,591,formName.Length>16?20:24,White,true);
            ui.Text(photoDetail,195,622,14,accent,true);
            float first=195-(album-earlier)*14;
            for(int i=earlier;i<=album;i++){
                float x=first+(i-earlier)*28;
                var color=i==0?Mint:tones[m.At(i).Main];
                if(i<album)ui.Line(x,652,x+28,652,1.5f,Alpha(color,.65f));
                if(i==album||i==earlier){
                    ui.Glow(x,652,13,Alpha(color,.47f));ui.Dot(x,652,6,color);ui.Dot(x,652,2.5f,Navy);
                }else ui.Dot(x,652,3,color);
            }
        }

        void LabelSpecimen(float x,string stage,string name,Color tint){
            ui.Box(x-24,532,48,29,12,tint);
            ui.Text(stage,x,546,14,InkUI,true);
            ui.Text(name,x,589,name.Length>16?13:16,White,true);
        }

        System.Collections.IEnumerator PrintPhoto(){
            // Only read back the finished card, never the areas containing
            // the controls, owner metadata, save messages or system UI.
            yield return new WaitForEndOfFrame();
            if(!takingPhoto || page!=Page.Portrait || !Application.isFocused && qa==null){takingPhoto=false;yield break;}
            Texture2D shot=null;
            try{
                Vector2 center=ui.Pixel(195,388.5f);
                int width=2*FloorToInt(195*ui.Unit),height=width/2*3;
                int x=RoundToInt(center.x-width*.5f),y=RoundToInt(center.y-height*.5f);
                if(width<2||x<0||y<0||x+width>Screen.width||y+height>Screen.height)
                    throw new System.InvalidOperationException();
                shot=new Texture2D(width,height,TextureFormat.RGB24,false);
                shot.ReadPixels(new Rect(x,y,width,height),0,0,false);
                PetPhotoFile.Save(shot.EncodeToPNG(),album,PhotoResult);
            }catch(System.Exception){PhotoResult(false,"Couldn't save photo. Try again.");}
            finally{if(shot)Destroy(shot);takingPhoto=false;}
        }

        void PhotoResult(bool ok,string notice){
            if(!this||page!=Page.Portrait)return;
            message=notice;until=time+2.4f;
            Sound(ok?"creature_pop":"creature_hm",.48f);
        }
    }
}
