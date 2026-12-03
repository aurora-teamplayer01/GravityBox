using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using GravityBox.Venom;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace GravityBox.Tests
{
    /// <summary>Slime campaign close-out (03/12/2026): the vent-exit and Retry regressions Codex asked for
    /// (RESEARCH/SLIME_EXIT_ASSIST_REVIEW_2026_12_03.md, SLIME_HANDOFF_REVIEW_2026_12_03.md; root cause in
    /// RESEARCH/SLIME_S13_EXIT_ROOT_CAUSE_2026_12_03.md). The slime's own vent crossing (aperture + particle radius) and the
    /// exit's escape record used two different apertures: a particle that grazed the rim was "through the vent" for the
    /// out-of-box check but never escaped, and failed the level 0.30 m outside (S13 wander seed 131). These tests read the
    /// private vent state by reflection, so they also compile and run on the code before the fix.</summary>
    public sealed partial class COgheSlimeTrialTests
    {
        private const string VentOut="Artifacts/SlimeTrial/vent-exit";
        /// <summary>System.Random(131) draws 32–37: the S13 wander episode that failed as "out of the box" on 2568ae8b (pm2).</summary>
        public static readonly Vector2[] S13Seed131Episode={new Vector2(155.5620f,.6212f),new Vector2(11.0482f,.8518f),new Vector2(275.5784f,.4452f),
            new Vector2(85.6278f,.2763f),new Vector2(107.4424f,.3085f),new Vector2(157.7221f,.8896f)};

        private int CollidersOff()=>game.Matter.Bodies.Count(b=>b.TryGetComponent<Collider>(out var c)&&!c.enabled);
        private bool OutOfBox=>game.Owner.Lost&&game.Failure!=null&&game.Failure.Contains("ngoài hộp");
        private static object Hidden(object o,string name)
        {
            var f=o.GetType().GetField(name,BindingFlags.NonPublic|BindingFlags.Instance);Assert.IsNotNull(f,$"{o.GetType().Name}.{name}");return f.GetValue(o);
        }
        private bool[] ViaVent=>(bool[])Hidden(slime,"viaVent");
        private Vector3[] VentLocal=>(Vector3[])Hidden(slime,"ventLocal");
        private bool[] InBore=>(bool[])Hidden(game,"inBore");
        private Vector3[] PreviousOutlet=>(Vector3[])Hidden(game,"previous");
        private bool HasExited=>(bool)Hidden(game,"hasExited");
        /// <summary>Test-only placement (like SlimeVentExitVsGlassTunnel): the body keeps its shape, its centre goes to box-local
        /// (x, y), it settles there. A shortcut to a launch spot, never a solution.</summary>
        private IEnumerator PlaceBodyAt(float x,float y)
        {
            Vector3 delta=W(x,y)-slime.Centre();
            foreach(var b in game.Matter.Bodies){b.position+=delta;b.linearVelocity=Vector3.zero;b.transform.position=b.position;}
            Physics.SyncTransforms();game.Motion.Reset();yield return Settle(6);
        }
        /// <summary>Outcome of fast shots at a vent. An "out of the box" failure is classed by the failing particle's vent state:
        /// RIM = it crossed the vent plane inside the aperture + its radius (went through the vent: must never fail); GLASS = it
        /// did not (tissue through the pane beside the hole: a correct failure, counted, see the S13 note in the root-cause file).</summary>
        private sealed class VentTally{public int Shots,Won,Glass,Lost,NoExit;public readonly List<string> Rim=new List<string>();public readonly StringBuilder Log=new StringBuilder();
            public override string ToString()=>$"shots {Shots}: won {Won}, out of box through the vent (RIM) {Rim.Count}, out of box through glass {Glass}, lost otherwise {Lost}, no exit {NoExit}";}
        private IEnumerator FastEntry(Shot s,VentTally t,string where)
        {
            int bad=-1;void Hook(string text,string stack,LogType type){if(text.StartsWith("SLIME OUT OF BOX particle ")){int.TryParse(text.Substring(26).Split(' ')[0],out bad);}}
            Application.logMessageReceived+=Hook;
            try
            {
                yield return Shoot(s);
                for(int k=0;k<10&&!game.Owner.Completed&&!game.Owner.Lost&&game.Matter.EscapedCount>0;k++)yield return Ticks(.5f);
            }
            finally{Application.logMessageReceived-=Hook;}
            t.Shots++;string tag;
            if(game.Owner.Completed){t.Won++;tag="WON";}
            else if(OutOfBox)
            {
                // the level stops stepping once lost, so the failing particle's vent state is the one the check saw
                bool via=bad>=0&&ViaVent[bad];
                if(via){t.Rim.Add($"{where} {s}: particle {bad} {State()}");tag=$"OUT-OF-BOX RIM (particle {bad} went through the vent)";}
                else{t.Glass++;tag=$"OUT-OF-BOX GLASS (particle {bad})";}
            }
            else if(game.Owner.Lost){t.Lost++;tag="LOST "+game.Failure;}
            else{t.NoExit++;tag="no exit";}
            t.Log.AppendLine($"  {where} {s} -> {tag} {State()}");
        }

        // ---- (a) a fast entry through the vent is never failed as "out of the box" ----------------------------------------
        [UnityTest,Timeout(1800000)] public IEnumerator SlimeVentFastEntryS1()
        {
            Directory.CreateDirectory(VentOut);var t=new VentTally();
            foreach(var s in new[]{new Shot(65,1f),new Shot(65,.95f),new Shot(62,1f),new Shot(68,1f),new Shot(65,.85f)})
            {yield return Load("S1");yield return FastEntry(s,t,"S1 start");}
            File.WriteAllText($"{VentOut}/s1.txt",$"{t}\n{t.Log}");
            Assert.IsEmpty(t.Rim,"S1: tissue that went through the vent never fails as 'out of the box':\n"+string.Join("\n",t.Rim)+"\n"+t.Log);
            Assert.AreEqual(0,t.Glass,"S1: no fast direct shot pushes tissue through the glass beside the vent\n"+t.Log);
            Assert.Greater(t.Won,0,"S1: the strongest direct shots win\n"+t.Log);
        }
        [UnityTest,Timeout(3600000)] public IEnumerator SlimeVentFastEntryS9()
        {
            Directory.CreateDirectory(VentOut);var t=new VentTally();
            foreach(var last in new[]{new Shot(40,.6f),new Shot(30,.9f),new Shot(20,1f),new Shot(35,1f)})
            {
                yield return Load("S9");ticksPerFrame=8;
                try{foreach(var v in S9Chain.Take(4)){yield return Shoot(new Shot(v.x,v.y));if(game.Owner.Lost||game.Owner.Completed)break;}}finally{ticksPerFrame=2;}
                if(game.Owner.Lost||game.Owner.Completed){t.Log.AppendLine($"  prefix ended early (smoke, not counted): {State()}");continue;}
                yield return FastEntry(last,t,$"S9 chain[0..3] from {Body:F3}");
            }
            File.WriteAllText($"{VentOut}/s9.txt",$"{t}\n{t.Log}");
            Assert.IsEmpty(t.Rim,"S9: tissue that went through the vent never fails as 'out of the box':\n"+string.Join("\n",t.Rim)+"\n"+t.Log);
            Assert.AreEqual(0,t.Glass,"S9: no fast final hop pushes tissue through the glass beside the vent (v2 vent at −.15)\n"+t.Log);
        }
        /// <summary>S13: the seed 131 episode exactly as the diagnosis replayed it (a fresh episode, then Retry and the episode
        /// again, three times: 2 of the 3 after-Retry runs failed as RIM before the fix), plus a few fast floor shots at the
        /// vent. GLASS failures are counted, not asserted (S13's vent is 1.9 cm over a slick floor: a geometry issue).</summary>
        [UnityTest,Timeout(3600000)] public IEnumerator SlimeVentFastEntryS13()
        {
            Directory.CreateDirectory(VentOut);var t=new VentTally();
            IEnumerator Episode(string label)
            {
                for(int k=0;k<S13Seed131Episode.Length-1&&!game.Owner.Lost&&!game.Owner.Completed;k++){yield return Settle(6);yield return Shoot(new Shot(S13Seed131Episode[k].x,S13Seed131Episode[k].y));}
                if(game.Owner.Lost||game.Owner.Completed){t.Log.AppendLine($"  {label}: ended before shot 6: {State()}");yield break;}
                yield return Settle(6);var v=S13Seed131Episode[5];yield return FastEntry(new Shot(v.x,v.y),t,$"{label} shot 6 from {Body:F3}");
            }
            try
            {
                for(int r=0;r<3;r++)
                {
                    yield return Load("S13");ticksPerFrame=8;yield return Episode($"seed 131 fresh {r}");
                    game.ResetLevel();maxY=float.MinValue;yield return Ticks(.6f);yield return Episode($"seed 131 after Retry {r}");
                }
                foreach(float x in new[]{-.49f,-.33f})foreach(float a in new[]{150f,160f})foreach(float p in new[]{.8f,1f})
                {yield return Load("S13");ticksPerFrame=8;yield return PlaceBodyAt(x,-.285f);yield return FastEntry(new Shot(a,p),t,$"S13 floor {Body:F3}");}
            }
            finally{ticksPerFrame=2;File.WriteAllText($"{VentOut}/s13.txt",$"{t}\n{t.Log}");}
            Assert.IsEmpty(t.Rim,"S13: tissue that went through the vent never fails as 'out of the box':\n"+string.Join("\n",t.Rim)+"\n"+t.Log);
        }
        /// <summary>Explicit: the S13 fast-entry grid of the diagnosis (150 placed shots, 140–176° × .6–1.0), classed RIM/GLASS.</summary>
        [UnityTest,Explicit,Timeout(7200000)] public IEnumerator SlimeSearchS13FastEntryGrid()
        {
            Directory.CreateDirectory(VentOut);var t=new VentTally();
            try
            {
                foreach(float x in new[]{-.49f,-.42f,-.33f})foreach(float a in Range(140,176,4))foreach(float p in Range(.6f,1f,.1f))
                {yield return Load("S13");ticksPerFrame=8;yield return PlaceBodyAt(x,-.285f);yield return FastEntry(new Shot(a,p),t,$"S13 floor {Body:F3}");}
            }
            finally{ticksPerFrame=2;File.WriteAllText($"{VentOut}/s13-grid.txt",$"{t}\n{t.Log}");}
        }

        // ---- (a') the new escape path, one tick, deterministic: a rim crossing (A ≤ radial < A + r) is an escape -------------
        private IEnumerator PartialExit(string key)
        {
            if(key=="S13"){yield return PlaceBodyAt(-.42f,-.285f);yield return Pull(144f,.7f);}   // 144°/70 % from the chamber floor: a clean entry in the diagnosis grid (2/2)
            else{yield return Settle();yield return Pull(65,1f);}
            for(int k=0;k<900&&!game.Owner.Completed&&!game.Owner.Lost;k++){Tick();if(game.Matter.EscapedCount>=8)break;}
            if(game.Owner.Lost||game.Owner.Completed||game.Matter.EscapedCount<8||!HasExited)Assert.Inconclusive($"{key}: the setup shot did not stop mid-exit: {State()}");
        }
        /// <summary>Puts particle <paramref name="k"/> at outlet-local <paramref name="now"/>, as if it came from
        /// <paramref name="before"/> on the previous tick (both trackers' last positions are written, so the crossing is exactly
        /// the segment before → now, never an interpolation from wherever the particle really was).</summary>
        private void MoveAcrossVent(int k,Vector3 before,Vector3 now)
        {
            VentLocal[k]=before;PreviousOutlet[k]=before;
            var b=game.Matter.Bodies[k];b.position=game.Owner.Outlet.TransformPoint(now);b.linearVelocity=Vector3.zero;b.transform.position=b.position;Physics.SyncTransforms();
        }
        private int NearestTrailing(Vector3 outletLocal)
        {
            Vector3 w=game.Owner.Outlet.TransformPoint(outletLocal);
            return Enumerable.Range(0,32).Where(i=>!game.Matter.Escaped[i]).OrderBy(i=>(game.Matter.Bodies[i].position-w).sqrMagnitude).First();
        }
        [UnityTest,Timeout(900000)] public IEnumerator SlimeVentRimCrossingIsAnEscape()
        {
            yield return Load("S1");yield return PartialExit("S1");
            float a=game.Owner.ApertureRadius,r=game.Matter.Profile.ParticleRadius;float radial=a+r*.3f;   // between A and A + r
            int k=NearestTrailing(new Vector3(radial,0,0));var shape=game.Matter.Bodies[k].GetComponent<Collider>();shape.enabled=false;   // as the exit assist leaves it
            int before=game.Matter.EscapedCount;
            MoveAcrossVent(k,new Vector3(radial,0,-.01f),new Vector3(radial,0,.004f+r+.005f));
            Tick();
            Assert.IsTrue(ViaVent[k],$"the slime saw particle {k} cross the vent plane at radial {radial:F4} (limit A + r = {a+r:F4})");
            Assert.IsFalse(InBore[k],$"the exit's own bore test (radial < A = {a:F4}) does not see it");
            Assert.IsFalse(game.Owner.Lost,"no failure: "+State());
            Assert.IsTrue(game.Matter.Escaped[k],$"a particle through the vent at the rim (A ≤ radial < A + r) is recorded as escaped (escaped {before} → {game.Matter.EscapedCount})");
        }

        // ---- (b) partial exit, then Retry (the THỬ LẠI button) = a fresh load ---------------------------------------------
        private struct Particle{public Vector3 Pos,Vel;public bool Collider,Escaped,Via,Bore;}
        private Particle[] Capture()
        {
            var bore=InBore;var via=ViaVent;var r=new Particle[32];
            for(int i=0;i<32;i++){var b=game.Matter.Bodies[i];b.TryGetComponent<Collider>(out var c);r[i]=new Particle{Pos=Local(b.position),Vel=b.linearVelocity,Collider=c!=null&&c.enabled,Escaped=game.Matter.Escaped[i],Via=via[i],Bore=bore[i]};}
            return r;
        }
        private IEnumerator RetryAfterPartialExit(string key)
        {
            yield return Load(key);var fresh=Capture();
            yield return PartialExit(key);
            Assert.Greater(CollidersOff(),0,$"{key}: the exit assist turned trailing colliders off");
            Assert.IsTrue(slime.PressHud(COgheSlimeControl.Layout(new Rect(0,0,width,height)).Retry.center),"THỬ LẠI");
            var zero=Capture();
            for(int i=0;i<32;i++)
            {
                Assert.IsTrue(zero[i].Collider,$"{key}: Retry re-enables particle {i}'s collider");Assert.IsFalse(zero[i].Escaped,$"{key}: particle {i} not escaped after Retry");
                Assert.IsFalse(zero[i].Via,$"{key}: particle {i} vent crossing cleared");Assert.IsFalse(zero[i].Bore,$"{key}: particle {i} bore state cleared");
            }
            Assert.IsFalse(HasExited,$"{key}: hasExited cleared");Assert.IsFalse((bool)Hidden(slime,"ventTracked"),$"{key}: the vent tracker restarts");
            Assert.AreEqual(0,game.Matter.EscapedCount);Assert.AreEqual(0,slime.Launches);Assert.IsFalse(slime.Flying);Assert.IsFalse(slime.Pulling);Assert.IsFalse(game.Owner.Lost||game.Owner.Completed);
            yield return Ticks(.6f);var retry=Capture();
            float dp=0,dv=0;for(int i=0;i<32;i++){dp=Mathf.Max(dp,(fresh[i].Pos-retry[i].Pos).magnitude);dv=Mathf.Max(dv,(fresh[i].Vel-retry[i].Vel).magnitude);
                Assert.AreEqual(fresh[i].Collider,retry[i].Collider,$"{key} {i} collider");Assert.AreEqual(fresh[i].Escaped,retry[i].Escaped);Assert.AreEqual(fresh[i].Via,retry[i].Via);Assert.AreEqual(fresh[i].Bore,retry[i].Bore);}
            Directory.CreateDirectory(VentOut);
            File.AppendAllText($"{VentOut}/retry-state.txt",$"{DateTime.UtcNow:HH:mm} {key}: Retry after a partial exit vs a fresh load (both + 0.6 s): max |dpos| {dp:F6} m, max |dvel| {dv:F6} m/s (script-visible state; PhysX internal state is not comparable)\n");
            Assert.Less(dp,1e-3f,$"{key}: Retry puts the body where a fresh load does");Assert.Less(dv,1e-3f,$"{key}: and at rest like a fresh load");
        }
        [UnityTest,Timeout(900000)] public IEnumerator SlimeRetryAfterPartialExitS1(){yield return RetryAfterPartialExit("S1");}
        [UnityTest,Timeout(900000)] public IEnumerator SlimeRetryAfterPartialExitS13(){yield return RetryAfterPartialExit("S13");}

        // ---- (c) glass beside the hole still fails after a partial exit, collider ON --------------------------------------
        [UnityTest,Timeout(900000)] public IEnumerator SlimeGlassBesideVentFailsAfterPartialExit()
        {
            yield return Load("S1");yield return PartialExit("S1");
            // a trailing particle that has not crossed the vent (none left inside after a fast exit: then the nearest one is
            // taken and its vent record cleared, as for a particle still in the box)
            var via=ViaVent;
            int k=Enumerable.Range(0,32).Where(i=>!game.Matter.Escaped[i]&&!via[i]).DefaultIfEmpty(-1).First();
            if(k<0){k=NearestTrailing(new Vector3(.10f,0,-.03f));via[k]=false;}
            var shape=game.Matter.Bodies[k].GetComponent<Collider>();
            shape.enabled=true;   // a particle the exit assist has NOT decollided
            // through the pane 10 cm beside the hole (radial .10 > A + r), from just inside to 4 cm outside
            MoveAcrossVent(k,new Vector3(.10f,0,-.03f),new Vector3(.10f,0,.04f));
            Assert.IsTrue(game.ExitAssisting(k),"within the assist's capture range after a partial exit");Assert.IsTrue(shape.enabled,"collider on");
            Tick();
            Assert.IsFalse(ViaVent[k],"it crossed the vent plane outside the aperture");Assert.IsFalse(game.Matter.Escaped[k],"never an escape");
            Assert.IsTrue(game.Owner.Lost,"tissue through the glass beside the vent fails, even after part of the body is out: "+State());StringAssert.Contains("ngoài hộp",game.Failure);
        }

        // ---- (d) the 2.2 m rule as it is today (VenomCampaign.Step: the WORLD position magnitude of every particle) --------
        private void Put(int i,Vector3 world){var b=game.Matter.Bodies[i];b.position=world;b.linearVelocity=Vector3.zero;b.transform.position=world;Physics.SyncTransforms();}
        [UnityTest,Timeout(900000)] public IEnumerator SlimeWorldRadius22RuleCountsEscapedParticles()
        {
            // an ESCAPED particle (outside the slime's own room check) 2.3 m from the WORLD origin fails the level today
            yield return Load("S1");yield return Settle();string root=$"S1 box at world {game.Root.position:F3}";
            game.Matter.RecordEscape(31);Put(31,new Vector3(0,2.3f,0));Tick();
            Assert.AreEqual(1,game.Matter.EscapedCount);Assert.IsFalse(HasExited,"no exit happened");
            Assert.IsTrue(game.Owner.Lost,$"current rule: any particle, escaped included, beyond 2.2 m of the world origin fails ({root}): "+State());
            StringAssert.Contains("Sinh vật đã ra ngoài vỏ hộp",game.Failure);
            // 2.1 m does not: the rule is a 2.2 m sphere around the world origin, not the room's size
            yield return Load("S1");yield return Settle();game.Matter.RecordEscape(31);Put(31,new Vector3(0,2.1f,0));Tick();
            Assert.IsFalse(game.Owner.Lost,"an escaped particle at 2.1 m is inside the 2.2 m sphere: "+State());
            // a particle that has NOT escaped meets the slime's room check first (same tick, earlier in VenomCampaign.Step)
            yield return Load("S1");yield return Settle();Put(31,new Vector3(0,2.3f,0));Tick();
            Assert.IsTrue(game.Owner.Lost);StringAssert.Contains("Slime văng ra ngoài hộp",game.Failure,"the slime's own check comes first for tissue still in the body");
        }
    
        // ---- S10 (Boss 1) → Home → care → orbit → S11 → reload: the real 20-level product path -----------------------------
#if UNITY_EDITOR
        private const string SlimeCatalogAsset="Assets/_Game/Venom/Resources/COgheUI/SlimeCatalog.asset";
        private static string SlimeDef(string key)=>$"Assets/_Game/Venom/SlimeTrial/Definitions/Slime{key}.asset";
        /// <summary>Every PlayerPrefs key the product shell may write during this flow; saved before and put back after.</summary>
        private static IEnumerable<string> ProductPrefKeys(IEnumerable<string> ids)=>new[]{COgheSlimeControl.CampaignProgressKey,COgheSlimeControl.ProgressKey,COgheSlimeControl.CompareProgressKey,
            COgheProductCatalog.ProgressKey,"coghe.shop.v1","coghe.home.items.seen","coghe.intro.seen","coghe.style.v1","alienpet.privacy.v1","coghe.entitlements.test.v1","coghe.entitlements.store.v1","coghe.economy.config.v1"}
            .Concat(ids.Select(id=>"coghe.attempt.v1."+COgheSlimeControl.CampaignProgressKey+"."+id));
        private sealed class PrefBackup
        {
            readonly List<(string key,int kind,string s,int i,float f)> saved=new List<(string,int,string,int,float)>();
            public PrefBackup(IEnumerable<string> keys)
            {
                foreach(var k in keys)
                {
                    if(!PlayerPrefs.HasKey(k)){saved.Add((k,0,null,0,0));continue;}
                    string s=PlayerPrefs.GetString(k,"\u0001");if(s!="\u0001"){saved.Add((k,1,s,0,0));continue;}
                    int i=PlayerPrefs.GetInt(k,int.MinValue);if(i!=int.MinValue){saved.Add((k,2,null,i,0));continue;}
                    saved.Add((k,3,null,0,PlayerPrefs.GetFloat(k,0)));
                }
                foreach(var e in saved)PlayerPrefs.DeleteKey(e.key);PlayerPrefs.Save();
            }
            public void Restore()
            {
                foreach(var e in saved){PlayerPrefs.DeleteKey(e.key);if(e.kind==1)PlayerPrefs.SetString(e.key,e.s);else if(e.kind==2)PlayerPrefs.SetInt(e.key,e.i);else if(e.kind==3)PlayerPrefs.SetFloat(e.key,e.f);}
                PlayerPrefs.Save();
            }
        }
        private static void SetSessionStarted(bool value)=>typeof(COgheProductMode).GetField("SessionStarted",BindingFlags.NonPublic|BindingFlags.Static).SetValue(null,value);
        private static bool SessionStartedNow=>(bool)typeof(COgheProductMode).GetField("SessionStarted",BindingFlags.NonPublic|BindingFlags.Static).GetValue(null);
        /// <summary>Loads a campaign scene WITH the product shell (the harness's Load asserts there is none). Physics stays on the
        /// test's fixed tick, as in the harness and COgheSlimeProductTests.RealLaunch…; the shell's own Update runs per frame.</summary>
        private IEnumerator LoadProduct(string scene)
        {
            void Loaded(UnityEngine.SceneManagement.Scene s,UnityEngine.SceneManagement.LoadSceneMode m){game=UnityEngine.Object.FindFirstObjectByType<VenomCampaign>();game.AutoAdvance=false;game.Owner.enabled=false;game.Owner.Rotation.enabled=false;}
            UnityEngine.SceneManagement.SceneManager.sceneLoaded+=Loaded;
            try{yield return UnityEngine.SceneManagement.SceneManager.LoadSceneAsync(scene);}finally{UnityEngine.SceneManagement.SceneManager.sceneLoaded-=Loaded;}
            yield return null;AttachProduct();
        }
        private void AttachProduct()
        {
            game=UnityEngine.Object.FindFirstObjectByType<VenomCampaign>();slime=game.Slime;width=Screen.width;height=Screen.height;maxY=float.MinValue;
            Assert.IsNotNull(game.ProductUI,"the campaign key runs the product shell");Assert.IsNotNull(slime,"direct control");
        }
        /// <summary>Waits for a scene change the shell started (VenomCampaign.Load is a synchronous LoadScene) to <paramref name="order"/>.</summary>
        private IEnumerator AwaitLevel(int order)
        {
            for(int k=0;k<240&&(game==null||game.Definition.Order!=order);k++){yield return null;var g=UnityEngine.Object.FindFirstObjectByType<VenomCampaign>();if(g!=null&&g!=game&&g.Definition.Order==order){game=g;game.AutoAdvance=false;game.Owner.enabled=false;game.Owner.Rotation.enabled=false;}}
            yield return null;AttachProduct();Assert.AreEqual(order,game.Definition.Order,"level loaded");
        }
        private IEnumerator AwaitBossIntro()
        {
            for(int k=0;k<1200&&(COgheBossIntro.Current!=null||game.ProductUI.Page!=COgheProductPage.Game);k++)yield return null;
            Assert.IsNull(COgheBossIntro.Current,"the Boss warning handed over");Assert.AreEqual(COgheProductPage.Game,game.ProductUI.Page);Assert.IsFalse(game.Owner.Paused,"not paused after the warning");
        }
        private void AssertNoAbilityUi(string where)
        {
            var ui=game.ProductUI;Assert.IsFalse(ui.AbilitiesEnabled,where+": abilities off in the campaign");
            Assert.IsFalse(ui.GetComponentsInChildren<UnityEngine.UI.Button>(true).Any(b=>b.name=="Ability"||b.name=="Ability continue"),where+": no Ability button");
            Assert.IsFalse(ui.GetComponentsInChildren<Transform>(true).Any(t=>t.name=="Ability ready"),where+": no Ability badge");
            Assert.AreNotEqual(COgheProductPopup.AbilityPick,ui.Popup);Assert.AreNotEqual(COgheProductPopup.AbilityStats,ui.Popup);
            Assert.IsNull(game.Intelligence,where+": no Intelligence automation");Assert.AreEqual(1,game.Motion.SpeedScale,where+": no Agility speed scaling");
        }
        private void Press(string button)
        {
            var b=game.ProductUI.GetComponentsInChildren<UnityEngine.UI.Button>(true).FirstOrDefault(x=>x.name==button&&x.isActiveAndEnabled&&x.interactable);
            Assert.IsNotNull(b,$"button '{button}' on {game.ProductUI.Page}/{game.ProductUI.Popup}");b.onClick.Invoke();
        }
        private IEnumerator HomeAfterBoss1(int fps)
        {
            var keys=Enumerable.Range(1,20).Select(i=>"S"+i).ToArray();
            var defs=keys.Select(k=>UnityEditor.AssetDatabase.LoadAssetAtPath<VenomCampaignDefinition>(SlimeDef(k))).ToArray();
            for(int i=0;i<20;i++)Assert.IsNotNull(defs[i],keys[i]);
            var before=defs.Select(d=>(d.Order,d.Title,d.ProgressKey,d.SceneSequence,d.Boss)).ToArray();
            var prefs=new PrefBackup(ProductPrefKeys(defs.Select(d=>d.Id)));
            bool madeCatalog=UnityEditor.AssetDatabase.LoadAssetAtPath<COgheProductCatalog>(SlimeCatalogAsset)==null;
            bool persistenceWas=VenomCampaignSave.PersistenceEnabled,sessionWas=SessionStartedNow;var gateWas=COgheProductUI.PrivacyGateForTests;var seenWas=COgheIntro.SeenOverrideForTests;
            var log=new StringBuilder();
            try
            {
                // the campaign order a build applies (VenomCampaignBuilder.ApplySlimeCampaignOrder), in memory only (never saved)
                var names=keys.Select(k=>"COgheSlime"+k).ToArray();
                for(int i=0;i<20;i++){var d=defs[i];d.Order=i+1;d.ProgressKey=COgheSlimeControl.CampaignProgressKey;d.SceneSequence=names;d.Boss=keys[i]=="S10"||keys[i]=="S20";}
                // the catalog as VenomCampaignBuilder.WriteSlimeCatalog writes it (the build writes it and removes it again)
                if(madeCatalog){var catalog=ScriptableObject.CreateInstance<COgheProductCatalog>();catalog.Levels=defs;UnityEditor.AssetDatabase.CreateAsset(catalog,SlimeCatalogAsset);}
                else CollectionAssert.AreEqual(defs,UnityEditor.AssetDatabase.LoadAssetAtPath<COgheProductCatalog>(SlimeCatalogAsset).Levels,"existing catalog = the 20 rooms in order");
                // a player who has finished S1–S9 (saved with the campaign key), persistence ON so the reload reads it back
                var save=new VenomCampaignSave();save.Completed.AddRange(defs.Take(9).Select(d=>d.Id));
                PlayerPrefs.SetString(COgheSlimeControl.CampaignProgressKey,JsonUtility.ToJson(save));PlayerPrefs.Save();
                VenomCampaignSave.PersistenceEnabled=true;COgheProductMode.OverrideForTests=true;COgheProductUI.PrivacyGateForTests=false;COgheIntro.SeenOverrideForTests=true;SetSessionStarted(true);
                var state=new COgheShop.State{Migrated=true,InkGuideStep=4};state.Understood.Add("bonus:1");state.Understood.Add("bonus:practice:1");
                COgheShop.ResetForTests(state);COgheAds.ResetForTests();COgheEntitlements.ResetForTests();COgheEconomy.ResetForTests();
                Time.captureFramerate=fps;ticksPerFrame=Mathf.RoundToInt(1/(Dt*fps));

                // ---- S10, Boss 1, through the shell: warning, then the proven chain (SolveS10's aims)
                yield return LoadProduct("COgheSlimeS10");
                Assert.AreEqual(10,game.Definition.Order);Assert.IsTrue(game.Definition.Boss);Assert.AreEqual(10,game.ProductUI.ResumeLevel,"progress at S10");
                Assert.IsFalse(game.Progress.HomeUnlocked,"Home is locked before Boss 1");AssertNoAbilityUi("S10");
                yield return AwaitBossIntro();
                var trace=new StringBuilder();
                IEnumerator Step(float a,float p,string why)
                {
                    var o=new Outcome();yield return Shoot(new Shot(a,p),o);trace.Append($"\n  {why} {a:0.#}°/{p:0.##} -> {State()}");
                    Assert.IsTrue(o.Taken||game.Owner.Completed,$"S10 {why}: launch not taken (page {game.ProductUI.Page}, popup {game.ProductUI.Popup}){trace}");Assert.IsFalse(game.Owner.Lost,$"S10 {why}: lost ({game.Failure}){trace}");
                }
                // S10 is only the way in here; its robustness is SolveS10's job. Shot 1 sometimes sticks short (27 grips, x −.57)
                // and shot 3 then stops at x .29, right of the range shot 4 is aimed for (pm1G, fr1 on 468668d4): like a player,
                // restart through the shell (Restart → Confirm) and play the chain again, at most 3 attempts.
                int attempts=0;
                while(!game.Owner.Completed&&attempts<3)
                {
                    if(attempts++>0)
                    {
                        game.ProductUI.ShowPopup(COgheProductPopup.Restart);yield return null;Press("Confirm");yield return null;
                        Assert.AreEqual(COgheProductPage.Game,game.ProductUI.Page,"restart returns to the room");Assert.IsFalse(game.Owner.Paused,"not paused after the restart");
                        yield return Settle();Assert.AreEqual(0,slime.Launches,"the restart reset the room");trace.Append($"\n  -- restart (attempt {attempts})");
                    }
                    for(int k=0;k<3;k++)yield return Step(S10Chain[k].x,S10Chain[k].y,$"shot {k+1}");
                    yield return Step(30,Body.x>=-.11f?.7f:.8f,"shot 4");
                    yield return Step(Body.x<.60f?80:Body.x>.74f?100:90,.5f,"up the shaft");
                    for(int k=0;k<120&&!game.Owner.Completed;k++){Tick();if(k%ticksPerFrame==0)yield return null;}
                }
                Assert.IsTrue(game.Owner.Completed,$"S10 won through the product shell at {fps} fps in {attempts} attempts{trace}");log.AppendLine($"S10 {fps} fps, {attempts} attempt(s):{trace}");
                for(int k=0;k<30&&game.ProductUI.Page!=COgheProductPage.Victory;k++)yield return null;
                Assert.AreEqual(COgheProductPage.Victory,game.ProductUI.Page,"the victory page");
                Assert.IsTrue(game.Progress.HomeUnlocked,"Boss 1 unlocks Home");Assert.IsTrue(game.Progress.Completed.Contains(defs[9].Id));
                var stored=JsonUtility.FromJson<VenomCampaignSave>(PlayerPrefs.GetString(COgheSlimeControl.CampaignProgressKey,""));
                Assert.IsTrue(stored.HomeUnlocked&&stored.Completed.Contains(defs[9].Id),"saved under coghe.slime.campaign: S10 done, Home unlocked");
                AssertNoAbilityUi("victory");

                // ---- Next → the unlock popup → Visit Home
                game.ProductUI.NextLevel();
                for(int k=0;k<60&&game.ProductUI.Popup!=COgheProductPopup.Unlocks;k++)yield return null;
                Assert.AreEqual(COgheProductPopup.Unlocks,game.ProductUI.Popup,"Boss 1 shows what it unlocked (Home)");
                Press("Visit Home now");yield return null;
                Assert.IsTrue(game.Home,"Home opened from the unlock");Assert.AreEqual(COgheProductPage.Home,game.ProductUI.Page);Assert.IsNotNull(game.HomeRoom);
                Assert.IsFalse(game.CameraRig.Following,"Home keeps the old 3D camera, not the follow camera");AssertNoAbilityUi("Home");

                // ---- care: feed and pet change state
                game.FeedHome();yield return null;Assert.IsTrue(game.HomeFeeding,"feeding started (feed balls)");Assert.IsNotNull(game.HomeFeedBalls);
                for(int k=0;k<30;k++)yield return null;
                game.GreetHome();for(int k=0;k<5;k++)yield return null;Assert.Greater(game.Greeting,0f,"petting greets");
                // ---- orbit the 3D camera with a drag; the drag is never a launch
                float yaw=game.ProductUI.HomeYaw;var p=new Vector2(Screen.width*.5f,Screen.height*.5f);
                game.BeginPointer(p);game.MovePointer(p+new Vector2(90,0));game.EndPointer(p+new Vector2(90,0));
                Assert.AreNotEqual(yaw,game.ProductUI.HomeYaw,"Home keeps its 3D orbit");Assert.AreEqual(0,slime.Launches);Assert.IsFalse(slime.Pulling);
                for(int k=0;k<30;k++)yield return null;Assert.IsFalse(game.Owner.Lost,"Home runs no room bounds check");
                log.AppendLine($"Home: feeding={game.HomeFeeding} greeting={game.Greeting:F2} yaw {yaw:F1} -> {game.ProductUI.HomeYaw:F1}");

                // ---- back to direct control: Play resumes at S11
                Assert.AreEqual(11,game.ProductUI.ResumeLevel);game.ProductUI.Play();
                yield return AwaitLevel(11);
                Assert.AreEqual(defs[10].Id,game.Definition.Id,"S11");Assert.AreEqual(COgheSlimeControl.CampaignProgressKey,game.Definition.ProgressKey);
                Assert.IsFalse(game.Home);Assert.AreEqual(COgheProductPage.Game,game.ProductUI.Page);Assert.IsTrue(game.Progress.HomeUnlocked);AssertNoAbilityUi("S11");
                yield return Settle();var shot=new Outcome();yield return Shoot(new Shot(60,.5f),shot);Assert.IsTrue(shot.Taken,"S11 takes a pull-and-release launch: "+State());

                // ---- reload the product shell (a new app session) with the same saved prefs
                SetSessionStarted(false);
                yield return LoadProduct("COgheSlimeS1");
                Assert.AreEqual(COgheProductPage.MainMenu,game.ProductUI.Page,"a returning player starts at the menu");
                Assert.IsTrue(game.Progress.HomeUnlocked,"Home is still unlocked after the reload");Assert.AreEqual(11,game.ProductUI.ResumeLevel,"progress at S11");
                Assert.AreEqual(10,game.Progress.Completed.Count,"S1–S10 done");AssertNoAbilityUi("menu after reload");
                Assert.IsTrue(PlayerPrefs.HasKey(COgheSlimeControl.CampaignProgressKey),"the campaign key holds the save");
                Assert.IsFalse(PlayerPrefs.HasKey(COgheSlimeControl.ProgressKey),"nothing written under the Trial key");Assert.IsFalse(PlayerPrefs.HasKey(COgheSlimeControl.CompareProgressKey),"nothing written under the Compare key");
                Assert.IsFalse(PlayerPrefs.HasKey(COgheProductCatalog.ProgressKey),"the old Spatial save is not touched");
                game.ProductUI.Play();yield return AwaitLevel(11);Assert.AreEqual(defs[10].Id,game.Definition.Id,"Play after the reload opens S11");AssertNoAbilityUi("S11 after reload");
                File.AppendAllText($"{Out}/home-after-boss1.txt",$"{DateTime.UtcNow:HH:mm} {fps} fps PASS\n{log}\n");
            }
            finally
            {
                Time.captureFramerate=0;ticksPerFrame=2;
                for(int i=0;i<20;i++){var d=defs[i];(d.Order,d.Title,d.ProgressKey,d.SceneSequence,d.Boss)=before[i];}
                if(madeCatalog)UnityEditor.AssetDatabase.DeleteAsset(SlimeCatalogAsset);
                prefs.Restore();
                VenomCampaignSave.PersistenceEnabled=persistenceWas;COgheIntro.SeenOverrideForTests=seenWas;SetSessionStarted(sessionWas);COgheProductUI.PrivacyGateForTests=gateWas;COgheProductMode.OverrideForTests=null;
                COgheShop.ResetForTests();
            }
        }
        [UnityTest,Timeout(1800000)] public IEnumerator SlimeCampaignBoss1HomeCareReturnReload60(){yield return HomeAfterBoss1(60);}
        [UnityTest,Timeout(1800000)] public IEnumerator SlimeCampaignBoss1HomeCareReturnReload30(){yield return HomeAfterBoss1(30);}
#endif
        // ---- S5 shot 4 margin (task 4): replay shots 1–3 of S5Squeeze, then vary the last throw -----------------------------
        [UnityTest,Explicit,Timeout(7200000)] public IEnumerator SlimeProbeS5LastShot()
        {
            var log=new StringBuilder("S5 last shot from the step after S5Squeeze[0..2], 60 fps: angle/power rep -> result start end\n");
            float[] angles={-15,-10,-5,0,5};float[] powers={.35f,.5f,.65f,.8f,1f};
            Time.captureFramerate=60;ticksPerFrame=Mathf.RoundToInt(1/(Dt*60));
            try
            {
                foreach(var a in angles)foreach(var p in powers)for(int rep=0;rep<3;rep++)
                {
                    yield return Load("S5");bool ok=true;
                    for(int k=0;k<3&&ok;k++){var o0=new Outcome();yield return Shoot(new Shot(S5Squeeze[k].x,S5Squeeze[k].y),o0);ok=o0.Taken&&!game.Owner.Lost;}
                    if(!ok){log.AppendLine($"{a}/{p:0.##} r{rep} -> prefix failed {State()}");continue;}
                    var start=Body;var o=new Outcome();yield return Shoot(new Shot(a,p),o);yield return Ticks(.6f);
                    string res=game.Owner.Completed?"WON":game.Owner.Lost?"LOST "+game.Failure:"no exit";
                    log.AppendLine($"{a}/{p:0.##} r{rep} -> {res} start=({start.x:F3},{start.y:F3}) end=({Body.x:F3},{Body.y:F3}) bounces={slime.Bounces}");
                    Directory.CreateDirectory(VentOut);File.WriteAllText($"{VentOut}/s5-last-shot.txt",log.ToString());
                }
            }
            finally{Time.captureFramerate=0;ticksPerFrame=2;Directory.CreateDirectory(VentOut);File.WriteAllText($"{VentOut}/s5-last-shot.txt",log.ToString());}
        }
    }
}
