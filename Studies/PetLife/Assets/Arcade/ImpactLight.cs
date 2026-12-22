using UnityEngine;
using static UnityEngine.Mathf;
using static AlienPet.Abyss.PetUI;

namespace AlienPet.Abyss
{
    public sealed partial class LifeGame
    {
        void BonusCharge(float a,Color ink){
            float tip=71+248*a;
            ui.Glow(tip,730,16+10*a,Alpha(ink,.72f));
            PracticeLight.Glint(ui,tip,730,8,White);
            for(int i=0;i<8;i++){
                float f=Repeat(1.85f*a+i*.125f,1),t=PI*f;
                float x=195+((i&1)==0?1:-1)*Lerp(158,82,f);
                float y=Lerp(404,py-76,f)-Sin(t)*(52+(i%3)*27);
                float r=Sin(t)*Min(1,a*5);
                ui.Glow(x,y,16,Alpha(ink,r*.7f));
                PracticeLight.Glint(ui,x,y,7*r,White);
            }
        }

        // A staggered shimmer on the actual rewards in the receipt.
        void PrizeBadge(string id,float x,float size,float delay,Color color){
            float f=Clamp01((clock-delay)/.52f);
            if(d.Reduced||f<=0||f>=1){ui.Badge(id,x,566,size);return;}
            float pulse=Sin(PI*f);
            ui.Glow(x,566,33,Alpha(color,.60f*pulse));
            ui.Badge(id,x,566,size+6*pulse);
            PracticeLight.Glint(ui,x-11,560-12*f,9*pulse,White);
        }
    }

    internal abstract partial class PetArcade
    {
        // Kept with this particular attempt so retry/leave clears all effects.
        // Use only the latest impulse during a cascade, never a queue of FX.
        Vector2 awardOrigin;
        Color awardTint;
        float awardAge=1;
        bool exceptional;
        protected void EarnAt(Vector2 origin,Color color,bool perfect=false){
            if(Reduced)return;
            awardOrigin=origin;awardTint=color;exceptional=perfect;awardAge=0;
        }

        public void DrawAward(PetUI ui,float dt){
            if(Reduced||awardAge>=.6f)return;
            awardAge+=dt;
            PracticeLight.Flare(ui,awardOrigin.x,awardOrigin.y,awardAge/.49f,awardTint,exceptional);
            PracticeLight.Transfer(ui,awardOrigin,new Vector2(273,103),(awardAge-.08f)/.52f,Gold);
        }
#if UNITY_STANDALONE
        internal bool ImpactVisible=>awardAge>=.13f && awardAge<.18f && !Reduced;
#endif
    }
}
