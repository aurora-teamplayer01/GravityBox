using System.Collections.Generic;
using GravityBox.Venom;
using UnityEngine;

namespace GravityBox.Editor
{
 /// <summary>Slime campaign rooms built by lane B: S11, S12, S13, S14, S16, S18. See PLANS/SLIME_S9_S20_PLAN.md and the dossiers
 /// Docs/LevelDesign/COghe/SlimeTrial/S11.md … S18.md. Same pieces and rules as S4–S8 (no new runtime).</summary>
 public static partial class VenomCampaignBuilder
 {
  // S11 · Hành lang gió — WIND sideways. A 200 × 60 cm corridor, the camera follows. A slick glass divider (30 cm, top
  // y .00) stands in the middle; the strip of air over it, from a body height over the divider's top (.07) to the roof, is a wind conveyor that
  // blows right at about 1.5 m/s (x −.70….60, from just right of the start). Any way over the divider goes through that wind, which takes the light
  // airborne body, holds its height and carries it across, then lets it drop onto the bare perch by the right wall. The
  // exit is high in the right wall above the perch (a second, small hop). A flat or weak throw hits the divider's slick
  // face and slides back down to the floor: a correction. The roof right of the start is slick, so the wind never parks
  // the body on the roof.
  static void SlimeS11(ExpansionContext c,COgheSlimeControl control)
  {
   c.Spawn=new Vector3(-.85f,-.255f,0);c.Exit=new Vector3(1.00f,.18f,0);c.Outward=Vector3.right;var panes=SlimeShell(c);SlimeOutletBacking(c);
   const float top=.00f,wind=.07f;   // the divider's top; the wind's floor a body height above it (v2, both at .08: a body pressed by the wind against the divider's slick face hung there 4 s)
   SlimeCoating(panes[0],new Vector3(-.70f,slimeMax.y,slimeMin.z),new Vector3(slimeMax.x,slimeMax.y,slimeMax.z));   // roof over the wind and the perch (v1: the wind parked 2/7 bodies on the bare roof past its end)
   SlimeAllSlick(NextPlinth(c,"Divider",new Vector3(0,(slimeMin.y+top)*.5f,0),new Vector3(.04f,top-slimeMin.y,.20f)));   // x −.02….02, y −.30….00
   NextPlinth(c,"Perch",new Vector3(.80f,-.20f,0),new Vector3(.40f,.20f,.20f));   // x .60…1.00, top −.10: bare top, slick riser
   SlimeWindBand(c,"Wind conveyor",null,new Vector2(-.70f,.60f),new Vector2(wind,slimeMax.y),1,6,4);   // v1 started at x −.60 over a 42 cm divider: 7/112 throws from the start reached it
  }

