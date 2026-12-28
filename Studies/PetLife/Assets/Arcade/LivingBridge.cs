using UnityEngine;
using static UnityEngine.Mathf;
using static AlienPet.Abyss.PetUI;

namespace AlienPet.Abyss
{
    // A single living strand. The bend points are magnetic clips. Gravity
    // must be able to roll the sweet downhill all the way back to COghe.
    internal sealed class LivingBridge : PetArcade
    {
        internal override float FootLift=>694-Y;
        const float Clearance=39; // 20 px spike + 18 px candy and 1 px air
        static readonly Vector2 Root=new Vector2(195,621);
        static readonly Vector2 Treat=new Vector2(195,183);
        readonly Vector2[] pegs=new Vector2[10], rotors=new Vector2[4];
        readonly int[] route=new int[10];
        int end,spikes,stars,relays,last,hover,carriage;
        readonly int tier;
        float remainder;
        bool held,mirror,clean;
        float time,travel,speed,spin,bite,warning,pulse,idle;
        Vector2 finger,shine;
        string message,guide;
        bool Rolling=>carriage>0;

        // Play Lab is the original five-board sampler. The training courses
        // teach stars, then detours, then bends before/after a star and forks.
        static readonly int[][] Courses={
            new[]{0,2,4,7,9},
            new[]{0,1},new[]{2,3,4},new[]{5,6,7,8},new[]{9,10,11,12,13}
        };
        readonly int[] course;
        int board;

        public LivingBridge(int seed,int tier=-1):base(seed){
            this.tier=tier;course=Courses[tier+1];
            Goal=course.Length;X=195;Y=694;Size=.52f;Load();
        }

        void Add(float x,float y,bool star=false){
            pegs[end]=new Vector2(mirror?390-x:x,y);
            if(star)stars|=1<<end;
            end++;
        }
        void Spike(float x,float y)=>rotors[spikes++]=new Vector2(mirror?390-x:x,y);
        void Load(){
            Cancel();clean=true;
            mirror=((Seed>>Progress)&1)!=0;
            end=spikes=stars=relays=last=carriage=0;
            bite=pulse=warning=spin=idle=0;
            Add(Root.x,Root.y);
            board=course[Progress];
            switch(board){
                case 0:
                    Add(116,494,true);Add(260,340,true);
                    break;
                case 1:
                    Add(275,520,true);Add(108,386,true);Add(252,260,true);
                    break;
                case 2:
                    Add(195,534,true);Add(76,421);Add(314,421);Add(195,304,true);
                    Spike(195,421);
                    break;
                case 3:
                    Add(265,517,true);Add(101,438,true);Add(82,313);Add(285,257,true);
                    Spike(190,350);
                    break;
                case 4:
                    Add(80,535,true);Add(308,455);Add(78,383);Add(293,290,true);
                    Spike(173,416);Spike(242,468);
                    break;
                case 5:
                    Add(70,535);Add(310,535);Add(127,434,true);Add(280,295,true);
                    Spike(163,521);Spike(280,454);
                    break;
                case 6:
                    Add(276,522,true);Add(98,430,true);Add(200,329,true);Add(83,231);
                    Add(308,231);
                    Spike(195,250);Spike(265,368);
                    break;
                case 7:
                    Add(72,534);Add(305,520);Add(295,410,true);Add(74,343);
                    Add(307,272);Add(121,235,true);
                    Spike(225,530);Spike(179,422);Spike(209,300);
                    break;
                case 8:
                    Add(240,550,true);Add(80,470);Add(298,420);Add(151,365,true);
                    Add(83,278);Add(292,232,true);
                    Spike(197,458);Spike(244,307);Spike(302,361);
                    break;
                case 9:
                    Add(74,544);Add(306,548);Add(195,467,true);Add(73,380);
                    Add(314,393);Add(196,296,true);Add(73,216);Add(318,214);
                    Spike(171,542);Spike(170,382);Spike(252,375);Spike(195,228);
                    break;
                case 10:
                    Add(81,546);Add(301,539);Add(251,461,true);Add(99,382);
                    Add(249,308,true);Add(86,239);Add(300,229,true);
                    Spike(220,560);Spike(244,386);Spike(201,272);
                    break;
                case 11:
                    Add(80,569);Add(302,531);Add(123,463,true);Add(308,384);
                    Add(75,309);Add(196,279,true);Add(74,233);
                    Spike(170,536);Spike(172,393);Spike(271,308);Spike(191,230);
                    break;
                case 12:
                    Add(132,551,true);Add(308,476);Add(118,404,true);Add(309,328);
                    Add(110,267,true);Add(79,209);
                    Spike(118,477);Spike(121,338);Spike(155,236);
                    break;
                case 13:
                    Add(304,566);Add(83,548);Add(195,499,true);Add(91,435);
                    Add(259,376,true);Add(70,325);Add(186,279,true);Add(309,228);
                    Spike(179,554);Spike(245,433);Spike(243,314);Spike(189,231);
                    break;
            }
            // Only put a switch on forks with a verified downhill route.
            // First teach a single switch, then use two successive locks.
            if(tier>=2){
                int Pick(int a,int b,int bit=1)=>((Seed>>(Progress+bit))&1)==0?a:b;
                int first=board switch{
                    6=>Pick(4,5),8=>Pick(2,3),10=>1,12=>2,_=>Pick(1,2)
                };
                relays=1<<first;
                if(tier==3){
                    int second=board switch{9=>Pick(7,8,2),10=>4,11=>4,12=>4,_=>6};
                    relays|=1<<second;
                }
            }
            pegs[end]=Treat;
            Hint=guide=NextTarget();
        }

