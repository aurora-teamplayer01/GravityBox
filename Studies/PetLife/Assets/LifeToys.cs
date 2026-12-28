using UnityEngine;
using static AlienPet.Abyss.PetUI;
using static UnityEngine.Mathf;

namespace AlienPet.Abyss
{
    public sealed partial class LifeGame
    {
        static readonly string[] ToyNames={"Orbit ball","Drums","Air horn","Bubbles","Spinning top","Music box","Lantern","Twin ink","Little band"};
        static readonly string[] ToyArt={"play","drums","horn","bubbles","top","musicbox","lantern","twin","band"};
        static readonly string[] ToyIcons={"ball","drum","horn","bath","rotate","note","sun","draw","music"};
        static readonly string[] ToySounds={"drum_lo","horn_1","creature_ack_2"};
        static readonly string[] HornKeys={"horn_0","horn_1","horn_2"};
        static readonly string[] Chimes={"mbox_0","mbox_2","mbox_4","mbox_7","mbox_5","mbox_4","mbox_2","mbox_1"};
        static readonly string[] ToyPips={"drum","horn","note"};
        static readonly Color[] ToyInk={
            C(0x83e4fc),C(0xff9e87),C(0xffcf74),C(0x88f6cd),C(0xdab5ff),
            C(0xe3baff),C(0xffd977),C(0x6cebd2),C(0xffad9b)
        };
        int toy;
        int playStep,echoIndex,toyMask,strokeN,lofts;
        readonly int[] phrase=new int[3],toyShelf=new int[ToyNames.Length];
        readonly Vector2[] doodle=new Vector2[56];
        float playWait,response,span,squish,twist,keyTurn,originX,way;
        bool lofty,answered;
        const int ToyDrag=87;
        Color Tint=>ToyInk[toy];
        float Phase=>span>0?Clamp01(1-response/span):0;
        float Motion=>d.Reduced?0:1;
        float ToySize=>.82f+.46f*(1-Ramp(d.Stage,1,6));
        bool Busy=>span>0 || playWait>0;
        bool Handling=>drag==ToyDrag;

        // Switching toys, leaving the room or losing focus retires every
        // in-flight reply. Only a completed exchange can award Joy.
        void ClearToys(){
            if(Handling)drag=-1;
            playStep=echoIndex=toyMask=strokeN=lofts=0;
            playWait=response=span=squish=twist=keyTurn=0;
            originX=195;way=1;lofty=answered=false;volley=default;volleyLift=0;
        }

        // Stable item IDs remain the keys in the save and in a duet. Early
        // gifts such as Bubbles are shown before locked lower-index toys.
        void ArrangeShelf(){
            int slot=0;
            for(int i=0;i<ToyNames.Length;i++)if(d.Toys[i]!=0)toyShelf[slot++]=i;
            for(int i=0;i<ToyNames.Length;i++)if(d.Toys[i]==0)toyShelf[slot++]=i;
        }

