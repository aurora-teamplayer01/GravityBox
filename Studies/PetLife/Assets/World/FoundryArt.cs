using UnityEngine;
using static UnityEngine.Mathf;
using static AlienPet.Abyss.PetUI;

namespace AlienPet.Abyss
{
    internal sealed partial class GlassCircuitArt
    {
        // The enamel icons are anchored to the moving sensor lips. Tools
        // sample the fixed-step mechanism clock, never the UI animation clock.
        void DrawFoundry(PetUI ui,bool reduced,bool play){
            var t=circuit.Tank;
            if(!t || t.Number<21)return;
            var view=game.Owner.View;
            float scale=view.pixelHeight/(2*view.orthographicSize*ui.Unit);
            float left=ui.Local(view.pixelRect.min).x,right=ui.Local(view.pixelRect.max).x;
            Vector2 At(Vector2 p)=>ui.Local(view.WorldToScreenPoint(game.Root.TransformPoint(new Vector3(p.x,p.y,FasciaZ))));
            int count=circuit.Pressed;
            float time=reduced?0:t.ToolTime;
            for(int i=0;i<t.Marks.Length;i++){
                if(!VisiblePad(i))continue;
                for(int alt=0;alt<2;alt++){
                    if(alt==1 && !t.HasAlt(i))continue;
                    var kind=alt==1?t.AltKinds[i]:t.Marks[i].Kind;
                    var p=alt==1?t.AltPoints[i]:circuit.Points[i];
                    var station=At(p);
                    float w=circuit.Widths[i]*scale;
                    if(alt==1 && play && i==count && t.RouteOpen(i,true) && !t.RouteOpen(i,false) &&
                       (station.x<left+8 || station.x>right-8 || station.y<103 || station.y>720)){
                        var petPoint=ui.Local(view.WorldToScreenPoint(game.Slime.Centre()));
                        Edge(ui,station,petPoint,left,right);
                    }
                    if(station.x<left-w || station.x>right+w || station.y<77 || station.y>740+scale*.25f)continue;
                    bool done=i<count && (t.UsedAlt(i)==(alt==1));
                    bool live=i==count && !t.Moving && t.RouteOpen(i,alt==1);
                    if(alt==1 && station.y>98 && station.y<728){
                        float span=Max(16,w-8);
                        ui.Box(station.x-span*.5f,station.y-4,span,9,4,Navy);
                        ui.Box(station.x-span*.5f+2,station.y-2,span-4,5,2,live?Gold:done?Mint:Dim);
                        if(done)ui.Icon("check",station.x,station.y,12,Navy);
                        if(kind=="float" && !t.RouteOpen(i,true))ui.Icon("lock",station.x,station.y,14,Navy);
                        if(live && play && !game.Slime.Pulling && station.y>128)
                            Chevron(ui,station-Vector2.up*(15+3*Sin(time*4)),Vector2.up);
                    }
                    if(string.IsNullOrEmpty(kind) || kind is "rest" or "air" or "fish")continue;
                    if(kind is "fan" or "jet"){
                        var mouth=At(t.SteamCentre(i));
                        if(mouth.y>109 && mouth.y<710)SteamTool(ui,mouth,kind=="jet",t,i,scale,reduced);
                    }else if(kind=="brush" && !done){
                        float height=scale*.12f;
                        if(station.y-height>110 && station.y<735){
                            float phase=t.BrushPhase;
                            float stroke=phase<=1?phase:Clamp01(3-2*phase);
                            float length=Min(.16f*scale,w*.78f);
                            float x=station.x+(stroke-.5f)*length,y=station.y-height;
                            Color color=phase<1?C(0xff986b):C(0x93d9f3);
                            ui.Box(station.x-length*.5f-4,y-5,length+8,5,2,Alpha(Navy,.78f));
                            ui.Box(x-6,y-6,12,9,3,Navy);
                            ui.Box(x-4,y-4,8,5,2,color);
                            for(int k=-2;k<=2;k++){
                                float sx=x+k*3;
                                ui.Line(sx,y+1,sx+(phase<1?-2:1),Min(station.y-9,y+14-Abs(k)),2.1f,color);
                            }
                        }
                    }
                    if(station.y<98 || station.y>706 || station.x<left-12 || station.x>right+12)continue;
                    // Keep the centre clear for the actual landing check, and
                    // print the symbol just underneath the coloured sensor.
                    var face=station+new Vector2(0,15);
                    if(kind=="timed"){
                        float grip=t.GripIndex==i?t.Grip:1;
                        for(int k=0;k<3;k++){
                            float x=face.x-9+9*k;
                            ui.Line(x-2,face.y+3,x+2,face.y-3,5,Navy);
                            ui.Line(x-2,face.y+3,x+2,face.y-3,2.5f,k<grip*3?Gold:Dim);
                        }
                    }else if(kind=="iris"){
                        float eye=t.EyeOpen || done?1:.08f;
                        Color edge=done?Mint:t.LidPhase>=2.2f?C(0xff9368):Gold;
                        ui.Box(face.x-15,face.y-9,30,18,8,Navy);
                        ui.Box(face.x-12,face.y-6*eye,24,12*eye,7,edge);
                        if(eye>.5f){
                            ui.Dot(face.x,face.y,4,Navy);ui.Dot(face.x+1,face.y-1,1.5f,White);
                        }
                    }else if(kind is "key" or "lock" or "disc" or "round" or "wedge" or "slot" or "float"){
                        // C29's cargo die accepts the striped crate, not a wedge.
                        var item=kind=="slot" && t.Number==29?"crate":kind;
                        DieBadge(ui,face,item,done?Mint:PrintColour(item),1);
                    }else if(kind is "power" or "valve" or "crate" or "pulley" or "cool" or "teeth" or "slope"){
                        DieBadge(ui,face,kind,done?Mint:live?Gold:C(0xb5dbe0),.86f);
                    }
                }
            }
            if(!play || game.Matter.EscapedCount!=0)return;
            if(t.Heat>0 && t.Breath>=1){
                float f=1-t.Heat;
                var hot=C(0xff9262);
                ui.Box(135,104,120,19,10,Navy);
                ui.Icon("sun",148,113,13,hot);
                ui.Box(160,110,86,7,4,C(0x33576f));
                ui.Box(160,110,Max(4,f*86),7,3,f<.25f?C(0xff604d):hot);
            }
            if(t.Imprint==null && !t.Reprinting && t.ToolTime-t.WashAt>.38f)return;
            var pet=ui.Local(view.WorldToScreenPoint(game.Slime.Centre()));
            var tag=pet-new Vector2(0,Clamp(scale*.092f,29,54));
            tag.y=Clamp(tag.y,125,708);
            if(t.Imprint!=null){
                Color signal=PrintColour(t.Imprint);
                float pop=reduced?0:Clamp01(1-(t.ToolTime-t.StampAt)*2.8f);
                ui.Glow(tag.x,tag.y,19+7*pop,Alpha(signal,.36f));
                DieBadge(ui,tag,t.Imprint,signal,1.22f+.22f*pop);
            }
            if(t.Reprinting){
                ui.Dot(tag.x,tag.y,10,Navy);
                ui.Arc(tag.x,tag.y,7,2,time*5,time*5+PI*1.5f,Gold);
            }
            float flash=Clamp01(1-(t.ToolTime-t.WashAt)/.38f);
            if(!reduced && flash>0)ui.Arc(tag.x,tag.y,16+14*(1-flash),2,0,PI*2,Alpha(White,flash));
        }

