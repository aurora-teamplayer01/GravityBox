#if UNITY_STANDALONE
using UnityEngine;

namespace AlienPet.Abyss
{
    public sealed partial class LifeGame
    {
        // Play one replacement room on a temporary profile. Trip a switch,
        // restart through the HUD, then solve with the same paid attempt.
        int recordedStep=-1;
        int deckFrame;
        static string reloading;
        static int priorLaunches;
        string retryId;
        bool restartChecked;
        bool arcCrossed,crateCleared;
        int ramLaunch;
        GravityBox.Venom.COgheSlimePad ramPad;
        void GlassControls(){
            if(clock>95 || (campaign && lesson>=10 && campaign.Slime.Launches>40)){StopSlimeProof("controls timeout");return;}
            if(!campaign){
                m=PetCampaignTrial.Preview();
                d.Stats[0]=d.Stats[1]=d.Stats[3]=qa.Contains("strong-")?50:2;
                skill=1;
                lesson=int.Parse(System.Environment.GetEnvironmentVariable("PET_ROOM"))-1;
                if(qa.Contains("rank-"))d.SetCampaignClears(lesson,qa.Contains("mix-")?9:4);
                Time.captureFramerate=qa.EndsWith("slow-controls-slime")?30:60;
                OpenLesson();
                return;
            }
            var slime=campaign.Slime;
            if(!slime||!circuit||campaign.Owner.Lost){StopSlimeProof("invalid glass room");return;}
            if(qa.Contains("water-") && lesson==15){
                try{
                    script??=WaterProbe();
                    Check(script.MoveNext(),"water probe ended");
                    if(script.Current is PetTouch touch)p=touch;
                }catch(System.Exception e){StopSlimeProof(e.Message);}
                return;
            }
            if(campaign.Matter.EscapedCount==0&&!Framed()){StopSlimeProof("framing");return;}
            if(qa.Contains("resume-") && lesson==19){
                if(reloading!=null && retryId==null){
                    if(d.Run?.Id!=reloading || d.Run.AirStop!=4 || circuit.Pressed!=4 || circuit.Tank.Moving ||
                       circuit.ExitUnlocked || !circuit.Leaf.enabled || slime.Launches!=0 || d.Need[2]<93){
                        StopSlimeProof("bad resume");return;
                    }
                    retryId=reloading;restartChecked=true;
                    Debug.Log("PET_RESUME_PASS C20 cab settled after reload, 4/24 locks and original ticket retained");
                }else if(reloading==null && restartChecked && d.Run?.AirStop==4 && circuit.Tank.Moving){
                    reloading=d.Run.Id;priorLaunches=slime.Launches;
                    Travel(lesson+1,Page.Slime);return;
                }
            }
            if(retryId==null && circuit.Pressed>0 && slime.Anchored && !slime.Pulling){
                retryId=d.Run.Id;
                p=Press(352,47);
                return;
            }
            if(retryId!=null && !restartChecked){
                if(circuit.Pressed!=0 || slime.Launches!=0 || circuit.ExitUnlocked || (circuit.Duct && !circuit.Duct.enabled)){
                    StopSlimeProof("reset did not restore glass room");return;
                }
                restartChecked=true;
            }
            if(lesson==19 && circuit.Pressed>=22 && !circuit.Tank.Moving &&
               circuit.Points[22].x-circuit.Points[19].x<.30f){
                StopSlimeProof("shuttle blocks rising raft");return;
            }
            if(lesson==19 && circuit.Pressed==23 && !circuit.Tank.Moving &&
               Mathf.Abs(circuit.Points[22].y-circuit.Tank.Surface)>.03f){
                StopSlimeProof("final raft out of water");return;
            }
            if(lesson==13 && circuit.Pressed==10 && !arcCrossed && circuit.Tank.Moving){
                var tank=circuit.Tank;
                foreach(var cue in tank.Cues)if(cue.Swing!=0){
                    var deck=tank.Centres[cue.Index];
                    var pivot=tank.Cars[cue.Index].Start+.5f*cue.Delta;
                    if(deck.y-pivot.y<.205f)continue;
                    Vector2 pet=campaign.Root.InverseTransformPoint(slime.Centre());
                    if(!slime.Anchored || (pet-deck).magnitude>.123f ||
                       Mathf.Abs((deck-pivot).magnitude-.5f*cue.Delta.magnitude)>.001f){
                        StopSlimeProof("swing arm dropped rider");return;
                    }
                    arcCrossed=true;
                    if(qa.Contains("gallery"))Shot("swing");
                    Debug.Log($"PET_SWING C14 rise={deck.y-pivot.y:F3} rider={(pet-deck).magnitude:F3}");
                }
            }
            if(qa.Contains("ram-") && restartChecked && !crateCleared && (lesson==8 || lesson==9)){
                ramPad??=campaign.GetComponentInChildren<GravityBox.Venom.COgheSlimePad>();
                var rail=ramPad.Crate;
                if(ramLaunch==0 && ramPad.Loaded && slime.Anchored &&
                   Vector3.Distance(slime.Centre(),rail.Body.position)<.10f){
                    ramLaunch=slime.Launches;
                    var shapes=rail.Body.GetComponentsInChildren<BoxCollider>();
                    if(shapes.Length!=1 || shapes[0].size.y<.055f){StopSlimeProof("hollow crate");return;}
                }
                if(ramLaunch>0 && slime.Launches>ramLaunch){
                    float clearance=float.MaxValue;
                    foreach(var body in campaign.Matter.Bodies)clearance=Mathf.Min(clearance,
                        Vector3.Dot(body.position-rail.Body.position,campaign.Root.up));
                    if(clearance>.066f){
                        crateCleared=true;
                        Debug.Log($"PET_RAM C{lesson+1} all particles clear by {clearance-.03f:F3} over crate");
                    }else if(slime.Launches>ramLaunch+1){StopSlimeProof("lingering particle");return;}
                }
            }
            if(campaign.Owner.Completed){
                if(lesson==13 && !arcCrossed || qa.Contains("ram-") && !crateCleared){
                    StopSlimeProof("mechanism not verified");return;
                }
                if((qa.Contains("resume-") && reloading==null) || !restartChecked || d.Run?.Id!=retryId || d.Need[2]<93 || heldFrames<2 ||
                   !circuit.ExitUnlocked || campaign.Matter.EscapedCount!=32){
                    StopSlimeProof("invalid retry or partial exit");return;
                }
                if(qa.Contains("fall-") && circuit.Tank.Rescues!=1){
                    StopSlimeProof("missed or repeated fall rescue");return;
                }
                if(qa.Contains("rank-") && (trail==null || !trail.Complete)){
                    StopSlimeProof($"trail mask={trail?.Mask}");return;
                }
                if(circuit.Tank && (panX<2f || panY<.40f || !slime.Follow || priorLaunches+slime.Launches<lesson+6)){
                    StopSlimeProof($"short route or no camera {panX:F2} {panY:F2}");return;
                }
                if(circuit.Tank)Debug.Log($"TANK_PAN x={panX:F3} y={panY:F3} aimFrames={heldFrames}");
                if(circuit.Tank)Debug.Log($"TANK_TIME deepest={circuit.Tank.Deepest:F2} rescues={circuit.Tank.Rescues}");
                Debug.Log($"PET_CONTROLS_PASS C{lesson+1} fps={Time.captureFramerate} launches={priorLaunches+slime.Launches} pads={circuit.Pressed} retry=free");
                proofStopped=true;
                Application.Quit(0);
                return;
            }
            if(circuit.Tank && restartChecked && clock>1 && skill==1 && qa.Contains("gallery") && circuit.Pressed!=recordedStep && !circuit.Tank.Moving){
                recordedStep=circuit.Pressed;Shot("room-"+(lesson+1)+"-"+recordedStep);
            }
            // Record the first crossing, empty return and second crossing of
            // the same carriage in C15. Capture every other 60 Hz frame.
            if(lesson==14 && restartChecked && circuit.Pressed>=2 && circuit.Pressed<=4 &&
               qa.Contains("deck-film-") && (deckFrame++&1)==0)
                Shot($"shuttle-{(deckFrame-1)/2:D4}");
            if(qa.Contains("fall-") && lesson==10 && circuit.Pressed==10 && circuit.Tank.Rescues==0){
                if(!slime.Anchored && script==null)return;
                try{
                    script??=FallProbe();
                    Check(script.MoveNext(),"fall recovery timeout");
                    if(script.Current is PetTouch gesture)p=gesture;
                }catch(System.Exception e){StopSlimeProof(e.Message);}
                return;
            }
            p=PilotGesture();
        }

