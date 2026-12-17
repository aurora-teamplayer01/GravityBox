using UnityEngine;
using UnityEngine.UI;
using static UnityEngine.Mathf;

namespace AlienPet.Abyss
{
    // All coordinates below use the same safe-area canvas for drawing and picking.
    // The controls are never part of the 3D projection or the particle solver.
    public sealed class AbyssHud : MonoBehaviour
    {
        static readonly Color Pearl = new Color32(217, 241, 233, 255);
        static readonly Color Quiet = new Color32(168, 203, 200, 255);
        static readonly Color Mint = new Color32(109, 242, 217, 255);
        static readonly Color Amber = new Color32(255, 189, 95, 255);
        static readonly Color Ink = new Color32(4, 27, 33, 255);
        static readonly Color Line = new Color32(147, 213, 203, 106);
        readonly Rect[] keys = new Rect[9];
        readonly Text[] labels = new Text[9];
        Canvas canvas;
        AbyssPanel art;
        Text total, unit, hint;
        Rect safe;
        Vector2 screenSize;
        float scale, top, bottom;
        int selected = -1, particles = -1;
        bool scan, quiet, folded;
        const float Spacing = 69;
        const int ArmPoints = 8; // Show receives core and fins only.

        public void Init()
        {
            canvas = new GameObject("Abyss controls", typeof(Canvas)).GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 50;
            var sheet = new GameObject("Inlaid controls", typeof(RectTransform), typeof(CanvasRenderer));
            var rt = (RectTransform)sheet.transform;
            rt.SetParent(canvas.transform, false);
            rt.anchorMin = rt.anchorMax = Vector2.zero;
            art = sheet.AddComponent<AbyssPanel>();
            art.raycastTarget = false;
            art.owner = this;
            var font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            Text Label(string title, int size, Color tint, bool bold = false)
            {
                var label = new GameObject(title, typeof(RectTransform), typeof(CanvasRenderer), typeof(Text)).GetComponent<Text>();
                label.transform.SetParent(rt, false);
                label.font = font;
                label.fontSize = size;
                label.fontStyle = bold ? FontStyle.Bold : FontStyle.Normal;
                label.color = tint;
                label.alignment = TextAnchor.MiddleCenter;
                label.raycastTarget = false;
                label.horizontalOverflow = HorizontalWrapMode.Overflow;
                label.verticalOverflow = VerticalWrapMode.Overflow;
                label.rectTransform.sizeDelta = new(70, size + 8);
                label.text = title;
                return label;
            }
            labels[0] = Label("E0", 17, Pearl, true);
            labels[1] = Label("E3", 17, Pearl, true);
            labels[2] = Label("E9", 17, Pearl, true);
            labels[3] = Label("X-ray", 13, Pearl);
            labels[4] = Label("Feed", 13, Amber);
            labels[5] = Label("Reset", 13, Pearl);
            labels[7] = Label("Fold", 13, Pearl);
            total = Label("Particle count", 15, Pearl, true);
            unit = Label("core + tips", 12, Quiet);
            hint = Label("Press and drag to stretch", 13, Quiet);
            Show(0, AbyssCore.Count, false, false, false);
        }

        public void Visible(bool active) => canvas.gameObject.SetActive(active);

        public void Show(int stage, int count, bool xray, bool muted, bool folded)
        {
            int index = stage switch { 9 or 2 => 2, 3 or 1 => 1, _ => 0 };
            if (selected == index && particles == count && scan == xray &&
                quiet == muted && this.folded == folded && safe == Screen.safeArea &&
                screenSize.x == Screen.width && screenSize.y == Screen.height) return;
            selected = index;
            scan = xray;
            quiet = muted;
            this.folded = folded;
            if (particles != count)
                total.text = $"{AbyssCore.Count} + {count - AbyssCore.Count + ArmPoints}";
            particles = count;
            screenSize = new(Screen.width, Screen.height);
            safe = Screen.safeArea;
            scale = Max(.01f, Min(safe.width / 480f, safe.height / 840f));
            canvas.scaleFactor = scale;
            art.rectTransform.anchoredPosition = safe.center / scale;
            art.rectTransform.sizeDelta = safe.size / scale;
            top = .5f * safe.height / scale - 47;
            bottom = 55 - .5f * safe.height / scale;

            for (int i = 0; i < 3; i++)
            {
                Set(i, (i - 1) * Spacing, top, Spacing, 49);
                labels[i].color = selected == i ? Ink : Pearl;
            }
            Set(6, 189, top, 52, 52);
            if (index>0) Set(8, -185, top, 80, 52);
            else keys[8]=default;
            total.color = particles < AbyssCore.Count+16*index ? Amber : Pearl;
            bool fins = selected == 2;
            Set(4, fins ? -132 : -96, bottom, fins ? 88 : 96, 66);
            Set(3, fins ? -44 : 0, bottom, fins ? 88 : 96, 66);
            Set(5, fins ? 132 : 96, bottom, fins ? 88 : 96, 66);
            if (fins) Set(7, 44, bottom, 88, 66);
            else keys[7] = default;
            labels[7].gameObject.SetActive(fins);
            labels[7].text = folded ? "Unfold" : "Fold";
            labels[7].color = folded ? Mint : Pearl;
            labels[3].color = xray ? Mint : Pearl;
            total.rectTransform.anchoredPosition = new(-185, top + 6);
            unit.rectTransform.anchoredPosition = new(-185, top - 11);
            hint.rectTransform.anchoredPosition = new(0, bottom + 51);
            art.SetVerticesDirty();
        }

