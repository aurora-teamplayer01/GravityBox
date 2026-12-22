using UnityEngine;
using static UnityEngine.Mathf;
using static AlienPet.Abyss.PetUI;

namespace AlienPet.Abyss
{
    public sealed partial class LifeGame
    {
        static readonly Color Ivory=C(0xf7f8f2),Alloy=C(0xc9dbe0),Slate=C(0x193347),Teal=C(0x087f80);

        static readonly string[] ShelfNames={"Feed","Wash","Rest","Play"};
        static readonly string[] ShelfArt={"feed","wash","rest","play"};
        static readonly Color[] ShelfTint={C(0xf25562),C(0x3fdac1),C(0xb077f3),C(0xffbc37)};
        int lastLabDay=-1,labLevel=-1,labStage=-1;
        // Keep the live laboratory visible behind the pet. Only the
        // full-screen, illustration-led menus receive an opaque backing.
        void LabLight(){
            bool cover=page is Page.Map or Page.GamePath or Page.Agility
                || page==Page.Train&&!m.PracticeOnly
                || page==Page.Evolve && !showMoltDetails && d.Stage<PetLifeModel.MaxStage;
            if(cover){
                ui.Box(-600,-900,1590,2644,0,BaseUI);
                ui.Gradient(-600,-100,1590,716,0,C(0x245367),BaseUI);
                return;
            }
            bool home=page==Page.Home;
            float fadeStart=home?64:26;
            ui.Box(-600,-900,1590,900+fadeStart,0,C(0x061927,.88f));
            ui.Gradient(-600,fadeStart,1590,home?176:148,0,C(0x061927,.88f),C(0x0a3446,0));
            if(!home)return;
            ui.Gradient(-600,507,1590,200,0,Alpha(BaseUI,0),BaseUI);
            ui.Box(-600,707,1590,960,0,BaseUI);
        }

        string labIdentity,roomLabel;
        int lastRoom=-1;
        readonly int[] shownNeeds={-1,-1,-1,-1};
        readonly string[] needText=new string[4];
        void IdentityPlate(){
            if(lastLabDay!=d.PetDay||labLevel!=d.Level||labStage!=d.Stage){
                lastLabDay=d.PetDay;labLevel=d.Level;labStage=d.Stage;
                var day="Day "+lastLabDay;
#if PET_CAMPAIGN_LAB || UNITY_STANDALONE_OSX
                if(PreviewPet)day="Trial";
#endif
                labIdentity="Lv "+labLevel+"  ·  E"+labStage+"  ·  "+day;
            }
            ui.Text("COghe",20,42,28,LabelUI,true,TextAnchor.MiddleLeft);
            ui.Text(labIdentity,20,71,labIdentity.Length>24?13:15,LabelUI,true,TextAnchor.MiddleLeft);
            // Messages and Resume own this band until dismissed.
            if(ResumeVisible || time<until || !string.IsNullOrEmpty(m.Error))return;
            ui.Station(16,106,358,67,18);
            for(int i=0;i<4;i++){
                int value=Clamp(FloorToInt((float)d.Need[i]),0,100);
                if(shownNeeds[i]!=value){shownNeeds[i]=value;needText[i]=value.ToString();}
                float x=67+85*i;
                ui.Badge(ShelfArt[i],x-18,130,24);
                ui.Text(needText[i],x+13,130,17,LabelUI,true);
                ui.Box(x-33,151,66,7,3.5f,EdgeUI);
                if(value>0)ui.Box(x-33,151,Max(4,66*.01f*value),7,3.5f,ShelfTint[i]);
            }
        }

