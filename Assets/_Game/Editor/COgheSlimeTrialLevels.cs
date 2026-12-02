using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using GravityBox.Simulation;
using GravityBox.Venom;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Object=UnityEngine.Object;

namespace GravityBox.Editor
{
 /// <summary>
 /// Slime Trial (Mrk 19/11/2026, Buzz thread 0a0d672f…: "Tạo 3 bài mới thử nghiệm với đề xuất của nhà phát hành"). Three
 /// glass rooms played with one verb, pull-and-release (COgheSlimeControl), on branch claude/slime-physics-trial. They stay
 /// OUT of SpatialOrder, saves and progress: own scenes, definitions (ProgressKey coghe.slime.trial) and meshes under
 /// <see cref="SlimeFolder"/>, a scene sequence of their own (S1 → S2 → S3). Design: Docs/LevelDesign/COghe/SlimeTrial.
 /// S1–S3 are side-on glass boxes 60 × 80 × 20 cm (portrait), S4–S8 set their own size; the lane plane z = 0, bare glass (it grips) unless a
 /// visible lavender coating says otherwise. No floor tape, no soft edges (archived-level rules do not apply).
 /// </summary>
 public static partial class VenomCampaignBuilder
 {
  public const string SlimeFolder="Assets/_Game/Venom/SlimeTrial";
  static readonly Vector3 SlimeMin=new Vector3(-.30f,-.30f,-.10f),SlimeMax=new Vector3(.30f,.50f,.10f);
  /// <summary>The room being built (box-local): S1–S3 use the 60 × 80 × 20 cm <see cref="SlimeMin"/>/<see cref="SlimeMax"/>;
  /// S4–S8 set their own size per level (<see cref="SlimeLevel.Min"/>/<see cref="SlimeLevel.Max"/>).</summary>
  static Vector3 slimeMin=SlimeMin,slimeMax=SlimeMax;
  sealed class SlimeLevel{public string Key,Title,Goal;public bool Hint;public Action<ExpansionContext,COgheSlimeControl> Build;public Vector3 Min=SlimeMin,Max=SlimeMax;public bool Follow,Boss;}
  static SlimeLevel[] SlimeLevels()=>new[]{
   new SlimeLevel{Key="S1",Title="S1 · Nhà tù kính",Goal="Bật slime tới lỗ thông gió trên cao.",Hint=true,Build=SlimeS1},
   new SlimeLevel{Key="S2",Title="S2 · Hành lang laser",Goal="Laser chặn lối ra. Nút dưới sàn tắt laser.",Build=SlimeS2},
   new SlimeLevel{Key="S3",Title="S3 · Quạt khổng lồ",Goal="Quạt chặn ống dưới vách. Ra lỗ bên phải.",Build=SlimeS3},
   // S4–S8 (Mrk 26/11/2026: "thể hiện nhiều hơn tính chất và đặc tính slime"; larger boxes, the camera follows the body)
   new SlimeLevel{Key="S4",Title="S4 · Giếng kính",Goal="Leo lên lỗ trên cao. Dải tím thì trượt.",Build=SlimeS4,Min=new Vector3(-.30f,-.30f,-.10f),Max=new Vector3(.30f,1.50f,.10f),Follow=true},
   new SlimeLevel{Key="S5",Title="S5 · Hành lang khe",Goal="Khe thấp hơn slime: dẹp người mà chui.",Build=SlimeS5,Min=new Vector3(-1.00f,-.30f,-.10f),Max=new Vector3(1.00f,.30f,.10f),Follow=true},
   new SlimeLevel{Key="S6",Title="S6 · Phòng nảy",Goal="Dải xanh nảy bật lại. Lỗ thoát dưới bệ.",Build=SlimeS6,Min=new Vector3(-.60f,-.30f,-.10f),Max=new Vector3(.60f,.90f,.10f),Follow=true},
   new SlimeLevel{Key="S7",Title="S7 · Tháp quạt",Goal="Gió nâng slime đang bay. Thùng bật quạt.",Build=SlimeS7,Min=new Vector3(-.30f,-.30f,-.10f),Max=new Vector3(.30f,1.80f,.10f),Follow=true},
   new SlimeLevel{Key="S8",Title="S8 · Phòng máy",Goal="Leo trên (bám, nảy) hay chui dưới (khe).",Build=SlimeS8,Min=new Vector3(-.80f,-.30f,-.10f),Max=new Vector3(.80f,1.10f,.10f),Follow=true}};
  public static string SlimeScenePath(string key)=>$"{SlimeFolder}/COgheSlime{key}.unity";
  /// <summary>Every Slime Trial room's scene, in picker order (S1–S8): the trial's Android build.</summary>
  public static string[] SlimeScenePaths()=>SlimeLevels().Select(l=>SlimeScenePath(l.Key)).ToArray();

  // ---- Slime Compare (Mrk 30/11/2026: "để 4 màn mới liền sau các màn với điều khiển mới để tao so sánh") ---------------
  // One build to play the pull-and-release rooms S1–S8 and then the four Tap Slime rooms T1, T2, T3, T5 (old tap-to-assign
  // controls) in a row. The rooms keep their own scenes and definitions in the repository; only the build sees the shared order.
  /// <summary>The Tap Slime rooms that follow S8 in the Slime Compare build (T4 is not a finished level).</summary>
  public static readonly string[] SlimeCompareTapKeys={"T1","T2","T3","T5"};
  /// <summary>S1–S8 then T1, T2, T3, T5: the Slime Compare play order.</summary>
  public static string[] SlimeCompareKeys()=>SlimeLevels().Select(l=>l.Key).Concat(SlimeCompareTapKeys).ToArray();
  public static string SlimeCompareScenePath(string key)=>key[0]=='S'?SlimeScenePath(key):SpatialContentPath(key);
  public static string[] SlimeCompareScenePaths()=>SlimeCompareKeys().Select(SlimeCompareScenePath).ToArray();
  static string SlimeCompareDefinitionPath(string key)=>key[0]=='S'?$"{SlimeFolder}/Definitions/Slime{key}.asset":$"{SpatialFolder}/Definitions/SpatialPlus{key}.asset";
  /// <summary>Gives the twelve definitions one play order for a build or a test: Order 1–12, the twelve-scene sequence (so the Slime
  /// picker steps S8 ▶ T1 and the developer HUD lists all twelve), titles "T1 · …". The T rooms take <see cref="COgheSlimeControl.CompareProgressKey"/>:
  /// it keeps the tap controls (the Slime key would put them under pull-and-release) and the product shell off. Returns the call that
  /// puts every field back; callers run it in a finally block and the assets are saved both ways.</summary>
  public static Action ApplySlimeCompareOrder()
  {
   var keys=SlimeCompareKeys();var names=SlimeCompareScenePaths().Select(Path.GetFileNameWithoutExtension).ToArray();var undo=new List<Action>();
   try
   {
    for(int i=0;i<keys.Length;i++)
    {
     string path=SlimeCompareDefinitionPath(keys[i]);var def=AssetDatabase.LoadAssetAtPath<VenomCampaignDefinition>(path);
     if(def==null)throw new FileNotFoundException("Slime Compare needs this definition (generate the Slime Trial and the Spatial campaign first)",path);
     int order=def.Order;string title=def.Title,progress=def.ProgressKey;var sequence=def.SceneSequence;
     undo.Add(()=>{def.Order=order;def.Title=title;def.ProgressKey=progress;def.SceneSequence=sequence;EditorUtility.SetDirty(def);});
     string tail=title.Contains(" · ")?title.Substring(title.IndexOf(" · ")+3):title;
     def.Order=i+1;def.Title=keys[i]+" · "+tail;def.SceneSequence=names;
     if(keys[i][0]!='S')def.ProgressKey=COgheSlimeControl.CompareProgressKey;
     EditorUtility.SetDirty(def);
    }
    AssetDatabase.SaveAssets();
   }
   catch{for(int i=undo.Count-1;i>=0;i--)undo[i]();AssetDatabase.SaveAssets();throw;}
   return()=>{for(int i=undo.Count-1;i>=0;i--)undo[i]();AssetDatabase.SaveAssets();};
  }

