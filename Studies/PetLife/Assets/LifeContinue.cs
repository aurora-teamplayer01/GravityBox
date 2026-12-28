using UnityEngine;
using static AlienPet.Abyss.PetUI;

namespace AlienPet.Abyss
{
    public sealed partial class LifeGame
    {
        // Never reserve energy here. ChooseLesson decides eligibility and the
        // first real gesture is still responsible for starting a paid attempt.
        void TrainingContinue(){
            bool sun=FirstSteps && !GrowAtE1 && m.Ready && m.CanSun && d.Need[2]<=75;
            if(FirstSteps && (m.Ready||Starter()>=0||d.Stage==1 && d.Wins>=m.Goal.Fresh && NextStep()!=Page.Train)){
                Page step=sun?Page.Sun:NextStep();
                if(Button(NextLabel(step),37,687,316,60,AquaUI)){LeaveReceipt(()=>FollowStep(step));return;}
                if(sun){
                    if(Button("Evolve to E2",37,757,316,53))LeaveReceipt(()=>Go(Page.Evolve));
                    return;
                }
            }else{
                int next=lesson+1,variant=agilityGame;
                bool sameGame=gameWon;
                bool ready=sameGame ? next<PetLifeModel.ArcadeTiers && GameUnlocked(next):m.Unlocked(skill,next);
                string label=ready?(sameGame?GameGoal(next):PetExercise.Title(skill,next)):"";
                if(!ready && sameGame && skill==1){
                    // Candy Vault and the five reflex games are independent.
                    // Do not send the player to a locked tier or skip a prerequisite.
                    for(int offset=1;offset<=PetLifeModel.AgilityGames && !ready;offset++){
                        int other=(agilityGame+1+offset)%(PetLifeModel.AgilityGames+1)-1;
                        for(int tier=0;tier<PetLifeModel.ArcadeTiers;tier++){
                            if(other<0?(!m.ArcadeUnlocked(1,tier)||m.ArcadeClears(1,tier)>0)
                                :(!m.AgilityUnlocked(other,tier)||m.AgilityClears(other,tier)>0))continue;
                            next=tier;variant=other;
                            label=other<0?ArcadeNames[1]:AgilityArcades.Names[other];
                            ready=true;break;
                        }
                    }
                }
                if(!ready){
                    // A different unlocked exercise in the same discipline
                    // takes priority over repeating a game to farm points.
                    if(sameGame && skill!=1){
                        for(int i=0;i<7;i++)if(m.Unlocked(skill,i)&&!m.Cleared(skill,i)){
                            sameGame=false;next=i;ready=true;label=PetExercise.Title(skill,i);break;
                        }
                    }else if(!sameGame && m.ArcadeUnlocked(skill,0)){
                        next=0;sameGame=true;variant=-1;label=ArcadeNames[skill];ready=true;
                    }
                }
                if(!ready){next=lesson;label="Play again";}
                if(Button(!m.CanTrain?RecoveryLabel():ready?"Next   ·   "+label:label,37,687,316,60,AquaUI)){
                    LeaveReceipt(()=>{agilityGame=variant;ChooseLesson(skill,next,sameGame);});return;
                }
            }
            if(Button("Mini games",37,757,154,53)||back){LeaveReceipt(()=>Go(Page.Train));return;}
            // The guided route already offers evolution as its primary action.
            if(m.Ready && !FirstSteps){
                if(Button("Evolve",199,757,154,53))LeaveReceipt(()=>Go(Page.Evolve));
            }else if(d.Stage==1){
                if(Button("Ink Lab",199,757,154,53)){LeaveReceipt(()=>{inkFromTraining=true;Go(Page.Dye);});}
            }else if(Button("Campaign",199,757,154,53))LeaveReceipt(CampaignMap);
        }

        // Once a need has been addressed, offer the next actual deficit.
        // Never divert a player from a reserved lesson or recovery sequence.
        bool careHelped;
        Page CareDestination(int low)=>low switch{
            0=>Page.Kitchen,1=>Page.Bath,3=>Page.Toys,_=>NeedsNap?Page.Sleep:Page.Sun
        };
        Page NextCare(){
            if(returnToLesson){
                if(d.Need[0]<25)return Page.Kitchen;
                if(d.Need[2]<PetLifeModel.TrainingCost)return NeedsNap?Page.Sleep:Page.Sun;
                return page; // the resume control owns the next action
            }
            if(FirstSteps)return NextStep();
            if(!careHelped||d.Recovery!=0)return page;
            int low=Lowest();
            if(d.Need[low]<60)return CareDestination(low);
            if(m.Ready)return Page.Evolve;
            return m.NeedsCampaign && m.Unlocked(1,m.NextCampaign)?Page.Map:Page.Train;
        }
        void FollowCare(Page target){
            if(target==Page.Map){CampaignAction(m.NextCampaign);return;}
            if(returnToLesson && (target==Page.Sleep || target==Page.Sun || target==Page.Kitchen)){
                Go(target);return;
            }
            FollowStep(target);
        }
    }
}
