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
        public readonly Lineage Previous;
        public readonly int Stage, Family, Echo, Main, Second;
        public readonly int Stance, Crest, Mantle, Hue, Iris;
        public readonly int Frame, Antenna, Tail, Edge, Mark, Spread, Side, Bend;
        public readonly int CatchStyle, Curve, Cheek, Warm;
        public readonly int[] Weights;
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

        // Save the resolved form alongside its training totals. Restoring a
        // previous stage must never roll new traits, even after Grow changes.
        public const int RecipeSize = 25;
        public int[] Freeze() => new[] {
            1, Echo, Main, Second, Stance, Crest, Mantle, Hue, Iris, Frame,
            Antenna, Tail, Edge, Mark, Spread, Side, Bend, CatchStyle, Curve,
            Cheek, Warm, Weights[0], Weights[1], Weights[2], Weights[3]
        };

        internal Lineage(string seed, int stage, int family, long[] total, int[] recipe, Lineage previous=null)
        {
            CheckSeed(seed);
            if (recipe == null || recipe.Length != RecipeSize || total == null || total.Length != 4 ||
                Array.Exists(total, n => n < 0) || (uint)stage > 9 || (uint)family >= Keys.Length)
                throw new ArgumentException("Invalid saved form.");
            if (recipe[0] != 1) throw new NotSupportedException("Unknown form version.");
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
        }

        Lineage(string seed)
        {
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
        {
            if (Stage >= 9) throw new InvalidOperationException("Already at E9.");
            if (total == null || total.Length != 4) throw new ArgumentException("Expected four scores.", nameof(total));
            if (care == null || care.Length != 8 || Array.Exists(care, n => n < 0))
                throw new ArgumentException("Expected eight non-negative care counts.", nameof(care));
            return new Lineage(this, total, care);
        }

        // Round once, half up. Products can exceed Int64 even when all counters fit.
        static int Rounded(BigInteger n, BigInteger d) => (int)((2 * n + d) / (2 * d));

        Lineage(Lineage old, long[] total, long[] care)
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
            }
        }
    }
}
