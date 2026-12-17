using System;

namespace AlienPet.Abyss
{
    internal sealed partial class PetExercise
    {
        // Read the actual cards, joints and sockets. A new seed with the same
        // layout does not count as a new puzzle.
        int LabSignature(){
            int key=(int)lab*31+slot;
            for(int i=0;i<padCount;i++)key=unchecked(key*31+pads[i]);
            if(Puzzle&&!PipeLab&&lab!=LabRule.Memory)
                for(int i=0;i<codeSize;i++)key=unchecked(key*31+code[i]);
            return key;
        }
        internal bool ProofPuzzle(){
            if(!Puzzle)return true;
            if(StampWidth<48||StampHeight<48)return false;
            for(int i=0;i<padCount;i++){
                if(PipeLab&&pads[i]==0)continue;
                if(lab==LabRule.Memory&&(matched&(1<<i))!=0)continue;
                if(PadUnder(Touch(PadXAt(i),PadYAt(i),false))!=i)return false;
                if(lab==LabRule.Memory){
                    int copies=0;
                    for(int j=0;j<padCount;j++)if(pads[i]==pads[j])copies++;
                    if(copies!=2)return false;
                }
            }
            if(PipeLab){
                // A tree with no dead ends except inlet and outlets makes
                // every joint essential. No bypass can lower the tap count.
                int tiles=0,ports=0;
                for(int i=0;i<15;i++)if(pads[i]!=0){
                    tiles++;
                    int n=0;
                    for(int v=Joints(i);v!=0;v&=v-1)n++;
                    if(n<2)return false;
                    ports+=n;
                }
                return starsLit!=stars && ports==2*tiles+(lab==LabRule.Twin?1:0);
            }
            if(lab==LabRule.Pattern && code[(slot+codeSize/2)%codeSize]!=StampGoal)return false;
            return true;
        }

        // The replay uses exactly one down and up for every player choice.
        // It never edits the deck, rotates a pipe or changes the active slot.
        PetTouch ShapeDemo(bool reverse){
            if(pressed){
                bool up=t-stamped>=.085f;
                if(up&&reverse&&!PipeLab&&lab!=LabRule.Memory)return Touch(CodeX(slot),278,true);
                return Touch(PadXAt(pick),PadYAt(pick),up);
            }
            for(int j=0;j<padCount;j++){
                int i=reverse?padCount-1-j:j;
                if(PipeLab){
                    if(pads[i]==0||pads[i]==Joints(i))continue;
                }else if(lab==LabRule.Memory){
                    if((matched&(1<<i))!=0||i==turned||(turned>=0&&pads[i]!=pads[turned]))continue;
                }else if(pads[i]!=StampGoal)continue;
                return Touch(PadXAt(i),PadYAt(i),false);
            }
            return default;
        }
    }

    internal static partial class PetExerciseProof
    {
        static int ProofMoves(int lesson,int clears){
            int rank=Math.Min(4,clears);
            switch(lesson){
                case 0:return 3;
                case 1:return 4;
                case 2:return 6+2*(rank/2);
                case 3:return 7+rank;
                case 4:return 9+rank;
                case 5:return 12+rank;
                default:return 17+5*(rank/2);
            }
        }
        static void CheckPuzzles(){
            const float dt=1/30f;
            for(int rank=0;rank<=4;rank++)
                for(int l=1;l<7;l++)Require(ProofMoves(l,rank)>ProofMoves(l-1,rank),"puzzle action ramp");
            var stamp=new PetExercise(2,0);
            var pick=stamp.Demo(dt);
            stamp.Draw(null,dt,pick,false,Accept);
            stamp.Cancel();
            stamp.Draw(null,dt,Up(pick.X,pick.Y),false,Accept);
            Require(stamp.Progress==0&&stamp.Misses==0,"orphan stamp release");
            float miss=pick.X==195?97:195;
            stamp.Draw(null,dt,Down(miss,pick.Y),false,Accept);
            stamp.Draw(null,dt,Up(miss,pick.Y),false,Accept);
            Require(stamp.Progress==0&&stamp.Misses==1,"wrong silhouette");
            var echo=new PetExercise(2,3);
            int charges=0;
            Func<bool> debit=()=>{charges++;return true;};
            echo.Draw(null,dt,Down(195,278),false,debit);
            Require(charges==0,"review spent energy");
            var key=echo.Demo(dt);
            echo.Draw(null,dt,key,false,debit);
            echo.Draw(null,dt,Up(key.X,key.Y),false,debit);
            echo.Draw(null,dt,Down(195,278),false,debit);
            echo.Draw(null,dt,Up(195,278),false,debit);
            Require(charges==1&&echo.Progress==0,"review changed the code");
            var pipe=new PetExercise(2,5);
            var pad=pipe.Demo(dt);
            pipe.Draw(null,dt,pad,false,Accept);
            for(int i=0;i<30;i++)pipe.Draw(null,dt,new PetTouch{X=320,Y=350,Held=true},false,Accept);
            pipe.Draw(null,dt,Up(pad.X,pad.Y),false,Accept);
            Require(pipe.Progress==0,"one drag solved multiple valves");
        }
    }
}
