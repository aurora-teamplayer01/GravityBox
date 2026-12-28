using UnityEngine;
using static AlienPet.Abyss.PetUI;
using static UnityEngine.Mathf;

namespace AlienPet.Abyss
{
    public sealed partial class LifeGame
    {
        // Keep the names of the skill, the pet's care level and the current
        // lesson rank distinct. Each lesson progresses independently.
        static readonly string[] Ranks={"Rank 1","Rank 2","Rank 3","Rank 4","Rank 5"};
        static readonly string[][] Actions={
            new[]{"Push the core","Reverse the push","Lift and push","Pull the rope","Push up slopes","Brake at the dock","Chain the moves"},
            new[]{"Aim and relaunch","Slip through gaps","Spring and dive","Bank and return","Climb the well","Follow the current","Wind and bounce","Climb both sides","Open the cargo door","Power the lab",
                "Silk and glass","Updraft","Two undersides","Spring alley","Cracked glass",
                "Submerged duct","Twin currents","Twin shutters","Pinball well","Storm chamber",
                "Twin slits","Pinball chute","Pull and push","Rising spiral","Opposing belts",
                "Underwater gate","Shifting poles","Pinball tower","Twin vortices","The final surge",
                "Springboard","Spinning drum","Accelerator","Gel pocket","Twin springs",
                "Tidal jets","Reversing rail","Spiral tower","Ice and gel","Final chamber",
                "Rotating gate","Crossing lanes","Spin and release","Moving gap","Twin cycles",
                "Underwater timing","Shifting balance","Speed and timing","Cross currents","Last cycle"},
            new[]{"Match the silhouettes","Fill the pattern","Find matching pairs","Repeat the code","Turn the pipes","Light both stars","Mix the puzzles"},
            new[]{"Tap on the beat","Swap feet","Vary your pace","Jump the gate","Duck under bars","Keep your stride","Finish the race"}
        };
        static readonly string[] PendingRank={"Next time   ·   Rank 2","Next time   ·   Rank 3","Next time   ·   Rank 4","Next time   ·   Rank 5","Next time   ·   New mix"};
        bool original;
        int PriorClears=>original?0:m.Clears(skill,lesson);

        void LessonCard(int i,float y,float h,bool nextUp){
            bool open=m.Unlocked(skill,i);
            int cleared=m.Clears(skill,i);
            var label=open?LabelUI:SubUI;
            float left=19,cy=y+h*.5f;
            if(nextUp)ui.Plate(left,y,352,h,17,SignalUI,DeckUI);
            else if(open)ui.Station(left,y,352,h);
            else Card(left,y,352,h,18);
            // Agility has its own selection screen. These three rows of art
            // correspond to Power gym, Puzzle lab and Race track.
            int pack=skill==0?0:skill-1;
            ui.LessonArt(pack*7+i,28,cy-26,52,open);
            if(!open){
                ui.Dot(75,cy+20,10,BaseUI);
                ui.Icon("lock",75,cy+20,13,White);
            }
            ui.Text(PetExercise.Title(skill,i),91,cy-10,16,label,true,TextAnchor.MiddleLeft);
            string help=Actions[skill][i];
            if(open && skill==1 && cleared>0)help=StarTrail.Describe(cleared);
            ui.Text(help,91,cy+12,14,open?SubUI:Dim,false,TextAnchor.MiddleLeft);
            if(open){
                int rank=m.Rank(skill,i);
                var tone=SignalUI;
                ui.Text(cleared>4?"Mix":Ranks[rank],304,cy-7,13,tone,true);
                for(int k=0;k<5;k++)ui.Box(278+11*k,cy+8,8,4,2,k<=rank?tone:Alpha(tone,.23f));
                ui.Icon(nextUp?"play":HasRecords&&cleared>=Ranks.Length?"star":cleared>0?"check":"arrow",348,cy,16,tone);
            }else{
                int level=PetLifeModel.RequiredLevel(skill,i,d.Stage,d.Opening);
                ui.Text(level>d.Level?"Lv "+level:"Locked",349,cy,14,Dim,true,TextAnchor.MiddleRight);
            }
        }

