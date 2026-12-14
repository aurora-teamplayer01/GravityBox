using UnityEngine;
using static UnityEngine.Mathf;

namespace AlienPet.Comic
{
    internal sealed partial class InkPet
    {
        const int Around=48,Bands=32,Stride=Around+1;
        readonly Transform jelly;
        Mesh coat;
        Vector3[] basis,vertices,normals;
        readonly Vector3[] cloud=new Vector3[ParticleBody.Count];
        void PrepareMantle()
        {
            // A separate streaming mesh. The old shared sphere is also used by
            // the eyes, the ink pool and the apple and must never be edited.
            coat=art.Grid(Around,Bands,(u,t)=>{
                float a=u*2*PI, b=(t-.5f)*PI;
                return new Vector3(Sin(a)*Cos(b),Sin(b),Cos(a)*Cos(b));
            });
            coat.name="Particle envelope";coat.MarkDynamic();
            jelly.GetComponent<MeshFilter>().sharedMesh=coat;
            basis=coat.vertices;vertices=new Vector3[basis.Length];normals=new Vector3[basis.Length];
        }
        // Evaluate a smooth directional support of all 32 centres. The eighth
        // power softly selects the exposed nodes without discrete hull changes.
        // Fixed UV topology keeps moving speculars continuous during a grab.
        public void Wrap(Vector3[] positions, Vector3 center, Vector3 r, Vector3 anchor,float size,int stage,bool gym)
        {
            if(!coat)PrepareMantle();
            root.localScale=Vector3.one*size;root.localPosition=new Vector3(anchor.x,0,anchor.z)*size;
            body.localScale=Vector3.one;body.localPosition=Vector3.zero;
            head.localPosition=Vector3.up*anchor.y;head.localRotation=Quaternion.identity;
            head.localScale=r/.825f;
            float contact=Clamp01(1-(center.y-r.y)*5);
            feet.localScale=new Vector3(r.x/.825f*(gym?1.12f:1),Min(1,r.y/.8f),r.z/.825f)*(.35f+.65f*contact);
            feet.localPosition=Vector3.up*Max(0,center.y-r.y);
            shadow.localScale=new Vector3(r.x/.825f,1,r.z/.825f)*(.7f+.3f*contact);
            float stalk=Clamp((3.44f-center.y-r.y)/1.04f,.23f,1);
            // Keep the root sockets on the moving crown. Only shorten the
            // free stalks, otherwise the antennae disappear inside a tall body.
            float ratio=stalk*.825f/r.y;
            feelers.localPosition=Vector3.up*(.752f*(1-ratio));
            feelers.localScale=new Vector3(.825f/r.x,.825f/r.y,.825f/r.z)*stalk;
            if(gym){
                for(int i=0;i<2;i++)fist[i].localPosition=new Vector3(r.x-.01f,center.y*.67f,i==0?-.47f:.26f);
            }
            if(!gym)brows.gameObject.SetActive(stage==2);
            var front=face.localRotation*Vector3.back;
            for(int i=0;i<cloud.Length;i++){
                var v=positions[i]-center;
                cloud[i]=new(v.x/r.x,v.y/r.y,v.z/r.z);
            }
            for(int i=0;i<basis.Length;i++){
                var n=basis[i];
                float support=0;
                for(int j=0;j<cloud.Length;j++){
                    var p=cloud[j];
                    float d=n.x*p.x+n.y*p.y+n.z*p.z;
                    if(d<=0)continue;
                    d*=d;d*=d;support+=d*d;
                }
                float radial=Clamp(.25f+Sqrt(Sqrt(Sqrt(support*.25f))),.70f,1.21f);
                // Retain a smooth patch for the rigged cutouts. It follows
                // the whole strained basis and rotates with the gaze.
                float facial=SmoothStep(0,1,InverseLerp(.34f,.63f,Vector3.Dot(n,front)));
                var pnt=n*Lerp(radial,1,facial);
                pnt.y=Max(pnt.y,(.002f-center.y)/r.y);
                vertices[i]=pnt;
            }
            for(int y=0;y<=Bands;y++)for(int x=0;x<=Around;x++){
                int k=y*Stride+x;
                if(y==0||y==Bands){normals[k]=y==0?Vector3.down:Vector3.up;continue;}
                int next=x==Around?k-Around+1:k+1,prev=x==0?k+Around-1:k-1;
                normals[k]=Vector3.Cross(vertices[next]-vertices[prev],vertices[k+Stride]-vertices[k-Stride]).normalized;
            }
            coat.vertices=vertices;coat.normals=normals;coat.RecalculateBounds();
        }
    }
}
