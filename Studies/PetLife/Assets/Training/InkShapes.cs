using UnityEngine;
using static UnityEngine.Mathf;

namespace AlienPet.Abyss
{
    internal sealed partial class PetExercise
    {
        // A lobe occupies a subset of the 25 nodes of a glass stencil.
        // The anchor can never be detached, even on a rapid backstroke.
        const int Anchor=12;
        const int FullGrid=(1<<25)-1;
        const int LeftEdge=1|(1<<5)|(1<<10)|(1<<15)|(1<<20);
        const int RightEdge=LeftEdge<<4;
        const int CellSize=52;
        int cells, pattern, lastCell, badCell;
        float warn;
        bool erase,drawing;
        bool Bridge=>kind==ActionKind.Bridge;
        int Root=>Bridge?10:Anchor;
        bool Mirrorable=>!Bridge && level>=2;

        static int Mask(params int[] nodes){
            int v=0;
            foreach(int id in nodes)v|=1<<id;
            return v;
        }
        static int NextTo(int v){
            return ((v>>5)|(v<<5)|((v&~LeftEdge)>>1)|((v&~RightEdge)<<1))&FullGrid;
        }
        static bool Connected(int v){
            int set=v&-v;
            while(true){
                int next=set|(NextTo(set)&v);
                if(next==set)return v==set;
                set=next;
            }
        }
        static int Turn(int v,bool mirror=false){
            int result=0;
            for(int i=0;i<25;i++)if((v&(1<<i))!=0){
                int x=i%5,y=i/5;
                result|=1<<(mirror?y*5+4-x:x*5+4-y);
            }
            return result;
        }

        // The first card in each lesson uses its original silhouettes. Every
        // longer arm starts from an occupied neighbour of the 5 by 5 grid.
        static readonly int[] InitialStencils={
            Mask(12,13,14), Mask(12,7,17,18), Mask(12,11,13,7,2),
            Mask(12,13,11,16,8,9), Mask(12,7,6,17,18,19),
            Mask(12,7,6,11,13,18,19), Mask(12,11,10,5,17,18,13,14),
            Mask(12,17,16,21,7,8,3,4), Mask(12,11,13,14,7,2,17,22,21),
            Mask(12,7,6,8,9,11,16,17,22)
        };
        static readonly int[] InitialSpans={
            Mask(10,11,12,13,14), Mask(10,11,6,7,8,13,14),
            Mask(10,15,16,17,12,13,14), Mask(10,5,6,7,12,17,18,19,14)
        };
        static readonly int[][] Stencils={
            new[]{12,13,14,9,4,8,17,16,11,6,1,0,21,20,22},
            new[]{12,7,6,8,3,11,16,17,22,23,24,19,14,9,5},
            new[]{12,11,16,17,22,23,13,8,9,4,15,10,5,6,7},
            new[]{12,7,2,17,18,11,10,5,0,23,24,19,14,9,4},
            new[]{12,17,22,13,11,8,6,3,1,14,10,9,5,23,21},
            new[]{12,7,6,1,0,17,18,23,24,11,13,16,8,9,15}
        };
        static readonly int[][] Spans={
            new[]{Mask(10,11,12,7,8,9,14),Mask(10,11,6,7,8,9,14),Mask(10,11,6,7,8,13,14)},
            new[]{Mask(10,11,12,7,2,3,4,9,14),Mask(10,11,6,1,2,3,8,9,14),Mask(10,5,0,1,2,7,8,9,14)},
            new[]{Mask(10,5,0,1,2,7,12,17,18,19,14)},
            new[]{Mask(10,5,0,1,2,7,12,17,22,23,24,19,14)}
        };

        int BridgePattern(){
            if(rank==0)return InitialSpans[round%4];
            // Longer, single-path detours leave the two shore anchors intact.
            // Living Bridge has three spans. Ink Circuit has two.
            int tier=level==4 ? (rank==4 ? Step+1:(rank+Step-1)/2) :
                Step==0 ? rank/2 : Max(1,rank-1);
            var deck=Spans[tier];
            int shape=deck[cue%deck.Length];
            if((cue/2)%2!=0)shape=Turn(shape,true);
            if(((cleared&1)+Step)%2!=0){
                // Reflect the route across its horizontal centre line.
                shape=Turn(Turn(Turn(shape)),true);
            }
            return shape;
        }

        int StencilPattern(bool echo){
            if(rank==0){
                int key=level==0?round:(round+2*level)%7+3;
                int source=InitialStencils[key];
                for(int i=0;i<(level%4);i++)source=Turn(source);
                return source;
            }
            // Keep the volume increasing per checkpoint. Echo carries the
            // previous ink forward, pruning one branch to sprout two new tips.
            int index=echo?cue-7:cue;
            var path=Stencils[index%Stencils.Length];
            int length=(level==0?3:7)+rank+round;
            int shape=0;
            int count=echo?length-2:length;
            for(int i=0;i<count;i++)shape|=1<<path[i];
            if(echo){
                for(int i=0;i<2;i++){
                    int open=NextTo(shape)&~(shape|(1<<path[count]));
                    shape|=open&-open;
                }
            }
            if((index/4)%2==1)shape=Turn(shape,true);
            for(int i=0;i<index%4;i++)shape=Turn(shape);
            return shape;
        }

