using System.Collections.Generic;
using UnityEngine;

namespace AlienPet.Comic
{
    /// <summary>Local timing exercise. No contact with the campaign solver, inventory or progression.</summary>
    public sealed class PushGym : MonoBehaviour
    {
        public int Pushes { get; private set; }
        public float Force { get; private set; }
        public float Effort { get; private set; }
        public float Bounce { get; private set; }
        public float X { get; private set; }

        const float SlideDuration = .42f, Step = .21f, StartX = .36f, Height = .57f;
        static readonly int BlockX = Shader.PropertyToID("_BlockX");
        Mesh room, weight;
        Material painted;
        Transform block;
        float elapsed, release, rest, start;
        bool charging, good;

        public void Init()
        {
            painted = new Material(GetComponentInParent<ComicPetDemo>().gymShader) { name = "Gym • daylight" };
            var builder = new Geometry();
            builder.Workshop();
            room = builder.Finish("Training room");
            Attach(room);
            builder.Box(Vector3.zero, new Vector3(1.14f, 1.14f, .99f), .207f,
                0x1D1317, 7, 6, reverse:true);
            builder.Box(Vector3.zero, new Vector3(1.11f, 1.11f, .96f), .192f,
                0xF05D49, 6, 6);
            weight = builder.Finish("Counterweight");
            block = Attach(weight);
            Position(StartX);
        }

        Transform Attach(Mesh mesh)
        {
            var obj = new GameObject(mesh.name);
            obj.transform.SetParent(transform, false);
            obj.AddComponent<MeshFilter>().sharedMesh = mesh;
            var rend = obj.AddComponent<MeshRenderer>();
            rend.sharedMaterial = painted;
            rend.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            rend.receiveShadows = false;
            return obj.transform;
        }

        void OnDestroy()
        {
            Destroy(painted);
            Destroy(room);
            Destroy(weight);
        }

        void OnDisable()
        {
            // An interrupted hold never earns a point.
            charging = false;
            Force = Effort = Bounce = 0;
            release = rest = 0;
            if (Pushes == 3) Pushes = 0;
            if (block) Position(StartX + Pushes * Step);
        }

        void Position(float x)
        {
            X = x - 1.04f;
            block.localPosition = new Vector3(x, Height, 0);
            painted.SetFloat(BlockX, x);
        }

        public void Tick(float dt, bool down, bool held, bool up)
        {
            if (rest > 0)
            {
                rest = Mathf.Max(0, rest - dt);
                Bounce = .18f * Mathf.Abs(Mathf.Sin(rest * 7.5f));
                if (rest == 0)
                {
                    Pushes = 0;
                    Force = Effort = Bounce = 0;
                    Position(StartX);
                }
                return;
            }
            if (release > 0)
            {
                release = Mathf.Max(0, release - dt);
                float t = 1 - release / SlideDuration;
                float impulse = Mathf.Sin(t * Mathf.PI);
                float move = good ? Step * Mathf.SmoothStep(0, 1, t) : .041f * impulse;
                Position(start + move);
                Bounce = impulse * (good ? 1 : .23f);
                Effort = 1 - t;
                if (release == 0)
                {
                    Bounce = 0;
                    if (Pushes == 3) rest = 1.25f;
                    else Force = 0;
                }
                return;
            }
            if (down)
            {
                charging = true;
                elapsed = 0;
            }
            if (!charging) return;
            if (held || down)
            {
                elapsed += dt;
                Force = Mathf.PingPong(elapsed * (11f / 12f), 1);
                Effort = .45f + .55f * Force;
            }
            if (up)
            {
                charging = false;
                start = StartX + Pushes * Step;
                good = Force >= .625f && Force <= .75f;
                if (good) ++Pushes;
                release = SlideDuration;
            }
            else if (!down && !held)
            {
                charging = false;
                Force = Effort = 0;
            }
        }

        // Rounded parts share a single opaque mesh per motion group. The shader uses the
        // material index in UV.x and the local space position for ink and contact shading.
        sealed class Geometry
        {
            readonly List<Vector3> pos = new(), normals = new();
            readonly List<Vector2> data = new();
            readonly List<Color32> paint = new();
            readonly List<int> tris = new();
            static readonly Vector3[] Axes = { Vector3.right, Vector3.up, Vector3.forward };

            public Mesh Finish(string label)
            {
                var m = new Mesh {name = label};
                if (pos.Count > 65535) m.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
                m.SetVertices(pos);
                m.SetNormals(normals);
                m.SetColors(paint);
                m.SetUVs(0, data);
                m.SetTriangles(tris, 0);
                pos.Clear(); normals.Clear(); paint.Clear(); data.Clear(); tris.Clear();
                return m;
            }

            void Vertex(Vector3 p, Vector3 normal, int color, int kind, float gloss)
            {
                pos.Add(p);
                normals.Add(normal);
                data.Add(new Vector2(kind, gloss));
                paint.Add(new Color32((byte)(color >> 16), (byte)(color >> 8), (byte)color, 255));
            }

