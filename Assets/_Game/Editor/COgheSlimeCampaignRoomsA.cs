using System.Linq;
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
  // S15 · Ba cổng — REACH. A 240 × 70 cm corridor, the camera follows sideways. Three gates, three crates, the order fixed
  // by the corridor. Gate 1 is a laser curtain (the only hazard, in the first fifth of the room: the runtime has no room
  // checkpoint, so a laser hit costs one crate at most); gates 2 and 3 are grey doors (floor to roof) and a miss there is a
  // correction. Crate 1 and crate 2 are rammed rightward as in S2/S9; crate 3 runs LEFT: the body must hop over it and ram
  // it back from its far side (the reach). Exit low in the right wall.
  static void SlimeS15(ExpansionContext c,COgheSlimeControl control)
  {
   c.Spawn=new Vector3(-1.10f,-.255f,0);c.Exit=new Vector3(1.20f,-.15f,0);c.Outward=Vector3.right;SlimeShell(c);
   var crate1=SlimeCrate(c,"Crate 1",new Vector3(-.95f,-.268f,0),Vector3.right,.06f,.06f);var pad1=SlimePad(c,"Laser pad",crate1,new Vector3(-.89f,-.2975f,0));
   SlimeLaserCurtain(c,pad1,-.70f,slimeMin.y,slimeMax.y);
   var crate2=SlimeCrate(c,"Crate 2",new Vector3(-.45f,-.268f,0),Vector3.right,.06f,.06f);var pad2=SlimePad(c,"Door 2 pad",crate2,new Vector3(-.39f,-.2975f,0));
   SlimeDoor(c,"Door 2",pad2,new Vector3(-.10f,(slimeMin.y+slimeMax.y)*.5f,0),new Vector3(.03f,slimeMax.y-slimeMin.y,.20f));
   var crate3=SlimeCrate(c,"Crate 3",new Vector3(.30f,-.268f,0),Vector3.left,.06f,.06f);var pad3=SlimePad(c,"Door 3 pad",crate3,new Vector3(.24f,-.2975f,0));
   SlimeDoor(c,"Door 3",pad3,new Vector3(.58f,(slimeMin.y+slimeMax.y)*.5f,0),new Vector3(.03f,slimeMax.y-slimeMin.y,.20f));
  }
  // S17 · Nhà nhiều tầng — FLOORS. 200 × 190 cm (the plan's 200 × 160 plus 30 cm: v1's 40 cm storeys left one throw in 24 to
  // the right wall and the route was frame-rate sensitive), the camera follows both ways. Three storeys: two glass slabs
  // (bare tops, slick undersides and ends) each leave a 20 cm hole at one end, alternating (slab A right, slab B left).
  // Storey 1 (55 cm): a slit wall (S5) from the floor's slit up to slab A; past it climb the bare right wall up through hole
  // A. Storey 2 (55 cm, the branch): a grey door from slab A to slab B whose foot stops 3.5 cm over the slab: squeeze under
  // the shut door, OR ram the crate (it runs LEFT, toward the door) onto its pad and walk through the open doorway. Then the
  // bare left wall up through hole B to the exit, high in the left wall of storey 3. No laser: every miss lands on a floor.
  static void SlimeS17(ExpansionContext c,COgheSlimeControl control)
  {
   c.Spawn=new Vector3(-.15f,-.255f,0);c.Exit=new Vector3(-1.00f,1.20f,0);c.Outward=Vector3.left;var panes=SlimeShell(c);
   const float slit=.035f;
   // slab A: y .25….29, x −1.00….80 (hole A x .80…1.00); slab B: y .84….88, x −.80…1.00 (hole B x −1.00…−.80)
   NextPlinth(c,"Slab A",new Vector3(-.10f,.27f,0),new Vector3(1.80f,.04f,.20f));
   NextPlinth(c,"Slab B",new Vector3(.10f,.86f,0),new Vector3(1.80f,.04f,.20f));
   // storey 1: the slit wall from the floor's slit to slab A's underside
   SlimeAllSlick(NextPlinth(c,"Slit wall",new Vector3(.40f,(slimeMin.y+slit+.25f)*.5f,0),new Vector3(.04f,.25f-slimeMin.y-slit,.20f)));
   var lip=SlimeSprite("Slit lip",new Color(.42f,.36f,.70f,.85f));
   BackPrint(c.Root,"Slit lip (back glass)",new Vector2(.37f,slimeMin.y+slit),new Vector2(.43f,slimeMin.y+slit+.006f),lip,.003f);
   // storey 2: the crate (runs left onto its pad) and the door with a slit under it
   var crate=SlimeCrate(c,"Crate",new Vector3(.45f,.322f,0),Vector3.left,.06f,.06f);var pad=SlimePad(c,"Door pad",crate,new Vector3(.39f,.2925f,0));
   SlimeDoor(c,"Door",pad,new Vector3(-.20f,(.29f+slit+.84f)*.5f,0),new Vector3(.03f,.84f-.29f-slit,.20f));
   BackPrint(c.Root,"Door slit lip (back glass)",new Vector2(-.23f,.29f+slit),new Vector2(-.17f,.29f+slit+.006f),lip,.003f);
   // storey 3: slick roof (a high hop slides instead of sticking under it)
   SlimeCoating(panes[0],new Vector3(slimeMin.x,slimeMax.y,slimeMin.z),new Vector3(slimeMax.x,slimeMax.y,slimeMax.z));
  }

  // S19 · Hai lối lớn — two proven routes, three mechanisms each (S8's idea, larger). 240 × 205 cm (the plan's 240 × 160 plus
  // 45 cm: v1's low L1 left every bank 0/78 short of L2, so v2 takes S8's proven wall and block heights, and the chamber
  // wall must stay more than one launch over the gallery), the camera follows both ways.
  // A machine block (x −.84….60, y .05….84) fills the middle: its top is a bare gallery, its left face a green bounce band,
  // the space under it a 35 cm corridor. The exit chamber (x .84…1.20, exit low in the right wall) is closed by a slick wall
  // from a 3.5 cm floor slit up to 1.50 (25 cm under the roof).
  // Upper (stick + bank + wind): stick to bare patch L1 on the left wall, bank off the green face back onto L2 higher on the
  // same wall (a slick bump stops a straight run L1 → L2), hop onto the gallery, off its right end into the updraft
  // (x .62….78, from .90 up), whose lid carries the body over the chamber wall; it drops to the exit.
  // Lower (crate + door + slit): in the corridor ram the crate onto its pad (the door near the corridor's far end opens),
  // hop over it, through the doorway, squeeze through the chamber's slit, exit.
  // Energy law (centre rise ≤ .59 − .42·d² m): floor → L2 .645; L1 → gallery .55 at d ≥ .33 (max .54); gallery → over the
  // chamber wall .66; corridor → updraft .9: none without the route's mechanism (search tables in S19.md).
  static void SlimeS19(ExpansionContext c,COgheSlimeControl control)
  {
   c.Spawn=new Vector3(-1.05f,-.255f,0);c.Exit=new Vector3(1.20f,-.15f,0);c.Outward=Vector3.right;var panes=SlimeShell(c);
   const float slit=.035f;
   SlimeWallBands(panes[3],slimeMin.x,slimeMin.y,slimeMax.y,.16f,.34f,.38f,.64f);   // left wall: L1 .16….34, L2 .38….64 (S8)
   // v3: a 12 cm ledge in place of S8's 4 cm bump (x −1.20…−1.08, y .34….38, bare top, slick sides and underside). v2's bank
   // had to meet the L2 band within a few cm over the bump (search 4/156) and the route failed from load at 30 and 60 fps
   // (passed after THỬ LẠI); the bank now only has to drop onto the ledge. From the floor the ledge top needs a .67 rise
   // (> .59); from L1 under it a throw leaves the wall and cannot come back to it without the green face.
   NextPlinth(c,"Wall ledge",new Vector3(-1.14f,.36f,0),new Vector3(.12f,.04f,.20f));
   var block=NextPlinth(c,"Machine block",new Vector3(-.12f,.445f,0),new Vector3(1.44f,.79f,.20f));   // x −.84….60, y .05….84
   SlimeBounceFace(c,block.First(f=>f.Normal.x<-.9f),"Machine block green face",new Vector2(-.84f,.05f),new Vector2(-.84f,.84f));
   var crate=SlimeCrate(c,"Crate",new Vector3(-.60f,-.268f,0),Vector3.right,.06f,.06f);var pad=SlimePad(c,"Door pad",crate,new Vector3(-.54f,-.2975f,0));
   SlimeDoor(c,"Door",pad,new Vector3(.45f,(slimeMin.y+.05f)*.5f,0),new Vector3(.03f,.05f-slimeMin.y,.20f));   // corridor floor to the block's underside
   float wallTop=1.50f;
   SlimeAllSlick(NextPlinth(c,"Chamber wall",new Vector3(.82f,(slimeMin.y+slit+wallTop)*.5f,0),new Vector3(.04f,wallTop-slimeMin.y-slit,.20f)));
   var lip=SlimeSprite("Slit lip",new Color(.42f,.36f,.70f,.85f));BackPrint(c.Root,"Slit lip (back glass)",new Vector2(.79f,slimeMin.y+slit),new Vector2(.85f,slimeMin.y+slit+.006f),lip,.003f);
   SlimeShaft(c,"Shaft",null,new Vector2(.62f,.78f),.90f,1.62f,new Vector2(.62f,1.00f),1);
   SlimeWallBands(panes[4],slimeMax.x,-.10f,slimeMax.y);   // the chamber's right wall: a body dropped in slides down to the floor
   SlimeCoating(panes[0],new Vector3(-.84f,slimeMax.y,slimeMin.z),new Vector3(slimeMax.x,slimeMax.y,slimeMax.z));   // roof over the gallery, shaft and chamber
  }

  // S20 · Trung tâm (Boss 2) — everything in one chain, zone by zone. 300 × 220 cm (the plan's 300 × 200 plus 20 cm: the top
  // ledge must sit more than one launch (.59 m) over the shelf and the lid needs 12 cm under the roof, as in S7), the camera
  // follows both ways. Zone 1: a slit (S5). Zone 2: a crate opens the full-height door (S9). Zone 3: S8's upper way, closer:
  // a glass pillar (x .36….40, y .05….84, the floor passes under it) whose right face is S8's wall (bare L1 .16….34, a slick
  // bump, bare L2 .38….64), 22 cm (S8: 36) from the machine shelf's green left face (x .62); stick to L1, bank off the green
  // face back onto L2, hop onto the shelf top (.84). Zone 4: from the shelf top the updraft (x .66….86) and its lid carry
  // the body to the top ledge by the high vent (S7/S10). No laser: every miss lands on a floor or the shelf.
  // History: v1 put the bands on the shelf's face and a green post 36 cm to its left (the body met the post at its apex and
  // came back under L2, 0/77; probe-s20-bank.txt); v2b moved the post to 22 cm (bank 8/91) but the target, the top of the
  // body's own wall, cannot be reached by a launch from that wall (0/54 at .90, 0/60 at .84): v4 is S8's layout, wall then
  // green face then the target behind it.
  // Energy law (centre rise ≤ .59 − .42·d²): floor → L2 .635, L1 → shelf top .69, floor → shelf top 1.12, shelf → top ledge
  // .81: none without its mechanism.
  // v5: the room is lowered by .50 (floor −.80, roof 1.40): at floor −.30 the vent (1.50, 1.70) lay 2.27 m from the box
  // origin and VenomCampaign failed every exit as "ra ngoài vỏ hộp" (its 2.2 m bound). All heights below are floor-relative.
  static void SlimeS20(ExpansionContext c,COgheSlimeControl control)
  {
   float f=slimeMin.y+.30f;   // −.50: S20's heights were designed with the floor at −.30
   Vector3 P(float x,float y)=>new Vector3(x,y+f,0);
   c.Spawn=P(-1.35f,-.255f);c.Exit=P(1.50f,1.70f);c.Outward=Vector3.right;var panes=SlimeShell(c);
   const float slit=.035f;float roof=slimeMax.y;
   // zone 1: the slit wall, floor slit to the roof
   SlimeAllSlick(NextPlinth(c,"Slit wall",new Vector3(-.90f,(slimeMin.y+slit+roof)*.5f,0),new Vector3(.04f,roof-slimeMin.y-slit,.20f)));
   var lip=SlimeSprite("Slit lip",new Color(.42f,.36f,.70f,.85f));BackPrint(c.Root,"Slit lip (back glass)",new Vector2(-.93f,slimeMin.y+slit),new Vector2(-.87f,slimeMin.y+slit+.006f),lip,.003f);
   // zone 2: one crate, the door
   var crate=SlimeCrate(c,"Crate",P(-.65f,-.268f),Vector3.right,.06f,.06f);var pad=SlimePad(c,"Door pad",crate,P(-.59f,-.2975f));
   SlimeDoor(c,"Door",pad,new Vector3(-.25f,(slimeMin.y+roof)*.5f,0),new Vector3(.03f,roof-slimeMin.y,.20f));
   // zone 3: the pillar (S8's wall), the shelf (its green face, its top the target)
   var pillar=NextPlinth(c,"Glass pillar",P(.38f,.445f),new Vector3(.04f,.79f,.20f));   // x .36….40, y .05….84
   var wall=pillar.First(w=>w.Normal.x>.9f);wall.Slippery=false;SlimeWallBands(wall,.40f,.05f+f,.84f+f,.16f+f,.34f+f,.38f+f,.64f+f);
   SlimeAllSlick(NextPlinth(c,"Pillar bump",P(.42f,.36f),new Vector3(.04f,.04f,.20f)));   // x .40….44, y .34….38
   NextPlinth(c,"Shelf base",P(1.06f,-.125f),new Vector3(.88f,.35f,.20f));   // x .62…1.50, y −.30….05 (slick sides)
   var shelf=NextPlinth(c,"Machine shelf",P(1.06f,.445f),new Vector3(.88f,.79f,.20f));   // x .62…1.50, y .05….84
   SlimeBounceFace(c,shelf.First(w=>w.Normal.x<-.9f),"Machine shelf green face",new Vector2(.62f,.05f+f),new Vector2(.62f,.84f+f));
   // zone 4: the updraft from the shelf top, the lid, the top ledge by the vent; slick walls and roof up there
   SlimeShaft(c,"Shaft",null,new Vector2(.66f,.86f),.86f+f,1.75f+f,new Vector2(.66f+0,1.24f),1);
   NextPlinth(c,"Top ledge",P(1.35f,1.63f),new Vector3(.30f,.04f,.20f));   // x 1.20…1.50, top 1.65
   SlimeWallBands(panes[4],slimeMax.x,.90f+f,1.60f+f);
   SlimeCoating(panes[0],new Vector3(-.25f,slimeMax.y,slimeMin.z),new Vector3(slimeMax.x,slimeMax.y,slimeMax.z));
  }

 }
}
