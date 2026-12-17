#if UNITY_STANDALONE
using System.IO;
using UnityEngine;

namespace AlienPet.Abyss
{
    public sealed partial class LifeGame
    {
        // Invoked only by the opt-in desktop replay. State is the isolated QA
        // profile provided by InitProof. A new LifeGame owns each loaded scene.
        bool proofCaptured, proofStopped, shotPull;
        float proofReleaseTime=-1;
        int lastProofLaunch=-1,relayTick;
        float nextRouteSample;
        int tracked,heldFrames;
        bool wasPulling;
        Vector3 firstLens,aimLens;
        float panX,panY;

        bool Framed(){
            var view=campaign.Owner.View;
            var lens=view.transform;
            if(tracked++==0)firstLens=lens.position;
            var pan=lens.InverseTransformDirection(lens.position-firstLens);
            panX=Mathf.Max(panX,Mathf.Abs(pan.x));
            panY=Mathf.Max(panY,Mathf.Abs(pan.y));
            if(campaign.Slime.Pulling){
                if(!wasPulling)aimLens=lens.position;
                else if((aimLens-lens.position).sqrMagnitude>1e-8f)return false;
                heldFrames++;
            }
            wasPulling=campaign.Slime.Pulling;
            var v=view.WorldToViewportPoint(campaign.Slime.Centre());
            return v.z>0 && v.x>.01f && v.x<.99f && v.y>.05f && v.y<.95f;
        }
        bool MissedStar=>qa.EndsWith("miss-gallery-slime");
        int ProofRank=>MissedStar || qa.EndsWith("master-route-slime") || qa.EndsWith("rank-film-gallery-slime")?4:qa.EndsWith("mix-route-slime")?9:0;

