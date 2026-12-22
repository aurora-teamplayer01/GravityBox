#if UNITY_STANDALONE
using System.Collections;
using UnityEngine;

namespace AlienPet.Abyss
{
    public sealed partial class LifeGame
    {
        // Deliberately seed a straddled body ONCE at scene entry. These are
        // recovery fixtures, never route or win proofs. From that tick onward
        // only the live solver, controller and a player gesture move the pet.
        void RecoveryProof(){
            bool pillar=qa.EndsWith("pillar-recovery-slime");
            if(!campaign){
                m=PetCampaignTrial.Preview();
                d.Stats[1]=2;
                skill=1;lesson=pillar || qa.Contains("reactor-")?9:qa.Contains("cargo-")?8:7;
                OpenLesson();
                return;
            }
            try{
                script??=TestRecovery(pillar);
                if(qa.Contains("probe-") && clock>1){
                    var slime=campaign.Slime;
                    var bodies=campaign.Matter.Bodies;
                    int touches=0;
                    Vector3 mean=default;
                    for(int i=0;i<bodies.Length;i++){
                        mean+=bodies[i].linearVelocity/bodies.Length;
                        if(campaign.Motion.Support(i,out _,out _,out _))touches++;
                    }
                    Debug.Log($"SNAG_FRAME {clock:F3} pos={campaign.Root.InverseTransformPoint(slime.Centre()):F3} v={mean:F3} grips={slime.GripCount()} touch={touches} drag={slime.Pulling} refused={slime.Refusals}");
                }
                Check(clock<7 && script.MoveNext(),"recovery timeout");
                if(script.Current is PetTouch gesture)p=gesture;
            }catch(System.Exception e){StopSlimeProof(e.Message);}
        }

        IEnumerator TestRecovery(bool pillar){
            var slime=campaign.Slime;
            var matter=campaign.Matter;
            var bodies=matter.Bodies;
            var pad=campaign.GetComponentInChildren<GravityBox.Venom.COgheSlimePad>();
            var box=pad && !pillar?pad.Crate.Body.GetComponent<BoxCollider>():null;
            Check(slime && circuit && bodies.Length==32 && campaign.Definition.Id==
                (lesson==9?"coghe.slime.s20":lesson==8?"coghe.slime.s17":"coghe.slime.s16"),"wrong room");
            if(lesson==8 || lesson==9 && !pillar)Check(box,"missing solid ram block");
            bool edge=qa.EndsWith("corner-recovery-slime"),above=qa.EndsWith("top-recovery-slime");
            bool near=qa.EndsWith("wall-recovery-slime");
            int caught=qa.EndsWith("four-recovery-slime")?4:qa.EndsWith("two-recovery-slime")?2:1;
            Vector3 mean=slime.Centre();
            for(int i=0;i<32;i++){
                var offset=bodies[i].position-mean;
                var point=new Vector3(near?.052f:.124f,.269f,0)+offset;
                if(i>=32-caught)point.y=.3591f;
                if(above)point.y=.66f-point.y;
                if(edge)point=i==31?new Vector3(.2151f,.3574f,0):new Vector3(.28f,.25f,0)+offset;
                if(pillar)point=i==31?new Vector3(.4451f,-.1126f,0):new Vector3(.484f,-.161f,0)+offset;
                if(box){
                    // Fold a tail across the upper corner while the body is
                    // jammed between the side of the ram and its runway.
                    float side=lesson==8?1:-1;
                    float x=i>=32-caught?.016f:Mathf.Max(.055f,.075f+side*offset.x);
                    float y=i>=32-caught?.0391f:Mathf.Max(-.022f,.001f+offset.y);
                    point=campaign.Root.InverseTransformPoint(pad.Crate.Body.position)+new Vector3(side*x,y,offset.z);
                }
                bodies[i].position=campaign.Root.TransformPoint(point);
                bodies[i].linearVelocity=Vector3.zero;
            }
            float start=matter.SimulationTime, calm=0;
            while(calm<.16f){
                yield return null;
                Check(matter.SimulationTime-start<3.5f,"still pinned");
                Check(!campaign.Owner.Lost && !campaign.Owner.Completed && !circuit.ExitUnlocked &&
                    matter.EscapedCount==0 && matter.FragmentCount==1 && d.Run==null &&
                    slime.Launches==0 && d.Need[2]>=99,"changed room, energy or roster");
                float span=0;
                var centre=slime.Centre();
                foreach(var b in bodies){
                    var local=campaign.Root.InverseTransformPoint(b.position);
                    bool inside=box?box.bounds.Contains(b.position):
                        pillar?local.x>.4f && local.x<.44f && local.y>-.16f && local.y<-.12f:
                        local.x>.02f && local.x<.21f && local.y>.31f && local.y<.35f;
                    Check(!inside,"particle inside obstacle");
                    span=Mathf.Max(span,(b.position-centre).magnitude);
                }
                calm=span<.06f && slime.GripCount()>=2?calm+dt:0;
            }
            float freed=matter.SimulationTime-start;
            Vector3 from=slime.Centre();
            // Start at the centre of the safe area, so a low landing near
            // the side of a scrolling room does not aim into the HUD.
            yield return Press(195,422);
            for(int n=1;n<=8;n++)yield return new PetTouch{X=195,Y=422+8*n,DY=8,Held=true};
            yield return Release(195,486);
            for(int n=0;n<6;n++)yield return null;
            Check(slime.Launches==1 && slime.Refusals==0 && d.Run!=null &&
                (slime.Centre()-from).magnitude>.045f && !circuit.ExitUnlocked && !campaign.Owner.Lost,
                "cannot relaunch");
            Debug.Log($"PET_RECOVERY_PASS C{lesson+1} strands={caught} freed={freed:F3}s relaunch=1");
            proofStopped=true;
            Application.Quit(0);
            yield return null;
        }
    }
}
#endif
