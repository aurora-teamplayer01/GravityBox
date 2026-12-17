using System;
using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;
using Object = UnityEngine.Object;

namespace AlienPet.Abyss
{
    // A camera, a distant plate, one solid set and one additive batch. No
    // GameObject per prop, colliders, reflection camera or dynamic lights.
    internal sealed class PetWorld : IDisposable
    {
        const int Layer = 26;
        const float Pixels = 1600f, Pitch = 11f;
        static readonly int Frame = Shader.PropertyToID("_Frame");
        static readonly int Mood = Shader.PropertyToID("_Mood");
        static readonly int Layout = Shader.PropertyToID("_Layout");
        static readonly int Foot = Shader.PropertyToID("_Foot");
        readonly Transform root, sky;
        readonly MeshFilter solid, light;
        readonly Mesh plate;
        readonly ChamberSet batches = new();
        readonly Mesh[] solids = new Mesh[ChamberSet.Count], lights = new Mesh[ChamberSet.Count];
        readonly Material paint, glow;
        readonly Texture2D noise;
        int room = -1;
        float lift;
        Quaternion yaw = Quaternion.identity;
        public Camera View { get; }

        public PetWorld(Transform parent, Shader worldShader)
        {
            root = new GameObject("Laboratory").transform;
            root.SetParent(parent, true);
            View = new GameObject("Window", typeof(Camera)).GetComponent<Camera>();
            View.transform.SetParent(root, false);
            View.clearFlags = CameraClearFlags.SolidColor;
            View.backgroundColor = new Color(.006f,.013f,.02f);
            View.orthographic = true;
            View.depth = 5;
            View.nearClipPlane = .01f;
            View.farClipPlane = 2.25f;
            View.allowHDR = false;
            View.useOcclusionCulling = false;
            View.cullingMask = (1 << Layer) | (1 << GameSkin.LiquidLayer);
            paint = new Material(worldShader){ name="Porcelain and steel" };
            noise = Weathering();
            paint.SetTexture("_Grain", noise);
            glow = new Material(paint){ name="Lab indicators", renderQueue=3020 };
            glow.SetInt("_Dst", (int)BlendMode.One);
            glow.SetInt("_Write", 0);
            var backdrop = Batch("Observation glass", paint);
            plate = backdrop.sharedMesh = HabitatMesh.Plate();
            sky = backdrop.transform;
            solid = Batch("Observation bay", paint);
            light = Batch("Diffused light", glow);
            Draw(0, 0, 0, 0, 0, false);
        }

        MeshFilter Batch(string title, Material material)
        {
            var obj = new GameObject(title,typeof(MeshFilter),typeof(MeshRenderer)){ layer=Layer };
            obj.transform.SetParent(root, false);
            obj.transform.localScale = Vector3.one / Pixels;
            var renderer = obj.GetComponent<MeshRenderer>();
            renderer.sharedMaterial = material;
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            renderer.lightProbeUsage = LightProbeUsage.Off;
            renderer.reflectionProbeUsage = ReflectionProbeUsage.Off;
            return obj.GetComponent<MeshFilter>();
        }

        public void ShowSet(bool shown)
        {
            sky.gameObject.SetActive(shown);
            solid.gameObject.SetActive(shown);
            light.gameObject.SetActive(shown);
        }

        public void Show(bool visible)
        {
            if (root.gameObject.activeSelf != visible) root.gameObject.SetActive(visible);
        }

        public void Draw(int room, float time, float tilt, float sun, float bath, bool sleeping, float ledge = 516f, float molt = 0)
        {
            room = Clamp(room, 0, solids.Length-1);
            if (this.room != room)
            {
                this.room = room;
                if (!solids[room]) batches.Build(room, out solids[room], out lights[room]);
                solid.sharedMesh = solids[room];
                light.sharedMesh = lights[room];
            }
            // Match the 390 x 844 safe-area HUD, including asymmetric notches.
            Rect safe = Screen.safeArea;
            float zoom = Max(.01f, Min(safe.width / 390f, safe.height / 844f));
            float x = (.5f * Screen.width - safe.center.x) / zoom;
            lift=(516f-ledge)/Cos(Pitch*Deg2Rad);
            solid.transform.localPosition=light.transform.localPosition=Vector3.up*(lift/Pixels);
            float y = (.5f * Screen.height - safe.center.y) / zoom + 94;
            float angle = 3.4f * Clamp(tilt, -1, 1);
            yaw = Quaternion.Euler(0, angle, 0);
            Quaternion rotation = Quaternion.Euler(Pitch, angle, 0);
            View.orthographicSize = .5f * Screen.height / (zoom * Pixels);
            View.transform.SetPositionAndRotation(root.position + rotation * new Vector3(x/Pixels, y/Pixels, -.7f), rotation);
            sky.SetPositionAndRotation(View.transform.position + View.transform.forward * 1.81f, rotation);
            sky.localScale = new Vector3(View.aspect,1,1) * (1.01f * View.orthographicSize);
            Vector4 frame = new Vector4(time, tilt, Clamp01(molt), room);
            Vector4 mood = new Vector4(109f * Clamp(sun,-1,1), Clamp01(bath), sleeping ? 1 : 0, angle * Deg2Rad);
            // UI-only pages skip Place. Clear the previous footprint.
            paint.SetVector(Foot, new Vector4(-1000, 0, 0, 1));
            // Distance to the HUD bounds in design units even on wide tablets.
            var layout=new Vector4(Screen.width/(2*zoom),Screen.height/(2*zoom),x,y-94);
            paint.SetVector(Layout,layout);
            glow.SetVector(Layout,layout);
            paint.SetVector(Frame, frame);
            paint.SetVector(Mood, mood);
            glow.SetVector(Frame, frame);
            glow.SetVector(Mood, mood);
        }

        // Feet are in HUD units, top-left origin. Do not rewrite the scale of
        // the evolving particle rig. Factor affects only its contact shadow.
        public void Place(Transform pet, float x, float y, float factor = 1)
        {
            Vector3 local = yaw * new Vector3(x-195, (516-y)/Cos(Pitch*Deg2Rad), 0);
            pet.SetPositionAndRotation(root.position + local / Pixels, yaw);
            paint.SetVector(Foot, new Vector4(local.x, local.y-lift, local.z, Max(.01f, factor)));
        }

        public void Dispose()
        {
            if (root)
            {
                Show(false);
                Object.Destroy(root.gameObject);
            }
            Object.Destroy(plate);
            Object.Destroy(noise);
            Object.Destroy(paint);
            Object.Destroy(glow);
            for (int i=0; i<solids.Length; i++)
            {
                if (solids[i]) Object.Destroy(solids[i]);
                if (lights[i]) Object.Destroy(lights[i]);
            }
        }

        // Shared brushed-satin texture with a mip chain for oblique surfaces.
        static Texture2D Weathering()
        {
            const int n=128;
            var random=new System.Random(47325);
            var pixels=new byte[n*n];
            for(int y=0;y<n;y++)
            {
                float brush=(float)random.NextDouble();
                for(int x=0;x<n;x++)
                    pixels[y*n+x]=(byte)(255*(.64f*brush+.36f*random.NextDouble()));
            }
            var texture=new Texture2D(n,n,TextureFormat.R8,true,true){
                name="Brushed satin", wrapMode=TextureWrapMode.Repeat,
                filterMode=FilterMode.Trilinear, anisoLevel=2
            };
            texture.SetPixelData(pixels,0);texture.Apply(true,true);
            return texture;
        }
    }
}
