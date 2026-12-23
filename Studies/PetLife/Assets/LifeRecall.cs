using UnityEngine;
using static UnityEngine.Mathf;
using static AlienPet.Abyss.PetUI;

namespace AlienPet.Abyss
{
    public sealed partial class LifeGame
    {
        const float RecallY=695,RecallSeconds=2;
        float RecallX=>ui.Local(Screen.safeArea.max).x-52;
        int RecallPad()=>Pool?Pool.RecallPad(circuit):-1;
        float recallHeld,recallTime,recallDuration,recallLift;
        Vector3 recallDelta;
        Quaternion recallRotation;
        bool Recalling=>recallDuration>0;
        bool RecallAvailable=>checkpointOn && checkpointPad>=0 && Pool && (FreePickups || circuit.Pressed>checkpointPad) &&
            !DiveLost && !Pool.Exhausted && !campaign.Owner.Lost && !campaign.Owner.Completed &&
            campaign.Matter.EscapedCount==0;

        void CancelRecallHold(){
            recallHeld=0;
            if(Pool)Pool.HoldingRecall=false;
        }
        void ResetRecall(){
            CancelRecallHold();
            recallDuration=recallTime=0;
            floatOffset=default;
        }
        bool OverRecall(float slop=0){
            float x=RecallX;
            return p.Distance(x,RecallY)<=35+slop ||
                p.In(x-32-slop,RecallY+32-slop,64+slop*2,21+slop*2);
        }

        // A pull that began on the glass retains its owner when it crosses
        // the button. A press on the button can never become a launch.
        bool ReadRecall(){
            if(!RecallAvailable || campaign.Owner.Paused){
                if(Pool && Pool.HoldingRecall)CancelRecallHold();
                return false;
            }
            bool began=p.Down && OverRecall();
            if(began){
                p.Down=false;
                campaign.CancelPointer();
                Pool.HoldingRecall=true;
                recallHeld=0;
                Sound("ui_tap",.32f);
            }
            if(!Pool.HoldingRecall)return false;
            if(!p.Held || p.Up || !OverRecall(8)){
                CancelRecallHold();
                return false;
            }
            if(!began)recallHeld+=dt;
            if(recallHeld+.00001f<RecallSeconds)return true;

            // All hazards remained live during the hold. Freeze only the
            // committed flight, including its 32 physical points and switches.
            CancelRecallHold();
            ForgetBoostSweep();
            ResetBoostArt();
            trail?.Disarm();
            var start=campaign.Slime.Centre();
            recallDelta=Pool.RecallDestination-start;
            recallRotation=cloud.Rotation;
            float distance=recallDelta.magnitude;
            float ceiling=campaign.Slime.RoomMax.y-Max(Lane.y,circuit.Points[checkpointPad].y+.054f);
            recallLift=d.Reduced?0:Min(Max(0,ceiling-.05f),Min(.11f+distance*.09f,.32f));
            recallTime=0;
            recallDuration=Clamp(.45f+.31f*distance,.5f,1.7f);
            campaign.Owner.TogglePause();
            QuietTraining();
            TrainingSound("creature_whoosh",.41f,.82f);
            return true;
        }

        // The camera and the live skin follow the same arc, just in front of
        // the decks. No segment of this animation is a gameplay sweep.
        void StepRecall(float elapsed){
            if(!Recalling)return;
            recallTime+=elapsed;
            if(recallTime<recallDuration){
                float u=SmoothStep(0,1,recallTime/recallDuration);
                float arc=4*u*(1-u);
                floatOffset=recallDelta*u+campaign.Root.up*(arc*recallLift)
                    -campaign.Root.forward*(.19f*SmoothStep(0,1,arc*3));
                return;
            }
            Pool.LandRecall(campaign);
            ResetRecall();
            ForgetBoostSweep();
            campaign.CancelPointer();
            if(campaign.Owner.Paused && !DiveLost)campaign.Owner.TogglePause();
            TrainingSound("mbox_4",.43f);
        }
        void PoseRecall(){
            var mid=cloud.Mid+floatOffset;
            float u=Clamp01(recallTime/recallDuration);
            cloud.Rotation=Quaternion.Slerp(recallRotation,campaign.Root.rotation,SmoothStep(0,1,u*2));
            cloud.Base=mid-cloud.Rotation*(cloud.Center*Cloud.Unit);
            cloud.Flight=Sin(PI*u);
            cloud.Power=0;
        }

        void DrawRecall(){
            if(!RecallAvailable)return;
            float x=RecallX,y=RecallY;
            float fill=Recalling?1:Clamp01(recallHeld/RecallSeconds);
            ui.Dot(x,y+2,34,Alpha(Navy,.6f));
            ui.Dot(x,y,34,Navy);
            ui.Arc(x,y,30,4,0,2*PI,Alpha(Lilac,.32f));
            BoostToken(new Vector2(x,y),Aid.Checkpoint,23);
            if(fill>0){
                float end=PI*(2*fill-.5f);
                ui.Arc(x,y,30,4,-.5f*PI,end,Lilac);
                float tx=x+30*Cos(end),ty=y+30*Sin(end);
                ui.Glow(tx,ty,9,Lilac);
                ui.Dot(tx,ty,2.6f,White);
            }
            ui.Box(x-32,y+32,64,21,10,Navy);
            ui.Text(Recalling?"Flying":"Hold 2s",x,y+42,13,White,true);
        }
    }
}