        void Set(int id, float x, float y, float width, float height)
        {
            keys[id] = new Rect(x - width/2, y - height/2, width, height);
            if (labels[id]) labels[id].rectTransform.anchoredPosition = new(x, y - (id < 3 ? 0 : 16));
        }

        public int Hit(Vector2 screen)
        {
            if (!canvas.gameObject.activeInHierarchy) return -1;
            Vector2 p = (screen - safe.center) / scale;
            for (int i = 0; i < keys.Length; i++)
                if (keys[i].Contains(p)) return i;
            return -1;
        }

        public Vector2 Button(int id) => safe.center + scale * keys[id].center;

        void OnDestroy()
        {
            if (canvas) Destroy(canvas.gameObject);
        }

        internal void Paint(AbyssPanel g)
        {
            void Plate(float x, float y, float w, float h, float r)
            {
                g.Box(x, y - 2, w+2, h+2, r+1, new Color32(0, 11, 19, 93));
                g.Box(x, y, w, h, r, Line);
                g.Box(x, y, w-2, h-2, r-1, new Color32(4, 27, 34, 235), new Color32(11, 44, 48, 222));
            }
            void Highlight(float x, float y, float w)
            {
                g.Box(x, y, w, 58, 17, new Color32(93, 235, 216, 63));
                g.Box(x, y, w-2, 56, 16, new Color32(9, 51, 54, 245));
            }
            Plate(0, top, 216, 50, 25);
            for (int i = 0; i < 2; i++)
                if (i != selected && i + 1 != selected)
                    g.Box((i - .5f) * Spacing, top, 1.2f, 17, .6f, Line);
            g.Box((selected-1)*Spacing, top, 66, 40, 20, new Color32(95, 222, 199, 255), new Color32(174, 249, 222, 255));
            Plate(-185, top, 74, 50, 19);
            if(selected>0){
                for(int i=0;i<2;i++)
                    g.Box(-215+i*60,top+6,4,4,2, i==(particles<AbyssCore.Count+16*selected?0:1)?Mint:Line);
            }
            Plate(189, top, 50, 50, 25);
            g.Sound(keys[6].center, quiet, quiet ? Quiet : Pearl);
            bool fins = selected == 2;
            Plate(0, bottom, fins ? 356 : 292, 68, 22);
            int n = fins ? 4 : 3;
            for (int i = 1; i < n; i++)
                g.Box((i - n*.5f) * (fins ? 88 : 96), bottom, 1.1f, 29, .55f, new Color32(151,207,203,50));
            if (scan) Highlight(keys[3].center.x, bottom, keys[3].width - 8);
            if (fins && folded) Highlight(keys[7].center.x, bottom, 80);
            Vector2 off = Vector2.up*8;
            g.Apple(keys[4].center + off, Amber, Mint);
            g.Nodes(keys[3].center + off, scan ? Mint : Pearl);
            g.Restart(keys[5].center + off, Pearl);
            if (fins) g.Wings(keys[7].center + off, folded, folded ? Mint : Pearl);
            g.Box(-95, bottom + 51, 22, 1.2f, .6f, Line);
            g.Box(95, bottom + 51, 22, 1.2f, .6f, Line);
        }
    }

    // One retained, antialiased vector layer. Rebuilt only after a state or size change.
    internal sealed class AbyssPanel : MaskableGraphic
    {
        internal AbyssHud owner;
        VertexHelper mesh;
        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();
            mesh = vh;
            if (owner) owner.Paint(this);
            mesh = null;
        }
        int V(Vector2 p, Color tint)
        {
            int i = mesh.currentVertCount;
            mesh.AddVert(p, tint, Vector2.zero);
            return i;
        }
        void Quad(int a, int b, int c, int d)
        {
            mesh.AddTriangle(a, b, c);
            mesh.AddTriangle(a, c, d);
        }

