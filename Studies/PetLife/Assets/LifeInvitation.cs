using UnityEngine;
using static UnityEngine.Mathf;
using static AlienPet.Abyss.PetUI;

namespace AlienPet.Abyss
{
    public sealed partial class LifeGame
    {
        static readonly string[] SkillInvite={"Try Strength","Try Agility","Try Creativity","Try Endurance"};
        static readonly string[] CareInvite={"Snack together","Bath time","Catch sunlight","Play together"};
        string homeGoal;
        int goalStage=-1,goalWins=-1,goalCount=-1;
        void ToSkill(int index){
            returnToLesson=false;
            skill=index;
            Go(Page.Map);
        }
        // Keep the free choice of sport while there are still wins to earn.
        // A missing floor becomes a specific invitation only at the last gate.
        string HomeHint(int aim,out int train,out int care){
            train=care=-1;
            if(FirstSteps)return NextLabel(NextStep());
            if(d.Recovery!=0)return "Help me recover";
            if(m.Ready)return "Ready to evolve!";
            if(d.Need[aim]<60){care=aim;return aim==2&&NeedsNap?"Time for a nap?":Thoughts[aim];}
            if(d.Stage==9)return "Look how I grew!";
            var g=m.Goal;
            if(d.Level<2)return "Care for me";
            if(d.Wins<g.Fresh || m.Total<g.Total)return "Let's train!";
            for(int i=0;i<4;i++){
                if(d.Stats[i]<g.Min && (train<0||d.Stats[i]<d.Stats[train]))train=i;
            }
            if(train>=0)return SkillInvite[train];
            if(d.XP<g.XP){
                foreach(int i in Priority)if(m.CareProgress(i).EarnNow){
                    care=i;
                    return CareInvite[i];
                }
                if(m.TrainingXPLeft>0 && m.CanTrain)return "Train for +2 XP";
                return "Check care XP";
            }
            return "Let's train!";
        }
        void HomeInvitation(int aim){
            string cue=HomeHint(aim,out int train,out int care);
            float y=174+(!d.Reduced?2*Sin(time*1.5f):0);
            bool showGoal=d.Recovery==0 && d.Stage>=2 && d.Stage<9 && !m.PracticeOnly;
            if(showGoal)y+=5;
            float h=showGoal?29:23;
            Card(88,y-h,214,h*2,21);
            ui.Tri(new(184,y+h-1),new(206,y+h-1),new(195,y+h+9),Panel);
            ui.Text(cue,195,y-(showGoal?10:0),16,White,true);
            if(showGoal)StageLine(y+12);
            if(Hit(88,y-h-1,214,h*2+2)){
                if(FirstSteps){FollowStep(NextStep());return;}
                if(d.Recovery!=0)Go(Page.Rest);
                else if(m.Ready)Go(Page.Evolve);
                else if(care>=0)CareFor(care);
                else if(d.Stage==9){album=d.Stage;OpenPortrait(true);}
                else if(train>=0)ToSkill(train);
                else if(d.Level<2 || d.XP<m.Goal.XP&&d.Wins>=m.Goal.Fresh&&m.Total>=m.Goal.Total&&
                    (m.TrainingXPLeft==0 || !m.CanTrain))Go(Page.Rest);
                else Go(Page.Train);
                return;
            }
            if(FirstSteps)HomeMilestones();
        }

        void StageLine(float y){
            int wins=Min(d.Wins,m.Goal.Fresh);
            if(goalStage!=d.Stage||goalWins!=wins||goalCount!=m.Goal.Fresh){
                goalStage=d.Stage;goalWins=wins;goalCount=m.Goal.Fresh;
                homeGoal="E"+(d.Stage+1)+"    ·    "+wins+" / "+goalCount+" wins";
            }
            ui.Text(homeGoal,195,y,13,Gold,true);
        }
    }
}
