using UnityEngine;
using UnityEngine.UI;

namespace AlienPet.Comic
{
    /// <summary>Portrait HUD laid out in the reference board's 470 x 836 logical units.</summary>
    public sealed class ComicHud : MonoBehaviour
    {
        ComicInkPlate art, needle;
        float scale, middle, floor, top;
        Rect safe;
        int width, height, stage = -1, pick, score, fullness, power;
        bool quiet;
        int form = -1, dice;
        bool xray, tug;
        const float ToolsY = 144f;
        static float ToolX(int action) => action == 6 ? -94f : -12f + 64f * (action - 7);
        float DockY => form < 0 ? 73f : 65f;

        public void Init()
        {
            if (art) return;
            var layer = new GameObject("Comic • HUD", typeof(RectTransform), typeof(Canvas));
            layer.transform.SetParent(transform, false);
            Canvas canvas = layer.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 300;
            ComicInkPlate Layer(string id, bool dynamic)
            {
                var p = new GameObject(id, typeof(RectTransform), typeof(CanvasRenderer)).AddComponent<ComicInkPlate>();
                var rect = p.rectTransform;
                rect.SetParent(layer.transform, false);
                rect.pivot = rect.anchorMin = Vector2.zero;
                rect.anchorMax = Vector2.one;
                rect.offsetMin = rect.offsetMax = Vector2.zero;
                p.raycastTarget = false;
                p.hud = this;
                p.pointer = dynamic;
                return p;
            }
            art = Layer("Printed controls", false);
            needle = Layer("Force indicator", true);
            Show(false, .65f, 0, 0, false, 0);
        }

        public void Show(bool training, float satiety01, int pushes, float force01, bool muted, int selected)
        {
            Rect area = Screen.safeArea;
            if (area.width < 1 || area.height < 1) area = new Rect(0, 0, Screen.width, Screen.height);
            int next = training ? 1 : 0;
            int fill = Mathf.RoundToInt(Mathf.Clamp01(satiety01) * 200f);
            int force = Mathf.RoundToInt(Mathf.Clamp01(force01) * 400f);
            bool refresh = width != Screen.width || height != Screen.height || safe != area || next != stage ||
                muted != quiet || (training ? pushes != score : selected != pick || fill != fullness);
            if (refresh)
            {
                stage = next;
                score = pushes;
                quiet = muted;
                pick = selected;
                fullness = fill;
                width = Screen.width;
                height = Screen.height;
                safe = area;
                scale = Mathf.Max(.01f, Mathf.Min(safe.width / 470f, safe.height / 836f));
                middle = safe.center.x;
                floor = safe.yMin;
                top = safe.yMax;
                art.SetVerticesDirty();
            }
            if (refresh || (training && force != power))
            {
                power = force;
                needle.SetVerticesDirty();
            }
        }

        // Only present in the interactive study. Neither the view nor hit testing
        // advances a stage or perturbs the live particle simulation.
        public void Evolution(int stage, int seed, bool particles, bool pulling)
        {
            int pip = (seed & int.MaxValue) % 6 + 1;
            stage = Mathf.Clamp(stage, 0, 2);
            if (stage == form && pip == dice && xray == particles && tug == pulling) return;
            form = stage;
            dice = pip;
            xray = particles;
            tug = pulling;
            art.SetVerticesDirty();
        }

        public Vector2 EvolutionPoint(int action) =>
            new Vector2(middle + ToolX(action) * scale, floor + ToolsY * scale);

        public int Hit(Vector2 pixel)
        {
            if (stage < 0) return -1;
            float x = (pixel.x - middle) / scale;
            float y = (pixel.y - floor) / scale;
            if (Mathf.Abs((top - pixel.y) / scale - 46) < 44)
            {
                if (Mathf.Abs(x + 189) <= 44) return 4;
                if (Mathf.Abs(x - 189) <= 44) return 5;
            }
            if (stage == 0 && form >= 0 && Mathf.Abs(y - ToolsY) <= 27)
                for (int action = 6; action <= 9; action++)
                    if (Mathf.Abs(x - ToolX(action)) <= (action == 6 ? 50 : 28)) return action;
            if (stage == 0 && Mathf.Abs(x) <= 207 && Mathf.Abs(y - DockY) <= 50)
                return Mathf.Clamp(Mathf.FloorToInt((x + 200) / 100), 0, 3);
            return -1;
        }

