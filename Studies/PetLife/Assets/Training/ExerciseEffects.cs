using UnityEngine;
using static UnityEngine.Mathf;
using static AlienPet.Abyss.PetUI;

namespace AlienPet.Abyss
{
    // Paint from the real point of contact. All sprites, rings, diamonds
    // and trails use the existing mesh. No scene objects or timers of their own.
    internal static class PracticeLight
    {
        internal static void Glint(PetUI u,float x,float y,float r,Color c){
            if(r<.45f)return;
            for(int i=-1;i<=1;i+=2){
                var tip=new Vector2(x,y+i*r);
                var wing=new Vector2(x+i*r*.83f,y);
                float w=r*.20f;
                u.Tri(new(x-w,y),tip,new(x+w,y),c);
                u.Tri(new(x,y+w),wing,new(x,y-w),c);
            }
        }

        // Fast pressure wave, then an arc of sparks tracing gravity. The
        // visible centre stays open so a new beat/target remains legible.
        internal static void Flare(PetUI u,float x,float y,float k,Color tint,bool perfect=false){
            if(k<0||k>=1)return;
            float fade=1-k;
            var edge=Color.Lerp(tint,White,.47f);
            if(k<.52f){
                float a=1-k/.52f;
                u.Glow(x,y,55,Alpha(tint,.36f*a));
                float radius=15+38*(1-a*a);
                for(int i=0;i<4;i++){
                    float start=i*PI*.5f+.1f;
                    u.Arc(x,y,radius,1+3*a,start,start+1.18f,Alpha(edge,a*.85f));
                }
            }
            for(int i=0;i<(perfect?10:7);i++){
                float side=(i&1)==0?1:-1;
                float speed=38+11*(i%4);
                float dx=side*(19+speed*k);
                float dy=-(74+39*((i*3)%5))*k+127*k*k;
                float sx=x+dx,sy=y+dy;
                if(sx<5 || sx>385 || sy<144 || sy>710)continue;
                float r=(i%3==0?8:5)*fade;
                var ink=i%3==0?Gold:tint;
                if(i%2==0){
                    u.Glow(sx,sy,r*2.3f,Alpha(ink,.6f*fade));
                    Glint(u,sx,sy,r,Alpha(White,fade));
                }else{
                    float trail=Min(k,.06f);
                    u.Line(sx,sy,sx-side*speed*trail,sy-trail*(-(74+39*((i*3)%5))+254*k),
                        2.6f*fade,Alpha(ink,.62f*fade));
                    u.Dot(sx,sy,r*.5f,Alpha(edge,fade));
                }
            }
        }
        // Move a single reward into the matching counter after the impact.
        // The short luminous tail is sampled analytically on the same curve.
        internal static void Transfer(PetUI u,Vector2 from,Vector2 to,float k,Color tint){
            if(k<=0||k>=1)return;
            float side=from.x>195?-1:1;
            if(k<.84f){
                Vector2 p=from;
                for(int i=5;i>=0;i--){
                    float f=SmoothStep(0,1,(k-i*.027f)/.84f);
                    p=Vector2.Lerp(from,to,f);
                    p.x+=side*49*4*f*(1-f);
                    if(i>0)u.Dot(p.x,p.y,4.6f-i*.65f,Alpha(tint,.59f-.08f*i));
                }
                u.Glow(p.x,p.y,20,Alpha(tint,.62f));
                u.Badge("star",p.x,p.y,17+5*Sin(PI*k/.84f));
            }else{
                float a=(k-.84f)/.16f;
                u.Glow(to.x,to.y,27,Alpha(tint,.67f*(1-a)));
                u.Arc(to.x,to.y,11+10*a,2,0,2*PI,Alpha(White,1-a));
            }
        }
    }
}
