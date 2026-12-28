using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using GravityBox.Venom;
using static AlienPet.Abyss.FreeKind;

namespace AlienPet.Abyss
{
    // A drawing of a room, not a list of required jumps. Millimetres
    // from the bottom left. Only the seals (first N pads) open the door.
    [Serializable]
    sealed partial class FreePlan
    {
        public int Number,Width,Height,Water,Locks;
        public float Window;
        public Vector2 Start,Exit,Normal;
        public List<FreeUnit> Units=new();
        [Serializable] public struct Socket{public int x,y,width; public Vector2 normal;}
        public List<Socket> Pads=new();
        public List<TankChamber.Flow> Flows=new();
        public Vector2[] Stars,Bugs={},Fishes={},Pills={};
        public int Power=-1,Shield=-1,Air=-1,Beacon=-1;
        public int[] Lasers={},Bubbles={};

        Vector2 V(float x,float y)=>new((x-Width/2)*.001f,(y-300)*.001f);
        void Room(int w,int h,int sx,int sy,int ex,int ey,int water=0,int view=1070){
            Width=w;Height=h;Window=view*.00082f;
            Start=V(sx,sy+45);Exit=V(ex,ey);Water=water;
            Normal=ey==h?Vector2.up:ey==0?Vector2.down:ex==0?Vector2.left:Vector2.right;
        }
        void Unit(FreeKind k,int x,int y,int w,int h,float angle=0,float period=0,float phase=0,float ax=0,float ay=0)
            =>Units.Add(new FreeUnit{Kind=k,Centre=V(x,y),Size=new Vector2(w,h)*.001f,
                Angle=angle,Period=period,Phase=phase,Force=new Vector2(ax,ay)});
        void Deck(int x,int y,int w,FreeKind k=Glass)=>Unit(k,x,y-21,w,42);
        void Jet(int x,int y,int w,int h,float ax,float ay,float period=0)
            =>Unit(Wind,x,y,w,h,0,period,0,ax,ay);
        void Current(int x,int y,int w,int h,float ax,float ay)
            =>Flows.Add(new TankChamber.Flow{Centre=V(x,y),Half=new Vector2(w,h)*.0005f,Acceleration=new Vector2(ax,ay),Against=ax<0});
        int Pad(int x,int y,int width=156,Vector2 n=default){
            Pads.Add(new Socket{x=x,y=y,width=width,normal=n==default?Vector2.up:n});
            return Pads.Count-1;
        }
        void Seal(int x,int y,int width,Vector2 n=default){
            if(Locks!=Pads.Count)throw new InvalidOperationException("All seals must precede supply pads");
            Pad(x,y,width,n);Locks++;
        }
        void Gems(int a,int b,int c,int d,int e,int f)=>Stars=new[]{V(a,b),V(c,d),V(e,f)};

