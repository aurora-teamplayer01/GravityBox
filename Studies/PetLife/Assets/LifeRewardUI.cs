using UnityEngine;
using static AlienPet.Abyss.PetUI;
using static UnityEngine.Mathf;

namespace AlienPet.Abyss
{
    public sealed partial class LifeGame
    {
        bool VideoButton(string label,float x,float y,float w,float h){
            ui.Enamel(x,y,w,h,16,HoneyUI);
            ui.Dot(x+28,y+h/2,14,InkUI);
            ui.Icon("play",x+29,y+h/2,15,Gold);
            ui.Text(label,x+w*.5f+14,y+h*.5f,Min(17,(w-61)/(.56f*label.Length)),InkUI,true);
            return Hit(x,y,w,h);
        }

        bool DailyGiftButton(){
            if(!Offers || tilt!=0 || orbitDrag || ResumeVisible ||
               !(m.CanClaimGift || CanOfferReward(RewardSlot.Gift)))return false;
            ui.Station(16,194,52,61,16);
            float y=218+(d.Reduced?0:1.6f*Sin(time*3));
            ui.Box(29,y-6,26,17,4,Gold);
            ui.Box(27,y-9,30,6,2,HoneyUI);
            ui.Box(39,y-10,6,21,2,C(0xe46445));
            for(int i=-1;i<=1;i+=2)ui.Arc(42+5*i,y-13,4,2.7f,0,2*PI,HoneyUI);
            ui.Icon("spark",58,y-12,11,White);
            ui.Text("Gift",42,242,12,White,true);
            if(!Hit(16,194,52,61))return false;
            OpenAdPanel(AdPanel.Gift);
            return true;
        }

        void DailyGiftPanel(){
            Card(16,147,358,554);
            bool free=m.CanClaimGift,bonus=CanOfferReward(RewardSlot.Gift);
            int gift=PetLifeModel.DailyDrops;
            ui.Glow(195,251,91,Alpha(AquaUI,.42f));
            ui.Badge("drop",195,251,98);
            Stars(195,251,d.Reduced?1:Clamp01(adClock/1.25f),Gold);
            ui.Text("Daily gift",195,349,29,White,true);
            ui.Text("+"+(free || !d.GiftDoubled?gift:2*gift)+" Drops",195,400,25,HoneyUI,true);
            Caption(free?"Yours for free":bonus?"Claimed! Add 10 more with a video":"Collected   ·   See you tomorrow",452,Mint);
            if(free){
                if(Button("Collect 10 Drops",41,515,308,60,Mint) && m.ClaimGift()){
                    MetricDrops("daily_gift",gift);
                    Sound("mbox_7",.42f);
                    OpenAdPanel(AdPanel.Gift);
                    return;
                }
            }else if(bonus && VideoButton("Video ad   ·   +10 Drops",41,515,308,60)){
                StartReward(RewardSlot.Gift);return;
            }
            if(Button(free?"Later":"Done",41,592,308,55)||back)CloseAdPanel();
        }
    }
}
