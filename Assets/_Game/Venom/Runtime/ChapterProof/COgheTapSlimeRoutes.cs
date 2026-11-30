#if UNITY_EDITOR || DEVELOPMENT_BUILD || COGHE_MOBILE_BENCHMARK
using System;
using System.Collections;
using UnityEngine;
namespace GravityBox.Venom.ChapterProof
{
 // Author routes for Tap Slime 5 (T1 cling, T2 squeeze; Docs/LevelDesign/COghe/TapSlime5). As every Spatial route: visible
 // screen taps only, no pose, gate or win state assigned. COgheSpatialPlusScenario dispatches here and taps the exit after.
 public static class COgheTapSlimeRoutes
 {
  public static IEnumerator Solve(string key,VenomCampaign game,Func<float,Func<bool>,string,IEnumerator> until,COgheSpatialNextScenario s,Func<Vector3,IEnumerator> tap)
  {
   Vector3 W(float x,float y,float z)=>game.Root.TransformPoint(new Vector3(x,y,z));
   switch(key)
   {
    case "T1":
     // One tap on the bare right glass beside the exit: the route climbs the bare left glass and crosses the roof.
     yield return s.Go(W(.40f,-.03f,-.12f),"Up the bare left glass, over the roof, down the bare right glass beside the exit");
     break;
    case "T2":
     // One tap on A beyond the partition: COghe flattens through the 3.5 cm slit and works A.
     yield return s.Operate("A");
     var a=s.Task("A");yield return until(8,()=>a.Rail.AtEnd,"Through the slit, A opens the exit shutter");
     break;
    case "T3":
     {
      // Q halves COghe (exactly 16 + 16). Each half is sent onto the lavender slide: at the lip the updraft lifts it
      // straight up against the shelf's underside, where it grips; a tap on the shelf brings it on top. The exit takes one
      // whole body only, so the halves merge on the shelf first. (Slide: deck −.19 at x .10 down to the floor at x .22.)
      var q=s.Find<COgheQuantumSplitter>();
      yield return s.Split(q,game.Motion.Selected);int first=q.LastRight,second=q.LastLeft;
      float Slide(float x)=>-.19f-(x-.10f)*.11f/.12f;
      float Y(int part)=>game.Root.InverseTransformPoint(game.Motion.Centre(part)).y;
      foreach(var (part,slideZ,shelf) in new[]{(first,.20f,new Vector3(.09f,.0f,.18f)),(second,.12f,new Vector3(.18f,.0f,.10f))})
      {
       // The left tray's half walks out in front of Q first (a route behind Q runs into its open chamber).
       if(part==second){yield return s.Walk(part,W(-.20f,-.19f,-.10f),"The second half steps out in front of Q");yield return s.Walk(part,W(.03f,-.19f,slideZ),"and walks to the lip");}
       yield return s.Command(part,W(.13f,Slide(.13f),slideZ));
       yield return until(30,()=>Y(part)>-.08f||game.Matter.TotalFragmentCount==1,"The half steps onto the slide and the updraft lifts it to the shelf's underside");
       if(game.Matter.TotalFragmentCount==1)break;
       yield return s.Command(part,W(shelf.x,shelf.y,shelf.z));
       yield return until(30,()=>Y(part)>.0f||game.Matter.TotalFragmentCount==1,"and it crawls round the lip onto the shelf");
      }
      // Both halves on the shelf: call them together there (the exit takes one whole body).
      if(game.Matter.TotalFragmentCount>1)yield return s.Merge(W(.14f,.0f,.14f));
      break;
     }
    case "T4":
     {
      // One tap on the lavender chute: COghe glides off it, falls ~30 cm onto the pad and, being elastic, rebounds into the
      // overhang's bare underside and grips it. A tap on the far bank: it crawls round the overhang's lip onto it.
      float Y(int part)=>game.Root.InverseTransformPoint(game.Motion.Centre(part)).y;
      yield return tap(W(-.15f,-.02f-.05f*Mathf.Tan(10*Mathf.Deg2Rad),.10f));
      yield return until(15,()=>Y(0)>-.21f&&Y(0)<-.15f&&game.Motion.Get(0)==null,"Off the chute, down onto the pad, and the rebound grips the overhang's underside");
      yield return s.Go(W(.32f,-.15f,.10f),"Round the overhang's lip onto the far bank");
      break;
     }
    default:throw new NotImplementedException("Tap Slime route "+key);
   }
  }
 }
}
#endif