            void Quad(int a, int b, int c, int d)
            {
                tris.Add(a); tris.Add(b); tris.Add(c);
                tris.Add(a); tris.Add(c); tris.Add(d);
            }

            public void Box(Vector3 center, Vector3 size, float bevel, int color, int kind=0,
                int segments=1, Quaternion? rotation=null, bool reverse=false)
            {
                Quaternion q = rotation ?? Quaternion.identity;
                var core = size * .5f - Vector3.one * bevel;
                int width = (segments + 1) * 2;
                for (int f=0; f<6; f++)
                {
                    int k=f%3, u=(k+1)%3, v=(k+2)%3;
                    Vector3 normal = Axes[k] * (f < 3 ? 1 : -1);
                    Vector3 right = Axes[u], up = Vector3.Cross(normal, right);
                    for (int y=0; y<width; y++)
                    for (int x=0; x<width; x++)
                    {
                        float dx = x <= segments ? (float)x/segments-1 : (float)(x-segments-1)/segments;
                        float dy = y <= segments ? (float)y/segments-1 : (float)(y-segments-1)/segments;
                        var n = (normal + dx*right + dy*up).normalized;
                        Vector3 p = normal*core[k] + right*(x <= segments ? -core[u] : core[u])
                                      + up*(y <= segments ? -core[v] : core[v]);
                        int i=pos.Count;
                        Vertex(center+q*(p+n*bevel), q*n, color, kind, .19f);
                        if (x == 0 || y == 0) continue;
                        if (!reverse) Quad(i-width-1,i-width,i,i-1);
                        else Quad(i-width-1,i-1,i,i-width);
                    }
                }
            }

            // Bevelled pipe or sealed cylinder. Profile is wound bottom to top.
            void Pipe(Vector3 a, Vector3 b, float r, int color, int kind=0)
            {
                float h = (b-a).magnitude;
                var rot = Quaternion.FromToRotation(Vector3.up,(b-a)/h);
                float lip = Mathf.Min(h*.19f,r*.16f);
                const int count=20;
                for (int j=0;j<6;j++)
                {
                    float radius = j==0||j==5 ? 0 : j==1||j==4 ? r-lip : r;
                    float y = j<2 ? 0 : j==2 ? lip : j==3 ? h-lip : h;
                    float rise = j==2||j==3 ? 0 : j<2 ? -1 : 1;
                    for (int k=0;k<=count;k++)
                    {
                        float phase = 2*Mathf.PI*k/count;
                        var dir = new Vector3(Mathf.Cos(phase),0,Mathf.Sin(phase));
                        var n = ((radius>0?dir:Vector3.zero)+Vector3.up*rise).normalized;
                        int i=pos.Count;
                        Vertex(a+rot*(radius*dir+Vector3.up*y),rot*n,color,kind,.34f);
                        if (j>0 && k>0) Quad(i-count-2,i-1,i,i-count-1);
                    }
                }
            }

