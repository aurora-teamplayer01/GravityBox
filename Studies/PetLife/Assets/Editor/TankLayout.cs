using System;
using System.Collections.Generic;
using GravityBox.Venom;
using UnityEditor;
using UnityEngine;

namespace AlienPet.Abyss
{
    // The shell and switches share one local coordinate system, in millimetres.
    // Reuse only the S1 simulation rig. All generated wall assets are private
    // to the Pet Life build, including the roof aperture in the final room.
    static partial class TankLayout
    {
        public static void Expand(VenomCampaign game,int room){
            var owner=game.GetComponent<VenomLevelController>();
            var root=owner.Rotation.transform;
            var s=game.GetComponentInChildren<COgheSlimeControl>(true);
            var lab=LifeGame.CampaignFree(room-1)?null:Blueprint(room);
            var plan=lab==null?FreePlan.Make(room):null;
            float half=.0005f*(lab?.Width??plan.Width),height=.001f*(lab?.Height??plan.Height);
            if(plan!=null)s.PetViewWindow.x=plan.Window;
            // S1 is a fixed overview. Use the same physical camera window as
            // the long Slime rooms. GlassFollow owns tracking and aim lock.
            s.Follow=true;
            // Up to 614 mm between centres. Show the launch shield and
            // receiving lip together, including on portrait phones.
            if(lab?.Fields is { Length: >0 })s.PetViewWindow.x=.76f;
            s.RoomMax.y=height-.3f;
            s.RoomMin.x=-half;s.RoomMax.x=half;
            var outlet=lab!=null?(Vector3)lab.Exit*.001f:(Vector3)plan.Exit;
            Vector3 forward=lab!=null?lab.Normal:plan.Normal;
            owner.Outlet.position=root.TransformPoint(outlet);
            owner.Outlet.rotation=root.rotation*Quaternion.LookRotation(forward,forward.y!=0?Vector3.left:Vector3.up);
            owner.Spawn.position=root.TransformPoint(lab!=null?(Vector3)lab.Spawn*.001f:(Vector3)plan.Start);
            plan?.CheckSpawn(owner,root);
            int index=0;
            foreach(var p in game.Surfaces){
                var n=root.InverseTransformDirection(p.Normal);
                var centre=root.InverseTransformPoint(p.transform.position);
                if(Mathf.Abs(n.x)>.9f)centre.x=-Mathf.Sign(n.x)*half;
                else p.Size.x=half*2;
                if(Mathf.Abs(n.y)>.9f)centre.y=n.y>0?-.3f:height-.3f;
                else {p.Size.y=height;centre.y=height*.5f-.3f;}
                p.transform.position=root.TransformPoint(centre);
                p.Hole=Vector3.Dot(n,forward)<-.9f;
                p.HoleCentre=p.transform.InverseTransformPoint(owner.Outlet.position);
                p.HoleRadius=owner.ApertureRadius;
                var mesh=Panel(p);
                AssetDatabase.CreateAsset(mesh,$"Assets/Playable/C{room}Pane{index++}.asset");
                ((MeshCollider)p.Shape).sharedMesh=mesh;
            }
        }

        static Mesh Panel(VenomSurfacePatch p){
            var mesh=new Mesh{name="Tank wall"};
            var half=p.Size*.5f;
            if(!p.Hole){
                mesh.vertices=new Vector3[]{new(-half.x,-half.y),new(half.x,-half.y),new(half.x,half.y),new(-half.x,half.y)};
                mesh.triangles=new[]{0,1,2,0,2,3};
                return mesh;
            }
            // Include rays to all four corners. Otherwise fan triangulation
            // cuts tiny diagonal gaps through which a particle can leak.
            var angles=new List<float>();
            for(int i=0;i<48;i++)angles.Add((i-24)*Mathf.PI/24);
            for(int x=-1;x<=1;x+=2)for(int y=-1;y<=1;y+=2)
                angles.Add(Mathf.Atan2(y*half.y-p.HoleCentre.y,x*half.x-p.HoleCentre.x));
            angles.Sort();
            var points=new List<Vector3>();var triangles=new List<int>();
            foreach(float a in angles){
                var u=new Vector2(Mathf.Cos(a),Mathf.Sin(a));
                float edge=Mathf.Min((half.x-Mathf.Sign(u.x)*p.HoleCentre.x)/Mathf.Max(1e-7f,Mathf.Abs(u.x)),
                                      (half.y-Mathf.Sign(u.y)*p.HoleCentre.y)/Mathf.Max(1e-7f,Mathf.Abs(u.y)));
                points.Add(p.HoleCentre+u*p.HoleRadius);points.Add(p.HoleCentre+u*edge);
            }
            for(int i=0;i<points.Count;i+=2){
                int j=(i+2)%points.Count;
                triangles.AddRange(new[]{i,i+1,j+1,i,j+1,j});
            }
            mesh.SetVertices(points);mesh.SetTriangles(triangles,0);
            return mesh;
        }

