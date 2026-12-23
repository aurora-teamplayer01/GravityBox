using UnityEngine;
using static UnityEngine.Mathf;
using static AlienPet.Abyss.PetUI;

namespace AlienPet.Abyss
{
    internal sealed partial class GlassCircuitArt
    {
        // Print the live field on the plane of travel, below the switch,
        // water and prize cues. There is no solid object at the pole.
        void DrawPoles(PetUI ui,bool reduced,Vector2 pet){
            var tank=circuit.Tank;
            if(tank.Poles==null || tank.Poles.Length==0)return;
            var view=game.Owner.View;
            Vector2 At(Vector2 p)=>ui.Local(view.WorldToScreenPoint(game.Root.TransformPoint(p)));
            Vector2 low=game.Slime.RoomMin,high=game.Slime.RoomMax;
            var floor=At(low);
            var roof=At(high);
            float left=Max(floor.x,ui.Local(view.pixelRect.min).x);
            float right=Min(roof.x,ui.Local(view.pixelRect.max).x);
            float top=Max(roof.y,tank.Flooded?121:100),bottom=Min(floor.y,730);
            // Orthographic side view. Project both axes so the rim follows
            // the actual radius even when the camera pitches or pulls back.
            var scale=new Vector2((roof.x-floor.x)/(high.x-low.x),(floor.y-roof.y)/(high.y-low.y));
            float Clearance(Vector2 p)=>Min(Min(p.x-left,right-p.x),Min(p.y-top,bottom-p.y));
            float Visibility(Vector2 p,float margin){
                if(Clearance(p)<margin)return 0;
                float gap=(pet-p).magnitude-margin;
                return InverseLerp(.044f*scale.x,.085f*scale.x,gap);
            }
            foreach(var pole in tank.Poles){
                if(pole.Target!=circuit.Pressed || pole.Strength==0 || pole.Radius<=0)continue;
                var centre=At(pole.Centre);
                var radius=scale*pole.Radius;
                if(centre.x+radius.x<left || centre.x-radius.x>right ||
                   centre.y+radius.y<top || centre.y-radius.y>bottom)continue;
                bool pull=pole.Strength>0;
                var light=C(pull?0x90f4ff:0xffb292);
                var tint=C(pull?0x18cafe:0xff644e);
                float travel=tank.ToolTime*(.50f+.06f*Min(8,Abs(pole.Strength)));
                const int ticks=36;
                const float step=2*PI/ticks;
                float dx=Cos(step),dy=Sin(step);
                var axis=Vector2.right;
                for(int i=0;i<ticks;i++){
                    var ray=Vector2.Scale(radius,axis);
                    var tangent=Vector2.Scale(radius,new Vector2(-axis.y,axis.x));
                    axis=new Vector2(axis.x*dx-axis.y*dy,axis.y*dx+axis.x*dy);
                    var rim=centre+ray;
                    var dash=tangent*(step*.24f);
                    float fade=Visibility(rim,dash.magnitude+1);
                    if(fade>0){
                        var a=rim-dash;var b=rim+dash;
                        ui.Line(a.x,a.y,b.x,b.y,2.6f,Alpha(Navy,.29f*fade));
                        ui.Line(a.x,a.y,b.x,b.y,1.4f,Alpha(light,.65f*fade));
                    }
                    if(i%6!=0)continue;
                    // Opposite pairs travel together. At reduced motion the
                    // six arrowheads still unambiguously show push or pull.
                    float phase=reduced?.5f:Repeat(travel+i/18f,1);
                    float distance=Lerp(.24f,.84f,pull?1-phase:phase);
                    var point=centre+ray*distance;
                    float visibility=Visibility(point,14);
                    if(visibility<=0)continue;
                    var direction=ray.normalized*(pull?-1:1);
                    float strength=distance*TankChamber.FieldWeight(distance*distance);
                    float alpha=visibility*Min(1,6*Min(phase,1-phase))*Lerp(.58f,1,strength);
                    PoleArrow(ui,point,direction,light,alpha);
                }
                float face=Visibility(centre,12);
                if(face>0)Horseshoe(ui,centre,light,tint,face,Min(Clearance(centre),radius.x*.46f));
            }
        }

        static void PoleArrow(PetUI ui,Vector2 at,Vector2 dir,Color light,float alpha){
            var side=new Vector2(-dir.y,dir.x);
            var tip=at+dir*4;
            var tail=at-dir*2;
            var trail=at-dir*13;
            ui.Line(at.x,at.y,trail.x,trail.y,1.7f,Alpha(light,.65f*alpha));
            for(int i=-1;i<=1;i+=2){
                var wing=tail+side*(5.5f*i);
                ui.Line(tip.x,tip.y,wing.x,wing.y,4.5f,Alpha(Navy,.85f*alpha));
                ui.Line(tip.x,tip.y,wing.x,wing.y,2.4f,Alpha(light,alpha));
            }
        }

        static void Horseshoe(PetUI ui,Vector2 p,Color light,Color tint,float opacity,float halo){
            float x=p.x,y=p.y;
            var ink=Alpha(Navy,opacity);
            ui.Glow(x,y,halo,Alpha(tint,.44f*opacity));
            ui.Arc(x,y+1,6.5f,8,0,PI,ink);
            ui.Arc(x,y+1,6.5f,5,0,PI,Alpha(tint,opacity));
            for(int i=-1;i<=1;i+=2){
                float stem=x+i*6.5f;
                ui.Box(stem-4,y-10,8,11,1,ink);
                ui.Box(stem-2.5f,y-4,5,5,0,Alpha(tint,opacity));
                ui.Box(stem-2.5f,y-8.5f,5,3,0,Alpha(White,opacity));
            }
            ui.Arc(x,y+1,6.5f,1.7f,.44f*PI,.9f*PI,Alpha(light,opacity));
        }
    }
}
