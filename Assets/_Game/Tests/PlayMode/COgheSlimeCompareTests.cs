using System.Collections;
using System.IO;
using System.Linq;
using GravityBox.Venom;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace GravityBox.Tests
{
 // Slime Compare (Mrk 30/11/2026: "để 4 màn mới liền sau các màn với điều khiển mới để tao so sánh"): one build plays the Slime Trial
 // rooms S1–S8 (pull-and-release) and then the Tap Slime rooms T1, T2, T3, T5 (tap-to-assign). The shared order exists only for the
 // build (VenomCampaignBuilder.ApplySlimeCompareOrder, put back afterwards); these tests apply it the same way, then check the lists,
 // the Slime picker stepping S8 ▶ T1 and back, that T keeps tap controls, and the reference tap solve of every T room under it.
 public sealed partial class COgheSpatialCampaignTests
 {
  // The builder lives in the Editor assembly, which this one does not reference: call it by reflection (it is the function the build runs).
  static readonly System.Type Builder=System.Type.GetType("GravityBox.Editor.VenomCampaignBuilder, GravityBox.Editor",true);
  static object[] NoArgs=new object[0];
  static T BuilderCall<T>(string method)=>(T)Builder.GetMethod(method,System.Reflection.BindingFlags.Public|System.Reflection.BindingFlags.Static).Invoke(null,NoArgs);
  static string[] CompareKeys()=>BuilderCall<string[]>("SlimeCompareKeys");
  static string[] CompareScenePaths()=>BuilderCall<string[]>("SlimeCompareScenePaths");
  static System.Action ApplyCompareOrder()=>BuilderCall<System.Action>("ApplySlimeCompareOrder");
  static string CompareDefinitionPath(string key)=>key[0]=='S'?$"Assets/_Game/Venom/SlimeTrial/Definitions/Slime{key}.asset":$"Assets/_Game/Venom/SpatialCampaign/Definitions/SpatialPlus{key}.asset";
  static VenomCampaignDefinition CompareDefinition(string key)=>AssetDatabase.LoadAssetAtPath<VenomCampaignDefinition>(CompareDefinitionPath(key));
  static string CompareState(string key){var d=CompareDefinition(key);return $"{key}|{d.Order}|{d.Title}|{d.ProgressKey}|{string.Join(",",d.SceneSequence)}";}

  [Test] public void SlimeCompareListsS1ToS8ThenT1T2T3T5AndTheDefinitionsComeBack()
  {
   var keys=CompareKeys();
   Assert.AreEqual("S1,S2,S3,S4,S5,S6,S7,S8,T1,T2,T3,T5",string.Join(",",keys),"the Slime rooms, then the four finished Tap Slime rooms (T4 is not a level)");
   foreach(string path in CompareScenePaths())Assert.IsTrue(File.Exists(path),path);
   var before=keys.Select(CompareState).ToArray();
   var restore=ApplyCompareOrder();
   try
   {
    var names=CompareScenePaths().Select(Path.GetFileNameWithoutExtension).ToArray();
    for(int i=0;i<keys.Length;i++)
    {
     var def=CompareDefinition(keys[i]);
     Assert.AreEqual(i+1,def.Order,keys[i]);CollectionAssert.AreEqual(names,def.SceneSequence,keys[i]);StringAssert.StartsWith(keys[i]+" · ",def.Title);
     Assert.AreEqual(keys[i][0]=='S'?COgheSlimeControl.ProgressKey:COgheSlimeControl.CompareProgressKey,def.ProgressKey,keys[i]+": S keeps pull-and-release, T must not get it");
    }
    CollectionAssert.AreEqual(keys,names.Select((n,i)=>COgheSlimeControl.RoomName(n,i+1)).ToArray(),"the picker and the developer HUD name every room S1…S8, T1…");
    Assert.AreEqual("9",COgheSlimeControl.RoomName("COgheSpatial11",9),"a scene that is neither a Slime nor a Plus room keeps its position");
   }
   finally{restore();}
   CollectionAssert.AreEqual(before,keys.Select(CompareState).ToArray(),"the repository's own definitions are exactly as they were");
   Assert.AreEqual(new[]{68,69,70,71},new[]{"T1","T2","T3","T5"}.Select(k=>CompareDefinition(k).Order).ToArray(),"T rooms are back at their campaign positions");
   Assert.AreEqual(new[]{1,2,3,4,5,6,7,8},Enumerable.Range(1,8).Select(n=>CompareDefinition("S"+n).Order).ToArray());
   Assert.AreEqual(8,CompareDefinition("S1").SceneSequence.Length,"the Slime Trial build still has its own eight rooms");
  }

  IEnumerator CompareSceneIs(string sceneName)
  {
   for(int i=0;i<600&&SceneManager.GetActiveScene().name!=sceneName;i++)yield return null;
   Assert.AreEqual(sceneName,SceneManager.GetActiveScene().name);
   yield return null;game=Object.FindFirstObjectByType<VenomCampaign>();Assert.IsNotNull(game);
  }

  [UnityTest,Timeout(900000)] public IEnumerator SlimeCompareStepsFromS8IntoT1AndBackWithTapControlsInT()
  {
   var restore=ApplyCompareOrder();bool? product=COgheProductMode.OverrideForTests;
   try
   {
    yield return LoadScene("COgheSlimeS8");
    Assert.IsNotNull(game.Slime,"S8 is under pull-and-release");Assert.AreEqual(12,game.Slime.RoomCount);Assert.IsTrue(game.Slime.Stepper);
    Assert.AreEqual(8,game.Definition.Order);Assert.AreEqual(9,game.Slime.NextRoom,"▶ from S8 is the first Tap Slime room");Assert.AreEqual(7,game.Slime.PreviousRoom);
    Assert.AreEqual("S8",game.Slime.PickerLabel(1));
    game.Load(game.Slime.NextRoom);yield return CompareSceneIs("COgheSpatialPlusT1");
    Assert.AreEqual(9,game.Definition.Order);Assert.AreEqual(12,game.PlayableLevelCount,"the developer HUD lists all twelve rooms");
    StringAssert.StartsWith("T1 · ",game.Definition.Title);
    COgheProductMode.OverrideForTests=true;   // even a phone build with the product shell on must leave this room out of it
    Assert.IsNull(game.Slime,"T1 keeps the tap-to-assign controls");Assert.IsFalse(COgheSlimeControl.Applies(game));Assert.IsFalse(COgheProductMode.Applies(game));Assert.IsNull(game.ProductUI);
    Assert.AreEqual(COgheSlimeControl.CompareProgressKey,game.Definition.ProgressKey);
    // the developer HUD's number buttons are the same calls: T1 is 9, T5 is 12, S8 is 8
    game.Load(12);yield return CompareSceneIs("COgheSpatialPlusT5");Assert.AreEqual(12,game.Definition.Order);Assert.AreEqual("coghe.spatial.plus.t5",game.Definition.Id);
    game.Load(8);yield return CompareSceneIs("COgheSlimeS8");Assert.IsNotNull(game.Slime,"back in S8 the pull-and-release control is on again");
    Assert.AreEqual(9,game.Slime.NextRoom);
   }
   finally{COgheProductMode.OverrideForTests=product;restore();}
  }

  IEnumerator SolvePlusInCompare(string key)
  {
   var restore=ApplyCompareOrder();
   try{yield return SolvePlus(key);StringAssert.StartsWith(key+" · ",game.Definition.Title);Assert.AreEqual(COgheSlimeControl.CompareProgressKey,game.Definition.ProgressKey);}
   finally{restore();}
  }
  [UnityTest,Timeout(900000)] public IEnumerator SlimeCompareT1Solve(){yield return SolvePlusInCompare("T1");}
  [UnityTest,Timeout(900000)] public IEnumerator SlimeCompareT2Solve(){yield return SolvePlusInCompare("T2");}
  [UnityTest,Timeout(900000)] public IEnumerator SlimeCompareT3Solve(){yield return SolvePlusInCompare("T3");}
  [UnityTest,Timeout(900000)] public IEnumerator SlimeCompareT5Solve(){yield return SolvePlusInCompare("T5");}
 }
}
