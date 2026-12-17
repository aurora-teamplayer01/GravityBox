using System;
using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;

namespace AlienPet.Abyss
{
    // One pin in the puddle and eight soft points. The distal points can
    // cradle the apple, follow a fingertip, or be pulled away from the pose.
    // Only the solved positions are used for the skin and the debug view.
    internal sealed class LiquidArm : IDisposable
    {
        const int Nodes=8, Around=18, Steps=8, Rows=Nodes*Steps;
        const int Stride=Around+1;
        readonly GameObject item;
        readonly Mesh mesh;
        readonly Vector3[] p=new Vector3[Nodes+1], v=new Vector3[Nodes+1],
            old=new Vector3[Nodes+1], pose=new Vector3[Nodes+1], previousPose=new Vector3[Nodes+1];
        readonly float[] length=new float[Nodes+1], thickness=new float[Nodes+1];
        readonly Vector3[] skin=new Vector3[Stride*(Rows+1)], normals=new Vector3[Stride*(Rows+1)];
        readonly Vector3[] centres=new Vector3[Rows+1];
        readonly Vector2[] circle=new Vector2[Stride];
        float clock;
        bool fresh=true;

        public Vector3 Root=>p[0];
        public int Count=>Nodes;
        public Vector3 Point(int index)=>p[index+1];
        public int Held {get;set;}=-1;
        public Vector3 Target {get;set;}

        public LiquidArm(Transform parent,Material ink)
        {
            item=new GameObject("Liquid arm",typeof(MeshFilter),typeof(MeshRenderer));
            item.transform.SetParent(parent,false);
            mesh=new Mesh {name="Ink strand"};mesh.MarkDynamic();
            var uv=new Vector2[skin.Length];
            var triangles=new int[Rows*Around*6];
            int k=0;
            for(int j=0;j<=Around;j++){
                float a=2*PI*j/Around;
                circle[j]=new(Cos(a),Sin(a));
                for(int i=0;i<=Rows;i++){
                    int m=i*Stride+j;
                    uv[m]=new((float)j/Around,(float)i/Rows);
                    if(i==Rows||j==Around)continue;
                    triangles[k++]=m;triangles[k++]=m+1;triangles[k++]=m+Stride;
                    triangles[k++]=m+Stride;triangles[k++]=m+1;triangles[k++]=m+1+Stride;
                }
            }
            mesh.vertices=skin;mesh.uv=uv;mesh.triangles=triangles;
            item.GetComponent<MeshFilter>().sharedMesh=mesh;
            var render=item.GetComponent<MeshRenderer>();
            render.sharedMaterial=ink;
            render.shadowCastingMode=ShadowCastingMode.Off;
            render.receiveShadows=false;
            render.lightProbeUsage=LightProbeUsage.Off;
            render.reflectionProbeUsage=ReflectionProbeUsage.Off;
        }

        public void Dispose()
        {
            UnityEngine.Object.Destroy(mesh);
            UnityEngine.Object.Destroy(item);
        }

        public void Reset()
        {
            fresh=true;Held=-1;clock=0;
        }

        // Spread the grip across four points, passing from behind the lower
        // edge around the right shoulder of the fruit to the facing surface.
        static Vector3 Grip(int i,Vector3 root,Vector3 fruit)
        {
            switch(i){
                case 4:return fruit+new Vector3(.120f,-.232f,-.139f);
                case 5:return fruit+new Vector3(.294f,-.074f,-.111f);
                case 6:return fruit+new Vector3(.255f, .111f,-.149f);
                case 7:return fruit+new Vector3(.102f, .144f,-.236f);
                case 8:return fruit+new Vector3(-.042f,.011f,-.293f);
            }
            float u=i*.25f;
            var toFruit=fruit+new Vector3(.12f,-.232f,-.139f)-root;
            return root+new Vector3(toFruit.x*u,toFruit.y*u*u,toFruit.z*(2-u)*u);
        }

        void SetPose(Vector3 foot,Vector3 fruit,float grasp,Vector3 reach,float squash)
        {
            var root=pose[0]=foot+new Vector3(-.15f,.065f,-.085f);
            var span=reach-root;
            float flatten=Lerp(1,.22f,squash);
            for(int i=1;i<=Nodes;i++){
                float u=i/(float)Nodes;
                float arch=Sin(u*PI);
                float phase=clock*2.7f-u*4.9f;
                var free=root+new Vector3(
                    span.x*u*(1+.36f*(1-u))+.037f*Sin(phase)*arch,
                    flatten*span.y*u*u+.038f*Cos(phase)*arch,
                    span.z*u*(1.82f-.82f*u)-.08f*arch);
                var target=Vector3.Lerp(free,Grip(i,root,fruit),grasp);
                target.y=Max(target.y,.048f);
                pose[i]=target;
                length[i]=Max(.06f,(pose[i]-pose[i-1]).magnitude);
            }
        }

