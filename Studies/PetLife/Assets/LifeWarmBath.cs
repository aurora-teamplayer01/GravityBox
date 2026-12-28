using UnityEngine;
using static UnityEngine.Mathf;
using static AlienPet.Abyss.PetUI;

namespace AlienPet.Abyss
{
    internal sealed partial class HybridSkin
    {
        internal float BasinFit(Vector3 scale,float roll)=>
            field.FootFit(scale,roll*Deg2Rad,WarmBasin.InsideRadius-5,74);
    }

    public sealed partial class LifeGame
    {
        WarmBasin basin;
        float fill,soakClock;
        const float Dip=1.16f;
        bool Warming=>soakClock<Dip;
        float WarmWater=>fill*(1-Ramp(soakClock,.62f,Dip));
        float RimLift=>Warming?1-Ramp(soakClock,.53f,Dip):0;

        // Fluid gathers inward while the rim is raised. Preserve the height
        // and gaze, then spread out again as the rim retracts for soaping.
        float gathered=1;
        float BathGather(Lineage dna,Vector3 scale){
            if(!Warming||dna.Stage<2||!dna.PlayCoat)return 1;
            float limit=pet.BasinFit(scale/world.Deck.localScale.x,turn);
            gathered=Min(limit,gathered+.17f*dt);
            return Lerp(1,gathered,Ramp(RimLift,0,.42f));
        }
        void StartSoak(){
            // A resumed coat or rinse already passed the tap. Partial water
            // carries no rewards and never invalidates existing saves.
            bool resume=d.Bath>0||d.BathMask!=0;
            gathered=1;
            fill=resume?1:0;
            soakClock=resume?Dip:0;
        }

        void WarmBath(){
            if(fill<1){
                if(p.Down && (p.In(26,712,338,70)||p.In(19,367,83,126))){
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
            CareCue(fill>=1?"Ahh... warm and cosy":fill>0?"Keep filling the bath":"A warm soak first");
            bool down=drag==8&&p.Held;
            float y=713+(down?3:0);
            WashTray(-1);
            ui.Station(26,y,338,63,17,true);
            ui.Badge(fill>=1?"heart":"drop",128,y+29,36);
            ui.Text(fill>=1?"Warm soak":down?"Filling...":"Hold to fill",214,y+29,20,InkUI,true);
            if(fill>0)Meter(60,y+49,270,fill,LabelUI,6);
        }
        void DrawBasin(){
            bool bath=page==Page.Bath;
            if(bath)basin??=new WarmBasin(world.Deck);
            basin?.Draw(bath,RimLift,WarmWater);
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