        void Map(){
            visible=false;ui.Shade(.24f);
            if(Top(skills[skill],Page.Train))return;
            int count=Actions[skill].Length;
            int pick=TrackFor(skill).Next;
            if(m.PracticeOnly || !m.CanTrain){
                ui.Station(19,79,352,42);
                if(m.PracticeOnly && m.CanTrain)Caption("Free practice   ·   Choose any lesson",99,SignalUI);
                else Caption(GateText(),99,Gold);
            }else RunCosts(79);
            float h=count==10?61:86;
            for(int i=0;i<count;i++){
                float y=134+i*(h+(count==10?7:11));
                LessonCard(i,y,h,i==pick&&m.CanTrain);
                if(!Hit(19,y,352,h))continue;
                ChooseLesson(skill,i);
                return;
            }
        }

        // The map and record shortcuts share the same gates. Only the first
        // gameplay action can create a run and pay the energy cost.
        void ChooseLesson(int sport,int index,bool game=false){
            if(game && !(sport==1 && agilityGame>=0?m.AgilityUnlocked(agilityGame,index):m.ArcadeUnlocked(sport,index))){
                int stage=sport==1 && agilityGame>=0?m.AgilityStage(agilityGame,index):index+1;
                Say(d.Stage<stage?"Evolve to E"+stage:"Clear the previous challenge first","creature_hm",false);
                return;
            }
            if(!game&&!m.Unlocked(sport,index)){
                int lv=PetLifeModel.RequiredLevel(sport,index,d.Stage,d.Opening);
                int missing=m.MissingLesson(sport,index);
                Say(lv>d.Level?"Opens at level "+lv:missing<0?"Locked":"First clear "+PetExercise.Title(sport,missing),"creature_hm",false);
                return;
            }
            if(!game||sport!=1)agilityGame=-1;
            skill=sport;lesson=index;resumeGame=game;
            returnToLesson=!(sport==1&&!game?m.CanCampaign:m.CanTrain);
            if(!returnToLesson){if(game)OpenGame();else OpenLesson();}
            else if(d.Recovery!=0)Go(Page.Rest);
            else CareFor(d.Need[0]<25?0:d.Need[2]<PetLifeModel.TrainingCost?2:Thought());
        }

        void SetupExercise(){
            exercise=new PetExercise(skill,lesson,PriorClears){
                Feedback=Feedback,Sfx=TrainingSound,Reduced=d.Reduced,PetStage=d.Stage
            };
            Go(Page.Exercise);
        }
        void RestartPractice(){
            if(d.Run!=null&&!m.UseOriginal())return;
            original=true;
            finishAt=0;
            if(campaign){
                if(campaign.Owner.Paused)campaign.Owner.TogglePause();
                RetryRoom();
                Go(Page.Slime);
            }else {MetricRetry("original");SetupExercise();}
        }

        // The records shortcut can skip the map. Quote the price until the
        // first move, then leave only the rank on free retries and resumes.
        string pricedRank,pricedTitle;
        void TrainingTitle(){
            int clears=PriorClears;
            ui.Station(70,20,250,55);
            ui.Text(PetExercise.Title(skill,lesson),195,38,17,LabelUI,true);
            int rank=Min(4,clears);
            string line=original?"Original":clears>4?"Rank 5   ·   Mix":Ranks[rank];
            if(!m.PracticeOnly && d.Run==null){
                if(pricedRank!=line){
                    pricedRank=line;
                    pricedTitle=line+"   ·   −"+PetLifeModel.TrainingCost+" energy   −4 food";
                }
                line=pricedTitle;
            }
            ui.Text(line,195,59,13,SignalUI,true);
        }
    }
}