        internal void Draw(ComicInkPlate p)
        {
            p.Origin(middle, floor, scale);
            if (p.pointer)
            {
                if (stage == 1) p.Cursor(power / 400f);
                return;
            }
            if (stage == 0)
            {
                p.Origin(middle, floor + (DockY - 73f) * scale, scale);
                p.Dock(pick, form < 0);
                if (form >= 0)
                {
                    p.Origin(middle, floor + ToolsY * scale, scale);
                    p.Tools(ToolX(6), ToolX(7), ToolX(8), ToolX(9), 32 + form * 16, dice, xray, tug);
                }
            }
            else p.Force();
            p.Origin(middle, top - 46 * scale, scale);
            if (stage == 0) p.Care(quiet, fullness / 200f);
            else p.Gym(quiet, Mathf.Clamp(score, 0, 3));
        }
    }

    // The static artwork is rebuilt only on actual state or layout changes.
    // Using untextured vector silhouettes keeps buttons crisp at tablet scale.
    internal sealed class ComicInkPlate : MaskableGraphic
    {
        internal ComicHud hud;
        internal bool pointer;
        VertexHelper v;
        float ox, oy, scale;
        const float Tau = Mathf.PI * 2;
        const int Ink = 0x1c141d, Paper = 0xfff9e9, Cream = 0xffdfb3, White = 0xffffff;

        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();
            v = vh;
            if (hud) hud.Draw(this);
        }
        internal void Origin(float x, float y, float s)
        {
            ox = x; oy = y; scale = s;
        }

        static Color32 C(int c, byte a = 255) => new Color32((byte)(c >> 16),(byte)(c >> 8),(byte)c,a);
        void Point(float x, float y, Color32 c) => v.AddVert(new Vector3(ox + scale*x, oy + scale*y,0), c, Vector2.zero);
        void Quad(int n)
        {
            v.AddTriangle(n, n+1, n+2);
            v.AddTriangle(n+1, n+3, n+2);
        }

