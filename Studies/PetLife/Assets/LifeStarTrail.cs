using UnityEngine;
using static UnityEngine.Mathf;
using static AlienPet.Abyss.PetUI;

namespace AlienPet.Abyss
{
    public sealed partial class LifeGame
    {
        StarTrail trail;
        // Stable cell IDs survive tuning of a jump or movement of a carrier.
        static readonly string[,] FoundryStarKeys={
            {"31","d5","58"},{"c1","24","a0"},{"25","21","e5"},{"b2","11","d6"},{"33","17","e4"},
            {"e1","22","e5"},{"32","e3","36"},{"c1","21","f7"},{"24","31","i4"},{"32","e1","98"},
            {"M07","M22","M36"},{"M08","M17","M37"},{"M06","M17","M38"},{"M05","M18","M39"},{"M11","M22","M40"},
            {"M07","M19","M41"},{"M10","M22","M42"},{"M09","M19","M43"},{"M09","M25","M44"},{"M09","M24","M45"}
        };
        Vector2 lowForkStar,highForkStar;
        int forkStart;
        void FoundryStars(Vector2[] pads){
            var t=circuit.Tank;
            forkStart=-1;
            for(int i=0;i<pads.Length;i++){
                if(t.HasAlt(i)&&forkStart<0)forkStart=i;
                for(int j=0;j<3;j++){
                    if(t.Marks[i].Key!=FoundryStarKeys[lesson-20,j])continue;
                    var offset=new Vector2((PriorClears+lesson+j)%2==0?.012f:-.012f,.055f);
                    trail.At[j]=pads[i]+offset;
                    if(lesson==29&&j==1){
                        lowForkStar=trail.At[j];
                        highForkStar=t.AltPoints[i]+offset;
                    }
                }
            }
        }
        void FreeStars(){
            trail.UseRoomStars(circuit.Free.Stars);
#if UNITY_STANDALONE
            if(qa!=null)for(int i=0;i<trail.Count;i++){
                var p=trail.At[i];
                Debug.Log(System.FormattableString.Invariant($"ROOM_STAR {Rooms[lesson]} {i} {p.x:R} {p.y:R}"));
            }
#endif
        }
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
            MetricRetry();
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
                // The open branch at C30 determines which cell holds star two.
                if(lesson==29 && !circuit.Free)trail.At[1]=circuit.Tank.UsedAlt(forkStart)?highForkStar:lowForkStar;
                var here=campaign.Root.InverseTransformPoint(state.Centre());
                if(trail.Sample(here,state.Launches>0&&(d.Guided||d.Run!=null),time)){
                    if(d.Run!=null){d.Run.Lights=trail.Mask;StageFieldSave();}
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