        string Prompt(){
            if(Rolling)return "Here comes the candy!";
            if(bite>0)return clean?"Perfect path!  +25":"Sweet!";
            if(warning>0)return message;
            return guide;
        }
        // The path to the candy only changes on attach or undo.
        string NextTarget(){
            int relay=NextRelay();
            if(relay!=0 && At(last).y>pegs[relay].y){
                bool starFirst=false;
                for(int i=1;i<end;i++)
                    if(IsStar(i)&&pegs[i].y<At(last).y&&pegs[i].y>pegs[relay].y)starFirst=true;
                if(!starFirst)return "Link the bolt to open the lock";
            }
            if(last>0){
                int left=stars|relays;
                for(int k=1;k<=last;k++)left&=~(1<<route[k]);
                if(left==0)return Blocked(At(last),Treat)>=0?"One last bend to the candy!":"Reach up to the candy";
            }
            if(spikes==0)return last==0?"Drag COghe up to the stars":"Stretch to the next star";
            return "Use rings to dodge spikes";
        }
        bool Relay(int id)=>(relays&(1<<id))!=0;
        int NextRelay(){
            if(relays!=0)for(int k=1;k<end;k++)if(Relay(k)&&Used(k)<0)return k;
            return 0;
        }
        // The next star above a relay (or the dispenser itself) carries
        // its lock. Undo naturally re-locks it by removing the relay.
        int LockedBy(int id){
            for(int k=id-1;k>0 && !IsStar(k);k--)
                if(Relay(k)&&Used(k)<0)return k;
            return 0;
        }
        bool IsStar(int id)=>(stars&(1<<id))!=0;
        Vector2 At(int index)=>pegs[route[index]];
        int Used(int id){
            for(int i=0;i<=last;i++)if(route[i]==id)return i;
            return -1;
        }
        static float Distance(Vector2 a,Vector2 b,Vector2 center){
            var v=b-a;
            float u=Clamp01(Vector2.Dot(center-a,v)/Max(1,v.sqrMagnitude));
            return (a+v*u-center).magnitude;
        }
        int Blocked(Vector2 a,Vector2 b){
            var prev=a;
            for(int j=1;j<=10;j++){
                var next=Curve(a,b,j*.1f);
                for(int i=0;i<spikes;i++)if(Distance(prev,next,rotors[i])<Clearance)return i;
                prev=next;
            }
            return -1;
        }
        void Warn(Vector2 point,string text){
            clean=false;shine=point;message=text;warning=1.15f;pulse=0;
            Cue("miss");
        }
        void Rewind(int index){
            last=index;warning=0;shine=At(last);pulse=.32f;idle=0;
            guide=NextTarget();
            Cue("click");
        }
        void TryPin(int id){
            int index=Used(id);
            if(index==last)return;
            if(index>=0){Rewind(index);return;}
            Vector2 a=At(last), b=pegs[id];
            int relay=NextRelay();
            if(relay!=0 && id!=relay && b.y<pegs[relay].y+22){
                Warn(pegs[relay],"Touch the bolt before going higher");return;
            }
            if(a.y-b.y<22){
                Warn(b,"Go up, or undo a bend");return;
            }
            for(int k=1;k<end;k++){
                if(IsStar(k)&&k!=id&&pegs[k].y<a.y&&pegs[k].y>=b.y){
                    Warn(pegs[k],"Catch this star first");return;
                }
            }
            int hit=Blocked(a,b);
            if(hit>=0){Warn(rotors[hit],"Bend around the spikes");return;}
            if(!StartMove()){Cancel();return;}
            route[++last]=id;shine=b;pulse=.38f;warning=idle=0;
            if(id==end){
                carriage=last;speed=0;travel=remainder=0;held=false;
                Cue("release");
            }else{
                guide=NextTarget();
                Cue(Relay(id)?"relay":IsStar(id)?"star":"link");
            }
        }
        int Near(Vector2 point){
            for(int i=0;i<=end;i++)if((pegs[i]-point).sqrMagnitude<32*32)return i;
            return -1;
        }
        void Pull(PetTouch p){
            Vector2 point=new Vector2(p.X,p.Y);
            if(p.Down && p.In(0,135,390,590)){
                if(last>0 && p.In(295,630,80,72)){Rewind(last-1);return;}
                int id=Near(point);
                if(id<0 && p.Distance(X,Y-37)>54 && (point-At(last)).sqrMagnitude>48*48)return;
                held=true;hover=-1;idle=0;
                if(id<0||id==route[last])Cue("grab");
            }
            if(!held)return;
            if(p.Held||p.Up||p.Down){
                finger=new Vector2(Clamp(point.x,18,372),Clamp(point.y,155,693));
                int id=Near(point);
                if(id>=0 && id!=hover)TryPin(id);
                hover=id;
            }
            if(p.Up)Cancel();
        }
        public override void Cancel(){held=false;hover=-1;}