  [MenuItem("Gravity Box/COghe/Slime Trial/Generate levels")]
  public static void GenerateSlimeTrial()
  {
   PrepareCampaign30Assets();
   foreach(var d in new[]{SlimeFolder,SlimeFolder+"/Definitions",SlimeFolder+"/Meshes"})Directory.CreateDirectory(d);AssetDatabase.Refresh();
   var levels=SlimeLevels();var names=levels.Select(l=>Path.GetFileNameWithoutExtension(SlimeScenePath(l.Key))).ToArray();
   string old=authoredMeshFolder;
   try{authoredMeshFolder=SlimeFolder+"/Meshes";for(int i=0;i<levels.Length;i++)BuildSlime(levels[i],i+1,names);}
   finally{authoredMeshFolder=old;}
   var scenes=EditorBuildSettings.scenes.ToList();
   foreach(var l in levels){string p=SlimeScenePath(l.Key);if(!scenes.Any(s=>s.path==p))scenes.Add(new EditorBuildSettingsScene(p,true));}
   EditorBuildSettings.scenes=scenes.ToArray();AssetDatabase.SaveAssets();
   Debug.Log("SLIME TRIAL GENERATED "+string.Join(",",levels.Select(l=>l.Key)));
  }

  static Material SlimeMaterial(string name,Color color,bool emissive=false)
  {
   string path=SlimeFolder+"/"+name+".mat";var m=AssetDatabase.LoadAssetAtPath<Material>(path);
   if(m==null){m=new Material(Shader.Find("Universal Render Pipeline/Lit"));AssetDatabase.CreateAsset(m,path);}
   m.shader=Shader.Find("Universal Render Pipeline/Lit");m.SetFloat("_Surface",0);m.renderQueue=2000;m.color=color;m.SetColor("_BaseColor",color);m.SetFloat("_Smoothness",.4f);
   if(emissive){m.EnableKeyword("_EMISSION");m.SetColor("_EmissionColor",color*2.2f);m.globalIlluminationFlags=MaterialGlobalIlluminationFlags.None;}
   EditorUtility.SetDirty(m);return m;
  }
  /// <summary>A flat tinted (transparent) look for glows and printed bands on the back glass.</summary>
  static Material SlimeSprite(string name,Color color)
  {
   string path=SlimeFolder+"/"+name+".mat";var m=AssetDatabase.LoadAssetAtPath<Material>(path);
   if(m==null){m=new Material(Shader.Find("Sprites/Default"));AssetDatabase.CreateAsset(m,path);}
   m.shader=Shader.Find("Sprites/Default");m.color=color;m.renderQueue=3100;EditorUtility.SetDirty(m);return m;
  }
  /// <summary>A quad printed on the back glass (presentation): x/y box-local rectangle.</summary>
  static Transform BackPrint(Transform parent,string name,Vector2 min,Vector2 max,Material material,float depth=.004f)
  {
   var q=MechanismVisual(parent,name,new Vector3((min.x+max.x)*.5f,(min.y+max.y)*.5f,slimeMax.z-depth),new Vector3(max.x-min.x,max.y-min.y,1),material,PrimitiveType.Quad);
   if(parent.lossyScale!=Vector3.one){q.position=parent.root.TransformPoint(q.localPosition);}
   q.GetComponent<Renderer>().shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;return q;
  }
  static Material SlimeInk()
  {
   string path=SlimeFolder+"/Slime ink.mat";var m=AssetDatabase.LoadAssetAtPath<Material>(path);
   if(m==null){m=new Material(Shader.Find("Sprites/Default"));AssetDatabase.CreateAsset(m,path);}
   m.shader=Shader.Find("Sprites/Default");m.renderQueue=4000;EditorUtility.SetDirty(m);return m;
  }

