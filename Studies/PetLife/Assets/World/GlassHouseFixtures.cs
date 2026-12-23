using GravityBox.Venom;
using UnityEngine;
using static UnityEngine.Mathf;

namespace AlienPet.Abyss
{
    internal sealed partial class HabitatMesh
    {
        // GlassHouse.shader only. Build in the room frame, in millimetres.
        // Fixed marks share one mesh. Never infer the active surface
        // from a level index or a translated object name.
        const int SlipPanel=5, SpringPanel=6, WallFilm=7, Airway=8, Turbine=9;
        const int Violet=0x9288ee, Lime=0x95ec64;
        public void Fixtures(VenomCampaign game,COgheSlimeBounce[] springs,COgheSlimeFan fan,
                             COgheSlimeDoor[] doors,Vector3 port,FreeGlass free)
        {
            var frame=game.Root;
            Vector3 Local(Vector3 p)=>1000f*frame.InverseTransformPoint(p);
            bool Moves(VenomSurfacePatch patch){
                foreach(var door in doors)
                    if(patch.transform.IsChildOf(door.Shutter.transform) ||
                       patch.transform.IsChildOf(door.Pad.Crate.Body.transform))return true;
                return false;
            }
            foreach(var face in game.Surfaces){
                // A permanent copy here would leave a ghost block or a wall
                // across the doorway after the real shutter retracts.
                if(face.MotionFrame || Moves(face))continue;
                // Free units carry their own rotated profile, including the
                // physical open/broken state. Never bake a second solid here.
                if(free && face.Shape){
                    bool printed=false;
                    foreach(var unit in free.Units)
                        if(unit.Box==face.Shape){printed=true;break;}
                    if(printed)continue;
                }
                var n=frame.InverseTransformDirection(face.Normal);
                var p=Local(face.transform.position);
                var size=1000*face.Size;
                bool edge=!face.ExteriorGlass && Abs(n.x)>.99f;
                if(edge && face.SlipRegions?.Length>0){
                    // Edge-on internal climb: ivory glass under the actual
                    // violet strips leaves each safe interval readable.
                    Housing(new(p.x-n.x*6,p.y,-39),12,size.y,4,0xe7faf1,2);
                }
                if(face.ExteriorGlass || face.SlipRegions?.Length>0){
                    if(face.SlipRegions!=null)foreach(var rect in face.SlipRegions){
                        var a=Local(face.transform.TransformPoint(rect.min));
                        var b=Local(face.transform.TransformPoint(rect.max));
                        var centre=.5f*(a+b);
                        if(Abs(n.x)>.99f){
                            // The wall is edge-on. Lay down a narrow print on
                            // the rear glass with ends aligned to the grip gaps.
                            float lo=Min(a.y,b.y), hi=Max(a.y,b.y);
                            if(edge){
                                Sprite(new(p.x-n.x*6,centre.y,-42),6,(hi-lo)*.5f,Violet,WallFilm,1);
                                continue;
                            }
                            void Print(float y0,float y1){
                                if(y1-y0>.1f)Sprite(new(centre.x+n.x*8,(y0+y1)*.5f-7,68),8,(y1-y0)*.5f,Violet,WallFilm,1);
                            }
                            if(face.Hole){
                                float r=1000*game.Owner.ApertureRadius;
                                Print(lo,Min(hi,port.y-r));Print(Max(lo,port.y+r),hi);
                            }
                            else Print(lo,hi);
                        }
                        else if(Abs(n.y)>.99f){
                            // Floor film follows the full physical span. The
                            // edge of the ceiling faces away from this lens.
                            float w=Abs(b.x-a.x);
                            if(n.y>0)Housing(centre+Vector3.up*.65f,w,1,Abs(b.z-a.z),Violet,.45f,WallFilm);
                            else Sprite(new(centre.x,centre.y-25,68),w*.5f,8,Violet,WallFilm);
                        }
                    }
                    continue;
                }
                // Every solid has six distinct collision patches. Render once
                // from its face towards the player. Only the dry horizontal
                // caps are safe rests. Preserve the full projected slit width.
                if(!edge && n.z>-.99f)continue;
                int spring=-1;
                for(int j=0;j<springs.Length;j++)
                    if(System.Array.IndexOf(springs[j].Shapes,face.Shape)>=0)spring=j;
                if(edge){
                    // A single live side on a large shelf, unlike the full
                    // elastic spine. Keep the strip inside its silhouette.
                    if(spring>=0 && springs[spring].Shapes.Length==1)
                        Housing(new(p.x-n.x*14,p.y,-40),28,size.y,9,Lime,4,SpringPanel,spring+2);
                    continue;
                }
                bool dry=false,buried=false;
                float top=p.y+.5f*size.y;
                foreach(var cap in game.Surfaces){
                    if(cap.ExteriorGlass)continue;
                    float up=frame.InverseTransformDirection(cap.Normal).y;
                    if(Abs(up)<.99f)continue;
                    var q=Local(cap.transform.position);
                    if(Abs(q.y-top)>.1f || Abs(q.x-p.x)>.1f || Moves(cap))continue;
                    if(up<0 && cap.Size.x>=face.Size.x-.0001f)buried=true;
                    if(up>0 && !cap.Slippery)dry=true;
                }
                dry&=!buried;
                float band=dry?Min(size.y*.35f,12):0;
                float width=size.x, height=size.y-band;
                bool vertical=height>width;
                // Cutaway view: the cosmetic extrusion stops short of the
                // near pane so a 35 mm squeeze remains legible in projection.
                Housing(new(p.x,p.y-band*.5f,0),width,height,74,
                    spring<0?Violet:Lime,5,spring<0?SlipPanel:SpringPanel,
                    (vertical?1:-1)*(spring+2));
                if(dry){
                    Housing(new(p.x,top-band*.5f,0),width,band,90,0xe7faf1,3,Stage);
                    Housing(new(p.x,top-band*.5f,-46),width-11,2,2,0xb4e3ef,.8f,Lamp);
                }
            }

            foreach(var door in doors)Rail(door,game.Slime.RoomMin.y*1000);
            if(!fan)return;
            foreach(var zone in fan.Zones){
                var q=zone.Centre*1000;
                var h=zone.HalfSize*1000;
                float axis=Abs(zone.Flow.x)>.5f?Sign(zone.Flow.x):2*Sign(zone.Flow.y);
                Sprite(new(q.x,q.y-8,80),h.x,h.y,0x79cfff,Airway,axis);
            }
            // Recessed propeller, aligned with the original moving hub.
            var hub=Local(fan.Blades.position);
            hub.z=72;hub.y-=7.5f;
            TurbineHub(hub,55);
        }

