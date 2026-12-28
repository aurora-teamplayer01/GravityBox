using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.Mathf;
using static AlienPet.Abyss.PetUI;

namespace AlienPet.Abyss
{
    public sealed partial class LifeGame
    {
        int drillsShown=-1;
        string firstDrillLabel;
        // Cards route to existing challenge paths. The three lesson packs keep
        // their ranks and save slots. Glass rooms belong only to Campaign.
        const int ShelfDrag=127;
        const float ShelfTop=145,ShelfBottom=622,CardHeight=177,RowStep=191;
        static readonly int[] PackSkills={0,2,3};
        static readonly string[] PackNames={"Power gym","Puzzle lab","Race track"};
        readonly long[] listedStats={-1,-1,-1,-1};
        readonly string[] statLabels=new string[4],shelfLocks=new string[PetLifeModel.AgilityGames];
        float shelfOffset,shelfStart,shelfSpeed;
        int shelfPressed;
        bool shelfMoved;

        int ShelfCount=>ArcadeNames.Length+PetLifeModel.AgilityGames+PackSkills.Length;
        float ShelfLimit=>Max(0,RowStep*((ShelfCount+1)/2)+4-(ShelfBottom-ShelfTop));
        // New games append automatically. On pre-evolution saves show the
        // lesson packs first so a player can find the available games.
        int ShelfPackStart=>d.Stage==0&&!m.MiniLab?0:ArcadeNames.Length+Min(2,PetLifeModel.AgilityGames);
        void ShelfEntry(int i,out int sport,out int game,out int pack){
            pack=i-ShelfPackStart;
            game=-1;
            if((uint)pack<PackSkills.Length){sport=PackSkills[pack];return;}
            if(pack>=PackSkills.Length)i-=PackSkills.Length;
            pack=-1;
            if(i<ArcadeNames.Length){sport=i;return;}
            sport=1;game=i-ArcadeNames.Length;
        }
        static float CardLeft(int i)=>16+185*(i%2);
        float CardTop(int i)=>ShelfTop+9+RowStep*(i/2)-shelfOffset;
        int TouchedCard(){
            if(!p.In(0,ShelfTop,390,ShelfBottom-ShelfTop))return -1;
            int i=2*FloorToInt((p.Y-ShelfTop-9+shelfOffset)/RowStep)+(p.X>=195?1:0);
            return (uint)i<ShelfCount && p.In(CardLeft(i),CardTop(i),173,CardHeight)?i:-1;
        }
        bool ShelfInput(){
            float limit=ShelfLimit;
            if(clock<=dt)shelfSpeed=0;
            if(p.Down && p.In(0,ShelfTop,390,ShelfBottom-ShelfTop)){
                drag=ShelfDrag;shelfStart=shelfOffset;
                shelfPressed=TouchedCard();shelfMoved=false;shelfSpeed=0;
            }
            if(drag==ShelfDrag){
                if(!p.Held&&!p.Up){drag=-1;shelfSpeed=0;return false;}
                // Even a swipe ending over its original card is not a tap.
                shelfMoved|=p.Distance(firstX,firstY)>=8;
                if(shelfMoved){
                    float delta=firstY-p.Y;
                    shelfOffset=Clamp(shelfStart+delta,0,limit);
                    if(p.Held && dt>0) shelfSpeed=Lerp(shelfSpeed,Clamp(-p.DY/dt,-1200,1200),.55f);
                }
                if(!p.Up)return false;
                drag=-1;
                if(shelfMoved || shelfPressed<0 || TouchedCard()!=shelfPressed)return false;
                ShelfEntry(shelfPressed,out int sport,out int game,out int pack);
                Sound("ui_tap",.32f);
                if(pack<0 && !(game<0?m.ArcadeUnlocked(sport,0):m.AgilityUnlocked(game,0))){
                    Say("Reach E"+(game<0?1:m.AgilityStage(game,0))+" to play","creature_hm",false);
                    return false;
                }
                skill=sport;agilityGame=game;returnToLesson=false;
                Go(pack>=0?Page.Map:Page.GamePath);
                return true;
            }
            if(qa==null && Mouse.current!=null && p.In(0,ShelfTop,390,ShelfBottom-ShelfTop)){
                float wheel=Mouse.current.scroll.ReadValue().y;
                if(wheel!=0){shelfOffset=Clamp(shelfOffset-Clamp(wheel,-120,120),0,limit);shelfSpeed=0;}
            }
            if(d.Reduced || ui.Interrupted || Abs(shelfSpeed)<4)shelfSpeed=0;
            else{
                float decay=Exp(-11*dt);
                shelfOffset=Clamp(shelfOffset+shelfSpeed*(1-decay)/11,0,limit);
                shelfSpeed*=decay;
            }
            return false;
        }

