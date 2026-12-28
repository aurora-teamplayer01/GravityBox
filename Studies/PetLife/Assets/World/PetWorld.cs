using System;
using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;
using Object = UnityEngine.Object;

namespace AlienPet.Abyss
{
    // A camera, a distant plate, one solid set and one additive batch. No
    // GameObject per prop, colliders, reflection camera or dynamic lights.
    internal sealed partial class PetWorld : IDisposable
    {
        const int Layer = 26;
        const float Pixels = 1600f, Pitch = 11f;
        static readonly int Frame = Shader.PropertyToID("_Frame");
        static readonly int Mood = Shader.PropertyToID("_Mood");
        static readonly int Layout = Shader.PropertyToID("_Layout");
        static readonly int EarlierFoot = Shader.PropertyToID("_EarlierFoot");
        static readonly int Foot = Shader.PropertyToID("_Foot");
        static readonly int Orbit = Shader.PropertyToID("_Orbit");
        readonly Transform root, sky;
        readonly MeshFilter solid, light;
        readonly Mesh plate;
        readonly ChamberSet batches = new();
        readonly Mesh[] solids = new Mesh[ChamberSet.Count], lights = new Mesh[ChamberSet.Count];
        readonly Material paint, glow;
        readonly MeshRenderer skyRenderer;
        Material studio;
        Texture2D dawn, reef;
        int photoSet;
        static readonly int Scene = Shader.PropertyToID("_Scene"), Pool = Shader.PropertyToID("_Pool");
        readonly Texture2D noise;
        int room = -1;
        float lift;
        Quaternion yaw = Quaternion.identity;
        bool inspecting;
        public Camera View { get; }
        // Attach room fittings here. Units are HUD points and +Z means
        // deeper into the cutaway. The live pet has its own world heading.
        public Transform Deck=>solid.transform;
        public static float Rise(float depth)=>Sin(Pitch*Deg2Rad)*depth;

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
            skyRenderer = sky.GetComponent<MeshRenderer>();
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

        public void Draw(int room, float time, float tilt, float sun, float bath, bool sleeping, float ledge = 516f, float molt = 0, bool orbit = false, bool tall = false, Rect? content = null)
        {
            room=Clamp(room,0,ChamberSet.Arrival-1);
            int bay=tall ? ChamberSet.Vault : room==0&&!orbit ? ChamberSet.Arrival : room;
            if (this.room != bay)
            {
                this.room = bay;
                if (!solids[bay]) batches.Build(bay, out solids[bay], out lights[bay]);
                solid.sharedMesh = solids[bay];
                light.sharedMesh = lights[bay];
            }
            // Match the 390 x 844 safe-area HUD, including asymmetric notches.
            Rect safe = content ?? Screen.safeArea;
            float zoom = Max(.01f, Min(safe.width / 390f, safe.height / 844f));
            float x = (.5f * Screen.width - safe.center.x) / zoom;
            lift=(516f-ledge)/Cos(Pitch*Deg2Rad);
            solid.transform.localPosition=light.transform.localPosition=Vector3.up*(lift/Pixels);
            float y = (.5f * Screen.height - safe.center.y) / zoom + 94;
            inspecting=orbit;footZoom=1;
            float angle = orbit ? tilt : 3.4f * Clamp(tilt, -1, 1);
            yaw = Quaternion.Euler(0, angle, 0);
            // The opening, side tools and lamp travel with the inspection
            // window. Keep floor markings and wall bays in the world frame.
            solid.transform.localRotation=light.transform.localRotation=orbit?yaw:Quaternion.identity;
            Quaternion rotation = Quaternion.Euler(Pitch, angle, 0);
            View.orthographicSize = .5f * Screen.height / (zoom * Pixels);
            View.transform.SetPositionAndRotation(root.position + rotation * new Vector3(x/Pixels, y/Pixels, -.7f), rotation);
            AlignSky();
            float theta=orbit?angle*Deg2Rad:0;
            Vector4 heading=new Vector4(Sin(theta),Cos(theta),theta,bay<6?1:0);
            paint.SetVector(Orbit,heading);
            glow.SetVector(Orbit,heading);
            Vector4 frame = new Vector4(time, orbit?heading.x:tilt, Clamp01(molt), room);
            Vector4 mood = new Vector4(109f * Clamp(sun,-1,1), Clamp01(bath), sleeping ? 1 : 0, orbit?0:angle * Deg2Rad);
            // UI-only pages skip Place. Clear the previous footprint.
            paint.SetVector(Foot, new Vector4(-1000, 0, 0, 1));
            paint.SetVector(EarlierFoot, Vector4.zero);
            paint.SetVector(WetAxis, Vector4.zero);
            // Distance to the HUD bounds in design units even on wide tablets.
            var layout=new Vector4(Screen.width/(2*zoom),Screen.height/(2*zoom),x,y-94);
            paint.SetVector(Layout,layout);
            glow.SetVector(Layout,layout);
            if(photoSet!=0)studio.SetVector(Layout,layout);
            paint.SetVector(Frame, frame);
            paint.SetVector(Mood, mood);
            glow.SetVector(Frame, frame);
            glow.SetVector(Mood, mood);
        }

