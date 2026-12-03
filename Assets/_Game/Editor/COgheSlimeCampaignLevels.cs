using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using GravityBox.Venom;
using UnityEditor;
using UnityEngine;

namespace GravityBox.Editor
{
 /// <summary>
 /// Slime campaign S9–S20 (Mrk 02/12/2026: "Tạo thêm 12 levels để đủ 20 levels test", plan PLANS/SLIME_S9_S20_PLAN.md).
 /// The rooms are built exactly like S4–S8 (same shell, same pieces, same scene folder <see cref="SlimeFolder"/>), but they are NOT part of
 /// <see cref="SlimeLevels"/> (that array is the Trial/Compare set S1–S8 and must stay as it is). Each room's builder method lives in
 /// COgheSlimeCampaignRoomsA.cs (S9, S10, S15, S17, S19, S20) or COgheSlimeCampaignRoomsB.cs (S11, S12, S13, S14, S16, S18).
 /// Box size W × H cm: x ± W/2, y from −.30 (floor) to H − .30.
 /// </summary>
 public static partial class VenomCampaignBuilder
 {
  /// <param name="floor">The floor's height in the box frame (−.30 as in S1–S8). VenomCampaign fails any particle more than 2.2 m
  /// from the box origin ("ra ngoài vỏ hộp"), so a tall wide room is lowered to keep its far corners and its vent inside.</param>
  static SlimeLevel R(string key,string title,string goal,float w,float h,Action<ExpansionContext,COgheSlimeControl> build,bool boss=false,float floor=-.30f)=>
   new SlimeLevel{Key=key,Title=title,Goal=goal,Build=build,Boss=boss,Follow=true,Min=new Vector3(-w*.005f,floor,-.10f),Max=new Vector3(w*.005f,h*.01f+floor,.10f)};
  /// <summary>The twelve new rooms in play order (S9 … S20). Sizes are the plan's W × H in cm; titles and goals are placeholders until a room is real.</summary>
  static SlimeLevel[] SlimeCampaignRooms()=>new[]{
   R("S9","S9 · Hai thùng","Đẩy thùng 1 mở cửa, thùng 2 tắt laser.",120,70,SlimeS9),
   R("S10","S10 · Kho máy","Chui khe, mở cửa, lên gió ra lỗ cao.",240,150,SlimeS10,boss:true),
   R("S11","S11 · Hành lang gió","Ném lên gió: gió chở qua vách.",200,60,SlimeS11),
   R("S12","S12 · Giếng xuống","Vào miệng kênh dưới bệ: bám hoặc nảy.",60,160,SlimeS12),
   R("S13","S13 · Nảy rồi chui","Dội vách xanh vào khe thấp.",140,90,SlimeS13),
   R("S14","S14 · Gió ngược","Quạt thổi ngược. Tắt quạt hoặc lao qua.",200,60,SlimeS14),
   R("S15","S15 · Ba cổng","Ba cổng. Thùng 3 húc ngược lại.",240,70,SlimeS15),
   R("S16","S16 · Tháp nảy","Leo bệ so le quanh cột xanh.",80,200,SlimeS16),
   R("S17","S17 · Nhà nhiều tầng","Lên ba tầng. Chui cửa hoặc húc thùng.",200,190,SlimeS17),
   R("S18","S18 · Gió và nảy","Gió đưa lên bệ cao. Dội cột xanh vào hốc.",160,120,SlimeS18),
   R("S19","S19 · Hai lối lớn","Hai lối: trên (bám, nảy, gió) hay dưới.",240,205,SlimeS19),
   R("S20","S20 · Trung tâm","Khe, thùng, bám nảy, gió lên lỗ cao.",300,220,SlimeS20,boss:true,floor:-.80f)};
  /// <summary>S1 … S20 in play order: the campaign build's scene sequence.</summary>
  public static string[] SlimeCampaignKeys()=>SlimeLevels().Select(l=>l.Key).Concat(SlimeCampaignRooms().Select(l=>l.Key)).ToArray();
  public static string[] SlimeCampaignScenePaths()=>SlimeCampaignKeys().Select(SlimeScenePath).ToArray();

  /// <summary>Builds the S9–S20 scenes and definitions (or only the keys named on the command line: <c>-slimeKeys S9,S10</c>), leaving S1–S8 untouched.
  /// Each scene gets the full 20-name sequence and its play order (9 … 20); S1–S8 keep their own.</summary>
  [MenuItem("Gravity Box/COghe/Slime Campaign/Generate S9–S20")]
  public static void GenerateSlimeCampaign()
  {
   PrepareCampaign30Assets();
   foreach(var d in new[]{SlimeFolder,SlimeFolder+"/Definitions",SlimeFolder+"/Meshes"})Directory.CreateDirectory(d);AssetDatabase.Refresh();
   var args=Environment.GetCommandLineArgs();int at=Array.IndexOf(args,"-slimeKeys");var only=at>=0&&at+1<args.Length?args[at+1].Split(',').Select(k=>k.Trim()).ToArray():null;
   var rooms=SlimeCampaignRooms();var names=SlimeCampaignKeys().Select(k=>Path.GetFileNameWithoutExtension(SlimeScenePath(k))).ToArray();
   string old=authoredMeshFolder;var built=new System.Collections.Generic.List<string>();
   try
   {
    authoredMeshFolder=SlimeFolder+"/Meshes";
    for(int i=0;i<rooms.Length;i++){if(only!=null&&!only.Contains(rooms[i].Key))continue;BuildSlime(rooms[i],9+i,names);built.Add(rooms[i].Key);}
   }
   finally{authoredMeshFolder=old;}
   var scenes=EditorBuildSettings.scenes.ToList();
   // only rooms whose scene exists (a missing one would be listed with an empty guid); an entry is re-added so its guid is current
   foreach(var r in rooms){string p=SlimeScenePath(r.Key);scenes.RemoveAll(s=>s.path==p);if(File.Exists(p))scenes.Add(new EditorBuildSettingsScene(p,true));}
   EditorBuildSettings.scenes=scenes.ToArray();AssetDatabase.SaveAssets();
   Debug.Log("SLIME CAMPAIGN GENERATED "+string.Join(",",built));
  }

