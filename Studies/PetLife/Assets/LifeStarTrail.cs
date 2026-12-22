using UnityEngine;
using static UnityEngine.Mathf;
using static AlienPet.Abyss.PetUI;

namespace AlienPet.Abyss
{
    public sealed partial class LifeGame
    {
        StarTrail trail;
        int seenRescues;
        static readonly string[] RoomTips={
            "Drag back and release to reach the light",
            "Skim the floor to slip through the gap",
            "Bounce off the green pads",
            "Bank off green and slide under the ledge",
            "Violet slides. Aim for bare glass",
            "Launch into the blue wind",
            "Ride the wind and bounce into the gap",
            "Bounce between the glass steps",
            "Bump the cargo onto its switch",
            "Reach the glowing exit"
        };

        void RetryRoom(){
            if(!m.ResetChamber())return;
            if(campaign.Owner.Paused)campaign.Owner.TogglePause();
            trail?.Retry();seenRescues=0;
            ResetGlassAudio();campaign.ResetLevel();glass?.ResetFollow();
            ClearReef();
        }

        void ReadTrail(){
            var state=campaign.Slime;
            if(!trail.Complete){
                if(circuit && circuit.Tank && seenRescues!=circuit.Tank.Rescues){
                    seenRescues=circuit.Tank.Rescues;trail.Disarm();
                }
                var here=campaign.Root.InverseTransformPoint(state.Centre());
                if(trail.Sample(here,state.Launches>0&&(d.Guided||d.Run!=null),time)){
                    if(d.Run!=null)d.Run.Lights=trail.Mask;
                    Sound(trail.Complete?"mbox_7":"mbox_4",.5f);
                }
            }
        }

        void DrawStars(){
            if(trail==null)return;
            // A star is a collectible, never an instruction. Only the pad
            // or exit can point outside the view.
            ui.Box(153,77,84,23,11,Alpha(Navy,.89f));
            for(int i=0;i<3;i++){
                float bounce=1-Clamp01((time-trail.HitTime[i])/.4f);
                float x=170+25*i,sz=d.Reduced?0:Sin(PI*bounce);
                ui.Icon("star",x,88,16+sz*8,trail.Has(i)?Gold:Dim);
            }
            float left=ui.Local(Screen.safeArea.min).x,right=ui.Local(Screen.safeArea.max).x;
            for(int i=0;i<3;i++){
                var at=ReefPoint(trail.At[i]);
                if(at.y<103||at.y>730||at.x<left+8||at.x>right-8)continue;
                if(trail.Has(i)){
                    float fade=Clamp01((time-trail.HitTime[i])/.42f);
                    if(fade==1 || d.Reduced)continue;
                    ui.Arc(at.x,at.y,10+22*fade,2,0,2*PI,Alpha(HoneyUI,1-fade));
                    for(int k=0;k<5;k++){
                        float angle=k*2*PI/5;
                        ui.Icon("spark",at.x+Sin(angle)*fade*29,at.y-Cos(angle)*fade*29,12*(1-fade),Alpha(HoneyUI,1-fade));
                    }
                }else{
                    float pulse=d.Reduced?0:Sin(time*3.2f-i);
                    ui.Glow(at.x,at.y,23+3*pulse,Alpha(Gold,.43f));
                    ui.Badge("star",at.x,at.y,23+1.5f*pulse);
                }
            }
        }
    }
}
