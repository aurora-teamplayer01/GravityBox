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
  public static IEnumerator Solve(string key,VenomCampaign game,Func<float,Func<bool>,string,IEnumerator> until,COgheSpatialNextScenario s)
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
    default:throw new NotImplementedException("Tap Slime route "+key);
   }
  }
 }
}
#endif
