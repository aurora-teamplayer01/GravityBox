using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;

namespace AlienPet.Abyss
{
    // Constructed once per room, uploaded and discarded. UV0 carries the
    // surface type and motion phase. UV1 is local to each light or monitor.
    internal sealed partial class HabitatMesh
    {
        internal const int Wall=-1, Solid=0, Stage=1, Glass=2, Monitor=3, Lamp=4,
            Halo=5, Bubble=6, Shaft=8, Star=9, Drop=10, Fascia=11;
        readonly List<Vector3> positions=new(), normals=new();
        readonly List<Vector2> kinds=new(), uv=new();
        readonly List<Color32> colors=new();
        readonly List<int> indices=new();
        static Color32 Paint(int rgb) => new((byte)(rgb>>16),(byte)(rgb>>8),(byte)rgb,255);

        void Add(Vector3 p, Vector3 n, int color, int kind, float phase, float x=0, float y=0)
        {
            positions.Add(p);
            normals.Add(n);
            colors.Add(Paint(color));
            kinds.Add(new Vector2(kind, phase));
            uv.Add(new Vector2(x, y));
        }

        void Quad(int a,int b,int c,int d)
        {
            indices.Add(a); indices.Add(b); indices.Add(c);
            indices.Add(a); indices.Add(c); indices.Add(d);
        }

        public void Clear()
        {
            positions.Clear(); normals.Clear(); kinds.Clear(); uv.Clear();
            colors.Clear(); indices.Clear();
        }

        public Mesh Upload(string title, float padding=20)
        {
            var mesh = new Mesh { name=title };
            if (positions.Count >= 65535) mesh.indexFormat=IndexFormat.UInt32;
            mesh.SetVertices(positions);
            mesh.SetNormals(normals);
            mesh.SetUVs(0,kinds);
            mesh.SetUVs(1,uv);
            mesh.SetColors(colors);
            mesh.SetTriangles(indices, 0);
            var box = mesh.bounds;
            box.Expand(padding*2);
            mesh.bounds = box;
            mesh.UploadMeshData(true);
            return mesh;
        }

        public static Mesh Plate()
        {
            var mesh = new HabitatMesh();
            mesh.Sprite(Vector3.zero,1,1,0xffffff,Wall);
            return mesh.Upload("Chamber plate",0);
        }

        public void Sprite(Vector3 p, float rx,float ry, int color, int kind, float phase=0)
        {
            int k=positions.Count;
            Add(p+new Vector3(-rx,-ry,0),Vector3.back,color,kind,phase,-1,-1);
            Add(p+new Vector3(-rx, ry,0),Vector3.back,color,kind,phase,-1, 1);
            Add(p+new Vector3( rx, ry,0),Vector3.back,color,kind,phase, 1, 1);
            Add(p+new Vector3( rx,-ry,0),Vector3.back,color,kind,phase, 1,-1);
            Quad(k,k+1,k+2,k+3);
        }

        public void Oval(Vector3 p, float w, float h, float d, int color, int kind=Solid, int sides=16, float tilt=0)
        {
            Quaternion turn=Quaternion.Euler(0,0,tilt);
            int rows=Max(4,sides*2/5);
            for(int i=0; i<=rows; i++)
            {
                float a=PI*(i/(float)rows-.5f), y=Sin(a), r=Cos(a);
                int row=positions.Count;
                for(int j=0; j<sides; j++)
                {
                    float angle=2*PI*j/sides, x=Sin(angle)*r, z=Cos(angle)*r;
                    Add(p+turn*new Vector3(x*w,y*h,z*d), turn*new Vector3(x/w,y/h,z/d).normalized, color,kind,0);
                    if(i==0) continue;
                    int k=row+j, next=row+(j+1)%sides;
                    // Emit a fan triangle at either pole.
                    if(i>1)
                    {
                        indices.Add(k-sides); indices.Add(k); indices.Add(next-sides);
                    }
                    if(i<rows)
                    {
                        indices.Add(next-sides); indices.Add(k); indices.Add(next);
                    }
                }
            }
        }

