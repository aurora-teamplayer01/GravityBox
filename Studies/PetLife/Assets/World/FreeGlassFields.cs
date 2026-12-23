using UnityEngine;
using static UnityEngine.Mathf;

namespace AlienPet.Abyss
{
    internal sealed partial class HabitatMesh
    {
        // One local mesh per field, made only at room entry. The back pane
        // stays transparent between strokes. No housing at a pass-through pole.
        public void FieldPrint(FreeUnit u){
            bool whirl=u.Kind==FreeKind.Vortex;
            float r=u.Size.x*500;
            float stroke=Clamp(r*.020f,4f,7.5f);
            Vector2 Unit(float a)=>new(Cos(a),Sin(a));
            void Strip(Vector2 start,Vector2 end,float w,int shade,
                       Vector2 travel=default,float phase=0,Vector2 tail=default){
                Vector2 normal=new(-(end.y-start.y),end.x-start.x);
                normal=normal.normalized*(.5f*w);
                var axis=new Vector3(travel.x,travel.y,whirl?-1:1);
                int color=shade*0x010101,first=positions.Count;
                float range=travel==default?0:r*.54f;
                void Corner(Vector2 at,Vector2 shift){
                    Add(new Vector3(at.x,at.y,phase),axis,color,10,range,shift.x,shift.y);
                }
                Corner(start-normal,default);Corner(start+normal,default);
                Corner(end+normal,tail);Corner(end-normal,tail);
                Quad(first,first+1,first+2,first+3);
            }
            // Segmented range limit. A winding vane rather than a filled
            // disk distinguishes a vortex from a solid pin.
            for(int j=0;j<36;j++){
                float a=j*(2*PI/36);
                Strip(Unit(a)*(r-stroke*.4f),Unit(a+.116f)*(r-stroke*.4f),stroke*.72f,j%3==0?181:112);
            }
            if(whirl){
                for(int j=0;j<4;j++){
                    float angle=j*PI*.5f;
                    var last=Unit(angle)*(.16f*r);
                    for(int i=1;i<=14;i++){
                        float t=i/14f;
                        var next=Unit(angle+t*1.7f)*((.16f+.55f*t)*r);
                        Strip(last,next,stroke*(.45f+.9f*t),96+i*9);
                        last=next;
                    }
                    var n=Unit(angle+1.7f);
                    var d=new Vector2(-n.y,n.x);
                    for(int side=-1;side<=1;side+=2)
                        Strip(last,last+side*n*r*.10f,stroke*1.25f,250,tail:-d*r*.11f);
                }
            }else{
                for(int j=0;j<8;j++){
                    var n=Unit(j*PI*.25f);
                    var d=new Vector2(-n.y,n.x);
                    // Two interleaved waves. A static chevron still indicates
                    // the push or pull direction in reduced motion.
                    for(int lane=0;lane<2;lane++){
                        float phase=lane*.5f+(j%2)*.17f;
                        var p=n*r*.57f;
                        for(int side=-1;side<=1;side+=2)
                            Strip(p,p+side*d*r*.074f,stroke*1.44f,248,n,phase,-n*r*.082f);
                    }
                    Strip(n*r*.085f,n*r*.17f,stroke*1.2f,190);
                }
            }
        }

        void Bearing(Vector3 c,float r,float depth,int rgb,int kind=Solid,int sides=22){
            int start=positions.Count;
            Disk(default,r,depth,rgb,Min(4,r*.13f),kind,sides);
            var turn=Quaternion.Euler(-90,0,0);
            for(int i=start;i<positions.Count;i++){
                positions[i]=c+turn*positions[i];
                normals[i]=turn*normals[i];
            }
        }

        void PinHead(float r){
            Bearing(default,r,68,0x265949,Solid,32);
            Bearing(new(0,0,-33),r*.96f,6,0x99f45c,Lamp,32);
            Bearing(new(0,0,-37),r*.78f,6,Socket,Solid,32);
            Bearing(new(0,0,-40),r*.49f,6,0xbddbcf);
            Bearing(new(0,0,-43),r*.35f,5,0x548472);
            Bearing(new(0,0,-46),r*.18f,3,0xd7ff97,Lamp);
            for(int i=0;i<8;i++){
                float a=i*PI*.25f;
                var dir=new Vector3(Cos(a),Sin(a),0);
                var side=new Vector3(-dir.y,dir.x,0);
                var p=dir*(.72f*r)+new Vector3(0,0,-41);
                int k=positions.Count;
                Add(p,Vector3.back,Lime,Lamp,0);
                Add(p-r*.15f*(dir+side),Vector3.back,Lime,Lamp,0);
                Add(p-r*.15f*(dir-side),Vector3.back,Lime,Lamp,0);
                indices.Add(k);indices.Add(k+1);indices.Add(k+2);
            }
        }
        void DriveBelt(float w,float h){
            Housing(default,w,h,70,Violet,Min(h*.4f,14),SlipPanel,-1);
            Housing(new(0,0,-35),w-6,h*.71f,6,Socket,h*.31f);
            float r=h*.27f;
            for(int i=-1;i<=1;i+=2){
                float x=i*(w*.5f-r-6);
                Bearing(new(x,0,-39),r,4,0xe0f0eb,Solid,14);
                Bearing(new(x,0,-42),r*.57f,4,0x6ae8fa,Lamp,12);
            }
        }
    }
}
