using UnityEngine;
using static AlienPet.Abyss.PetUI;
using static UnityEngine.Mathf;

namespace AlienPet.Abyss
{
    public sealed partial class LifeGame
    {
        // The lens owns a gesture from touch-down to release. A stroke which
        // began on a control or on COghe can never turn into a camera gesture
        // halfway across the display (or vice versa).
        bool orbitDrag,orbitDial,orbitMoved,orbitCompact;
        float orbitStart,orbitPanelUntil;
        bool orbitTrigger;
        // Keep the audio toggle, toy shortcut and sleeping album accessible.
        float OrbitButtonY=>d.Guided||page==Page.Toys||page==Page.Sleep&&d.Sleeping?133:48;
        bool OrbitRoom=>!campaign && page is Page.Home or Page.Rest or Page.Kitchen
            or Page.Bath or Page.Sleep or Page.Sun or Page.Toys;
        float DialY=>page==Page.Home?121:133;
        bool ResumeVisible=>returnToLesson && time>=until &&
            (page is Page.Home or Page.Rest or Page.Kitchen or Page.Sun || page==Page.Sleep&&!d.Sleeping)
            && (skill==1 && !resumeGame?m.CanCampaign:m.CanTrain) && (resumeGame?GameUnlocked(lesson):m.Unlocked(skill,lesson));
        bool DialVisible=>OrbitRoom && time>=until && string.IsNullOrEmpty(m.Error)&&!showGraduation;

        bool FreeStage(){
            if(!p.In(0,222,390,312))return false;
            return page switch{
                Page.Rest=>d.Recovery!=1||!p.In(74,235,242,289),
                Page.Kitchen=>true,
                Page.Sleep=>d.Sleeping||p.Y<398,
                Page.Toys=>!showGraduation && p.Y<486 && toy!=4 && toy!=5,
                // Home checks the live silhouette and all buttons first.
                // Solar and wash dedicate the entire playfield to their tools.
                _=>false
            };
        }

        void StartOrbit(bool dial,bool compact=false){
            orbitStart=tilt;orbitTrigger=false;
            orbitDrag=true;orbitDial=dial;orbitMoved=false;orbitCompact=compact;
        }
        void OrbitInput(){
            if(!OrbitRoom)return;
            if(p.Down && drag<0){
                bool compact=ResumeVisible;
                bool trigger=DialVisible&&(page==Page.Home?
                    tilt!=0&&!compact&&p.In(18,201,48,48):p.In(322,OrbitButtonY-24,48,48));
                bool dial=DialVisible&&p.In(0,DialY-24,compact?102:390,48);
                if(trigger||dial||FreeStage()){
                    StartOrbit(dial,compact);
                    orbitTrigger=trigger;
                }
            }
            if(!orbitDrag)return;
            if(!(p.Down||p.Held||p.Up)){orbitDrag=false;return;}
            // Use the absolute displacement, including a final movement that
            // arrives only on release. Reduced motion has no automatic spin.
            float dx=p.X-firstX;
            orbitMoved|=Abs(dx)>=5;
            if(orbitMoved)tilt=Repeat(orbitStart+dx*.9f,360);
            if(p.Up){
                if(orbitTrigger&&!orbitMoved){
                    if(page==Page.Home||orbitCompact)tilt=0;
                    else orbitPanelUntil=clock+4;
                }
                else if(!orbitMoved && orbitDial && Abs(p.Y-firstY)<8 && (orbitCompact||Abs(firstX-195)<=80)){
                    // A tap on the centre returns to the face. Both arrows
                    // also work in steps for players who prefer not to drag.
                    tilt=orbitCompact||Abs(firstX-195)<31?0:Repeat(tilt+Sign(firstX-195)*45,360);
                }
                orbitDrag=false;
            }
            p=default;
        }

        void OrbitDial(){
            if(!DialVisible)return;
            bool compact=ResumeVisible;
            if(page==Page.Home){
                // Keep the need meters and speech bubble clear. Once turned,
                // the small compass opposite Heart can be tapped to face front.
                if(!compact){
                    if(orbitDrag||tilt!=0){
                        ui.Station(18,201,48,48,16);
                        ui.Icon("pet",42,225,21,LabelUI);
                        ui.Arc(42,225,16,1.5f,0,PI*2,EdgeUI);
                        ui.Dot(42+Sin(tilt*Deg2Rad)*16,225-Cos(tilt*Deg2Rad)*16,3,SignalUI);
                    }
                    return;
                }
            }else{
                float cy=OrbitButtonY;
                ui.Station(322,cy-24,48,48,15);
                ui.Icon("orbit",346,cy,25,SignalUI);
                if(!orbitDrag&&!compact&&tilt==0&&clock>=orbitPanelUntil)return;
            }
            float y=DialY;
            Color ink=orbitDrag?SignalUI:LabelUI;
            if(compact){
                ui.Plate(14,y-16,80,32,16,EdgeUI,DeckUI);
                ui.Icon("rotate",34,y,17,SignalUI);
                ui.Text("360°",66,y,14,ink,true);
                return;
            }
            ui.Plate(115,y-16,160,32,16,EdgeUI,DeckUI);
            ui.Icon("back",140,y,17,ink);
            ui.Icon("arrow",250,y,17,ink);
            for(int i=-1;i<=1;i+=2)ui.Line(195+i*35,y,195+i*52,y,1.5f,ink);
            if(tilt==0)ui.Text("360°",195,y,15,Mint,true);
            else{
                ui.Icon("pet",195,y,17,ink);
                // A fixed zero bearing at twelve o'clock makes the rear and
                // side views readable even for nearly symmetrical hatchlings.
                ui.Arc(195,y,12,1,0,PI*2,Rim);
                ui.Dot(195+Sin(tilt*Deg2Rad)*12,y-Cos(tilt*Deg2Rad)*12,2.55f,Mint);
            }
        }

        // Preserve the spacing of wash targets around the exposed side of
        // the skull, including at profile where a fixed grid would collapse.
        Vector3 OrbitSurface(Vector3 point){
            if(tilt==0)return point;
            Vector3 head=pet.FaceOrigin;
            var pivot=head*Ramp(point.y,.2f,Max(.3f,head.y*.92f));
            return pivot+world.Deck.rotation*(point-pivot);
        }
    }
}