  static void BuildSlime(SlimeLevel d,int order,string[] names)
  {
   meshSerial=(990+order)*1000;slimeMin=d.Min;slimeMax=d.Max;slimeOwnLook.Clear();var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
   var owner=new GameObject("COghe Slime Trial · "+d.Title).AddComponent<VenomLevelController>();
   owner.MatterProfile=AssetDatabase.LoadAssetAtPath<VenomProfile>(Folder+"/Matter.asset");owner.ControlMode=VenomControlMode.TouchSurface;
   owner.RotationProfile=AssetDatabase.LoadAssetAtPath<RotationSettings>("Assets/_Game/PhysicsLab/Profiles/Hand rotation.asset");owner.IndicatorMaterial=mint;owner.ApertureRadius=.046f;
   var game=owner.gameObject.AddComponent<VenomCampaign>();string path=$"{SlimeFolder}/Definitions/Slime{d.Key}.asset";var def=AssetDatabase.LoadAssetAtPath<VenomCampaignDefinition>(path);
   if(def==null){def=ScriptableObject.CreateInstance<VenomCampaignDefinition>();AssetDatabase.CreateAsset(def,path);}
   def.Id="coghe.slime."+d.Key.ToLowerInvariant();def.Order=order;def.Title=d.Title;def.Lesson=d.Goal;def.ViewOnly=false;def.CanRotate=false;def.Passive=false;def.Boss=d.Boss;
   def.ProgressKey=COgheSlimeControl.ProgressKey;def.CameraEuler=new Vector3(6,0,0);def.CameraZones=Array.Empty<VenomCameraZone>();def.InitialCameraZone=-1;def.PreferGripForExit=false;
   def.SceneSequence=names;game.Definition=def;
   owner.Apparatus=new GameObject("Apparatus").transform;owner.Apparatus.SetParent(owner.transform,false);
   var pivot=new GameObject("Fixed chamber",typeof(Rigidbody),typeof(BoxRotationController));pivot.transform.SetParent(owner.Apparatus,false);pivot.GetComponent<Rigidbody>().isKinematic=true;pivot.GetComponent<Rigidbody>().useGravity=false;owner.Rotation=pivot.GetComponent<BoxRotationController>();
   var c=new ExpansionContext{Number=900+order,Owner=owner,Game=game,Definition=def,Root=pivot.transform};
   var control=owner.gameObject.AddComponent<COgheSlimeControl>();
   control.RoomMin=slimeMin;control.RoomMax=slimeMax;control.Lane=0;control.Goal=d.Goal;control.Hint=d.Hint;control.Follow=d.Follow;control.Ink=SlimeInk();control.Font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
   d.Build(c,control);
   var floor=c.Surfaces[0];
   owner.Spawn=new GameObject("Spawn").transform;owner.Spawn.SetParent(c.Root,false);owner.Spawn.localPosition=c.Spawn;
   owner.Outlet=new GameObject("Final exit").transform;owner.Outlet.SetParent(c.Root,false);owner.Outlet.localPosition=c.Exit;owner.Outlet.localRotation=Quaternion.LookRotation(c.Outward,Vector3.up);Ring(owner.Outlet,Vector2.zero,owner.ApertureRadius,.0032f,mint);
   // A wall vent is seen edge-on from the side camera: a short mint duct outside the hole and a printed mark on the back
   // glass make it readable (presentation only).
   var exitMint=SlimeMaterial("Exit mint",new Color(.30f,.85f,.66f),true);
   var duct=MechanismVisual(c.Root,"Exit duct",c.Exit+c.Outward*.018f,new Vector3(.104f,.018f,.104f),exitMint,PrimitiveType.Cylinder);duct.localRotation=Quaternion.FromToRotation(Vector3.up,c.Outward);
   var mark=new GameObject("Exit mark",typeof(LineRenderer)).GetComponent<LineRenderer>();mark.transform.SetParent(c.Root,false);mark.useWorldSpace=false;mark.sharedMaterial=exitMint;mark.startWidth=mark.endWidth=.004f;mark.positionCount=33;
   for(int i=0;i<=32;i++){float a=Mathf.PI*.5f+i*Mathf.PI/32;float sx=c.Outward.x>0?1:-1;mark.SetPosition(i,new Vector3(c.Exit.x+sx*Mathf.Cos(a)*owner.ApertureRadius,c.Exit.y+Mathf.Sin(a)*owner.ApertureRadius,slimeMax.z-.003f));}
   var label=new GameObject("Exit label",typeof(TextMesh)).GetComponent<TextMesh>();label.transform.SetParent(c.Root,false);float labelUp=c.Exit.y+owner.ApertureRadius+.025f<slimeMax.y-.03f?owner.ApertureRadius+.025f:-(owner.ApertureRadius+.025f);   // under a vent near the roof (S7)
   label.transform.localPosition=c.Exit-c.Outward*.07f+Vector3.up*labelUp+Vector3.forward*(slimeMax.z-.004f);
   label.text="LỐI RA";label.fontSize=64;label.characterSize=.005f;label.anchor=TextAnchor.MiddleCenter;label.color=new Color(.10f,.55f,.40f);label.font=control.Font;label.GetComponent<MeshRenderer>().sharedMaterial=control.Font.material;
   game.Surfaces=c.Surfaces.ToArray();game.Props=c.Props.ToArray();owner.CrawlFaces=Enumerable.Repeat(floor.Shape,6).ToArray();foreach(var prop in c.Props)prop.transform.SetParent(owner.Apparatus,true);
   var camera=new GameObject("Camera",typeof(Camera),typeof(AudioListener)).GetComponent<Camera>();camera.transform.SetParent(owner.transform,false);camera.tag="MainCamera";camera.orthographic=true;camera.nearClipPlane=.005f;camera.farClipPlane=15;camera.clearFlags=CameraClearFlags.SolidColor;camera.transform.rotation=Quaternion.Euler(def.CameraEuler);camera.transform.position=-camera.transform.forward*3;owner.View=camera;
   // ApplyExpansionLevel reads a "content number" from the Id's last part, else from Order: S12, S13, S15, S19, S20 … would
   // get the old campaign's level-specific art (S19 crashed in the Cooperation art). ViewOnly makes it -1 (no content art)
   // for the call; S1–S8 (orders 1–8 match no content branch) build exactly as before.
   Lighting();def.ViewOnly=true;try{COgheDayLabBuilder.ApplyExpansionLevel(game,$"Meshes/SlimeTrial/{d.Key}");}finally{def.ViewOnly=false;}COgheDayLabBuilder.ApplyGlassPreview(game,true);
   var ivory=SpatialMaterial("Ivory bodies",new Color(.88f,.87f,.76f));var slipMat=SpatialMaterial("Lavender slippery",new Color(.53f,.48f,.72f));
   foreach(var p in c.Surfaces)if(!p.ExteriorGlass&&p!=floor&&p.GetComponent<Renderer>()!=null&&p.GetComponentInParent<VenomMovableProp>()==null&&!slimeOwnLook.Contains(p))p.GetComponent<Renderer>().sharedMaterial=p.Slippery?slipMat:ivory;
   EditorUtility.SetDirty(def);EditorSceneManager.SaveScene(scene,SlimeScenePath(d.Key));
  }

  /// <summary>Floor and five bare glass panes; the exit vent is cut in the pane facing <see cref="ExpansionContext.Outward"/>.</summary>
  static List<VenomSurfacePatch> SlimeShell(ExpansionContext c)
  {
   Vector3 min=slimeMin,max=slimeMax,mid=(min+max)*.5f,size=max-min;
   Panel(c.Root,"Laboratory floor",new Vector3(mid.x,min.y,mid.z),Vector3.up,new Vector2(size.x,size.z),stone,false,Vector2.zero,0,c.Surfaces);
   var pos=new[]{new Vector3(mid.x,max.y,mid.z),new Vector3(mid.x,mid.y,min.z),new Vector3(mid.x,mid.y,max.z),new Vector3(min.x,mid.y,mid.z),new Vector3(max.x,mid.y,mid.z)};
   var normal=new[]{Vector3.down,Vector3.forward,Vector3.back,Vector3.right,Vector3.left};
   var dims=new[]{new Vector2(size.x,size.z),new Vector2(size.x,size.y),new Vector2(size.x,size.y),new Vector2(size.z,size.y),new Vector2(size.z,size.y)};
   var panes=new List<VenomSurfacePatch>();
   for(int i=0;i<5;i++)
   {
    bool hole=Vector3.Dot(normal[i],c.Outward)<-.9f;var rot=Quaternion.LookRotation(normal[i],i==0?Vector3.forward:Vector3.up);var local=Quaternion.Inverse(rot)*(c.Exit-pos[i]);
    var p=Panel(c.Root,"Outer pane "+i,pos[i],normal[i],dims[i],glass,hole,new Vector2(local.x,local.y),hole?c.Owner.ApertureRadius:0,c.Surfaces);
    p.ExteriorGlass=true;p.Selectable=true;p.Slippery=false;panes.Add(p);
   }
   return panes;   // roof, front, back, left, right
  }
  /// <summary>A visible lavender coating on a pane (box-local rectangle, its plane is the pane's): no grip there.</summary>
  static void SlimeCoating(VenomSurfacePatch pane,Vector3 a,Vector3 b)
  {
   Vector3 p=pane.transform.InverseTransformPoint(pane.transform.parent.TransformPoint(a)),q=pane.transform.InverseTransformPoint(pane.transform.parent.TransformPoint(b));
   var rect=Rect.MinMaxRect(Mathf.Min(p.x,q.x),Mathf.Min(p.y,q.y),Mathf.Max(p.x,q.x),Mathf.Max(p.y,q.y));
   var list=(pane.SlipRegions??Array.Empty<Rect>()).ToList();list.Add(rect);pane.SlipRegions=list.ToArray();
   Overlay(pane,rect,SpatialMaterial("Lavender slippery",new Color(.53f,.48f,.72f)));
   // seen edge-on from the side camera: the coating is also printed as a lavender band on the back glass beside it
   var band=SlimeSprite("Coating band",new Color(.55f,.45f,.85f,.55f));var root=pane.transform.parent;
   Vector2 lo=new Vector2(Mathf.Min(a.x,b.x),Mathf.Min(a.y,b.y)),hi=new Vector2(Mathf.Max(a.x,b.x),Mathf.Max(a.y,b.y));
   Vector3 roomMid=(slimeMin+slimeMax)*.5f;   // S1–S3: x 0, y .10
   if(hi.x-lo.x<.001f){float side=lo.x<roomMid.x?1:-1;lo.x=Mathf.Min(lo.x,lo.x+side*.014f);hi.x=Mathf.Max(hi.x,hi.x+side*.014f);}
   if(hi.y-lo.y<.001f){float side=lo.y<roomMid.y?1:-1;lo.y=Mathf.Min(lo.y,lo.y+side*.014f);hi.y=Mathf.Max(hi.y,hi.y+side*.014f);}
   BackPrint(root,"Coating band (back glass)",lo,hi,band);
  }
  static void SlimeAllSlick(List<VenomSurfacePatch> faces){foreach(var f in faces)f.Slippery=true;}

