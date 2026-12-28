using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.EnhancedTouch;
using Touch=UnityEngine.InputSystem.EnhancedTouch.Touch;
using static UnityEngine.Mathf;

namespace AlienPet.Abyss
{
    internal struct PetTouch
    {
        public float X,Y,DX,DY;
        public bool Down,Held,Up;
        public bool In(float x,float y,float w,float h)=>X>=x && X<=x+w && Y>=y && Y<=y+h;
        public float Distance(float x,float y)=>Sqrt((X-x)*(X-x)+(Y-y)*(Y-y));
    }

    // Coordinates are in the same portrait frame as the world camera. All
    // shapes share a single, reusable canvas mesh. Fonts share the atlas.
    internal sealed class PetSurface : MaskableGraphic
    {
        public Texture art;
        public override Texture mainTexture=>art?art:base.mainTexture;
        internal readonly List<UIVertex> points=new(10000);
        internal readonly List<int> indices=new(22000);
        protected override void OnPopulateMesh(VertexHelper helper){
            helper.Clear();
            helper.AddUIVertexStream(points,indices);
        }
    }

    internal sealed partial class PetUI
    {
        public static Color C(int hex,float alpha=1)=>new Color((hex>>16&255)/255f,(hex>>8&255)/255f,(hex&255)/255f,alpha);
        public static readonly Color White=C(0xeffbf6),Dim=C(0xa6c1c9),Mint=C(0x75f6d9),Navy=C(0x071929),Gold=C(0xffcc7b),Lilac=C(0xd8b6ff);
        public static Color Alpha(Color c,float amount){c.a*=Clamp01(amount);return c;}
        readonly Canvas canvas;
        readonly PetSurface sheet;
        readonly List<Text> labels=new(72);
        readonly Font bold,normal;
        int used;
        Vector2 last;
        bool dragging;
        int tracked=-1;
        public bool Interrupted {get;private set;}
        float unit,ox,oy;
        public float Unit=>unit;
        public PetUI(){
            EnhancedTouchSupport.Enable();
            canvas=new GameObject("Pet Life • UI",typeof(Canvas)).GetComponent<Canvas>();
            canvas.renderMode=RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder=310;
            var go=new GameObject("Ink",typeof(RectTransform),typeof(CanvasRenderer));
            var rt=(RectTransform)go.transform;
            rt.SetParent(canvas.transform,false);rt.anchorMin=rt.pivot=Vector2.zero;rt.anchorMax=Vector2.one;
            rt.offsetMin=rt.offsetMax=Vector2.zero;
            sheet=go.AddComponent<PetSurface>();sheet.raycastTarget=false;
            sheet.art=Resources.Load<Texture2D>("LabTools");
            if(!sheet.art)throw new System.InvalidOperationException("Pet Life atlas was not built");
            bold=Resources.Load<Font>("COgheUI/ManropeBold");
            normal=Resources.Load<Font>("COgheUI/Manrope");
            if(!normal)normal=bold;
        }
        public Rect Content {get;private set;}
        public float BannerY {get;private set;}
        public void Begin(bool reserveBanner=false,int pixels=0){
            var r=Screen.safeArea;
            // Reserve space before laying out either the camera or the HUD.
            // A 52-unit mock banner + a 16-unit non-interactive gutter.
            if(reserveBanner)r.yMin+=pixels>0?pixels+16*Min(r.width/390f,r.height/912f):68*Min(r.width/390f,r.height/912f);
            Content=r;
            unit=Max(.05f,Min(r.width/390f,r.height/844f));
            ox=r.center.x-195*unit;oy=r.center.y+422*unit;
            BannerY=(oy-Screen.safeArea.yMin)/unit-52;
            used=0; sheet.points.Clear();sheet.indices.Clear();
        }
        // Only transform the just-drawn snack. Coordinates used for input stay fixed.
        public int VertexMark=>sheet.points.Count;
        public void ShrinkAfter(int first,float x,float y,float scale){
            Vector3 center=Pixel(x,y);
            for(int i=first;i<sheet.points.Count;i++){
                var v=sheet.points[i];
                v.position=center+(v.position-center)*scale;
                sheet.points[i]=v;
            }
        }
        public Vector2 Pixel(float x,float y)=>new(ox+x*unit,oy-y*unit);
        public Vector2 Local(Vector2 p)=>new((p.x-ox)/unit,(oy-p.y)/unit);
        public void ResetPointer(){tracked=-1;dragging=false;last=default;}
        public PetTouch Input(){
            Interrupted=false;
            // A quick swipe can arrive entirely between two rendered frames.
            // Preserve the touch-down coordinate and never transfer ownership
            // to the second finger when the first one leaves the glass.
            var touches=Touch.activeTouches;
            for(int i=0;i<touches.Count;i++){
                var touch=touches[i];
                bool began=touch.phase==UnityEngine.InputSystem.TouchPhase.Began;
                if(tracked<0){
                    if(!began)continue;
                    tracked=touch.touchId;
                }
                if(tracked!=touch.touchId)continue;
                if(touch.phase==UnityEngine.InputSystem.TouchPhase.Canceled)break;
                bool end=touch.phase==UnityEngine.InputSystem.TouchPhase.Ended;
                Vector2 point=Local(began?touch.startScreenPosition:touch.screenPosition);
                if(began)last=point;
                var sample=new PetTouch{X=point.x,Y=point.y,DX=point.x-last.x,DY=point.y-last.y,Down=began,Held=!end,Up=end};
                if(end)tracked=-1;
                last=point;
                return sample;
            }
            if(tracked>=0){tracked=-1;Interrupted=true;return default;}
            if(touches.Count>0)return default;
            var ptr=Pointer.current;
            if(ptr is Touchscreen)return default;
            if(ptr==null)return default;
            var p=Local(ptr.position.ReadValue());
            bool down=ptr.press.wasPressedThisFrame,up=ptr.press.wasReleasedThisFrame;
            if(down||!dragging)last=p;
            dragging=ptr.press.isPressed;
            var answer=new PetTouch{X=p.x,Y=p.y,DX=p.x-last.x,DY=p.y-last.y,Down=down,Held=dragging,Up=up};
            last=p;return answer;
        }
        public void End(){
            for(int i=used;i<labels.Count;i++)if(labels[i].enabled)labels[i].enabled=false;
            sheet.SetVerticesDirty();
        }
        public void Text(string s,float x,float y,float size,Color c,bool bold=false,TextAnchor anchor=TextAnchor.MiddleCenter){
            if(string.IsNullOrEmpty(s))return;
            if(used==labels.Count){
                var t=new GameObject("Type",typeof(RectTransform),typeof(CanvasRenderer),typeof(Text)).GetComponent<Text>();
                var rt=t.rectTransform;
                rt.SetParent(canvas.transform,false);rt.anchorMin=rt.anchorMax=Vector2.zero;
                rt.sizeDelta=new Vector2(16,16);
                t.raycastTarget=false;t.supportRichText=false;
                t.horizontalOverflow=HorizontalWrapMode.Overflow;t.verticalOverflow=VerticalWrapMode.Overflow;
                labels.Add(t);
            }
            var label=labels[used++];
            label.enabled=true;
            var rect=label.rectTransform;
            int a=(int)anchor;
            rect.pivot=new Vector2((a%3)*.5f,1-(a/3)*.5f);
            var px=Pixel(x,y);
            rect.anchoredPosition=new Vector2(Round(px.x),Round(px.y));
            label.font=bold?this.bold:normal;label.fontSize=Max(7,RoundToInt(size*unit));
            // ManropeBold already carries the heavy face. A second synthetic
            // pass fills in the counters of small labels on phone displays.
            label.fontStyle=FontStyle.Normal;
            label.alignment=anchor;label.text=s;label.color=c;
        }
        int V(float x,float y,Color c){
            var v=UIVertex.simpleVert;
            v.position=Pixel(x,y);v.color=c;v.uv0=PaperUV;
            int i=sheet.points.Count;sheet.points.Add(v);return i;
        }
        void Face(int a,int b,int c){sheet.indices.Add(a);sheet.indices.Add(b);sheet.indices.Add(c);}
        public void Tri(Vector2 a, Vector2 b, Vector2 c,Color color)=>Face(V(a.x,a.y,color),V(b.x,b.y,color),V(c.x,c.y,color));
        public void Line(float x1,float y1,float x2,float y2,float width,Color c){
            float x=x2-x1,y=y2-y1,k=width*.5f/Max(.0001f,Sqrt(x*x+y*y));
            float dx=-y*k,dy=x*k;
            int i=V(x1+dx,y1+dy,c);V(x1-dx,y1-dy,c);V(x2-dx,y2-dy,c);V(x2+dx,y2+dy,c);
            Face(i,i+1,i+2);Face(i,i+2,i+3);
        }
        public void Box(float x,float y,float w,float h,float r,Color c)=>Gradient(x,y,w,h,r,c,c);
        public void Gradient(float x,float y,float w,float h,float r,Color top,Color bottom){
            if(w<=0||h<=0)return;
            r=Min(r,Min(w,h)*.5f);
            if(r<.35f){
                int i=V(x,y,top);V(x+w,y,top);V(x+w,y+h,bottom);V(x,y+h,bottom);
                Face(i,i+1,i+2);Face(i,i+2,i+3);return;
            }
            int n=Clamp(CeilToInt(r*.43f),3,10);
            // Overlay canvases have no MSAA. Feather the outside of large
            // rounded panels by one physical pixel in the shared mesh.
            float aa=r>=7?Min(r*.25f,1f/unit):0;
            int center=V(x+w*.5f,y+h*.5f,Color.Lerp(top,bottom,.5f)),last=center;
            for(int side=0;side<4;side++){
                float cx=x+(side==0||side==3?w-r:r),cy=y+(side<2?h-r:r);
                for(int j=0;j<=n;j++){
                    float a=(side+j/(float)n)*PI*.5f,py=cy+r*Sin(a);
                    float dx=Cos(a),dy=Sin(a);
                    var color=Color.Lerp(top,bottom,(py-y)/h);
                    int pt=V(cx+(r-aa*.5f)*dx,cy+(r-aa*.5f)*dy,color);
                    if(aa>0)V(cx+(r+aa*.5f)*dx,cy+(r+aa*.5f)*dy,Alpha(color,0));
                    if(last!=center){
                        Face(center,last,pt);
                        if(aa>0)Feather(last,pt);
                    }
                    last=pt;
                }
            }
            Face(center,last,center+1);
            if(aa>0)Feather(last,center+1);
        }
        void Feather(int start,int end){
            Face(start,start+1,end);Face(start+1,end+1,end);
        }
        public void Dot(float x,float y,float radius,Color c)=>Orb(x,y,radius,c,c);
        public void Orb(float x,float y,float r,Color c,Color rim){
            if(r<=0)return;
            int n=Clamp(CeilToInt(r*1.3f),10,48),first=V(x,y,c),last=first;
            float aa=r>=10&&rim.a>.5f?.5f/unit:0;
            for(int i=0;i<n;i++){
                float a=2*PI*i/n,dx=Cos(a),dy=Sin(a);
                int k=V(x+(r-aa)*dx,y+(r-aa)*dy,rim);
                if(aa>0)V(x+(r+aa)*dx,y+(r+aa)*dy,Alpha(rim,0));
                if(i>0){
                    Face(first,last,k);
                    if(aa>0)Feather(last,k);
                }
                last=k;
            }
            Face(first,last,first+1);
            if(aa>0)Feather(last,first+1);
        }
        public void Glow(float x,float y,float r,Color c)=>Orb(x,y,r,c,Alpha(c,0));
        public void Arc(float x,float y,float radius,float width,float start,float end,Color c){
            if(end<=start)return;
            int count=Clamp(CeilToInt((end-start)*radius/5f),4,54);
            for(int i=0;i<=count;i++){
                float a=Lerp(start,end,i/(float)count);
                int k=V(x+Cos(a)*(radius-width*.5f),y+Sin(a)*(radius-width*.5f),c);
                V(x+Cos(a)*(radius+width*.5f),y+Sin(a)*(radius+width*.5f),c);
                if(i>0){Face(k-2,k-1,k);Face(k-1,k,k+1);}
            }
        }
        public void Shade(float amount=.82f)=>Box(-900,-900,2190,2644,0,C(0x02101c,amount));
        public void Plate(float x,float y,float w,float h,float rad,Color edge,Color inner){
            Box(x,y+3,w,h,rad,C(0x010811,.45f));
            Box(x,y,w,h,rad,edge);
            Gradient(x+1,y+1,w-2,h-2,rad-1,Color.Lerp(inner,C(0x5ca1aa),.11f),inner);
        }
        public void Dispose(){EnhancedTouchSupport.Disable();if(canvas)Object.Destroy(canvas.gameObject);}
    }
}