        // The weight of the candy flexes the line. Render both with the
        // same curve. Every link is downhill even with maximum deflection.
        static Vector2 Curve(Vector2 a,Vector2 b,float u){
            var p=Vector2.Lerp(a,b,u);
            p.y+=4*Sin(PI*u);
            return p;
        }
        Vector2 Candy=>Rolling?Curve(At(carriage),At(carriage-1),travel):Treat;
        // Project gravity onto the tangent of the same sagging strand
        // that is used for drawing and spike clearance. A sharp bend loses
        // more speed than a straight join. Carry unused time across a pin.
        Vector2 Tangent(int link,float u){
            var delta=At(link-1)-At(link);
            delta.y+=4*PI*Cos(PI*u);
            return delta;
        }
        void Roll(float dt){
            const float tick=1f/120;
            remainder+=dt;
            while(remainder>=tick && Rolling){
                remainder-=tick;
                var tangent=Tangent(carriage,travel);
                float length=tangent.magnitude;
                float along=tangent.y/length;
                float next=Min(610,speed+tick*(670*along-.28f*speed));
                float step=.5f*(speed+next)*tick;
                float advance=Min(step,(1-travel)*length);
                travel+=advance/length;
                speed=next;
                spin+=advance/18*Sign(tangent.x);
                if(step<=advance)continue;
                shine=At(--carriage);pulse=.32f;
                if(!Rolling){
                    Score+=75+Progress*25+(clean?25:0);
                    EarnAt(shine,Lilac,clean);
                    bite=.84f;Cue("cheer");
                }else{
                    var outgoing=Tangent(carriage,0);
                    float angle=Vector2.Dot(tangent.normalized,outgoing.normalized);
                    speed*=Lerp(.55f,.98f,.5f+.5f*angle);
                    travel=(step-advance)/outgoing.magnitude;
                    Cue(Relay(route[carriage])?"relay":"link");
                }
            }
        }
        public override void Step(float dt,PetTouch p){
            if(Won)return;
            time+=dt;idle+=dt;
            warning=Max(0,warning-dt);pulse=Max(0,pulse-dt);
            if(bite>0){
                bite=Max(0,bite-dt);
                if(bite==0){
                    if(++Progress==Goal){Won=true;Stretch=1;Y=694;Hint=Goal==5?"All five treats!":"All treats collected!";return;}
                    Load();
                }
            }else if(Rolling)Roll(dt);
            else Pull(p);
            Hint=Prompt();
            Vector2 aim=Rolling?Candy:held?finger:At(last);
            Look=Clamp((aim.x-X)/116,-1,1);
            LookUp=bite>0?0:.86f;
            Tilt=Reduced?0:Look*10;
            float chew=bite>0?Sin(bite*PI/.84f):0;
            Y=694-(Reduced?0:18*chew);
            Stretch=Reduced?1:bite>0?1+.22f*Sin(23*bite)*chew:held?1.13f:1+.03f*Sin(time*4);
        }

