using UnityEngine;
using static UnityEngine.Mathf;
using static AlienPet.Abyss.PetUI;

namespace AlienPet.Abyss
{
    // The chamber clock drives every effect. Pausing the solver also freezes
    // the shards, field traces and gate indicators. No particle GameObjects.
    internal sealed partial class GlassCircuitArt
    {
        static void Hairline(PetUI ui,Vector2 from,Vector2 to,float w,Color c){
            // Never print a field or a fracture through the HUD as the
            // follow camera pans from a launch to its landing.
            if(from.y>to.y)(from,to)=(to,from);
            if(to.y<94 || from.y>730)return;
            if(from.y<94)from=Vector2.Lerp(from,to,(94-from.y)/(to.y-from.y));
            if(to.y>730)to=Vector2.Lerp(from,to,(730-from.y)/(to.y-from.y));
            ui.Line(from.x,from.y,to.x,to.y,w,c);
        }

        static void GateLight(PetUI ui,FreeUnit u,Vector2 at,Vector2 x,Vector2 y,Vector2 span,bool reduced,float now){
            var axis=span.y>=span.x?y:x;
            float len=Max(span.x,span.y);
            var drive=at+axis*(.5f*len);
            Color state=u.Shutting?C(0xff7958):u.Open>=.99f?Mint:Gold;
            if(u.Window>0){
                // Keep the warning attached to the blade even if only its
                // approaching end is inside the follow camera.
                float remaining=len*(1-u.Open);
                if(remaining>5){
                    var tip=drive-axis*(remaining-2);
                    var half=new Vector2(-axis.y,axis.x)*(Min(span.x,span.y)*.46f);
                    Hairline(ui,tip-half,tip+half,2.7f,state);
                }
                TempoDial(ui,u,drive,now,state,reduced);
                return;
            }
            if(drive.y<94 || drive.y>730)return;
            float cycle=u.Period>0?Max(.8f,u.Period):2.4f;
            float phase=Repeat((now+u.Phase)/cycle,1);
            float pulse=u.Shutting&&!reduced?.62f+.3f*Sin(now*16):.34f;
            ui.Glow(drive.x,drive.y,19,Alpha(state,pulse));
            ui.Dot(drive.x,drive.y,8,Navy);
            ui.Dot(drive.x,drive.y,3,state);
            ui.Arc(drive.x,drive.y,6,1.6f,-PI*.5f,-PI*.5f+2*PI*(1-phase),state);
        }

        static void Ricochet(PetUI ui,FreeUnit u,Vector2 at,float age){
            if(age<0 || at.y<94 || at.y>730)return;
            float t=Clamp01(age/.32f);
            float power=Clamp01(.64f+.12f*u.Chain);
            var col=C(0xd7ff9f,(1-t)*power);
            var n=new Vector2(u.HitNormal.x,-u.HitNormal.y);
            var side=new Vector2(-n.y,n.x);
            float angle=Atan2(n.y,n.x);
            ui.Glow(at.x,at.y,29+12*t,col);
            ui.Arc(at.x,at.y,5+t*28,2,angle-1.3f,angle+1.3f,col);
            for(int i=-2;i<=2;i++){
                var ray=n*(1-.03f*i*i)+side*(i*.64f);
                var p=at+ray*(4+t*(i%2==0?31:22));
                Hairline(ui,p,p+ray*((1-t)*9),1.9f,col);
            }
        }

