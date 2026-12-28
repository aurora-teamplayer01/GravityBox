using UnityEngine;
using static UnityEngine.Mathf;

namespace AlienPet.Abyss
{
    internal sealed partial class GlassHouse
    {
        // Independent drives share the same chamber enamel. Each wake and
        // rotor stays on the back pane behind the pet, slots and shutters.
        struct AirPrint
        {
            public FreeUnit Unit;
            public Mesh Mesh;
            public MeshRenderer Paint;
            public float Travel;
        }
        static readonly int AirDrift=Shader.PropertyToID("_AirDrift");
        AirPrint[] jets;
        MaterialPropertyBlock airMode;
        float lastGust;

        void InstallAir(HabitatMesh mesh,FreeGlass room){
            int count=0;
            foreach(var u in room.Units)if(u.Kind is FreeKind.Wind or FreeKind.Sweep or FreeKind.Vortex or FreeKind.Pole or FreeKind.Rail or FreeKind.Gel)count++;
            if(count==0)return;
            jets=new AirPrint[count];
            airMode=new MaterialPropertyBlock();
            int k=0;
            foreach(var u in room.Units){
                bool field=u.Kind is FreeKind.Pole or FreeKind.Vortex;
                bool flux=u.Kind is FreeKind.Rail or FreeKind.Gel;
                if(!field && !flux && u.Kind!=FreeKind.Wind && u.Kind!=FreeKind.Sweep)continue;
                mesh.Clear();
                if(flux)mesh.FluxPrint(u,k);
                else if(field)mesh.FieldPrint(u);else mesh.AirPrint(u,k);
                var part=new GameObject(flux?"Flux chamber":field?"Field indicator":"Recessed turbine").transform;
                part.SetParent(root,false);
                if(field){
                    float z=58-k*2;
                    part.localPosition=(Vector3)(u.Centre*1000)+new Vector3(0,-z*.1f,z);
                }
                var panel=mesh.Upload(flux?"Flux print":field?"Field print":"Wind tunnel");
                jets[k++]=new AirPrint{Unit=u,Mesh=panel,Paint=Paint(part,panel,enamel)};
            }
            ShowAir(false);
        }
        void ShowAir(bool reduced){
            float now=game.Matter.SimulationTime;
            for(int i=0;i<jets.Length;i++){
                ref var jet=ref jets[i];
                float speed=jet.Unit.WindScale;
                if(jet.Unit.Kind==FreeKind.Sweep){
                    var offset=(Vector3)jet.Unit.Offset*1000;
                    jet.Paint.transform.localPosition=offset;
                    airMode.SetVector(AirDrift,offset);
                }
                if(jet.Unit.Kind is FreeKind.Rail or FreeKind.Gel){
                    var u=jet.Unit;
                    float drive=speed*Sign(u.Force.x);
                    if(now<lastGust || reduced)jet.Travel=0;
                    else jet.Travel=Repeat(jet.Travel+(now-lastGust)*drive*(u.Kind==FreeKind.Rail?3.4f:.32f),8);
                    airMode.SetVector(Wind,new Vector4(u.Size.x*500,u.Size.y*500,jet.Travel,drive));
                    jet.Paint.SetPropertyBlock(airMode);
                    continue;
                }
                if(jet.Unit.Kind is FreeKind.Vortex or FreeKind.Pole){
                    var u=jet.Unit;
                    bool whirl=u.Kind==FreeKind.Vortex;
                    float signed=speed*Sign(u.Force.x);
                    float rate=Clamp(Abs(u.Force.x)*.065f,.42f,1.65f);
                    if(now<lastGust || reduced)jet.Travel=0;
                    else jet.Travel=Repeat(jet.Travel+(now-lastGust)*signed*rate,4);
                    float spin=whirl?jet.Travel*PI*.5f:0;
                    airMode.SetVector(Wind,new Vector4(Cos(spin),Sin(spin),jet.Travel,signed));
                    jet.Paint.SetPropertyBlock(airMode);
                    continue;
                }
                if(now<lastGust || reduced)jet.Travel=0;
                else jet.Travel=Repeat(jet.Travel+(now-lastGust)*speed*1.8f,8);
                float turn=jet.Travel*PI*3;
                airMode.SetVector(Wind,new Vector4(Cos(turn),Sin(turn),jet.Travel,speed));
                jet.Paint.SetPropertyBlock(airMode);
                if(jet.Unit.Kind==FreeKind.Sweep)airMode.SetVector(AirDrift,Vector4.zero);
            }
            lastGust=now;
        }
    }

    internal sealed partial class HabitatMesh
    {
        public void AirPrint(FreeUnit u,int index){
            var dir=u.Force.normalized;
            var side=new Vector2(-dir.y,dir.x);
            float angle=u.Angle*Deg2Rad;
            var x=new Vector2(Cos(angle),Sin(angle));
            var y=new Vector2(-x.y,x.x);
            var h=u.Size*500;
            float range=Abs(Vector2.Dot(side,x))*h.x+Abs(Vector2.Dot(side,y))*h.y;
            bool vertical=Abs(dir.y)>Abs(dir.x);
            float axis=vertical?2*Sign(dir.y):Sign(dir.x);
            var centre=(Vector3)u.Centre*1000;
            centre.z=80-index*2;
            // Correct for the slight downward viewing angle, as on the
            // introductory fan. Project back to the physical mid-plane.
            centre.y-=centre.z*.1f;
            // Keep the corners of the physical box. Shear its local printed
            // streamlines along the actual force, including diagonal gusts.
            void Corner(float a,float b){
                Vector2 xy=x*(a*h.x)+y*(b*h.y);
                float lane=Vector2.Dot(xy,side)/Max(1,range);
                Add(centre+(Vector3)xy,Vector3.back,0x79cfff,Airway,axis,
                    vertical?lane:a,vertical?b:lane);
            }
            int first=positions.Count;
            Corner(-1,-1);Corner(-1,1);Corner(1,1);Corner(1,-1);
            Quad(first,first+1,first+2,first+3);
            var hub=centre+(Vector3)FanBase(u,out float radius);
            if(u.Kind==FreeKind.Sweep){
                // The turbine travels over its guide, behind solid devices.
                hub.z=38;
                hub.y+=(centre.z-hub.z)*.1f;
            }else hub.z-=8;
            TurbineHub(hub,radius);
        }

        // Fan hub, rail and motion cue use the same local origin (mm).
        internal static Vector2 FanBase(FreeUnit u,out float radius){
            var dir=u.Force.normalized;
            float angle=u.Angle*Deg2Rad;
            var x=new Vector2(Cos(angle),Sin(angle));
            var y=new Vector2(-x.y,x.x);
            var h=u.Size*500;
            float dx=Max(.001f,Abs(Vector2.Dot(dir,x)));
            float dy=Max(.001f,Abs(Vector2.Dot(dir,y)));
            float extent=Min(h.x/dx,h.y/dy);
            radius=Min(43,Min(h.x,h.y)*.62f);
            // A diagonal jet may meet the floor before it reaches the end
            // of its long axis. Keep the whole fan inside the printable area.
            float inset=radius+24;
            float clear=Min((h.x-inset)/dx,(h.y-inset)/dy);
            return -dir*Clamp(extent-radius*2.25f,0,Max(0,clear));
        }
    }
}
