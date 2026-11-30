using System.Collections;
using System.IO;
using System.Linq;
using GravityBox.Venom;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace GravityBox.Tests
{
 // Tap Slime 5 (Mrk 30/11/2026), round 1: T1 cling, T2 squeeze. Each level: the reference solve by real taps (then Retry),
 // Wander, a no-shortcut sweep, the solve at 60 and 30 fps, premature exit, recovery, and a control where the trait is absent
 // and the level must fail. Controls marked "fixture" change the scene on purpose (written in the test); the rest only tap.
 // Logs: Artifacts/TapSlime.
 public sealed partial class COgheSpatialCampaignTests
 {
  const string TapSlimeLog="Artifacts/TapSlime";
  [UnityTest,Timeout(900000)] public IEnumerator SpatialPlusT1Solve(){yield return SolvePlus("T1");}
  [UnityTest,Timeout(900000)] public IEnumerator SpatialPlusT2Solve(){yield return SolvePlus("T2");}
  [UnityTest,Timeout(1800000)] public IEnumerator SpatialPlusT1Wander(){yield return WanderPlus("T1");}
  [UnityTest,Timeout(1800000)] public IEnumerator SpatialPlusT2Wander(){yield return WanderPlus("T2");}
  [UnityTest,Timeout(900000)] public IEnumerator TapSlimeT1SolveAtFrameRate(){yield return GlassCrawlSolveAtFrameRate("T1");}
  [UnityTest,Timeout(900000)] public IEnumerator TapSlimeT1SolveAt30Fps(){yield return GlassCrawlSolveAtFrameRate("T1",30);}
  [UnityTest,Timeout(900000)] public IEnumerator TapSlimeT2SolveAtFrameRate(){yield return GlassCrawlSolveAtFrameRate("T2");}
  [UnityTest,Timeout(900000)] public IEnumerator TapSlimeT2SolveAt30Fps(){yield return GlassCrawlSolveAtFrameRate("T2",30);}
  // T2: taps high on the glass of both rooms, on every top and on the exit; A is never worked, the exit never lets COghe out.
  [UnityTest,Timeout(900000)] public IEnumerator TapSlimeT2NoShortcut(){yield return GlassCrawlNoShortcut("T2");}

  float TapSlimeHighest(System.Func<Vector3,bool> where)
  {
   float top=-1;foreach(var b in game.Matter.Bodies){var p=game.Root.InverseTransformPoint(b.position);if(where(p))top=Mathf.Max(top,p.y);}
   return top;
  }
  bool TapSlimeGripsBare(params int[] panes)
  {
   for(int i=0;i<32;i++)
   {
    if(!game.Motion.HasGrip(i)||!game.Motion.Support(i,out var s,out _,out _))continue;
    var patch=s!=null?s.GetComponent<VenomSurfacePatch>():null;
    if(patch!=null&&panes.Any(n=>patch.name=="Outer pane "+n))return true;
   }
   return false;
  }

  // T1, the lesson as the player first meets it: the exit tapped from the start. Whatever the route does, COghe never gets up
  // the coated glass: no particle on the right half rises above the coating unless the body has gripped the bare left glass
  // or the roof first. A win (if the route climbs) must have used them.
  [UnityTest,Timeout(900000)] public IEnumerator TapSlimeT1ExitTapNeverCrossesTheCoating()
  {
   Directory.CreateDirectory(TapSlimeLog);string log=TapSlimeLog+"/t1-exit-tap.txt";
   yield return LoadPlus("T1");yield return Wait(.5f);
   yield return Tap(game.Owner.Outlet.position);
   bool clung=false;float slick=-1;
   for(int i=0;i<30/Dt&&!game.Owner.Completed&&!game.Owner.Lost;i++)
   {
    Tick();if(i%240==0)yield return null;
    clung|=TapSlimeGripsBare(0,3);
    if(!clung)slick=Mathf.Max(slick,TapSlimeHighest(p=>p.x>.20f));
   }
   File.WriteAllText(log,$"exit tap from start: completed={game.Owner.Completed} lost={game.Owner.Lost} clungLeftOrRoof={clung} highestRightParticleBeforeCling={slick:F3} body={Local(game.Motion.Centre(0)):F3} activity={game.Activity}\n");
   Assert.IsFalse(game.Owner.Lost);
   Assert.Less(slick,-.12f+.02f,"COghe went up the coated right glass from the floor");
   if(game.Owner.Completed)Assert.IsTrue(clung,"A win from the floor must climb the bare glass");
  }
  // T1 control (fixture): the same taps with cling removed (every pane made slick, as a body that cannot grip). It must fail.
  [UnityTest,Timeout(900000)] public IEnumerator TapSlimeT1FailsWithoutCling()
  {
   Directory.CreateDirectory(TapSlimeLog);
   yield return LoadPlus("T1");yield return Wait(.5f);
   foreach(var f in game.Surfaces)if(f!=null&&f.ExteriorGlass)f.Slippery=true;   // fixture: no bare glass anywhere
   game.Motion.BuildGraph(true);
   yield return Tap(game.Root.TransformPoint(new Vector3(.40f,-.03f,-.12f)));
   for(int i=0;i<25/Dt&&!game.Owner.Completed;i++){Tick();if(i%240==0)yield return null;}
   yield return Tap(game.Owner.Outlet.position);
   for(int i=0;i<25/Dt&&!game.Owner.Completed;i++){Tick();if(i%240==0)yield return null;}
   float top=TapSlimeHighest(p=>true);
   File.WriteAllText(TapSlimeLog+"/t1-control.txt",$"no cling: completed={game.Owner.Completed} highest particle {top:F3} body {Local(game.Motion.Centre(0)):F3}\n");
   Assert.IsFalse(game.Owner.Completed,"T1 must not be solvable without cling");
   Assert.Less(top,-.12f,"without cling COghe stays below the coating's top");
  }
  // T1 recovery: COghe sent toward the exit's glass is called back to the floor halfway up (on the bare glass), then solves.
  // (The left glass faces away from the opening camera: a tap there goes through it, so the climb is asked for at the far end.)
  [UnityTest,Timeout(900000)] public IEnumerator TapSlimeT1BackDownThenSolve()
  {
   yield return LoadPlus("T1");yield return Wait(.5f);var home=game.Motion.Centre(0);
   yield return Tap(game.Root.TransformPoint(new Vector3(.40f,-.03f,-.12f)));
   yield return Until(20,()=>game.Root.InverseTransformPoint(game.Motion.Centre(0)).y>-.12f,"COghe climbs the bare glass");
   yield return Tap(home+Vector3.down*.025f);
   yield return Until(25,()=>Vector3.Distance(game.Motion.Centre(0),home)<.07f,"and comes back down to the start");
   yield return new GravityBox.Venom.ChapterProof.COgheSpatialScenario(game,Tap,Until).Solve();
   Assert.AreEqual(32,game.Matter.EscapedCount);Assert.IsFalse(game.Owner.Lost);
  }

  // T2 premature exit: the exit tapped from the start (shutter closed) never lets COghe out; then the level still solves.
  [UnityTest,Timeout(900000)] public IEnumerator TapSlimeT2PrematureExitThenSolve()
  {
   yield return LoadPlus("T2");yield return Wait(.5f);
   yield return Tap(game.Owner.Outlet.position);
   for(int i=0;i<20/Dt&&!game.Owner.Completed;i++){Tick();if(i%240==0)yield return null;}
   Assert.IsFalse(game.Owner.Completed,"The exit opened before A");Assert.AreEqual(0,game.Matter.EscapedCount);
   yield return new GravityBox.Venom.ChapterProof.COgheSpatialScenario(game,Tap,Until).Solve();
   Assert.AreEqual(32,game.Matter.EscapedCount);Assert.IsFalse(game.Owner.Lost);
  }
  // T2 both ways: through the slit to the right room, back through it to the start (all 32 particles each time), then solve.
  [UnityTest,Timeout(900000)] public IEnumerator TapSlimeT2SlitBothWays()
  {
   Directory.CreateDirectory(TapSlimeLog);string log=TapSlimeLog+"/t2-both-ways.txt";
   yield return LoadPlus("T2");yield return Wait(.5f);var home=game.Motion.Centre(0);
   int Right()=>game.Matter.Bodies.Count(b=>game.Root.InverseTransformPoint(b.position).x>.02f+game.Matter.Profile.ParticleRadius);
   int Left()=>game.Matter.Bodies.Count(b=>game.Root.InverseTransformPoint(b.position).x<-.02f-game.Matter.Profile.ParticleRadius);
   float peak=0;
   void Watch(){foreach(var b in game.Matter.Bodies){var p=game.Root.InverseTransformPoint(b.position);if(Mathf.Abs(p.x)<.02f)peak=Mathf.Max(peak,p.y+.30f+game.Matter.Profile.ParticleRadius);}}
   yield return Tap(game.Root.TransformPoint(new Vector3(.18f,-.30f,.12f)));
   for(int i=0;i<30/Dt&&Right()<32;i++){Tick();Watch();if(i%240==0)yield return null;}
   File.AppendAllText(log,$"to the right room: {Right()}/32 freed={game.Motion.FreedNodes} peak in slit {peak:F4}\n");
   Assert.AreEqual(32,Right(),"The whole body crawls the slit to the right room");
   yield return Wait(2);
   yield return Tap(home+Vector3.down*.025f);
   for(int i=0;i<30/Dt&&Left()<32;i++){Tick();Watch();if(i%240==0)yield return null;}
   File.AppendAllText(log,$"back to the start: {Left()}/32 freed={game.Motion.FreedNodes} peak in slit {peak:F4}\n");
   Assert.AreEqual(32,Left(),"and back through it");
   Assert.AreEqual(0,game.Motion.FreedNodes,"No recovery move may count as squeezing");Assert.IsFalse(game.Owner.Lost);
   Assert.LessOrEqual(peak,.035f+.003f,"Tissue in the slit stays under its 3.5 cm ceiling");
   yield return new GravityBox.Venom.ChapterProof.COgheSpatialScenario(game,Tap,Until).Solve();
   Assert.AreEqual(32,game.Matter.EscapedCount);
  }
  // T2 control (fixture): a rigid crate of COghe's size and mass, pushed hard at the slit for 10 s, stays in the left room:
  // without squeezing, the right room (A and the exit) cannot be reached. The door crate itself does not move either.
  [UnityTest,Timeout(900000)] public IEnumerator TapSlimeT2RigidBodyCannotPass()
  {
   Directory.CreateDirectory(TapSlimeLog);
   yield return LoadPlus("T2");yield return Wait(.5f);
   var crate=GameObject.CreatePrimitive(PrimitiveType.Cube);crate.name="Fixture rigid COghe-sized crate";crate.transform.SetParent(game.Root,false);
   crate.transform.localScale=new Vector3(.074f,.068f,.074f);crate.transform.localPosition=new Vector3(-.12f,-.30f+.035f,-.19f);
   var body=crate.AddComponent<Rigidbody>();body.mass=game.Matter.Bodies.Sum(b=>b.mass);body.constraints=RigidbodyConstraints.FreezeRotation;
   Physics.SyncTransforms();
   var door=game.Surfaces.First(s=>s!=null&&s.name.StartsWith("Door crate"));var doorAt=door.transform.position;
   float furthest=-1;
   for(int i=0;i<10/Dt;i++)
   {
    body.AddForce(game.Root.right*body.mass*9.81f*2);   // twice its weight, toward the slit
    Tick();furthest=Mathf.Max(furthest,game.Root.InverseTransformPoint(crate.GetComponent<Collider>().bounds.max).x);if(i%240==0)yield return null;
   }
   File.WriteAllText(TapSlimeLog+"/t2-control.txt",$"rigid crate {crate.transform.localScale:F3}, mass {body.mass:F3}: furthest right face x={furthest:F4} (partition left face −0.020), door crate moved {Vector3.Distance(doorAt,door.transform.position):F4}\n");
   // The partition's faces are thin mesh planes: pushed at twice its weight the crate's face sinks ~1 cm into the wall's face
   // (run 1: −0.008). It must never reach the right room: its far face stays short of the partition's right face (+.02).
   Assert.Less(furthest,.02f,"A rigid body of COghe's size must not get through the slit");
   Assert.Less(game.Root.InverseTransformPoint(body.position).x,-.02f,"and stays in the left room");
   Assert.Less(Vector3.Distance(doorAt,door.transform.position),.0005f,"The door crate is fixed");
   Object.Destroy(crate);
  }
  // Review clips (Explicit; env TAPSLIME_FILM, TAPSLIME_KEYS): a turn round the box, the control the player meets first, then the
  // reference solution by taps. A JPG every 4 physics ticks (30 a second of game time) and marks.tsv (frame, step) per level.
  [UnityTest,Explicit,Timeout(3600000)] public IEnumerator TapSlimeFilm()
  {
   string root=System.Environment.GetEnvironmentVariable("TAPSLIME_FILM")??"Artifacts/TapSlime/Film";
   foreach(var key in (System.Environment.GetEnvironmentVariable("TAPSLIME_KEYS")??"T1,T2").Split(','))
   {
    yield return LoadPlus(key);yield return Wait(.5f);
    string dir=$"{root}/{key}";Directory.CreateDirectory(dir);int frame=0;var marks=new System.Text.StringBuilder();string last="";
    void Mark(string what){if(what!=last){marks.AppendLine($"{frame}\t{what}");last=what;}}
    IEnumerator Run(float seconds,System.Func<bool> done){for(int i=0;i<seconds/Dt&&(done==null||!done())&&!game.Owner.Lost;i++){Tick();if(i%4==3){FilmFrame($"{dir}/f{frame++:00000}.jpg");if(frame%8==0)yield return null;}}}
    Mark("start");yield return Run(1.5f,null);
    Mark("orbit");
    for(int i=0;i<120;i++){game.CameraRig.Orbit(-720f*4f/240f,720);for(int k=0;k<4;k++)Tick();FilmFrame($"{dir}/f{frame++:00000}.jpg");if(i%8==0)yield return null;}
    for(int i=0;i<120;i++){game.CameraRig.Orbit(720f*4f/240f,720);for(int k=0;k<4;k++)Tick();FilmFrame($"{dir}/f{frame++:00000}.jpg");if(i%8==0)yield return null;}
    // the control the player meets first: the exit tapped from the start
    Mark("control");yield return Tap(game.Owner.Outlet.position);yield return Run(key=="T1"?10f:8f,null);
    Assert.IsFalse(game.Owner.Completed,key+": the control must not win");
    IEnumerator Film(float seconds,System.Func<bool> done,string reason)
    {
     Mark(reason);
     for(int i=0;i<seconds/Dt&&!done()&&!game.Owner.Lost;i++){Tick();if(i%4==3){FilmFrame($"{dir}/f{frame++:00000}.jpg");if(frame%8==0)yield return null;}}
     Assert.IsTrue(done(),reason);
    }
    yield return new GravityBox.Venom.ChapterProof.COgheSpatialScenario(game,Tap,Film).Solve();
    Mark("won");yield return Run(2f,null);
    File.WriteAllText($"{dir}/marks.tsv",marks.ToString());
    Assert.AreEqual(32,game.Matter.EscapedCount,key);
   }
  }
 }
}
