using UnityEngine;
using static UnityEngine.Mathf;

namespace AlienPet.Abyss
{
    internal sealed partial class PetExercise
    {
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

        static readonly string[] FloorTags={
            "00","01","02","03","04","05","06","07","08","09","10","11","12","13"
        };

        // Tick marks live on the walls of the shaft. One camera offset moves
        // them, all platforms, the pet and the star. The thumb dial is fixed.
        void PaintShaft(PetUI g){
            const float pitch=32;
            float start=201+Repeat(FootLine+CameraHeight-201,pitch);
            for(int side=-1;side<=1;side+=2){
                float x=195+side*177;
                g.Line(x,202,x,565,2,Fade(Rim,.58f));
                for(float y=start;y<566;y+=pitch){
                    float a=Clamp01(Min(y-201,566-y)/21);
                    g.Line(x,y,x-side*9,y,2,Fade(Soft,.64f*a));
                    if(y<550)g.Line(x,y+16,x-side*5,y+16,1,Fade(Ice,.34f*a));
                }
            }
            // Successive platforms enter at the top while the one under
            // the player's feet descends past the controls.
            for(int index=Min(Target,round+2);index>=round;index--)
                PaintPad(g,index);
        }

        void PaintPad(PetUI g,int index){
            float y=ScreenY(index);
            if(y<176||y>559)return;
            float opacity=SmoothStep(0,1,(y-176)/60)*SmoothStep(0,1,(559-y)/32);
            float x=index==0?RiderX:PadX(t,index-1);
            if(index==0){
                g.Box(x-54,y,108,20,6,Fade(Ink,opacity));
                g.Gradient(x-52,y+1,104,15,5,Fade(Ice,opacity),Fade(Ocean,opacity));
                g.Box(x-44,y+3,88,3,1.5f,Fade(White,opacity));
                for(int i=0;i<3;i++){
                    float xx=x-19+19*i;
                    g.Box(xx-6,y+19,12,12,3,Fade(Rim,opacity));
                    g.Line(xx-4,y+22,xx+4,y+22,1,Fade(Ice,opacity));
                }
                g.Box(x-38,y+31,76,6,3,Fade(Silver,opacity));
                return;
            }
            bool activePad=index==round+1;
            float grip=activePad?GripZone:BaseGrip;
            float cross=SmoothStep(0,1,(Y-y-5)/20f)*SmoothStep(0,1,(y+148-Y)/25f)
                *SmoothStep(0,1,(145-Abs(X-x))/30f);
            // The UI is above the 3D pet. Fade only the occluding panel
            // while the creature rises through the underside of the pad.
            float a=opacity*(1-.84f*cross);
            float gap=67*SmoothStep(0,1,(Y-y-20)/20f)*SmoothStep(0,1,(y+174-Y)/24f);
            Color rod=Fade(Silver,.55f*opacity);
            if(X-gap>19)g.Line(19,y+25,X-gap,y+25,2,rod);
            if(X+gap<371)g.Line(X+gap,y+25,371,y+25,2,rod);
            for(int sign=-1;sign<=1;sign+=2){
                float u=195+sign*177;
                g.Box(u-4,y+19,8,12,3,Fade(Ocean,opacity));
                g.Dot(u,y+25,2,Fade(Ice,opacity));
            }
            g.Box(x-81,y+2,162,25,6,Fade(Ink,a));
            g.Gradient(x-81,y,162,24,6,Fade(White,a),Fade(Silver,a));
            g.Gradient(x-79,y+2,158,20,5,Fade(Rim,a),Fade(Ink,a));
            g.Box(x-grip,y,grip*2,6,3,Fade(Mint,opacity*(1-.6f*cross)));
            float direction=Sign(PadX(t+.01f,index-1)-x);
            for(int sign=-1;sign<=1;sign+=2){
                float ex=x+sign*grip;
                float edge=81-grip;
                g.Box(ex-(sign==-1?edge:0),y,edge,19,6,Fade(Plum,a));
                for(int i=0;i<3;i++){
                    float xx=ex+sign*(5+i*(edge-8)/3);
                    g.Line(xx,y+13,xx+sign*5,y+4,2,Fade(Ocean,a));
                }
                Chevron(g,x+21*sign,y+14,direction,3,Fade(Ice,a));
            }
            if(a>.05f)g.Text(FloorTags[index],x,y+14,11,Fade(index==Target?Gold:White,a),true);
            if(index==Target && y>242)PaintCandy(g,x,y,Clamp01((y-242)/48));
        }

