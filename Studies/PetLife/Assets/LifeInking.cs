using GravityBox.Venom;
using UnityEngine;
using static AlienPet.Abyss.PetUI;
using static UnityEngine.Mathf;

namespace AlienPet.Abyss
{
    public sealed partial class LifeGame
    {
        // Only Done writes to the pet. One undo record per stroke, including
        // the colour displaced by a fifth ink, never one per rendered frame.
        PetInkMix inkDraft;
        readonly (PetInkMix Mix,bool Reset)[] inkHistory=new (PetInkMix,bool)[12];
        int inkSteps,inkChoice,inkReplace;
        bool inkReset,inkFromHome,inkFromTraining;
        Lineage inkSpecimen;
        // Leave room below the front edge of the broad adult footprint.
        float InkDeck=>ViewedForm().Stage>0?473:488;
        const int InkDrag=1;
        const float InkDose=2.5f;

        void BeginInking(){
            inkSpecimen=null;
            inkDraft=d.Ink.Copy();
            System.Array.Clear(inkHistory,0,inkHistory.Length);
            inkChoice=1;inkReplace=-1;inkSteps=0;inkReset=false;
        }

        void RememberInk(){
            if(inkSteps==inkHistory.Length){
                inkSteps--;
                System.Array.Copy(inkHistory,1,inkHistory,0,inkSteps);
            }
            inkHistory[inkSteps++]=(inkDraft.Copy(),inkReset);
        }

        int InkSlot(){
            int free=-1;
            for(int i=0;i<PetInkMix.Slots;i++){
                if(inkDraft.Inks[i]==inkChoice)return i;
                if(free<0 && inkDraft.Inks[i]==0)free=i;
            }
            return free>=0?free:inkReplace;
        }

        bool InkHit(ref Vector2 tip,out Vector3 local){
            // The release aims just above a fingertip so the point of contact
            // stays visible. Fall back to the exact touch on narrow edges.
            if(UnityEngine.InputSystem.EnhancedTouch.Touch.activeTouches.Count>0 &&
                pet.InkContact(world.View,ui,tip.x,tip.y-26,out local)){
                tip.y-=26;
                return true;
            }
            return pet.InkContact(world.View,ui,tip.x,tip.y,out local);
        }

#if PET_AD_LAB || UNITY_STANDALONE
        // Lab-only fitting room. Display a sample body, never replace the
        // active model, its album or its save. Keep the same unsaved ink mix.
        void InkSample(){
            if(d.Guided)return;
            bool enabled=AdLab;
#if UNITY_STANDALONE
            enabled|=qa!=null && qa.EndsWith("sample-ink-checks",System.StringComparison.Ordinal);
#endif
            if(!enabled)return;
            int index;
            if(inkSpecimen==null){
                if(!Button("Try E10",275,24,100,48))return;
                index=4;
            }else{
                int count=LifeAtlasSamples.Counts[LifeAtlasSamples.Families];
                if(Round("back",43,144))index=(inkSpecimen.Species+count-1)%count;
                else if(Round("arrow",347,144))index=(inkSpecimen.Species+1)%count;
                else return;
            }
            var sample=LifeAtlasSamples.Make(LifeAtlasSamples.Families,index);
            inkSpecimen=sample.Data.Album[PetLifeModel.MaxStage].Body;
        }
#endif

