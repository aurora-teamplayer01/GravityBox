#if UNITY_STANDALONE
using System.Collections;
using GravityBox.Venom;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace AlienPet.Abyss
{
    public sealed partial class LifeGame
    {
        // Opt-in desktop QA. Run the actual 32 particles, bonds, gravity and
        // collider contacts in a private PhysX scene. No campaign profile or
        // ordinary movement input is touched by these fixture tests.
        IEnumerator FreeMotionProof(){
            const float step=1f/120f;
            var original=SceneManager.GetActiveScene();
            var sandbox=SceneManager.CreateScene("Free glass test",new CreateSceneParameters(LocalPhysicsMode.Physics3D));
            var physics=sandbox.GetPhysicsScene();
            var profile=ScriptableObject.CreateInstance<VenomProfile>();
            try{
                SceneManager.SetActiveScene(sandbox);
                var root=new GameObject("Chamber").transform;
                var matter=root.gameObject.AddComponent<CohesiveOrganism>();
                matter.Initialize(profile,root,null);
                var solver=new FreeGlassMotion();
                FreeUnit Wall(FreeKind kind,float x){
                    var box=new GameObject(kind.ToString()).AddComponent<BoxCollider>();
                    box.transform.position=new Vector3(x,0,0);
                    box.size=new Vector3(.024f,3,.4f);
                    box.contactOffset=.0003f;
                    return new FreeUnit{Kind=kind,Centre=box.transform.position,Size=box.size,Box=box};
                }
                float Mean(bool speed){
                    float sum=0;
                    foreach(var b in matter.Bodies)sum+=speed?b.linearVelocity.x:b.position.x;
                    return sum/matter.Bodies.Length;
                }
                void Launch(float v){
                    foreach(var b in matter.Bodies)b.linearVelocity=new Vector3(v,0,0);
                }
                void Run(int ticks,int launch,bool boosted=false,PetCampaignTrial.Training training=default){
                    for(int i=0;i<ticks;i++){
                        matter.Step(step);
                        solver.Step(matter,root,launch,boosted,step,training);
                        physics.Simulate(step);
                    }
                }

                var glass=Wall(FreeKind.Brittle,.224f);
                var walls=new[]{glass};
                solver.Reset(matter,walls);
                Launch(3);Run(20,1);
                Check(glass.Hits==1 && glass.Box.enabled && Mean(true)<0,"first shot must crack and return");
                Launch(3);Run(16,2);
                Check(glass.Hits==2 && !glass.Box.enabled && Mean(false)>.25f,"second shot must pass through");
                matter.ResetMatter();
                solver.Reset(matter,walls);
                Check(glass.Hits==0 && glass.Box.enabled,"fresh wall on retry");
                Launch(4.5f);Run(13,1,true);
                Check(glass.Hits==2 && !glass.Box.enabled && Mean(false)>.25f,"boost must shatter on first shot");

                matter.ResetMatter();
                solver.Reset(matter,walls);
                Launch(3);Run(20,1,false,new PetCampaignTrial.Training(29,160,2,2));
                Check(glass.Hits==2 && !glass.Box.enabled && Mean(false)>.25f,"trained normal impact must shatter");
                Debug.Log("PET_STRENGTH_PASS speed=3 novice=2 trained=1 power=1");
                var east=Wall(FreeKind.Bounce,.224f);
                var west=Wall(FreeKind.Bounce,-.224f);
                matter.ResetMatter();
                solver.Reset(matter,new[]{west,east});
                Launch(4.5f);Run(40,1,true);
                int chain=solver.BestChain;
                Check(east.Hits>=2 && west.Hits>=1 && chain==east.Hits+west.Hits,
                    $"one real launch through both banks, east={east.Hits} west={west.Hits} chain={chain}");
                Check(east.HitNormal.x<-.99f && west.HitNormal.x>.99f,"opposed contact normals");
                Run(1,2);
                Check(solver.Chain<=1 && solver.BestChain==chain,"chain reset on fresh shot");
                east.Box.enabled=west.Box.enabled=false;

                // Try closing a shutter over the pet. Hold its clock at the
                // closed phase to test the obstruction and then remove it.
                var gate=Wall(FreeKind.Gate,0);
                gate.Period=2.4f;
                gate.Phase=1.5f;
                matter.ResetMatter();
                solver.Reset(matter,new[]{gate});
                Check(!gate.Box.enabled,"open gate");
                gate.Phase=0;
                for(int i=0;i<48;i++)solver.Step(matter,root,1,false,step);
                Check(gate.Open>.5f && gate.Open<.7f && gate.Box.enabled,"gate must stop short of tail");
                foreach(var b in matter.Bodies)b.position+=Vector3.right*.3f;
                for(int i=0;i<48;i++)solver.Step(matter,root,1,false,step);
                Check(gate.Open==0 && gate.Box.size.y==3 && gate.Box.center==Vector3.zero,"gate must close once clear");
                gate.Period=2;
                gate.Window=.4f; // Full opening at 1.1–1.5 s, ramps of .26 s each.
                var single=new[]{gate};
                float Aperture(float phase){
                    gate.Phase=phase;
                    solver.Reset(matter,single);
                    return gate.Open;
                }
                Check(Mathf.Abs(Aperture(.97f)-.5f)<.001f && !gate.Shutting &&
                      Aperture(1.11f)==1 && Aperture(1.49f)==1 && gate.Shutting &&
                      Mathf.Abs(Aperture(1.63f)-.5f)<.001f && Aperture(1.8f)==0,
                      "timed shutter full window and symmetric ramps");
                matter.ResetMatter();
                Aperture(1.30f);
                gate.Phase=1.82f;
                for(int i=0;i<40;i++)solver.Step(matter,root,1,false,step);
                Check(gate.Open>.5f && gate.Open<.7f && gate.Box.enabled,
                    "short window must still protect the tail");
                foreach(var b in matter.Bodies)b.position+=Vector3.right*.3f;
                for(int i=0;i<40;i++)solver.Step(matter,root,1,false,step);
                Check(gate.Open==0,"timed gate closes after clearance");
                var wind=new FreeUnit{Kind=FreeKind.Wind,Angle=90,Size=new Vector2(.2f,.6f),Force=Vector2.right*12};
                solver.Reset(matter,new[]{wind});
                Check(solver.Acceleration(Vector2.right*.2f,default).x>11.9f &&
                      solver.Acceleration(Vector2.up*.2f,default)==Vector2.zero &&
                      solver.Acceleration(default,Vector2.right*5)==Vector2.zero,"oriented jet bounds and taper");
                gate.Box.enabled=false;
                FieldMotionProof(matter,solver,physics,root,step);
                Debug.Log($"PET_FREE_MOTION_PASS normal=2 boosted=1 banks={chain} shutter=clear wind=oriented");
            }finally{
                SceneManager.SetActiveScene(original);
                SceneManager.UnloadSceneAsync(sandbox);
                Destroy(profile);
            }
            yield break;
        }
    }
}
#endif
