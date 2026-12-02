using GravityBox.Venom;
using UnityEngine;

namespace GravityBox.Editor
{
 /// <summary>Slime campaign rooms built by lane A: S9, S10 (Boss), S15, S17, S19, S20 (Boss). See PLANS/SLIME_S9_S20_PLAN.md.</summary>
 public static partial class VenomCampaignBuilder
 {
  // S9 · Hai thùng — ORDER. 120 × 70 cm, the camera follows sideways. Two S2 crates in a row. Crate A (left) opens the
  // grey door, a full-height shutter (floor to roof: nothing goes over or under it); behind the door crate B switches the
  // laser curtain off; the exit is low in the right wall behind the laser. Crate B cannot be reached before the door
  // opens, so the order is taught by the room itself. A short ram is repeated; a hop that lands on a crate stays there.
  // The vent is 15 cm over the floor (v2; v1 at −.21: a flat 2.7 m/s throw from crate B's top went straight at the rim and
  // a particle was squeezed through the glass under the hole, "out of the box", wander seed 99): now that line meets bare
  // glass under the hole and the last step is a hop up into it, as in S1/S2.
  static void SlimeS9(ExpansionContext c,COgheSlimeControl control)
  {
   c.Spawn=new Vector3(-.52f,-.255f,0);c.Exit=new Vector3(.60f,-.15f,0);c.Outward=Vector3.right;SlimeShell(c);
   var crateA=SlimeCrate(c,"Crate A",new Vector3(-.40f,-.268f,0),Vector3.right,.06f,.06f);var padA=SlimePad(c,"Door pad",crateA,new Vector3(-.34f,-.2975f,0));
   SlimeDoor(c,"Door",padA,new Vector3(-.15f,.05f,0),new Vector3(.03f,.70f,.20f));
   var crateB=SlimeCrate(c,"Crate B",new Vector3(.02f,-.268f,0),Vector3.right,.06f,.06f);var padB=SlimePad(c,"Laser pad",crateB,new Vector3(.08f,-.2975f,0));
   SlimeLaserCurtain(c,padB,.34f,slimeMin.y,slimeMax.y);
  }
  // S10 · Kho máy (Boss 1) — the lessons in a row, each easier than its source room. 240 × 150 cm, the camera follows both
  // ways. Zone 1 (S5, one slit instead of three): a glass wall from the roof down to a 3.5 cm floor slit. Zone 2 (S9, one
  // crate instead of two, no laser): ram the crate onto its pad, the full-height grey door opens. Zone 3 (S7, one shaft that
  // always runs instead of three switched ones): from the floor under the updraft a launch straight up rides it; its lid
  // sets the body on the top ledge by the exit, high in the right wall. No laser: every miss lands on a floor.
  static void SlimeS10(ExpansionContext c,COgheSlimeControl control)
  {
   c.Spawn=new Vector3(-1.05f,-.255f,0);c.Exit=new Vector3(1.20f,.95f,0);c.Outward=Vector3.right;var panes=SlimeShell(c);
   const float slit=.035f;float roof=slimeMax.y;
   // zone 1: the slit wall (slick faces: a throw into it slides down in front of the slit)
   SlimeAllSlick(NextPlinth(c,"Slit wall",new Vector3(-.60f,(slimeMin.y+slit+roof)*.5f,0),new Vector3(.04f,roof-slimeMin.y-slit,.20f)));
   var lip=SlimeSprite("Slit lip",new Color(.42f,.36f,.70f,.85f));BackPrint(c.Root,"Slit lip (back glass)",new Vector2(-.63f,slimeMin.y+slit),new Vector2(-.57f,slimeMin.y+slit+.006f),lip,.003f);
   // zone 2: one crate, its pad opens the door
   var crate=SlimeCrate(c,"Crate",new Vector3(-.30f,-.268f,0),Vector3.right,.06f,.06f);var pad=SlimePad(c,"Door pad",crate,new Vector3(-.24f,-.2975f,0));
   SlimeDoor(c,"Door",pad,new Vector3(.00f,(slimeMin.y+roof)*.5f,0),new Vector3(.03f,roof-slimeMin.y,.20f));
   // zone 3: the shaft, the top ledge, slick right wall under the ledge and slick roof (no climbing, no sticking over the lid)
   SlimeShaft(c,"Shaft",null,new Vector2(.55f,.75f),-.25f,1.00f,new Vector2(.55f,.95f),1);
   NextPlinth(c,"Top ledge",new Vector3(1.06f,.88f,0),new Vector3(.28f,.04f,.20f));   // x .92…1.20, top .90
   SlimeWallBands(panes[4],slimeMax.x,slimeMin.y,.85f);
   SlimeCoating(panes[0],new Vector3(.015f,slimeMax.y,slimeMin.z),new Vector3(slimeMax.x,slimeMax.y,slimeMax.z));
  }
  static void SlimeS15(ExpansionContext c,COgheSlimeControl control)=>SlimeStubRoom(c);
  static void SlimeS17(ExpansionContext c,COgheSlimeControl control)=>SlimeStubRoom(c);
  static void SlimeS19(ExpansionContext c,COgheSlimeControl control)=>SlimeStubRoom(c);
  static void SlimeS20(ExpansionContext c,COgheSlimeControl control)=>SlimeStubRoom(c);
 }
}
