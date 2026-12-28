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
        float panX,panY,contactPeak;
        long beforeXP;
        int expectStars,beforeDrops,beforeCrystals,beforeUnits;
        long beforeStats;
        string claimId;
        int capturedPage=-1;
        // Screenshot requests render at frame end. A navigation tap in
        // that frame would draw only the controls before the tapped one.
        bool RouteShot(int key,string name){
            if(clock<.18f)return false;
            if(capturedPage!=key){
                capturedPage=key;Shot(name);return false;
            }
            return clock>=.25f;
        }

        bool Framed(){
            var view=campaign.Owner.View;
            var lens=view.transform;
            if(tracked++==0)firstLens=lens.position;
            var pan=lens.InverseTransformDirection(lens.position-firstLens);
            panX=Mathf.Max(panX,Mathf.Abs(pan.x));
            panY=Mathf.Max(panY,Mathf.Abs(pan.y));
            if(campaign.Slime.Pulling){
                bool wide=lesson>=29 && circuit && circuit.Free;
                // Reconstruct the pet's screen position in the previous
                // frame independently. Only a breach may translate the
                // camera, and only by the exact overshoot.
                var shift=lens.position-aimLens;
                var expected=Vector3.zero;
                if(wide && wasPulling){
                    var target=ui.Pixel(195,413);
                    var at=view.WorldToScreenPoint(campaign.Slime.Centre()+shift);
                    float x=Screen.safeArea.width*.40f;
                    float y=(ui.Pixel(195,98).y-ui.Pixel(195,728).y)*.39f;
                    float dx=at.x-Mathf.Clamp(at.x,target.x-x,target.x+x);
                    float dy=at.y-Mathf.Clamp(at.y,target.y-y,target.y+y);
                    expected=(lens.right*dx+lens.up*dy)*(2*view.orthographicSize/Screen.height);
                }
                if(wasPulling && (shift-expected).sqrMagnitude>1e-8f){
                    Debug.LogError($"Aim moved by {shift}, expected {expected}");
                    return false;
                }
                if(wide && !campaign.Slime.PetAimMatchesTouch()){
                    Debug.LogError("Pull drifted from the screen gesture");
                    return false;
                }
                if(expected.sqrMagnitude>1e-8f)
                    Debug.Log($"PET_AIM_PAN C{lesson+1} translation={shift:F4} gesture=stable");
                // Keep the original anchor across stationary frames so even
                // slow accumulated drift is caught by the same tolerance.
                if(!wasPulling || expected.sqrMagnitude>0)aimLens=lens.position;
                heldFrames++;
            }
            wasPulling=campaign.Slime.Pulling;
            var v=view.WorldToViewportPoint(campaign.Slime.Centre()+(Recalling?floatOffset:Vector3.zero));
            bool visible=v.z>0 && v.x>.01f && v.x<.99f && v.y>.05f && v.y<.95f;
            if(!visible)Debug.LogError($"Outside safe frame at {v}, holding={wasPulling}");
            return visible;
        }
        bool MissedStar=>qa.EndsWith("miss-gallery-slime");
        int ProofRank=>MissedStar || qa.EndsWith("master-route-slime") || qa.EndsWith("rank-film-gallery-slime")?4:qa.EndsWith("mix-route-slime")?9:0;

        PetTouch PilotGesture()=>SlimePilot.Next(campaign,ui,lesson,dt,circuit);
        void SlimeProof()
        {
            p=default;
            if(proofStopped) return;
            bool fullRoute=qa.EndsWith("campaign-slime");
            if(qa.EndsWith("recovery-slime")){RecoveryProof();return;}
            if(qa.EndsWith("reef-slime")){ReefProof();return;}
            if(qa.EndsWith("wander-slime")){WanderProof();return;}
            if(qa.EndsWith("controls-slime")){GlassControls();return;}
            if(clock>95 || time>1800) { StopSlimeProof("timeout"); return; }
            bool gallery=qa.EndsWith("gallery-slime");
            bool mature=qa.EndsWith("mature-gallery-slime")||qa.EndsWith("mature-film-gallery-slime");
            if(gallery && campaign){
                GlassProof(qa.EndsWith("film-gallery-slime"),mature);
                return;
            }
            if(page==Page.Age || page==Page.Hatch) Go(Page.Home);
            if(page==Page.Home || (fullRoute && page==Page.Map))
            {
                bool adult=qa.EndsWith("adult-slime")||qa.EndsWith("mix-route-slime");
                adult|=mature;
                if(d.Stage==0&&adult){
                    d.Age=4;d.Intro=true;m.Save();
                    while(d.Stage<PetLifeModel.MaxStage){
                        SeedMoltRoute(d);
                        var g=m.Goal;d.PetDay=m.NextMoltDay;
                        d.XP=g.XP;d.Drops=g.Drops;d.Crystals=g.Crystals;d.Wins=g.Fresh;
                        for(int j=0;j<4;j++){
                            d.Need[j]=100;d.Stats[j]=g.Min;
                        }
                        d.Stats[2]+=g.Total-4*g.Min;
                        if(!m.Evolve()){StopSlimeProof("cannot prepare E10");return;}
                    }
                    // The E10 fixture starts the replay with an empty map.
                    for(int i=0;i<Rooms.Length;i++)d.SetCampaignClears(i,0);
                    d.CampaignWins=0;d.Lessons=0;System.Array.Clear(d.Clears,0,d.Clears.Length);
                    Debug.Log("PET_SLIME_ADULT family="+m.Dna.Family);
                }
                int total=Rooms.Length;
                if(total!=PetLifeModel.CampaignLength){StopSlimeProof("missing glass room");return;}
                if(d.CampaignWins==total)
                {
                    for(int i=0;i<total;i++)if(!m.Cleared(1,i)){StopSlimeProof("missing room "+i);return;}
                    if(d.Run!=null || d.TrainingWins!=0){StopSlimeProof("wrong total rewards");return;}
                    if(fullRoute && !RouteShot(99,"campaign-complete"))return;
                    proofStopped=true;
                    if(fullRoute){
                        Debug.Log($"PET_CAMPAIGN_PASS {total} first clears via map, all rooms using the Slime pull controller");
                    }
                    Debug.Log($"PET_SLIME_PASS rooms={total} agility={d.Stats[1]} drops={d.Drops} crystals={d.Crystals}");
                    Application.Quit(0);
                    return;
                }
                // Simulate care and training between rooms. No stage of the
                // first-clear route is marked cleared to reach its successor.
                d.Age=4; d.Intro=true;
                if(d.Stage==0 && d.CampaignWins==0)d.XP=10;
                int index=d.CampaignWins;
                if(d.Stage<PetLifeModel.CampaignStage(index)){
                    if(index==4 && !m.Cleared(1,3)){StopSlimeProof("missing C4 before E2");return;}
                    long earned=d.XP;
                    PrepareMolt();
                    d.XP=System.Math.Max(earned,d.XP);
                    if(!m.Evolve()){StopSlimeProof("campaign fixture evolution");return;}
                }
                if(m.Total<m.CampaignMin(index))d.Stats[0]+=m.CampaignMin(index)-m.Total;
                // The recorded jumps assume normal launch power. Restoring
                // cleanliness alone leaves passengers from the previous room.
                // Use the actual care action between lessons, never mid-flight.
                if(d.Parasites>0){
                    Debug.Log($"PET_ROUTE_BATH before C{index+1}, passengers={d.Parasites}");
                    for(int step=0;step<3;step++)
                        for(int region=0;region<(step==2?2:3);region++)
                            if(!m.Wash(step,region)){StopSlimeProof("between-room bath");return;}
                    if(d.Parasites!=0){StopSlimeProof("passengers after bath");return;}
                }
                for(int i=0;i<d.Need.Length;i++) d.Need[i]=100;
                if(fullRoute && page==Page.Home){
                    if(!RouteShot(0,"campaign-home"))return;
                    p=Press(195,755);return;
                }
                if(fullRoute && (skill!=1 || m.NextCampaign!=index)){StopSlimeProof("wrong map or next room");return;}
                skill=1;
                lesson=index;
                if(d.Run!=null || !m.CanTrain || !m.Unlocked(skill,lesson) || m.Cleared(skill,lesson))
                {
                    StopSlimeProof("lesson unavailable");
                    return;
                }
                if(ProofRank>0){
                    d.SetCampaignClears(lesson,ProofRank);
                }
                if(fullRoute){
                    if(clock<=dt*1.5f)PrepareCampaign();
                    if(!RouteShot(10+index,"campaign-map-"+index))return;
                    p=Press(194,210);
                    return;
                }
                Debug.Log($"PET_SLIME_OPEN S{Rooms[lesson]} lesson={lesson} energy={d.Need[2]}");
                OpenLesson();
                return;
            }
            if(page==Page.Slime)
            {
                if(!campaign || !campaign.Slime || campaign.Owner==null) return;
                if(pet.Liquid<.1f)contactPeak=Mathf.Max(contactPeak,pet.Tissue.Compress);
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
                        Debug.Log($"PET_GLASS_WEIGHT lesson={lesson+1} peak={contactPeak:F3}");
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
                if(!MissedStar && trail!=null && campaign.Owner.Completed && !trail.Complete && qa.EndsWith("-route-slime")){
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
                if(run==null || !run.Won || !run.Campaign || run.Lesson!=lesson || d.CampaignWins!=lesson ||
                   d.Need[2]<93 || d.Need[2]>94.01 || d.Need[0]<95 || d.Need[0]>96.01)
                {
                    StopSlimeProof("invalid win or training charge");
                    return;
                }
                expectStars=(run.Lights&1)+((run.Lights>>1)&1)+((run.Lights>>2)&1);
                if(MissedStar && (run.Original || run.Lights!=3)){StopSlimeProof("lost optional stars");return;}
                Debug.Log($"PET_STARS C{lesson+1} collected={expectStars}/3");
                if(ProofRank>0 && !MissedStar){
                    if(run.Lights!=7){StopSlimeProof("missed trail");return;}
                    Debug.Log($"PET_TRAIL S{Rooms[lesson]} clears={ProofRank} collected=3/3");
                }
                beforeXP=d.XP;beforeDrops=d.Drops;beforeCrystals=d.Crystals;
                beforeStats=m.Total;beforeUnits=d.Wins;claimId=run.Id;
                // Let the regular pending-win page grant the XP automatically.
                return;
            }
            if(page==Page.Win){
                if(fullRoute && !RouteShot(50+lesson,"campaign-win-"+(lesson+1)))return;
                int xp=PetLifeModel.FirstCampaignXP(lesson)/(ProofRank>0?3:1);
                if(claimId==null || d.Run!=null || d.CampaignWins!=lesson+1 || m.Clears(1,lesson)!=ProofRank+1 ||
                   !m.Cleared(1,lesson) || d.Wins!=beforeUnits || m.Total!=beforeStats || m.LastStars!=expectStars || d.Drops!=beforeDrops+(expectStars==3?3:0) ||
                   d.Crystals!=beforeCrystals || d.XP!=beforeXP+xp || m.LastCampaignXP!=xp || m.Reward(id:claimId))
                {
                    StopSlimeProof("missing or duplicate reward");
                    return;
                }
                Debug.Log($"PET_SLIME_WON C{lesson+1} wins={d.CampaignWins} energy={d.Need[2]:F2} xp=+{xp}");
                if(gallery){
                    if(lesson!=0 || d.Stage!=(mature?PetLifeModel.MaxStage:0)){
                        StopSlimeProof("S1 stage or prize");return;
                    }
                    proofStopped=true;
                    Debug.Log($"PET_GLASS_PASS S1 E{d.Stage} {Screen.width}x{Screen.height} energy={d.Need[2]} xp=+{xp}");
                    Application.Quit(0);
                    return;
                }
                if(fullRoute){
                    p=Press(195,784);return;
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