        static void Faults(PetUI ui,FreeUnit u,Vector2 at,Vector2 x,Vector2 y,Vector2 span,Vector2 impact){
            bool tall=span.y>=span.x;
            var along=tall?y:x;
            var across=tall?x:y;
            float r=Min(span.x,span.y)*.42f;
            float h=Max(span.x,span.y)*.46f;
            bool cracked=u.Hits>0;
            float focal=cracked && u.HitTime>=0?Clamp(Vector2.Dot(impact-at,along),-h*.7f,h*.7f):0;
            var core=at+along*focal;
            var dark=C(0x123d55);
            void Crack(Vector2 p,Vector2 q){
                Hairline(ui,p,q,cracked?2.4f:1.8f,dark);
                Hairline(ui,p+across,q+across,.9f,White);
            }
            for(int d=-1;d<=1;d+=2){
                float reach=cracked?h-d*focal:Min(h*.71f,r*1.96f);
                var mid=core+d*(along*(reach*.33f)+across*(.52f*r));
                var bend=core+d*(along*(reach*.61f)-across*(.23f*r));
                Crack(core,mid);
                Crack(mid,bend);
                Crack(bend,core+d*(along*reach+across*(.57f*r)));
                if(cracked){
                    Crack(mid,core+d*(along*(reach*.51f)+across*r));
                    Crack(bend,core+d*(along*(reach*.81f)-across*r));
                    Crack(core,core+d*(across*r-along*(reach*.08f)));
                }
            }
            if(cracked)ui.Glow(core.x,core.y,13,Alpha(White,.7f));
        }

        // Analytic debris: inherit the incoming velocity and the panel span.
        // Small chips rebound back from a crack, a full rupture carries large
        // rotating facets through the opening under gravity. The incident ray,
        // not a randomly chosen direction, determines which way they scatter.
        static void Splinters(PetUI ui,FreeUnit u,Vector2 at,Vector2 x,Vector2 y,Vector2 span,
                              Vector2 impact,float age,float scale,float floor){
            bool broken=u.Hits>=2;
            float t=age/(broken?.59f:.31f);
            if(t>=1 || u.HitTime<0)return;
            var incoming=new Vector2(u.HitVelocity.x,-u.HitVelocity.y);
            var normal=new Vector2(u.HitNormal.x,-u.HitNormal.y);
            var push=broken?Vector2.ClampMagnitude(incoming,3f)*.28f:normal*.37f;
            float alpha=1-SmoothStep(0,1,(t-.31f)/.69f);
            if(t<.52f && impact.y>94 && impact.y<730){
                ui.Glow(impact.x,impact.y,(broken?57:24)*(1+t),Alpha(White,1-t*1.9f));
                ui.Arc(impact.x,impact.y,5+t*(broken?85:36),2,0,2*PI,C(0xb9faff,1-t*1.9f));
            }
            int count=broken?21:6;
            for(int i=0;i<count;i++){
                float angle=i*2.4f;
                var ray=new Vector2(Cos(angle),Sin(angle));
                var birth=broken?at+x*(span.x*.47f*ray.x)+y*(span.y*((i+.5f)/count-.5f)):impact;
                float speed=(broken?.58f:.26f)*(1+i%5*.16f);
                // UI Y increases downwards. Solve the first floor contact
                // analytically and lose momentum at that bounce.
                const float g=9.81f;
                var velocity=push+ray*speed+Vector2.down*(.47f+i%3*.12f);
                var p=birth+scale*age*(velocity+Vector2.up*(age*g*.5f));
                if(p.y>floor){
                    float v=Sqrt(velocity.y*velocity.y+2*g*Max(0,floor-birth.y)/scale);
                    float after=age-(v-velocity.y)/g;
                    p.y=floor+scale*Min(0,after*(.5f*g*after-v*.33f));
                    p.x-=scale*after*velocity.x*.69f;
                }
                if(p.y<100 || p.y>724)continue;
                float spin=angle+(i%2==0?1:-1)*(8+i%6)*age;
                float size=Clamp(scale*.011f,3,8)*(broken?1:.53f)*(1+.22f*(i%4))*(1-.5f*t);
                var a=new Vector2(Cos(spin),Sin(spin))*size;
                var b=new Vector2(-a.y,a.x)*(.44f+.31f*Sin(18*age+angle));
                var tone=i%3==0?0x60c8ed:i%3==1?0xbcf3ff:0xf4ffff;
                ui.Tri(p+a,p-a*.73f+b,p-a*.41f-b,C(tone,.84f*alpha));
                Hairline(ui,p+a,p-a*.73f+b,1.1f,Alpha(White,alpha));
            }
        }
    }
}
