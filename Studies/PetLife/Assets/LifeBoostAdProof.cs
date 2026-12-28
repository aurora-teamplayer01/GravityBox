#if UNITY_STANDALONE
using UnityEngine;

namespace AlienPet.Abyss
{
    public sealed partial class LifeGame
    {
        // PET_QA=.../booster-ads. Use the shipped touch path for each jump
        // and each choice. The sandbox profile is never an owner's save.
        int offerFrames;
        void BoostAdProof(){
            p=default;back=false;
            if(Application.isBatchMode)Application.targetFrameRate=-1;
            try{
                if(!campaign){
                    skill=1;lesson=qa.EndsWith("early-booster-ads")?3:qa.EndsWith("spring-booster-ads")?5:
                        qa.EndsWith("reserve-booster-ads")?7:qa.EndsWith("cargo-booster-ads")?8:qa.EndsWith("reactor-booster-ads")?9:
                        (qa.EndsWith("flux-booster-ads") || qa.EndsWith("tempo-booster-ads"))?int.Parse(System.Environment.GetEnvironmentVariable("PET_ROOM"))-1:
                        qa.EndsWith("aim-booster-ads")?10:qa.EndsWith("oxygen-booster-ads")?15:11;
                    // C06 and C10 follow a free upgrade. Only the ad ledger
                    // is primed, the room is played with regular touches.
                    if((lesson==5 || lesson==9) && ads.FreeCharge){
                        Check(ads.SpendFree("previous-room",(int)Aid.Power,5),"previous free charge");
                        ads.EndTicket("previous-room");
                    }
                    OpenLesson();
                    return;
                }
                Check(++offerFrames<2700,"boost ad timeout "+adPanel+" / "+circuit.Pressed+" / "+offerAid);
                script??=lesson>=FluxStart?TryFieldOffer():lesson<10?TryCargoOffer():lesson==11?TryShieldUpgrade():TryFreeUpgrade();
                if(!script.MoveNext()){if(!loading)Application.Quit(0);return;}
                if(script.Current is PetTouch touch)p=touch;
            }catch(System.Exception e){
                Debug.LogError("PET_BOOST_AD_FAIL "+e);
                Application.Quit(1);
            }
        }

        System.Collections.IEnumerator TryFieldOffer(){
            while(!offering && offerFrames<850)yield return PilotGesture();
            int stop=circuit.Free.PowerPad+1;
            Check(offering && offerAid==Aid.Power && padNumber==stop && AtBoostRest(),"safe power offer");
            int seals=circuit.Free.Mask;
            int frame=offerFrames;
            while(adPanel==AdPanel.None){
                if(!offering || settledFor==0)frame=offerFrames;
                yield return null;
            }
            int duration=offerFrames-frame;
            Check(duration>=89 && duration<=92 && padNumber==stop && circuit.Free.Mask==seals &&
                adPanel==AdPanel.Boost && campaign.Owner.Paused && ads.DayVideos==0,
                $"offer timing C{BoostRoom} pad {stop} after {duration} frames");
            Shot(lesson>=TempoStart?"tempo-offer":"flux-offer");
            yield return null;
            Debug.Log($"PET_BOOST_AD_PASS C{BoostRoom} Power stop={stop} frames={duration} no autoplay");
        }

