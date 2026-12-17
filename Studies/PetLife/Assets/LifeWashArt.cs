using UnityEngine;
using static AlienPet.Abyss.PetUI;
using static UnityEngine.Mathf;

namespace AlienPet.Abyss
{
    public sealed partial class LifeGame
    {
        // All tools and bubbles use the existing single dynamic UI batch.
        void WashTool(int kind,float x,float y){
            ui.Box(x-32,y-15,64,39,15,C(0x061829,.26f));
            switch(kind){
                case 0:
                    ui.Gradient(x-33,y-17,66,37,15,C(0xffce93),C(0xca4f3d));
                    ui.Gradient(x-32,y-19,64,31,14,C(0xffefbf),C(0xff9778));
                    ui.Box(x-21,y-16,31,3,1.5f,C(0xfffcf1,.77f));
                    ui.Icon("bubble",x,y-2,22,C(0xd67954));
                    ui.Icon("bubble",x,y-1,22,C(0xffedd4));
                    SudBubble(x+26,y-11,7,.84f);
                    SudBubble(x+18,y-17,4,.88f);
                    SudBubble(x+30,y-23,3,.9f);
                    break;
                case 1:
                    ui.Line(x+10,y-6,x+32,y-22,11,C(0x24596e));
                    ui.Line(x+10,y-8,x+32,y-24,7,Mint);
                    ui.Dot(x,y-4,18,C(0x44657e));
                    ui.Dot(x,y-6,16,C(0xbbe8ee));
                    ui.Gradient(x-30,y-10,60,19,8,White,C(0x5c9eae));
                    ui.Box(x-28,y+2,56,9,4,C(0x123b54));
                    ui.Box(x-24,y-5,47,3,1.5f,Mint);
                    for(int i=-3;i<=3;i++)ui.Dot(x+7*i,y+7,1.6f,White);
                    for(int i=-2;i<=2;i++)ui.Line(x+i*8,y+13,x+i*9,y+18+3*(i&1),2,Mint);
                    break;
                case 2:
                    ui.Gradient(x-34,y-19,68,39,9,C(0xe1dfff),C(0x7566b2));
                    ui.Box(x-30,y+4,61,12,6,C(0x5c5295));
                    ui.Box(x-26,y+8,56,6,3,C(0xc2b9f1));
                    ui.Gradient(x-35,y-21,68,29,9,C(0xfaf5ff),C(0xb8a6ef));
                    for(int i=0;i<3;i++)ui.Box(x+10+i*4,y-20,2,27,1,C(0x8974c0));
                    for(int i=0;i<10;i++)ui.Dot(x-30+i*4,y+6,2,C(0xd8cdf5));
                    ui.Icon("spark",x-11,y-6,17,C(0x8573b6));
                    break;
            }
        }