        public void Box(float x, float y, float w, float h, float radius, Color lower, Color? upper = null)
        {
            Vector2 mid = new(x,y);
            int center = V(mid, Color.Lerp(lower, upper ?? lower, .5f));
            int steps = radius > 5 ? 8 : 3;
            float fringe = Min(.46f, radius*.7f);
            for (int i = 0; i < 4; i++)
            {
                Vector2 corner = mid + new Vector2((i == 0 || i == 3 ? 1 : -1)*(w/2 - radius),
                                                  (i < 2 ? 1 : -1)*(h/2 - radius));
                for (int j = 0; j <= steps; j++)
                {
                    float a = (i + (float)j/steps) * PI * .5f;
                    Vector2 d = new(Cos(a), Sin(a));
                    Color col = i < 2 ? upper ?? lower : lower;
                    int k = V(corner + d*(radius - fringe), col);
                    col.a = 0;
                    V(corner + d*(radius + .56f), col);
                    if (k == center + 1) continue;
                    mesh.AddTriangle(center, k-2, k);
                    Quad(k-2, k-1, k+1, k);
                }
            }
            int last = mesh.currentVertCount - 2;
            mesh.AddTriangle(center, last, center+1);
            Quad(last, last+1, center+2, center+1);
        }
        void Dot(Vector2 p, float r, Color c) => Box(p.x,p.y,r*2,r*2,r,c);
        void Stroke(Vector2 a, Vector2 b, Color c, float width = 2)
        {
            Vector2 n = Vector2.Perpendicular((b-a).normalized);
            Color fade = c; fade.a = 0;
            int k = mesh.currentVertCount;
            for (int i=0; i<4; i++)
            {
                float t = (i < 2 ? -1 : 1) * (width*.5f + (i == 0 || i == 3 ? .52f : -.42f));
                Color ink = i == 0 || i == 3 ? fade : c;
                V(a + n*t, ink);
                V(b + n*t, ink);
                if (i > 0) Quad(k-2,k-1,k+1,k);
                k += 2;
            }
        }
        void Arc(Vector2 p, float r, float start, float end, Color c)
        {
            Vector2 last = default;
            int steps = CeilToInt(Abs(end-start)/12);
            for (int i=0; i<=steps; i++)
            {
                float theta = Lerp(start,end,(float)i/steps)*Deg2Rad;
                Vector2 next = p + r*new Vector2(Cos(theta), Sin(theta));
                if (i>0) Stroke(last,next,c,2.2f);
                if (i == 0 || i == steps) Dot(next,1.04f,c);
                last = next;
            }
        }
        public void Restart(Vector2 p, Color c)
        {
            Arc(p,9,198,504,c);
            Vector2 tip = p + new Vector2(-8,4);
            Stroke(tip,p + new Vector2(-9,11),c);
            Stroke(tip,p + new Vector2(-1,5),c);
        }
        public void Nodes(Vector2 p, Color c)
        {
            Vector2 a = p+new Vector2(0,8), b = p+new Vector2(-9,-6), d = p+new Vector2(9,-6);
            Stroke(a,b,c,1.7f); Stroke(b,d,c,1.7f); Stroke(d,a,c,1.7f);
            Dot(a,3.7f,c); Dot(b,3.7f,c); Dot(d,3.7f,c);
            Dot(a,1.5f,new Color32(6,36,37,255));
        }
        public void Sound(Vector2 p, bool muted, Color c)
        {
            Box(p.x-9,p.y,5,9,1,c);
            Quad(V(p+new Vector2(-7,-4),c), V(p+new Vector2(-1,-9),c),
                 V(p+new Vector2(-1,9),c), V(p+new Vector2(-7,4),c));
            if (muted)
            {
                Stroke(p+new Vector2(3,-4), p+new Vector2(11,4),c);
                Stroke(p+new Vector2(3,4), p+new Vector2(11,-4),c);
            }
            else
            {
                Arc(p,5,-41,41,c);
                Arc(p,10,-48,48,c);
            }
        }
        public void Wings(Vector2 p, bool closed, Color c)
        {
            for (int s=-1; s<=1; s+=2)
            {
                Vector2 a = p+new Vector2(2*s,-8), b = p+new Vector2((closed ? 6:12)*s,9);
                Vector2 m = p+new Vector2((closed ? 8:11)*s,-2), n = p+new Vector2(2*s,4);
                Stroke(a,m,c); Stroke(m,b,c); Stroke(b,n,c); Stroke(n,a,c);
                Stroke(a,b,c,1.6f);
            }
        }
        public void Apple(Vector2 p, Color fruit, Color leaf)
        {
            // Two rounded lobes share the same silhouette along the base.
            for (int s=-1; s<=1; s+=2)
            {
                Dot(p+new Vector2(4*s,-1),6.5f,fruit);
                Dot(p+new Vector2(3.4f*s,-5),5.4f,fruit);
            }
            Stroke(p+new Vector2(-2,10),p+new Vector2(0,4),fruit);
            Vector2 a=p+new Vector2(1,6), b=p+new Vector2(8,12);
            Quad(V(a,leaf),V(p+new Vector2(6,7),leaf),V(b,leaf),V(p+new Vector2(3,11),leaf));
            Arc(p+new Vector2(-3.5f,-2),4,110,167,new Color32(255,240,187,255));
        }
    }
}
