// Headless play through the same actions as a normal save, using a test clock.
// The three opening glass rooms count as one win. All launches succeed here.
// Time advances between visits, including the eleven hours after a full nap.
using System;
using System.Globalization;
using System.Linq;
using AlienPet.Abyss;

sealed class PetTrainingEconomy {
    const int Hour=3600;
    readonly PetLifeModel m;
    PetState d=>m.Data;
    long now=1000000;
    int wins=3,trainingXP,sun,naps;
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
        Require(m.Begin(0)&&m.Win()&&m.Reward()&&m.LastTrainingXP==0,"strength");
        Require(m.Sunbathe(12)&&m.Evolve(),"E2");
        // Both opening evolutions occur during the ten-minute decay grace.
        Advance(600);
        Require(d.Stage==2&&d.XP==30&&d.Need[2]==74&&m.TrainingXPLeft==4&&m.SunLeft==20,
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
        Require(gain<=20.000001&&d.Need[2]<=80&&Math.Abs(left-m.SunLeft-gain)<1e-6,"sun quota");
        sun++;
    }
    void Nap(){
        Require(m.Sleep(),"sleep");
        naps++;
    }
    void Win(){
        int before=d.XP,expected=m.TrainingXPLeft>0?2:0;
        double energy=d.Need[2];
        Require(m.CanTrain&&m.Begin(wins%4)&&m.Win()&&m.Reward(),"training");
        Require(d.XP-before==expected&&m.LastTrainingXP==expected&&d.Need[2]==energy-12,"reward");
        trainingXP+=m.LastTrainingXP;
        wins++;
    }

    // Trace play until a new round is impossible even after using the entire
    // available sunlight allowance. Then check that a nap restores energy only.
    void Session(bool fresh){
        if(fresh){
            Advance(23*Hour);
            Nap();
            Advance(Hour);
            Care();
        }
        void Row(string action){
            Console.WriteLine($"{(fresh?"rested":"after_E2")},{action},{wins-3},{d.Need[2]:0.###},"+
                $"{trainingXP},{d.XP-trainingXP},{m.SunLeft:0.###},{m.TrainingXPLeft},{(m.CanTrain?1:0)}");
        }
        Row("start");
        while(m.CanTrain||m.CanSun){
            Require(wins<20,"unbounded session");
            if(m.CanTrain){Win();Row("win");}
            else{Sun();Row("sun");}
        }
        Require(d.Need[2]<12&&m.SunLeft==0&&m.SunWait>0&&!m.Begin(0),"expected a break");
        Require(wins-3==(fresh?11:7)&&trainingXP==8,"unexpected continuous session length");
        Nap();
        Advance(Hour);
        Require(m.CanTrain&&d.Need[2]==100&&m.SunLeft==0&&m.TrainingXPLeft==0,"nap refreshed quota");
        Row("nap");
    }

    // Whenever energy is the last missing requirement, spend sun and wait for
    // the next visit if necessary. Never burn the energy bank on an extra win.
    bool AwaitingEvolution(){
        var g=m.Goal;
        if(d.Wins<g.Fresh||d.XP<g.XP||m.Total<g.Total||d.Stats.Min()<g.Min)return false;
        if(d.Need.Min()<60)Care();
        while(d.Need[2]<60&&m.CanSun)Sun();
        if(d.Need[2]<60)return true;
        Require(m.Ready&&m.Evolve(),"evolution");
        return false;
    }
    enum SleepPlan { Nightly,EveryVisit,Never }
    void Simulate(int target,SleepPlan plan){
        var days=new int[10];
        int missed=0;
        for(int day=1;day<=365&&d.Stage<9;day++){
            int today=day==1?3:0;
            for(int visit=1;visit<=2&&d.Stage<9;visit++){
                if(day>1||visit>1)Advance(12*Hour);
                Care();
                int goal=visit*target/2;
                while(d.Stage<9){
                    int stage=d.Stage;
                    if(AwaitingEvolution())break;
                    if(d.Stage>stage)days[d.Stage]=day;
                    if(d.Stage==9||today>=goal)break;
                    while(d.Need[2]<12&&m.CanSun)Sun();
                    if(!m.CanTrain){
                        Require(d.Need[2]<12&&m.SunLeft==0,"unexplained training gate");
                        break;
                    }
                    Win();
                    today++;
                }
                if(d.Stage<9&&(plan==SleepPlan.EveryVisit||plan==SleepPlan.Nightly&&visit==2))Nap();
            }
            if(d.Stage<9&&today<target)missed++;
        }
        Require(d.Stage==9&&days[9]>0,"no free path to E9");
        if(target==4&&plan==SleepPlan.Nightly)
            Require(missed==0&&days[9]==65&&wins==260,"four wins per day drifted");
        Console.WriteLine($"{target},{plan},{days[3]},{days[6]},{days[9]},{wins},"+
            $"{d.XP-trainingXP},{trainingXP},{sun},{naps},{missed}");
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
        Console.WriteLine("target_wins_per_day,nap_plan,E3_day,E6_day,E9_day,wins,care_xp,training_xp,sun_actions_after_E2,naps,days_below_target_before_E9");
        foreach(int plays in new[]{2,4,6,8,12})
            foreach(SleepPlan plan in Enum.GetValues(typeof(SleepPlan)))
                new PetTrainingEconomy().Simulate(plays,plan);
    }
}