        // Convex oval or horizontal capsule with an outer feather one physical pixel wide.
        void Oval(float x,float y,float rx,float ry,int low,int high = -1,float angle = 0,float extra = 0,byte alpha = 255)
        {
            if (high < 0) high = low;
            int count = rx > 18 ? 48 : rx > 6 ? 28 : 16;
            float ca = Mathf.Cos(angle), sa = Mathf.Sin(angle), aa = .94f / scale;
            int start = v.currentVertCount;
            for (int i=0; i<count; i++)
            {
                float t = Tau * (i+.5f)/count;
                float a = Mathf.Cos(t), b = Mathf.Sin(t);
                float xb = a*rx + Mathf.Sign(a)*extra, yb = b*ry;
                float px = x + xb*ca - yb*sa, py = y + xb*sa + yb*ca;
                Color32 c = Color32.Lerp(C(low, alpha), C(high, alpha), b*.5f+.5f);
                Point(px,py,c);
                c.a = 0;
                Point(px + (a*ca-b*sa)*aa, py + (a*sa+b*ca)*aa,c);
            }
            for (int i=0; i<count; i++)
            {
                int j = start+2*i, k = start+2*((i+1)%count);
                if (i>0 && i<count-1) v.AddTriangle(start,k,j);
                v.AddTriangle(j,j+1,k);
                v.AddTriangle(j+1,k+1,k);
            }
        }
        void Dot(float x,float y,float r,int c) => Oval(x,y,r,r,c);
        void Stroke(float x,float y,float ex,float ey,float r,int c)
        {
            float dx=ex-x,dy=ey-y;
            Oval(.5f*(x+ex),.5f*(y+ey),r,r,c,-1,Mathf.Atan2(dy,dx),.5f*Mathf.Sqrt(dx*dx+dy*dy));
        }
        void Pill(float x,float y,float w,float h,int low,int high=-1,byte alpha=255)
        {
            Oval(x,y,h*.5f,h*.5f,low,high,0,(w-h)*.5f,alpha);
        }
        void Frame(float x,float y,float w,float h,float border)
        {
            Pill(x+1,y-3.5f,w+1,h+1,0x693d24,-1,95);
            Pill(x,y-1,w,h+1,Ink);
            Pill(x,y+.3f,w-border*2,h-border*2,Cream,White);
            Pill(x,y+1,w-border*2-3,h-border*2-4,0xffe3bd,Paper);
        }
        void Apple(float x,float y,float s)
        {
            for (int edge=2; edge>=0; edge-=2)
            {
                int red=edge!=0?Ink:0xc71f35, top=edge!=0?Ink:0xff7851;
                float r = (13+edge)*s;
                Oval(x-6*s,y-2*s,r,(16+edge)*s,red,top,.29f);
                Oval(x+6*s,y-2*s,r,(16+edge)*s,red,top,-.29f);
            }
            Stroke(x-4*s,y+9*s,x+4*s,y+9*s,1.2f*s,0x922532);
            Stroke(x-1*s,y+10*s,x-5*s,y+21*s,2.3f*s,Ink);
            Stroke(x-1*s,y+10*s,x-5*s,y+21*s,1*s,0xb96927);
            Oval(x+8*s,y+17*s,11*s,5.8f*s,Ink,-1,.51f);
            Oval(x+8*s,y+17*s,9*s,4.2f*s,0x528927,0xb7d93a,.51f);
            Oval(x-10*s,y+5*s,3.8f*s,2.5f*s,White,-1,.82f);
            Dot(x+12*s,y+5*s,1.4f*s,Paper);
            for(int i=0;i<4;i++) Dot(x+(14-i*1.45f)*s,y-(6+i*1.7f)*s,.72f*s,0x8a1a32);
        }
        void Bubble(float x,float y,float r)
        {
            Dot(x,y,r,Ink);
            Oval(x,y,r-1.9f,r-1.9f,0x2f9fe9,0xbef6ff);
            Oval(x-.33f*r,y+.38f*r,r*.26f,r*.16f,White,-1,.85f);
            Dot(x+.25f*r,y-.45f*r,r*.08f,0xc3ffff);
        }
        void Symbol(float x,float y,int id,float s)
        {
            if(id==0) Apple(x,y,s);
            if(id==1)
            {
                Bubble(x+10*s,y+10*s,12.8f*s);
                Bubble(x-7*s,y-5*s,15.7f*s);
                Bubble(x+14*s,y-13*s,7*s);
            }
            if(id==2)
            {
                for(int j=0;j<8;j++)
                {
                    float t=j*Tau/8;
                    float px=x+19*s*Mathf.Cos(t),py=y+19*s*Mathf.Sin(t);
                    Oval(px,py,6*s,3*s,Ink,-1,t);
                    Oval(px,py,4.4f*s,1.6f*s,0xffca00,-1,t);
                }
                Dot(x,y,16*s,Ink);
                Oval(x,y,14*s,14*s,0xff9500,0xffe324);
                Oval(x-6*s,y+7*s,4*s,1.4f*s,0xfffa99,-1,.64f);
            }
            if(id==3)
            {
                // Crescent as a bent strip. Inner boundary is transparent.
                for(int edge=1;edge>=0;edge--)
                {
                    for(int i=0;i<=40;i++)
                    {
                        float f=i/40f, a=.96f+f*4.98f;
                        float b=1.29f+f*3.68f;
                        float r=20f-2*(1-edge);
                        Point(x+s*r*Mathf.Cos(a),y+s*r*Mathf.Sin(a),C(edge==1?Ink:0x8f43dc));
                        float k=(13.2f+2*(1-edge))*s;
                        Point(x+s*7.6f+k*Mathf.Cos(b),y+s*4.3f+k*Mathf.Sin(b),C(edge==1?Ink:0xe8bfff));
                        if(i>0) Quad(v.currentVertCount-4);
                    }
                }
                Oval(x-12*s,y+8*s,4*s,1.35f*s,White,-1,1.05f);
            }
        }

