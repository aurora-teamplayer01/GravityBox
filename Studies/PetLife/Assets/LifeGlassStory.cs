using UnityEngine;
using static UnityEngine.Mathf;
using static AlienPet.Abyss.PetUI;

namespace AlienPet.Abyss
{
    public sealed partial class LifeGame
    {
        float refusedAt=-10, chamberScale;
        bool showGraduation;
        void BeginGlassStory(){
            if(m.StartGlassStory()){
#if PET_PLAY
                PetLive.Metrics.Event("tutorial_begin","campaign","pet_campaign");
#endif
                ResumeGlassStory();
            }
        }
        void ResumeGlassStory(){
            // Each saved step owns its next destination. The fourth chamber
            // is a view of the real room, with no live attempt until Lv 3.
            if(d.Opening<=4){
                skill=1;lesson=d.Opening-1;
                OpenLesson();
            }else{
                toy=0;
                Go(d.Opening==5?Page.Kitchen:d.Opening==6?Page.Bath:Page.Toys);
            }
        }
        void OpeningSound(){
            if(Round("note",351,48,d.Sound?Mint:Dim)){
                d.Sound=!d.Sound;m.Save();
                if(d.Sound)PlayMusic();else{voice.Stop();music.Stop();QuietTraining();}
            }
            if(!d.Sound)ui.Line(341,37,362,58,2,Peach);
        }
        void GlassPause(){
            Caption("Take your time. Retries are free.",299);
            if(Button("Continue",45,372,300,58,Mint)||back){
                if(campaign.Owner.Paused)campaign.Owner.TogglePause();
                Go(Page.Slime);return;
            }
            if(Button("Start this room again",45,447,300,58)){
                if(campaign.Owner.Paused)campaign.Owner.TogglePause();
                Go(Page.Slime);RetryRoom();return;
            }
            if(Button(d.Reduced?"Reduced motion   On":"Reduced motion   Off",45,522,300,58)){
                d.Reduced=!d.Reduced;m.Save();
            }
            OpeningSound();
        }
        void FinishGlassRoom(){
            if(!openingWon){
                if(!m.CompleteGlassRoom(lesson,trail?.Collected??0))return;
                MetricEnd(true,"complete");
                MetricDrops("campaign",m.LastStarDrops);
                openingWon=true;
                PrepareAward();
                finishAt=clock+.85f;
                Sound("game_win",.6f);
            }
            float t=clock-finishAt+.85f;
            ui.Shade(d.Reduced?.72f:.72f*Clamp01(t*5));
            ui.Box(47,142,296,103,22,Alpha(Navy,.94f));
            ui.Text("ROOM "+ChapterNumbers[lesson]+"   /   GLASS HOUSE",195,172,15,AquaUI,true);
            Title(lesson==2?"Three in a row!":"Room clear!",211);
            AwardPanel(350,t);
            ui.Station(73,541,244,56);
            ui.Icon("apple",102,569,25,Peach);
            float food=(float)d.Need[0]+(d.Reduced?0:7*(1-SmoothStep(0,1,t*1.5f)));
            Meter(129,565,123,food*.01f,food<25?Peach:Gold,9);
            ui.Text(RoundToInt(food).ToString(),283,569,16,White,true);
            if(clock>=finishAt&&Button("Next room   ·   "+ChapterNumbers[lesson+1],38,673,314,60,Mint)){
                openingWon=false;ResumeGlassStory();
            }
        }
        // Only the idle preview of room four uses this framing. The live
        // lesson later loads its own camera with normal aiming coordinates.
        Vector2 HungerCloseup(float t){
            var lens=campaign.Owner.View;
            var centre=campaign.Slime.Centre();
            if(lens.orthographic && !d.Reduced){
                float f=SmoothStep(0,1,t/.56f);
                if(chamberScale<=0)chamberScale=lens.orthographicSize;
                lens.orthographicSize=chamberScale/Lerp(1,2.65f,f);
                var projected=lens.WorldToScreenPoint(centre);
                var pixel=ui.Pixel(195,461);
                var focus=lens.ScreenToWorldPoint(new Vector3(pixel.x,pixel.y,projected.z));
                lens.transform.position+=(centre-focus)*f;
            }
            return ui.Local(lens.WorldToScreenPoint(centre));
        }
        void HungryGlass(){
            Card(70,20,250,55);
            ui.Text(PetExercise.Title(1,3),195,37,17,White,true);
            ui.Text("Room 4",195,59,12,Gold,true);
            bool asked=refusedAt>=0;
            if(!asked){
                Footer("Pull COghe back to jump");
                // Also prompt a player who waits for instructions.
                if(!(p.Down && p.Y>80 && p.Y<750) && clock<4.5f && !back)return;
                refusedAt=clock;
                Sound("creature_hmph");
            }
            float t=clock-refusedAt;
            if(t>.6f && (Button("Take me to the kitchen",37,735,316,62,Mint)||back)){
                if(m.NoticeHunger())Travel(0,Page.Kitchen);
                return;
            }
            Card(39,109,312,98);
            ui.Icon("apple",83,156,39,Peach);
            ui.Text("COghe is hungry!",217,137,20,White,true);
            Meter(128,164,177,(float)d.Need[0]/100,Peach,10);
            ui.Text("Let's eat before we jump.",218,188,13,Peach,true);
            var body=HungerCloseup(t);
            float lift=d.Reduced?65:Lerp(65,126,SmoothStep(0,1,t/.56f));
            float x=Clamp(body.x,40,350),y=Clamp(body.y-lift,246,660);
            float pulse=d.Reduced?0:Sin(t*4.7f);
            ui.Dot(x,y+25,5,Navy);ui.Dot(x,y+38,3,Navy);
            ui.Glow(x,y,45,Alpha(Gold,.22f));
            ui.Dot(x,y,25,White);ui.Dot(x,y,23,Navy);
            ui.Icon("apple",x,y,27+2*pulse,Peach);
            if(p.Down&&p.Y>220&&p.Y<722&&t>1){
                // Repeat the shake, never arm a launch or hide the CTA.
                hungerRepeat=clock;
                Sound("creature_hm",.45f);
            }
        }
        float hungerRepeat=-10;
        void HungryFace(float elapsed){
            float t=clock-Max(refusedAt,hungerRepeat);
            float shake=d.Reduced?0:Wave(t,.12f,.46f,1.38f);
            float side=shake*Sin(5*PI*(t-.12f));
            cloud.Look=-.85f*side;
            pet.ClosedEyes=Max(Blinking(),shake*.76f);
            pet.PetFace=new Vector4(1,-.32f,-.47f,0);
            pet.PetMouth=mouth.To(new Vector4(.13f+.3f*shake,-.94f,.3f,0),28,elapsed);
            pet.PetSkull=skull.To(new Vector4(.19f*side,-.052f,-9,21*side),49,elapsed);
            pet.PetTorso=body.To(new Vector4(.58f,.06f,.035f,.1f*side),24,elapsed);
            pet.PetGesture=new Vector4(-.8f,side,.1f,0);
        }
        void CareSwipe(float x0,float y0,float x1,float y1){
            if(p.Held||clock<.45f)return;
            float t=d.Reduced?.65f:Repeat(clock-.45f,2.25f)/1.8f;
            if(t>1)return;
            float f=SmoothStep(0,1,t);
            float x=Lerp(x0,x1,f),y=Lerp(y0,y1,f);
            float opacity=d.Reduced?.8f:Clamp01(Sin(t*PI)*2.7f);
            for(int i=1;i<=6;i++){
                float a=i/7f;
                ui.Dot(Lerp(x0,x1,a),Lerp(y0,y1,a),2.4f,Alpha(Gold,opacity*.9f));
            }
            LessonHand(x,y,opacity);
        }
        void FirstMeal(){
            if(d.Opening==6){
                CareCue("Level 2   ·   Bath unlocked!");
                ui.Station(109,553,172,105);
                ui.Badge("wash",195,593,78);
                ui.Text("Next up",195,641,15,LabelUI,true);
                if(Button("Give me a bath",38,692,314,62,AquaUI)||Hit(109,553,172,105))Go(Page.Bath);
                return;
            }
            bool close=p.In(75,275,240,254);
            CareCue(drag==0&&close?"Let go to feed me!":"Drag the apple to my mouth");
            if(Hit(88,538,214,183))drag=0;
            ui.Station(88,571,214,149,20,drag==0);
            ui.Box(146,613,98,12,6,Alpha(InkUI,.12f));
            ui.Text("First meal",195,650,20,drag==0?InkUI:LabelUI,true);
            ui.Box(123,673,144,30,15,drag==0?IvoryUI:AquaUI);
            ui.Text("Free    +55",195,688,16,InkUI,true);
            if(drag!=0){
                ui.Badge("feed",195,578+(d.Reduced?0:3*Sin(clock*3)),104);
                CareSwipe(195,570,195,422);return;
            }
            if(p.Up){
                if(p.In(75,275,240,254)){far=travel>314;Eat(0,false);}
                else Say("A little closer!","creature_hm",false);
                drag=-1;return;
            }
            HeldSnack(0,close);
        }
        void FirstUnlock(){
            room=5;py=468;factor=.86f;
            Title("Level 3!",63);
            Caption("We make a great team.",102,Mint);
            Stars(195,322,Repeat(clock*.64f,1),Gold);
            Card(24,512,342,145);
            ui.Icon("arrow",69,559,31,Mint);
            ui.Text("After evolving",217,546,20,White,true);
            ui.Text(PetExercise.Title(1,3),217,574,16,Mint,true);
            ui.Line(48,601,342,601,1,Rim);
            ui.Text("First evolution ready!",195,629,17,Gold,true);
            if(Button("Evolve to E1",34,683,322,58,Lilac)){Go(Page.Evolve);return;}
            if(Button("Home",34,755,322,52))Go(Page.Home);
        }
    }
}