        System.Collections.IEnumerator TryCargoOffer(){
            bool reserve=lesson==7;
            bool free=lesson==3 || lesson==8;
            if(reserve){
                Check(ads.Complete("prior",true,6) && ads.ShowInterstitial("prior"),"prime cooldown");
                Check(ads.ActiveWait>0 && ads.FreeCharge && ads.DayBoosts==0,"C08 setup");
            }
            while(!offering && offerFrames<830)yield return PilotGesture();
            Check(offering && AtBoostRest() && powerOn && offerAid==Aid.Power && FreeBoostAvailable==(free || reserve),
                $"no offer in C{BoostRoom}, pad {circuit.Pressed}, power {powerOn}, at {Lane}, launches {campaign.Slime.Launches}");
            string id=d.Run.Id;
            Shot("landing");yield return null;
            if(lesson==3){
                while(settledFor<1)yield return null;
                var launches=campaign.Slime.Launches;
                yield return Press(195,422);
                Check(!offering && settledFor==0 && campaign.Slime.Pulling,"tap did not interrupt wait");
                yield return Release(195,422);
                Check(!ads.Offered(id) && campaign.Slime.Launches==launches,"cancel counted as refusal or launch");
                while(!offering)yield return null;
            }
            int start=offerFrames;
            while(adPanel==AdPanel.None){
                // Count from settled contact, not from the first touch of
                // glass while the body may still be bouncing.
                if(!offering || settledFor==0)start=offerFrames;
                yield return null;
            }
            Check(offerFrames-start>=89 && offerFrames-start<=92,"stationary frames "+(offerFrames-start));
            Check(adPanel==AdPanel.Boost && campaign.Owner.Paused,"boost dialog");
            while(!adReleased)yield return null;
            if(reserve){
                Check(circuit.Pressed==2 && CanWatchBoost && ads.FreeCharge,"C08 pad");
                Shot("choice");yield return null;
            }
            int accept=reserve?578:free && lesson>=5?506:545;
            yield return Press(195,accept);yield return Release(195,accept);
            if(!free){
                Check(adPanel==AdPanel.Video && ads.DayVideos==1 && aimCharges==0,"missing guide video");
                while(!videoDone)yield return null;
                yield return Press(195,739);yield return Release(195,739);
            }
            if(reserve)Check(ads.FreeCharge,"video spent the free upgrade");
            Check(adPanel==AdPanel.Resume && aimCharges==5 && ads.Pips(id)==5,"landing guide reward");
            while(!adReleased)yield return null;
            yield return Press(195,545);yield return Release(195,545);
            Check(!campaign.Owner.Paused && d.Run.Id==id && ads.DayVideos==(free?0:1),"resume after guide");
            Debug.Log($"PET_BOOST_AD_PASS C{BoostRoom} safe ledge, guide x5, videos={ads.DayVideos}");
        }

        System.Collections.IEnumerator TryFreeUpgrade(){
            bool air=lesson==15;
            var s=campaign.Slime;
            while(!(air?oxygenOn:powerOn))yield return PilotGesture();
            while(!offering && offerFrames<650)yield return null;
            Check(offering && offerAid==(air?Aid.Oxygen:Aid.Power) && FreeBoostAvailable,
                "missing upgrade C"+BoostRoom+" "+offerAid+" pad "+circuit.Pressed+" at "+Lane);
            var id=d.Run.Id;
            Shot("charge");
            for(int i=0;i<5;i++)yield return null;
            while(adPanel==AdPanel.None)yield return null;
            Check(adPanel==AdPanel.Boost,"upgrade dialog");
            while(!adReleased)yield return null;
            yield return Press(195,506);
            yield return Release(195,506);
            Check(adPanel==AdPanel.Resume && ads.Pips(id)==(air?1:5),"missing earned charge");
            while(!adReleased)yield return null;
            yield return Press(195,545);
            yield return Release(195,545);
            Check(adPanel==AdPanel.None && !campaign.Owner.Paused && !FreeBoostAvailable,"return to ledge");
            if(!air){
                int before=s.Launches;
                for(int pass=0;pass<2;pass++){
                    yield return Press(195,422);
                    Check(s.ToLane(ui.Pixel(195,422),out var origin),"aim press");
                    // Aim slightly right at the face of C11's low fin:
                    // a short straight-up toss ends on the floor, behind the HUD.
                    var end=ui.Local(campaign.Owner.View.WorldToScreenPoint(
                        origin-campaign.Root.TransformDirection(new Vector3(.074f,.13f,0))));
                    for(int i=0;i<7;i++)yield return Press(end.x,end.y,false);
                    Check(aimShown && aimCharges==5 && s.Launches==before,
                        $"guide or cancelled shot: shown={aimShown}, charges={aimCharges}, launches={s.Launches}, impact={guide?.Impact.gameObject.activeSelf}");
                    if(pass==0){
                        yield return Press(195,422,false);
                        yield return Release(195,422);
                    }else{
                        Shot("aim");
                        for(int i=0;i<5;i++)yield return Press(end.x,end.y,false);
                        yield return Release(end.x,end.y);
                    }
                    for(int i=0;i<5;i++)yield return null;
                }
                Check(s.Launches==before+1 && aimCharges==4 && ads.Pips(id)==4,"aim spend");
            }
            yield return Press(352,47);
            yield return Release(352,47);
            Check(d.Run.Id==id && ads.Offered(id) && (air?Pool.DeepTank && Pool.Oxygen:aimCharges==4),"retry state");
            if(air){
                while(Pool.Breath>=1 && !campaign.Owner.Completed)yield return PilotGesture();
                float start=campaign.Matter.SimulationTime,breath=Pool.Breath;
                while(campaign.Matter.SimulationTime-start<1 && !DiveLost)yield return null;
                float elapsed=campaign.Matter.SimulationTime-start;
                float used=(breath-Pool.Breath)*Mathf.Lerp(5,7,(d.Stats[3]-2)/24f);
                Check(!DiveLost && Mathf.Abs(used-elapsed/4)<.01f,"air drain "+used+" over "+elapsed);
                Shot("dive");
                for(int i=0;i<6;i++)yield return null;
            }
            Debug.Log(air?"PET_BOOST_AD_PASS C16 tank 1/4 drain on retry":"PET_BOOST_AD_PASS C11 guide cancel, launch, retry 4/5");
        }

