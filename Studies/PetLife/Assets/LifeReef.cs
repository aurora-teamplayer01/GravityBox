using GravityBox.Venom;
using UnityEngine;
using static UnityEngine.Mathf;
using static AlienPet.Abyss.PetUI;

namespace AlienPet.Abyss
{
    public sealed partial class LifeGame
    {
        GlassWildlife reef;
        Vector2 lastLane;
        Vector3 floatOffset;
        float sampledAt,reefUntil,defeatAge,ascent,depth;
        int lastRescue,pillMask;
        bool pillAfterLanding;
        float cureAt,bugAt=-10;
        Vector2 curePoint;
        float DivePanelY;
        byte loss;
        string reefNote;
        bool DiveLost=>loss!=0;
        bool CanRetryDive=>DiveLost && defeatAge>=ascent;
        // Launch velocity, not pull distance. In free flight the apex scales
        // with velocity squared, so leave some lift even at three riders.
        readonly struct JumpLoad {
            public readonly float Scale;
            public readonly string Badge,Notice;
            public JumpLoad(int count,int penalty){
                Scale=(100-penalty)*.01f;
                Badge=$"{count}  ·  Power −{penalty}%";
                Notice=$"Power −{penalty}%   ·   Retry for a pill";
            }
        }
        static readonly JumpLoad[] Loads={new(0,0),new(1,20),new(2,32),new(3,42)};
        static float JumpScale(int count)=>Loads[Clamp(count,0,3)].Scale;
        Vector2 Lane=>campaign.Root.InverseTransformPoint(campaign.Slime.Centre());
        Vector2 ReefPoint(Vector2 pos)=>ui.Local(campaign.Owner.View.WorldToScreenPoint(campaign.Root.TransformPoint(pos)));
        TankChamber Pool=>circuit?circuit.Tank:null;

        void StartReef(){
            cureAt=bugAt=-10;
            var s=campaign.Slime;
            float width=s.RoomMax.x-s.RoomMin.x;
            reef=FreePickups?new GlassWildlife(width,circuit.Free.Fishes,circuit.Free.Bugs,circuit.Free.Pills)
                :new GlassWildlife(lesson+1,s.RoomMin.y,width,Pool && circuit.Door.x<0);
            if(Pool && !FreePickups && Pool.Number>20 && Pool.Flooded){
                // Patrol the crossing, not the landing where the next drag
                // must be possible. The foundry has an explicit fish mark.
                for(int i=1;i<Pool.Marks.Length;i++){
                    if(Pool.Marks[i].Kind!="fish")continue;
                    var a=Pool.Landing(circuit,i-1);
                    var b=Pool.Landing(circuit,i);
                    reef.Crossing(a,b,Pool.Surface);
                }
            }
            lastLane=Lane;
            SupplyPill();
            lastRescue=Pool?Pool.Rescues:0;
            SetupBoost();
            if(d.Run?.Defeat>0)EndDive(d.Run.Defeat,true);
        }
        void ClearReef(){
            pillMask=0;cureAt=bugAt=-10;loss=0;sampledAt=reefUntil=ascent=defeatAge=0;lastRescue=0;
            revivePad=-1;revivePending=false;
            floatOffset=default;
            reef.Reset();
            lastLane=Lane;
            SupplyPill();
            SetupBoost();
        }
        void SupplyPill(){
            campaign.Slime.PetJumpScale=JumpScale(d.Parasites);
            // A falling spawn is not a launch position. Wait through the
            // landing bounce before placing the cure near the actual ground.
            pillAfterLanding=d.Parasites>0 && GlassLanding;
            bool supply=d.Parasites>0 && !pillAfterLanding;
            reef.Supply(lastLane,supply);
            if(supply){
                reefNote="Grab the pill to restore your jump";
                reefUntil=time+2.5f;
            }
        }

