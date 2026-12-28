using UnityEngine;
using static AlienPet.Abyss.PetUI;
using static UnityEngine.Mathf;

namespace AlienPet.Abyss
{
    public sealed partial class LifeGame
    {
        float hold;
        bool replay;
        Lineage titledForm;
        string displayTitle,albumTitle,toyMemory,formHistory;
        readonly string[] albumStats=new string[4];
        // Only resolved, already revealed forms ever enter the album.
        static readonly string[] CareStory={
            "Full cheeks from all those meals!",
            "My gills shine after all those baths!",
            "Rest gave me these springy fins!",
            "Our games grew these feelers!",
            "A star from a little of everything."
        };
        // Use the two periods that shaped this animal. Main and Second can
        // change every molt and don't necessarily describe its anatomy.
        static readonly string[] FirstTraits={
            "fists","forked tail","halo","tentacles","claws","horns",
            "wispy tails","antlers","eyestalks","wings","long necks","swarm"
        };
        static string FormHistory(PetState state,Lineage form){
            int first=form.SpeciesSkill,second=form.Hybrid;
            if(first<0)return null;
            var pages=state.Album;
            // A tied result may be innate if there were no cross-training
            // gains. Never credit a discipline the player didn't train.
            if(pages[2].Stats[first]<=pages[1].Stats[first])return null;
            if(form.Stage>=6&&second>=0&&pages[6].Stats[second]>pages[2].Stats[second]){
                if(form.Stage==9)return skills[first]+" and "+skills[second]+" shaped me.";
                // See SpeciesBody.Signature, Titan and Leviathan.
                return second switch{
                    0 when form.Species==1=>"Strength lets me stand on my tail.",
                    0=>"Strength gave me tusks.",
                    1 when form.Species==0=>"Agility gave me springy arms.",
                    1=>"Agility gave me a swept-back crest.",
                    2=>"Creativity gave me cheek fans.",
                    _=>"Endurance gave me head armor."
                };
            }
            return skills[first]+" shaped my "+FirstTraits[form.Species]+".";
        }
        void DescribeForm(PetMemory entry){
            var form=entry.Body;
            if(form==titledForm)return;
            titledForm=form;
            displayTitle=FormTitle(form);
            for(int k=0;k<4;k++)albumStats[k]=entry.Stats[k].ToString();
            formHistory=FormHistory(d,form);
            albumTitle="E"+entry.Stage+"   ·   "+(form.Species>=0?displayTitle:
                entry.Stage==0?"COghe":entry.Stage==1?"Hatchling":entry.Stage==PetLifeModel.MaxStage?"Fully evolved":"Evolution "+entry.Stage);
            int i=form.Species>=0?form.MemoryToy:entry.Toy;
            toyMemory=(uint)i<ToyNames.Length?(form.Species>=0?"I remember   ·   ":"Our favourite   ·   ")+ToyNames[i]:null;
        }
        const int HoldEvolve=66;
        const float RevealAt=4.7f, LandAt=7.6f, RevealDone=9.3f;
        static readonly Color[] Inks={Color.clear,C(0x5bf0cd),C(0x73bbff),C(0xba85fc),C(0xff7496),C(0xffbb63)};
        static readonly string[] InkNames={"Natural","Mint","Cobalt","Violet","Rose","Amber"};
        Color Pigment(int dye)=>(uint)dye<Inks.Length?Inks[dye]:Color.clear;

        // Replay reads two existing pages. The player's actual stage, wallet,
        // training scores and current pigment are never changed by the viewer.
        int ViewedStage()=>page==Page.Album||page==Page.Portrait?album:page==Page.Reveal?
            Max(0,album-(clock<RevealAt?1:0)):d.Stage;
        Lineage ViewedForm()=>page==Page.Dye && inkSpecimen!=null?inkSpecimen:d.Album[ViewedStage()].Body;
        Color ViewedTint(){
            if(page==Page.Dye && (inkReset || !inkDraft.Empty))return Color.clear;
            if(page==Page.Reveal && clock<RevealAt && !replay)return Pigment(d.PreviousDye);
            if(page==Page.Portrait && currentGlow && album==d.Stage)return Pigment(d.Dye);
            return Pigment(page==Page.Reveal || page==Page.Album || page==Page.Portrait?d.Album[ViewedStage()].Dye:d.Dye);
        }

