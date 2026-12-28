#if UNITY_STANDALONE
using UnityEngine;

namespace AlienPet.Abyss
{
    public sealed partial class LifeGame
    {
        // Play one replacement room on a temporary profile. Trip a switch,
        // restart through the HUD, then solve with the same paid attempt.
        int recordedStep=-1;
        int freeFrame;
        float rimStart=-1;
        static string reloading;
        static int reloadStop,reloadBoost,reloadStars,reloadBugs;
        static int priorLaunches;
        string retryId;
        bool restartChecked;
        bool crateCleared;
        int ramLaunch;
        GravityBox.Venom.COgheSlimePad ramPad;
        void GlassControls(){
            if(clock>125 || (campaign && lesson>=10 && campaign.Slime.Launches>(lesson>=20?60:40))){StopSlimeProof("controls timeout");return;}
            if(!campaign){
                m=PetCampaignTrial.Preview();
                d.Stats[0]=d.Stats[1]=d.Stats[3]=qa.Contains("strong-")?50:2;
                skill=1;
                lesson=int.Parse(System.Environment.GetEnvironmentVariable("PET_ROOM"))-1;
                if(qa.Contains("alt-"))d.Stats[2]=12;
                if(qa.Contains("rank-"))d.SetCampaignClears(lesson,qa.Contains("mix-")?9:4);
                Time.captureFramerate=qa.EndsWith("slow-controls-slime")?30:60;
                OpenLesson();
                return;
            }
            var slime=campaign.Slime;
            if(campaign.Motion.GraphBuildCount!=0){StopSlimeProof("unexpected tap graph in launch room");return;}
            if(!slime||!circuit||campaign.Owner.Lost){StopSlimeProof("invalid glass room");return;}
            if(qa.Contains("rim-") && campaign.Matter.EscapedCount>0 && Time.frameCount%15==0){
                float distance=0;
                int tail=0,disabled=0;
                for(int i=0;i<32;i++){
                    if(campaign.Matter.Escaped[i])continue;
                    var b=campaign.Matter.Bodies[i];
                    var d2=(b.position-campaign.Owner.Outlet.position).sqrMagnitude;
                    if(d2>distance){distance=d2;tail=i;}
                    if(!b.GetComponent<Collider>().enabled)disabled++;
                }
                var node=campaign.Matter.Bodies[tail];
                Debug.Log($"PET_RIM t={clock:F2} escaped={campaign.Matter.EscapedCount} captured={disabled} tail={tail} pos={campaign.Owner.Outlet.InverseTransformPoint(node.position):F3} v={node.linearVelocity:F2}");
                if(rimStart<0)rimStart=clock;
                if(clock-rimStart>4){StopSlimeProof("partial outlet");return;}
            }
            if(circuit.Free && qa.Contains("film-") && campaign.Matter.SimulationTime>.2f)
                Shot($"frame-{freeFrame++:D4}");
            if(circuit.Free && qa.Contains("overview-") && campaign.Matter.SimulationTime<.82f){
                float now=campaign.Matter.SimulationTime;
                if(now>.45f && now<.74f){
                    p=Press(108,777,freeFrame==0);
                    if(++freeFrame==4)Shot("overview");
                }else if(freeFrame>0)p=Release(108,777);
                if(freeFrame==4){
                    Check(holdingFreeMap && !slime.Pulling && slime.Launches==0,"minimap consumed the pull");
                    Debug.Log($"PET_MAP_PASS C{lesson+1}");
                }
                return;
            }
            if(qa.Contains("water-") && lesson==15){
                try{
                    script??=WaterProbe();
                    Check(script.MoveNext(),"water probe ended");
                    if(script.Current is PetTouch touch)p=touch;
                }catch(System.Exception e){StopSlimeProof(e.Message);}
                return;
            }
            if(circuit.Free && !qa.Contains("probe-") && !qa.Contains("recall-") && DiveLost){
                StopSlimeProof("defeat during replay "+loss);return;
            }
            if(campaign.Matter.EscapedCount==0&&!Framed()){StopSlimeProof("framing");return;}
            if(qa.Contains("reload-")){
                if(reloading!=null){
                    bool state=FreePickups?
                        d.Run!=null && circuit.Free.Pack(true)==reloadStop && d.Run.AirStop==reloadStop &&
                        d.Run.Booster==reloadBoost && trail.Mask==reloadStars && d.Run.SpentBugs==reloadBugs &&
                        powerOn==((reloadBoost&PowerSlot)!=0) && oxygenOn==((reloadBoost&AirSlot)!=0) && shields==(reloadBoost>>6)
                        :d.Run!=null && d.Run.AirStop==checkpointPad+1 && circuit.Pressed==d.Run.AirStop && powerOn;
                    if(d.Run?.Id!=reloading || !checkpointOn || !state || !RecallAvailable || (Lane-circuit.Points[checkpointPad]).magnitude>.085f){
                        StopSlimeProof("invalid booster reload");return;
                    }
                    Debug.Log($"PET_RELOAD_PASS C{BoostRoom} checkpoint={d.Run.AirStop} flags={d.Run.Booster}");
                    proofStopped=true;Application.Quit(0);return;
                }
                if(restartChecked && checkpointOn && !slime.Pulling){
                    reloading=d.Run.Id;
                    reloadStop=d.Run.AirStop;reloadBoost=d.Run.Booster;reloadStars=trail.Mask;reloadBugs=d.Run.SpentBugs;
                    Travel(lesson+1,Page.Slime);return;
                }
            }
            if(circuit.Free && qa.Contains("quick-") && d.Run!=null){
                retryId=d.Run.Id;restartChecked=true;
            }
            if(circuit.Free && qa.Contains("resume-")){
                if(reloading!=null && retryId==null){
                    if(d.Run?.Id!=reloading || d.Run.AirStop!=priorLaunches ||
                       circuit.Tank.AirStop!=priorLaunches || circuit.Free.Count==0 || slime.Launches!=0){
                        StopSlimeProof($"bad resume ticket={d.Run?.Id==reloading} persisted={d.Run?.AirStop} current={circuit.Tank.AirStop} expected={priorLaunches}");return;
                    }
                    Debug.Log($"PET_RESUME_PASS C{lesson+1} mask={circuit.Free.Mask} flags={priorLaunches}");
                    proofStopped=true;Application.Quit(0);return;
                }
                if(reloading==null && restartChecked && circuit.Pressed>0 && slime.Anchored && !slime.Pulling){
                    reloading=d.Run.Id;priorLaunches=circuit.Tank.AirStop;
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
            if(campaign.Owner.Completed && !qa.Contains("finish-recall-")){
                if(qa.Contains("ram-") && !crateCleared){
                    StopSlimeProof("mechanism not verified");return;
                }
                if((qa.Contains("resume-") && reloading==null) || !restartChecked || d.Run?.Id!=retryId || d.Need[2]<93 || heldFrames<2 ||
                   !circuit.ExitUnlocked || campaign.Matter.EscapedCount!=32){
                    StopSlimeProof("invalid retry or partial exit");return;
                }
                if(qa.Contains("fall-") && circuit.Tank.Rescues!=1){
                    StopSlimeProof("missed or repeated fall rescue");return;
                }
                if(qa.Contains("alt-"))for(int i=0;i<circuit.Pressed;i++){
                    if(circuit.Tank.HasAlt(i)&&!circuit.Tank.UsedAlt(i)){StopSlimeProof("missed fork");return;}
                }
                if(qa.Contains("rank-") && (trail==null || !trail.Complete)){
                    StopSlimeProof($"trail mask={trail?.Mask}");return;
                }
                if(circuit.Free && (!slime.Follow || circuit.Pressed!=circuit.Free.Required || !circuit.Free.Open)){
                    StopSlimeProof("free seals mismatch");return;
                }
                if(!circuit.Free && circuit.Tank && (panX<2f || panY<.40f || !slime.Follow || priorLaunches+slime.Launches<lesson+6)){
                    StopSlimeProof($"short route or no camera {panX:F2} {panY:F2}");return;
                }
                if(circuit.Tank)Debug.Log($"TANK_PAN x={panX:F3} y={panY:F3} aimFrames={heldFrames}");
                if(circuit.Tank)Debug.Log($"TANK_TIME deepest={circuit.Tank.Deepest:F2} rescues={circuit.Tank.Rescues}");
                if(circuit.Free){
                    foreach(var u in circuit.Free.Units)
                        if(u.Hits>0)Debug.Log($"PET_CONTACT C{lesson+1} kind={u.Kind} hits={u.Hits}");
                    Debug.Log($"PET_ROUTE C{lesson+1} stars={trail?.Mask} deepest={circuit.Tank.Deepest:F2} recoveries={circuit.Tank.Rescues}");
                    Debug.Log($"PET_SEALS_PASS C{lesson+1} mask={circuit.Free.Mask} escaped={campaign.Matter.EscapedCount} combo={circuit.Free.Motion.BestChain}");
                }
                Debug.Log($"PET_CONTROLS_PASS C{lesson+1} fps={Time.captureFramerate} launches={priorLaunches+slime.Launches} pads={circuit.Pressed} retry={(qa.Contains("quick-")?"skipped":"free")}");
                proofStopped=true;
                Application.Quit(0);
                return;
            }
            if(circuit.Tank && restartChecked && clock>1 && skill==1 && qa.Contains("gallery") && circuit.Pressed!=recordedStep && !circuit.Tank.Moving){
                recordedStep=circuit.Pressed;Shot("room-"+(lesson+1)+"-"+recordedStep);
            }
            if(restartChecked && (qa.Contains("probe-") || qa.Contains("recall-"))){
                try{
                    script??=qa.Contains("recall-")?RecallProof():BoostProof();
                    Check(script.MoveNext(),"booster proof ended");
                    if(script.Current is PetTouch gesture)p=gesture;
                }catch(System.Exception e){StopSlimeProof(e.Message);}
                return;
            }
            p=PilotGesture();
            // Capture the settled camera while the drag is locked, including
            // both ends of the crossing and the ballistic guide.
            if(restartChecked && circuit.Tank && qa.Contains("framed-") &&
               (circuit.Free?slime.Launches:circuit.Pressed)!=recordedStep && p.Up && slime.Pulling){
                recordedStep=circuit.Free?slime.Launches:circuit.Pressed;
                Shot("aim-"+(lesson+1)+"-"+recordedStep);
            }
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
                // Keep the dry sample clear of C16's new central fin.
                var goal=ui.Local(campaign.Owner.View.WorldToScreenPoint(
                    start-campaign.Root.TransformDirection(new Vector3(.088f*Mathf.Sign(circuit.Door.x),.118f,0))));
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
