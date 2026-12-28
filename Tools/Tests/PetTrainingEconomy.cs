// Headless play through the same actions as a normal save, using a test clock.
// The three opening glass rooms count as one win. All launches succeed here.
// Simulate two visits per real day. A completed sleep advances the pet day.
using System;
using System.Globalization;
using System.Linq;
using AlienPet.Abyss;

sealed class PetTrainingEconomy {
    const int Hour=3600;
    readonly PetLifeModel m;
    PetState d=>m.Data;
    long now=1000000;
    const int OpeningWins=11; // introductory set + C04–06 + seven drills
    int wins=OpeningWins,trainingXP=14,sun,naps,campaignXP=105,drills;
    static void Require(bool ok,string action){
        if(!ok)throw new InvalidOperationException(action);
    }

    PetTrainingEconomy(){
        m=new PetLifeModel(null,()=>now,"0123456789abcdef0123456789abcdef");
        d.Age=4;
        Require(m.StartGlassStory(),"start");
        for(int j=0;j<3;j++)Require(m.CompleteGlassRoom(j),"glass");
        Require(m.NoticeHunger()&&m.Feed(0),"apple");
        Bath();
        Require(m.Play(0)&&m.Evolve(),"E1");
        Require(m.Begin(1,3)&&m.Win()&&m.Reward()&&m.LastTrainingXP==0,"fourth room");
        Require(m.Begin(0)&&m.Win()&&m.Reward()&&m.LastTrainingXP==2,"strength");
        for(int k=0;k<2;k++)
            Require(!m.Ready&&m.BeginArcade(k+1,0)&&m.Win()&&m.Reward(),"explore during E1");
        Require(!m.Ready && d.Wins==4 && d.XP==57 && m.Goal.XP==125,"old E2 was too early");
        for(int i=4;i<=5;i++)Require(m.Begin(1,i)&&m.Win()&&m.Reward(),"second and third E1 rooms");
        for(int i=0;i<4;i++)Require(m.BeginArcade(i,0)&&m.Win()&&m.Reward(),"four sports");
        Care();
        Require(!m.Ready && d.XP>=125 && m.Sleep(),"first nap");
        Advance(m.Remaining);
        Require(m.Ready&&m.Evolve(),"E2");
        Require(d.Stage==2&&d.XP>=125&&d.Need[2]==100&&m.TrainingXPLeft==4&&m.SunLeft==30,
                "unexpected opening balance");
    }
    void Advance(int seconds){
        now+=seconds;
        m.Tick();
        Require(!d.Sleeping&&d.Recovery==0,"incomplete nap or neglected pet");
    }
    void Bath(){
        for(int s=0;s<3;s++)for(int j=0;j<(s==2?2:3);j++)Require(m.Wash(s,j),"wash");
    }
    void Care(){
        while(d.Need[0]<75)Require(m.Feed(0),"free food");
        if(d.Need[1]<75)Bath();
        while(d.Need[3]<75)Require(m.Play(0),"free toy");
    }
    void Sun(){
        double before=d.Need[2],left=m.SunLeft;
        Require(m.CanSun&&m.Sunbathe(12)&&d.Need[2]>before,"sun");
        double gain=d.Need[2]-before;
        Require(left==30&&m.SunLeft==0&&Math.Abs(Math.Min(30,100-before)-gain)<1e-6,"sun quota");
        sun++;
    }
    void Nap(){
        Require(m.CanStartSleep&&m.Sleep(),"sleep");
        naps++;
    }
    void Win(bool campaign=false){
        if(campaign){
            int next=m.NextCampaign;
            if(m.Unlocked(1,next)){
                long old=m.Total;
                long xp=d.XP;
                int amount=m.CampaignXP(next),gems=d.Crystals,coins=d.Drops;
                Require(amount>0 && m.Begin(1,next) && m.Win() && m.Reward(),"room");
                Require(d.XP-xp==amount && m.Total==old && d.Crystals==gems && d.Drops==coins,"campaign XP");
                campaignXP+=amount;wins++;return;
            }
        }
        long before=d.XP;
        int expected=m.TrainingXPLeft>0?2:0;
        double energy=d.Need[2];
        Require(m.CanTrain&&m.BeginArcade(drills++%4,0)&&m.Win()&&m.Reward(),"training");
        Require(d.XP-before==expected&&m.LastTrainingXP==expected&&d.Need[2]==energy-6,"reward");
        trainingXP+=m.LastTrainingXP;
        wins++;
    }