        PetTouch PilotGesture()=>SlimePilot.Next(campaign,ui,lesson,dt,circuit && circuit.ExitUnlocked);
        void SlimeProof()
        {
            p=default;
            if(proofStopped) return;
            if(clock>55 || time>65) { StopSlimeProof("timeout"); return; }
            bool gallery=qa.EndsWith("gallery-slime");
            bool mature=qa.EndsWith("mature-gallery-slime")||qa.EndsWith("mature-film-gallery-slime");
            if(gallery && campaign){
                GlassProof(qa.EndsWith("film-gallery-slime"),mature);
                return;
            }
            if(page==Page.Age || page==Page.Hatch) Go(Page.Home);
            if(page==Page.Home)
            {
                bool adult=qa.EndsWith("adult-slime")||qa.EndsWith("mix-route-slime");
                adult|=mature;
                if(d.Stage==0&&adult){
                    d.Age=4;d.Intro=true;m.Save();
                    while(d.Stage<9){
                        var g=m.Goal;
                        d.XP=g.XP;d.Drops=g.Drops;d.Crystals=g.Crystals;d.Wins=g.Fresh;
                        for(int j=0;j<4;j++){
                            d.Need[j]=100;d.Stats[j]=g.Min;
                        }
                        d.Stats[2]+=g.Total-4*g.Min;
                        if(!m.Evolve()){StopSlimeProof("cannot prepare E9");return;}
                    }
                    Debug.Log("PET_SLIME_ADULT family="+m.Dna.Family);
                }
                if(d.Wins==Rooms.Length)
                {
                    if(d.Run!=null || d.Stats[1]-d.Album[d.Stage].Stats[1]!=4*Rooms.Length)
                    {
                        StopSlimeProof("wrong total rewards");
                        return;
                    }
                    proofStopped=true;
                    Debug.Log($"PET_SLIME_PASS rooms={d.Wins} agility={d.Stats[1]} drops={d.Drops} crystals={d.Crystals}");
                    Application.Quit(0);
                    return;
                }
                // Grant only the required care level and a healthy state.
                // Every prerequisite must be earned in the preceding rooms.
                d.Age=4; d.Intro=true;
                if(d.Stage==0)d.XP=30+40*(PetLifeModel.LessonLevel(1,Rooms.Length-1)-3);
                for(int i=0;i<d.Need.Length;i++) d.Need[i]=100;
                skill=1;
                lesson=d.Wins;
                if(d.Run!=null || !m.CanTrain || !m.Unlocked(skill,lesson) || m.Cleared(skill,lesson))
                {
                    StopSlimeProof("lesson unavailable");
                    return;
                }
                if(ProofRank>0){
                    d.Clears[PetLifeModel.LessonIndex(skill,lesson)]=ProofRank;
                    d.Lessons|=1<<PetLifeModel.LessonIndex(skill,lesson);
                }
                Debug.Log($"PET_SLIME_OPEN S{Rooms[lesson]} lesson={lesson} energy={d.Need[2]}");
                OpenLesson();
                return;
            }
            if(page==Page.Slime)
            {
                if(!campaign || !campaign.Slime || campaign.Owner==null) return;
                if(campaign.Definition.Order!=lesson+1) { StopSlimeProof("wrong scene"); return; }
                if(campaign.Owner.Lost) { StopSlimeProof("loss"); return; }
                if(!campaign.Owner.Completed && campaign.Matter.EscapedCount==0 && !Framed()){
                    StopSlimeProof("pet out of frame or aim drifting");return;
                }
                if(campaign.Owner.Completed){
                    if(SeekingPad || campaign.Matter.EscapedCount!=32){StopSlimeProof("closed gate or incomplete exit");return;}
                    if(finishAt==0){
                        if(heldFrames<2 || (lesson==4 && panY<.3f) || (lesson==1 && panX<.45f)){
                            StopSlimeProof("no follow");return;
                        }
                        Debug.Log($"PET_CAMERA lesson={lesson+1} frames={tracked} aim={heldFrames} x={panX:F3} y={panY:F3}");
                        if(qa.EndsWith("relay-reel-slime")&&lesson==2)Debug.Log($"PET_ACT_PASS frames={sampleIndex}");
                        Debug.Log($"PET_GLASS_PATH lesson={lesson+1} launches={campaign.Slime.Launches} pads={circuit?.Pressed??0}");
                    }
                }
                // StartRun charges on release, while Launches increments
                // on the next fixed tick. Allow that one-tick difference.
                if(proofReleaseTime<0)
                {
                    if(d.Run!=null || d.Need[2]<99)
                    {
                        StopSlimeProof("charged before release");
                        return;
                    }
                }
                else if(clock-proofReleaseTime>.10f && (campaign.Slime.Launches==0 || d.Run==null))
                {
                    StopSlimeProof("valid drag did not start a paid run");
                    return;
                }
                if(!proofCaptured && clock>=.64f)
                {
                    proofCaptured=true;
                    ScreenCapture.CaptureScreenshot(Path.Combine(qa,$"slime{lesson+1}.png"));
                }
                if(ProofRank>0 && (trail==null || trail.Count!=3)){StopSlimeProof("wrong replay");return;}
                if(trail!=null && campaign.Owner.Completed && !trail.Complete){
                    StopSlimeProof("missed star mask="+trail.Mask);return;
                }
                if(campaign.Slime.Launches>0 && clock>=nextRouteSample){
                    var q=campaign.Root.InverseTransformPoint(campaign.Slime.Centre());
                    int n=campaign.Slime.Launches;
                    Debug.Log($"ROOM_TRACE {Rooms[lesson]} {n} {clock:F3} {q.x:F4} {q.y:F4}");
                    if(n!=lastProofLaunch){
                        lastProofLaunch=n;
                        Shot($"view-{Rooms[lesson]}-{n}");
                    }
                    nextRouteSample=clock+.037f;
                }
                p=PilotGesture();
                if(p.Up && proofReleaseTime<0)proofReleaseTime=clock;
                if(qa.EndsWith("route-slime")&&p.Held&&campaign.Slime.Power>.045f&&
                    campaign.Slime.Launches==0&&!shotPull){
                    shotPull=true;
                    Shot($"aim-{Rooms[lesson]}");
                }
                return;
            }
            if(page==Page.Bonus)
            {
                var run=d.Run;
                if(run==null || !run.Won || run.Skill!=1 || run.Lesson!=lesson || d.Wins!=lesson ||
                   d.Need[2]<87 || d.Need[2]>88.01 || d.Need[0]<95 || d.Need[0]>96.01)
                {
                    StopSlimeProof("invalid win or training charge");
                    return;
                }
                if(MissedStar && (!run.Original || run.Lights!=0)){StopSlimeProof("fallback lost");return;}
                if(ProofRank>0 && !MissedStar){
                    if(run.Lights!=7){StopSlimeProof("missed trail");return;}
                    Debug.Log($"PET_TRAIL S{Rooms[lesson]} clears={ProofRank} collected=3/3");
                }
                int drops=d.Drops,crystals=d.Crystals;
                if(!m.Reward() || d.Run!=null || d.Wins!=lesson+1 || m.Clears(1,lesson)!=ProofRank+(MissedStar?0:1) || !m.Cleared(1,lesson) ||
                   d.Stats[1]-d.Album[d.Stage].Stats[1]!=4*d.Wins || m.Reward(id:run.Id))
                {
                    StopSlimeProof("missing or duplicate reward");
                    return;
                }
                Debug.Log($"PET_SLIME_WON S{Rooms[lesson]} wins={d.Wins} energy={d.Need[2]:F2} agility={d.Stats[1]}");
                if(gallery){
                    if(lesson!=0 || d.Stage!=(mature?9:0) || d.Drops!=drops+5 || d.Crystals!=crystals+(mature?0:1)){
                        StopSlimeProof("S1 stage or prize");return;
                    }
                    proofStopped=true;
                    Debug.Log($"PET_GLASS_PASS S1 E{d.Stage} {Screen.width}x{Screen.height} energy={d.Need[2]} agility=+4 drops=+5");
                    Application.Quit(0);
                    return;
                }
                Go(Page.Home);
                return;
            }
            StopSlimeProof("unexpected page");
        }

        void StopSlimeProof(string reason)
        {
            proofStopped=true;
            var slime=campaign ? campaign.Slime : null;
            Debug.LogError($"PET_SLIME_FAIL lesson={lesson} page={page} reason={reason} clock={clock:F2} " +
                $"launches={slime?.Launches} refusals={slime?.Refusals} cancels={slime?.Cancels} " +
                $"lastCancel={slime?.LastCancel} energy={d.Need[2]:F3} wins={d.Wins}");
            Application.Quit(2);
        }
    }
}
#endif
