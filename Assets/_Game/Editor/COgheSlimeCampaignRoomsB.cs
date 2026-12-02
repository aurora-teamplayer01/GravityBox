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
   c.Spawn=new Vector3(-.85f,-.255f,0);c.Exit=new Vector3(1.00f,.18f,0);c.Outward=Vector3.right;var panes=SlimeShell(c);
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
  // left part: the partition's left face is bare up to .40, so the body climbs it and drops over into the mouth.
  static void SlimeS12(ExpansionContext c,COgheSlimeControl control)
  {
   c.Spawn=new Vector3(.12f,1.045f,0);c.Exit=new Vector3(.30f,-.235f,0);c.Outward=Vector3.right;var panes=SlimeShell(c);
   SlimeWallBands(panes[3],slimeMin.x,slimeMin.y,slimeMax.y,.50f,.70f);   // left wall slick but L (the green band stands in front of it above)
   SlimeWallBands(panes[4],slimeMax.x,-.15f,slimeMax.y);   // right wall slick; bare under −.15 beside the exit
   SlimeCoating(panes[0],new Vector3(slimeMin.x,slimeMax.y,slimeMin.z),new Vector3(slimeMax.x,slimeMax.y,slimeMax.z));   // roof
   SlimeCoating(c.Surfaces[0],new Vector3(.12f,slimeMin.y,slimeMin.z),new Vector3(slimeMax.x,slimeMin.y,slimeMax.z));   // channel floor: a body slides to the vent
   NextPlinth(c,"Start ledge",new Vector3(.125f,.98f,0),new Vector3(.35f,.04f,.20f));   // x −.05….30, top 1.00
   NextPlinth(c,"Partition",new Vector3(.10f,(slimeMin.y+.40f)*.5f,0),new Vector3(.04f,.40f-slimeMin.y,.20f),false);   // x .08….12, y −.30….40: bare (the climb back; v1 bare to .20 only: 0/136 got over)
   SlimeAllSlick(NextPlinth(c,"Partition cap",new Vector3(.10f,.425f,0),new Vector3(.04f,.05f,.20f)));   // y .40….45
   SlimeAllSlick(NextPlinth(c,"Channel lid",new Vector3(.26f,.44f,0),new Vector3(.08f,.02f,.20f)));   // x .22….30, y .43….45: the mouth is x .12….22
   SlimeBounceBand(c,"Left wall band",new Vector3(-.2925f,.925f,0),new Vector3(.015f,.35f,.20f));   // x −.30…−.285, y .75…1.10
  }

  // S13 · Nảy rồi chui — BANK into SQUEEZE. 140 × 90 cm, the camera follows. The slime starts on a high shelf on the left
  // (x −.70…−.20, top .10). Under the shelf is the exit chamber (exit low in the left wall), closed: its only door is a
  // 3.5 cm slit under the chamber's right wall (x −.24…−.20), facing right. From the shelf no throw can enter it (the
  // slit looks away from the shelf). The right wall is a green bounce band (and the roof's right half): a throw to the
  // right comes back left, drops to the floor and slides (the floor is lavender) into the slit. Single bank: off the
  // right wall. Double bank: roof band, then wall (or wall then roof). A throw that lands on the floor with no bank is a
  // correction: it slides, rests, and a flat shot left squeezes in.
  static void SlimeS13(ExpansionContext c,COgheSlimeControl control)
  {
   c.Spawn=new Vector3(-.35f,.145f,0);c.Exit=new Vector3(-.70f,-.235f,0);c.Outward=Vector3.left;var panes=SlimeShell(c);
   const float slit=.035f;
   NextPlinth(c,"Start shelf",new Vector3(-.45f,.05f,0),new Vector3(.50f,.10f,.20f));   // x −.70…−.20, y .00….10: bare top, slick sides
   SlimeAllSlick(NextPlinth(c,"Slit wall",new Vector3(-.22f,(slimeMin.y+slit+.00f)*.5f,0),new Vector3(.04f,.00f-slimeMin.y-slit,.20f)));   // x −.24…−.20, y −.265….00
   SlimeCoating(c.Surfaces[0],new Vector3(slimeMin.x,slimeMin.y,slimeMin.z),new Vector3(slimeMax.x,slimeMin.y,slimeMax.z));   // the whole floor is lavender: a banked body slides on into the slit, then the vent
   SlimeBounceBand(c,"Right wall band",new Vector3(.6925f,.15f,0),new Vector3(.015f,.90f,.20f));   // x .685….70, full height
   SlimeBounceBand(c,"Roof band",new Vector3(.30f,.5925f,0),new Vector3(.80f,.015f,.20f));   // x −.10….70
   SlimeCoating(panes[0],new Vector3(slimeMin.x,slimeMax.y,slimeMin.z),new Vector3(-.10f,slimeMax.y,slimeMax.z));   // roof over the shelf: slick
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
   c.Spawn=new Vector3(-.65f,-.255f,0);c.Exit=new Vector3(1.00f,-.21f,0);c.Outward=Vector3.right;var panes=SlimeShell(c);
   const float x0=-.10f,x1=.30f;
   SlimeCoating(c.Surfaces[0],new Vector3(x0,slimeMin.y,slimeMin.z),new Vector3(x1,slimeMin.y,slimeMax.z));
   SlimeCoating(panes[0],new Vector3(x0,slimeMax.y,slimeMin.z),new Vector3(x1,slimeMax.y,slimeMax.z));
   var crate=SlimeCrate(c,"Crate",new Vector3(-.85f,-.263f,0),Vector3.left,.05f,.07f);var pad=SlimePad(c,"Fan pad",crate,new Vector3(-.90f,-.2975f,0));
   var fan=new GameObject("Headwind fan",typeof(COgheSlimeFan)).GetComponent<COgheSlimeFan>();fan.transform.SetParent(c.Root,false);fan.Pad=pad;
   fan.Zones=new[]{new COgheSlimeFan.Zone{Centre=new Vector3((x0+x1)*.5f,0,0),HalfSize=new Vector3((x1-x0)*.5f,.30f,.10f),Accel=new Vector3(-10,0,0),Flow=Vector3.left}};
   SlimeWindLook(c,fan,"Headwind",new Vector2(x0,x1),new Vector2(slimeMin.y,slimeMax.y),-1);
  }

  static void SlimeS16(ExpansionContext c,COgheSlimeControl control)=>SlimeStubRoom(c);
  static void SlimeS18(ExpansionContext c,COgheSlimeControl control)=>SlimeStubRoom(c);
 }
}