        internal void Dock(int selected, bool rays)
        {
            Frame(0,71,442,102,3);
            for(int i=0;i<4;i++)
            {
                float x=-150+i*100, y=73;
                bool on=i==selected;
                if(on)
                {
                    Dot(x,y,53,0xfffc65);
                    Dot(x,y,50,0xffd000);
                    if (rays) for(int k=-1;k<=1;k++)
                    {
                        float x1=x+21*k,x2=x+29*k, y1=y+58-4*k*k, y2=y+74-8*k*k;
                        Stroke(x1,y1,x2,y2,5.6f,0xfff886);
                        Stroke(x1,y1,x2,y2,3.2f,Ink);
                    }
                }
                float d=on?94:72;
                Frame(x,y,d,d,on?3f:2.5f);
                Symbol(x,y,i,on?1.48f:1.06f);
            }
        }

        internal void Tools(float countX, float dieX, float viewX, float resetX,
                            int count, int dice, bool xray, bool pulling)
        {
            // Compact ink badges leave the play area and the path of the apple clear.
            Frame(countX,0,94,41,2.4f);
            Pill(countX,1,88,35,0x80d9c6,0xe2fff3);
            Digit(countX+3,1,count/10);
            Digit(countX+24,1,count%10);
            for (int j=0;j<2;j++)
            {
                float y=j*9-7;
                Stroke(countX-32,y,countX-23,y+6,2.45f,Ink);
                Stroke(countX-23,y+6,countX-14,y,2.45f,Ink);
            }

            Frame(dieX,0,52,41,2.4f);
            // Rounded, tilted die. Pips change when a new appearance is rolled.
            const float turn=-.19f;
            for (int border=1;border>=0;border--)
            {
                int color=border!=0?Ink:0x9954d9;
                for (int i=-1;i<=1;i++)
                    Oval(dieX+1.34f*i,1+7f*i,4.6f+border*2,4.6f+border*2,color,-1,turn,7);
            }
            for(int y=-1;y<=1;y++) for(int x=-1;x<=1;x++)
            {
                if ((x==0 && y==0 && (dice&1)==1) || (dice>=2 && x*y==1) ||
                    (dice>=4 && x*y==-1) || (dice==6 && x!=0 && y==0))
                    Dot(dieX+6.4f*x+1.2f*y,1+6.4f*y-1.2f*x,dice==1?3.2f:2f,White);
            }

            Frame(viewX,0,52,41,2.4f);
            if (xray) Pill(viewX,1,47,36,0x194356,0x29596e);
            int line=xray?Paper:Ink;
            Stroke(viewX-10,-5,viewX,9,1.6f,line);
            Stroke(viewX,9,viewX+10,-5,1.6f,line);
            Stroke(viewX-10,-5,viewX+10,-5,1.6f,line);
            for (int j=-1;j<=1;j++)
            {
                float x=viewX+10*j,y=j==0?9:-5;
                Dot(x,y,5.6f,line);
                Dot(x,y,3.6f,pulling?0xffb72e:0x26d6c2);
            }
            if (xray)
            {
                Dot(viewX+18,-12,8.1f,Ink);
                Dot(viewX+18,-12,6.4f,0x44ddaf);
                Stroke(viewX+15,-12,viewX+17,-14,1.1f,Ink);
                Stroke(viewX+17,-14,viewX+21,-10,1.1f,Ink);
            }

            Frame(resetX,0,52,41,2.4f);
            for(int i=0;i<=30;i++)
            {
                float a=-2.34f+4.74f*i/30,dx=Mathf.Cos(a),dy=Mathf.Sin(a);
                Point(resetX+9*dx,1+9*dy,C(Ink));
                Point(resetX+13*dx,1+13*dy,C(Ink));
                if(i>0) Quad(v.currentVertCount-4);
            }
            Dot(resetX-7.65f,-6.9f,2,Ink);
            Stroke(resetX-10,13,resetX-10,5,2.1f,Ink);
            Stroke(resetX-10,5,resetX-2,5,2.1f,Ink);
        }

