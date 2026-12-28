using UnityEngine;
using static UnityEngine.Mathf;
using static AlienPet.Abyss.PetUI;

namespace AlienPet.Abyss
{
    public sealed partial class LifeGame
    {
        bool openingWon;
        int awardShown;
        string awardAmount,awardLevel;
        void PrepareAward(){
            awardShown=-1;
            if(d.Paced && d.Stage<PetLifeModel.MaxStage){
                GrowthLabels();
                awardLevel="Lv "+d.Level+"   ·   "+growthLabel;
            }else awardLevel="Level "+d.Level+"    ·    "+(m.NextLevelXP-d.XP)+" XP to go";
        }

        // A receipt, never a claim. The save is already committed before
        // either the tutorial panel or a full campaign celebration appears.
        void AwardPanel(float y,float elapsed){
            int earned=m.LastCampaignXP;
            long start=PetLifeModel.FloorXP(d.Level);
            bool levelUp=d.XP-earned<start;
            float phase=d.Reduced?1:Clamp01((elapsed-.10f)/.80f);
            float amp=Sin(PI*phase),rise=d.Reduced?0:20*(1-SmoothStep(0,1,elapsed*4));
            y+=rise;
            int count=RoundToInt(earned*SmoothStep(0,1,phase));
            long total=d.XP-earned+count;
            if(count!=awardShown){
                awardShown=count;
                awardAmount=earned==0?"Practice complete":"+"+count+" XP";
            }
            ui.Station(26,y,338,158);
            for(int i=0;i<3;i++){
                float t=d.Reduced?1:Clamp01((elapsed-.05f-i*.15f)*3.4f);
                float x=195+(i-1)*58,cy=y+(i==1?-5:5);
                ui.Dot(x,cy,24,Navy);
                if(i<m.LastStars && t>0){
                    float pop=Sin(PI*t);
                    ui.Glow(x,cy,44+pop*14,Alpha(HoneyUI,.33f));
                    ui.Badge("star",x,cy,54+pop*13);
                }else ui.Icon("star",x,cy,28,Dim);
            }
            bool bonus=m.LastStarDrops>0;
            ui.Text(awardAmount,bonus?127:195,y+53,earned>=1000 && bonus?22+2*amp:earned>0?27+3*amp:bonus?14:22,HoneyUI,true);
            if(bonus){
                ui.Box(195,y+36,144,36,16,C(0x12505b));
                ui.Icon("drop",216,y+54,21+amp*5,AquaUI);
                ui.Text(receiptDoubled?"+6 Drops":"+3 Drops",274,y+54,19,SignalUI,true);
            }
            int shownLevel=PetLifeModel.LevelForXP(total);
            long low=PetLifeModel.FloorXP(shownLevel);
            long high=PetLifeModel.FloorXP(shownLevel+1);
            float progress=d.Paced && d.Stage<PetLifeModel.MaxStage
                ?Clamp01(total/(float)m.Goal.XP):Clamp01((total-low)/(float)(high-low));
            Meter(65,y+85,260,progress,AquaUI,10);
            if(amp>0)ui.Glow(65+260*progress,y+90,16,Alpha(White,.85f*amp));
            ui.Text(levelUp && phase<.92f?"LEVEL UP!":awardLevel,195,y+(bonus?123:113),awardLevel.Length>31?14:16,SignalUI,true);
            if(!bonus && !m.PracticeOnly)ui.Text("Get all 3 stars for +3 Drops",195,y+139,13,HoneyUI,true);
            if(levelUp && phase>=.92f)ui.Icon("spark",57,y+122,16,HoneyUI);
            if(d.Reduced)return;
            for(int side=-1;side<=1;side+=2){
                float t=(elapsed-(side==1?.23f:.05f))*.80f;
                if(t<0||t>=1)continue;
                float x=195+side*100;
                for(int i=0;i<11;i++){
                    float a=i*2.4f,dist=(33+11*(i%5))*(1-Pow(1-t,3));
                    float dx=Cos(a)*dist,dy=Sin(a)*dist;
                    float yy=y-28+dy+80*t*t-84*t;
                    Color c=Alpha(i%3==0?White:i%3==1?HoneyUI:AquaUI,1-t*t);
                    ui.Line(x+dx*.83f,yy-dy*.17f,x+dx,yy,2,c);
                    if(i%2==0)ui.Icon("spark",x+dx,yy,6+9*Sin(PI*t),c);
                }
            }
        }

        bool OfferRoomAfterMolt(){
            int room=m.NextCampaign;
            if(d.Opening!=8||m.PracticeOnly||!m.Unlocked(1,room)||m.Cleared(1,room))return false;
            if(Button(RoomButton(room),118,722,154,58,Mint)){CampaignAction(room);return true;}
            if(Button("Album",22,722,87,58)||back){
                int selected=album;Go(Page.Album);album=selected;return true;
            }
            if(Button("Home",281,722,87,58))Go(Page.Home);
            return true;
        }

        string RoomButton(int room)=>!m.CanCampaign?RecoveryLabel():
            (m.Cleared(1,room)?"Replay ":"Room ")+ChapterNumbers[room];
        string RecoveryLabel()=>d.Recovery!=0?"Recover":d.Need[0]<25?"Feed me":NeedsNap?"Time for a nap":"Catch sunlight";

        // A room can require a new form, more training, or simply food/energy.
        // Skip the map when the player can go straight to the next room.
        void AdvanceCampaign(){
            int next=lesson+1<ChapterNumbers.Length?lesson+1:m.NextCampaign;
            if(!m.Unlocked(1,next))next=m.NextCampaign;
            if(m.Unlocked(1,next)){
                if(Button(RoomButton(next),37,687,316,60,HoneyUI)){LeaveReceipt(()=>CampaignAction(next));return;}
            }else{
                Page target=Page.Train;
                if(d.Stage<m.RoomStage(next)){
                    var gate=m.Goal;
                    if(m.Ready)target=Page.Evolve;
                    else if(d.Wins>=gate.Fresh && m.Total>=gate.Total && d.Crystals>=gate.Crystals && d.Drops>=gate.Drops){
                        int low=Lowest();
                        if(d.Need[low]<60)target=CareDestination(low);
                        else if(m.NeedsCampaign||d.XP<gate.XP)target=Page.Map;
                        else if(d.PetDay<m.NextMoltDay)target=Page.Sleep;
                    }
                }
                int stage=m.RoomStage(next);
                string hint=d.Stage<stage?"Evolve to E"+stage+" to open room "+ChapterNumbers[next]:
                    "Room "+ChapterNumbers[next]+"    ·    "+m.Total+" / "+m.CampaignMin(next)+" training points";
                ui.Text(hint,195,669,14,LabelUI,true);
                string label=target==Page.Map?"Earn campaign XP":target==Page.Train?"Choose a drill":NextLabel(target);
                if(Button(label,37,687,316,60,Mint)){
                    LeaveReceipt(()=>FollowCampaignTarget(target));
                    return;
                }
            }
            if(Button("Campaign",37,757,316,53)||back)LeaveReceipt(CampaignMap);
        }
        void FollowCampaignTarget(Page target){
            if(target==Page.Map && m.GrowthRoom>=0)CampaignAction(m.GrowthRoom);
            else if(target==Page.Map)CampaignMap();
            else if(target==Page.Train)Go(Page.Train);
            else FollowStep(target);
        }
    }
}
