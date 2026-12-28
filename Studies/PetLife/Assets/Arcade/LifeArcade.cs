using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using static UnityEngine.Mathf;
using static AlienPet.Abyss.PetUI;

namespace AlienPet.Abyss
{
    public sealed partial class LifeGame
    {
        // The preview occupies its own session. Returning to the story creates
        // the ordinary model from disk and never copies these scores into it.
        static bool leftArcade;
        static bool LaunchArcade(){
            if(leftArcade)return false;
#if UNITY_IOS && PET_ARCADE_LAB
            return true;
#elif UNITY_STANDALONE_OSX
            return Array.IndexOf(Environment.GetCommandLineArgs(),"-pet-arcade")>=0;
#else
            return false;
#endif
        }

        static readonly string[] ArcadeNames={"Smash Lab","Candy Vault","Living Bridge","Bubble Dive"};
        static readonly string[] ArcadeText={"Squash & smash","Pull & spring","Stretch a path","Glide & squeeze"};
        static readonly Color[] ArcadeTones={C(0xffac80),C(0x7cf5c6),C(0xd4adff),C(0x70deff)};
        readonly int[] arcadeBest=new int[4];
        PetArcade arcade;
        bool arcadePaused;
        int arcadeIndex,arcadeSeed,arcadeTier=-1;
        bool ArcadeSummary=>arcadePaused||(arcadeTier<0 && arcadeClear>.84f);
        float arcadeClear,arcadeGlow;
        bool arcadeRecord;
        string arcadeReadout,arcadePoints;
        int lastProgress=-1,lastScore=-1;

        static PetArcade MakeArcade(int index,int seed,int tier=-1)=>index switch{
            0=>new SmashLab(seed,tier),1=>new CandyVault(seed,tier),2=>new LivingBridge(seed,tier),
            3=>new BubbleDive(seed,tier),_=>throw new ArgumentOutOfRangeException(nameof(index))
        };
        void OpenArcade(int index,int seed,int tier=-1){
            StartArcadeSound();
            lastScore=lastProgress=-1;
            arcadeIndex=index;
            arcadeSeed=seed;
            arcadeTier=tier;
            arcade=tier>=0 && index==1 && Reflex?AgilityArcades.Create(agilityGame,seed,tier):MakeArcade(index,seed,tier);
            if(tier>=0)arcade.Pay=StartArcadeRun;
            arcade.Reduced=d.Reduced;
            arcade.Feedback=ArcadeCue;
            arcadePaused=false;arcadeClear=arcadeGlow=0;
            ResetAct();
            ArcadeCue("click");
        }
        void PauseArcade(){
            if(page!=Page.Arcade||arcade==null||arcade.Won)return;
            arcade.Cancel();
            arcadePaused=true;
        }
        void PickArcade(){
            arcade?.Cancel();
            arcade=null;
            arcadeTier=-1;
            arcadePaused=false;
            ResetAct();
        }

        void ArcadeActing(ref Pose q){
            if(arcade==null){
                q.up=-.28f+.17f*Sin(time*.89f);
                q.gaze=.55f*Sin(time*1.6f);
                q.smile+=.35f;
                return;
            }
            q.gaze=arcade.Look;q.up=arcade.LookUp;
            q.focus+=.6f*Clamp01(Abs(arcade.Stretch-1)*3);
            q.gape+=Clamp01((arcade.Stretch-1)*1.35f);
            q.cheeks+=Clamp01((1-arcade.Stretch)*2);
            if(arcade.Won)q.Beam(.6f);
        }

