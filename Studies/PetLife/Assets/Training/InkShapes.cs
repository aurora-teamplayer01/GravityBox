using static UnityEngine.Mathf;

namespace AlienPet.Abyss
{
    internal sealed partial class PetExercise
    {
        // One deliberate touch commits one stamp, card flip or quarter-turn.
        // A finger sliding over the panel can't issue a chain of answers.
        enum LabRule { Shadow, Pattern, Memory, Echo, Pipes, Twin }
        LabRule lab;
        bool PipeLab=>lab==LabRule.Pipes || lab==LabRule.Twin;
        int Pairs=>3+rank;
        int PuzzleRounds=>level<=1?3+level+rank:level==2?Pairs:level==6?Pairs+4:3;
        bool Mirror=>rank>=2 && (level==6 || (round&1)!=0);
        int Counterpart(int i)=>Mirror?codeSize-1-i:(i+codeSize/2)%codeSize;
        LabRule PuzzleRule(){
            if(level<6)return (LabRule)level;
            // One reused deck, then a code and both kinds of circuit.
            if(round==0)return LabRule.Pattern;
            if(round<=Pairs)return LabRule.Memory;
            return round==Pairs+1?LabRule.Echo:round==Pairs+2?LabRule.Pipes:LabRule.Twin;
        }

        int[] pads,code;
        bool studyDeck;
        int padCount,codeSize,slot,turned,matched,pick,wrong;
        float stampX,stampY,stamped,revealUntil;
        float StampPulse=>Reduced?0:Sin(PI*Clamp01((t-stamped)/.3f));
        bool Peek=>lab==LabRule.Echo && (slot==0 || t<revealUntil || consecutiveMisses>=2);
        int StampGoal=>code[slot];

        void SetPattern(){
            lab=PuzzleRule();
            if(pads==null){pads=new int[15];code=new int[6];}
            pick=turned=wrong=-1;
            rotating=-1;
            slot=0;
            stampX=195;stampY=300;
            stamped=t-1;revealUntil=0;
            if(PipeLab){LayPipes();return;}
            if(lab==LabRule.Memory){
                if(round==(level==6?1:0))DealCards();
                return;
            }
            // Each tray is a set. Identity comes from silhouette as well as ink.
            padCount=Min(5,3+rank/2);
            for(int i=0;i<padCount;i++)pads[i]=(i+cue)%6;
            if(lab==LabRule.Shadow){
                codeSize=1;
                // Move the solution around the tray, including the first
                // three-picture lesson. Adjacent rounds get distinct shapes.
                code[0]=pads[(cleared%padCount+round)%padCount];
            }else if(lab==LabRule.Pattern){
                // Two copies of a motif. Its other occurrence always gives
                // enough information to reconstruct the empty slot.
                int type=level==6?3:(round+Min(rank,2))%4;
                int offset=cue%padCount;
                int a=pads[offset],b=pads[(offset+1)%padCount],c=pads[(offset+2)%padCount];
                codeSize=type==0?4:6;
                code[0]=a;code[1]=type==2?a:b;code[2]=type==1?c:b;
                for(int i=codeSize/2;i<codeSize;i++)code[i]=code[Counterpart(i)];
                slot=rank==0&&level==1?codeSize-1-round%3:cue%codeSize;
            }else{
                codeSize=level==6 ? 3+rank/2 : 2+(round==2?1:0)+(2*rank+round)/3;
                int at=cue%padCount;
                for(int i=0;i<codeSize;i++){
                    code[i]=pads[at];
                    at=(at+1+((cue/(i+1)+i)%(padCount-1)))%padCount;
                }
            }
        }

        void DealCards(){
            padCount=Pairs*2;matched=0;
            // The player chooses how long to study. Hide the other cards
            // after the first pick, even if the player later pauses.
            studyDeck=true;
            for(int i=0;i<padCount;i++)pads[i]=(i%Pairs+cue)%Shapes.Length;
            // Preserve the first face as a rank cue and shuffle the rest.
            int seed=cue;
            for(int i=padCount-1;i>1;i--){
                seed=(seed*137+61)%65521;
                int j=1+seed%i;
                (pads[i],pads[j])=(pads[j],pads[i]);
            }
        }

