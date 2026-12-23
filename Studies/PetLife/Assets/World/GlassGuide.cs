using GravityBox.Venom;
using UnityEngine;
using static AlienPet.Abyss.PetUI;
using static UnityEngine.Mathf;

namespace AlienPet.Abyss
{
    // Skin only. All centres, line ends and arc dots still come from the
    // Slime controller, including its collision test and drag clamp.
    internal sealed class GlassGuide
    {
        readonly Transform power,end;
        internal Transform Impact=>end;
        readonly VenomCampaign campaign;
        readonly Vector3? intake,bank;
        readonly Transform[] dots;
        readonly LineRenderer band,finger,arrow;
        readonly Camera lens;
        readonly COgheSlimeControl control;
        static readonly string[] labels=BuildLabels();
        static string[] BuildLabels(){
            var values=new string[151];
            for(int i=0;i<values.Length;i++)values[i]=i+"%";
            return values;
        }

        public GlassGuide(VenomCampaign game){
            control=game.Slime;
            lens=game.Owner.View;
            campaign=game;
            var fan=game.GetComponentInChildren<COgheSlimeFan>(true);
            if(fan)foreach(var zone in fan.Zones)if(zone.Flow.y>.5f)
                intake=zone.Centre-Vector3.up*Max(zone.HalfSize.y-.16f,0);
            // Bank & Slide has a single rebound face on the wall
            // opposite the exit. Guide the first shot towards that band.
            if(!fan){
                var pads=game.GetComponentsInChildren<COgheSlimeBounce>(true);
                if(pads.Length==1 && pads[0].Shapes.Length!=0){
                    var bounds=pads[0].Shapes[0].bounds;
                    foreach(var shape in pads[0].Shapes)bounds.Encapsulate(shape.bounds);
                    bank=game.Root.InverseTransformPoint(bounds.center);
                }
            }
            var nav=lens.transform.Find("Slime navigation");
            if(nav)foreach(var r in nav.GetComponentsInChildren<Renderer>(true))r.forceRenderingOff=true;
            var live=control.transform.Find("Slime pull indicator");
            finger=live.Find("Ghost finger").GetComponent<LineRenderer>();
            band=live.Find("Pull band").GetComponent<LineRenderer>();
            arrow=live.Find("Launch arrow").GetComponent<LineRenderer>();
            power=live.Find("Power");
            end=live.Find("Arc end");
            var trail=new System.Collections.Generic.List<Transform>();
            foreach(Transform t in live){
                if(t.name=="Arc dot")trail.Add(t);
                if(t.TryGetComponent<Renderer>(out var r))r.forceRenderingOff=true;
            }
            dots=trail.ToArray();
            control.PetGuideOwnsPower=true;
        }