        void Shop(){
            room=5;
            if(drag>=0&&d.Toys[drag]!=0){
                // An owned item can be picked up and put down on the deck.
                // Releasing a tap works too. Dragging never buys another toy.
                if(back){drag=-1;return;}
                if(p.Up){toy=drag;Go(Page.Toys);return;}
                Title(ToyNames[drag]);
                py=473;factor=ToySize;
                ui.Glow(195,598,111,Alpha(AquaUI,.38f));
                ui.Box(126,618,138,10,5,Alpha(InkUI,.37f));
                ui.Badge(ToyArt[drag],Clamp(p.X,44,346),Clamp(p.Y,129,710),104);
                ui.Station(77,739,236,46);
                ui.Text("Let go to play",195,762,17,LabelUI,true);
                return;
            }
            visible=false;
            ui.Shade(.25f);
            if(Top("Toy chest",Page.Toys))return;
            Wallet();
            if(time>=until&&string.IsNullOrEmpty(m.Error)){
                ui.Station(30,122,330,39);
                ui.Text("Pick a toy and drag it out",195,141,15,LabelUI,true);
            }
            ArrangeShelf();
            for(int slot=0;slot<toyShelf.Length;slot++){
                int i=toyShelf[slot];
                float x=16+slot%3*122,y=182+slot/3*167;
                var c=ToyInk[i];
                int level=PetLifeModel.ToyLevel[i],price=PetLifeModel.ToyCost[i];
                bool own=d.Toys[i]!=0,ready=own || d.Level>=level,buy=ready && !own;
                bool picked=own && i==toy;
                ui.Plate(x,y,114,156,17,picked?SignalUI:EdgeUI,picked?C(0x285b55):ready?DeckUI:BaseUI);
                float cx=x+57;
                ui.Dot(cx,y+49,35,Alpha(c,ready?.28f:.10f));
                ui.Badge(ToyArt[i],cx,y+46,ready?88:71);
                if(i==d.Favorite)ui.Badge("heart",x+94,y+19,24);
                ui.Text(ToyNames[i],cx,y+96,15,ready?LabelUI:SubUI,true);
                ui.Box(x+10,y+115,94,30,14,own?SignalUI:buy?IvoryUI:DeckUI);
                if(own)ui.Text(picked?"Playing":"Play",cx,y+130,14,InkUI,true);
                else if(buy && price==0)ui.Text("Free",cx,y+130,14,InkUI,true);
                else {
                    if(buy)ui.Badge("drop",x+30,y+130,24);
                    else ui.Icon("lock",x+30,y+130,16,SubUI);
                    ui.Text(buy?price.ToString():"Lv "+level,x+65,y+130,14,buy?InkUI:SubUI,true);
                }
                if(Hit(x,y,114,156))drag=i;
                if(drag!=i || !p.Up || !p.In(x,y,114,156))continue;
                if(own){toy=i;Go(Page.Toys);return;}
                if(!ready)Say("Unlocks at level "+level,"glass_tok",false);
                else if(d.Recovery!=0)Say("Let's recover first","creature_hm",false);
                else if(d.Drops<price)Say("Earn "+(price-d.Drops)+" more Drops in training","glass_tok",false);
                else {Offer(true,i);return;}
            }
            if(Button("Play together",43,713,304,61,Mint))Go(Page.Toys);
        }

        void Toys(bool shortcut=false){
            if(toy<0||toy>=9||d.Toys[toy]==0)toy=0;
            room=5; py=473;factor=ToySize;
            if(Top(ToyNames[toy]))return;
            NeedBar(3);
            if(!d.Guided){
                if(Button("Toy chest",shortcut?22:57,739,shortcut?137:276,58,shortcut?default:Mint)){Go(Page.Shop);return;}
                if(Round("pet",351,48)){Go(Page.Home);return;}
                // Page through owned toys only. Never interrupt a throw or
                // the answering part of a duet, or turn a swipe into a buy.
                if(!Busy && !Handling && playStep==0){
                    int next=OwnedToy(1);
                    if(next!=toy){
                        if(Round("back",48,699)){toy=OwnedToy(-1);Go(Page.Toys);return;}
                        if(Round("arrow",342,699)){toy=next;Go(Page.Toys);return;}
                    }
                }
            }

            if(playWait>0){
                playWait=Max(0,playWait-dt);
                if(playWait==0)ClearToys();
            }
            squish=Max(0,squish-dt*3.8f);
            if(response>0)response=Max(0,response-dt);
            string cue;
            switch(toy){
                case 0:cue=CatchMoon();break;
                case 1:cue=BeatDrum();break;
                case 2:cue=ReefHorn();break;
                case 3:cue=BlowBubbles();break;
                case 4:cue=TwirlTop();break;
                case 5:cue=WindBox();break;
                case 6:cue=DanceLight();break;
                case 7:cue=MirrorInk();break;
                default:cue=Concert();break;
            }
            CareCue(playWait>0?"Again?":cue);
            int count=toy==3||toy==7?1:toy==4||toy==5?2:3;
            if(span>0){
                float f=Phase;
                Meter(116,696,158,f,Tint);
                if(response<=0){
                    span=0;
                    if(toy==0){if(answered&&volley.Bounced&&++playStep>=3)ShareJoy();}
                    else ShareJoy();
                }
            }else{
                for(int i=0;i<count;i++){
                    float x=195+(i-(count-1)*.5f)*27;
                    ui.Dot(x,699,9,Navy);
                    ui.Dot(x,699,6,i<playStep||playWait>0?Tint:Rim);
                }
            }
            stretch*=1-Motion*.08f*squish;
        }

        int OwnedToy(int step){
            for(int i=1;i<ToyNames.Length;i++){
                int id=(toy+step*i+ToyNames.Length)%ToyNames.Length;
                if(d.Toys[id]!=0)return id;
            }
            return toy;
        }

