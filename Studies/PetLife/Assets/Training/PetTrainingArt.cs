using UnityEngine;
using static UnityEngine.Mathf;

namespace AlienPet.Abyss
{
    internal sealed partial class PetExercise
    {
        void PaintCore(PetUI g,out string text,out string tip){
            if(kind==ActionKind.Carry){
                PaintLoad(g,out text,out tip);return;
            }
            text=TwoPads?RequiredSide<0?"Hold the left paw":"Hold the right paw":
                level==2?"Pick a paw to set the force":"Hold a paw to push";
            if(pressed)text=Aligned?"Release inside the mint band":RequiredSide<0?"Left paw next":"Right paw next";
            tip=consecutiveMisses>=2?"Let go as the dot crosses the diamond":
                level==2?"Each paw has its own sweet spot":"Push the wheel to the next stop";
            float x=CoreX, power=pressed?Power(elapsed):0;
            bool release=pressed && Aligned && Abs(power-PowerGoal)<=PowerWidth;
            Color signal=pressed&&!Aligned?Coral:release||Celebrate?Mint:Gold;

            Rail(g,23,450,344,Ice,25);
            for(int j=1;j<=Target;j++){
                float station=152+161f*j/Target;
                g.Dot(station,464,6,Silver);
                g.Dot(station,464,5,Ink);
                g.Dot(station,464,3,j<=Progress?Mint:Rim);
                if(j!=round+1 || Celebrate)continue;
                g.Line(station,402,station,450,2,Fade(Gold,.58f));
                Gem(g,station,395,6,Gold);
                if(showHelp){
                    float left=station-7+(Reduced?0:Sin(t*4)*2);
                    Chevron(g,left-9,364,1,5,Gold);
                    Chevron(g,left,364,1,5,Gold);
                }
            }
            // The working limb springs from under the shoulder. Running
            // it across the face would hide small hatchlings at full charge.
            float pressY=426+power*6;
            Cable(g,X+13,Y-5,x-47,Y-9,9,Mint);
            Cable(g,x-47,Y-9,x-37,pressY,9,Mint);
            g.Box(x-42,pressY-10,13,20,5,Ink);
            g.Box(x-40,pressY-8,9,16,4,signal);
            if(level==1 || level==2){
                // Two chambers indicate the active paw. On Counterweight
                // the beam tips to show which of the two loads was chosen.
                float lift=level==2?(pressed?side*10:6):0;
                Cable(g,x,382,x,328,9,Silver);
                Cable(g,x-33,328-lift,x+33,328+lift,8,Soft);
                Bearing(g,x,328,7,Soft);
                for(int j=-1;j<=1;j+=2){
                    float cx=x+j*33,cy=328+j*lift;
                    bool lit=level==1?RequiredSide==j:!pressed||side==j;
                    Color lamp=lit?signal:Silver;
                    if(level==2){
                        g.Line(cx,cy,cx,cy+14,3,Silver);
                        cy+=23;
                        g.Plate(cx-17,cy-14,34,28,7,lamp,Ink);
                    }else{
                        if(lit)Halo(g,cx,cy,21,lamp);
                        g.Dot(cx,cy,20,lamp);
                        g.Dot(cx,cy,18,Ocean);
                    }
                    g.Icon(j<0?"shield":"spark",cx,cy,19,lamp);
                }
            }else if(level>=3){
                float rise=(level==3 || level==6)?(round%2)*24:0;
                float y=341-rise;
                Cable(g,x,388,x,y,10,Soft);
                g.Plate(x-22,y-18,44,36,12,White,Ocean);
                g.Icon(RequiredSide<0?"shield":RequiredSide>0?"spark":"power",x,y,23,signal);
            }
            // Inset bearing, satin casing, six rotating studs and force arc.
            Halo(g,x,412,32,release?Mint:Coral);
            g.Dot(x,413,38,Ink);
            g.Orb(x,411,36,White,Silver);
            g.Arc(x,411,34,3,3.3f,5.5f,White);
            g.Dot(x,412,31,Ocean);
            for(int i=0;i<6;i++){
                float theta=i*(PI/3)+x*.026f;
                g.Dot(x+27*Cos(theta),412+27*Sin(theta),2,Soft);
            }
            g.Dot(x,412,23,Ink);
            g.Orb(x,412,20,Color.Lerp(Coral,Ink,.47f-.33f*power),Ink);
            g.Icon("power",x,412,25,release?White:Coral);
            g.Arc(x,412,22,2,0,PI*2,Coral);
            if(pressed)g.Arc(x,412,34,3.4f,-PI*.5f,PI*(2*power-.5f),signal);

            Dial(g,17,501,356,73);
            ScaleTrack(g,35,538,355);
            if(level==2 && !pressed && block<=0)
                Window(g,35+320*LeftPowerGoal,538,320*PowerWidth,12,false,true);
            Window(g,35+320*PowerGoal,538,320*PowerWidth,12,release);
            if(pressed || block>0){
                float u=35+320*Power(elapsed);
                g.Box(35,535,Max(1,u-35),6,3,signal);
                g.Dot(u,538,13,Ink);
                g.Dot(u,538,10,White);
                if(release)g.Icon("check",u,538,14,Ocean);
            }else if(showHelp&&!Reduced){
                float u=35+320*Min(PowerGoal,Repeat(t*.55f,1.36f));
                g.Dot(u,538,9,Fade(Gold,.84f));
            }
            Control(g,25,597,165,"Left paw","shield",RequiredSide<=0,pressed&&side<0);
            Control(g,200,597,165,"Right paw","spark",RequiredSide>=0,pressed&&side>0);
        }

