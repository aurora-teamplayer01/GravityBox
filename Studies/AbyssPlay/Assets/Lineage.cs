using System;
using System.Numerics;
using System.Security.Cryptography;
using System.Text;

namespace AlienPet.Abyss
{
    // Pure appearance snapshot. Construct only on hatch/evolution, never per frame.
    // Training order is strength, agility, creativity, endurance throughout.
    internal sealed class Lineage
    {
        static readonly string[] Keys = { "M", "L", "S", "B", "ML", "MS", "MB", "LS", "LB", "SB", "X" };
        static readonly int[,] Pairs = { {0,4,5,6}, {4,1,7,8}, {5,7,2,9}, {6,8,9,3} };

        public readonly string Seed;
        // Album order supplies this link on restore. No additional save fields.
        public Lineage Previous { get; private set; }
        public int Stage { get; private set; }
        public bool Classic { get; private set; }
        internal bool PlayCoat { get; private set; }
        Lineage appearance;
        public readonly int Family, Echo, Main, Second;
        public const int LastPetStage=10;

        // Progression and frozen recipes count molts. The shared body generator
        // still has ten growth grades (0..9). Give it a separate, immutable
        // view, so the extra newborn never shifts a species roll or save key.
        internal Lineage PetBody(){
            if(PlayCoat)return this;
            if(appearance!=null)return appearance;
            var body=Stage==1 ? new Lineage(Seed,true,this) : (Lineage)MemberwiseClone();
            body.PlayCoat=true;
            body.Classic=Stage==0;
            body.Stage=Math.Max(0,Stage-1);
            body.Previous=Stage>1 ? Previous?.PetBody() : null;
            return appearance=body;
        }
        public readonly int Stance, Crest, Mantle, Hue, Iris;
        public readonly int Frame, Antenna, Tail, Edge, Mark, Spread, Side, Bend;
        public readonly int CatchStyle, Curve, Cheek, Warm;
        // Pet Life alone opts in. The lab study and existing album pages keep
        // their original body plans, including on the first load after an update.
        public readonly int Species=-1, Hybrid=-1, Mutation, MemoryToy=-1;
        // Recipe v3. Store observations once per molt, independent of the live bars.
        // Each of the four intensities is also used by presentation and behaviour.
        readonly int[] history, resonance;
        public int CareKind { get; private set; } = -1;
        public int CareBond { get; private set; }
        public int CareLevel(int i)=>history==null?50:history[i];
        public int Resonance(int i)=>resonance==null?50:resonance[i];
        readonly bool pet;
        public readonly int[] Weights;
        // Hue and Mark are rolled at birth. Use the frozen training recipe for
        // the palette, including a personal preference when scores tie exactly.
        internal float AccentDegrees {
            get {
                int lead=Main;
                if(Weights[Main]==Weights[Second]){
                    lead=Mark%4;
                    while(Weights[lead]<Weights[Main])lead=(lead+1)%4;
                }
                float centre=lead switch {0=>9f,1=>170f,2=>282f,_=>47f};
                float mix=(Weights[(lead+1)%4]-Weights[(lead+3)%4])*.0018f;
                return (360f+centre+Hue*.78f+mix+(Warm-50)*.08f)%360f;
            }
        }
        readonly long[] totals;
        public long[] Total => (long[])totals.Clone();

        static void CheckSeed(string seed)
        {
            if (seed == null || seed.Length != 32 ||
                !Array.TrueForAll(seed.ToCharArray(), c => c >= '0' && c <= '9' || c >= 'a' && c <= 'f'))
                throw new ArgumentException("Expected a 128-bit hatch key in lowercase hexadecimal.", nameof(seed));
        }

        public static Lineage Birth(string seed)
        {
            CheckSeed(seed);
            return new Lineage(seed);
        }

        public static Lineage HatchPet(string seed)
        {
            CheckSeed(seed);
            return new Lineage(seed, true);
        }

        // Save the resolved form alongside its training totals. Restoring a
        // previous stage must never roll new traits, even after Grow changes.
        public const int RecipeSize = 25, PetRecipeSize = RecipeSize+4, CareRecipeSize=PetRecipeSize+4;
        public int[] Freeze()
        {
            int[] recipe = {
                1, Echo, Main, Second, Stance, Crest, Mantle, Hue, Iris, Frame,
                Antenna, Tail, Edge, Mark, Spread, Side, Bend, CatchStyle, Curve,
                Cheek, Warm, Weights[0], Weights[1], Weights[2], Weights[3]
            };
            if (!pet) return recipe;
            Array.Resize(ref recipe, history==null ? PetRecipeSize : CareRecipeSize);
            recipe[0]=history==null?2:3;
            recipe[25]=Species; recipe[26]=Hybrid; recipe[27]=Mutation; recipe[28]=MemoryToy;
            history?.CopyTo(recipe,PetRecipeSize);
            return recipe;
        }