        static Color PrintColour(string kind)=>kind switch{
            "key" or "lock"=>Gold,
            "wedge" or "slot"=>C(0xff967c),
            "disc" or "round"=>Lilac,
            _=>C(0x81e5ff)
        };

        static void DieBadge(PetUI ui,Vector2 at,string kind,Color face,float s){
            float x=at.x,y=at.y;
            bool socket=kind is "round" or "slot" or "lock";
            ui.Dot(x,y,10*s,Navy);
            ui.Arc(x,y,8.8f*s,1.3f*s,0,PI*2,face);
            if(socket)ui.Dot(x,y,8*s,face);
            Color ink=socket?Navy:face;
            void Stroke(float a,float b,float c,float d,float w=2)=>ui.Line(x+a*s,y+b*s,x+c*s,y+d*s,w*s,ink);
            switch(kind){
                case "lock":case "key":
                    ui.Arc(x-2.8f*s,y,2.6f*s,1.9f*s,0,PI*2,ink);
                    Stroke(-1,0,6,0);Stroke(4,0,4,3);break;
                case "slot":case "wedge":
                    ui.Tri(at+new Vector2(-5,4)*s,at+new Vector2(0,-5)*s,at+new Vector2(5,4)*s,ink);break;
                case "round":case "disc":
                    ui.Dot(x,y,4.7f*s,ink);break;
                case "crate":
                    ui.Box(x-5*s,y-5*s,10*s,10*s,2*s,ink);
                    ui.Box(x-3*s,y-1*s,6*s,2*s,1*s,Navy);break;
                case "teeth":
                    for(int j=-1;j<=1;j++)Stroke(4*j,-4,4*j,4-Abs(j)*2);
                    break;
                case "power":
                    Stroke(1,-5,-3,0);Stroke(-3,0,3,0);Stroke(3,0,-1,5);break;
                case "slope":
                    Stroke(-4,2,4,-4);Stroke(-2,5,5,0);break;
                case "cool":
                    for(int j=0;j<3;j++){
                        float a=j*PI/3;
                        Stroke(-5*Cos(a),-5*Sin(a),5*Cos(a),5*Sin(a),1.5f);
                    }
                    break;
                default:
                    ui.Arc(x,y,4.8f*s,1.6f*s,0,PI*2,ink);
                    if(kind=="valve"){Stroke(0,-5,0,5);Stroke(-5,0,5,0);}
                    else if(kind=="pulley")ui.Dot(x,y,2*s,ink);
                    break;
            }
        }

