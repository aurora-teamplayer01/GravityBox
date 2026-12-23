using UnityEngine;
using static UnityEngine.Mathf;
using static AlienPet.Abyss.PetUI;

namespace AlienPet.Abyss
{
    internal sealed partial class GlassCircuitArt
    {
        Mesh[] machinery;
        Transform swing;
        Vector2 hinge;
        int swingCar=-1;
        int[] carPads;

        // A shuttle can be boarded several times. Keep its most recent
        // contact lit until the route calls for that same shuttle again.
        // Later visits must not paint another idle cap or air pocket over it.
        void SelectCarPads(int pressed){
            var marks=circuit.Tank.Marks;
            System.Array.Fill(carPads,-1);
            for(int i=0;i<marks.Length;i++){
                int car=marks[i].Car;
                if(car>=0 && (carPads[car]<0 || i<=pressed))carPads[car]=i;
            }
        }
        bool VisiblePad(int i){
            if(carPads==null)return true;
            int car=circuit.Tank.Marks[i].Car;
            return car<0 || carPads[car]==i;
        }

        // Single shared station enamel. Rails are attached to the far pane.
        // The capsule moves with the rigidbody, not with a UI animation.
        void BuildMachinery(HabitatMesh mesh){
            var tank=circuit.Tank;
            carPads=new int[tank.Cars.Length];
            SelectCarPads(circuit.Pressed);
            foreach(var cue in tank.Cues)if(cue.Swing!=0)swingCar=cue.Index;
            machinery=new Mesh[tank.Cars.Length+(swingCar<0?1:2)];
            for(int i=0;i<tank.Cars.Length;i++){
                var car=tank.Cars[i];
                mesh.Clear();
                float w=car.Width*1000,h=car.Depth*1000;
                int light=tank.Flooded?0x74ebff:0xa0ffde;
                // Only the ivory tread owns the contact plane. The steel
                // base used to reach the same height and width, causing
                // depth fighting across the entire top as the camera moved.
                // Recess it under the lip, preserving the collider outline.
                const float lip=10, recess=lip-1;
                mesh.Housing(new(0,-recess*.5f,0),w-2,h-recess,134,Steel,6);
                mesh.Housing(new(0,(h-lip)*.5f,-5),w,lip,146,Ivory,4);
                mesh.Housing(new(0,-4,-70),w-7,h-15,10,Ink,4);
                if(w>h){
                    for(int d=-1;d<=1;d+=2){
                        mesh.Housing(new(d*(w*.5f-18),-3,-76),17,h-22,6,0x598194,3);
                        mesh.Housing(new(d*(w*.5f-18),-3,-80),8,6,4,light,2,HabitatMesh.Lamp);
                    }
                    mesh.Housing(new(0,-3,-76),w-65,h-21,6,0x345467,4);
                    if(h>72){
                        mesh.Housing(new(0,-3,-80),49,49,4,0xec7150,8);
                        mesh.Housing(new(0,-3,-83),29,29,4,0xffc170,5);
                    }else mesh.Housing(new(0,-3,-80),w-78,4,4,light,2,HabitatMesh.Lamp);
                }
                machinery[i]=mesh.Upload("Moving laboratory deck");
                Mount(car.Body.transform,machinery[i],"Rail carriage").localScale=Vector3.one*.001f;
            }
            mesh.Clear();
            void Rail(Vector2 lo,Vector2 hi){
                var mid=(Vector3)(lo+hi)*500;mid.z=86;
                Vector2 span=(hi-lo)*1000;
                mesh.Housing(mid,span.x+14,span.y+14,8,Ink,4);
                mesh.Housing(mid-Vector3.forward*5,span.x+5,span.y+5,4,Steel,2);
                for(int s=-1;s<=1;s+=2){
                    var p=mid+(Vector3)span*(s*.5f)-Vector3.forward*8;
                    mesh.Housing(p,26,26,11,Steel,6);
                    mesh.Housing(p-Vector3.forward*6,12,12,5,Ivory,3);
                }
            }
            for(int i=0;i<tank.Cars.Length;i++){
                var from=tank.Cars[i].Start;
                if(i==swingCar){
                    foreach(var cue in tank.Cues)if(cue.Index==i && cue.Swing!=0){
                        hinge=from+.5f*cue.Delta;
                        for(int k=0;k<=16;k++){
                            var pt=(Vector3)(from+cue.Offset(k/16f))*1000;
                            pt.z=82;
                            mesh.Housing(pt,13,13,5,Ink,2);
                            mesh.Housing(pt-Vector3.forward*4,7,7,4,0x91ded1,2);
                        }
                    }
                    continue;
                }
                Vector2 lo=from,hi=from;
                foreach(var cue in tank.Cues)if(cue.Index==i){
                    // A float that rises then travels horizontally (C18)
                    // leaves an L-shaped rail. Never fill its bounding box.
                    if((cue.Delta.x!=0 && lo.y!=hi.y)||(cue.Delta.y!=0 && lo.x!=hi.x)){
                        Rail(lo,hi);
                        lo=hi=from;
                    }
                    from+=cue.Delta;lo=Vector2.Min(lo,from);hi=Vector2.Max(hi,from);
                }
                Rail(lo,hi);
            }
            if(tank.Cars.Length>0){
                var label="Piston guides";
                machinery[^1]=mesh.Upload(label);
                Mount(frame,machinery[^1],label);
            }
            if(swingCar>=0){
                // A single non-colliding arm. Use the actual deck centre at
                // both ends of the arc, even on retry and checkpoint load.
                float r=(tank.Cars[swingCar].Start-hinge).magnitude*1000;
                mesh.Clear();
                mesh.Housing(new(r*.5f,0,0),r+14,28,10,Ink,5);
                mesh.Housing(new(r*.5f,0,-7),r+8,20,8,Steel,4);
                mesh.Housing(new(r*.5f,0,-13),r-44,5,4,0x91ded1,2,HabitatMesh.Lamp);
                for(int i=0;i<2;i++){
                    mesh.Housing(new(i*r,0,-6),43,43,18,Ink,9);
                    mesh.Housing(new(i*r,0,-16),32,32,8,Steel,4);
                    mesh.Housing(new(i*r,0,-22),16,16,5,i==0?Ivory:0xffbc5f,2);
                }
                machinery[^2]=mesh.Upload("Swing arm");
                swing=Mount(frame,machinery[^2],"Swing arm");
                swing.localPosition=new Vector3(hinge.x*1000,hinge.y*1000,-105);
            }
        }

