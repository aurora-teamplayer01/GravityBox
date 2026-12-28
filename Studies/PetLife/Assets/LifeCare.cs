using UnityEngine;
using static AlienPet.Abyss.PetUI;
using static UnityEngine.Mathf;

namespace AlienPet.Abyss
{
    public sealed partial class LifeGame
    {
        static readonly string[] CareSatisfied={"Well fed","All clean","Rested","Happy"};
        static readonly string[] CareArt={"feed","wash","bolt","heart"};
        static readonly string[] SnackArt={"feed","pie","candy","icecream","lemon","cake"};
        static readonly string[] FoodNames={"Apple","Apple pie","Hot candy","Ice cream","Lemon","Berry cake"};
        static readonly string[] WashNames={"Soap","Rinse","Dry"};
        static readonly string[] FoodSound={"creature_gulp","creature_hm","creature_pop","creature_splat","creature_hmph","creature_happy"};
        bool buyingToy,far,blanket,bathDone,asleepOnEntry,choosingRest;
        int purchase,taste;
        float bed,sunX=195,tuckFrom=1;
        void ResetCare(){
            choosingRest=false;orbitPanelUntil=0;
            asleepOnEntry=page==Page.Sleep && d.Sleeping;
            showGraduation=false;bathDone=false;ResetWash();blanket=false;bed=0;tuckFrom=1;sunX=195;ClearToys();
        }
        int Lowest(){
            int k=0;for(int i=1;i<4;i++)if(d.Need[i]<d.Need[k])k=i;
            return k;
        }
        void CareFor(int i){
            if(d.Recovery==1&&i!=0){Go(Page.Rest);return;}
            if(i==2 && CanOfferReward(RewardSlot.Energy)){OpenRestChoice();return;}
            if(i==2 && NeedsNap){Go(Page.Sleep);return;}
            if(i==3)toy=d.Recovery==3?0:Max(0,d.Favorite);
            Go(i==0?Page.Kitchen:i==1?Page.Bath:i==2?Page.Sun:Page.Toys);
        }
        // Never suggest an empty solar lamp, or send a blocked trainee
        // through a whole exercise that cannot even fund one attempt.
        bool NeedsNap=>m.CanStartSleep && (m.SunLeft<=0 || d.Need[2]+m.SunLeft<PetLifeModel.TrainingCost);
        // Round up, so a bonus never appears ready before its slot opens.
        static int WaitKey(int seconds)=>seconds<60?-seconds:-60-(seconds+59)/60;
        static string WaitLabel(int seconds){
            if(seconds<60)return seconds+"s";
            int minutes=(seconds+59)/60;
            if(minutes<60)return minutes+"m";
            return minutes/60+"h"+(minutes%60==0?"":" "+minutes%60+"m");
        }
        // A pet day ends with a completed sleep. Keep this separate from
        // the 24-hour XP windows above, and show the exact nap duration.
        int shownDay=-1,shownDuration=-1,shownTimer=-1;
        string napLength,sleepEntry,lightsOut,nextMorning,solarDay,sleepClock;
        static readonly string RestDoseLabel="Up to +"+PetLifeModel.SunDose+" energy";
        static readonly string SunDoseLabel="Sunlight   ·   Up to +"+PetLifeModel.SunDose+" energy";
        void DayLabels(){
            int seconds=m.SleepSeconds;
            if(shownDay==d.PetDay && shownDuration==seconds)return;
            shownDay=d.PetDay;
            shownDuration=seconds;
            string duration=seconds==3600?"1 hour":seconds<60?seconds+"s":
                seconds/60+"m"+(seconds%60==0?"":" "+seconds%60+"s");
            napLength=duration;
            sleepEntry="Sleep   ·   "+duration+"   ·   Full energy";
            lightsOut="Sleep    ·    "+duration;
            nextMorning="Wake on Day "+System.Math.Min(shownDay+1L,int.MaxValue)+" with 100 energy";
            solarDay="Day "+shownDay+"   ·   Solar lab";
        }
        // Only the moon on Home asks for a choice. A direct request for the
        // lamp, a lesson or a recovery visit keeps its original destination.
        void OpenRestChoice(){
            if(d.Recovery!=0){Go(Page.Rest);return;}
            Go(Page.Sun);beam=0;choosingRest=true;
        }
        void RestChoice(){
            if(Top("Recharge"))return;
            factor=Max(1,HomeSize);NeedBar(2);
            CareCue("How should we recharge?");
            bool lamp=m.CanSun,nap=m.CanStartSleep;
            RestOption(20,"bed","Sleep",nap?napLength:"Well rested","Full energy",nap);
            RestOption(202,"sun","Sunlight",lamp?"12 seconds":m.SunLeft<=0?"Used today":"Full energy",
                lamp?RestDoseLabel:m.SunLeft<=0?"After sleep":"Save for later",lamp);
            if(CanOfferReward(RewardSlot.Energy) && VideoButton("Video ad   ·   +30 energy",38,755,314,53)){
                StartReward(RewardSlot.Energy);return;
            }
            if(Hit(20,567,168,174)){
                if(nap)Go(Page.Sleep);
                else Say("Already rested!","creature_hm",false);
            }else if(Hit(202,567,168,174)){
                if(lamp)Go(Page.Sun);
                else Say(m.SunLeft<=0?"The lamp needs a new day":"Already rested!","creature_hm",false);
            }
        }
        void RestOption(float x,string image,string name,string detail,string note,bool available){
            ui.Station(x,567,168,174);
            ui.Badge(image,x+84,609,76);
            ui.Text(name,x+84,655,21,available?LabelUI:SubUI,true);
            ui.Box(x+21,675,126,26,13,available?SignalUI:BaseUI);
            ui.Text(detail,x+84,688,15,available?InkUI:SubUI,true);
            ui.Text(note,x+84,719,13,SubUI,true);
        }
        void CareCue(string copy){
            float width=Clamp(copy.Length*9.25f+38,154,358);
            ui.Plate(195-width/2,167,width,42,21,EdgeUI,DeckUI);
            ui.Text(copy,195,188,16,LabelUI,true);
        }
        void Soothe(){
            if(m.Soothe())Say("I feel better!","creature_curious_1");
            else Say("I love this!","creature_ack_2");
            React(Act.Cuddle);
        }