        // Wrapped taffy on the summit. A missed star or slick edge leaves
        // the sweet untouched. It flies into the pet only on a valid landing.
        void PaintCandy(PetUI g,float x,float y,float alpha){
            float f=Won?(block>0?Transition:1):0;
            float scoop=SmoothStep(0,1,f/.55f);
            // Clear the pet's face at the apex. The hover follows the last
            // platform until the valid landing, never the predictive guide.
            float hover=Min(y-79+6*Pulse,Y-100);
            float u=Lerp(x,X,scoop),v=Lerp(hover,Y-26,scoop)-(Reduced?0:22*Sin(PI*scoop));
            float size=(1-scoop)*(1+.46f*Sin(PI*scoop));
            if(size>.01f){
                g.Glow(u,v,50*size,Fade(Gold,.5f*alpha));
                for(int side=-1;side<=1;side+=2){
                    var knot=new Vector2(u+side*9*size,v);
                    var pleat=new Vector2(u+side*24*size,v);
                    var top=new Vector2(u+side*27*size,v-11*size);
                    var bottom=new Vector2(u+side*27*size,v+11*size);
                    g.Tri(knot,top,pleat,Fade(White,alpha));
                    g.Tri(knot,pleat,bottom,Fade(Gold,alpha));
                    g.Line(knot.x,knot.y,pleat.x,pleat.y,2*size,Fade(Coral,alpha));
                }
                g.Dot(u,v,15*size,Fade(Ink,alpha));
                g.Orb(u,v,14*size,Fade(Coral,alpha),Fade(C(0xcf315e),alpha));
                for(int i=0;i<3;i++){
                    float angle=i*2*PI/3+t*(Reduced?0:.8f);
                    float px=u,py=v;
                    for(int k=1;k<=7;k++){
                        float r=k*1.75f*size;
                        float cx=u+r*Cos(angle+k*.2f),cy=v+r*Sin(angle+k*.2f);
                        g.Line(px,py,cx,cy,(.65f+.54f*k)*size,Fade(White,alpha));
                        px=cx;py=cy;
                    }
                }
                g.Dot(u-5*size,v-6*size,2.8f*size,Fade(White,alpha));
            }
            if(!Reduced && f>.35f && f<1){
                float burst=(f-.35f)/.65f;
                for(int j=0;j<9;j++){
                    float a=j*(PI/8),r=32+burst*54;
                    Gem(g,Clamp(X+Cos(a)*r,15,375),Y-32-Sin(a)*r,
                        5*Sin(PI*burst),j%2==0?Coral:Gold);
                }
            }
        }

        void PaintLeap(PetUI g,out string text,out string tip){
            PaintShaft(g);
            text=flying?"Reach for the pad":pressed?"Release to spring":"Drag sideways to aim";
            tip="Mint grips. Purple edges slip.";
            float y=ScreenY(round+1);
            AimBand(out float center,out float radius);
            bool good=Abs(aim-center)<=radius;
            bool showGuide=showHelp || (level==4 && cleared==0);
            if(StarLeap){
                text=flying?starCaught?"Reach the pad":"Catch the star!":
                    pressed&&good?"Release now!":Wind==0?"Aim through the star":"Aim against the wind";
                tip=Wind==0?"Catch the star and land on mint":"Wind bends the dotted flight path";
                if(Wind!=0 && !Won){
                    float dir=Sign(Wind),shift=Reduced?0:Repeat(t*32,24);
                    for(int i=0;i<4;i++){
                        float u=195+dir*(i*24-45+shift);
                        g.Line(u-dir*16,210,u,210,2,Ice);
                        Chevron(g,u,210,dir,5,Ice);
                    }
                }
            }else if(pressed&&good)text="Release now!";
            if(Won){
                tip="A sweet finish!";
                return;
            }
            if(!flying && block<=0){
                for(int j=3;j<=14;j++){
                    float f=j/14f;
                    g.Dot(ArcX(aim,f),ArcY(f),j%2==0?2:3.5f,good?Mint:Ice);
                }
                Gem(g,Touchdown,y-4,8,good?Mint:Gold);
                if(showGuide)tip=StarLeap?"Use the guide to catch both targets":"Drag into the mint band, then let go";
            }
            if(StarLeap && block<=0){
                float pickupY=ArcY(.5f);
                if(!flying||flight<LeapTime*.5f){
                    Star(g,PickupX,pickupY,StarReach,PassesStar?Mint:Gold);
                    if(PassesStar)g.Arc(PickupX,pickupY,StarReach+5,2,0,2*PI,Mint);
                }else if(starCaught){
                    g.Icon("check",X+39,Y-27,17,Mint);
                }else g.Icon("close",PickupX,pickupY,18,Coral);
            }
            if(LastPad)tip=StarLeap?"Star + last landing = candy!":"Land on mint to grab the candy!";
            Dial(g,22,579,346,83);
            ScaleTrack(g,44,618,346);
            if(showGuide && !flying && block<=0)
                Window(g,center,618,radius,17,good);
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
