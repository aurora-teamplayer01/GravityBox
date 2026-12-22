#if UNITY_STANDALONE
using System.Collections;
using UnityEngine;

namespace AlienPet.Abyss
{
    public sealed partial class LifeGame
    {
        // Isolated QA profile. Launch with normal drags, let the clock run
        // normally and tap the real Retry control. Never set a loss flag.
        void ReefProof(){
            if(!campaign){
                m=PetCampaignTrial.Preview();
                d.Stats[0]=d.Stats[1]=d.Stats[3]=2;
                if(qa.EndsWith("pill-reef-slime"))d.Parasites=3;
                skill=1;
                lesson=int.Parse(System.Environment.GetEnvironmentVariable("PET_ROOM"))-1;
                OpenLesson();return;
            }
            try{
                script??=qa.EndsWith("weight-reef-slime")?WeightRun():
                    qa.EndsWith("pill-reef-slime")?PillRun():ReefRun();
                Check(script.MoveNext(),"reef test stopped");
                if(script.Current is PetTouch input)p=input;
            }catch(System.Exception e){StopSlimeProof(e.Message);}
        }

        // Use the same world-space drag on a narrow phone and a wide tablet.
        Vector2 ReefDrag(Vector2 direction){
            Check(campaign.Slime.ToLane(ui.Pixel(195,422),out var origin),"bad press");
            var end=origin-campaign.Root.TransformDirection(.18f*(Vector3)direction.normalized);
            return ui.Local(campaign.Owner.View.WorldToScreenPoint(end));
        }

        // A player who enters with three riders must be able to get
        // the spare pill without reaching a distant platform first.
        IEnumerable CatchPill(int count){
            while(campaign.Matter.SimulationTime<.85f || (GlassLanding && campaign.Matter.SimulationTime<2f))yield return null;
            var slime=campaign.Slime;
            Check(d.Parasites==count && reef.PillCount>0 && slime.Anchored,"missing spawn cure");
            var to=reef.Pills[reef.PillCount-1]-Lane;
            var end=ReefDrag(to);
            yield return Press(195,422);
            for(int n=0;n<5;n++)yield return Press(end.x,end.y,false);
            yield return Release(end.x,end.y);
            for(int n=0;n<36 && d.Parasites>0;n++)yield return null;
            Check(slime.Launches==1 && d.Parasites==0 && slime.PetJumpScale==1,"unreachable pill "+to+" from "+Lane);
        }
        IEnumerator PillRun(){
            foreach(var touch in CatchPill(3))yield return touch;
            Debug.Log($"PET_PILL_PASS C{lesson+1} full load cleared on first jump");
            proofStopped=true;Application.Quit(0);yield return null;
        }

        // In C05 keep the starting line, charge, age and stats constant.
        // Seed only the carried load, never set velocity or teleport a body.
        IEnumerator WeightRun(){
            var slime=campaign.Slime;
            Check(lesson==4,"use C5 for vertical jump");
            float clean=0;
            string id=null;
            for(int test=0;test<=4;test++){
                int count=test%4;
                if(test>0){
                    if(count>0)Check(m.SetParasites(count-1),"load fixture");
                    yield return Press(352,47);yield return Release(352,47);
                }
                while(campaign.Matter.SimulationTime<.85f)yield return null;
                Check(d.Parasites==count && slime.Launches==0 && slime.Anchored,"unstable launch");
                var vertical=ReefDrag(Vector2.up);
                yield return Press(195,422);
                for(int n=0;n<5;n++)yield return Press(vertical.x,vertical.y,false);
                var preview=slime.PreviewVelocity;
                yield return Release(vertical.x,vertical.y);
                for(int n=0;n<5 && slime.Launches==0;n++)yield return null;
                Check(slime.Launches==1 && d.Run!=null,"no launch");
                id??=d.Run.Id;
                var shot=slime.History[0];
                Check((preview-shot.Velocity).magnitude<.002f && d.Run.Id==id,"prediction or ticket changed");
                float apex=0;
                for(int n=0;n<38;n++){
                    float rise=Lane.y-shot.From.y;
                    if(apex>0 && rise<apex-.001f)break;
                    apex=Mathf.Max(apex,rise);yield return null;
                }
                if(test==0)clean=apex;
                float scale=count switch{1=>.80f,2=>.68f,3=>.58f,_=>1f};
                Debug.Log($"PET_WEIGHT riders={count} speed={shot.Speed:F3} apex={apex:F3} ratio={apex/clean:F3}");
                Check(clean>.32f && Mathf.Abs(apex/clean-scale*scale)<.055f,"apex mismatch");
                Check(Mathf.Abs(shot.Speed-GravityBox.Venom.COgheSlimeControl.SpeedFor(shot.Power)*scale)<.002f,"speed mismatch");
                if(!Application.isBatchMode)Shot("apex-"+test);
                yield return null;
                if(test==3){
                    yield return Press(352,47);yield return Release(352,47);
                    foreach(var touch in CatchPill(3))yield return touch;
                }
            }
            Debug.Log("PET_WEIGHT_PASS four jump heights, aiming, recovery and original ticket");
            proofStopped=true;Application.Quit(0);yield return null;
        }

