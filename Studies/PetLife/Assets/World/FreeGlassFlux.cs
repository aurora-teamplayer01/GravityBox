using UnityEngine;
using static UnityEngine.Mathf;
using static AlienPet.Abyss.PetUI;

namespace AlienPet.Abyss
{
    internal sealed partial class HabitatMesh
    {
        void SpringFrame(float w,float h){
            // The only solid part of a spring is its authored rectangle.
            // Leave the middle recessed for the reacting strain indicator.
            bool tall=h>w;
            float shortSide=Min(w,h);
            Housing(default,w,h,66,0xd2ebe8,6);
            Housing(new(0,0,-34),w-6,h-6,6,Socket,4);
            for(int i=-1;i<=1;i+=2){
                float v=i*shortSide*.364f, strip=shortSide*.104f;
                var p=tall?new Vector3(v,0,-39):new Vector3(0,v,-39);
                Housing(p,tall?strip:w-11,tall?h-11:strip,4,0xc6ff68,2,Lamp);
            }
        }

        void RotorFrame(float r){
            Bearing(default,r,68,0x316379,Solid,32);
            Bearing(new(0,0,-34),r*.96f,5,0xffa24e,Lamp,32);
            Bearing(new(0,0,-38),r*.86f,5,0x182f45,Solid,32);
            Bearing(new(0,0,-42),r*.46f,6,0xd6ecdf);
            Bearing(new(0,0,-46),r*.33f,4,0x396375);
            Bearing(new(0,0,-49),r*.19f,4,0xffbf66,Lamp,16);
        }

        // One quad in millimetres on the rear glass. Drawing in field-local
        // UVs keeps the printed aperture aligned when the launcher tilts.
        public void FluxPrint(FreeUnit u,int index){
            int k=positions.Count;
            float z=69-index*2;
            var origin=(Vector3)u.Centre*1000+new Vector3(0,-.1f*z,z);
            var turn=Quaternion.Euler(0,0,u.Angle);
            void Vertex(float x,float y){
                var p=new Vector3(x*u.Size.x*500,y*u.Size.y*500,0);
                Add(origin+turn*p,Vector3.back,0xffffff,u.Kind==FreeKind.Rail?11:12,0,x,y);
            }
            Vertex(-1,-1);Vertex(-1,1);Vertex(1,1);Vertex(1,-1);
            Quad(k,k+1,k+2,k+3);
        }
    }

    internal sealed partial class GlassCircuitArt
    {
        static void RotorMarks(PetUI ui,FreeUnit u,Vector2 at,float r,float now,bool reduced,bool spent){
            if(r<5 || at.y<94+.85f*r || at.y>730-.85f*r)return;
            float dir=-Sign(u.Force.x);
            // Slow the drive marking to avoid wheel aliasing at 30 Hz.
            float angular=Clamp(Abs(u.Force.x)/Max(.01f,u.Half.x)*.19f,1,6);
            float turn=reduced || spent?0:Repeat(now*angular,2*PI);
            var ink=spent?C(0x769197):C(0xffbc75);
            for(int i=0;i<3;i++){
                float a=dir*(turn+i*PI*2/3);
                var n=new Vector2(Cos(a),Sin(a));
                var t=new Vector2(-n.y,n.x)*dir;
                ui.Arc(at.x,at.y,.65f*r,.108f*r,a-(dir>0?1.21f:0),a+(dir>0?0:1.21f),ink);
                var p=at+n*r*.65f;
                ui.Tri(p+t*r*.24f,p+n*r*.17f-t*r*.06f,p-n*r*.17f-t*r*.06f,ink);
            }
        }
        static void Springs(PetUI ui,FreeUnit u,Vector2 at,Vector2 x,Vector2 y,Vector2 span,float age,bool reduced,bool spent){
            bool tall=span.y>span.x;
            var axis=tall?y:x;
            var normal=tall?x:y;
            float h=Min(span.x,span.y),length=Max(span.x,span.y)*.89f;
            int count=Clamp(RoundToInt(length/14f),3,16);
            float kick=reduced || u.Hits==0 || age>.31f?0:Cos(age*38)*Exp(-age*9);
            var ink=Color.Lerp(spent?C(0x769197):C(0xb4fa67),White,Abs(kick));
            var shift=normal*(h*.218f*(1-.86f*kick));
            var corner=at-axis*(length*.5f)-shift;
            for(int j=1;j<=count*2;j++){
                var next=at+axis*(length*(j/(2f*count)-.5f))+(j%2==1?shift:-shift);
                Hairline(ui,corner,next,Clamp(h*.095f,1.2f,2.7f),ink);
                corner=next;
            }
        }
    }
}
