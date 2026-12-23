using GravityBox.Venom;
using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;
using static AlienPet.Abyss.PetUI;

namespace AlienPet.Abyss
{
    // One permanent housing mesh and a pair of retracting leaves. Contact
    // and release are owned by the chamber, never by these visuals.
    internal sealed partial class GlassCircuitArt : System.IDisposable
    {
        const float FasciaZ=-.123f;
        const int Ivory=0xe7faf1, Ink=0x173444, Steel=0x6c939f;
        readonly VenomCampaign game;
        readonly GlassCircuit circuit;
        readonly GlassDrop arrival;
        readonly Transform frame,upper,lower,duct;
        readonly Material enamel;
        readonly Mesh rails,leaf;
        readonly Vector3 seam;
        readonly float half;
        readonly bool roof;
        float clock,opening,click;
        int previous;

        public GlassCircuitArt(VenomCampaign game,GlassCircuit circuit,Shader glassShader){
            this.game=game;
            this.circuit=circuit;
            arrival=circuit.GetComponent<GlassDrop>();
            previous=circuit.Pressed;
            opening=circuit.ExitUnlocked?1:0;
            enamel=new Material(glassShader);
            var shell=new HabitatMesh();
            if(circuit.Free)BuildFreeGlass(shell);
            int buttons=circuit.Free?circuit.Free.Required:circuit.Points.Length;
            for(int i=0;i<buttons;i++){
                // The coloured insert in Draw moves towards this gasket.
                // All dimensions follow the authored contact width.
                if(circuit.Tank && circuit.Tank.Marks[i].Car>=0)continue;
                Vector3 n=circuit.Normals[i];
                var across=new Vector3(n.y,-n.x,0);
                var p=(Vector3)circuit.Points[i]*1000;
                float w=Max(24,circuit.Widths[i]*1000);
                bool vertical=Abs(n.x)>.5f;
                void Rim(float along,float offset,float z,float a,float b,float thick,int rgb){
                    shell.Housing(p+across*along+n*offset+Vector3.forward*z,
                                  vertical?b:a,vertical?a:b,thick,rgb,Min(7,b*.4f));
                }
                Rim(0,-6,-78,w+7,23,80,Ink);
                Rim(0,-6,-118,w+4,18,7,Ivory);
                Rim(0,-4,-122,w-10,14,4,Ink);
                if(w>=55){
                    float edge=(w-12)*.5f;
                    Rim(-edge,-5,-124,6,10,4,Steel);
                    Rim( edge,-5,-124,6,10,4,Steel);
                }
            }
            roof=circuit.Tank && (circuit.Tank.Roof || circuit.Tank.FloorExit);
            half=Max(16,circuit.Height*500);
            seam=(Vector3)circuit.Door*1000;
            for(int d=-1;d<=1;d+=2){
                Vector3 stop=seam+(roof?Vector3.right:Vector3.up)*(d*(half+6));
                shell.Housing(stop+Vector3.forward*(-56),roof?13:40,roof?40:13,144,Ink,5);
                shell.Housing(stop+Vector3.forward*(-128),roof?8:34,roof?34:8,7,Ivory,3);
            }
            rails=shell.Upload("Sensor rails");
            frame=Mount(game.Root,rails,"Glass circuit");
            frame.localScale=Vector3.one*.001f;
            shell.Clear();
            shell.Housing(new(0,0,-19),30,half,192,Ink,6);
            shell.Housing(new(0,0,-115),25,half-3,10,Steel,5);
            shell.Housing(new(0,0,-121),17,half-8,5,Ink,3);
            shell.Housing(new(0,0,-124),5,half-13,3,0xffae52,1.5f,HabitatMesh.Lamp);
            leaf=shell.Upload("Segmented shutter");
            upper=Mount(frame,leaf,"Upper shutter");
            lower=Mount(frame,leaf,"Lower shutter");
            if(roof)upper.localRotation=lower.localRotation=Quaternion.Euler(0,0,90);
            if(circuit.Duct){
                duct=Mount(frame,leaf,"Wind lock");
                duct.localPosition=circuit.Duct.center*1000;
                duct.localScale=new Vector3(1,circuit.Duct.size.y*1000/half,1);
            }
            if(circuit.Free)MountFreeGlass(shell);
            else if(circuit.Tank)BuildMachinery(shell);
            Slide();
        }

