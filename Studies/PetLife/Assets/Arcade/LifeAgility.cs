using UnityEngine;
using static UnityEngine.Mathf;
using static AlienPet.Abyss.PetUI;

namespace AlienPet.Abyss
{
    public sealed partial class LifeGame
    {
        int agilityGame=-1;
        bool Reflex=>skill==1 && agilityGame>=0;
        static readonly string[,] ReflexTasks={
            {"Duck and spring","Wait for two puffs","Leap between gusts","Beat the third gust"},
            {"Catch a snack","Switch sides","Catch the bounce","Match the order"},
            {"Follow the arrows","Swap hands","Skip a beat","Add the low drum"},
            {"Bounce the ball","Read the bank shot","High and low","Ring the bell"},
            {"Strike a pose","Photo burst","Match the camera","Follow the swing"}
        };
        static readonly string[] ReflexTargets={"3 hits","5 hits","7 hits","9 hits"};
        static readonly Color[] ReflexTints={AquaUI,HoneyUI,GrapeUI,C(0xffac80),C(0x97e9bc)};
        string GameName=>Reflex?AgilityArcades.Names[agilityGame]:ArcadeNames[skill];
        string GameGoal(int i)=>Reflex?ReflexTasks[agilityGame,i]:GameGoals[skill,i];
        int GameStage(int i)=>Reflex?m.AgilityStage(agilityGame,i):i+1;
        bool GameUnlocked(int i)=>Reflex?m.AgilityUnlocked(agilityGame,i):m.ArcadeUnlocked(skill,i);
        int GameClears(int i)=>Reflex?m.AgilityClears(agilityGame,i):m.ArcadeClears(skill,i);
        int GameBest(int i)=>Reflex?m.AgilityBest(agilityGame,i):m.ArcadeBest(skill,i);

        void TrainingGames(int sport){
            skill=sport;agilityGame=-1;returnToLesson=false;
            Go(sport==1?Page.Agility:Page.GamePath);
        }
        void AgilityMenu(){
            visible=false;
            if(Top("Agility",Page.Train))return;
            TrainingNote("Quick games    ·    Pick a favourite",96,Mint,316);
            for(int i=0;i<5;i++){
                bool open=m.AgilityUnlocked(i,0);
                float y=172+i*105;
                if(open)ui.Station(17,y-44,356,89);
                else ui.Plate(17,y-44,356,89,17,EdgeUI,BaseUI);
                ui.TrainingArt(i,23,y-37,80,74,13);
                ui.Text(AgilityArcades.Names[i],113,y-16,19,open?LabelUI:SubUI,true,TextAnchor.MiddleLeft);
                string hint=open?AgilityArcades.Tips[i]:"Unlock at E"+m.AgilityStage(i,0);
                ui.Text(hint,113,y+8,Min(14,350f/Max(1,hint.Length)),open?SubUI:Dim,false,TextAnchor.MiddleLeft);
                for(int t=0;t<4;t++)
                    ui.Box(113+t*28,y+24,24,5,2.5f,m.AgilityClears(i,t)>0?SignalUI:EdgeUI);
                ui.Dot(338,y,18,open?BaseUI:Slate);
                ui.Icon(open?"play":"lock",338,y,19,open?ReflexTints[i]:Dim);
                if(!Hit(17,y-44,356,89))continue;
                if(!open){Say("Reach E"+m.AgilityStage(i,0)+" to play","creature_hm",false);return;}
                agilityGame=i;Go(Page.GamePath);return;
            }
            if(Button("Candy Vault",39,670,312,58,IvoryUI)){
                agilityGame=-1;Go(Page.GamePath);return;
            }
            if(Button("All mini games",72,749,246,56,HoneyUI))Go(Page.Train);
        }
    }
}