        internal void Care(bool mute,float fill)
        {
            Frame(-189,0,59,59,3);
            // Glove marks the entrance to the strength room.
            Dot(-188,1,17.5f,Ink);
            Oval(-188,1,15.3f,15.3f,0xbd1b32,0xff704f);
            Stroke(-196,-12,-185,-15,5.6f,Ink);
            Stroke(-196,-12,-185,-15,3.4f,0xe63d33);
            for(int i=0;i<4;i++)
            {
                float x=-197+i*7.5f, y=14-i*2.1f;
                Stroke(x,y-6,x+2.8f,y,5.2f,Ink);
                Stroke(x,y-6,x+2.8f,y,3.5f,0xff7053);
            }
            Stroke(-202,3,-194,6,5.8f,Ink);
            Stroke(-202,3,-194,6,3.9f,0xff8c61);
            Stroke(-193,2,-188,-3,1.4f,Ink);

            Frame(6,0,229,45,3.5f);
            Pill(4,0,151,25,Ink);
            Pill(4,0,147,21,0xe5c4aa,0xc39d83);
            if (fill>.02f)
            {
                float w=147*fill,h=Mathf.Min(w,21);
                Pill(-69.5f+w*.5f,0,w,h,0xe64136,0xff8570);
                if(w>32) Stroke(-57,6,-57+(w-28)*.48f,6,.9f,0xffd9cf);
            }
            Frame(-85,0,71,71,3.4f);
            Apple(-85,-1,1.09f);

            Frame(189,0,56,56,3);
            Dot(179,-7,4.6f,Ink);
            Dot(196,-5,4.6f,Ink);
            Stroke(182,-6,182,10,1.8f,Ink);
            Stroke(199,-5,199,12,1.8f,Ink);
            Stroke(183,9,198,11,2.7f,Ink);
            if(mute)
            {
                Stroke(175,14,203,-14,4.3f,Paper);
                Stroke(175,14,203,-14,2.3f,0xe13433);
            }
        }

