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
            new[]{"Push the core","Swap sides","Choose a side","Read the lights","Balance the load","Shape and push","Push and carry"},
            new[]{"Aim and release","Squeeze through","Bounce on green","Bank into a gap","Climb the well","Ride the wind","Wind and bounce","Land on mint","Catch a star","Chain the jumps"},
            new[]{"Trace the shape","Bend the ink","Find the mirror","Change shape","Build a bridge","Print and jump","Link the shapes"},
            new[]{"Carry a star","Hold the pulse","Change rhythm","Carry two stars","Swing across","Carry and push","Chain the pulses"}
        };
        static readonly string[][] DrillIcons={
            new[]{"power","power","power","bolt","shield","draw","power"},
            new[]{"arrow","drop","ball","ball","arrow","spark","spark","arrow","star","arrow"},
            new[]{"draw","draw","rotate","draw","crystal","arrow","draw"},
            new[]{"star","shield","bolt","star","ball","power","shield"}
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
                ui.Icon(nextUp?"play":cleared>0?"check":"arrow",348,cy,16,tone);
            }else{
                int level=PetLifeModel.RequiredLevel(skill,i,d.Stage,d.Opening);
                ui.Text(level>d.Level?"Lv "+level:"Locked",349,cy,14,Dim,true,TextAnchor.MiddleRight);
            }
        }

        void Map(){
            visible=false;ui.Shade(.75f);if(Top(skills[skill],Page.Train))return;
            int count=skill==1?10:7;
            int pick=-1,least=int.MaxValue;
            for(int i=0;i<count;i++){
                if(!m.Unlocked(skill,i))continue;
                int cleared=m.Clears(skill,i);
                if(cleared<least){least=cleared;pick=i;}
            }
            if(m.CanTrain){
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
                if(!m.Unlocked(skill,i)){
                    int lv=PetLifeModel.RequiredLevel(skill,i,d.Stage,d.Opening);
                    int missing=m.MissingLesson(skill,i);
                    Say(lv>d.Level?"Opens at level "+lv:missing<0?"Locked":"First clear "+PetExercise.Title(skill,missing),"creature_hm",false);
                }else if(!m.CanTrain){
                    lesson=i;returnToLesson=true;
                    if(d.Recovery!=0)Go(Page.Rest);else CareFor(d.Need[0]<25?0:d.Need[2]<12?2:Thought());
                }else{lesson=i;OpenLesson();}
                return;
            }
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
                campaign.ResetLevel();
                trail=null;
                Go(Page.Slime);
            }else SetupExercise();
        }

        void TrainingTitle(){
            int clears=PriorClears;
            var color=tones[skill];
            Card(70,20,250,55);
            ui.Text(PetExercise.Title(skill,lesson),195,38,17,White,true);
            int rank=Min(4,clears);
            string line=original?"Original":clears>4?"Rank 5   ·   Mix":Ranks[rank];
            if(FirstSteps && d.Run==null)line+="   ·   −12 energy   −4 food";
            ui.Text(line,195,59,12,color,true);
        }
    }
}
