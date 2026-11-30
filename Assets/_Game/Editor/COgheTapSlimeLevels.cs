using System;
using UnityEngine;

namespace GravityBox.Editor
{
 /// <summary>
 /// Tap Slime 5 (Mrk 30/11/2026: "5 màn mới dùng cơ chế điều khiển cũ để thể hiện rõ các đặc tính của COghe"). The old
 /// tap-assign controls (tap a target, COghe does the task; orbit and pinch stay). One slime trait per level, and the trait
 /// decides the solve: without it the level fails (each level has a control test). Round 1: T1 cling, T2 squeeze.
 /// Outside the 65-level campaign, after F2/F3 (Docs/LevelDesign/COghe/TapSlime5).
 /// </summary>
 public static partial class VenomCampaignBuilder
 {
  // A slick coating meant to stop a crawl is at least 12 cm wide (design rules 6.1.3): COghe is ~7.4 cm and grips 3.4 cm on.
  const float TapSlimeCoat=.12f;

  // T1 · Bám (cling): the exit is high on the right glass, 25 cm above the floor. The lower 18 cm of the front, back and right
  // glass carry a lavender coating; the left glass and the roof are bare. Tapped from the floor, the exit is straight up the
  // coated right glass: COghe slides back off the coating. The only way is to cling: up the bare left glass, over the roof (or
  // the bare upper glass), down the right glass to the hole. Bare glass grips everywhere else (glass rule 14/10/2026).
  static void PlusT1(ExpansionContext c)
  {
   c.Exit=new Vector3(.40f,-.05f,.0f);c.Outward=Vector3.right;c.Spawn=new Vector3(-.20f,-.25f,-.10f);NextShell(c,.10f,false);
   float top=-.30f+.18f;   // 18 cm: wider than the 12 cm a crawl needs to be stopped, and below the exit's rim (−.096)
   Tape(c,1,-.40f,.40f,-.30f,top);Tape(c,2,-.40f,.40f,-.30f,top);Tape(c,4,-.30f,.30f,-.30f,top);
   PlusStep(1,new Vector3(-.40f,-.08f,-.10f));PlusStep(2,new Vector3(.0f,.10f,.0f));PlusStep(3,new Vector3(.40f,-.03f,-.12f));PlusStep(4,c.Exit);
  }

  // T2 · Dẹp (squeeze): a lavender partition 4 cm thick splits the box from the roof down to 3.5 cm above the floor (the slit
  // Codex measured, 30/11/2026: the campaign body crawls it on one tap, both ways, 60 and 30 fps). Its wide door is plugged by
  // a fixed ivory crate: the rigid way is shut, the slit is the way. In the right room handle A opens the exit's shutter.
  // The glass and roof 12 cm either side of the partition are coated, so no climb leads round it.
  static void PlusT2(ExpansionContext c)
  {
   c.Exit=new Vector3(.40f,-.245f,.10f);c.Outward=Vector3.right;c.Spawn=new Vector3(-.22f,-.25f,-.05f);NextShell(c,.10f,false);var floor=c.Surfaces[0];
   const float slit=.035f,half=.02f,door=.08f,lintel=-.13f;float bottom=-.30f+slit;
   TapSlimePartition(c,"Partition front",new Vector3(0,(bottom+.10f)*.5f,(-.30f-door)*.5f),new Vector3(2*half,.10f-bottom,.30f-door));
   TapSlimePartition(c,"Partition back",new Vector3(0,(bottom+.10f)*.5f,(.30f+door)*.5f),new Vector3(2*half,.10f-bottom,.30f-door));
   TapSlimePartition(c,"Partition lintel",new Vector3(0,(lintel+.10f)*.5f,0),new Vector3(2*half,.10f-lintel,2*door));
   // the crate fills the door to its lintel, so its top is no ledge: 3 cm either side of the wall, 17 cm above the floor
   NextPlinth(c,"Door crate",new Vector3(0,(-.30f+lintel)*.5f,0),new Vector3(.10f,lintel+.30f,2*door));
   Tape(c,0,-half-TapSlimeCoat,half+TapSlimeCoat,-.30f,.30f);
   foreach(int pane in new[]{1,2})Tape(c,pane,-half-TapSlimeCoat,half+TapSlimeCoat,-.30f,.10f);
   foreach(int pane in new[]{0,1,2})Pane(c,pane).NoSlickClimb=true;
   var a=ViewTask(c,"A",new Vector3(.20f,-.277f,-.14f),Vector3.right,.08f,floor);
   ExitShutter(c,a.Rail,"A exit shutter");
   PlusStep(1,new Vector3(.0f,-.29f,-.18f));PlusStep(2,new Vector3(.20f,-.30f,-.19f));PlusStep(3,c.Exit);
  }
  // As Codex's slit probe: every face slick, and route planning never tries to climb it.
  static void TapSlimePartition(ExpansionContext c,string name,Vector3 centre,Vector3 size)
  {int first=c.Surfaces.Count;ChapterParapet(c,name,centre,size);for(int i=first;i<c.Surfaces.Count;i++)c.Surfaces[i].NoSlickClimb=true;}

  /// <summary>Batch entry (round 1): builds T1 and T2 only, applies the play order to every definition, renumbers plaques
  /// and refreshes the product catalog. Use with -coghe-plus-levels T1,T2.</summary>
  public static void GenerateTapSlimeLevels()
  {
   if(PlusSelection()==null)throw new InvalidOperationException("Pass -coghe-plus-levels T1,T2: this must not rebuild every Plus level");
   GenerateSpatialPlus();RenumberSpatialPlaques();COgheProductUIBuilder.Prepare();
   Debug.Log("TAP SLIME GENERATED "+string.Join(",",PlusSelection()));
  }
 }
}