        // Text sits above the shared UI mesh. Fade labels at the viewport
        // boundaries while the two opaque rails clip card art and icons.
        void ShelfLabel(string label,float x,float y,float size,Color color){
            float fade=Clamp01((Min(y-ShelfTop,ShelfBottom-y)-size*.5f)/8);
            if(fade>0)ui.Text(label,x,y,size,Alpha(color,fade),true,TextAnchor.MiddleLeft);
        }
        void ShelfCard(int i){
            float x=CardLeft(i),y=CardTop(i);
            if(y+CardHeight<ShelfTop || y>ShelfBottom)return;
            ShelfEntry(i,out int sport,out int game,out int pack);
            var tone=ArcadeTones[sport];
            if(drag==ShelfDrag && shelfPressed==i && !shelfMoved)
                ui.Box(x-2,y-2,177,CardHeight+4,20,SignalUI);
            ui.Station(x,y,173,CardHeight,18);
            bool locked=false;
            string title,detail=skills[sport];
            if(pack>=0){
                title=PackNames[pack];
                ui.TrainingArt(5+pack,x+7,y+7,159,104,13);
                int lessons=Actions[sport].Length;
                for(int k=0;k<lessons;k++)
                    ui.Box(x+25+18*k,y+114,14,3,1.5f,m.Cleared(sport,k)?tone:EdgeUI);
            }else if(game>=0){
                title=AgilityArcades.Names[game];
                tone=ReflexTints[game];
                ui.TrainingArt(game,x+7,y+7,159,104,13);
                locked=!m.AgilityUnlocked(game,0);
                if(locked)detail=shelfLocks[game]??="Evolve to E"+m.AgilityStage(game,0);
            }else{
                title=ArcadeNames[sport];
                GameArt(sport,x+7,y+7,159,104,13);
                locked=!m.ArcadeUnlocked(sport,0);
                if(locked)detail="Evolve to E1";
            }
            if(pack<0 && (game>=0?m.AgilityClears(game,PetLifeModel.ArcadeTiers-1):m.ArcadeClears(sport,PetLifeModel.ArcadeTiers-1))>0){
                ui.Dot(x+144,y+28,14,BaseUI);ui.Badge("star",x+144,y+28,23);
            }
            ShelfLabel(title,x+15,y+131,18,LabelUI);
            ShelfLabel(detail,x+15,y+155,14,locked?SubUI:tone);
            ui.Icon(locked?"lock":"arrow",x+148,y+151,20,locked?SubUI:tone);
        }
        void MiniShelf(){
            visible=false;
            if(ShelfInput())return;
            for(int i=0;i<ShelfCount;i++)ShelfCard(i);
            ui.Gradient(-600,-100,1590,100+ShelfTop,0,C(0x245367),C(0x1d4456));
            ui.Box(-600,ShelfBottom,1590,1000,0,BaseUI);
            float limit=ShelfLimit,view=ShelfBottom-ShelfTop;
            if(limit>0){
                float thumb=view*view/(view+limit);
                ui.Box(381,ShelfTop,3,view,1.5f,EdgeUI);
                ui.Box(381,ShelfTop+(view-thumb)*shelfOffset/limit,3,thumb,1.5f,SignalUI);
            }
            ui.Station(16,88,358,48,16);
            for(int i=0;i<4;i++){
                if(listedStats[i]!=d.Stats[i]){
                    listedStats[i]=d.Stats[i];statLabels[i]=d.Stats[i].ToString();
                }
                float x=41+87*i;
                ui.Icon(marks[i],x,112,22,ArcadeTones[i]);
                ui.Text(statLabels[i],x+37,112,statLabels[i].Length>4?13:17,LabelUI,true);
            }
            if(m.MiniLab)TrainingNote("Free practice   ·   All games open",655,SignalUI);
            else if(m.CanTrain)RunCosts(630);
            else{
                ui.Station(16,630,358,50);
                ui.Text(GateText(),183,655,16,Gold,true);
                ui.Icon("arrow",341,655,20,Gold);
                if(Hit(16,630,358,50)){OpenTrainingCare();return;}
            }
            ui.Box(49,693,292,39,19,C(0x0a3443));
            if(d.Need[3]<40)Caption("Low spirits   ·   Try a toy first",712,Gold);
            else if(m.FirstDrillsLeft>0){
                if(drillsShown!=m.FirstDrillsLeft){
                    drillsShown=m.FirstDrillsLeft;
                    firstDrillLabel="+"+PetLifeModel.TrainingXP+" XP per win   ·   "+drillsShown+" left";
                }
                Caption(firstDrillLabel,712,Mint);
            }
            else if(HasRecords)TrainingBonusLine(712);
            else Caption("Swipe for more mini games",712,SubUI);
        }
    }
}