  // S1 · Nhà tù kính — learn the verb. A plain glass box; the vent is high in the right wall, 45 cm over the floor: one
  // strong, well-aimed launch reaches it, or two smaller ones (stick to the wall, hop up). Every miss sticks somewhere and
  // can be corrected from there.
  static void SlimeS1(ExpansionContext c,COgheSlimeControl control)
  {
   c.Spawn=new Vector3(-.14f,-.255f,0);c.Exit=new Vector3(.30f,.20f,0);c.Outward=Vector3.right;SlimeShell(c);
  }

  // S2 · Hành lang laser — the same verb on the environment. The slime starts on a ledge on the left; a red laser curtain
  // (full height and depth) closes the right strip with the exit. A crate on a floor rail must be rammed from its left
  // side, low, onto the pad that switches the laser off: arcs from the ledge land on top of the crate (which does not move
  // it), so the player first drops to the floor beside it. The rail's end is the lip: an overshoot cannot pass it; a
  // weak hit can be repeated; a hit from the right only returns the crate to its start.
  static void SlimeS2(ExpansionContext c,COgheSlimeControl control)
  {
   c.Spawn=new Vector3(-.24f,-.055f,0);c.Exit=new Vector3(.30f,-.06f,0);c.Outward=Vector3.right;SlimeShell(c);
   NextPlinth(c,"Start ledge",new Vector3(-.24f,-.20f,0),new Vector3(.12f,.20f,.20f));   // slick sides: a drop slides to the floor (a body wedged gripless against one may still launch: COgheSlimeControl.RestingLaunchSeconds)
   var crate=SlimeCrate(c,"Crate",new Vector3(.00f,-.268f,0),Vector3.right,.06f,.06f);   // lower than the slime: a ram too high or too hard rides over it into the laser
   var pad=SlimePad(c,"Laser pad",crate,new Vector3(.06f,-.2975f,0));
   var laser=new GameObject("Laser curtain",typeof(COgheSlimeLaser)).GetComponent<COgheSlimeLaser>();laser.transform.SetParent(c.Root,false);
   laser.Pad=pad;laser.Centre=new Vector3(.17f,.10f,0);laser.HalfSize=new Vector3(.004f,.40f,.10f);
   var red=SlimeMaterial("Laser red",new Color(1f,.10f,.08f),true);var beams=new List<Renderer>();
   for(int i=0;i<7;i++){var b=MechanismVisual(c.Root,"Laser beam",new Vector3(.17f,.10f,-.075f+i*.025f),new Vector3(.005f,.40f,.005f),red,PrimitiveType.Cylinder);beams.Add(b.GetComponent<Renderer>());}
   for(int i=0;i<6;i++){var b=MechanismVisual(c.Root,"Laser beam",new Vector3(.17f,-.27f+i*.14f,0),new Vector3(.002f,.10f,.002f),red,PrimitiveType.Cylinder);b.localRotation=Quaternion.Euler(90,0,0);beams.Add(b.GetComponent<Renderer>());}
   beams.Add(BackPrint(c.Root,"Laser glow (back glass)",new Vector2(.158f,-.30f),new Vector2(.182f,.50f),SlimeSprite("Laser glow",new Color(1f,.15f,.1f,.30f))).GetComponent<Renderer>());
   laser.Beams=beams.ToArray();
   foreach(float y in new[]{-.293f,.493f})MechanismVisual(c.Root,"Laser emitter",new Vector3(.17f,y,0),new Vector3(.03f,.014f,.19f),metal);
  }

  // S3 · Quạt khổng lồ — two ways out. A slick glass divider (38 cm, too tall to clear with any launch) splits the room;
  // the exit is low in the right wall of the right chamber. The giant fan in the divider's floor duct runs: its guard
  // shutter closes the duct, and its air rises as an updraft up the divider's left face and turns right under the roof.
  // Way A, ride the wind: launch into the updraft, it lifts the slime over the divider and drops it in the right chamber.
  // Way B, stop the fan: ram the crate onto the pad by the left wall, the fan stops, the shutter opens, launch through the
  // duct. The left wall and roof are coated above 15 cm (no climbing out over the divider).
  static void SlimeS3(ExpansionContext c,COgheSlimeControl control)
  {
   c.Spawn=new Vector3(-.08f,-.255f,0);c.Exit=new Vector3(.30f,-.21f,0);c.Outward=Vector3.right;var panes=SlimeShell(c);
   SlimeCoating(panes[3],new Vector3(-.30f,-.15f,-.10f),new Vector3(-.30f,.50f,.10f));   // left wall above the crate
   SlimeCoating(panes[0],new Vector3(-.30f,.50f,-.10f),new Vector3(.30f,.50f,.10f));     // roof
   SlimeAllSlick(NextPlinth(c,"Divider",new Vector3(.06f,.095f,0),new Vector3(.02f,.57f,.20f)));   // y -.19 … .38
   var guardFaces=NextPlinth(c,"Fan guard shutter",new Vector3(.06f,-.245f,0),new Vector3(.012f,.11f,.20f));SlimeAllSlick(guardFaces);
   var guard=new GameObject("Fan guard (closed while the fan runs)").transform;guard.SetParent(c.Root,false);foreach(var f in guardFaces)f.transform.SetParent(guard,true);
   var louvre=SlimeMaterial("Fan guard grey",new Color(.42f,.47f,.50f));foreach(var f in guardFaces){var r=f.GetComponent<Renderer>();if(r!=null)r.sharedMaterial=louvre;}
   for(int i=0;i<4;i++)MechanismVisual(guard,"Guard louvre",new Vector3(.052f,-.285f+i*.028f,0),new Vector3(.004f,.006f,.19f),metal);
   var crate=SlimeCrate(c,"Crate",new Vector3(-.20f,-.263f,0),Vector3.left,.05f,.07f);
   var pad=SlimePad(c,"Fan pad",crate,new Vector3(-.25f,-.2975f,0));
   var fan=new GameObject("Giant fan",typeof(COgheSlimeFan)).GetComponent<COgheSlimeFan>();fan.transform.SetParent(c.Root,false);fan.Pad=pad;fan.Guard=guard.gameObject;
   fan.Zones=new[]{
    new COgheSlimeFan.Zone{Centre=new Vector3(.005f,.19f,0),HalfSize=new Vector3(.045f,.25f,.10f),Accel=new Vector3(0,9.81f,0),HoldVertical=true,VerticalSpeed=1.0f,Gain=10,Flow=Vector3.up},   // updraft x -.04….05, y -.06….44
    new COgheSlimeFan.Zone{Centre=new Vector3(.10f,.455f,0),HalfSize=new Vector3(.14f,.045f,.10f),Accel=new Vector3(14,9.81f,0),HoldVertical=true,VerticalSpeed=0,Gain=8,Flow=Vector3.right}};  // lid x -.04….24, y .41….50
   // the fan: a housing ring in the duct's left mouth, four blades, spinning on the x axis
   // the giant fan faces the camera from the back glass, under the chimney (a side camera sees a duct fan edge-on)
   var steel=SlimeMaterial("Fan steel",new Color(.70f,.74f,.78f));Vector3 hubAt=new Vector3(-.005f,-.17f,slimeMax.z-.02f);
   var housing=MechanismVisual(c.Root,"Fan housing",hubAt+Vector3.forward*.008f,new Vector3(.17f,.006f,.17f),steel,PrimitiveType.Cylinder);housing.localRotation=Quaternion.Euler(90,0,0);
   var blades=new GameObject("Fan blades").transform;blades.SetParent(c.Root,false);blades.localPosition=hubAt;fan.Blades=blades;fan.SpinAxis=Vector3.forward;
   var bladeMat=SlimeMaterial("Fan blade",new Color(.20f,.55f,.70f));
   for(int i=0;i<4;i++){var b=MechanismVisual(blades,"Fan blade",Vector3.zero,new Vector3(.026f,.072f,.004f),bladeMat);b.localRotation=Quaternion.Euler(0,0,i*90);b.localPosition=b.localRotation*new Vector3(0,.040f,0);b.localRotation*=Quaternion.Euler(0,25,0);}
   MechanismVisual(blades,"Fan hub",Vector3.zero,new Vector3(.03f,.006f,.03f),steel,PrimitiveType.Cylinder).localRotation=Quaternion.Euler(90,0,0);
   var glow=SlimeSprite("Air glow",new Color(.55f,.80f,1f,.22f));
   fan.AirGlow=new[]{BackPrint(c.Root,"Updraft (back glass)",new Vector2(-.04f,-.06f),new Vector2(.05f,.44f),glow).GetComponent<Renderer>(),BackPrint(c.Root,"Lid wind (back glass)",new Vector2(-.04f,.41f),new Vector2(.24f,.50f),glow).GetComponent<Renderer>()};
   // the shutter is drawn on the back glass too (closed: grey slats over the duct; it vanishes with the guard)
   var slat=SlimeSprite("Shutter slats",new Color(.30f,.34f,.38f,.85f));
   for(int i=0;i<5;i++)BackPrint(guard,"Shutter slat (back glass)",new Vector2(.035f,-.30f+i*.022f),new Vector2(.085f,-.288f+i*.022f),slat,.003f);
   // the updraft's printed guide on the back glass: arrows up the divider and along the roof
   var air=SlimeMaterial("Wind white",new Color(.92f,.97f,1f));var streaks=new List<Transform>();var zones=new List<int>();
   for(int i=0;i<8;i++){var s=MechanismVisual(c.Root,"Wind streak",new Vector3(-.03f+(i%3)*.03f,0,-.06f+(i%4)*.04f),new Vector3(.05f,.003f,.003f),air);streaks.Add(s);zones.Add(0);}
   for(int i=0;i<6;i++){var s=MechanismVisual(c.Root,"Wind streak",new Vector3(0,.43f+(i%3)*.025f,-.06f+(i%4)*.04f),new Vector3(.05f,.003f,.003f),air);streaks.Add(s);zones.Add(1);}
   fan.Streaks=streaks.ToArray();fan.StreakZones=zones.ToArray();
  }

