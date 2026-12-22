using UnityEngine;
using static UnityEngine.Mathf;
using static AlienPet.Abyss.PetUI;

namespace AlienPet.Abyss
{
    internal sealed partial class BubbleDive
    {
        static readonly Color Foam=C(0xcffff8),Sea=C(0x31deeb),Deep=C(0x05253d),Reef=C(0xff856d);

        void Water(PetUI u){
            u.Gradient(12,138,366,551,20,C(0x22e2ef,.15f),C(0x03336b,.22f));
            float t=Reduced?0:water;
            for(int i=0;i<4;i++){
                float x=93+80*i;
                float tip=x-77+11*Sin(t+i);
                u.Tri(new Vector2(x-17,140),new Vector2(x+21,140),new Vector2(tip,554),Alpha(Sea,.041f));
            }
            for(int i=0;i<28;i++){
                float x=33+(i*109%320)+5*Sin(i+t*1.2f);
                float y=161+Repeat(i*119-t*(24+i%6),431);
                float a=.18f*Clamp01(Min(y-161,592-y)/50);
                if(i%5==1)u.Arc(x,y,4,.9f,0,PI*2,Alpha(Foam,a+.05f));
                else u.Dot(x,y,i%3==1?1.9f:.94f,Alpha(Foam,a*1.6f));
            }
            for(int i=0;i<16;i++){
                float y=164+Repeat(28*i+(Reduced?0:travel*.63f),448);
                float dx=i%4==0?9:4;
                u.Line(19,y,19+dx,y,1.25f,Alpha(Foam,.38f));
                u.Line(371,y,371-dx,y,1.25f,Alpha(Foam,.38f));
            }
            for(int i=0;i<22;i++){
                float a=15+i*16.35f;
                float y=151+3*Sin(t*1.8f+i*.72f);
                float end=151+3*Sin(t*1.8f+(i+1)*.72f);
                u.Line(a,y,a+16.5f,end,1.9f,Alpha(Foam,.38f));
            }
        }

        static void Rim(PetUI u,float edge,float y,int side,float fade){
            // The coral pad is the final fifteen points of a rounded jaw.
            float left=side>0?14:edge, width=Max(0,side>0?edge-14:376-edge);
            if(width<16)return;
            u.Gradient(left,y-13,width,29,9,Alpha(Foam,.91f*fade),Alpha(Deep,.94f*fade));
            u.Box(left+2,y-10,width-4,22,7,Alpha(Deep,.86f*fade));
            u.Line(left+6,y-9,left+width-6,y-9,1.2f,Alpha(Sea,.58f*fade));
            float lip=edge-8*side;
            u.Gradient(lip-8,y-15,16,30,8,C(0xffdbb0,fade),C(0xdf5360,fade));
            u.Box(lip-4,y-10,8,19,4,Alpha(Reef,.93f*fade));
            u.Line(lip,y-6,lip,y+1,2.5f,Alpha(Deep,fade));
            u.Dot(lip,y+5,1.6f,Alpha(Deep,fade));
            for(int i=0;i<3;i++){
                float x=edge-(26+9*i)*side;
                if(width>36+9*i){
                    u.Line(x-4*side,y-4,x,y,2,Alpha(Foam,(.53f-.10f*i)*fade));
                    u.Line(x-4*side,y+4,x,y,2,Alpha(Foam,(.53f-.10f*i)*fade));
                }
            }
        }

        void Pearl(PetUI u,int n,float x,float y,float fade){
            bool precious=Golden(n),wide=Inflate(n);
            Color light=precious?Gold:wide?Lilac:Mint;
            Color shade=precious?C(0xce6832):wide?C(0x7043be):C(0x1199ae);
            float radius=21+(Reduced?0:1.2f*Sin(4.8f*water+n));
            u.Glow(x,y,43,Alpha(light,.5f*fade));
            u.Orb(x,y,radius,Alpha(Deep,.32f*fade),Alpha(shade,.97f*fade));
            u.Arc(x,y,radius,2,0,2*PI,Alpha(light,fade));
            u.Arc(x,y,radius-4,3.5f,3.83f,4.73f,Alpha(White,.86f*fade));
            u.Arc(x,y,radius-3,1.5f,.35f,1.51f,Alpha(light,.8f*fade));
            u.Dot(x-15,y-4,1.6f,Alpha(White,fade));
            if(wide){
                bool filled=n==row&&slim<=.36f;
                var rim=Alpha(filled?Mint:Lilac,fade);
                float radius2=29+(Reduced?0:1.4f*Sin(water*6));
                u.Arc(x,y,radius2,2,0,2*PI,rim);
                // A pair of outward arrows and the pet filling the ring
                // distinguish these from squeezes even without colour.
                for(int side=-1;side<=1;side+=2){
                    float tip=x+side*(radius2+21);
                    u.Line(tip-side*15,y,tip,y,3,rim);
                    u.Line(tip-side*6,y-6,tip,y,3,rim);
                    u.Line(tip-side*6,y+6,tip,y,3,rim);
                }
                u.Icon("pet",x,y,filled?26:17,Alpha(White,fade));
            }else u.Icon(precious?"star":"bubble",x,y+1,precious?24:21,Alpha(White,fade));
        }

