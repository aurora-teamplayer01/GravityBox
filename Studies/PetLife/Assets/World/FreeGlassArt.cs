using UnityEngine;
using static UnityEngine.Mathf;
using static AlienPet.Abyss.PetUI;

namespace AlienPet.Abyss
{
    // All dimensions in this layer come from the chamber. No extra triggers,
    // no path hints and no "current pad" for unordered circuits.
    internal sealed partial class GlassCircuitArt
    {
        struct FreeVisual
        {
            public Transform Part;
            public Mesh Mesh;
        }
        FreeVisual[] freeParts;
        float[] pressFlash;
        int litMask;

        void BuildFreeGlass(HabitatMesh shell){
            var room=circuit.Free;
            litMask=room.Mask;
            pressFlash=new float[room.Required];
            foreach(var u in room.Units)shell.FreeFitting(u);
        }

        void MountFreeGlass(HabitatMesh shell){
            var units=circuit.Free.Units;
            freeParts=new FreeVisual[units.Length];
            for(int i=0;i<units.Length;i++){
                var u=units[i];
                bool moving=u.Mobile;
                if(!moving && u.Kind!=FreeKind.Gate && u.Kind!=FreeKind.Brittle)continue;
                shell.Clear();
                shell.FreePanel(u);
                string label=moving?"Gliding bumper":u.Kind==FreeKind.Gate?"Shutter blade":"Frangible glass";
                var mesh=shell.Upload(label);
                var part=Mount(frame,mesh,label);
                part.localRotation=Quaternion.Euler(0,0,u.Angle);
                part.localPosition=(Vector3)u.Centre*1000;
                freeParts[i]=new FreeVisual{Part=part,Mesh=mesh};
                SyncPanel(u,part);
            }
        }

        void DisposeFreeGlass(){
            if(freeParts==null)return;
            foreach(var part in freeParts)if(part.Mesh)Object.Destroy(part.Mesh);
        }

        static void SyncPanel(FreeUnit u,Transform part){
            if(u.Mobile){
                part.localPosition=(Vector3)u.Position*1000;
                return;
            }
            bool visible=u.Kind==FreeKind.Gate?u.Open<.999f:u.Hits<2;
            if(visible!=part.gameObject.activeSelf)part.gameObject.SetActive(visible);
            if(!visible || u.Kind!=FreeKind.Gate)return;
            Vector3 axis=u.Size.x>u.Size.y?Vector3.right:Vector3.up;
            part.localScale=Vector3.one-axis*u.Open;
            part.localPosition=(Vector3)u.Centre*1000+
                part.localRotation*axis*(Max(u.Size.x,u.Size.y)*500*u.Open);
        }

        static Color KeyColor(int id)=>C(id==0?0xffbe4c:id==1?0x67dbff:0xff856c);

        // Used at the actual contact, on the exit and on the room overview.
        // Shape and colour both identify a circuit even when it is off camera.
        internal static void DrawLockGlyph(PetUI ui,Vector2 p,int id,float radius,bool lit){
            var c=lit?Mint:KeyColor(id);
            ui.Dot(p.x,p.y,radius,Navy);
            if(lit){
                float r=radius*.57f;
                float stroke=Max(1.2f,radius*.27f);
                ui.Line(p.x-r,p.y,p.x-.22f*r,p.y+.5f*r,stroke,c);
                ui.Line(p.x-.3f*r,p.y+.5f*r,p.x+r,p.y-.61f*r,stroke,c);
            }else if(id==0){
                ui.Dot(p.x,p.y,.55f*radius,c);
            }else if(id==1){
                var h=new Vector2(radius*.68f,0);
                var v=new Vector2(0,h.x);
                ui.Tri(p-v,p+h,p+v,c);
                ui.Tri(p+v,p-h,p-v,c);
            }else{
                ui.Tri(p-new Vector2(0,.72f*radius),p+new Vector2(.68f,.51f)*radius,
                       p+new Vector2(-.68f,.51f)*radius,c);
            }
        }