        void ArcadeVolume(){
            float x=349,y=43;
            ui.Enamel(x-23,y-23,46,46,23,IvoryUI);
            ui.Icon("note",x,y,21,d.Sound?InkUI:Teal);
            if(!d.Sound)ui.Line(x-12,y-12,x+12,y+12,2.4f,InkUI);
            if(!p.Down||!p.In(x-26,y-26,52,52))return;
            p=default;
            d.Sound=!d.Sound;
            if(arcadeTier>=0)m.Save();
            if(d.Sound){
                if(qa==null)PlayMusic();
                ArcadeCue("link");
            }else{
                music.Stop();voice.Stop();QuietArcade();
            }
        }
        void ArcadeRoom(){
            if(arcade==null){ArcadeLobby();return;}
            if(ArcadeSummary){ArcadePanel();return;}
            if(!arcade.Won){
                if(Round("pause",41,43)||back){PauseArcade();return;}
                ArcadeVolume();
                if(p.Down&&p.In(109,783,172,53)){MetricRetry();OpenArcade(arcadeIndex,arcadeSeed,arcadeTier);return;}
                if(p.Down&&(p.Y<134||p.Y>724))p=default;
                arcade.Step(dt,p);
                if(page!=Page.Arcade)return;
                if(arcade.Won){
                    arcadeRecord=arcade.Score>arcadeBest[arcadeIndex];
                    if(arcadeRecord)arcadeBest[arcadeIndex]=arcade.Score;
                    ArcadeCue("cheer");
                    React(Act.Win);
                }
            }
            if(arcade.Won)arcadeClear+=dt;
            arcadeGlow=Max(0,arcadeGlow-dt*2.5f);
            px=arcade.X;py=arcade.Y;factor=arcade.Size;turn=arcade.Tilt;stretch=arcade.Stretch;
            arcade.Paint(ui);
            var tone=ArcadeTones[arcadeIndex];
            Title(arcadeTier>=0?GameName:ArcadeNames[arcadeIndex],42);
            Card(18,80,354,47);
            if(lastProgress!=arcade.Progress){
                lastProgress=arcade.Progress;arcadeReadout=lastProgress+" / "+arcade.Goal;
            }
            if(lastScore!=arcade.Score){lastScore=arcade.Score;arcadePoints=lastScore.ToString();}
            ui.Text(arcadeReadout,62,103,15,tone,true);
            Meter(99,100,145,arcade.Progress/(float)Max(arcade.Goal,1),tone);
            ui.Badge("star",273,103,23+(d.Reduced?0:6*arcadeGlow));
            ui.Text(arcadePoints,323,103,17,White,true);
            arcade.DrawAward(ui,dt);
            string hint=arcade.Won?"Beautiful!":arcade.Hint??"";
            ui.Enamel(15,729,360,48,22,IvoryUI);
            ui.Text(hint,195,752,Min(15,590f/Max(1,hint.Length)),InkUI,true);
            if(!arcade.Won){
                ui.Enamel(109,787,172,46,22,IvoryUI);
                ui.Icon("rotate",156,810,18,Teal);
                ui.Text("Restart",206,810,15,InkUI,true);
            }
            if(arcadeTier>=0&&arcade.Won)EndRun(arcade.Score);
        }
        void ArcadePanel(){
            bool won=arcade.Won;
            var tone=ArcadeTones[arcadeIndex];
            px=195;py=345;factor=.97f;
            Title(arcadeTier>=0?GameName:ArcadeNames[arcadeIndex],76);
            if(won){
                TrainingNote(arcadeRecord?"New best!":"Great work!",128,HoneyUI,186);
                if(!d.Reduced)for(int j=0;j<12;j++){
                    float a=Repeat(.19f*j+arcadeClear*.55f,1);
                    float x=195+(j%2==0?1:-1)*(81+53*Sin(j*5.42f+a)*Sin(j*5.42f+a));
                    ui.Icon(j%3==0?"heart":"spark",x,348-173*a,14+6*Sin(a*PI),Alpha(tone,Sin(PI*a)));
                }
            }else TrainingNote(arcadeTier<0?"Paused":GameGoal(arcadeTier),128,tone,225);
            ui.Enamel(46,382,298,93,25,IvoryUI);
            ui.Badge("star",106,414,36);
            ui.Text(arcade.Score+" points",219,413,22,InkUI,true);
            string status=m.MiniLab?"Free practice":arcadeTier<0?"Session best    "+arcadeBest[arcadeIndex]:
                d.Run==null?FirstMoveCost:"Retry for free. Leaving ends this run.";
            ui.Text(status,195,452,14,Teal,true);
            if(Button(won?"Play again":"Continue",44,516,302,63,AquaUI)){
                if(won)OpenArcade(arcadeIndex,arcadeSeed+1);
                else arcadePaused=false;
                return;
            }
            if(Button(won?"Next game":"Restart",44,598,302,59)){
                if(!won)MetricRetry();
                OpenArcade(won?(arcadeIndex+1)%4:arcadeIndex,won?0:arcadeSeed,arcadeTier);
                return;
            }
            if(Button(arcadeTier<0?"All games":"Leave lesson",44,680,302,59)||back){
                if(arcadeTier>=0){
                    if(d.Run!=null&&!CloseAdTicket())return;
                    Go(Page.GamePath);
                }
                PickArcade();
            }
        }
        void ArcadeLobby(){
            px=195;py=293;factor=.94f;
            ArcadeVolume();
            Title("Play Lab");
            if(Hit(101,124,188,184)){
                React(Act.Joy);ArcadeCue("pet");
            }
            for(int i=0;i<4;i++){
                float x=18+(i%2)*182,y=337+(i/2)*176;
                PracticeTile(i,x,y,172,164);
                if(Hit(x,y,172,164)){OpenArcade(i,0);return;}
            }
            TrainingNote("Free play   ·   No energy cost",716,Mint,254);
            // Rehearse the opening on a disposable profile, even after the real
            // household has cleared it. “Pet Life” still resumes the saved pet.
            bool preview=Button("Intro + Glass",18,752,172,54,Mint);
            if(preview||Button("Pet Life",200,752,172,54)){
                leftArcade=true;
                loading=true;m=preview?new PetLifeModel():null;next=null;
                SceneManager.LoadScene(0);
            }
        }
    }
}
