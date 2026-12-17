using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using static UnityEngine.Mathf;
using Object = UnityEngine.Object;

namespace AlienPet.Abyss
{
    // The monitor observes the exact same actor as the room camera.
    internal sealed class HybridPreview : IDisposable
    {
        static readonly Color Ink = new Color32(35,67,75,255);
        static readonly Color Paper = new Color32(255,253,244,255);
        static readonly Color Teal = new Color32(32,113,110,255);
        static readonly Color Amber = new Color32(255,216,147,255);
        static readonly Color Edge = new Color32(116,151,151,128);
        static readonly Color Shade = new Color32(34,67,66,29);
        static readonly string[] Names = { "E0", "E3", "E9", "X-ray", "Close-up" };
        static readonly Rect[] Hit = {
            new(6,104,50,48), new(56,104,50,48), new(106,104,50,48),
            new(162,104,72,48), new(240,104,112,48)
        };
        readonly Action<int> select;
        readonly bool evolution;
        int lastStage=-1;
        readonly Camera lens;
        readonly RenderTexture surface;
        readonly Canvas canvas;
        readonly HybridPanel sheet;
        readonly HybridLens image;
        readonly Text[] labels = new Text[5];
        readonly Text state;
        Rect safe;
        Vector2 origin;
        float scale;
        int form=-1;
        bool xray, visible, flowing;

        static float Unit(Rect r) => Max(.01f, Min(r.width/360, r.height/640));
        public static float Reserved(bool details) => Ceil((details ? 157 : 56)*Unit(Screen.safeArea));

        static T Add<T>(Transform parent, string name, Rect box) where T : Graphic
        {
            var obj=new GameObject(name,typeof(RectTransform),typeof(CanvasRenderer));
            var rt=(RectTransform)obj.transform;
            rt.SetParent(parent,false);
            rt.anchorMin=rt.anchorMax=rt.pivot=Vector2.zero;
            rt.anchoredPosition=box.position;
            rt.sizeDelta=box.size;
            var g=obj.AddComponent<T>();
            g.raycastTarget=false;
            return g;
        }

        public HybridPreview(Transform parent,Action<int> select,bool evolution=false)
        {
            this.select=select;this.evolution=evolution;
            lens=new GameObject("Live detail", typeof(Camera)).GetComponent<Camera>();
            lens.transform.SetParent(parent,false);
            lens.orthographic=true;
            lens.nearClipPlane=.02f;
            lens.farClipPlane=1;
            lens.clearFlags=CameraClearFlags.SolidColor;
            lens.backgroundColor=new Color(.09f,.22f,.255f);
            lens.cullingMask=1<<GameSkin.LiquidLayer;
            lens.depth=-10;
            lens.allowHDR=false;
            lens.enabled=false;
            // The panel is 348 x 100. Scale in whole 87 x 25 units so the
            // opt-in close-up keeps its aspect ratio at the mobile pixel cap.
            int units=AbyssBudget.Mobile?Clamp(AbyssBudget.PortraitPixels/87,4,7):12;
            lens.targetTexture=surface=new RenderTexture(87*units,25*units,24,RenderTextureFormat.ARGB32){
                name="Live close-up",antiAliasing=AbyssBudget.Economy?1:2,filterMode=FilterMode.Bilinear
            };
            lens.aspect=3.48f;
            canvas=new GameObject("Pet viewer",typeof(Canvas)).GetComponent<Canvas>();
            canvas.renderMode=RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder=120;
            sheet=Add<HybridPanel>(canvas.transform,"Control strip",new Rect(0,0,360,156));
            sheet.owner=this;
            image=Add<HybridLens>(sheet.transform,"Preview",new Rect(6,0,348,100));
            image.texture=surface;
            var font=Resources.Load<Font>("COgheUI/ManropeBold");
            if(!font)font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            Text Label(Transform p,string words,Rect rect,int size,Color tint)
            {
                var label=Add<Text>(p,words,rect);
                label.alignment=TextAnchor.MiddleCenter;
                label.horizontalOverflow=HorizontalWrapMode.Overflow;
                label.verticalOverflow=VerticalWrapMode.Overflow;
                label.font=font;
                label.fontSize=size;
                label.text=words;
                label.color=tint;
                return label;
            }
            for(int i=0;i<5;i++){
                var box=Hit[i];
                if(i==4)box.xMin+=19;
                labels[i]=Label(sheet.transform,Names[i],box,13,Ink);
            }
            if(evolution){
                labels[0].text="<";labels[0].fontSize=19;
                labels[1].text="Lab";
                labels[2].text=">";labels[2].fontSize=19;
            }
            state=Label(image.transform,"Rest",new Rect(14,71,68,22),11,Amber);
            state.alignment=TextAnchor.MiddleLeft;
            Layout();
        }

        void Layout()
        {
            safe=Screen.safeArea;
            canvas.scaleFactor=scale=Unit(safe);
            origin=new Vector2(safe.center.x-180*scale,safe.yMax-156*scale);
            sheet.rectTransform.anchoredPosition=origin/scale;
        }