  /// <summary>Coats a whole wall pane lavender between <paramref name="y0"/> and <paramref name="y1"/> except the bare (gripping)
  /// patches <paramref name="bare"/> (pairs of box-local y).</summary>
  static void SlimeWallBands(VenomSurfacePatch pane,float x,float y0,float y1,params float[] bare)
  {
   float y=y0;
   for(int i=0;i+1<bare.Length;i+=2){if(bare[i]>y+.001f)SlimeCoating(pane,new Vector3(x,y,slimeMin.z),new Vector3(x,bare[i],slimeMax.z));y=bare[i+1];}
   if(y1>y+.001f)SlimeCoating(pane,new Vector3(x,y,slimeMin.z),new Vector3(x,y1,slimeMax.z));
  }

  // S4 · Giếng kính — STICK. A 60 × 180 cm glass well; the camera follows the body up and down. Both walls are lavender
  // (slick) except staggered bare patches, 20 cm tall, alternating right/left every 25 cm: the body climbs by hopping
  // across the well from patch to patch (each hop ≈ 53 cm across, 25 cm up). A short hop hits slick glass and slides down
  // onto the patch below on that wall (or the floor): a miss costs height, never the level. The roof is bare glass too.
  // The exit is high in the left wall, beside the top patch.
  static void SlimeS4(ExpansionContext c,COgheSlimeControl control)
  {
   c.Spawn=new Vector3(0,-.255f,0);c.Exit=new Vector3(-.30f,1.34f,0);c.Outward=Vector3.left;var panes=SlimeShell(c);
   SlimeWallBands(panes[4],slimeMax.x,slimeMin.y,slimeMax.y,.00f,.20f,.50f,.70f,1.00f,1.20f);   // right: R1 R2 R3
   SlimeWallBands(panes[3],slimeMin.x,slimeMin.y,slimeMax.y,.25f,.45f,.75f,.95f,1.22f,1.50f);    // left: L1 L2, the exit patch
  }


  // S5 · Hành lang khe — SQUEEZE. A 200 × 60 cm corridor, the camera follows sideways. Three glass walls reach the roof;
  // each leaves a slit 3.5 cm high under it (the resting body is ≈ 6.8 cm tall): the soft body flattens and flows
  // through (probe 27/11/2026: every power from 10 % to 100 % passes a 3.5 cm floor slit; the body is 3.3 cm tall in
  // it). D1: a plain floor slit. D2: a 24 cm long low tunnel. D3: a slit on top of a 12 cm step. The walls' faces are
  // lavender: a throw into a wall grips nothing and slides down in front of its slit. Exit low in the right wall.
  static void SlimeS5(ExpansionContext c,COgheSlimeControl control)
  {
   c.Spawn=new Vector3(-.85f,-.255f,0);c.Exit=new Vector3(1.00f,-.10f,0);c.Outward=Vector3.right;SlimeShell(c);
   const float slit=.035f;float roof=slimeMax.y;
   SlimeAllSlick(NextPlinth(c,"Slit wall 1",new Vector3(-.53f,(slimeMin.y+slit+roof)*.5f,0),new Vector3(.04f,roof-slimeMin.y-slit,.20f)));
   SlimeAllSlick(NextPlinth(c,"Low tunnel",new Vector3(.02f,(slimeMin.y+slit+roof)*.5f,0),new Vector3(.24f,roof-slimeMin.y-slit,.20f)));
   NextPlinth(c,"Step",new Vector3(.70f,-.24f,0),new Vector3(.60f,.12f,.20f));   // x .40…1.00, top −.18: bare top, slick riser
   SlimeAllSlick(NextPlinth(c,"Slit wall 3",new Vector3(.62f,(-.18f+slit+roof)*.5f,0),new Vector3(.04f,roof-(-.18f+slit),.20f)));
   // the slits' mouths are printed on the back glass (a slit is seen edge-on): a lavender lip line over each
   var lip=SlimeSprite("Slit lip",new Color(.42f,.36f,.70f,.85f));
   foreach(var (x0,x1,y) in new[]{(-.55f,-.51f,slimeMin.y+slit),(-.10f,.14f,slimeMin.y+slit),(.60f,.64f,-.18f+slit)})BackPrint(c.Root,"Slit lip (back glass)",new Vector2(x0-.01f,y),new Vector2(x1+.01f,y+.006f),lip,.003f);
  }

