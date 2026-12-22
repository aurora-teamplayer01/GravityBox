using UnityEngine;
using static UnityEngine.Mathf;
using static AlienPet.Abyss.PetUI;

namespace AlienPet.Abyss
{
    public sealed partial class LifeGame
    {
        // Records are a view of earned ranks, never an extra goal for evolution.
        bool HasRecords=>d.Stage>=2 && !d.Guided && !m.PracticeOnly;
        // Cache the finite set of labels instead of formatting them every frame.
        const int RecordTotal=3*7+PetLifeModel.CampaignLength;
        static readonly string[] SevenWon=new string[8],RoomWins=new string[PetLifeModel.CampaignLength+1],
            Overall=new string[RecordTotal+1];
        static readonly string[,] Suggestions=new string[RecordTotal,6];
        struct TrainingTrack
        {
            public int Count,Won,Mastered,Next;
            public string Label(){
                if(Mastered==Count)return "Mastered   ·   Mix";
                var titles=Count==PetLifeModel.CampaignLength?RoomWins:SevenWon;
                return titles[Won]??=Won+" / "+Count+" won";
            }
        }

        TrainingTrack TrackFor(int sport){
            var track=new TrainingTrack{Count=sport==1?PetLifeModel.CampaignLength:Actions[sport].Length,Next=-1};
            int fewest=int.MaxValue;
            for(int i=0;i<track.Count;i++){
                int wins=m.Clears(sport,i);
                if(wins>0)track.Won++;
                if(wins>=Ranks.Length)track.Mastered++;
                if((track.Next<0||wins<fewest)&&m.Unlocked(sport,i)){
                    track.Next=i;fewest=wins;
                }
            }
            if(sport==1)track.Next=m.NextCampaign;
            return track;
        }
        bool RecordsButton(){
            if(!Round("book",350,48))return false;
            Go(Page.Records);return true;
        }
        string WinHeading(){
            if(!HasRecords||original)return "Great work!";
            int rank=m.Clears(skill,lesson);
            if(rank!=1&&rank!=Ranks.Length)return "Great work!";
            bool mastered=rank==Ranks.Length;
            int count=0;
            for(int s=0;s<4;s++){
                var track=TrackFor(s);
                count+=mastered?track.Mastered:track.Won;
            }
            if(count==RecordTotal)return mastered?"All lessons mastered!":"All lessons won!";
            var line=TrackFor(skill);
            if((mastered?line.Mastered:line.Won)==line.Count)
                return skills[skill]+(mastered?" mastered!":" complete!");
            return mastered?"Lesson mastered!":"Great work!";
        }

        void Records(){
            visible=false;ui.Shade(.71f);
            if(!HasRecords){Go(Page.Train);return;}
            if(Top("Records",Page.Train))return;
            int won=0,mastered=0;
            for(int sport=0;sport<4;sport++){
                var track=TrackFor(sport);
                won+=track.Won;mastered+=track.Mastered;
                float y=275+128*sport;
                DrawTrack(track,sport,y);
                if(Hit(18,y-57,354,114)){
                    if(sport==1)CampaignMap();
                    else if(track.Next>=0)ChooseLesson(sport,track.Next);
                    else Go(Page.Rest);
                    return;
                }
            }
            const int total=RecordTotal;
            ui.Station(18,94,354,100);
            ui.Line(195,110,195,178,1,EdgeUI);
            RecordCount(105,"check","Cleared",won,total);
            RecordCount(284,"star","Mastered",mastered,total);
            if(mastered==total)TrainingNote("All ranks mastered. Try a new mix!",742,Gold,338);
            else TrainingNote(m.CanTrain?"Win all 5 ranks to master a lesson.":GateText(),742,m.CanTrain?White:Gold,338);
            int cleared=0;
            foreach(int n in d.ArcadeClears)if(n>0)cleared++;
            foreach(int n in d.AgilityClears)if(n>0)cleared++;
            if(Button("Mini games     "+cleared+" / "+(d.ArcadeClears.Length+d.AgilityClears.Length),45,766,300,53,AquaUI)){
                Go(Page.Train);
            }
        }
        void RecordCount(float x,string icon,string title,int count,int total){
            ui.Dot(x-49,132,16,BaseUI);
            ui.Icon(icon,x-49,132,20,icon=="star"?Gold:Mint);
            ui.Text(Overall[count]??=count+" / "+total,x+20,132,21,LabelUI,true);
            ui.Text(title,x,166,15,SubUI,true);
        }
        void DrawTrack(TrainingTrack track,int sport,float y){
            bool complete=track.Mastered==track.Count;
            Color c=complete?HoneyUI:ArcadeTones[sport];
            ui.Station(18,y-57,354,114);
            ui.Dot(49,y-30,16,BaseUI);
            ui.Icon(marks[sport],49,y-30,21,c);
            ui.Text(sport==1?"Campaign":skills[sport],74,y-30,18,LabelUI,true,TextAnchor.MiddleLeft);
            ui.Text(track.Label(),287,y-30,14,SubUI,true,TextAnchor.MiddleRight);
            // One stamp per lesson. A check means won, a star means rank 5
            // has also been won. Additional Mix clears keep the same star.
            int columns=track.Count>10?(track.Count+1)/2:track.Count;
            bool compact=columns<track.Count;
            for(int i=0;i<track.Count;i++){
                float x=48+(i%columns)*230f/(columns-1);
                float row=compact?y+(i<columns?-8:9):y;
                float size=compact?14:19;
                int clears=m.Clears(sport,i);
                if(i==track.Next)ui.Arc(x,row,compact?8:12,1.7f,0,PI*2,SignalUI);
                if(clears>=Ranks.Length)ui.Badge("star",x,row,size);
                else if(clears>0)ui.Icon("check",x,row,size,SignalUI);
                else if(i==track.Next)ui.Dot(x,row,4,SignalUI);
                else ui.Dot(x,row,3,Alpha(SubUI,.50f));
            }
            bool ready=track.Next>=0&&m.CanTrain;
            ui.Dot(333,y,21,ready?SignalUI:EdgeUI);
            ui.Icon(ready?"play":"care",333,y,22,ready?BaseUI:LabelUI);
            if(track.Next<0)return;
            int n=Min(Ranks.Length,m.Clears(sport,track.Next));
            // This caption cache is independent of the legacy 31-slot save.
            int index=(sport==1?21:sport==0?0:(sport-1)*7)+track.Next;
            string next=Suggestions[index,n]??=PetExercise.Title(sport,track.Next)+"   ·   "+(n==Ranks.Length?"Mix":Ranks[n]);
            ui.Text(next,40,y+30,15,SubUI,true,TextAnchor.MiddleLeft);
        }
    }
}