        internal Lineage(string seed, int stage, int family, long[] total, int[] recipe, Lineage previous=null)
        {
            CheckSeed(seed);
            if (recipe == null || recipe.Length == 0 || total == null || total.Length != 4 ||
                Array.Exists(total, n => n < 0) || (uint)stage > LastPetStage || (uint)family >= Keys.Length)
                throw new ArgumentException("Invalid saved form.");
            bool imprinted=recipe[0]==3;
            pet = recipe[0]==2 || imprinted;
            if(!pet && stage>9)throw new ArgumentException("Invalid study grade.");
            if (!pet && recipe[0]!=1) throw new NotSupportedException("Unknown form version.");
            if (imprinted && stage==0 || recipe.Length != (imprinted ? CareRecipeSize : pet ? PetRecipeSize : RecipeSize))
                throw new ArgumentException("Invalid saved recipe length.");
            if(previous!=null && (previous.Stage+1!=stage || previous.Seed!=seed))
                throw new ArgumentException("Invalid album order.");
            Previous=previous;
            Seed = seed; Stage = stage; Family = family;
            totals = (long[])total.Clone();
            int Field(int index, int max, int min = 0)
            {
                int value = recipe[index];
                if (value < min || value > max) throw new ArgumentException("Invalid trait in saved form.");
                return value;
            }
            Echo = stage == 0 ? Field(1, -1, -1) : Field(1, 10);
            Main = Field(2, 3); Second = Field(3, 3);
            Stance = Field(4, 3); Crest = Field(5, 4); Mantle = Field(6, 3);
            Hue = Field(7, 15, -15); Iris = Field(8, 3); Frame = Field(9, 3);
            Antenna = Field(10, 4); Tail = Field(11, 4); Edge = Field(12, 3);
            Mark = Field(13, 15); Spread = Field(14, 18, -18); Side = Field(15, 8, -8);
            Bend = Field(16, 15, -15); CatchStyle = Field(17, 1); Curve = Field(18, 1);
            Cheek = Field(19, 1); Warm = Field(20, 100);
            Weights = new[] { Field(21, 10000), Field(22, 10000), Field(23, 10000), Field(24, 10000) };
            int sum = Weights[0] + Weights[1] + Weights[2] + Weights[3];
            if (Main == Second || Math.Abs(sum - 10000) > 2)
                throw new ArgumentException("Invalid training weights in saved form.");
            if (pet)
            {
                Species = stage==0 ? Field(25,-1,-1) : Field(25,11);
                Hybrid = stage<6 ? Field(26,-1,-1) : Field(26,3);
                Mutation = Field(27,stage<5 ? 0 : 6);
                MemoryToy = Field(28,stage==0 ? -1 : 8,-1);
                if (Hybrid>=0 && Hybrid==Discipline[Species] ||
                    previous!=null && previous.pet &&
                    (stage>2 && Species!=previous.Species || stage>6 && Hybrid!=previous.Hybrid ||
                     Mutation!=previous.Mutation && (previous.Mutation!=0 || stage!=5 && stage!=8)))
                    throw new ArgumentException("Inconsistent inherited traits.");
                if(imprinted){
                    history=new[]{Field(29,100),Field(30,100),Field(31,100),Field(32,100)};
                    resonance=ImprintV3();
                }
            }
        }

        Lineage(string seed, bool pet=false, Lineage firstMolt=null)
        {
            this.pet = pet;
            if(firstMolt!=null){
                history=firstMolt.history;
                resonance=firstMolt.resonance;
                CareKind=firstMolt.CareKind;
                CareBond=firstMolt.CareBond;
                MemoryToy=firstMolt.MemoryToy;
            }
            Seed = seed;
            Stage = 0; Family = 10; Echo = -1; Main = 0; Second = 1;
            totals = new long[4];
            Weights = new[] { 2500, 2500, 2500, 2500 };
            Warm = 50;
            using (var hash = SHA256.Create())
            {
                Hue = Pick(hash, "hue", 31)-15;
                Iris = Pick(hash, "iris", 4);
                Stance = Pick(hash, "stance", 4);
                Crest = Pick(hash, "crest", 5);
                Mantle = Pick(hash, "mantle", 4);
                Frame = Pick(hash, "frame", 4);
                Antenna = Pick(hash, "antenna", 5);
                Tail = Pick(hash, "tail", 5);
                Mark = Pick(hash, "mark", 16);
                Spread = Pick(hash, "spread", 37) - 18;
                Side = Pick(hash, "side", 17) - 8;
                Bend = Pick(hash, "bend", 31) - 15;
                Edge = Pick(hash, "edge/X", 4);
                CatchStyle = Pick(hash, "catch", 2);
                Curve = Pick(hash, "curve", 2);
                Cheek = Pick(hash, "cheek", 2);
            }
        }