        // Refresh copy only when a visible number changes, even when the
        // player stays in Care for a while to watch COghe.
        readonly int[] progressKeys=new int[4];
        readonly string[] careHints=new string[4];
        long careXP=-1;
        int careDay=-1;
        string careLevel;
        void CareHint(int need,float x,float y){
            var progress=m.CareProgress(need);
            int seconds=progress.WaitSeconds;
            int key=seconds==0?progress.ToNext:WaitKey(seconds);
            if(careHints[need]==null || progressKeys[need]!=key){
                progressKeys[need]=key;
                careHints[need]=seconds==0?progress.ToNext+" more":
                    "XP in " + WaitLabel(seconds);
            }
            if(need==2 && NeedsNap && seconds==0){
                ui.Text("Sleep pod",x+86,y+62,13,LabelUI,true);
            }else if(progress.EarnNow){
                ui.Text(careHints[need],x+16,y+62,13,LabelUI,true,TextAnchor.MiddleLeft);
                ui.Box(x+88,y+51,68,22,11,AquaUI);
                ui.Text("+2 XP",x+122,y+62,13,InkUI,true);
            }else ui.Text(seconds>0?careHints[need]:CareSatisfied[need],x+86,y+62,13,LabelUI,true);
        }

        void Rest(){
            factor=Max(1,HomeSize);
            bool aid=d.Recovery>0;
            if(Top(aid?"Recovery":"Care"))return;
            DayLabels();
            if(careXP!=d.XP || careDay!=d.PetDay){
                careXP=d.XP;careDay=d.PetDay;
                careLevel="Day "+d.PetDay+"   ·   Lv "+d.Level+"   ·   "+d.XP+" / "+m.NextLevelXP+" XP";
            }
            ui.Box(48,75,294,32,16,Alpha(Navy,.88f));
            ui.Text(aid?(d.Recovery==1?"First visit":"Welcome back"):careLevel,195,91,16,White,true);
            if(d.Recovery==1){
                CareCue("Feed me, pet me and tuck me in.");
                if(p.Down&&p.In(74,235,242,289))drag=1;
                if(drag==1&&travel>=65){Soothe();drag=-1;}
                if(Button(d.Need[0]>=60?"Fed!":"Free apple",38,562,314,52,d.Need[0]<60?Mint:default)){CareFor(0);return;}
                if(Button(d.Soothed?"Feeling safe":"Soothe me",38,626,314,52))Soothe();
                if(Button("Rest together   ·   1 hour",38,690,314,56,Gold)){
                    if(m.CanStartSleep)Go(Page.Sleep);
                    else Say("I need food and a little comfort","creature_sigh",false);
                }
                return;
            }
            if(aid)CareCue(!d.Washed?"Give me a bath":!d.Played?"Let's play ball!":"Bring every need up to 60");
            else{
                ui.Station(23,162,344,50);
                ui.Text("Restore 30 points for +2 XP",195,177,15,LabelUI,true);
                ui.Text("Twice per need every 24 real hours",195,197,13,SubUI);
            }
            for(int i=0;i<4;i++){
                float x=18+181*(i%2),y=559+91*(i/2);
                float cy=y+(aid?26:21);
                ui.Station(x,y,172,80);ui.Badge(CareArt[i],x+26,cy,34);
                ui.Text(needs[i],x+83,cy,16,LabelUI,true);
                ui.Text(((int)d.Need[i]).ToString(),x+142,cy,16,LabelUI,true);
                Meter(x+16,y+(aid?54:38),140,(float)d.Need[i]/100,tones[i]);
                if(!aid)CareHint(i,x,y);
                if(Hit(x,y,172,80)){CareFor(i);return;}
            }
            if(!aid || d.Recovery==3 && d.Need[2]<60){
                if(Button(m.CanStartSleep?sleepEntry:"Fully rested",45,743,300,51,NeedsNap?Mint:default)){
                    if(m.CanStartSleep)Go(Page.Sleep);
                    else Say("Already rested!","creature_hm",false);
                    return;
                }
                ui.Box(44,801,302,26,13,Alpha(Navy,.83f));
                ui.Text(m.SunLeft>0?SunDoseLabel:"Sunlight returns after a full sleep",195,814,13,m.SunLeft>0?Gold:Lilac,true);
            }
        }
        void NeedBar(int i){
            bool wallet=i==0&&!d.Guided;
            ui.Station(55,76,280,34,17);
            ui.Badge(CareArt[i],77,93,31);
            if(!wallet)ui.Text(needs[i],123,93,15,LabelUI,true);
            Meter(wallet?100:161,89,wallet?94:112,(float)d.Need[i]/100,tones[i],8);
            ui.Text(FloorToInt((float)d.Need[i]).ToString(),wallet?218:302,93,17,LabelUI,true);
            if(wallet){
                ui.Line(242,84,242,102,1.5f,EdgeUI);
                ui.Badge("drop",261,93,26);
                ui.Text(d.Drops.ToString(),300,93,d.Drops>=10000?13:16,LabelUI,true);
            }
        }
        void Food(int i,float x,float y)=>ui.Badge(SnackArt[i],x,y,64);
        void HeldSnack(int i,bool inRange){
            // Keep the same target as release. Leaving the tray is intentional.
            float x=p.X,y=p.Y;
            Color glow=inRange?AquaUI:HoneyUI;
            ui.Glow(x,y,55,Alpha(glow,.46f));
            if(inRange)ui.Arc(x,y,38,3,0,2*PI,Alpha(White,.84f));
            else if(y>500){
                for(int k=1;k<=5;k++){
                    float a=k/6f;
                    ui.Dot(Lerp(x,195,a),Lerp(y,409,a),3,Alpha(White,.9f));
                }
            }
            Food(i,x,y);
        }
        void Eat(int i,bool reserve){
            if(!m.Feed(i,far,reserve)){Say(m.FullRefusal?"I'm full!":"Try the free apple","creature_hmph",false);return;}
            MetricCare("feed");
            MetricSpend("food",i,PetLifeModel.FoodCost[i]);
            taste=i;
            snackStart=p.Up?new Vector2(p.X,p.Y):new Vector2(195,471);
            Say(d.ExtraMeals>0?"So full!":i==2?"Hot!":i==3?"Brrr!":i==4?"So sour!":"Yum!",FoodSound[i]);
            React(Act.Bite);
        }
        void Offer(bool isToy,int i){
            int cost=isToy?PetLifeModel.ToyCost[i]:PetLifeModel.FoodCost[i];
            if(d.Drops<cost){Say("Win more Drops in training","creature_hm",false);return;}
            buyingToy=isToy;purchase=i;
            if(cost>d.Drops-d.Reserved){Go(Page.Purchase);return;}
            if(isToy){if(m.BuyToy(i)){MetricSpend("toy",i,PetLifeModel.ToyCost[i]);toy=i;Go(Page.Toys);Say("New toy!","creature_tada");}}
            else Eat(i,false);
        }
        void Purchase(){
            ui.Shade(.64f);
            ui.Station(20,166,350,487,24);
            ui.Badge(buyingToy?ToyArt[purchase]:SnackArt[purchase],195,210,104);
            ui.Text("Use saved Drops?",195,287,23,LabelUI,true);
            int cost=buyingToy?PetLifeModel.ToyCost[purchase]:PetLifeModel.FoodCost[purchase];
            ui.Box(74,322,242,42,21,AquaUI);
            ui.Text(buyingToy?ToyNames[purchase]:FoodNames[purchase],167,343,17,InkUI,true);
            ui.Badge("drop",254,343,29);
            ui.Text(cost.ToString(),283,343,17,InkUI,true);
            ui.Text("These Drops are for evolution.",195,410,16,LabelUI,true);
            ui.Text("Win more in training.",195,435,15,LabelUI);
            if(Button("Keep saving",45,493,300,60,Mint)||back){Go(buyingToy?Page.Shop:Page.Kitchen);return;}
            if(Button("Use Drops",45,568,300,56)){
                if(buyingToy&&m.BuyToy(purchase,true)){MetricSpend("toy",purchase,cost);toy=purchase;Go(Page.Toys);Say("New toy!","creature_tada");}
                else{Go(Page.Kitchen);if(!buyingToy)Eat(purchase,true);}
            }
        }
        void Kitchen(){
            room=1;if(Top("Snack lab"))return;NeedBar(0);
            factor=Max(1,HomeSize);
            if(d.Guided){FirstMeal();return;}
            if(NextCare()!=Page.Kitchen && drag<0){
                var target=NextCare();
                if(Button(NextLabel(target),73,164,244,52,Mint)){FollowCare(target);return;}
            }else CareCue(m.FullRefusal?"All full!":m.BellyFull?"Treat only   ·   No food points":
                drag<0?"Drag a snack to my mouth":p.In(95,300,200,217)?"Let go to feed me!":"A little closer...");
            ui.Station(12,536,366,273);
            for(int i=0;i<6;i++){
                int lv=PetLifeModel.FoodLevel[i],cost=PetLifeModel.FoodCost[i];
                bool unlocked=d.Level>=lv&&(d.Recovery==0||i==0);
                float x=22+(i%3)*117,y=549+125*(i/3);
                bool held=drag==i;
                var face=!unlocked?C(0x16374a):i==0?C(0x285b55):C(0x27495b);
                if(held)ui.Plate(x,y,112,114,15,SignalUI,face);
                else ui.Box(x,y,112,114,15,face);
                if(held)ui.Icon("arrow",x+56,y+33,27,SignalUI);
                else ui.Badge(SnackArt[i],x+56,y+31,unlocked?60:42);
                ui.Text(FoodNames[i],x+56,y+70,15,unlocked?LabelUI:SubUI,true);
                if(unlocked){
                    ui.Box(x+8,y+83,96,24,12,cost==0?SignalUI:IvoryUI);
                    if(cost>0)ui.Badge("drop",x+22,y+95,21);
                    ui.Text(cost==0?"Free":cost.ToString(),x+(cost==0?32:42),y+95,14,InkUI,true);
                    ui.Line(x+57,y+89,x+57,y+101,1,Alpha(InkUI,.3f));
                    ui.Text(m.FullRefusal?"Full":m.BellyFull?"Treat":"+"+PetLifeModel.FoodGain[i],x+80,y+95,13,InkUI,true);
                }else{
                    ui.Icon("lock",x+31,y+95,14,SubUI);
                    ui.Text(d.Recovery==0?"Lv "+lv:"Later",x+65,y+95,14,SubUI,true);
                }
                if(!Hit(x,y,112,114))continue;
                if(!unlocked)Say(d.Recovery!=0?"Apples while recovering":"Opens at level "+lv,"creature_hm",false);
                else drag=i;
            }
            if(drag>=0){
                if(!p.Up)HeldSnack(drag,p.In(95,300,200,217));
                if(p.Up){
                    if(p.In(95,300,200,217)){
                        far=travel>314;
                        if(m.FullRefusal)Say("I'm full!","creature_hmph",false);
                        else Offer(false,drag);
                    }
                    drag=-1;
                }
            }
        }
        void Sun(){
            room=4;DayLabels();
            if(choosingRest){RestChoice();return;}
            if(Top(solarDay))return;NeedBar(2);
            // Narrow the rail and its target together for a mature wingspan.
            // At every bearing the lamp, floor light and touch range agree.
            float adult=Ramp(d.Stage,2,9),rail=1-.43f*adult;
            beam=rail*Sin(clock*(d.Reduced?.4f:.7f));
            if(p.Down&&p.In(0,190,390,499))drag=1;
            if(drag==1)sunX=Clamp(p.X,195-112*rail,195+112*rail);
            px=sunX;factor=.79f-.16f*adult+.22f*(1-Ramp(d.Stage,1,5));
            bool inside=Abs(sunX-195-109*beam)<54*rail;
            bool soaking=inside && drag==1 && p.Held;
            if(soaking && m.CanSun && m.Sunbathe(dt)){MetricCare("sun");Say("So warm!","creature_curious_1");}
            bool empty=m.SunLeft<=0,full=d.Need[2]>=PetLifeModel.SunLimit;
            Color light=m.CanSun?Gold:Dim;
            CareCue(empty?"I've caught today's rays!":full?"My energy is full!":"Keep me in the sunlight");
            float lampX=195+109*beam;
            ui.Glow(lampX,261,soaking?74:53,Alpha(light,empty?.14f:.55f));
            ui.Badge("sun",lampX,261,soaking?64:55);
            ui.Station(32,569,326,119);
            ui.Text(empty?"Sunlight collected":full?"Save sunlight for later":soaking?"Soaking up rays":"Slide me under the lamp",195,594,18,LabelUI,true);
            Meter(61,615,268,empty?1:d.Sun/12f,empty||soaking?Mint:light,12);
            ui.Text(empty?"Sleep to recharge the lamp":SunDoseLabel,195,649,14,LabelUI,true);
            ui.Text(empty?nextMorning:"12 seconds   ·   Once per pet day",195,669,13,SubUI);
            if(returnToLesson && m.CanCampaign && d.Recovery==0)return;
            var target=NextCare();
            if(target!=Page.Sun){
                if(Button(NextLabel(target),40,723,310,55,Mint)){FollowCare(target);return;}
                if(target!=Page.Sleep&&m.CanStartSleep&&Button("Sleep pod",50,785,290,48))Go(Page.Sleep);
            }else if(m.CanStartSleep){
                if(Button(sleepEntry,40,723,310,59,Mint))Go(Page.Sleep);
            }else if(Button("Back to care",40,723,310,59,Mint))Go(Page.Rest);
        }
        // Tick may have ended the nap while the app was backgrounded or the
        // wake confirmation was open. Don't offer a second nap on that frame.
        void AfterNap(){
            Go(d.Recovery!=0?Page.Rest:Page.Home);
            if(d.Recovery==0)Say("Good morning!   ·   Day "+d.PetDay,"creature_hi");
        }
#if !PET_PLAY
        // Local gameplay preview only. Tapping never loads an SDK or an ad.
        bool TestSleepButton(){
            ui.Station(45,655,300,62,17,true);
            ui.Dot(81,686,17,Alpha(Navy,.13f));
            ui.Icon("play",82,686,19,Navy);
            ui.Text("Watch ad   ·   Skip sleep",209,675,16,Navy,true);
            ui.Text("Test only   ·   No real ad",209,697,13,Navy);
            return Hit(45,655,300,62);
        }
#endif
        void Sleep(){
            if(!d.Sleeping && (asleepOnEntry || d.Recovery==3 && d.Need[2]>=60)){AfterNap();return;}
            room=3;DayLabels();
            if(!d.Sleeping){if(Top("Sleep pod"))return;}else{
                Title("Dreaming");
                if(Round("book",349,48,Lilac)){Go(Page.Album);return;}
            }
            NeedBar(2);factor=Max(.90f,HomeSize*.95f);
            if(!d.Sleeping){
                // Pulling the blanket remains playful, never a prerequisite.
                if(p.Down&&p.In(26,398,338,258))drag=1;
                if(drag==1&&p.Distance(firstX,firstY)>8)bed=Clamp01((620-p.Y)/165);
                if(bed>.85f)blanket=true;
                if(blanket)bed=1;else if(drag<0)bed=Max(0,bed-dt*4);
                CareCue("Tap to sleep");
            }
            float y=d.Sleeping?493+53*(1-tuckFrom)*(1-Ramp(clock,0,.4f)):620-bed*127;
            ui.Gradient(42,y,306,664-y,22,C(0x8075de),C(0x342c72));
            for(int i=0;i<8;i++)ui.Icon("star",79+i*33,y+38,10+i%2*4,Lilac);
            ui.Enamel(39,y-5,312,30,15,GrapeUI);
            ui.Box(152,y+7,86,6,3,Alpha(InkUI,.4f));
            if(d.Sleeping){
                CareCue(nextMorning);
                if(shownTimer!=m.Remaining){
                    shownTimer=m.Remaining;
                    sleepClock=$"{shownTimer/60:00}:{shownTimer%60:00}";
                }
                ui.Badge("rest",145,567,32);
                ui.Text(sleepClock,211,568,25,White,true);
                Meter(87,594,216,1f-shownTimer/(float)Max(1,shownDuration),Lilac);
                ui.Text("Sleep continues while you're away",195,624,14,White,true);
                if(CanOfferReward(RewardSlot.Sleep) && VideoButton("Video ad   ·   Finish sleep",45,655,300,62)){
                    StartReward(RewardSlot.Sleep);return;
                }
#if !PET_PLAY
                if(!Offers && m.CanSkipSleep && TestSleepButton()){
                    if(m.SkipSleepForTest(d.SleepId)||!d.Sleeping)AfterNap();
                    return;
                }
#endif
                if(d.Recovery==0&&Button("Wake early",50,737,290,53))Go(Page.Wake);
            }else{
                ui.Station(33,661,324,52);
                ui.Text(nextMorning,195,678,16,White,true);
                ui.Text(d.Recovery==1?"One full hour of recovery":"A new day refreshes the solar lamp",195,699,13,Lilac,true);
                bool tapBed=drag==1 && p.Up && travel<14 && p.Distance(firstX,firstY)<14 && p.In(26,398,338,258);
                if(!Button(lightsOut,44,721,302,59,Mint)&&!tapBed)return;
                if(m.Sleep()){
                    MetricCare("sleep");
                    float from=d.Reduced?1:bed;
                    Sound("creature_snore");Go(Page.Sleep);tuckFrom=from;
                }
                else Say(d.Recovery==3?"Time for a bath and a game":"Already rested!","creature_hm",false);
            }
        }
        void Wake(){
            if(!d.Sleeping){AfterNap();return;}
            ui.Shade(.64f);
            ui.Station(20,218,350,385,24);
            ui.Badge("rest",195,240,92);
            ui.Text("Wake COghe?",195,316,23,LabelUI,true);
            ui.Text("Waking now gives no energy.",195,366,16,LabelUI,true);
            ui.Text("It will still be the same day.",195,390,15,LabelUI);
            if(Button("Keep sleeping",45,436,300,59,Mint)||back){Go(Page.Sleep);return;}
            if(Button("Wake up",45,514,300,58)){
                if(m.Wake())Go(Page.Home);
                else if(!d.Sleeping)AfterNap();
            }
        }
    }
}