        internal void Gym(bool paused,int pushes)
        {
            Frame(-189,0,59,59,3);
            Stroke(-196,0,-185,11,3.2f,Ink);
            Stroke(-196,0,-185,-11,3.2f,Ink);
            Frame(189,0,59,59,3);
            if(paused)
            {
                Point(183,12,C(Ink)); Point(203,0,C(Ink)); Point(183,-12,C(Ink));
                v.AddTriangle(v.currentVertCount-3,v.currentVertCount-2,v.currentVertCount-1);
            }
            else
                for(int i=-1;i<=1;i+=2) Stroke(189+i*7,-8,189+i*7,8,3.6f,Ink);

            Frame(0,-5,164,54,3.5f);
            Stroke(-53,-19,-48,9,3.6f,Ink);
            Stroke(-53,-19,-48,9,1.5f,0xffce84);
            for(int j=-1;j<4;j++)
                for(int i=-1;i<5;i++)
                {
                    int color=(i<0 || j<0 || i==4 || j==3 || ((i+j)&1)==0)?Ink:Paper;
                    int n=v.currentVertCount;
                    for(int k=0;k<4;k++)
                    {
                        int a=i+(k&1),b=j+k/2;
                        float xx=Mathf.Clamp(a*6f,-1.7f,25.7f),yy=Mathf.Clamp(b*6f,-1.7f,19.7f);
                        Point(-48+xx-yy*.18f,10-yy+1.7f*Mathf.Sin(xx*.28f),C(color));
                    }
                    Quad(n);
                }
            Digit(-2,-5,pushes);
            Stroke(11,-16,20,6,2.5f,Ink);
            Digit(34,-5,3);
        }
        void Digit(float x,float y,int number)
        {
            if(number==0)
            {
                Oval(x,y,9,12,Ink);
                Oval(x,y,4,7.5f,Paper);
            }
            if(number==1)
            {
                Stroke(x-4,y+6,x+1,y+10,2.7f,Ink);
                Stroke(x+1,y-10,x+1,y+10,2.7f,Ink);
            }
            if(number==2)
            {
                Stroke(x-6,y+6,x-3,y+9,2.6f,Ink);
                Stroke(x-3,y+9,x+3,y+9,2.6f,Ink);
                Stroke(x+3,y+9,x+6,y+6,2.6f,Ink);
                Stroke(x+6,y+6,x+6,y+3,2.6f,Ink);
                Stroke(x+6,y+3,x-6,y-9,2.6f,Ink);
                Stroke(x-6,y-9,x+6,y-9,2.6f,Ink);
            }
            if(number==3)
            {
                Stroke(x-6,y+9,x+6,y+9,2.6f,Ink);
                Stroke(x+6,y+9,x-3,y+.5f,2.6f,Ink);
                Stroke(x-3,y+.5f,x+3,y+.5f,2.6f,Ink);
                Stroke(x+3,y+.5f,x+6,y-3,2.6f,Ink);
                Stroke(x+6,y-3,x+6,y-6,2.6f,Ink);
                Stroke(x+6,y-6,x+3,y-9,2.6f,Ink);
                Stroke(x+3,y-9,x-5,y-9,2.6f,Ink);
            }
            if(number==4)
            {
                Stroke(x+4,y+9,x-7,y-3,2.5f,Ink);
                Stroke(x-7,y-3,x+7,y-3,2.5f,Ink);
                Stroke(x+4,y+9,x+4,y-9,2.5f,Ink);
            }
            if(number==6 || number==8)
            {
                if(number==6) Stroke(x-5,y-2,x+3,y+9,2.7f,Ink);
                else
                {
                    Dot(x,y+5,7.2f,Ink);
                    Dot(x,y+5,2.9f,Paper);
                }
                Oval(x,y-4.8f,8.4f,7.3f,Ink);
                Oval(x,y-4.8f,3.4f,2.9f,Paper);
            }
        }

        static float Arc(float x) => 140 - .00118f*x*x;
        void Band(float left, float right, float r, int bottom, int top)
        {
            int count=Mathf.CeilToInt((right-left)/5);
            for(int i=0;i<=count;i++)
            {
                float x=Mathf.Lerp(left,right,i/(float)count),y=Arc(x),dx=x*.00236f;
                Point(x-r*dx,y-r,C(bottom));
                Point(x+r*dx,y+r,C(top));
                if(i>0) Quad(v.currentVertCount-4);
            }
        }
        internal void Force()
        {
            Band(-195,195,27,Ink,Ink);
            Band(-193,193,25,Cream,Paper);
            Band(-188,188,21,Ink,Ink);
            for(int i=0;i<8;i++)
            {
                int c=i==5?0x53df35:i==0?0xf34744:i==1||i==7?0xff8442:i==2||i==6?0xffb428:0xffdb23;
                Band(-184+46*i, -140+46*i,17.5f,c,i==5?0xabff2d:i==0?0xff9468:0xffdd69);
            }
            for(int i=-1;i<=1;i++)
            {
                Stroke(76+i*13,162-i*i*3,76+i*19,176-i*i*6,4.8f,Paper);
                Stroke(76+i*13,162-i*i*3,76+i*19,176-i*i*6,2.6f,Ink);
            }
        }

        internal void Cursor(float force)
        {
            float x=Mathf.Lerp(-184,184,force),y=Arc(x);
            Stroke(x-7,y-19,x+7,y+19,4.8f,Ink);
            Stroke(x-7,y-19,x+7,y+19,2.4f,White);
            Oval(x,47,31,31,0xffcd36,-1,0,0,52);
            Dot(x,47,23,White);
            Dot(x,47,20,0xffc343);
            Dot(x,47,13,White);
        }
    }
}