  // S6 · Phòng nảy — ELASTIC. 120 × 120 cm, the camera follows both ways. Green bands are slick (no grip) and restitutive:
  // the soft body rebounds with about 0.65 of its speed (probe 27/11/2026, PhysX bounciness 0.9, combine Maximum). The
  // slime starts on a high ledge (top left); the exit is in the pocket UNDER that ledge (left wall, low), so no throw can
  // fly into it from the ledge: it must turn back. Single bank: off the green divider post. Double bank: off the green
  // band on the left wall above the ledge (or the ceiling band), then the post. A throw that lands on the floor is a correction (a flat shot enters the pocket); the
  // post stops 20 cm over the floor, so the right half is never a dead end. The floor left of the post is lavender: a
  // banked body lands and slides on into the vent (a body at rest there may launch after 1 s, the resting rule).
  static void SlimeS6(ExpansionContext c,COgheSlimeControl control)
  {
   c.Spawn=new Vector3(-.48f,.545f,0);c.Exit=new Vector3(-.60f,-.235f,0);c.Outward=Vector3.left;SlimeShell(c);   // the vent near floor level: a body sliding home leaves through it (−.245 left glass so thin under the hole that a fast exit pushed a particle through it: wander)
   SlimeCoating(c.Surfaces[0],new Vector3(-.60f,slimeMin.y,slimeMin.z),new Vector3(.00f,slimeMin.y,slimeMax.z));   // slick floor left of the post: a banked body slides into the pocket (search v1: 20/306 banks stopped on bare floor inside it)
   NextPlinth(c,"Spawn ledge",new Vector3(-.47f,.25f,0),new Vector3(.26f,.50f,.20f));   // x −.60…−.34, y .00….50: bare top, slick sides and underside
   SlimeBounceBand(c,"Divider post",new Vector3(.02f,.225f,0),new Vector3(.04f,.65f,.20f));   // x .00….04, y −.10….55
   SlimeBounceBand(c,"Ceiling band",new Vector3(-.20f,.885f,0),new Vector3(.80f,.03f,.20f));  // x −.60….20, y .87….90
   SlimeBounceBand(c,"Left wall band",new Vector3(-.5925f,.70f,0),new Vector3(.015f,.30f,.20f)); // x −.60…−.585, y .55….85: a throw up-left comes back right (search v2: the ceiling + post double bank was one grid cell)
  }

  // S7 · Tháp quạt — LIGHT. A 60 × 210 cm tower, the camera follows up. Both walls are lavender: no climbing. Three updraft
  // shafts carry the light airborne body up (1 m/s) and a lid of wind sets it down on a rest ledge, where it sticks (the
  // wind never blows a stuck body). Shaft A always runs; shaft B starts when the crate on ledge 1 is rammed onto its pad;
  // shaft C when the crate on ledge 2 is. No launch climbs a ledge-to-ledge step without wind (60 cm). A miss falls back
  // into a running shaft or onto a lower ledge. Exit in the right wall beside the top ledge.
  static void SlimeS7(ExpansionContext c,COgheSlimeControl control)
  {
   c.Spawn=new Vector3(.15f,-.255f,0);c.Exit=new Vector3(.30f,1.65f,0);c.Outward=Vector3.right;var panes=SlimeShell(c);
   SlimeWallBands(panes[3],slimeMin.x,slimeMin.y,slimeMax.y);SlimeWallBands(panes[4],slimeMax.x,slimeMin.y,1.55f);   // right wall bare beside the top ledge only
   SlimeCoating(panes[0],new Vector3(slimeMin.x,slimeMax.y,slimeMin.z),new Vector3(slimeMax.x,slimeMax.y,slimeMax.z));   // slick roof: an updraft overshoot stays in the wind lid (v3: 59/64 stuck to the bare roof)
   NextPlinth(c,"Ledge 1",new Vector3(.14f,.36f,0),new Vector3(.32f,.04f,.20f));    // x −.02….30, top .38
   NextPlinth(c,"Ledge 2",new Vector3(-.16f,.98f,0),new Vector3(.28f,.04f,.20f));   // x −.30…−.02, top 1.00
   NextPlinth(c,"Ledge 3",new Vector3(.16f,1.58f,0),new Vector3(.28f,.04f,.20f));   // x .02….30, top 1.60
   var crateA=SlimeCrate(c,"Crate 1",new Vector3(.17f,.417f,0),Vector3.right,.05f,.07f);var padA=SlimePad(c,"Shaft B pad",crateA,new Vector3(.22f,.3825f,0));
   var crateB=SlimeCrate(c,"Crate 2",new Vector3(-.17f,1.037f,0),Vector3.left,.05f,.07f);var padB=SlimePad(c,"Shaft C pad",crateB,new Vector3(-.22f,1.0025f,0));
   // shaft A hugs the left wall: a throw into it meets slick glass inside the wind instead of crossing it (v1, a free
   // 16 cm column, was crossed in 0.1 s: 0/126 throws lifted); B and C rise over their ledges: a launch straight up rides them
   SlimeShaft(c,"Shaft A",null,new Vector2(-.30f,-.12f),-.25f,.46f,new Vector2(-.30f,-.02f),1);
   SlimeShaft(c,"Shaft B",padA,new Vector2(-.02f,.20f),.45f,1.10f,new Vector2(-.02f,.20f),-1);
   SlimeShaft(c,"Shaft C",padB,new Vector2(-.26f,-.02f),1.05f,1.70f,new Vector2(-.26f,.02f),1);   // its lid holds the body at ~1.69 m, clear of the roof (v2: 1.70 m roof, the body stuck to it, 3/64)
  }
  /// <summary>An updraft column x0…x1, y0…y1 (holds 1 m/s up) under a lid of wind (x range <paramref name="lid"/>, 9 cm
  /// tall, pushing toward <paramref name="side"/>), driven by a fan on the back glass at its foot. Runs while
  /// <paramref name="pad"/> is loaded (null: always).</summary>
  static COgheSlimeFan SlimeShaft(ExpansionContext c,string name,COgheSlimePad pad,Vector2 x,float y0,float y1,Vector2 lid,int side)
  {
   var fan=new GameObject(name,typeof(COgheSlimeFan)).GetComponent<COgheSlimeFan>();fan.transform.SetParent(c.Root,false);fan.Pad=pad;fan.RunsWhenLoaded=pad!=null;
   float lidY0=y1-.06f,lidY1=y1+.03f;
   fan.Zones=new[]{
    new COgheSlimeFan.Zone{Centre=new Vector3((x.x+x.y)*.5f,(y0+y1)*.5f,0),HalfSize=new Vector3((x.y-x.x)*.5f,(y1-y0)*.5f,.10f),Accel=new Vector3(0,9.81f,0),HoldVertical=true,VerticalSpeed=1.0f,Gain=10,Flow=Vector3.up,Centring=6},   // holds a light body in the column (v4 search: sideways drift left it patchy)
    new COgheSlimeFan.Zone{Centre=new Vector3((lid.x+lid.y)*.5f,(lidY0+lidY1)*.5f,0),HalfSize=new Vector3((lid.y-lid.x)*.5f,(lidY1-lidY0)*.5f,.10f),Accel=new Vector3(14*side,9.81f,0),HoldVertical=true,VerticalSpeed=0,Gain=8,Flow=Vector3.right*side}};
   var steel=SlimeMaterial("Fan steel",new Color(.70f,.74f,.78f));Vector3 hubAt=new Vector3((x.x+x.y)*.5f,y0+.03f,slimeMax.z-.02f);
   var housing=MechanismVisual(c.Root,name+" housing",hubAt+Vector3.forward*.008f,new Vector3(.12f,.006f,.12f),steel,PrimitiveType.Cylinder);housing.localRotation=Quaternion.Euler(90,0,0);
   var blades=new GameObject(name+" blades").transform;blades.SetParent(c.Root,false);blades.localPosition=hubAt;fan.Blades=blades;fan.SpinAxis=Vector3.forward;
   var bladeMat=SlimeMaterial("Fan blade",new Color(.20f,.55f,.70f));
   for(int i=0;i<4;i++){var b=MechanismVisual(blades,"Fan blade",Vector3.zero,new Vector3(.018f,.05f,.004f),bladeMat);b.localRotation=Quaternion.Euler(0,0,i*90);b.localPosition=b.localRotation*new Vector3(0,.028f,0);b.localRotation*=Quaternion.Euler(0,25,0);}
   var glow=SlimeSprite("Air glow",new Color(.55f,.80f,1f,.22f));
   fan.AirGlow=new[]{BackPrint(c.Root,name+" updraft (back glass)",new Vector2(x.x,y0),new Vector2(x.y,y1),glow).GetComponent<Renderer>(),BackPrint(c.Root,name+" lid (back glass)",new Vector2(lid.x,lidY0),new Vector2(lid.y,lidY1),glow).GetComponent<Renderer>()};
   var air=SlimeMaterial("Wind white",new Color(.92f,.97f,1f));var streaks=new List<Transform>();var zones=new List<int>();
   for(int i=0;i<6;i++){var s=MechanismVisual(c.Root,name+" wind streak",new Vector3(x.x+.02f+(i%3)*(x.y-x.x-.04f)*.5f,y0,-.06f+(i%4)*.04f),new Vector3(.05f,.003f,.003f),air);streaks.Add(s);zones.Add(0);}
   for(int i=0;i<3;i++){var s=MechanismVisual(c.Root,name+" wind streak",new Vector3(0,lidY0+.02f+i*.025f,-.06f+i*.05f),new Vector3(.05f,.003f,.003f),air);streaks.Add(s);zones.Add(1);}
   fan.Streaks=streaks.ToArray();fan.StreakZones=zones.ToArray();
   return fan;
  }

