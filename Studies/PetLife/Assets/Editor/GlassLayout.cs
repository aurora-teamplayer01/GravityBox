using GravityBox.Venom;
using UnityEngine;
using System.Collections.Generic;

namespace AlienPet.Abyss
{
    // All lengths in the dossier are in millimetres, viewed from the front.
    // Only the Pet Life build copies are authored here.
    static class GlassLayout
    {
        public static void Install(VenomCampaign game,int room){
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
            switch(room){
                case 1:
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
                    Pad(1000,-4,left,156);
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
                default:throw new System.ArgumentOutOfRangeException(nameof(room));
            }
            game.Surfaces=surface.ToArray();
            if(control.StartFanAt>0)control.Fan=game.GetComponentInChildren<COgheSlimeFan>(true);
            control.Points=points.ToArray();control.Normals=normals.ToArray();control.Widths=widths.ToArray();
            if(!unit.IsChildOf(owner.Apparatus))unit.SetParent(owner.Apparatus,true);
        }
    }
}
