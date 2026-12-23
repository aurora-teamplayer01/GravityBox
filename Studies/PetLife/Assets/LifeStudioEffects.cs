using UnityEngine;
using static UnityEngine.Mathf;
using static AlienPet.Abyss.PetUI;

namespace AlienPet.Abyss
{
    public sealed partial class LifeGame
    {
        // Coordinates here are on the printed 390 x 585 card. Every layer
        // follows the same clock as the pet, including orbit and shutter hold.
        void PrintStudioTrim(float t,bool sea){
            Color rim=sea?C(0x9affef):studioCoral?C(0xffc6d7):C(0xffdf98);
            Color cream=sea?C(0xebfff9):C(0xfff7e8);
            ui.Gradient(0,96,390,79,0,Alpha(C(0x131633),sea?.44f:.22f),Alpha(Navy,0));
            ui.Gradient(0,515,390,166,0,Alpha(Navy,0),C(sea?0x001d35:0x1b1034,.82f));
            // Continuous gilt rule with inlaid corners and a central jewel.
            for(int s=-1;s<=1;s+=2){
                float x=195+s*184;
                ui.Line(x,129,x,648,1,Alpha(rim,.48f));
                for(int v=-1;v<=1;v+=2){
                    float y=388.5f+v*259.5f;
                    float start=s<0?(v<0?PI:PI*.5f):(v<0?-PI*.5f:0);
                    ui.Arc(x-22*s,y,22,1.35f,start,start+PI*.5f,rim);
                    ui.Line(x-22*s,y+22*v,195+s*9,y+22*v,1,Alpha(rim,.66f));
                    ui.Line(x-2.8f*s,y,x-2.8f*s,y-29*v,.9f,rim);
                    ui.Line(x-22*s,y+19*v,x-51*s,y+19*v,.9f,rim);
                    ui.Icon("spark",x-13*s,y+9*v,10,rim);
                }
                ui.Line(195+s*32,556,195+s*92,556,1,Alpha(rim,.63f));
                ui.Icon("spark",195+s*101,556,10,rim);
            }
            ui.Icon("spark",195,108,10,cream);
            ui.Icon("spark",195,669,9,rim);
            ui.Box(147,124,96,30,15,C(0x101632,.59f));
            ui.Icon("pet",167,139,17,rim);
            ui.Text("COghe",207,139,16,cream,true);
            ui.Text(formStage,195,556,16,rim,true);
            ui.Text(formName,195,587,formName.Length>16?23:29,cream,true);
            ui.Text(photoDetail,195,617,14,cream,true);
            float stride=Min(24,222f/Max(1,album)),first=195-album*stride*.5f;
            for(int i=0;i<=album;i++){
                float x=first+i*stride;
                var c=i==0?Mint:tones[m.At(i).Main];
                if(i<album)ui.Line(x,643,x+stride,643,1.2f,Alpha(rim,.48f));
                if(i==album){
                    ui.Glow(x,643,14+2*Sin(t*3),Alpha(rim,.55f));
                    ui.Arc(x,643,7,1,0,2*PI,cream);
                }
                ui.Dot(x,643,i==album?4:2.4f,Color.Lerp(c,White,.23f));
            }
        }

