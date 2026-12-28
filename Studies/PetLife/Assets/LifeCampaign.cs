using UnityEngine;
using static UnityEngine.Mathf;
using static AlienPet.Abyss.PetUI;

namespace AlienPet.Abyss
{
    public sealed partial class LifeGame
    {
        public static bool CampaignFree(int index)=>PetLifeModel.FreeLayout(index);
        public static string CampaignTitle(int index)=>PetExercise.Title(1,index);
        const int RoomsPerChapter=PetLifeModel.FirstCampaignLength;
        const int StormStart=20, FluxStart=30, TempoStart=40;
        static readonly string TrialRoomLabel="Try all "+PetLifeModel.CampaignLength+" rooms";
        static readonly string AdRoomLabel="Try "+PetLifeModel.CampaignLength+" rooms   ·   E4";
        bool campaignWon;
        string heroRoom,heroObjective,roomCount,roomLock;
        int heroXP,completedRooms,chapterStart,featuredRoom;
        int MapStart(){
            int next=m.NextCampaign;
            bool demo=AdLab && d.CampaignAccess==(1L<<PetLifeModel.CampaignLength)-1;
#if PET_CAMPAIGN_LAB || UNITY_STANDALONE_OSX
            demo|=PreviewPet;
#endif
            // Returning from a room in an unlocked lab keeps that chapter
            // visible, even when the tester skipped all previous rooms.
            if(demo && next!=lesson+1 && lesson>=RoomsPerChapter && lesson<Rooms.Length)next=lesson;
            return next/RoomsPerChapter*RoomsPerChapter;
        }
        // Cache the room labels for the map, the HUD and victory buttons.
        static readonly string[] ChapterNumbers=RoomNumbers();
        static readonly string[] NextChapter=ChapterLinks();
        static string[] RoomNumbers(){
            var labels=new string[PetLifeModel.CampaignLength];
            for(int i=0;i<labels.Length;i++)labels[i]=(i+1).ToString("D2");
            return labels;
        }
        static string[] ChapterLinks(){
            var links=new string[PetLifeModel.CampaignLength/RoomsPerChapter];
            for(int i=0;i<links.Length;i++){
                int next=(i+1)%links.Length*RoomsPerChapter;
                links[i]=ChapterNumbers[next]+"–"+ChapterNumbers[next+RoomsPerChapter-1]+" ›";
            }
            return links;
        }
        readonly string[] replayAmounts=new string[Rooms.Length];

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
            if(d.Stage<m.RoomStage(index)){Go(Page.Evolve);return;}
            if(m.Total<m.CampaignMin(index)){Go(Page.Train);return;}
            Say("Finish the previous room first","creature_hm",false);
        }