        bool GoalRow(string icon,string name,long current,int goal,float y,Color tint){
            bool done=current>=goal;
            if(icon is "drop" or "crystal" or "heart" or "star" or "train" or "sun")
                ui.Badge(icon,50,y,28);
            else ui.Icon(icon,50,y,20,tint);
            ui.Text(name,72,y,15,White,true,TextAnchor.MiddleLeft);
            ui.Text(current+" / "+goal,309,y,15,done?Mint:White,true,TextAnchor.MiddleRight);
            ui.Icon(done?"check":"arrow",337,y,16,done?Mint:Dim);
            return !done&&Hit(23,y-21,344,42);
        }

        void Evolution(){
            if(d.HatchReveal){album=d.Stage;BeginReveal(false);return;}
            if(d.Incubating){Incubation();return;}
            if(showMoltDetails){
                if(Round("back",39,48)||back){showMoltDetails=false;return;}
                Title("Details");
            }else if(Top("Evolution"))return;
            if(Round("book",350,48,Lilac)){Go(Page.Album);return;}
            if(d.Stage==PetLifeModel.MaxStage){
                factor=PhotoScale(d.Stage,false);
                ui.Station(66,110,258,72);
                ui.Text("E10    ·    Apex form",195,146,22,SignalUI,true);
                if(Button("Then & now",39,577,312,58,HoneyUI)){album=d.Stage;OpenPortrait(true);}
                else if(Button("Open album",39,650,312,58))Go(Page.Album);
                else if(Button("Training records",39,723,312,58))Go(Page.Records);
                return;
            }
            var g=m.Goal;
            if(!showMoltDetails){MoltCard(g);return;}
            bool early=FirstSteps&&!GrowAtE1;
            py=early?331:302;factor=early?.73f:.65f;
            MoltLabels(g);
            StageBadge(85);
            if(early?EarlyGate(g):StandardGate(g))return;
            if(Button("Back to the egg",30,723,330,58,HoneyUI))showMoltDetails=false;
        }

        bool StandardGate(PetGate g){
            ui.Station(18,311,354,370);
            var need=Lowest();
            int good=0,weak=0;
            for(int i=0;i<4;i++){
                if(d.Need[i]>=60)good++;
                if(d.Stats[i]<d.Stats[weak])weak=i;
            }
            if(GoalRow("sun","Days together",d.PetDay,m.NextMoltDay,334,Lilac)){
                Go(d.Recovery!=0?Page.Rest:Page.Sleep);return true;
            }
            if(d.Paced || m.NeedsCampaign){
                int required=GrowAtE1?3:1;
                int cleared=!m.NeedsCampaign?required:GrowAtE1?Clamp(m.NextCampaign-3,0,3):0;
                if(GoalRow("star",GrowAtE1?"Rooms 4–6":"Campaign win",cleared,required,378,Gold)){
                    if(GrowAtE1 && !E1RoomReady)Go(Page.Train);
                    else CampaignMap();
                    return true;
                }
            }else if(GoalRow("pet","Level",d.Level,g.Level,378,Gold)){CampaignMap();return true;}
            if(GoalRow("heart","Needs at 60+",good,4,422,Peach)){CareFor(need);return true;}
            if(GoalRow("train","Training",m.Total,g.Total,466,Mint)){Go(Page.Train);return true;}
            for(int i=0;i<4;i++){
                float x=26+i*85;
                bool ok=d.Stats[i]>=g.Min;
                ui.Box(x,489,82,43,11,Alpha(tones[i],ok?.09f:.2f));
                ui.Text(skills[i],x+41,501,12,tones[i],true);
                ui.Text(d.Stats[i]+" / "+g.Min,x+41,519,13,ok?Mint:White,true);
                if(Hit(x,486,82,49)){ToSkill(i);return true;}
            }
            if(GoalRow("star",GrowAtE1?"Training wins":"Training units",GrowAtE1?d.TrainingWins:d.Wins,
                       GrowAtE1?PetLifeModel.FirstDrills:g.Fresh,558,Gold)||
               GoalRow("drop","Drops cost",d.Drops,g.Drops,602,Mint)||
               GoalRow("crystal","Crystals cost",d.Crystals,g.Crystals,646,Lilac)){
                Go(Page.Train);return true;
            }
            if(d.Paced && GoalRow("star","Total XP",d.XP,g.XP,694,Gold)){
                if(GrowAtE1 && !m.NeedsCampaign && m.FirstDrillsLeft>0)Go(Page.Train);
                else if(m.GrowthRoom>=0)CampaignAction(m.GrowthRoom);
                else Go(Page.Train);
                return true;
            }
            if(!m.Ready){
                hold=0;drag=-1;
                if(GrowAtE1 && d.Recovery==0){
                    var target=NextStep();
                    if(Button(NextLabel(target),30,723,330,58,Mint))FollowStep(target);
                    return true;
                }
                bool nextDay=!m.NeedsCampaign && d.PetDay<m.NextMoltDay && d.XP>=g.XP && d.Wins>=g.Fresh &&
                    m.Total>=g.Total && d.Stats[weak]>=g.Min && d.Drops>=g.Drops && d.Crystals>=g.Crystals;
                bool play=(m.NeedsCampaign || d.XP<g.XP) && m.GrowthRoom>=0;
                string hint=d.Recovery!=0?"Help me recover":nextDay?"Sleep to start a new day":good<4?"Care for me":
                    play?"Earn campaign XP":d.Stats[weak]<g.Min?"Train "+skills[weak]:"Keep training";
                if(Button(hint,30,723,330,58,Mint)){
                    if(d.Recovery!=0)Go(Page.Rest);
                    else if(nextDay)Go(Page.Sleep);
                    else if(good<4)CareFor(need);
                    else if(play)CampaignAction(m.GrowthRoom);
                    else if(d.Stats[weak]<g.Min)ToSkill(weak);
                    else Go(Page.Train);
                }
                return true;
            }
            return false;
        }