        void Dye(){
            if(Top(inkSpecimen==null?"Ink Lab":"E10 preview",inkFromTraining?Page.Train:inkFromHome?Page.Home:Page.Album)){
                inkSpecimen=null;inkFromHome=inkFromTraining=false;return;
            }
#if PET_AD_LAB || UNITY_STANDALONE
            InkSample();
#endif
            py=InkDeck;factor=PhotoScale(ViewedForm(),false);
            if(p.Down){hold=0;drag=-1;}
            for(int i=0;i<COgheInks.Catalog.Length;i++){
                if(!Hit(22+58*(i%6),583+67*(i/6),56,62))continue;
                if(inkChoice!=i+1)inkReplace=-1;
                inkChoice=i+1;drag=InkDrag;
            }
            for(int s=0;s<PetInkMix.Slots;s++){
                if(inkDraft.Inks[s]==0||!Hit(156+s*52,526,50,51))continue;
                if(InkSlot()<0||inkReplace>=0)inkReplace=s;
                else inkChoice=inkDraft.Inks[s];
                drag=InkDrag;
            }
            if(p.Down && p.In(0,170,390,333))drag=InkDrag;
            int slot=InkSlot();
            bool touching=drag==InkDrag && (p.Held||p.Up) && p.In(0,170,390,333);
            bool injecting=false;
            var tip=new Vector2(p.X,p.Y);
            if(touching && slot>=0 && dt>0 && hold<InkDose && InkHit(ref tip,out var local)){
                if(hold==0){
                    RememberInk();
                    if(inkDraft.Inks[slot]!=inkChoice){
                        for(int i=slot;i<inkDraft.Amount.Length;i+=PetInkMix.Slots)inkDraft.Amount[i]=0;
                        inkDraft.Inks[slot]=inkChoice;
                    }
                    inkReplace=-1;
                    Sound("creature_pop",.35f);
                }
                float step=Min(InkDose-hold,dt);
                hold+=step;
                pet.InjectInk(inkDraft,slot,local,step,hold);
                injecting=true;
            }
            pet.SpreadInk(inkDraft,dt);
            if(p.Up||!p.Held||drag<0){
                if(hold>0){
                    React(Act.Cuddle);
                    Sound("mbox_4",.32f);
                }
                hold=0;drag=-1;
            }

            InkTray(slot,injecting);
            if(InkAction("Undo",24,96,inkSteps>0)){
                (inkDraft,inkReset)=inkHistory[--inkSteps];inkReplace=-1;
            }
            bool canReset=!inkDraft.Empty || (!inkReset && d.Dye>0);
            if(InkAction("Reset",128,98,canReset)){
                RememberInk();
                inkDraft.Clear();inkReplace=-1;inkReset=true;
                Sound("wash_rinse",.22f);
            }
            if(InkAction(inkSpecimen==null?"Done":"My pet",234,132,true)){
                if(inkSpecimen!=null){
                    inkSpecimen=null;
                    py=InkDeck;factor=PhotoScale(d.Stage,false);
                    return;
                }
                if(!inkReset && inkDraft.SameAs(d.Ink)){Go(inkFromTraining?Page.Train:Page.Home);inkFromHome=inkFromTraining=false;return;}
                if(CommitInk(inkDraft)){
#if PET_PLAY
                    PetLive.Metrics.Event(inkDraft.Empty?"style_rinse":"style_inject","stage",d.Stage);
#endif
                    Go(inkFromTraining?Page.Train:Page.Home);
                    inkFromHome=inkFromTraining=false;
                    React(Act.Joy);Sound("creature_happy",.45f);
                }
                return;
            }
            if(slot<0)return;
            bool carrying=drag==InkDrag && (touching||travel>9);
            if(carrying)DrawSyringe(tip,COgheInks.Catalog[inkChoice-1],hold/InkDose,injecting);
            else if(inkSpecimen==null && inkDraft.Empty && !inkReset && clock>4)
                CareSwipe(50+58*((inkChoice-1)%6),614+67*((inkChoice-1)/6),195,405);
        }