        // Miss the high switch deliberately. The shot goes right under
        // the deck into the bottom of the shaft, away from the walls.
        System.Collections.IEnumerator FallProbe(){
            var slime=campaign.Slime;
            for(int n=0;n<25;n++)yield return null;
            var cursor=ui.Pixel(195,422);
            Check(slime.ToLane(cursor,out var start),"no input");
            var goal=ui.Local(campaign.Owner.View.WorldToScreenPoint(
                start-campaign.Root.TransformDirection(new Vector3(.052f,.022f,0))));
            yield return Press(195,422);
            for(int n=0;n<5;n++)yield return Press(goal.x,goal.y,false);
            yield return Release(goal.x,goal.y);
            for(int n=0;n<260;n++)yield return null;
        }

        // C16, same launch pad and finger displacement, two immersion
        // depths. Sample the actual 32-particle centre before landing.
        System.Collections.IEnumerator WaterProbe(){
            var body=campaign.Matter;
            var tank=circuit.Tank;
            var slime=campaign.Slime;
            Vector3 air=default;
            for(int test=0;test<2;test++){
                if(test==1){tank.Water=.78f;RetryRoom();}
                while(body.SimulationTime<.85f)yield return null;
                var origin=slime.Centre();
                Check(slime.Anchored,"unstable start");
                var cursor=ui.Pixel(195,422);
                Check(slime.ToLane(cursor,out var start),"no input");
                var goal=ui.Local(campaign.Owner.View.WorldToScreenPoint(
                    start-campaign.Root.TransformDirection(new Vector3(.12f*Mathf.Sign(circuit.Door.x),.09f,0))));
                yield return Press(195,422);
                for(int n=0;n<5;n++)yield return Press(goal.x,goal.y,false);
                yield return Release(goal.x,goal.y);
                for(int n=0;n<8 && slime.Launches==0;n++)yield return null;
                Check(slime.Launches==1,"launch refused");
                var t=body.SimulationTime;
                while(body.SimulationTime<t+.17f)yield return null;
                var drift=campaign.Root.InverseTransformDirection(slime.Centre()-origin);
                drift.x*=Mathf.Sign(circuit.Door.x);
                Vector3 speed=default;
                foreach(var b in body.Bodies)speed+=b.linearVelocity/body.Bodies.Length;
                speed.x*=Mathf.Sign(circuit.Door.x);
                Debug.Log($"TANK_DRAG wet={test} dx={drift.x:F3} dy={drift.y:F3} vx={speed.x:F3} vy={speed.y:F3}");
                Check(slime.Flying && body.EscapedCount==0,"not in free flight");
                if(test==0)air=new Vector3(drift.x,drift.y,speed.x);
                else Check(drift.x<air.x*.89f && speed.x<air.z*.8f && drift.y>air.y,"no drag/buoyancy");
            }
            Debug.Log("PET_WATER_PASS same pull, shorter range, higher float, stable grips");
            proofStopped=true;
            Application.Quit(0);
            yield return null;
        }
    }
}
#endif
