using System;
using GravityBox.Venom;
using UnityEngine;
using UnityEngine.UI;
using static UnityEngine.Mathf;

namespace AlienPet.Abyss
{
    // A presentation layer only. Touches still go to the Slime room's own controls.
    internal sealed class RoomHud : IDisposable
    {
        static readonly Color Paper = new Color32(255,253,244,255);
        static readonly Color Panel = new Color32(231,239,234,255);
        static readonly Color Teal = new Color32(32,113,110,255);
        static readonly Color Ink = new Color32(35,67,75,255);
        static readonly Color Line = new Color32(116,151,151,128);
        static readonly Color Amber = new Color32(255,216,147,255);
        readonly VenomCampaign game;
        readonly Canvas canvas;
        readonly Text[] text = new Text[8];
        readonly RoomPlate plate;
        readonly Transform oldMessage;
        readonly TextMesh exitHint;
        readonly int room;
        readonly string title, hint;
        COgheSlimeControl.HudLayout layout;
        Rect safe;
        float top = -1;
        int status = -1;

        public RoomHud(VenomCampaign game)
        {
            this.game = game;
            room = game.Definition.Order;
            title = room==1 ? "S1 · Glass House" : room==2 ? "S5 · Narrow Passage" : "S6 · Spring Wall";
            hint = room==1 ? "Pull back and release to reach the exit."
                 : room==2 ? "Aim low to squeeze through the gaps."
                 : "Bounce off green to reach the exit below.";
            var camera = game.Owner.View.transform;
            exitHint=camera.Find("Slime navigation/Exit arrow label")?.GetComponent<TextMesh>();
            var old = camera.Find("Slime HUD (camera space)");
            if(old) {
                oldMessage = old.Find("Message");
                foreach (var r in old.GetComponentsInChildren<Renderer>(true)) r.forceRenderingOff=true;
            }
            canvas = new GameObject("Room controls",typeof(Canvas)).GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder=110;
            var obj=new GameObject("Room panel",typeof(RectTransform),typeof(CanvasRenderer));
            var rt=(RectTransform)obj.transform;
            rt.SetParent(canvas.transform,false);
            rt.anchorMin=rt.pivot=Vector2.zero;
            rt.anchorMax=Vector2.one;
            rt.offsetMin=rt.offsetMax=Vector2.zero;
            plate=obj.AddComponent<RoomPlate>();
            plate.raycastTarget=false;
            plate.owner=this;
            var font=Resources.Load<Font>("COgheUI/ManropeBold");
            if(!font)font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            for(int i=0;i<text.Length;i++){
                var t=new GameObject("Label "+i,typeof(RectTransform),typeof(CanvasRenderer),typeof(Text)).GetComponent<Text>();
                var rect=t.rectTransform;
                rect.SetParent(rt,false);
                rect.anchorMin=rect.anchorMax=Vector2.zero;
                t.font=font;
                t.alignment=TextAnchor.MiddleCenter;
                t.raycastTarget=false;
                t.horizontalOverflow=HorizontalWrapMode.Overflow;
                t.verticalOverflow=VerticalWrapMode.Overflow;
                text[i]=t;
            }
            Draw();
        }

        void Label(int i,Rect rect,string words,int size,Color tint)
        {
            var t=text[i];
            t.rectTransform.anchoredPosition=rect.center;
            t.rectTransform.sizeDelta=rect.size;
            t.fontSize=Max(1,RoundToInt(size*layout.Unit));
            t.color=tint;
            t.text=words;
            t.enabled=words!=null;
        }

        public void SetVisible(bool show)=>canvas.enabled=show;

        public void Draw()
        {
            if(exitHint && exitHint.gameObject.activeSelf)exitHint.text="EXIT";
            int next=game.Owner.Completed?1:game.Owner.Lost?2:game.Owner.Paused?3:
                oldMessage && oldMessage.gameObject.activeSelf ?
                (game.Slime.Toast?.StartsWith("Đang")==true?4:game.Slime.Toast?.StartsWith("Kéo")==true?5:6):0;
            if(safe==Screen.safeArea && top==COgheSlimeControl.ReservedTop && status==next)return;
            safe=Screen.safeArea;
            top=COgheSlimeControl.ReservedTop;
            status=next;
            layout=COgheSlimeControl.Layout(safe);
            Label(0,layout.Title,title,19,Ink);
            Label(1,layout.Goal,hint,13,Teal);
            Label(2,layout.Retry,"Retry",15,Ink);
            for(int i=0;i<3;i++)
                Label(i+3,layout.Room(i,3),i==0?"S1":i==1?"S5":"S6",14,i+1==room?Paper:Ink);
            Label(6,layout.Pause,status==1||status==2?null:status==3?"Resume":"Pause",15,Ink);
            string msg=status switch {
                1=>"Escaped!", 2=>"Try again", 3=>"Paused", 4=>"Land before launching again.",
                5=>"Pull back a little farther.", 6=>"Pull again to launch.", _=>null
            };
            Label(7,layout.Message,msg,status>3?15:21,status==1?Amber:Paper);
            plate.SetVerticesDirty();
        }

        internal void Paint(RoomPlate ui)
        {
            if(status<0)return;
            float u=layout.Unit;
            float y=layout.Play.yMax;
            ui.Box(new Rect(0,y,Screen.width,Screen.height-y),0,Panel);
            ui.Box(new Rect(0,0,Screen.width,layout.Play.yMin),0,Panel);
            ui.Box(new Rect(0,y,Screen.width,u),0,Line);
            ui.Box(new Rect(0,layout.Play.yMin-u,Screen.width,u),0,Line);
            void Button(Rect r,bool on=false)
            {
                ui.Box(r,12*u,Line);
                r.xMin+=u;r.xMax-=u;r.yMin+=u;r.yMax-=u;
                ui.Box(r,11*u,on?Teal:Paper);
            }
            Button(layout.Retry);
            for(int i=0;i<3;i++)Button(layout.Room(i,3),i+1==room);
            if(status!=1&&status!=2)Button(layout.Pause);
            if(status>0){
                var center=layout.Message.center;
                float w=(status>3?260:170)*u;
                ui.Box(new Rect(center.x-w/2,center.y-24*u,w,48*u),17*u,Ink);
            }
        }

        public void Dispose(){if(canvas)UnityEngine.Object.Destroy(canvas.gameObject);}
    }

    internal sealed class RoomPlate : MaskableGraphic
    {
        internal RoomHud owner;
        VertexHelper mesh;
        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();
            mesh=vh;
            owner?.Paint(this);
            mesh=null;
        }

        internal void Box(Rect r,float radius,Color color)
        {
            int root=mesh.currentVertCount;
            mesh.AddVert(r.center,color,Vector2.zero);
            int n=radius>0?8:1;
            for(int j=0;j<4*n;j++){
                int i=j/n;
                var p=new Vector2(i==0||i==3?r.xMax-radius:r.xMin+radius, i<2?r.yMax-radius:r.yMin+radius);
                float a=(i+(float)(j%n)/Max(n-1,1))*.5f*PI;
                mesh.AddVert(p+new Vector2(Cos(a),Sin(a))*radius,color,Vector2.zero);
            }
            for(int i=0;i<4*n;i++)mesh.AddTriangle(root,root+1+i,root+1+(i+1)%(4*n));
        }
    }
}