        void ToolShelf(int aim){
            bool tired=d.Recovery!=0;
            for(int i=0;i<4;i++){
                float x=55.5f+i*93;
                bool need=!tired && (aim==i&&d.Need[i]<60 ||
                    i==2&&d.Stage<PetLifeModel.MaxStage&&d.PetDay<m.NextMoltDay&&d.Wins>=m.Goal.Fresh&&!m.Ready);
                float bob=need&&!d.Reduced?1.8f*Sin(time*3f):0;
                if(need)ui.Box(x-42.5f,556,85,89,20,C(0xffdb76));
                ui.Station(x-40.5f,558,81,85,18);
                ui.Badge(ShelfArt[i],x,585+bob,38);
                ui.Text(ShelfNames[i],x,622,17,LabelUI,true);
                if(!Hit(x-40.5f,558,81,85))continue;
                if(tired)Go(Page.Rest);
                else if(i==2)OpenRestChoice();
                else CareFor(i);
                return;
            }
        }
        bool LabActions(){
            bool ready=m.Ready;
            ui.Station(14,658,175,60);
            ui.Icon("barbell",67,688,27,SignalUI);
            ui.Text("Train",121,688,18,LabelUI,true);
            if(Hit(14,658,175,60)){Go(Page.Train);return true;}

            if(ready)EvolutionSeal("Evolve",201,658,175,60);
            else{
                ui.Station(201,658,175,60);
                ui.Icon("dna",247,688,27,SignalUI);
                ui.Text(d.Stage==PetLifeModel.MaxStage?"My form":"Evolve",307,688,18,LabelUI,true);
            }
            if(Hit(201,658,175,60)){Go(Page.Evolve);return true;}

            int pick=m.NextCampaign;
            if(lastRoom!=pick){lastRoom=pick;roomLabel="ROOM "+ChapterNumbers[pick];}
            ui.Station(14,731,362,76,18,true);
            ui.Box(26,745,48,48,13,DeckUI);
            ui.Icon("flag",50,769,25,SignalUI);
            ui.Text(roomLabel,86,754,14,C(0x195554),true,TextAnchor.MiddleLeft);
            var title=PetExercise.Title(1,pick);
            ui.Text(title,86,781,title.Length>12?17:20,InkUI,true,TextAnchor.MiddleLeft);
            ui.Text("Campaign",338,769,16,InkUI,true,TextAnchor.MiddleRight);
            ui.Icon("arrow",353,769,21,InkUI);
            if(!Hit(14,731,362,76))return false;
            CampaignMap();return true;
        }

        // Instruments sit outside the input area of the glass campaign.
        void BenchRails(){
            ui.Plate(6,14,378,66,30,Alloy,Slate);
            ui.Plate(13,749,364,65,24,Alloy,Slate);
            for(int side=-1;side<=1;side+=2){
                float x=195+side*130;
                ui.Dot(x,45,2.5f,Mint);
                ui.Dot(x,53,2.5f,Alpha(Alloy,.37f));
                for(int i=0;i<3;i++){
                    float y=774+7*i;
                    ui.Line(195+side*173,y,195+side*178,y,1.4f,Alloy);
                }
            }
            ui.Line(174,78,216,78,2,Mint);
        }

        // A small reticle on either side of the sample. The scan never
        // intercepts a press, and avoids the eyes and the touch controls.
        void Calibrate(float f,float centerY,Color tint,float amount){
            if(amount<=.001f)return;
            float r=144-51*f, top=centerY-88, bottom=centerY+84;
            float pos=Lerp(top,bottom,f);
            var line=Alpha(tint,.79f*amount);
            for(int s=-1;s<=1;s+=2){
                float x=195+s*r;
                ui.Line(x,top,x-s*18,top,2,line);
                ui.Line(x,top,x,top+16,2,line);
                ui.Line(x,bottom,x-s*18,bottom,2,line);
                ui.Line(x,bottom,x,bottom-16,2,line);
                ui.Line(x,pos,x-s*36,pos,1.8f,line);
                ui.Glow(x,pos,14,Alpha(tint,.45f*amount));
                ui.Dot(x,pos,3,Alpha(White,amount));
            }
        }
    }
}
