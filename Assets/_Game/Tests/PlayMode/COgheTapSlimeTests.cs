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
  // ---- T3 (light) ----
  COgheSlimeBodyDraft T3Wind=>game.Owner.Apparatus.GetComponentInChildren<COgheSlimeBodyDraft>();
  int GroupCount(int anchor){int n=0;for(int i=0;i<32;i++)if(!game.Matter.Escaped[i]&&game.Matter.Groups[i]==game.Matter.Groups[anchor])n++;return n;}
  int GroupGrips(int anchor){int n=0;for(int i=0;i<32;i++)if(!game.Matter.Escaped[i]&&game.Matter.Groups[i]==game.Matter.Groups[anchor]&&game.Motion.HasGrip(i))n++;return n;}
  float GroupTop(int anchor){float top=-1;for(int i=0;i<32;i++)if(!game.Matter.Escaped[i]&&game.Matter.Groups[i]==game.Matter.Groups[anchor])top=Mathf.Max(top,Local(game.Matter.Bodies[i].position).y);return top;}
  string T3Snap(int anchor)=>$"t={game.Matter.SimulationTime:F2} n={GroupCount(anchor)} c={Local(game.Motion.Centre(anchor)):F3} top={GroupTop(anchor):F3} grips={GroupGrips(anchor)} immersed={T3Wind.ImmersedParticles} F={T3Wind.AppliedForce.y:F3} escaped={game.Matter.EscapedCount} act={game.Activity}";
  [UnityTest,Timeout(900000)] public IEnumerator SpatialPlusT3Solve(){yield return SolvePlus("T3");}
  [UnityTest,Timeout(1800000)] public IEnumerator SpatialPlusT3Wander(){yield return WanderPlus("T3");}
  [UnityTest,Timeout(900000)] public IEnumerator TapSlimeT3SolveAtFrameRate(){yield return GlassCrawlSolveAtFrameRate("T3");}
  [UnityTest,Timeout(900000)] public IEnumerator TapSlimeT3SolveAt30Fps(){yield return GlassCrawlSolveAtFrameRate("T3",30);}
  float T3Highest(){float top=-1;for(int i=0;i<32;i++)if(!game.Matter.Escaped[i])top=Mathf.Max(top,Local(game.Matter.Bodies[i].position).y);return top;}
  // The wind is the scene's own mechanism, found by the game loop (game.Mechanisms, collected once in InitializeMechanisms),
  // not a component added by a test: during a real tap solve it carries tissue, Retry clears it, and it acts again after.
  [UnityTest,Timeout(900000)] public IEnumerator TapSlimeT3WindRunsThroughTheGameLoop()
  {
   Directory.CreateDirectory(TapSlimeLog);
   yield return LoadPlus("T3");yield return Wait(.5f);
   var wind=T3Wind;Assert.IsNotNull(wind,"T3 has an updraft");
   Assert.AreEqual(1,game.Owner.Apparatus.GetComponentsInChildren<COgheSlimeBodyDraft>(true).Length);
   Assert.GreaterOrEqual(System.Array.IndexOf(game.Mechanisms,wind),0,"The updraft is in game.Mechanisms");
   Assert.IsFalse(game.Definition.CanRotate,"The wind blows along Root's up: the box must not turn");
   Assert.Less(Vector3.Angle(wind.transform.up,game.Root.up),.01f);
   int peak=0;float force=0;trace=()=>{peak=Mathf.Max(peak,wind.ImmersedParticles);force=Mathf.Max(force,wind.AppliedForce.y);};
   yield return new GravityBox.Venom.ChapterProof.COgheSpatialScenario(game,Tap,Until).Solve();
   trace=null;
   Assert.AreEqual(32,game.Matter.EscapedCount);Assert.IsFalse(game.Owner.Lost);
   Assert.Greater(peak,0,"Tissue was immersed during the tap solve");Assert.Greater(force,.2f,"and lifted");
   game.ResetLevel();
   Assert.AreEqual(Vector3.zero,wind.AppliedForce,"Retry clears the applied force");Assert.AreEqual(0,wind.ImmersedParticles);
   yield return Wait(1);Assert.AreEqual(0,wind.ImmersedParticles,"Nothing is in the wind at the start");
   yield return Tap(W3(.13f,-.2175f,.10f));Assert.IsNotNull(game.Motion.Get(0),"The tap after Retry gives an order");
   int after=0;for(int i=0;i<20/Dt&&after<1;i++){Tick();after=Mathf.Max(after,wind.ImmersedParticles);if(i%240==0)yield return null;}
   File.WriteAllText(TapSlimeLog+"/t3-game-loop.txt",$"solve: peak immersed {peak}, peak lift {force:F3} N; after Retry the whole body walked in: immersed {after}, lift {wind.AppliedForce.y:F3} N\n");
   Assert.Greater(after,0,"After Retry the wind acts on the whole body again (it slides through it)");
  }
  // T3 control: the whole body (Q never used) tapped to the shelf, the exit and the glass around them never gets up: no
  // particle comes near the shelf's underside (17 cm above the deck), no win. The first tap is the exit: the premature exit.
  [UnityTest,Timeout(900000)] public IEnumerator TapSlimeT3WholeBodyStaysDown()
  {
   Directory.CreateDirectory(TapSlimeLog);string log=TapSlimeLog+"/t3-whole.txt";File.WriteAllText(log,"");
   yield return LoadPlus("T3");yield return Wait(.5f);
   var targets=new[]{game.Owner.Outlet.position,W3(.09f,.0f,.18f),W3(.18f,.0f,.10f),W3(.13f,-.2175f,.20f),W3(.14f,.0f,.14f),W3(.06f,-.02f,.25f),W3(.30f,.0f,.30f),game.Owner.Outlet.position};
   float highest=-1;
   foreach(var t in targets)
   {
    yield return Tap(t);
    for(int i=0;i<12/Dt&&!game.Owner.Completed&&!game.Owner.Lost;i++){Tick();highest=Mathf.Max(highest,T3Highest());if(i%240==0)yield return null;}
    File.AppendAllText(log,$"tap {Local(t):F2}: body {Local(game.Motion.Centre(0)):F3} highest particle so far {highest:F3} activity {game.Activity}\n");
    Assert.IsFalse(game.Owner.Completed,"won without Q");Assert.IsFalse(game.Owner.Lost,game.Failure);
    Assert.AreEqual(1,game.Matter.TotalFragmentCount);
   }
   Assert.Less(highest,-.02f-.03f,"The whole body never comes within 3 cm of the shelf's underside (−.02)");
  }
  // T3 control (fixture: the body cut 24/8 by Matter.Partition and the pieces placed 15 cm apart, as Codex's force fixture):
  // a three-quarter piece is about neutral in this wind (+0.003 N in the 1-D model). Recorded, then the quarter is sent too.
  [UnityTest,Timeout(900000)] public IEnumerator TapSlimeT3ThreeQuarterPieceFixture()
  {
   Directory.CreateDirectory(TapSlimeLog);string log=TapSlimeLog+"/t3-three-quarter.txt";File.WriteAllText(log,"");
   yield return LoadPlus("T3");yield return Wait(.5f);
   var order=Enumerable.Range(0,32).OrderBy(i=>game.Matter.Bodies[i].position.x).ToArray();var small=new bool[32];foreach(int i in order.Take(8))small[i]=true;
   var big=new bool[32];for(int i=0;i<32;i++)big[i]=!small[i];
   game.Matter.Partition(game.Matter.Groups[0],big);Assert.AreEqual(2,game.Matter.TotalFragmentCount);
   foreach(int i in order.Take(8))game.Matter.Bodies[i].position+=game.Root.right*-.15f;Physics.SyncTransforms();
   int large=order[31],quarter=order[0];Assert.AreEqual(24,GroupCount(large));Assert.AreEqual(8,GroupCount(quarter));
   yield return Wait(.5f);
   var s=new GravityBox.Venom.ChapterProof.COgheSpatialNextScenario(game,Tap,Until);
   yield return s.Command(large,W3(.13f,-.2175f,.15f));
   float top=-1,centre=-1;
   for(int i=0;i<25/Dt;i++){Tick();top=Mathf.Max(top,GroupTop(large));centre=Mathf.Max(centre,Local(game.Motion.Centre(large)).y);if(i%120==0)File.AppendAllText(log,T3Snap(large)+"\n");if(i%240==0)yield return null;}
   File.AppendAllText(log,$"3/4 piece sent down the slide: highest particle {top:F3}, highest centre {centre:F3}, on/under the shelf {top>-.03f}, ends {Local(game.Motion.Centre(large)):F3}\n");
   yield return s.Command(quarter,W3(.13f,-.2175f,.22f));
   float qc=-1;for(int i=0;i<25/Dt&&qc<=-.06f;i++){Tick();qc=Mathf.Max(qc,Local(game.Motion.Centre(quarter)).y);if(i%240==0)yield return null;}
   File.AppendAllText(log,$"quarter sent down the slide: highest centre {qc:F3} (under the shelf > −.06: {qc>-.06f}), now {Local(game.Motion.Centre(quarter)):F3}; completed {game.Owner.Completed}\n");
   Assert.IsFalse(game.Owner.Completed);Assert.IsFalse(game.Owner.Lost,game.Failure);
  }
  Vector3 W3(float x,float y,float z)=>game.Root.TransformPoint(new Vector3(x,y,z));
  // T3, what a player tries first after Q (Codex review 30/11): the first half is tapped straight at the shelf, then sent
  // down the slide and left hanging under the shelf; the second half is tapped straight at the exit, then sent down the
  // slide too. Then the shelf, a merge and the exit: a win by taps from these detours.
  [UnityTest,Timeout(900000)] public IEnumerator TapSlimeT3HalvesTryTheShelfAndExitFirstThenSolve()
  {
   Directory.CreateDirectory(TapSlimeLog);string log=TapSlimeLog+"/t3-detours.txt";File.WriteAllText(log,"");
   yield return LoadPlus("T3");yield return Wait(.5f);
   var s=new GravityBox.Venom.ChapterProof.COgheSpatialNextScenario(game,Tap,Until);var q=game.Owner.Apparatus.GetComponentInChildren<COgheQuantumSplitter>();
   yield return s.Split(q,game.Motion.Selected);int first=q.LastRight,second=q.LastLeft;
   float Y(int part)=>Local(game.Motion.Centre(part)).y;
   yield return s.Command(first,W3(.09f,.0f,.18f));for(int i=0;i<10/Dt;i++){Tick();if(i%240==0)yield return null;}
   File.AppendAllText(log,$"first half tapped at the shelf: {Local(game.Motion.Centre(first)):F3} {game.Activity}\n");
   Assert.Less(Y(first),-.08f,"from the deck a tap on the shelf does not lift a half");
   yield return s.Command(first,W3(.13f,-.2175f,.20f));
   yield return Until(20,()=>Y(first)>-.08f,"down the slide: the half rises under the shelf");
   for(int i=0;i<2/Dt;i++)Tick();
   File.AppendAllText(log,$"first half left under the shelf: {Local(game.Motion.Centre(first)):F3} grips {GroupGrips(first)}\n");
   yield return s.Walk(second,W3(-.20f,-.19f,-.10f),"The second half steps out in front of Q");
   game.SelectFragment(second);yield return Tap(game.Owner.Outlet.position);for(int i=0;i<10/Dt;i++){Tick();if(i%240==0)yield return null;}
   File.AppendAllText(log,$"second half tapped at the exit: {Local(game.Motion.Centre(second)):F3} {game.Activity}; first {Local(game.Motion.Centre(first)):F3}\n");
   Assert.IsFalse(game.Owner.Completed);Assert.IsFalse(game.Owner.Lost,game.Failure);
   if(game.Matter.TotalFragmentCount>1)
   {
    yield return s.Walk(second,W3(.03f,-.19f,.12f),"and walks to the lip");
    yield return s.Command(second,W3(.13f,-.2175f,.12f));
    yield return Until(20,()=>Y(second)>-.08f||game.Matter.TotalFragmentCount==1,"down the slide: the second half rises too");
   }
   for(int i=0;i<2/Dt;i++)Tick();
   File.AppendAllText(log,$"both up: fragments {game.Matter.TotalFragmentCount}, first {Local(game.Motion.Centre(first)):F3}, second {Local(game.Motion.Centre(second)):F3}\n");
   var anchors=new System.Collections.Generic.List<int>();var seen=new System.Collections.Generic.HashSet<int>();
   for(int i=0;i<32;i++)if(!game.Matter.Escaped[i]&&seen.Add(game.Matter.Groups[i]))anchors.Add(i);
   foreach(int a in anchors){yield return s.Command(a,W3(.14f,.0f,.14f));yield return Until(20,()=>Y(a)>-.005f||game.Matter.TotalFragmentCount==1&&Y(a)>-.005f,"onto the shelf");}
   if(game.Matter.TotalFragmentCount>1)yield return s.Merge(W3(.14f,.0f,.14f));
   yield return s.Exit();
   File.AppendAllText(log,$"won: {game.Owner.Completed}\n");
   Assert.AreEqual(32,game.Matter.EscapedCount);
  }

  // T3 recovery: the whole body sent down the slide (through the wind's middle and both its edges, z −.06 and .27) lands
  // on the well's floor below the wind and walks back up to the start every time; then the level is solved.
  [UnityTest,Timeout(900000)] public IEnumerator TapSlimeT3WholeBodyWalksOutOfTheWind()
  {
   Directory.CreateDirectory(TapSlimeLog);string log=TapSlimeLog+"/t3-out-of-wind.txt";File.WriteAllText(log,"");
   yield return LoadPlus("T3");yield return Wait(.5f);var home=game.Motion.Centre(0);var wind=T3Wind;
   foreach(float z in new[]{.10f,-.06f,.27f})
   {
    var into=W3(.13f,-.2175f,z);
    yield return Tap(into);
    int immersed=0;float top=-1;for(int i=0;i<10/Dt;i++){Tick();immersed=Mathf.Max(immersed,wind.ImmersedParticles);top=Mathf.Max(top,T3Highest());if(i%240==0)yield return null;}
    var at=Local(game.Motion.Centre(0));
    yield return Tap(home+Vector3.down*.025f);
    yield return Until(25,()=>Vector3.Distance(game.Motion.Centre(0),home)<.07f,"Back up from the well to the start");
    File.AppendAllText(log,$"slide at z {z:F2}: body {at:F3} (well floor −.30), immersed up to {immersed}, highest particle {top:F3}; back home\n");
    Assert.Greater(immersed,0,"The slide took COghe through the wind");Assert.Less(at.y,-.25f,"and it lies on the well's floor");
   }
   yield return new GravityBox.Venom.ChapterProof.COgheSpatialScenario(game,Tap,Until).Solve();
   Assert.AreEqual(32,game.Matter.EscapedCount);Assert.IsFalse(game.Owner.Lost);
  }

  // Probe (Explicit): what the real scene does with the whole body and with a Q half sent to the exit. Log only.
  [UnityTest,Explicit,Timeout(900000)] public IEnumerator TapSlimeT3Probe()
  {
   Directory.CreateDirectory(TapSlimeLog);string log=TapSlimeLog+"/t3-probe.txt";File.WriteAllText(log,"");
   float Slide(float x)=>-.19f-(x-.10f)*.11f/.12f;
   void Run(float seconds,int part,System.Func<bool> stop=null){for(int i=0;i<seconds/Dt&&!(stop!=null&&stop())&&!game.Owner.Lost;i++){Tick();if(i%60==0)File.AppendAllText(log,T3Snap(part)+"\n");}}
   yield return LoadPlus("T3");yield return Wait(.5f);var home=game.Motion.Centre(0);
   File.AppendAllText(log,$"registered={System.Array.IndexOf(game.Mechanisms,T3Wind)>=0}\n-- whole body: the slide\n");
   yield return Tap(W3(.13f,Slide(.13f),.10f));Run(10,0);
   File.AppendAllText(log,$"-- whole: home\n");yield return Tap(home+Vector3.down*.025f);
   {var o=game.Motion.Get(0);File.AppendAllText(log,o==null?"no order\n":$"path {string.Join(" > ",o.Path)}\n");}
   for(int i=0;i<25/Dt&&Vector3.Distance(game.Motion.Centre(0),home)>=.07f&&!game.Owner.Lost;i++){Tick();if(i%30==0){var o=game.Motion.Get(0);File.AppendAllText(log,T3Snap(0)+(o!=null?$" cursor {o.Cursor}/{o.Path.Count} await {o.AwaitingContact}":" no order")+"\n");}}
   File.AppendAllText(log,"-- reload, Q split\n");
   yield return LoadPlus("T3");yield return Wait(.5f);
   var s=new GravityBox.Venom.ChapterProof.COgheSpatialNextScenario(game,Tap,Until);var q=game.Owner.Apparatus.GetComponentInChildren<COgheQuantumSplitter>();
   yield return s.Split(q,game.Motion.Selected);int first=q.LastRight,second=q.LastLeft;
   File.AppendAllText(log,$"split {GroupCount(first)}/{GroupCount(second)} first@{Local(game.Motion.Centre(first)):F3} second@{Local(game.Motion.Centre(second)):F3}\n");
   foreach(var (part,z,shelf) in new[]{(first,.20f,new Vector3(.09f,.0f,.18f)),(second,.12f,new Vector3(.18f,.0f,.10f))})
   {
    if(game.Matter.TotalFragmentCount==1)break;
    if(part==second){File.AppendAllText(log,"-- second: in front of Q first\n");yield return s.Walk(part,W3(-.20f,-.19f,-.10f),"In front of Q");}
    File.AppendAllText(log,$"-- part {part}: the slide\n");
    yield return s.Command(part,W3(.13f,Slide(.13f),z));Run(12,part,()=>Local(game.Motion.Centre(part)).y>-.08f||game.Matter.TotalFragmentCount==1);
    Run(1.5f,part);
    File.AppendAllText(log,$"-- part {part}: the shelf\n");
    yield return s.Command(part,W3(shelf.x,shelf.y,shelf.z));Run(15,part,()=>Local(game.Motion.Centre(part)).y>.0f||game.Matter.TotalFragmentCount==1);
    Run(1,part);
   }
   File.AppendAllText(log,$"-- merge (frags {game.Matter.TotalFragmentCount})\n");
   if(game.Matter.TotalFragmentCount>1)yield return s.Merge(W3(.14f,.0f,.14f));
   File.AppendAllText(log,$"-- merged={game.Matter.TotalFragmentCount==1} {T3Snap(0)}; exit\n");
   yield return s.Exit();
   File.AppendAllText(log,$"completed={game.Owner.Completed} lost={game.Owner.Lost} failure={game.Failure} escaped={game.Matter.EscapedCount}\n");
  }

  // ---- T5 (squeeze, then cling) ----
  [UnityTest,Timeout(900000)] public IEnumerator SpatialPlusT5Solve(){yield return SolvePlus("T5");}
  [UnityTest,Timeout(1800000)] public IEnumerator SpatialPlusT5Wander(){yield return WanderPlus("T5");}
  [UnityTest,Timeout(900000)] public IEnumerator TapSlimeT5SolveAtFrameRate(){yield return GlassCrawlSolveAtFrameRate("T5");}
  [UnityTest,Timeout(900000)] public IEnumerator TapSlimeT5SolveAt30Fps(){yield return GlassCrawlSolveAtFrameRate("T5",30);}
  // Gripping the bare back glass of the RIGHT room (x > .14, beyond the partition's 12 cm coating): Codex review 30/11
  // (TapSlimeGripsBare(2) also counted the left room's back glass).
  bool T5GripsRightBackGlass()
  {
   for(int i=0;i<32;i++)
   {
    if(!game.Motion.HasGrip(i)||!game.Motion.Support(i,out var s,out var point,out _))continue;
    var patch=s!=null?s.GetComponent<VenomSurfacePatch>():null;
    if(patch!=null&&patch.name=="Outer pane 2"&&Local(point).x>.14f)return true;
   }
   return false;
  }
  float T5SlitPeak(){float peak=-1;foreach(var b in game.Matter.Bodies){var p=Local(b.position);if(Mathf.Abs(p.x)<.02f)peak=Mathf.Max(peak,p.y+.30f+game.Matter.Profile.ParticleRadius);}return peak;}
  // T5 from the start: the exit tapped first sends COghe through the slit and up the coated right glass, where it slides back
  // (no win, as in T1). Then taps high on the left room's glass, on the roof over the partition and on the far glass: any
  // tissue in the partition's plane is in the slit (under 3.5 cm), so nothing goes over or round it; and the level is never
  // won unless COghe has gripped the bare back glass of the right room first. Then (if not yet won) it solves.
  [UnityTest,Timeout(900000)] public IEnumerator TapSlimeT5NoThirdRouteThenSolve()
  {
   Directory.CreateDirectory(TapSlimeLog);string log=TapSlimeLog+"/t5-routes.txt";File.WriteAllText(log,"");
   yield return LoadPlus("T5");yield return Wait(.5f);
   float peak=-1;bool clung=false;
   yield return Tap(game.Owner.Outlet.position);
   for(int i=0;i<15/Dt;i++){Tick();if(i%240==0)yield return null;peak=Mathf.Max(peak,T5SlitPeak());clung|=T5GripsRightBackGlass();}
   File.AppendAllText(log,$"exit tap first: body {Local(game.Motion.Centre(0)):F3} {game.Activity}, completed {game.Owner.Completed}, gripped the right room's back glass {clung}\n");
   Assert.IsFalse(game.Owner.Completed,"the exit tap from the start must not win");
   foreach(var t in new[]{W3(-.30f,.05f,.30f),W3(-.40f,.0f,.0f),W3(.0f,.10f,.10f),W3(-.10f,.10f,-.10f),W3(.40f,.0f,.20f),W3(.20f,.05f,.30f),game.Owner.Outlet.position})
   {
    yield return Tap(t);
    for(int i=0;i<12/Dt&&!game.Owner.Completed&&!game.Owner.Lost;i++){Tick();if(i%240==0)yield return null;peak=Mathf.Max(peak,T5SlitPeak());clung|=T5GripsRightBackGlass();}
    File.AppendAllText(log,$"tap {Local(t):F2}: body {Local(game.Motion.Centre(0)):F3} {game.Activity}; gripped the right room's back glass {clung}; slit peak {peak:F4}; completed {game.Owner.Completed}\n");
    Assert.IsFalse(game.Owner.Lost,game.Failure);
    if(game.Owner.Completed){Assert.IsTrue(clung,"a win must have gripped the bare back glass of the right room");break;}
   }
   Assert.LessOrEqual(peak,.035f+.004f,"Tissue in the partition's plane only ever passes through the slit");
   if(!game.Owner.Completed)yield return new GravityBox.Venom.ChapterProof.COgheSpatialScenario(game,Tap,Until).Solve();
   Assert.AreEqual(32,game.Matter.EscapedCount);
  }
  // T5 control 1 (fixture, as T2): a rigid crate of COghe's size and mass pushed at the slit for 10 s stays in the left room.
  [UnityTest,Timeout(900000)] public IEnumerator TapSlimeT5RigidBodyCannotPass()
  {
   Directory.CreateDirectory(TapSlimeLog);
   yield return LoadPlus("T5");yield return Wait(.5f);
   var crate=GameObject.CreatePrimitive(PrimitiveType.Cube);crate.name="Fixture rigid COghe-sized crate";crate.transform.SetParent(game.Root,false);
   crate.transform.localScale=new Vector3(.074f,.068f,.074f);crate.transform.localPosition=new Vector3(-.12f,-.30f+.035f,-.19f);
   var body=crate.AddComponent<Rigidbody>();body.mass=game.Matter.Bodies.Sum(b=>b.mass);body.constraints=RigidbodyConstraints.FreezeRotation;
   Physics.SyncTransforms();float furthest=-1;
   for(int i=0;i<10/Dt;i++){body.AddForce(game.Root.right*body.mass*9.81f*2);Tick();furthest=Mathf.Max(furthest,game.Root.InverseTransformPoint(crate.GetComponent<Collider>().bounds.max).x);if(i%240==0)yield return null;}
   File.WriteAllText(TapSlimeLog+"/t5-rigid.txt",$"rigid crate pushed at the slit: furthest right face x={furthest:F4} (partition right face +0.020)\n");
   Assert.Less(furthest,.02f,"A rigid body of COghe's size must not get through the slit");
   Object.Destroy(crate);
  }
  // T5 control 2 (fixture, as T1): every pane slick, as a body that cannot grip glass. COghe still squeezes into the right
  // room, but the exit stays out of reach.
  [UnityTest,Timeout(900000)] public IEnumerator TapSlimeT5FailsWithoutCling()
  {
   Directory.CreateDirectory(TapSlimeLog);
   yield return LoadPlus("T5");yield return Wait(.5f);
   foreach(var f in game.Surfaces)if(f!=null&&f.ExteriorGlass)f.Slippery=true;   // fixture: no bare glass anywhere
   game.Motion.BuildGraph(true);
   yield return Tap(W3(.40f,-.03f,.12f));
   for(int i=0;i<25/Dt&&!game.Owner.Completed;i++){Tick();if(i%240==0)yield return null;}
   bool right=Local(game.Motion.Centre(0)).x>.05f;
   Assert.IsTrue(right,"precondition: without cling COghe still squeezes into the right room (Codex review 30/11)");
   yield return Tap(game.Owner.Outlet.position);
   for(int i=0;i<25/Dt&&!game.Owner.Completed;i++){Tick();if(i%240==0)yield return null;}
   float top=TapSlimeHighest(p=>true);
   File.WriteAllText(TapSlimeLog+"/t5-control-cling.txt",$"no cling: squeezed into the right room {right}; completed {game.Owner.Completed}; highest particle {top:F3}; body {Local(game.Motion.Centre(0)):F3}\n");
   Assert.IsFalse(game.Owner.Completed,"T5 must not be solvable without cling");Assert.Less(top,-.12f,"without cling COghe stays below the coatings' top");
  }
  // T5 recovery: through the slit and up the back glass, called back to the start (down, back through the slit), then solved.
  [UnityTest,Timeout(900000)] public IEnumerator TapSlimeT5BackThroughTheSlitThenSolve()
  {
   yield return LoadPlus("T5");yield return Wait(.5f);var home=game.Motion.Centre(0);
   yield return Tap(W3(.40f,-.03f,.12f));
   yield return Until(30,()=>Local(game.Motion.Centre(0)).y>-.20f&&Local(game.Motion.Centre(0)).x>.05f,"Through the slit and up the back glass");
   yield return Tap(home+Vector3.down*.025f);
   yield return Until(40,()=>Vector3.Distance(game.Motion.Centre(0),home)<.07f,"Back down, back through the slit, home");
   Assert.AreEqual(0,game.Motion.FreedNodes,"No recovery move may count as squeezing");
   yield return new GravityBox.Venom.ChapterProof.COgheSpatialScenario(game,Tap,Until).Solve();
   Assert.AreEqual(32,game.Matter.EscapedCount);Assert.IsFalse(game.Owner.Lost);
  }

  // Review clips (Explicit; env TAPSLIME_FILM, TAPSLIME_KEYS): a turn round the box, the control the player meets first, then the
  // reference solution by taps. A JPG every 4 physics ticks (30 a second of game time) and marks.tsv (frame, step) per level.
  [UnityTest,Explicit,Timeout(3600000)] public IEnumerator TapSlimeFilm()
  {
   string root=System.Environment.GetEnvironmentVariable("TAPSLIME_FILM")??"Artifacts/TapSlime/Film";
   foreach(var key in (System.Environment.GetEnvironmentVariable("TAPSLIME_KEYS")??"T1,T2,T3,T5").Split(','))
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
    // T3: the whole body sent down the slide instead (the exit tap only walks it to the lip): it sinks through the wind
    var control=key=="T3"?game.Root.TransformPoint(new Vector3(.13f,-.2175f,.10f)):game.Owner.Outlet.position;
    Mark("control");yield return Tap(control);yield return Run(key=="T1"?10f:8f,null);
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