        // One flexible arm per side. Small forms are on a slightly larger
        // display scale. Their wider shoulders still join at the same feet.
        void Hoist(PetUI g,float end,float top,int sideSign,Color indicator){
            float sx=X+sideSign*13,sy=Y-8;
            float u=sx,v=sy;
            const int count=14;
            for(int i=1;i<=count;i++){
                float f=i/(float)count;
                float m=Lerp(sx,end,f)+sideSign*Sin(PI*f*(1.68f-.68f*f))*28;
                float n=Lerp(sy,top,f);
                Cable(g,u,v,m,n,11-f*4,indicator);
                u=m;v=n;
            }
            Bearing(g,end,top,7,indicator);
        }

        void PaintLoad(PetUI g,out string text,out string tip){
            text=pressed?"Keep the load steady":"Drag to balance the crate";
            tip="Follow the diamond to lift the crate";
            float x=X,y=BeamY,slope=BeamAngle;
            bool steady=Abs(aim-BalanceX)<=BalanceWidth;
            Color signal=error>.15f?Coral:pressed&&steady?Mint:Gold;
            for(int sign=-1;sign<=1;sign+=2)Hoist(g,x+sign*71,y+sign*slope*38,sign,signal);
            // One tilted chassis. Its collar and status lamp share its tilt.
            float sy=slope*42;
            Vector2 at=new Vector2(x,y),along=new Vector2(78,sy),up=new Vector2(22*slope,-39);
            Vector2 a=at-along,b=at+along;
            g.Tri(a,b,b+up,Soft);g.Tri(a,a+up,b+up,White);
            g.Line(a.x,a.y,b.x,b.y,5,Ocean);
            g.Line(a.x+up.x,a.y+up.y,b.x+up.x,b.y+up.y,5,Silver);
            for(int sign=-1;sign<=1;sign+=2){
                var lug=at+along*(.88f*sign);
                g.Line(lug.x,lug.y,lug.x+up.x,lug.y+up.y,12,Rim);
                g.Line(lug.x,lug.y,lug.x+up.x,lug.y+up.y,6,Coral);
            }
            var center=at+up*.5f;
            g.Dot(center.x,center.y,17,Ocean);
            g.Icon("power",center.x,center.y,20,signal);
            float pct=Min(grip/CarryLength,1);
            g.Box(46,514,298,12,6,Ink);
            g.Box(48,516,Max(2,294*pct),8,4,signal);
            for(int i=1;i<4;i++)g.Line(48+i*73.5f,516,48+i*73.5f,524,2,Ink);
            Dial(g,17,566,356,92);
            ScaleTrack(g,37,611,353);
            Window(g,BalanceX,611,BalanceWidth,19,steady&&pressed);
            g.Dot(aim,611,19,Ink);
            g.Dot(aim,611,16,pressed?signal:White);
            g.Icon("power",aim,611,19,Ink);
        }