  /// <summary>A horizontal wind conveyor x.x…x.y, y.x…y.y: an airborne body inside it keeps its height (vertical speed held
  /// at 0) and is driven toward <paramref name="side"/> (+1 right, −1 left) up to <paramref name="push"/>/<paramref name="drag"/>
  /// m/s (the zone's sideways damping <see cref="COgheSlimeFan.Zone.Centring"/> makes the speed settle instead of grow). A
  /// fan on the back glass at the upwind end, a blue glow and streaks show it. Runs always (<paramref name="pad"/> null),
  /// or stops / starts with a pad (<paramref name="runsWhenLoaded"/>).</summary>
  static COgheSlimeFan SlimeWindBand(ExpansionContext c,string name,COgheSlimePad pad,Vector2 x,Vector2 y,int side,float push,float drag,bool runsWhenLoaded=false)
  {
   var fan=new GameObject(name,typeof(COgheSlimeFan)).GetComponent<COgheSlimeFan>();fan.transform.SetParent(c.Root,false);fan.Pad=pad;fan.RunsWhenLoaded=pad!=null&&runsWhenLoaded;
   fan.Zones=new[]{new COgheSlimeFan.Zone{Centre=new Vector3((x.x+x.y)*.5f,(y.x+y.y)*.5f,0),HalfSize=new Vector3((x.y-x.x)*.5f,(y.y-y.x)*.5f,.10f),Accel=new Vector3(push*side,9.81f,0),HoldVertical=true,VerticalSpeed=0,Gain=8,Flow=Vector3.right*side,Centring=drag}};
   SlimeWindLook(c,fan,name,x,y,side);
   return fan;
  }
  /// <summary>Presentation of a sideways wind zone: the fan on the back glass at its upwind end, the glow, the streaks.</summary>
  static void SlimeWindLook(ExpansionContext c,COgheSlimeFan fan,string name,Vector2 x,Vector2 y,int side)
  {
   var steel=SlimeMaterial("Fan steel",new Color(.70f,.74f,.78f));float h=Mathf.Min(.12f,(y.y-y.x)*.9f);
   Vector3 hubAt=new Vector3((side>0?x.x:x.y)+side*(h*.5f+.01f),(y.x+y.y)*.5f,slimeMax.z-.02f);
   var housing=MechanismVisual(c.Root,name+" housing",hubAt+Vector3.forward*.008f,new Vector3(h,.006f,h),steel,PrimitiveType.Cylinder);housing.localRotation=Quaternion.Euler(90,0,0);
   var blades=new GameObject(name+" blades").transform;blades.SetParent(c.Root,false);blades.localPosition=hubAt;fan.Blades=blades;fan.SpinAxis=Vector3.forward;
   var bladeMat=SlimeMaterial("Fan blade",new Color(.20f,.55f,.70f));
   for(int i=0;i<4;i++){var b=MechanismVisual(blades,"Fan blade",Vector3.zero,new Vector3(h*.15f,h*.42f,.004f),bladeMat);b.localRotation=Quaternion.Euler(0,0,i*90);b.localPosition=b.localRotation*new Vector3(0,h*.23f,0);b.localRotation*=Quaternion.Euler(0,25,0);}
   var glow=SlimeSprite("Air glow",new Color(.55f,.80f,1f,.22f));
   fan.AirGlow=new[]{BackPrint(c.Root,name+" (back glass)",new Vector2(x.x,y.x),new Vector2(x.y,y.y),glow).GetComponent<Renderer>()};
   var air=SlimeMaterial("Wind white",new Color(.92f,.97f,1f));var streaks=new List<Transform>();var zones=new List<int>();
   int n=Mathf.Clamp(Mathf.RoundToInt((x.y-x.x)/.12f),4,14);
   for(int i=0;i<n;i++){var s=MechanismVisual(c.Root,name+" wind streak",new Vector3(0,y.x+.02f+(i%3)*(y.y-y.x-.04f)*.5f,-.06f+(i%4)*.04f),new Vector3(.05f,.003f,.003f),air);streaks.Add(s);zones.Add(0);}
   fan.Streaks=streaks.ToArray();fan.StreakZones=zones.ToArray();
  }

  // S12 · Giếng xuống — DESCENT. A 60 × 160 cm well, the camera follows down. The slime starts on a ledge high on the right
  // (x −.05….30, top 1.00). The exit is at the very bottom, low in the right wall, inside a channel (x .12….30) walled off
  // by a partition (x .08….12, up to .45) and roofed on the right by a slick lid (x .22….30) that leaves a 10 cm mouth
  // (x .12….22) beside the partition, right UNDER the start ledge: no throw from the ledge can fall into it (v1, mouth by
  // the right wall, open to the sky: 44/639 single throws dropped straight in, 0 banked).
  // Line A (stick): hop left onto the bare patch L (left wall, y .50….70), then a short throw right-down into the mouth.
  // Line B (bank): throw left into the green band above L (y .75….10): the body comes back right under the ledge and falls
  // into the mouth. Everything else is slick (walls, roof, the ledge's sides and underside). A miss falls into the wide
  // left part: a second bare patch low on the left wall (L0, y .05….25) is the way back up (to L, or
  // straight into the mouth). v2's way back, a bare partition face, failed: 0/136 throws from the face got over it.
  static void SlimeS12(ExpansionContext c,COgheSlimeControl control)
  {
   c.Spawn=new Vector3(.12f,1.045f,0);c.Exit=new Vector3(.30f,-.235f,0);c.Outward=Vector3.right;var panes=SlimeShell(c);SlimeOutletBacking(c);
   SlimeWallBands(panes[3],slimeMin.x,slimeMin.y,slimeMax.y,.05f,.25f,.50f,.70f);   // left wall slick but L0 and L (the green band stands in front of it above)
   SlimeWallBands(panes[4],slimeMax.x,-.15f,slimeMax.y);   // right wall slick; bare under −.15 beside the exit
   SlimeCoating(panes[0],new Vector3(slimeMin.x,slimeMax.y,slimeMin.z),new Vector3(slimeMax.x,slimeMax.y,slimeMax.z));   // roof
   SlimeCoating(c.Surfaces[0],new Vector3(.12f,slimeMin.y,slimeMin.z),new Vector3(slimeMax.x,slimeMin.y,slimeMax.z));   // channel floor: a body slides to the vent
   NextPlinth(c,"Start ledge",new Vector3(.125f,.98f,0),new Vector3(.35f,.04f,.20f));   // x −.05….30, top 1.00
   SlimeAllSlick(NextPlinth(c,"Partition",new Vector3(.10f,(slimeMin.y+.45f)*.5f,0),new Vector3(.04f,.45f-slimeMin.y,.20f)));   // x .08….12, y −.30….45: slick both faces (a body in the channel slides to its floor)
   SlimeAllSlick(NextPlinth(c,"Channel lid",new Vector3(.26f,.44f,0),new Vector3(.08f,.02f,.20f)));   // x .22….30, y .43….45: the mouth is x .12….22
   SlimeBounceBand(c,"Left wall band",new Vector3(-.2925f,.925f,0),new Vector3(.015f,.35f,.20f));   // x −.30…−.285, y .75…1.10
  }