        void Reply(float seconds){
            drag=-1;response=span=seconds;echoIndex=-1;answered=false;
        }
        void ShareJoy(){
            // Freeze repeat touches until both voices have finished.
            playWait=1.64f;
            double before=d.Need[3];
#if PET_PLAY
            bool guided=d.Opening==7;
            int beforeDrops=d.Drops;
#endif
            if(!m.Play(toy,lofts>=2,way<0))return;
#if PET_PLAY
            if(guided && d.Opening==8){
                MetricDrops("tutorial",d.Drops-beforeDrops);
                PetLive.Metrics.Event("tutorial_complete","campaign","pet_campaign");
            }
            MetricCare("toy");
#endif
            int delta=RoundToInt((float)(d.Need[3]-before));
            Say(delta>0?"Together!   +"+delta+" Joy":"That was fun!","creature_happy");
        }

        void MusicNote(float x,float y,float u,Color c){
            if(u<0||u>=1)return;
            float a=Sin(u*PI);
            ui.Glow(x,y,35,Alpha(c,.4f*a));
            ui.Icon("note",x+Motion*Sin(7*u)*13,y-Motion*57*u,17+7*a,Alpha(c,a));
        }

        void Moon(float x,float y,float r){
            ui.Glow(x,y,2.05f*r,Alpha(ToyInk[0],.38f));
            float spin=0,compress=0;
            if(span>0&&!d.Reduced){
                float t=volley.Clock;
                spin=way*(4.1f*Min(t,volley.Hit)-4.8f*Max(0,t-volley.Hit));
                if(answered){
                    float touch=Clamp01((t-volley.Hit)/OrbitVolley.Contact);
                    float bounce=Clamp01((t-volley.Floor+.015f)/.074f);
                    compress=.16f*Sin(PI*touch)+.12f*Sin(PI*bounce);
                }
            }
            ui.Ball(x,y,r*2.43f,spin,compress);
        }

        OrbitVolley volley;
        Vector2 forehead=new Vector2(195,345);
        float volleyLift;
        string CatchMoon(){
            float x=195,y=600;
            if(!Busy){
                if(p.Down&&p.Distance(x,y)<76)drag=ToyDrag;
                if(Handling){
                    x=Clamp(p.X,45,345);y=Clamp(p.Y,470,639);
                    if(p.Up){
                        float height=InverseLerp(10,154,firstY-p.Y);
                        lofty=firstY-p.Y>60;
                        if(lofty)lofts++;
                        way=Abs(x-195)>25?Sign(x-195):playStep%2==0?1:-1;
                        volley.Throw(x,y,way,height,forehead,d.Reduced);
                        Sound("creature_whoosh",.30f+.11f*height);
                        Reply(volley.End);
                    }
                }
            }
            ui.Glow(195,646,71,Alpha(Mint,.21f));
            if(span>0){
                float elapsed=span-response;
                px+=volley.Approach(elapsed);
                volleyLift=volley.Height(elapsed);
                py-=volleyLift;
            }else{
                volleyLift=0;
                ui.Box(x-30,639,60,6,3,Alpha(Navy,.52f));
                Moon(x,y,37);
            }
            return span>0?"Catch and return!":"Tap to toss or flick up for height";
        }

        // Called after drawing the skin, at the actual projected brow rather
        // than a hardcoded height for every species and camera angle.
        void VolleyContact(Vector2 top){
            forehead=top;
            if(span<=0)return;
            float elapsed=span-response;
            bool landed=volley.Bounced;
            volley.Advance(elapsed,top);
            if(volley.Returned&&volley.End!=span){
                span=volley.End;response=Max(0,span-elapsed);
            }
            if(volley.Returned&&!answered){
                answered=true;
                Sound("creature_pop",.42f);
                Sound("glass_tok",.22f);
            }
            if(volley.Bounced&&!landed)Sound("creature_land",.32f);
            Vector2 ball=volley.Position;
            float air=InverseLerp(600,225,ball.y);
            float r=volley.BallRadius(elapsed);
            ui.Box(ball.x-29+11*air,639,58-22*air,5,2.5f,Alpha(Navy,.52f-.39f*air));
            if(answered&&!d.Reduced){
                float u=InverseLerp(0,.18f,elapsed-volley.Hit);
                if(u<1)for(int i=0;i<5;i++){
                    float a=PI*(.12f+.19f*i);
                    float x=Cos(a),y=Sin(a);
                    ui.Line(top.x+x*30,top.y-y*30,top.x+x*(33+19*u),top.y-y*(33+19*u),3*(1-u),Alpha(Gold,1-u));
                }
            }
            Moon(ball.x,ball.y,r);
        }