    // Trace play until a new round is impossible even after using the entire
    // sunlight session and as many free apples as necessary. A nap restores
    // energy and sunlight access, preserving the real-time training XP cap.
    void Session(bool fresh){
        if(fresh){
            Advance(24*Hour-m.SleepSeconds);
            Nap();
            Advance(m.Remaining);
            Care();
        }
        void Row(string action){
            Console.WriteLine($"{(fresh?"rested":"after_E2")},{action},{wins-OpeningWins},{d.Need[2]:0.###},"+
                $"{trainingXP},{d.XP-trainingXP-campaignXP},{m.SunLeft:0.###},{m.TrainingXPLeft},{(m.CanTrain?1:0)}");
        }
        Row("start");
        while(true){
            Require(wins<OpeningWins+23,"unbounded session");
            if(d.Need[0]<25){Require(m.Feed(0),"apple");Row("apple");}
            if(m.CanTrain){Win();Row("win");}
            else if(m.CanSun){Sun();Row("sun");}
            else break;
        }
        Require(d.Need[2]<6&&m.SunLeft==0&&!m.Begin(0),"expected a break");
        Require(wins-OpeningWins==21&&trainingXP==22,"unexpected continuous session length");
        int day=d.PetDay;
        Nap();
        Advance(m.Remaining);
        Require(m.CanTrain&&d.Need[2]==100&&d.PetDay==day+1&&m.SunLeft==30&&m.TrainingXPLeft==0,"nap reset");
        Row("nap");
    }

    // Whenever energy is the last missing requirement, spend sun and wait for
    // the next visit if necessary. Never burn the energy bank on an extra win.
    bool AwaitingEvolution(){
        var g=m.Goal;
        if(m.NeedsCampaign||d.Wins<g.Fresh||d.XP<g.XP||m.Total<g.Total||d.Stats.Min()<g.Min)return false;
        if(d.PetDay<m.NextMoltDay)return true;
        if(d.Need.Min()<60)Care();
        while(d.Need[2]<60&&m.CanSun)Sun();
        if(d.Need[2]<60)return true;
        Require(m.Ready&&m.Evolve(),"evolution");
        return false;
    }
    enum SleepPlan { Nightly,EveryVisit,Never }
    void Simulate(int target,SleepPlan plan){
        var days=new int[PetLifeModel.MaxStage+1];
        int missed=0;
        for(int day=1;day<=365&&d.Stage<PetLifeModel.MaxStage;day++){
            int today=0;
            for(int visit=1;visit<=2&&d.Stage<PetLifeModel.MaxStage;visit++){
                if(day>1||visit>1)Advance(12*Hour);
                Care();
                int goal=visit*target/2;
                while(d.Stage<PetLifeModel.MaxStage){
                    int stage=d.Stage;
                    if(AwaitingEvolution())break;
                    if(d.Stage>stage)days[d.Stage]=day;
                    if(d.Stage==PetLifeModel.MaxStage||today>=goal)break;
                    if(d.Need[2]<6&&m.CanSun)Sun();
                    if(!m.CanTrain){
                        Require(d.Need[2]<6&&m.SunLeft==0,"unexplained training gate");
                        break;
                    }
                    Win(wins%2==1);
                    Advance(60);
                    today++;
                }
                if(d.Stage<PetLifeModel.MaxStage&&(plan==SleepPlan.EveryVisit||plan==SleepPlan.Nightly&&visit==2))Nap();
            }
            if(d.Stage<PetLifeModel.MaxStage&&today<target)missed++;
        }
        // Control group. Zero in an evolution column means never reached.
        if(plan==SleepPlan.Never)
            Require(d.Stage==2&&d.PetDay==2&&naps==0&&sun==1&&m.SunLeft==0&&!m.CanTrain,"day advanced without sleep");
        else Require(d.Stage==10&&days[10]>days[9]&&d.PetDay==naps+2,"no free path to E10");
        if(target==4&&plan==SleepPlan.Nightly)
            Require(days[9]>=90 && days[10]<=180 && campaignXP>d.XP*.55,"four wins per day drifted");
        Console.WriteLine($"{target},{plan},{days[3]},{days[6]},{days[9]},{days[10]},{wins},"+
            $"{d.XP-trainingXP-campaignXP},{trainingXP},{campaignXP},{sun},{naps},{missed}");
    }
    public static void Main(string[] args){
        CultureInfo.CurrentCulture=CultureInfo.InvariantCulture;
        if(args.Length==1&&args[0]=="--session"){
            Console.WriteLine("scenario,action,wins,energy,training_xp,care_xp,sun_left,bonus_left,can_play");
            new PetTrainingEconomy().Session(false);
            new PetTrainingEconomy().Session(true);
            return;
        }
        Require(args.Length==0,"expected no arguments or --session");
        Console.WriteLine("target_wins_per_day,nap_plan,E3_day,E6_day,E9_day,E10_day,wins,care_xp,training_xp,campaign_xp,sun_actions_after_E2,naps,days_below_target_before_E10");
        foreach(int plays in new[]{2,4,6,8,12})
            foreach(SleepPlan plan in Enum.GetValues(typeof(SleepPlan)))
                new PetTrainingEconomy().Simulate(plays,plan);
    }
}