  // S13 · Nảy rồi chui — BANK into SQUEEZE. 140 × 90 cm, the camera follows. The slime starts on a high shelf on the left
  // (x −.70…−.20, top .10). Under the shelf is the exit chamber (exit low in the left wall), closed: its only door is a
  // 3.5 cm slit under the chamber's right wall (x −.24…−.20), facing right. From the shelf no throw can enter it (the
  // slit looks away from the shelf). The right wall is a green bounce band: a throw to the right comes back left, drops
  // to the floor and slides (the floor is lavender) into the slit and on to the vent: one throw, one bank. A throw that
  // lands on the floor without enough speed to come back is a correction: it rests, and a flat shot left squeezes in.
  static void SlimeS13(ExpansionContext c,COgheSlimeControl control)
  {
   c.Spawn=new Vector3(-.35f,.145f,0);c.Exit=new Vector3(-.70f,-.235f,0);c.Outward=Vector3.left;var panes=SlimeShell(c);SlimeOutletBacking(c);
   const float slit=.035f;
   NextPlinth(c,"Start shelf",new Vector3(-.45f,.05f,0),new Vector3(.50f,.10f,.20f));   // x −.70…−.20, y .00….10: bare top, slick sides
   SlimeAllSlick(NextPlinth(c,"Slit wall",new Vector3(-.22f,(slimeMin.y+slit+.00f)*.5f,0),new Vector3(.04f,.00f-slimeMin.y-slit,.20f)));   // x −.24…−.20, y −.265….00
   SlimeCoating(c.Surfaces[0],new Vector3(slimeMin.x,slimeMin.y,slimeMin.z),new Vector3(slimeMax.x,slimeMin.y,slimeMax.z));   // the whole floor is lavender: a banked body slides on into the slit, then the vent
   SlimeBounceBand(c,"Right wall band",new Vector3(.6925f,.15f,0),new Vector3(.015f,.90f,.20f));   // x .685….70, full height
   SlimeCoating(panes[0],new Vector3(slimeMin.x,slimeMax.y,slimeMin.z),new Vector3(slimeMax.x,slimeMax.y,slimeMax.z));   // slick roof (v1 had a green band on its right half: 0/639 double banks, so it went)
   var lip=SlimeSprite("Slit lip",new Color(.42f,.36f,.70f,.85f));BackPrint(c.Root,"Slit lip (back glass)",new Vector2(-.25f,slimeMin.y+slit),new Vector2(-.19f,slimeMin.y+slit+.006f),lip,.003f);
  }