        static readonly Color Rose=C(0xff758a),Ink=C(0x091431),Jelly=C(0x524580);
        void Strand(PetUI u,Vector2 a,Vector2 b,int index,bool invalid=false){
            var from=a;
            Color glow=invalid?Rose:Lilac;
            for(int i=1;i<=10;i++){
                var to=Curve(a,b,i*.1f);
                float wave=Rolling && index==carriage?Max(0,1-Abs(i*.1f-travel)*4):0;
                float w=13+6*wave;
                u.Line(from.x,from.y,to.x,to.y,w+3,glow);
                u.Line(from.x,from.y,to.x,to.y,w,Ink);
                u.Line(from.x,from.y-2,to.x,to.y-2,w*.52f,Jelly);
                u.Line(from.x,from.y-4,to.x,to.y-4,1.8f,Alpha(White,.57f));
                from=to;
            }
            float t=Reduced?.5f:Repeat(time*.84f,1);
            var pos=Curve(a,b,t);
            u.Dot(pos.x,pos.y,2.3f,glow);
        }
        void Pin(PetUI u,int id){
            var p=pegs[id];float x=p.x,y=p.y;
            bool set=Used(id)>=0,star=IsStar(id);
            bool relay=Relay(id);
            var tint=set?Mint:relay?Turquoise:star?Gold:Lilac;
            float radius=star?22:relay?20:17;
            u.Glow(x,y,radius*2,Alpha(tint,set?.42f:.23f));
            u.Dot(x,y+3,radius+2,Alpha(Ink,.62f));
            u.Orb(x,y,radius+1,C(0x546378),tint);
            u.Dot(x,y,radius-2,Ink);
            u.Arc(x,y,radius-5,1,0,2*PI,Alpha(tint,.45f));
            if(star||set||relay)u.Icon(set?"check":relay?"bolt":"star",x,y,star?28:22,tint);
            else u.Dot(x,y,5,tint);
            if(star&&LockedBy(id)>0)Lock(u,x+16,y+13);
            if((id==route[last]||relay&&id==NextRelay())&&!Rolling)
                u.Arc(x,y,radius+7,2,0,2*PI,Alpha(Mint,Reduced?.7f:.62f+.35f*Sin(time*6)));
        }
        static readonly Color Turquoise=C(0x60edff);
        static void Lock(PetUI u,float x,float y){
            u.Dot(x,y,12,Ink);u.Icon("lock",x,y,17,Turquoise);
        }
        void Rotor(PetUI u,Vector2 p){
            float x=p.x,y=p.y;
            u.Glow(x,y,39,Alpha(Rose,.35f));
            for(int i=0;i<9;i++){
                float a=i*PI*2/9+(Reduced?0:time*.45f);
                u.Tri(p+new Vector2(Cos(a-.36f),Sin(a-.36f))*17,
                    p+new Vector2(Cos(a+.36f),Sin(a+.36f))*17,
                    p+new Vector2(Cos(a),Sin(a))*20,Rose);
            }
            u.Orb(x,y,17,C(0x691f49),Rose);
            u.Dot(x,y,14,C(0x471e37));u.Icon("close",x,y,17,Rose);
        }
        void Sweet(PetUI u,Vector2 p){
            float x=p.x,y=p.y;
            u.Glow(x,y,43,Alpha(Rose,.52f));
            u.Dot(x,y+2,18,Ink);
            u.Dot(x,y,18,White);u.Orb(x,y,16,C(0xffaf91),C(0xe93968));
            for(int i=0;i<4;i++){
                float a=i*PI*.5f+spin;
                u.Arc(x+Cos(a)*7,y+Sin(a)*7,7,3.5f,a-2.75f,a+.45f,C(0xfff3da));
            }
            u.Dot(x-6,y-7,3,White);
        }
        void Guide(PetUI u){
            if(board!=0||held||last>=3||warning>0)return;
            Vector2 a=At(last),b=pegs[last+1];
            for(int i=3;i<14;i++){
                var p=Vector2.Lerp(a,b,i/16f);
                u.Dot(p.x,p.y,2,Alpha(White,.58f));
            }
            var q=Vector2.Lerp(a,b,Reduced?.5f:Lerp(.18f,.8f,Repeat(idle*.67f,1)));
            u.Dot(q.x,q.y,8,Alpha(Mint,.32f));u.Dot(q.x,q.y,4,White);
        }
        public override void Paint(PetUI u){
            u.Plate(132,693,126,13,6,Dim,Navy);
            u.Box(153,696,84,2,1,Mint);
            u.Plate(158,141,74,25,10,Dim,Navy);
            u.Box(167,155,56,9,4,Lilac);
            u.Dot(195,183,23,Alpha(Navy,.6f));
            if(bite<=0&&!Won){
                Guide(u);
                int top=Rolling?carriage:last;
                for(int i=1;i<=top;i++)
                    Strand(u,At(i),At(i-1),i);
                if(held && (At(last)-finger).sqrMagnitude>28*28){
                    bool danger=Blocked(At(last),finger)>=0;
                    Strand(u,finger,At(last),0,danger);
                    u.Dot(finger.x,finger.y,10,danger?Rose:Lilac);
                }
                for(int i=1;i<end;i++)Pin(u,i);
                for(int i=0;i<spikes;i++)Rotor(u,rotors[i]);
                if(last==0)u.Glow(Root.x,Root.y,17,Alpha(Lilac,.48f));
                else u.Orb(Root.x,Root.y,9,Lilac,Ink);
                Sweet(u,Candy);
                if(!Rolling&&LockedBy(end)>0)Lock(u,211,196);
                if(last>0&&!Rolling){
                    u.Plate(297,635,76,60,20,Alpha(Dim,.75f),Navy);
                    u.Icon("back",335,651,19,White);
                    u.Text("Undo",335,677,13,White,true);
                }
            }else{
                if(bite>.70f)Sweet(u,Vector2.Lerp(Root,new Vector2(X,Y-29),1-(bite-.70f)/.14f));
                u.Icon("heart",X,Y-105,29,Rose);
                for(int i=0;i<8;i++){
                    float a=PI*(i+.5f)/8,r=Reduced?82:126-79*bite;
                    u.Icon("spark",X+r*Cos(a),Y-29-r*Sin(a),13,Alpha(i%2==0?Mint:Gold,Min(1,3*bite)));
                }
            }
            if(warning>0||pulse>0){
                float t=warning>0?warning/1.15f:pulse/.38f;
                u.Arc(shine.x,shine.y,Reduced?28:36-11*t,2.5f,0,2*PI,Alpha(warning>0?Rose:Mint,t));
            }
        }

#if UNITY_STANDALONE
        // QA only. Follow a legal continuous gesture with ordinary touch
        // samples. The board validates the same arcs as the human player.
        static readonly int[][] TestPaths={
            new[]{1,2,3},new[]{1,2,3,4},
            new[]{1,2,4,5},new[]{1,2,3,4,5},new[]{1,3,4,5},
            new[]{1,3,4,5},new[]{1,2,3,4,6},new[]{2,3,4,6,7},new[]{1,2,4,5,6,7},
            new[]{1,3,4,6,7,9},new[]{1,3,4,5,7,8},new[]{1,3,4,5,6,7,8},
            new[]{1,2,3,4,5,6,7},new[]{1,3,4,5,6,7,8,9}
        };
        int TestPin(int step){
            int id=TestPaths[board][step];
            if(relays==0)return id;
            // Pick the powered fork from the same marked rings shown in play.
            if(id==1 && (board==5||board==9||board==11||board==13) && Relay(2))return 2;
            if(board==7&&id==2&&Relay(1))return 1;
            if(board==6&&id==4&&Relay(5))return 5;
            if(board==8&&id==2&&Relay(3))return 3;
            if(board==9&&id==7&&Relay(8))return 8;
            return id;
        }
        public override PetTouch Demo(float dt){
            if(Won||Rolling||bite>0)return default;
            for(int i=1;i<=last;i++)
                if(i>TestPaths[board].Length || route[i]!=TestPin(i-1))
                    return held?Finger(finger.x,finger.y,false,true):Finger(335,658,true);
            if(!held)return Finger(At(last).x,At(last).y,true);
            int target=TestPin(last);
            var dest=pegs[target];
            var pos=Vector2.MoveTowards(finger,dest,dt*303);
            return Finger(pos.x,pos.y,false,target==end&&(pos-dest).sqrMagnitude<32*32);
        }
#endif
    }
}