        // The transparent volume is behind the HUD. Clipping it to the hint
        // bar instead of the physical floor made the water appear to float.
        Vector2 waterTop,waterBase;
        public void DrawWaterGlass(PetUI ui){
            var t=circuit.Tank;
            if(!t || !t.Flooded)return;
            var view=game.Owner.View;
            var low=game.Slime.RoomMin;
            var high=game.Slime.RoomMax;
            bool inset=t.WetMin<t.WetMax;
            Vector2 Project(float x,float y)=>ui.Local(view.WorldToScreenPoint(
                game.Root.TransformPoint(new Vector3(x,y,-.012f))));
            waterTop=Project(inset?t.WetMin:low.x,t.Surface);
            waterBase=Project(inset?t.WetMax:high.x,low.y);
            var viewport=view.pixelRect;
            Vector2 left=ui.Local(viewport.min),right=ui.Local(viewport.max);
            float a=waterTop.x,b=waterBase.x,surface=waterTop.y,floor=waterBase.y;
            if(b<left.x-20 || a>right.x+20 || floor<right.y-12)return;
            if(surface<left.y){
                ui.Gradient(a,surface,b-a,floor-surface,0,C(0x3adff8,.14f),C(0x1381cc,.27f));
                ui.Box(a,surface,b-a,2,0,C(0x87edff));
            }
            // Full-width pools already have the chamber's glass and frame.
            // An inset tank has its own open lip, a scale and a plinth.
            // The glass stays fixed as the water rises. No new solid ledge.
            if(!inset)return;
            float lip=Max(t.HighWater,t.Water)+.035f;
            float rim=Project(t.WetMin,lip).y;
            if(rim>left.y+10)return;
            var ice=C(0xcdfaff,.84f);
            var seal=C(0x19485d,.75f);
            ui.Gradient(a,rim,b-a,surface-rim,0,C(0xaffafa,.075f),C(0xaffafa,.02f));
            ui.Gradient(a,floor-12,b-a,12,0,Alpha(seal,0),Alpha(seal,.55f));
            ui.Box(a-6,floor,b-a+12,7,2,seal);
            ui.Box(a-5,floor,b-a+10,2,0,ice);
            const float interval=.05f;
            int steps=FloorToInt((lip-low.y)/interval);
            float tick=(floor-rim)*interval/(lip-low.y);
            for(int side=-1;side<=1;side+=2){
                float edge=side<0?a:b;
                if(edge<left.x-20 || edge>right.x+20)continue;
                float outer=edge+side*6;
                ui.Line(outer,rim,outer,floor,2,seal);
                ui.Line(edge+side*3,rim,edge+side*3,floor,5,C(0x94e2f1,.42f));
                ui.Line(edge,rim,edge,floor,1.6f,ice);
                for(int k=1;k<=steps && floor-k*tick>rim+10;k++){
                    float y=floor-k*tick;
                    ui.Line(edge-side*3,y,edge-side*(k%2==0?14:9),y,1.2f,Alpha(ice,.7f));
                }
                ui.Box(outer-8,rim-3,16,7,3,seal);
                ui.Box(outer-7,rim-2,14,3,1.5f,ice);
                ui.Box(outer-9,floor-5,18,14,4,seal);
                ui.Box(outer-7,floor-4,14,10,3,C(Ivory));
                ui.Dot(outer,floor+1,2.4f,C(Steel));
            }
        }