        void PaintShape(PetUI g,out string text,out string tip){
            // A valid mirror image is never painted as an error. Keep the
            // original guide until the player chooses the reflected branch.
            int guide=pattern;
            if(Mirrorable && (cells&~guide)!=0){
                int other=Turn(pattern,true);
                if((cells&~other)==0)guide=other;
            }
            text=Bridge?"Stretch a path for the core":"Fill the glowing silhouette";
            if(t<warn)text="Keep the body connected";
            else if((cells&~guide)!=0)text="Tap extra ink to pull it back";
            tip=Bridge?"Join every lit tile across the gap":
                Mirrorable?"The mirror image also fits":"Tap or trace from the diamond";
            g.Glow(195,355,183,Fade(Plum,.25f));
            g.Plate(57,226,276,276,22,Silver,Ink);
            g.Gradient(61,230,268,268,20,Ocean,Ink);
            float x=CellX(Root),y=CellY(Root);
            float px=X+10,py=Y-8;
            for(int j=1;j<=12;j++){
                float f=j/12f;
                float u=Lerp(X+10,x,f*f)+29*Sin(PI*Sqrt(f)),v=Lerp(Y-8,502,f);
                Cable(g,px,py,u,v,9-3*f,Plum);
                px=u;py=v;
            }
            g.Line(x,494,x,y,3,Fade(Plum,.32f));
            Bearing(g,x,502,7,Plum);
            if(pressed && lastCell>=0)g.Glow(CellX(lastCell),CellY(lastCell),45,Fade(Plum,.53f));
            int show=showHelp?(guide&~cells&NextTo(cells)):0;
            int first=show&-show;
            for(int i=0;i<25;i++){
                float u=CellX(i),v=CellY(i);
                int bit=1<<i;
                bool filled=(cells&bit)!=0,goal=(guide&bit)!=0;
                if(!goal && !filled){
                    if(t<warn&&i==badCell)g.Icon("close",u,v,16,Coral);
                    else g.Dot(u,v,3,Rim);
                    continue;
                }
                bool shake=(filled&&!goal) || (t<warn && i==badCell);
                if(shake&&!Reduced)u+=Sin(t*15)*1.6f;
                Color color=shake?Coral:filled?Plum:Mint;
                g.Gradient(u-24,v-24,48,48,13,Color.Lerp(color,White,.22f),Color.Lerp(color,Ink,.28f));
                if(filled){
                    g.Box(u-21,v-21,42,37,10,Fade(White,.25f));
                    if(i%5!=4 && (cells&(bit<<1))!=0)g.Box(u+18,v-12,16,24,4,color);
                    if((cells&(bit<<5))!=0)g.Box(u-12,v+18,24,16,4,color);
                    if(i==Root)Gem(g,u,v,11,Ink);
                    else if(!goal)g.Icon("close",u,v,19,Ink);
                }else{
                    g.Box(u-22,v-22,44,44,11,Ocean);
                    g.Dot(u,v,first==bit?7+3*Pulse:4,Mint);
                }
            }
            if(Bridge){
                g.Plate(325,340,42,42,13,Gold,Ink);
                g.Arc(346,360,13,2,0,2*PI,Gold);
                float bx=43,by=348;
                if(Celebrate)BridgePearl(out bx,out by);
                Halo(g,bx,by,14,Gold);
                g.Dot(bx,by,13,Gold);g.Dot(bx-3,by-4,5,White);
                Control(g,131,550,234,"Start over","rotate",false,false);
            }else{
                Control(g,131,550,115,"Turn","rotate",cells!=(1<<Root),false);
                Control(g,252,550,113,"Clear","drop",false,false);
            }
        }