        bool InkAction(string label,float left,float width,bool enabled){
            bool done=label=="Done"||label=="My pet";
            float y=738+(!d.Reduced&&enabled&&p.Held&&p.In(left,738,width,54)&&drag<0?2:0);
            Color tone=done?BaseUI:enabled?LabelUI:Alpha(SubUI,.65f);
            if(done)ui.Station(left,y,width,54,17,true);
            else ui.Box(left,y,width,54,17,enabled?EdgeUI:C(0x1a3644));
            float cx=left+width*.5f,cy=y+27;
            if(done)ui.Icon(label=="Done"?"check":"back",cx-29,cy,22,tone);
            else if(label=="Undo"){
                ui.Line(cx-31,cy-4,cx-23,cy-4,2,tone);
                ui.Line(cx-31,cy-4,cx-26,cy-9,2,tone);
                ui.Line(cx-31,cy-4,cx-26,cy+1,2,tone);
                ui.Arc(cx-23,cy+1,5,2,-PI*.5f,PI*.5f,tone);
                ui.Line(cx-23,cy+6,cx-28,cy+6,2,tone);
            }else ui.Icon("rotate",cx-26,cy,21,tone);
            ui.Text(label,cx+12,cy,done?19:16,tone,true);
            return enabled&&Hit(left,738,width,54);
        }

        void InkTray(int slot,bool injecting){
            COgheInk ink=COgheInks.Catalog[inkChoice-1];
            string cue=slot<0?"Choose a colour to replace":
                hold>=InkDose?"Lift to refill":
                injecting?"Move slowly to spread the ink":
                inkReplace>=0?"Hold on COghe to swap":
                inkDraft.Empty?"Pick a colour and hold on COghe":
                "Hold on COghe to blend";
            if(inkSpecimen!=null){
                ui.Box(76,122,238,44,18,DeckUI);
                ui.Text(slot<0?cue:SpeciesName(inkSpecimen.Species),195,144,slot<0?15:19,slot<0?HoneyUI:LabelUI,true);
            }else{
                float w=cue.Length>26?328:275;
                ui.Box(195-w*.5f,126,w,42,20,DeckUI);
                ui.Text(cue,195,147,17,slot<0?HoneyUI:LabelUI,true);
            }
            ui.Station(12,507,366,303,19);
            ui.Orb(39,530,11,ink.Accent,ink.Color);
            ui.Text(ink.Name,58,530,20,LabelUI,true,TextAnchor.MiddleLeft);
            // Pet Life uses the same bottles as the release game. Describe
            // the opaque finish here without changing the shared catalogue.
            string finish=ink.Id switch{
                "INK_OCEAN"=>"Deep gloss",
                "INK_FIREFLY"=>"Glow",
                "INK_AURORA"=>"Iridescent",
                "INK_GALAXY"=>"Nebula",
                "INK_PRISM"=>"Rainbow",
                _=>ink.Material
            };
            ui.Text(finish,26,557,14,SubUI,true,TextAnchor.MiddleLeft);
            ui.Text(slot<0?"Replace":"My mix",259,523,15,slot<0?HoneyUI:SubUI,true);
            for(int i=0;i<PetInkMix.Slots;i++){
                float x=181+i*52;
                int id=inkDraft.Inks[i];
                bool focus=id!=0&&(slot<0||slot==i);
                if(focus)ui.Dot(x,553,19,slot<0||i==inkReplace?HoneyUI:SignalUI);
                ui.Dot(x,553,16,id==0?EdgeUI:BaseUI);
                if(id==0)continue;
                COgheInk current=COgheInks.Catalog[id-1];
                ui.Orb(x,553,14,Color.Lerp(current.Color,current.Accent,.40f),current.Color);
                ui.Arc(x,553,11,2,3.55f,4.65f,White);
                if(i==inkReplace)ui.Icon("rotate",x,553,20,BaseUI);
            }
            ui.Box(27,580,336,1,0,EdgeUI);
            for(int i=0;i<COgheInks.Catalog.Length;i++){
                float x=50+58*(i%6),y=614+67*(i/6);
                DrawInkSwatch(COgheInks.Catalog[i],x,y,i+1==inkChoice);
            }
        }

