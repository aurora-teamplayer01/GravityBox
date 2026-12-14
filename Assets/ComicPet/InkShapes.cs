using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;

namespace AlienPet.Comic
{
    // The study builds a rig from parametric solids. All distances are in room units.
    internal sealed class InkShapes : IDisposable
    {
        readonly List<UnityEngine.Object> resources = new();
        readonly Dictionary<(string,float,float,float),Material> palette = new();
        readonly Shader ink, feather;
        readonly Mesh ball, bead, head, contact;
        public InkShapes(Shader shader,Shader shadow)
        {
            ink=shader; feather=shadow;
            Mesh Round(int x,int y){var sphere=Grid(x,y,(u,t)=>{
                float a=u*2*PI, b=(t-.5f)*PI;
                return new Vector3(Sin(a)*Cos(b),Sin(b),Cos(a)*Cos(b));
            });
            sphere.normals=sphere.vertices;
                return sphere;
            }
            ball=Round(24,14); bead=Round(12,8); head=Round(56,38);
            contact=Grid(1,1,(u,v)=>new Vector3(u*2-1,0,v*2-1));
        }
        public static Transform Group(Transform parent,string label,Vector3 pos=default)
        {
            var t=new GameObject(label).transform;t.SetParent(parent,false);t.localPosition=pos;return t;
        }
        public Material Paint(string rgb,float gloss=0,float rim=0,float dots=0)
        {
            var id=(rgb,gloss,rim,dots);
            if(palette.TryGetValue(id,out var mat))return mat;
            mat=new Material(ink){name="Comic "+rgb};
            ColorUtility.TryParseHtmlString("#"+rgb,out var c);
            mat.SetColor("_Tint",c);mat.SetFloat("_Spec",gloss);mat.SetFloat("_Stroke",rim);mat.SetFloat("_Print",dots);
            palette[id]=mat;resources.Add(mat);return mat;
        }
        public Mesh Grid(int cols,int rows,Func<float,float,Vector3> fn,bool seam=true)
        {
            var m=new Mesh{name="Parametric ink"};resources.Add(m);
            var v=new Vector3[(cols+1)*(rows+1)];var tri=new int[cols*rows*6];int k=0;
            for(int y=0;y<=rows;y++)for(int x=0;x<=cols;x++){
                int i=y*(cols+1)+x;v[i]=fn((float)x/cols,(float)y/rows);
                if(x==cols||y==rows)continue;
                tri[k++]=i;tri[k++]=i+1;tri[k++]=i+1+cols;
                tri[k++]=i+1;tri[k++]=i+2+cols;tri[k++]=i+1+cols;
            }
            m.vertices=v;m.triangles=tri;m.RecalculateNormals();
            if(seam){
                var n=m.normals;
                for(int y=0;y<=rows;y++){int i=y*(cols+1);n[i]=n[i+cols]=(n[i]+n[i+cols]).normalized;}
                m.normals=n;
            }
            return m;
        }
        public Transform Model(Transform parent,string name,Mesh mesh,Material mat,Vector3 pos=default)
        {
            Transform t=Group(parent,name,pos);
            t.gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;
            var r=t.gameObject.AddComponent<MeshRenderer>();r.sharedMaterial=mat;
            r.shadowCastingMode=ShadowCastingMode.Off;r.receiveShadows=false;r.lightProbeUsage=LightProbeUsage.Off;
            return t;
        }
        public Transform Oval(Transform p,string name,Vector3 pos,Vector3 size,Material mat,float angle=0)
        {
            Mesh geometry=size.x>.72f?head:Max(size.x,Max(size.z,size.y))<.13f?bead:ball;
            var t=Model(p,name,geometry,mat,pos);t.localScale=size;
            t.localRotation=Quaternion.Euler(0,0,angle);return t;
        }
        public Transform Shadow(Transform p,Vector3 pos,float x,float z,float opacity)
        {
            var mat=new Material(feather);resources.Add(mat);mat.SetColor("_Tint",new Color(.18f,.05f,.075f,opacity));
            var t=Model(p,"Soft contact",contact,mat,pos);t.localScale=new(x,1,z);return t;
        }
        public Transform Tube(Transform p,string name,Material mat,Vector3 a,Vector3 b,Vector3 c,Vector3 d,float r0,float r1,int steps=16,float bulge=0)
        {
            var mesh=Grid(10,steps,(u,t)=>{
                float f=1-t;
                Vector3 q=f*f*f*a+3*f*f*t*b+3*f*t*t*c+t*t*t*d;
                Vector3 dir=(f*f*(b-a)+2*t*f*(c-b)+t*t*(d-c)).normalized;
                Vector3 right=Vector3.Cross(dir,Vector3.forward).normalized;
                Vector3 binormal=Vector3.Cross(right,dir);
                return q+(Sin(2*PI*u)*right+Cos(2*PI*u)*binormal)*(Lerp(r0,r1,t)+bulge*Sin(PI*t));
            });
            return Model(p,name,mesh,mat);
        }
        public void Dispose(){foreach(var obj in resources)UnityEngine.Object.Destroy(obj);}
    }
}
