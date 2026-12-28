using UnityEngine;
using static AlienPet.Abyss.PetUI;
using static UnityEngine.Mathf;

namespace AlienPet.Abyss
{
    public sealed partial class LifeGame
    {
        // A suggestion drawn from the live save. There is no tutorial state,
        // forced timer or requirement to care in this particular order.
        bool FirstSteps=>!m.PracticeOnly && d.Stage<2 && d.Recovery==0 && !d.Sleeping;
        int WeakSport(){
            int weak=0;
            for(int i=1;i<4;i++)if(d.Stats[i]<d.Stats[weak])weak=i;
            return d.Stats[weak]<m.Goal.Min?weak:-1;
        }
        bool GrowAtE1=>d.Paced && d.Stage==1;
        bool E1RoomReady=>GrowAtE1 && m.NeedsCampaign && m.Unlocked(1,m.NextCampaign);
        Page NextStep(){
            if(d.Recovery!=0)return Page.Rest;
            if(m.Ready)return Page.Evolve;
            if(d.Need[0]<60)return Page.Kitchen;
            if(d.Need[1]<60)return Page.Bath;
            if(d.Need[3]<60)return Page.Toys;
            if(d.Need[2]<60)return NeedsNap?Page.Sleep:Page.Sun;
            if(GrowAtE1){
                if(E1RoomReady)return Page.Map;
                var g=m.Goal;
                if(m.NeedsCampaign || d.Wins<g.Fresh || m.Total<g.Total || WeakSport()>=0 ||
                   d.Drops<g.Drops || d.Crystals<g.Crystals)return Page.Train;
                if(d.PetDay<m.NextMoltDay)return Page.Sleep;
                if(d.XP<g.XP && m.GrowthRoom>=0)return Page.Map;
            }
            // A stroke can raise Joy to 65 before the first 30 points
            // of contact have earned XP. Finish that exchange with a toy.
            if(d.Stage==0 && d.XP<m.Goal.XP){
                if(d.Need[3]<100 && d.Credit[3]+100-d.Need[3]>=30)return Page.Toys;
                if(d.Need[0]<90 && d.Credit[0]+100-d.Need[0]>=30)return Page.Kitchen;
                if(d.Need[1]<100 && d.Credit[1]+100-d.Need[1]>=30)return Page.Bath;
            }
            return Page.Train;
        }
        // Keep the promised room-four shortcut, then offer all four sports.
        // A prescribed second drill would decide the permanent body for the
        // player. Older free-care saves keep their familiar suggestions.
        int Starter(){
            if(!FirstSteps || !m.CanTrain)return -1;
            if(GrowAtE1)return E1RoomReady?1:-1;
            if(d.Stage==1)return m.NeedsCampaign?1:-1;
            if(d.Opening==8)return -1;
            int first=d.Care[2]>d.Care[3]?0:2;
            if(!m.Cleared(first,0))return first;
            if(!m.Cleared(2-first,0))return 2-first;
            return m.Cleared(3,0)?-1:3;
        }
        string StarterLabel(){
            int pick=Starter();
            if(pick==1)return GrowAtE1?"Room "+ChapterNumbers[m.NextCampaign]:"Try room 4";
            if(GrowAtE1 && d.Wins>=m.Goal.Fresh && WeakSport()>=0)return SkillInvite[WeakSport()];
            return pick>=0?"Try "+PetExercise.Title(pick,0):"Choose a drill";
        }
        string NextLabel(Page action)=>action switch{
            Page.Map=>E1RoomReady?"Room "+ChapterNumbers[m.NextCampaign]:"Next room",Page.Kitchen=>"Feed me",Page.Bath=>"Give me a bath",Page.Toys=>"Play together",
            Page.Sun=>"Catch sunlight",Page.Sleep=>"Time for a nap",Page.Train=>StarterLabel(),
            Page.Evolve=>"Evolve to E"+(d.Stage+1),_=>"Care"
        };
        void FollowStep(Page action){
            if(action==Page.Toys)toy=d.Stage==0?0:1;
            returnToLesson=false;
            if(action==Page.Map){CampaignAction(GrowAtE1 && !m.NeedsCampaign?m.GrowthRoom:m.NextCampaign);return;}
            if(action==Page.Train){
                if(GrowAtE1 && d.Wins>=m.Goal.Fresh && WeakSport()>=0){ToSkill(WeakSport());return;}
                int pick=Starter();
                int index=pick==1?m.NextCampaign:0;
                if(pick>=0 && m.Unlocked(pick,index)){
                    skill=pick;lesson=index;OpenLesson();return;
                }
            }
            Go(action);
        }

