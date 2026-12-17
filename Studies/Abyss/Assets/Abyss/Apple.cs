using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;

namespace AlienPet.Abyss
{
    // One opaque mesh. The folded leaf and its midrib share the fruit draw.
    internal sealed class Apple
    {
        readonly GameObject fruit;
        readonly Material surface;
        readonly Mesh mesh;

        public Apple(Transform parent, Shader shader)
        {
            surface = new Material(shader) { name = "Scarlet / wax & dew" };
            mesh = Build();
            fruit = new GameObject("Orchard apple", typeof(MeshFilter), typeof(MeshRenderer));
            fruit.transform.SetParent(parent, false);
            fruit.GetComponent<MeshFilter>().sharedMesh = mesh;
            var renderer = fruit.GetComponent<MeshRenderer>();
            renderer.sharedMaterial = surface;
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            renderer.lightProbeUsage = LightProbeUsage.Off;
            renderer.reflectionProbeUsage = ReflectionProbeUsage.Off;
            fruit.SetActive(false);
        }

        public void Render(Vector3 center, float radius, float time)
        {
            bool visible = radius > .005f;
            if (visible != fruit.activeSelf) fruit.SetActive(visible);
            if (!visible) return;
            var tr = fruit.transform;
            tr.localPosition = center;
            tr.localScale = Vector3.one * radius;
            tr.localRotation = Quaternion.Euler(5 + 1.6f * Sin(time * 1.7f),
                4 + 5 * Sin(time * 1.4f), 1.5f * Sin(time * 2.1f));
        }

        static Mesh Build()
        {
            var vertices = new List<Vector3>(1800);
            var tex = new List<Vector3>(1800);
            var faces = new List<int>(9700);
            void Vertex(Vector3 pos, float u, float v, int kind)
            {
                vertices.Add(pos);
                tex.Add(new Vector3(u, v, kind));
            }
            void Tri(int a, int b, int c)
            {
                faces.Add(a); faces.Add(b); faces.Add(c);
            }
            void Strip(int start, int n, bool wrap)
            {
                for (int j = 0; j < (wrap ? n : n-1); j++)
                {
                    int a = start + j, b = start + (j+1) % n;
                    Tri(a, b, b+n);
                    Tri(a, b+n, a+n);
                }
            }

            // Five subtle lobes, rising shoulders and an inset blossom end.
            const int sides = 48, latitude = 30;
            Vertex(new Vector3(0,.7f,0), 0, 0, 0);
            for (int i = 1; i < latitude; i++)
            {
                float a = PI * i / latitude;
                float s = Sin(a), h = Cos(a);
                float baseRadius = s * (.986f + .148f * h);
                float y = h - (h > 0 ? .30f : -.19f) * Exp(-16*s*s);
                int start = vertices.Count;
                for (int j = 0; j < sides; j++)
                {
                    float b = j * 2*PI / sides;
                    float lobe = Cos(5*b + .25f*h);
                    float r = baseRadius * (1 + (.009f + .027f*h*h)*lobe + .009f*Sin(3*b));
                    float height = y + s*h*h * (.042f*lobe + .026f*Cos(b));
                    Vertex(new Vector3(r*Cos(b), height, r*Sin(b)), s, h, 0);
                }
                if (i == 1)
                    for (int j = 0; j < sides; j++) Tri(0, start+(j+1)%sides, start+j);
                else Strip(start-sides, sides, true);
            }
            int bottom = vertices.Count;
            Vertex(new Vector3(0,-.81f,0), 0, -1, 0);
            for (int j = 0; j < sides; j++) Tri(bottom-sides+j, bottom-sides+(j+1)%sides, bottom);

            Vector3 Stalk(float t) => new Vector3(.087f*Sin(t*3.3f)-.017f*t, .65f+.65f*t, -.015f*t);
            Vector3 Midrib(float t) => Stalk(.36f) + new Vector3(1.38f*t, .33f*t+.32f*Sin(t*PI), -.12f*t);
            const int ring = 10;
            for (int branch = 0; branch < 2; branch++)
            {
                int first = vertices.Count;
                for (int i = 0; i <= 10; i++)
                {
                    float t = 1-i*.1f;
                    Vector3 p = branch == 0 ? Stalk(t) : Midrib(.6f*t);
                    Vector3 tangent = branch == 0 ? Stalk(t+.01f)-Stalk(t) : Midrib(.6f*t+.01f)-Midrib(.6f*t);
                    Vector3 right = Vector3.Cross(tangent.normalized, Vector3.forward).normalized;
                    float r = branch == 0 ? .049f+.026f*Pow(t,6)+.014f*(1-t) : .021f-.012f*t;
                    for (int j = 0; j < ring; j++)
                    {
                        float a = j*2*PI/ring;
                        Vertex(p + r*(Cos(a)*right + Sin(a)*Vector3.forward), t, branch, 1);
                    }
                    if (i > 0) Strip(vertices.Count-2*ring, ring, true);
                }
                for (int j = 1; j < ring-1; j++) Tri(first, first+j+1, first+j);
            }

            // Cambered blade. Curl its near edge down and twist towards the tip.
            for (int i = 0; i <= 24; i++)
            {
                float u = i/24f, t = .16f+.84f*u;
                float width = .292f*Pow(Max(.003f, Sin(PI*u)), .84f) * (1-.25f*u);
                for (int j = -4; j <= 4; j++)
                {
                    float v = j*.25f;
                    var cross = new Vector3(-.27f + .5f*u, .80f - .35f*u, .76f + .21f*u);
                    var p = Midrib(t) + width * (cross*v - Vector3.up*(.32f*v*v));
                    Vertex(p, u, v, 2);
                }
                if (i > 0) Strip(vertices.Count-18, 9, false);
            }
            var m = new Mesh { name = "Apple / five lobes" };
            m.SetVertices(vertices);
            m.SetUVs(0, tex);
            m.SetTriangles(faces, 0);
            m.RecalculateNormals();
            m.UploadMeshData(true);
            return m;
        }

        public void Dispose()
        {
            Object.Destroy(fruit);
            Object.Destroy(mesh);
            Object.Destroy(surface);
        }
    }
}
