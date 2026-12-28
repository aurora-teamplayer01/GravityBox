using System;
using System.Runtime.InteropServices;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Rendering;

namespace AlienPet.Abyss
{
    // The same compact cubic density as VenomSurface, extended to axis-aligned
    // ellipsoids. The skin has no rest vertices, rig, contacts or feedback forces.
    internal sealed class LiquidField : IDisposable
    {
        const float Iso = .48f, Floor = .005f;
        const int Bin = 8, MaxNodes = 1600000;
        struct Source
        {
            public float3 p, range, invSquare;
            public float weight;
            public float2 uv;
        }

        [StructLayout(LayoutKind.Sequential)]
        struct Vertex
        {
            public float3 p, n;
            public float2 uv;
        }

        readonly Mesh mesh;
        readonly MeshRenderer renderer;
        NativeList<Source> sources = new(256, Allocator.Persistent);
        NativeList<Vertex> vertices = new(24576, Allocator.Persistent);
        NativeList<int> indices = new(147456, Allocator.Persistent);
        NativeArray<float3> extent = new(2, Allocator.Persistent);
        NativeArray<float> density;
        NativeArray<int> ids, bins;
        NativeArray<int2> spans;
        float3 low, high;
        int vertexCapacity, indexCapacity;

        public bool CheckConnectivity {get;set;} = true;
        public float Cell { get; set; } = .044f;
        public float Threshold => Iso;
        public int VertexCount => vertices.Length;
        // Uniform XZ fit inside a circular support. Query the live CPU field,
        // never the renderer's bounds (which include high antlers and eyes).
        // Yaw preserves the radius. Reserve room for the animated torso roll.
        internal float FootFit(Vector3 scale,float roll,float radius,float height){
            float c=math.cos(roll),s=math.abs(math.sin(roll));
            float ratioSq=1;
            var live=vertices.AsArray();
            for(int i=0;i<live.Length;i++){
                float3 p=live[i].p*(float3)scale;
                if(p.y*c-math.abs(p.x)*s>height)continue;
                float room=math.max(.5f*radius,radius-math.abs(p.y)*s);
                float horizontal=p.x*p.x*c*c+p.z*p.z;
                ratioSq=math.max(ratioSq,horizontal/(room*room));
            }
            return math.rsqrt(ratioSq);
        }
        public int SourceCount => sources.Length;
        public Vector3 Low { get; private set; }
        public Vector3 High { get; private set; }
        public int Components { get; private set; } = -1;

        public LiquidField(Transform parent, Material shared)
        {
            var go = new GameObject("Living ink", typeof(MeshFilter), typeof(MeshRenderer));
            go.transform.SetParent(parent, false);
            mesh = new Mesh { name = "Particle isosurface" };
            mesh.MarkDynamic();
            go.GetComponent<MeshFilter>().sharedMesh = mesh;
            renderer = go.GetComponent<MeshRenderer>();
            renderer.sharedMaterial = shared;
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            renderer.lightProbeUsage = LightProbeUsage.Off;
            renderer.reflectionProbeUsage = ReflectionProbeUsage.Off;
            Begin();
        }

        public void Begin()
        {
            sources.Clear();
            low = new float3(float.PositiveInfinity);
            high = new float3(float.NegativeInfinity);
        }

        public void Add(Vector3 centre, Vector3 support, float weight = 1f)
            => Add(centre, support, weight, new Vector2(centre.x, centre.y));

        public void Add(Vector3 centre, Vector3 support, float weight, Vector2 uv)
        {
            float3 p = centre, h = support;
            if (weight == 0 || !math.all(h > 0) || !math.all(math.isfinite(p+h)) || !math.isfinite(weight)) return;
            low = math.min(low, p-h);
            high = math.max(high, p+h);
            sources.Add(new Source { p=p, range=h, invSquare=1f/(h*h), weight=weight, uv=uv });
        }

        // Surface queries used by the face read the same points as the mesh.
        public float Sample(Vector3 point)
        {
            float sum = 0;
            float3 p = point;
            for (int i=0; i<sources.Length; i++)
            {
                Source s = sources[i];
                float3 d = p-s.p;
                float f = 1f-math.dot(d*d, s.invSquare);
                if (f>0) sum += s.weight*f*f*f;
            }
            return sum;
        }