        void ToysAndNext(){
            if(showGraduation && m.Ready){
                FirstUnlock();return;
            }
            bool shortcut=!d.Guided && NextCare()!=Page.Toys && d.Need[3]>=60;
            bool bonding=d.Opening==7;
            Toys(shortcut);
            if(bonding && d.Opening==8){showGraduation=true;clock=0;React(Act.Win);Sound("creature_tada");return;}
            if(page==Page.Toys && d.Opening==7 && !Busy && drag<0)CareSwipe(195,604,195,490);
            if(page==Page.Toys&&shortcut){
                var target=NextCare();
                if(Button(NextLabel(target),169,739,199,58,Mint))FollowCare(target);
            }
        }

        // The starter kit already covers the E2 stat floor. Show exactly the tasks
        // that can block a first session, with a direct link to each need.
        bool EarlyGate(PetGate g){
            int good=0;
            for(int i=0;i<4;i++)if(d.Need[i]>=60)good++;
            Card(19,356,352,323);
            ui.Text("Care",42,384,17,White,true,TextAnchor.MiddleLeft);
            ui.Text("60+ each",347,384,14,good==4?Mint:Dim,true,TextAnchor.MiddleRight);
            for(int i=0;i<4;i++){
                float x=67+85*i;
                bool ok=d.Need[i]>=60;
                ui.Box(x-37,406,74,65,14,Alpha(ok?Mint:Gold,.12f));
                ui.Icon(symbols[i],x-12,425,19,tones[i]);
                ui.Icon(ok?"check":"arrow",x+15,425,14,ok?Mint:Gold);
                ui.Text(FloorToInt((float)d.Need[i]).ToString(),x,453,15,ok?Mint:Gold,true);
                if(Hit(x-38,406,76,65)){CareFor(i);return true;}
            }
            if(d.Stage==1){
                if(GoalRow("star","Campaign XP",d.XP,g.XP,495,Gold)){CampaignMap();return true;}
            }else if(GoalRow("pet","Level",d.Level,g.Level,495,Mint)){FollowStep(NextStep());return true;}
            if(GoalRow("star","Training units",d.Wins,g.Fresh,541,Gold)){Go(Page.Train);return true;}
            ui.Line(42,571,348,571,1,Rim);
            if(GoalRow("drop","Drops cost",d.Drops,g.Drops,598,Mint)||
               GoalRow("crystal","Crystals cost",d.Crystals,g.Crystals,644,Lilac)){Go(Page.Train);return true;}
            if(m.Ready)return false;
            var target=NextStep();
            if(Button(NextLabel(target),30,723,330,58,Mint))FollowStep(target);
            return true;
        }

        // The card is only a shortcut. Ownership, appearance and the
        // corresponding costs were committed together before the reveal.
        void GiftCard(int stage){
            int id=PetLifeModel.Gift(stage);
            var tint=ToyInk[id];
            float pop=d.Reduced?1:SmoothStep(0,1,(clock-RevealDone)/.52f);
            Card(22,563,346,127,20);
            ui.Glow(76,617,49,Alpha(tint,.21f+.2f*pop));
            ui.Dot(76,617,30,Navy);
            ui.Arc(76,617,30,1.6f,0,2*PI,tint);
            ui.Badge(ToyArt[id],76,617,63+7*pop);
            ui.Text(stage==1?"Play the drums":"Blow bubbles",123,607,19,White,true,TextAnchor.MiddleLeft);
            ui.Text(stage==1?"I can echo your beat!":"Let’s pop them together!",123,632,14,tint,true,TextAnchor.MiddleLeft);
            ui.Icon("play",331,617,18,tint);
            if(stage==2){
                int open=0;
                for(int k=0;k<4;k++)if(m.Unlocked(k,1) && !(k==1 && d.Opening==8))open++;
                Caption(open==0?"Try new drills in Training":open==1?"1 more drill in Training":open+" more drills in Training",670,Gold);
            }else Caption("Your first evolution gift",670,Gold);
            if(Hit(22,563,346,127)){toy=id;Go(Page.Toys);}
        }

        void GiftBurst(int stage){
            if(d.Reduced || replay || clock<LandAt || clock>=RevealDone+.8f)return;
            int id=PetLifeModel.Gift(stage);
            for(int i=0;i<10;i++){
                float f=(clock-LandAt-.11f*(i/2))/1.78f;
                if(f<=0||f>=1)continue;
                float side=i%2==0?1:-1;
                float x=195+side*(80+12*(i/2)+26*Sin(f*PI));
                float y=510-296*f+13*Cos(i+f*PI);
                float alpha=Sin(PI*f);
                Color c=Alpha(ToyInk[id],alpha);
                if(stage==1)ui.Icon("note",x,y,14+10*alpha,c);
                else{
                    float rad=5+9*alpha;
                    ui.Arc(x,y,rad,1.6f,0,PI*2,c);
                    ui.Arc(x,y,rad-3,2,3.55f,4.52f,Alpha(White,alpha));
                }
            }
        }
    }
}
