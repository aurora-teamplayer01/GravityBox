using UnityEngine;
using static UnityEngine.Mathf;
using static AlienPet.Abyss.PetUI;

namespace AlienPet.Abyss
{
    public sealed partial class LifeGame
    {
        static readonly Color Ivory=C(0xf7f8f2),Alloy=C(0xc9dbe0),Slate=C(0x193347),Teal=C(0x087f80);

        // Keep the physical creature and actions uncluttered. The identity
        // plate and its striped edge belong to the station, not the skin.
        void IdentityPlate(){
            ui.Plate(18,21,224,70,16,White,Ivory);
            ui.Box(27,31,49,49,12,Slate);
            ui.Icon("pet",51,55,34,Mint);
            ui.Text("COghe",89,44,19,Slate,true,TextAnchor.MiddleLeft);
            ui.Box(162,33,30,21,6,Slate);
            ui.Text("E"+d.Stage,177,43,12,Mint,true);
            ui.Text("Lv "+d.Level,217,44,13,Slate,true);
            float xp=d.XP<10?d.XP/10f:d.XP<30?(d.XP-10)/20f:((d.XP-30)%40)/40f;
            ui.Box(89,65,139,6,3,Alloy);
            if(xp>0)ui.Box(89,65,Max(6,139*xp),6,3,Teal);
        }

        void Monitor(){
            ui.Plate(18,570,354,104,19,Alpha(White,.75f),Panel);
            for(int i=0;i<4;i++){
                float x=19+i*90,mid=x+41;
                float value=(float)d.Need[i]*.01f;
                Color c=value<.25f?Peach:tones[i];
                if(i>0)ui.Line(x-4,588,x-4,656,1,Alpha(Alloy,.22f));
                ui.Arc(mid,611,24,4,0,2*PI,C(0x304d5d));
                if(value>0)ui.Arc(mid,611,24,4,-.5f*PI,(-.5f+2*value)*PI,c);
                ui.Icon(symbols[i],mid,611,22,c);
                ui.Text(needs[i],mid,651,14,White,true);
                if(Hit(x,570,82,104)){CareFor(i);return;}
            }
        }

        void LabAction(float x,string id,string label,Color c,Page target){
            bool ready=m.Ready&&target==Page.Evolve;
            if(ready)ui.Glow(x+55,748,90,Alpha(c,.47f));
            ui.Plate(x,699,110,98,19,White,ready?c:Ivory);
            ui.Dot(x+55,735,22,Slate);
            ui.Icon(id,x+55,735,27,c);
            ui.Text(label,x+55,775,16,Slate,true);
            if(Hit(x,699,110,98))Go(target);
        }

        // Instruments sit outside the input area of the seven glass exercises.
        void BenchRails(){
            ui.Plate(6,14,378,66,30,Alloy,Slate);
            ui.Plate(13,749,364,65,24,Alloy,Slate);
            for(int side=-1;side<=1;side+=2){
                float x=195+side*130;
                ui.Dot(x,45,2.5f,Mint);
                ui.Dot(x,53,2.5f,Alpha(Alloy,.37f));
                for(int i=0;i<3;i++){
                    float y=774+7*i;
                    ui.Line(195+side*173,y,195+side*178,y,1.4f,Alloy);
                }
            }
            ui.Line(174,78,216,78,2,Mint);
        }

        // A small reticle on either side of the sample. The scan never
        // intercepts a press, and avoids the eyes and the touch controls.
        void Calibrate(float f,float centerY,Color tint,float amount){
            if(amount<=.001f)return;
            float r=144-51*f, top=centerY-88, bottom=centerY+84;
            float pos=Lerp(top,bottom,f);
            var line=Alpha(tint,.79f*amount);
            for(int s=-1;s<=1;s+=2){
                float x=195+s*r;
                ui.Line(x,top,x-s*18,top,2,line);
                ui.Line(x,top,x,top+16,2,line);
                ui.Line(x,bottom,x-s*18,bottom,2,line);
                ui.Line(x,bottom,x,bottom-16,2,line);
                ui.Line(x,pos,x-s*36,pos,1.8f,line);
                ui.Glow(x,pos,14,Alpha(tint,.45f*amount));
                ui.Dot(x,pos,3,Alpha(White,amount));
            }
        }
    }
}
