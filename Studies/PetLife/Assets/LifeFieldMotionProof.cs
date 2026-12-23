#if UNITY_STANDALONE
using GravityBox.Venom;
using UnityEngine;

namespace AlienPet.Abyss
{
    public sealed partial class LifeGame
    {
        // Same 32 nodes and local physics world as FreeMotionProof. Probe
        // the forces independently of any particular puzzle or winning path.
        void FieldMotionProof(CohesiveOrganism matter,FreeGlassMotion solver,
                              PhysicsScene physics,Transform root,float dt){
            Vector2 Probe(FreeUnit u,int count,float initialX=0){
                matter.ResetMatter();
                solver.Reset(matter,new[]{u});
                foreach(var b in matter.Bodies)b.linearVelocity=Vector3.right*initialX;
                for(int tick=0;tick<count;tick++){
                    matter.Step(dt);
                    solver.Step(matter,root,1,false,dt);
                    foreach(var b in matter.Bodies)
                        b.AddForce(solver.Acceleration(b.position,b.linearVelocity),ForceMode.Acceleration);
                    physics.Simulate(dt);
                }
                Vector3 sum=default;
                foreach(var b in matter.Bodies)sum+=b.linearVelocity;
                return sum/matter.Bodies.Length;
            }
            var pole=new FreeUnit{Kind=FreeKind.Pole,Size=Vector2.one*.7f,
                Centre=new Vector2(-.15f,0),Force=new Vector2(21,0)};
            float outward=Probe(pole,10).x;
            Check(solver.Acceleration(pole.Centre,default)==Vector2.zero &&
                  solver.Acceleration(pole.Centre+Vector2.right*.351f,default)==Vector2.zero,
                "magnet finite core and circular cutoff");
            pole.Force.x=-21;
            float inward=Probe(pole,10).x;
            Check(outward>1 && inward< -1,"opposite polarities must change actual momentum");
            pole.Period=3;pole.Phase=1.5f;
            Check(Probe(pole,10).x>1 && pole.WindScale<-.9f,"polarity and visual phase must reverse together");

            var whirl=new FreeUnit{Kind=FreeKind.Vortex,Centre=pole.Centre,Size=pole.Size,
                Force=new Vector2(19,3)};
            float ccw=Probe(whirl,10,1.2f).y;
            whirl.Force.x=-19;
            float cw=Probe(whirl,10,1.2f).y;
            Check(ccw>.3f && cw< -1.5f,"vortex turns a moving body against or with gravity");

            var rail=new FreeUnit{Kind=FreeKind.Rail,Size=new Vector2(1.6f,.44f),
                Force=Vector2.right*4.7f,Period=3};
            float east=Probe(rail,16).x;
            rail.Phase=1.5f;
            float west=Probe(rail,16).x;
            Check(east>3 && west< -3 && solver.Acceleration(Vector2.up*.23f,default)==Vector2.zero,
                $"rail impulse must reverse and stay inside lane {east:F2}/{west:F2}");
            rail.Angle=90;
            rail.Period=0;
            float up=Probe(rail,16).y;
            Check(up>2.5f && solver.Acceleration(Vector2.right*.14f,default).x<0,
                $"vertical rail centres the strand and lifts against gravity {up:F2}");
            var gel=new FreeUnit{Kind=FreeKind.Gel,Size=Vector2.one*2,Force=Vector2.right*5};
            Vector2 thick=Probe(gel,24,3);
            Check(thick.x>.3f && thick.x<1.8f && thick.y<-.08f && thick.y> -1.2f &&
                  solver.Acceleration(Vector2.up*1.01f,Vector2.right)==Vector2.zero,
                  $"gel slows the launch, sinks gently and stops at its boundary {thick:F2}");

            var smooth=new PhysicsMaterial("Field test"){dynamicFriction=0,staticFriction=0,
                frictionCombine=PhysicsMaterialCombine.Minimum};
            try{
                var box=new GameObject("Moving rubber").AddComponent<BoxCollider>();
                box.transform.position=Vector3.down*.078f;
                box.size=new Vector3(1.6f,.04f,.2f);
                box.contactOffset=.0005f;
                box.sharedMaterial=smooth;
                var belt=new FreeUnit{Kind=FreeKind.Belt,Box=box,Centre=box.transform.position,
                    Size=box.size,Force=Vector2.right*3};
                float right=Probe(belt,33).x;
                Check(belt.Hits>0 && right>.4f,"moving surface accelerates after touch");
                belt.Force.x=-3;
                float left=Probe(belt,33).x;
                Check(left< -.4f && solver.Acceleration(default,default)==Vector2.zero &&
                      solver.Acceleration(Vector2.down*.107f,default)==Vector2.zero,
                    "belt shear only affects the upper face");
                box.enabled=false;

                var drum=new GameObject("Round bank").AddComponent<CapsuleCollider>();
                drum.transform.position=new Vector3(.24f,-.059f,0);
                drum.direction=2;drum.radius=.08f;drum.height=.36f;
                drum.contactOffset=.0005f;
                drum.sharedMaterial=smooth;
                var pin=new FreeUnit{Kind=FreeKind.Pin,Drum=drum,Centre=drum.transform.position,
                    Size=Vector2.one*(2*drum.radius)};
                Vector2 after=Probe(pin,12,3);
                Check(pin.Hits==1 && solver.BestChain==1 && pin.HitNormal.x<-.5f &&
                      pin.HitNormal.y>.1f && after.y>0,"off-centre strike banks up from the actual drum");
                Check(Mathf.Abs((pin.HitPoint-pin.Centre).magnitude-drum.radius)<.0001f,
                    "contact ring matches collider");
                solver.Reset(matter,new[]{pin});
                Check(solver.BestChain==0 && pin.Hits==0,"retry clears pin effects");
                var rotor=new FreeUnit{Kind=FreeKind.Rotor,Drum=drum,Centre=pin.Centre,
                    Size=pin.Size,Force=Vector2.right*3.8f};
                Vector2 turnCCW=Probe(rotor,12,3);
                rotor.Force.x=-3.8f;
                Vector2 turnCW=Probe(rotor,12,3);
                Check(rotor.Hits==1 && rotor.PoweredShot==1 && turnCW.y-turnCCW.y>1.5f,
                    $"opposite rotor speeds must split the departure arcs {turnCCW:F2}/{turnCW:F2}");
                drum.enabled=false;

                var pad=new GameObject("Side spring").AddComponent<BoxCollider>();
                pad.transform.SetPositionAndRotation(Vector3.right*.224f,Quaternion.Euler(0,0,90));
                pad.size=new Vector3(.7f,.046f,.2f);
                pad.contactOffset=.0005f;
                pad.sharedMaterial=smooth;
                var spring=new FreeUnit{Kind=FreeKind.Spring,Centre=pad.transform.position,
                    Angle=90,Box=pad,Size=pad.size,Force=Vector2.right*4.4f};
                float launched=Probe(spring,15,3).x;
                Check(spring.Hits==1 && spring.PoweredShot==1 && launched< -3.6f,
                    $"one spring impulse per contact, angled with the panel {launched:F2}");
                // A second impact in the same turn must not pump the
                // tissue back into the obstacle indefinitely.
                foreach(var b in matter.Bodies)b.linearVelocity=Vector3.right*3;
                for(int i=0;i<25;i++){
                    matter.Step(dt);
                    solver.Step(matter,root,1,false,dt);
                    physics.Simulate(dt);
                }
                float coast=0;
                foreach(var b in matter.Bodies)coast+=b.linearVelocity.x/matter.Bodies.Length;
                Check(spring.Hits==2 && coast<0 && coast> -2.3f,$"second strike should dissipate {coast:F2}");
                solver.Reset(matter,new[]{spring,rotor});
                Check(spring.PoweredShot<0 && rotor.PoweredShot<0,"retry re-arms all devices");
                Debug.Log($"PET_FLUX_MOTION_PASS rail={east:F2}/{west:F2}/{up:F2} gel={thick:F2} rotor={turnCCW:F2}/{turnCW:F2} spring={launched:F2}/{coast:F2}");
                Debug.Log($"PET_FIELD_MOTION_PASS pole={outward:F2}/{inward:F2} vortex={ccw:F2}/{cw:F2} belt={right:F2}/{left:F2} pin={after:F2}");
            }finally{
                Destroy(smooth);
            }
        }
    }
}
#endif
