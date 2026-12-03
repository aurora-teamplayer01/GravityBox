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
    /// <summary>Slime campaign, lane A (S9, S10, S15, S17, S19, S20 and the door piece; plan PLANS/SLIME_S9_S20_PLAN.md,
    /// dossiers Docs/LevelDesign/COghe/SlimeTrial/S9.md …). Same harness and pointer path as S1–S8; launch constants come
    /// from the Explicit searches in this file (reports in Artifacts/SlimeTrial/search-coghe.slime.s*.txt).</summary>
    public sealed partial class COgheSlimeTrialTests
    {
        /// <summary>Box-local x of the body after the last stage's chosen shot (lane A searches use it to skip a step).</summary>
        private float LastBodyX=>lastChosen!=null?lastChosen.Body.x:float.NaN;private Outcome lastChosen;
        /// <summary>The last chosen shot won (the chain needs no exit stage).</summary>
        private bool LastWon=>lastChosen!=null&&lastChosen.Won;
        /// <summary><see cref="Chain"/> that also remembers the chosen outcome (<see cref="LastBodyX"/>).</summary>
        private IEnumerator ChainA(string room,List<Shot> chain,StringBuilder report,string name,float[] angles,float[] powers,Func<Outcome,bool> ok)
        {
            var found=new List<Outcome>();yield return Stage(name,chain,angles,powers,ok,found,report);
            if(found.Count>0){chain.Add(found[0].Shot);lastChosen=found[0];report.AppendLine($"  -> chosen {found[0].Shot} body {found[0].Body:F3}");}else{lastChosen=null;report.AppendLine("  -> NONE");}
            File.WriteAllText($"{Out}/search-coghe.slime.{room.ToLowerInvariant()}.txt",report.ToString());
        }
        private T Mech<T>() where T:Component=>game.Owner.Apparatus.GetComponentInChildren<T>(true);
        private T[] Mechs<T>() where T:Component=>game.Owner.Apparatus.GetComponentsInChildren<T>(true);
        private string Pads()=>string.Concat(Mechs<COgheSlimePad>().Select(p=>p.Loaded?"1":"0"));
        /// <summary>Test-only: push a crate along its rail with a force until it latches on its pad (not a solution; used to
        /// put a door in a known state while the body stays where it is).</summary>
        private IEnumerator ForceCrate(COgheRailSlider crate,float seconds=1.5f)
        {
            for(float t=0;t<seconds&&!crate.AtEnd;t+=Dt){crate.ApplyEffort(crate.WorldAxis*.6f);Tick();if(((int)(t/Dt))%ticksPerFrame==0)yield return null;}
        }

        // ---- portrait layout of lane A's rooms (lane B's LayoutCheckCampaign: follow frame, HUD, zoom = S1, exit arrow, picker)
        public static readonly string[] RoomsA={"S9","S10","S15","S17","S19","S20"};
        private IEnumerator LayoutsA(int w,int h)
        {
            yield return Load("S1",w,h);float s1=game.Owner.View.orthographicSize;
            foreach(var k in RoomsA)yield return LayoutCheckCampaign(k,w,h,s1);
        }
        [UnityTest,Timeout(900000)] public IEnumerator SlimeLayoutA720x1280(){yield return LayoutsA(720,1280);}
        [UnityTest,Timeout(900000)] public IEnumerator SlimeLayoutA720x1612(){yield return LayoutsA(720,1612);}

        // ---- the door (COgheSlimeDoor) ----------------------------------------------------------------------------------
        /// <summary>A closed door stops the body at every power, from the spawn and from the gap in front of it (no particle
        /// ever reaches past its far face while it is closed); ramming crate A opens it.</summary>
        [UnityTest,Timeout(1800000)] public IEnumerator SlimeDoorStopsFullPower()
        {
            yield return Load("S9");var door=Mech<COgheSlimeDoor>();Assert.IsNotNull(door);Assert.IsTrue(door.Closed,"closed at the start");
            float far=door.Centre.x+door.HalfSize.x;var log=new StringBuilder();int shots=0;float worst=float.MinValue;
            perTick=()=>{if(!door.Closed)return;foreach(var b in game.Matter.Bodies)worst=Mathf.Max(worst,Local(b.position).x);};
            try
            {
                // from the gap between crate A and the door (S9's chain without the ram: a hop over crate A)
                foreach(var start in new[]{new Vector2[0],S9OverCrateA})
                foreach(float angle in new[]{-5f,0,10,20,35,50})
                foreach(float power in new[]{.6f,1f})
                {
                    game.ResetLevel();yield return Ticks(.6f);worst=float.MinValue;
                    foreach(var v in start)yield return Shoot(new Shot(v.x,v.y));
                    if(!door.Closed){log.AppendLine($"  [{start.Length}] the door opened before the test shot (crate rammed): skip");continue;}
                    yield return Shoot(new Shot(angle,power));shots++;
                    log.AppendLine($"  [{start.Length}] {angle}°/{power:P0}: furthest particle x while closed {worst:F3} (door far face {far:F3}) door={(door.Closed?"closed":"open")} {State()}");
                    Assert.Less(worst,far,$"a particle passed the closed door: {log}");
                }
            }
            finally{perTick=null;File.WriteAllText($"{Out}/door-full-power.txt",$"{shots} shots\n{log}");}
            Assert.Greater(shots,12,"enough shots hit the closed door");
        }
        /// <summary>Opening never pushes: the body rests against the closed door (slick: it slides to the floor and leans on
        /// it), the door opens (crate pushed onto its pad by a test force), the body hardly moves. Closing waits while the body
        /// is in the doorway (inverse door, test-only doorway moved onto the body). THỬ LẠI restores the closed door.</summary>
        [UnityTest,Timeout(900000)] public IEnumerator SlimeDoorOpensWithoutPushAndRetryCloses()
        {
            yield return Load("S9");var door=Mech<COgheSlimeDoor>();var crateA=Mechs<COgheRailSlider>()[0];var log=new StringBuilder();
            foreach(var v in S9OverCrateA)yield return Shoot(new Shot(v.x,v.y));
            yield return Shoot(new Shot(0,.5f));yield return Settle();   // into the door: it slides down and rests against it
            Assert.IsTrue(door.Closed,"still closed: "+State());Vector3 before=Body;log.AppendLine($"resting at the door {before:F3}");
            Assert.Greater(before.x,door.Centre.x-door.HalfSize.x-.08f,"the body rests by the door: "+State());
            float fastest=0;Vector3 lowest=before;
            perTick=()=>{if(!door.Closed){fastest=Mathf.Max(fastest,Speed());}};
            try{yield return ForceCrate(crateA);yield return Ticks(.8f);}finally{perTick=null;}
            Assert.IsFalse(door.Closed,"the loaded pad opened the door: "+State());Assert.AreEqual(1,door.Opened);
            Vector3 after=Body;log.AppendLine($"after opening {after:F3}, fastest mean particle speed {fastest:F3} m/s");
            Assert.Less(fastest,.15f,"opening does not fling the body");Assert.Less(Mathf.Abs(after.x-before.x),.03f,"opening does not push the body sideways");
            // retry: closed again, crate back
            game.ResetLevel();yield return Ticks(.6f);Assert.IsTrue(door.Closed,"THỬ LẠI closes the door");Assert.AreEqual(0,crateA.Position,.002f);
            // inverse door: open until loaded; the doorway (test-only) is put over the body: loading the pad does not close it
            door.OpensWhenLoaded=false;game.ResetLevel();yield return Ticks(.6f);Assert.IsFalse(door.Closed,"inverse door starts open");
            Vector3 centre=door.Centre;door.Centre=new Vector3(Body.x,Body.y,0);
            yield return ForceCrate(crateA);yield return Ticks(.3f);
            Assert.IsFalse(door.Closed,"the door does not close into the body");Assert.Greater(door.HeldOpen,0);log.AppendLine($"inverse: held open {door.HeldOpen} ticks while the body was in the doorway");
            door.Centre=centre;yield return Ticks(.1f);Assert.IsTrue(door.Closed,"it closes once the doorway is clear");
            door.OpensWhenLoaded=true;game.ResetLevel();yield return Ticks(.6f);Assert.IsTrue(door.Closed);
            File.WriteAllText($"{Out}/door-push.txt",log.ToString());
        }

        // ---- S9 · Hai thùng -----------------------------------------------------------------------------------------------
        /// <summary>From the spawn: hop over crate A without ramming it (lands in the gap before the closed door).</summary>
        public static readonly Vector2[] S9OverCrateA={new Vector2(55,.4f)};
        /// <summary>Ram crate A (door opens), over crate A and through the doorway, ram crate B (laser off), over crate B, exit
        /// (search-coghe.slime.s9.txt: 63/63, 20/63, 63/63, 9/63; v2 vent at −.15: last hop 19/90 grid cells).</summary>
        public static readonly Vector2[] S9Chain={new Vector2(10,.3f),new Vector2(60,.7f),new Vector2(10,.3f),new Vector2(70,.9f),new Vector2(40,.6f)};
        /// <summary>Wrong order, corrected: over crate A first (the door stays shut), back over it, ram it: the door opens and
        /// the room is as after the chain's first shot (search W0–W2: 53/80, 5/48, 63/63).</summary>
        public static readonly Vector2[] S9WrongOrder={new Vector2(55,.4f),new Vector2(120,.4f),new Vector2(10,.3f)};
        private IEnumerator SolveS9(Vector2[] shots,string label,int fps,bool retry)
        {
            if(retry)yield return SolveAfterRetry("S9",label,shots,fps);else yield return SolveAt("S9",label,shots,fps);
            Assert.AreEqual("11",Pads(),"both crates on their pads (door open, laser off)");Assert.IsFalse(Mech<COgheSlimeDoor>().Closed);Assert.IsFalse(Mech<COgheSlimeLaser>().On);
        }
        [UnityTest,Timeout(900000)] public IEnumerator SlimeS9Solves60(){yield return SolveS9(S9Chain,"two crates",60,false);}
        [UnityTest,Timeout(900000)] public IEnumerator SlimeS9Solves30(){yield return SolveS9(S9Chain,"two crates",30,false);}
        [UnityTest,Timeout(900000)] public IEnumerator SlimeS9SolvesAfterRetry60(){yield return SolveS9(S9Chain,"two crates",60,true);}
        [UnityTest,Timeout(900000)] public IEnumerator SlimeS9SolvesAfterRetry30(){yield return SolveS9(S9Chain,"two crates",30,true);}
        [UnityTest,Timeout(900000)] public IEnumerator SlimeS9WrongOrderRecovers()
        {
            yield return Load("S9");var door=Mech<COgheSlimeDoor>();var trace=new StringBuilder();
            for(int i=0;i<S9WrongOrder.Length;i++)
            {
                var v=S9WrongOrder[i];var o=new Outcome();yield return Shoot(new Shot(v.x,v.y),o);trace.Append($"\n  {v} -> {State()}");
                Assert.IsTrue(o.Taken,"taken"+trace);Assert.IsFalse(game.Owner.Lost,"a wrong order is never a failure"+trace);
                if(i==0)Assert.IsTrue(door.Closed&&Body.x>-.25f,"over crate A, the door still shut"+trace);
                if(i==1)Assert.IsTrue(Body.x<-.45f&&door.Closed,"back left of crate A"+trace);
            }
            Assert.IsFalse(door.Closed,"the ram opened the door"+trace);Assert.AreEqual("10",Pads());
            File.AppendAllText($"{Out}/solves.txt",$"{DateTime.UtcNow:HH:mm} S9 wrong order recovers{trace}\n");
        }
        /// <summary>Random launches: 0 stuck, 0 out of the box, every win went through the opened door (the laser fails any pass while it is on).</summary>
        [UnityTest,Timeout(1800000)] public IEnumerator SlimeWanderS9(){var door=default(COgheSlimeDoor);yield return Wander("S9",99,40,()=>{door=door??Mech<COgheSlimeDoor>();return door.Opened>0?null:"won through a door that never opened";});}

        /// <summary>v2 (vent raised): only the last stage is searched again (the first four do not reach the vent).</summary>
        public static bool SkipS9Main=true;
        [UnityTest,Explicit,Timeout(7200000)] public IEnumerator SlimeSearchS9()
        {
            yield return Load("S9");ticksPerFrame=16;var report=new StringBuilder();var a=new List<Shot>();
            if(SkipS9Main){a.AddRange(S9Chain.Take(4).Select(v=>new Shot(v.x,v.y)));report.AppendLine("stages 0-3 skipped: S9Chain[0..3]");}
            else
            {
            yield return Chain("S9",a,report,"0 ram crate A (door opens)",Range(-10,20,5).ToArray(),Range(.2f,1f,.1f).ToArray(),o=>!o.Lost&&o.Pad(0));
            yield return Chain("S9",a,report,"1 over crate A, through the door",Range(20,80,10).ToArray(),Range(.2f,1f,.1f).ToArray(),o=>!o.Lost&&o.Body.x>-.25f&&o.Body.x<.0f&&o.Body.y<-.2f);
            yield return Chain("S9",a,report,"2 ram crate B (laser off)",Range(-10,20,5).ToArray(),Range(.2f,1f,.1f).ToArray(),o=>!o.Lost&&o.Pad(1));
            yield return Chain("S9",a,report,"3 over crate B",Range(20,80,10).ToArray(),Range(.2f,1f,.1f).ToArray(),o=>o.Won||!o.Lost&&o.Body.x>.13f&&o.Body.y<-.2f);
            }
            if(!report.ToString().Contains("won=True"))yield return Chain("S9",a,report,"4 -> exit",Range(0,80,10).ToArray(),Range(.1f,1f,.1f).ToArray(),o=>o.Won);
            report.AppendLine($"CHAIN: {string.Join(", ",a)}");
            if(SkipS9Main){File.WriteAllText($"{Out}/search-coghe.slime.s9.txt",report.ToString());yield break;}
            // wrong order: over crate A first (the door stays shut), back over it, then the chain again from there
            var w=new List<Shot>();
            yield return Chain("S9",w,report,"W0 hop over crate A without ramming (door stays shut)",Range(40,85,5).ToArray(),Range(.3f,1f,.1f).ToArray(),o=>!o.Lost&&!o.Pad(0)&&o.Body.x>-.25f&&o.Body.y<-.2f);
            yield return Chain("S9",w,report,"W1 back over crate A, to the floor left of it",Range(100,150,10).ToArray(),Range(.3f,1f,.1f).ToArray(),o=>!o.Lost&&!o.Pad(0)&&o.Body.x<-.45f&&o.Body.y<-.25f);
            yield return Chain("S9",w,report,"W2 ram crate A",Range(-10,20,5).ToArray(),Range(.2f,1f,.1f).ToArray(),o=>!o.Lost&&o.Pad(0));
            yield return Chain("S9",w,report,"W3 over crate A, through the door",Range(20,80,10).ToArray(),Range(.2f,1f,.1f).ToArray(),o=>!o.Lost&&o.Body.x>-.25f&&o.Body.x<.0f&&o.Body.y<-.2f);
            yield return Chain("S9",w,report,"W4 ram crate B",Range(-10,20,5).ToArray(),Range(.2f,1f,.1f).ToArray(),o=>!o.Lost&&o.Pad(1));
            yield return Chain("S9",w,report,"W5 over crate B",Range(20,80,10).ToArray(),Range(.2f,1f,.1f).ToArray(),o=>o.Won||!o.Lost&&o.Body.x>.13f&&o.Body.y<-.2f);
            yield return Chain("S9",w,report,"W6 -> exit",Range(-10,40,10).ToArray(),Range(.1f,1f,.1f).ToArray(),o=>o.Won);
            report.AppendLine($"WRONG ORDER: {string.Join(", ",w)}");
            File.WriteAllText($"{Out}/search-coghe.slime.s9.txt",report.ToString());
        }

        // ---- S10 · Kho máy (Boss 1) ----------------------------------------------------------------------------------------
        /// <summary>Through the slit, ram the crate (door opens), over it and through the doorway, to the floor under the shaft,
        /// straight up: the shaft and its lid carry the body into the vent (search-coghe.slime.s10.txt v1: 22/50, 70/70, 3/56,
        /// 11/90, 26/40). The clip (ae717829) used this fixed chain.</summary>
        public static readonly Vector2[] S10Chain={new Vector2(0,.6f),new Vector2(10,.2f),new Vector2(70,.9f),new Vector2(30,.7f),new Vector2(90,.5f)};
        /// <summary>Shot 3 (over the crate and the doorway, 3/56) stops anywhere from x −.18 to .00, so one fixed shot 4 cannot
        /// reach the shaft (.55–.75) every time: on 280c54f3, 30°/70 % from −.172 stopped at .546 (missed the wind at 30 fps)
        /// and 30°/80 % from −.005 at .991. Like a player, the solve aims shot 4 by where the body is (70 % from x ≥ −.11,
        /// 80 % from further left; measured .60–.73), then leans the jump into the shaft (80° left of .60, 100° right of .74;
        /// search stage 4: 80°/50 % robust 4, 90°/50 % robust 8). Short hops do not work: 10 % on the floor slides ~.29 m.</summary>
        private IEnumerator SolveS10(int fps,bool retry)
        {
            Time.captureFramerate=fps;ticksPerFrame=Mathf.RoundToInt(1/(Dt*fps));
            try
            {
                yield return Load("S10");var trace=new StringBuilder();
                if(retry)
                {
                    yield return Shoot(new Shot(100,.5f));
                    Assert.IsTrue(slime.PressHud(COgheSlimeControl.Layout(new Rect(0,0,width,height)).Retry.center),"THỬ LẠI");yield return Ticks(.6f);
                    Assert.AreEqual(0,slime.Launches);maxY=float.MinValue;
                }
                IEnumerator Step(float a,float p,string why)
                {
                    var o=new Outcome();yield return Shoot(new Shot(a,p),o);trace.Append($"\n  {why} {a:0.#}°/{p:0.##} -> {State()}");
                    Assert.IsTrue(o.Taken||game.Owner.Completed,$"S10 {why}: launch not taken{trace}");Assert.IsFalse(game.Owner.Lost,$"S10 {why}: lost ({game.Failure}){trace}");
                }
                for(int k=0;k<3;k++)yield return Step(S10Chain[k].x,S10Chain[k].y,$"shot {k+1}");
                Assert.Greater(Body.x,-.25f,"shot 3 cleared the crate");Assert.IsFalse(Mech<COgheSlimeDoor>().Closed,"the door is open");
                yield return Step(30,Body.x>=-.11f?.7f:.8f,"shot 4");
                Assert.That(Body.x,Is.InRange(.50f,.80f),$"shot 4 reached the floor under the shaft{trace}");
                yield return Step(Body.x<.60f?80:Body.x>.74f?100:90,.5f,"up the shaft");
                yield return Ticks(.6f);
                Assert.IsTrue(game.Owner.Completed,$"S10 boss 1{(retry?" after retry":"")} at {fps} fps did not win{trace}");
                Assert.AreEqual(32,game.Matter.EscapedCount,"every particle went through the vent");
                File.AppendAllText($"{Out}/solves.txt",$"{DateTime.UtcNow:HH:mm} S10 boss 1{(retry?" AFTER RETRY":"")} {fps}fps launches={slime.Launches}{trace}\n");
            }
            finally{Time.captureFramerate=0;ticksPerFrame=2;}
            Assert.AreEqual("1",Pads(),"the crate is on its pad");Assert.IsFalse(Mech<COgheSlimeDoor>().Closed,"the door is open");
            Assert.Greater(Mech<COgheSlimeFan>().Carried,.5f,"the shaft carried the body up");Assert.Greater(maxY,.85f,"it rode up to the top ledge");
        }
        [UnityTest,Timeout(900000)] public IEnumerator SlimeS10Solves60(){yield return SolveS10(60,false);}
        [UnityTest,Timeout(900000)] public IEnumerator SlimeS10Solves30(){yield return SolveS10(30,false);}
        [UnityTest,Timeout(900000)] public IEnumerator SlimeS10SolvesAfterRetry60(){yield return SolveS10(60,true);}
        [UnityTest,Timeout(900000)] public IEnumerator SlimeS10SolvesAfterRetry30(){yield return SolveS10(30,true);}
        /// <summary>Random launches: 0 stuck, 0 out of the box; every win rode the shaft after the door opened.</summary>
        [UnityTest,Timeout(3600000)] public IEnumerator SlimeWanderS10()
        {
            var door=default(COgheSlimeDoor);var fan=default(COgheSlimeFan);
            yield return Wander("S10",1010,60,()=>{door=door??Mech<COgheSlimeDoor>();fan=fan??Mech<COgheSlimeFan>();return door.Opened>0&&fan.Carried>.3f?null:$"door opened {door.Opened}, carried {fan.Carried:F2}";});
        }
        [UnityTest,Explicit,Timeout(7200000)] public IEnumerator SlimeSearchS10()
        {
            yield return Load("S10");ticksPerFrame=16;var report=new StringBuilder();var a=new List<Shot>();
            yield return Chain("S10",a,report,"0 spawn -> through the slit",Range(-5,15,5).ToArray(),Range(.1f,1f,.1f).ToArray(),o=>!o.Lost&&o.Body.x>-.56f);
            yield return Chain("S10",a,report,"1 ram the crate (door opens)",Range(-10,20,5).ToArray(),Range(.1f,1f,.1f).ToArray(),o=>!o.Lost&&o.Pad(0));
            yield return Chain("S10",a,report,"2 over the crate, through the doorway",Range(20,80,10).ToArray(),Range(.3f,1f,.1f).ToArray(),o=>!o.Lost&&o.Body.x>.03f&&o.Body.y<-.2f);
            yield return Chain("S10",a,report,"3 -> the floor under the shaft",Range(0,80,10).ToArray(),Range(.1f,1f,.1f).ToArray(),o=>!o.Lost&&(o.Body.x>.58f&&o.Body.x<.72f&&o.Body.y<-.2f||o.Body.y>.86f&&o.Body.x>.9f));
            yield return Chain("S10",a,report,"4 up the shaft onto the top ledge",Range(80,100,5).ToArray(),Range(.1f,.8f,.1f).ToArray(),o=>o.Won||!o.Lost&&o.Body.y>.86f&&o.Body.x>.9f);
            if(!report.ToString().Contains("won=True"))yield return Chain("S10",a,report,"5 -> exit",Range(-20,40,10).ToArray(),Range(.1f,1f,.1f).ToArray(),o=>o.Won);
            report.AppendLine($"CHAIN: {string.Join(", ",a)}");
            // no shortcut: from the zone-3 floor (shaft off-centre) and from the top of the latched crate, nothing reaches the
            // top ledge or the exit without riding the shaft
            if(a.Count>=3)
            {
                var noWind=new List<Outcome>();
                yield return Stage("SHORTCUT? zone 3 floor -> top ledge / exit without the wind",a.Take(3).ToList(),Range(20,90,5).ToArray(),F(.7f,.85f,1f),o=>(o.Won||o.Body.y>.86f)&&o.Carried<.05f,noWind,report);
            }
            File.WriteAllText($"{Out}/search-coghe.slime.s10.txt",report.ToString());
        }

        // ---- S15 · Ba cổng -----------------------------------------------------------------------------------------------
        /// <summary>Ram crate 1 (laser off), over it (past the laser), ram crate 2 (door 2 opens), over it, through door 2, over
        /// crate 3 to its far side, ram it back leftward (door 3 opens), through door 3, into the vent (search 03/12: 25/25,
        /// 18/48, 25/25, 9/48, 71/90, 29/48, 25/25, 62/64, 18/90).</summary>
        public static readonly Vector2[] S15Chain={new Vector2(10,.3f),new Vector2(60,.8f),new Vector2(10,.3f),new Vector2(70,.9f),new Vector2(30,.3f),new Vector2(70,.9f),new Vector2(180,.3f),new Vector2(20,.4f),new Vector2(40,.6f)};
        private IEnumerator SolveS15(int fps,bool retry)
        {
            if(retry)yield return SolveAfterRetry("S15","three gates",S15Chain,fps);else yield return SolveAt("S15","three gates",S15Chain,fps);
            Assert.AreEqual("111",Pads(),"three crates on their pads");Assert.IsFalse(Mech<COgheSlimeLaser>().On,"laser off");
            Assert.IsTrue(Mechs<COgheSlimeDoor>().All(d=>!d.Closed),"both doors open");
        }
        [UnityTest,Timeout(900000)] public IEnumerator SlimeS15Solves60(){yield return SolveS15(60,false);}
        [UnityTest,Timeout(900000)] public IEnumerator SlimeS15Solves30(){yield return SolveS15(30,false);}
        [UnityTest,Timeout(900000)] public IEnumerator SlimeS15SolvesAfterRetry60(){yield return SolveS15(60,true);}
        [UnityTest,Timeout(900000)] public IEnumerator SlimeS15SolvesAfterRetry30(){yield return SolveS15(30,true);}
        /// <summary>Random launches: 0 stuck, 0 out of the box; every win went through both doors after they opened.</summary>
        [UnityTest,Timeout(3600000)] public IEnumerator SlimeWanderS15()
        {
            yield return Wander("S15",1515,60,()=>{var d=Mechs<COgheSlimeDoor>();return d.All(x=>x.Opened>0)?null:$"won with doors opened {string.Join("/",d.Select(x=>x.Opened))}";});
        }
        [UnityTest,Explicit,Timeout(7200000)] public IEnumerator SlimeSearchS15()
        {
            yield return Load("S15");ticksPerFrame=16;var report=new StringBuilder();var a=new List<Shot>();
            float[] ramA=Range(-5,15,5).ToArray(),ramP=Range(.2f,.6f,.1f).ToArray(),hopA=Range(30,80,10).ToArray(),hopP=Range(.3f,1f,.1f).ToArray();
            yield return ChainA("S15",a,report,"0 ram crate 1 (laser off)",ramA,ramP,o=>!o.Lost&&o.Pad(0));
            yield return ChainA("S15",a,report,"1 over crate 1",hopA,hopP,o=>!o.Lost&&o.Body.x>-.84f&&o.Body.x<-.52f&&o.Body.y<-.2f);
            if(!(LastBodyX>-.66f))yield return ChainA("S15",a,report,"1b past the laser",Range(-5,40,5).ToArray(),Range(.2f,1f,.1f).ToArray(),o=>!o.Lost&&o.Body.x>-.66f&&o.Body.x<-.52f&&o.Body.y<-.2f);
            yield return ChainA("S15",a,report,"2 ram crate 2 (door 2 opens)",ramA,ramP,o=>!o.Lost&&o.Pad(1));
            yield return ChainA("S15",a,report,"3 over crate 2",hopA,hopP,o=>!o.Lost&&o.Body.x>-.34f&&o.Body.x<.24f&&o.Body.y<-.2f);
            if(!(LastBodyX>-.07f))yield return ChainA("S15",a,report,"3b through door 2",Range(-5,40,5).ToArray(),Range(.2f,1f,.1f).ToArray(),o=>!o.Lost&&o.Body.x>-.07f&&o.Body.x<.24f&&o.Body.y<-.2f);
            yield return ChainA("S15",a,report,"4 over crate 3 (to its far side)",hopA,hopP,o=>!o.Lost&&!o.Pad(2)&&o.Body.x>.36f&&o.Body.x<.56f&&o.Body.y<-.2f);
            yield return ChainA("S15",a,report,"5 ram crate 3 back (door 3 opens)",Range(165,185,5).ToArray(),ramP,o=>!o.Lost&&o.Pad(2));
            yield return ChainA("S15",a,report,"6 through door 3",Range(-10,60,10).ToArray(),hopP,o=>o.Won||!o.Lost&&o.Body.x>.62f);
            if(!LastWon)yield return ChainA("S15",a,report,"7 -> exit",Range(0,80,10).ToArray(),Range(.1f,1f,.1f).ToArray(),o=>o.Won);
            report.AppendLine($"CHAIN: {string.Join(", ",a)}");
            File.WriteAllText($"{Out}/search-coghe.slime.s15.txt",report.ToString());
        }

        // ---- S17 · Nhà nhiều tầng ----------------------------------------------------------------------------------------
        /// <summary>Way 1 (ram): through the slit, onto the right wall, up through hole A, onto slab A, ram the crate leftward
        /// (door opens), over the crate, through the doorway, onto the left wall, up through hole B, across storey 3, exit
        /// (v2 search 03/12: 16/50, 22/56, 21/63, 27/42, 30/30, 11/48, 47/54, 22/80, 18/56, 66/99).</summary>
        public static readonly Vector2[] S17Ram={new Vector2(10,.7f),new Vector2(50,.7f),new Vector2(90,.9f),new Vector2(140,.2f),new Vector2(185,.2f),new Vector2(120,.9f),new Vector2(175,.5f),new Vector2(140,.9f),new Vector2(90,.9f),new Vector2(92,.3f)};
        /// <summary>Way 2 (squeeze), to the branch's end: over the crate without ramming it, under the shut door (v2 search: 26/48, 34/50).</summary>
        public static readonly Vector2[] S17Squeeze={new Vector2(10,.7f),new Vector2(50,.7f),new Vector2(90,.9f),new Vector2(140,.2f),new Vector2(120,.6f),new Vector2(185,.5f)};
        /// <summary>After the squeeze: the ram way's last three shots (left wall, up through hole B, exit).</summary>
        public static readonly Vector2[] S17SqueezeFinish={new Vector2(140,.9f),new Vector2(90,.9f),new Vector2(92,.3f)};
        private IEnumerator SolveS17(int fps,bool retry)
        {
            if(retry)yield return SolveAfterRetry("S17","ram way",S17Ram,fps);else yield return SolveAt("S17","ram way",S17Ram,fps);
            Assert.AreEqual("1",Pads());Assert.IsFalse(Mech<COgheSlimeDoor>().Closed);Assert.Greater(maxY,.88f,"it climbed to storey 3");
        }
        [UnityTest,Timeout(900000)] public IEnumerator SlimeS17Solves60(){yield return SolveS17(60,false);}
        [UnityTest,Timeout(900000)] public IEnumerator SlimeS17Solves30(){yield return SolveS17(30,false);}
        [UnityTest,Timeout(900000)] public IEnumerator SlimeS17SolvesAfterRetry60(){yield return SolveS17(60,true);}
        [UnityTest,Timeout(900000)] public IEnumerator SlimeS17SolvesAfterRetry30(){yield return SolveS17(30,true);}
        /// <summary>The branch: the other way through storey 2 is to squeeze under the shut door (crate never rammed).</summary>
        [UnityTest,Timeout(900000)] public IEnumerator SlimeS17SqueezeUnderTheShutDoor()
        {
            yield return Load("S17");var door=Mech<COgheSlimeDoor>();var trace=new StringBuilder();float flat=9;
            perTick=()=>{var b=Body;if(b.x>-.23f&&b.x<-.17f&&b.y>.29f&&b.y<.40f)flat=Mathf.Min(flat,BodyHeight());};
            try{foreach(var v in S17Squeeze){var o=new Outcome();yield return Shoot(new Shot(v.x,v.y),o);trace.Append($"\n  {v} -> {State()}");Assert.IsTrue(o.Taken,"taken"+trace);Assert.IsFalse(game.Owner.Lost,"lost"+trace);}}
            finally{perTick=null;}
            Assert.IsTrue(door.Closed,"the door never opened"+trace);Assert.AreEqual("0",Pads(),"the crate was never rammed"+trace);
            Assert.Less(Body.x,-.24f,"on the far side of the door (storey 2)"+trace);Assert.Greater(Body.y,.29f);Assert.Less(Body.y,.40f);
            Assert.Less(flat,.045f,$"it squeezed (lowest height under the door {flat*100:F1} cm)");
            File.AppendAllText($"{Out}/solves.txt",$"{DateTime.UtcNow:HH:mm} S17 squeeze under the shut door, lowest {flat*100:F1} cm{trace}\n");
        }
        [UnityTest,Timeout(900000)] public IEnumerator SlimeS17SqueezeWaySolves()
        {
            yield return Load("S17");var door=Mech<COgheSlimeDoor>();var trace=new StringBuilder();
            foreach(var v in S17Squeeze.Concat(S17SqueezeFinish)){var o=new Outcome();yield return Shoot(new Shot(v.x,v.y),o);trace.Append($"\n  {v} -> {State()}");Assert.IsTrue(o.Taken,"taken"+trace);Assert.IsFalse(game.Owner.Lost,"lost"+trace);if(game.Owner.Completed)break;}
            Assert.IsTrue(game.Owner.Completed,"squeeze way reached the exit"+trace);Assert.AreEqual("0",Pads(),"the crate was never rammed"+trace);Assert.AreEqual(0,door.Opened,"the door never opened"+trace);
            File.AppendAllText($"{Out}/solves.txt",$"{DateTime.UtcNow:HH:mm} S17 squeeze way solves{trace}\n");
        }
        [UnityTest,Timeout(3600000)] public IEnumerator SlimeWanderS17(){yield return Wander("S17",1717,60,()=>maxY>.88f?null:$"won below storey 3 (highest {maxY:F2})");}
        [UnityTest,Explicit,Timeout(7200000)] public IEnumerator SlimeSearchS17()
        {
            // v2 geometry: storeys 55 cm, slit wall x .40, door x −.20 (slit under it), exit high in the left wall (y 1.20)
            yield return Load("S17");ticksPerFrame=16;var report=new StringBuilder();var a=new List<Shot>();
            bool OnSlabA(Outcome o)=>!o.Lost&&o.Body.y>.30f&&o.Body.y<.38f;
            yield return ChainA("S17",a,report,"0 through the slit (storey 1)",Range(-5,15,5).ToArray(),Range(.1f,1f,.1f).ToArray(),o=>!o.Lost&&o.Body.x>.45f&&o.Body.y<-.2f);
            yield return ChainA("S17",a,report,"1 onto the right wall (storey 1)",Range(20,80,10).ToArray(),Range(.3f,1f,.1f).ToArray(),o=>!o.Lost&&o.Body.x>.90f&&o.Body.y>-.20f&&o.Body.y<.24f);
            yield return ChainA("S17",a,report,"2 up the right wall, through hole A (storey 2)",Range(84,100,2).ToArray(),Range(.4f,1f,.1f).ToArray(),o=>!o.Lost&&o.Body.y>.30f&&o.Body.y<.84f);
            if(!(lastChosen!=null&&OnSlabA(lastChosen)))yield return ChainA("S17",a,report,"2b onto slab A (storey 2 floor)",Range(110,170,10).ToArray(),Range(.1f,.6f,.1f).ToArray(),o=>OnSlabA(o)&&o.Body.x>.50f);
            int branch=a.Count;
            var w=new List<Shot>(a);
            yield return ChainA("S17",w,report,"W1 ram the crate leftward (door opens)",Range(170,190,5).ToArray(),Range(.1f,.6f,.1f).ToArray(),o=>!o.Lost&&o.Pad(0));
            yield return ChainA("S17",w,report,"W1 over the crate",Range(110,160,10).ToArray(),Range(.3f,1f,.1f).ToArray(),o=>OnSlabA(o)&&o.Body.x<.34f);
            if(!(LastBodyX<-.24f))yield return ChainA("S17",w,report,"W1 through the open doorway",Range(170,195,5).ToArray(),Range(.2f,1f,.1f).ToArray(),o=>OnSlabA(o)&&o.Body.x<-.24f);
            yield return ChainA("S17",w,report,"W1 onto the left wall (storey 2)",Range(130,175,5).ToArray(),Range(.3f,1f,.1f).ToArray(),o=>!o.Lost&&o.Body.x<-.90f&&o.Body.y>.32f&&o.Body.y<.84f);
            yield return ChainA("S17",w,report,"W1 up the left wall, through hole B",Range(84,98,2).ToArray(),Range(.4f,1f,.1f).ToArray(),o=>o.Won||!o.Lost&&o.Body.y>.90f&&o.Body.x<-.85f);
            if(!LastWon)yield return ChainA("S17",w,report,"W1 -> exit (up the wall)",Range(80,100,2).ToArray(),Range(.2f,1f,.1f).ToArray(),o=>o.Won);
            report.AppendLine($"WAY RAM: {string.Join(", ",w)}");
            var q=new List<Shot>(a.Take(branch));
            yield return ChainA("S17",q,report,"W2 over the crate without ramming",Range(110,160,10).ToArray(),Range(.3f,1f,.1f).ToArray(),o=>OnSlabA(o)&&!o.Pad(0)&&o.Body.x<.34f&&o.Body.x>-.17f);
            yield return ChainA("S17",q,report,"W2 squeeze under the shut door",Range(170,190,5).ToArray(),Range(.1f,1f,.1f).ToArray(),o=>OnSlabA(o)&&!o.Pad(0)&&o.Body.x<-.24f);
            report.AppendLine($"WAY SQUEEZE (to the left part of storey 2): {string.Join(", ",q)}");
            File.WriteAllText($"{Out}/search-coghe.slime.s17.txt",report.ToString());
        }

        // ---- S19 · Hai lối lớn ---------------------------------------------------------------------------------------------
        /// <summary>Upper way (v3): floor onto L1, bank off the green face onto the wall ledge, onto the gallery, along it, into the
        /// updraft (its lid sets the body over the chamber wall), into the vent (search v3 03/12: 6/96, 6/156, 6/90, 2/40, 22/72, 7/35).</summary>
        public static readonly Vector2[] S19Upper={new Vector2(100,.9f),new Vector2(40,.95f),new Vector2(75,.95f),new Vector2(30,.9f),new Vector2(50,.7f),new Vector2(20,.7f)};
        /// <summary>Lower way: ram the crate (door opens), over it, through the doorway, through the slit, into the vent (search v2
        /// 03/12: 31/36, 30/56, 6/36, 44/60, 5/35).</summary>
        public static readonly Vector2[] S19Lower={new Vector2(10,.4f),new Vector2(70,.5f),new Vector2(0,.9f),new Vector2(10,.4f),new Vector2(20,.7f)};
        private IEnumerator SolveS19(bool upper,int fps,bool retry)
        {
            var shots=upper?S19Upper:S19Lower;string label=upper?"upper (stick + bounce + wind)":"lower (crate + door + slit)";
            if(retry)yield return SolveAfterRetry("S19",label,shots,fps);else yield return SolveAt("S19",label,shots,fps);
            if(upper){Assert.Greater(Mech<COgheSlimeFan>().Carried,.3f,"the updraft carried the body");Assert.Greater(maxY,.84f,"over the gallery");}
            else{Assert.AreEqual("1",Pads(),"the crate is on its pad");Assert.IsFalse(Mech<COgheSlimeDoor>().Closed,"the door is open");Assert.Less(maxY,.05f,"stayed in the corridor");}
        }
        [UnityTest,Timeout(900000)] public IEnumerator SlimeS19Upper60(){yield return SolveS19(true,60,false);}
        [UnityTest,Timeout(900000)] public IEnumerator SlimeS19Upper30(){yield return SolveS19(true,30,false);}
        [UnityTest,Timeout(900000)] public IEnumerator SlimeS19UpperAfterRetry60(){yield return SolveS19(true,60,true);}
        [UnityTest,Timeout(900000)] public IEnumerator SlimeS19UpperAfterRetry30(){yield return SolveS19(true,30,true);}
        /// <summary>Random launches: 0 stuck, 0 out of the box; every win took one of the two ways (the updraft carried the body,
        /// or the door opened).</summary>
        [UnityTest,Timeout(3600000)] public IEnumerator SlimeWanderS19()
        {
            var door=default(COgheSlimeDoor);var fan=default(COgheSlimeFan);
            yield return Wander("S19",1919,60,()=>{door=door??Mech<COgheSlimeDoor>();fan=fan??Mech<COgheSlimeFan>();return fan.Carried>.3f||door.Opened>0?null:$"won with no way: door opened {door.Opened}, carried {fan.Carried:F2}";});
        }
        [UnityTest,Timeout(900000)] public IEnumerator SlimeS19Lower60(){yield return SolveS19(false,60,false);}
        [UnityTest,Timeout(900000)] public IEnumerator SlimeS19Lower30(){yield return SolveS19(false,30,false);}
        [UnityTest,Timeout(900000)] public IEnumerator SlimeS19LowerAfterRetry60(){yield return SolveS19(false,60,true);}
        [UnityTest,Timeout(900000)] public IEnumerator SlimeS19LowerAfterRetry30(){yield return SolveS19(false,30,true);}
        /// <summary>v2 search 03/12 stopped at "along the gallery": its bar (y > .86) was over the body on the gallery (.855–.86).
        /// This resumes the upper way from the gallery (prefix UP 0–2: 6/96, 4/156, 4/90).</summary>
        [UnityTest,Explicit,Timeout(7200000)] public IEnumerator SlimeSearchS19Up()
        {
            yield return Load("S19");ticksPerFrame=16;var report=new StringBuilder();var up=new List<Shot>{new Shot(100,.9f),new Shot(50,.95f),new Shot(70,.95f)};
            report.AppendLine($"prefix from search v2: {string.Join(", ",up)}");
            yield return ChainA("S19up",up,report,"UP 2b along the gallery (right half)",Range(10,50,5).ToArray(),Range(.5f,1f,.1f).ToArray(),o=>!o.Lost&&o.Body.y>.84f&&o.Body.x>.15f&&o.Body.x<.60f);
            yield return ChainA("S19up",up,report,"UP 3 gallery -> updraft -> chamber",Range(0,70,10).ToArray(),Range(.2f,1f,.1f).ToArray(),o=>o.Won||!o.Lost&&o.Body.x>.86f);
            if(!LastWon)yield return ChainA("S19up",up,report,"UP 4 -> exit",Range(-30,30,10).ToArray(),Range(.1f,.9f,.2f).ToArray(),o=>o.Won);
            report.AppendLine($"WAY UP: {string.Join(", ",up)}");
            var t=new List<Outcome>();if(up.Count>3)yield return Stage("SHORTCUT? right half of the gallery -> chamber without the wind",up.Take(4).ToList(),Range(0,90,10).ToArray(),F(.6f,.8f,1f),o=>(o.Won||o.Body.x>.86f)&&o.Carried<.05f,t,report);
            File.WriteAllText($"{Out}/search-coghe.slime.s19up.txt",report.ToString());
        }
        [UnityTest,Explicit,Timeout(7200000)] public IEnumerator SlimeSearchS19()
        {
            yield return Load("S19");ticksPerFrame=16;var report=new StringBuilder();
            var up=new List<Shot>();
            yield return ChainA("S19",up,report,"UP 0 floor -> L1",Range(95,150,5).ToArray(),Range(.3f,1f,.1f).ToArray(),o=>!o.Lost&&o.Body.x<-1.12f&&o.Body.y>.14f&&o.Body.y<.36f);
            yield return ChainA("S19",up,report,"UP 1 L1 -bank-> the ledge or L2",Range(30,85,5).ToArray(),Range(.4f,1f,.05f).ToArray(),o=>!o.Lost&&o.Body.x<-1.04f&&o.Body.y>.37f&&o.Body.y<.66f&&o.Bounces>=1);
            yield return ChainA("S19",up,report,"UP 2 L2 -> gallery",Range(40,85,5).ToArray(),Range(.6f,1f,.05f).ToArray(),o=>!o.Lost&&o.Body.y>.84f&&o.Body.x>-.84f);
            if(LastBodyX<.20f)yield return ChainA("S19",up,report,"UP 2b along the gallery (right half)",Range(0,40,10).ToArray(),Range(.2f,.9f,.1f).ToArray(),o=>!o.Lost&&o.Body.y>.84f&&o.Body.x>.20f&&o.Body.x<.60f);
            yield return ChainA("S19",up,report,"UP 3 gallery -> updraft -> chamber",Range(0,70,10).ToArray(),Range(.2f,1f,.1f).ToArray(),o=>o.Won||!o.Lost&&o.Body.x>.86f);
            if(!LastWon)yield return ChainA("S19",up,report,"UP 4 -> exit",Range(-30,30,10).ToArray(),Range(.1f,.9f,.2f).ToArray(),o=>o.Won);
            report.AppendLine($"UP: {string.Join(", ",up)}");
            var low=new List<Shot>();bool lowToo=false;   // v3 changed only the left wall; LOW (v2: 5 shots, 4/4 proofs) is re-proved by its tests
            if(lowToo){
            yield return ChainA("S19",low,report,"LOW 0 ram the crate (door opens)",Range(-10,20,10).ToArray(),Range(.2f,1f,.1f).ToArray(),o=>!o.Lost&&o.Pad(0));
            if(low.Count==0)
            {
                yield return ChainA("S19",low,report,"LOW 0a into the corridor, left of the crate",Range(-10,20,10).ToArray(),Range(.2f,1f,.1f).ToArray(),o=>!o.Lost&&o.Body.x>-.84f&&o.Body.x<-.66f&&o.Body.y<-.2f);
                yield return ChainA("S19",low,report,"LOW 0b ram the crate",Range(-10,20,10).ToArray(),Range(.1f,.6f,.1f).ToArray(),o=>!o.Lost&&o.Pad(0));
            }
            yield return ChainA("S19",low,report,"LOW 1 over the crate",Range(20,80,10).ToArray(),Range(.3f,1f,.1f).ToArray(),o=>!o.Lost&&o.Body.x>-.53f&&o.Body.y<-.2f);
            if(!(LastBodyX>.47f))yield return ChainA("S19",low,report,"LOW 2 through the doorway",Range(-10,20,10).ToArray(),Range(.2f,1f,.1f).ToArray(),o=>!o.Lost&&o.Body.x>.47f&&o.Body.y<-.2f);
            yield return ChainA("S19",low,report,"LOW 3 through the slit",Range(-10,15,5).ToArray(),Range(.1f,1f,.1f).ToArray(),o=>o.Won||!o.Lost&&o.Body.x>.86f);
            if(!LastWon)yield return ChainA("S19",low,report,"LOW 4 -> exit",Range(-30,30,10).ToArray(),Range(.1f,.9f,.2f).ToArray(),o=>o.Won);
            report.AppendLine($"LOW: {string.Join(", ",low)}");}
            // shortcuts (each table should have 0 successes)
            var t=new List<Outcome>();
            yield return Stage("SHORTCUT? floor onto the ledge or L2 (bounce or not)",new Shot[0],Range(40,140,4).ToArray(),F(.8f,.9f,1f),o=>!o.Lost&&o.Body.x<-1.04f&&o.Body.y>.36f,t,report);
            if(up.Count>0){t=new List<Outcome>();yield return Stage("SHORTCUT? L1 onto the ledge, L2 or the gallery (no bounce)",up.Take(1).ToList(),Range(40,140,5).ToArray(),F(.7f,.85f,1f),o=>!o.Lost&&o.Bounces==0&&(o.Body.x<-1.04f&&o.Body.y>.36f||o.Body.y>.86f&&o.Body.x>-.84f),t,report);}
            if(up.Count>2){t=new List<Outcome>();yield return Stage("SHORTCUT? gallery -> chamber without the wind",up.Take(3).ToList(),Range(0,90,10).ToArray(),F(.6f,.8f,1f),o=>(o.Won||o.Body.x>.86f)&&o.Carried<.05f,t,report);}
            File.WriteAllText($"{Out}/search-coghe.slime.s19.txt",report.ToString());
        }

        // ---- S20 · Trung tâm (Boss 2) --------------------------------------------------------------------------------------
        /// <summary>Slit, ram (door opens), over the crate, through the doorway, under the pillar into the gap, onto L1 (the
        /// pillar's face), bank off the green shelf face onto L2, from L2 over the shelf's edge into the updraft: the lid sets the
        /// body on the top ledge and into the vent (search v1/v4/v5 03/12: 22/45, 40/40, 9/48, 45/45, 51/72, 4/60, 8/91, 9/154).</summary>
        public static readonly Vector2[] S20Chain={new Vector2(5,.6f),new Vector2(10,.2f),new Vector2(70,.9f),new Vector2(20,.3f),new Vector2(5,.6f),new Vector2(100,.9f),new Vector2(50,.9f),new Vector2(75,.9f)};
        private IEnumerator SolveS20(int fps,bool retry)
        {
            if(retry)yield return SolveAfterRetry("S20","boss 2",S20Chain,fps);else yield return SolveAt("S20","boss 2",S20Chain,fps);
            Assert.AreEqual("1",Pads(),"the crate is on its pad");Assert.IsFalse(Mech<COgheSlimeDoor>().Closed,"the door is open");
            Assert.Greater(Mech<COgheSlimeFan>().Carried,.3f,"the updraft carried the body");Assert.Greater(slime.Bounces,0,"it banked off the green face");
        }
        [UnityTest,Timeout(900000)] public IEnumerator SlimeS20Solves60(){yield return SolveS20(60,false);}
        [UnityTest,Timeout(900000)] public IEnumerator SlimeS20Solves30(){yield return SolveS20(30,false);}
        [UnityTest,Timeout(900000)] public IEnumerator SlimeS20SolvesAfterRetry60(){yield return SolveS20(60,true);}
        [UnityTest,Timeout(900000)] public IEnumerator SlimeS20SolvesAfterRetry30(){yield return SolveS20(30,true);}
        /// <summary>Random launches: 0 stuck, 0 out of the box; every win opened the door and rode the updraft.</summary>
        [UnityTest,Timeout(3600000)] public IEnumerator SlimeWanderS20()
        {
            var door=default(COgheSlimeDoor);var fan=default(COgheSlimeFan);
            yield return Wander("S20",2020,60,()=>{door=door??Mech<COgheSlimeDoor>();fan=fan??Mech<COgheSlimeFan>();return door.Opened>0&&fan.Carried>.3f?null:$"door opened {door.Opened}, carried {fan.Carried:F2}";});
        }
        /// <summary>Diagnosis (search v2: L1 -> L2 bank 0/77): where a throw from L1 comes back to the shelf's face.</summary>
        [UnityTest,Explicit,Timeout(3600000)] public IEnumerator SlimeProbeS20Bank()
        {
            yield return Load("S20");ticksPerFrame=16;var sb=new StringBuilder();
            var prefix=new List<Shot>{new Shot(5,.6f),new Shot(10,.2f),new Shot(70,.9f),new Shot(20,.3f),new Shot(10,.4f),new Shot(75,.9f)};
            foreach(var v in new[]{new Vector2(110,.95f),new Vector2(120,1f),new Vector2(125,.95f),new Vector2(130,.9f),new Vector2(130,1f),new Vector2(140,.95f)})
            {
                var o=new Outcome();yield return Replay(prefix,null,o);var start=Body;
                float minX=9,top=-9,backY=float.NaN,backT=0,t=0;var path=new StringBuilder();int k=0;
                perTick=()=>{t+=Dt;var b=Body;minX=Mathf.Min(minX,b.x);top=Mathf.Max(top,b.y);if(minX<.45f&&b.x>.55f&&float.IsNaN(backY)){backY=b.y;backT=t;}if(++k%30==0)path.Append($" ({b.x:F2},{b.y:F2})");};
                var c=new Outcome();yield return Shoot(new Shot(v.x,v.y),c);perTick=null;
                sb.AppendLine($"{v.x}°/{v.y}: start {start:F3} minX {minX:F3} top {top:F3} back at face y {backY:F3} t {backT:F2} bounces {slime.Bounces} end {Body:F3}\n   path{path}");
            }
            File.WriteAllText($"{Out}/probe-s20-bank.txt",sb.ToString());
        }
        [UnityTest,Explicit,Timeout(7200000)] public IEnumerator SlimeSearchS20()
        {
            // v5: the room is .50 lower (floor −.80; heights below are v4's minus .50). v4 (S8's layout: bands on the pillar's right face, the shelf's face green, the target the shelf top). Zones 1–2 are
            // unchanged since v1 (search 03/12: 22/45, 40/40, 9/48, 45/45): their four shots are the prefix.
            yield return Load("S20");ticksPerFrame=16;var report=new StringBuilder();var a=new List<Shot>{new Shot(5,.6f),new Shot(10,.2f),new Shot(70,.9f),new Shot(20,.3f),new Shot(5,.6f),new Shot(100,.9f),new Shot(50,.9f)};
            // v5 starts at stage 6 with v4's prefix (3b 51/72, L1 4/60, bank 8/91: the room only moved down .50)
            report.AppendLine($"prefix from search v1 + v4: {string.Join(", ",a)}");bool full=false;
            if(full)yield return ChainA("S20",a,report,"3b under the pillar into the gap",Range(-5,30,5).ToArray(),Range(.2f,1f,.1f).ToArray(),o=>!o.Lost&&o.Body.x>.42f&&o.Body.x<.60f&&o.Body.y<-.7f);
            if(full)yield return ChainA("S20",a,report,"4 onto L1 (the pillar's face)",Range(85,130,5).ToArray(),Range(.5f,1f,.1f).ToArray(),o=>!o.Lost&&o.Body.x<.48f&&o.Body.y>-.36f&&o.Body.y<-.14f);
            if(full)yield return ChainA("S20",a,report,"5 L1 -bank-> L2",Range(20,80,5).ToArray(),Range(.4f,1f,.1f).ToArray(),o=>!o.Lost&&o.Body.x<.48f&&o.Body.y>-.14f&&o.Body.y<.16f&&o.Bounces>=1);
            yield return ChainA("S20",a,report,"6 L2 -> the shelf top (or straight into the updraft)",Range(20,85,5).ToArray(),Range(.5f,1f,.05f).ToArray(),o=>o.Won||!o.Lost&&(o.Body.y>.35f&&o.Body.x>.62f||o.Carried>.3f&&o.Body.y>.35f));
            yield return ChainA("S20",a,report,"7 shelf -> updraft -> top ledge",Range(0,120,10).ToArray(),Range(.1f,.9f,.2f).ToArray(),o=>o.Won||!o.Lost&&o.Body.y>1.14f&&o.Body.x>1.18f);
            if(!LastWon)yield return ChainA("S20",a,report,"8 -> exit",Range(-20,40,10).ToArray(),Range(.1f,.9f,.2f).ToArray(),o=>o.Won);
            report.AppendLine($"CHAIN: {string.Join(", ",a)}");
            var t=new List<Outcome>();
            // chain indices (v4): 0 slit, 1 ram, 2 over, 3 door, 4 under the pillar, 5 L1, 6 bank, 7 shelf top, 8 updraft
            if(a.Count>5){yield return Stage("SHORTCUT? the gap's floor onto L2 or the shelf (bounce or not)",a.Take(5).ToList(),Range(20,160,5).ToArray(),F(.8f,.9f,1f),o=>!o.Lost&&o.Body.y>-.14f,t,report);}
            if(a.Count>6){t=new List<Outcome>();yield return Stage("SHORTCUT? L1 straight up to L2 (no bounce) or onto the shelf",a.Take(6).ToList(),Range(40,130,5).ToArray(),F(.7f,.85f,1f),o=>!o.Lost&&(o.Bounces==0&&o.Body.y>-.14f||o.Body.y>.35f),t,report);}
            if(a.Count>8){t=new List<Outcome>();yield return Stage("SHORTCUT? shelf -> top ledge without the wind",a.Take(8).ToList(),Range(40,140,10).ToArray(),F(.7f,.85f,1f),o=>(o.Won||o.Body.y>1.14f)&&o.Carried<.05f,t,report);}
            File.WriteAllText($"{Out}/search-coghe.slime.s20.txt",report.ToString());
        }
            // ---- clips (Explicit): one per lane A room, the proven route through the pointer path (COgheSlimeTrialClips) ---------
        private IEnumerator ClipRoute(string key,string header,Vector2[] shots,string[] captions,string first)
        {
            yield return StartClip(key,key);Caption(first);yield return Ticks(1.2f);
            for(int i=0;i<shots.Length&&!game.Owner.Completed;i++){Caption(captions[i]);yield return ClipLaunch(shots[i]);Assert.IsFalse(game.Owner.Lost,$"{key} clip lost at shot {i}: {State()}");}
            yield return Ticks(1.4f);Assert.IsTrue(game.Owner.Completed,$"{key} clip ends with the win: {State()}");
            Caption($"Thoát. {slime.Launches} cú bật.");yield return Ticks(1.2f);EndClip(header);
        }
        [UnityTest,Explicit,Timeout(1800000)] public IEnumerator SlimeClipS9()=>ClipRoute("S9","S9 · Hai thùng: thùng A mở cửa, thùng B tắt laser",S9Chain,
            new[]{"Húc thùng A lên nút: cửa xám mở","Nhảy qua thùng A, qua cửa","Húc thùng B: laser tắt","Nhảy qua thùng B","Bật vào lỗ thoát"},"Cửa xám kín trần, nối dây vàng với nút dưới thùng A");
        [UnityTest,Explicit,Timeout(1800000)] public IEnumerator SlimeClipS10()=>ClipRoute("S10","S10 · Kho máy (Boss 1): khe, thùng + cửa, cột gió",S10Chain,
            new[]{"Ném thấp, dẹp người chui qua khe","Húc thùng lên nút: cửa mở","Qua thùng, qua cửa","Tới sàn dưới cột gió","Bật thẳng lên: gió + nắp đưa vào lỗ cao"},"Ba vùng, mỗi vùng dễ hơn màn gốc");
        [UnityTest,Explicit,Timeout(1800000)] public IEnumerator SlimeClipS15()=>ClipRoute("S15","S15 · Ba cổng: laser, rồi hai cửa; thùng 3 húc ngược",S15Chain,
            new[]{"Húc thùng 1: laser tắt","Qua thùng 1, qua chỗ laser","Húc thùng 2: cửa 2 mở","Qua thùng 2","Qua cửa 2","Nhảy qua thùng 3 sang phía bên kia","Húc ngược thùng 3 sang trái: cửa 3 mở","Qua cửa 3","Bật vào lỗ thoát"},"Hành lang ba cổng. Thùng 3 có nút ở bên trái nó");
        [UnityTest,Explicit,Timeout(1800000)] public IEnumerator SlimeClipS17()=>ClipRoute("S17","S17 · Nhà nhiều tầng: lối chui dưới cửa đóng",S17Squeeze.Concat(S17SqueezeFinish).ToArray(),
            new[]{"Chui khe dưới vách (tầng 1)","Bám tường phải","Leo lên qua lỗ A","Lên tấm A (tầng 2)","Nhảy qua thùng, KHÔNG húc","Chui dẹp dưới cửa đóng (khe 3,5 cm)","Bám tường trái","Leo lên qua lỗ B (tầng 3)","Vào lỗ thoát"},"Ba tầng. Tầng 2: húc thùng mở cửa, hoặc chui dưới cửa");
        [UnityTest,Explicit,Timeout(1800000)] public IEnumerator SlimeClipS19()=>ClipRoute("S19","S19 · Hai lối lớn: lối dưới (thùng, cửa, khe)",S19Lower,
            new[]{"Húc thùng trong hành lang: cửa cuối mở","Qua thùng","Qua cửa","Chui khe vào buồng thoát","Vào lỗ thoát"},"Lối trên: bám, nảy, gió. Lối dưới: thùng, cửa, khe");
        [UnityTest,Explicit,Timeout(1800000)] public IEnumerator SlimeClipS20()=>ClipRoute("S20","S20 · Trung tâm (Boss 2): khe, thùng + cửa, bám + nảy, gió",S20Chain,
            new[]{"Chui khe","Húc thùng: cửa mở","Qua thùng","Qua cửa","Chui dưới cột kính vào khe","Bám L1 trên cột","Ném vào mặt xanh, nảy về L2","Qua mép kệ vào cột gió: nắp đưa lên lỗ"},"Bốn vùng, một chuỗi");
    }
}
