using UnityEngine;
using static UnityEngine.Mathf;
namespace AlienPet.Abyss
{
    internal sealed partial class PetExercise
    {
        static readonly string[] Shapes={"heart","star","drop","moon","bolt","care","sun"};
        static Color Tint(int i)=>i==0?Coral:i==1?Gold:i==2?Ice:i==3?Plum:i==4?Mint:i==6?Gold:White;

        void PaintShape(PetUI g,out string text,out string tip){
            g.Glow(195,342,183,Fade(Plum,.16f));
            if(PipeLab){
                text=lab==LabRule.Twin?"Light both stars together":"Connect the drop to the star";
                tip=rank>=2?"Some bends need two taps to line up":"Tap a tile to turn its pipe clockwise";
                PaintPipes(g);
                return;
            }
            if(lab==LabRule.Memory){
                text=studyDeck?"Remember the pairs":turned<0?"Find two matching cards":"Tap its twin";
                tip=studyDeck?"Tap one card to hide the others":"Each match stays face up";
                PaintCards(g);
                return;
            }
            text=lab==LabRule.Shadow?"Tap the matching shape":lab==LabRule.Pattern?"Which shape is missing?":
                Peek?"Remember, then tap in order":"Keep going from left to right";
            tip=lab==LabRule.Shadow?"Tap a shape or drag it into the shadow":
                lab==LabRule.Pattern?(Mirror?"Mirror the shapes across the line":"Both sides repeat the same pattern"):"Tap the code to see it again";
            PaintCode(g);
        }

        // Shared enamel pads. A concealed memory card bears the lab's crystal
        // seal. The stamped face and the acceptance tick use separate shapes.
        static void Specimen(PetUI g,float x,float y,float w,float h,int symbol,bool down,bool correct,bool wrong){
            float a=x-w*.5f,b=y-h*.5f;
            if(down){b+=3;y+=3;}
            Color edge=wrong?Coral:correct?Mint:down?Plum:Silver;
            g.Box(a,b+4,w,h,16,Ink);
            g.Gradient(a,b,w,h,16,Color.Lerp(edge,White,.39f),edge);
            g.Gradient(a+2,b+2,w-4,h-4,14,correct?Rim:Ocean,Ink);
            if(symbol<0){
                g.Box(a+7,b+7,w-14,h-14,11,Fade(Ice,.09f));
                g.Icon("crystal",x,y,30,Soft);
                g.Dot(x,y-h*.32f,2,Silver);g.Dot(x,y+h*.32f,2,Silver);
            }else{
                Color tone=Tint(symbol);
                g.Glow(x,y,34,Fade(tone,.25f));
                float size=h<=72?32:40;
                g.Icon(Shapes[symbol],x,y+2,size+1,Ink);
                g.Icon(Shapes[symbol],x,y,size,tone);
            }
            if(correct||wrong){
                g.Dot(x,b+h-13,9,edge);
                g.Icon(correct?"check":"close",x,b+h-13,13,Ink);
            }
        }

        void PaintCode(PetUI g){
            Dial(g,23,212,344,132);
            if(lab==LabRule.Pattern){
                g.Line(195,233,195,323,2,Mirror?Gold:Silver);
                for(int s=-1;s<=1;s+=2){
                    g.Box(195+s*83-55,320,110,3,1.5f,Fade(Plum,.6f));
                    Chevron(g,195+s*83,233,Mirror?-s:1,6,Mirror?Gold:Plum);
                }
            }
            for(int i=0;i<codeSize;i++){
                bool target=i==slot&&!Celebrate;
                bool filled=Celebrate||lab==LabRule.Echo&&i<slot;
                bool hidden=lab==LabRule.Echo&&!filled&&!Peek;
                int key=code[i];
                float x=CodeX(i),r=codeSize==1?49:Min(CodeStep*.42f,30);
                Color c=filled?Mint:target?Plum:Rim;
                g.Dot(x,278,r,c);
                g.Orb(x,278,r-2,target?Ocean:Ink,Ink);
                if(filled)g.Icon("check",x,278+r+10,13,Mint);
                if(target&&lab==LabRule.Pattern)g.Text("?",x,278,27,Plum,true);
                else if(hidden)g.Icon("lock",x,278,19,Soft);
                else {
                    Color ink=lab==LabRule.Shadow&&!filled?White:Tint(key);
                    g.Icon(Shapes[key],x,278,r*1.34f,ink);
                }
                if(target){
                    g.Arc(x,278,r+3,1.7f,0,2*PI,Fade(Plum,.22f+.45f*Pulse));
                    if(lab==LabRule.Echo)g.Tri(new Vector2(x-5,323),new Vector2(x+5,323),new Vector2(x,315),Plum);
                }
            }
            if(lab==LabRule.Shadow){
                for(int s=-1;s<=1;s+=2){
                    float u=195+s*93;
                    g.Line(195+s*65,278,u,278,2,Rim);
                    Bearing(g,u,278,6,Celebrate?Mint:Plum);
                }
            }
            Dial(g,23,370,344,105);
            for(int i=0;i<padCount;i++){
                bool hint=consecutiveMisses>=2&&pads[i]==StampGoal;
                Specimen(g,PadXAt(i),PadYAt(i),StampWidth-4,StampHeight,pads[i],i==pick,
                    Celebrate&&pads[i]==StampGoal,i==wrong);
                if(hint)g.Dot(PadXAt(i),453,3+Pulse,Plum);
            }
            if(pick>=0&&stampY<370){
                g.Dot(stampX,stampY,25,Ink);
                g.Icon(Shapes[pads[pick]],stampX,stampY,34,Tint(pads[pick]));
            }else if(Celebrate && !Reduced && Transition<.45f){
                float u=Transition/.45f;
                float x=Lerp(stampX,CodeX(slot),u),y=Lerp(stampY,278,u)-112*u*(1-u);
                g.Glow(x,y,33,Fade(Mint,.58f*(1-u)));
                g.Icon(Shapes[StampGoal],x,y,33,Fade(White,1-u*u));
            }
        }

