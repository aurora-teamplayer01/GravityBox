using UnityEngine;
using static UnityEngine.Mathf;
using static AlienPet.Abyss.PetUI;

namespace AlienPet.Abyss
{
    internal sealed partial class HabitatMesh
    {
        internal const int LinearInk=0x67deed,OrbitInk=0xfaa2cc;

        // Thin, intermittent marks on the rear pane. The rail is traversable
        // in both directions, the moving disc alone has a physical outline.
        void TravelPrint(FreeUnit u){
            bool orbit=u.Kind==FreeKind.Orbit;
            var centre=u.Centre*1000;
            if(u.Kind==FreeKind.Sweep)centre+=FanBase(u,out _);
            var sweep=u.Travel*1000;
            int ink=orbit?OrbitInk:LinearInk;
            static Vector3 Back(Vector2 p,float z=47)=>new(p.x,p.y-z*.1f,z);
            void Dash(Vector2 a,Vector2 b){
                Vector2 t=(b-a).normalized;
                var n=new Vector2(-t.y,t.x)*2.35f;
                int start=positions.Count;
                void Point(Vector2 p)=>Add(Back(p),Vector3.back,0xaac7c8,Solid,0);
                Point(a+n);Point(b+n);Point(b-n);Point(a-n);
                Quad(start,start+1,start+2,start+3);
            }
            void Terminal(Vector2 p){
                Bearing(Back(p,45),13,3,0x527888,Solid,12);
                Bearing(Back(p,42),7,2,ink,Lamp,10);
            }
            if(orbit){
                Vector2 Node(float t)=>centre+new Vector2(sweep.x*Cos(t),sweep.y*Sin(t));
                const float step=2*PI/48;
                for(int j=0;j<48;j++){
                    float a=step*j;
                    Dash(Node(a),Node(a+step*.67f));
                    if(j%12==0)Terminal(Node(a));
                }
            }else{
                int count=Clamp(CeilToInt(sweep.magnitude*2/38f),4,68);
                Vector2 a=centre-sweep,step=2*sweep/count;
                for(int j=0;j<count;j++)Dash(a+j*step,a+(j+.64f)*step);
                Terminal(a);Terminal(centre+sweep);
            }
        }

        void Glider(float r,bool orbit){
            Bearing(default,r,68,0x28505b,Solid,32);
            Bearing(new(0,0,-33),.96f*r,6,0xb1f472,Lamp,32);
            Bearing(new(0,0,-37),.86f*r,6,Socket,Solid,32);
            Bearing(new(0,0,-40),.69f*r,6,orbit?OrbitInk:LinearInk,Lamp,26);
            Bearing(new(0,0,-44),.60f*r,5,0x153648,Solid,26);
        }
    }

    internal sealed partial class GlassCircuitArt
    {
        // A short tangent cue stays legible while holding a drag. At a
        // turn-around, indicate the departing direction rather than flickering.
        internal static Vector2 TravelDirection(FreeUnit u){
            if(u.Kind!=FreeKind.Orbit && u.Velocity.sqrMagnitude<.0004f)
                return -u.Offset.normalized;
            return u.Velocity.normalized;
        }

        static void DriveCue(PetUI ui,FreeUnit u,Vector2 at,float radius){
            if(radius<5 || at.y<94+radius*.6f || at.y>730-radius*.6f)return;
            var v=TravelDirection(u);
            v.y=-v.y;
            var side=new Vector2(-v.y,v.x);
            bool orbit=u.Kind==FreeKind.Orbit;
            var ink=C(orbit?HabitatMesh.OrbitInk:HabitatMesh.LinearInk);
            if(orbit){
                // A scythe and its satellite identify the moving orbit.
                float a=Atan2(v.y,v.x);
                ui.Arc(at.x,at.y,.77f*radius,.087f*radius,a-1.18f,a+1.18f,ink);
                var p=at+side*radius*.77f;
                ui.Dot(p.x,p.y,Max(1.5f,radius*.081f),ink);
                ui.Tri(at+v*radius*.44f,at+(side-v)*radius*.27f,at-(side+v)*radius*.27f,White);
            }else{
                for(int j=0;j<2;j++){
                    var tip=at+v*radius*(.4f-.4f*j);
                    var heel=tip-v*radius*.29f;
                    var arm=side*radius*.315f;
                    float line=Max(1.55f,radius*.106f);
                    Hairline(ui,heel-arm,tip,line,j==0?White:ink);
                    Hairline(ui,heel+arm,tip,line,j==0?White:ink);
                }
            }
        }

        static void SweepCue(PetUI ui,FreeUnit u,Vector2 hub){
            var v=TravelDirection(u);
            v.y=-v.y;
            if(hub.y<124 || hub.y>700)return;
            var side=new Vector2(-v.y,v.x);
            var tip=hub+v*27;
            var heel=tip-v*6;
            ui.Tri(tip+v*2,heel+side*6-v*2,heel-side*6-v*2,Navy);
            ui.Tri(tip,heel+side*4,heel-side*4,C(HabitatMesh.LinearInk));
        }

        // The mint sector shows the nominal fully open window. The centre
        // follows the real blade, including a hold while the last nodes cross.
        static void TempoDial(PetUI ui,FreeUnit u,Vector2 drive,float now,Color state,bool reduced){
            if(drive.y<106 || drive.y>718)return;
            const float twelve=-PI*.5f,tau=2*PI;
            var angle=twelve+tau*Repeat((now+u.Phase)/u.Cycle,1);
            var hand=new Vector2(Cos(angle),Sin(angle));
            float pulse=u.Shutting&&!reduced?.52f+.17f*Sin(now*16):.31f;
            ui.Glow(drive.x,drive.y,22,Alpha(state,pulse));
            ui.Dot(drive.x,drive.y,12,Navy);
            ui.Arc(drive.x,drive.y,9,2.1f,0,tau,C(0x547381));
            ui.Arc(drive.x,drive.y,9,2.9f,twelve+tau*u.OpenStart,twelve+tau*u.OpenEnd,Mint);
            var tick=drive+hand*9;
            ui.Dot(tick.x,tick.y,3,Navy);
            ui.Dot(tick.x,tick.y,2,White);
            ui.Dot(drive.x,drive.y,4,state);
        }
    }
}