        static void SteamTool(PetUI ui,Vector2 centre,bool up,TankChamber tank,int i,float scale,bool reduced){
            bool hot=tank.Heating(i),warn=tank.Powered(i) && tank.Cycle(i)>=1.3f;
            Color heat=hot?C(0xff8654):warn?Gold:C(0xa8d6df);
            var dir=up?Vector2.down:Vector2.right*tank.PushDirection(i);
            var side=new Vector2(dir.y,-dir.x);
            float depth=Min(42,.095f*scale);
            Vector2 nozzle=centre-dir*depth;
            ui.Line(nozzle.x-13*side.x,nozzle.y-13*side.y,nozzle.x+13*side.x,nozzle.y+13*side.y,8,Navy);
            for(int k=-1;k<=1;k++){
                Vector2 q=nozzle+side*(8*k);
                ui.Dot(q.x,q.y,2.15f,heat);
            }
            if(!hot && !warn)return;
            for(int j=0;j<3;j++){
                float progress=hot?(reduced?.65f:Repeat(tank.ToolTime*2.1f+j*.33f,1)):.18f;
                var head=nozzle+dir*(4+progress*depth*1.75f)+side*((j-1)*9);
                var tail=head-dir*8;
                Color shade=Alpha(heat,hot?.35f+.65f*Sin(progress*PI):.75f);
                ui.Line(head.x,head.y,tail.x-side.x*4,tail.y-side.y*4,2.3f,shade);
                ui.Line(head.x,head.y,tail.x+side.x*4,tail.y+side.y*4,2.3f,shade);
            }
        }
    }
}