        void Solve(float dt,float alpha,float grasp)
        {
            int held=Held+1;
            p[0]=Vector3.Lerp(previousPose[0],pose[0],alpha);
            for(int i=1;i<=Nodes;i++){
                var anchor=Vector3.Lerp(previousPose[i],pose[i],alpha);
                float contact=grasp*SmoothStep(0,1,(i-2)*.5f);
                float follow=Lerp(i==Nodes?.52f:.12f,.91f,contact);
                float spring=Lerp(164,780,contact)+(i==Nodes?180:0);
                float damping=Lerp(11.7f,33,contact);
                if(i==held){
                    anchor=Target;
                    follow=0;
                    spring=2200;damping=62;
                }
                // Advect supported parts with the moving apple. The loose
                // part has more inertia and trails behind when changing hand.
                p[i]+=(pose[i]-previousPose[i])*(follow*dt/frameTime);
                old[i]=p[i];
                v[i]+=(anchor-p[i])*spring*dt;
                v[i]*=Exp(-dt*damping);
                p[i]+=v[i]*dt;
            }
            // Alternating projections redistribute stretch rather than
            // letting one over-long link pull a spike out of the puddle.
            for(int pass=0;pass<5;pass++)for(int j=1;j<=Nodes;j++){
                int i=pass%2==0?j:Nodes+1-j;
                var d=p[i]-p[i-1];
                float r=d.magnitude,rest=length[i];
                if(r<1e-6f)continue;
                float limit=held>0?1.63f:1.13f;
                float desired=Clamp(r,rest*.64f,rest*limit);
                float w1=i==1?0:i-1==held?.055f:1;
                float w2=i==held?.055f:1;
                var correction=d*((r-desired)/(r*(w1+w2)));
                p[i-1]+=correction*w1;
                p[i]-=correction*w2;
            }
            for(int i=1;i<=Nodes;i++){
                p[i].y=Max(.037f,p[i].y);
                v[i]=Vector3.ClampMagnitude((p[i]-old[i])/dt,8);
            }
        }

        float frameTime;
        public void Draw(Vector3 foot,Vector3 fruit,float grasp,Vector3 reach,float dt,float squash)
        {
            frameTime=Clamp(dt,0,.08f);
            clock+=frameTime;
            squash=Clamp01(squash);grasp=Clamp01(grasp);
            SetPose(foot,fruit,grasp,reach,squash);
            if(fresh){
                Array.Copy(pose,p,p.Length);
                Array.Clear(v,0,v.Length);
                fresh=false;
            }else if(frameTime>0){
                int steps=CeilToInt(frameTime*120);
                for(int i=1;i<=steps;i++)Solve(frameTime/steps,i/(float)steps,grasp);
            }
            Array.Copy(pose,previousPose,pose.Length);
            Skin(grasp,squash);
        }

        void Skin(float grasp,float squash)
        {
            // Hermite interpolation on the solved strand only. Limit both
            // handles by the current chord to avoid loops in a tight fold.
            for(int i=0;i<Nodes;i++){
                var a=p[i];var b=p[i+1];var chord=b-a;
                float span=chord.magnitude;
                Vector3 tangentA=i==0?chord:Vector3.ClampMagnitude((b-p[i-1])*.5f,span);
                Vector3 tangentB=i==Nodes-1?chord:Vector3.ClampMagnitude((p[i+2]-a)*.5f,span);
                thickness[i]=Sqrt(Clamp(length[i+1]/Max(span,.001f),.45f,1.36f));
                for(int j=0;j<Steps;j++){
                    float t=j/(float)Steps;
                    centres[i*Steps+j]=a+t*(tangentA+t*(3*chord-2*tangentA-tangentB+t*(tangentA+tangentB-2*chord)));
                }
            }
            centres[Rows]=p[Nodes];thickness[Nodes]=thickness[Nodes-1];
            var tangent=Vector3.forward;
            var normal=Vector3.up;
            for(int i=0;i<=Rows;i++){
                float t=i/(float)Rows;
                var d=centres[Min(i+1,Rows)]-centres[Max(0,i-1)];
                if(d.sqrMagnitude>1e-9f)tangent=d.normalized;
                normal-=tangent*Vector3.Dot(normal,tangent);
                if(normal.sqrMagnitude<.00001f)
                    normal=Vector3.Cross(tangent,Abs(tangent.z)<.85f?Vector3.forward:Vector3.right);
                normal.Normalize();
                var binormal=Vector3.Cross(tangent,normal);
                int l=Min(Nodes-1,i/Steps);
                float flow=Lerp(thickness[l],thickness[l+1],t*Nodes-l);
                float contact=SmoothStep(0,1,(t-.28f)*3.0f);
                float radius=.022f+.149f*Pow(1-t,3)+grasp*.071f*Sin(PI*t);
                radius+=.044f*(1-grasp)*SmoothStep(0,1,(t-.81f)*8.1f);
                float cap=SmoothStep(0,1,(t-.93f)/.07f);
                radius*=flow*SmoothStep(0,1,8*t)*Sqrt(1-cap);
                float flat=1-.64f*squash*(1-grasp*contact);
                for(int j=0;j<=Around;j++){
                    int k=i*Stride+j;
                    Vector3 n=normal*circle[j].x+binormal*circle[j].y;
                    var offset=n*radius;
                    offset.y*=flat;
                    var point=centres[i]+offset;
                    point.y=Max(.007f,point.y);
                    skin[k]=point;
                    n.y/=flat;
                    normals[k]=(n*(1-cap)+tangent*cap).normalized;
                }
            }
            mesh.vertices=skin;
            mesh.normals=normals;
            mesh.RecalculateBounds();
        }
    }
}
