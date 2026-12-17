using UnityEngine;
using static UnityEngine.Mathf;
using static AlienPet.Abyss.PetUI;

namespace AlienPet.Abyss
{
    public sealed partial class LifeGame
    {
        // A display-only page for screenshots. All metadata comes from the
        // selected album entry. No account, birth key, device ID or network.
        static readonly string[] PortraitNames={
            "Titan","Manta","Oracle","Guardian","Stag","Sentinel",
            "Behemoth","Moth","Serpent","Nautilus","Eclipse"
        };
        float poseAngle;
        bool poseHeld;
        string formName,formStage;
        Color formColour;

        void OpenPortrait(){
            Lineage form=m.At(album);
            var o=new PetAnatomy(form);
            string epithet=o.Antlers>0&&o.Gills>0?"Reef":o.Arms>0&&o.Plumes>0?"Tempest":
                o.Arms>0&&o.Antlers>0?"Coral":o.Arms>0&&o.Gills>0?"Deep Sea":
                o.Antlers>0?"Crowned":o.Gills>0?"Tidal":o.Arms>0?"Abyssal":
                o.Spines>0?"Thorn":o.Plumes>0?"Aurora":form.Stance%2==1?"Rising":"Iron";
            formName=album==0?"Hatchling":epithet+" "+PortraitNames[o.Build];
            formStage="E"+album;
            formColour=album==0?Mint:tones[form.Main];
            poseAngle=0;poseHeld=false;
            Go(Page.Portrait);
        }

        void Portrait(){
            if(p.Down)poseHeld=true;
            if(poseHeld&&p.Held)poseAngle=Clamp(poseAngle-p.DX*.49f,-78,78);
            if(back||poseHeld&&p.Up&&travel<9){
                int shown=album;
                Go(Page.Album);album=shown;
                return;
            }
            if(p.Up||ui.Interrupted)poseHeld=false;
            petTurn=poseAngle;
            py=544;
            factor=Lerp(1.62f,.98f,album/9f);
            if(album==0)factor=1.72f;
            // Keep the face clear of lettering and let the two controls
            // fade away. The portrait stays until the owner taps to return.
            Color accent=Color.Lerp(formColour,White,.24f);
            ui.Icon("pet",149,56,27,accent);
            ui.Text("COghe",209,55,23,White,true);
            ui.Line(97,94,168,94,1,Rim);ui.Line(222,94,293,94,1,Rim);
            ui.Text(formStage,195,94,17,Gold,true);
            ui.Text(formName,195,636,29,White,true);
            ui.Line(126,673,182,673,1,Alpha(accent,.54f));
            ui.Icon("spark",195,673,17,accent);
            ui.Line(208,673,264,673,1,Alpha(accent,.54f));
            for(int i=0;i<=9;i++){
                float x=87+i*24;
                // Read only visible stages. The trail records the sport that
                // led each molt, even if the owner trained differently later.
                if(i>album){ui.Dot(x,720,3,Rim);continue;}
                int main=m.At(i).Main;
                Color tint=i==0?Mint:tones[main];
                if(i<album)ui.Line(x,720,x+24,720,1,Alpha(tint,.50f));
                if(i==album){
                    ui.Glow(x,720,19,Alpha(tint,.42f));ui.Dot(x,720,7,tint);ui.Dot(x,720,3,White);
                }else ui.Dot(x,720,3,tint);
            }
            if(clock<3)Caption("Drag to turn   ·   Tap to return",787,Alpha(Dim,1-InverseLerp(2,3,clock)));
        }
    }
}