        static Vector2 CometPoint(float t,bool rose){
            float glide=Ramp(t,.05f,1.42f);
            float bend=Ramp(t,1.36f,2.93f);
            return new Vector2(308-226*glide+16*bend+9*Sin(t*2.8f),
                257-81*Sin(glide*PI)+18*Sin(t*2)+45*bend+(rose?5:0));
        }
        void SunriseShow(float t,float light,float heading){
            bool rose=studioCoral;
            var tint=rose?C(0xff628f):C(0xffba44);
            var bright=rose?C(0xffecf5):C(0xfff6c9);
            // Glints from distant to near. Middle stays free for the pet.
            for(int i=0;i<35;i++){
                float h=Repeat(i*.618f-t*(.014f+.006f*(i%4)),1);
                float a=.52f+.48f*Sin(t*3.2f+i*73.4f);
                float x=195+(i%2==0?1:-1)*(114+55*Repeat(i*.294f,1))+heading*(i%3)*5;
                float y=135+h*396;
                float f=Sin(h*PI)*(.3f+.7f*a);
                ui.Glow(x,y,4+a*11,Alpha(tint,.48f*f));
                ui.Icon("spark",x,y,(4+10*a)*f,bright);
            }
            Vector2 head=CometPoint(t,rose),p0=head;
            for(int i=1;i<=39;i++){
                float u=i/39f,weight=1-u;
                Vector2 next=CometPoint(Max(0,t-u*1.06f),rose);
                next.y+=Sin(PI*u)*(rose?15:6);
                var glow=Color.Lerp(tint,bright,weight);
                ui.Line(p0.x,p0.y,next.x,next.y,weight*9,Alpha(tint,.43f*weight));
                ui.Line(p0.x,p0.y,next.x,next.y,2.8f*weight,Alpha(glow,.92f*weight));
                if(i%3==0)ui.Dot(next.x,next.y+Sin(i*32+t*3)*13*u,weight*2.4f,glow);
                p0=next;
            }
            float rise=Ramp(t,.64f,1.6f);
            for(int i=0;i<20;i++){
                float u=i*.05f,angle=u*2*PI+t*.3f;
                float r=(30f+111*rise)*(1+.18f*Sin(i*27));
                float x=195+Cos(angle)*r,y=352+Sin(angle)*r*.94f;
                float k=light*InverseLerp(72,108,r);
                if(y>280 && y<439 && Abs(x-195)<110)continue;
                ui.Glow(x,y,14,Alpha(bright,k*.48f));
                ui.Icon(rose?"heart":"spark",x,y,(9+6*Sin(i*48))*k,Alpha(bright,k));
            }
            if(rose)HeartLights(t,light,195,346,145);
            else{
                // The rising star wraps below the pet, leaving an orbit of foil.
                for(int ring=0;ring<2;ring++){
                    float phase=ring*PI+t*1.9f;
                    Vector2 prev=default;
                    for(int j=0;j<=47;j++){
                        float u=j/47f,angle=phase-2.88f*u;
                        Vector2 next=new Vector2(195+146*Cos(angle),438+51*Sin(angle)+23*Cos(angle));
                        float near=Ramp(Sin(angle),-.23f,.22f);
                        float f=(1-u)*near*(.42f+.58f*light);
                        if(j>0){
                            ui.Line(prev.x,prev.y,next.x,next.y,4,Alpha(tint,.39f*f));
                            ui.Line(prev.x,prev.y,next.x,next.y,1.6f,Alpha(bright,f));
                        }else{
                            ui.Glow(next.x,next.y,19,Alpha(tint,near));
                            ui.Icon("spark",next.x,next.y,near*17,bright);
                        }
                        prev=next;
                    }
                }
            }
            float size=21+5*light+Sin(t*4);
            ui.Glow(head.x,head.y,56,Alpha(tint,.76f));
            if(rose){
                ui.Icon("heart",head.x,head.y+1,size*2.42f,bright);
                ui.Icon("heart",head.x,head.y,size*2.08f,tint);
                ui.Glow(head.x-4,head.y-7,size*.69f,C(0xffefd9,.65f));
            }else{
                for(int i=0;i<10;i++){
                    float angle=-PI*.5f+.22f*Sin(t*3f)+i*PI*.2f;
                    float next=angle+PI*.2f;
                    float l=i%2==0?size:size*.56f, r=i%2==0?size*.56f:size;
                    var a=new Vector2(Cos(angle)*l,Sin(angle)*l);
                    var b=new Vector2(Cos(next)*r,Sin(next)*r);
                    ui.Tri(head,head+1.12f*a,head+1.12f*b,bright);
                    ui.Tri(head,head+a,head+b,i%2==0?tint:C(0xffda60));
                }
                ui.Glow(head.x,head.y-4,size*.69f,bright);
            }
            for(int s=-1;s<=1;s+=2)ui.Dot(head.x+s*5,head.y,2.1f,C(0x522445));
            ui.Arc(head.x,head.y+1,3.3f,1.25f,.22f*PI,.78f*PI,C(0x6c3146));
        }

