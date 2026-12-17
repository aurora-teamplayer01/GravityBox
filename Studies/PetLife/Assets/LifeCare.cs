using UnityEngine;
using static AlienPet.Abyss.PetUI;
using static UnityEngine.Mathf;

namespace AlienPet.Abyss
{
    public sealed partial class LifeGame
    {
        static readonly string[] FoodNames={"Apple","Apple pie","Hot candy","Ice cream","Lemon","Berry cake"};
        static readonly string[] WashNames={"Soap","Rinse","Dry"};
        static readonly string[] FoodSound={"creature_gulp","creature_hm","creature_pop","creature_splat","creature_hmph","creature_happy"};
        bool buyingToy,far,blanket,bathDone,asleepOnEntry;
        int purchase,taste;
        float bed,sunX=195;
        void ResetCare(){
            asleepOnEntry=page==Page.Sleep && d.Sleeping;
            showGraduation=false;bathDone=false;ResetWash();blanket=false;bed=0;sunX=195;ClearToys();
        }
        int Lowest(){
            int k=0;for(int i=1;i<4;i++)if(d.Need[i]<d.Need[k])k=i;
            return k;
        }
        void CareFor(int i){
            if(d.Recovery==1&&i!=0){Go(Page.Rest);return;}
            if(i==2 && NeedsNap){Go(Page.Sleep);return;}
            if(i==3)toy=d.Recovery==3?0:Max(0,d.Favorite);
            Go(i==0?Page.Kitchen:i==1?Page.Bath:i==2?Page.Sun:Page.Toys);
        }
        // Never suggest an empty solar lamp, or send a blocked trainee
        // through a whole exercise that cannot even fund one attempt.
        bool NeedsNap=>d.Need[2]<(d.Recovery==3?60:PetLifeModel.SunLimit) &&
            (m.SunLeft<=0 || d.Need[2]+m.SunLeft<12);
        // Round up, so a bonus never appears ready before its slot opens.
        static int WaitKey(int seconds)=>seconds<60?-seconds:-60-(seconds+59)/60;
        static string WaitLabel(int seconds){
            if(seconds<60)return seconds+"s";
            int minutes=(seconds+59)/60;
            if(minutes<60)return minutes+"m";
            return minutes/60+"h"+(minutes%60==0?"":" "+minutes%60+"m");
        }
        int sunKey=int.MinValue;
        string sunText;
        string SolarAllowance(){
            int seconds=m.SunWait;
            int key=seconds==0?(int)System.Math.Ceiling(m.SunLeft):WaitKey(seconds);
            if(sunKey!=key){
                sunKey=key;
                sunText=seconds==0?"Sun energy   "+key+" / "+PetLifeModel.SunBudget+" left":
                    "Sun recharges in " + WaitLabel(seconds);
            }
            return sunText;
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
        int careXP=-1;
        string careLevel;
        void CareHint(int need,float x,float y){
            var progress=m.CareProgress(need);
            int seconds=progress.WaitSeconds;
            int key=seconds==0?progress.ToNext:WaitKey(seconds);
            if(progressKeys[need]!=key){
                progressKeys[need]=key;
                careHints[need]=seconds==0?progress.ToNext+" more":
                    "XP in " + WaitLabel(seconds);
            }
            if(need==2 && NeedsNap && seconds==0){
                ui.Text("Tap to rest",x+86,y+62,13,Lilac,true);
                return;
            }
            if(seconds>0){
                ui.Text(careHints[need],x+86,y+62,13,Dim,true);
                return;
            }
            ui.Text(careHints[need],x+16,y+62,13,progress.EarnNow?White:Dim,true,TextAnchor.MiddleLeft);
            if(progress.EarnNow){
                ui.Box(x+88,y+51,68,22,11,Alpha(Mint,.14f));
                ui.Text("+10 XP",x+122,y+62,13,Mint,true);
            }else ui.Text("Later",x+156,y+62,13,Dim,true,TextAnchor.MiddleRight);
        }

        void Rest(){
            bool aid=d.Recovery>0;
            if(Top(aid?"Recovery":"Care"))return;
            if(careXP!=d.XP){
                careXP=d.XP;
                careLevel="Level "+d.Level+"    ·    "+d.XP+" / "+m.NextLevelXP+" XP";
            }
            ui.Text(aid?(d.Recovery==1?"First visit":"Welcome back"):careLevel,195,91,17,Gold,true);
            if(d.Recovery==1){
                Caption("Feed me, stroke me and tuck me in.",191);
                if(p.Down&&p.In(74,235,242,289))drag=1;
                if(drag==1&&travel>=65){Soothe();drag=-1;}
                if(Button(d.Need[0]>=60?"Fed!":"Free apple",38,562,314,52,d.Need[0]<60?Mint:default)){CareFor(0);return;}
                if(Button(d.Soothed?"Feeling safe":"Soothe me",38,626,314,52))Soothe();
                if(Button("Rest together   ·   1 hour",38,690,314,56,Gold)){
                    if(d.Soothed&&d.Need[0]>=60)Go(Page.Sleep);
                    else Say("I need food and a little comfort","creature_sigh",false);
                }
                return;
            }
            if(aid)Caption(!d.Washed?"Give me a bath":!d.Played?"Let's play ball!":"Bring every need up to 60",190,Mint);
            else{
                ui.Box(23,162,344,50,19,Alpha(Navy,.87f));
                ui.Text("Restore 30 points for +10 XP",195,177,15,Mint,true);
                ui.Text("Twice per need in 24 hours",195,197,13,White);
            }
            for(int i=0;i<4;i++){
                float x=18+181*(i%2),y=559+91*(i/2);
                float cy=y+(aid?26:21);
                Card(x,y,172,80);ui.Icon(symbols[i],x+24,cy,22,tones[i]);
                ui.Text(needs[i],x+78,cy,15,White,true);
                ui.Text(((int)d.Need[i]).ToString(),x+142,cy,16,tones[i],true);
                Meter(x+16,y+(aid?54:38),140,(float)d.Need[i]/100,tones[i]);
                if(!aid)CareHint(i,x,y);
                if(Hit(x,y,172,80)){CareFor(i);return;}
            }
            if(!aid || d.Recovery==3 && d.Need[2]<60){
                if(Button("Sleep 1 hour    ·    100 energy",45,743,300,51,NeedsNap?Lilac:default)){
                    if(d.Need[2]>=100)Say("Already rested!","creature_hm",false);
                    else Go(Page.Sleep);
                    return;
                }
                ui.Text(SolarAllowance(),195,814,13,m.SunWait>0?Lilac:Gold,true);
            }
        }
        void NeedBar(int i){
            ui.Icon(symbols[i],90,92,21,tones[i]);
            Meter(114,88,151,(float)d.Need[i]/100,tones[i],9);
            ui.Text(FloorToInt((float)d.Need[i]).ToString(),297,92,17,White,true);
        }
        void Food(int i,float x,float y){
            if(i==0){ui.Icon("apple",x,y,37,Peach);ui.Line(x,y-12,x+10,y-18,5,Mint);}
            else if(i==1||i==5){
                ui.Box(x-17,y-6,34,19,5,i==1?Gold:Peach);
                ui.Box(x-18,y-1,36,4,2,White);
                for(int j=-1;j<=1;j++)ui.Dot(x+j*11,y-8,7,i==1?C(0xe08c53):White);
                if(i==5)ui.Icon("heart",x,y-14,15,Peach);
            }else if(i==3){
                ui.Tri(new(x-12,y),new(x+12,y),new(x,y+21),Gold);
                ui.Dot(x,y-6,14,Mint);ui.Dot(x+3,y-10,9,White);
            }else{
                Color c=i==2?Peach:Gold;
                for(int j=-1;j<=1;j+=2)ui.Tri(new(x+8*j,y),new(x+21*j,y+9),new(x+21*j,y-9),c);
                ui.Dot(x,y,13,c);ui.Arc(x,y,8,3,3,5,White);
            }
        }
        void Eat(int i,bool reserve){
            if(!m.Feed(i,far,reserve)){Say(d.Need[0]>=90?"I'm full!":"Try the free apple","creature_hmph",false);return;}
            taste=i;
            snackStart=p.Up?new Vector2(p.X,p.Y):new Vector2(195,471);
            Say(i==2?"Hot!":i==3?"Brrr!":i==4?"So sour!":"Yum!",FoodSound[i]);
            React(Act.Bite);
        }
        void Offer(bool isToy,int i){
            int cost=isToy?PetLifeModel.ToyCost[i]:PetLifeModel.FoodCost[i];
            if(d.Drops<cost){Say("Win more Drops in training","creature_hm",false);return;}
            buyingToy=isToy;purchase=i;
            if(cost>d.Drops-d.Reserved){Go(Page.Purchase);return;}
            if(isToy){if(m.BuyToy(i)){toy=i;Go(Page.Toys);Say("New toy!","creature_tada");}}
            else Eat(i,false);
        }
        void Purchase(){
            ui.Shade();Title("Use saved Drops?",229);
            Caption((buyingToy?ToyNames[purchase]:FoodNames[purchase])+"   ·   "+(buyingToy?PetLifeModel.ToyCost[purchase]:PetLifeModel.FoodCost[purchase])+" Drops",301,Gold);
            Caption("These Drops are set aside for evolution.",378);
            Caption("You can earn them back in training.",405);
            if(Button("Keep saving",45,493,300,60,Mint)||back){Go(buyingToy?Page.Shop:Page.Kitchen);return;}
            if(Button("Use Drops",45,568,300,56)){
                if(buyingToy&&m.BuyToy(purchase,true)){toy=purchase;Go(Page.Toys);Say("New toy!","creature_tada");}
                else{Go(Page.Kitchen);if(!buyingToy)Eat(purchase,true);}
            }
        }
        void Kitchen(){
            room=1;if(Top("Nutrition lab"))return;NeedBar(0);
            if(d.Guided){FirstMeal();return;}
            if(FirstSteps && NextStep()!=Page.Kitchen && drag<0){
                var target=NextStep();
                if(Button(NextLabel(target),73,164,244,52,Mint)){FollowStep(target);return;}
            }else Caption(d.Need[0]>=90?"All full!":"Drag a snack to my mouth",190,Gold);
            for(int i=0;i<6;i++){
                int lv=PetLifeModel.FoodLevel[i],cost=PetLifeModel.FoodCost[i];
                bool unlocked=d.Level>=lv&&(d.Recovery==0||i==0);
                float x=20+(i%3)*118,y=548+122*(i/3);
                Card(x,y,112,114);
                if(drag!=i)Food(i,x+56,y+30);
                ui.Text(FoodNames[i],x+56,y+66,14,unlocked?White:Dim,true);
                ui.Text(!unlocked?"Lv "+lv:(cost==0?"Free":cost+" drops")+"  +"+PetLifeModel.FoodGain[i],x+56,y+91,13,unlocked?Mint:Dim,true);
                if(!Hit(x,y,112,114))continue;
                if(!unlocked)Say(d.Recovery!=0?"Apples while recovering":"Opens at level "+lv,"creature_hm",false);
                else drag=i;
            }
            if(drag>=0){
                if(!p.Up){ui.Glow(p.X,p.Y,42,Alpha(Gold,.3f));Food(drag,p.X,p.Y);}
                if(p.Up){
                    if(p.In(95,300,200,217)){
                        far=travel>314;
                        if(d.Need[0]>=90)Say("I'm full!","creature_hmph",false);
                        else Offer(false,drag);
                    }
                    drag=-1;
                }
            }
        }
        void Sun(){
            room=4;if(Top("Solar lab"))return;NeedBar(2);
            // Narrow the rail and its target together for a mature wingspan.
            // At every bearing the lamp, floor light and touch range agree.
            float adult=Ramp(d.Stage,2,9),rail=1-.43f*adult;
            beam=rail*Sin(clock*(d.Reduced?.4f:.7f));
            if(p.Down&&p.In(0,190,390,499))drag=1;
            if(drag==1)sunX=Clamp(p.X,195-112*rail,195+112*rail);
            px=sunX;factor=.79f-.16f*adult;
            bool inside=Abs(sunX-195-109*beam)<54*rail;
            bool soaking=inside && drag==1 && p.Held;
            if(soaking && m.CanSun && m.Sunbathe(dt))Say("So warm!","creature_curious_1");
            bool empty=m.SunWait>0,full=d.Need[2]>=PetLifeModel.SunLimit;
            Color light=empty?Dim:Gold;
            Caption(empty?(d.Need[2]<12?"Time for a nap!":"All done soaking up rays!"):full?"A nap can take me to 100":"Keep me in the moving sunlight",186,empty?Lilac:Gold);
            ui.Glow(195+109*beam,261,61,Alpha(light,empty?.14f:.48f));ui.Icon("sun",195+109*beam,261,44,light);
            Card(32,569,326,119);
            Caption(empty?"Sleep 1 hour for full energy":full?"Sunlight tops up to 80":soaking?"Soaking up rays":"Slide me under the lamp",595,soaking&&!empty?Gold:White);
            Meter(61,618,268,empty?0:full?1:d.Sun/12f,light,10);
            ui.Text(SolarAllowance(),195,651,15,empty?Lilac:Gold,true);
            if(!empty)ui.Text("Up to +20 in 12s    ·    40 per 24h",195,672,12,Dim,true);
            if(FirstSteps && NextStep()!=Page.Sun){
                var target=NextStep();
                if(Button(NextLabel(target),40,723,310,59,Mint))FollowStep(target);
            }else if((d.Recovery==0 || d.Recovery==3 && d.Need[2]<60) && Button("Sleep pod",40,723,310,59,Lilac))Go(Page.Sleep);
        }
        // Tick may have ended the nap while the app was backgrounded or the
        // wake confirmation was open. Don't offer a second nap on that frame.
        void AfterNap(){
            Go(d.Recovery!=0?Page.Rest:Page.Home);
            if(d.Recovery==0)Say("I'm awake!","creature_hi");
        }
        void Sleep(){
            if(!d.Sleeping && (asleepOnEntry || d.Recovery==3 && d.Need[2]>=60)){AfterNap();return;}
            room=3;
            if(!d.Sleeping){if(Top("Sleep pod"))return;}else{
                Title("Dreaming");
                if(Round("book",349,48,Lilac)){Go(Page.Album);return;}
            }
            NeedBar(2);factor=.90f;
            if(!d.Sleeping){
                if(p.Down&&p.In(26,398,338,295))drag=1;
                if(drag==1)bed=Clamp01((620-p.Y)/165);
                if(bed>.85f)blanket=true;
                if(blanket)bed=1;else if(drag<0)bed=Max(0,bed-dt*4);
                Caption(blanket?"Turn off the light":"Pull the blanket up",191,Lilac);
            }
            float y=d.Sleeping?493:620-bed*127;
            ui.Gradient(48,y,294,664-y,37,C(0x586497),C(0x192a49));
            ui.Box(57,y+5,276,26,13,C(0x969dc1));
            for(int i=0;i<6;i++)ui.Icon("star",85+i*44,y+37,11,Lilac);
            if(d.Sleeping){
                Caption("Resting until fully charged",189,Lilac);Title($"{m.Remaining/60:00}:{m.Remaining%60:00}",580);
                Caption("Safe to close the game",700);
                if(d.Recovery==0&&Button("Wake early",50,737,290,53))Go(Page.Wake);
            }else{
                ui.Text("Wake up with 100 energy",195,680,16,Lilac,true);
                if(d.Recovery!=1)ui.Text(SolarAllowance(),195,703,13,Dim,true);
                if(!Button("Lights out    ·    1 hour",44,721,302,59,blanket?Lilac:default))return;
                if(!blanket)Say("Drag the blanket up first","creature_hm",false);
                else if(m.Sleep()){Sound("creature_snore");Go(Page.Sleep);}
                else Say(d.Recovery==3?"Time for a bath and a game":"Already rested!","creature_hm",false);
            }
        }
        void Wake(){
            if(!d.Sleeping){AfterNap();return;}
            ui.Shade();Title("Wake COghe?",237);Caption("Waking now gives no energy.",316);
            if(Button("Keep sleeping",45,436,300,59,Mint)||back){Go(Page.Sleep);return;}
            if(Button("Wake up",45,514,300,58)){m.Wake();Go(Page.Home);}
        }
    }
}