        IEnumerator ReefRun(){
            var slime=campaign.Slime;
            float Now()=>campaign.Matter.SimulationTime;
            while(Now()<.82f)yield return null;
            int roomId=lesson+1;
            Shot("entry");yield return null;
            if(roomId==5){
                // Skim the right side of the floor, then take the regular route.
                yield return Press(195,422);yield return Press(118,429,false);yield return Release(118,429);
                for(int i=0;i<90 && d.Parasites==0;i++)yield return null;
                Check(d.Parasites==1 && slime.PetJumpScale<1,"crawler at "+Lane);
                string ticket=d.Run.Id;
                for(int j=0;j<27;j++)yield return null;
                Shot("ride");yield return null;
                yield return Press(352,47);yield return Release(352,47);
                Check(d.Run.Id==ticket && d.Run.SpentBugs==1 && d.Parasites==1,"retry removes bug");
                Check(reef.PillCount==2 && (reef.Pills[1]-Lane).magnitude<.16f,"missing recovery pill");
                yield return Press(352,47);yield return Release(352,47);
                Check(d.Run.Id==ticket && reef.PillCount==2 && slime.PetJumpScale<1,"duplicate pill or reset weight");
                foreach(var touch in CatchPill(1))yield return touch;
                for(int i=0;i<7;i++)yield return null;
                Shot("medicine");yield return null;
                Debug.Log("PET_REEF_PASS C5 crawler, weaker launch, paid retry and pill");
            }else{
                bool fish=roomId==17;
                if(fish){
                    while(slime.Launches==0 && Now()<2)yield return PilotGesture();
                }else{
                    yield return Press(195,422);yield return Press(330,422,false);yield return Release(330,422);
                }
                bool seen=false;
                for(int i=0;i<540 && !DiveLost;i++){
                    if(!seen && (fish?reef.Warning>.33f:Pool.Breath<.24f)){seen=true;Shot("danger");}
                    yield return null;
                }
                Check(seen && loss==(fish?2:1),"loss="+loss+" at "+Lane+" air="+Pool.Breath);
                var id=d.Run.Id;
                double energy=d.Need[2];
                float frozen=Now();
                for(int i=0;i<220 && !CanRetryDive;i++){
                    if(i==13)Shot("impact");
                    if(i==65)Shot("ascent");
                    yield return null;
                }
                Check(CanRetryDive && d.Run.Defeat==loss && !m.Win(id),"loss was not recorded");
                if(!fish)Check(Mathf.Abs((Lane.y+floatOffset.y)-Pool.Surface)<.04f,"did not float to surface");
                for(int i=0;i<90;i++)yield return null;
                Check(Now()==frozen && campaign.Owner.Paused && d.Run.Id==id,"auto reset");
                Shot("retry");yield return null;
                yield return Press(195,DivePanelY+190);yield return Release(195,555);
                for(int i=0;i<48;i++)yield return null;
                Check(!DiveLost && !campaign.Owner.Paused && d.Run.Id==id && d.Need[2]==energy &&
                      slime.Launches==0 && campaign.Matter.Bodies.Length==32 && Pool.Breath>.99f,"retry state");
                Shot("again");yield return null;
                Debug.Log($"PET_REEF_PASS C{roomId} {(fish?"bite":"oxygen")} waits for Retry, 32 points retained, one charge");
            }
            proofStopped=true;Application.Quit(0);yield return null;
        }
    }
}
#endif
