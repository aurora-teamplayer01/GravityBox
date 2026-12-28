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
            if(d.Stage>=1 && !m.PracticeOnly){TrainingGames(index);return;}
            skill=index;Go(Page.Map);
        }
        // Keep the free choice of sport while there are still wins to earn.
        // A missing floor becomes a specific invitation only at the last gate.
        string HomeHint(int aim,out int train,out int care){
            train=care=-1;
            if(FirstSteps)return NextLabel(NextStep());
            if(d.Recovery!=0)return "Help me recover";
            if(m.Ready)return "Ready to evolve!";
            if(d.Need[aim]<60){care=aim;return aim==2&&NeedsNap?"Time for a nap?":Thoughts[aim];}
            if(d.Stage==PetLifeModel.MaxStage)return "Look how I grew!";
            var g=m.Goal;
            if(d.Level<2)return "Care for me";
            if((m.NeedsCampaign||d.XP<g.XP)&&m.Unlocked(1,m.NextCampaign))return "Play Campaign";
            if(d.Wins<g.Fresh || m.Total<g.Total)return "Let's train!";
            for(int i=0;i<4;i++){
                if(d.Stats[i]<g.Min && (train<0||d.Stats[i]<d.Stats[train]))train=i;
            }
            if(train>=0)return SkillInvite[train];
            if(d.XP<g.XP || m.NeedsCampaign)return m.GrowthRoom>=0?"Play Campaign":"Let's train!";
            if(d.PetDay<m.NextMoltDay && d.Drops>=g.Drops && d.Crystals>=g.Crystals){
                care=needs.Length;
                return "Sleep to grow";
            }
            return "Let's train!";
        }
        void HomeInvitation(int aim){
            string cue=HomeHint(aim,out int train,out int care);
            var route=FirstSteps?NextStep():Page.Home;
            int need=FirstSteps?route switch{Page.Kitchen=>0,Page.Bath=>1,Page.Sleep or Page.Sun=>2,Page.Toys=>3,_=>-1}:care;
            bool sleepy=need==needs.Length||need==2&&(route==Page.Sleep||NeedsNap);
            // Keep touch and speech above the antennae. The small badge
            // follows the suggested action even on a recovery day.
            bool hint=need>=0&&d.Recovery==0;
            bool goal=!hint&&d.Recovery==0&&(GrowAtE1||d.Stage>=2)&&d.Stage<PetLifeModel.MaxStage;
            string token=hint?(sleepy?"rest":need==2?"sun":ShelfArt[need]):
                d.Recovery!=0?"heart":m.Ready||route==Page.Evolve?"evolve":
                d.Stage==PetLifeModel.MaxStage||route==Page.Map||cue=="Play Campaign"?"star":"train";
            if(hint&&need==0&&d.Need[0]<60)cue="I'm hungry!";
            float y=d.Stage>=3?210:225;
            float w=goal||cue.Length>17?238:cue.Length>12?220:186;
            float left=195-w*.5f;
            ui.Station(left,y-27,w,54,26);
            ui.Badge(token,left+27,y,34);
            ui.Text(cue,215,y-(goal?10:0),cue.Length>17?15:18,LabelUI,true);
            if(goal)StageLine(y+11);
            if(d.Stage<3){
                ui.Dot(176,y+37,6,DeckUI);
                ui.Dot(169,y+50,3.5f,DeckUI);
            }
            if(Hit(left,y-27,w,54)){
                if(FirstSteps){FollowStep(NextStep());return;}
                if(d.Recovery!=0)Go(Page.Rest);
                else if(m.Ready)Go(Page.Evolve);
                else if(care==needs.Length)Go(Page.Sleep);
                else if(care>=0)CareFor(care);
                else if(d.Stage==PetLifeModel.MaxStage){album=d.Stage;OpenPortrait(true);}
                else if(train>=0)ToSkill(train);
                else if((m.NeedsCampaign||d.XP<m.Goal.XP)&&m.Unlocked(1,m.NextCampaign))CampaignMap();
                else if(cue=="Play Campaign" && m.GrowthRoom>=0)CampaignAction(m.GrowthRoom);
                else if(d.Level<2)Go(Page.Rest);
                else Go(Page.Train);
                return;
            }
        }

        void StageLine(float y){
            if(d.Paced){
                GrowthLabels();
                ui.Text(growthLabel,215,y,growthLabel.Length>21?12:14,SignalUI,true);
                return;
            }
            int wins=Min(d.Wins,m.Goal.Fresh);
            if(goalStage!=d.Stage||goalWins!=wins||goalCount!=m.Goal.Fresh){
                goalStage=d.Stage;goalWins=wins;goalCount=m.Goal.Fresh;
                homeGoal="E"+(d.Stage+1)+"    ·    "+wins+" / "+goalCount+" units";
            }
            ui.Text(homeGoal,215,y,14,SignalUI,true);
        }
    }
}
