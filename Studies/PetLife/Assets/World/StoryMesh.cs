using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;

namespace AlienPet.Abyss
{
    // A batch belongs to one moving part. All geometry is authored in the
    // camera's design units and uploaded once, never rebuilt by the animator.
    internal sealed class StoryMesh
    {
        readonly List<Vector3> pos = new(), normal = new(), surface = new();
        readonly List<Color32> tint = new();
        readonly List<int> indices = new();

        public int Vertex(Vector3 point,Vector3 normal,int rgb,float finish=0)
        {
            int i=pos.Count;
            pos.Add(point);
            this.normal.Add(normal.normalized);
            tint.Add(new Color32((byte)(rgb>>16),(byte)(rgb>>8),(byte)rgb,255));
            surface.Add(new Vector3(finish,0,0));
            return i;
        }
        public void Face(int a,int b,int c){indices.Add(a);indices.Add(b);indices.Add(c);}
        void Join(int a,int b,int c,int d){Face(a,b,c);Face(c,d,a);}
        public void Quad(Vector3 a,Vector3 b,Vector3 c,Vector3 d,int rgb,float finish=0)
        {
            Vector3 n=Vector3.Cross(b-a,c-a).normalized;
            if(n.z>0)n=-n;
            Join(Vertex(a,n,rgb,finish),Vertex(b,n,rgb,finish),Vertex(c,n,rgb,finish),Vertex(d,n,rgb,finish));
        }
        public void Glow(Vector3 center,float radiusX,float radiusY,int rgb,float intensity=1)
        {
            int k=pos.Count;
            for(int i=0;i<4;i++){
                float x=i==0||i==3?-1:1,y=i<2?-1:1;
                int v=Vertex(center+new Vector3(x*radiusX,y*radiusY,0),Vector3.back,rgb);
                surface[v]=new Vector3(intensity,x,y);
            }
            Join(k,k+1,k+2,k+3);
        }
        void NextBand(int start,int sides)
        {
            for(int i=0;i<sides;i++){
                int a=start+i,b=start+(i+1)%sides;
                Join(a-sides,b-sides,b,a);
            }
        }
        public void Ball(Vector3 center,Vector3 radii,int rgb,float finish=0,int sides=24,int rows=14,Quaternion rotation=default)
        {
            if(rotation.Equals(default(Quaternion)))rotation=Quaternion.identity;
            Vector3 scale=new(1/Max(.0001f,radii.x),1/Max(.0001f,radii.y),1/Max(.0001f,radii.z));
            for(int j=0;j<=rows;j++){
                float t=PI*(j/(float)rows-.5f);
                int start=pos.Count;
                for(int i=0;i<sides;i++){
                    float angle=2*PI*i/sides;
                    Vector3 q=new(Cos(t)*Cos(angle),Sin(t),Cos(t)*Sin(angle));
                    Vertex(center+rotation*Vector3.Scale(q,radii),rotation*Vector3.Scale(q,scale),rgb,finish);
                }
                if(j>0)NextBand(start,sides);
            }
        }
        public void Tube(Vector3[] path,float[] radii,int rgb,float finish=0,int sides=10)
        {
            Vector3 u=Vector3.back;
            for(int j=0;j<path.Length;j++){
                int prev=Max(0,j-1),next=Min(path.Length-1,j+1),start=pos.Count;
                Vector3 axis=(path[next]-path[prev]).normalized;
                u=Vector3.ProjectOnPlane(u,axis);
                if(u.sqrMagnitude<.0001f)u=Vector3.Cross(axis,Abs(axis.y)>.89f?Vector3.right:Vector3.up);
                u.Normalize();
                Vector3 v=Vector3.Cross(axis,u);
                float slope=(radii[next]-radii[prev])/Max(.001f,(path[next]-path[prev]).magnitude);
                for(int i=0;i<sides;i++){
                    float a=2*PI*i/sides;
                    Vector3 radial=Cos(a)*u+Sin(a)*v;
                    Vertex(path[j]+radial*radii[j],radial-axis*slope,rgb,finish);
                }
                if(j>0)NextBand(start,sides);
            }
        }

        public Mesh Upload(string label)
        {
            Mesh mesh=new(){name=label};
            if(pos.Count>=65535)mesh.indexFormat=IndexFormat.UInt32;
            mesh.SetVertices(pos);mesh.SetNormals(normal);mesh.SetColors(tint);
            mesh.SetUVs(0,surface);mesh.SetTriangles(indices,0);
            mesh.UploadMeshData(true);
            return mesh;
        }
    }
}