        Transform Mount(Transform parent,Mesh mesh,string title){
            var go=new GameObject(title);
            go.transform.SetParent(parent,false);
            go.AddComponent<MeshFilter>().sharedMesh=mesh;
            var r=go.AddComponent<MeshRenderer>();
            r.sharedMaterial=enamel;
            r.shadowCastingMode=ShadowCastingMode.Off;
            r.receiveShadows=false;
            return go.transform;
        }

        void Slide(){
            float t=SmoothStep(0,1,opening);
            bool visible=t<1;
            upper.gameObject.SetActive(visible);
            lower.gameObject.SetActive(visible);
            var distance=(roof?Vector3.right:Vector3.up)*(half*(1+t)*.5f);
            upper.localPosition=seam+distance;
            lower.localPosition=seam-distance;
            upper.localScale=lower.localScale=new Vector3(1,Max(.005f,1-t),1);
        }

        public void Draw(PetUI ui,float dt,bool reduced,bool showTarget,StarTrail trail){
            clock+=dt;
            int count=circuit.Pressed;
            var camera=game.Owner.View;
            var pet=ui.Local(camera.WorldToScreenPoint(game.Slime.Centre()));
            if(circuit.Tank){
                if(!circuit.Free){
                    if(count!=previous)SelectCarPads(count);
                    DrawPoles(ui,reduced,pet);
                }
                DrawTank(ui,reduced,showTarget);
            }
            if(duct && duct.gameObject.activeSelf!=circuit.Duct.enabled)
                duct.gameObject.SetActive(circuit.Duct.enabled);
            click=count!=previous?(count>previous&&!reduced?1:0):Max(0,click-dt*2.6f);
            previous=count;
            float slide=circuit.ExitUnlocked?(reduced?1:Min(1,opening+dt*5)):0;
            if(slide!=opening){opening=slide;Slide();}
            if(circuit.Free){DrawFreeGlass(ui,dt,reduced);return;}
            Vector2 At(Vector2 p)=>ui.Local(camera.WorldToScreenPoint(game.Root.TransformPoint(new Vector3(p.x,p.y,FasciaZ))));
            float left=ui.Local(Screen.safeArea.min).x,right=ui.Local(Screen.safeArea.max).x;
            bool Within(Vector2 v,float margin)=>v.x>=left+margin && v.x<=right-margin && v.y>=94+margin && v.y<=730-margin;
            float pulse=reduced?.5f:.5f+.5f*Sin(clock*4.6f);
            bool guide=showTarget && (!arrival || arrival.Settled);
            float scale=camera.pixelHeight/(2*camera.orthographicSize*ui.Unit);
            for(int i=0;i<circuit.Points.Length;i++){
                if(!VisiblePad(i))continue;
                bool done=i<count,live=i==count && !(circuit.Tank && circuit.Tank.Moving);
                if(circuit.Tank && circuit.Tank.HasAlt(i)){done&=!circuit.Tank.UsedAlt(i);live&=circuit.Tank.RouteOpen(i,false);}
                var at=At(circuit.Points[i]);
                var n=circuit.Normals[i];n.y=-n.y;
                if(live&&guide){
                    if(!Within(at,8))Edge(ui,at,pet,left,right);
                    else if(!game.Slime.Pulling && (pet-at).sqrMagnitude>55*55){
                        var tip=at+n*(arrival?16+14*pulse:18+5*pulse);
                        // A star can sit directly over its landing. Point
                        // beside it along the same pad rather than masking it.
                        if(trail!=null){
                            var tangent=new Vector2(-n.y,n.x);
                            float half=Max(0,circuit.Widths[i]*scale*.5f-13);
                            for(int j=0;j<trail.Count;j++){
                                if(trail.Has(j))continue;
                                var delta=At(trail.At[j])-at;
                                float along=Vector2.Dot(tangent,delta);
                                float above=Vector2.Dot(n,delta);
                                if(Abs(along)>25 || above<0 || above>(arrival?72:56))continue;
                                var side=tangent*(along>0?-1:1)*Min(half,30);
                                if(half+Abs(along)>26 && Within(tip+side,14))tip+=side;
                                else tip+=n*(above+8);
                                break;
                            }
                        }
                        if(arrival && Within(tip+n*27,12)){
                            ui.Glow(tip.x,tip.y,25+5*pulse,Alpha(Gold,.42f));
                            // End the shaft at the neck so its squared
                            // corners never poke out of the arrowhead.
                            var tail=tip+n*27;
                            var neck=tip+n*10;
                            ui.Line(neck.x,neck.y,tail.x,tail.y,10,Navy);
                            ui.Dot(tail.x,tail.y,5,Navy);
                            Chevron(ui,tip,-n);
                            neck=tip+n*7;
                            ui.Line(neck.x,neck.y,tail.x,tail.y,5,Gold);
                            ui.Dot(tail.x,tail.y,2.5f,Gold);
                        }else if(Within(tip+n*9,12))Chevron(ui,tip,-n);
                    }
                }
                float size=circuit.Widths[i]*scale;
                if(at.x<left-size*.5f||at.x>right+size*.5f||at.y<94-size*.5f||at.y>730+size*.5f)continue;
                bool vertical=Abs(n.x)>.5f;
                float wide=Max(10,size-Clamp(.022f*scale,4,16));
                if(vertical)wide=Min(wide,2*Min(at.y-93,730-at.y));
                if(wide<4||at.y<93||at.y>730)continue;
                float pop=i==count-1?click:0;
                float h=Clamp(scale*.015f,7,12);
                var centre=at+n*(done?(-.36f+pop*.62f)*h:.18f*h);
                float w=vertical?h:wide, height=vertical?wide:h;
                float x=centre.x-w*.5f,y=centre.y-height*.5f;
                Color face=done?Mint:live?Gold:C(0x85a8b6);
                if(live)ui.Glow(centre.x,centre.y,23+pulse*6,Alpha(Gold,.45f));
                ui.Box(x-1.4f,y-1.4f,w+2.8f,height+2.8f,h*.5f,Navy);
                ui.Gradient(x,y,w,height,h*.44f,face,done?C(0x24baa8):live?C(0xfb874b):C(0x375369));
                if(done&&wide>15)ui.Icon("check",centre.x,centre.y,h*1.08f,Navy);
                if(pop>0)ui.Arc(centre.x,centre.y,8+23*(1-pop),2,0,PI*2,Alpha(Mint,pop));
            }
            if(opening>=.72f)return;
            var key=At(circuit.Door);
            if(!Within(key,8))return;
            Color lamp=circuit.ExitUnlocked?Mint:Gold;
            ui.Dot(key.x,key.y,12,Navy);
            ui.Arc(key.x,key.y,11,1.4f,0,PI*2,lamp);
            ui.Icon(circuit.ExitUnlocked?"check":"lock",key.x,key.y,16,lamp);
        }

