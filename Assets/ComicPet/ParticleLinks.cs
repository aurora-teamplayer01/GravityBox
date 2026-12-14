using UnityEngine;

namespace AlienPet.Comic
{
    // Slim double-sided ribbons for live structural bonds, all batched in one mesh.
    internal sealed class ParticleLinks
    {
        const int Limit=32*31/2+32;
        readonly Vector3[] verts=new Vector3[Limit*4],normals=new Vector3[Limit*4];
        readonly int[] tris=new int[Limit*6];
        readonly Mesh mesh;
        int count;
        public ParticleLinks(Transform root,InkShapes art){
            for(int j=0;j<Limit;j++){
                int k=j*6,n=j*4;
                tris[k]=n;tris[k+1]=n+1;tris[k+2]=n+2;
                tris[k+3]=n+2;tris[k+4]=n+1;tris[k+5]=n+3;
            }
            mesh=art.Grid(1,1,(u,v)=>new Vector3(u,v,0),false);
            mesh.Clear();mesh.MarkDynamic();mesh.vertices=verts;
            for(int i=0;i<normals.Length;i++)normals[i]=Vector3.back;
            mesh.normals=normals;
            art.Model(root,"Actual bonds",mesh,art.Paint("30485D"));
        }
        public void Add(Vector3 a,Vector3 b,float thickness){
            var side=Vector3.Cross(b-a,Vector3.forward).normalized*thickness;
            int i=count++*4;
            verts[i]=a-side;verts[i+1]=a+side;verts[i+2]=b-side;verts[i+3]=b+side;
        }
        public void Finish(){mesh.vertices=verts;mesh.SetTriangles(tris,0,count*6,0);count=0;}
    }
}