        void HeartLights(float t,float amount,float cx,float cy,float r){
            for(int i=0;i<38;i++){
                float a=2*PI*i/38f,s=Sin(a),c=Cos(a);
                float x=cx+r*s*s*s,y=cy-r*(13*c-5*Cos(2*a)-2*Cos(3*a)-Cos(4*a))*.0625f;
                float k=(.18f+.82f*amount)*(.69f+.31f*Cos(3*t+.86f*i));
                if(y>cy+4 && Abs(x-cx)<106 && y<cy+105)continue;
                ui.Glow(x,y,13,C(0xff78b6,.68f*k));
                ui.Icon(i%3==0?"heart":"spark",x,y,(i%3==0?14:9)*k,C(0xffeff3));
            }
        }
        void Pearl(float x,float y,float r,float a){
            ui.Orb(x,y,r,C(0x7be7ff,.03f*a),C(0x92ebff,.29f*a));
            ui.Arc(x,y,r,.92f,0,2*PI,C(0xbdffff,.68f*a));
            ui.Arc(x,y,r*.82f,Min(2.7f,r*.21f),3.63f,4.58f,C(0xffffff,.89f*a));
            ui.Arc(x,y,r*.93f,1.3f,.47f,1.60f,C(0xffedfb,.66f*a));
        }
        static Vector2 RayCentre(float t,float light)=>new Vector2(
            310+21*Cos(t*2.6f)-16*light,277+129*(1-Ramp(t,0,1.44f))+24*Sin(3*t)-12*light);

        // Project the lip of the selected form after posing it, even when the
        // player turns a frozen portrait. The bubble meets the moving ray.
        void KissBubble(){
            float t=sceneBeat;
            if(t<.88f||t>2.59f)return;
            Vector2 ray=RayCentre(t,Wave(t,.35f,1.39f,2.42f));
            if(t<2.14f){
                Vector2 lips=ui.Local(world.View.WorldToScreenPoint(pet.Root.TransformPoint(pet.MouthLocal)));
                float u=(t-.88f)/1.26f, k=1-u;
                // Swing clear of the cheek before rising towards the ray.
                float x=Lerp(lips.x,ray.x-19,1-k*k*k)+59*Sin(PI*u);
                float y=Lerp(lips.y,ray.y+10,u*u)+18*Sin(PI*u);
                float size=21*Ramp(u,0,.23f)*(1-.56f*Ramp(u,.73f,1));
                if(size<.5f)return;
                ui.Glow(x,y,1.85f*size,C(0xff8cb8,.6f));
                Pearl(x,y,size,1);
                ui.Icon("heart",x,y,1.32f*size,C(0xff89af));
            }else{
                float burst=Ramp(t,2.14f,2.59f);
                for(int i=0;i<9;i++){
                    float a=i*2*PI/9, r=16+52*burst;
                    ui.Icon(i%3==0?"heart":"spark",ray.x-19+r*Cos(a),ray.y+10+r*Sin(a),
                        (1-burst)*16,C(i%3==0?0xffabc5:0xfff4d6));
                }
            }
        }
        void ReefShow(float t,float light,float heading){
            for(int i=0;i<24;i++){
                float u=Repeat(.38196f*i+t*(.065f+.01f*(i%5)),1);
                float x=195+(i%2==0?1:-1)*(119+41*Sin(i*4.4f+t*1.4f)+14*Cos(t+i))+heading*8;
                float y=531-u*384,r=2+i%6+u*2;
                if(i%3==0)Pearl(x,y,r,Sin(PI*u));
                else ui.Dot(x,y,.26f*r,C(0xe5ffff,.75f*Sin(PI*u)));
            }
            // The ray follows the upward current, banks into the pet and
            // rises with the released bubbles rather than drifting past its face.
            float bank=.25f*Sin(t*3.5f)+.15f;
            Vector2 ray=RayCentre(t,light);
            float x0=ray.x,y0=ray.y;
            float width=86+23*light+5*Sin(t*2.2f);
            ui.Glow(x0,y0,68,C(0x64fff9,.39f));
            ui.MoonRay(x0,y0,width,bank,t,light);
            if(tideKiss)HeartLights(t,.72f*light,190,345,141);
            for(int i=0;i<8;i++){
                float h=Repeat(t*.52f-i*.121f+.24f,1);
                float x=79+33*Cos(t+i*2)+h*32;
                float y=491-h*284;
                float k=Sin(PI*h);
                float r=(i%3==0?20:10)*(.57f+.43f*k);
                Pearl(x,y,r,k);
                if(tideKiss)ui.Icon("heart",x,y,r*1.18f,C(0xff99c3,k));
            }
            for(int i=0;i<12;i++){
                float a=2*PI*i/12f+t*.68f;
                float r=60*(.66f+.5f*light);
                float x=x0+Cos(a)*r,y=y0+Sin(a)*r*.72f;
                ui.Icon("spark",x,y,(6+5*Cos(t+i))*light,C(0xfff5d7));
            }
        }
    }
}
