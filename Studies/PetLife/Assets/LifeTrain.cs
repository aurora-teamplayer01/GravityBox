using GravityBox.Venom;
using UnityEngine;
using static UnityEngine.Mathf;
using static AlienPet.Abyss.PetUI;

namespace AlienPet.Abyss
{
    public sealed partial class LifeGame
    {
        PetExercise exercise;
        float finishAt;
        int bonus,claimed;
        bool returnToLesson;
        static readonly string TrainingCostLabel=PetLifeModel.TrainingCost.ToString();
        static readonly string FirstMoveCost="First move costs "+PetLifeModel.TrainingCost+" energy";
        static readonly string LessonCost=FirstMoveCost+" & 4 food";
        static readonly string NeedSunlight="Try sunlight   ·   Need "+PetLifeModel.TrainingCost+" energy";
        static readonly string NeedSleep="Sleep first   ·   Need "+PetLifeModel.TrainingCost+" energy";
        string GateText()=>m.PracticeOnly && m.CanTrain?"All lessons open   ·   Free practice":
            d.Recovery!=0?"Recover together first":d.Level<2?"Reach level 2 with care":
            d.Need[0]<25?"Eat first   ·   25 food needed":
            d.Need[2]<PetLifeModel.TrainingCost?(m.CanSun?NeedSunlight:NeedSleep):
            d.Need[3]<40?"Low spirits   ·   Try a toy first":LessonCost;

        int trainingBonusKey=int.MinValue;
        string trainingBonusLabel,trainingReceipt,statReceipt;
        readonly long[] prePrizeStats=new long[4];
        void PrepareReceipt(){
            statReceipt="+"+(4*m.LastTrainingUnits)+" "+skills[skill];
            int sides=0;
            for(int i=0;i<4;i++)if(i!=skill && d.Stats[i]>prePrizeStats[i])sides++;
            for(int i=0;i<4;i++){
                long gain=d.Stats[i]-prePrizeStats[i];
                if(i==skill||gain==0)continue;
                statReceipt+="   +"+gain+" "+(sides>=2?skills[i].Substring(0,3):skills[i]);
            }
        }
        void TrainingBonusLine(float y){
            // Four independent slots. Show the first one to reopen, not a
            // midnight reset, and only refresh the label when its value changes.
            int left=m.TrainingXPLeft,seconds=left>0?0:m.TrainingXPWait;
            int key=left>0?left:WaitKey(seconds);
            if(key!=trainingBonusKey){
                trainingBonusKey=key;
                trainingBonusLabel=left>0?"+"+PetLifeModel.TrainingXP+" XP per win    ·    "+left+" of "+d.TrainingXPTime.Length+" left":
                    "Next XP bonus in "+WaitLabel(seconds);
            }
            ui.Text(trainingBonusLabel,195,y,14,left>0?Mint:Alloy,true);
        }
        void OpenTrainingCare(){
            // Use the same priority as ChooseLesson without setting a pending
            // lesson. The player tapped the cost strip, not a specific trial.
            returnToLesson=false;
            if(d.Recovery!=0||d.Level<2)Go(Page.Rest);
            else CareFor(d.Need[0]<25?0:2);
        }
        // All trials use the model's same cost. Cleanliness can never
        // gate a run and only loses up to what is left (0–3).
        void RunCosts(float top){
            ui.Box(16,top,358,48,18,DeckUI);
            float y=top+24;
            ui.Text("Per run",76,y,17,LabelUI,true);
            ui.Badge("bolt",142,y,28);
            ui.Text(TrainingCostLabel,166,y,17,LabelUI,true);
            ui.Badge("feed",202,y,28);
            ui.Text("4",226,y,17,LabelUI,true);
            ui.Line(249,y-10,249,y+10,1,EdgeUI);
            ui.Badge("wash",276,y,28);
            ui.Text("0–3",313,y,17,SubUI,true);
        }