        static void Chevron(PetUI ui,Vector2 tip,Vector2 dir){
            var side=new Vector2(-dir.y,dir.x);
            var tail=tip-dir*9;
            ui.Tri(tip+dir*3,tail+side*11-dir*2,tail-side*11-dir*2,Navy);
            ui.Tri(tip,tail+side*8,tail-side*8,Gold);
        }
        static void Edge(PetUI ui,Vector2 target,Vector2 pet,float left,float right){
            var centre=new Vector2((left+right)*.5f,412);
            var aim=(target-centre).normalized;
            float r=Min(((right-left)*.5f-36)/Max(.001f,Abs(aim.x)),282/Max(.001f,Abs(aim.y)));
            var at=centre+aim*r;
            var dir=(target-pet).normalized;
            Chevron(ui,at+dir*26,dir);
            ui.Dot(at.x,at.y,16,Navy);
            ui.Arc(at.x,at.y,15,1.5f,0,PI*2,Gold);
            ui.Box(at.x-9,at.y+4,18,2,1,White);
            ui.Box(at.x-7,at.y-2,14,5,2,Gold);
            ui.Tri(at+new Vector2(-4,-8),at+new Vector2(4,-8),at+new Vector2(0,-3),Gold);
        }

        public void Dispose(){
            DisposeFreeGlass();
            if(machinery!=null)foreach(var mesh in machinery)if(mesh)Object.Destroy(mesh);
            if(frame)Object.Destroy(frame.gameObject);
            if(leaf)Object.Destroy(leaf);
            if(rails)Object.Destroy(rails);
            if(enamel)Object.Destroy(enamel);
        }
    }
}