        void PaintFerry(PetUI g,out string text,out string tip){
            if(kind==ActionKind.Swing){PaintRing(g,out text,out tip);return;}
            text=Floating?"Rest as the star floats":pressed?"Release as the star meets mint":
                CrossCurrent?"Pick a short or a long pulse":
                stage==2?"Cradle the second star":"Hold to wrap around the star";
            tip=Twin?"One pulse per star. Rest in between.":
                CrossCurrent?"Choose either side of the dial":"Hold, then release at the diamond";
            // Strand along the waves and pearl at the next checkpoint.
            if(Twin){
                Wave(g,84,PulseDuration(0)*24);
                Wave(g,190,PulseDuration(1)*24);
            }else Wave(g,84,Crest);
            Rail(g,38,448,81,Ice);
            Rail(g,263,444,86,Ice);
            if(Twin)Rail(g,166,446,47,Mint);
            float post=WaveStart+WaveLength;
            g.Line(post,464,post,477,3,Rim);
            Gem(g,post,478,7,Gold);
            // Small forward tendril curls around the star during the hold.
            float starX=X+53,starY=Y-34-12*Tension;
            float u=X+15,v=Y-6;
            for(int i=0;i<=8;i++){
                float a=2.04f-(1.7f+3.8f*Tension)*i/8;
                float xx=starX+23*Cos(a),yy=starY+23*Sin(a);
                Cable(g,u,v,xx,yy,9-i*.43f,Mint);
                u=xx;v=yy;
            }
            Star(g,starX,starY,16,Gold);
            if(Twin)Star(g,stage<2?296:190,478,10,stage<2?Gold:Mint);
            // The same value and window gate both the visible rail and input.
            Dial(g,23,503,344,75);
            ScaleTrack(g,48,543,342);
            float scale=294/3.37f;
            if(CrossCurrent && !pressed && !Floating)
                Window(g,48+ShortBeat*scale,543,BeatWindow*scale,13,false,true);
            bool hit=pressed && Abs(elapsed-BeatLength)<=BeatWindow;
            Window(g,48+BeatLength*scale,543,BeatWindow*scale,13,hit||Floating);
            float travel=pressed?elapsed:Floating?BeatLength:showHelp&&!Reduced?Min(BeatLength,Repeat(t,BeatLength+.8f)):0;
            Star(g,48+travel*scale,543,16,Floating?Mint:Gold);
            if(CrossCurrent){
                Control(g,25,599,165,"Short","drop",side<=0,pressed&&side<0);
                Control(g,200,599,165,"Long","star",side>=0,pressed&&side>0);
            }else Control(g,70,599,250,Floating?"Rest":pressed?"Release in mint":"Hold to curl",
                    "star",!Floating,pressed);
        }

        void Wave(PetUI g,float from,float rise){
            float u=from,v=448;
            int n=Twin?10:18;
            for(int i=1;i<=n;i++){
                float f=(float)i/n;
                float x=from+WaveLength*f,y=448-4*f-rise*Sin(PI*f);
                if(Abs((x+u)*.5f-X)>31 || Min(y,v)>Y+6){
                    g.Line(u,v,x,y,10,Ocean);
                    g.Dot(x,y,5,Ocean);
                    g.Line(u,v-4,x,y-4,3,Ice);
                    g.Dot(x,y-4,1.5f,Ice);
                    if(i%2==0)g.Dot(x,y+16+(Reduced?0:3*Sin(t*3+i)),2,Soft);
                }
                u=x;v=y;
            }
        }

        void PaintRing(PetUI g,out string text,out string tip){
            text=pressed?"Release over the cradle":"Hold to swing";
            tip="Land between the two diamonds";
            Rail(g,124,216,142,Ice,23);
            // Pendulum trail follows the exact input angle, including the
            // return sweep. The cradle remains in view beneath the arc.
            for(int i=-8;i<=8;i++){
                float a=i*.085f;
                float u=195+194*Sin(a);
                if(Abs(u-X)>33)g.Dot(u,232+194*Cos(a),i%2==0?3:1.7f,Rim);
            }
            bool hit=Abs(BobX-PostX)<=CatchWidth;
            float left=PostX-CatchWidth,right=PostX+CatchWidth;
            if(showHelp || hit)g.Box(left,477,right-left,24,9,Fade(Mint,hit?.22f:.087f));
            for(int s=-1;s<=1;s+=2){
                float x=PostX+s*CatchWidth;
                g.Line(x,486,x,500,2,Mint);
                Gem(g,x,484,6,Mint);
            }
            Rail(g,left-5,501,right-left+10,Mint);
            Star(g,PostX,533,13,Gold);
            float ax=X,ay=Y-101;
            Color signal=hit?Mint:Gold;
            Cable(g,195,232,ax,ay,7,signal);
            Bearing(g,195,232,17,Gold);
            for(int s=-1;s<=1;s+=2)Hoist(g,ax+s*12,ay+5,s,signal);
            Halo(g,ax,ay,16,signal);
            Bearing(g,ax,ay,14,signal);
            Control(g,59,594,272,pressed?(hit?"Release!":"Keep swinging"):"Hold to swing","rotate",true,pressed&&!hit);
        }