        string BeatDrum(){
            int hand=p.X<195?0:1;
            if(!Busy && p.Down && p.In(31,510,328,145)){
                phrase[playStep++]=hand;
                Sound(hand==0?"drum_lo":"drum_hi");
                squish=1;
                if(playStep==2)Reply(1.37f);
            }
            if(span>0){
                turn=Motion*Sin(PI*2*Phase)*11;
                if(!answered && Phase>.45f){
                    answered=true;Sound(phrase[1]==0?"drum_hi":"drum_lo");
                    playStep=3;squish=1;
                }
                // The answering note comes off the drum COghe actually struck.
                bool right=phrase[1]==0;
                MusicNote(right?274:116,547,(Phase-.45f)*2,right?Gold:Peach);
            }
            for(int i=0;i<2;i++){
                float x=i==0?116:274,y=563;
                int striking=answered?1-phrase[1]:playStep>0?phrase[playStep-1]:-1;
                if(i==striking)y+=squish*9;
                Color c=i==0?Peach:Gold;
                ui.Glow(x,595,86,Alpha(c,.38f));
                ui.Box(x-51,640,102,10,5,Alpha(InkUI,.53f));
                ui.Badge("drums",x,y+13,137);
                if(i==striking)ui.Glow(x,y+18,68,Alpha(White,squish*.55f));
            }
            return span>0?"Listen to my beat!":playStep==1?"One more beat":"Tap two beats on the drums";
        }

        void HornNote(int key){
            if((toyMask&(1<<key))!=0)return;
            toyMask|=1<<key;
            phrase[playStep++]=key;
            Sound(HornKeys[key],.52f);squish=1;
            if(playStep==3)Reply(2.2f);
        }
        string ReefHorn(){
            if(!Busy && p.Down&&p.In(47,521,295,129))drag=ToyDrag;
            if(Handling){
                int key=Clamp((int)((p.X-47)/98),0,2);
                if(playStep>0&&Abs(key-phrase[playStep-1])==2)HornNote(1);
                HornNote(key);
            }
            ui.Gradient(29,582,318,38,19,Gold,C(0xba6d3a));
            for(int i=0;i<3;i++){
                bool touched=(toyMask&(1<<i))!=0;
                float x=97+98*i,y=touched?552:535;
                var c=touched?Mint:Gold;
                ui.Box(x-12,y,24,632-y,10,c);
                ui.Enamel(x-37,y,74,42,18,touched?AquaUI:HoneyUI);
                ui.Icon("note",x,y+21,25,InkUI);
            }
            if(span>0){
                float song=Phase*3;
                int note=Min(2,(int)song),key=phrase[note];
                if(echoIndex<note){Sound(Chimes[2*key],.58f);echoIndex=note;}
                turn=Motion*Sin(song*PI)*9;
                stretch+=Motion*.12f*Sin(PI*(song-note));
                MusicNote(120+key*75,316,song-note,Gold);
            }
            return span>0?"I'll hum it back":"Slide across all three keys";
        }

        string BlowBubbles(){
            if(!Busy && p.Down && p.In(90,516,210,142)){
                drag=ToyDrag;keyTurn=0;Sound("balloon_puff");
            }
            if(Handling){
                keyTurn=Min(1,keyTurn+dt*.65f);
                if(p.Up){
                    if(keyTurn>=.51f){Reply(2.35f);Sound("creature_whoosh");}
                    else {keyTurn=0;Sound("balloon_pop");}
                }
            }
            float f=Phase;
            float x=195+Motion*Sin(2*PI*f)*67;
            float y=564-210*Sin(PI*f);
            float r=21+keyTurn*38;
            if(span>0){
                px-=Motion*29*Sin(2*PI*f);
                stretch+=Motion*.19f*Sin(PI*2*f);
                if(!answered && f>.46f){Sound("creature_swing");answered=true;}
                r*=1+Motion*f*f*2.1f;
                if(f>.93f)r*=Clamp01((1-f)/.07f);
                if(!d.Reduced&&f>.86f){
                    float u=InverseLerp(.86f,1,f);
                    float burst=Sin(PI*u);
                    for(int i=0;i<5;i++){
                        float a=PI*(1.12f+i*.19f);
                        float xDrop=x+Cos(a)*(70+113*u);
                        float yDrop=y+Sin(a)*(70+101*u);
                        ui.Icon("bubble",xDrop,yDrop,19*burst,Alpha(Mint,burst));
                    }
                }
            }
            ui.Line(195,605,195,655,12,Gold);
            ui.Arc(195,574,45,8,0,PI*2,Mint);
            ui.Arc(195,574,53,4,-PI/2,2*PI*keyTurn-PI/2,Gold);
            if(playWait==0 && r>1){
                ui.Orb(x,y,r,Alpha(Mint,.045f),Alpha(Mint,.45f));
                ui.Arc(x,y,r,2,0,2*PI,Mint);
                ui.Arc(x,y,r*.84f,4,3.58f,4.4f,White);
                ui.Arc(x,y,r*.88f,3,.58f,1.86f,Lilac);
                ui.Dot(x-r*.22f,y-r*.71f,r*.084f,White);
            }
            return span>0?"Look how big it is!":keyTurn>=.51f?"Release to float":"Hold the hoop to blow a bubble";
        }

