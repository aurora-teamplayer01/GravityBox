using UnityEngine;
using static UnityEngine.Mathf;
using static AlienPet.Abyss.PetUI;

namespace AlienPet.Abyss
{
    public sealed partial class LifeGame
    {
        // Fixed north-up view. Show *all* switches at once, even when the
        // camera cannot see them. No path, destination arrow or order.
        bool holdingFreeMap;

        // A pair of supplies can be closer than one icon on the large maps.
        // Keep the leader on the exact ledge and offset only its badge.
        static readonly Vector2[] FreePinOffsets={
            new(0,-17),new(-16,-15),new(16,-15),new(-23,-5),new(23,-5),
            new(0,18),new(-18,14),new(18,14),new(0,-32),new(16,-24),new(-16,-24)
        };
        readonly Vector2[] freeMapPins=new Vector2[6];

        void FreeStatus(){
            if(p.Down)holdingFreeMap=!campaign.Slime.Pulling && p.In(20,750,173,64);
            holdingFreeMap&=p.Held && !campaign.Slime.Pulling;
            ui.Box(21,750,348,62,16,BaseUI);
            DrawFreeMap(false);
            // Magnifier on the map, away from both the launch lane and recall.
            ui.Arc(174,774,5,1.7f,0,2*PI,Dim);
            ui.Line(178,778,182,782,2,Dim);
            var f=circuit.Free;
            for(int i=0;i<f.Required;i++)
                GlassCircuitArt.DrawLockGlyph(ui,new Vector2(273+(i-(f.Required-1)*.5f)*26,770),i,10,f.Lit(i));
            string caption=reef.Warning>0?"Watch the fish!":laserIndex>=0?"Laser!":time<reefUntil?reefNote:
                d.Parasites>0?"Shorter jumps":f.Open?"Exit open":f.Required>1?"Light all seals":"Light the seal";
            ui.Text(caption,273,793,13,f.Open?Mint:LabelUI,true);
        }

