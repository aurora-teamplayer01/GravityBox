using GravityBox.Venom;
using UnityEngine;
using System.Collections.Generic;

namespace AlienPet.Abyss
{
    // All lengths in the dossier are in millimetres, viewed from the front.
    // Only the Pet Life build copies are authored here.
    static class GlassLayout
    {
        // Slime trial ram blocks were a hollow shell of six overlapping
        // 8 mm skins. A particle hit at an edge could be held by an inner
        // face. Keep all six logical grip rectangles, but give the entire
        // block one solid convex volume and one moving contact frame.
        static void SolidRamBlocks(VenomCampaign game){
            foreach(var pad in game.GetComponentsInChildren<COgheSlimePad>(true)){
                var rail=pad.Crate;
                var faces=rail.GetComponentsInChildren<VenomSurfacePatch>(true);
                if(faces.Length!=6)throw new System.InvalidOperationException("Ram block requires a closed prism");
                var hull=rail.Body.gameObject.AddComponent<BoxCollider>();
                var corners=new Bounds(Vector3.zero,Vector3.zero);
                foreach(var face in faces){
                    corners.Encapsulate(rail.Body.transform.InverseTransformPoint(face.transform.position));
                    var plate=face.Shape;
                    hull.sharedMaterial=plate.sharedMaterial;
                    hull.contactOffset=plate.contactOffset;
                    face.Shape=hull;
                    face.MotionFrame=rail.Body;
                    Object.DestroyImmediate(plate);
                }
                hull.size=corners.size;hull.center=corners.center;
                rail.Body.collisionDetectionMode=CollisionDetectionMode.ContinuousDynamic;
            }
        }

        public static void Install(VenomCampaign game,int room){
            SolidRamBlocks(game);
            if(room==5)return; // Keep the original three slits.
            var owner=game.GetComponent<VenomLevelController>();
            var root=owner.Rotation.transform;
            var unit=new GameObject("Landing switches").transform;
            unit.SetParent(root,false);
            var control=unit.gameObject.AddComponent<GlassCircuit>();
            control.Door=root.InverseTransformPoint(owner.Outlet.position);
            control.Height=2*owner.ApertureRadius+.012f;
            control.Leaf=unit.gameObject.AddComponent<BoxCollider>();
            control.Leaf.size=new Vector3(.024f,control.Height,.14f);
            control.Leaf.center=(Vector3)control.Door+Vector3.right*(.011f*Mathf.Sign(control.Door.x));
            var surface=new List<VenomSurfacePatch>(game.Surfaces);
            var points=new List<Vector2>();
            var normals=new List<Vector2>();
            var widths=new List<float>();
            void Pad(int x,int y,Vector2 normal,int width){
                points.Add(.001f*new Vector2(x,y));normals.Add(normal);widths.Add(width*.001f);
            }
            // A closed sill fills the 35 mm opening until the approach
            // is complete. A miss cannot leave the next switch behind.
            void SealSlit(float x,float floor){
                control.Duct=unit.gameObject.AddComponent<BoxCollider>();
                control.Duct.center=new Vector3(x,floor+.0175f,0);
                control.Duct.size=new Vector3(.04f,.035f,.2f);
                control.StartFanAt=points.Count;
            }
            // A small, solid glass step. A dry landing above a slick undercut.
            void Shelf(int x,int top,int length,bool button=true){
                Vector3 dim=new Vector3(length,44,198)*.001f;
                var t=new GameObject("Landing shelf").transform;t.SetParent(root,false);
                t.localPosition=new Vector3(x,top-22,0)*.001f;
                var box=t.gameObject.AddComponent<BoxCollider>();
                box.size=dim;
                foreach(var normal in new[]{Vector3.up,Vector3.down,Vector3.left,Vector3.right,Vector3.forward,Vector3.back}){
                    var face=new GameObject("Glass face").transform;
                    face.SetParent(t,false);
                    face.localPosition=.5f*Vector3.Scale(dim,normal);
                    face.localRotation=Quaternion.LookRotation(normal,Mathf.Abs(normal.y)>.5f?Vector3.forward:Vector3.up);
                    var patch=face.gameObject.AddComponent<VenomSurfacePatch>();
                    var s=face.InverseTransformDirection(t.TransformDirection(dim));
                    patch.Size=new Vector2(Mathf.Abs(s.x),Mathf.Abs(s.y));
                    patch.Slippery=normal!=Vector3.up;patch.Shape=box;
                    surface.Add(patch);
                }
                if(button)Pad(x,top,Vector2.up,length-12);
            }
            var up=Vector2.up;var left=Vector2.left;var right=Vector2.right;var down=Vector2.down;
            if(room>=111){
                TankLayout.Install(game,room-100,control,surface,Pad);
            }else switch(room){
                case 1:
                    owner.Spawn.position=root.TransformPoint(-.14f,.21f,0);
                    unit.gameObject.AddComponent<GlassDrop>();
                    Pad(134,-300,up,248);
                    break;
                case 6:
                    Pad(600,532,left,380);
                    Pad(387,900,down,330);
                    Shelf(428,145,314);
                    Pad(600,-92,left,248);
                    Pad(140,-300,up,232);
                    break;
                case 13:
                    Pad(-700,334,right,316);
                    Pad(-319,100,up,216);
                    Shelf(20,329,226);
                    Shelf(411,130,243);
                    Shelf(120,-84,200);
                    break;
                case 4:
                    Pad(-195,-300,up,176);
                    Pad(300,100,left,200);
                    Pad(-300,350,right,200);
                    Pad(300,600,left,200);
                    Pad(-300,850,right,200);
                    Pad(300,1100,left,200);
                    Pad(66,1500,down,362);
                    break;
                case 11:
                    Pad(-1000,-21,right,312);
                    Pad(-848,300,down,260);
                    Pad(-488,-300,up,188);
                    Pad(-785,-300,up,244);
                    Shelf(-294,-69,224);
                    Pad(-155,-300,up,218);
                    // Before takeoff a physical divider keeps a missed
                    // landing recoverable on this side of the conveyor.
                    control.Duct=unit.gameObject.AddComponent<BoxCollider>();
                    control.Duct.center=new Vector3(0,.15f,0);
                    control.Duct.size=new Vector3(.032f,.302f,.2f);
                    control.StartFanAt=points.Count;
                    Pad(1000,-34,left,156);
                    Pad(733,-100,up,224);
                    break;
                case 18:
                    Pad(-62,-300,up,305);
                    Shelf(-377,-48,221);
                    Pad(-681,-300,up,207);
                    Shelf(-675,125,250);
                    Shelf(11,164,242);
                    Pad(374,-300,up,278);
                    control.StartFanAt=points.Count;
                    Pad(-620,660,up,302);
                    break;
                case 16:
                    Pad(305,50,up,175);
                    Pad(115,350,up,175);
                    Pad(-264,-300,up,208);
                    Pad(44,-300,up,210);
                    Pad(-305,0,up,175);
                    Pad(-115,300,up,175);
                    Pad(-305,600,up,175);
                    Pad(-115,900,up,175);
                    Pad(-305,1200,up,175);
                    break;
                case 17:
                    Pad(-1000,-45,right,342);
                    Pad(-225,-300,up,360);
                    SealSlit(.40f,-.30f);
                    Pad(1000,126,left,240);
                    Pad(-1000,744,right,260);
                    break;
                case 20:
                    Pad(-1500,-325,right,340);
                    Shelf(-1035,-102,230);
                    Pad(-1500,186,right,365);
                    Shelf(-1035,490,230);
                    Pad(-1330,-800,up,284);
                    SealSlit(-.90f,-.80f);
                    Pad(42,-800,up,330);
                    break;
                default:throw new System.ArgumentOutOfRangeException(nameof(room));
            }
            game.Surfaces=surface.ToArray();
            if(control.StartFanAt>0)control.Fan=game.GetComponentInChildren<COgheSlimeFan>(true);
            control.Points=points.ToArray();control.Normals=normals.ToArray();control.Widths=widths.ToArray();
            CheckExit(control,game.Definition.Order);
            LifeGame.CheckFieldRoute(control);
            if(!unit.IsChildOf(owner.Apparatus))unit.SetParent(owner.Apparatus,true);
        }

