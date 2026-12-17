using GravityBox.Venom;
using UnityEngine;
using static UnityEngine.Mathf;

namespace AlienPet.Abyss
{
    internal sealed partial class HabitatMesh
    {
        // GlassHouse.shader only. Build in the room frame, in millimetres.
        // All marks are a single static mesh. Never infer the active surface
        // from a level index or a translated object name.
        const int SlipPanel=5, SpringPanel=6, WallFilm=7, Airway=8, Turbine=9;
        const int Violet=0x9288ee, Lime=0x95ec64;
        public void Fixtures(VenomCampaign game,COgheSlimeBounce[] springs,COgheSlimeFan fan,Vector3 port)
        {
            var frame=game.Root;
            Vector3 Local(Vector3 p)=>1000f*frame.InverseTransformPoint(p);
            foreach(var face in game.Surfaces){
                var n=frame.InverseTransformDirection(face.Normal);
                if(face.ExteriorGlass || face.SlipRegions?.Length>0){
                    if(face.SlipRegions!=null)foreach(var rect in face.SlipRegions){
                        var a=Local(face.transform.TransformPoint(rect.min));
                        var b=Local(face.transform.TransformPoint(rect.max));
                        var centre=.5f*(a+b);
                        if(Abs(n.x)>.99f){
                            // The wall is edge-on. Lay down a narrow print on
                            // the rear glass with ends aligned to the grip gaps.
                            float lo=Min(a.y,b.y), hi=Max(a.y,b.y);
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
                if(n.z>-.99f)continue;
                var p=Local(face.transform.position);
                var size=1000*face.Size;
                int spring=-1;
                for(int j=0;j<springs.Length;j++)
                    if(System.Array.IndexOf(springs[j].Shapes,face.Shape)>=0)spring=j;
                bool dry=false;
                float top=p.y+.5f*size.y;
                foreach(var cap in game.Surfaces){
                    if(cap.ExteriorGlass || cap.Slippery || frame.InverseTransformDirection(cap.Normal).y<.99f)continue;
                    var q=Local(cap.transform.position);
                    if(Abs(q.y-top)<.1f && Abs(q.x-p.x)<.1f){dry=true;break;}
                }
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
            int k=positions.Count;
            const int steps=40;
            Add(hub,Vector3.back,0xffffff,Turbine,0);
            for(int i=0;i<=steps;i++){
                float a=i*(2*PI/steps);
                Vector3 v=new(Cos(a),Sin(a),0);
                Add(hub+v*55,Vector3.back,0xffffff,Turbine,0,v.x,v.y);
                if(i==0)continue;
                indices.Add(k);indices.Add(k+i);indices.Add(k+i+1);
            }
        }
    }
}