        void PaintCards(PetUI g){
            Dial(g,23,211,344,254);
            for(int i=0;i<padCount;i++){
                bool solved=(matched&(1<<i))!=0;
                bool face=studyDeck||solved||i==turned||i==wrong;
                float x=PadXAt(i),y=PadYAt(i);
                Specimen(g,x,y,StampWidth-4,StampHeight,face?pads[i]:-1,
                    i==pick,solved,i==wrong||wrong>=0&&i==turned);
                if(!face&&consecutiveMisses>=2&&turned>=0&&pads[turned]==pads[i])
                    g.Icon(Shapes[pads[i]],x,y+31,15,Plum);
            }
        }

        void PaintPipes(PetUI g){
            Dial(g,10,230,370,234);
            bool hint=!pressed && t-stamped>3 && (showHelp||pipeTurns>=6);
            float startY=PadYAt(source);
            g.Line(32,startY,52,startY,10,Plum);
            g.Dot(31,startY,16,Plum);g.Icon("drop",31,startY,22,Ink);
            for(int i=0;i<15;i++){
                float x=PadXAt(i),y=PadYAt(i);
                if(pads[i]==0){g.Dot(x,y,2,Rim);continue;}
                bool live=(wet&(1<<i))!=0;
                Color c=live?Mint:Soft;
                if((stars&(1<<i))!=0){
                    Color light=(starsLit&(1<<i))!=0?Gold:Silver;
                    g.Line(336,y,358,y,10,light);Star(g,358,y,16,light);
                }
                g.Gradient(x-27,y-27,54,54,11,pick==i?Plum:live?Mint:Rim,Rim);
                g.Gradient(x-25,y-25,50,50,9,Ocean,Ink);
                if(hint&&pads[i]!=Joints(i)){
                    g.Arc(x,y,23,1.8f,0,2*PI,Fade(Plum,.26f+.62f*Pulse));
                    hint=false;
                }
                // Ease into the tooth of the next detent. An early second
                // tap always rotates the real joint, never a visual copy.
                float u=rotating==i&&!Reduced?Clamp01((t-twisted)/.14f):1;
                float angle=-.5f*PI*(1-u)*(1-u)*(1-1.85f*u);
                float cs=Cos(angle),sn=Sin(angle);
                for(int k=0;k<4;k++)if((pads[i]&(1<<k))!=0){
                    float a=k==1?1:k==3?-1:0,b=k==0?-1:k==2?1:0;
                    float dx=cs*a-sn*b,dy=sn*a+cs*b;
                    g.Line(x,y,x+dx*29,y+dy*29,13,Rim);
                    g.Line(x,y,x+dx*29,y+dy*29,8,c);
                    // Illuminate filled glass rather than implying motion
                    // across a broken connection or a closed end.
                    if(live)g.Line(x-1,y-1,x+dx*28-1,y+dy*28-1,1.5f,Fade(White,.28f+.4f*Pulse));
                }
                g.Dot(x,y,9,c);g.Dot(x,y,4,live?White:Rim);
            }
        }
    }
}
