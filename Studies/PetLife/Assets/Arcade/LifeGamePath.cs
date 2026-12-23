using UnityEngine;
using static AlienPet.Abyss.PetUI;

namespace AlienPet.Abyss
{
    public sealed partial class LifeGame
    {
        bool resumeGame,gameWon,gameRecord;
        string gamePoints,gameResult;
        static readonly string[,] GameGoals={
            {"Crack the ice","Chain a shockwave","Spring & boost","Break the armor"},
            {"Leap for candy","Light the drum","Lead a moving target","Charge both drums"},
            {"Link the stars","Bend around spikes","Power the lock","Two locks, one path"},
            {"Catch bubbles","Hold to squeeze","Ride the current","Squeeze & inflate"}
        };
        static readonly string[,] GameTasks={
            {"3 stacks","5 stacks","6 stacks","9 stacks"},
            {"2 sweets","4 sweets","6 sweets","8 sweets"},
            {"2 bridges","3 bridges","4 bridges","5 bridges"},
            {"4 bubbles","7 bubbles","11 bubbles","16 bubbles"}
        };
        static readonly string[] GameRanks={"1","2","3","4"};
        static readonly string[] GameStages={"E1","E2","E3","E4"};
        readonly string[] gameHints=new string[PetLifeModel.ArcadeTiers];
        string gameReward,skillTotal;
#if UNITY_STANDALONE_OSX
        // Practice the E1 choice without writing to either household slot.
        // Generate the real opening rewards rather than copying a save.
        static PetLifeModel MiniPreview(){
            var sample=new PetLifeModel();
            sample.Data.Age=4;
            sample.StartGlassStory();
            for(int i=0;i<3;i++)sample.CompleteGlassRoom(i);
            sample.NoticeHunger();
            sample.Feed(0);
            for(int step=0;step<3;step++)
                for(int zone=0;zone<(step==2?2:3);zone++)sample.Wash(step,zone);
            sample.Play(0);
            if(!sample.Evolve())throw new System.InvalidOperationException("E1 preview requires the first evolution");
            return sample;
        }
#endif

        // Just the four illustrations, inset past the old borders and above
        // the lettering. Titles, shadow, progress, price and locks are live.
        void GameArt(int sport,float x,float y,float w,float h,float r){
            bool left=(sport&1)==0,upper=sport<2;
            float sourceHeight=upper?216:224;
            float crop=Mathf.Min(sourceHeight,234*h/w);
            float width=crop*w/h;
            ui.Art((left?526:777)+(234-width)*.5f,(upper?235:533)+(sourceHeight-crop)*.5f,width,crop,x,y,w,h,r);
        }

        void PracticeTile(int sport,float x,float y,float w,float h){
            ui.Station(x,y,w,h);
            GameArt(sport,x+7,y+7,w-14,h-73,13);
            string title=ArcadeNames[sport];
            string detail=arcadeBest[sport]>0?"Best  "+arcadeBest[sport]:skills[sport];
            ui.Text(title,x+14,y+h-43,18,LabelUI,true,TextAnchor.MiddleLeft);
            ui.Text(detail,x+14,y+h-19,15,SubUI,true,TextAnchor.MiddleLeft);
            ui.Icon("arrow",x+w-21,y+h-31,20,SignalUI);
        }

        void PrepareGamePath(){
            skillTotal=skills[skill]+"  "+d.Stats[skill];
            gameReward=m.MiniLab?"Practice scores last for this session":"+"+(4*m.TrainingUnits)+" "+skills[skill]+"    ·    +"+m.TrainingUnits+" bonus";
            for(int i=0;i<PetLifeModel.ArcadeTiers;i++){
                string goal=Reflex?ReflexTargets[i]:GameTasks[skill,i];
                gameHints[i]=!GameUnlocked(i)?d.Stage<GameStage(i)?"Evolve to E"+GameStage(i):"Win the previous challenge":
                    GameClears(i)>0?goal+"    ·    Best "+GameBest(i):goal;
            }
        }
        void GamePath(){
            visible=false;
            if(Top(GameName,Page.Train))return;
            var ink=ArcadeTones[skill];
            ui.Station(18,98,354,112);
            if(Reflex)ui.TrainingArt(agilityGame,23,103,111,100,20);
            else GameArt(skill,23,103,111,100,20);
            string tip=Reflex?AgilityArcades.Tips[agilityGame]:ArcadeText[skill];
            ui.Text(tip,250,133,Mathf.Min(19,366f/Mathf.Max(1,tip.Length)),LabelUI,true);
            ui.Icon(marks[skill],179,173,24,SignalUI);
            ui.Text(skillTotal,260,173,16,SignalUI,true);
            for(int i=0;i<PetLifeModel.ArcadeTiers;i++){
                float cy=282+i*113;
                bool open=GameUnlocked(i),won=GameClears(i)>0;
                Color tone=won?HoneyUI:open?ink:Dim;
                if(open)ui.Station(18,cy-48,354,96);
                else ui.Plate(18,cy-48,354,96,17,EdgeUI,BaseUI);
                ui.Dot(61,cy,24,open?BaseUI:Alpha(tone,.13f));
                ui.Text(Reflex?GameRanks[i]:GameStages[i],61,cy,15,tone,true);
                ui.Text(GameGoal(i),99,cy-13,17,open?LabelUI:SubUI,true,TextAnchor.MiddleLeft);
                ui.Text(gameHints[i],99,cy+14,14,open?SignalUI:SubUI,true,TextAnchor.MiddleLeft);
                if(open)ui.Dot(337,cy,20,tone);
                ui.Icon(won?"check":open?"play":"lock",337,cy,21,open?InkUI:tone);
                if(Hit(18,cy-48,354,96)){ChooseLesson(skill,i,true);return;}
            }
            Card(18,710,354,89);
            Caption(GateText(),739,m.CanTrain?White:Gold);
            Caption(gameReward,770,ink);
        }

        // Rebuild from the saved clear count on retry or cold launch. A
        // different layout is earned only when the player claims a win.
        void OpenGame(){
            finishAt=0;
            original=false;
            Go(Page.Arcade);
            OpenArcade(skill,GameClears(lesson)%32,lesson);
        }
        bool StartArcadeRun(){
            bool first=d.Run==null;
            if(m.BeginArcade(arcadeIndex,arcadeTier,Reflex?agilityGame:-1)){if(first)ads?.Action();return true;}
            Go(Page.GamePath);
            Say(GateText(),"creature_hm",false);
            return false;
        }
        void SaveGameReceipt(int points){
            gamePoints=(gameRecord?"New best!    ":"Score    ")+points;
            int nextTier=lesson+1;
            gameResult=nextTier==PetLifeModel.ArcadeTiers?"All four challenges complete!":
                GameUnlocked(nextTier)?"Next   ·   "+GameGoal(nextTier):
                "Next challenge at E"+GameStage(nextTier);
        }
    }
}