        public void Draw(PetUI ui,float liquid,bool reduced,bool showNavigation=true,bool showGhost=true){
            Vector2 Point(Vector3 p)=>ui.Local(lens.WorldToScreenPoint(p));
            if(showNavigation && !control.Pulling &&
                !campaign.Owner.Completed && !campaign.Owner.Lost){
                // In the tall air shaft the fan is outside the starting
                // frame, opposite the exit. Point towards its intake after
                // spawn or a fall, then let the physical blue stream lead.
                var root=campaign.Root;
                bool below=intake.HasValue && root.InverseTransformPoint(control.Centre()).y<intake.Value.y;
                bool rebound=bank.HasValue && control.Launches==0;
                bool waypoint=below || rebound;
                var target=Point(rebound?root.TransformPoint(bank.Value):
                    below?root.TransformPoint(intake.Value):campaign.Owner.Outlet.position);
                var area=Screen.safeArea;
                float left=ui.Local(area.min).x, right=ui.Local(area.max).x;
                // The legacy exit arrow was projected before the Pet Life
                // follow pass. Use the final lens, including in a short room.
                if(target.y<94 || target.y>728 ||
                    target.x<left+8 || target.x>right-8){
                    // Keep a waypoint while the target is offscreen. Its
                    // pointer shows the direction from the pet, not the lens.
                    var centre=new Vector2((left+right)*.5f,411);
                    var direction=(target-centre).normalized;
                    float distance=Min(((right-left)*.5f-42)/Max(.001f,Abs(direction.x)),
                                       285/Max(.001f,Abs(direction.y)));
                    var q=centre+direction*distance;
                    if(waypoint)direction=(target-Point(control.Centre())).normalized;
                    var axis=new Vector2(-direction.y,direction.x);
                    var tint=rebound?C(0xcaff82):below?C(0x92daff):Mint;
                    ui.Glow(q.x,q.y,33,Alpha(tint,.27f));
                    ui.Dot(q.x,q.y,24,Alpha(Navy,.92f));
                    ui.Arc(q.x,q.y,23,1.6f,0,2*PI,tint);
                    ui.Tri(q+direction*30,q+direction*18+axis*7,q+direction*18-axis*7,tint);
                    ui.Text(rebound?"Bank":below?"Wind":"Exit",q.x,q.y,14,tint,true);
                }
            }
            if(showGhost && finger.enabled && control.HintVisible && !control.Pulling){
                var guide=Point((finger.GetPosition(0)+finger.GetPosition(12))*.5f);
                float f=reduced?1:finger.startColor.a;
                ui.Glow(guide.x,guide.y,24,Alpha(Gold,.38f*f));
                ui.Dot(guide.x,guide.y,12,Alpha(Navy,.68f*f));
                ui.Arc(guide.x,guide.y,10,2.6f,0,2*PI,Alpha(Gold,f));
                ui.Dot(guide.x,guide.y,3,Alpha(White,f));
            }
            if(!control.Pulling || !band.enabled)return;
            var c=Point(band.GetPosition(0));
            var handle=Point(band.GetPosition(1));
            Color accent=!control.Anchored?C(0xffad87):control.PreviewVelocity.magnitude>COgheSlimeControl.MaxSpeed*1.051f?C(0xff7969):Mint;
            var delta=handle-c;
            var start=c+delta.normalized*Min(20,delta.magnitude);
            ui.Line(start.x,start.y,handle.x,handle.y,4,Alpha(Navy,.56f));
            ui.Line(start.x,start.y,handle.x,handle.y,1.8f,accent);
            ui.Dot(handle.x,handle.y,10,Alpha(Navy,.62f));
            ui.Arc(handle.x,handle.y,9,2,0,2*PI,accent);
            if(arrow.enabled){
                var tip=Point(arrow.GetPosition(1));
                var dir=(tip-c).normalized;
                var side=new Vector2(-dir.y,dir.x);
                float dist=Vector2.Distance(c,tip);
                foreach(var dot in dots)if(dot.gameObject.activeSelf){
                    var at=Point(dot.position);
                    if(at.y<105 || at.y>730 || Vector2.Distance(c,at)<dist+7)continue;
                    ui.Dot(at.x,at.y,3.1f,Alpha(Navy,.78f));
                    ui.Dot(at.x,at.y,1.85f,White);
                }
                if(end.gameObject.activeSelf){
                    var at=Point(end.position);
                    if(at.y>109 && at.y<727){
                        ui.Dot(at.x,at.y,7,Navy);
                        ui.Arc(at.x,at.y,5,2,0,2*PI,Gold);
                    }
                }
                // Do not obscure the face while the head is still solid.
                float len=Min(26,dist-Lerp(32,17,liquid));
                if(len>5){
                    var a=tip-dir*len;
                    var b=tip-dir*Min(10,len);
                    ui.Line(a.x,a.y,b.x,b.y,7,Navy);
                    ui.Tri(tip+dir*2,b-dir*2+side*9,b-dir*2-side*9,Navy);
                    ui.Line(a.x,a.y,b.x,b.y,4,accent);
                    ui.Tri(tip,b+side*6,b-side*6,accent);
                }
            }
            var pivot=Point(power.position);
            var bounds=Screen.safeArea;
            float x=Clamp(pivot.x,ui.Local(bounds.min).x+33,ui.Local(bounds.max).x-33);
            float y=Clamp(pivot.y-10,103,728);
            bool aiming=control.PreviewVelocity.sqrMagnitude>0;
            float powerRatio=control.Power<1?Clamp01(control.Power):
                Clamp(control.PreviewVelocity.magnitude/COgheSlimeControl.MaxSpeed,1,1.5f);
            string label=!aiming?"Pull":!control.Anchored?"Wait":labels[RoundToInt(100*powerRatio)];
            ui.Plate(x-27,y-13,54,26,13,accent,Navy);
            ui.Text(label,x,y,14,accent,true);
        }
    }
}