        void DrawInkSwatch(COgheInk ink,float x,float y,bool chosen){
            if(chosen){
                ui.Box(x-27,y-27,54,54,19,SignalUI);
                ui.Box(x-25,y-25,50,50,17,BaseUI);
            }
            Color hue=ink.Color;
            Color hi=Color.Lerp(hue,ink.Accent,ink.Fx.y>.5f?.72f:.38f);
            Color low=Color.Lerp(hue,BaseUI,.13f);
            ui.Box(x-22,y-22,44,44,15,Color.Lerp(hi,White,.58f));
            if(ink.Fx.z>=1){
                // Prism has a turquoise crown and warm base, unlike Pearl.
                ui.Gradient(x-21,y-21,42,42,14,C(0x63f1ff),C(0xff948e));
                ui.Glow(x,y,23,C(0xae56fa,.93f));
            }else{
                ui.Gradient(x-21,y-21,42,42,14,hi,low);
                ui.Glow(x,y+5,16,Alpha(hue,.69f));
            }
            ui.Glow(x-8,y-11,9,Alpha(White,.79f));
            ui.Dot(x-9,y-12,2.2f,Alpha(White,.64f));
            if(ink.Fx.x>.5f||ink.Fx.z>.3f||ink.Surface.z>.14f){
                Color glint=hue.grayscale>.85f&&ink.Fx.z<1?C(0x627e9c):LabelUI;
                ui.Icon("spark",x+1,y+3,17,glint);
                ui.Icon("spark",x+9,y-5,8,glint);
            }
            if(chosen){
                ui.Dot(x+18,y-18,10.5f,LabelUI);
                ui.Icon("check",x+18,y-18,15,BaseUI);
            }
        }

        // All dimensions are along the barrel axis, with the needle tip at
        // the exact hit point. Flip near the right edge to keep the dose visible.
        void DrawSyringe(Vector2 tip,COgheInk ink,float dose,bool dispensing){
            Vector2 axis=new(tip.x>292?-.61f:.61f,-.792f);
            Vector2 cross=new(-axis.y,axis.x);
            void Stroke(float a,float b,float offset,float width,Color tint){
                Vector2 from=tip+axis*a+cross*offset,to=tip+axis*b+cross*offset;
                ui.Line(from.x,from.y,to.x,to.y,width,tint);
            }
            void Bar(float u,float half,float width,Color color){
                Vector2 a=tip+axis*u-cross*half,b=tip+axis*u+cross*half;
                ui.Line(a.x,a.y,b.x,b.y,width,color);
            }
            float piston=81-50*dose;
            if(dispensing){
                ui.Glow(tip.x,tip.y,24,Alpha(ink.Accent,.32f));
                ui.Arc(tip.x,tip.y,18,4,-PI*.5f,-PI*.5f+2*PI*dose,HoneyUI);
            }
            Stroke(0,24,0,4,InkUI);
            Stroke(1,24,0,2,White);
            Stroke(17,30,0,12,InkUI);
            Stroke(19,30,0,8,HoneyUI);
            Stroke(25,89,0,26,InkUI);
            Stroke(27,87,0,22,C(0xc5e4f2));
            Stroke(29,piston,0,18,ink.Color);
            Stroke(29,piston,5,4,Color.Lerp(ink.Color,ink.Accent,.32f));
            Stroke(piston,89,0,16,White);
            float thumb=125-25*dose;
            Stroke(piston,thumb,0,10,InkUI);
            Stroke(piston+3,thumb,0,6,IvoryUI);
            Bar(piston,10,5,InkUI);
            for(int i=0;i<5;i++)Stroke(37+i*9,39+i*9,6,i%2==0?8:5,Alpha(InkUI,.76f));
            Stroke(32,82,-8,2,Alpha(White,.7f));
            Bar(88,20,10,InkUI);Bar(88,18,6,IvoryUI);
            Bar(thumb,14,11,InkUI);Bar(thumb,12,7,HoneyUI);
            ui.Dot(tip.x,tip.y,5,ink.Color);ui.Dot(tip.x-1,tip.y-1,2,ink.Accent);
        }
    }
}