        public void Tick()
        {
            if(safe!=Screen.safeArea)Layout();
            var pointer=Pointer.current;
            if(pointer==null || !pointer.press.wasPressedThisFrame)return;
            Vector2 p=(pointer.position.ReadValue()-origin)/scale;
            for(int i=0;i<Hit.Length;i++)
                if(Hit[i].Contains(p)){select(i+2);return;}
        }

        public void SetVisible(bool show)
        {
            canvas.enabled=show;
            lens.enabled=show && visible;
        }

        public void Draw(Cloud c,int stage,bool scan,bool details,float liquid,Vector3 exitOffset)
        {
            if(safe!=Screen.safeArea)Layout();
            int index=stage switch { 9 or 2 => 2, 3 or 1 => 1, _ => 0 };
            if(evolution)index=1;
            if(form!=index || xray!=scan || visible!=details){
                form=index;
                xray=scan;
                visible=details;
                lens.enabled=details;
                image.gameObject.SetActive(details);
                labels[3].color=scan?Paper:Ink;
                labels[4].color=details?Paper:Ink;
                sheet.SetVerticesDirty();
            }
            if(!details)return;
            // Hysteresis prevents the status blinking as the animal settles.
            bool moving=liquid > (flowing ? .35f : .65f);
            if(flowing!=moving || lastStage!=stage){
                lastStage=stage;flowing=moving;
                state.text=(evolution?"E"+stage+" · ":"")+(moving?"Flow":"Rest");
            }
            float t=SmoothStep(0,1,liquid);
            float height=stage==9?.066f:stage==3?.0575f:.052f;
            if(evolution)height=stage>=7 && !AbyssBudget.Baseline?.083f:stage>=6?.07f:stage>0?.065f:.057f;
            var focus=Vector3.Lerp(c.Base+c.Rotation*Vector3.up*height,c.Mid,t);
            var rotation=c.Game.Owner.View.transform.rotation;
            lens.orthographicSize=Lerp(stage==9?.082f:stage==3?.069f:.064f,.065f,t);
            if(evolution)lens.orthographicSize=Lerp(stage>=7 && !AbyssBudget.Baseline?.100f:stage>=6?.093f:stage>0?.084f:.071f,.065f,t);
            lens.transform.SetPositionAndRotation(focus+exitOffset-rotation*Vector3.forward*.47f,rotation);
        }

        internal void Paint(VertexHelper vh)
        {
            void Box(float x,float y,float w,float h,float r,Color color) =>
                HybridPanel.Rounded(vh,new Rect(x-w/2,y-h/2,w,h),r,color,false);
            void Tray(float x,float w){
                Box(x,126,w,40,13,Shade);
                Box(x,128,w,40,13,Edge);
                Box(x,128,w-2,38,12,Paper);
            }
            Tray(81,150);
            Tray(198,72);
            Tray(296,112);
            if(form>=0)Box(Hit[form].center.x,128,44,32,10,Amber);
            if(form!=1)Box(form==0?106:56,128,1.2f,15,.6f,Edge);
            if(xray)Box(198,128,66,32,10,Ink);
            if(visible)Box(296,128,106,32,10,Teal);
            var stroke=visible?Paper:Ink;
            Box(263,130,12,12,6,stroke);
            Box(263,130,8,8,4,visible?Teal:Paper);
            for(int i=0;i<5;i++)Box(267+i,126-i,2.4f,2.4f,1.2f,stroke);
        }

        public void Dispose()
        {
            if(canvas)Object.Destroy(canvas.gameObject);
            if(lens){
                lens.enabled=false;
                lens.targetTexture=null;
                Object.Destroy(lens.gameObject);
            }
            if(surface){surface.Release();Object.Destroy(surface);}
        }
    }

    internal sealed class HybridPanel : MaskableGraphic
    {
        internal HybridPreview owner;
        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();
            owner?.Paint(vh);
        }

        internal static void Rounded(VertexHelper vh,Rect box,float r,Color color,bool camera)
        {
            int root=vh.currentVertCount;
            vh.AddVert(box.center,color,new Vector2(.5f,.5f));
            const int steps=10;
            for(int j=0;j<4*steps;j++){
                int quadrant=j/steps;
                var center=new Vector2(quadrant==0||quadrant==3?box.xMax-r:box.xMin+r,
                    quadrant<2?box.yMax-r:box.yMin+r);
                float angle=(quadrant+(float)(j%steps)/(steps-1))*PI*.5f;
                var normal=new Vector2(Cos(angle),Sin(angle));
                for(int k=0;k<2;k++){
                    var p=center+normal*(r+(k==0?-.38f:.38f));
                    Color tint=camera?new Color(.62f,.74f,.8f):color;
                    if(k==1)tint.a=0;
                    vh.AddVert(p,tint,camera?Rect.PointToNormalized(box,p):Vector2.zero);
                }
            }
            for(int j=0;j<4*steps;j++){
                int a=root+1+j*2,b=root+1+(j+1)%(4*steps)*2;
                vh.AddTriangle(root,a,b);
                vh.AddTriangle(a,a+1,b);
                vh.AddTriangle(a+1,b+1,b);
            }
        }
    }

    internal sealed class HybridLens : RawImage
    {
        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();
            HybridPanel.Rounded(vh,rectTransform.rect,14,Color.white,true);
        }
    }
}
