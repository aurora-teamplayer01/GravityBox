using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace AlienPet.Comic
{
    /// <summary>One static mesh and one material, in local metres. No gameplay colliders.</summary>
    public sealed class Kitchen : MonoBehaviour
    {
        Mesh room;
        Material paint;

        public static void Build(Transform root)
        {
            var go = new GameObject("Peach kitchen", typeof(MeshFilter), typeof(MeshRenderer));
            go.transform.SetParent(root, false);
            var stage = go.AddComponent<Kitchen>();
            stage.room = new SetBuilder().Bake();
            stage.paint = new Material(root.GetComponentInParent<ComicPetDemo>(true).kitchenShader)
                { name="Kitchen • enamel" };
            go.GetComponent<MeshFilter>().sharedMesh = stage.room;
            var draw = go.GetComponent<MeshRenderer>();
            draw.sharedMaterial = stage.paint;
            draw.shadowCastingMode = ShadowCastingMode.Off;
            draw.receiveShadows = false;
        }

        void OnDestroy()
        {
            if (Application.isPlaying) { Destroy(room); Destroy(paint); }
            else { DestroyImmediate(room); DestroyImmediate(paint); }
        }

        sealed class SetBuilder
        {
            const float Tau = Mathf.PI * 2;
            readonly List<Vector3> vertices = new List<Vector3>();
            readonly List<Vector3> normals = new List<Vector3>();
            readonly List<Vector4> uv = new List<Vector4>();
            readonly List<Color32> colors = new List<Color32>();
            readonly List<int> indices = new List<int>();
            Vector3 origin;
            Quaternion frame = Quaternion.identity;
            static Vector3 P(float x,float y,float z) => new Vector3(x,y,z);
            void Frame(float x, float z, float yaw)
            {
                origin=P(x,0,z);
                frame=Quaternion.Euler(0,yaw,0);
            }

            // Normals are stored in the room frame. Store local occlusion in the alpha
            // channel so paired doors and shelf contacts stay readable without SSAO.
            void Add(Vector3 p, Vector3 n, int rgb, float ao, float gloss, int mode=0, float u=0, float v=0)
            {
                vertices.Add(origin + frame*p);
                normals.Add(frame*n);
                colors.Add(new Color32((byte)(rgb>>16),(byte)(rgb>>8),(byte)rgb,(byte)Mathf.RoundToInt(255*Mathf.Clamp01(ao))));
                uv.Add(new Vector4(u,v,mode,gloss));
            }
            void Triangle(int a,int b,int c)
            {
                indices.Add(a); indices.Add(b); indices.Add(c);
            }
            void Link(int a,int b,int count)
            {
                for (int i=0;i<count;i++)
                {
                    int j=(i+1)%count;
                    Triangle(a+i,a+j,b+j); Triangle(a+i,b+j,b+i);
                }
            }
            void Cap(int start,int count,bool front)
            {
                for (int i=1;i<count-1;i++)
                    if (front) Triangle(start,start+i+1,start+i);
                    else Triangle(start,start+i,start+i+1);
            }

            // Soft rectangular extrusions with rounded front corners and a separate
            // shoulder profile. Only the camera-facing edge needs a full bevel.
            void Block(float x,float y,float z,float w,float h,float depth,int tint,float radius,float bevel, float gloss=.12f)
            {
                float r=Mathf.Min(radius,Mathf.Min(w,h)*.49f);
                float e=Mathf.Min(bevel,r*.98f,depth*.48f);
                int steps = r>.13f?6:3;
                int count=(steps+1)*4, first=vertices.Count;
                for (int row=0;row<5;row++)
                {
                    float tilt = Mathf.Min(row,3)*Tau/12;
                    float d = row==4 ? depth : e*(1-Mathf.Cos(tilt));
                    float b = r-e*(1-Mathf.Sin(tilt));
                    for (int corner=0;corner<4;corner++)
                    {
                        float dx=(w*.5f-r)*(corner==0||corner==3?1:-1);
                        float dy=(h*.5f-r)*(corner<2?1:-1);
                        for (int k=0;k<=steps;k++)
                        {
                            float t=Tau*.25f*(corner+(float)k/steps);
                            Vector3 outward=P(Mathf.Cos(t),Mathf.Sin(t),0);
                            Vector3 pos=P(x+dx,y+dy,z-depth*.5f+d)+b*outward;
                            Add(pos,outward*Mathf.Sin(tilt)+Vector3.back*Mathf.Cos(tilt),tint,
                                row==4?.56f:(row==3?.9f:1),gloss);
                        }
                    }
                    if (row!=0) Link(first+(row-1)*count,first+row*count,count);
                }
                Cap(first,count,true);
            }

            // Ellipsoids and rounded pottery use the same latitude rings.
            void Oval(Vector3 center,Vector3 radii,int tint,float gloss=.18f,float roll=0,int sides=12)
            {
                int rings=sides/2;
                Quaternion turn=Quaternion.AngleAxis(roll,Vector3.forward);
                int first=vertices.Count;
                for (int j=0;j<=rings;j++)
                {
                    float lat=(.5f-(float)j/rings)*Mathf.PI;
                    float r=Mathf.Cos(lat);
                    for (int k=0;k<sides;k++)
                    {
                        float a=k*Tau/sides;
                        Vector3 dir=P(r*Mathf.Cos(a),Mathf.Sin(lat),r*Mathf.Sin(a));
                        Vector3 n=P(dir.x/radii.x,dir.y/radii.y,dir.z/radii.z).normalized;
                        Add(center+turn*Vector3.Scale(dir,radii),turn*n,tint,.87f+.13f*dir.y,gloss);
                    }
                    if (j>0) Link(first+(j-1)*sides,first+j*sides,sides);
                }
            }

            void Jar(float x, float bottom,float z,float r,float h,int body,int lid)
            {
                const int sides=16;
                int first=vertices.Count;
                // Profile entries are radius, height, upward tilt and occlusion.
                var profile = new (float rad,float y,float angle,float ao)[] {
                    (.52f,1,88,.93f), (.65f,.98f,40,1),(.70f,.94f,0,1),(.70f,.86f,0,.84f),
                    (.61f,.84f,-50,.5f),(.65f,.79f,10,.75f),(.93f,.69f,25,1),(1,.56f,5,1),
                    (.99f,.17f,-5,.94f),(.91f,.05f,-30,.79f),(.76f,0,-70,.4f) };
                for (int j=0;j<profile.Length;j++)
                {
                    var ring=profile[j];
                    float a=ring.angle*Mathf.Deg2Rad;
                    for (int i=0;i<sides;i++)
                    {
                        float t=Tau*i/sides;
                        var dir=P(Mathf.Cos(t),0,Mathf.Sin(t));
                        Add(P(x,bottom+ring.y*h,z)+r*ring.rad*dir,
                            dir*Mathf.Cos(a)+Vector3.up*Mathf.Sin(a), j<5?lid:body,ring.ao,.30f);
                    }
                    if (j>0) Link(first+(j-1)*sides,first+j*sides,sides);
                }
                Cap(first,sides,true);
            }

            void Port(Vector3 center)
            {
                const int sides=60;
                // Cross section from the back wall over the lip into the glass.
                var shape=new (float r,float z,float slope,int tint)[]{
                    (1.26f,.08f,1.55f,0xd88644),(1.25f,-.08f,1.2f,0xffca72),
                    (1.20f,-.16f,.73f,0xffd589),(1.12f,-.19f,0,0xffd589),
                    (1.05f,-.18f,-.35f,0xffd692),(1.01f,-.135f,-1.13f,0xc8834f),
                    (.985f,-.035f,-1.48f,0xbe8257),(.962f,-.032f,-.2f,0xffefba)};
                int first=vertices.Count;
                for (int j=0;j<shape.Length;j++)
                {
                    var band=shape[j];
                    for (int i=0;i<sides;i++)
                    {
                        var dir=P(Mathf.Cos(Tau*i/sides),Mathf.Sin(Tau*i/sides),0);
                        Add(center+dir*band.r+Vector3.forward*band.z,dir*Mathf.Sin(band.slope)+Vector3.back*Mathf.Cos(band.slope),band.tint,1,.09f);
                    }
                    if (j>0) Link(first+j*sides,first+(j-1)*sides,sides);
                }
                first=vertices.Count;
                for (int i=0;i<sides;i++)
                {
                    float a=Tau*i/sides;
                    var dir=P(Mathf.Cos(a),Mathf.Sin(a),0);
                    Add(center+dir*.969f+Vector3.back*.034f,Vector3.back,0xffffff,1,0,2,dir.x,dir.y);
                }
                Cap(first,sides,true);
            }

            // A tapered, arched leaf with a folded plane either side of the midrib.
            void Foliage(Vector3 center, float length, float angle, int color, float twist)
            {
                int start=vertices.Count;
                var turn=Quaternion.Euler(0,twist,angle);
                const int sections=7, sides=8;
                for (int j=0;j<=sections;j++)
                {
                    float t=(float)j/sections;
                    float width=Mathf.Pow(Mathf.Sin(t*3.14159f),.77f)*(.40f-.19f*t);
                    for (int k=0;k<sides;k++)
                    {
                        float a=k*Tau/sides;
                        float x=Mathf.Cos(a), z=Mathf.Sin(a);
                        float fold=.17f*x*x;
                        Vector3 pos=P(width*x,.5f-t,width*(.225f*z+fold)-.32f*Mathf.Sin(2.9f*t));
                        Vector3 normal=P(x*(.45f-.4f*z),.62f-1.25f*t,z).normalized;
                        Add(center+turn*pos*length,turn*normal,color,
                            .60f+.4f*t+.09f*x,.12f);
                    }
                    if (j!=0) Link(start+(j-1)*sides,start+j*sides,sides);
                }
            }

            void Plant(Vector3 p, float scale)
            {
                void Leaf(float x,float y,float z,float angle,int color,float size, float twist=0)
                    => Foliage(p+scale*P(x,y,z),scale*size,angle,color,twist);
                Oval(p+Vector3.up*.14f*scale,P(.36f,.25f,.33f)*scale,0xe7b48c,.22f,0,16);
                Oval(p+Vector3.up*.32f*scale,P(.405f,.093f,.36f)*scale,0xd28a62);
                Oval(p+Vector3.up*.37f*scale,P(.33f,.105f,.32f)*scale,0x536526,.04f);
                for (int i=0;i<10;i++)
                {
                    float a=Tau*i/10;
                    Leaf(.277f*Mathf.Cos(a),.49f+.12f*Mathf.Sin(a),.18f*Mathf.Sin(a),
                        160-38*Mathf.Cos(a),i%3==0?0xb4bf24:0x508328,.265f+(i%3)*.047f,34*Mathf.Sin(a));
                }
                for (int i=0;i<6;i++)
                {
                    float x=.27f+.061f*i, y=.37f-.102f*i, z=-.217f-.011f*i;
                    float l=.297f-.016f*i;
                    Oval(p+P(x,y,z)*scale,P(.022f,.107f,.022f)*scale,0x526825,.02f,27,8);
                    Leaf(x+.072f,y,z-.04f,66-i*5,i%2==0?0x4c8521:0x89ac25,l,-22);
                    Leaf(x-.023f,y-.037f,z-.05f,-20,i%2==0?0xb4bd27:0x6d8b19,l*.85f,8);
                }
                Leaf(.10f,.413f,-.28f,32,0xa3b91f,.294f);
                Leaf(-.083f,.425f,-.25f,-54,0x789d12,.323f,19);
            }

            const int Mint=0xb4c3ab, Honey=0xf1a444, Peach=0xffc378, Toast=0xd09861;
            void Door(float x,float y,float z,float w,float h,float handle)
            {
                Block(x,y,z,w,h,.22f,Mint,.126f,.061f);
                int gold=0xffad47;
                float y0=y+(h>1?0:-.06f);
                Oval(P(x+handle,y0,z-.15f),P(.053f,h>1?.265f:.135f,.072f),gold,.44f);
            }

            void Backdrop()
            {
                Frame(.26f,3.50f,-17);
                Block(-5,2,.18f,10.46f,8,.35f,Peach,.05f,.02f,0);
                Port(P(-1.57f,2.46f,-.05f));
                Block(-3,.18f,-.53f,6,1.7f,.90f,Toast,.08f,.06f);
                Block(-3,1.12f,-.57f,6.06f,.23f,1.12f,0xffd38b,.095f,.05f);
                for (int i=0;i<5;i++)
                {
                    float x=-.52f-1.05f*i;
                    Block(x,.32f,-1.062f,1.02f,1.34f,.20f,Mint,.11f,.055f);
                    Oval(P(x,.8f,-1.21f),P(.21f,.046f,.065f),Honey,.34f);
                }
                // The vintage double-door fridge and its yellow pulls.
                Block(-2.59f,1.55f,-.52f,1.60f,1.90f,1.20f,0xf7bf79,.17f,.08f);
                Door(-2.97f,1.925f,-1.16f,.735f,1.065f,.262f);
                Door(-2.22f,1.925f,-1.16f,.735f,1.065f,-.262f);
                Plant(P(-2.34f,2.47f,-.82f),1.22f);
                Frame(.26f,3.50f,21);
                Block(5,2,.19f,10.43f,8,.35f,0xfdba74,.05f,.02f,0);
                Block(3.11f,.091f,-.54f,6.24f,1.7f,.96f,Toast,.12f,.055f);
                Block(3.11f,1.02f,-.595f,6.34f,.22f,1.28f,0xffd695,.09f,.042f);
                for (int i=0;i<6;i++)
                {
                    float x=.57f+i*1.063f;
                    Block(x,.29f,-1.09f,1.03f,1.25f,.21f,Mint,.12f,.056f);
                    Oval(P(x,.70f,-1.25f),P(.21f,.046f,.065f),Honey,.34f);
                }
                Block(2.92f,2.645f,-.20f,4.86f,2.69f,.36f,0xda965c,.29f,.075f);
                for (int i=0;i<3;i++)
                    Block(2.92f,1.37f+i*.661f,-.52f,4.94f,.143f,.81f,0xffd18d,.069f,.04f);
                for (int i=0;i<4;i++)
                    Door(1.11f+i*1.208f,3.254f,-.733f,1.195f,.96f,(i%2==0?1:-1)*.436f);
                Jar(1.2f,2.1f,-.65f,.20f,.44f,0xffda9e,0xe2a762);
                Jar(1.61f,2.1f,-.65f,.19f,.38f,0xc482b9,0xab65b8);
                Jar(2.01f,2.1f,-.65f,.192f,.405f,0xf39058,0xe97349);
                Jar(2.42f,2.1f,-.65f,.18f,.418f,0xffdfa0,0xf0a668);
                Jar(1.2f,1.44f,-.655f,.20f,.39f,0xe3ce8e,0xdbad77);
                Jar(1.7f,1.44f,-.655f,.22f,.485f,0xffda9e,0xe2a762);
                Plant(P(2.69f,1.13f,-1.13f),1.15f);
            }

            public Mesh Bake()
            {
                Backdrop();
                Frame(0,0,0);
                Block(0,-.17f,-2.73f,15,.332f,9.6f,0xfbd190,.06f,.025f);
                int first=vertices.Count;
                foreach (Vector3 p in new[]{P(-7.5f,0,-7.53f),P(-7.5f,0,2.07f),P(7.5f,0,2.07f),P(7.5f,0,-7.53f)})
                    Add(p,Vector3.up,0xffdab1,1,0,1);
                Triangle(first,first+1,first+2); Triangle(first,first+2,first+3);
                var mesh=new Mesh {name="Kitchen • static set"};
                mesh.SetVertices(vertices); mesh.SetNormals(normals); mesh.SetColors(colors);
                mesh.SetUVs(0,uv); mesh.SetTriangles(indices,0);
                mesh.UploadMeshData(true);
                return mesh;
            }
        }
    }
}
