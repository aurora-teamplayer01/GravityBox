#if UNITY_STANDALONE
using UnityEngine;

namespace AlienPet.Abyss
{
    public sealed partial class LifeGame
    {
        // Opt-in desktop replay. Reach the actual checkpoint, release a
        // partial hold, launch to the next contact and recall from there.
        System.Collections.IEnumerator RecallProof(){
            var s=campaign.Slime;
            int fps=Time.captureFramerate;
            bool gallery=qa.Contains("gallery");
            Check(checkpointPad>=0 && !checkpointOn && !RecallAvailable,"checkpoint on restart");
            while(!checkpointOn){
                Check(!DiveLost && !campaign.Owner.Completed && (FreePickups || circuit.Pressed<=checkpointPad+1),"missed checkpoint");
                yield return PilotGesture();
            }
            int stop=checkpointPad+1;
            bool correct=FreePickups?d.Run.AirStop==circuit.Free.Pack(true):circuit.Pressed==stop && d.Run.AirStop==stop;
            Check(RecallAvailable && correct && (d.Run.Booster&BeaconSlot)!=0 && d.Run.Id==retryId,"checkpoint activation/save");
            int before=s.Launches;
            if(gallery)Shot("recall-ready");
            yield return Press(RecallX,RecallY);
            for(int i=0;i<fps/2;i++)yield return Press(RecallX,RecallY,false);
            Check(Pool.HoldingRecall && !s.Pulling && recallHeld>.4f,"button did not capture");
            yield return Release(RecallX,RecallY);
            Check(!Recalling && !Pool.HoldingRecall && recallHeld==0 && !s.Pulling &&
                s.Launches==before && !campaign.Owner.Paused,"early release");

            bool finish=!FreePickups && qa.Contains("finish-recall-");
            int depart=stop+1;
            if(finish){
                for(int i=stop;i<Pool.Marks.Length;i++){
                    if(Pool.Marks[i].Car<0)continue;
                    depart=i+1;
                    if(qa.Contains("first-finish-recall-"))break;
                }
            }
            while((FreePickups?s.Launches==before || s.Pulling || (Lane-circuit.Points[checkpointPad]).magnitude<=.16f:
                circuit.Pressed<depart) || Pool.Moving || !s.Anchored){
                Check(!DiveLost && !campaign.Owner.Completed,"could not leave checkpoint");
                yield return PilotGesture();
            }
            Check(s.Launches>before && !s.Pulling && (Lane-circuit.Points[checkpointPad]).magnitude>.16f,
                "no travel after activation");
            int pressed=circuit.Pressed,rescues=Pool.Rescues;
            if(qa.Contains("drop-")){
                // Fall from the checkpoint side and remain on the floor
                // longer than the previous automatic rescue delay.
                Check(BoostRoom==11 && FreePickups,"drop fixture entry");
                for(int n=0;n<fps/2;n++)yield return null;
                for(int n=0;n<fps*3;n++)yield return null;
                Check(Lane.y<s.RoomMin.y+.07f && s.Anchored && Pool.Rescues==rescues &&
                    circuit.Pressed==pressed,"miss did not settle on floor");
                if(gallery)Shot("recall-floor");
                Debug.Log($"PET_RECALL_FLOOR C11 y={Lane.y:F3} automatic={Pool.Rescues-rescues}");
            }
            int launches=s.Launches;
            var saved=d.Run.AirStop;
            yield return Press(RecallX,RecallY);
            for(int n=0;n<fps*2;n++){
                Check(!Recalling && !s.Pulling && Pool.HoldingRecall && !DiveLost,"hold timing");
                if(gallery && n==fps)Shot("recall-holding");
                yield return Press(RecallX,RecallY,false);
            }
            Check(Recalling && campaign.Owner.Paused && !s.Pulling,"two-second hold");
            var frozen=campaign.Matter.SimulationTime;
            int charges=d.Run.Booster,lights=trail.Mask,bugs=d.Run.SpentBugs;
            int frames=0;
            bool moved=false;
            yield return Release(RecallX,RecallY);
            while(Recalling){
                Check(++frames<2*fps && campaign.Matter.SimulationTime==frozen && !DiveLost &&
                    circuit.Pressed==pressed && campaign.Owner.Paused,"flight simulation");
                if(!moved && recallTime>=recallDuration*.5f){
                    Check(floatOffset.magnitude>.08f,"missing flight arc");
                    moved=true;
                    if(gallery)Shot("recall-flight");
                }
                yield return null;
            }
            Check(moved && (s.Centre()-Pool.RecallDestination).magnitude<.003f &&
                Pool.Rescues==rescues+1 && campaign.Owner.CanControl,"missed return");
            for(int n=0;n<fps/3;n++)yield return null;
            Check(s.Anchored && OnSupport(checkpointPad) && !DiveLost && RecallAvailable &&
                circuit.Pressed==pressed && campaign.Matter.EscapedCount==0,"unsafe checkpoint");
            Check(d.Run.Id==retryId && d.Run.Booster==charges && d.Run.AirStop==saved &&
                trail.Mask==lights && d.Run.SpentBugs==bugs && s.Launches==launches,"changed attempt");
            if(gallery)Shot("recall-landed");
            yield return Press(195,422);
            Check(s.Pulling,"controls did not return");
            yield return Release(195,422);
            Check(!s.Pulling && s.Launches==launches,"unexpected launch");
            if(finish){
                // Leave time for normal stranded recovery above a raised
                // lift. With no rescue, replay each previously lit deck.
                for(int i=0;i<fps*3/2;i++)yield return null;
                int revisit=stop;
                while(!campaign.Owner.Completed){
                    Check(!DiveLost && circuit.Pressed>=pressed,"lost progress after recall");
                    if(s.Anchored && !s.Pulling){
                        for(int i=revisit;i<pressed;i++)
                            if(OnSupport(i))revisit=i+1;
                    }
                    yield return SlimePilot.Next(campaign,ui,lesson,dt,circuit,revisit<pressed?revisit:-1);
                }
                Check(circuit.ExitUnlocked && campaign.Matter.EscapedCount==32 &&
                    d.Run.Id==retryId,"did not exit after recall");
                Debug.Log($"PET_RECALL_EXIT C{BoostRoom:00} lights={circuit.Pressed} rescues={Pool.Rescues-rescues-1}");
            }
            Debug.Log($"PET_RECALL_PASS C{BoostRoom:00} fps={fps} pad={stop} retained={pressed} flightFrames={frames} ticket and boosters intact");
            proofStopped=true;
            Application.Quit(0);
            yield return null;
        }
    }
}
#endif
