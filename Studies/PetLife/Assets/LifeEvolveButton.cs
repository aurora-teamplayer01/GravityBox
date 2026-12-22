using UnityEngine;
using static UnityEngine.Mathf;
using static AlienPet.Abyss.PetUI;

namespace AlienPet.Abyss
{
    public sealed partial class LifeGame
    {
        // The save model owns readiness and the hold. No scale on the control
        // or the label, so the hit area stays fixed while the rim catches light.
        void EvolutionSeal(string caption,float x,float y,float w,float h,float progress=-1){
            bool charging=progress>=0,small=w<212;
            float charge=Clamp01(progress),cy=y+h*.5f,cx=x+w*.5f,r=Min(19,h*.38f);
            float t=d.Reduced?0:time;
            float breath=d.Reduced?.35f:.5f+.5f*Sin(3.1f*t);
            float rim=2+breath*2+charge;
            Color pearl=C(0xfff5cf),amber=C(0xffb535);
            ui.Box(x-rim,y-rim,w+2*rim,h+2*rim+2,r+rim,Alpha(HoneyUI,.15f+.14f*breath));
            ui.Box(x,y+4,w,h,r,C(0xb66820));
            ui.Gradient(x,y,w,h,r,White,amber);
            ui.Gradient(x+2,y+2,w-4,h-4,r-2,C(0xfff5ba),C(0xffbd48));
            ui.Gradient(x+5,y+4,w-10,h*.40f,r*.75f,Alpha(White,.52f),Alpha(White,0));
            // A travelling reflection. Both ends stay within the straight
            // portion of the slab, including on the short training button.
            float f=Repeat(t*.36f,1);
            if(!d.Reduced && f<.52f){
                float q=f/.52f,b=Lerp(x+31,x+w-40,q);
                Color shine=Alpha(White,.47f*Sin(q*PI));
                ui.Line(b+13,y+6,b-7,y+h-6,10,shine);
                ui.Line(b+22,y+6,b+2,y+h-6,3,shine);
            }
            float mark=small?x+25:cx-95,mid=charging?cy-6:cy;
            float size=small?31:charging?42:38;
            ui.Dot(mark,mid,size*.52f,Alpha(pearl,.84f));
            ui.Badge("evolve",mark,mid,size);
            float cap=small?17:charging?23:22;
            ui.Text(caption,cx+(small?15:13),mid,Min(cap,(w-(small?57:98))/(caption.Length*.56f)),InkUI,true);
            for(int i=0;i<3;i++){
                float a=Repeat(t*.47f+i*.33f,1);
                if(d.Reduced&&i!=0)continue;
                float v=d.Reduced?.70f:Sin(PI*a);
                float sx=i==0?x+w-18:i==1?x+10:x+w-31;
                float sy=i==1?y+h-3:i==2?y+h-5:y+3;
                ui.Glow(sx,sy,10+12*v,Alpha(pearl,.76f*v));
                PracticeLight.Glint(ui,sx,sy,(i==0?12:7)*v,White);
            }
            if(charging){
                ui.Box(cx-104,y+h-22,208,8,4,C(0x98622c));
                if(charge>.005f)ui.Box(cx-103,y+h-21,206*charge,6,3,Mint);
                if(charge>0&&!d.Reduced){
                    float tip=cx-103+206*charge;
                    ui.Glow(tip,y+h-18,19,Alpha(Mint,.68f));
                    PracticeLight.Glint(ui,tip,y+h-18,8,White);
                }
            }
        }
    }
}
