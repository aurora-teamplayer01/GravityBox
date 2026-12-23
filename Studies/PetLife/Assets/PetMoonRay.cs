using UnityEngine;
using static UnityEngine.Mathf;

namespace AlienPet.Abyss
{
    internal sealed partial class PetUI
    {
        // The pose lives in a 100-unit wingspan. All parts use one bank pivot
        // and the caller's clock so the portrait can freeze on any stroke.
        public void MoonRay(float x,float y,float size,float bank,float t,float joy){
            if(size<=0)return;
            new RaySkin(this,x,y,size,bank).Draw(t,Clamp01(joy));
        }

        readonly struct RaySkin
        {
            readonly PetUI ui;
            readonly float x,y,c,s,aa;
            public RaySkin(PetUI ui,float x,float y,float size,float bank){
                this.ui=ui;this.x=x;this.y=y;
                c=Cos(bank)*size*.01f;s=Sin(bank)*size*.01f;
                aa=Min(1.2f,95/(size*ui.Unit));
            }
            int Point(float u,float v,Color color)=>ui.V(x+c*u-s*v,y+s*u+c*v,color);

            // Reuse the previous cross section of a gradient ribbon.
            void Join(int start,int rows){
                for(int k=0;k<rows-1;k++)ui.Feather(start-rows+k,start+k);
            }

            void Pearl(float u,float v,float rx,float ry,Color core,Color edge,int sides=10){
                int hub=Point(u,v,core);
                for(int i=0;i<sides;i++){
                    float a=i*(2*PI/sides);
                    int k=Point(u+rx*Cos(a),v+ry*Sin(a),edge);
                    if(i>0)ui.Face(hub,k-1,k);
                }
                ui.Face(hub,hub+sides,hub+1);
            }

            void Star(float u,float v,float r){
                Pearl(u,v,r*1.8f,r*1.8f,C(0xffca52,.73f),C(0xffab54,0));
                int hub=Point(u,v,C(0xffffee));
                for(int i=0;i<8;i++){
                    float a=i*PI*.25f,d=(i%2==0?1:.39f)*r;
                    int k=Point(u+Cos(a)*d,v+1.22f*Sin(a)*d,i<4?C(0xffae42):C(0xfffba2));
                    if(i>0)ui.Face(hub,k-1,k);
                }
                ui.Face(hub,hub+8,hub+1);
            }

            void Tail(float t,float joy){
                float u=0,v=0;
                for(int i=0;i<=24;i++){
                    float f=i/24f,bend=2.7f*t+2.4f-6.3f*f;
                    u=1+f*(19+(10+joy*3)*Sin(bend))+6*Sin(PI*f);
                    v=13+f*(37.5f+2*Cos(bend));
                    float width=1+3.9f*(1-f)*(1-f)+1.4f*Exp(-290*(f-.91f)*(f-.91f));
                    Color rim=Color.Lerp(C(0x4167ee),C(0x69ffed),f);
                    int k=Point(u-width-aa,v,Alpha(rim,0));
                    Point(u-width,v,rim);
                    Point(u-.27f*width,v,Color.Lerp(C(0x25ccff),White,f));
                    Point(u+width,v,Color.Lerp(C(0x31358b),C(0x27c8ef),f));
                    Point(u+width+aa,v,C(0x65fffb,0));
                    if(i>0)Join(k,5);
                }
                Star(u,v,3.6f+.55f*joy);
            }

            void Horn(int side,float beat){
                for(int i=0;i<=10;i++){
                    float f=i*.1f;
                    float u=-3+side*(9+7*Sin(2.2f*f)+f*Sin(beat)),v=-9-15*f+f*Cos(beat);
                    float w=4.5f*Sqrt(1-f);
                    int k=Point(u-w,v,Color.Lerp(C(0x2c79be),Mint,f));
                    Point(u,v,Color.Lerp(C(0x25c9f6),C(0xffffc7),f));
                    Point(u+w,v,Color.Lerp(C(0x4942aa),C(0x4eeae1),f));
                    if(i>0)Join(k,3);
                }
            }

            void Mantle(float beat,float joy){
                // A slow travelling wave from spine to tip. The lit lip leads
                // the rear edge. The markings follow the same cross sections.
                for(int pass=0;pass<2;pass++){
                    for(int i=-20;i<=20;i++){
                        if(pass==1 && (Abs(i)<9 || Abs(i)>15 || i%2==0))continue;
                        float u=Abs(i)*.05f,q=u*u,head=Exp(-10*q);
                        float wave=beat-2.1f*u+.008f*i;
                        float lift=(11+joy*4)*q;
                        float x0=-2+2*q+i*(2.5f-.19f*q*Abs(Sin(wave)));
                        float top=-9-8*head+1.5f*q+lift*Sin(wave);
                        float depth=(1-q)*(18+21*head)*(1-.43f*q);
                        depth+=lift*(Sin(wave-.62f*(1-q))-Sin(wave));
                        if(pass==1){
                            float py=top+.49f*depth,r=2.4f-2*u;
                            float pulse=.85f+.15f*Cos(2*wave);
                            Pearl(x0,py,r*2.3f,r*2.3f,C(0x64ffea,.75f),C(0x40eaff,0));
                            Pearl(x0,py,r*1.2f*pulse,r*pulse,White,Abs(i)==11?Gold:Mint);
                            continue;
                        }
                        float edge=top+depth;
                        Color leading=Color.Lerp(C(0xc8fff6),C(0x65ffec),u);
                        Color keel=Color.Lerp(C(0x7bd6ff),C(0x6b6dfd),1-head);
                        int k=Point(x0,top-aa,Alpha(leading,0));
                        Point(x0,top,leading);
                        Point(x0,top+.08f*depth,C(0x34e7f4));
                        Point(x0,top+.31f*depth,Color.Lerp(C(0x196ddb),C(0x18c9e9),head));
                        Point(x0,top+.61f*depth,Color.Lerp(C(0x413eac),C(0x47e4e7),head));
                        Point(x0,top+.73f*depth,Color.Lerp(C(0x453494),C(0xb9fff2),head));
                        Point(x0,top+.9f*depth,Color.Lerp(C(0x369bec),C(0xf2fff7),head));
                        Point(x0,edge,keel);
                        Point(x0,edge+aa,Alpha(keel,0));
                        if(i>-20)Join(k,9);
                    }
                }
            }

            void Eye(int side,float blink,float joy){
                float u=-4+side*9.2f,v=1.4f-joy;
                float w=side<0?4.45f:5.1f,h=5.7f*blink;
                Pearl(u+side*2.5f,v+5.4f,5,2.7f,C(0xff83a2,.88f),C(0xff82a2,0));
                Pearl(u,v+.4f,w+.9f,h+.85f,White,C(0xc8fcff),16);
                Pearl(u-.28f,v,w,h,C(0x091439),C(0x19376a),16);
                Pearl(u-.55f,v+h*.35f,w*.8f,h*.59f,C(0x22cff8),C(0x214eaa),14);
                Pearl(u-.9f,v-h*.09f,w*.77f,h*.8f,C(0x0a1235),C(0x11163f),14);
                Pearl(u-2.05f,v-h*.44f,1.65f,1.73f*blink,White,White);
                Pearl(u+1.6f,v+h*.34f,.82f,.8f*blink,White,Mint,8);
            }

            public void Draw(float t,float joy){
                float beat=t*3.7f+.22f;
                Tail(t,joy);
                Horn(-1,beat);Horn(1,beat);
                Mantle(beat,joy);
                Star(-4,-9.6f,3.25f+.5f*joy);
                float blink=1-.93f*SmoothStep(0,1,Clamp01((Sin(t*1.65f-1.4f)-.976f)/.024f));
                Eye(-1,blink,joy);Eye(1,blink,joy);
                for(int i=-6;i<=6;i++){
                    float f=i/6f,u=-4+f*(3.4f+joy),smile=1-f*f;
                    float v=5.9f+1.65f*smile;
                    int k=Point(u,v-.64f,C(0x1f2658));
                    Point(u,v+.64f+2.35f*joy*smile,C(0x342753));
                    if(i>-6)Join(k,2);
                }
                if(joy>.1f)Pearl(-4,8.4f+joy,2*joy,joy,C(0xffbca8),C(0xff6f90));
            }
        }
    }
}