        void Train(){
            bool classicLab=m.PracticeOnly&&!m.MiniLab;
            if(classicLab)PracticeShelf();
            else MiniShelf();
            if(page!=Page.Train||Top(classicLab?"Training":"Mini games"))return;
            if(HasRecords && RecordsButton())return;
            float y=classicLab?735:761;
            ui.Station(16,y,173,55,17,!m.CanTrain);
            ui.Badge("heart",66,y+27,28);
            ui.Text("Care",121,y+27,18,m.CanTrain?LabelUI:InkUI,true);
            if(Hit(16,y,173,55)){Go(Page.Rest);return;}
            if(m.Ready)EvolutionSeal("Evolve",201,y,173,55);
            else{
                ui.Station(201,y,173,55,17);
                ui.Badge("evolve",242,y+27,31);
                ui.Text(d.Stage==PetLifeModel.MaxStage?"My form":"Evolve",308,y+27,18,LabelUI,true);
            }
            if(Hit(201,y,173,55))Go(Page.Evolve);
            if(m.PracticeOnly&&d.Stage==PetLifeModel.MaxStage)Caption("Final form  ·  Crystals complete",814,Lilac);
        }
        void PracticeShelf(){
            if(p.Down&&p.In(65,178,266,200))drag=5;
            if(drag==5&&travel>=65){Soothe();drag=-1;}
            Wallet();
            py=376;factor=.82f;
            Card(18,402,354,47);
            Caption(GateText(),425,m.CanTrain?White:Gold);
            for(int i=0;i<4;i++){
                float x=18+181*(i%2),y=461+128*(i/2);
                var tint=ArcadeTones[i];
                ui.Station(x,y,172,116);
                const float mid=37;
                ui.Dot(x+37,y+mid,20,BaseUI);
                ui.Icon(m.CanTrain?marks[i]:"lock",x+37,y+mid,25,tint);
                ui.Text(d.Stats[i].ToString(),x+123,y+mid,23,LabelUI,true);
                ui.Text(skills[i],x+86,y+81,19,LabelUI,true);
                if(!Hit(x,y,172,116))continue;
                skill=i;returnToLesson=false;Go(Page.Map);
                return;
            }
        }
        void OpenLesson(){
            finishAt=0;original=d.Run?.Original??(skill==1 && lesson==m.CampaignFallback);
            if(skill==1){
                if((uint)lesson>=Rooms.Length || !Application.CanStreamedLevelBeLoaded(lesson+1)){
                    if(d.Run!=null)CloseAdTicket(true);Go(Page.Map);Say("Room unavailable. Energy returned.","creature_hm",false);
                }else Travel(lesson+1,Page.Slime);
            }else SetupExercise();
        }
        void Feedback(bool ok)=>React(ok?Act.Hit:Act.Miss);
        bool StartRun(){
            bool first=d.Run==null;
            if(m.Begin(skill,lesson,original)){if(first)ads?.Action();Sound("game_level_start",.36f);return true;}
            if(campaign)Travel(0,Page.Rest);else Go(Page.Rest);
            return false;
        }
        bool PlayHeader(){
            if(!d.Guided)TrainingTitle();
            if(finishAt>0)return false;
            if(Round("pause",37,47)||back){
                CancelInput();
                if(campaign&&!campaign.Owner.Paused)campaign.Owner.TogglePause();
                Go(Page.Pause);return true;
            }
            if(Round("rotate",352,47)){
                CancelInput();Sound("game_retry",.32f);
                if(campaign)RetryRoom();else {MetricRetry();SetupExercise();}
                return true;
            }
            return false;
        }
        void Footer(string label){
            ui.Box(21,753,348,56,15,BaseUI);
            ui.Text(label,195,781,14,LabelUI,true);
        }
        void TrainingNote(string label,float y,Color ink,float width=312){
            ui.Box(195-width*.5f,y-18,width,36,18,Alpha(Navy,.81f));
            ui.Text(label,195,y,15,ink,true);
        }
        void EndRun(int score=0){
            if(finishAt==0){
                if(!m.Win(arcadeScore:score))return;
                MetricEnd(true,"complete");
                finishAt=clock+.72f;
                if(!d.Run.Arcade)Sound("game_win");
            }
            if(clock<finishAt)return;
            if(m.MiniLab && !campaign){
                var run=d.Run;
                if(run.Arcade)gameRecord=run.ArcadeScore>GameBest(lesson);
                if(!m.Reward(-1,run.Id))return;
                gameWon=run.Arcade;campaignWon=false;original=run.Original;
                if(gameWon)SaveGameReceipt(run.ArcadeScore);
                Go(Page.Win);React(Act.Win);return;
            }
            if(campaign)Travel(0,Page.Bonus);else Go(Page.Bonus);
        }
        void Exercise(){
            if(PlayHeader())return;
            bool hints=d.Need[3]>=40 && (d.Wins<3||!m.Cleared(skill,lesson));
            exercise.Draw(ui,dt,p,hints,StartRun);
            px=exercise.X;py=exercise.Y;stretch=exercise.Stretch;factor=exercise.DisplayScale;turn=exercise.Tilt;visible=exercise.Visible;
            Footer(exercise.Won?"Beautiful!":d.Run==null?"First move starts the lesson":
                PriorClears>0?"Free retries   ·   Pause for original":"Retry for free");
            if(exercise.Won)EndRun();
        }
        void Slime(){
            var s=campaign.Slime;
            if(openingWon){FinishGlassRoom();return;}
            circuitArt?.DrawWaterGlass(ui);
            if(!DiveLost)BenchRails();
            if(d.Opening==4){HungryGlass();return;}
            if(UpdateReef()){
                if(Recalling && !PlayHeader())Footer("Flying back to the checkpoint");
                return;
            }
            if(trail!=null && !GlassLanding)ReadTrail();
            if(d.Guided){
                if(campaign.Owner.Completed && campaign.Matter.EscapedCount==32){
                    FinishGlassRoom();return;
                }
                DrawGlassLesson();
            }
            // Persist the last safe landing with the paid attempt, even
            // when the app is suspended halfway through the carriage ride.
            if(circuit && circuit.Tank && d.Run!=null &&
                (circuit.Tank.AirStop!=d.Run.AirStop || fieldDirtyAt==d.Revision)){
                d.Run.AirStop=circuit.Tank.AirStop;
                m.Save();
            }
            fieldDirtyAt=-1;
            if(!campaign.Owner.Completed && PlayHeader())return;
            if(GlassLanding){ShowGlassDrop();return;}
            if(campaign.Owner.Completed&&!d.Guided)TrainingTitle();
            if(campaign.Owner.Completed&&campaign.Matter.EscapedCount==32){
                Footer("All the way through!");EndRun();return;
            }
            if(campaign.Owner.Lost){
                if(Button("Try again",53,720,284,60,Mint))RetryRoom();
                return;
            }
            if(ReadRecall()){
                Footer(Recalling?"Flying back to the checkpoint":"Keep holding to fly back");
                if(Pool.HoldingRecall)Meter(98,794,194,recallHeld/RecallSeconds,Lilac,5);
                return;
            }
            if(Offers && ReadBoostOffer())return;
            var pos=ui.Pixel(p.X,p.Y);
            if(p.Down&&p.Y>80&&p.Y<750){
                s.PetExtraSpeed=MaxJumpBonus;
                s.PetJumpScale=JumpScale(d.Parasites);
                campaign.BeginPointer(pos);
            }
            if(s.Pulling){
                campaign.MovePointer(pos);
                if(p.Up){
                    if(!d.Guided && s.Anchored&&s.PullVector.magnitude>=COgheSlimeControl.DeadZone&&d.Run==null&&!StartRun()){
                        campaign.CancelPointer();return;
                    }
                    campaign.EndPointer(pos);
                }
            }
            if(circuit && circuit.Free)FreeStatus();
            else if(d.Guided)GlassLessonFooter();
            else if(reef.Warning>0)Footer("Jump away from the fish!");
            else if(laserIndex>=0 && laserSeconds<LaserDelay)Footer("Laser!   Jump before it fires");
            else if(laserIndex>=0)Footer("Shield held!   Jump to the next pad");
            else if(time<reefUntil)Footer(reefNote);
            else if(circuit && circuit.Tank && circuit.Tank.Notice!=null)Footer(circuit.Tank.Notice);
            else if(SeekingPad && circuit.Tank)Footer(circuit.Tank.Hint(circuit));
            else if(SeekingPad)Footer($"Land on the amber pad   ·   {circuit.Pressed+1} / {circuit.Points.Length}");
            else if(d.Parasites>0)Footer("Shorter jumps   ·   Find a pill or bathe");
            else Footer(s.Pulling?"Release to spring!":s.Flying?"Catch the next surface":s.Cancels>1?"Pull farther, then release":
                trail?.Complete==true?"All stars caught   ·   Find the exit":lesson>=10?"Follow the light to the exit":RoomTips[lesson]);
        }
        void Pause(){
            ui.Shade(.72f);Title("Take a breath",225);
            if(d.Guided){GlassPause();return;}
            Caption("Retries cost no extra energy.",303);
            if(Button("Continue",45,390,300,61,AquaUI)||back){
                if(campaign&&campaign.Owner.Paused&&!Recalling)campaign.Owner.TogglePause();
                Go(campaign?Page.Slime:Page.Exercise);return;
            }
            if(Button("Leave lesson",45,469,300,58)){
                if(d.Run!=null)CloseAdTicket();
                if(campaign)Travel(0,Page.Map);else Go(Page.Map);
                return;
            }
            if(PriorClears>0){
                if(Button("Play original",45,548,300,58)){RestartPractice();return;}
                Caption(skill==1?(m.CampaignXP(lesson,true)>0?"Review   ·   +"+m.CampaignXP(lesson,true)+" XP   ·   Rank saved":"Practice   ·   No XP or rank change"):"Same rewards   ·   Rank stays here",637);
            }
            if(d.Parasites>0 && campaign && Button("Leave for a bath",45,660,300,55,AquaUI)){
                if(d.Run!=null && !CloseAdTicket())return;
                Travel(0,Page.Bath);return;
            }
            if(d.Run!=null)Caption("Leaving ends this attempt.",d.Parasites>0 && campaign?748:695,Gold);
        }
        void Bonus(){
            var run=d.Run;if(run==null){Go(Page.Home);return;}
            if(run.Campaign){CollectCampaign(run);return;}
            Title("One last move");TrainingNote("Add a point to a second skill",97,White,254);
            factor=.99f;py=401;
            int col=0;
            for(int i=0;i<4;i++)if(i!=skill){
                float x=17+120*col++;
                bool enabled=!run.Paired||i==run.Bonus;
                if(enabled)ui.Station(x,456,115,85,17,bonus==i);
                else Card(x,456,115,85);
                ui.Icon(enabled?marks[i]:"lock",x+57,481,27,!enabled?Dim:bonus==i?InkUI:ArcadeTones[i]);
                ui.Text(skills[i],x+57,515,15,!enabled?Dim:bonus==i?InkUI:LabelUI,true);
                if(i==bonus){
                    ui.Dot(x+95,474,11,InkUI);
                    ui.Icon("check",x+95,474,15,White);
                }
                if(enabled&&Hit(x,456,115,85)){drag=1;bonus=i;hold=0;}
            }
            TrainingNote(bonus==0?"Press to push":bonus==1?"Hold for a leap":bonus==2?"Charge an ink star":"Hold a steady rhythm",602,ArcadeTones[bonus],228);
            if(p.Down&&p.In(40,644,310,114))drag=2;
            if(drag==2&&p.Held){
                hold+=dt;
                float a=Clamp01(hold/1.35f);
                stretch=1-.2f*a;turn=bonus==0?-13*a:bonus==3?Sin(a*12)*9:0;
                if(bonus==1)py-=65*a;
                if(bonus==2)ui.Icon("star",195,364,110*a,Lilac);
                Meter(71,725,248,a,tones[bonus],10);
                if(!d.Reduced)BonusCharge(a,ArcadeTones[bonus]);
                if(a==1){
                    if(run.Arcade)gameRecord=run.ArcadeScore>GameBest(lesson);
                    System.Array.Copy(d.Stats,prePrizeStats,4);
                }
                int priorDrops=d.Drops;
                if(a==1&&m.Reward(bonus,run.Id)){
                    MetricDrops("training",d.Drops-priorDrops);
                    RecordAdWin(run);
                    campaignWon=false;PrepareReceipt();
                    trainingReceipt=m.LastTrainingXP>0?"+"+m.LastTrainingXP+" XP":null;
                    claimed=bonus;original=run.Original;gameWon=run.Arcade;
                    if(gameWon)SaveGameReceipt(run.ArcadeScore);
                    Go(Page.Win);Sound("creature_tada");React(Act.Win);return;
                }
            }else if(!p.Held)hold=0;
            ui.Station(53,649,284,62,17,true);
            ui.Text("Hold for +1",195,680,19,InkUI,true);
            TrainingNote(run.Paired?"Paired lesson":"Default  ·  "+skills[run.Bonus],785,White,218);
        }
        void Win(){
            if(campaignWon){CampaignVictory();return;}
            Title(gameWon?GameName:WinHeading(),63);factor=1.08f;py=450;
            TrainingNote(gameWon?gameResult:original?"Original   ·   Rank saved":PendingRank[Clamp(m.Clears(skill,lesson)-1,0,4)],113,ArcadeTones[skill]);
            if(!d.Reduced){
                PracticeLight.Flare(ui,94,306,(clock-.03f)/.83f,ArcadeTones[skill],true);
                PracticeLight.Flare(ui,296,289,(clock-.17f)/.83f,Gold,true);
            }
            if(gameWon)TrainingNote(gamePoints,157,HoneyUI,218);
            if(m.MiniLab){
                TrainingNote("Free practice   ·   Session only",548,SignalUI);
                if(Button("Choose challenge",37,618,316,60,AquaUI))Go(gameWon?Page.GamePath:Page.Map);
                else if(Button("All mini games",37,696,316,56))Go(Page.Train);
                return;
            }
            if(d.Paced && d.Stage<PetLifeModel.MaxStage){
                GrowthLabels();
                ui.Station(22,468,346,185);
                ui.Text(growthLabel,195,490,16,SignalUI,true);
            }else ui.Station(22,494,346,159);
            ui.Text(statReceipt,195,522,Min(18,535f/Max(1,statReceipt.Length)),LabelUI,true);
            // The quota can change while this screen is open. Use only the
            // committed payout, including a claim resumed after relaunch.
            bool xp=trainingReceipt!=null;
            int columns=1+(d.Stage<PetLifeModel.MaxStage?1:0)+(xp?1:0);
            int units=m.LastTrainingUnits*(receiptDoubled?2:1);
            float drop=195-(columns-1)*55;
            PrizeBadge("drop",drop-18,31,.11f,AquaUI);
            ui.Text("+"+(5*units),drop+15,566,20,LabelUI,true);
            if(d.Stage<PetLifeModel.MaxStage){
                PrizeBadge("crystal",drop+92,32,.23f,Lilac);
                ui.Text("+"+units,drop+125,566,20,LabelUI,true);
            }
            if(xp){
                float chip=390-drop;
                ui.Box(chip-39,550,78,32,16,AquaUI);
                ui.Text(trainingReceipt,chip,566,16,InkUI,true);
            }
            if(CanOfferReward(RewardSlot.Training)){
                string offer=m.BonusCrystals>0?"Video ad   ·   2× Drops & Crystals":"Video ad   ·   2× Drops";
                if(VideoButton(offer,37,602,316,51)){StartReward(RewardSlot.Training);return;}
            }else{
                ui.Line(50,597,340,597,1,EdgeUI);
                ui.Text(receiptDoubled?"Double loot collected!":"Wallet    "+d.Drops+" Drops    "+d.Crystals+" Crystals",195,622,15,SignalUI,true);
            }
            if(m.PracticeOnly){
                if(Button("Choose lesson",37,687,316,60,AquaUI)){Go(Page.Map);return;}
                if(Button("Change skill",37,757,316,53))Go(Page.Train);
                return;
            }
            TrainingContinue();
        }
    }
}
