using UnityEngine;
using static UnityEngine.Mathf;
using static AlienPet.Abyss.PetUI;

namespace AlienPet.Abyss
{
    public sealed partial class LifeGame
    {
        bool showMoltDetails;
        int moltStage=-1,moltWins=-1,moltDays=-1,moltPrice=-1;
        string moltFrom,moltTo,moltCost,moltGems,moltWinGoal,moltLevelGoal,moltDayGoal,moltDayCount;
        int xpStage=-1,xpGoal=-1;
        long xpShown=-1;
        int growthRoomKey=-1,growthPayKey=-1;
        string growthRoomTitle,growthReplay;
        void GrowthRoomLabels(int index){
            int xp=m.CampaignXP(index);
            if(index==growthRoomKey && xp==growthPayKey)return;
            growthRoomKey=index;growthPayKey=xp;
            growthRoomTitle="Win room "+ChapterNumbers[index];
            growthReplay=(m.Cleared(1,index)?"Replay ":"Room ")+ChapterNumbers[index]+"   +"+xp+" XP";
        }
        string growthLabel,growthAmount;
        // Home, the egg and both receipts use the same lifetime XP target.
        void GrowthLabels(){
            var goal=m.Goal;
            if(xpStage==d.Stage && xpShown==d.XP && xpGoal==goal.XP)return;
            xpStage=d.Stage;xpShown=d.XP;xpGoal=goal.XP;
            growthAmount=xpShown+" / "+xpGoal+" XP";
            growthLabel="E"+(xpStage+1)+"   ·   "+growthAmount;
            moltLevelGoal=xpShown<xpGoal?(xpGoal-xpShown)+" XP to go":"XP goal reached";
        }
        static readonly string[] TrainMore={"Build strength","Try agility","Get creative","Build endurance"};
        static readonly string[] TrainChoice={"Train strength","Train agility","Train creativity","Train endurance"};
        static readonly string[] CarePrompt={"I'm hungry!","Bath time!","I need energy!","Let's play!"};

        // Only remember label text. The next action and the progress bar
        // always use the current save, including any changes while away.
        void MoltLabels(PetGate g){
            if(moltStage!=d.Stage || moltPrice!=g.Drops){
                moltStage=d.Stage;
                moltPrice=g.Drops;
                moltFrom="E"+d.Stage;moltTo="E"+(d.Stage+1);
                moltCost=g.Drops.ToString();moltGems=g.Crystals.ToString();
                moltWins=moltDays=-1;
            }
            if(moltWins!=d.Wins){
                moltWins=d.Wins;
                int left=g.Fresh-moltWins;
                moltWinGoal=GrowAtE1?(m.FirstDrillsLeft==1?"One more win!":m.FirstDrillsLeft+" wins to go"):
                    left==1?"One more unit!":left+" units to go";
            }
            if(moltDays!=d.PetDay){
                moltDays=d.PetDay;
                int left=m.NextMoltDay-moltDays;
                moltDayGoal=left==1?"One more sleep!":left+" sleeps to go";
                moltDayCount=moltDays+" / "+m.NextMoltDay;
            }
        }

        // This is the progress token, not a prediction of the new form.
        // Artwork has no text or controls. Only the reveal may read the next page.
        void IncubatorWindow(bool ready,float nudge=0){
            visible=false;
            ui.Box(7,153,376,279,28,EdgeUI);
            ui.Art(1028,205,505,373,9+nudge,155,372,275,26);
            float light=ready?.22f+hold*.20f:.07f;
            ui.Glow(195,276,128,Alpha(C(0xffebbb),light));
            if(!d.Reduced){
                int count=ready?11:6;
                for(int i=0;i<count;i++){
                    float t=Repeat(clock*(ready?.4f:.27f)+i*.31f,1);
                    float x=195+(i%2==0?1:-1)*(82+29*Sin(t*2.7f+i*5));
                    float y=377-194*t;
                    float f=Sin(PI*t);
                    Color star=i%3==0?Mint:C(0xffeaad);
                    ui.Glow(x,y,17,Alpha(star,f*.35f));
                    ui.Icon("spark",x,y,3+f*(ready?14:10),Alpha(White,f));
                }
            }
            StageBadge(110);
        }

        void StageBadge(float y){
            ui.Plate(117,y,156,52,18,SignalUI,DeckUI);
            ui.Text(moltFrom,154,y+26,22,SignalUI,true);
            ui.Icon("arrow",195,y+26,19,SignalUI);
            ui.Text(moltTo,236,y+26,22,SignalUI,true);
        }

        // Equal weight per requirement. Displaying an almost complete bar
        // never unlocks a form. The model alone decides when to commit.
        float MoltProgress(PetGate g){
            float sum=(m.NeedsCampaign?0:Min(d.XP/(float)g.XP,1))+Min(d.Wins/(float)g.Fresh,1)
                +Min(d.Drops/(float)g.Drops,1)+Min(d.Crystals/(float)g.Crystals,1);
            for(int i=0;i<4;i++)sum+=.25f*Clamp01((float)d.Need[i]/60);
            if(FirstSteps && !GrowAtE1)return sum/5;
            sum+=Min(d.PetDay/(float)m.NextMoltDay,1)+Min(m.Total/(float)g.Total,1);
            int count=7;
            if(g.Min>0){
                for(int i=0;i<4;i++)sum+=.25f*Min(d.Stats[i]/(float)g.Min,1);
                count++;
            }
            return sum/count;
        }

