using UnityEngine;
using static UnityEngine.Mathf;
using static AlienPet.Abyss.PetUI;

namespace AlienPet.Abyss
{
    public sealed partial class LifeGame
    {
        bool campaignWon;
        string heroRoom,heroObjective,roomCount,roomLock;
        int heroXP,completedRooms,chapterStart,featuredRoom;
        int MapStart(){
#if PET_CAMPAIGN_LAB || UNITY_STANDALONE_OSX
            if(PreviewPet && lesson>=10 && lesson<Rooms.Length)return 10;
#endif
            return m.NextCampaign/10*10;
        }
        static readonly string[] ChapterNumbers={"01","02","03","04","05","06","07","08","09","10","11","12","13","14","15","16","17","18","19","20"};

        void CampaignMap(){
            skill=1;
            returnToLesson=false;
            Go(Page.Map);
        }

        // Gear up without starting a paid attempt. Never use the old Agility
        // level table to decide which campaign room to suggest.
        void CampaignAction(int index){
            if(m.Unlocked(1,index)){ChooseLesson(1,index);return;}
            int missed=m.MissingLesson(1,index);
            if(missed>=0){
                Say("Finish "+PetExercise.Title(1,missed)+" first","creature_hm",false);
                return;
            }
            if(d.Stage<(PetLifeModel.CampaignStage(index))){Go(Page.Evolve);return;}
            if(m.Total<m.CampaignMin(index)){Go(Page.Train);return;}
            Say("Finish the previous room first","creature_hm",false);
        }

