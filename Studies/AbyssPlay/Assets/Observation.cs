using UnityEngine;
using UnityEngine.UI;
using static UnityEngine.Mathf;
using GravityBox.Venom;

namespace AlienPet.Abyss
{
    // Two cameras see the exact same game tick from the same position at
    // identical magnification. Only the rendering layer differs.
    internal sealed class Observation
    {
        readonly Canvas canvas;
        readonly Camera[] cams=new Camera[2];
        readonly RawImage[] panels=new RawImage[2];
        readonly Text[] labels=new Text[2];
        readonly RenderTexture[] surfaces=new RenderTexture[2];
        static float Unit=>Min(Screen.safeArea.width/360,Screen.safeArea.height/640);
        public static float Height=>Floor(97*Unit);
        public Observation(Transform root){
            canvas=new GameObject("A/B monitor",typeof(Canvas)).GetComponent<Canvas>();
            canvas.renderMode=RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder=117;
            var font=Resources.Load<Font>("COgheUI/ManropeBold")??Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            for(int i=0;i<2;i++){
                var cam=cams[i]=new GameObject("Detail "+i,typeof(Camera)).GetComponent<Camera>();
                cam.transform.SetParent(root,false);
                cam.orthographic=true;
                cam.nearClipPlane=.02f;cam.farClipPlane=1;
                cam.clearFlags=CameraClearFlags.SolidColor;
                cam.backgroundColor=new Color(.106f,.245f,.27f);
                cam.cullingMask=1<<(i==0?GameSkin.ShellLayer:GameSkin.LiquidLayer);
                cam.depth=-10+i;
                cam.allowHDR=false;
                cam.targetTexture=surfaces[i]=new RenderTexture(512,272,24,RenderTextureFormat.ARGB32){
                    name="Detail "+i, antiAliasing=2,filterMode=FilterMode.Bilinear
                };
                var view=panels[i]=new GameObject("Glass",typeof(RectTransform),typeof(RawImage)).GetComponent<RawImage>();
                view.rectTransform.SetParent(canvas.transform,false);
                view.rectTransform.anchorMin=view.rectTransform.anchorMax=Vector2.zero;
                view.texture=surfaces[i];view.raycastTarget=false;
                var label=labels[i]=new GameObject("Label",typeof(RectTransform),typeof(Text)).GetComponent<Text>();
                var rect=label.rectTransform;rect.SetParent(view.transform,false);
                rect.anchorMin=rect.anchorMax=rect.pivot=Vector2.up;
                label.text=i==0?"A":"B";label.alignment=TextAnchor.MiddleCenter;
                label.font=font;label.raycastTarget=false;
            }
        }
        public void Draw(Cloud c,GameSkin a,GameSkin b,bool liquid,bool visible){
            if(canvas.enabled!=visible)canvas.enabled=visible;
            var view=c.Game.Owner.View.transform;
            var lo=Vector2.zero;var hi=Vector2.zero;
            if(visible){
                a.Fit(c.Mid,view.right,view.up,ref lo,ref hi);
                b.Fit(c.Mid,view.right,view.up,ref lo,ref hi);
            }
            Vector2 mid=(lo+hi)*.5f, size=hi-lo;
            var focus=c.Mid+view.right*mid.x+view.up*mid.y;
            float ortho=Max(.037f,Max(size.x*272/512,size.y)*.56f);
            for(int i=0;i<2;i++){
                var cam=cams[i];
                cam.enabled=visible;
                if(!visible)continue;
                float u=Unit;
                var box=panels[i].rectTransform;
                box.anchoredPosition=new Vector2(Screen.safeArea.center.x+(i==0?-89:89)*u,Screen.safeArea.yMax-CompareBar.Height-Height*.5f);
                box.sizeDelta=new Vector2(176*u,93.5f*u);
                labels[i].fontSize=RoundToInt(13*u);
                labels[i].rectTransform.sizeDelta=Vector2.one*(25*u);
                labels[i].color=liquid==(i==1)?new Color(1,.83f,.46f):new Color(.83f,.94f,.94f);
                var rotation=view.rotation;
                cam.orthographicSize=ortho;
                cam.transform.SetPositionAndRotation(focus-rotation*Vector3.forward*.47f,rotation);
            }
        }
        public void Dispose(){
            if(canvas)Object.Destroy(canvas.gameObject);
            for(int i=0;i<2;i++){
                if(cams[i])cams[i].targetTexture=null;
                if(surfaces[i]){surfaces[i].Release();Object.Destroy(surfaces[i]);}
            }
        }
    }

    internal sealed class Nodes
    {
        const int Capacity=32+496;
        readonly Vector3[] pos=new Vector3[Capacity*4];
        readonly Vector2[] uv=new Vector2[Capacity*4];
        readonly int[] tris=new int[Capacity*6];
        readonly Color32[] colors=new Color32[Capacity*4];
        readonly Mesh mesh;
        readonly Material ink;
        readonly MeshRenderer renderer;
        int count;
        public Nodes(Transform parent,Shader material){
            var go=new GameObject("32 real bodies",typeof(MeshFilter),typeof(MeshRenderer));
            go.transform.SetParent(parent,false);
            renderer=go.GetComponent<MeshRenderer>();
            renderer.sharedMaterial=ink=new Material(material);
            mesh=new Mesh();mesh.MarkDynamic();
            go.GetComponent<MeshFilter>().sharedMesh=mesh;
            for(int i=0;i<Capacity;i++){
                int k=i*4,j=i*6;
                tris[j]=k;tris[j+1]=k+1;tris[j+2]=k+2;tris[j+3]=k+2;tris[j+4]=k+1;tris[j+5]=k+3;
            }
        }
        void Quad(Vector3 p,Vector3 x,Vector3 y,Color32 c,bool dot){
            int k=count++*4;
            pos[k]=p-x-y;pos[k+1]=p-x+y;pos[k+2]=p+x-y;pos[k+3]=p+x+y;
            for(int j=0;j<4;j++){
                colors[k+j]=c;
                uv[k+j]=!dot?Vector2.zero:new Vector2(j<2?-1:1,(j&1)==0?-1:1);
            }
        }
        public void Draw(Cloud c,bool show){
            renderer.enabled=show;
            if(!show)return;
            var game=c.Game;var m=game.Matter;var cam=game.Owner.View.transform;
            count=0;
            foreach(var link in m.Bonds){
                var a=m.Bodies[link.A].transform.position;var b=m.Bodies[link.B].transform.position;
                Quad((a+b)*.5f,(b-a)*.5f,Vector3.Cross(b-a,cam.forward).normalized*.00067f,new Color32(38,105,118,85),false);
            }
            for(int i=0;i<32;i++)
                Quad(m.Bodies[i].transform.position,cam.right*.0046f,cam.up*.0046f,
                    game.Motion.HasGrip(i)?new Color32(255,156,44,255):new Color32(62,235,231,255),true);
            mesh.Clear(false);
            mesh.SetVertices(pos,0,count*4);mesh.SetUVs(0,uv,0,count*4);
            mesh.SetColors(colors,0,count*4);
            mesh.SetTriangles(tris,0,count*6,0,true);
        }
        public void Dispose(){Object.Destroy(ink);Object.Destroy(mesh);}
    }
}