  // S14 · Gió ngược — HEADWIND. A 200 × 60 cm corridor, the camera follows. A fan in the right part of the corridor blows
  // LEFT through a 40 cm full-height wind gate (x −.10….30): an airborne body inside it is pushed back at 10 m/s² (no
  // height hold: a throw keeps falling). The gate's floor and roof are lavender, so a body that lands in it cannot grip
  // and is blown back out. Way 1 (switch): the crate behind the start, by the left wall, rammed left onto its pad stops
  // the fan; then two plain hops cross the gate and reach the exit (low in the right wall). Way 2 (force): a hard, flat
  // throw from the gate's edge flies through the wind (if the probe says it can). A throw blown back lands on the bare
  // floor on the start side: a correction.
  static void SlimeS14(ExpansionContext c,COgheSlimeControl control)
  {
   c.Spawn=new Vector3(-.65f,-.255f,0);c.Exit=new Vector3(1.00f,-.21f,0);c.Outward=Vector3.right;var panes=SlimeShell(c);SlimeOutletBacking(c);
   const float x0=-.10f,x1=.30f;
   SlimeCoating(c.Surfaces[0],new Vector3(x0,slimeMin.y,slimeMin.z),new Vector3(x1,slimeMin.y,slimeMax.z));
   SlimeCoating(panes[0],new Vector3(x0,slimeMax.y,slimeMin.z),new Vector3(x1,slimeMax.y,slimeMax.z));
   var crate=SlimeCrate(c,"Crate",new Vector3(-.85f,-.263f,0),Vector3.left,.05f,.07f);var pad=SlimePad(c,"Fan pad",crate,new Vector3(-.90f,-.2975f,0));
   var fan=new GameObject("Headwind fan",typeof(COgheSlimeFan)).GetComponent<COgheSlimeFan>();fan.transform.SetParent(c.Root,false);fan.Pad=pad;
   fan.Zones=new[]{new COgheSlimeFan.Zone{Centre=new Vector3((x0+x1)*.5f,0,0),HalfSize=new Vector3((x1-x0)*.5f,.30f,.10f),Accel=new Vector3(-10,0,0),Flow=Vector3.left}};
   SlimeWindLook(c,fan,"Headwind",new Vector2(x0,x1),new Vector2(slimeMin.y,slimeMax.y),-1);
  }

  // S16 · Tháp nảy — ELASTIC climb. An 80 × 200 cm tower, the camera follows up. A green bounce spine (x −.02….02,
  // y .05…1.30) splits it into two 38 cm shafts. Each shaft is a staircase of bare ledges, 30 cm a step, alternating
  // between the outer wall and the spine and meeting edge to edge (left: wall .00, spine .30, wall .60, spine .90, wall
  // 1.20; right: wall .05, spine .35, wall .65, spine .95, wall 1.25; each 19 cm deep, so no ledge is over another).
  // The outer walls, the roof and every ledge's side and underside are slick. The green spine is the backstop: a throw
  // that overshoots a spine ledge hits the spine and comes back; a hard throw from a wall ledge into the spine above the
  // spine ledge banks back onto the next wall ledge, skipping a step (the elastic line). Two lines: the left or the right
  // staircase; they meet over the spine, where the exit is high in the left wall. A miss lands on a lower ledge or the
  // floor (the spine stops 35 cm over the floor: from the floor both shafts can be entered).
  // History (search-coghe.slime.s16.txt): v1–v3 had every ledge on the outer wall, the next one overhead, and a bank off
  // the spine as the only way up: 5–10 of 182 throws per step, all at 95–100 % power (the throw must start flat to get
  // out from under the ledge above). v4 alternated the ledges but 14 cm deep with a 20 cm spine: 7, 9, 5 of 225 per step
  // (robust 4, 4, 2). v5: thin spine, 19 cm ledges.
  static void SlimeS16(ExpansionContext c,COgheSlimeControl control)
  {
   c.Spawn=new Vector3(0,-.255f,0);c.Exit=new Vector3(-.40f,1.45f,0);c.Outward=Vector3.left;var panes=SlimeShell(c);SlimeOutletBacking(c);
   SlimeWallBands(panes[3],slimeMin.x,slimeMin.y,slimeMax.y);SlimeWallBands(panes[4],slimeMax.x,slimeMin.y,slimeMax.y);
   SlimeCoating(panes[0],new Vector3(slimeMin.x,slimeMax.y,slimeMin.z),new Vector3(slimeMax.x,slimeMax.y,slimeMax.z));
   SlimeBounceBand(c,"Spine",new Vector3(0,.675f,0),new Vector3(.04f,1.25f,.20f));   // x −.02….02, y .05…1.30
   float[] left={.00f,.30f,.60f,.90f,1.20f},right={.05f,.35f,.65f,.95f,1.25f};
   for(int k=0;k<5;k++)
   {
    bool wall=k%2==0;float x=wall?.305f:.115f;   // wall ledges x .21….40, spine ledges x .02….21 (mirrored on the left)
    NextPlinth(c,$"Left {(wall?"wall":"spine")} ledge {left[k]:0.00}",new Vector3(-x,left[k]-.02f,0),new Vector3(.19f,.04f,.20f));
    NextPlinth(c,$"Right {(wall?"wall":"spine")} ledge {right[k]:0.00}",new Vector3(x,right[k]-.02f,0),new Vector3(.19f,.04f,.20f));
   }
  }