        // An arrow train runs with the force actually applied to the body.
        // Fade through zero as the stream reverses instead of snapping sides.
        void Stream(PetUI u,float y,float fade){
            float flow=Current(row,Abs(Mouth-y));
            if(Abs(flow)<4)return;
            float s=Sign(flow),intensity=Clamp01(Abs(flow)/65)*fade;
            float offset=Reduced?0:Repeat(s*29*Sin(FlowTime(row))*(mirror?-1:1),46);
            float band=y+48;
            Color ink=Alpha(Foam,.65f*intensity);
            for(int i=0;i<7;i++){
                float x=55+46*i+s*(offset-23);
                u.Line(x-13*s,band,x,band,1.7f,ink);
                u.Line(x-5*s,band-4,x,band,1.7f,ink);
                u.Line(x-5*s,band+4,x,band,1.7f,ink);
            }
        }

        void Wake(PetUI u){
            if(!Reduced && moving){
                for(int i=1;i<trail.Length;i++){
                    float a=1-i*.09f;
                    float y=Mouth+40+8*i;
                    float x=trail[i]+(i%2==0?1:-1)*(i*1.5f+7)+4*Sin(water*6+i);
                    u.Arc(x,y,2.2f+2*a,1.1f,0,PI*2,Alpha(Foam,.78f*a));
                    u.Dot(x-1,y-1.5f,1.1f,Alpha(White,.82f*a));
                }
            }
            if(burst<=0 || Reduced)return;
            float r=34+29*(1-burst);
            Color glint=gold?Gold:Mint;
            u.Arc(pulseX,burstY,r,1+burst,0,2*PI,Alpha(glint,.55f*burst));
            for(int i=0;i<9;i++){
                float a=PI*2*i/9+.35f*(1-burst);
                float x=pulseX+(r+5)*Cos(a),y=burstY+r*Sin(a)-20*(1-burst);
                u.Icon(i%3==0?"spark":"bubble",x,y,(i%3==0?20:12)*burst,Alpha(glint,burst));
            }
        }

        static readonly string[] Chains={"","×1","×2","×3","×4","×5","×6","×7","×8","×9","×10","×11","×12","×13","×14","×15","×16"};
        void Meter(PetUI u){
            u.Plate(28,603,334,43,20,C(0x68aebe),Deep);
            u.Icon("bubble",52,624,24,Mint);
            u.Text("AIR",84,624,13,White,true);
            u.Box(106,617,194,14,7,C(0x061625));
            Color airColor=air<.29f?Reef:Mint;
            u.Gradient(108,619,190*air,10,5,Color.Lerp(airColor,White,.33f),airColor);
            for(int i=1;i<5;i++)u.Line(108+38*i,619,108+38*i,629,2,Alpha(Deep,.55f));
            if(streak>0)u.Text(Chains[Min(streak,16)],328,624,15,Gold,true);
            else u.Icon("spark",327,624,17,Dim);

            // Respond where the player actually touched. The entire tank
            // accepts steering, keeping the thumb clear of the swimmer.
            u.Plate(28,655,334,63,24,C(0x5697a7),Navy);
            u.Line(50,686,340,686,2,C(0x285166));
            for(int i=1;i<12;i++)u.Dot(50+290*i/12f,686,1.6f,Dim);
            if(!moving){
                float beat=Reduced?0:4*Sin(idle*3);
                if(target>65)u.Icon("back",target-34-beat,686,25,Mint);
                if(target<325)u.Icon("arrow",target+34+beat,686,25,Mint);
            }
            u.Dot(target,686,21,Alpha(Mint,.18f));
            u.Dot(target,686,16,Mint);
            u.Icon("pet",target,686,23,Navy);
            if(holding)u.Arc(target,686,21,1.8f,0,2*PI,White);
        }

        public override void Paint(PetUI u){
            Water(u);
            for(int n=Max(0,row-1);n<=row+1;n++){
                if(tier>=0 && (n>=Goal || n<row && !moving))continue;
                float y=RowY(n);
                if(y<166 || y>580)continue;
                float x=Centre(n), half=HalfGap(n);
                float fade=Clamp01(Min(y-166,580-y)/33f);
                if(half>0){
                    Rim(u,x-half,y,1,fade);
                    Rim(u,x+half,y,-1,fade);
                }
                if(n>=row && !Won){
                    if(n==row && Sweeping(n))Stream(u,y,fade);
                    Pearl(u,n,x,y,fade);
                    if(tier>=0 && n==row && !Inflate(n) && (!Started || rebound>0)){
                        float r=Reduced?27:27+3*Sin(idle*5+rebound*8);
                        u.Arc(x,y,r,2,0,2*PI,Alpha(White,.7f*fade));
                    }
                }
            }
            Wake(u);
            Meter(u);
        }
    }
}
