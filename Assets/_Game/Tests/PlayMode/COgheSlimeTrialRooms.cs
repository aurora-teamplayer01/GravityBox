using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using GravityBox.Venom;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace GravityBox.Tests
{
    /// <summary>Slime Trial S4–S8 (Mrk 26/11/2026; Docs/LevelDesign/COghe/SlimeTrial/S4.md … S8.md): larger rooms with a
    /// follow camera. Same harness and pointer path as S1–S3. Launch constants come from the Explicit searches below.</summary>
    public sealed partial class COgheSlimeTrialTests
    {
        /// <summary>The trial's rooms in picker order (the definitions' scene sequence).</summary>
        public static readonly string[] Rooms={"S1","S2","S3","S4"};

        // ---- the follow camera (presentation only) ------------------------------------------------------------------------
        private void FrameNow(float dt)=>game.CameraRig.Frame(width,height,dt,false,new Rect(0,0,width,height));
        /// <summary>Box-local lane point under a screen point (through the camera as it is now).</summary>
        private Vector3 LaneAt(Vector2 screen){Assert.IsTrue(slime.ToLane(screen,out var w));return Local(w);}
        private void AssertFrameInsideRoom(string when)
        {
            var f=COgheSlimeControl.Layout(new Rect(0,0,width,height)).Frame;const float pad=.05f;
            foreach(var corner in new[]{f.min,f.max,new Vector2(f.xMin,f.yMax),new Vector2(f.xMax,f.yMin)})
            {var q=LaneAt(corner);Assert.IsTrue(q.x>=slime.RoomMin.x-pad&&q.x<=slime.RoomMax.x+pad&&q.y>=slime.RoomMin.y-pad&&q.y<=slime.RoomMax.y+pad,$"{when}: frame corner shows {q:F3}, outside the room");}
        }
        [UnityTest,Timeout(900000)] public IEnumerator SlimeFollowCamera()
        {
            yield return Load("S4");yield return Settle();var rig=game.CameraRig;var log=new StringBuilder();var cam=game.Owner.View;
            Assert.IsTrue(rig.Following,"S4 follows the body");
            var f=COgheSlimeControl.Layout(new Rect(0,0,width,height)).Frame;
            // 1. clamped at the start: the body is on the floor, the frame's bottom edge rests on the room's floor instead of
            //    centring on the body (it would show the outside below the box)
            FrameNow(0);var bottom=LaneAt(new Vector2(f.center.x,f.yMin));float bodyScreen=cam.WorldToScreenPoint(slime.Centre()).y;
            log.AppendLine($"load: frame bottom shows y {bottom.y:F3}, body screen y {bodyScreen:F0} (frame {f})");
            Assert.AreEqual(slime.RoomMin.y,bottom.y,.05f,"the frame's bottom sits at the floor");Assert.Less(bodyScreen,f.center.y-40,"clamped: the body is low in the frame, not centred");
            AssertFrameInsideRoom("load");
            // 2. a pull freezes the camera (aiming must not drift), and the pull maps to the lane through the frozen camera
            Vector3 press=PressPoint(null);Vector3 focus=rig.Focus;game.BeginPointer(S(press));Assert.IsTrue(slime.Pulling);
            for(int k=0;k<30;k++){Tick();FrameNow(1/60f);}
            Assert.Less((rig.Focus-focus).magnitude,1e-5f,"the camera holds still while the pull is held");
            Vector3 drag=press+game.Root.TransformDirection(PullFor(70,.9f));game.MovePointer(S(drag));FrameNow(1/60f);
            Assert.Less((rig.Focus-focus).magnitude,1e-5f,"S() snaps are frozen too while pulling");
            game.EndPointer(S(drag));for(int k=0;k<2;k++)Tick();Assert.AreEqual(1,slime.Launches,"the launch was taken");
            var v=slime.History[0].Velocity;float angle=Mathf.Atan2(v.y,v.x)*Mathf.Rad2Deg;Assert.AreEqual(70,angle,1.5f,"launch direction from the pull");log.AppendLine($"launch {slime.History[0]}");
            // 3. flight: the camera follows (up), stays inside the room every frame, and the screen→lane mapping stays exact
            //    while it moves (the pull math is camera-independent)
            float startFocus=Local(rig.Focus).y,maxErr=0;
            for(int frame=0;frame<60;frame++)
            {
                for(int k=0;k<2;k++)Tick();FrameNow(1/60f);AssertFrameInsideRoom($"flight frame {frame}");
                foreach(var p in new[]{new Vector3(-.2f,0,0),new Vector3(.15f,.3f,0),Body})
                {var w=game.Root.TransformPoint(new Vector3(p.x,p.y,0));var sp=cam.WorldToScreenPoint(w);maxErr=Mathf.Max(maxErr,(LaneAt(new Vector2(sp.x,sp.y))-Local(w)).magnitude);}
                yield return null;
            }
            float moved=Local(rig.Focus).y-startFocus;log.AppendLine($"flight: focus moved {moved:F3} m up, lane round-trip error {maxErr:E1} m, body {Body:F3}");
            Assert.Greater(moved,.05f,"the camera followed the body up");Assert.Less(maxErr,1e-4f,"screen→lane stays exact while the camera moves");
            // 4. a second pull from wherever the body landed, through the moved camera: same direction law
            yield return Settle();int before=slime.Launches;yield return Pull(140,.8f);for(int k=0;k<2;k++)Tick();
            if(slime.Launches==before+1){var v2=slime.History[slime.History.Count-1].Velocity;Assert.AreEqual(140,Mathf.Atan2(v2.y,v2.x)*Mathf.Rad2Deg,1.5f,"direction after the camera moved");log.AppendLine($"second launch {slime.History[slime.History.Count-1]}");}
            else log.AppendLine($"second launch refused (anchored={slime.Anchored}) {State()}");
            // 5. THỬ LẠI snaps the camera back to the start (no slow pan from the old spot)
            yield return Ticks(1);Assert.IsTrue(slime.PressHud(COgheSlimeControl.Layout(new Rect(0,0,width,height)).Retry.center));
            FrameNow(1/60f);bottom=LaneAt(new Vector2(f.center.x,f.yMin));log.AppendLine($"after retry: frame bottom y {bottom.y:F3}");
            Assert.AreEqual(slime.RoomMin.y,bottom.y,.05f,"retry snaps the camera to the start");
            File.WriteAllText($"{Out}/follow-camera.txt",log.ToString());
        }

        // ---- S4 · Giếng kính: two climbing lines (found by SlimeSearchS4, search-coghe.slime.s4.txt) ----------------------
        /// <summary>Line A, zigzag across the well: floor → R1 → L1 → R2 → L2 → R3 → exit.</summary>
        public static readonly Vector2[] S4LineA={new Vector2(65,.8f),new Vector2(130,.9f),new Vector2(50,.9f),new Vector2(130,.8f),new Vector2(50,.9f),new Vector2(140,.8f)};
        /// <summary>Line B, run straight up the right wall (86°: a hair into the wall, it re-grips at the next bare patch):
        /// floor → R1 → R2 → R3 → exit.</summary>
        public static readonly Vector2[] S4LineB={new Vector2(65,.8f),new Vector2(86,.9f),new Vector2(86,.9f),new Vector2(130,.9f)};
        [UnityTest,Timeout(900000)] public IEnumerator SlimeS4LineA60(){yield return SolveAt("S4","A zigzag",S4LineA,60);}
        [UnityTest,Timeout(900000)] public IEnumerator SlimeS4LineA30(){yield return SolveAt("S4","A zigzag",S4LineA,30);}
        [UnityTest,Timeout(900000)] public IEnumerator SlimeS4LineB60(){yield return SolveAt("S4","B wall run",S4LineB,60);}
        [UnityTest,Timeout(900000)] public IEnumerator SlimeS4LineB30(){yield return SolveAt("S4","B wall run",S4LineB,30);}
        [UnityTest,Timeout(900000)] public IEnumerator SlimeS4LineAAfterRetry60(){yield return SolveAfterRetry("S4","A zigzag",S4LineA,60);}
        [UnityTest,Timeout(900000)] public IEnumerator SlimeS4LineAAfterRetry30(){yield return SolveAfterRetry("S4","A zigzag",S4LineA,30);}
        [UnityTest,Timeout(900000)] public IEnumerator SlimeS4LineBAfterRetry60(){yield return SolveAfterRetry("S4","B wall run",S4LineB,60);}
        [UnityTest,Timeout(900000)] public IEnumerator SlimeS4LineBAfterRetry30(){yield return SolveAfterRetry("S4","B wall run",S4LineB,30);}
        /// <summary>A miss is a correction: from L1 (left, ~.35 m) a weak hop toward R2 hits the slick band and slides down onto
        /// a lower patch or the floor, anchored, never lost; from there the climb goes on.</summary>
        [UnityTest,Timeout(900000)] public IEnumerator SlimeS4MissSlidesDown()
        {
            yield return Load("S4");foreach(var v in S4LineA.Take(2))yield return Shoot(new Shot(v.x,v.y));float before=Body.y;Assert.Less(Body.x,-.17f,"on L1: "+State());
            var log=new StringBuilder($"on L1 {Body:F3}\n");
            foreach(var miss in new[]{new Vector2(40,.45f),new Vector2(60,.5f)})
            {
                game.ResetLevel();yield return Ticks(.6f);foreach(var v in S4LineA.Take(2))yield return Shoot(new Shot(v.x,v.y));
                yield return Shoot(new Shot(miss.x,miss.y));yield return Settle(6);log.AppendLine($"miss {miss}: {State()}");
                Assert.IsFalse(game.Owner.Lost,"a miss is not a failure");Assert.IsTrue(slime.Anchored,"it ends gripping a lower patch or the floor: "+State());
                Assert.Less(Body.y,before+.05f,"it slid down (it did not reach R2): "+State());
            }
            // and the climb continues from where it landed: one more hop is taken
            int n=slime.Launches;yield return Shoot(new Shot(Body.x>0?130:50,.9f));Assert.AreEqual(n+1,slime.Launches,"the climb goes on after a miss");
            File.WriteAllText($"{Out}/s4-miss.txt",log.ToString());
        }
        [UnityTest,Timeout(1800000)] public IEnumerator SlimeWanderS4(){yield return Wander("S4",44,40);}

        // ---- S4 · Giếng kính: search (Explicit) ----------------------------------------------------------------------------
        private static Func<Outcome,bool> OnWall(bool right,float y0,float y1)=>o=>!o.Lost&&!o.Won&&(right?o.Body.x>.17f:o.Body.x<-.17f)&&o.Body.y>y0-.05f&&o.Body.y<y1+.05f;
        private IEnumerator Chain(string room,List<Shot> chain,StringBuilder report,string name,float[] angles,float[] powers,Func<Outcome,bool> ok)
        {
            var found=new List<Outcome>();yield return Stage(name,chain,angles,powers,ok,found,report);
            if(found.Count>0){chain.Add(found[0].Shot);report.AppendLine($"  -> chosen {found[0].Shot}");}else report.AppendLine("  -> NONE");
            File.WriteAllText($"{Out}/search-coghe.slime.{room.ToLowerInvariant()}.txt",report.ToString());
        }
        [UnityTest,Explicit,Timeout(7200000)] public IEnumerator SlimeSearchS4()
        {
            yield return Load("S4");ticksPerFrame=16;var report=new StringBuilder();var a=new List<Shot>();
            float[] up=Range(.5f,1f,.1f).ToArray(),left=Range(110,160,10).ToArray(),right=Range(20,70,10).ToArray();
            yield return Chain("S4",a,report,"A0 floor -> R1",Range(45,80,5).ToArray(),up,OnWall(true,.00f,.20f));
            yield return Chain("S4",a,report,"A1 R1 -> L1",left,up,OnWall(false,.25f,.45f));
            yield return Chain("S4",a,report,"A2 L1 -> R2",right,up,OnWall(true,.50f,.70f));
            yield return Chain("S4",a,report,"A3 R2 -> L2",left,up,OnWall(false,.75f,.95f));
            yield return Chain("S4",a,report,"A4 L2 -> R3",right,up,OnWall(true,1.00f,1.20f));
            yield return Chain("S4",a,report,"A5 R3 -> exit",Range(110,170,10).ToArray(),Range(.4f,1f,.1f).ToArray(),o=>o.Won);
            report.AppendLine($"LINE A: {string.Join(", ",a)}");
            // line B: run straight up the right wall (R1 -> R2 -> R3), then across to the exit
            var b=new List<Shot>{a[0]};
            yield return Chain("S4",b,report,"B1 R1 -> R2 (up the wall)",Range(84,96,2).ToArray(),Range(.6f,1f,.1f).ToArray(),OnWall(true,.50f,.70f));
            if(b.Count>1)yield return Chain("S4",b,report,"B2 R2 -> R3 (up the wall)",Range(84,96,2).ToArray(),Range(.6f,1f,.1f).ToArray(),OnWall(true,1.00f,1.20f));
            if(b.Count>2)yield return Chain("S4",b,report,"B3 R3 -> exit",Range(110,170,10).ToArray(),Range(.4f,1f,.1f).ToArray(),o=>o.Won);
            report.AppendLine($"LINE B: {string.Join(", ",b)}");
            File.WriteAllText($"{Out}/search-coghe.slime.s4.txt",report.ToString());
        }
    }
}
