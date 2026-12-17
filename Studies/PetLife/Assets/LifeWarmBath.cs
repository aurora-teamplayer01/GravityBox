using UnityEngine;
using static UnityEngine.Mathf;
using static AlienPet.Abyss.PetUI;

namespace AlienPet.Abyss
{
    public sealed partial class LifeGame
    {
        WarmBasin basin;
        float fill,soakClock;
        const float Dip=1.16f;
        bool Warming=>soakClock<Dip;
        float WarmWater=>fill*(1-Ramp(soakClock,.62f,Dip));
        void StartSoak(){
            // A resumed coat or rinse already passed the tap. Partial water
            // carries no rewards and never invalidates existing saves.
            bool resume=d.Bath>0||d.BathMask!=0;
            fill=resume?1:0;
            soakClock=resume?Dip:0;
        }

        void WarmBath(){
            if(fill<1){
                if(p.Down && (p.In(52,579,286,119)||p.In(19,367,83,126))){
                    drag=8;Sound("creature_grab",.34f);
                }
                if(drag==8&&p.Held){
                    fill=Min(1,fill+dt/1.55f);
                    if(fill>=1){drag=-1;Sound("creature_happy",.58f);}
                }
            }else {
                soakClock+=dt;
                if(!Warming){washAge=0;Sound("mbox_4",.52f);}
            }
            Caption(fill>=1?"Ahh... warm and cosy":fill>0?"Keep filling the bath":"A warm soak first",186,Mint);
            bool down=drag==8&&p.Held;
            ui.Plate(53,586,284,106,27,down?White:Mint,down?C(0x185165):Panel);
            ui.Icon(fill==1?"heart":"drop",102,631,35,fill==1?Peach:Mint);
            ui.Text(fill==1?"Warm soak":down?"Filling...":"Hold to fill",216,629,20,White,true);
            Meter(88,663,214,fill,Mint,8);
            if(!d.Guided){
                if(Button("Back home",66,735,258,54))Go(Page.Home);
            }else Caption("Then soap, rinse and dry",761,White);
        }
        void DrawBasin(){
            bool bath=page==Page.Bath;
            if(bath)basin??=new WarmBasin(world.Deck);
            basin?.Draw(bath,Warming?1-Ramp(soakClock,.53f,Dip):0,WarmWater);
        }
        void Steam(){
            float water=WarmWater;
            float top=512-56*water;
            if(drag==8 && p.Held){
                for(int i=0;i<5;i++){
                    float x=52+i*4;
                    float y=top-11+4*Cos(i*1.7f);
                    ui.Line(x,398,x+16,y,3,Alpha(White,.39f));
                    ui.Line(x,398,x+16,y,1.5f,C(0x74ebff,.92f));
                    float f=d.Reduced?.5f:Repeat(time*2.47f+i*.38f,1);
                    ui.Dot(x+16*f,Lerp(398,y,f*f),2,White);
                }
            }
            if(water<=0)return;
            for(int s=-1;s<=1;s+=2){
                for(int n=0;n<3;n++){
                    float v=d.Reduced?.45f:Repeat(time*.34f+.349f*n+.14f*s,1);
                    float x=195+s*(84+16*n);
                    float y=top-97*v;
                    for(int i=0;i<12;i++){
                        float phase=2*PI*(v+.077f*i);
                        float f=Sin(v*PI)*Sin((i+.5f)*PI/12)*water;
                        ui.Dot(x+8*Cos(phase),y-5*i,11+i*.73f,C(0xc1faff,.054f*f));
                    }
                }
                for(int i=0;i<8;i++){
                    float f=d.Reduced?.5f:Repeat(i*.381f+.63f*time,1);
                    float u=195+s*(91+i*6+3*Sin(f*PI*2));
                    float v=top+7+6*Sin(2*i)-f*f*19;
                    SudBubble(u,v,(4.5f+2.2f*Cos(i))*Sin(f*PI),water);
                }
            }
            for(int k=0;k<3;k++){
                float x=115+54*k+7*Sin(d.Reduced?0:time*2+k);
                float y=top+13+4*Sin(k);
                ui.Line(x,y,x+23,y,1.5f,Alpha(White,.68f*water));
                ui.Line(x+26,y,x+31,y,1,Alpha(White,.60f*water));
            }
        }
    }
}
