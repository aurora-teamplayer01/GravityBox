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
    /// <summary>Slime campaign rooms of lane B (S11, S12, S13, S14, S16, S18; plan PLANS/SLIME_S9_S20_PLAN.md, dossiers
    /// Docs/LevelDesign/COghe/SlimeTrial/S11.md …). Same harness and pointer path as S1–S8; launch constants come from the
    /// Explicit searches at the bottom (Artifacts/SlimeTrial/search-coghe.slime.s1x.txt).</summary>
    public sealed partial class COgheSlimeTrialTests
    {
        /// <summary>Lane B's rooms, in play order.</summary>
        public static readonly string[] RoomsB={"S11","S12","S13","S14","S16","S18"};
        /// <summary>Lane B rooms that are built for real (not the stub shell) at this commit: the layout test covers these.</summary>
        public static readonly string[] RoomsBuiltB={"S11","S12","S13","S14","S16","S18"};
        private float Carried()=>game.Owner.Apparatus.GetComponentsInChildren<COgheSlimeFan>().Sum(f=>f.Carried);

        // ---- S11 · Hành lang gió -----------------------------------------------------------------------------------------
        [UnityTest,Explicit,Timeout(7200000)] public IEnumerator SlimeSearchS11()
        {
            yield return Load("S11");ticksPerFrame=16;var report=new StringBuilder();var a=new List<Shot>();
            yield return Chain("S11",a,report,"0 start -> wind -> perch",Range(20,90,5).ToArray(),Range(.3f,1f,.1f).ToArray(),o=>o.Won||!o.Lost&&o.Body.x>.62f&&o.Body.y<0);
            if(a.Count==1&&!report.ToString().Contains("won=True"))yield return Chain("S11",a,report,"1 perch -> exit",Range(10,80,10).ToArray(),Range(.2f,1f,.1f).ToArray(),o=>o.Won);
            report.AppendLine($"CHAIN: {string.Join(", ",a)}");
            // the miss: a flat throw into the divider slides back down its slick face
            var flat=new List<Outcome>();yield return Stage("to the divider's foot (left)",new Shot[0],Range(-5,30,5).ToArray(),Range(.2f,1f,.1f).ToArray(),o=>!o.Lost&&o.Body.x>-.15f&&o.Body.x<0&&o.Body.y<-.2f,flat,report);
            // no shortcut: from the start and from the divider's foot, nothing crosses the divider without the wind
            var bare=new List<Outcome>();yield return Stage("SHORTCUT? start -> over the divider without wind",new Shot[0],Range(20,85,5).ToArray(),Range(.3f,1f,.1f).ToArray(),o=>!o.Lost&&o.Body.x>.02f&&o.Carried<.05f,bare,report);
            if(flat.Count>0){var foot=new List<Outcome>();yield return Stage("SHORTCUT? divider foot -> over without wind",new[]{flat[0].Shot},Range(45,135,5).ToArray(),Range(.3f,1f,.1f).ToArray(),o=>!o.Lost&&o.Body.x>.02f&&o.Carried<.05f,foot,report);}
            File.WriteAllText($"{Out}/search-coghe.slime.s11.txt",report.ToString());
        }

        // ---- shared: portrait layout for the campaign rooms (S1–S8's LayoutCheck expects the 8-room picker) --------------
        /// <summary>The campaign rooms' layout at w×h: the follow frame stays inside the room, the HUD never covers the slime,
        /// the room fills the width, the zoom equals S1's (measured first), the LỐI RA arrow shows exactly while the exit is off
        /// the frame, the stepper picker (◀ room ▶) lies outside the pull area and shows this room.</summary>
        private IEnumerator LayoutCheckCampaign(string key,int w,int h,float s1Ortho)
        {
            yield return Load(key,w,h);var l=COgheSlimeControl.Layout(new Rect(0,0,w,h));
            var min=slime.RoomMin;var max=slime.RoomMax;var r=Rect.MinMaxRect(float.MaxValue,float.MaxValue,float.MinValue,float.MinValue);
            for(int i=0;i<8;i++){var c=new Vector3((i&1)==0?min.x:max.x,(i&2)==0?min.y:max.y,(i&4)==0?min.z:max.z);var p=S(game.Root.TransformPoint(c));r=Rect.MinMaxRect(Mathf.Min(r.xMin,p.x),Mathf.Min(r.yMin,p.y),Mathf.Max(r.xMax,p.x),Mathf.Max(r.yMax,p.y));}
            string info=$"{key} {w}x{h}: room {r} play {l.Play} retry {l.Retry} pause {l.Pause} title {l.Title} goal {l.Goal}";
            Vector2 body=S(slime.Centre());
            Assert.IsTrue(slime.Follow,"campaign rooms follow the body: "+info);AssertFrameInsideRoom("layout "+info);
            foreach(var ui in new[]{l.Retry,l.Pause,l.Title,l.Goal})Assert.IsFalse(ui.Contains(body),"UI does not cover the slime: "+info);
            Assert.Greater(Mathf.Min(r.xMax,w)-Mathf.Max(r.xMin,0),w*.75f,"the room uses the screen width: "+info);
            float size=game.Owner.View.orthographicSize;Assert.AreEqual(s1Ortho,size,.002f,"same zoom as S1: "+info);
            slime.PlaceHud(new Rect(0,0,w,h),w,h);bool exitOn=l.Frame.Contains(S(game.Owner.Outlet.position));
            Assert.AreEqual(!exitOn,slime.ExitArrowShown,"the LỐI RA arrow shows exactly while the exit is off the frame: "+info);
            Assert.IsTrue(l.Play.Contains(body),"slime inside the pull area: "+info);Assert.IsFalse(l.Retry.Overlaps(l.Pause),"buttons apart");
            Assert.AreEqual(3,slime.PickerButtons,"stepper picker");var area=new Rect(0,0,w,h);
            for(int i=0;i<3;i++)
            {
                var b=l.Room(i,3);string at=$" picker button {i} '{slime.PickerLabel(i)}' {b}: "+info;
                Assert.IsTrue(area.Contains(b.min)&&area.Contains(b.max),"picker on screen"+at);Assert.IsFalse(b.Overlaps(l.Play),"picker outside the pull area"+at);
                Assert.IsFalse(b.Overlaps(l.Retry)||b.Overlaps(l.Pause),"picker apart from THỬ LẠI/DỪNG"+at);Assert.IsFalse(slime.AllowsPointer(b.center),"a press on the picker never starts a pull"+at);
            }
            Assert.AreEqual(key,slime.PickerLabel(1),"the stepper shows the current room");
            File.AppendAllText($"{Out}/layout-campaign.txt",$"{info} ortho {size:F4} exitArrow {slime.ExitArrowShown} rooms {slime.RoomCount}\n");
            Directory.CreateDirectory(Out+"/layout");Frame($"{Out}/layout/{key}-{w}x{h}.png");
        }
        private IEnumerator LayoutsB(int w,int h)
        {
            yield return Load("S1",w,h);float s1=game.Owner.View.orthographicSize;
            foreach(var k in RoomsB)if(Application.CanStreamedLevelBeLoaded("COgheSlime"+k)&&BuiltB(k))yield return LayoutCheckCampaign(k,w,h,s1);
        }
        /// <summary>Rooms of lane B that are real (not the stub shell) at this commit.</summary>
        public static bool BuiltB(string key)=>Array.IndexOf(RoomsBuiltB,key)>=0;
        [UnityTest,Timeout(900000)] public IEnumerator SlimeLayoutB720x1280(){yield return LayoutsB(720,1280);}
        [UnityTest,Timeout(900000)] public IEnumerator SlimeLayoutB720x1612(){yield return LayoutsB(720,1612);}

        // ---- S11 · Hành lang gió (search-coghe.slime.s11.txt, v3) --------------------------------------------------------
        /// <summary>Up into the wind (it carries the body over the divider and drops it on the perch), then up into the exit.</summary>
        public static readonly Vector2[] S11Wind={new Vector2(70,.9f),new Vector2(70,.7f)};
        private IEnumerator SolveS11(int fps,bool retry)
        {
            if(retry)yield return SolveAfterRetry("S11","wind",S11Wind,fps);else yield return SolveAt("S11","wind",S11Wind,fps);
            Assert.Greater(Carried(),.5f,"the wind carried the body across: "+State());
        }
        [UnityTest,Timeout(900000)] public IEnumerator SlimeS11Wind60(){yield return SolveS11(60,false);}
        [UnityTest,Timeout(900000)] public IEnumerator SlimeS11Wind30(){yield return SolveS11(30,false);}
        [UnityTest,Timeout(900000)] public IEnumerator SlimeS11WindAfterRetry60(){yield return SolveS11(60,true);}
        [UnityTest,Timeout(900000)] public IEnumerator SlimeS11WindAfterRetry30(){yield return SolveS11(30,true);}
        /// <summary>A miss is a correction: a strong flat throw hits the divider's slick face and slides to its foot (no wind,
        /// still on the start side, anchored); from there a throw up into the wind crosses.</summary>
        [UnityTest,Timeout(900000)] public IEnumerator SlimeS11FlatThrowSlidesBack()
        {
            yield return Load("S11");yield return Shoot(new Shot(10,.9f));yield return Settle(6);
            Assert.IsFalse(game.Owner.Lost,"not a failure");Assert.IsTrue(slime.Anchored,"anchored at the divider's foot: "+State());
            Assert.Less(Body.x,0,"still left of the divider: "+State());Assert.Less(Body.y,-.2f,"on the floor: "+State());Assert.Less(Carried(),.05f,"no wind touched it");
            yield return Shoot(new Shot(90,.9f));yield return Settle(6);
            Assert.Greater(Body.x,.02f,"from the foot, straight up into the wind: carried over: "+State());Assert.Greater(Carried(),.3f);
        }
        [UnityTest,Timeout(1800000)] public IEnumerator SlimeWanderS11(){yield return Wander("S11",111,40);}
        [UnityTest,Explicit,Timeout(1800000)] public IEnumerator SlimeClipS11()
        {
            yield return StartClip("S11","S11");
            Caption("Hành lang 200 cm. Vách trơn giữa, gió thổi sang phải phía trên");yield return Ticks(1.2f);
            Caption("Ném mạnh, ngang: đập vách trơn, trượt xuống");yield return ClipLaunch(new Vector2(10,.9f));
            Caption("Từ chân vách: bật thẳng lên vào gió");yield return ClipLaunch(new Vector2(90,.9f),2.2f);
            Caption("Gió giữ độ cao, chở sang phải, thả xuống bệ");yield return Ticks(.6f);
            Caption("Bật lên lỗ thoát");yield return ClipLaunch(S11Wind[1]);
            yield return Ticks(1.2f);Assert.IsTrue(game.Owner.Completed,"S11 clip ends with the win");
            Caption($"Thoát. {slime.Launches} cú, gió chở {Carried():F1} s.");yield return Ticks(1.0f);
            EndClip("S11 · Hành lang gió: gió ngang chở slime đang bay");
        }

        // ---- S12 · Giếng xuống -------------------------------------------------------------------------------------------
        private static bool InS12Channel(Outcome o)=>o.Won||!o.Lost&&o.Body.x>.12f&&o.Body.y<.43f;
        [UnityTest,Explicit,Timeout(7200000)] public IEnumerator SlimeSearchS12()
        {
            yield return Load("S12");ticksPerFrame=16;var report=new StringBuilder();
            // line A: ledge -> L (left wall) -> into the mouth under the ledge -> exit
            var a=new List<Shot>();
            yield return Chain("S12",a,report,"A0 ledge -> L",Range(120,240,5).ToArray(),Range(.1f,1f,.1f).ToArray(),o=>!o.Lost&&!o.Won&&o.Body.x<-.2f&&o.Body.y>.45f&&o.Body.y<.75f);
            if(a.Count==1)yield return Chain("S12",a,report,"A1 L -> into the mouth",Range(-60,15,5).ToArray(),Range(.1f,1f,.1f).ToArray(),InS12Channel);
            if(a.Count==2)yield return Chain("S12",a,report,"A2 channel -> exit",Range(-30,30,10).ToArray(),Range(.05f,.65f,.1f).ToArray(),o=>o.Won);
            report.AppendLine($"LINE A: {string.Join(", ",a)}");
            // every single throw from the ledge: where does it go (bank, direct, miss)?
            var one=new List<Outcome>();yield return Stage("ONE throw from the ledge into the channel (any)",new Shot[0],Range(-85,265,5).ToArray(),Range(.2f,1f,.1f).ToArray(),InS12Channel,one,report);
            foreach(var g in one.GroupBy(o=>Mathf.Min(o.Bounces,2)).OrderBy(g=>g.Key))report.AppendLine($"  into the channel with {g.Key}{(g.Key==2?"+":"")} bounces: {g.Count()} [{string.Join(" ",g.Select(o=>o.Shot))}]");
            report.AppendLine($"  best bank (>=1 bounce): {one.FirstOrDefault(o=>o.Bounces>=1)}");
            // the correction: ledge -> the wide part's floor -> L0 (low bare patch, left wall) -> into the mouth (or up to L)
            var f=new List<Shot>();
            yield return Chain("S12",f,report,"C0 ledge -> floor (left part)",Range(180,270,10).ToArray(),Range(.05f,.45f,.1f).ToArray(),o=>!o.Lost&&o.Body.y<-.2f&&o.Body.x<.08f);
            if(f.Count==1)yield return Chain("S12",f,report,"C1 floor -> L0",Range(95,175,5).ToArray(),Range(.2f,1f,.1f).ToArray(),o=>!o.Lost&&o.Body.x<-.2f&&o.Body.y>.03f&&o.Body.y<.30f);
            if(f.Count==2)yield return Chain("S12",f,report,"C2 L0 -> into the mouth",Range(0,80,5).ToArray(),Range(.3f,1f,.1f).ToArray(),InS12Channel);
            if(f.Count>=2){var up=new List<Outcome>();yield return Stage("C2' L0 -> L (up the wall)",new[]{f[0],f[1]},Range(80,100,2).ToArray(),Range(.5f,1f,.1f).ToArray(),o=>!o.Lost&&o.Body.x<-.2f&&o.Body.y>.48f&&o.Body.y<.75f,up,report);}
            report.AppendLine($"CORRECTION: {string.Join(", ",f)}");
            if(f.Count>0){var bad=new List<Outcome>();yield return Stage("SHORTCUT? floor -> channel in one throw",new[]{f[0]},Range(20,100,5).ToArray(),Range(.5f,1f,.1f).ToArray(),InS12Channel,bad,report);}
            File.WriteAllText($"{Out}/search-coghe.slime.s12.txt",report.ToString());
        }

        // ---- S13 · Nảy rồi chui ------------------------------------------------------------------------------------------
        [UnityTest,Explicit,Timeout(7200000)] public IEnumerator SlimeSearchS13()
        {
            yield return Load("S13");ticksPerFrame=16;var report=new StringBuilder();
            var one=new List<Outcome>();yield return Stage("ONE throw from the shelf (any)",new Shot[0],Range(-85,265,5).ToArray(),Range(.2f,1f,.1f).ToArray(),o=>o.Won,one,report);
            foreach(var g in one.GroupBy(o=>Mathf.Min(o.Bounces,3)).OrderBy(g=>g.Key))report.AppendLine($"  wins with {g.Key}{(g.Key==3?"+":"")} bounces: {g.Count()} [{string.Join(" ",g.Select(o=>o.Shot))}]");
            report.AppendLine($"  best single bank: {one.FirstOrDefault(o=>o.Bounces==1)}");report.AppendLine($"  best double bank: {one.FirstOrDefault(o=>o.Bounces>=2)}");report.AppendLine($"  best direct (0 bounces): {one.FirstOrDefault(o=>o.Bounces==0)}");
            // the correction: a throw that lands on the floor, rests, then a flat shot left squeezes in
            var floor=new List<Outcome>();yield return Stage("to the floor (no win)",new Shot[0],Range(-60,30,10).ToArray(),Range(.2f,.8f,.1f).ToArray(),o=>!o.Lost&&!o.Won&&o.Body.y<-.2f&&o.Body.x>-.18f,floor,report);
            if(floor.Count>0){var roll=new List<Outcome>();yield return Stage("floor -> slit -> exit",new[]{floor[0].Shot},Range(165,200,5).ToArray(),Range(.1f,1f,.1f).ToArray(),o=>o.Won,roll,report);}
            File.WriteAllText($"{Out}/search-coghe.slime.s13.txt",report.ToString());
        }

        // ---- S14 · Gió ngược ---------------------------------------------------------------------------------------------
        [UnityTest,Explicit,Timeout(7200000)] public IEnumerator SlimeSearchS14()
        {
            yield return Load("S14");ticksPerFrame=16;var report=new StringBuilder();var a=new List<Shot>();
            yield return Chain("S14",a,report,"1-0 ram the crate (fan off)",Range(165,200,5).ToArray(),Range(.1f,1f,.1f).ToArray(),o=>!o.Lost&&o.Pad(0)&&o.Body.x<-.3f);
            if(a.Count==1)yield return Chain("S14",a,report,"1-1 across the gate (fan off)",Range(10,70,5).ToArray(),Range(.3f,1f,.1f).ToArray(),o=>o.Won||!o.Lost&&o.Body.x>.32f);
            if(a.Count==2)yield return Chain("S14",a,report,"1-2 -> exit",Range(-10,50,10).ToArray(),Range(.1f,1f,.1f).ToArray(),o=>o.Won);
            report.AppendLine($"WAY 1 (switch): {string.Join(", ",a)}");
            // the probe: does any throw get through the running headwind? from the start and from the gate's edge
            var force=new List<Outcome>();yield return Stage("2 FORCE from the start (fan on)",new Shot[0],Range(0,60,5).ToArray(),Range(.5f,1f,.05f).ToArray(),o=>o.Won||!o.Lost&&o.Body.x>.32f&&o.FanOn,force,report);
            var edge=new List<Outcome>();yield return Stage("2 to the gate's edge",new Shot[0],Range(0,40,5).ToArray(),Range(.1f,.7f,.1f).ToArray(),o=>!o.Lost&&o.Body.x>-.30f&&o.Body.x<-.12f&&o.Body.y<-.2f&&o.FanOn,edge,report);
            if(edge.Count>0){var push=new List<Outcome>();yield return Stage("2 FORCE from the gate's edge (fan on)",new[]{edge[0].Shot},Range(0,60,5).ToArray(),Range(.5f,1f,.05f).ToArray(),o=>o.Won||!o.Lost&&o.Body.x>.32f&&o.FanOn,push,report);}
            File.WriteAllText($"{Out}/search-coghe.slime.s14.txt",report.ToString());
        }

        // ---- S12 · Giếng xuống: lines (search-coghe.slime.s12.txt, v3) ---------------------------------------------------
        /// <summary>Line A (stick): drop left onto the bare patch L, then a throw right into the mouth under the ledge (the body slides on to the vent).</summary>
        public static readonly Vector2[] S12Stick={new Vector2(225,.4f),new Vector2(10,.6f)};   // 225°/.3 missed L once after a retry (run9)
        /// <summary>Line B (bank): one throw left into the green band; it comes back right under the ledge into the mouth and slides to the vent.</summary>
        public static readonly Vector2[] S12Bank={new Vector2(170,.8f)};
        /// <summary>The correction: a soft drop into the wide part (floor), up onto L0 (low bare patch, left wall), into the mouth.</summary>
        public static readonly Vector2[] S12Climb={new Vector2(190,.35f),new Vector2(105,.9f),new Vector2(60,.9f)};
        private IEnumerator SolveS12(bool bank,int fps,bool retry)
        {
            var shots=bank?S12Bank:S12Stick;string label=bank?"bank":"stick";
            if(retry)yield return SolveAfterRetry("S12",label,shots,fps);else yield return SolveAt("S12",label,shots,fps);
            if(bank)Assert.GreaterOrEqual(slime.Bounces,1,"line B banked off the green band: "+State());
        }
        [UnityTest,Timeout(900000)] public IEnumerator SlimeS12Stick60(){yield return SolveS12(false,60,false);}
        [UnityTest,Timeout(900000)] public IEnumerator SlimeS12Stick30(){yield return SolveS12(false,30,false);}
        [UnityTest,Timeout(900000)] public IEnumerator SlimeS12StickAfterRetry60(){yield return SolveS12(false,60,true);}
        [UnityTest,Timeout(900000)] public IEnumerator SlimeS12StickAfterRetry30(){yield return SolveS12(false,30,true);}
        [UnityTest,Timeout(900000)] public IEnumerator SlimeS12Bank60(){yield return SolveS12(true,60,false);}
        [UnityTest,Timeout(900000)] public IEnumerator SlimeS12Bank30(){yield return SolveS12(true,30,false);}
        [UnityTest,Timeout(900000)] public IEnumerator SlimeS12BankAfterRetry60(){yield return SolveS12(true,60,true);}
        [UnityTest,Timeout(900000)] public IEnumerator SlimeS12BankAfterRetry30(){yield return SolveS12(true,30,true);}
        /// <summary>A miss is a correction: the soft drop lands on the wide part's floor (anchored, not lost); from there L0 and the mouth.</summary>
        [UnityTest,Timeout(900000)] public IEnumerator SlimeS12MissClimbsBack()
        {
            float low=9;perTick=()=>{if(!game.Owner.Completed)low=Mathf.Min(low,Body.y);};
            try{yield return SolveAt("S12","miss, climb back",S12Climb,60);}finally{perTick=null;}
            Assert.Less(low,-.2f,"it went down to the floor first");
        }
        [UnityTest,Timeout(1800000)] public IEnumerator SlimeWanderS12(){yield return Wander("S12",121,40);}
        [UnityTest,Explicit,Timeout(1800000)] public IEnumerator SlimeClipS12()
        {
            yield return StartClip("S12","S12");
            Caption("Xuất phát trên cao. Lỗ thoát ở đáy kênh hẹp bên phải; miệng kênh ngay DƯỚI bệ");yield return Ticks(1.4f);
            Caption("Cách 1: một cú sang trái vào dải xanh, dội về miệng kênh");yield return ClipLaunch(S12Bank[0],2.6f);yield return Ticks(.8f);
            Assert.IsTrue(game.Owner.Completed,"the bank line wins in the clip");Caption($"1 cú, {slime.Bounces} lần nảy. THỬ LẠI: cách 2");yield return Ticks(.8f);yield return ClipRetry();
            Caption("Cách 2: thả sang trái, bám mảng kính trần");yield return ClipLaunch(S12Stick[0],1.8f);
            Caption("Ném sang phải vào miệng kênh, trượt tới lỗ");yield return ClipLaunch(S12Stick[1],2.2f);yield return Ticks(.8f);
            Assert.IsTrue(game.Owner.Completed,"the stick line wins in the clip");Caption($"{slime.Launches} cú.");yield return Ticks(1.0f);
            EndClip("S12 · Giếng xuống: dội dải xanh hoặc bám mảng trần vào miệng kênh");
        }

        // ---- S13 · Nảy rồi chui (search-coghe.slime.s13.txt) -------------------------------------------------------------
        /// <summary>One throw: right into the green wall, back left along the lavender floor, through the slit, out the vent.</summary>
        public static readonly Vector2[] S13Bank={new Vector2(20,.9f)};
        /// <summary>The correction: a soft throw lands on the floor (no way back by itself), then a flat shot left squeezes in.</summary>
        public static readonly Vector2[] S13Floor={new Vector2(-20,.3f),new Vector2(180,.2f)};
        private float s13Flat;
        private IEnumerator SolveS13(bool bank,int fps,bool retry)
        {
            var shots=bank?S13Bank:S13Floor;string label=bank?"bank into the slit":"floor, then a flat shot";
            s13Flat=9;perTick=()=>{var c=Body;if(c.x>-.25f&&c.x<-.19f&&!game.Owner.Completed)s13Flat=Mathf.Min(s13Flat,BodyHeight());};
            try{if(retry)yield return SolveAfterRetry("S13",label,shots,fps);else yield return SolveAt("S13",label,shots,fps);}finally{perTick=null;}
            if(bank)Assert.GreaterOrEqual(slime.Bounces,1,"the one-throw win banked off the green wall: "+State());
            Assert.Less(s13Flat,.045f,$"the body squeezed through the slit (lowest height in it {s13Flat*100:F1} cm)");
        }
        [UnityTest,Timeout(900000)] public IEnumerator SlimeS13Bank60(){yield return SolveS13(true,60,false);}
        [UnityTest,Timeout(900000)] public IEnumerator SlimeS13Bank30(){yield return SolveS13(true,30,false);}
        [UnityTest,Timeout(900000)] public IEnumerator SlimeS13BankAfterRetry60(){yield return SolveS13(true,60,true);}
        [UnityTest,Timeout(900000)] public IEnumerator SlimeS13BankAfterRetry30(){yield return SolveS13(true,30,true);}
        [UnityTest,Timeout(900000)] public IEnumerator SlimeS13Floor60(){yield return SolveS13(false,60,false);}
        [UnityTest,Timeout(900000)] public IEnumerator SlimeS13Floor30(){yield return SolveS13(false,30,false);}
        [UnityTest,Timeout(1800000)] public IEnumerator SlimeWanderS13(){yield return Wander("S13",131,40);}
        [UnityTest,Explicit,Timeout(1800000)] public IEnumerator SlimeClipS13()
        {
            yield return StartClip("S13","S13");
            Caption("Lỗ thoát trong buồng DƯỚI bệ. Cửa duy nhất: khe 3,5 cm quay sang phải");yield return Ticks(1.4f);
            Caption("Ném mạnh sang phải: tường xanh dội về, trượt trên sàn tím, chui khe");yield return ClipLaunch(S13Bank[0],2.4f);yield return Ticks(1.0f);
            Assert.IsTrue(game.Owner.Completed,"the bank wins in the clip");Caption($"1 cú, {slime.Bounces} lần nảy. THỬ LẠI: cách chậm");yield return Ticks(.8f);yield return ClipRetry();
            Caption("Ném nhẹ: rơi xuống sàn, dừng lại");yield return ClipLaunch(S13Floor[0],1.6f);
            Caption("Từ sàn: ném ngang sang trái, dẹp người chui khe");yield return ClipLaunch(S13Floor[1],1.8f);yield return Ticks(1.0f);
            Assert.IsTrue(game.Owner.Completed,"the floor way wins in the clip");Caption($"{slime.Launches} cú.");yield return Ticks(1.0f);
            EndClip("S13 · Nảy rồi chui: dội tường xanh vào khe thấp");
        }

        // ---- S14 · Gió ngược (search-coghe.slime.s14.txt) ----------------------------------------------------------------
        /// <summary>Way 1 (switch): ram the crate left onto its pad (the fan stops), hop across the gate, flat into the exit.</summary>
        public static readonly Vector2[] S14Switch={new Vector2(195,.2f),new Vector2(45,.8f),new Vector2(0,.8f)};
        /// <summary>Way 2 (force): to the gate's edge, a flat full-power throw through the running headwind, flat into the exit.</summary>
        public static readonly Vector2[] S14Force={new Vector2(5,.3f),new Vector2(5,.95f),new Vector2(0,.8f)};
        private IEnumerator SolveS14(bool force,int fps,bool retry)
        {
            var shots=force?S14Force:S14Switch;string label=force?"force through the wind":"switch the fan off";
            if(retry)yield return SolveAfterRetry("S14",label,shots,fps);else yield return SolveAt("S14",label,shots,fps);
            var fan=game.Owner.Apparatus.GetComponentInChildren<COgheSlimeFan>();
            if(force){Assert.IsTrue(fan.Running,"way 2 leaves the fan running");Assert.Greater(fan.Carried,.05f,"way 2 went through the wind");}
            else Assert.IsFalse(fan.Running,"way 1 stopped the fan");
        }
        [UnityTest,Timeout(900000)] public IEnumerator SlimeS14Switch60(){yield return SolveS14(false,60,false);}
        [UnityTest,Timeout(900000)] public IEnumerator SlimeS14Switch30(){yield return SolveS14(false,30,false);}
        [UnityTest,Timeout(900000)] public IEnumerator SlimeS14SwitchAfterRetry60(){yield return SolveS14(false,60,true);}
        [UnityTest,Timeout(900000)] public IEnumerator SlimeS14SwitchAfterRetry30(){yield return SolveS14(false,30,true);}
        [UnityTest,Timeout(900000)] public IEnumerator SlimeS14Force60(){yield return SolveS14(true,60,false);}
        [UnityTest,Timeout(900000)] public IEnumerator SlimeS14Force30(){yield return SolveS14(true,30,false);}
        [UnityTest,Timeout(900000)] public IEnumerator SlimeS14ForceAfterRetry60(){yield return SolveS14(true,60,true);}
        [UnityTest,Timeout(900000)] public IEnumerator SlimeS14ForceAfterRetry30(){yield return SolveS14(true,30,true);}
        /// <summary>The headwind is a correction, not a failure: lobs into the running gate come back out on the start side,
        /// anchored; THỬ LẠI starts the fan again after a ram.</summary>
        [UnityTest,Timeout(900000)] public IEnumerator SlimeS14HeadwindBlowsBack()
        {
            yield return Load("S14");var fan=game.Owner.Apparatus.GetComponentInChildren<COgheSlimeFan>();var log=new StringBuilder();
            foreach(var v in new[]{new Vector2(30,.6f),new Vector2(45,.8f),new Vector2(60,1f)})
            {
                game.ResetLevel();yield return Ticks(.6f);yield return Shoot(new Shot(5,.3f));Assert.IsTrue(fan.Running,"the fan runs");
                yield return Shoot(new Shot(v.x,v.y));yield return Settle(6);log.AppendLine($"{v}: {State()}");
                Assert.IsFalse(game.Owner.Lost,"not a failure");Assert.Greater(fan.Carried,.05f,"the wind touched it: "+State());
                Assert.Less(Body.x,-.10f,"blown back to the start side: "+State());Assert.IsTrue(slime.Anchored,"anchored again: "+State());
            }
            yield return Shoot(new Shot(S14Switch[0].x,S14Switch[0].y));Assert.IsFalse(fan.Running,"the ram stops the fan");
            game.ResetLevel();yield return Ticks(.6f);Assert.IsTrue(fan.Running,"THỬ LẠI starts it again");
            File.WriteAllText($"{Out}/s14-blows-back.txt",log.ToString());
        }
        [UnityTest,Timeout(1800000)] public IEnumerator SlimeWanderS14(){yield return Wander("S14",141,40);}
        [UnityTest,Explicit,Timeout(1800000)] public IEnumerator SlimeClipS14()
        {
            yield return StartClip("S14","S14");
            Caption("Quạt thổi ngược sang trái qua cổng gió giữa hành lang");yield return Ticks(1.2f);
            Caption("Ném vòng qua: gió thổi bật về");yield return ClipLaunch(new Vector2(45,.8f),1.8f);yield return ClipRetry();
            Caption("Cách 1: húc thùng sang trái lên nút → quạt tắt");yield return ClipLaunch(S14Switch[0]);yield return Ticks(.6f);
            Caption("Qua cổng");yield return ClipLaunch(S14Switch[1]);Caption("Vào lỗ thoát");yield return ClipLaunch(S14Switch[2]);
            yield return Ticks(1.0f);Assert.IsTrue(game.Owner.Completed,"way 1 wins in the clip");Caption($"Cách 1: {slime.Launches} cú. THỬ LẠI: cách 2");yield return Ticks(.8f);yield return ClipRetry();
            Caption("Cách 2: tới sát cổng");yield return ClipLaunch(S14Force[0]);
            Caption("Ném thẳng, hết lực: xuyên qua gió");yield return ClipLaunch(S14Force[1],1.6f);Caption("Vào lỗ thoát");yield return ClipLaunch(S14Force[2]);
            yield return Ticks(1.0f);Assert.IsTrue(game.Owner.Completed,"way 2 wins in the clip");Caption($"Cách 2: {slime.Launches} cú, quạt vẫn chạy.");yield return Ticks(1.0f);
            EndClip("S14 · Gió ngược: tắt quạt, hoặc ném xuyên gió");
        }

        // ---- S16 · Tháp nảy (v5: a staircase alternating wall ledge / spine ledge) -------------------------------------
        public static readonly float[] S16Left={.00f,.30f,.60f,.90f,1.20f},S16Right={.05f,.35f,.65f,.95f,1.25f};
        private static Func<Outcome,bool> OnS16Ledge(bool left,float top)=>o=>!o.Lost&&!o.Won&&(left?o.Body.x<-.01f:o.Body.x>.01f)&&o.Body.y>top&&o.Body.y<top+.12f;
        private IEnumerator S16Line(bool left,StringBuilder report,List<Shot> a)
        {
            float[] tops=left?S16Left:S16Right;string side=left?"L":"R";Func<float,float> m=x=>left?x:180-x;
            float[] p=Range(.2f,1f,.1f).ToArray();
            yield return Chain("S16",a,report,$"{side}0 floor -> {side}1",Range(95,150,5).Select(m).ToArray(),p,OnS16Ledge(left,tops[0]));
            for(int k=1;k<tops.Length&&a.Count==k;k++)yield return Chain("S16",a,report,$"{side}{k} -> {side}{k+1} (one step)",Range(30,150,5).Select(m).ToArray(),p,OnS16Ledge(left,tops[k]));
            if(a.Count==tops.Length)yield return Chain("S16",a,report,$"{side}{tops.Length} -> exit",Range(60,175,5).ToArray(),Range(.3f,1f,.1f).ToArray(),o=>o.Won);
            report.AppendLine($"LINE {side}: {string.Join(", ",a)}");
        }
        [UnityTest,Explicit,Timeout(7200000)] public IEnumerator SlimeSearchS16()
        {
            yield return Load("S16");ticksPerFrame=16;var report=new StringBuilder();
            var l=new List<Shot>();yield return S16Line(true,report,l);
            var r=new List<Shot>();yield return S16Line(false,report,r);
            foreach(var (line,left) in new[]{(l,true),(r,false)})
            {
                if(line.Count<1)continue;float[] tops=left?S16Left:S16Right;string side=left?"L":"R";Func<float,float> m=x=>left?x:180-x;
                // the elastic line: from the first wall ledge, a hard throw into the spine above the spine ledge banks back onto
                // the next wall ledge, skipping the spine ledge
                var bank=new List<Outcome>();yield return Stage($"BANK {side}1 -> {side}3 (skip the spine ledge off the spine)",line.Take(1).ToArray(),Range(30,150,5).Select(m).ToArray(),Range(.4f,1f,.1f).ToArray(),o=>OnS16Ledge(left,tops[2])(o)&&o.Bounces>=1,bank,report);
                // no big shortcut: from the first ledge nothing climbs three steps in one throw
                var skip=new List<Outcome>();yield return Stage($"SHORTCUT? {side}1 -> {side}4 or higher in one throw",line.Take(1).ToArray(),Range(30,150,5).Select(m).ToArray(),Range(.3f,1f,.1f).ToArray(),o=>!o.Lost&&(o.Won||o.Body.y>tops[3]),skip,report);
            }
            File.WriteAllText($"{Out}/search-coghe.slime.s16.txt",report.ToString());
        }

        /// <summary>The two staircases (search v5): floor, five ledges, exit.</summary>
        public static readonly Vector2[] S16LeftLine={new Vector2(110,.8f),new Vector2(75,.8f),new Vector2(105,.8f),new Vector2(75,.8f),new Vector2(105,.8f),new Vector2(100,.4f)};
        public static readonly Vector2[] S16RightLine={new Vector2(75,.9f),new Vector2(105,.8f),new Vector2(75,.8f),new Vector2(105,.8f),new Vector2(75,.8f),new Vector2(130,.9f)};
        private IEnumerator SolveS16(bool left,int fps,bool retry)
        {
            var shots=left?S16LeftLine:S16RightLine;string label=left?"left staircase":"right staircase";
            if(retry)yield return SolveAfterRetry("S16",label,shots,fps);else yield return SolveAt("S16",label,shots,fps);
        }
        [UnityTest,Timeout(900000)] public IEnumerator SlimeS16Left60(){yield return SolveS16(true,60,false);}
        [UnityTest,Timeout(900000)] public IEnumerator SlimeS16Left30(){yield return SolveS16(true,30,false);}
        [UnityTest,Timeout(900000)] public IEnumerator SlimeS16LeftAfterRetry60(){yield return SolveS16(true,60,true);}
        [UnityTest,Timeout(900000)] public IEnumerator SlimeS16LeftAfterRetry30(){yield return SolveS16(true,30,true);}
        [UnityTest,Timeout(900000)] public IEnumerator SlimeS16Right60(){yield return SolveS16(false,60,false);}
        [UnityTest,Timeout(900000)] public IEnumerator SlimeS16Right30(){yield return SolveS16(false,30,false);}
        [UnityTest,Timeout(900000)] public IEnumerator SlimeS16RightAfterRetry60(){yield return SolveS16(false,60,true);}
        [UnityTest,Timeout(900000)] public IEnumerator SlimeS16RightAfterRetry30(){yield return SolveS16(false,30,true);}
        [UnityTest,Timeout(1800000)] public IEnumerator SlimeWanderS16(){yield return Wander("S16",161,40);}
        [UnityTest,Explicit,Timeout(1800000)] public IEnumerator SlimeClipS16()
        {
            yield return StartClip("S16","S16");
            Caption("Tháp 2 m. Cột xanh ở giữa; bệ trần so le: tường, cột, tường…");yield return Ticks(1.4f);
            for(int i=0;i<5;i++){Caption(i==0?"Từ sàn lên bệ đầu (trái)":$"Bậc {i+1}: ném lên, lệch về bệ kia; cột xanh chặn nếu quá tay");yield return ClipLaunch(S16LeftLine[i],1.8f);}
            Caption("Bệ cao nhất: nhảy nhẹ vào lỗ trên tường trái");yield return ClipLaunch(S16LeftLine[5],1.8f);yield return Ticks(.8f);
            Assert.IsTrue(game.Owner.Completed,"the left staircase wins in the clip");Caption($"{slime.Launches} cú. Bên phải cũng có một cầu thang.");yield return Ticks(1.2f);
            EndClip("S16 · Tháp nảy: cầu thang so le quanh cột xanh");
        }

        // ---- S18 · Gió và nảy --------------------------------------------------------------------------------------------
        private static bool InS18Pocket(Outcome o)=>o.Won||!o.Lost&&o.Body.x<-.49f&&o.Body.y>.30f&&o.Body.y<.62f;
        [UnityTest,Explicit,Timeout(7200000)] public IEnumerator SlimeSearchS18()
        {
            yield return Load("S18");ticksPerFrame=16;var report=new StringBuilder();var a=new List<Shot>();
            yield return Chain("S18",a,report,"0 floor -> column -> conveyor -> high shelf",Range(0,90,5).ToArray(),Range(.2f,1f,.1f).ToArray(),o=>o.Won||!o.Lost&&o.Body.x<-.44f&&o.Body.y>.66f);
            if(a.Count==1)yield return Chain("S18",a,report,"1 shelf -> bank off the green post -> pocket",Range(-70,40,5).ToArray(),Range(.2f,1f,.1f).ToArray(),o=>InS18Pocket(o)&&o.Bounces>=1);
            if(a.Count==2)yield return Chain("S18",a,report,"2 pocket -> exit",Range(120,240,10).ToArray(),Range(.05f,.65f,.1f).ToArray(),o=>o.Won);
            report.AppendLine($"CHAIN: {string.Join(", ",a)}");
            if(a.Count>0)
            {
                var one=new List<Outcome>();yield return Stage("ONE throw from the shelf into the pocket (any)",new[]{a[0]},Range(-85,265,10).ToArray(),Range(.2f,1f,.1f).ToArray(),InS18Pocket,one,report);
                foreach(var g in one.GroupBy(o=>Mathf.Min(o.Bounces,2)).OrderBy(g=>g.Key))report.AppendLine($"  into the pocket with {g.Key}{(g.Key==2?"+":"")} bounces: {g.Count()} [{string.Join(" ",g.Select(o=>o.Shot))}]");
            }
            // no shortcut: without the wind nothing reaches the pocket or the shelf (from the start, and from the floor under the pocket)
            var bare=new List<Outcome>();yield return Stage("SHORTCUT? start -> pocket/shelf without wind",new Shot[0],Range(90,180,5).ToArray(),Range(.4f,1f,.1f).ToArray(),o=>!o.Lost&&o.Body.x<-.44f&&o.Body.y>.28f&&o.Carried<.05f,bare,report);
            var under=new List<Outcome>();yield return Stage("to the floor under the pocket",new Shot[0],Range(160,180,5).ToArray(),Range(.4f,1f,.1f).ToArray(),o=>!o.Lost&&o.Body.x<-.40f&&o.Body.y<-.2f&&o.Carried<.05f,under,report);
            if(under.Count>0){var bad=new List<Outcome>();yield return Stage("SHORTCUT? floor under the pocket -> pocket/shelf",new[]{under[0].Shot},Range(60,180,5).ToArray(),Range(.4f,1f,.1f).ToArray(),o=>!o.Lost&&o.Body.x<-.44f&&o.Body.y>.28f&&o.Carried<.05f,bad,report);}
            File.WriteAllText($"{Out}/search-coghe.slime.s18.txt",report.ToString());
        }

        /// <summary>The way (search v2): into the column, the conveyor drops the body on the high shelf; a throw down-right into
        /// the green post comes back left under the shelf into the pocket; a soft push left into the vent.</summary>
        public static readonly Vector2[] S18Way={new Vector2(45,.5f),new Vector2(-35,.9f),new Vector2(180,.15f)};
        private IEnumerator SolveS18(int fps,bool retry)
        {
            if(retry)yield return SolveAfterRetry("S18","wind, bank",S18Way,fps);else yield return SolveAt("S18","wind, bank",S18Way,fps);
            Assert.Greater(Carried(),.5f,"the wind lifted and carried the body: "+State());Assert.GreaterOrEqual(slime.Bounces,1,"banked off the green post: "+State());
        }
        [UnityTest,Timeout(900000)] public IEnumerator SlimeS18Way60(){yield return SolveS18(60,false);}
        [UnityTest,Timeout(900000)] public IEnumerator SlimeS18Way30(){yield return SolveS18(30,false);}
        [UnityTest,Timeout(900000)] public IEnumerator SlimeS18WayAfterRetry60(){yield return SolveS18(60,true);}
        [UnityTest,Timeout(900000)] public IEnumerator SlimeS18WayAfterRetry30(){yield return SolveS18(30,true);}
        [UnityTest,Timeout(1800000)] public IEnumerator SlimeWanderS18(){yield return Wander("S18",181,40);}
        [UnityTest,Explicit,Timeout(1800000)] public IEnumerator SlimeClipS18()
        {
            yield return StartClip("S18","S18");
            Caption("Lỗ thoát trong hốc, dưới bệ cao bên trái. Từ sàn không ném tới");yield return Ticks(1.4f);
            Caption("Nhảy vào cột gió bên phải: gió nâng lên, băng gió chở sang trái");yield return ClipLaunch(S18Way[0],4.6f);
            Caption("Trên bệ cao. Ném chéo xuống vào cột xanh: dội về, chui dưới bệ vào hốc");yield return ClipLaunch(S18Way[1],2.4f);
            Caption("Đẩy nhẹ sang trái vào lỗ");yield return ClipLaunch(S18Way[2],1.8f);yield return Ticks(.8f);
            Assert.IsTrue(game.Owner.Completed,"the way wins in the clip");Caption($"{slime.Launches} cú, gió chở {Carried():0.0} s, {slime.Bounces} lần nảy.");yield return Ticks(1.2f);
            EndClip("S18 · Gió và nảy: gió đưa lên bệ cao, dội cột xanh vào hốc");
        }
    }
}
