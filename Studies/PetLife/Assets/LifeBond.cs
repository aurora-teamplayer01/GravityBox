using UnityEngine;
using static UnityEngine.Mathf;
using static AlienPet.Abyss.PetUI;

namespace AlienPet.Abyss
{
    public sealed partial class LifeGame
    {
        static readonly int[] Priority={0,2,3,1};
        static readonly string[] Thoughts={"A little snack?","Where are the bubbles?","Time for sunshine?","Catch with me?"};
        static readonly string[] Answers={"A snack","A bath","Sunlight","A game"};
        int Thought(){
            foreach(int i in Priority)if(d.Need[i]<60)return i;
            return Lowest();
        }
        int guess,wrong;
        void Understand(){
            if(Top("Read my mind"))return;
            Caption("What would I like right now?",96);
            // Echoing the wrong answer is deliberately harmless.
            float f=Repeat(clock*.61f,1);
            float x=251+(d.Reduced?0:20*Sin(f*PI)),y=248-(d.Reduced?0:48*f);
            ui.Glow(x,y,52,Alpha(tones[guess],.38f));
            ui.Icon(symbols[guess],x,y,wrong>0?48:31,tones[guess]);
            if(!d.Reduced)switch(guess){
                case 0:stretch=1-.09f*Abs(Sin(clock*5));break;
                case 1:turn=Sin(clock*6)*6;break;
                case 2:stretch=.88f;turn=-9;break;
                default:py-=Abs(Sin(clock*3))*22;break;
            }
            for(int i=0;i<4;i++){
                float left=19+(i%2)*181,top=569+i/2*94;
                Card(left,top,171,80);ui.Icon(symbols[i],left+32,top+40,27,tones[i]);
                ui.Text(i==2&&NeedsNap?"A nap":Answers[i],left+102,top+40,16,White,true);
                if(!Hit(left,top,171,80))continue;
                if(i==guess){CareFor(i);Say("You know me!","creature_hi");return;}
                wrong++;Say("One more clue!","creature_hm",false);
            }
            if(Button("Maybe later",68,767,254,49))Go(Page.Home);
        }
    }
}