        // The offset used for each contact comes from the same lane as the
        // displayed item. Do not sweep across a rescue or checkpoint reload.
        static bool Crosses(Vector2 a,Vector2 b,Vector2 c,float reach){
            Vector2 v=b-a;
            float u=Clamp01(Vector2.Dot(c-a,v)/Max(v.sqrMagnitude,.0000001f));
            return (a+v*u-c).sqrMagnitude<=reach*reach;
        }
        void ReefMessage(string note,string sound){
            reefNote=note;reefUntil=time+2;
            Sound(sound,.43f);
        }
        bool UpdateReef(){
            if(revivePending){ResumeRevive();return true;}
            if(DiveLost){AnimateFailure();return true;}
            if(Recalling){ForgetBoostSweep();return true;}
            if(campaign.Owner.Completed || campaign.Owner.Lost || campaign.Matter.EscapedCount>0)return false;
            var tank=Pool;
            if(FreePickups && d.Run!=null && tank.AirStop!=d.Run.AirStop)StageFieldSave();
            if(tank && tank.Exhausted){EndDive(1);return true;}
            var here=Lane;
            float now=campaign.Matter.SimulationTime;
            float step=Clamp(now-sampledAt,0,.1f);
            bool continuous=now>=sampledAt && sampledAt>0 && (!tank || tank.Rescues==lastRescue);
            var from=continuous?lastLane:here;
            lastLane=here;sampledAt=now;lastRescue=tank?tank.Rescues:0;reef.Clock=now;
            if(pillAfterLanding && !GlassLanding)SupplyPill();
            ReadBoost(from,here,continuous);
            if(d.Run==null || !d.Run.Campaign || campaign.Slime.Launches==0 || !continuous)return false;
            if(StepLaser(here,step))return true;
            for(int i=0;i<reef.BugCount && d.Parasites<3;i++){
                if((d.Run.SpentBugs&(1<<i))!=0)continue;
                var bug=reef.Bugs[i];
                float hit=BoostTouch(from-bug.At(now-step),here-bug.At(now),Vector2.zero,.054f);
                if(hit>1)continue;
                if(shields>0 && hit>=shieldStart){
                    // ApplyParasite saves synchronously. Commit the spent
                    // plate in the same transaction as the neutralized bug.
                    BreakShield();
                    m.BlockParasite(i);
                    ReefMessage("Shield blocked a bug!","mbox_4");
                    break;
                }
                if(m.SetParasites(i)){
                    bugAt=time;
                    ReefMessage(Loads[d.Parasites].Notice,"creature_grumble");
                    campaign.Slime.PetJumpScale=JumpScale(d.Parasites);
                }
                break;
            }
            for(int i=0;i<reef.PillCount && d.Parasites>0;i++){
                if((pillMask&(1<<i))!=0 || !Crosses(from,here,reef.Pills[i],.074f))continue;
                if(m.SetParasites(-1)){
                    pillMask|=1<<i;cureAt=time;curePoint=reef.Pills[i];
                    campaign.Slime.PetJumpScale=1;
                    ReefMessage("All clean!   ·   Jump power restored","creature_gulp");
                }
                break;
            }
            if(tank && tank.Flooded){
                float prev=reef.Warning;
                bool exposed=tank.WetColumn(here.x) && here.y<tank.Surface-.002f && tank.Breath<1 && !tank.Moving;
                if(reef.Hunt(lesson+1,here,exposed,step) && !SoftenBite()){EndDive(2);return true;}
                if(reef.Warning>0 && prev==0)Sound("creature_hm",.35f);
            }
            return false;
        }