        void SetPattern(){
            bool echo=level==3 && round%2!=0;
            bool reflected=echo && rank!=0 && cells!=pattern;
            if(!echo)cells=1<<Root;
            drawing=false;
            lastCell=badCell=-1;
            warn=0;
            pattern=Bridge ? BridgePattern():StencilPattern(echo);
            if(reflected)pattern=Turn(pattern,true);
        }
        static float CellX(int i)=>91+i%5*CellSize;
        static float CellY(int i)=>260+i/5*CellSize;
        static int CellAt(PetTouch p){
            if(!p.In(65,234,260,260))return -1;
            return Min(4,(int)(p.X-65)/CellSize)+5*Min(4,(int)(p.Y-234)/CellSize);
        }
        bool CanShape(PetTouch p){
            int i=CellAt(p);
            if(i>=0)return ((cells|NextTo(cells))&(1<<i))!=0;
            return cells!=(1<<Root) && p.In(126,543,246,78);
        }

        void CheckGate(){
            if(cells==pattern || (Mirrorable && Turn(cells,true)==pattern))
                Resolve(true,Bridge?"Safe across!":"A perfect fit!",Bridge?1.15f:.61f);
        }
        void TraceCell(int id){
            int bit=1<<id;
            lastCell=id;
            if(id==Root || ((cells&bit)!=0)!=erase)return;
            if(erase?!Connected(cells^bit):(NextTo(cells)&bit)==0){
                if(t>=warn)consecutiveMisses++;
                warn=t+.57f;
                badCell=id;
                return;
            }
            cells^=bit;
            CheckGate();
        }

        void ShapeInput(PetTouch p){
            if(!pressed)return;
            int i=CellAt(p);
            if(p.Down){
                lastCell=-1;
                if(i<0){
                    if(Bridge || p.X>249)cells=1<<Root;
                    else cells=Turn(cells);
                    pressed=false;
                    CheckGate();
                    return;
                }
                // A filled node can be either a handle for extending the
                // body, or the beginning of a backstroke. Defer to direction.
                erase=false;
                drawing=(cells&(1<<i))==0;
                lastCell=i;
                if(drawing)TraceCell(i);
            }
            if(i>=0 && i!=lastCell && (p.Held || p.Up)){
                if(!drawing){
                    erase=(cells&(1<<i))!=0 && lastCell!=Root;
                    drawing=true;
                }
                // Fill skipped cells along a swipe, including a crossing in a
                // single 15 Hz frame. Diagonals never create split islands.
                if(lastCell>=0 && (lastCell/5==i/5 || lastCell%5==i%5)){
                    int step=(i>lastCell?1:-1)*(i/5==lastCell/5?1:5);
                    while(pressed && lastCell!=i){
                        int next=lastCell+step;
                        if(erase){TraceCell(lastCell);lastCell=next;}
                        else TraceCell(next);
                    }
                }else if(erase){TraceCell(lastCell);lastCell=i;}
                else TraceCell(i);
            }
            if(p.Up){
                if(!drawing && i==lastCell){erase=true;TraceCell(i);}
                pressed=false;
            }
        }

        PetTouch ShapeDemo(bool alternateInput){
            if(pressed)return Touch(CellX(lastCell),CellY(lastCell),true);
            int goal=alternateInput && Mirrorable?Turn(pattern,true):pattern;
            if((cells&~goal)!=0)return Touch(315,579,false);
            int candidates=goal&~cells&NextTo(cells);
            for(int i=0;i<25;i++)if((candidates&(1<<i))!=0)
                return Touch(CellX(i),CellY(i),false);
            return default;
        }

        void ShapePose(){
            Scale=.4f;
            X=69;Y=621;
            Tilt=pressed?11:4;
            Stretch=1+(pressed?.09f:0)+.15f*Kick;
        }

        void BridgePearl(out float x,out float y){
            // The bridge templates are single, non-branching paths.
            int left=pattern^(1<<Root),segments=2;
            for(int mask=left;mask!=0;mask&=mask-1)segments++;
            float f=Transition*segments;
            int node=Root;
            x=43;y=348;
            for(int n=0;n<segments;n++){
                float u=CellX(node),v=CellY(node)-12;
                if(n+1==segments){u=346;v=360;}
                if(f<1){x=Lerp(x,u,f);y=Lerp(y,v,f);return;}
                x=u;y=v;f--;
                int next=NextTo(1<<node)&left;
                for(int i=0;i<25;i++)if((next&(1<<i))!=0){node=i;left^=1<<i;break;}
            }
        }
    }
}
