using UnityEngine;
using static AlienPet.Abyss.PetUI;
using static UnityEngine.Mathf;

namespace AlienPet.Abyss
{
    public sealed partial class LifeGame
    {
        static readonly string[] ToyNames={"Orbit ball","Drums","Air horn","Bubbles","Spinning top","Music box","Lantern","Twin ink","Little band"};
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
        readonly int[] phrase=new int[3];
        readonly Vector2[] doodle=new Vector2[56];
        float playWait,response,span,squish,twist,keyTurn,originX,originY,way;
        bool lofty,answered;
        const int ToyDrag=87;
        Color Tint=>ToyInk[toy];
        float Phase=>span>0?Clamp01(1-response/span):0;
        float Motion=>d.Reduced?0:1;
        bool Busy=>span>0 || playWait>0;
        bool Handling=>drag==ToyDrag;

        // Switching toys, leaving the room or losing focus retires every
        // in-flight reply. Only a completed exchange can award Joy.
        void ClearToys(){
            if(Handling)drag=-1;
            playStep=echoIndex=toyMask=strokeN=lofts=0;
            playWait=response=span=squish=twist=keyTurn=0;
            originX=195;originY=600;way=1;lofty=answered=false;
        }

        void Shop(){
            room=5;
            visible=false;
            ui.Shade(.62f);
            if(Top("Toy chest",Page.Toys))return;
            Wallet();
            Caption("Play together to lift COghe’s mood",144);
            for(int i=0;i<9;i++){
                float x=16+i%3*122,y=182+i/3*167;
                var c=ToyInk[i];
                int level=PetLifeModel.ToyLevel[i],price=PetLifeModel.ToyCost[i];
                bool own=d.Toys[i]!=0,ready=own || d.Level>=level,buy=ready && !own;
                bool picked=own && i==toy;
                ui.Plate(x,y,114,156,21,picked?c:Rim,picked?C(0x133447):Panel);
                float cx=x+57;
                ui.Glow(cx,y+48,54,Alpha(c,own||buy?.34f:.11f));
                ui.Dot(cx,y+49,31,Alpha(c,.16f));
                ui.Arc(cx,y+49,31,1.6f,.42f,4.38f,Alpha(c,.68f));
                if(i==0)Moon(cx,y+49,24);
                else if(i==8){
                    ui.Icon("note",cx-8,y+45,31,c);
                    ui.Icon("note",cx+10,y+52,25,Gold);
                }else ui.Icon(ToyIcons[i],cx,y+49,37,ready?c:Dim);
                if(i==d.Favorite)ui.Icon("heart",x+94,y+19,16,Peach);
                ui.Text(ToyNames[i],cx,y+96,14,White,true);
                ui.Box(x+10,y+115,94,30,14,own?Alpha(c,.20f):Navy);
                if(own)ui.Text(picked?"Playing":"Play",cx,y+130,13,c,true);
                else {
                    ui.Icon(buy?"drop":"lock",x+30,y+130,15,buy?Mint:Dim);
                    ui.Text(buy?price.ToString():"Lv "+level,x+65,y+130,13,buy?Mint:Dim,true);
                }
                if(!Hit(x,y,114,156))continue;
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
            room=5; py=473;factor=.82f;
            if(Top(ToyNames[toy]))return;
            ui.Icon("heart",96,94,20,Peach);
            Meter(114,90,178,(float)d.Need[3]*.01f,Peach,9);
            if(!d.Guided){
                if(Button("Toy chest",shortcut?22:57,739,shortcut?137:276,58,shortcut?default:Mint)){Go(Page.Shop);return;}
                if(Round("pet",351,48)){Go(Page.Home);return;}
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
            Card(21,163,348,48,22);
            Caption(playWait>0?"Again?":cue,187,playWait>0?Gold:White);
            int count=toy==3||toy==7?1:toy==4||toy==5?2:3;
            if(span>0){
                float f=Phase;
                Meter(116,696,158,f,Tint);
                if(response<=0){
                    span=0;
                    if(toy==0){playStep++;if(playStep>=3)ShareJoy();}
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

        void Reply(float seconds){
            drag=-1;response=span=seconds;echoIndex=-1;answered=false;
        }
        void ShareJoy(){
            // Freeze repeat touches until both voices have finished.
            playWait=1.64f;
            double before=d.Need[3];
            if(!m.Play(toy,lofts>=2,way<0))return;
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
            ui.Orb(x,y,r,C(0xabf8ff),C(0x27729c));
            ui.Arc(x,y,r*.83f,r*.12f,.1f,3.86f,Mint);
            ui.Icon("star",x+.12f*r,y+.04f*r,r,C(0xfff1a2));
            ui.Dot(x-r*.42f,y-r*.49f,r*.14f,White);
        }

        string CatchMoon(){
            float x=195,y=600,r=37;
            if(!Busy && span==0){
                if(p.Down&&p.Distance(x,y)<76)drag=ToyDrag;
                if(Handling){
                    x=Clamp(p.X,45,345);y=Clamp(p.Y,470,639);
                    if(p.Up){
                        lofty=firstY-p.Y>60;
                        if(lofty)lofts++;
                        way=Abs(x-195)>25?Sign(x-195):playStep%2==0?1:-1;
                        originX=x;originY=y;
                        Sound(lofty?"creature_whoosh":"glass_tok",.32f);
                        Reply(1.87f);
                    }
                }
            }
            if(span>0){
                float f=Phase,hit=Sin(f*PI),landing=SmoothStep(0,1,f*2);
                float vx=195+way*87;
                x=f<.5f?Lerp(originX,vx,landing):Lerp(vx,195,SmoothStep(0,1,f*2-1));
                y=(f<.5f?Lerp(originY,438,landing):Lerp(438,600,SmoothStep(0,1,f*2-1)))-
                    (lofty?136:10)*hit-23*Abs(Sin(f*2*PI));
                r*=1-.32f*hit;
                px+=way*42*hit;py-=Motion*hit*(lofty?60:6);
                turn=-Motion*way*hit*(lofty?15:9);
                stretch+=Motion*(lofty?.23f:-.21f)*hit;
                if(f>=.5f&&!answered){
                    answered=true;
                    Sound(lofty?"creature_pop":"creature_land");
                    Sound("glass_tok",.35f);
                }
            }
            ui.Glow(195,646,71,Alpha(Mint,.21f));
            ui.Box(x-30,639,60,6,3,Alpha(Navy,.52f));
            Moon(x,y,r);
            return span>0?"Catch and return!":"Tap to roll or flick up to toss";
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
                ui.Gradient(x-67,y,134,82,21,c,C(0x6e4056));
                for(int j=-2;j<=2;j++)ui.Line(x+j*21-7,y+31,x+j*21+5,y+74,4,Alpha(White,.54f));
                ui.Box(x-71,y-5,142,55,27,Navy);
                ui.Gradient(x-68,y-4,136,48,24,White,c);
                ui.Icon("spark",x,y+21,25,C(0xaa5e54));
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
                ui.Plate(x-37,y,74,42,18,c,touched?c:Panel);
                ui.Icon("note",x,y+21,25,touched?Navy:c);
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
            ui.Tri(new Vector2(x-57,578),new Vector2(x+57,578),new Vector2(x,648),Lilac);
            ui.Box(x-62,555,124,47,22,Navy);
            ui.Gradient(x-58,558,116,39,19,Lilac,C(0x804c9b));
            ui.Box(x-8,518,16,58,8,Gold);
            for(int i=0;i<4;i++){
                float a=twist+i*PI/2;
                ui.Dot(x+41*Cos(a),578+11*Sin(a),5,Mint);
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
            ui.Plate(99,520,194,132,19,Lilac,Panel);
            ui.Dot(195,586,50,Navy);
            ui.Arc(195,586,49,4,-PI/2,2*PI*keyTurn-PI/2,Mint);
            float a=keyTurn*2*PI-Phase*PI*4;
            float x=195+38*Cos(a),y=586+38*Sin(a);
            ui.Line(195,586,x,y,8,Lilac);ui.Dot(x,y,11,Gold);ui.Dot(195,586,8,White);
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
            ui.Box(x-13,606,26,42,10,Gold);
            ui.Orb(x,588,30,White,Gold);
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
            ui.Plate(21,505,348,159,23,Rim,Navy);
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
                var c=tones[(i+2)%4];
                ui.Plate(x-48,539,96,106,22,c,picked?c:Panel);
                ui.Icon(ToyPips[i],x,591,41,picked?Navy:c);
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
            return span>0?"Two times together!":"Choose the order of the three sounds";
        }
    }
}