        string TwirlTop(){
            if(!Busy && playStep==0){
                if(p.Down&&p.In(73,502,249,165))drag=ToyDrag;
                if(Handling){
                    twist+=p.DX*.013f;
                    if(Abs(p.X-firstX)>67){
                        way=Sign(p.X-firstX);playStep=1;drag=-1;
                        Sound("top_whirr",.46f);
                    }
                }
            }else if(!Busy && p.Down && p.In(36,238,318,274)){
                Reply(2.11f);Sound("top_clack");Sound("creature_curious_2");
            }
            if(playStep>0)twist+=way*dt*(d.Reduced?2:15);
            if(span>0){
                petTurn=Motion*way*360*SmoothStep(0,1,Phase);
                stretch+=Motion*.19f*Sin(PI*2*Phase);
            }
            float x=195+Motion*Sin(twist*.24f)*17;
            ui.Glow(x,598,82,Alpha(Lilac,.32f));
            ui.Box(x-30,636,60,7,3,Alpha(InkUI,.53f));
            for(int i=0;i<4;i++){
                float a=twist+i*PI/2;
                if(Sin(a)<0)ui.Dot(x+65*Cos(a),589+14*Sin(a),4,Mint);
            }
            ui.Badge("top",x,581,137);
            for(int i=0;i<4;i++){
                float a=twist+i*PI/2;
                if(Sin(a)>=0)ui.Dot(x+65*Cos(a),589+14*Sin(a),4,Mint);
            }
            return span>0?"Round and round!":playStep==0?"Swipe the top sideways":"Tap COghe to spin together";
        }

        string WindBox(){
            if(!Busy && playStep==0){
                if(p.Down&&p.In(73,512,240,147))drag=ToyDrag;
                if(Handling){
                    keyTurn=Min(1,keyTurn+Sqrt(p.DX*p.DX+p.DY*p.DY)/208);
                    int clicks=Min(7,(int)(keyTurn*8));
                    if(clicks>echoIndex){Sound("glass_tok",.28f);echoIndex=clicks;}
                    if(keyTurn>=1){playStep=1;drag=-1;echoIndex=-1;Sound("mbox_0");}
                }
            }else if(!Busy){
                if(p.Down && p.In(58,222,274,278))drag=ToyDrag;
                if(Handling && travel>64)Reply(3.65f);
                ui.Glow(195,405,117,Alpha(Lilac,.15f*(1+Cos(time*7))));
            }
            ui.Enamel(79,520,232,132,24,GrapeUI);
            ui.Badge("musicbox",136,580,101);
            ui.Dot(247,586,50,Navy);
            ui.Arc(247,586,49,4,-PI/2,2*PI*keyTurn-PI/2,Mint);
            float a=keyTurn*2*PI-Phase*PI*4;
            float x=247+38*Cos(a),y=586+38*Sin(a);
            ui.Line(247,586,x,y,8,Lilac);ui.Dot(x,y,11,Gold);ui.Dot(247,586,8,White);
            if(span>0){
                float beat=8*Phase;
                int i=Min(7,(int)beat);
                if(echoIndex<i){Sound(Chimes[i]);echoIndex=i;}
                turn=Motion*8*Sin(beat*PI);
                MusicNote(i%2==0?270:126,323,beat-i,Lilac);
            }
            return span>0?"A song for you":playStep==0?"Rub the dial to wind the music":"Stroke COghe to the beat";
        }