        // Independent SHA-256 streams match PLANS/pet-life/genome.cjs, including byte order.
        int Pick(SHA256 hash, string tag, int count)
        {
            var bytes = hash.ComputeHash(Encoding.ASCII.GetBytes("pet1/" + Seed + "/" + tag));
            uint value = ((uint)bytes[0] << 24) | ((uint)bytes[1] << 16) | ((uint)bytes[2] << 8) | bytes[3];
            return (int)(value % count);
        }

        // Call after the progression gate. Total is cumulative. Care is for this period only:
        // sun, sleep, high toss, low toss, distant food, nearby food, swirls, strokes.
        public Lineage Grow(long[] total, long[] care)
            => Next(total,care,null);

        public Lineage GrowPet(long[] totals, long[] care, int[] toys)
            => GrowPetCore(totals,care,toys,null);

        public Lineage GrowPet(long[] totals, long[] care, int[] toys, int[] averages)
        {
            if(averages==null || averages.Length!=4 || Array.Exists(averages,n=>(uint)n>100))
                throw new ArgumentException("Expected four average needs in [0,100].",nameof(averages));
            return GrowPetCore(totals,care,toys,(int[])averages.Clone());
        }

        Lineage GrowPetCore(long[] totals,long[] care,int[] toys,int[] averages)
        {
            if (toys==null || toys.Length!=9 || Array.Exists(toys, n=>n<0))
                throw new ArgumentException("Expected nine non-negative play counts.", nameof(toys));
            return Next(totals,care,toys,averages);
        }

        Lineage Next(long[] total, long[] care, int[] toys,int[] averages=null)
        {
            if (Stage >= (toys==null ? 9 : LastPetStage)) throw new InvalidOperationException("Already fully evolved.");
            if (total == null || total.Length != 4) throw new ArgumentException("Expected four scores.", nameof(total));
            if (care == null || care.Length != 8 || Array.Exists(care, n => n < 0))
                throw new ArgumentException("Expected eight non-negative care counts.", nameof(care));
            return new Lineage(this, total, care, toys,averages);
        }

        // Frozen v3 mapping. The leading care habit selects the anatomy; near
        // ties get the opal crest instead of winning by array order. Training
        // (strength, creativity, endurance, agility) shapes its expression.
        int[] ImprintV3()
        {
            int best=-1,runner=-1,lead=-1,sum=0;
            int[] result=new int[4];
            using(var hash=SHA256.Create()){
                for(int i=0;i<4;i++){
                    int value=history[i];sum+=value;
                    if(value>best){runner=best;best=value;lead=i;}
                    else runner=Math.Max(runner,value);
                    int sport=i==0?0:i==1?2:i==2?3:1;
                    int training=(Weights[sport]+50)/100;
                    int gene=Pick(hash,"care/innate/"+i,101);
                    int accent=Pick(hash,"care/accent/"+Stage+"/"+i,101);
                    result[i]=(45*training+30*value+20*gene+5*accent+50)/100;
                }
            }
            CareKind=best-runner>=6 ? lead : 4;
            CareBond=(sum+2)/4;
            return result;
        }

        // Titan, Leviathan, Eclipse, Kraken, Mantis, Behemoth, Spectre,
        // Stag, Watcher, Manta, Hydra, Swarm. Stable indices in recipe v2.
        static readonly int[,] SpeciesBySport = { {0,4,5}, {1,7,9}, {2,3,8}, {6,10,11} };
        static readonly int[] Discipline = {0,1,2,2,0,0,3,1,2,1,3,3};
        internal int SpeciesSkill => Species<0 || Stage<2 ? -1 : Discipline[Species];

        // Compare gains since an earlier molt. Sample only the tied sports:
        // starting at a random index then scanning would favour a candidate
        // that follows a long run of lower-scoring neighbours.
        int Strongest(SHA256 hash, Lineage from, int exclude=-1)
        {
            int[] tied=new int[4];
            int count=0;
            long high=-1;
            for (int sport=0; sport<4; sport++)
            {
                if (sport==exclude) continue;
                long gain=totals[sport]-(from?.totals[sport]??0);
                if (gain>high) { high=gain; count=0; }
                if (gain==high) tied[count++]=sport;
            }
            return tied[count==1 ? 0 : Pick(hash,exclude<0 ? "branch/tie" : "hybrid/tie",count)];
        }

        Lineage AtOrAfter(int stage)
        {
            var page=this;
            while (page.Stage>stage && page.Previous!=null) page=page.Previous;
            return page;
        }

