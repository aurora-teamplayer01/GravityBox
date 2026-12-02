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
        private T Mech<T>() where T:Component=>game.Owner.Apparatus.GetComponentInChildren<T>(true);
        private T[] Mechs<T>() where T:Component=>game.Owner.Apparatus.GetComponentsInChildren<T>(true);
        private string Pads()=>string.Concat(Mechs<COgheSlimePad>().Select(p=>p.Loaded?"1":"0"));
        /// <summary>Test-only: push a crate along its rail with a force until it latches on its pad (not a solution; used to
        /// put a door in a known state while the body stays where it is).</summary>
        private IEnumerator ForceCrate(COgheRailSlider crate,float seconds=1.5f)
        {
            for(float t=0;t<seconds&&!crate.AtEnd;t+=Dt){crate.ApplyEffort(crate.WorldAxis*.6f);Tick();if(((int)(t/Dt))%ticksPerFrame==0)yield return null;}
        }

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
        /// 11/90, 26/40).</summary>
        public static readonly Vector2[] S10Chain={new Vector2(0,.6f),new Vector2(10,.2f),new Vector2(70,.9f),new Vector2(30,.7f),new Vector2(90,.5f)};
        private IEnumerator SolveS10(int fps,bool retry)
        {
            if(retry)yield return SolveAfterRetry("S10","boss 1",S10Chain,fps);else yield return SolveAt("S10","boss 1",S10Chain,fps);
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
    }
}