        static void Ensure<T>(ref NativeArray<T> buffer, int size) where T : unmanaged
        {
            if (buffer.IsCreated && buffer.Length >= size) return;
            if (buffer.IsCreated) buffer.Dispose();
            buffer = new NativeArray<T>(math.ceilpow2(size), Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
        }

        public void Build()
        {
            vertices.Clear();
            indices.Clear();
            Components = 0;
            Low = High = Vector3.zero;
            if (sources.Length == 0 || high.y <= Floor)
            {
                renderer.enabled=false;
                return;
            }
            // The grid stays fixed in space while its active window tracks the ink.
            // Keep a full shell of zeroes, including a ghost plane under the glass.
            float step = math.max(.008f, Cell);
            int3 size;
            float3 anchor = new(0,Floor,0), origin;
            do
            {
                float3 start = math.floor((low-anchor)/step)-1;
                start.y = math.max(-1, start.y);
                origin = anchor+start*step;
                size = (int3)(math.ceil((high-anchor)/step)-start)+2;
                if ((long)size.x*size.y*size.z <= MaxNodes) break;
                step *= 1.25f;
            } while (true);
            int3 band = (size+(Bin-1))/Bin;
            Ensure(ref density,size.x*size.y*size.z);
            Ensure(ref ids,size.x*size.y*2);
            Ensure(ref spans,size.y*size.z);
            Ensure(ref bins,band.x*band.y*band.z*(sources.Length+1));
            var task = new Reconstruct {
                origin=origin, step=step, size=size, band=band,
                sources=sources.AsArray(), density=density, ids=ids, bins=bins, spans=spans,
                vertices=vertices, indices=indices, extent=extent
            };
            task.Run();

            renderer.enabled = indices.Length>0;
            if (!renderer.enabled) return;
            // When a jaw touches the puddle it can enclose a tiny air pocket.
            // Its contour faces inward. Keep every exterior component, even when
            // it is only a few triangles, so a detached droplet stays testable.
            // Only the verification pass needs a component count. Inside-out
            // pocket faces are hidden by the same opaque surface during play.
            if (CheckConnectivity){
                Ensure(ref ids, vertices.Length+1);
                var topology = new Connectivity {
                    triangles=indices, positions=vertices.AsArray(), parents=ids, volumes=density
                };
                topology.Run();
                Components = ids[0];
            }else Components=-1;
            Low = extent[0];
            High = extent[1];
            var bounds = new Bounds((Low+High)*.5f,High-Low);
            if (vertices.Length>vertexCapacity)
            {
                vertexCapacity = math.ceilpow2(vertices.Length);
                mesh.SetVertexBufferParams(vertexCapacity,
                    new VertexAttributeDescriptor(VertexAttribute.Position, VertexAttributeFormat.Float32, 3),
                    new VertexAttributeDescriptor(VertexAttribute.Normal, VertexAttributeFormat.Float32, 3),
                    new VertexAttributeDescriptor(VertexAttribute.TexCoord0, VertexAttributeFormat.Float32, 2));
            }
            if (indices.Length>indexCapacity)
            {
                indexCapacity=math.ceilpow2(indices.Length);
                mesh.SetIndexBufferParams(indexCapacity,IndexFormat.UInt32);
            }
            const MeshUpdateFlags flags=MeshUpdateFlags.DontRecalculateBounds|MeshUpdateFlags.DontValidateIndices;
            mesh.SetVertexBufferData(vertices.AsArray(),0,0,vertices.Length,0,flags);
            mesh.SetIndexBufferData(indices.AsArray(),0,0,indices.Length,flags);
            mesh.subMeshCount=1;
            mesh.SetSubMesh(0, new SubMeshDescriptor(0,indices.Length) {
                vertexCount=vertices.Length, bounds=bounds
            },flags);
            mesh.bounds=bounds;
        }

        public void Dispose()
        {
            if (bins.IsCreated) bins.Dispose();
            if (spans.IsCreated) spans.Dispose();
            if (ids.IsCreated) ids.Dispose();
            if (density.IsCreated) density.Dispose();
            extent.Dispose();
            indices.Dispose();
            vertices.Dispose();
            sources.Dispose();
            if(renderer)UnityEngine.Object.Destroy(renderer.gameObject);
            UnityEngine.Object.Destroy(mesh);
        }

        // Union by size over actual indexed triangles. Unreferenced vertices
        // stay at zero, roots store a negative size, and links are one-based.
        [BurstCompile]
        struct Connectivity : IJob
        {
            public NativeList<int> triangles;
            [ReadOnly] public NativeArray<Vertex> positions;
            public NativeArray<int> parents;
            public NativeArray<float> volumes;

            int Root(int index)
            {
                int v=index+1;
                if (parents[v]==0) parents[v]=-1;
                while (parents[v]>0)
                {
                    int p=parents[v];
                    if (parents[p]>0) parents[v]=parents[p];
                    v=p;
                }
                return v;
            }

            int Join(int a,int b)
            {
                if (a==b) return a;
                if (parents[a]>parents[b]) { int t=a; a=b; b=t; }
                parents[a]+=parents[b];
                parents[b]=a;
                return a;
            }

            public void Execute()
            {
                int count=positions.Length;
                for (int v=1;v<=count;v++) parents[v]=0;
                for (int i=0;i<triangles.Length;i+=3)
                {
                    int root=Join(Root(triangles[i]),Root(triangles[i+1]));
                    Join(root,Root(triangles[i+2]));
                }
                int groups=0;
                for (int v=1;v<=count;v++) if (parents[v]<0) groups++;
                parents[0]=groups;
                if(groups<2) return;
                // At most one vertex per cell. The scalar grid has room for a
                // one-based volume accumulator per root after polygonisation.
                for(int i=1;i<=count;i++) if(parents[i]<0) volumes[i]=0;
                for(int i=0;i<triangles.Length;i+=3)
                {
                    int a=triangles[i], root=Root(a);
                    float3 p=positions[root-1].p;
                    float3 u=positions[a].p-p, v=positions[triangles[i+1]].p-p, w=positions[triangles[i+2]].p-p;
                    volumes[root]+=math.dot(u,math.cross(v,w));
                }
                int keep=0;
                for(int i=0;i<triangles.Length;i+=3)
                {
                    if(volumes[Root(triangles[i])]<0) continue;
                    triangles[keep++]=triangles[i];
                    triangles[keep++]=triangles[i+1];
                    triangles[keep++]=triangles[i+2];
                }
                triangles.ResizeUninitialized(keep);
                for(int i=1;i<=count;i++) if(parents[i]<0 && volumes[i]<0) parents[0]--;
            }
        }

        [BurstCompile(FloatMode=FloatMode.Fast)]
        struct Reconstruct : IJob
        {
            public float3 origin;
            public float step;
            public int3 size, band;
            [ReadOnly] public NativeArray<Source> sources;
            public NativeArray<float> density;
            public NativeArray<int> ids, bins;
            public NativeArray<int2> spans;
            public NativeList<Vertex> vertices;
            public NativeList<int> indices;
            public NativeArray<float3> extent;
            float3 low, high;

            int Bucket(int x,int y,int z) => (x+band.x*(y+band.y*z))*(sources.Length+1);

            // Deposit only in rows intersecting a particle. Each 8^3 brick keeps
            // the local source list for evaluating analytic normals at crossings.
            void Splat(int index)
            {
                Source s=sources[index];
                int3 first=math.max(1,(int3)math.floor((s.p-s.range-origin)/step));
                int3 last=math.min(size-2,(int3)math.ceil((s.p+s.range-origin)/step));
                if (math.any(last<first)) return;
                int3 lo=(first-1)/Bin, hi=last/Bin;
                for(int z=lo.z;z<=hi.z;z++)
                for(int y=lo.y;y<=hi.y;y++)
                for(int x=lo.x;x<=hi.x;x++)
                {
                    int b=Bucket(x,y,z);
                    int count=bins[b]+1;
                    bins[b+count]=index;
                    bins[b]=count;
                }
                float3 offset=origin-s.p;
                for(int z=first.z;z<=last.z;z++)
                {
                    float dz=offset.z+z*step;
                    float fz=1-dz*dz*s.invSquare.z;
                    for(int y=first.y;y<=last.y;y++)
                    {
                        float dy=offset.y+y*step;
                        float f=fz-dy*dy*s.invSquare.y;
                        if(f<=0) continue;
                        float width=math.sqrt(f)*s.range.x;
                        int a=math.max(first.x,(int)math.ceil((-offset.x-width)/step));
                        int b=math.min(last.x,(int)math.floor((-offset.x+width)/step));
                        int row=z*size.y+y;
                        var span=spans[row];
                        spans[row]=new int2(math.min(span.x,a-1),math.max(span.y,b));
                        int k=row*size.x;
                        for(int x=a;x<=b;x++)
                        {
                            float dx=offset.x+x*step;
                            float h=f-dx*dx*s.invSquare.x;
                            density[k+x]+=s.weight*h*h*h;
                        }
                    }
                }
            }

            // Four parallel edges. Components of the result are the sum of
            // crossing fractions, the two transverse sums, and the edge count.
            static float4 Crossings(float4 a,float4 b)
            {
                bool4 crosses=(a>=Iso)!=(b>=Iso);
                float4 on=math.select(0f,1f,crosses);
                float4 t=(Iso-a)/math.select(1f,b-a,crosses);
                return new float4(math.dot(t,on),on.y+on.w,on.z+on.w,math.csum(on));
            }

            void Emit(float3 p,float3 corner,int b)
            {
                float3 gradient=0;
                float2 uv=0;
                float sum=0;
                int stop=b+bins[b];
                for (int j=b+1;j<=stop;j++)
                {
                    Source s=sources[bins[j]];
                    float3 d=p-s.p;
                    float h=1-math.dot(d*d,s.invSquare);
                    if (h<=0) continue;
                    float w=s.weight*h*h;
                    gradient+=d*s.invSquare*w;
                    uv+=s.uv*(w*h);
                    sum+=w*h;
                }
                // A bounded Newton correction removes grid swell. The derivative
                // of this kernel is -6 * gradient. Keep each vertex in its own cell.
                float3 offset=gradient*((sum-Iso)/(6*math.max(1e-7f,math.lengthsq(gradient))));
                p=math.clamp(p+offset,corner,corner+step);
                float3 normal=math.normalizesafe(gradient,new float3(0,-1,0));
                if (p.y<Floor)
                {
                    p.y=Floor;
                    normal=new float3(0,-1,0);
                }
                low=math.min(low,p);
                high=math.max(high,p);
                vertices.Add(new Vertex{p=p,n=normal,uv=uv/math.max(.0001f,sum)});
            }

            void Quad(int here,int b,int c,int d,bool inside)
            {
                if (!inside) {int temp=b;b=d;d=temp;}
                indices.Add(here);indices.Add(b);indices.Add(c);
                indices.Add(here);indices.Add(c);indices.Add(d);
            }

            public void Execute()
            {
                int plane=size.x*size.y;
                int rows=size.y*size.z;
                for(int i=0;i<plane*size.z;i++) density[i]=0;
                for(int i=0;i<rows;i++) spans[i]=new int2(size.x,-1);
                for(int i=0;i<band.x*band.y*band.z;i++) bins[i*(sources.Length+1)]=0;
                for(int i=0;i<sources.Length;i++) Splat(i);

                // Surface nets. Every crossed edge is served by exactly four cells
                // and is emitted once by the last of those cells in scan order.
                // Two rolling planes are sufficient for all three neighbours.
                low=new float3(float.MaxValue);
                high=-low;
                int sy=size.x;
                for(int z=0;z<size.z-1;z++)
                for(int y=0;y<size.y-1;y++)
                {
                    int row=z*size.y+y;
                    int2 a=spans[row],b=spans[row+1],c=spans[row+size.y],d=spans[row+size.y+1];
                    int first=math.min(math.min(a.x,b.x),math.min(c.x,d.x));
                    int last=math.max(math.max(a.y,b.y),math.max(c.y,d.y));
                    if(first>last)continue;
                    int k=row*sy+first;
                    float4 left=new(density[k],density[k+sy],density[k+plane],density[k+plane+sy]);
                    for(int x=first;x<=last;x++)
                    {
                        k++;
                        float4 right=new(density[k],density[k+sy],density[k+plane],density[k+plane+sy]);
                        float4 l=left;
                        left=right;
                        bool4 u=l>=Iso,v=right>=Iso;
                        if(!math.any(u|v)||math.all(u&v))continue;
                        float4 pos=Crossings(l,right)
                            +Crossings(new float4(l.x,right.x,l.z,right.z),new float4(l.y,right.y,l.w,right.w)).yxzw
                            +Crossings(new float4(l.x,right.x,l.y,right.y),new float4(l.z,right.z,l.w,right.w)).yzxw;
                        float3 corner=origin+step*new float3(x,y,z);
                        int here=vertices.Length;
                        Emit(corner+pos.xyz*(step/pos.w),corner,Bucket(x/Bin,y/Bin,z/Bin));
                        int now=(z&1)*plane+y*sy+x;
                        int prev=((z+1)&1)*plane+y*sy+x;
                        ids[now]=here;
                        if(u.x!=v.x) Quad(here,ids[now-sy],ids[prev-sy],ids[prev],u.x);
                        if(u.x!=u.y) Quad(here,ids[prev],ids[prev-1],ids[now-1],u.x);
                        if(u.x!=u.z) Quad(here,ids[now-1],ids[now-1-sy],ids[now-sy],u.x);
                    }
                }
                extent[0]=low;
                extent[1]=high;
            }
        }
    }
}
