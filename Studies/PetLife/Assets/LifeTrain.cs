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
        string GateText()=>d.Recovery!=0?"Recover together first":d.Level<2?"Reach level 2 with care":
            d.Need[0]<25?"Eat first   ·   25 food needed":d.Need[2]<12?"Rest first   ·   12 energy needed":
            d.Need[3]<40?"Low spirits   ·   Try a toy first":"First move costs 12 energy & 4 food";
        void Train(){
            if(Top("Training bay"))return;
            if(p.Down&&p.In(65,178,266,200))drag=5;
            if(drag==5&&travel>=65){Soothe();drag=-1;}
            Wallet();py=376;factor=.82f;
            Card(18,402,354,47);
            Caption(GateText(),425,m.CanTrain?White:Gold);
            for(int i=0;i<4;i++){
                float x=18+181*(i%2),y=461+128*(i/2);
                Card(x,y,172,116);
                ui.Icon(m.CanTrain?marks[i]:"lock",x+37,y+35,31,tones[i]);
                ui.Text(d.Stats[i].ToString(),x+130,y+35,23,tones[i],true);
                ui.Text(skills[i],x+86,y+81,18,White,true);
                if(!Hit(x,y,172,116))continue;
                skill=i;returnToLesson=false;Go(Page.Map);
                return;
            }
            if(Button("Care",38,735,148,54))Go(Page.Rest);
            if(Button("Evolve",204,735,148,54,m.Ready?Lilac:default))Go(Page.Evolve);
            if(d.Stage==9)Caption("Final form  ·  Crystals complete",814,Lilac);
        }
        void OpenLesson(){
            finishAt=0;original=d.Run?.Original??false;
            if(skill==1&&lesson<7){
                if(!Application.CanStreamedLevelBeLoaded(lesson+1)){
                    if(d.Run!=null)m.Refund();Go(Page.Map);Say("Room unavailable. Energy returned.","creature_hm",false);
                }else Travel(lesson+1,Page.Slime);
            }else SetupExercise();
        }
        void Feedback(bool ok){React(ok?Act.Hit:Act.Miss);Sound(ok?"creature_pop":"creature_hm",.43f);}
        bool StartRun(){
            if(m.Begin(skill,lesson,original)){Sound("game_level_start",.36f);return true;}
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
                if(campaign)RetryRoom();else SetupExercise();
                return true;
            }
            return false;
        }
        void Footer(string label){
            Card(21,753,348,56);
            ui.Text(label,195,781,14,White,true);
        }
        void EndRun(){
            if(finishAt==0){
                if(!m.Win())return;
                finishAt=clock+.72f;Sound("game_win");
            }
            if(clock<finishAt)return;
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
            BenchRails();
            if(d.Opening==4){HungryGlass();return;}
            if(d.Guided){
                if(campaign.Owner.Completed && campaign.Matter.EscapedCount==32){
                    FinishGlassRoom();return;
                }
                DrawGlassLesson();
            }
            if(trail!=null)ReadTrail();
            if(!campaign.Owner.Completed && PlayHeader())return;
            if(campaign.Owner.Completed&&!d.Guided)TrainingTitle();
            if(campaign.Owner.Completed&&campaign.Matter.EscapedCount==32){
                if(trail!=null && !trail.Complete){FinishTrail();return;}
                Footer("All the way through!");EndRun();return;
            }
            if(campaign.Owner.Lost){
                if(Button("Try again",53,720,284,60,Mint))RetryRoom();
                return;
            }
            var pos=ui.Pixel(p.X,p.Y);
            if(p.Down&&p.Y>80&&p.Y<750)campaign.BeginPointer(pos);
            if(s.Pulling){
                campaign.MovePointer(pos);
                if(p.Up){
                    if(!d.Guided && s.Anchored&&s.PullVector.magnitude>=COgheSlimeControl.DeadZone&&d.Run==null&&!StartRun()){
                        campaign.CancelPointer();return;
                    }
                    campaign.EndPointer(pos);
                }
            }
            if(d.Guided)GlassLessonFooter();
            else if(trail!=null && !trail.Complete)TrailCounter();
            else Footer(s.Pulling?"Release to spring!":s.Flying?"Catch the next surface":s.Cancels>1?"Pull farther, then release":
                trail==null?RoomTips[lesson]:"All stars caught   ·   Find the exit");
        }
        void Pause(){
            ui.Shade(.92f);Title("Take a breath",225);
            if(d.Guided){GlassPause();return;}
            Caption("Retries cost no extra energy.",303);
            if(Button("Continue",45,390,300,61,Mint)||back){
                if(campaign&&campaign.Owner.Paused)campaign.Owner.TogglePause();
                Go(campaign?Page.Slime:Page.Exercise);return;
            }
            if(Button("Leave lesson",45,469,300,58)){
                if(d.Run!=null)m.Abandon();
                if(campaign)Travel(0,Page.Map);else Go(Page.Map);
                return;
            }
            if(PriorClears>0){
                if(Button("Play original",45,548,300,58,Lilac)){RestartPractice();return;}
                Caption("Same rewards   ·   Rank stays here",637);
            }
            if(d.Run!=null)Caption("Leaving ends this attempt.",695,Gold);
        }
        void Bonus(){
            var run=d.Run;if(run==null){Go(Page.Home);return;}
            Title("One last move");Caption("Add a point to a second skill",97);
            factor=.87f;py=401;
            int col=0;
            for(int i=0;i<4;i++)if(i!=skill){
                float x=17+120*col++;
                bool enabled=!run.Paired||i==run.Bonus;
                ui.Plate(x,456,115,85,20,bonus==i?tones[i]:Rim,Panel);
                ui.Icon(enabled?marks[i]:"lock",x+57,480,23,enabled?tones[i]:Dim);
                ui.Text(skills[i],x+57,515,14,enabled?White:Dim,true);
                if(enabled&&Hit(x,456,115,85)){drag=1;bonus=i;hold=0;}
            }
            Caption(bonus==0?"Press to push":bonus==1?"Hold for a leap":bonus==2?"Charge an ink star":"Hold a steady rhythm",602,tones[bonus]);
            if(p.Down&&p.In(40,644,310,114))drag=2;
            if(drag==2&&p.Held){
                hold+=dt;
                float a=Clamp01(hold/1.35f);
                stretch=1-.2f*a;turn=bonus==0?-13*a:bonus==3?Sin(a*12)*9:0;
                if(bonus==1)py-=65*a;
                if(bonus==2)ui.Icon("star",195,364,110*a,Lilac);
                Meter(71,725,248,a,tones[bonus],10);
                if(a==1&&m.Reward(bonus,run.Id)){
                    claimed=bonus;original=run.Original;Go(Page.Win);Sound("creature_tada");React(Act.Win);return;
                }
            }else if(!p.Held)hold=0;
            ui.Plate(53,649,284,62,25,Rim,tones[bonus]);ui.Text("Hold for +1",195,680,18,Navy,true);
            Caption(run.Paired?"Paired lesson":"Default  ·  "+skills[run.Bonus],785);
        }
        void Win(){
            Title("Great work!",63);factor=.97f;py=450;
            Caption(original?"Original   ·   Rank saved":PendingRank[Clamp(m.Clears(skill,lesson)-1,0,4)],113,tones[skill]);
            Stars(195,302,Repeat(clock*.6f,1),Gold);
            Card(23,494,344,155);Caption("+4 "+skills[skill]+"    +1 "+skills[claimed],538,White);
            Caption(d.Stage<9?"+5 Drops      +1 Crystal":"+5 Drops",583,Gold);
            Caption("Wallet    "+d.Drops+" Drops    "+d.Crystals+" Crystals",618);
            if(FirstSteps){
                var target=NextStep();
                if(Button(NextLabel(target),37,687,316,60,Mint)){FollowStep(target);return;}
                if(target==Page.Train && Starter()<0){
                    if(Button("Home",37,757,316,53))Go(Page.Home);
                    return;
                }
            }else if(Button(m.Ready?"Evolve":"Home",37,687,316,60,Mint)){Go(m.Ready?Page.Evolve:Page.Home);return;}
            if(Button("More training",37,757,316,53))Go(Page.Train);
        }
    }
}
