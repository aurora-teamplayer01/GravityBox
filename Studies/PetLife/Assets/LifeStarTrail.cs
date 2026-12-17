using UnityEngine;
using static UnityEngine.Mathf;
using static AlienPet.Abyss.PetUI;

namespace AlienPet.Abyss
{
    public sealed partial class LifeGame
    {
        StarTrail trail;
        static readonly string[] RoomTips={
            "Drag back and release to reach the light",
            "Skim the floor to slip through the gap",
            "Bounce off the green pads",
            "Bank off green and slide under the ledge",
            "Violet slides. Aim for bare glass",
            "Launch into the blue wind",
            "Ride the wind and bounce into the gap"
        };

        void RetryRoom(){
            trail?.Retry();
            campaign.ResetLevel();glass?.ResetFollow();
        }

        void ReadTrail(){
            var state=campaign.Slime;
            if(!trail.Complete){
                var here=campaign.Root.InverseTransformPoint(state.Centre());
                if(trail.Sample(here,state.Launches>0&&d.Run!=null,time)){
                    d.Run.Lights=trail.Mask;
                    Sound(trail.Complete?"mbox_7":"mbox_4",.5f);
                }
            }
            if(campaign.Owner.Completed || campaign.Owner.Lost)return;
            float left=ui.Local(Screen.safeArea.min).x,right=ui.Local(Screen.safeArea.max).x;
            bool onScreen=false;
            Vector2 nextSpot=default;
            float best=float.MaxValue;
            for(int i=0;i<trail.Count;i++){
                var spot=campaign.Root.TransformPoint(trail.At[i]);
                var at=ui.Local(campaign.Owner.View.WorldToScreenPoint(spot));
                if(at.y<100||at.y>727||at.x<left+14||at.x>right-14){
                    float distance=(at-new Vector2(195,411)).sqrMagnitude;
                    if(!trail.Has(i)&&distance<best){best=distance;nextSpot=at;}
                    continue;
                }
                if(trail.Has(i)){
                    float fade=Clamp01((time-trail.HitTime[i])/.38f);
                    if(fade==1 || d.Reduced)continue;
                    ui.Arc(at.x,at.y,10+22*fade,2,0,2*PI,Alpha(White,1-fade));
                    ui.Icon("spark",at.x,at.y-27*fade,25*(1-fade),Alpha(Gold,1-fade));
                }else{
                    onScreen=true;
                    float pulse=d.Reduced?0:Sin(time*3.2f-i);
                    ui.Glow(at.x,at.y,27+3*pulse,Alpha(Gold,.51f));
                    ui.Dot(at.x,at.y,12.3f,Alpha(Navy,.88f));
                    ui.Arc(at.x,at.y,11.8f,1.35f,0,2*PI,Gold);
                    ui.Icon("star",at.x,at.y,16+1.4f*pulse,Gold);
                }
            }
            // Guide only when every remaining star is beyond the viewport.
            // The exit guide takes over on the same frame as the last catch.
            if(!SeekingPad && !onScreen && best<float.MaxValue && !state.Pulling){
                var centre=new Vector2((left+right)*.5f,411);
                var dir=(nextSpot-centre).normalized;
                float r=Min(((right-left)*.5f-38)/Max(.001f,Abs(dir.x)),280/Max(.001f,Abs(dir.y)));
                var q=centre+r*dir;
                var tangent=new Vector2(-dir.y,dir.x);
                ui.Dot(q.x,q.y,17,Navy);
                ui.Arc(q.x,q.y,16,1.5f,0,PI*2,Gold);
                ui.Tri(q+dir*27,q+dir*15+tangent*6,q+dir*15-tangent*6,Gold);
                ui.Icon("star",q.x,q.y,21,Gold);
            }
        }

        void TrailCounter(){
            Card(21,753,348,56);
            for(int i=0;i<trail.Count;i++){
                float x=76+(i-(trail.Count-1)*.5f)*24;
                ui.Dot(x,781,11,trail.Has(i)?Gold:Navy);
                ui.Icon("star",x,781,15,trail.Has(i)?Navy:Dim);
            }
            ui.Text("Catch the stars, then exit",232,781,14,White,true);
        }

        void FinishTrail(){
            ui.Shade(.78f);
            Title("Stars left behind",277);
            Caption("Keep the stars you caught.",322,White);
            Caption("No extra energy needed.",347,Mint);
            if(Button("Try again",45,390,300,61,Mint)){RetryRoom();return;}
            // The regular route still earns normal rewards, without
            // advancing or rolling back this lesson's challenge.
            if(Button("Finish as original",45,469,300,58) && m.UseOriginal()){
                original=true;
                trail=null;
                EndRun();
            }
        }
    }
}
