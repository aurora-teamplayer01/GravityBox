using GravityBox.Venom;
using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;

namespace AlienPet.Abyss
{
    // Millimetres in the fixed chamber's frame. No extra floor or exit physics.
    internal sealed partial class GlassHouse : System.IDisposable
    {
        static readonly int Light=Shader.PropertyToID("_Light"), Foot=Shader.PropertyToID("_Foot");
        static readonly int Pulse=Shader.PropertyToID("_Pulse"), Wind=Shader.PropertyToID("_Wind"),
                            Tint=Shader.PropertyToID("_Color");
        readonly Material enamel;
        readonly COgheSlimeBounce[] springs;
        readonly COgheSlimeFan fan;
        readonly RailArt[] rails;
        readonly MaterialPropertyBlock readback;
        readonly Mesh set;
        readonly Transform root;
        readonly VenomCampaign game;
        readonly Vector3 exit;
        static readonly int Bore=Shader.PropertyToID("_Bore");
        bool closed;
        public readonly GlassDrop Drop;
        public GlassHouse(VenomCampaign campaign,Shader shader){
            game=campaign;
            Drop=game.GetComponentInChildren<GlassDrop>(true);
            var room=game.Slime;
            var frame=game.Root;
            var a=frame.InverseTransformPoint(game.Owner.Outlet.position);
            exit=a*1000;
            var shell=new HabitatMesh();
            shell.Observation(room.RoomMin*1000,room.RoomMax*1000,exit,game.Owner.ApertureRadius*1000);
            springs=game.GetComponentsInChildren<COgheSlimeBounce>(true);
            if(springs.Length!=0)readback=new MaterialPropertyBlock();
            fan=game.GetComponentInChildren<COgheSlimeFan>(true);
            if(fan){
                // The old fan toggles these renderers every frame. Keep the
                // mechanism live but print its air flow in the new glass.
                foreach(var r in fan.AirGlow)if(r)r.forceRenderingOff=true;
            }
            var doors=game.GetComponentsInChildren<COgheSlimeDoor>(true);
            var free=game.GetComponentInChildren<FreeGlass>(true);
            shell.Fixtures(game,springs,fan,doors,exit,free);
            set=shell.Upload("Observation chamber • "+game.Definition.Id);
            enamel=new Material(shader);
            var extent=500*(room.RoomMax-room.RoomMin);
            enamel.SetVector("_Bay",new Vector4(extent.x,extent.y,500*(room.RoomMax.y+room.RoomMin.y),Sign(exit.x)));
            enamel.SetVector(Bore,new Vector4(exit.x,exit.y,1,1000*game.Owner.ApertureRadius));
            root=new GameObject("Glass House • lab").transform;
            root.SetParent(frame,false);
            root.localScale=.001f*Vector3.one;
            Paint(root,set,enamel);
            if(free)InstallAir(shell,free);
            rails=new RailArt[doors.Length];
            for(int i=0;i<doors.Length;i++)rails[i]=new RailArt(doors[i],shell,enamel);
        }

        static MeshRenderer Paint(Transform part,Mesh mesh,Material enamel){
            part.gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;
            var paint=part.gameObject.AddComponent<MeshRenderer>();
            paint.sharedMaterial=enamel;
            paint.shadowCastingMode=ShadowCastingMode.Off;
            paint.receiveShadows=false;
            return paint;
        }

