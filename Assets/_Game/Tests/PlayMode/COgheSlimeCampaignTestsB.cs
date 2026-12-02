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
            // the correction: ledge -> the wide part's floor -> up the partition's bare face -> over into the mouth
            var f=new List<Shot>();
            yield return Chain("S12",f,report,"C0 ledge -> floor (left part)",Range(180,270,10).ToArray(),Range(.05f,.45f,.1f).ToArray(),o=>!o.Lost&&o.Body.y<-.2f&&o.Body.x<.08f);
            if(f.Count==1)yield return Chain("S12",f,report,"C1 floor -> partition face",Range(0,85,5).ToArray(),Range(.1f,1f,.1f).ToArray(),o=>!o.Lost&&o.Body.x>-.02f&&o.Body.x<.08f&&o.Body.y>.05f);
            if(f.Count==2)yield return Chain("S12",f,report,"C2 partition face -> over into the channel",Range(50,120,5).ToArray(),Range(.2f,1f,.1f).ToArray(),InS12Channel);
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
    }
}