        int ResolveSpecies(SHA256 hash)
        {
            if (Stage>2 && Previous.Species>=0) return Previous.Species;
            // The guided opening awards exactly [1,2,1,1] before a player can
            // choose any sport. E1 hints at natural affinity. E2 fixes the body
            // plan from the first free training period. For older saves consult
            // the same two pages without changing those memories.
            var early=AtOrAfter(2);
            var before=early.Previous;
            var score=early.totals;
            bool guided=early.Stage==1 && score[0]==1 && score[1]==2 && score[2]==1 && score[3]==1;
            int sport=guided ? Pick(hash,"sport",4) : early.Strongest(hash,before);
            var habit=before!=null && before.Stage==1 ? before : early;
            int branch=(Pick(hash,"branch",3)+habit.CatchStyle+2*habit.Curve+habit.Cheek)%3;
            return SpeciesBySport[sport,branch];
        }

        int ResolveMutation(SHA256 hash)
        {
            if (Previous.Mutation!=0) return Previous.Mutation;
            if (Stage!=5 && Stage!=8) return 0;
            // Two independent chances fixed at hatch. A reload, interrupted
            // animation, later toy choice or alternate OS cannot reroll them.
            int roll=Pick(hash,Stage==5 ? "mutation/5" : "mutation/8",10000);
            if (roll>=(Stage==5 ? 700 : 500)) return 0;
            int trait=Pick(hash,"mutation/type",6);
            return 1+(trait+Species+Math.Max(0,MemoryToy)+(Warm>50 ? 1 : 0))%6;
        }

        // Round once, half up. Products can exceed Int64 even when all counters fit.
        static int Rounded(BigInteger n, BigInteger d) => (int)((2 * n + d) / (2 * d));

        Lineage(Lineage old, long[] total, long[] care, int[] toys,int[] averages)
        {
            Previous=old; Seed = old.Seed; Stage = old.Stage + 1; Echo = old.Family;
            Hue=old.Hue; Iris=old.Iris;
            Stance = old.Stance; Crest = old.Crest; Mantle = old.Mantle;
            Frame = old.Frame; Antenna = old.Antenna; Tail = old.Tail; Mark = old.Mark;
            Spread = old.Spread; Side = old.Side; Bend = old.Bend;
            totals = (long[])total.Clone();
            var delta = new long[4];
            BigInteger lifetime = 0, fresh = 0;
            for (int i = 0; i < 4; i++)
            {
                if (totals[i] < old.totals[i]) throw new ArgumentException("Scores cannot decrease.", nameof(total));
                delta[i] = totals[i] - old.totals[i];
                lifetime += totals[i]; fresh += delta[i];
            }
            if (fresh.IsZero) throw new ArgumentException("Evolution needs new training.", nameof(total));
            Weights = new int[4];
            for (int i = 0; i < 4; i++)
                Weights[i] = Rounded(3500 * fresh * totals[i] + 6500 * lifetime * delta[i], lifetime * fresh);
            int[] rank = { 0, 1, 2, 3 };
            Array.Sort(rank, (a, b) => Weights[a] != Weights[b] ? Weights[b].CompareTo(Weights[a]) :
                delta[a] != delta[b] ? delta[b].CompareTo(delta[a]) : a.CompareTo(b));
            Main = rank[0]; Second = rank[1];
            Family = Weights[Main] - Weights[rank[3]] <= 1000 ? 10 :
                Weights[Second] >= 2800 && Weights[Main] - Weights[Second] <= 1400 ? Pairs[Main, Second] : Main;

            Warm = Rounded(100 * ((BigInteger)care[0] + 10), (BigInteger)care[0] + care[1] + 20);
            using (var hash = SHA256.Create())
            {
                // No samples use the innate preference. An actual tied vote preserves the last habit.
                int Habit(int i, int previous, string tag) => care[i] != care[i+1] ?
                    (care[i] > care[i+1] ? 1 : 0) : care[i] == 0 ? Pick(hash, tag, 2) : previous;
                Edge = Pick(hash, "edge/" + Keys[Family], 4);
                CatchStyle = Habit(2, old.CatchStyle, "catch");
                Cheek = Habit(4, old.Cheek, "cheek");
                Curve = Habit(6, old.Curve, "curve");
                pet=toys!=null;
                if (pet)
                {
                    MemoryToy=old.MemoryToy;
                    for (int i=0; i<toys.Length; i++)
                        if (toys[i]>0 && (MemoryToy<0 || toys[i]>toys[MemoryToy])) MemoryToy=i;
                    Species=ResolveSpecies(hash);
                    // Only count cross-training between E2 and E6. The acquired
                    // secondary anatomy then remains recognizable through E9.
                    if (Stage>=6) Hybrid=old.Hybrid>=0 ? old.Hybrid :
                        AtOrAfter(6).Strongest(hash,AtOrAfter(2),Discipline[Species]);
                    Mutation=ResolveMutation(hash);
                }
            }
            history=averages;
            if(history!=null)resonance=ImprintV3();
        }
    }
}
