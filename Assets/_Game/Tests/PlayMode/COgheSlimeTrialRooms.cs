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
        public static readonly string[] Rooms={"S1","S2","S3","S4","S5","S6","S7","S8"};

        // ---- the follow camera (presentation only) ------------------------------------------------------------------------
        private void FrameNow(float dt)=>game.CameraRig.Frame(width,height,dt,false,new Rect(0,0,width,height));
        /// <summary>Box-local lane point under a screen point (through the camera as it is now).</summary>
        private Vector3 LaneAt(Vector2 screen){Assert.IsTrue(slime.ToLane(screen,out var w));return Local(w);}
        /// <summary>The play frame never looks past the room's walls; on an axis where the room is smaller than the frame
        /// (S5 is 60 cm tall, the window 80 cm) the frame is centred on the room instead.</summary>
        private void AssertFrameInsideRoom(string when)
        {
            var f=COgheSlimeControl.Layout(new Rect(0,0,width,height)).Frame;const float pad=.05f;
            Vector3 a=LaneAt(f.min),b=LaneAt(f.max);Vector2 lo=Vector2.Min(a,b),hi=Vector2.Max(a,b);
            for(int axis=0;axis<2;axis++)
            {
                float r0=slime.RoomMin[axis],r1=slime.RoomMax[axis];
                if(hi[axis]-lo[axis]>r1-r0+2*pad)Assert.AreEqual((r0+r1)*.5f,(lo[axis]+hi[axis])*.5f,.02f,$"{when}: room smaller than the frame on axis {axis}: centred ({lo:F3}…{hi:F3})");
                else Assert.IsTrue(lo[axis]>=r0-pad&&hi[axis]<=r1+pad,$"{when}: the frame shows {lo:F3}…{hi:F3}, outside the room on axis {axis}");
            }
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
            // (Codex review 27/11: a refused second launch used to be only logged; it must fail the test)
            yield return Settle();int before=slime.Launches;yield return Pull(140,.8f);for(int k=0;k<2;k++)Tick();
            Assert.AreEqual(before+1,slime.Launches,$"the second launch is taken (anchored={slime.Anchored}, cancel={slime.LastCancel}) {State()}");
            var v2=slime.History[slime.History.Count-1].Velocity;Assert.AreEqual(140,Mathf.Atan2(v2.y,v2.x)*Mathf.Rad2Deg,1.5f,"direction after the camera moved");log.AppendLine($"second launch {slime.History[slime.History.Count-1]}");
            // 5. THỬ LẠI snaps the camera back to the start (no slow pan from the old spot)
            yield return Ticks(1);Assert.IsTrue(slime.PressHud(COgheSlimeControl.Layout(new Rect(0,0,width,height)).Retry.center));
            FrameNow(1/60f);bottom=LaneAt(new Vector2(f.center.x,f.yMin));log.AppendLine($"after retry: frame bottom y {bottom.y:F3}");
            Assert.AreEqual(slime.RoomMin.y,bottom.y,.05f,"retry snaps the camera to the start");
            File.WriteAllText($"{Out}/follow-camera.txt",log.ToString());
        }

        /// <summary>Codex review 27/11: every scripted press goes through S(), which snaps the camera first, so no other test
        /// starts a pull while the camera is still easing after a landing. This one never snaps: it launches, waits for the
        /// first frame the body grips again (the camera is still catching up), and takes the press and release points from
        /// the camera exactly as the player saw it. The pull must start, the camera must hold still for the whole hold, the
        /// launch must be taken and its direction must match the drag; then the camera must follow again.</summary>
        private IEnumerator PullWhileEasing(int fps)
        {
            Time.captureFramerate=fps;ticksPerFrame=Mathf.RoundToInt(1/(Dt*fps));
            try
            {
                yield return Load("S4");yield return Settle();var rig=game.CameraRig;var cam=game.Owner.View;var log=new StringBuilder($"{fps} fps, {ticksPerFrame} ticks per frame\n");
                // first leg of line A (floor → R1): the launch itself is the usual pointer path
                yield return Pull(S4LineA[0].x,S4LineA[0].y);for(int k=0;k<2;k++)Tick();Assert.AreEqual(1,slime.Launches,"the first launch was taken: "+State());
                // run rendered frames (LateUpdate eases the camera by 1/fps each) until the body grips again after being airborne
                bool airborne=false,landed=false;Vector3 last=rig.Focus;float step=0;int frame=0;
                for(;frame<fps*8&&!landed;frame++)
                {
                    for(int k=0;k<ticksPerFrame;k++)Tick();yield return null;
                    step=(rig.Focus-last).magnitude;last=rig.Focus;
                    if(!slime.Anchored)airborne=true;else if(airborne)landed=true;
                }
                Assert.IsTrue(landed,"the body landed within 8 s: "+State());
                log.AppendLine($"landed after {frame} frames at {Body:F3}; the camera moved {step*1000:F1} mm in the last frame");
                Assert.Greater(step,.001f,"the camera is still easing at the moment the body grips again (otherwise this test proves nothing)");
                // the player's press and release points, from the camera as it is now: no Frame(snap), no Settle
                Assert.IsTrue(slime.ToLane(COgheSlimeControl.Layout(new Rect(0,0,width,height)).Play.center,out var a),"the play area's centre maps to the lane");
                Vector3 b=a+game.Root.TransformDirection(PullFor(S4LineA[1].x,S4LineA[1].y));
                Vector3 sa=cam.WorldToScreenPoint(a),sb=cam.WorldToScreenPoint(b);Vector2 pa=sa,pb=sb;
                int launches=slime.Launches;Vector3 focus=rig.Focus,before=Body;
                game.BeginPointer(pa);Assert.IsTrue(slime.Pulling,"a pull can start while the camera is easing: "+State());
                int frames=Mathf.Max(1,16/ticksPerFrame),perFrame=16/frames;float drift=0;
                for(int k=1;k<=frames;k++)
                {
                    for(int t=0;t<perFrame;t++)Tick();game.MovePointer(Vector2.Lerp(pa,pb,k/(float)frames));yield return null;
                    drift=Mathf.Max(drift,(rig.Focus-focus).magnitude);
                }
                log.AppendLine($"hold: {frames} frames, camera drift {drift:E1} m, body moved {(Body-before).magnitude*1000:F1} mm");
                game.EndPointer(pb);for(int k=0;k<2;k++)Tick();
                Assert.Less(drift,1e-5f,"the camera holds still for the whole pull, even when the press came while it was easing");
                Assert.AreEqual(launches+1,slime.Launches,$"the launch is taken (anchored={slime.Anchored}, cancel={slime.LastCancel}): {State()}");
                var v=slime.History[slime.History.Count-1].Velocity;float angle=Mathf.Atan2(v.y,v.x)*Mathf.Rad2Deg;
                log.AppendLine($"launch {slime.History[slime.History.Count-1]} direction {angle:F1}° (asked {S4LineA[1].x}°)");
                Assert.AreEqual(S4LineA[1].x,angle,1.5f,"the direction follows the drag through the camera as the player saw it");
                // and the follow resumes once the pull is over
                Vector3 at=rig.Focus;float moved=0;
                for(int k=0;k<fps;k++){for(int t=0;t<ticksPerFrame;t++)Tick();yield return null;moved=Mathf.Max(moved,(rig.Focus-at).magnitude);}
                log.AppendLine($"after the release the camera moved {moved:F3} m within 1 s");
                Assert.Greater(moved,.01f,"the camera follows the body again after the pull");
                File.WriteAllText($"{Out}/follow-pull-easing-{fps}.txt",log.ToString());
            }
            finally{Time.captureFramerate=0;ticksPerFrame=2;}
        }
        [UnityTest,Timeout(900000)] public IEnumerator SlimeFollowPullWhileEasing60(){yield return PullWhileEasing(60);}
        [UnityTest,Timeout(900000)] public IEnumerator SlimeFollowPullWhileEasing30(){yield return PullWhileEasing(30);}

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

        // ---- S5 · Hành lang khe (search-coghe.slime.s5.txt) ----------------------------------------------------------------
        /// <summary>Slit 1 (a soft low throw), the 24 cm tunnel (a firm flat throw), up onto the step, slit 3 straight into
        /// the exit aiming 10° down. The original search had −5° winning at every power 30–100 %, but −5°/50 % came back off
        /// slit 3 in 5 of 33 recorded runs; SlimeProbeS5LastShot (03/12/2026, wins per 15): −15° 14, −10° 15, −5° 13, 0° 11,
        /// +5° 2. −10° is the middle of the band. The room is unchanged.</summary>
        public static readonly Vector2[] S5Squeeze={new Vector2(10,.4f),new Vector2(0,.7f),new Vector2(60,.8f),new Vector2(-10,.5f)};
        /// <summary>The solve, plus the squeeze itself: the body is visibly flatter inside each slit than at rest.</summary>
        private IEnumerator SolveS5(int fps,bool retry)
        {
            float flat=9;perTick=()=>{var c=Body;bool inSlit=c.x>-.56f&&c.x<-.50f||c.x>-.11f&&c.x<.15f||c.x>.59f&&c.x<.65f;if(inSlit&&!game.Owner.Completed)flat=Mathf.Min(flat,BodyHeight());};
            try{if(retry)yield return SolveAfterRetry("S5","squeeze",S5Squeeze,fps);else yield return SolveAt("S5","squeeze",S5Squeeze,fps);}finally{perTick=null;}
            File.AppendAllText($"{Out}/s5-squeeze.txt",$"{DateTime.UtcNow:HH:mm} {fps}fps retry={retry}: lowest body height inside a slit {flat*100:F1} cm\n");
            Assert.Less(flat,.045f,$"the body squeezed (lowest height in a slit {flat*100:F1} cm; 6.8 cm at rest)");
        }
        [UnityTest,Timeout(900000)] public IEnumerator SlimeS5Squeeze60(){yield return SolveS5(60,false);}
        [UnityTest,Timeout(900000)] public IEnumerator SlimeS5Squeeze30(){yield return SolveS5(30,false);}
        [UnityTest,Timeout(900000)] public IEnumerator SlimeS5SqueezeAfterRetry60(){yield return SolveS5(60,true);}
        [UnityTest,Timeout(900000)] public IEnumerator SlimeS5SqueezeAfterRetry30(){yield return SolveS5(30,true);}
        [UnityTest,Timeout(1800000)] public IEnumerator SlimeWanderS5(){yield return Wander("S5",55,40);}

        // ---- S6 · Phòng nảy (search-coghe.slime.s6.txt) -----------------------------------------------------------------
        /// <summary>One throw from the ledge: off the green post and back into the pocket under the ledge.</summary>
        public static readonly Vector2[] S6SingleBank={new Vector2(20,.3f)};
        /// <summary>One throw, two green bands (the left wall band or the ceiling, then the post).</summary>
        public static readonly Vector2[] S6DoubleBank={new Vector2(137,.85f)};
        private IEnumerator SolveS6(Vector2[] shots,int bounces,int fps,bool retry)
        {
            if(retry)yield return SolveAfterRetry("S6",$"bank x{bounces}",shots,fps);else yield return SolveAt("S6",$"bank x{bounces}",shots,fps);
            Assert.GreaterOrEqual(slime.Bounces,bounces,$"the win used {bounces} bounce(s): {State()}");
        }
        [UnityTest,Timeout(900000)] public IEnumerator SlimeS6SingleBank60(){yield return SolveS6(S6SingleBank,1,60,false);}
        [UnityTest,Timeout(900000)] public IEnumerator SlimeS6SingleBank30(){yield return SolveS6(S6SingleBank,1,30,false);}
        [UnityTest,Timeout(900000)] public IEnumerator SlimeS6SingleBankAfterRetry60(){yield return SolveS6(S6SingleBank,1,60,true);}
        [UnityTest,Timeout(900000)] public IEnumerator SlimeS6SingleBankAfterRetry30(){yield return SolveS6(S6SingleBank,1,30,true);}
        [UnityTest,Timeout(900000)] public IEnumerator SlimeS6DoubleBank60(){yield return SolveS6(S6DoubleBank,2,60,false);}
        [UnityTest,Timeout(900000)] public IEnumerator SlimeS6DoubleBank30(){yield return SolveS6(S6DoubleBank,2,30,false);}
        [UnityTest,Timeout(900000)] public IEnumerator SlimeS6DoubleBankAfterRetry60(){yield return SolveS6(S6DoubleBank,2,60,true);}
        [UnityTest,Timeout(900000)] public IEnumerator SlimeS6DoubleBankAfterRetry30(){yield return SolveS6(S6DoubleBank,2,30,true);}
        [UnityTest,Timeout(1800000)] public IEnumerator SlimeWanderS6(){yield return Wander("S6",66,40);}

        // ---- S7 · Tháp quạt (search-coghe.slime.s7.txt) ------------------------------------------------------------------
        /// <summary>Into shaft A, ram crate 1 (shaft B on), up shaft B, ram crate 2 (shaft C on), up shaft C, exit.</summary>
        public static readonly Vector2[] S7Chain={new Vector2(135,.5f),new Vector2(0,.5f),new Vector2(90,.2f),new Vector2(180,.2f),new Vector2(90,.2f),new Vector2(-10,.2f)};
        private IEnumerator SolveS7(int fps,bool retry)
        {
            if(retry)yield return SolveAfterRetry("S7","three shafts",S7Chain,fps);else yield return SolveAt("S7","three shafts",S7Chain,fps);
            var fans=game.Owner.Apparatus.GetComponentsInChildren<COgheSlimeFan>();Assert.AreEqual(3,fans.Length);
            foreach(var f in fans)Assert.IsTrue(f.Running,$"{f.name} runs at the end (both crates on their pads)");
            Assert.Greater(fans.Sum(f=>f.Carried),1.5f,"the wind carried the body up the tower");
        }
        [UnityTest,Timeout(900000)] public IEnumerator SlimeS7Chain60(){yield return SolveS7(60,false);}
        [UnityTest,Timeout(900000)] public IEnumerator SlimeS7Chain30(){yield return SolveS7(30,false);}
        [UnityTest,Timeout(900000)] public IEnumerator SlimeS7ChainAfterRetry60(){yield return SolveS7(60,true);}
        [UnityTest,Timeout(900000)] public IEnumerator SlimeS7ChainAfterRetry30(){yield return SolveS7(30,true);}
        /// <summary>No climbing without wind: from ledge 1 with shaft B off, the strongest launches never reach ledge 2's
        /// height; shaft B and C are off until their crates are rammed; THỬ LẠI switches them off again.</summary>
        [UnityTest,Timeout(900000)] public IEnumerator SlimeS7NeedsTheWind()
        {
            yield return Load("S7");var fans=game.Owner.Apparatus.GetComponentsInChildren<COgheSlimeFan>();var log=new StringBuilder();
            Assert.IsTrue(fans[0].Running&&!fans[1].Running&&!fans[2].Running,"only shaft A runs at the start");
            // throws that cannot land on crate 1 (an 80° throw drifted onto it, rammed it and switched shaft B on: r11)
            foreach(var v in new[]{new Vector2(90,1f),new Vector2(95,.9f),new Vector2(100,1f),new Vector2(110,1f)})
            {
                game.ResetLevel();yield return Ticks(.6f);maxY=float.MinValue;yield return Shoot(new Shot(S7Chain[0].x,S7Chain[0].y));
                Assert.Greater(Body.y,.37f,"on ledge 1: "+State());
                // the height that counts is reached while shaft B is off: a throw that falls back onto ledge 1 may push
                // crate 1 onto its pad and start shaft B (legal play; full PlayMode at 4bf7c3e0 saw it), which then lifts it
                float noWind=float.MinValue;perTick=()=>{if(!fans[1].Running)noWind=Mathf.Max(noWind,Body.y);};
                try{yield return Shoot(new Shot(v.x,v.y));}finally{perTick=null;}
                log.AppendLine($"ledge 1, shaft B off, {v}: highest while B off {noWind:F3}, B now {(fans[1].Running?"on (crate pushed on landing)":"off")} -> {State()}");
                Assert.Less(noWind,1.0f+.045f,"no launch reaches ledge 2 without wind");
            }
            yield return Shoot(new Shot(S7Chain[1].x,S7Chain[1].y));Assert.IsTrue(fans[1].Running||game.Owner.Lost,"the ram starts shaft B");
            game.ResetLevel();yield return Ticks(.6f);Assert.IsFalse(fans[1].Running||fans[2].Running,"THỬ LẠI stops shafts B and C");
            File.WriteAllText($"{Out}/s7-needs-wind.txt",log.ToString());
        }
        [UnityTest,Timeout(1800000)] public IEnumerator SlimeWanderS7(){yield return Wander("S7",77,40);}

        // ---- S8 · Phòng máy (search-coghe.slime.s8.txt) ------------------------------------------------------------------
        /// <summary>Lower way: ram the crate (laser off), hop over it, squeeze through the slit, exit.</summary>
        public static readonly Vector2[] S8Lower={new Vector2(5,.5f),new Vector2(65,.5f),new Vector2(5,.4f),new Vector2(20,.2f)};
        /// <summary>Upper way: floor → L1, bank off the green face onto L2, the gallery, over the chamber wall, exit.</summary>
        public static readonly Vector2[] S8Upper={new Vector2(100,.9f),new Vector2(50,1f),new Vector2(70,.95f),new Vector2(10,.7f),new Vector2(60,.7f),new Vector2(0,.2f)};
        private IEnumerator SolveS8(bool upper,int fps,bool retry)
        {
            var shots=upper?S8Upper:S8Lower;string label=upper?"upper (stick + bounce)":"lower (laser + slit)";
            if(retry)yield return SolveAfterRetry("S8",label,shots,fps);else yield return SolveAt("S8",label,shots,fps);
            var laser=game.Owner.Apparatus.GetComponentInChildren<COgheSlimeLaser>();
            if(upper){Assert.IsTrue(laser.On,"the upper way leaves the laser on");Assert.GreaterOrEqual(slime.Bounces,1,"the upper way banks off the green face");Assert.Greater(maxY,.84f,"it went over the gallery");}
            else{Assert.IsFalse(laser.On,"the lower way switched the laser off");Assert.Less(maxY,.10f,"it stayed low (never on the gallery)");}
        }
        [UnityTest,Timeout(900000)] public IEnumerator SlimeS8Lower60(){yield return SolveS8(false,60,false);}
        [UnityTest,Timeout(900000)] public IEnumerator SlimeS8Lower30(){yield return SolveS8(false,30,false);}
        [UnityTest,Timeout(900000)] public IEnumerator SlimeS8LowerAfterRetry60(){yield return SolveS8(false,60,true);}
        [UnityTest,Timeout(900000)] public IEnumerator SlimeS8LowerAfterRetry30(){yield return SolveS8(false,30,true);}
        [UnityTest,Timeout(900000)] public IEnumerator SlimeS8Upper60(){yield return SolveS8(true,60,false);}
        [UnityTest,Timeout(900000)] public IEnumerator SlimeS8Upper30(){yield return SolveS8(true,30,false);}
        [UnityTest,Timeout(900000)] public IEnumerator SlimeS8UpperAfterRetry60(){yield return SolveS8(true,60,true);}
        [UnityTest,Timeout(900000)] public IEnumerator SlimeS8UpperAfterRetry30(){yield return SolveS8(true,30,true);}
        /// <summary>No shortcut: 60 random launches; every win took one of the two chains (the laser off, or a bounce and the
        /// gallery's height); 0 stuck, 0 out of the box (the laser may fail a launch: Retry).</summary>
        [UnityTest,Timeout(3600000)] public IEnumerator SlimeWanderS8()
        {
            var laser=default(COgheSlimeLaser);
            yield return Wander("S8",88,60,()=>{laser=laser??game.Owner.Apparatus.GetComponentInChildren<COgheSlimeLaser>();return !laser.On||slime.Bounces>=1&&maxY>.84f?null:$"laser on, bounces {slime.Bounces}, highest {maxY:F2}";});
        }

        // ---- S5–S8 searches (Explicit) ----------------------------------------------------------------------------------
        [UnityTest,Explicit,Timeout(7200000)] public IEnumerator SlimeSearchS5()
        {
            yield return Load("S5");ticksPerFrame=16;var report=new StringBuilder();var a=new List<Shot>();
            // every power through slit 1 (the "does power matter?" table), then the chain
            yield return Chain("S5",a,report,"0 spawn -> through slit 1",Range(-5,15,5).ToArray(),Range(.1f,1f,.1f).ToArray(),o=>!o.Lost&&o.Body.x>-.46f);
            yield return Chain("S5",a,report,"1 -> through the low tunnel",Range(-5,15,5).ToArray(),Range(.1f,1f,.1f).ToArray(),o=>!o.Lost&&o.Body.x>.19f);
            yield return Chain("S5",a,report,"2 -> onto the step",Range(20,70,10).ToArray(),Range(.2f,1f,.1f).ToArray(),o=>!o.Lost&&o.Body.x>.43f&&o.Body.y>-.17f&&o.Body.x<.58f);
            yield return Chain("S5",a,report,"3 -> through slit 3",Range(-5,15,5).ToArray(),Range(.1f,1f,.1f).ToArray(),o=>o.Won||!o.Lost&&o.Body.x>.69f);
            if(!report.ToString().Contains("won=True")||a.Count<5)yield return Chain("S5",a,report,"4 -> exit",Range(-10,30,10).ToArray(),Range(.1f,1f,.1f).ToArray(),o=>o.Won);
            report.AppendLine($"CHAIN: {string.Join(", ",a)}");File.WriteAllText($"{Out}/search-coghe.slime.s5.txt",report.ToString());
        }
        [UnityTest,Explicit,Timeout(7200000)] public IEnumerator SlimeSearchS6()
        {
            yield return Load("S6");ticksPerFrame=16;var report=new StringBuilder();
            var wins=new List<Outcome>();yield return Stage("one throw from the ledge (any)",new Shot[0],Range(-80,85,5).ToArray(),Range(.2f,1f,.1f).ToArray(),o=>o.Won,wins,report);
            var byBounce=wins.GroupBy(o=>Mathf.Min(o.Bounces,3)).OrderBy(g=>g.Key);
            foreach(var g in byBounce)report.AppendLine($"  wins with {g.Key}{(g.Key==3?"+":"")} bounces: {g.Count()} [{string.Join(" ",g.Select(o=>o.Shot))}]");
            report.AppendLine($"  best single bank: {wins.FirstOrDefault(o=>o.Bounces==1)}");report.AppendLine($"  best double bank: {wins.FirstOrDefault(o=>o.Bounces>=2)}");report.AppendLine($"  best direct (0 bounces): {wins.FirstOrDefault(o=>o.Bounces==0)}");
            var fine=new List<Outcome>();yield return Stage("double bank, fine grid (left wall band or ceiling)",new Shot[0],Range(95,140,3).ToArray().Concat(Range(55,75,2)).ToArray(),Range(.6f,1f,.05f).ToArray(),o=>o.Won&&o.Bounces>=2,fine,report);
            report.AppendLine($"  best fine double bank: {fine.FirstOrDefault()}");
            // the correction: a throw that lands on the floor, then a flat shot into the pocket
            var floor=new List<Outcome>();yield return Stage("to the floor",new Shot[0],Range(-60,0,10).ToArray(),Range(.1f,.6f,.1f).ToArray(),o=>!o.Lost&&!o.Won&&o.Body.y<-.2f&&o.Body.x>-.34f&&o.Body.x<0,floor,report);
            if(floor.Count>0){var roll=new List<Outcome>();yield return Stage("floor -> pocket",new[]{floor[0].Shot},Range(170,200,5).ToArray(),Range(.1f,.8f,.1f).ToArray(),o=>o.Won,roll,report);}
            File.WriteAllText($"{Out}/search-coghe.slime.s6.txt",report.ToString());
        }
        [UnityTest,Explicit,Timeout(7200000)] public IEnumerator SlimeSearchS7()
        {
            yield return Load("S7");ticksPerFrame=16;var report=new StringBuilder();var a=new List<Shot>();
            yield return Chain("S7",a,report,"0 floor -> shaft A -> ledge 1",Range(110,180,5).ToArray(),Range(.2f,1f,.1f).ToArray(),o=>!o.Lost&&o.Body.y>.40f&&o.Body.y<.50f&&o.Body.x>-.03f);
            if(a.Count==0){report.AppendLine("STOP: shaft A lifts nothing");File.WriteAllText($"{Out}/search-coghe.slime.s7.txt",report.ToString());yield break;}
            yield return Chain("S7",a,report,"1 ram crate 1 (shaft B on)",Range(-10,15,5).ToArray(),Range(.1f,.7f,.1f).ToArray(),o=>!o.Lost&&o.Pad(0)&&o.Body.y>.40f);
            yield return Chain("S7",a,report,"2 shaft B -> ledge 2",Range(75,110,5).ToArray(),Range(.1f,.8f,.1f).ToArray(),o=>!o.Lost&&o.Body.y>1.0f&&o.Body.y<1.12f&&o.Body.x<-.02f);
            if(a.Count<3){report.AppendLine("STOP: shaft B");File.WriteAllText($"{Out}/search-coghe.slime.s7.txt",report.ToString());yield break;}
            yield return Chain("S7",a,report,"3 ram crate 2 (shaft C on)",Range(165,190,5).ToArray(),Range(.1f,.7f,.1f).ToArray(),o=>!o.Lost&&o.Pad(1)&&o.Body.y>1.0f);
            yield return Chain("S7",a,report,"4 shaft C -> ledge 3",Range(75,110,5).ToArray(),Range(.1f,.8f,.1f).ToArray(),o=>o.Won||!o.Lost&&o.Body.y>1.6f&&o.Body.x>.0f);
            if(a.Count==5)yield return Chain("S7",a,report,"5 -> exit",Range(-10,40,10).ToArray(),Range(.1f,1f,.1f).ToArray(),o=>o.Won);
            report.AppendLine($"CHAIN: {string.Join(", ",a)}");
            // without wind: the best launches from ledge 1 and ledge 2 do not reach the next ledge
            var noWind=new List<Outcome>();yield return Stage("ledge 1 straight up, shaft B off",new[]{a[0]},Range(60,120,10).ToArray(),F(.8f,1f),o=>o.Body.y>.9f,noWind,report);
            File.WriteAllText($"{Out}/search-coghe.slime.s7.txt",report.ToString());
        }
        public static bool SkipS8Low=true;
        [UnityTest,Explicit,Timeout(7200000)] public IEnumerator SlimeSearchS8()
        {
            yield return Load("S8");ticksPerFrame=16;var report=new StringBuilder();
            var low=new List<Shot>();if(SkipS8Low){report.AppendLine("LOW skipped (proven in an earlier run)");goto Up;}
            yield return Chain("S8",low,report,"LOW 0 ram the crate",Range(-10,20,5).ToArray(),Range(.2f,1f,.1f).ToArray(),o=>!o.Lost&&o.Pad(0));
            // the rammed crate is latched on its pad: hop over it (the laser is off), then flat through the slit
            yield return Chain("S8",low,report,"LOW 1 over the crate",Range(25,75,10).ToArray(),Range(.2f,1f,.1f).ToArray(),o=>!o.Lost&&o.Body.x>.0f&&o.Body.y<-.2f);
            yield return Chain("S8",low,report,"LOW 2 through the slit",Range(-5,15,5).ToArray(),Range(.2f,1f,.1f).ToArray(),o=>o.Won||!o.Lost&&o.Body.x>.43f);
            if(low.Count==3)yield return Chain("S8",low,report,"LOW 3 -> exit",Range(-10,30,10).ToArray(),Range(.1f,1f,.1f).ToArray(),o=>o.Won);
            report.AppendLine($"LOW: {string.Join(", ",low)}");
            Up:
            var up=new List<Shot>();
            yield return Chain("S8",up,report,"UP 0 floor -> L1",Range(95,150,5).ToArray(),Range(.3f,1f,.1f).ToArray(),o=>!o.Lost&&o.Body.x<-.74f&&o.Body.y>.08f&&o.Body.y<.32f);
            yield return Chain("S8",up,report,"UP 1 L1 -bank-> L2",Range(30,85,5).ToArray(),Range(.4f,1f,.05f).ToArray(),o=>!o.Lost&&o.Body.x<-.74f&&o.Body.y>.33f&&o.Body.y<.66f&&o.Bounces>=1);
            yield return Chain("S8",up,report,"UP 2 L2 -> gallery",Range(40,85,5).ToArray(),Range(.6f,1f,.05f).ToArray(),o=>!o.Lost&&o.Body.y>.86f&&o.Body.x>-.44f);
            yield return Chain("S8",up,report,"UP 3a along the gallery (right half)",Range(0,40,10).ToArray(),Range(.2f,.8f,.1f).ToArray(),o=>!o.Lost&&o.Body.y>.86f&&o.Body.x>.05f&&o.Body.x<.36f);
            yield return Chain("S8",up,report,"UP 3 gallery -> over the chamber wall",Range(10,80,10).ToArray(),Range(.2f,1f,.1f).ToArray(),o=>o.Won||!o.Lost&&o.Body.x>.42f);
            if(up.Count==5)yield return Chain("S8",up,report,"UP 4 -> exit",Range(-10,40,10).ToArray(),Range(.1f,1f,.1f).ToArray(),o=>o.Won);
            report.AppendLine($"UP: {string.Join(", ",up)}");
            // shortcuts: L1 straight up the wall (no bank) and L1 straight onto the gallery
            var floorL2=new List<Outcome>();yield return Stage("SHORTCUT? floor straight onto L2 (no bounce)",new Shot[0],Range(92,130,2).ToArray(),Range(.8f,1f,.1f).ToArray(),o=>!o.Lost&&o.Body.x<-.74f&&o.Body.y>.33f&&o.Bounces==0,floorL2,report);
            var run=new List<Outcome>();if(up.Count>0)yield return Stage("SHORTCUT? L1 up the wall / onto the gallery",new[]{up[0]},Range(60,100,4).ToArray(),Range(.6f,1f,.1f).ToArray(),o=>!o.Lost&&(o.Body.x<-.74f&&o.Body.y>.33f&&o.Bounces==0||o.Body.y>.84f),run,report);
            File.WriteAllText($"{Out}/search-coghe.slime.s8.txt",report.ToString());
        }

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