        void EndDive(byte cause,bool restore=false){
            if(DiveLost)return;
            loss=cause;DivePanelY=0;
            if(!restore){
                m.FailDive(cause);
                MetricEnd(false,cause==1?"oxygen":cause==2?"fish":"laser");
            }
            CancelInput();QuietTraining();
            if(!campaign.Owner.Paused)campaign.Owner.TogglePause();
            revivePad=AdAudience && m.CanRevive(d.Run?.Id)?FindRevivePad():-1;
            // During defeat the scene is frozen. Animate the 32 sampled points
            // as a group. No pad, exit, star or air pocket can score on the way up.
            depth=Max(0,Pool.Surface-Lane.y-.012f);
            ascent=loss==1?1.76f+Min(.95f,depth*.72f):1.38f;
            defeatAge=restore?ascent:0;
            if(!restore)Sound(loss==1?"creature_pant":"creature_splat",.49f);
        }
        void AnimateFailure(){
            if(!campaign.Owner.Paused)campaign.Owner.TogglePause();
            defeatAge+=dt;
            if(loss==1){
                float phase=Clamp01(InverseLerp(.59f,ascent-.36f,defeatAge));
                float drift=d.Reduced?0:.012f*Sin(phase*PI)*Sin(phase*5);
                float bob=d.Reduced?0:.008f*Sin(Max(0,defeatAge-ascent+.36f)*6);
                floatOffset=campaign.Root.TransformDirection(new Vector3(drift,depth*SmoothStep(0,1,phase)+bob,0));
            }
        }
        void PoseDiveLoss(){
            float t=defeatAge,dying=SmoothStep(0,1,t/.91f);
            float beat=d.Reduced?0:Sin(22*t)*(1-dying);
            cloud.Base+=floatOffset;
            cloud.Flight=cloud.Power=0;
            cloud.Look=beat*.6f;
            pet.LandingPose=true;
            pet.PetFace=new Vector4(1,.69f,-.7f,0);
            pet.ClosedEyes=dying;
            pet.PetMouth=new Vector4(.66f+.25f*beat-.52f*dying,-.86f,.04f,1-dying);
            pet.PetSkull=new Vector4(beat*.082f,.06f*beat,-9*dying,beat*12-16*dying);
            pet.PetTorso=new Vector4(.32f+.2f*beat,.04f,0,-.08f);
            var pose=pet.Tissue;
            pose.Compress=.52f*beat-.22f*dying;
            pet.Tissue=pose;
        }
        void DivePopup(){
            if(!CanRetryDive)return;
            // Freeze the chosen side even if the pet bobs across the centre.
            if(DivePanelY==0){
                var at=campaign.Owner.View.WorldToScreenPoint(campaign.Slime.Centre()+floatOffset);
                DivePanelY=ui.Local(at).y>424?118:514;
            }
            float f=d.Reduced?1:SmoothStep(0,1,(defeatAge-ascent)*4.6f);
            float y=DivePanelY+(1-f)*20;
            bool offer=CanReviveHere && CanOfferReward(RewardSlot.Revive);
            ui.Shade(.55f*f);
            ui.Station(29,y,332,offer?307:246,24);
            if(loss==1)ui.Badge("drop",195,y,68);
            else if(loss==3){
                ui.Dot(195,y,36,Navy);
                ui.Arc(195,y,31,3,0,2*PI,FinRed);
                ui.Line(167,y,223,y,8,FinRed);
                ui.Line(167,y,223,y,3,White);
                ui.Dot(195,y,9,White);
            }else{
                ui.Dot(195,y,37,Navy);
                ui.Dot(195,y,33,C(0x20546a));
                StripeFish(new Vector2(199,y),26,1,.6f,time);
            }
            ui.Text(loss==1?"COghe ran out of air!":loss==3?"The laser got COghe!":"The fish caught COghe!",195,y+61,21,White,true);
            ui.Text(loss==1?"Rest in a bubble or surface":loss==3?"Leap within 3 seconds":"Jump out of the red zone",195,y+104,16,SignalUI,true);
            ui.Text("Retry costs no energy",195,y+132,14,LabelUI);
            if(Button("Retry",55,y+161,280,61,AquaUI)){
                RetryRoom();Sound("game_retry",.32f);
                return;
            }
            if(offer && Button("Watch ad   ·   Revive on ledge",55,y+234,280,54))
                StartReward(RewardSlot.Revive);
        }
    }
}