        // Front view, in metres. Keep one visible band of bare glass between
        // the exit assembly (including both stops) and the closest button.
        // Run only at authoring time, never in the player or the solver.
        static void CheckExit(GlassCircuit c,int room){
            const float clearance=.060f;
            var tank=c.Tank;
            var rim=new Vector2(.020f,c.Height*.5f+.0125f);
            if(tank && (tank.Roof || tank.FloorExit))rim=new Vector2(rim.y,rim.x);
            float nearest=float.MaxValue;
            void Measure(Vector2 at,Vector2 half){
                var d=at-c.Door;
                float gap=Mathf.Max(Mathf.Abs(d.x)-rim.x-half.x,Mathf.Abs(d.y)-rim.y-half.y);
                nearest=Mathf.Min(nearest,gap);
            }
            for(int i=0;i<c.Points.Length;i++){
                var n=c.Normals[i];
                var half=new Vector2(c.Widths[i]*.5f+.0035f,.0115f);
                if(n.x!=0)half=new Vector2(half.y,half.x);
                var at=c.Points[i]-.006f*n;
                Measure(at,half);
                if(tank && tank.HasAlt(i))Measure(tank.AltPoints[i]-.006f*n,half);
                if(!tank || tank.Marks[i].Car<0)continue;
                // The same carriage can return several times. Test the entire
                // swept rectangle, including a bound on the half-turn arc.
                foreach(var move in tank.Cues){
                    if(move.Index!=tank.Marks[i].Car)continue;
                    var span=move.Swing!=0?Vector2.one*move.Delta.magnitude:
                        new Vector2(Mathf.Abs(move.Delta.x),Mathf.Abs(move.Delta.y));
                    Measure(at+.5f*move.Delta,half+.5f*span);
                    at+=move.Delta;
                }
            }
            Debug.Log($"PET_EXIT C{room:D2} pads={c.Points.Length} minGapMM={nearest*1000:F1}");
            if(nearest<clearance-.00001f)
                throw new System.InvalidOperationException($"C{room} exit too close to a switch or its path");
        }
    }
}