            public void Workshop()
            {
                // Elevated mint track with a narrow black and gold goal stripe.
                Box(new Vector3(0,-.32f,0), new Vector3(28,.14f,24), .05f,0xF2AE85,3);
                Box(new Vector3(0,-.137f,.09f),new Vector3(10,.22f,1.92f),.03f,0x175455,4);
                for (int row=0;row<4;row++)
                for (int col=-9;col<10;col++)
                {
                    bool stripe=col==2;
                    int color=(row+col)%2==0 ? 0x76D8B1 : 0x81E3B7;
                    Box(new Vector3(.48f+col*.55f,-.122f,-.66f+row*.48f), new Vector3(.541f,.244f,.474f),
                        .021f,color,stripe ? 5 : 4);
                }

                // Round-corner room, luminous panes on the sunny side.
                Box(new Vector3(0,3.32f,4.35f),new Vector3(30,7.2f,.3f),.09f,0xF4AB80);
                Box(new Vector3(0,5.4f,0),new Vector3(30,.35f,14),.1f,0xD99376);
                Box(new Vector3(2.53f,1.79f,4),new Vector3(2.52f,3.83f,.28f),.138f,0xB97655);
                Box(new Vector3(2.53f,1.79f,3.85f),new Vector3(2.27f,3.56f,.16f),.074f,0xFFEBC1,2);
                for (int i=0;i<3;i++)
                {
                    Box(new Vector3(2.53f,.85f+i*.94f,3.74f),new Vector3(2.36f,.069f,.108f),.027f,0xDD8D69);
                    Box(new Vector3(1.94f+i*.6f,1.79f,3.74f),new Vector3(.07f,3.6f,.108f),.027f,0xDB8663);
                }

                // Wall ribs, overhead steam supply and anodised couplers.
                for(int i=-3;i<3;i++)
                {
                    float x=i*1.83f-.8f;
                    Box(new Vector3(x,3.32f,3.97f),new Vector3(.19f,7,.25f),.045f,0xD38463);
                    Box(new Vector3(x,4.3f,1.7f),new Vector3(.21f,.22f,5.5f),.046f,0xD38463);
                }
                Pipe(new Vector3(-5,3.17f,3.34f),new Vector3(5,3.17f,3.34f),.145f,0x968F92);
                Pipe(new Vector3(-1.01f,2.57f,2.88f),new Vector3(-1.01f,4.82f,2.88f),.109f,0xDC8560);
                Pipe(new Vector3(-1.01f,2.84f,2.88f),new Vector3(-1.01f,2.93f,2.88f),.135f,0xFDB584);
                Pipe(new Vector3(-2.13f,2.54f,2.94f),new Vector3(-.98f,3.09f,2.94f),.087f,0xE8815F);
                Pipe(new Vector3(-.29f,3.17f,3.34f),new Vector3(-.15f,3.17f,3.34f),.18f,0xB67D72);
                Pipe(new Vector3(1.53f,3.17f,3.34f),new Vector3(1.65f,3.17f,3.34f),.18f,0xB67D72);
                for (int i=0;i<2;i++)
                {
                    float x=.345f+i*.79f;
                    const int steel = 0x898486;
                    Pipe(new Vector3(x,2.2f,2.8f),new Vector3(x,3.18f,2.8f),.099f,steel);
                    Pipe(new Vector3(x,3.15f,2.76f),new Vector3(x,3.15f,3.36f),.127f,steel);
                    Pipe(new Vector3(x,2.99f,2.8f),new Vector3(x,3.203f,2.8f),.148f,0x9C8D8F);
                    Pipe(new Vector3(x,2.5f,2.8f),new Vector3(x,2.61f,2.8f),.144f,0xCA8460);
                    float top=2.28f+i*.23f;
                    Pipe(new Vector3(x,.4f,2.8f),new Vector3(x,top,2.8f),.236f,0x4BD8D4,1);
                    Pipe(new Vector3(x,top-.028f,2.8f),new Vector3(x,top+.18f,2.8f),.282f,steel);
                    Pipe(new Vector3(x,top-.038f,2.8f),new Vector3(x,top+.028f,2.8f),.27f,0xD9987D);
                    Pipe(new Vector3(x,.38f,2.8f),new Vector3(x,.79f,2.8f),.278f,steel);
                }
                Box(new Vector3(.695f,.21f,2.79f),new Vector3(1.61f,1.08f,.92f),.20f,0xF3B28C,0,3);
                Box(new Vector3(.695f,.235f,2.311f),new Vector3(1.29f,.67f,.112f),.053f,0xCE7A53);
                Box(new Vector3(2.22f,.21f,3.31f),new Vector3(1.16f,.97f,.74f),.155f,0xFBB883,0,2);
                for(int i=0;i<3;i++)
                    Box(new Vector3(.695f,.09f+i*.136f,2.24f),new Vector3(.97f,.065f,.069f),.029f,0x885150);

                // Left-side weight station with a physical raised pictogram on its monitor.
                Box(new Vector3(-1.49f,1.23f,3.09f),new Vector3(2.6f,3.02f,1.6f),.315f,0xEE9564,0,4);
                Box(new Vector3(-1.46f,1.22f,2.41f),new Vector3(2.05f,2.51f,.52f),.227f,0xB7654C,0,3);
                Pipe(new Vector3(-2.45f,1.7f,1.86f),new Vector3(-.72f,1.7f,1.86f),.154f,0xA39D94);
                Pipe(new Vector3(-.51f,.20f,1.85f),new Vector3(-.51f,1.92f,1.85f),.126f,0xBE967F);
                Pipe(new Vector3(-1.72f,.13f,2.01f),new Vector3(-1.72f,1.86f,2.01f),.114f,0x977C6C);
                for(int i=0;i<4;i++)
                    Box(new Vector3(-1.13f,.37f+i*.224f,1.897f),new Vector3(1.25f,.20f,.39f),.081f,0x9A665D);
                var tilt=Quaternion.Euler(-10,-8,-10);
                var anchor=new Vector3(-1.107f,2.035f,1.65f);
                void Monitor(float x,float y,float z,float w,float h,float depth,float radius,int color)
                    => Box(anchor+tilt*new Vector3(x,y,z),new Vector3(w,h,depth),radius,color,0,2,tilt);
                Monitor(0,0,0,1.38f,.98f,.325f,.147f,0xFFD7A3);
                Monitor(0,0,-.139f,1.145f,.78f,.145f,.071f,0x624B47);
                Monitor(0,0,-.194f,1.082f,.72f,.087f,.04f,0x489F92);
                Monitor(0,0,-.239f,.46f,.082f,.056f,.022f,0x9AFCE3);
                for(int k=-1;k<2;k+=2)
                {
                    Monitor(.189f*k,0,-.24f,.115f,.387f,.085f,.041f,0x92F7DD);
                    Monitor(.317f*k,0,-.24f,.082f,.226f,.067f,.033f,0x92F7DD);
                }
            }
        }
    }
}
