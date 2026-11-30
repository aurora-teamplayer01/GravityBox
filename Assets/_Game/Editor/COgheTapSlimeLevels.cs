using System;
using GravityBox.Venom;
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
   PlusStep(1,new Vector3(-.40f,-.08f,-.10f));PlusStep(2,new Vector3(.0f,.10f,.0f));PlusStep(3,new Vector3(.40f,-.03f,.12f));PlusStep(4,c.Exit);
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

  // T3 · Nhẹ (light). COghe starts on a bare deck 11 cm high (machine Q stands on it). From the deck's lip a lavender
  // slide drops into a well; an updraft (COgheSlimeBodyDraft, Codex 3c3aa518: lift by fragment mass^(2/3)) fills the well
  // from 8.5 cm above its floor up to a bare shelf hung on the back glass right above the lip (underside 17 cm above the
  // deck); the exit is in the back glass above the shelf. In the wind nothing can be gripped but the shelf.
  //  - the whole body (0.86 N on 0.94 N) slides down through the wind to the bare well floor, below the wind, climbs the
  //    bare end of the pier (a deck-high strip 16 cm wide along the front glass beside the slide, out of the wind) and
  //    walks back (a 10 cm pier peeled a body climbing at its corner, probe 30/11);
  //  - a half from Q (exactly 16 particles; 0.54 N on 0.47 N) is lifted off the lip straight up against the shelf's
  //    underside, grips it and, tapped there, crawls on top.
  // The exit only takes one whole body (VenomCampaign.EvaluateExit), so both halves ride up and merge on the shelf.
  // Measured in this scene (probes 30/11/2026): wherever a body grips inside the wind it floats whatever its mass (the
  // drive cancels gravity while it grips; the wind adds lift): a whole body on a bare floor in the wind was trapped
  // bobbing, and at the lip it rears up ~9 cm before sliding. A route never steps off a ledge, and a lifted half rises
  // straight up (no air control). Hence the slide, the wind stopping above the well's floor and the shelf over the lip.
  internal const float TapSlimeT3Deck=-.19f,TapSlimeT3Lip=.10f,TapSlimeT3Foot=.22f,TapSlimeT3Pier=-.14f;
  internal static readonly Vector3 TapSlimeT3WindCentre=new Vector3(.25f,-.11f,.125f),TapSlimeT3WindSize=new Vector3(.30f,.21f,.33f);
  internal static readonly Vector3 TapSlimeT3ShelfCentre=new Vector3(.14f,-.01f,.179f),TapSlimeT3ShelfSize=new Vector3(.16f,.02f,.238f);
  internal static float TapSlimeT3SlideY(float x)=>TapSlimeT3Deck-(x-TapSlimeT3Lip)*(TapSlimeT3Deck+.30f)/(TapSlimeT3Foot-TapSlimeT3Lip);
  static void PlusT3(ExpansionContext c)
  {
   c.Exit=new Vector3(.14f,.05f,.30f);c.Outward=Vector3.forward;c.Spawn=new Vector3(-.20f,TapSlimeT3Deck+.05f,-.20f);NextShell(c,.10f,false);
   float coat=TapSlimeT3Deck+.12f;   // 12 cm above the deck and the pier; around the wind every pane is slick to the roof
   Tape(c,1,-.40f,.08f,-.30f,coat);Tape(c,1,.08f,.40f,-.30f,.10f);
   Tape(c,2,-.40f,.06f,-.30f,coat);Tape(c,2,.06f,.22f,-.30f,-.02f);Tape(c,2,.22f,.40f,-.30f,.10f);   // bare above the shelf: the exit's glass
   Tape(c,3,-.30f,.30f,-.30f,coat);Tape(c,4,-.30f,.30f,-.30f,.10f);
   ViewBlock(c,"Start deck",new Vector3((-.40f+TapSlimeT3Lip)*.5f,(-.30f+TapSlimeT3Deck)*.5f,0),new Vector3(TapSlimeT3Lip+.40f,TapSlimeT3Deck+.30f,.596f));
   int pier=c.Surfaces.Count;
   ViewBlock(c,"Pier",new Vector3((TapSlimeT3Lip+TapSlimeT3Foot)*.5f,(-.30f+TapSlimeT3Deck)*.5f,(TapSlimeT3Pier-.30f)*.5f),new Vector3(TapSlimeT3Foot-TapSlimeT3Lip,TapSlimeT3Deck+.30f,TapSlimeT3Pier+.298f));   // bare: its end, out of the wind, is the well's way back up
   // its back face meets the slide: a climb there straddles slick and peeled (probe), so routes climb the end only
   for(int i=pier;i<c.Surfaces.Count;i++)if(Vector3.Dot(c.Surfaces[i].Normal,c.Root.forward)>.9f){c.Surfaces[i].Slippery=true;c.Surfaces[i].NoSlickClimb=true;}
   var slideNormal=new Vector3(TapSlimeT3Deck+.30f,TapSlimeT3Foot-TapSlimeT3Lip,0).normalized;
   float slideLength=new Vector2(TapSlimeT3Foot-TapSlimeT3Lip,TapSlimeT3Deck+.30f).magnitude,wide=.30f-TapSlimeT3Pier;
   var slide=Panel(c.Root,"Wind slide",new Vector3((TapSlimeT3Lip+TapSlimeT3Foot)*.5f,(TapSlimeT3Deck-.30f)*.5f,(TapSlimeT3Pier+.30f)*.5f),slideNormal,new Vector2(wide-.002f,slideLength),stone,false,Vector2.zero,0,c.Surfaces);
   slide.Slippery=true;slide.NoSlickClimb=true;   // the space under it is closed by the deck, the pier and the back glass
   NextQuantum(c,new Vector3(-.20f,TapSlimeT3Deck,.06f));
   ViewBlock(c,"Wind shelf",TapSlimeT3ShelfCentre,TapSlimeT3ShelfSize);   // every face bare: its underside and lips are where a half grips
   var draft=new GameObject("Updraft",typeof(COgheSlimeBodyDraft)).GetComponent<COgheSlimeBodyDraft>();draft.transform.SetParent(c.Root,false);
   draft.transform.localPosition=TapSlimeT3WindCentre;draft.Size=TapSlimeT3WindSize;   // −.215 (8.5 cm above the well floor) to 1.5 cm above the underside; 10 cm clear of the pier (a body climbing its end peeled at 4)
   // Presentation only (no collider): a vent of satin slats on the well's floor.
   var vent=SpatialMaterial("Updraft vent",new Color(.78f,.86f,.90f));
   for(int i=0;i<6;i++)MechanismVisual(c.Root,"Updraft vent slat",new Vector3(.31f,-.2992f,-.02f+i*.06f),new Vector3(.16f,.0015f,.012f),vent);
   MechanismVisual(c.Root,"Updraft vent frame",new Vector3(.31f,-.2996f,.125f),new Vector3(.175f,.0008f,.33f),SpatialMaterial("Updraft vent frame",new Color(.62f,.70f,.76f)));
   PlusStep(1,new Vector3(-.20f,TapSlimeT3Deck+.10f,.06f));PlusStep(2,new Vector3(.13f,TapSlimeT3SlideY(.13f),.20f));PlusStep(3,new Vector3(.09f,.0f,.18f));PlusStep(4,new Vector3(.18f,.0f,.10f));PlusStep(5,c.Exit);
  }

  // T5 · Dẹp rồi bám (combined: T2 then T1). Only configurations that passed in T1 and T2: T2's slick partition (4 cm,
  // 3.5 cm slit at the floor, its door plugged by a fixed crate, 12 cm coatings on the roof and the front and back glass
  // either side), and T1's exit high on the right glass (25 cm up) over an 18 cm coating, with the front glass of the right
  // room coated 18 cm too. The back glass of the right room is bare. COghe must squeeze through the slit (the rigid way is
  // shut) and then cling: up the bare back glass and along it to the right glass above its coating. An exit tap alone sends
  // it the shortest way (exit orders accept slick routes): through the slit and up the coated right glass, where it slides
  // back, as in T1. Without T4 (not reliable, 30/11/2026) this is a sequence, not Codex's two-route room.
  static void PlusT5(ExpansionContext c)
  {
   c.Exit=new Vector3(.40f,-.05f,0);c.Outward=Vector3.right;c.Spawn=new Vector3(-.22f,-.25f,-.05f);NextShell(c,.10f,false);
   const float slit=.035f,half=.02f,door=.08f,lintel=-.13f;float bottom=-.30f+slit;
   TapSlimePartition(c,"Partition front",new Vector3(0,(bottom+.10f)*.5f,(-.30f-door)*.5f),new Vector3(2*half,.10f-bottom,.30f-door));
   TapSlimePartition(c,"Partition back",new Vector3(0,(bottom+.10f)*.5f,(.30f+door)*.5f),new Vector3(2*half,.10f-bottom,.30f-door));
   TapSlimePartition(c,"Partition lintel",new Vector3(0,(lintel+.10f)*.5f,0),new Vector3(2*half,.10f-lintel,2*door));
   NextPlinth(c,"Door crate",new Vector3(0,(-.30f+lintel)*.5f,0),new Vector3(.10f,lintel+.30f,2*door));
   Tape(c,0,-half-TapSlimeCoat,half+TapSlimeCoat,-.30f,.30f);
   foreach(int pane in new[]{1,2})Tape(c,pane,-half-TapSlimeCoat,half+TapSlimeCoat,-.30f,.10f);
   foreach(int pane in new[]{0,1,2})Pane(c,pane).NoSlickClimb=true;
   float top=-.30f+.18f;   // T1: 18 cm, below the exit's rim (−.096)
   Tape(c,4,-.30f,.30f,-.30f,top);Tape(c,1,half+TapSlimeCoat,.40f,-.30f,top);
   PlusStep(1,new Vector3(.0f,-.29f,-.18f));PlusStep(2,new Vector3(.30f,-.10f,.30f));PlusStep(3,new Vector3(.40f,-.03f,.12f));PlusStep(4,c.Exit);
  }

  // T4 · Nảy (elastic) — DIAGNOSTIC, not registered (30/11/2026; the scene, its tests and probes are at commit ced00d05; to
  // rebuild, add NewPlus("T4",…,PlusT4) after T3 in PlusLevels and "T4" to SpatialOrder). A bare deck 28 cm high ends in a short lavender
  // chute (10°, 8 cm): a body glides off it and falls ~26 cm onto a level lavender pad. With COgheSlimeBodyElastic (Codex
  // 3c3aa518: restitution .9 on the tissue's colliders) it rebounds into the bare underside of an overhang that leads to the
  // far bank; without, it rebounds ~0.3 cm and glides on to the pit floor and walks back by the deck's bare face (z < −.14).
  // Why it is not a level (probes in this scene, numbers in Docs/LevelDesign/COghe/TapSlime5/T4): the rebound is real and
  // repeatable for one launch, but whether it holds the overhang follows the approach (7/9, 12/12, 11/12 of varied starts on
  // this layout; 6/12 with walled chute ends; 0/12 with a 20° chute; 5/12 with a tilted pad), a body let go from the overhang
  // can come to rest on the slick pad with no drive at all, and a shorter pad let a plain body climb the overhang's edge.
  internal const float TapSlimeT4Deck=-.02f,TapSlimeT4Lip=-.20f,TapSlimeT4Edge=-.12f,TapSlimeT4Pad=-.29f,TapSlimeT4Ladder=-.14f,TapSlimeT4Slope=10;
  internal const float TapSlimeT4Under=-.17f,TapSlimeT4Bank=.24f,TapSlimeT4PadZ0=-.14f,TapSlimeT4PadZ1=.298f,TapSlimeT4ChuteZ0=-.14f,TapSlimeT4ChuteZ1=.298f;
  internal static float TapSlimeT4ChuteY(float x)=>TapSlimeT4Deck-(x-TapSlimeT4Lip)*Mathf.Tan(TapSlimeT4Slope*Mathf.Deg2Rad);
  static void PlusT4(ExpansionContext c)
  {
   float bankTop=TapSlimeT4Under+.02f;
   c.Exit=new Vector3(.40f,bankTop+.05f,0);c.Outward=Vector3.right;c.Spawn=new Vector3(-.30f,TapSlimeT4Deck+.05f,.10f);NextShell(c,.10f,false);
   foreach(int pane in new[]{1,2})Tape(c,pane,-.40f,.40f,-.30f,.10f);
   Tape(c,3,-.30f,.30f,-.30f,.10f);Tape(c,4,-.30f,.30f,-.30f,.10f);Tape(c,0,-.40f,.40f,-.30f,.30f);   // every pane and the roof: no glass route anywhere
   ViewBlock(c,"Start deck",new Vector3((-.40f+TapSlimeT4Lip)*.5f,(-.30f+TapSlimeT4Deck)*.5f,0),new Vector3(TapSlimeT4Lip+.40f,TapSlimeT4Deck+.30f,.596f));   // bare: its face in front of the chute is the pit's way back up
   float edgeY=TapSlimeT4ChuteY(TapSlimeT4Edge),run=TapSlimeT4Edge-TapSlimeT4Lip,midX=(TapSlimeT4Lip+TapSlimeT4Edge)*.5f;
   // under the chute and its parapets, z −.14 … .30: a slick block (the ladder is the deck's face at z < −.14)
   int under=c.Surfaces.Count;
   ViewBlock(c,"Chute block",new Vector3(midX,(-.30f+edgeY)*.5f,(TapSlimeT4Ladder+.30f)*.5f),new Vector3(run,edgeY+.30f,.298f-TapSlimeT4Ladder));
   for(int i=under;i<c.Surfaces.Count;i++){c.Surfaces[i].Slippery=true;c.Surfaces[i].NoSlickClimb=true;}
   var n=new Vector3(Mathf.Sin(TapSlimeT4Slope*Mathf.Deg2Rad),Mathf.Cos(TapSlimeT4Slope*Mathf.Deg2Rad),0);
   var chute=Panel(c.Root,"Jump chute",new Vector3(midX,(TapSlimeT4Deck+edgeY)*.5f+.0005f,(TapSlimeT4ChuteZ0+TapSlimeT4ChuteZ1)*.5f),n,new Vector2(run/Mathf.Cos(TapSlimeT4Slope*Mathf.Deg2Rad),TapSlimeT4ChuteZ1-TapSlimeT4ChuteZ0-.002f),stone,false,Vector2.zero,0,c.Surfaces);
   chute.Slippery=true;chute.NoSlickClimb=true;   // Panel turns a near-level face (|n.y|>.9) about Vector3.forward: x runs down the chute
   int pad=c.Surfaces.Count;
   ViewBlock(c,"Bounce pad",new Vector3(.01f,(TapSlimeT4Pad-.30f)*.5f,(TapSlimeT4PadZ0+TapSlimeT4PadZ1)*.5f),new Vector3(.26f,TapSlimeT4Pad+.30f,TapSlimeT4PadZ1-TapSlimeT4PadZ0));   // in front of it (z < −.14) the bare corridor leads back to the ladder
   for(int i=pad;i<c.Surfaces.Count;i++){c.Surfaces[i].Slippery=true;c.Surfaces[i].NoSlickClimb=true;}
   int bank=c.Surfaces.Count;
   ViewBlock(c,"Far bank",new Vector3((TapSlimeT4Bank+.40f)*.5f,(-.30f+bankTop)*.5f,0),new Vector3(.40f-TapSlimeT4Bank,bankTop+.30f,.596f));
   for(int i=bank;i<c.Surfaces.Count;i++)if(Vector3.Dot(c.Surfaces[i].Normal,-c.Root.right)>.9f){c.Surfaces[i].Slippery=true;c.Surfaces[i].NoSlickClimb=true;}
   ViewBlock(c,"Overhang",new Vector3((.02f+TapSlimeT4Bank)*.5f,TapSlimeT4Under+.01f,(TapSlimeT4PadZ0+TapSlimeT4PadZ1)*.5f),new Vector3(TapSlimeT4Bank-.02f,.02f,TapSlimeT4PadZ1-TapSlimeT4PadZ0));   // bare: the rebound meets its underside
   var skin=new GameObject("Elastic tissue",typeof(COgheSlimeBodyElastic)).GetComponent<COgheSlimeBodyElastic>();skin.transform.SetParent(c.Root,false);
   PlusStep(1,new Vector3(-.15f,TapSlimeT4ChuteY(-.15f),.10f));PlusStep(2,new Vector3(.06f,TapSlimeT4Under,.10f));PlusStep(3,new Vector3(.32f,bankTop,.10f));PlusStep(4,c.Exit);
  }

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