        void SudBubble(float x,float y,float r,float a){
            if(r<.7f)return;
            ui.Orb(x,y,r,C(0xe4ffff,.48f*a),C(0x78dcff,.86f*a));
            ui.Arc(x,y,r*.91f,Min(1.4f,r*.23f),0,2*PI,C(0xe8ffff,.92f*a));
            ui.Dot(x-.31f*r,y-.39f*r,.23f*r,Alpha(White,a));
            if(r>6)ui.Arc(x,y,r*.74f,r*.15f,.4f,1.51f,C(0xffdbec,.9f*a));
        }
        void Lather(float x,float y,int i,float a,bool rinsing){
            bool face=i==7;
            float slide=rinsing&&!d.Reduced?1-a:0;
            y+=slide*slide*79;
            float r=(face?6:i<3?17:i>=12?15:12+3.4f*Sin(i*8.1f))*Sqrt(a);
            x+=3*Sin(i*3.81f);y+=4*Cos(i*1.93f);
            // Scalloped ivory foam below the translucent, iridescent film.
            ui.Orb(x,y+3,r*1.49f,C(0xf0ffff,.93f*a),C(0xa4e7fa,.09f*a));
            for(int j=0;j<4;j++){
                float angle=i*5.87f+j*2.4f;
                float u=x+Cos(angle)*r*.77f,v=y+Sin(angle)*r*.64f;
                ui.Orb(u,v,r*(.62f+.19f*Cos(i+j)),Alpha(White,a),C(0xb9f3fb,.92f*a));
            }
            SudBubble(x+Cos(i*4.03f)*r,y-.38f*r,r*(.69f+.22f*Cos(i)),a);
            SudBubble(x-r*.32f,y-r*.7f,r*.45f,a);
            if(i%2==1)SudBubble(x+.84f*r,y+.71f*r,r*.36f,a);
            if(!d.Reduced&&i%3!=1&&i<Spots){
                float t=Repeat(time*.62f+i*.381f,1);
                SudBubble(x+(i%3-1)*t*29,y-77*t,5*Sin(t*PI),a*.88f);
            }
        }
        void Beads(float x,float y,int i,float a){
            float t=d.Reduced?.32f:Repeat(time*.77f+.58f*i,1);
            y+=13*t*t;
            float r=(4.3f+.7f*Sin(7.3f*i))*Sqrt(a);
            ui.Tri(new(x-r*.87f,y),new(x+r*.87f,y),new(x,y-r*2.1f),C(0x84e5ff,.75f*a));
            ui.Orb(x,y,r,C(0xe1ffff,a),C(0x52caff,.88f*a));
            ui.Dot(x-.25f*r,y-.45f*r,r*.34f,Alpha(White,a));
            ui.Dot(x+7,y+3,r*.47f,Alpha(Mint,.8f*a));
            if(!d.Reduced&&i%3!=1){
                float v=Repeat(t+i*.34f,1);
                float bottom=Min(522,y+112);
                ui.Line(x-3,Lerp(y,bottom,v*v)-5,x-3,Lerp(y,bottom,v*v),2,C(0xb6ecff,a*Sin(PI*v)*.82f));
            }
        }
        void Shower(float x,float y,bool running){
            // Flexible gooseneck from the existing left-side tap to the nozzle.
            Vector2 a=new(54,411),b=new(22,228),c=new(x-31,y-46),end=new(x,y-7);
            for(int pass=0;pass<2;pass++){
                Vector2 from=a;
                for(int k=1;k<=22;k++){
                    float t=k/22f,s=1-t;
                    Vector2 next=s*s*s*a+3*s*s*t*b+3*s*t*t*c+t*t*t*end;
                    ui.Line(from.x,from.y,next.x,next.y,pass==0?8:4,pass==0?C(0x245167):C(0xadced1));
                    from=next;
                }
            }
            if(running){
                for(int j=-4;j<=4;j++){
                    float u=x+j*5.4f,v=x+j*11.4f;
                    float stop=520;
                    for(int k=0;k<Spots;k++){
                        Vector2 at=skinSpot[k];
                        float dx=Abs(Lerp(u,v,InverseLerp(y,520,at.y))-at.x);
                        if(dx<27)stop=Min(stop,at.y-12+dx*.5f);
                    }
                    v=Lerp(u,v,InverseLerp(y,520,stop));
                    ui.Line(u,y+11,v,stop,3,C(0x6bdfff,.59f));
                    ui.Line(u,y+11,v,stop,1,C(0xe9ffff,.88f));
                    for(int k=0;k<3;k++){
                        float t=d.Reduced?.3f:Repeat(time*2.1f+j*.196f+k/3f,1);
                        ui.Line(Lerp(u,v,t),Lerp(y+11,stop,t),Lerp(u,v,t),Lerp(y+11,stop,t)+5,2,Alpha(White,.79f));
                        if(k==1)ui.Dot(v+12*Sin(j*3)*t,stop-11*Sin(PI*t),2,Alpha(White,1-t));
                    }
                }
            }else ui.Glow(x,y,54,Alpha(Mint,.45f));
            WashTool(1,x,y);
        }
        void AfterWash(){
            for(int j=0;j<10;j++){
                float phase=washAge-.11f*j;
                if(phase<0)continue;
                float t=d.Reduced?.38f:Repeat(phase,3.65f)/1.16f;
                if(t>=1)continue;
                float k=Sin(PI*t),a=j*2.4f;
                float x=195+Cos(a)*(92+27*t),y=407+Sin(a)*87-31*t;
                ui.Glow(x,y,25*k,Alpha(Mint,k*.64f));
                ui.Icon("spark",x,y,(12+14*(j%2))*k,j%3==0?Gold:White);
            }
        }
    }
}
