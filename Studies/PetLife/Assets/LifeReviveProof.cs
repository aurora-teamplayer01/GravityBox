#if UNITY_STANDALONE
using UnityEngine;

namespace AlienPet.Abyss
{
    public sealed partial class LifeGame
    {
        // Visit an actual rest first, then stand still on a laser / underwater.
        // All movement and ad choices use the regular input path.
        int reviveFrames;
        void ReviveProof(){
            p=default;back=false;
            if(Application.isBatchMode)Application.targetFrameRate=-1;
            try{
                if(!campaign){
                    skill=1;lesson=qa.EndsWith("air-revive-ads")?15:qa.EndsWith("fish-revive-ads")?16:11;
                    OpenLesson();
                    return;
                }
                Check(++reviveFrames<3600,"revive timeout "+adPanel+" / "+circuit.Pressed+" / "+loss);
                script??=TryRevive();
                if(!script.MoveNext()){if(!loading)Application.Quit(0);return;}
                if(script.Current is PetTouch touch)p=touch;
            }catch(System.Exception e){
                Debug.LogError("PET_REVIVE_FAIL "+e);
                Application.Quit(1);
            }
        }

        System.Collections.IEnumerator TryRevive(){
            bool tank=Pool.Flooded,fish=qa.EndsWith("fish-revive-ads");
            while(!DiveLost && !(tank?checkpointOn && (fish?reef.Warning>0:Pool.Breath<1):laserIndex>=0))
                yield return PilotGesture();
            while(!CanRetryDive)yield return null;
            for(int i=0;i<16;i++)yield return null;
            int target=circuit.Pressed,mask=circuit.Free.Mask;
            Check(loss==(fish?2:tank?1:3) && CanReviveHere &&
                (tank?revivePad==checkpointPad && checkpointOn:circuit.Free.Lit(revivePad)),
                $"revive location C{BoostRoom} switch {circuit.Pressed} loss {loss} ledge {revivePad+1}");
            var id=d.Run.Id;
            float frozen=campaign.Matter.SimulationTime;
            var stars=trail.Mask;
            int launches=campaign.Slime.Launches,pad=revivePad;
            double energy=d.Need[2];
            Shot("revive");yield return null;
            yield return Press(195,DivePanelY+261);yield return Release(195,DivePanelY+261);
            Check(adPanel==AdPanel.Video && !d.Run.Revived && d.Run.Defeat!=0,"early revive");
            if(!tank){
                while(!adReleased || adClock<.5f)yield return null;
                yield return Press(195,740);yield return Release(195,740);
                Check(adPanel==AdPanel.None && !d.Run.Revived && CanReviveHere &&
                    d.Run.Defeat==loss && campaign.Owner.Paused,"skipping video revived pet");
                yield return Press(195,DivePanelY+261);yield return Release(195,DivePanelY+261);
                Check(adPanel==AdPanel.Video,"second attempt after skip");
            }
            while(!videoDone)yield return null;
            Check(videoEarned && d.Run.Revived && d.Run.Defeat==0 && revivePending && !GrantRevive() &&
                campaign.Owner.Paused && campaign.Matter.SimulationTime==frozen,"revive grant or pause");
            yield return Press(195,740);yield return Release(195,740);
            for(int i=0;i<45;i++)yield return null;
            Check(!DiveLost && !CanReviveHere && campaign.Owner.CanControl && campaign.Slime.Anchored &&
                OnSupport(pad) && circuit.Pressed==target && circuit.Free.Mask==mask && Pool.Breath>.99f,
                $"unsafe return C{BoostRoom} {Lane} air {Pool.Breath} switch {circuit.Pressed} loss {loss}");
            Check(d.Run.Id==id && d.Need[2]==energy && campaign.Slime.Launches==launches &&
                (trail.Mask&stars)==stars,"lost ticket, energy, stars or accidental launch");
            Shot("revived");yield return null;
            yield return Press(195,422);
            Check(campaign.Slime.Pulling,"no control after revive");
            yield return Release(195,422);
            yield return Press(352,47);yield return Release(352,47);
            Check(d.Run.Id==id && d.Run.Revived && campaign.Slime.Launches==0,"retry reset revive");
            Debug.Log($"PET_REVIVE_PASS C{BoostRoom} ledge={pad+1} retained={target} once per ticket");
        }
    }
}
#endif