        void TurbineHub(Vector3 hub,float radius){
            int k=positions.Count;
            const int steps=40;
            Add(hub,Vector3.back,0xffffff,Turbine,0);
            for(int i=0;i<=steps;i++){
                float a=i*(2*PI/steps);
                Vector3 v=new(Cos(a),Sin(a),0);
                Add(hub+v*radius,Vector3.back,0xffffff,Turbine,0,v.x,v.y);
                if(i==0)continue;
                indices.Add(k);indices.Add(k+i);indices.Add(k+i+1);
            }
        }

        // Coral marks the cargo circuit. Amber stays reserved for pads
        // that COghe lands on directly.
        const int Socket=0x173444, Signal=0xff6748;
        void Rail(COgheSlimeDoor door,float floor){
            var rail=door.Pad.Crate;
            var pad=door.Pad.transform.localPosition*1000;
            var gate=door.Centre*1000;
            float span=door.HalfSize.x*2000;
            float start=rail.Start.x*1000;
            float y=pad.y-door.Pad.Lamp.transform.localScale.y*500;
            // The printed connection runs on the fascia of the supporting
            // slab (or the deeper room footplate), clear of the squeeze gap.
            float z=Abs(y-floor)<1?-108:-48;
            float mid=(pad.x+gate.x)*.5f;
            Sprite(new(mid,y-10,z),Abs(pad.x-mid),1.6f,Signal,Lamp);
            Housing(new(gate.x,y-10,z-1),17,9,3,Socket,3);
            Housing(new(gate.x,y-10,z-3),11,5,2,Signal,2,Lamp);
            Housing(new((start+pad.x)*.5f,y-4,0),Abs(pad.x-start)+110,8,130,Socket,3);
            Housing(new(pad.x,y,0),110,5,134,Signal,2,Lamp);
            Housing(new(gate.x,gate.y+door.HalfSize.y*1000-7,0),span+18,14,98,0xe7faf1,4);
        }

        public void RamBlock(COgheRailSlider rail,bool loaded){
            // The crate consists of six contact patches. Take its profile
            // from the front one, irrespective of its current rail offset.
            foreach(var face in rail.GetComponentsInChildren<VenomSurfacePatch>(true)){
                if(rail.Frame.InverseTransformDirection(face.Normal).z>-.99f)continue;
                float w=face.Size.x*1000, h=face.Size.y*1000;
                float z=face.transform.localPosition.z*1000;
                Housing(default,w,h,-2*z,Signal,9);
                Housing(new(0,0,z),w-12,h-12,4,loaded?0x134e54:0xb13929,7);
                // Replace the direction mark with a tick after the ram.
                // Only the chevrons mirror in a left-facing room.
                if(loaded){
                    Housing(new(0,-h*.5f-4,z-8),w+5,8,6,0x74ffdf,3,Lamp);
                    int first=positions.Count;
                    void V(float x,float y)=>Add(new(x,y,z-3),Vector3.back,0x74ffdf,Lamp,0);
                    V(-18,0);V(-12,6);V(-5,-1);V(11,15);V(17,9);V(-5,-13);
                    Quad(first,first+1,first+2,first+5);
                    Quad(first+2,first+3,first+4,first+5);
                }else{
                    float dir=Sign(rail.Axis.x);
                    for(int i=-1;i<=1;i+=2){
                        int first=positions.Count;
                        void V(float x,float y)=>Add(new((i*11+x)*dir,y,z-3),Vector3.back,0xffefbb,Lamp,0);
                        V(-12,-15);V(-1,-15);V(12,0);V(-1,15);V(-12,15);V(1,0);
                        Quad(first,first+1,first+2,first+5);
                        Quad(first+5,first+2,first+3,first+4);
                    }
                }
                return;
            }
        }

        public void Shutter(Vector3 size){
            Housing(default,size.x,size.y,74,Violet,5,SlipPanel,1);
            Housing(new(0,0,-38),size.x-10,size.y-4,5,Socket,3);
            int count=Max(2,RoundToInt(size.y/53));
            for(int i=0;i<count;i++){
                float y=size.y*((i+.5f)/count-.5f);
                Sprite(new(0,y,-42),(size.x-13)*.5f,2,0x98c3cf,Solid);
            }
            Housing(new(0,-size.y*.5f+7,-42),size.x,14,6,Signal,4,Lamp);
        }
    }
}