        void AlignSky(){
            sky.SetPositionAndRotation(View.transform.position + View.transform.forward * 1.81f, View.transform.rotation);
            sky.localScale = new Vector3(View.aspect,1,1) * (1.01f * View.orthographicSize);
        }

        float footZoom=1;
        // Applied once after Draw. Safe-area offsets remain screen-sized
        // even when the camera inspects the smaller pet on a wider floor.
        public void Reframe(float zoom,float swing=0,float pitch=0,bool anchorFeet=false){
            if(zoom==1 && swing==0 && pitch==0)return;
            var lens=View.transform;
            var local=Quaternion.Inverse(lens.rotation)*(lens.position-root.position);
            float pivot=anchorFeet?0:94/Pixels;
            local.x/=zoom;
            local.y=pivot+(local.y-pivot)/zoom;
            var angle=anchorFeet?lens.rotation:Quaternion.Euler(Pitch+pitch,swing,0);
            lens.SetPositionAndRotation(root.position+angle*local,angle);
            View.orthographicSize/=zoom;
            footZoom=anchorFeet?zoom:1;
            AlignSky();
        }

        // Feet are in HUD units, top-left origin. Do not rewrite the scale of
        // the evolving particle rig. Factor affects only its contact shadow.
        public void Place(Transform pet, float x, float y, float factor = 1, float depth = 0, bool earlier = false)
        {
            Vector3 local=new Vector3(x-195, (516-y-Rise(depth))/Cos(Pitch*Deg2Rad), depth)/footZoom;
            Vector3 offset=yaw*local;
            pet.SetPositionAndRotation(root.position + offset / Pixels, inspecting ? Quaternion.identity : yaw);
            Vector3 footprint=inspecting?local:offset;
            paint.SetVector(earlier ? EarlierFoot : Foot, new Vector4(footprint.x, footprint.y-lift, footprint.z, Max(.01f, factor)));
        }

        // Metal needs the exact vertex layout and render target to compile a
        // pipeline. Draw a tiny plate behind the opaque sky on the first frame
        // for eligible owners. The two large textures still load on demand.
        public void PrepareStudio(){
            if(studio)return;
            studio=new Material(Resources.Load<Shader>("PhotoStudio/Observatory"));
            var pass=new RenderParams(studio){
                camera=View,layer=Layer,shadowCastingMode=ShadowCastingMode.Off,
                receiveShadows=false
            };
            var pose=Matrix4x4.TRS(sky.position+View.transform.forward*.12f,
                sky.rotation,sky.localScale*.005f);
            Graphics.RenderMesh(pass,plate,0,pose);
        }

        // Reuse the sky plane behind the live 3D pet. Only the booth changes
        // materials, keeping both textures out of the normal play path.
        public void Studio(int look,Vector4 scene=default,Vector4 pool=default){
            if(look!=photoSet){
                if(look!=0){
                    if(!studio)studio=new Material(Resources.Load<Shader>("PhotoStudio/Observatory"));
                    if(look==2 && !reef)reef=Resources.Load<Texture2D>("PhotoStudio/Reef");
                    if(look==1 && !dawn)dawn=Resources.Load<Texture2D>("PhotoStudio/Dawn");
                    studio.mainTexture=look==2?reef:dawn;
                }
                skyRenderer.sharedMaterial=look==0?paint:studio;
                solid.gameObject.SetActive(look==0);
                light.gameObject.SetActive(look==0);
                photoSet=look;
            }
            if(look==0)return;
            studio.SetVector(Scene,scene);
            studio.SetVector(Pool,pool);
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
            if(studio)Object.Destroy(studio);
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
