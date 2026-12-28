#if UNITY_STANDALONE
using UnityEngine;
using GravityBox.Venom;
using static UnityEngine.Mathf;

namespace AlienPet.Abyss
{
    public sealed partial class LifeGame
    {
        // Drive the real pads and UI. No direct mutation of booster or loss state.
        System.Collections.IEnumerator BoostProof(){
            var s=campaign.Slime;
            bool bare=qa.Contains("bare-");
            bool pictures=qa.Contains("gallery");
            string id=d.Run.Id;
            double energy=d.Need[2];
            int fps=Time.captureFramerate;
            float Now()=>campaign.Matter.SimulationTime;
            Check(!powerOn && !oxygenOn && shields==0 && !checkpointOn && d.Run.Booster==0,"retry kept booster");
            if(BoostRoom==41 && qa.Contains("edge-")){
                int pad=circuit.Free.PowerPad;
                bool miss=qa.Contains("miss-");
                while(s.Launches==0)yield return PilotGesture();
                for(int n=0;n<fps;n++){
                    Check(!OnSupport(pad),"probe reached the original strip");
                    yield return null;
                }
                Check(s.Anchored && powerOn==!miss && (d.Run.Booster&PowerSlot)==(miss?0:PowerSlot),
                    "edge pickup at "+Lane+" power="+powerOn);
                Check(!checkpointOn && shields==0 && circuit.Free.Mask==0 && laserIndex<0,"unrelated trigger");
                // The independent flight pickup in the first chapter can
                // catch a near pass, but a wider miss must still miss.
                bool Swept(float height)=>BoostTouch(new(-.1f,height),new(.1f,height),Vector2.zero,FlightReach)<=1;
                Check(Swept(.06f) && !Swept(.08f),"flight pickup radius");
                Debug.Log($"PET_BOOST_EDGE_PASS C41 offset={Lane.x-circuit.Points[pad].x:F3} power={powerOn}");
            }else if(BoostRoom==5){
                while(s.Launches==0)yield return PilotGesture();
                while(!s.Anchored || shields==0)yield return null;
                for(int i=0;i<fps/3;i++)yield return null;
                Check(shields==3 && d.Parasites==0,"missing plates");
                yield return Press(195,422);
                var end=ReefDrag(new Vector2(1,-.12f));
                yield return Press(end.x,end.y,false);yield return Release(end.x,end.y);
                for(int i=0;i<fps && shields==3;i++)yield return null;
                Check(shields==2 && d.Run.SpentBugs==1 && d.Parasites==0,"crawler not blocked "+Lane);
                Debug.Log("PET_BUG_BLOCK crawler cleared, two plates intact");
            }else if(BoostRoom==12){
                while(laserIndex<0 && !DiveLost && !campaign.Owner.Completed)yield return PilotGesture();
                Check(LaserPad(laserIndex) && shields==(bare?0:3),"first laser or shield");
                float start=Now()-laserSeconds;
                while(laserSeconds<.56f && !DiveLost)yield return null;
                yield return Press(37,47);yield return Release(37,47);
                float frozen=laserSeconds;
                for(int i=0;i<fps/3;i++)yield return null;
                Check(page==Page.Pause && frozen==laserSeconds,"laser ran while paused");
                yield return Press(195,420);yield return Release(195,420);
                bool captured=false;
                while(!DiveLost && laserSeconds<LaserDelay && Now()-start<3.25f){
                    if(pictures && !captured && laserSeconds>2.25f){captured=true;Shot("laser-warning");}
                    yield return null;
                }
                float elapsed=Now()-start;
                Check(Abs(elapsed-3)<.09f,"laser timing "+elapsed);
                for(int i=0;i<fps/8;i++)yield return null;
                if(pictures)Shot(bare?"burn":"shatter");
                if(bare){
                    Check(loss==3 && d.Run.Defeat==3 && !m.Win(id),"laser failed to end run");
                    while(!CanRetryDive)yield return null;
                    for(int i=0;i<fps/2;i++)yield return null;
                    if(pictures)Shot("retry");
                    yield return Press(195,DivePanelY+190);yield return Release(195,555);
                    Check(!DiveLost && !campaign.Owner.Paused && s.Launches==0 && d.Run.Defeat==0,"retry lost");
                }else{
                    for(int i=0;i<fps;i++)yield return null;
                    Check(shields==2 && !DiveLost && d.Run.Booster>>6==2,"multiple plates lost");
                }
                Debug.Log($"PET_LASER elapsed={elapsed:F3} bare={bare} shield={shields}");
                if(!bare && qa.Contains("plates-")){
                    // Three fresh landings. Impacts 2,3 consume the remaining
                    // shield. The fourth must cause the normal defeat.
                    for(int i=2;i<=4;i++){
                        int before=s.Launches;
                        yield return Press(195,422);
                        Check(s.ToLane(ui.Pixel(195,422),out var a),"no launch surface");
                        var end=ui.Local(campaign.Owner.View.WorldToScreenPoint(a-campaign.Root.up*.054f));
                        for(int f=0;f<6;f++)yield return Press(end.x,end.y,false);
                        yield return Release(end.x,end.y);
                        for(int f=0;f<fps*4 && !DiveLost;f++)yield return null;
                        Check(s.Launches==before+1 && shields==Max(0,3-i) && DiveLost==(i==4),
                            "plate "+i+" shield="+shields+" loss="+loss+" at="+Lane);
                    }
                    Check(loss==3 && d.Run.Defeat==3,"missing fourth hit");
                    Debug.Log("PET_PLATES_PASS 3 defended, fourth ended run");
                }
            }else if(BoostRoom==17){
                while(reef.Threat<0 && !DiveLost && !campaign.Owner.Completed)yield return PilotGesture();
                float start=Now();
                Check(reef.Threat>=0 && shields==3,"fish approach");
                while(shields==3 && !DiveLost && Now()-start<3.5f)yield return null;
                Check(shields==2 && !DiveLost && reef.Threat<0,"fish bypassed shield");
                if(pictures)Shot("fish");
                Debug.Log($"PET_FISH_BLOCK air={Pool.Breath:F2} charges={shields}");
            }else if(BoostRoom==16){
                while(Pool.Breath>=1 && !campaign.Owner.Completed)yield return PilotGesture();
                Check(Pool.Oxygen==!bare,"air pickup");
                float start=Now(),air=Pool.Breath;
                while(Now()-start<1.50f && !DiveLost)yield return null;
                float rate=(air-Pool.Breath)/(Now()-start);
                Check(!DiveLost && Abs(rate-(bare?.2f:.1f))<.005f,"oxygen drain "+rate);
                if(pictures)Shot("oxygen");
                Debug.Log($"PET_OXYGEN bare={bare} rate={rate:F4}/s");
            }else if(!FreePickups && Pool.RiseSeconds>0){
                while(circuit.Pressed<Pool.RiseAfter)yield return PilotGesture();
                float start=Now(),y=Pool.Surface;
                while(Now()-start<1.5f && !DiveLost)yield return null;
                Check(Pool.Surface>y+.002f && Pool.Surface<=Pool.HighWater && !DiveLost,"water rise");
                if(pictures)Shot("tide");
                Debug.Log($"PET_RISE C{BoostRoom} surface={y:F4}->{Pool.Surface:F4}");
            }else{
                int pad=FreePickups?circuit.Free.PowerPad+1:BoostLayout[BoostRoom-21].Power;
                Check(pad>0,"no power socket in this test room");
                while((FreePickups?!powerOn:circuit.Pressed<pad) || !s.Anchored || Pool.Moving)yield return PilotGesture();
                Check(powerOn && s.ToLane(ui.Pixel(195,422),out _),"missing power");
                int before=s.Launches;
                yield return Press(195,422);
                Check(s.ToLane(ui.Pixel(195,422),out var a),"no pull");
                foreach(float distance in new[]{.18f,.20f,.30f}){
                    var end=ui.Local(campaign.Owner.View.WorldToScreenPoint(a-campaign.Root.up*distance));
                    for(int i=0;i<5;i++)yield return Press(end.x,end.y,false);
                    float want=distance>.25f?5.1f:COgheSlimeControl.SpeedFor(COgheSlimeControl.PowerFor(distance));
                    Check(Abs(s.PreviewVelocity.magnitude-want)<.003f,"aim "+distance+" "+s.PreviewVelocity);
                    if(distance>.25f){
                        if(pictures){Shot("max-pull");yield return Press(end.x,end.y,false);}
                        yield return Release(end.x,end.y);
                    }
                }
                for(int i=0;i<fps/9;i++)yield return null;
                Check(s.Launches==before+1 && Abs(s.History[^1].Speed-5.1f)<.003f,"release");
                if(pictures)Shot("red-wake");
                Debug.Log($"PET_POWER normal={COgheSlimeControl.MaxSpeed} peak={s.History[^1].Speed}");
            }
            Check(d.Run.Id==id && energy==d.Need[2] && campaign.Matter.Bodies.Length==32,"attempt changed");
            Debug.Log($"PET_BOOST_PASS C{BoostRoom} {fps}Hz");
            proofStopped=true;Application.Quit(0);
            yield return null;
        }
    }
}
#endif