        // Keep the suggested room separate, even after the map rotates
        // paid replays. Remaining rooms use their actual IDs and gates.
        void PrepareCampaign(){
            int pick=m.NextCampaign;
            if(pick<chapterStart || pick>=chapterStart+10)pick=m.CampaignReplay>=chapterStart && m.CampaignReplay<chapterStart+10?m.CampaignReplay:chapterStart;
            featuredRoom=pick;
            heroXP=m.CampaignXP(pick);
            bool open=m.Unlocked(1,pick);
            int n=m.Clears(1,pick);
            heroRoom="ROOM "+ChapterNumbers[pick]+"   /   "+
                (!open?"Locked":heroXP>0?"+"+heroXP+" XP":n>0?"Replay":"Play");
            heroObjective=open?(n==0?Actions[1][pick]:"Best "+d.BestStars[pick]+"/3   ·   3 stars +3 Drops")
                :m.MissingLesson(1,pick)>=0?"Clear room "+ChapterNumbers[m.MissingLesson(1,pick)]+" first"
                :d.Stage<PetLifeModel.CampaignStage(pick)?"Evolve to E"+PetLifeModel.CampaignStage(pick)
                :"Train   ·   "+m.Total+" / "+m.CampaignMin(pick)+" points";
            completedRooms=0;roomLock=null;
            for(int i=chapterStart;i<chapterStart+10;i++){
                if(m.Cleared(1,i))completedRooms++;
                else if(i!=pick && !m.Unlocked(1,i) && roomLock==null)
                    roomLock="Clear room "+ChapterNumbers[pick]+" for "+PetExercise.Title(1,i);
            }
            roomCount=completedRooms+" / 10";
        }
        void Journey(){
            visible=false;
            if(Top("Campaign",m.PracticeOnly?Page.Train:Page.Home))return;
            ui.Plate(291,25,84,46,15,EdgeUI,C(0x143342));
            ui.Text(chapterStart==0?"11–20 ›":"‹ 01–10",333,48,16,SignalUI,true);
            if(Hit(291,25,84,46)){chapterStart=10-chapterStart;PrepareCampaign();return;}
            int pick=featuredRoom;
            if(heroXP!=m.CampaignXP(pick)){PrepareCampaign();pick=featuredRoom;}
            if(m.PracticeOnly || !m.CanCampaign){
                ui.Station(16,97,358,48);
                Caption(m.PracticeOnly?"Practice   ·   All rooms open":GateText(),121,m.PracticeOnly?SignalUI:Gold);
            }else RunCosts(97);
            bool open=m.Unlocked(1,pick);
            ui.Station(16,161,358,110,19,true);
            ui.Badge("star",62,216,57);
            ui.Text(heroRoom,102,188,14,InkUI,true,TextAnchor.MiddleLeft);
            ui.Text(PetExercise.Title(1,pick),102,215,23,InkUI,true,TextAnchor.MiddleLeft);
            ui.Text(heroObjective,102,244,15,InkUI,true,TextAnchor.MiddleLeft);
            ui.Arc(338,216,18,3,0,2*PI,InkUI);
            ui.Icon(open?"play":"lock",338,216,19,InkUI);
            if(Hit(16,161,358,110)){CampaignAction(pick);return;}

            // Four full rows plus five locked half-rows is the densest
            // combination. Compact longer groups, keeping every target ≥ 52.
            float top=291;
            for(int group=0;group<2;group++){
                bool done=group==0;
                int count=done?completedRooms:10-completedRooms;
                if(done==m.Cleared(1,pick))count--;
                if(count<=0)continue;
                bool compact=!done || count>4;
                ui.Text(done?"Completed":"Up next",20,top+11,18,LabelUI,true,TextAnchor.MiddleLeft);
                ui.Text(done?roomCount:roomLock,370,top+11,14,SubUI,true,TextAnchor.MiddleRight);
                int row=0;
                for(int i=chapterStart;i<chapterStart+10;i++){
                    if(i==pick || m.Cleared(1,i)!=done)continue;
                    float x=compact?16+184*(row%2):16,y=top+34+62*(compact?row/2:row);
                    float w=compact?174:358;
                    bool usable=m.Unlocked(1,i);
                    int value=done?m.CampaignXP(i):0;
                    bool paid=value>0;
                    if(usable)ui.Box(x,y,w,53,15,C(0x19404c));
                    else ui.Plate(x,y,w,53,15,EdgeUI,C(0x112838));
                    ui.Text(ChapterNumbers[i],x+18,y+26,14,usable?SignalUI:SubUI,true);
                    ui.Text(PetExercise.Title(1,i),x+35,y+(done?16:26),compact?(i==1 || i>=10?13:14):17,
                        usable?LabelUI:SubUI,true,TextAnchor.MiddleLeft);
                    if(done){
                        for(int j=0;j<3;j++)ui.Icon("star",x+41+j*14,y+37,13,d.BestStars[i]>j?HoneyUI:Dim);
                        if(paid)ui.Text(value==8?"+8 XP":"+20 XP",x+84,y+37,12,SignalUI,true,TextAnchor.MiddleLeft);
                    }
                    if(done)ui.Arc(x+w-21,y+26,10,1.8f,0,2*PI,SignalUI);
                    ui.Icon(done?"check":usable?"play":"lock",x+w-21,y+26,done?13:19,usable?SignalUI:SubUI);
                    if(Hit(x,y,w,53)){CampaignAction(i);return;}
                    row++;
                }
                top+=42+62*(compact?(count+1)/2:count);
            }
        }

        void CollectCampaign(PetRun run){
            if(!m.Reward(id:run.Id))return;
            campaignWon=true;gameWon=false;
            PrepareAward();
            Go(Page.Win);Sound("creature_tada");React(Act.Win);
        }
        void CampaignVictory(){
            Title(PetExercise.Title(1,lesson),63);
            TrainingNote(lesson==19?"Flood Lab   ·   Chapter complete":"Campaign    ·    Room "+ChapterNumbers[lesson]+" cleared",113,HoneyUI,282);
            factor=1.08f;py=450;
            if(clock<1.2f)Stars(195,302,clock/1.2f,Gold);
            AwardPanel(493,clock);
            AdvanceCampaign();
        }
    }
}
