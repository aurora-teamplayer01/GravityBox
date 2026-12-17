using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;
using Object = UnityEngine.Object;

namespace AlienPet.Abyss
{
    // Thirty interlocking, curved pieces. The coincident border samples share a
    // parameterisation until release. The GPU then rotates each about its centre.
    // No Rigidbody, timer, particle emitter or random state survives the scene.
    internal sealed class Incubator : IDisposable
    {
        const int Columns=10, Rows=3, Steps=8;
        readonly Mesh mesh;
        readonly Material shell;
        readonly Transform root;
        readonly MeshRenderer show;
        static readonly int BeatId=Shader.PropertyToID("_Pulse");
        static readonly int GlowId=Shader.PropertyToID("_Glow");

        public Incubator(Transform parent,Shader shader)
        {
            var part=new GameObject("Incubator • fractured pearl",typeof(MeshFilter),typeof(MeshRenderer));
            part.layer=GameSkin.LiquidLayer;
            root=part.transform;
            root.SetParent(parent,false);
            show=part.GetComponent<MeshRenderer>();
            show.receiveShadows=false;
            show.shadowCastingMode=ShadowCastingMode.Off;
            show.sharedMaterial=shell=new Material(shader);
            part.GetComponent<MeshFilter>().sharedMesh=mesh=Bake();
            show.enabled=false;
        }

        static Vector3 Surface(float u,float v,out Vector3 normal){
            // Serrated seams. Evaluate shared edges with identical (u,v),
            // including the meridian and poles, so there are no pinholes.
            u=Repeat(u,1);
            float azimuth=u*2*PI,latitude=v*PI;
            float theta=azimuth+.17f*Sin(6*latitude+azimuth*2)+.049f*Sin(18*latitude+azimuth*5);
            float polar=latitude+Sin(latitude)*(.121f*Sin(azimuth*6+latitude*3)
                +.069f*Cos(azimuth*15+latitude*2)+.034f*Sin(azimuth*33+latitude*4));
            float c=Cos(polar),s=Sin(polar),r=61f*(1-.18f*c);
            var radial=new Vector3(Sin(theta),0,-Cos(theta));
            normal=(radial*(78*s)+Vector3.up*(c*r+10.98f*s*s)).normalized;
            return radial*(s*r)+Vector3.up*(78*c);
        }
        static Mesh Bake(){
            const int line=Steps+1, count=Columns*Rows*line*line;
            var vertices=new Vector3[count];
            var normals=new Vector3[count];
            var uv=new Vector2[count];
            var pivots=new List<Vector4>(count);
            var indices=new int[Columns*Rows*Steps*Steps*6];
            int k=0,index=0;
            var rng=new System.Random(7981);
            for(int j=0;j<Rows;j++)for(int i=0;i<Columns;i++){
                var center=Surface((i+.5f)/Columns,(j+.5f)/Rows,out _);
                var pivot=new Vector4(center.x,center.y,center.z,(float)rng.NextDouble());
                for(int y=0;y<=Steps;y++)for(int x=0;x<=Steps;x++){
                    vertices[k]=Surface((i*Steps+x)/(float)(Steps*Columns),(j*Steps+y)/(float)(Steps*Rows),out normals[k]);
                    uv[k]=new Vector2(x/(float)Steps,y/(float)Steps);
                    pivots.Add(pivot);
                    if(x<Steps&&y<Steps){
                        indices[index++]=k;indices[index++]=k+1;indices[index++]=k+line;
                        indices[index++]=k+1;indices[index++]=k+line+1;indices[index++]=k+line;
                    }
                    k++;
                }
            }
            var result=new Mesh{name="Interlocking enamel"};
            result.vertices=vertices;result.normals=normals;result.uv=uv;
            result.SetUVs(1,pivots);
            result.triangles=indices;
            result.bounds=new Bounds(Vector3.zero,new Vector3(760,850,570));
            result.UploadMeshData(true);
            return result;
        }

        public bool Visible=>show.enabled;
        public void Draw(float t,float size,Color glow){
            bool visible=t>=1.12f && t<4.19f;
            if(show.enabled!=visible)show.enabled=visible;
            if(!visible)return;
            float envelope=SmoothStep(0,1,InverseLerp(1.27f,1.63f,t));
            float swell=SmoothStep(0,1,InverseLerp(2.64f,2.91f,t));
            float flight=Max(0,t-2.91f);
            float Jolt(float start,float end){
                float f=InverseLerp(start,end,t);
                return Sin(PI*f)*Sin(4*PI*f);
            }
            float twist=Jolt(1.65f,2.02f)*9-Jolt(2.09f,2.45f)*13+
                Jolt(2.48f,2.84f)*17;
            float compression=Abs(twist)/16;
            float scale=(.11f+.89f*envelope)*(1+.10f*swell+.04f*size);
            root.localPosition=new Vector3(-twist*.68f,78*(1+.075f*swell-.063f*compression),0)/1600;
            root.localRotation=Quaternion.Euler(0,10+14*envelope,twist);
            root.localScale=new Vector3(1+.031f*compression,1-.062f*compression,1)* (scale/1600);
            shell.SetVector(BeatId,new Vector4(t,flight,size,compression));
            shell.SetColor(GlowId,glow);
        }
        public void Dispose(){
            Object.Destroy(root.gameObject);
            Object.Destroy(mesh);
            Object.Destroy(shell);
        }
    }
}