  // S8 · Phòng máy — everything, two ways. 160 × 140 cm, the camera follows both ways. A machine block fills the middle
  // (x −.44….36, y .05….84): its top is a bare gallery, its left face a green bounce band, the space under it a low corridor.
  // The exit is low in the right wall of the exit chamber, closed on the left by a glass wall with a 3.5 cm floor slit and
  // open above it (the wall stops at .90, 20 cm under the roof).
  // Upper way (stick + bounce): stick to the left wall's bare patch L1, bank off the green face back onto patch L2 (same
  // wall, just above; a slick bump between them stops a straight run up the wall, as S4's line B would), hop onto the
  // gallery, over the chamber wall, drop to the exit. Lower way (squeeze + laser): in the corridor ram the crate onto
  // its pad (the laser curtain goes off), pass where the laser was, squeeze through the slit, exit. A launch into the
  // live laser fails (Retry), as in S2.
  static void SlimeS8(ExpansionContext c,COgheSlimeControl control)
  {
   c.Spawn=new Vector3(-.62f,-.255f,0);c.Exit=new Vector3(.80f,-.21f,0);c.Outward=Vector3.right;var panes=SlimeShell(c);
   SlimeWallBands(panes[3],slimeMin.x,slimeMin.y,slimeMax.y,.16f,.34f,.38f,.64f);   // left: L1, L2 (a bank from L1 returns to the wall ~.2 m higher; L2 stays ≥ .59 m over a floor body's centre)
   SlimeAllSlick(NextPlinth(c,"Wall bump",new Vector3(-.78f,.36f,0),new Vector3(.04f,.04f,.20f)));   // x −.80…−.76, y .34….38: no straight wall run L1 → L2
   SlimeWallBands(panes[4],slimeMax.x,-.12f,slimeMax.y);   // exit chamber: a body dropped from the gallery slides down to the floor (v3: it stuck at .63 m)
   SlimeCoating(panes[0],new Vector3(-.44f,slimeMax.y,slimeMin.z),new Vector3(slimeMax.x,slimeMax.y,slimeMax.z));   // roof over the gallery and the chamber: a high throw slides off instead of sticking (v4: 28/72)
   var block=NextPlinth(c,"Machine block",new Vector3(-.04f,.445f,0),new Vector3(.80f,.79f,.20f));   // x −.44….36, y .05….84: no launch from L1 reaches its top
   SlimeBounceFace(c,block.First(f=>f.Normal.x<-.9f),"Machine block green face",new Vector2(-.44f,.05f),new Vector2(-.44f,.84f));
   const float slit=.035f;float wallTop=.90f;
   SlimeAllSlick(NextPlinth(c,"Chamber wall",new Vector3(.38f,(slimeMin.y+slit+wallTop)*.5f,0),new Vector3(.04f,wallTop-slimeMin.y-slit,.20f)));   // x .36….40, the slit under it
   var lip=SlimeSprite("Slit lip",new Color(.42f,.36f,.70f,.85f));BackPrint(c.Root,"Slit lip (back glass)",new Vector2(.35f,slimeMin.y+slit),new Vector2(.41f,slimeMin.y+slit+.006f),lip,.003f);
   var crate=SlimeCrate(c,"Crate",new Vector3(-.12f,-.268f,0),Vector3.right,.06f,.06f);var pad=SlimePad(c,"Laser pad",crate,new Vector3(-.06f,-.2975f,0));
   SlimeLaserCurtain(c,pad,.20f,slimeMin.y,.05f);
  }
  /// <summary>A full-depth red laser curtain at x between y0 and y1 (S2's look), off while <paramref name="pad"/> is loaded.</summary>
  static COgheSlimeLaser SlimeLaserCurtain(ExpansionContext c,COgheSlimePad pad,float x,float y0,float y1)
  {
   var laser=new GameObject("Laser curtain",typeof(COgheSlimeLaser)).GetComponent<COgheSlimeLaser>();laser.transform.SetParent(c.Root,false);
   float h=(y1-y0)*.5f,mid=(y0+y1)*.5f;laser.Pad=pad;laser.Centre=new Vector3(x,mid,0);laser.HalfSize=new Vector3(.004f,h,.10f);
   var red=SlimeMaterial("Laser red",new Color(1f,.10f,.08f),true);var beams=new List<Renderer>();
   for(int i=0;i<7;i++){var b=MechanismVisual(c.Root,"Laser beam",new Vector3(x,mid,-.075f+i*.025f),new Vector3(.005f,h,.005f),red,PrimitiveType.Cylinder);beams.Add(b.GetComponent<Renderer>());}
   int rows=Mathf.Max(2,Mathf.RoundToInt((y1-y0)/.14f));
   for(int i=0;i<rows;i++){var b=MechanismVisual(c.Root,"Laser beam",new Vector3(x,y0+.03f+i*(y1-y0-.06f)/(rows-1),0),new Vector3(.002f,.10f,.002f),red,PrimitiveType.Cylinder);b.localRotation=Quaternion.Euler(90,0,0);beams.Add(b.GetComponent<Renderer>());}
   beams.Add(BackPrint(c.Root,"Laser glow (back glass)",new Vector2(x-.012f,y0),new Vector2(x+.012f,y1),SlimeSprite("Laser glow",new Color(1f,.15f,.1f,.30f))).GetComponent<Renderer>());
   laser.Beams=beams.ToArray();
   foreach(float y in new[]{y0+.007f,y1-.007f})MechanismVisual(c.Root,"Laser emitter",new Vector3(x,y,0),new Vector3(.03f,.014f,.19f),metal);
   return laser;
  }
  /// <summary>Slime campaign (S9 onward): a full-depth shutter (box-local <paramref name="centre"/>/<paramref name="size"/>) that
  /// is closed until <paramref name="pad"/> is loaded (<paramref name="opensWhenLoaded"/> false: open until it is). Grey and
  /// slick like S3's guard (<paramref name="slick"/> false: bare glass that grips). The colliders vanish at once when it opens;
  /// the visible leaf slides up into a housing at its top. A thin amber cable on the back glass ties it to its pad.</summary>
  static COgheSlimeDoor SlimeDoor(ExpansionContext c,string name,COgheSlimePad pad,Vector3 centre,Vector3 size,bool slick=true,bool opensWhenLoaded=true)
  {
   var faces=NextPlinth(c,name+" shutter",centre,size,slick);if(slick)SlimeAllSlick(faces);
   var shutter=new GameObject(name+" shutter (closed)").transform;shutter.SetParent(c.Root,false);
   foreach(var f in faces){f.transform.SetParent(shutter,true);var r=f.GetComponent<Renderer>();if(r!=null)r.enabled=false;slimeOwnLook.Add(f);}
   var door=new GameObject(name,typeof(COgheSlimeDoor)).GetComponent<COgheSlimeDoor>();door.transform.SetParent(c.Root,false);
   door.Pad=pad;door.OpensWhenLoaded=opensWhenLoaded;door.Shutter=shutter.gameObject;door.Centre=centre;door.HalfSize=size*.5f;
   var grey=SlimeMaterial(slick?"Fan guard grey":"Door glass",slick?new Color(.42f,.47f,.50f):new Color(.80f,.90f,.92f));
   var leaf=MechanismVisual(c.Root,name+" leaf",centre,new Vector3(size.x,size.y,size.z*.95f),grey);door.Leaf=leaf;door.OpenScale=Mathf.Clamp(.03f/Mathf.Max(.03f,size.y),.02f,.5f);
   int slats=Mathf.Max(2,Mathf.RoundToInt(size.y/.05f));
   for(int i=0;i<slats;i++)MechanismVisual(leaf,"Door slat",new Vector3(0,-.5f+(i+.5f)/slats,-.52f),new Vector3(1.15f,.006f/size.y,.02f),metal);
   MechanismVisual(c.Root,name+" housing",new Vector3(centre.x,centre.y+size.y*.5f-.008f,0),new Vector3(size.x+.016f,.016f,.19f),metal);
   if(pad!=null)
   {
    var cable=SlimeSprite("Door cable",new Color(.95f,.62f,.18f,.70f));float x0=Mathf.Min(pad.transform.localPosition.x,centre.x),x1=Mathf.Max(pad.transform.localPosition.x,centre.x);
    BackPrint(c.Root,name+" cable (back glass)",new Vector2(x0,slimeMin.y+.003f),new Vector2(x1,slimeMin.y+.007f),cable,.003f);
    BackPrint(c.Root,name+" cable riser (back glass)",new Vector2(centre.x-.002f,slimeMin.y+.003f),new Vector2(centre.x+.002f,centre.y-size.y*.5f+.02f),cable,.003f);
   }
   return door;
  }

