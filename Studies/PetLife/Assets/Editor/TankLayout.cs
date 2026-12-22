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
    static class TankLayout
    {
        // Coordinates in the authoring tables are millimetres from the
        // lower left corner. Keep the original floor at world-local y=-300.
        static readonly int[] Width={3600,3650,3950,4110,4010,4360,4500,4720,5010,5300};
        static readonly int[] Height={2000,2160,2090,2330,2460,2220,2390,2450,2440,2720};
        // C12 and C19 launch above the wall grip. C14 returns below it.
        // Expand uses this centre for the actual wall bore, mesh and shutter.
        static readonly int[] OutY={1290,1540,1560,1430,1870,1600,1760,1820,2300,2720};
        // Reflect the complete layout, never the physics transform. The
        // homeward routes start on the east bank and finish at the west.
        static int Facing(int room)=>room is 12 or 14 or 16 or 18?-1:1;
        static Vector2 Exit(int room)=>new(Facing(room)*Width[room-11]/2-(room==20?310:0),OutY[room-11]-300);

        public static void Expand(VenomCampaign game,int room){
            var owner=game.GetComponent<VenomLevelController>();
            var root=owner.Rotation.transform;
            var s=game.GetComponentInChildren<COgheSlimeControl>(true);
            float half=.0005f*Width[room-11],height=.001f*Height[room-11];
            // S1 is a fixed overview. Use the same physical camera window as
            // the long Slime rooms. GlassFollow owns tracking and aim lock.
            s.Follow=true;
            s.RoomMax.y=height-.3f;
            s.RoomMin.x=-half;s.RoomMax.x=half;
            var outlet=(Vector3)Exit(room)*.001f;
            owner.Outlet.position=root.TransformPoint(outlet);
            owner.Outlet.rotation=root.rotation*Quaternion.LookRotation(room==20?Vector3.up:Vector3.right*Facing(room),room==20?Vector3.left:Vector3.up);
            var spawn=new Vector3(-half+.109f,-.255f,0);
            if(room==12)spawn.x=-half+.315f;
            if(room>=16 && room!=18)spawn.y=room==20?.265f:.145f;
            spawn.x*=Facing(room);
            owner.Spawn.position=root.TransformPoint(spawn);
            int index=0;
            foreach(var p in game.Surfaces){
                var n=root.InverseTransformDirection(p.Normal);
                var centre=root.InverseTransformPoint(p.transform.position);
                if(Mathf.Abs(n.x)>.9f)centre.x=-Mathf.Sign(n.x)*half;
                else p.Size.x=half*2;
                if(Mathf.Abs(n.y)>.9f)centre.y=n.y>0?-.3f:height-.3f;
                else {p.Size.y=height;centre.y=height*.5f-.3f;}
                p.transform.position=root.TransformPoint(centre);
                p.Hole=room==20?n.y<-.9f:n.x*Facing(room)<-.9f;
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
            var bases=new List<TankChamber.Car>();
            var cues=new List<TankChamber.Cue>();
            var marks=new List<TankChamber.Mark>();
            var flows=new List<TankChamber.Flow>();
            int Step()=>marks.Count;
            int w=Width[room-11],h=Height[room-11],faceX=Facing(room);
            Vector2 up=Vector2.up,left=Vector2.left,right=Vector2.right;
            void Mark(int x,int y,Vector2 normal,int width,string hint,bool amber=false,int car=-1,bool air=false){
                normal.x*=faceX;
                pad((x-w/2)*faceX,y-300,normal,width);
                marks.Add(new TankChamber.Mark{Hint=hint,Amber=amber,Car=car,Air=air});
            }
            int Deck(int x,int y,int width,string hint=null,bool moving=false,bool air=false,int depth=42){
                var t=new GameObject(moving?"Piston":"Pier").transform;
                t.SetParent(c.transform,false);
                t.localPosition=new Vector3((x-w/2)*faceX,y-300-depth*.5f,0)*.001f;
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
                if(hint!=null)Mark(x,y,up,width-12,hint,false,car,air);
                return car;
            }
            void Move(int car,int dx,int dy,float duration=.88f,int after=-1,bool swing=false){
                cues.Add(new TankChamber.Cue{After=after<0?Step():after,Index=car,Delta=new Vector2(dx*faceX,dy)*.001f,Duration=duration,Swing=swing?-faceX:0});
            }
            // Raised catches face up. A grippy landing before a blind drop
            // lets the player plan the return even after the lift has moved.
            void Pad(int x,int y,string hint="Jump to the next ledge",int width=202)
                =>Deck(x,y,width,hint);
            void Floor(int x,string hint,int width=247)=>Mark(x,0,up,width,hint);
            void Strip(int y,bool east=false,int size=230)
                =>Mark(east?w:0,y,east?left:right,size,"Jump before the bars fade",true);
            void Lift(int x,int y,int dy,int width=202,string hint="Ride the lift",bool air=false)
                =>Move(Deck(x,y,width,hint,true,air),0,dy,Mathf.Max(.78f,Mathf.Abs(dy)/365f));
            int Ferry(int x,int y,int dx,string hint="Board the shuttle",int width=208,bool air=false){
                int car=Deck(x,y,width,hint,true,air);
                Move(car,dx,0,Mathf.Max(.83f,Mathf.Abs(dx)/396f));
                return car;
            }
            // Return to a previous lane and build height on its opposite bank.
            void Air(int x,int y,string hint="Catch your breath")
                =>Deck(x,y,202,hint,false,true);
            void Flow(int x,int y,int dx,int dy,float vx,float vy){
                flows.Add(new TankChamber.Flow{
                    Centre=new Vector2((x-w/2)*faceX,y-300)*.001f,Half=new Vector2(dx,dy)*.0005f,
                    Acceleration=new Vector2(vx*faceX,vy),After=Step()});
            }
            void Baffle(int x,int bottom)=>Deck(x,h,64,depth:h-bottom);
            switch(room){
                case 11:
                    // Read the amber clock twice, then dive from the high
                    // switch and climb the return side of the long ravine.
                    Strip(307); Pad(423,432,"Land on the rest ledge"); Strip(710);
                    Pad(449,898); Pad(862,660,"Drop between the shelves");
                    Floor(1212,"Press the floor catch");
                    Pad(1554,246); Pad(1854,500);
                    Pad(1498,730,"Double back"); Pad(1850,980);
                    Pad(2260,1210); Pad(2635,952,"Drop to the low switch");
                    Pad(3033,672); Strip(875,true); Pad(3156,1140,"Leap to the exit");
                    break;
                case 12:
                    // The call plate brings a pair of grips down the far wall.
                    Floor(123,"Lower the grip strip",217);
                    int strip=Deck(21,954,42,null,true,false,220);
                    Move(strip,0,-480);
                    Mark(42,844,right,205,"Spring to the moving grip",true,strip);
                    Pad(455,536); Strip(793); Pad(397,1036);
                    Pad(820,788); Pad(1202,408,"Take the lower branch");
                    Floor(1599,"Cross the low bay"); Pad(1980,220); Pad(2375,481);
                    Pad(2000,717,"Switch sides"); Pad(2404,967);
                    Pad(2795,733); Pad(3178,998); Strip(1286,true);
                    Pad(3180,1336,"Return to the high switch");
                    break;
                case 13:
                    // Two linked counterweights. Their displacement follows
                    // the actual car poses, also after restarting the room.
                    int weight=Deck(401,208,221,"Sink the counterweight",true);
                    Move(weight,0,-110);
                    int lift=Deck(779,128,216,"Board the raised lift",true);
                    Move(lift,0,202,after:1);
                    Pad(410,604); Strip(866); Pad(409,1090);
                    Pad(823,875); Pad(1196,505); Floor(1600,"Call the next lift");
                    Lift(1966,204,370); Pad(2370,800);
                    Pad(2744,512,"Descend to the lower arm"); Pad(3112,268);
                    Lift(3475,483,261); Strip(945,true);
                    Pad(3499,1130); Pad(3129,1370); Pad(3500,1607,"Cross the last gap");
                    break;
                case 14:
                    Floor(452,"Call the first car");
                    int a=Deck(815,189,210,null,true);
                    Move(a,-109,0);
                    Strip(322); Mark(815,189,up,198,"Ride under the divider",false,a);
                    Move(a,581,0,1.42f); Baffle(997,489);
                    Lift(1644,406,261,218,"Change cars");
                    Pad(1274,889,"Climb the service side"); Pad(1640,1132);
                    Pad(2041,868); Pad(2401,498); Floor(2786,"Power the swing arm");
                    // The gondola remains level through a half-turn. A
                    // straight translation would strike the solid divider.
                    Deck(3220,256,90,depth:256);
                    int arm=Deck(3020,228,190,"Board the swing arm",true);
                    Move(arm,420,98,2.15f,swing:true);
                    Pad(3720,592,"Jump from the far side");
                    Strip(879,true,270); Pad(3670,1042);
                    Pad(3299,1286); Pad(2914,1530); Pad(3276,1770);
                    Strip(1690,true); Pad(3653,1540,"Drop down on the exit side");
                    break;
                case 15:
                    int ballast=Deck(420,181,214,"Sink the ballast",true);
                    Move(ballast,0,-115);
                    int car=Deck(800,210,212,"Ride to the switch",true);
                    Move(car,377,0,1.02f);
                    Pad(790,505,"Reverse the rail");Move(car,-794,0,1.67f);
                    Mark(800,210,up,198,"Reboard the same car",false,car);
                    Move(car,921,0,2.06f);
                    Lift(1668,446,416); Pad(1274,1096);
                    Pad(1689,1360); Pad(2083,1047);
                    Pad(2469,686); Pad(2832,352);
                    Ferry(3176,155,387,"Change to the lower shuttle");
                    Strip(436,true); Pad(3612,694); Pad(3232,946);
                    Pad(2845,1193); Pad(2467,1458,"Switch back to the east");
                    Ferry(2837,1654,678); Strip(1610,true,234);
                    Pad(3590,1915,"Climb back up");
                    break;
                case 16:
                    // Enter from the dry dock, then work below the lip.
                    tank.Water=.042f;
                    Deck(109,400,218);
                    Floor(459,"Dive to open the air jet");
                    Flow(695,155,320,311,.55f,2.15f);
                    Lift(878,156,280,206,"Breathe on the bubble lift",true);
                    Pad(1231,634,"Aim down into the pool"); Floor(1605,"Open the lower lock");
                    Air(1989,142); Air(2369,222,"Rest before resurfacing");
                    Lift(2745,418,245); Pad(2365,898);
                    Pad(2744,1131); Ferry(3075,1349,442);
                    Pad(3877,1123); Strip(975,true,254);
                    Pad(3733,595, width:165); Pad(3513,398,"Take the diving board");
                    Floor(3163,"Dive for the second valve");
                    Air(3547,140); Lift(4028,228,686,202,"Ride the bubble column",true);
                    Strip(1242,true); Pad(3914,1437); Pad(3510,1635);
                    break;
                case 17:
                    tank.Water=.095f;
                    Deck(109,400,218);
                    Floor(435,"Dive under the glass lip"); Baffle(632,260);
                    Air(813,121);
                    Flow(1048,150,330,300,-1.15f,.15f);
                    Floor(1173,"Push against the current");
                    Flow(1386,192,320,385,1.15f,2.02f);
                    Air(1550,186,"Reach the rising bubbles");
                    Pad(1884,413,"Break the surface"); Lift(2247,588,352);
                    Pad(1868,1192); Pad(2240,1441);
                    Pad(2626,1132); Pad(2997,787); Pad(3360,483);
                    Floor(3713,"Dive beside the platform");
                    Air(4073,171); Mark(w,280,left,202,"Climb the submerged wall");
                    Pad(4093,515); Strip(778,true);
                    Pad(4087,1016); Pad(3716,1262);
                    Pad(3345,1502); Ferry(3692,1730,359); Pad(4291,1514);
                    break;
                case 18:
                    tank.Water=.074f;
                    int floatCar=Deck(473,136,206,"Free the anchored float",true,true);
                    Move(floatCar,0,351,1.09f);
                    Deck(880,359,192,"Call the float across",false,true);Move(floatCar,812,0,1.78f);
                    Mark(473,136,up,193,"Catch the return trip",false,floatCar,true);Move(floatCar,-821,0,1.76f);
                    Strip(703);
                    Mark(473,136,up,193,"Recall the float",false,floatCar,true);Move(floatCar,1132,0,2.48f);
                    Floor(1937,"Dive to release the next float");
                    Flow(2130,194,330,360,1.25f,.7f);
                    Air(2326,116); Baffle(2564,285);
                    Floor(2741,"Cross under the glass lip");
                    Lift(3092,185,358,202,"Ride up through the water",true);
                    Pad(3464,742); Pad(3841,487); Air(4232,225);
                    Mark(w,307,left,231,"Launch off the submerged wall");
                    Pad(4345,518); Strip(758,true); Pad(4350,992);
                    Pad(3954,1244); Pad(3574,1496); Pad(3186,1740);
                    Ferry(3582,1966,420); Pad(4420,1456); Pad(4071,1693);
                    break;
                case 19:
                    tank.Water=.135f;
                    Deck(109,400,218);
                    Strip(609); Baffle(638,269);
                    Floor(460,"Open the siphon");
                    Flow(651,114,346,228,1.88f,.08f);
                    Air(869,144,"Reach the central air pocket");
                    int crate=Deck(1218,205,190,"Land on the cargo",true,false,110);
                    Move(crate,404,0);
                    Air(2026,247,"Seal the intake");
                    Floor(2393,"Drop down to the drain"); Baffle(2615,274);
                    Flow(2620,142,311,284,-1.42f,.1f);
                    Air(2805,134); Lift(3179,306,539,214,"Take the freight lift",true);
                    Pad(2829,1068); Pad(3202,1292);
                    Pad(3593,989); Pad(3972,680); Air(4326,380);
                    Floor(4680,"Unlock the last column");
                    // Keep the dive line clear until the bottom valve
                    // recalls the lift. The same car then rises again.
                    int column=Deck(4600,796,202,null,true);
                    Move(column,0,-310);
                    Mark(w,243,left,220,"Push off the deep wall");
                    Mark(4600,796,up,190,"Ride the float",false,column,true);
                    Move(column,0,250);
                    Strip(975,true); Pad(4583,1198);
                    Pad(4205,1416); Pad(3818,1647);
                    Ferry(4197,1852,351); Strip(2055,true,211); Pad(4570,2230);
                    break;
                case 20:
                    tank.Water=.129f;
                    c.Leaf.size=new Vector3(c.Height,.024f,.14f);
                    c.Leaf.center=(Vector3)c.Door+Vector3.up*.011f;
                    Deck(109,520,218);
                    Mark(458,0,up,227,"Open the bottom valve",air:true);
                    Lift(843,132,383,211,"Lock the first float",true);
                    Lift(1207,196,319,209,"Match the two floats",true);
                    Ferry(1566,560,558,"Ride across the basin",212,true);
                    Air(2502,124,"Open the second valve"); Baffle(2716,301);
                    Air(2909,122,"Cross the floodgate");
                    Flow(3118,214,332,428,-1.49f,1.05f);
                    Floor(3291,"Shut off the backwash"); Air(3631,189);
                    int cargo=Deck(3985,302,197,"Catch the submerged cargo",true,true,109);
                    Move(cargo,437,0,1.23f);
                    Air(4792,166); Mark(w,269,left,233,"Spring off the deep wall");
                    Lift(4897,474,283,211,"Surface on the lift",true);
                    Strip(1030,true); Pad(4891,1238);
                    Pad(4493,974); Pad(4097,737);
                    Lift(3724,978,342);
                    Pad(3354,1554); Pad(3723,1787);
                    int roofShuttle=Ferry(4085,1987,431,"Ride to the roof controls");
                    Strip(1778,true,243); Pad(4870,1519,"Release the flood latch");
                    // Park the empty shuttle before the tide lifts the raft.
                    // Left-of-centre riders otherwise get pinched underneath it.
                    Move(roofShuttle,-431,0,1.08f);
                    Lift(4613,1711,554,221,"Ride the tide to the roof",true);
                    Pad(4933,2415,"Burst through the hatch");
                    break;
                default:throw new ArgumentOutOfRangeException();
            }
            if(marks.Count!=room+4)throw new InvalidOperationException($"C{room} route has {marks.Count} contacts");
            tank.Flows=flows.ToArray();
            tank.Cars=bases.ToArray();tank.Cues=cues.ToArray();tank.Marks=marks.ToArray();
        }
    }
}