        bool TallDeck=>lab==LabRule.Memory && Pairs>5;
        int Columns=>lab==LabRule.Memory?TallDeck?(padCount+2)/3:Pairs:padCount;
        float Pitch=>Min(98,320f/Columns);
        float PadXAt(int i){
            if(PipeLab)return 79+58*(i%5);
            int rowSize=Min(Columns,padCount-i/Columns*Columns);
            return 195+(i%Columns-(rowSize-1)*.5f)*Pitch;
        }
        float PadYAt(int i)=>PipeLab?289+58*(i/5):TallDeck?257+81*(i/Columns):lab==LabRule.Memory?279+118*(i/Pairs):422;
        float CodeStep=>Min(77,320f/codeSize);
        float CodeX(int i)=>195+(i-(codeSize-1)*.5f)*CodeStep;
        float StampWidth=>PipeLab?58:Pitch-4;
        float StampHeight=>PipeLab?58:TallDeck?72:lab==LabRule.Memory?101:82;
        int PadUnder(PetTouch p){
            for(int i=0;i<padCount;i++){
                if(PipeLab&&pads[i]==0)continue;
                if(lab==LabRule.Memory&&((matched&(1<<i))!=0||i==turned))continue;
                if(Abs(p.X-PadXAt(i))<=StampWidth*.5f&&Abs(p.Y-PadYAt(i))<=StampHeight*.5f)return i;
            }
            return -1;
        }
        bool ReviewCode(PetTouch p)=>lab==LabRule.Echo && slot>0 && p.In(26,216,338,124);
        bool CanShape(PetTouch p)=>PadUnder(p)>=0 || ReviewCode(p);
        void CancelStamp(){pick=-1;turned=-1;}
        void ShapeInput(PetTouch p){
            if(wrong>=0){turned=wrong=-1;}
            if(!pressed)return;
            if(p.Down){
                stamped=t;
                if(ReviewCode(p)){revealUntil=t+2;pressed=false;Cue("mbox_0",.25f);return;}
                pick=PadUnder(p);
            }
            if(pick<0)return;
            stampX=PadXAt(pick);stampY=PadYAt(pick);
            bool stamp=lab==LabRule.Shadow||lab==LabRule.Pattern||lab==LabRule.Echo;
            if(stamp && p.Y<370){stampX=Clamp(p.X,40,350);stampY=Clamp(p.Y,238,370);}
            if(!p.Up)return;
            int i=pick;
            pressed=false;pick=-1;
            if(PadUnder(p)!=i && !(stamp&&Abs(p.X-CodeX(slot))<=Max(39,CodeStep*.6f)&&Abs(p.Y-278)<=64))return;
            stamped=t;wrong=-1;
            if(PipeLab){
                pipeTurns++;
                rotating=i;twisted=t;
                pads[i]=RotatePipe(pads[i]);
                int before=wet;
                FlowInk();
                if(starsLit==stars)Resolve(true,lab==LabRule.Twin?"Both stars shining!":"The ink flows!");
                else Cue((wet&~before)!=0?"tube_in":"mech_latch",.30f,1.12f);
                return;
            }
            if(lab==LabRule.Memory){
                if(turned<0){studyDeck=false;turned=i;Cue("glass_tok",.30f,1.18f);return;}
                if(pads[i]==pads[turned]){
                    matched|=(1<<i)|(1<<turned);
                    turned=-1;
                    Resolve(true,"A pair!");
                }else{
                    wrong=i;
                    Resolve(false,"Remember these two");
                }
                return;
            }
            if(pads[i]!=StampGoal){
                wrong=i;revealUntil=t+1.86f;
                Resolve(false,lab==LabRule.Pattern?"Look at the other half":"Give it another try");
                return;
            }
            if(lab==LabRule.Echo && slot+1<codeSize){Cue(Notes[slot%Notes.Length],.33f);slot++;return;}
            Resolve(true,lab==LabRule.Shadow?"A perfect fit!":lab==LabRule.Pattern?"Pattern complete!":"You got the code!");
        }