        string DanceLight(){
            float target=playStep==0?70:playStep==1?320:195;
            if(!Busy && p.Down && p.In(18,503,354,160))drag=ToyDrag;
            if(Handling){
                originX=Clamp(p.X,52,338);
                if(Abs(originX-target)<42){
                    Sound(Chimes[playStep*2]);squish=1;
                    if(++playStep==3)Reply(2.42f);
                }
            }
            float x=span==0?originX:195+Motion*125*Sin(4*PI*Phase);
            turn=Motion*(195-x)*.19f;
            stretch+=Motion*.12f*Cos((x-195)*.023f);
            px+=Motion*(195-x)*.35f;
            float apex=195+(195-x)*.73f;
            ui.Tri(new Vector2(x,589),new Vector2(apex-83,235),new Vector2(apex+83,235),Alpha(Gold,.085f));
            ui.Glow(apex,285,112,Alpha(Gold,.26f));
            ui.Icon("spark",apex,255,38,Gold);
            ui.Line(52,588,338,588,6,Navy);
            if(!Busy){
                ui.Arc(target,588,41,2.5f,0,PI*2,Mint);
                ui.Icon("star",target,588,27,Mint);
            }
            ui.Glow(x,588,80,Alpha(Gold,.41f));
            ui.Badge("lantern",x,588,91);
            return span>0?"Follow my shadow":"Move the lantern to each star";
        }

        string MirrorInk(){
            if(!Busy && p.Down && p.In(30,510,330,152)){
                drag=ToyDrag;strokeN=0;way=p.X<195?-1:1;
            }
            if(Handling){
                var point=new Vector2(195+way*Clamp(Abs(p.X-195),0,154),Clamp(p.Y,522,647));
                if(strokeN==0 || (point-doodle[strokeN-1]).sqrMagnitude>=25){
                    if(strokeN<doodle.Length)doodle[strokeN++]=point;
                    else doodle[strokeN-1]=point;
                }
                if(p.Up && strokeN>1 && travel>=58){Reply(1.92f);Sound("creature_ack_1");}
            }
            ui.Station(21,505,348,159);
            ui.Box(28,512,334,145,18,Navy);
            for(int j=0;j<10;j++)ui.Dot(195,522+14*j,1.5f,Dim);
            int mirror=span>0?FloorToInt(strokeN*Phase):playWait>0?strokeN:0;
            for(int i=1;i<strokeN;i++){
                var a=doodle[i-1];var b=doodle[i];
                ui.Line(a.x,a.y,b.x,b.y,5,Mint);
                ui.Dot(b.x,b.y,2.6f,Mint);
                if(i<=mirror)ui.Line(390-a.x,a.y,390-b.x,b.y,5,Lilac);
            }
            if(mirror>0){
                var point=doodle[Min(strokeN-1,mirror)];
                float x=390-point.x;
                ui.Glow(x,point.y,23,Lilac);
                ui.Icon("spark",x,point.y,20,White);
                if(playWait==0){
                    turn=Motion*(195-x)*.13f;
                    px+=Motion*(x-195)*.34f;
                    stretch-=Motion*.16f*Sin(PI*Phase);
                }
            }
            return span>0?"My turn to draw":"Draw one line on either side";
        }

        string Concert(){
            for(int i=0;i<3;i++){
                float x=85+110*i;
                bool picked=(toyMask&(1<<i))!=0;
                ui.Station(x-48,539,96,106,17,picked);
                ui.Badge(i==0?"drums":i==1?"horn":"band",x,591,78);
                if(!Busy && !picked && Hit(x-48,539,96,106)){
                    toyMask|=1<<i;
                    phrase[playStep++]=i;
                    Sound(ToySounds[i]);squish=1;
                    if(playStep==3)Reply(3.54f);
                }
            }
            int cursor=-1;
            if(span>0){
                float beat=Phase*6;
                int n=Min(5,(int)beat);
                cursor=n%3;
                int note=phrase[cursor];
                if(echoIndex<n){Sound(ToySounds[note]);echoIndex=n;}
                turn=Motion*12*Sin(PI*beat);
                stretch+=Motion*.18f*Sin(PI*(beat-n));
                MusicNote(120+75*note,329,beat-n,Gold);
            }
            for(int i=0;i<3;i++){
                float x=137+i*58;
                ui.Dot(x,496,21,cursor==i?Gold:Navy);
                if(i<playStep)ui.Icon(ToyPips[phrase[i]],x,496,23,cursor==i?Navy:Gold);
                else ui.Dot(x,496,4,Rim);
            }
            return span>0?"Two times together!":"Pick all three sounds in order";
        }
    }
}