        bool hatchSaveFailed;
        void BeginReveal(bool again){
            hatchSaveFailed=false;
            replay=again;
            Go(Page.Reveal);
            ceremonyTime=ceremonySmile=ceremonyLook=ceremonyLids=ceremonyLift=0;
            if(d.Reduced)clock=RevealDone;
            else {py=RevealDeck;factor=again?.87f:.73f;}
            Sound(d.Album[album].Toy==1?"drum_hi":"creature_curious_1");
        }

        void Reveal(){
            var a=d.Album[album];
            bool crown=album==PetLifeModel.MaxStage;
            Color tint=crown?Gold:Lilac;
            if(clock<RevealDone && clock>.3f && (Button("Skip",299,25,78,45)||back)){
                clock=RevealDone;back=false;
            }
            if(clock<RevealDone)Ceremony(a);
            else petTurn=0;
            if(album==1||album==2)GiftBurst(album);
            float panel=RevealPanel;
            if(panel>0){
                DescribeForm(a);
                string note=a.Form.CareKind>=0?CareStory[a.Form.CareKind]:formHistory;
                bool explain=note!=null;
                ui.Box(explain?29:58,90+12*(1-panel),explain?332:274,95,18,Alpha(Navy,.9f*panel));
                string title=a.Form.Species>=0?displayTitle:
                    crown?"Apex form":album==1?"My first form!":album==2?"Growing together!":"Look at me!";
                if(explain)title=albumTitle;
                ui.Text(title,195,117+12*(1-panel),a.Form.Species>=0&&title.Length>15?21:25,Alpha(White,panel),true);
                ui.Text(note??("E"+album+"   ·   "+(crown?"Fully evolved":"A new form")),195,161+12*(1-panel),15,Alpha(tint,panel),true);
            }
            if(clock<RevealDone)return;
            if(!replay && d.HatchReveal){
                if(hatchSaveFailed && !Button("Retry save",39,722,312,58))return;
                if(!m.AcknowledgeHatch()){hatchSaveFailed=true;return;}
            }
            if(replay && d.Incubating){
                ui.Station(26,557,338,132);MemoryNote(a,601);
                if(Button("Album",22,722,161,58)||back){
                    int selected=album;Go(Page.Album);album=selected;
                }else if(Button("Incubator",207,722,161,58,Mint))Go(Page.Evolve);
                return;
            }
            if(!d.Reduced && crown){
                for(int i=0;i<12;i++){
                    float f=Repeat(clock*.45f+i*.31f,1);
                    ui.Icon("spark",30+i*30,480-270*f,12,Alpha(Gold,Sin(f*PI)));
                }
            }
            if(!replay && (album==1||album==2)){
                GiftCard(album);
                if(page!=Page.Reveal)return;
            }else {ui.Station(26,557,338,132);MemoryNote(a,601);}
            if(!replay && OfferRoomAfterMolt())return;
            bool games=!replay && album>=1 && album<=PetLifeModel.ArcadeTiers;
            if(games && Button("Mini games",118,722,154,58,Mint)){
                Go(Page.Train);return;
            }
            if(Button("Album",22,722,games?87:161,58)||back){
                int selected=album;Go(Page.Album);album=selected;return;
            }
            if(Button("Home",games?281:207,722,games?87:161,58,games?default:HoneyUI))Go(Page.Home);
        }

