using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using static UnityEngine.Mathf;

namespace AlienPet.Abyss
{
    // Lives entirely above the Slime HUD. The same rectangles drive the
    // artwork and hit tests. Nothing here reads or moves a physics body.
    internal sealed class CompareBar : IDisposable
    {
        static readonly string[] Names = { "A · Shell", "B · Liquid", "E0", "E3", "E9", "X-ray" };
        static readonly Color Ink = new Color32(35, 67, 75, 255);
        static readonly Color Paper = new Color32(255, 253, 244, 255);
        static readonly Color Teal = new Color32(32, 113, 110, 255);
        static readonly Color Amber = new Color32(255, 216, 147, 255);
        static readonly Color Edge = new Color32(117, 149, 150, 148);
        static readonly Color Shade = new Color32(34, 67, 66, 29);
        static readonly Rect[] Targets = {
            new(6,4,72,48), new(78,4,76,48), new(158,4,48,48),
            new(206,4,48,48), new(254,4,48,48), new(306,4,48,48)
        };
        readonly Action<int> click;
        readonly Canvas canvas;
        readonly ComparePlate plate;
        readonly Text[] labels = new Text[6];
        Rect safe;
        float scale;
        Vector2 origin;
        int mode = -1, evolution = -1;
        bool scan;

        static float Unit(Rect r) => Max(.01f, Min(r.width/360f, r.height/640f));
        public static float Height => Ceil(56 * Unit(Screen.safeArea));

        public CompareBar(Action<int> onClick)
        {
            click = onClick;
            canvas = new GameObject("Study selector", typeof(Canvas)).GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 120;
            var sheet = new GameObject("Selector", typeof(RectTransform), typeof(CanvasRenderer));
            var rt = (RectTransform)sheet.transform;
            rt.SetParent(canvas.transform, false);
            rt.anchorMin = rt.anchorMax = rt.pivot = Vector2.zero;
            rt.sizeDelta = new Vector2(360, 56);
            plate = sheet.AddComponent<ComparePlate>();
            plate.raycastTarget = false;
            plate.bar = this;
            var font = Resources.Load<Font>("COgheUI/ManropeBold");
            if (!font) font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            for (int i=0; i<labels.Length; i++)
            {
                var label = new GameObject(Names[i], typeof(RectTransform), typeof(CanvasRenderer), typeof(Text))
                    .GetComponent<Text>();
                label.rectTransform.SetParent(rt, false);
                label.rectTransform.anchorMin = label.rectTransform.anchorMax = Vector2.zero;
                label.rectTransform.sizeDelta = Targets[i].size;
                label.rectTransform.anchoredPosition = Targets[i].center;
                label.alignment = TextAnchor.MiddleCenter;
                label.horizontalOverflow = HorizontalWrapMode.Overflow;
                label.verticalOverflow = VerticalWrapMode.Overflow;
                label.raycastTarget = false;
                label.font = font;
                label.fontSize = i==5 ? 12 : 13;
                label.text = Names[i];
                labels[i] = label;
            }
            Layout();
            Show(true, 3, false);
        }

        void Layout()
        {
            safe = Screen.safeArea;
            canvas.scaleFactor = scale = Unit(safe);
            origin = new Vector2(safe.center.x - 180*scale, safe.yMax - 56*scale);
            plate.rectTransform.anchoredPosition = origin/scale;
        }

        public void Show(bool liquid, int stage, bool xray)
        {
            if (safe != Screen.safeArea) Layout();
            int variant = liquid ? 1 : 0;
            int index = stage switch { 9 or 2 => 4, 3 or 1 => 3, _ => 2 };
            if (mode==variant && evolution==index && scan==xray) return;
            mode = variant;
            evolution = index;
            scan = xray;
            for (int i=0; i<labels.Length; i++)
                labels[i].color = (i==mode || (i==5 && scan)) ? Paper : Ink;
            plate.SetVerticesDirty();
        }

        public void Tick()
        {
            if (safe != Screen.safeArea) Layout();
            var pointer = Pointer.current;
            // A throw may end over this bar. Only a new press here selects.
            if (pointer == null || !pointer.press.wasPressedThisFrame) return;
            Vector2 p = (pointer.position.ReadValue() - origin) / scale;
            for (int i=0; i<Targets.Length; i++)
                if (Targets[i].Contains(p)) { click(i); return; }
        }

        public void Dispose()
        {
            if (canvas) UnityEngine.Object.Destroy(canvas.gameObject);
        }

        internal void Paint(ComparePlate ui)
        {
            void Tray(float x, float width)
            {
                ui.Box(x,26, width,40,13,Shade);
                ui.Box(x,28, width,40,13,Edge);
                ui.Box(x,28, width-2,38,12,Paper);
            }
            Tray(80,148);
            Tray(230,144);
            Tray(330,48);
            var choice = Targets[mode];
            ui.Box(choice.center.x,28, choice.width-6,32,10,Teal);
            for (int i=2; i<4; i++)
                if (i!=evolution && i+1!=evolution) ui.Box(Targets[i].xMax,28,1.2f,14,.6f,Edge);
            ui.Box(Targets[evolution].center.x,28, 42,32,10,Amber);
            if (scan) ui.Box(330,28, 42,32,10,Ink);
        }
    }

    // One retained vector layer, including a narrow anti-aliased edge.
    internal sealed class ComparePlate : MaskableGraphic
    {
        internal CompareBar bar;
        VertexHelper mesh;
        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();
            mesh = vh;
            bar?.Paint(this);
            mesh = null;
        }

        internal void Box(float x, float y, float w, float h, float radius, Color tint)
        {
            int root = mesh.currentVertCount;
            mesh.AddVert(new Vector3(x,y), tint, Vector2.zero);
            Color fade = tint;
            fade.a = 0;
            const int samples = 9;
            for (int j=0; j<4*samples; j++)
            {
                int i = j/samples;
                var corner = new Vector2(x + (i==0 || i==3 ? 1 : -1)*(w/2-radius),
                                         y + (i<2 ? 1 : -1)*(h/2-radius));
                float angle = (i + (float)(j%samples)/(samples-1)) * PI * .5f;
                var normal = new Vector2(Cos(angle), Sin(angle));
                mesh.AddVert(corner + normal*(radius-.38f), tint, Vector2.zero);
                mesh.AddVert(corner + normal*(radius+.38f), fade, Vector2.zero);
            }
            for (int j=0; j<4*samples; j++)
            {
                int a = root+1+j*2, b = root+1+(j+1)%(4*samples)*2;
                mesh.AddTriangle(root,a,b);
                mesh.AddTriangle(a,a+1,b);
                mesh.AddTriangle(a+1,b+1,b);
            }
        }
    }
}