        // Follow the authored body and telescoping leaf directly, including
        // retries. These children only render and never add any colliders.
        sealed class RailArt
        {
            readonly COgheSlimeDoor door;
            readonly (Mesh mesh,MeshRenderer renderer) crate,leaf;
            readonly MeshFilter body;
            readonly Mesh seated;
            bool loaded;
            public RailArt(COgheSlimeDoor door,HabitatMesh shell,Material enamel){
                this.door=door;
                (Mesh,MeshRenderer) Mount(Transform parent,string label,Vector3 scale){
                    var part=new GameObject(label).transform;
                    part.SetParent(parent,false);
                    part.localScale=scale;
                    var mesh=shell.Upload(label);
                    shell.Clear();
                    return (mesh,Paint(part,mesh,enamel));
                }
                shell.Clear();
                shell.RamBlock(door.Pad.Crate,false);
                crate=Mount(door.Pad.Crate.Body.transform,"Ram block",.001f*Vector3.one);
                body=crate.renderer.GetComponent<MeshFilter>();
                shell.RamBlock(door.Pad.Crate,true);
                seated=shell.Upload("Ram block on pad");
                shell.Clear();
                var size=door.HalfSize*2000;
                shell.Shutter(size);
                leaf=Mount(door.Leaf,"Retracting shutter",new(1/size.x,1/size.y,.001f/door.Leaf.localScale.z));
                Draw();
            }
            public void Draw(){
                bool onPad=door.Pad.Loaded;
                if(loaded!=onPad){
                    loaded=onPad;
                    body.sharedMesh=loaded?seated:crate.mesh;
                }
                // Stowed leaves retain a small transform for the old model.
                // The new lintel hides them once the retraction ends.
                leaf.renderer.enabled=door.Closed || door.Leaf.localScale.y>door.HalfSize.y*2*door.OpenScale+.0001f;
            }
            public void Dispose(){
                Release(crate);Release(leaf);
                if(seated)Object.Destroy(seated);
                static void Release((Mesh mesh,MeshRenderer renderer) part){
                    if(part.mesh)Object.Destroy(part.mesh);
                    if(part.renderer)Object.Destroy(part.renderer.gameObject);
                }
            }
        }

        public void Draw(Cloud pet,float t,bool reduced,bool locked){
            foreach(var rail in rails)rail.Draw();
            if(jets!=null)ShowAir(reduced);
            if(closed!=locked){
                closed=locked;
                enamel.SetVector(Bore,new Vector4(exit.x,exit.y,locked?0:1,1000*game.Owner.ApertureRadius));
            }
            var center=root.InverseTransformPoint(pet.Mid);
            var basePt=root.InverseTransformPoint(pet.Base);
            float light=reduced?0:.5f+.5f*Sin(3.1f*t);
            float arrival=1-SmoothStep(0,1,InverseLerp(43,163,(exit-center).magnitude));
            if(fan){
                var rotor=reduced?Vector3.right:fan.Blades.localRotation*Vector3.right;
                enamel.SetVector(Wind,new Vector4(rotor.x,rotor.y,reduced?0:Repeat(t,8),fan.isActiveAndEnabled && fan.Running?1:0));
            }
            if(readback!=null){
                // The physics component flashes only the band that was hit.
                // Reuse its exact lamp colour. Clear an old pulse on retry.
                Vector4 pulse=default;
                if(game.Slime.Bounces!=0 && game.Matter.SimulationTime-game.Slime.LastBounceAt<=.18f)
                    for(int i=0;i<springs.Length;i++){
                        var spring=springs[i];
                        spring.Glow[0].GetPropertyBlock(readback);
                        pulse[i]=InverseLerp(spring.Idle.a,spring.Lit.a,readback.GetColor(Tint).a);
                    }
                enamel.SetVector(Pulse,pulse);
            }
            enamel.SetVector(Foot,new Vector4(basePt.x,basePt.z,center.y,pet.Radii.x));
            enamel.SetVector(Light,new Vector4(light,arrival,game.Matter.EscapedCount/32f,pet.Power));
        }
        public void Dispose(){
            foreach(var rail in rails)rail.Dispose();
            if(jets!=null)foreach(var jet in jets)if(jet.Mesh)Object.Destroy(jet.Mesh);
            if(root)Object.Destroy(root.gameObject);
            if(set)Object.Destroy(set);
            if(enamel)Object.Destroy(enamel);
        }
    }

