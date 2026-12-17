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
            new[]{"Aim and relaunch","Slip through gaps","Spring and dive","Bank and return","Climb the well","Follow the current","Wind and bounce","Land on mint","Catch a star","Steer in wind"},
            new[]{"Match the silhouettes","Fill the pattern","Find matching pairs","Repeat the code","Turn the pipes","Light both stars","Mix the puzzles"},
            new[]{"Tap on the beat","Swap feet","Vary your pace","Jump the gate","Duck under bars","Keep your stride","Finish the race"}
        };
        static readonly string[][] DrillIcons={
            new[]{"power","arrow","power","drop","arrow","shield","bolt"},
            new[]{"arrow","drop","ball","ball","arrow","spark","spark","arrow","star","arrow"},
            new[]{"draw","spark","ball","star","rotate","rotate","crystal"},
            new[]{"star","arrow","bolt","ball","shield","power","star"}
        };
        static readonly string[] PendingRank={"Next time   ·   Rank 2","Next time   ·   Rank 3","Next time   ·   Rank 4","Next time   ·   Rank 5","Next time   ·   New mix"};
        bool original;
        int PriorClears=>original?0:m.Clears(skill,lesson);

        void LessonCard(int i,float y,float h,bool nextUp){
            bool open=m.Unlocked(skill,i);
            int cleared=m.Clears(skill,i);
            var color=tones[skill];
            var label=open?White:Dim;
            float left=19,cy=y+h*.5f;
            if(nextUp){
                ui.Plate(left,y,352,h,18,White,Ivory);
                label=Slate;
            }else ui.Plate(left,y,352,h,18,Alpha(Alloy,open?.6f:.23f),open?Slate:Navy);
            ui.Dot(51,cy,20,open?nextUp?Slate:Alpha(color,.17f):Slate);
            ui.Icon(open?DrillIcons[skill][i]:"lock",51,cy,22,open?color:Dim);
            ui.Text(PetExercise.Title(skill,i),82,cy-10,16,label,true,TextAnchor.MiddleLeft);
            string help=Actions[skill][i];
            if(open && skill==1 && i<7 && cleared>0)help=StarTrail.Describe(cleared);
            ui.Text(help,82,cy+11,12,nextUp?Teal:open?Alloy:Dim,false,TextAnchor.MiddleLeft);
            if(open){
                int rank=m.Rank(skill,i);
                var tone=nextUp?Teal:color;
                ui.Text(cleared>4?"Mix":Ranks[rank],304,cy-7,13,tone,true);
                for(int k=0;k<5;k++)ui.Box(278+11*k,cy+8,8,4,2,k<=rank?tone:Alpha(tone,.23f));
                ui.Icon(nextUp?"play":HasRecords&&cleared>=Ranks.Length?"star":cleared>0?"check":"arrow",348,cy,16,tone);
            }else{
                int level=PetLifeModel.RequiredLevel(skill,i,d.Stage,d.Opening);
                ui.Text(level>d.Level?"Lv "+level:"Locked",349,cy,14,Dim,true,TextAnchor.MiddleRight);
            }
        }

        void Map(){
            visible=false;ui.Shade(.75f);if(Top(skills[skill],Page.Train))return;
            int count=Actions[skill].Length;
            int pick=TrackFor(skill).Next;
            if(m.PracticeOnly && m.CanTrain)Caption("Free practice   ·   Choose any lesson",98,Mint);
            else if(m.CanTrain){
                ui.Icon("play",35,98,16,tones[skill]);
                ui.Text("Up next",54,98,14,White,true,TextAnchor.MiddleLeft);
                ui.Icon("bolt",198,98,15,Lilac);
                ui.Text("12",218,98,14,White,true);
                ui.Icon("apple",264,98,15,Peach);
                ui.Text("4",282,98,14,White,true);
                ui.Icon("bubble",325,98,15,Mint);
                ui.Text("3",344,98,14,White,true);
            }else Caption(GateText(),98,Gold);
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
        void ChooseLesson(int sport,int index){
            if(!m.Unlocked(sport,index)){
                int lv=PetLifeModel.RequiredLevel(sport,index,d.Stage,d.Opening);
                int missing=m.MissingLesson(sport,index);
                Say(lv>d.Level?"Opens at level "+lv:missing<0?"Locked":"First clear "+PetExercise.Title(sport,missing),"creature_hm",false);
                return;
            }
            skill=sport;lesson=index;
            returnToLesson=!m.CanTrain;
            if(!returnToLesson)OpenLesson();
            else if(d.Recovery!=0)Go(Page.Rest);
            else CareFor(d.Need[0]<25?0:d.Need[2]<12?2:Thought());
        }

        void SetupExercise(){
            exercise=new PetExercise(skill,lesson,PriorClears){
                Feedback=Feedback,Reduced=d.Reduced,PetStage=d.Stage
            };
            Go(Page.Exercise);
        }
        void RestartPractice(){
            if(d.Run!=null&&!m.UseOriginal())return;
            original=true;
            finishAt=0;
            if(campaign){
                if(campaign.Owner.Paused)campaign.Owner.TogglePause();
                campaign.ResetLevel();glass?.ResetFollow();
                trail=null;
                Go(Page.Slime);
            }else SetupExercise();
        }

        // The records shortcut can skip the map. Quote the price until the
        // first move, then leave only the rank on free retries and resumes.
        string pricedRank,pricedTitle;
        void TrainingTitle(){
            int clears=PriorClears;
            var color=tones[skill];
            Card(70,20,250,55);
            ui.Text(PetExercise.Title(skill,lesson),195,38,17,White,true);
            int rank=Min(4,clears);
            string line=original?"Original":clears>4?"Rank 5   ·   Mix":Ranks[rank];
            if(!m.PracticeOnly && d.Run==null){
                if(pricedRank!=line){
                    pricedRank=line;
                    pricedTitle=line+"   ·   −12 energy   −4 food";
                }
                line=pricedTitle;
            }
            ui.Text(line,195,59,12,color,true);
        }
    }
}