        // Keep the full checklist one tap away. The front only promotes
        // a single action, with a shortcut into the appropriate room.
        void MoltCard(PetGate g){
            MoltLabels(g);GrowthLabels();
            bool ready=m.Ready;
            int need=Lowest(),weak=0;
            for(int i=1;i<4;i++)if(d.Stats[i]<d.Stats[weak])weak=i;
            int care=-1,sport=-1,room=-1;
            Page target=Page.Train;
            string title,action,icon;
            if(ready){
                title="Ready to evolve!";action="Hold to evolve";icon="check";
            }else if(d.Recovery!=0){
                title="Let's recover";action="Care for me";target=Page.Rest;icon="heart";
            }else if(d.Need[need]<60){
                care=need;title=CarePrompt[need];icon=symbols[need];
                action=need switch{0=>"Feed me",1=>"Take a bath",2=>NeedsNap?"Go to bed":"Catch sunlight",_=>"Play together"};
            }else if((m.NeedsCampaign || d.XP<g.XP) && d.Stage>=1 && !m.Cleared(1,m.NextCampaign) && m.Unlocked(1,m.NextCampaign)){
                GrowthRoomLabels(m.NextCampaign);
                title=m.NeedsCampaign?(GrowAtE1?growthRoomTitle:"Win a campaign room"):moltLevelGoal;
                icon="star";target=Page.Map;action="Open campaign";
            }else if(d.XP<g.XP && d.Stage==0){
                title=moltLevelGoal;icon="star";target=NextStep();action=NextLabel(target);
            }else if(d.Wins<g.Fresh || m.Total<g.Total || (m.NeedsCampaign && GrowAtE1)){
                title=d.Wins<g.Fresh?moltWinGoal:"Let's train!";
                icon="train";action="Train together";
            }else if(d.Stats[weak]<g.Min){
                sport=weak;title=TrainMore[weak];action=TrainChoice[weak];icon=marks[weak];
            }else if(d.Drops<g.Drops || d.Crystals<g.Crystals){
                bool drops=d.Drops<g.Drops;title=drops?"Earn more Drops":"Earn crystals";
                icon=drops?"drop":"crystal";action="Train together";
            }else if((d.XP<g.XP || m.NeedsCampaign) && (room=m.GrowthRoom)>=0){
                title=d.XP<g.XP?moltLevelGoal:"Win a campaign room";
                GrowthRoomLabels(room);
                target=Page.Map;icon="star";action=m.CanCampaign?growthReplay:RecoveryLabel();
            }else if(d.PetDay<m.NextMoltDay){
                title=moltDayGoal;icon="rest";action="Go to bed";target=Page.Sleep;
            }else{
                title="Let's train!";icon="train";action="Train together";
            }
            IncubatorWindow(ready);
            ui.Station(12,455,366,362,22);
            ui.Text(title,195,496,title.Length>18?23:27,LabelUI,true);
            bool days=target==Page.Sleep;
            bool xp=d.Paced && d.Stage>0 && !days;
            ui.Text(days?"Days together":xp?"Evolution XP":"Evolution progress",38,542,17,SubUI,true,TextAnchor.MiddleLeft);
            if(days)ui.Text(moltDayCount,352,542,17,SignalUI,true,TextAnchor.MiddleRight);
            else if(xp)ui.Text(growthAmount,352,542,growthAmount.Length>16?15:17,SignalUI,true,TextAnchor.MiddleRight);
            else ui.Icon(icon,341,542,22,SignalUI);
            float progress=days?d.PetDay/(float)m.NextMoltDay:xp?Clamp01(d.XP/(float)g.XP):ready?1:Min(.96f,MoltProgress(g));
            Meter(38,568,314,progress,SignalUI,10);
            ui.Box(38,597,314,54,16,BaseUI);
            ui.Text("Cost",84,624,18,SubUI,true);
            ui.Badge("drop",147,624,28);ui.Text(moltCost,189,624,19,LabelUI,true);
            ui.Line(230,611,230,637,1,EdgeUI);
            ui.Badge("crystal",266,624,30);ui.Text(moltGems,309,624,19,LabelUI,true);
            if(ready)ui.Text(Offers?IncubationHint():"Your new shape stays until the next stage.",195,665,13,SubUI,true);
            else if(days && d.Paced)ui.Text(growthLabel,195,665,14,SignalUI,true);
            else if(GrowAtE1)ui.Text("E2 opens Room 07",195,665,14,SignalUI,true);

            if(Hit(100,764,190,56)||Hit(38,597,314,54)){
                showMoltDetails=true;drag=-1;hold=0;return;
            }
            ui.Text("Details",185,788,17,LabelUI,true);
            ui.Icon("arrow",238,788,16,SignalUI);

            if(!ready){
                drag=-1;hold=0;
                ui.Station(39,681,312,76,17,true);
                if(target==Page.Sleep){
                    ui.Badge("bed",117,718,50);
                    ui.Text(action,225,716,24,InkUI,true);
                }else ui.Text(action,195,716,action.Length>18?19:23,InkUI,true);
                if(!Hit(39,681,312,76))return;
                if(care>=0)CareFor(care);
                else if(room>=0)CampaignAction(room);
                else if(target==Page.Map)CampaignMap();
                else if(sport>=0)ToSkill(sport);
                else if(FirstSteps && d.Level<g.Level)FollowStep(target);
                else Go(target);
                return;
            }
            if(Hit(39,681,312,76))drag=HoldEvolve;
            if(!p.Held || !p.In(20,668,350,95))drag=-1;
            hold=drag==HoldEvolve?hold+dt:0;
            EvolutionSeal(action,39,681,312,76,hold);
            if(hold<1)return;
            hold=0;drag=-1;
            if(Offers){
                if(m.BeginIncubation()){
                    Go(Page.Evolve);
                    Sound("creature_curious_1");
                }
                return;
            }
            if(!m.Evolve())return;
            album=d.Stage;
            BeginReveal(false);
        }
    }
}