    internal sealed partial class HabitatMesh
    {
        // The same bevels, enamel fittings and paired amber lights as Home.
        // Far wall, chamber, footplate, hardware and open outlet share one batch.
        public void Observation(Vector3 low,Vector3 high,Vector3 port,float bore){
            if((Abs(port.y-high.y)<.01f || Abs(port.y-low.y)<.01f) && Abs(port.x)<high.x-bore){
                // Author in the side-port frame so the *whole* lip, pane
                // and vent share the same cutout after the quarter turn.
                float y=(high.y+low.y)*.5f,h=high.y-y;
                int first=positions.Count;
                Observation(new(-h,-high.x,low.z),new(h,high.x,high.z),new(port.y>y?h:-h,-port.x,port.z),bore);
                for(int i=first;i<positions.Count;i++){
                    var v=positions[i];var n=normals[i];
                    positions[i]=new(-v.y,v.x+y,v.z);
                    normals[i]=new(-n.y,n.x,n.z);
                }
                return;
            }
            const int ink=0x132738, steel=0x658197, pearl=0xe9f3ed, jade=0x74ffdf, amber=0xffb14c;
            float x=high.x, bot=low.y, top=high.y, mid=.5f*(bot+top), height=top-bot;
            int side=port.x<0?-1:1;
            Sprite(new(0,mid,245),Max(3500,x+1500),Max(3500,height*.5f+1500),ink,-1);
            Sprite(new(0,mid,high.z),x,height*.5f,jade,2);
            Housing(new(0,bot-19,0),2*x+42,38,200,steel,5,1);
            Housing(new(0,top+19,0),2*x+42,38,200,steel,5,1);
            for(int d=-1;d<=1;d+=2){
                float y=d<0?bot:top;
                Housing(new(0,y+d*37,0),2*x-25,28,164,ink,11);
                Housing(new(0,y+d*26,-99),2*x+21,20,15,pearl,6);
                Housing(new(0,y+d*10,-101),2*x-17,8,6,ink,2);
                Housing(new(0,y+d*9,-104),2*x-45,3,4,jade,1,Lamp);
                Housing(new(0,y+d*42,-80),210,11,10,steel,4);
                for(int sign=-1;sign<=1;sign+=2){
                    float edge=sign*(x+7);
                    float cap=y+d*18;
                    Housing(new(edge,cap,-3),47,43,207,pearl,11);
                    Housing(new(edge,cap,-107),32,26,10,ink,8);
                    Housing(new(edge,cap,-114),14,6,5,jade,2,Lamp);
                    for(int vent=0;vent<Max(1,RoundToInt(x/300));vent++)
                        Housing(new(sign*x*(vent+.53f)/Max(1,RoundToInt(x/300)),y+d*27,-107),88,8,5,steel,3,3);
                }
            }

            for(int sign=-1;sign<=1;sign+=2){
                float edge=sign*(x+12);
                // Leave the wall open over the actual outlet cross section.
                void Post(float a,float b){
                    float h=b-a;
                    Housing(new(edge,(a+b)*.5f,0),24,h,189,ink,4);
                    Housing(new(edge,(a+b)*.5f,-97),18,h,11,steel,5);
                    Housing(new(edge-3*sign,(a+b)*.5f,-104),3,h-11,4,0xb7dedf,1);
                }
                if(sign!=side)Post(bot,top);
                else{Post(bot,port.y-bore);Post(port.y+bore,top);}
                for(int d=-1;d<=1;d+=2){
                    float y=d>0?top-44:bot+44;
                    if(sign==side && Abs(y-port.y)<bore+61)continue;
                    Housing(new(edge,y,-98),32,91,18,steel,8);
                    Housing(new(edge,y,-108),21,78,8,ink,6);
                    Housing(new(edge,y-d*9,-114),10,33,6,amber,4,Lamp);
                    Housing(new(edge,y+d*17,-114),10,6,6,pearl,2,Lamp);
                }
            }
            // Turned sleeve, no front cap across the path. The section
            // begins exactly at the hole radius and grows outwards.
            void Sleeve(float from,float to,float r1,float r2,int color,int kind=0){
                const int n=48;
                var outwards=Vector3.right*side;
                for(int i=0;i<=n;i++){
                    float a=i*(2*PI/n);
                    Vector3 radial=new(0,Cos(a),Sin(a));
                    Vector3 normal=(radial*(to-from)+outwards*(r1-r2)).normalized;
                    int k=positions.Count;
                    Add(port+outwards*from+radial*r1,normal,color,kind,0);
                    Add(port+outwards*to+radial*r2,normal,color,kind,0);
                    if(i>0)Quad(k-2,k-1,k+1,k);
                }
            }
            Sleeve(69,0,bore,bore,ink);
            Sleeve(0,0,bore,bore+6,jade,Lamp);
            Sleeve(0,4,bore+6,bore+10,pearl);
            Sleeve(4,9,bore+10,bore+10,jade,Lamp);
            Sleeve(9,13,bore+10,bore+13,steel);
            Sleeve(13,24,bore+13,bore+13,pearl);
            Sleeve(24,29,bore+13,bore+7,steel);
            Sleeve(29,68,bore+7,bore+7,ink);
            Sleeve(68,69,bore+7,bore,steel);
        }
    }
}
