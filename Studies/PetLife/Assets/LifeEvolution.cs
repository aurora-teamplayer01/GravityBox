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
            var form=entry.Form;
            if(form==titledForm)return;
            titledForm=form;
            displayTitle=FormTitle(form);
            formHistory=FormHistory(d,form);
            albumTitle="E"+entry.Stage+"   ·   "+(form.Species>=0?displayTitle:
                entry.Stage==0?"Hatchling":entry.Stage==9?"Fully evolved":"Evolution "+entry.Stage);
            int i=form.Species>=0?form.MemoryToy:entry.Toy;
            toyMemory=(uint)i<ToyNames.Length?(form.Species>=0?"I remember   ·   ":"Our favourite   ·   ")+ToyNames[i]:null;
        }
        const int HoldEvolve=66;
        const float RevealAt=2.6f, LandAt=4.8f, RevealDone=6.5f;
        static readonly Color[] Inks={Color.clear,C(0x5bf0cd),C(0x73bbff),C(0xba85fc),C(0xff7496),C(0xffbb63)};
        static readonly string[] InkNames={"Natural","Mint","Cobalt","Violet","Rose","Amber"};
        Color Pigment(int dye)=>(uint)dye<Inks.Length?Inks[dye]:Color.clear;

        // Replay reads two existing pages. The player's actual stage, wallet,
        // training scores and current pigment are never changed by the viewer.
        int ViewedStage()=>page==Page.Album||page==Page.Portrait?album:page==Page.Reveal?
            Max(0,album-(clock<RevealAt?1:0)):d.Stage;
        Lineage ViewedForm()=>m.At(ViewedStage());
        Color ViewedTint(){
            if(page==Page.Reveal && clock<RevealAt && !replay)return Pigment(d.PreviousDye);
            if(page==Page.Portrait && currentGlow && album==d.Stage)return Pigment(d.Dye);
            return Pigment(page==Page.Reveal || page==Page.Album || page==Page.Portrait?d.Album[ViewedStage()].Dye:d.Dye);
        }

        bool GoalRow(string icon,string name,long current,int goal,float y,Color tint){
            bool done=current>=goal;
            ui.Icon(icon,50,y,20,tint);
            ui.Text(name,72,y,15,White,true,TextAnchor.MiddleLeft);
            ui.Text(current+" / "+goal,309,y,15,done?Mint:White,true,TextAnchor.MiddleRight);
            ui.Icon(done?"check":"arrow",337,y,16,done?Mint:Dim);
            return !done&&Hit(23,y-21,344,42);
        }

        void Evolution(){
            if(Top("Evolution lab"))return;
            if(Round("book",350,48,Lilac)){Go(Page.Album);return;}
            if(d.Stage==9){
                Card(61,105,268,94);
                Title("Apex form",134);
                Caption("E9   ·   Fully evolved",182,Gold);
                if(Button("Then & now",39,577,312,58,Mint)){album=d.Stage;OpenPortrait(true);}
                else if(Button("Open album",39,650,312,58))Go(Page.Album);
                else if(Button("Training records",39,723,312,58))Go(Page.Records);
                return;
            }
            var g=m.Goal;
            py=331;factor=.73f;
            Caption("E"+d.Stage+"    ·    Next stage   E"+(d.Stage+1),95,Lilac);
            if(FirstSteps){
                if(EarlyGate(g))return;
            }else if(StandardGate(g))return;
            Caption("This form stays until the next stage.",703);
            if(Hit(30,723,330,58))drag=HoldEvolve;
            if(!p.Held||!p.In(10,703,370,98))drag=-1;
            hold=drag==HoldEvolve?hold+dt:0;
            ui.Plate(30,723,330,58,24,White,Lilac);
            Meter(58,771,274,hold,Mint,4);
            ui.Text("Hold to evolve",195,748,18,Navy,true);
            if(hold<1)return;
            hold=0;drag=-1;
            // Commit before playing a single frame of the ceremony.
            if(!m.Evolve())return;
            album=d.Stage;
            BeginReveal(false);
        }

        bool StandardGate(PetGate g){
            Card(18,353,354,328);
            var need=Lowest();
            int good=0,weak=0;
            for(int i=0;i<4;i++){
                if(d.Need[i]>=60)good++;
                if(d.Stats[i]<d.Stats[weak])weak=i;
            }
            if(GoalRow("pet","Level",d.Level,g.Level,378,Gold)){Go(Page.Rest);return true;}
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
            if(GoalRow("star","Wins this stage",d.Wins,g.Fresh,558,Gold)||
               GoalRow("drop","Drops cost",d.Drops,g.Drops,602,Mint)||
               GoalRow("crystal","Crystals cost",d.Crystals,g.Crystals,646,Lilac)){
                Go(Page.Train);return true;
            }
            if(!m.Ready){
                hold=0;drag=-1;
                string hint=d.Recovery!=0?"Help me recover":good<4?"Care for me":
                    d.Level<g.Level?(m.TrainingXPLeft>0?"Train for +2 XP":"Earn care XP"):d.Stats[weak]<g.Min?"Train "+skills[weak]:"Keep training";
                if(Button(hint,30,723,330,58,Mint)){
                    if(d.Recovery!=0)Go(Page.Rest);
                    else if(good<4)CareFor(need);
                    else if(d.Level<g.Level)Go(m.TrainingXPLeft>0?Page.Train:Page.Rest);
                    else if(d.Stats[weak]<g.Min)ToSkill(weak);
                    else Go(Page.Train);
                }
                return true;
            }
            return false;
        }

        void BeginReveal(bool again){
            replay=again;
            Go(Page.Reveal);
            ceremonyTime=ceremonySmile=ceremonyLook=ceremonyLids=ceremonyLift=0;
            if(d.Reduced)clock=RevealDone;
            else {py=RevealDeck;factor=again?.87f:.73f;}
            Sound(d.Album[album].Toy==1?"drum_hi":"creature_curious_1");
        }

        void Reveal(){
            var a=d.Album[album];
            bool crown=album==9;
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
                bool explain=formHistory!=null;
                ui.Box(explain?29:58,90+12*(1-panel),explain?332:274,95,18,Alpha(Navy,.9f*panel));
                string title=a.Form.Species>=0?displayTitle:
                    crown?"Apex form":album==1?"My first form!":album==2?"Growing together!":"Look at me!";
                if(explain)title=albumTitle;
                ui.Text(title,195,117+12*(1-panel),a.Form.Species>=0&&title.Length>15?21:25,Alpha(White,panel),true);
                ui.Text(formHistory??("E"+album+"   ·   "+(crown?"Fully evolved":"A new form")),195,161+12*(1-panel),15,Alpha(tint,panel),true);
            }
            if(clock<RevealDone)return;
            if(!d.Reduced && crown){
                for(int i=0;i<12;i++){
                    float f=Repeat(clock*.45f+i*.31f,1);
                    ui.Icon("spark",30+i*30,480-270*f,12,Alpha(Gold,Sin(f*PI)));
                }
            }
            if(!replay && (album==1||album==2)){
                GiftCard(album);
                if(page!=Page.Reveal)return;
            }else {Card(32,563,326,122,17);MemoryNote(a,601);}
            if(Button("Album",22,722,161,58,Lilac)||back){
                int selected=album;Go(Page.Album);album=selected;return;
            }
            if(Button("Home",207,722,161,58,Mint))Go(Page.Home);
        }

        void MemoryNote(PetMemory a,float y){
            if(a.Stage==0){
                Caption("The day we met",y,White);
                Caption("A little light, just for you.",y+35,Mint);
                return;
            }
            int i=a.Form.Species>=0?a.Form.MemoryToy:a.Toy;
            if(i>=0 && i<ToyNames.Length){
                ui.Icon(ToyIcons[i],195,y-20,27,ToyInk[i]);
                Caption(toyMemory,y+10,ToyInk[i]);
            }else Caption("We trained together.",y+10,White);
            long[] counts=a.Care;
            string detail=counts[2]>counts[3]?"You tossed it high. I learned to catch.":
                counts[3]>counts[2]?"I remember our low rolls.":
                counts[0]>counts[1]?"We spent time in the sunshine.":
                counts[1]>counts[0]?"I loved those long naps.":
                counts[6]>counts[7]?"So many little swirls at bath time!":
                counts[4]+counts[5]>0?"You kept me fed.":"We grew together.";
            Caption(detail,y+43);
        }

        void Album(){
            if(Top("Our album",d.Sleeping?Page.Sleep:Page.Home))return;
            if(Round("camera",350,48,Mint)){OpenPortrait();return;}
            py=462;factor=.87f;
            if(album>0 && Round("back",45,316)){album--;React(Act.Peek);}
            if(album<d.Stage && Round("arrow",345,316)){album++;React(Act.Peek);}
            if(Hit(78,169,234,295)){React(Act.Poke);Sound("creature_hi");}
            var a=d.Album[album];
            DescribeForm(a);
            Caption(albumTitle,formHistory==null?99:89,Gold);
            if(formHistory!=null)Caption(formHistory,115,White);
            for(int i=0;i<=d.Stage;i++)ui.Dot(195+19*(i-d.Stage*.5f),formHistory==null?136:141,i==album?5:3,i==album?Mint:Rim);
            Card(18,491,354,203);
            MemoryNote(a,534);
            for(int i=0;i<4;i++){
                float x=67+i*85;
                ui.Icon(marks[i],x,625,22,tones[i]);
                ui.Text(a.Stats[i].ToString(),x,662,17,White,true);
            }
            if(Button(album==0?"Back home":"Replay",22,722,161,58)){
                if(album==0)Go(Page.Home);else BeginReveal(true);
                return;
            }
            if(d.Sleeping){if(Button("Dreaming",207,722,161,58,Lilac))Go(Page.Sleep);}
            else if(Button("Dye COghe",207,722,161,58,Mint))Go(Page.Dye);
        }

        void Dye(){
            if(Top("Glow colours",Page.Album))return;
            Caption("E"+d.Stage+"   ·   "+InkNames[(uint)d.Dye<Inks.Length?d.Dye:0],100,Mint);
            Card(41,543,308,40);Caption("Change the glow, keep your shape.",563);
            for(int i=0;i<Inks.Length;i++){
                float x=55+56*i;
                Color c=i==0?Navy:Inks[i];
                ui.Dot(x,618,25,d.Dye==i?White:Rim);
                ui.Orb(x,618,21,Color.Lerp(c,White,.3f),c);
                if(i==0)ui.Icon("rotate",x,618,23,White);
                else if(d.Dye==i)ui.Icon("check",x,618,20,Navy);
                if(Hit(x-26,592,52,52)){
                    d.Dye=i;
                    if(m.Save())React(Act.Joy);
                }
            }
            if(d.PreviousDye>0 && d.PreviousDye!=d.Dye && Button("Wear previous glow",83,662,224,46)){
                d.Dye=d.PreviousDye;
                m.Save();
            }
            if(Button("Done",38,722,314,58,Mint))Go(Page.Home);
        }
    }
}