        void PaintLeap(PetUI g,out string text,out string tip){
            text=flying?"Reach for the pad":pressed?"Release to spring":"Drag sideways to aim";
            tip="Mint grips. Purple edges slip.";
            float x=PadX(t),y=LandingY;
            float landing=PadX(t+LeapTime);
            float edge=81-GripZone;
            // Glass wings frame the open strip. Diagonal ridges repeat on
            // the two slick zones for a non-colour indication of the hazard.
            // The UI pass comes after the creature. Let the decorative
            // support recede behind its head while it crosses the rail.
            float gap=64*SmoothStep(0,1,(Y-y-20)/20f)*SmoothStep(0,1,(y+174-Y)/24f);
            if(gap<=0)g.Line(36,y+28,354,y+28,3,Rim);
            else{
                if(X-gap>36)g.Line(36,y+28,X-gap,y+28,3,Rim);
                if(X+gap<354)g.Line(X+gap,y+28,354,y+28,3,Rim);
            }
            g.Line(36,y+28,36,y+15,4,Rim);
            g.Line(354,y+28,354,y+15,4,Rim);
            float cross=SmoothStep(0,1,(Y-y-5)/20f)*SmoothStep(0,1,(y+148-Y)/25f)
                *SmoothStep(0,1,(142-Abs(X-x))/30f);
            // A single translucent layer here prevents stacked highlights
            // from hiding the eyes during the ascent through the pad.
            if(cross<=0)Rail(g,x-81,y,162,Rim,25);
            else g.Box(x-81,y,162,25,6,Fade(Ocean,1-.86f*cross));
            g.Box(x-GripZone,y,GripZone*2,7,3,Fade(Mint,1-.52f*cross));
            for(int s=-1;s<=1;s+=2){
                float ex=x+s*GripZone;
                g.Box(ex-(s==-1?edge:0),y,edge,19,6,Fade(Plum,1-.75f*cross));
                for(int i=0;i<3;i++){
                    float xx=ex+s*(5+i*(edge-8)/3);
                    g.Line(xx,y+13,xx+s*5,y+4,2,Fade(Ocean,1-.65f*cross));
                }
                Gem(g,ex,y-3,4,Mint);
            }
            float direction=Sign(PadX(t+.01f)-x);
            for(int j=0;j<2;j++){
                float u=x+direction*j*10;
                Chevron(g,u,y+14,direction,4,Fade(White,1-.70f*cross));
            }
            if(!flying && block<=0){
                for(int j=3;j<=11;j++){
                    float f=j/11f;
                    g.Dot(Lerp(LaunchX,aim,f),Lerp(519,y,f)-93*Sin(PI*f),j%2==0?2:3.5f,Ice);
                }
                Gem(g,aim,y-12,9,Gold);
                if(showHelp)tip="Line up with the mint guide, then let go";
            }
            Rail(g,LaunchX-52,519,104,Ice,21);
            for(int i=0;i<3;i++){
                float x0=LaunchX-19+19*i;
                g.Box(x0-6,540,12,12,3,Rim);
                g.Line(x0-4,543,x0+4,543,1,Ice);
            }
            g.Box(LaunchX-38,552,76,6,3,Silver);
            Dial(g,22,579,346,83);
            ScaleTrack(g,44,618,346);
            if(showHelp && !flying && block<=0)
                Window(g,landing,618,GripZone,17,Abs(aim-landing)<=GripZone);
            Halo(g,aim,618,17,Ice);
            g.Dot(aim,618,18,pressed?Gold:Ice);
            Gem(g,aim,618,9,Ink);
            for(int s=-1;s<=1;s+=2){
                float arrow=aim+s*(29+3*Pulse);
                if(arrow<32 || arrow>358)continue;
                Chevron(g,arrow,618,s,6,Gold);
            }
        }
    }
}