        void MemoryNote(PetMemory a,float y){
            if(a.Stage==0){
                ui.Text("The day we met",195,y,20,LabelUI,true);
                ui.Text("A little light, just for you.",195,y+35,15,SubUI,true);
                return;
            }
            int i=a.Form.Species>=0?a.Form.MemoryToy:a.Toy;
            if(i>=0 && i<ToyNames.Length){
                ui.Dot(195,y-22,20,Alpha(ToyInk[i],.38f));
                ui.Badge(ToyArt[i],195,y-22,47);
                ui.Text(toyMemory,195,y+13,16,LabelUI,true);
            }else ui.Text("We trained together.",195,y+10,17,LabelUI,true);
            long[] counts=a.Care;
            string detail=counts[2]>counts[3]?"You tossed it high. I learned to catch.":
                counts[3]>counts[2]?"I remember our low rolls.":
                counts[0]>counts[1]?"We spent time in the sunshine.":
                counts[1]>counts[0]?"I loved those long naps.":
                counts[6]>counts[7]?"So many little swirls at bath time!":
                counts[4]+counts[5]>0?"You kept me fed.":"We grew together.";
            string line=a.Form.CareKind>=0&&page==Page.Album?CareStory[a.Form.CareKind]:detail;
            ui.Text(line,195,y+42,line.Length>38?13:14,SubUI,true);
        }

        void Album(){
            if(Top("Our album",d.Incubating?Page.Evolve:d.Sleeping?Page.Sleep:Page.Home))return;
            if(Round("camera",350,48,Mint)){OpenPortrait();return;}
            py=462;
            if(album>0 && Round("back",45,316)){album--;React(Act.Peek);}
            if(album<d.Stage && Round("arrow",345,316)){album++;React(Act.Peek);}
            if(Hit(78,169,234,295)){React(Act.Poke);Sound("creature_hi");}
            var a=d.Album[album];
            factor=PhotoScale(album,false);
            DescribeForm(a);
            ui.Station(54,82,282,44);
            ui.Text(albumTitle,195,102,albumTitle.Length>23?15:17,LabelUI,true);
            if(formHistory!=null){
                ui.Box(21,136,348,32,16,Alpha(Navy,.82f));
                ui.Text(formHistory,195,152,14,White,true);
            }
            for(int i=0;i<=d.Stage;i++){
                float x=195+19*(i-d.Stage*.5f),y=formHistory==null?150:186;
                ui.Dot(x,y,i==album?7:4,InkUI);
                ui.Dot(x,y,i==album?5:2.5f,i==album?SignalUI:White);
            }
            ui.Station(14,494,362,206);
            MemoryNote(a,543);
            for(int i=0;i<4;i++){
                float x=67+i*85;
                ui.Box(x-40,605,80,77,14,BaseUI);
                ui.Icon(marks[i],x,621,20,tones[i]);
                ui.Text(skills[i],x,642,12,LabelUI,true);
                ui.Text(albumStats[i],x,663,albumStats[i].Length>7?12:17,LabelUI,true);
            }
            if(d.Incubating){
                if(album>0 && Button("Replay",22,722,161,60)){BeginReveal(true);return;}
                if(Button(m.IncubationLeft==0?"Ready to hatch":"Incubator",album==0?22:207,722,album==0?346:161,60,HoneyUI))Go(Page.Evolve);
                return;
            }
            if(Button(album==0?(d.Sleeping?"Back to sleep":"Back home"):"Replay",22,722,161,60,d.Sleeping&&album==0?Mint:default)){
                if(album==0)Go(d.Sleeping?Page.Sleep:Page.Home);else BeginReveal(true);
                return;
            }
            if(d.Sleeping){if(album>0&&Button("Dreaming",207,722,161,60,Lilac))Go(Page.Sleep);}
            else if(Button("Ink lab",207,722,161,60,HoneyUI))Go(Page.Dye);
        }

        bool CommitInk(PetInkMix mix)=>m.SetInk(mix);

        // Album pages are immutable. A live reveal wears today's pigments
        // throughout, even on the body just before the shell closes.
        PetInkMix ViewedInk(){
            if(page==Page.Dye)return inkDraft;
            if(page==Page.Portrait && currentGlow && album==d.Stage)return d.Ink;
            if(page==Page.Album || page==Page.Portrait || (page==Page.Reveal && replay))
                return d.Album[ViewedStage()].Ink;
            return d.Ink;
        }
    }
}