        System.Collections.IEnumerator TryShieldUpgrade(){
            bool free=FreeBoostAvailable;
            string phase=free?"free":"video";
            while(shields==0)yield return PilotGesture();
            while(!offering)yield return null;
            Check(offerAid==Aid.Shield && shields==3 && !campaign.Owner.Paused,"shield pickup");
            var id=d.Run.Id;
            int before=campaign.Slime.Launches;
            Shot("chip-"+phase);
            yield return null;
            while(adPanel==AdPanel.None)yield return null;
            Check(adPanel==AdPanel.Boost && campaign.Owner.Paused,"boost modal");
            float frozen=campaign.Matter.SimulationTime;
            while(adClock<1)yield return null;
            Shot("offer-"+phase);
            for(int i=0;i<5;i++)yield return null;
            if(!free){
                Check(adPanel==AdPanel.Boost && ads.SessionBoosts==0,"countdown autoplay");
                for(int i=0;i<5;i++)yield return null;
            }
            yield return Press(195,free?506:545);
            yield return Release(195,free?506:545);
            if(!free){
                Check(adPanel==AdPanel.Video && ads.SessionBoosts==1 && shields==3,"unearned video");
                while(!videoDone)yield return null;
                Check(videoEarned && sparePlates==3 && shields==6,"video reward");
                Shot("offer-earned");yield return null;
                yield return Press(195,740);
                yield return Release(195,740);
            }
            Check(campaign.Matter.SimulationTime==frozen && campaign.Slime.Launches==before,
                "simulation or pointer advanced under the offer");
            if(adPanel==AdPanel.Resume){
                while(!adReleased || adClock<.5f)yield return null;
                Shot("resume-"+phase);yield return null;
                yield return Press(195,545);
                yield return Release(195,545);
            }
            Check(adPanel==AdPanel.None && !campaign.Owner.Paused && d.Run.Id==id && shields==6 &&
                ads.Pips(id)==3 && !ads.FreeCharge && !campaign.Slime.Pulling,"resume same ticket");
            while(laserIndex<0 && !DiveLost && !campaign.Owner.Completed)yield return PilotGesture();
            Check(LaserPad(laserIndex),"expected first laser");
            while(laserSeconds<LaserDelay && !DiveLost)yield return null;
            Check(!DiveLost && sparePlates==2 && shields==5 && ads.Pips(id)==2 && d.Run.Booster>>6==3,"first hit");
            yield return Press(352,47);
            yield return Release(352,47);
            Check(d.Run.Id==id && shields==2 && ads.Offered(id) && sparePlates==2,"retry restored spent plate");
            if(free){
                Check(m.Abandon(id),"free run exit");
                OpenLesson();
                yield break;
            }
            Debug.Log("PET_BOOST_AD_PASS C12 free and video, frozen world, three spare plates each, no retry refill");
        }
    }
}
#endif