        void DrawFreeGlass(PetUI ui,float dt,bool reduced){
            var room=circuit.Free;
            var view=game.Owner.View;
            var area=view.pixelRect;
            float left=ui.Local(area.min).x,right=ui.Local(area.max).x;
            float scale=view.pixelHeight/(2*view.orthographicSize*ui.Unit);
            Vector2 At(Vector2 p,float z)=>ui.Local(view.WorldToScreenPoint(game.Root.TransformPoint(new Vector3(p.x,p.y,z))));
            bool Visible(Vector2 p,float pad)=>p.x>=left-pad && p.x<=right+pad && p.y>=94-pad && p.y<=730+pad;
            float now=game.Matter.SimulationTime;
            for(int i=0;i<room.Units.Length;i++){
                var u=room.Units[i];
                ref var art=ref freeParts[i];
                if(art.Part)SyncPanel(u,art.Part);
                if(u.Kind is FreeKind.Glass or FreeKind.Slick or FreeKind.Belly or FreeKind.Wind or FreeKind.Vortex or FreeKind.Pole or FreeKind.Gel or FreeKind.Rail)continue;
                float age=now-u.HitTime;
                if((u.Kind is FreeKind.Bounce or FreeKind.Pin) && (reduced || u.Hits==0 || age>.32f))continue;
                if(u.Kind==FreeKind.Brittle && u.Hits>=2 && (reduced || age>.68f))continue;
                if(u.Kind==FreeKind.Sweep){
                    var source=At(u.Position+HabitatMesh.FanBase(u,out _)*.001f,0);
                    if(Visible(source,30))SweepCue(ui,u,source);
                    continue;
                }
                var at=At(u.Position,-.042f);
                if(!Visible(at,u.Size.magnitude*.5f*scale+64))continue;
                float rad=u.Angle*Deg2Rad;
                Vector2 x=new(Cos(rad),-Sin(rad)),y=new(x.y,-x.x);
                Vector2 span=u.Size*scale;
                switch(u.Kind){
                    case FreeKind.Shuttle:
                    case FreeKind.Orbit:
                        DriveCue(ui,u,at,span.x*.5f);
                        if(!reduced && u.Hits>0 && age<.32f)Ricochet(ui,u,At(u.HitPoint,-.04f),age);
                        break;
                    case FreeKind.Rotor:
                    case FreeKind.Spring:
                        bool spent=u.PoweredShot==game.Slime.Launches;
                        if(u.Kind==FreeKind.Rotor)RotorMarks(ui,u,at,span.x*.5f,now,reduced,spent);
                        else Springs(ui,u,at,x,y,span,age,reduced,spent);
                        if(!reduced && u.Hits>0 && age<.32f)Ricochet(ui,u,At(u.HitPoint,-.04f),age);
                        break;
                    case FreeKind.Gate:
                        GateLight(ui,u,at,x,y,span,reduced,now);
                        break;
                    case FreeKind.Belt:
                        DrawTread(ui,u,at,x,y,span,now,scale,reduced);
                        break;
                    case FreeKind.Pin:
                    case FreeKind.Bounce:
                        Ricochet(ui,u,At(u.HitPoint,-.04f),age);
                        break;
                    case FreeKind.Brittle:
                        var impact=At(u.HitPoint,-.042f);
                        if(u.Hits<2)Faults(ui,u,at,x,y,span,impact);
                        if(!reduced && u.Hits>0 && age>=0 && age<.68f)
                            Splinters(ui,u,at,x,y,span,impact,age,scale,At(game.Slime.RoomMin,-.042f).y);
                        break;
                }
            }

            for(int i=0;i<room.Required;i++){
                bool lit=room.Lit(i);
                pressFlash[i]=(reduced || !lit)?0:(litMask&(1<<i))==0?1:Max(0,pressFlash[i]-dt*2.5f);
                var p=At(circuit.Points[i],FasciaZ);
                float width=circuit.Widths[i]*scale;
                if(!Visible(p,width*.5f) || p.y<94 || p.y>730)continue;
                var n=circuit.Normals[i];n.y=-n.y;
                if(Abs(n.x)>.5f)width=Min(width,2*Min(p.y-93,730-p.y));
                if(width<5)continue;
                DrawContact(ui,p,n,width,scale,i,lit,pressFlash[i]);
            }
            litMask=room.Mask;
            if(opening>=.87f)return;
            var key=At(circuit.Door,FasciaZ);
            if(!Visible(key,-8))return;
            // The UI coordinate system grows downwards. Keep the socket
            // order consistent with the overview at either orientation.
            var axis=roof?Vector2.right:Vector2.up;
            float space=half*.001f*scale;
            const float latch=9;
            bool hasLock=room.Required==1 || space>=latch+room.Required*6;
            float r=Clamp((space-(hasLock?latch:0))/room.Required,5,8);
            var centre=key+(hasLock?axis*latch:Vector2.zero);
            // Segmented dark inset sits on the shutter itself and withdraws
            // with it. Individual sockets confirm contacts in any order.
            var offset=axis*(room.Required-1)*r;
            var catchAt=key-axis*(room.Required*r);
            Hairline(ui,hasLock?catchAt:centre-offset,centre+offset,r*2.1f,Navy);
            if(hasLock){
                ui.Dot(catchAt.x,catchAt.y,latch,Navy);
                ui.Icon(circuit.ExitUnlocked?"check":"lock",catchAt.x,catchAt.y,14,circuit.ExitUnlocked?Mint:White);
            }
            for(int i=0;i<room.Required;i++){
                var p=centre+axis*((2*i-room.Required+1)*r);
                DrawLockGlyph(ui,p,i,r,room.Lit(i));
            }
            if(circuit.ExitUnlocked && !reduced)
                ui.Arc(key.x,key.y,10+opening*24,2,0,2*PI,Alpha(Mint,1-opening));
        }