        public static void Install(VenomCampaign game,int room,GlassCircuit c,List<VenomSurfacePatch> faces,Action<int,int,Vector2,int> pad){
            var tank=c.Tank=c.gameObject.AddComponent<TankChamber>();
            tank.Number=room;
            if(LifeGame.CampaignFree(room-1)){
                FreePlan.Make(room).Install(c,tank,faces,pad);
                return;
            }
            var bases=new List<TankChamber.Car>();
            var cues=new List<TankChamber.Cue>();
            var marks=new List<TankChamber.Mark>();
            var flows=new List<TankChamber.Flow>();
            int Step()=>marks.Count;
            var lab=Blueprint(room);
            int w=lab.Width;
            int Deck(int x,int y,int width,string hint=null,bool moving=false,bool air=false,int depth=42){
                var t=new GameObject(moving?"Piston":"Pier").transform;
                t.SetParent(c.transform,false);
                t.localPosition=new Vector3((x-w/2),y-300-depth*.5f,0)*.001f;
                var box=t.gameObject.AddComponent<BoxCollider>();
                box.size=new Vector3(width,depth,198)*.001f;
                int car=-1; Rigidbody frame=null;
                if(moving){
                    car=bases.Count;
                    frame=t.gameObject.AddComponent<Rigidbody>();
                    frame.useGravity=false;frame.isKinematic=true;
                    bases.Add(new TankChamber.Car{Body=frame,Start=t.localPosition,Width=box.size.x,Depth=box.size.y});
                }
                foreach(var n in new[]{Vector3.up,Vector3.down,Vector3.left,Vector3.right,Vector3.forward,Vector3.back}){
                    var face=new GameObject("Deck face").transform;face.SetParent(t,false);
                    face.localPosition=.5f*Vector3.Scale(box.size,n);
                    face.localRotation=Quaternion.LookRotation(n,Mathf.Abs(n.y)>.5f?Vector3.forward:Vector3.up);
                    var patch=face.gameObject.AddComponent<VenomSurfacePatch>();
                    var size=face.InverseTransformDirection(t.TransformDirection(box.size));
                    patch.Size=new Vector2(Mathf.Abs(size.x),Mathf.Abs(size.y));
                    patch.Shape=box;patch.MotionFrame=frame;
                    patch.Slippery=!moving && n!=Vector3.up;
                    faces.Add(patch);
                }
                if(hint!=null){pad(x-w/2,y-300,Vector2.up,width-12);marks.Add(new TankChamber.Mark{Hint=hint,Car=car,Air=air});}
                return car;
            }
            void Move(int car,int dx,int dy,float duration=.88f,int after=-1,bool swing=false){
                cues.Add(new TankChamber.Cue{After=after<0?Step():after,Index=car,Delta=new Vector2(dx,dy)*.001f,Duration=duration,Swing=swing?-1:0});
            }
            void Flow(int x,int y,int dx,int dy,float vx,float vy,int after=-1,bool against=false){
                flows.Add(new TankChamber.Flow{
                    Centre=new Vector2((x-w/2),y-300)*.001f,Half=new Vector2(dx,dy)*.0005f,
                    Acceleration=new Vector2(vx,vy),After=after<0?Step():after,Against=against});
            }
            void Tide(int after,int ceiling,float seconds){
                tank.RiseAfter=after;
                tank.HighWater=(ceiling-300)*.001f;
                tank.RiseSeconds=seconds;
            }
            {
                InstallFoundry(lab,c,tank,marks,Deck,Move);
                // Locate the submerged crossing from its departure key.
                // C29 returns west. C30's print route passes clear above it.
                void Backwash(string key,float strength){
                    int k=lab.Stops.FindIndex(s=>s.Key==key);
                    var from=lab.Stops[k];var to=lab.Stops[k+1];
                    Flow((from.X+to.X)/2,167,300,334,Mathf.Sign(from.X-to.X)*strength,0,k+1,true);
                }
                switch(room){
                    case 23:Tide(11,577,21);Backwash("61",1.72f);break;
                    case 29:Tide(8,620,18);Backwash("31",1.90f);break;
                    case 30:Tide(9,890,14);Backwash("e1",2.12f);break;
                    case 36:Tide(5,646,19);Backwash("M07",1.78f);break;
                    case 37:Tide(5,687,14);Backwash("M09",2.18f);break;
                    case 39:Tide(5,725,13);Backwash("M10",2.24f);break;
                    case 40:Tide(5,765,11);Backwash("M09",2.32f);break;
                }
            }
            tank.Flows=flows.ToArray();
            tank.Cars=bases.ToArray();tank.Cues=cues.ToArray();tank.Marks=marks.ToArray();
        }
    }
}