        internal static FreePlan Make(int number){
            var plan=new FreePlan{Number=number};
            if(number<=20)plan.Draw(number);
            else if(number<=30)plan.DrawStorm(number);
            else if(number<=40)plan.DrawFlux(number);
            else plan.DrawTempo(number);
            if(number>=30)plan.Expedition();
            return plan;
        }
        void Draw(int room){
            switch(room){
                case 11: // A slit along the floor, or vault over both fins and drop back.
                    Room(1640,1010,135,0,0,676);
                    Unit(Slick,394,269,60,446);
                    Unit(Slick,826,209,68,332);
                    Jet(611,93,448,182,14,2);
                    Deck(1350,325,308);
                    Deck(600,638,260);
                    Seal(1640,166,216,Vector2.left);
                    Power=Pad(286,0,115);Beacon=Pad(1330,325);
                    Gems(604,52,1190,153,638,711);
                    break;
                case 12: // The east stack blows past an overhang. Catch it on the ascent or on the return.
                    Room(1450,1510,1300,0,0,922,view:1030);
                    Deck(472,383,396);Deck(710,831,266);
                    Unit(Slick,989,260,54,520);
                    Jet(1176,566,292,986,-2.2f,18);
                    Jet(771,1115,710,238,-11,3);
                    Seal(0,396,220,Vector2.right);Seal(723,831,197);
                    Beacon=Pad(480,383);Shield=Pad(1142,0,130);
                    Lasers=new[]{Pad(329,0)};
                    Gems(1166,736,334,1162,876,380);
                    break;
                case 13: // Two faces at different heights. Use the ceiling of the lower cave as a launch pad.
                    Room(1750,1080,846,0,344,1080);
                    Deck(515,454,594,Belly);
                    Deck(1360,676,510,Belly);
                    Deck(1488,245,312);
                    Unit(Slick,990,179,54,358);
                    Seal(508,412,210,Vector2.down);Seal(1344,634,182,Vector2.down);
                    Beacon=Pad(689,454);Power=Pad(106,0);
                    Gems(319,180,1466,553,1032,802);
                    break;
                case 14: // Bank a shot into a rising V. The slot is open at both ends.
                    Room(1760,1350,155,0,1760,982);
                    Unit(Bounce,855,298,54,510,-12);
                    Unit(Bounce,518,629,54,494,4);
                    Jet(686,520,282,780,0,13);
                    Deck(1304,714,324);
                    Deck(1473,337,212);
                    Deck(295,934,320);
                    Seal(271,934,214);Seal(1760,529,208,Vector2.left);
                    Power=Pad(333,0);Beacon=Pad(1297,714);
                    Gems(645,632,1164,211,1001,1056);
                    break;
                case 15: // Smash the partition, or climb across its top on the way back.
                    Room(1800,1200,145,0,0,831);
                    Unit(Brittle,562,187,38,374);
                    Unit(Glass,562,557,58,366);
                    Deck(1038,409,366,Belly);
                    Unit(Slick,1320,210,54,328);
                    Jet(1516,440,242,704,0,17);
                    Deck(884,858,290);
                    Seal(1800,189,177,Vector2.left);Seal(1038,367,194,Vector2.down);
                    Power=Pad(303,0);Beacon=Pad(884,858);
                    Gems(465,925,1340,60,1573,854);
                    break;
                case 16: // A flooded low duct and a dry arch. A third way out uses the updraft.
                    Room(1630,1110,144,316,1630,695,245);
                    Deck(170,316,340);Deck(1126,361,356);
                    Unit(Slick,615,283,82,442);
                    Current(717,116,496,225,7,0);
                    Jet(821,601,243,565,3,16);
                    Seal(871,0,215);Seal(0,769,204,Vector2.right);
                    Air=Pad(275,316,105);Beacon=Pad(1126,361);
                    Gems(608,38,815,766,1470,160);
                    break;
                case 17: // Opposing currents. Take the roof of the grotto or the surface channel.
                    Room(1840,1210,1680,421,0,665,310);
                    Deck(1680,421,320);Deck(1010,551,490,Belly);
                    Deck(377,773,333);Unit(Slick,582,238,66,362);
                    Current(1215,153,685,306,6,1);
                    Current(486,94,540,188,-4,1);
                    Seal(1027,509,183,Vector2.down);Seal(226,0,188);
                    Air=Pad(1574,421,100);Shield=Pad(1780,421,98);Beacon=Pad(380,773);Power=Pad(1082,551);
                    Fishes=new[]{V(1473,100)};
                    Gems(835,208,354,372,1360,829);
                    break;
                case 18: // Two shutters share an overlap window. Use a jet to clear both in one throw.
                    Room(1970,1150,145,0,1970,771,view:1180);
                    Unit(Gate,622,162,46,324,0,2.5f);
                    Unit(Glass,622,488,46,328);
                    Unit(Gate,1150,162,46,324,0,2.5f,-.19f);
                    Unit(Glass,1150,488,46,328);
                    Jet(898,126,857,252,12,5);
                    Deck(1657,351,288);
                    Deck(832,879,252);
                    Seal(1970,150,181,Vector2.left);Seal(832,879,178);
                    Power=Pad(295,0);Shield=Pad(462,0,131);Beacon=Pad(1657,351);
                    Lasers=new[]{Pad(890,0,274)};
                    Gems(904,161,366,798,1406,646);
                    break;
                case 19: // Narrow flippers and an optional short bank across a breakable screen.
                    Room(1870,1490,175,0,1080,1490,view:1060);
                    Unit(Bounce,771,311,52,546,-8);
                    Unit(Bounce,437,628,52,554,1);
                    Unit(Bounce,828,936,52,540,5);
                    Jet(620,684,264,1130,0,15);
                    Deck(219,1046,296,Belly);Deck(1207,524,323);
                    Unit(Brittle,1376,226,38,452);
                    Unit(Glass,1376,611,58,318);
                    Deck(1600,963,336,Belly);
                    Seal(224,1004,193,Vector2.down);Seal(1870,373,212,Vector2.left);
                    Seal(1574,963,167);
                    Power=Pad(341,0,124);Beacon=Pad(1193,524);Shield=Pad(1037,0);
                    Bugs=new[]{V(1665,42)};Pills=new[]{V(1489,648)};
                    Gems(657,927,1323,218,266,1372);
                    break;
                case 20: // Tide below, two-way shutter, launch chimney and three different contact normals.
                    Room(2130,1490,160,375,0,1185,276,1210);
                    Deck(176,375,352);Deck(990,644,424,Belly);Deck(1755,1137,394);
                    Unit(Brittle,593,181,42,362);Unit(Glass,593,502,68,280);
                    Unit(Gate,1350,230,58,460,0,2.7f);Unit(Slick,1350,638,58,356);
                    Current(964,129,680,258,4.8f,1.25f);
                    Unit(Bounce,1720,436,52,431,-10);
                    Jet(1922,646,288,660,-1,19);
                    Jet(1070,1083,735,219,-10,4,2.7f);
                    Deck(424,943,278);
                    Seal(317,0,160);Seal(976,602,203,Vector2.down);Seal(2130,1037,191,Vector2.left);
                    Air=Pad(92,375,132);Power=Pad(260,375,128);
                    Beacon=Pad(1746,1137);Shield=Pad(1010,644);
                    Lasers=new[]{Pad(417,943)};
                    Fishes=new[]{V(1550,122)};
                    Gems(576,788,1157,124,1977,779);
                    break;
                default:throw new ArgumentOutOfRangeException(nameof(room));
            }
        }