        // Rolled lip of a turned vessel. The end faces have distinct normals
        // so a narrow satin trim reads cleanly even on a small screen.
        public void Disk(Vector3 p, float r, float h, int color, float bevel=1, int kind=Solid, int sides=16, bool stacked=false)
        {
            float y=h*.5f, b=Min(bevel, Min(r*.5f,y*.95f));
            int start=positions.Count;
            Ring(y,r-b,0,1,0);
            Ring(y-b*.28f,r-b*.28f,.707f,.707f,1);
            Ring(y-b,r,1,0,2);
            Ring(-y,r,1,0,3);
            Cap(start,Vector3.up);
            if (!stacked) Cap(start+3*sides,Vector3.down);
            void Cap(int row, Vector3 n)
            {
                int center=positions.Count;
                Add(p+n*y,n,color,kind,0);
                for(int j=0;j<sides;j++)
                {
                    indices.Add(center);
                    indices.Add(row+j);
                    indices.Add(row+(j+1)%sides);
                }
            }
            void Ring(float dy,float radius,float nx,float ny,int index)
            {
                Vector3 center=p+Vector3.up*dy;
                int k=positions.Count;
                for(int j=0; j<sides; j++)
                {
                    float a=2*PI*j/sides;
                    Vector3 normal=new Vector3(Sin(a),0,Cos(a));
                    Add(center+normal*radius, normal*nx+Vector3.up*ny, color,kind,0);
                    int right=k+(j+1)%sides;
                    if(index>0) Quad(k+j-sides, right-sides, right, k+j);
                }
            }
        }

        // Round tapered sweep around a 3-D polyline; a transported tangent
        // prevents an abrupt twist where a pipe curls over the rim.
        public void Tube(float radius, float end, int color, int sides, params Vector3[] path)
        {
            Vector3 tangent=Vector3.zero;
            for(int i=0;i<path.Length;i++)
            {
                Vector3 along=(path[Min(i+1,path.Length-1)]-path[Max(i-1,0)]).normalized;
                if(i==0) tangent=Abs(along.z)>.9f ? Vector3.right : Vector3.forward;
                Vector3 bitangent=Vector3.Cross(along,tangent).normalized;
                tangent=Vector3.Cross(bitangent,along);
                float r=Lerp(radius,end,(float)i/(path.Length-1));
                int row=positions.Count;
                for(int j=0;j<sides;j++)
                {
                    float a=2*PI*j/sides;
                    Vector3 n=tangent*Cos(a)+bitangent*Sin(a);
                    Add(path[i]+n*r,n,color,Solid,0);
                    if(i>0)
                    {
                        int k=row+j,next=row+(j+1)%sides;
                        Quad(k-sides,k,next,next-sides);
                    }
                }
            }
        }

        // Chamfered extrusions in the frontal plane. Shared rings on the
        // bevel give soft edges, and the planar face carries projected UVs.
        public void Housing(Vector3 p, float w, float h, float depth, int color,
            float radius=2, int kind=Solid, float phase=0)
        {
            float x=w*.5f,y=h*.5f,z=depth*.5f;
            float r=Min(radius,.995f*Min(x,y));
            float b=Min(.86f*r,.54f*z);
            float cx=x-r,cy=y-r;
            int steps=r<1.4f?2:3, around=steps*4;
            int start=positions.Count;
            Ring(-z,r-b,0,-1,0);
            Ring(-z+.29f*b,r-.29f*b,.707f,-.707f,1);
            Ring(-z+b,r,1,0,2);
            Ring(z,r,1,0,3);
            Cap(start,-z,Vector3.back);
            Cap(start+3*around,z,Vector3.forward);
            void Ring(float dz,float edge,float lateral,float nz,int index)
            {
                int k=positions.Count;
                for(int j=0;j<around;j++){
                    int quadrant=j/steps;
                    float a=PI*.5f*(quadrant+(j%steps)/(steps-1f));
                    float c=Cos(a),s=Sin(a);
                    float u=(quadrant==0||quadrant==3?cx:-cx)+c*edge;
                    float v=(quadrant<2?cy:-cy)+s*edge;
                    Add(p+new Vector3(u,v,dz),new Vector3(c*lateral,s*lateral,nz),color,kind,phase,u/x,v/y);
                    int next=k+(j+1)%around;
                    if(index>0)Quad(k+j-around,next-around,next,k+j);
                }
            }
            void Cap(int k,float dz,Vector3 n)
            {
                int center=positions.Count;
                Add(p+new Vector3(0,0,dz),n,color,kind,phase);
                for(int j=0;j<around;j++){
                    indices.Add(center);indices.Add(k+j);indices.Add(k+(j+1)%around);
                }
            }
        }

        // Rear half of the observation vessel. The front remains optically
        // clear, including at the extreme yaw, so the animal stays in focus.
        public void Cowl(float radius,float bottom,float top,int color,int kind)
        {
            const int steps=44;
            for(int j=0;j<=steps;j++){
                float a=PI*(j/(float)steps-.5f);
                var n=new Vector3(Sin(a),0,Cos(a));
                int k=positions.Count;
                Add(n*radius+Vector3.up*bottom,-n,color,kind,0,a,0);
                Add(n*radius+Vector3.up*top,-n,color,kind,0,a,1);
                if(j!=0)Quad(k-2,k-1,k+1,k);
            }
        }
    }
}
