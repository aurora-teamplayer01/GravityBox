#if UNITY_STANDALONE
using UnityEngine;
using System.Collections;
namespace AlienPet.Abyss
{
    public sealed partial class LifeGame
    {
        void WanderProof(){
            if(!campaign){
                m=PetCampaignTrial.Preview();
                d.Stats[0]=d.Stats[1]=d.Stats[3]=2;
                skill=1;
                lesson=int.Parse(System.Environment.GetEnvironmentVariable("PET_ROOM"))-1;
                OpenLesson();
                return;
            }
            try{
                script??=WanderRoom();
                Check(script.MoveNext(),"wander ended");
                if(script.Current is PetTouch gesture)p=gesture;
            }catch(System.Exception e){StopSlimeProof(e.Message);}
        }
        IEnumerator WanderRoom(){
            var s=campaign.Slime;
            var matter=campaign.Matter;
            var t=circuit?circuit.Tank:null;
            float Now()=>matter.SimulationTime;
            bool Healthy()=>!campaign.Owner.Lost && !campaign.Owner.Completed &&
                matter.EscapedCount==0 && matter.Bodies.Length==32 && float.IsFinite(s.Centre().sqrMagnitude);
            while(Now()<.8f)yield return null;
            if(circuit && circuit.Free){
                yield return Press(37,47);yield return Release(37,47);
                float frozen=Now(),breath=t.Breath;
                for(int n=0;n<18;n++)yield return null;
                Check(page==Page.Pause && frozen==Now() && breath==t.Breath,"paused timers");
                yield return Press(195,420);yield return Release(195,420);
                while(Now()<.91f)yield return null;
            }
            string charged=null;
            var random=new System.Random(301+lesson);
            int recoveries=0;
            for(int i=0;i<10;i++){
                float start=Now(),stable=start,report=start+1;
                // A brush with a spring or passing disc can last less than a
                // press and release. Test a real landing before the next drag.
                bool waitForLanding=lesson==2 || lesson>=TempoStart;
                while(!DiveLost && Now()<start+3.5f){
                    if(!s.Anchored)stable=Now();
                    else if(!waitForLanding || Now()-stable>=.15f)break;
                    if(Now()>=report){
                        var at=campaign.Root.InverseTransformPoint(s.Centre());
                        int contacts=0;
                        Vector3 mean=default;
                        float radius=0;
                        for(int j=0;j<matter.Bodies.Length;j++){
                            var body=matter.Bodies[j];
                            if(campaign.Motion.Support(j,out _,out _,out _))contacts++;
                            mean+=body.linearVelocity/matter.Bodies.Length;
                            radius=Mathf.Max(radius,(body.position-s.Centre()).magnitude);
                        }
                        Debug.Log($"WANDER_WAIT C{lesson+1} pull={i} elapsed={Now()-start:F2} centre={at:F3} velocity={mean:F3} radius={radius:F3} grip={s.GripCount()} supports={contacts}");
                        report+=.5f;
                    }
                    yield return null;
                }
                if(DiveLost){
                    Check(++recoveries<=10 && Healthy(),"underwater retry limit");
                    var paid=d.Run.Id;
                    while(!CanRetryDive)yield return null;
                    for(int n=0;n<20;n++)yield return null;
                    yield return Press(195,DivePanelY+190);yield return Release(195,555);
                    Check(!DiveLost && t.Breath>.99f && d.Run.Id==paid,"lost ticket");
                    while(Now()<.72f)yield return null;
                    i--;continue;
                }
                Check(Healthy() && s.Anchored,"stranded before pull "+i);
                float angle=i==0?.33f:6.283185f*(float)random.NextDouble();
                var end=new Vector2(195,422)+new Vector2(-Mathf.Cos(angle),Mathf.Sin(angle))*
                    (i==0?350:50+(float)random.NextDouble()*118);
                int prev=s.Launches;
                yield return Press(195,422);
                yield return Press(end.x,end.y,false);
                yield return Release(end.x,end.y);
                for(int n=0;n<4;n++)yield return null;
                if(DiveLost){i--;continue;}
                Check(s.Launches==prev+1,"launch rejected "+i);
                charged??=d.Run.Id;
                Check(d.Run.Id==charged && d.Need[2]>93 && d.CampaignWins==0,"duplicate charge");
                float until=Now()+.75f;
                while(!DiveLost && Now()<until)yield return null;
                Check(Healthy(),"lost particle or bypass "+i);
                if(circuit){
                    Check(circuit.ExitUnlocked!=circuit.Leaf.enabled,"door mismatch");
                    if(circuit.ExitUnlocked)Check(circuit.Free?circuit.Free.Mask==(1<<circuit.Free.Required)-1:!t && circuit.Pressed==circuit.Points.Length,"early exit");
                }
            }
            Debug.Log($"PET_WANDER_PASS C{lesson+1} launches={s.Launches} energy={d.Need[2]:F2} escaped={matter.EscapedCount}");
            proofStopped=true;Application.Quit(0);
            yield return null;
        }
    }
}
#endif