  // S18 · Gió và nảy — WIND + BANK. 160 × 120 cm, the camera follows both ways. The exit is high in the left wall, in a
  // pocket (floor ledge x −.80…−.50, top .30) under a high bare shelf (x −.80…−.45, top .66); the pocket's mouth faces
  // right. From the floor nothing reaches the pocket (its floor is .60 m over a floor body's centre: past the 0.59 m
  // energy limit). The wind gives the height: an updraft column against the right wall (x .60….80) lifts an airborne body
  // to a conveyor under the roof (y .80….88) that carries it left at about 1.5 m/s and drops it, past its end (x −.27),
  // onto the high shelf. From the shelf the pocket is right underneath: a throw right into the green post (x −.32…−.28,
  // y .25….72, 13 cm from the shelf's edge) comes back left under the shelf into the pocket (the bank). (v1: post at
  // x −.20 with its top at .60: flat throws flew over it and banked bodies fell under the pocket: 0 banks in 207.) The walls and the roof are slick; the floor is bare. A miss falls to
  // the floor: back into the column.
  static void SlimeS18(ExpansionContext c,COgheSlimeControl control)
  {
   c.Spawn=new Vector3(.30f,-.255f,0);c.Exit=new Vector3(-.80f,.37f,0);c.Outward=Vector3.left;var panes=SlimeShell(c);SlimeOutletBacking(c);
   SlimeWallBands(panes[3],slimeMin.x,slimeMin.y,slimeMax.y);SlimeWallBands(panes[4],slimeMax.x,slimeMin.y,slimeMax.y);
   SlimeCoating(panes[0],new Vector3(slimeMin.x,slimeMax.y,slimeMin.z),new Vector3(slimeMax.x,slimeMax.y,slimeMax.z));
   NextPlinth(c,"High shelf",new Vector3(-.625f,.64f,0),new Vector3(.35f,.04f,.20f));      // x −.80…−.45, top .66
   NextPlinth(c,"Pocket floor",new Vector3(-.65f,.28f,0),new Vector3(.30f,.04f,.20f));     // x −.80…−.50, top .30
   SlimeBounceBand(c,"Green post",new Vector3(-.30f,.485f,0),new Vector3(.04f,.47f,.20f)); // x −.32…−.28, y .25….72
   SlimeLiftAndCarry(c,"Wind",null,new Vector2(.60f,slimeMax.x),-.25f,.80f,new Vector2(-.27f,slimeMax.x),new Vector2(.80f,.88f),-1);
  }
  /// <summary>Collider-only backing in and behind the outlet pane (from 4 mm into its 8 mm thickness, so the room's
  /// inside does not change; an opening the size of the vent, 7.2 cm square). The pane
  /// with the vent is an 8 mm mesh of thin triangles fanned round the hole; hard throws into it pushed particles through
  /// it next to the vent (16 "out of the box" failures in run4: S13, S14, S16, S18, all on that pane). Nothing inside
  /// the box changes; it has no surface patch, so it gives no grip.</summary>
  static void SlimeOutletBacking(ExpansionContext c)
  {
   float side=Mathf.Sign(c.Outward.x),wall=side>0?slimeMax.x:slimeMin.x,x0=wall+side*.004f,x1=wall+side*.07f,h=.036f,ye=c.Exit.y;
   var root=new GameObject("Outlet backing (collider only)").transform;root.SetParent(c.Root,false);
   void Box(float y0,float y1,float z0,float z1)
   {
    var g=new GameObject("Backing",typeof(BoxCollider));g.transform.SetParent(root,false);g.transform.localPosition=new Vector3((x0+x1)*.5f,(y0+y1)*.5f,(z0+z1)*.5f);
    var b=g.GetComponent<BoxCollider>();b.size=new Vector3(Mathf.Abs(x1-x0),y1-y0,z1-z0);b.sharedMaterial=contact;b.contactOffset=.0003f;
   }
   float ylo=slimeMin.y-.02f,yhi=slimeMax.y+.02f,zlo=slimeMin.z-.02f,zhi=slimeMax.z+.02f;
   Box(ylo,ye-h,zlo,zhi);Box(ye+h,yhi,zlo,zhi);Box(ye-h,ye+h,zlo,-h);Box(ye-h,ye+h,h,zhi);
  }
  /// <summary>An updraft column (x.x…x.y, y0…y1, holds 1 m/s up, centring) under a sideways conveyor (x range
  /// <paramref name="belt"/>, y range <paramref name="beltY"/>, holds the height, about 1.5 m/s toward <paramref name="side"/>).
  /// The conveyor zone is listed first, so it wins where the two overlap. A fan on the back glass at the column's foot.</summary>
  static COgheSlimeFan SlimeLiftAndCarry(ExpansionContext c,string name,COgheSlimePad pad,Vector2 x,float y0,float y1,Vector2 belt,Vector2 beltY,int side)
  {
   var fan=new GameObject(name,typeof(COgheSlimeFan)).GetComponent<COgheSlimeFan>();fan.transform.SetParent(c.Root,false);fan.Pad=pad;fan.RunsWhenLoaded=pad!=null;
   fan.Zones=new[]{
    new COgheSlimeFan.Zone{Centre=new Vector3((belt.x+belt.y)*.5f,(beltY.x+beltY.y)*.5f,0),HalfSize=new Vector3((belt.y-belt.x)*.5f,(beltY.y-beltY.x)*.5f,.10f),Accel=new Vector3(6*side,9.81f,0),HoldVertical=true,VerticalSpeed=0,Gain=8,Flow=Vector3.right*side,Centring=4},
    new COgheSlimeFan.Zone{Centre=new Vector3((x.x+x.y)*.5f,(y0+y1)*.5f,0),HalfSize=new Vector3((x.y-x.x)*.5f,(y1-y0)*.5f,.10f),Accel=new Vector3(0,9.81f,0),HoldVertical=true,VerticalSpeed=1.0f,Gain=10,Flow=Vector3.up,Centring=6}};
   var steel=SlimeMaterial("Fan steel",new Color(.70f,.74f,.78f));Vector3 hubAt=new Vector3((x.x+x.y)*.5f,y0+.03f,slimeMax.z-.02f);
   var housing=MechanismVisual(c.Root,name+" housing",hubAt+Vector3.forward*.008f,new Vector3(.12f,.006f,.12f),steel,PrimitiveType.Cylinder);housing.localRotation=Quaternion.Euler(90,0,0);
   var blades=new GameObject(name+" blades").transform;blades.SetParent(c.Root,false);blades.localPosition=hubAt;fan.Blades=blades;fan.SpinAxis=Vector3.forward;
   var bladeMat=SlimeMaterial("Fan blade",new Color(.20f,.55f,.70f));
   for(int i=0;i<4;i++){var b=MechanismVisual(blades,"Fan blade",Vector3.zero,new Vector3(.018f,.05f,.004f),bladeMat);b.localRotation=Quaternion.Euler(0,0,i*90);b.localPosition=b.localRotation*new Vector3(0,.028f,0);b.localRotation*=Quaternion.Euler(0,25,0);}
   var glow=SlimeSprite("Air glow",new Color(.55f,.80f,1f,.22f));
   fan.AirGlow=new[]{BackPrint(c.Root,name+" belt (back glass)",new Vector2(belt.x,beltY.x),new Vector2(belt.y,beltY.y),glow).GetComponent<Renderer>(),BackPrint(c.Root,name+" updraft (back glass)",new Vector2(x.x,y0),new Vector2(x.y,beltY.x),glow).GetComponent<Renderer>()};
   var air=SlimeMaterial("Wind white",new Color(.92f,.97f,1f));var streaks=new List<Transform>();var zones=new List<int>();
   int n=Mathf.Clamp(Mathf.RoundToInt((belt.y-belt.x)/.12f),4,14);
   for(int i=0;i<n;i++){var s=MechanismVisual(c.Root,name+" wind streak",new Vector3(0,beltY.x+.02f+(i%3)*(beltY.y-beltY.x-.04f)*.5f,-.06f+(i%4)*.04f),new Vector3(.05f,.003f,.003f),air);streaks.Add(s);zones.Add(0);}
   for(int i=0;i<6;i++){var s=MechanismVisual(c.Root,name+" wind streak",new Vector3(x.x+.02f+(i%3)*(x.y-x.x-.04f)*.5f,y0,-.06f+(i%4)*.04f),new Vector3(.05f,.003f,.003f),air);streaks.Add(s);zones.Add(1);}
   fan.Streaks=streaks.ToArray();fan.StreakZones=zones.ToArray();
   return fan;
  }
 }
}
