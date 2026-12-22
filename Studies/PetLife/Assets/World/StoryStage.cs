using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;
using Object=UnityEngine.Object;

namespace AlienPet.Abyss
{
    // Share the portrait camera and the live Pet Life rig. A move between
    // sets changes only the backdrop. The pet never becomes a screen sprite.
    internal sealed partial class StoryStage : IDisposable
    {
        readonly Transform root, impact, closeup, actor, vessel;
        readonly Material paint, glow;
        readonly List<Mesh> meshes=new();
        readonly StoryCrater crater;
        readonly StoryScientist scientist;
        readonly GameObject field, lab;
        static readonly int LightId=Shader.PropertyToID("_Light");
        const float Units=1600;
        static Vector3 V(float x,float y,float z=0)=>new(x,y,z);
        static float Ease(float t,float a,float b)=>SmoothStep(0,1,InverseLerp(a,b,t));

        internal Transform Pivot(Transform parent,string name)
        {
            Transform node=new GameObject(name){layer=26}.transform;
            node.SetParent(parent,false);
            return node;
        }
        internal Transform Part(Transform parent,string label,StoryMesh mesh,bool additive=false)
        {
            var node=Pivot(parent,label);
            var geometry=mesh.Upload(label);
            meshes.Add(geometry);
            node.gameObject.AddComponent<MeshFilter>().sharedMesh=geometry;
            var view=node.gameObject.AddComponent<MeshRenderer>();
            view.sharedMaterial=additive?glow:paint;
            view.shadowCastingMode=ShadowCastingMode.Off;
            view.receiveShadows=false;
            view.lightProbeUsage=LightProbeUsage.Off;
            view.reflectionProbeUsage=ReflectionProbeUsage.Off;
            return node;
        }

        internal StoryStage(Camera camera,Shader shader)
        {
            root=Pivot(camera.transform,"First signal");
            root.localScale=Vector3.one/Units;
            paint=new Material(shader){name="Expedition"};
            glow=new Material(paint){name="Airlight",renderQueue=3020};
            glow.SetInt("_Dst",(int)BlendMode.One);
            glow.SetInt("_Write",0);
            impact=Pivot(root,"Impact");
            crater=new StoryCrater(this,impact);
            closeup=Pivot(root,"Encounter");
            actor=Pivot(closeup,"Biologist");
            scientist=new StoryScientist(this,actor);
            right.Root=Pivot(closeup,"Right arm");
            right.Hand=Pivot(right.Root,"Open palm");
            Glove();
            left=right.Mirror(closeup);
            vessel=Pivot(closeup,"Specimen tube");
            TubeSet();
            field=Backdrop(false);
            lab=Backdrop(true);
        }

        const float TubePlane=-210, CatchPlane=-205;
        internal static float Seat(float t){
            if(t>=8.16f)return 88+43*Ease(t,8.16f,9.42f)-17*Ease(t,9.5f,10.03f);
            float dip=Ease(t,5.8f,6.23f)*(1-Ease(t,6.23f,6.58f));
            return -103-16*dip+3*Sin(3*(t-6));
        }
        float bodyDepth;
        internal static float FollowDrop(float seconds)=>Ease(seconds,10.26f,10.84f);

        internal void Place(Transform body,float x,float y)
        {
            body.SetPositionAndRotation(root.TransformPoint(V(x-195,422-y,bodyDepth)),Quaternion.identity);
        }

        internal void Frame(float t)
        {
            Rect safe=Screen.safeArea;
            float zoom=Max(.01f,Min(safe.width/390,safe.height/844));
            root.localPosition=V((safe.center.x-Screen.width*.5f)/zoom,(safe.center.y-Screen.height*.5f)/zoom,1120)/Units;
            bool wide=t<5.8f;
            if(impact.gameObject.activeSelf!=wide)impact.gameObject.SetActive(wide);
            if(closeup.gameObject.activeSelf==wide)closeup.gameObject.SetActive(!wide);
            float fire=Ease(t,1.56f,1.76f)*(1-Ease(t,1.79f,2.9f));
            paint.SetVector(LightId,new Vector4(1-Ease(t,7.95f,8.4f),fire,0,0));
            if(wide){crater.Pose(t,false);return;}
            bool inside=t>=8.16f;
            if(field.activeSelf==inside)field.SetActive(!inside);
            if(lab.activeSelf!=inside)lab.SetActive(inside);
            if(vessel.gameObject.activeSelf!=inside)vessel.gameObject.SetActive(inside);

            float lift=Ease(t,8.16f,9.42f), tip=Ease(t,9.33f,10.1f);
            float track=FollowDrop(t);
            bodyDepth=inside?TubePlane:CatchPlane;
            float size=inside?.72f-.034f*lift:.96f+.05f*Ease(t,5.8f,8.1f);
            actor.localPosition=inside?V(0,116+44*lift+178*track,65):V(0,7,46);
            actor.localRotation=Quaternion.identity;
            actor.localScale=Vector3.one*size;
            float blink=Max(Ease(t,6.18f,6.26f)*(1-Ease(t,6.26f,6.41f)),Ease(t,7.94f,8.12f)*(1-Ease(t,8.15f,8.34f)));
            scientist.Pose(t-5.8f,.16f+.84f*Ease(t,6.05f,7.27f)-.38f*tip,blink,0,inside?-.48f-.43f*tip:-.68f);
            float cradle=Ease(t,6.12f,6.46f)*(1-Ease(t,6.46f,7.3f));
            Cup(right,t,size,track,cradle);
            Cup(left,t,size,track,cradle);
            vessel.localPosition=V(0,14+17*lift+389*track,TubePlane);
            vessel.localScale=Vector3.one*(.74f+1.31f*track);
        }

        public void Dispose()
        {
            root.gameObject.SetActive(false);
            crater.Dispose();
            foreach(var mesh in meshes)Object.Destroy(mesh);
            Object.Destroy(paint);Object.Destroy(glow);Object.Destroy(root.gameObject);
        }
    }
}
