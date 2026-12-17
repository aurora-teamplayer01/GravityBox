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
        static readonly string[] SevenWon=new string[8],TenWon=new string[11],Overall=new string[32];
        static readonly string[,] Suggestions=new string[31,6];
        struct TrainingTrack
        {
            public int Count,Won,Mastered,Next;
            public string Label(){
                if(Mastered==Count)return Count==10?"10 / 10   ·   Mix":"7 / 7   ·   Mix";
                var titles=Count==10?TenWon:SevenWon;
                return titles[Won]??=Won+" / "+Count+" won";
            }
        }

        TrainingTrack TrackFor(int sport){
            var track=new TrainingTrack{Count=Actions[sport].Length,Next=-1};
            int fewest=int.MaxValue;
            for(int i=0;i<track.Count;i++){
                int wins=m.Clears(sport,i);
                if(wins>0)track.Won++;
                if(wins>=Ranks.Length)track.Mastered++;
                if((track.Next<0||wins<fewest)&&m.Unlocked(sport,i)){
                    track.Next=i;fewest=wins;
                }
            }
            return track;
        }
        bool RecordsButton(){
            Card(314,20,60,58,18);
            ui.Icon("book",344,39,24,Gold);
            ui.Text("Records",344,62,12,White,true);
            if(!Hit(314,20,60,58))return false;
            Go(Page.Records);return true;
        }
        void BaySummary(int sport,float x,float y){
            var line=TrackFor(sport);
            bool all=line.Mastered==line.Count;
            ui.Icon(all?"star":"check",x+36,y+91,17,all?Gold:tones[sport]);
            ui.Text(line.Label(),x+98,y+91,14,all?Gold:Dim,true);
        }
        string WinHeading(){
            if(!HasRecords||original)return "Great work!";
            int rank=m.Clears(skill,lesson);
            if(rank!=1&&rank!=Ranks.Length)return "Great work!";
            bool mastered=rank==Ranks.Length;
            int count=0;
            for(int i=0;i<d.Clears.Length;i++)if(d.Clears[i]>=rank)count++;
            if(count==d.Clears.Length)return mastered?"All lessons mastered!":"All lessons won!";
            var line=TrackFor(skill);
            if((mastered?line.Mastered:line.Won)==line.Count)
                return skills[skill]+(mastered?" mastered!":" complete!");
            return mastered?"Lesson mastered!":"Great work!";
        }

        void Records(){
            visible=false;ui.Shade(.79f);
            if(!HasRecords){Go(Page.Train);return;}
            if(Top("Training records",Page.Train))return;
            int won=0,mastered=0;
            for(int sport=0;sport<4;sport++){
                var track=TrackFor(sport);
                won+=track.Won;mastered+=track.Mastered;
                float y=275+128*sport;
                DrawTrack(track,sport,y);
                if(Hit(18,y-57,354,114)){
                    if(track.Next>=0)ChooseLesson(sport,track.Next);
                    else Go(Page.Rest);
                    return;
                }
            }
            int total=d.Clears.Length;
            ui.Plate(18,94,354,100,20,White,Ivory);
            ui.Line(195,110,195,178,1,Alloy);
            RecordCount(105,"check","Lessons won",won,total);
            RecordCount(284,"star","Mastered",mastered,total);
            if(mastered==total)Caption("Every lesson mastered. Try a new mix!",749,Gold);
            else Caption("Win all 5 ranks to master a lesson.",749,White);
            Caption(m.CanTrain?"Tap a row to play the next lesson":GateText(),787,m.CanTrain?Mint:Gold);
        }
        void RecordCount(float x,string icon,string title,int count,int total){
            ui.Dot(x-49,132,16,Slate);
            ui.Icon(icon,x-49,132,20,icon=="star"?Gold:Mint);
            ui.Text(Overall[count]??=count+" / "+total,x+20,132,21,Slate,true);
            ui.Text(title,x,166,14,Teal,true);
        }
        void DrawTrack(TrainingTrack track,int sport,float y){
            bool complete=track.Mastered==track.Count;
            Color c=complete?Gold:tones[sport];
            ui.Plate(18,y-57,354,114,19,complete?Gold:Rim,Panel);
            ui.Icon(marks[sport],49,y-30,23,c);
            ui.Text(skills[sport],70,y-30,18,White,true,TextAnchor.MiddleLeft);
            ui.Text(track.Label(),287,y-30,14,c,true,TextAnchor.MiddleRight);
            // One stamp per lesson. A check means won, a star means rank 5
            // has also been won. Additional Mix clears keep the same star.
            for(int i=0;i<track.Count;i++){
                float x=48+i*230f/(track.Count-1);
                int clears=m.Clears(sport,i);
                if(i==track.Next)ui.Arc(x,y,12,1.4f,0,PI*2,White);
                if(clears>=Ranks.Length)ui.Icon("star",x,y,19,Gold);
                else if(clears>0)ui.Icon("check",x,y,19,c);
                else if(i==track.Next)ui.Dot(x,y,4,c);
                else ui.Dot(x,y,3,Rim);
            }
            bool ready=track.Next>=0&&m.CanTrain;
            ui.Dot(333,y,21,ready?c:Slate);
            ui.Icon(ready?"play":"care",333,y,22,ready?Navy:Mint);
            if(track.Next<0)return;
            int n=Min(Ranks.Length,m.Clears(sport,track.Next));
            int index=PetLifeModel.LessonIndex(sport,track.Next);
            string next=Suggestions[index,n]??=PetExercise.Title(sport,track.Next)+"   ·   "+(n==Ranks.Length?"Mix":Ranks[n]);
            ui.Text(next,40,y+30,15,Alloy,true,TextAnchor.MiddleLeft);
        }
    }
}