        static void DrawTread(PetUI ui,FreeUnit u,Vector2 at,Vector2 x,Vector2 y,Vector2 span,float now,float scale,bool reduced){
            float reach=span.x*.5f-span.y*.72f-6*scale*.001f;
            if(reach<5)return;
            float h=Min(7,span.y*.196f);
            float pitch=Max(16,scale*.052f);
            float phase=reduced?.5f:Repeat(now*Abs(u.Force.x)*2.5f,1);
            Vector2 axis=x*Sign(u.Force.x);
            bool contact=!reduced && u.Hits>0 && now-u.HitTime<.18f;
            for(float d=pitch*phase-reach;d<reach;d+=pitch){
                var p=at+axis*d;
                var col=Alpha(contact?White:C(0x96eeff),Clamp01((reach-Abs(d))/h));
                Hairline(ui,p-axis*h*.6f+y*h,p+axis*h*.6f,2,col);
                Hairline(ui,p-axis*h*.6f-y*h,p+axis*h*.6f,2,col);
            }
        }

        static void DrawContact(PetUI ui,Vector2 p,Vector2 n,float width,float scale,int id,bool lit,float flash){
            float h=Clamp(scale*.017f,7,12);
            var c=p+n*(lit?-.53f*h:.13f*h);
            var tangent=new Vector2(n.y,-n.x);
            var d=tangent*Max(3,(width-.021f*scale-h)*.5f);
            Color face=lit?Mint:KeyColor(id);
            var a=c-d;
            var b=c+d;
            void Stroke(Vector2 shift,float thick,Color color){
                var u=a+shift;
                var v=b+shift;
                ui.Line(u.x,u.y,v.x,v.y,thick,color);
                ui.Dot(u.x,u.y,thick*.5f,color);
                ui.Dot(v.x,v.y,thick*.5f,color);
            }
            Stroke(Vector2.zero,h+2.8f,Navy);
            Stroke(Vector2.zero,h,face);
            Stroke(n*(h*.25f),1.2f,Alpha(White,.64f));
            DrawLockGlyph(ui,c,id,h*.66f,lit);
            if(flash<=0)return;
            ui.Glow(c.x,c.y,27,Alpha(Mint,flash*.6f));
            ui.Arc(c.x,c.y,9+25*(1-flash),2,0,2*PI,Alpha(Mint,flash));
        }
    }
}