        // Closed solids behind the one-sided pane triangles. A narrow
        // miss at the rim or a terminal-velocity fall must not punch
        // through glass. The bore and its real circular collision lip
        // remain entirely clear. Patches on the visible plane own grip.
        void Backing(Transform root,float radius){
            void Face(Vector2 p,Vector2 n,float half){
                Vector2 tangent=new(-n.y,n.x);
                void Fill(float lo,float hi){
                    if(hi<=lo)return;
                    var tr=new GameObject("Pane backing").transform;
                    tr.SetParent(root,false);
                    tr.localPosition=p+tangent*((hi+lo)*.5f)+n*.064f;
                    var box=tr.gameObject.AddComponent<BoxCollider>();
                    box.contactOffset=.0005f;
                    box.size=n.x==0?new Vector3(hi-lo,.1f,.22f):new Vector3(.1f,hi-lo,.22f);
                }
                if(n!=Normal){Fill(-half,half);return;}
                float centre=Vector2.Dot(Exit-p,tangent);
                Fill(-half,centre-radius-.002f);
                Fill(centre+radius+.002f,half);
            }
            Face(V(0,Height/2),Vector2.left,Height*.0005f);
            Face(V(Width,Height/2),Vector2.right,Height*.0005f);
            Face(V(Width/2,0),Vector2.down,Width*.0005f);
            Face(V(Width/2,Height),Vector2.up,Width*.0005f);
        }

        // Mirror the spawn lattice in CohesiveOrganism.Initialize against
        // the drawing before a single particle can be pushed through a shelf.
        public void CheckSpawn(VenomLevelController owner, Transform chamber){
            var profile=owner.MatterProfile;
            int count=0;
            float margin=float.PositiveInfinity;
            for(int y=0;y<4;y++)for(int z=0;z<4;z++)for(int x=0;x<4;x++){
                var grid=new Vector3(x-1.5f,y-1.5f,z-1.5f);
                if(grid.sqrMagnitude>2.75f)continue;
                count++;
                Vector2 p=chamber.InverseTransformPoint(owner.Spawn.TransformPoint(grid*profile.Spacing));
                var lo=p-V(0,0);var hi=V(Width,Height)-p;
                float nearest=Mathf.Min(lo.x,lo.y,hi.x,hi.y);
                foreach(var u in Units){
                    if(u.Kind is Wind or Pole or Vortex or Rail or Gel or Sweep)continue;
                    Vector2 q=Quaternion.Euler(0,0,-u.Angle)*(p-u.Centre);
                    float d;
                    if(u.Kind is Pin or Rotor or Shuttle or Orbit){
                        // Include the complete sweep, even before the first physics tick.
                        d=new Vector2(Mathf.Max(0,Mathf.Abs(q.x)-Mathf.Abs(u.Travel.x)),
                            Mathf.Max(0,Mathf.Abs(q.y)-Mathf.Abs(u.Travel.y))).magnitude-.5f*u.Size.x;
                    }
                    else d=new Vector2(Mathf.Max(0,Mathf.Abs(q.x)-.5f*u.Size.x),
                                       Mathf.Max(0,Mathf.Abs(q.y)-.5f*u.Size.y)).magnitude;
                    nearest=Mathf.Min(nearest,d);
                }
                margin=Mathf.Min(margin,nearest-profile.ParticleRadius);
            }
            if(count!=CohesiveOrganism.ParticleCount || margin<=0)
                throw new InvalidOperationException($"C{Number}: {count} spawn nodes, clearance {margin*1000:F2} mm");
            Debug.Log($"PET_CLEARANCE C{Number} nodes={count} mm={margin*1000:F2}");
        }

