namespace AlienPet.Abyss
{
    // Derived once from a frozen album entry. No live stats, dice rolls, visual
    // quality switches or mutable history are needed to reconstruct a specimen.
    internal readonly struct PetAnatomy
    {
        public readonly int Build, Arms, Antlers, Gills, Plumes, Spines, Eyes;
        public readonly bool Feelers, Tails;
        public int ExtraEyes => Eyes>2 ? Eyes-2 : 0;
        public int Shape => ((((Build*4+Arms)*4+Antlers)*4+Gills)*5+Plumes)*4+Spines;
        public int Features => (Arms>0?1:0)+(Antlers>0?1:0)+(Gills>0?1:0)+(Plumes>0?1:0)+(Spines>0?1:0);

        // The training family is still used for behaviour, colour and scoring.
        // Blood relatives can express different silhouettes in that family.
        static readonly int[,] Related={
            {0,0,5,6,4}, {1,1,4,7,8}, {2,2,5,7,10}, {3,3,6,8,9},
            {4,4,0,1,6}, {5,5,2,0,10}, {6,6,0,3,5}, {7,7,1,2,4},
            {8,8,1,3,7}, {9,9,2,3,8}, {10,10,4,7,9}
        };
        const int Bare=0, Feet=1, Rack=2, Fan=3, Wing=4, Quill=5;
        // The first stroke defines the outline. Heavy fists, an armoured shell
        // and tall claws can carry a silhouette without any external organ.
        static readonly int[,] Signature={
            {Bare,Bare,Rack,Quill,Wing}, {Fan,Wing,Wing,Quill,Rack},
            {Feet,Feet,Fan,Quill,Wing}, {Bare,Bare,Fan,Rack,Wing},
            {Rack,Rack,Rack,Fan,Quill}, {Bare,Bare,Rack,Fan,Wing},
            {Bare,Rack,Quill,Bare,Wing}, {Wing,Wing,Fan,Rack,Quill},
            {Fan,Fan,Rack,Wing,Quill}, {Feet,Fan,Bare,Rack,Wing},
            {Wing,Feet,Rack,Fan,Quill}
        };

        // One growing animal. Trace the permanent frame back to E1, the first
        // bud to E2, and an optional cross-trait back to its appearance at E6.
        // Read only completed pages. Replaying a young animal cannot leak E9.
        public readonly int ReachPercent;
        // Weighted shares laid down one molt at a time. The denominator
        // is fixed across all nine molts, so no later sport erases growth.
        public readonly int Muscle,Stride,Curl,Plate;
        public PetAnatomy(Lineage d){
            Arms=Antlers=Gills=Plumes=Spines=ReachPercent=0;
            Muscle=Stride=Curl=Plate=0;
            Build=-1;Eyes=2;Feelers=true;Tails=false;
            if(d.Stage==0)return;
            var first=d;var bud=d;var cross=d;
            while(true){
                Muscle+=first.Weights[0];Stride+=first.Weights[1];
                Curl+=first.Weights[2];Plate+=first.Weights[3];
                if(first.Previous==null || first.Previous.Stage==0)break;
                first=first.Previous;
                if(first.Stage==2)bud=first;
                if(first.Stage==6)cross=first;
            }
            // Stand up on the first molt and put the second molt's bud clear
            // of the head. Leave room for the full juvenile outline at E3.
            ReachPercent=d.Stage switch {1=>22,2=>35,_=>10+10*d.Stage};
            int blood=d.Mark+7*d.Frame+11*d.Tail+3*d.Mantle;
            int style=d.Antenna+3*d.Stance+7*d.Iris+5*d.Crest+d.Spread+18;
            int route=(style+2*d.Tail+d.Mark)%5;
            Build=Related[first.Family,route];
            int lead=Signature[Build,(blood+2*bud.Edge+bud.Curve+3*bud.CatchStyle)%5];
            int other=Bare;
            int chance=cross.Family<4?26:56;
            int roll=(d.Mark*19+style*11+d.Tail*7+cross.Cheek*13+d.Bend+15)%100;
            if(d.Stage>=6 && lead!=Bare && roll<chance){
                int sport=cross.Family<4?cross.Main:cross.Second;
                int second=sport==0?Rack:sport==1?Fan:sport==2?Feet:Quill;
                if(second==lead || (cross.Family<4 && cross.Main==first.Main)){
                    int early=1+(blood+d.Stance)%3;
                    second=early!=lead?early:1+(early+style%2)%3;
                }
                // Leave space around claws, plates, crowns and gill fans.
                bool freeBase=Build==1||Build==2||Build==7||Build==10;
                if(second==Feet&&!freeBase)second=Rack;
                if(lead==Wing||lead==Quill)second=freeBase?Feet:Bare;
                if(lead==Fan&&second==Quill)second=Rack;
                if(lead==Rack&&second==Quill)second=Fan;
                if(second!=lead)other=second;
            }
            int rank=d.Stage<2?0:d.Stage<5?1:d.Stage<8?2:3;
            int side=d.Stage>=8&&d.Mantle%2==0?2:1;
            int Develop(int site)=>lead==site?rank:other==site?side:0;
            Arms=Develop(Feet);Antlers=Develop(Rack);Gills=Develop(Fan);
            Plumes=Develop(Wing);
            if(d.Stage==9&&Plumes==3&&d.Frame%2==0)Plumes=4;
            Spines=Develop(Quill);

            // A single lens and a pair are complete phenotypes too. Multiple
            // lenses start as a pair and acquire satellites one by one.
            int lens=(d.Iris*13+d.Crest*7+d.Tail*11+d.Mark+3*first.Cheek+2*first.Edge)%23;
            int baseEyes=Build==2||Build==9?1:2;
            Eyes=lens<3?1:lens<7?2:lens>=17?2:baseEyes;
            if(d.Stage>=4 && lens>=17){
                int mutation=lens<20?3:lens<22?4:5;
                Eyes=System.Math.Min(mutation,3+(d.Stage>=6?1:0)+(d.Stage>=9?1:0));
            }
            Feelers=Antlers==0 && Plumes==0 && (d.Stage<2||d.Antenna<=1);
            Tails=d.Stage>=6 && Arms==0 && (Build==1||Build==7||Build==8)
                && d.Tail==4 && Plumes==0;
        }
    }
}