        void DrawFreeMap(bool full){
            var f=circuit.Free;
            var s=campaign.Slime;
            var size=s.RoomMax-s.RoomMin;
            float k=full?Min(307/size.x,418/size.y):Min(118/size.x,45/size.y);
            float cx=full?195:95,cy=full?409:781;
            Vector2 Map(Vector2 p)=>new(cx+k*p.x,cy-k*(p.y-s.RoomMin.y-size.y*.5f));
            float x=cx-k*size.x*.5f,y=cy-k*size.y*.5f;
            if(full){
                ui.Box(0,112,390,610,26,Alpha(Navy,.77f));
                ui.Station(18,y-55,354,size.y*k+108,22);
                ui.Text(f.Open?"Exit open":f.Required==1?"Light the seal":"Seals in any order",195,y-31,16,LabelUI,true);
                ui.Text("Release to return",195,cy*2-y+28,13,Dim,true);
            }
            ui.Box(x-1,y-1,size.x*k+2,size.y*k+2,3,Alpha(Dim,.58f));
            ui.Box(x,y,size.x*k,size.y*k,3,Navy);
            if(circuit.Tank.Flooded){
                float h=(circuit.Tank.Surface-s.RoomMin.y)*k;
                ui.Box(x,cy+size.y*k*.5f-h,size.x*k,h,2,Alpha(Mint,.23f));
            }
            void Flow(Vector2 o,Vector2 direction,Color ink){
                var v=new Vector2(direction.x,-direction.y).normalized;
                var a=new Vector2(-v.y,v.x);
                var end=o+v*7;
                ui.Line(o.x-v.x*8,o.y-v.y*8,end.x,end.y,2,ink);
                ui.Tri(end+v*5,end+a*4,end-a*4,ink);
            }
            if(full)foreach(var jet in circuit.Tank.Flows)Flow(Map(jet.Centre),jet.Acceleration,Mint);
            foreach(var u in f.Units){
                if(full && (u.Mobile || u.Kind==FreeKind.Sweep)){
                    bool orbit=u.Kind==FreeKind.Orbit;
                    var tint=C(orbit?HabitatMesh.OrbitInk:HabitatMesh.LinearInk);
                    var anchor=Map(u.Centre);
                    var path=new Vector2(u.Travel.x,-u.Travel.y)*k;
                    if(orbit){
                        for(int j=0;j<24;j++){
                            float t=j*PI/12;
                            var q=anchor+new Vector2(path.x*Cos(t),path.y*Sin(t));
                            ui.Dot(q.x,q.y,j%6==0?1.8f:.85f,tint);
                        }
                    }else{
                        if(u.Kind==FreeKind.Sweep)anchor=Map(u.Centre+HabitatMesh.FanBase(u,out _)*.001f);
                        var from=anchor-path;var to=anchor+path;
                        ui.Line(from.x,from.y,to.x,to.y,1,Alpha(tint,.57f));
                        ui.Dot(from.x,from.y,1.8f,tint);
                        ui.Dot(to.x,to.y,1.8f,tint);
                        if(u.Kind==FreeKind.Sweep){
                            var hub=anchor+new Vector2(u.Offset.x,-u.Offset.y)*k;
                            ui.Dot(hub.x,hub.y,3.4f,tint);
                        }
                    }
                }
                if(u.Kind is FreeKind.Wind or FreeKind.Sweep){
                    if(full)Flow(Map(u.Position),u.Force,White);
                    continue;
                }
                if(u.Kind==FreeKind.Brittle && u.Hits>1)continue;
                if(u.Kind is FreeKind.Rail or FreeKind.Gel){
                    if(!full)continue;
                    var mid=Map(u.Centre);
                    var axis=u.X*u.Half.x;
                    var slope=u.Y*u.Half.y;
                    var fill=Alpha(C(u.Kind==FreeKind.Gel?0xffb65d:0x70cdff),.35f);
                    var nw=Map(u.Centre-axis+slope);var ne=Map(u.Centre+axis+slope);
                    var sw=Map(u.Centre-axis-slope);var se=Map(u.Centre+axis-slope);
                    ui.Tri(nw,ne,sw,fill);ui.Tri(sw,ne,se,fill);
                    if(u.Kind==FreeKind.Rail)
                        Flow(mid,u.X*Sign(u.WindScale*u.Force.x),Alpha(White,Clamp01(Abs(u.WindScale)*1.6f)));
                    else{
                        ui.Arc(mid.x-4,mid.y+2,3,1.35f,0,2*PI,Gold);
                        ui.Arc(mid.x+2,mid.y-4,2,1.25f,0,2*PI,Gold);
                    }
                    continue;
                }
                if(u.Round){
                    var at=Map(u.Position);
                    float r=Max(full?4:1.5f,k*u.Half.x);
                    bool drive=u.Kind==FreeKind.Rotor;
                    ui.Dot(at.x,at.y,r,C(drive?0xffa24e:0xb1f472));
                    if(full)ui.Dot(at.x,at.y,r*.58f,Navy);
                    if(u.Mobile){
                        var ink=C(u.Kind==FreeKind.Orbit?HabitatMesh.OrbitInk:HabitatMesh.LinearInk);
                        if(full){
                            var axis=GlassCircuitArt.TravelDirection(u);
                            axis.y=-axis.y;
                            var side=new Vector2(-axis.y,axis.x);
                            ui.Tri(at+axis*r*.5f,at+(-axis+side)*r*.33f,at+(-axis-side)*r*.33f,ink);
                        }else ui.Dot(at.x,at.y,.75f*r,ink);
                    }
                    if(full && drive){
                        float direction=Sign(u.Force.x);
                        var side=Vector2.right*(direction*r*.54f);
                        ui.Tri(at-side,at+side*.4f-Vector2.up*r*.36f,at+side*.4f+Vector2.up*r*.36f,Gold);
                    }
                    continue;
                }
                if(u.Kind is FreeKind.Pole or FreeKind.Vortex){
                    if(!full)continue;
                    var at=Map(u.Centre);
                    bool vortex=u.Kind==FreeKind.Vortex;
                    float magnitude=u.Force.x*u.WindScale;
                    var ink=Alpha(vortex?Mint:C(magnitude>0?0xff9b73:0x6edbff),.42f+.56f*Abs(u.WindScale));
                    float r=k*u.Half.x;
                    for(int j=0;j<4;j++){
                        float t=j*PI*.5f;
                        ui.Arc(at.x,at.y,r,1.4f,t+.16f,t+1.4f,ink);
                        Vector2 n=new(Cos(t),Sin(t)), tangent=new(-n.y,n.x);
                        Vector2 axis=Sign(magnitude)*(vortex?-tangent:n);
                        var p=at+n*(r*.57f);
                        var d=3*new Vector2(-axis.y,axis.x);
                        ui.Tri(p+axis*3,p-axis*2+d,p-axis*2-d,ink);
                    }
                    continue;
                }
                bool tall=u.Size.y>u.Size.x;
                Vector2 v=tall?u.Y*u.Half.y:u.X*u.Half.x;
                var a=Map(u.Centre-v);var b=Map(u.Centre+v);
                Color color=u.Kind switch{
                    FreeKind.Spring=>C(0xc6ff68),FreeKind.Bounce=>Mint,FreeKind.Brittle=>Gold,FreeKind.Slick or FreeKind.Belt=>Lilac,
                    FreeKind.Gate=>C(0xff8084),_=>Alpha(Dim,.84f)
                };
                if(u.Kind==FreeKind.Gate){
                    a=Vector2.Lerp(a,b,u.Open);
                    if(full && u.Window>0)ui.Dot(b.x,b.y,3.5f,u.Shutting?C(0xff7958):u.Open>=.99f?Mint:Gold);
                }
                ui.Line(a.x,a.y,b.x,b.y,full?5:1.8f,color);
                if(full && u.Kind==FreeKind.Belt)Flow(Map(u.Centre),u.X*Sign(u.Force.x),White);
            }
            var exit=Map(circuit.Door);
            if(full && BoostRoom>=30){
                foreach(int i in f.LaserPads){
                    if(!LaserPad(i))continue;
                    var mid=Map(circuit.Points[i]);
                    var normal=circuit.Normals[i];
                    var half=new Vector2(normal.y,normal.x)*(.5f*k*circuit.Widths[i]);
                    float charge=laserIndex==i?Clamp01(laserSeconds/LaserDelay):0;
                    var a=mid-half;var b=mid+half;
                    ui.Line(a.x,a.y,b.x,b.y,5,Navy);
                    ui.Line(a.x,a.y,b.x,b.y,2,LaserRose);
                    for(int side=-1;side<=1;side+=2){
                        var tip=mid+half*side;
                        var lit=Vector2.Lerp(tip,mid,charge);
                        if(charge>0)ui.Line(tip.x,tip.y,lit.x,lit.y,3,charge>=1?White:Gold);
                        ui.Dot(tip.x,tip.y,2.8f,LaserRose);
                        ui.Dot(tip.x,tip.y,1.2f,White);
                    }
                }
                for(int i=0;i<pickupCount;i++){
                    var item=pickups[i];
                    var ledge=Map(circuit.Points[item.Gate]);
                    var pin=ledge+FreePinOffsets[0];
                    foreach(var offset in FreePinOffsets){
                        var q=ledge+offset;
                        if(q.x<x-4 || q.x>cx*2-x+4 || q.y<y-4 || q.y>cy*2-y+4 ||
                            (q-exit).sqrMagnitude<23*23)continue;
                        bool clear=true;
                        for(int j=0;j<i;j++)if((q-freeMapPins[j]).sqrMagnitude<23*23)clear=false;
                        for(int j=0;j<f.Required;j++)if((q-Map(circuit.Points[j])).sqrMagnitude<22*22)clear=false;
                        foreach(int j in f.LaserPads)if((q-Map(circuit.Points[j])).sqrMagnitude<16*16)clear=false;
                        if(trail!=null)for(int j=0;j<3;j++)if((q-Map(trail.At[j])).sqrMagnitude<15*15)clear=false;
                        if(clear){pin=q;break;}
                    }
                    // Reserve spent spots too, so surviving badges never shuffle.
                    freeMapPins[i]=pin;
                    bool active=checkpointOn && item.Kind==Aid.Checkpoint && checkpointPad==item.Gate;
                    if(!active && Taken(i))continue;
                    var ink=active?Mint:BoostColor(item.Kind);
                    ui.Line(ledge.x,ledge.y,pin.x,pin.y,3,Navy);
                    ui.Line(ledge.x,ledge.y,pin.x,pin.y,1.5f,ink);
                    ui.Dot(ledge.x,ledge.y,2.6f,ink);
                    BoostToken(pin,item.Kind,9);
                    if(active)ui.Arc(pin.x,pin.y,10.5f,2,0,2*PI,Mint);
                }
            }
            if(full && trail!=null)for(int i=0;i<3;i++)if((trail.Mask&(1<<i))==0){
                var star=Map(trail.At[i]);
                ui.Dot(star.x,star.y,2.6f,Gold);
            }
            for(int i=0;i<f.Required;i++)
                GlassCircuitArt.DrawLockGlyph(ui,Map(circuit.Points[i]),i,full?9.5f:5.1f,f.Lit(i));
            ui.Dot(exit.x,exit.y,full?11:5,f.Open?Mint:Dim);
            ui.Dot(exit.x,exit.y,full?7:3,Navy);
            var pet=Map(Lane);
            ui.Dot(pet.x,pet.y,full?6:4,Navy);ui.Dot(pet.x,pet.y,full?4.5f:2.7f,White);
        }
    }
}