  // ---- campaign mode (Mrk 02/12/2026: 20 test levels with Home and care) -----------------------------------------------
  public const string SlimeCatalogPath="Assets/_Game/Venom/Resources/COgheUI/SlimeCatalog.asset";
  static string SlimeDefinitionPath(string key)=>$"{SlimeFolder}/Definitions/Slime{key}.asset";
  /// <summary>S10 and S20 close the two chapters (Home opens at the first Boss, as in the old campaign).</summary>
  public static readonly string[] SlimeCampaignBossKeys={"S10","S20"};
  /// <summary>Gives S1–S20 the campaign's play order for a build or a test: <see cref="COgheSlimeControl.CampaignProgressKey"/>
  /// (product shell, Home, care, audio; Codex contract Docs/Verification/COgheSlimeProduct), Order 1–20, the 20-scene
  /// sequence, Boss only on S10 and S20. The Trial/Compare keys stay in the repository; returns the call that puts every field
  /// back (callers run it in a finally block; the assets are saved both ways), as <see cref="ApplySlimeCompareOrder"/> does.</summary>
  public static Action ApplySlimeCampaignOrder()
  {
   var keys=SlimeCampaignKeys();var names=SlimeCampaignScenePaths().Select(Path.GetFileNameWithoutExtension).ToArray();var undo=new List<Action>();
   try
   {
    for(int i=0;i<keys.Length;i++)
    {
     string path=SlimeDefinitionPath(keys[i]);var def=AssetDatabase.LoadAssetAtPath<VenomCampaignDefinition>(path);
     if(def==null)throw new FileNotFoundException("The Slime campaign needs this definition (generate S1–S8 and S9–S20 first)",path);
     int order=def.Order;string title=def.Title,progress=def.ProgressKey;var sequence=def.SceneSequence;bool boss=def.Boss;
     // reload by path: a player build unloads the assets, so the object captured here is destroyed by the time a build's
     // finally block runs (2568ae8b APK build: MissingReferenceException in SetDirty, the order was never put back)
     undo.Add(()=>{var d=AssetDatabase.LoadAssetAtPath<VenomCampaignDefinition>(path);if(d==null)return;d.Order=order;d.Title=title;d.ProgressKey=progress;d.SceneSequence=sequence;d.Boss=boss;EditorUtility.SetDirty(d);});
     string tail=title.Contains(" · ")?title.Substring(title.IndexOf(" · ")+3):title;
     def.Order=i+1;def.Title=keys[i]+" · "+tail;def.SceneSequence=names;def.ProgressKey=COgheSlimeControl.CampaignProgressKey;def.Boss=SlimeCampaignBossKeys.Contains(keys[i]);
     EditorUtility.SetDirty(def);
    }
    AssetDatabase.SaveAssets();
   }
   catch{for(int i=undo.Count-1;i>=0;i--)undo[i]();AssetDatabase.SaveAssets();throw;}
   return()=>{for(int i=undo.Count-1;i>=0;i--)undo[i]();AssetDatabase.SaveAssets();};
  }
  /// <summary>Writes <c>Resources/COgheUI/SlimeCatalog.asset</c>: the 20 definitions in <see cref="SlimeCampaignKeys"/> order (the
  /// scene sequence's order). The runtime never falls back to the old Spatial catalog (Codex contract).</summary>
  [MenuItem("Gravity Box/COghe/Slime Campaign/Write SlimeCatalog")]
  public static COgheProductCatalog WriteSlimeCatalog()
  {
   var levels=SlimeCampaignKeys().Select(k=>{var d=AssetDatabase.LoadAssetAtPath<VenomCampaignDefinition>(SlimeDefinitionPath(k));if(d==null)throw new FileNotFoundException("missing Slime definition",SlimeDefinitionPath(k));return d;}).ToArray();
   Directory.CreateDirectory(Path.GetDirectoryName(SlimeCatalogPath));
   var catalog=AssetDatabase.LoadAssetAtPath<COgheProductCatalog>(SlimeCatalogPath);
   if(catalog==null){catalog=ScriptableObject.CreateInstance<COgheProductCatalog>();catalog.Levels=levels;AssetDatabase.CreateAsset(catalog,SlimeCatalogPath);}
   else{catalog.Levels=levels;EditorUtility.SetDirty(catalog);}
   AssetDatabase.SaveAssets();Debug.Log("SLIME CATALOG "+string.Join(",",levels.Select(l=>l.Id)));return catalog;
  }

  /// <summary>Placeholder room (an empty shell: spawn low left, vent low right) until the real builder method replaces it.</summary>
  static void SlimeStubRoom(ExpansionContext c)
  {
   c.Spawn=new Vector3(slimeMin.x+.15f,slimeMin.y+.045f,0);c.Exit=new Vector3(slimeMax.x,slimeMin.y+.09f,0);c.Outward=Vector3.right;SlimeShell(c);
  }
 }
}