        void DrawTank(PetUI ui,bool reduced,bool play){
            var t=circuit.Tank;
            if(swing){
                var arm=t.Centres[swingCar]-hinge;
                swing.localRotation=Quaternion.Euler(0,0,Atan2(arm.y,arm.x)*Rad2Deg);
            }
            var view=game.Owner.View;
            Vector2 At(Vector2 p)=>ui.Local(view.WorldToScreenPoint(game.Root.TransformPoint(new Vector3(p.x,p.y,-.012f))));
            float scale=view.pixelHeight/(2*view.orthographicSize*ui.Unit);
            var blue=C(0x87edff);
            float now=reduced?0:clock;
            if(t.Flooded){
                var a=waterTop;
                var b=waterBase;
                // Tablets show more of the tank than the centred phone HUD.
                // Clip the water at the camera edges, not the control column.
                var viewport=view.pixelRect;
                float x=Max(ui.Local(viewport.min).x,a.x);
                float w=Min(ui.Local(viewport.max).x,b.x)-x;
                float y=Max(96,a.y),h=Min(733,b.y)-y;
                if(w>0&&h>0){
                    // Tiny paired arrows follow the rising meniscus, then
                    // disappear when the physical tide reaches its stop.
                    if(t.Rising && a.y>126 && w>64){
                        float top=y-10-3*Sin(now*4);
                        for(int side=-1;side<=1;side+=2){
                            float cx=x+w*.5f+side*(w*.5f-16);
                            ui.Dot(cx,top,9,Navy);
                            ui.Line(cx,top-4,cx,top+5,2,blue);
                            ui.Line(cx,top-4,cx-4,top,2,blue);
                            ui.Line(cx,top-4,cx+4,top,2,blue);
                        }
                    }
                    for(int i=0;i<12 && w>16 && h>12;i++){
                        float r=Repeat(.17f+i*.382f+now*(.12f+.03f*(i%3)),1);
                        float cx=x+8+(w-16)*((i+.5f)/12)+Sin(i+now*2)*3;
                        ui.Arc(cx,y+6+(1-r)*(h-12),1.5f+i%4,.94f,0,PI*2,Alpha(blue,.52f));
                        if(a.y>96 && i%2==0 && cx>x+9 && cx<x+w-9)ui.Box(cx-9,y+4+Sin(now*3+i),18,1.2f,.6f,Alpha(blue,.64f));
                    }
                }
                for(int i=0;i<t.Marks.Length;i++){
                    var spot=circuit.Points[i];
                    if(!t.WetColumn(spot.x)||!t.Pocket(circuit,i,spot)||!VisiblePad(i)||spot.y>t.Surface+.02f)continue;
                    var q=At(spot);
                    float r=circuit.Widths[i]*.5f*scale;
                    if(q.x<x-r || q.x>x+w+r || q.y<y-10 || q.y>h+y+r)continue;
                    if(circuit.Free && t.Marks[i].Air){
                        // Rest under the air bell to breathe. Bubbles stay inside its footprint.
                        for(int j=0;j<5;j++){
                            float age=Repeat(now*.62f+j*.37f,1);
                            float dx=(j-2)*.29f*r;
                            float rise=r*(.2f+.48f*age);
                            ui.Arc(q.x+dx,q.y-rise,1.65f+j%3,1.25f,0,PI*2,Alpha(White,1-age*.68f));
                        }
                    }
                    ui.Arc(q.x,q.y,r,2,PI,2*PI,blue);
                    ui.Arc(q.x,q.y,r-4,1.4f,3.75f,4.32f,White);
                }
                // Tracers live in the same local volumes as the current.
                // Both the chevrons and foam follow the true direction of flow.
                foreach(var field in t.Flows){
                    if(circuit.Pressed<field.After)continue;
                    var dir=field.Acceleration.normalized;
                    var sideways=new Vector2(-dir.y,dir.x);
                    float half=Min(field.Half.x,field.Half.y);
                    for(int j=0;j<9;j++){
                        float u=Repeat(now*.9f+.317f*j,1);
                        Vector2 pos=field.Centre+half*(sideways*((j%3-1)*.46f)+dir*(u*1.56f-.78f));
                        var pt=At(pos);
                        if(pt.x<x+7 || pt.x>x+w-7 || pt.y<y+7 || pt.y>y+h-7)continue;
                        var tip=new Vector2(dir.x,-dir.y);
                        var normal=new Vector2(-tip.y,tip.x);
                        var shade=Alpha(field.Against?Gold:blue,.95f*Sin(u*PI));
                        var root=pt-tip*(field.Against?7:6);
                        for(int side=-1;side<=1;side+=2){
                            var wing=root+normal*(side*(field.Against?4:3));
                            if(field.Against)ui.Line(pt.x,pt.y,wing.x,wing.y,4,Alpha(Navy,shade.a));
                            ui.Line(pt.x,pt.y,wing.x,wing.y,1.8f,shade);
                        }
                    }
                }
                if(!reduced && game.Slime.Flying && game.Matter.EscapedCount==0){
                    var centre=game.Slime.Centre();
                    Vector3 v=default;
                    foreach(var particle in game.Matter.Bodies)v+=particle.linearVelocity;
                    v/=game.Matter.Bodies.Length;
                    // The wake compresses when momentum dissipates. No
                    // particle systems or additional simulation bodies.
                    if(v.sqrMagnitude>.025f)for(int k=0;k<6;k++){
                        float u=Repeat(k/6f+now*2.4f,1);
                        var local=game.Root.InverseTransformPoint(centre-v*(.024f+u*.068f));
                        var pt=At(local);
                        pt+=new Vector2(Sin(29*k+now*4)*7,-u*u*18);
                        if(pt.x>x+5 && pt.x<x+w-5 && pt.y>y+5 && pt.y<y+h-5)
                            ui.Arc(pt.x,pt.y,1.3f+2*u,1.05f,0,2*PI,Alpha(White,.82f*(1-u)));
                    }
                }
                if(play && t.Breath<1){
                    float f=t.Breath;
                    ui.Box(135,104,t.Oxygen?183:120,19,10,Navy);
                    ui.Icon("drop",148,113,13,t.Oxygen?Mint:blue);
                    ui.Box(160,110,86,7,4,C(0x33576f));
                    ui.Box(160,110,Max(4,f*86),7,3,f<.25f?Gold:t.Oxygen?Mint:blue);
                    if(t.Oxygen)ui.Text(t.DeepTank?"1/4 drain":"1/2 drain",281,113,12,Mint,true);
                }
            }
            if(circuit.Free)return;
            if(t.Number==13){
                var a=At(t.Centres[0]);var b=At(t.Centres[1]);
                float y=At(new(0,.155f)).y;
                if(y<730 && y>=95 && b.x>=0){
                    var line=C(0x94c4c9,.57f);
                    ui.Line(a.x,Min(a.y,730),a.x,y,1.7f,line);ui.Line(a.x,y,b.x,y,1.7f,line);ui.Line(b.x,y,b.x,Min(b.y,730),1.7f,line);
                    for(int i=0;i<2;i++){
                        float x=i==0?a.x:b.x;
                        ui.Dot(x,y,9,Navy);ui.Arc(x,y,8,2,0,2*PI,Dim);
                        ui.Dot(x,y,3,Gold);
                    }
                }
            }
            for(int i=0;i<t.Marks.Length;i++){
                if(t.Number>=21)break; // Horizontal grips are drawn by the Foundry tools.
                if(!t.Marks[i].Amber||!VisiblePad(i))continue;
                var p=At(circuit.Points[i]);
                float h=circuit.Widths[i]*scale;
                if(p.y<95-h*.29f || p.y>729+h*.29f)continue;
                p.x+=circuit.Normals[i].x*11;
                int lit=CeilToInt(3*(i==t.GripIndex?t.Grip:1));
                for(int k=0;k<3;k++){
                    float y=p.y+h*(k-1)*.29f;
                    ui.Line(p.x-3,y-3,p.x+3,y+3,4,Navy);
                    ui.Line(p.x-3,y-3,p.x+3,y+3,2,k<lit?Gold:Dim);
                }
            }
            if(t.Number>=21)DrawFoundry(ui,reduced,play);
        }
    }
}