  // ---- bounce bands (S6, S8) ---------------------------------------------------------------------------------------
  static readonly HashSet<VenomSurfacePatch> slimeOwnLook=new HashSet<VenomSurfacePatch>();
  static PhysicsMaterial SlimeBounceMaterial()
  {
   string path=SlimeFolder+"/Bounce green.physicMaterial";var m=AssetDatabase.LoadAssetAtPath<PhysicsMaterial>(path);
   if(m==null){m=new PhysicsMaterial("Bounce green");AssetDatabase.CreateAsset(m,path);}
   m.bounciness=.9f;m.bounceCombine=PhysicsMaterialCombine.Maximum;m.dynamicFriction=0;m.staticFriction=0;m.frictionCombine=PhysicsMaterialCombine.Minimum;EditorUtility.SetDirty(m);return m;
  }
  /// <summary>A free green bounce block (all faces bounce): box-local centre and size.</summary>
  static COgheSlimeBounce SlimeBounceBand(ExpansionContext c,string name,Vector3 centre,Vector3 size)
  {
   var faces=NextPlinth(c,name,centre,size);var band=SlimeBounceOn(c,faces,name);
   Vector2 lo=new Vector2(centre.x-size.x*.5f,centre.y-size.y*.5f),hi=new Vector2(centre.x+size.x*.5f,centre.y+size.y*.5f);
   band.Glow=new[]{BackPrint(c.Root,name+" glow (back glass)",lo-Vector2.one*.006f,hi+Vector2.one*.006f,SlimeSprite("Bounce glow",new Color(.20f,.78f,.36f,.55f))).GetComponent<Renderer>()};
   return band;
  }
  /// <summary>One face of a block made a green bounce face (its back-glass print spans lo…hi, widened toward the room).</summary>
  static COgheSlimeBounce SlimeBounceFace(ExpansionContext c,VenomSurfacePatch face,string name,Vector2 lo,Vector2 hi)
  {
   var band=SlimeBounceOn(c,new List<VenomSurfacePatch>{face},name);Vector3 n=face.Normal;
   if(hi.x-lo.x<.001f){lo.x=Mathf.Min(lo.x,lo.x+n.x*.016f);hi.x=Mathf.Max(hi.x,hi.x+n.x*.016f);}
   if(hi.y-lo.y<.001f){lo.y=Mathf.Min(lo.y,lo.y+n.y*.016f);hi.y=Mathf.Max(hi.y,hi.y+n.y*.016f);}
   band.Glow=new[]{BackPrint(c.Root,name+" glow (back glass)",lo,hi,SlimeSprite("Bounce glow",new Color(.20f,.78f,.36f,.55f))).GetComponent<Renderer>()};
   return band;
  }
  static COgheSlimeBounce SlimeBounceOn(ExpansionContext c,List<VenomSurfacePatch> faces,string name)
  {
   var mat=SlimeBounceMaterial();var green=SlimeMaterial("Bounce green",new Color(.22f,.74f,.38f));
   foreach(var f in faces){f.Slippery=true;if(f.Shape!=null)f.Shape.sharedMaterial=mat;var r=f.GetComponent<Renderer>();if(r!=null)r.sharedMaterial=green;slimeOwnLook.Add(f);}
   var band=new GameObject(name+" (bounce)",typeof(COgheSlimeBounce)).GetComponent<COgheSlimeBounce>();band.transform.SetParent(c.Root,false);
   band.Shapes=faces.Where(f=>f.Shape!=null).Select(f=>f.Shape).ToArray();return band;
  }

  /// <summary>A crate on a floor rail (no handle, no taps): only a ram along the rail moves it; the far end is a latch.</summary>
  static COgheRailSlider SlimeCrate(ExpansionContext c,string name,Vector3 start,Vector3 axis,float travel,float height)
  {
   var rail=ExpansionRail(c,name,start,axis,travel,0,new Vector3(.09f,height,.12f),.08f,.06f,false,false);
   rail.LatchAtEnd=true;rail.Damping=.12f;
   var red=SlimeMaterial("Crate red",new Color(.80f,.30f,.24f));foreach(var r in rail.GetComponentsInChildren<Renderer>())r.sharedMaterial=red;
   return rail;
  }
  static COgheSlimePad SlimePad(ExpansionContext c,string name,COgheRailSlider crate,Vector3 at)
  {
   var pad=new GameObject(name,typeof(COgheSlimePad)).GetComponent<COgheSlimePad>();pad.transform.SetParent(c.Root,false);pad.transform.localPosition=at;pad.Crate=crate;
   var lamp=MechanismVisual(pad.transform,name+" cap",Vector3.zero,new Vector3(.11f,.004f,.13f),SlimeMaterial("Pad amber",new Color(.95f,.62f,.18f),true));pad.Lamp=lamp.GetComponent<Renderer>();
   return pad;
  }
 }
}