        // Keep the suggested room separate, even after the map rotates
        // paid replays. Remaining rooms use their actual IDs and gates.
        void PrepareCampaign(){
            int pick=m.NextCampaign;
            int end=chapterStart+RoomsPerChapter;
            if(pick<chapterStart || pick>=end){
                int replay=m.CampaignReplay;
                pick=replay>=chapterStart && replay<end?replay:chapterStart;
                for(int i=chapterStart;i<end;i++){
                    if(!m.Cleared(1,i)){pick=i;break;}
                }
            }
            featuredRoom=pick;
            heroXP=m.CampaignXP(pick);
            bool open=m.Unlocked(1,pick);
            int n=m.Clears(1,pick);
            heroRoom="ROOM "+ChapterNumbers[pick]+"   /   "+
                (!open?"Locked":heroXP>0?"+"+heroXP+" XP":n>0?"Replay":"Play");
            heroObjective=open?(n==0?Actions[1][pick]:"Best "+d.BestStars[pick]+"/3   ·   3 stars +3 Drops")
                :m.MissingLesson(1,pick)>=0?"Clear room "+ChapterNumbers[m.MissingLesson(1,pick)]+" first"
                :d.Stage<m.RoomStage(pick)?"Evolve to E"+m.RoomStage(pick)
                :"Train   ·   "+m.Total+" / "+m.CampaignMin(pick)+" points";
            completedRooms=0;roomLock=null;
            for(int i=chapterStart;i<end;i++){
                if(m.Cleared(1,i)){
                    completedRooms++;
                    replayAmounts[i]="+"+m.CampaignXP(i)+" XP";
                }
                else if(i!=pick && !m.Unlocked(1,i) && roomLock==null)
                    roomLock="Clear room "+ChapterNumbers[pick]+" for "+PetExercise.Title(1,i);
            }
            roomCount=completedRooms+" / "+RoomsPerChapter;
        }
        void Journey(){
            visible=false;
            if(Top(chapterStart==TempoStart?"Tempo Lab":chapterStart==FluxStart?"Flux Lab":chapterStart==StormStart?"Storm Lab":"Campaign",m.PracticeOnly?Page.Train:Page.Home))return;
            ui.Plate(291,24,84,48,15,EdgeUI,C(0x143342));
            ui.Text(NextChapter[chapterStart/RoomsPerChapter],333,48,16,SignalUI,true);
            if(Hit(291,24,84,48)){chapterStart=(chapterStart+RoomsPerChapter)%Rooms.Length;PrepareCampaign();return;}
            int pick=featuredRoom;
            if(heroXP!=m.CampaignXP(pick)){PrepareCampaign();pick=featuredRoom;}
            if(!m.CanCampaign && d.Need[0]>=25 && CanOfferReward(RewardSlot.Energy)){
                if(VideoButton("Low energy   ·   Video ad +30",16,97,358,48)){StartReward(RewardSlot.Energy);return;}
            }else if(m.PracticeOnly || !m.CanCampaign){
                ui.Station(16,97,358,48);
                Caption(m.PracticeOnly?"Practice   ·   All rooms open":GateText(),121,m.PracticeOnly?SignalUI:Gold);
            }else RunCosts(97);
            bool open=m.Unlocked(1,pick);
            ui.Station(16,161,358,110,19,true);
            ui.Badge("star",62,216,57);
            ui.Text(heroRoom,102,188,14,InkUI,true,TextAnchor.MiddleLeft);
            var featuredTitle=PetExercise.Title(1,pick);
            ui.Text(featuredTitle,102,215,featuredTitle.Length>14?20:23,InkUI,true,TextAnchor.MiddleLeft);
            ui.Text(heroObjective,102,244,15,InkUI,true,TextAnchor.MiddleLeft);
            ui.Arc(338,216,18,3,0,2*PI,InkUI);
            ui.Icon(open?"play":"lock",338,216,19,InkUI);
            if(Hit(16,161,358,110)){CampaignAction(pick);return;}

            // Four full rows plus five locked half-rows is the densest
            // combination. Compact longer groups, keeping every target ≥ 52.
            float top=291;
            for(int group=0;group<2;group++){
                bool done=group==0;
                int count=done?completedRooms:RoomsPerChapter-completedRooms;
                if(done==m.Cleared(1,pick))count--;
                if(count<=0)continue;
                bool compact=!done || count>4;
                ui.Text(done?"Completed":"Up next",20,top+11,18,LabelUI,true,TextAnchor.MiddleLeft);
                ui.Text(done?roomCount:roomLock,370,top+11,14,SubUI,true,TextAnchor.MiddleRight);
                int row=0;
                for(int i=chapterStart;i<chapterStart+RoomsPerChapter;i++){
                    if(i==pick || m.Cleared(1,i)!=done)continue;
                    float x=compact?16+184*(row%2):16,y=top+34+62*(compact?row/2:row);
                    float w=compact?174:358;
                    bool usable=m.Unlocked(1,i);
                    int value=done?m.CampaignXP(i):0;
                    bool paid=value>0;
                    if(usable)ui.Box(x,y,w,53,15,C(0x19404c));
                    else ui.Plate(x,y,w,53,15,EdgeUI,C(0x112838));
                    ui.Text(ChapterNumbers[i],x+18,y+26,14,usable?SignalUI:SubUI,true);
                    var roomTitle=PetExercise.Title(1,i);
                    ui.Text(roomTitle,x+35,y+(done?16:26),compact?(roomTitle.Length>14?11:i==1 || i>=10?13:14):17,
                        usable?LabelUI:SubUI,true,TextAnchor.MiddleLeft);
                    if(done){
                        for(int j=0;j<3;j++)ui.Icon("star",x+41+j*14,y+37,13,d.BestStars[i]>j?HoneyUI:Dim);
                        if(paid)ui.Text(replayAmounts[i],x+84,y+37,12,SignalUI,true,TextAnchor.MiddleLeft);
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
            MetricDrops("campaign",m.LastStarDrops);
            RecordAdWin(run);
            campaignWon=true;gameWon=false;
            PrepareAward();
            Go(Page.Win);Sound("creature_tada");React(Act.Win);
        }
        void CampaignVictory(){
            Title(PetExercise.Title(1,lesson),63);
            TrainingNote(lesson==TempoStart+RoomsPerChapter-1?"Tempo Lab   ·   Chapter complete":
                lesson==FluxStart+RoomsPerChapter-1?"Flux Lab   ·   Chapter complete":
                lesson==StormStart+RoomsPerChapter-1?"Storm Lab   ·   Chapter complete":lesson==19?"Flood Lab   ·   Chapter complete":
                "Campaign    ·    Room "+ChapterNumbers[lesson]+" cleared",113,HoneyUI,282);
            bool bonus=receiptDoubled || CanOfferReward(RewardSlot.Campaign);
            factor=1.08f;py=bonus?380:450;
            if(clock<1.2f)Stars(195,302,clock/1.2f,Gold);
            AwardPanel(bonus?424:493,clock);
            if(receiptDoubled)TrainingNote("Double Drops collected!",620,HoneyUI);
            else if(bonus && VideoButton("Video ad   ·   2× Drops",37,595,316,50)){
                StartReward(RewardSlot.Campaign);return;
            }
            AdvanceCampaign();
        }
    }
}