        public void Install(GlassCircuit c,TankChamber t,List<VenomSurfacePatch> faces,Action<int,int,Vector2,int> pad){
            if(Number>=41)CheckTempoTracks(c.Height);
            Backing(c.transform,(c.Height-.012f)*.5f);
            var f=c.Free=c.gameObject.AddComponent<FreeGlass>();
            f.Required=Locks;f.Units=Units.ToArray();
            f.BeaconPad=Beacon;f.PowerPad=Power;f.ShieldPad=Shield;f.OxygenPad=Air;f.LaserPads=Lasers;
            f.Stars=Stars;f.Fishes=Fishes;f.Bugs=Bugs;f.Pills=Pills;
            t.Water=Water>0?(Water-300)*.001f:-1;
            t.OutletY=(int)Normal.y;
            if(t.Roof || t.FloorExit){
                c.Leaf.center=(Vector3)(c.Door+Normal*.011f);
                c.Leaf.size=new Vector3(c.Height,.024f,.14f);
            }
            t.Flows=Flows.ToArray();t.Cars=Array.Empty<TankChamber.Car>();t.Cues=Array.Empty<TankChamber.Cue>();
            t.Marks=new TankChamber.Mark[Pads.Count];
            for(int i=0;i<Pads.Count;i++){
                var p=Pads[i];
                pad(p.x-Width/2,p.y-300,p.normal,p.width);
                t.Marks[i].Car=-1;
            }
            foreach(int i in Bubbles)t.Marks[i].Air=true;
            Debug.Log("FREE_PLAN "+JsonUtility.ToJson(this));
            PhysicsMaterial slip=null;
            foreach(var u in Units){
                if(u.Kind is Wind or Pole or Vortex or Rail or Gel or Sweep)continue;
                var tr=new GameObject(u.Kind.ToString()).transform;
                tr.SetParent(c.transform,false);
                tr.localPosition=u.Centre;
                tr.localRotation=Quaternion.Euler(0,0,u.Angle);
                bool smooth=u.Kind is Slick or Bounce or Pin or Belt or Spring or Rotor or Shuttle or Orbit;
                if(smooth && !slip){
                    slip=new PhysicsMaterial("Polished glass"){staticFriction=0,dynamicFriction=0,frictionCombine=PhysicsMaterialCombine.Minimum};
                    AssetDatabase.CreateAsset(slip,$"Assets/Playable/C{Number}Slip.asset");
                }
                if(u.Kind is Pin or Rotor or Shuttle or Orbit){
                    var drum=u.Drum=tr.gameObject.AddComponent<CapsuleCollider>();
                    drum.direction=2;
                    drum.radius=u.Size.x*.5f;
                    drum.height=.198f+u.Size.x;
                    drum.sharedMaterial=slip;
                    drum.contactOffset=.0005f;
                    continue;
                }
                var box=u.Box=tr.gameObject.AddComponent<BoxCollider>();
                box.size=new Vector3(u.Size.x,u.Size.y,.198f);
                if(u.Kind is Brittle or Gate)continue;
                if(smooth)box.sharedMaterial=slip;
                foreach(var n in new[]{Vector3.up,Vector3.down,Vector3.left,Vector3.right,Vector3.forward,Vector3.back}){
                    var face=new GameObject("Face").transform;
                    face.SetParent(tr,false);
                    face.localPosition=.5f*Vector3.Scale(box.size,n);
                    face.localRotation=Quaternion.LookRotation(n,Mathf.Abs(n.y)>.5f?Vector3.forward:Vector3.up);
                    var patch=face.gameObject.AddComponent<VenomSurfacePatch>();
                    var size=face.InverseTransformDirection(tr.TransformDirection(box.size));
                    patch.Size=new Vector2(Mathf.Abs(size.x),Mathf.Abs(size.y));
                    patch.Shape=box;patch.Slippery=smooth;
                    faces.Add(patch);
                }
            }
        }
    }
}
