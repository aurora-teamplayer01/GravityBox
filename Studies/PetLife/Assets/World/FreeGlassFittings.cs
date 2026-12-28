using UnityEngine;
using static UnityEngine.Mathf;

namespace AlienPet.Abyss
{
    internal sealed partial class HabitatMesh
    {
        // Baked into the sensor rail mesh. Each profile is drawn around its
        // own pivot, then turned just once to match the authored box.
        public void FreeFitting(FreeUnit u){
            if(u.Kind is FreeKind.Shuttle or FreeKind.Orbit or FreeKind.Sweep){
                TravelPrint(u);
                return;
            }
            if(u.Kind is FreeKind.Brittle or FreeKind.Wind or FreeKind.Vortex or FreeKind.Pole or FreeKind.Gel or FreeKind.Rail)return;
            int first=positions.Count;
            float w=u.Size.x*1000,h=u.Size.y*1000;
            bool tall=h>=w;
            switch(u.Kind){
                case FreeKind.Spring:
                    SpringFrame(w,h);
                    break;
                case FreeKind.Rotor:
                    RotorFrame(w*.5f);
                    break;
                case FreeKind.Pin:
                    PinHead(w*.5f);
                    break;
                case FreeKind.Belt:
                    DriveBelt(w,h);
                    break;
                case FreeKind.Slick:
                    Housing(default,w,h,70,Violet,5,SlipPanel,tall?1:-1);
                    break;
                case FreeKind.Bounce:
                    Housing(default,w,h,72,Lime,6,SpringPanel,tall?2:-2);
                    break;
                case FreeKind.Gate:
                    // The only permanent part is the drive. Its front edge sits
                    // over the retracting end, never inside the open passage.
                    Vector3 seat=tall?new(0,h*.5f,0):new(w*.5f,0,0);
                    Housing(seat,tall?w+12:16,tall?16:h+12,96,Socket,4);
                    seat.z=-49;
                    Housing(seat,tall?w+8:10,tall?10:h+8,5,0xe7faf1,3);
                    break;
                default:
                    Housing(default,w,h,74,0xcde8e8,5);
                    if(Min(w,h)>16){
                        Housing(new(0,0,-37),w-7,h-7,4,0x5b8999,3);
                        bool cups=u.Kind==FreeKind.Belly;
                        Housing(new(0,0,-39),w-11,h-11,3,cups?0x0a646b:0x386073,2);
                        if(cups){
                            // Repeated concave cups along the gripping underside.
                            int count=Max(1,FloorToInt(w/30));
                            float step=w/count;
                            for(int i=0;i<count;i++){
                                float x=(i+.5f)*step-w*.5f,y=-h*.5f+6;
                                Housing(new(x,y,-41),Min(21,step*.8f),11,5,0x5af7ca,5,Lamp);
                                Housing(new(x,y-1,-44),Min(12,step*.45f),5,3,Socket,2);
                            }
                        }else{
                            Sprite(new(0,0,-41),tall?1.3f:(w-16)*.5f,tall?(h-16)*.5f:1.3f,0x8fbac5,Lamp);
                        }
                    }
                    break;
            }
            var origin=(Vector3)u.Centre*1000;
            var turn=Quaternion.Euler(0,0,u.Angle);
            for(int i=first;i<positions.Count;i++){
                positions[i]=origin+turn*positions[i];
                normals[i]=turn*normals[i];
            }
        }

        // A single extra renderer for a blade or breakable pane so both can
        // disappear independently without rebuilding any mesh.
        public void FreePanel(FreeUnit u){
            float w=u.Size.x*1000,h=u.Size.y*1000;
            bool tall=h>=w;
            if(u.Kind is FreeKind.Shuttle or FreeKind.Orbit){
                Glider(w*.5f,u.Kind==FreeKind.Orbit);
                return;
            }
            if(u.Kind==FreeKind.Brittle){
                Housing(default,w,h,74,0x87e7ef,4);
                Housing(new(0,0,-37),w-6,h-6,4,0x327997,2);
                Housing(new(0,0,-39),w-11,h-11,3,0x71c3e5,2);
                return;
            }
            Housing(default,w,h,70,Socket,4);
            Housing(new(0,0,-35),w-5,h-5,4,0x81a3b2,3);
            int count=Max(2,RoundToInt(Max(w,h)/41));
            for(int i=1;i<count;i++){
                float t=i/(float)count-.5f;
                Sprite(new(tall?0:t*w,tall?t*h:0,-38),tall?(w-5)*.5f:1.5f,tall?1.5f:(h-5)*.5f,Socket,Solid);
            }
            Housing(new(tall?0:6-w*.5f,tall?6-h*.5f:0,-38),tall?w:11,tall?11:h,4,0xff6748,2,Lamp);
        }
    }
}