        void ShapePose(){
            // Park the crown below the panel, with room to nod at the pick.
            X=195;Y=618;
            Scale=.48f;
            Tilt=Reduced?0:(stampX-X)*.045f*(pressed?1:.52f);
            Stretch=1+(Reduced?0:(pressed?-.056f:0)+.088f*StampPulse+.059f*Kick);
        }

        // A 5x3 circuit. Every occupied site is essential. The branches never
        // touch again, so there is exactly one route from ink to each star.
        const int North=1,East=2,South=4,West=8;
        int sites,source,stars,wet,starsLit,pipeTurns;
        int rotating;
        float twisted;
        static int RotatePipe(int v)=>((v<<1)&15)|(v>>3);
        int Joints(int i){
            int mask=i==source?West:0;
            if((stars&(1<<i))!=0)mask|=East;
            if(i>=5&&(sites&(1<<(i-5)))!=0)mask|=North;
            if(i<10&&(sites&(1<<(i+5)))!=0)mask|=South;
            if(i%5>0&&(sites&(1<<(i-1)))!=0)mask|=West;
            if(i%5<4&&(sites&(1<<(i+1)))!=0)mask|=East;
            return mask;
        }

        void LayPipes(){
            padCount=15;sites=pipeTurns=0;
            bool twin=lab==LabRule.Twin;
            int step=level==6?1:round;
            if(twin){
                source=5;stars=(1<<4)|(1<<14);
                int fork=1+(cue+step)%3;
                for(int x=0;x<5;x++){
                    if(x<=fork)sites|=1<<(5+x);
                    if(x>=fork)sites|=(1<<x)|(1<<(10+x));
                }
            }else{
                // A staircase with turns two columns apart. Avoid adjacent
                // lanes that could bypass a turn during a reverse rotation.
                int edge=(cue&1)*2;
                int y=step==0?1:edge;
                source=y*5;
                for(int x=0;x<5;x++){
                    int dest=y;
                    if(x==1)dest=step==0?edge:step==1?1:2-edge;
                    if(x==3&&step!=0)dest=step==1?2-edge:1;
                    for(int j=Min(y,dest);j<=Max(y,dest);j++)sites|=1<<(5*j+x);
                    y=dest;
                }
                stars=1<<(5*y+4);
            }
            for(int i=0;i<15;i++)pads[i]=(sites&(1<<i))==0?0:Joints(i);
            int remaining=(twin?3:2)+step+(level==6?(twin?rank:(rank+1)/2):(2*rank+step)/3);
            // Advanced trays contain one elbow or fork facing backwards.
            // A half-turn on a straight tile would be indistinguishable.
            int reverse=-1;
            if(rank>=2){
                for(int k=0;k<15;k++){
                    int i=(cue+k*7)%15;
                    int flipped=RotatePipe(RotatePipe(pads[i]));
                    if(flipped==pads[i])continue;
                    reverse=i;pads[i]=flipped;remaining-=2;break;
                }
            }
            for(int k=0;remaining>0&&k<15;k++){
                int i=(cue+k*7)%15;
                if(i==reverse||pads[i]==0)continue;
                pads[i]=RotatePipe(RotatePipe(RotatePipe(pads[i])));
                remaining--;
            }
            FlowInk();
        }

        void FlowInk(){
            // Flood real reciprocal connections from the inlet. A detached
            // branch and two outlets reached on different turns never count.
            wet=(pads[source]&West)!=0?1<<source:0;
            int frontier=wet;
            while(frontier!=0){
                int i=0;
                while((frontier&(1<<i))==0)i++;
                frontier^=1<<i;
                wet|=1<<i;
                int v=pads[i];
                if(i>=5&&(v&North)!=0&&(pads[i-5]&South)!=0)frontier|=1<<(i-5);
                if(i<10&&(v&South)!=0&&(pads[i+5]&North)!=0)frontier|=1<<(i+5);
                if(i%5>0&&(v&West)!=0&&(pads[i-1]&East)!=0)frontier|=1<<(i-1);
                if(i%5<4&&(v&East)!=0&&(pads[i+1]&West)!=0)frontier|=1<<(i+1);
                frontier&=~wet;
            }
            starsLit=0;
            for(int i=4;i<15;i+=5)
                if((pads[i]&East)!=0)starsLit|=wet&stars&(1<<i);
        }
    }
}
