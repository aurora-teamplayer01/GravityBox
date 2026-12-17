// Run from the repository root:
// csc -nologo -r:System.Numerics.dll -out:/tmp/AbyssLineage.exe Studies/AbyssPlay/Assets/{Lineage,StudyHistory}.cs Tools/Tests/AbyssLineage.cs
// mono /tmp/AbyssLineage.exe
using System;
using System.Collections.Generic;
using System.Linq;
using AlienPet.Abyss;

static class AbyssLineage
{
    const string Seed = "38dc1830447e10b298c00a67dd220238";
    static readonly long[] NoCare = new long[8], Care = {80,20,5,2,4,1,2,5};

    static void Check(bool condition, string test)
    {
        if (!condition) throw new Exception(test);
    }

    static void Reject<T>(Action f) where T : Exception
    {
        try { f(); } catch (T) { return; }
        throw new Exception("Expected " + typeof(T).Name);
    }

    // Published E4 example in PLANS/pet-life/genome.cjs. Reach it incrementally.
    static Lineage E3(string seed) => Lineage.Birth(seed)
        .Grow(new long[]{1,8,1,0}, NoCare)
        .Grow(new long[]{8,28,8,6}, NoCare)
        .Grow(new long[]{20,70,20,15}, NoCare);

    static void ReferenceCases()
    {
        Lineage old = E3(Seed);
        var total = new long[]{30,110,60,25};
        Lineage a = old.Grow(total, Care);
        Check(a.Stage == 4 && a.Family == 7 && a.Echo == 1 && a.Main == 1 && a.Second == 2, "LS after L");
        Check(a.Weights.SequenceEqual(new[]{1117,4311,3533,1039}), "35/65 reference");
        Check(a.Frame == 2 && a.Antenna == 1 && a.Tail == 0 && a.Edge == 1 && a.Mark == 12, "SHA stream tags");
        Check(a.Spread == 18 && a.Side == -1 && a.Bend == -5, "contour ranges");
        Check(a.CatchStyle == 1 && a.Curve == 0 && a.Cheek == 1 && a.Warm == 75, "care A");
        var b = old.Grow(total, new long[]{20,80,1,6,1,4,5,2});
        Check(b.Warm == 25 && b.CatchStyle == 0 && b.Cheek == 0 && b.Curve == 1 &&
            b.Weights.SequenceEqual(a.Weights), "care B");
        var tied = b.Grow(new long[]{31,111,61,26}, new long[]{0,0,1,1,1,1,1,1});
        Check(tied.Warm == 50 && tied.CatchStyle == b.CatchStyle && tied.Cheek == b.Cheek &&
            tied.Curve == b.Curve, "tied votes retain habits");
        Check(old.Grow(new long[]{30,140,30,25}, Care).Family == 1, "different training");
        total[0] = -1;
        a.Total[1] = -1;
        Check(a.Total[0] == 30 && a.Total[1] == 110 && old.Total[0] == 20, "snapshot ownership");
    }

    static void Boundaries()
    {
        var hatch = Lineage.Birth(Seed);
        Lineage First(params long[] stats) => hatch.Grow(stats, NoCare);
        Check(First(30,30,20,20).Family == 10, "balanced inclusive");
        Check(First(42,28,15,15).Family == 4 && First(43,28,15,14).Family == 0, "hybrid spread");
        Check(First(39,27,17,17).Family == 0, "second below minimum");
        Check(First(5,1,1,1).Grow(new long[]{11,8,1,1}, NoCare).Main == 1, "delta tie-break");
        Check(First(1,31,0,0).Weights[0] == 313, "half up");
        var max = Enumerable.Repeat(long.MaxValue, 4).ToArray();
        Check(hatch.Grow(max, max.Concat(max).ToArray()).Weights.All(w => w == 2500), "64-bit counters");
        for (int i = 0, expected = 4; i < 4; i++)
        {
            var scores = new long[]{10,10,10,10};
            scores[i] = 40;
            Check(First(scores).Family == i, "single");
            for (int j = i + 1; j < 4; j++)
            {
                scores[j] = 40;
                Check(First(scores).Family == expected++ && First(scores).Main == i, "pair & tie-break");
                scores[j] = 10;
            }
        }
        Reject<ArgumentException>(() => Lineage.Birth("abc"));
        Reject<ArgumentException>(() => First(0,0,0,0));
        Reject<ArgumentException>(() => First(1,0,0,0).Grow(new long[]{0,4,2,5}, NoCare));
        Reject<ArgumentException>(() => hatch.Grow(max, new long[]{0,0,0,0,-1,0,0,0}));
        for (int stage = 1; stage <= 9; stage++)
        {
            var parent = hatch;
            hatch = parent.Grow(new long[]{stage,stage,stage,stage}, Care);
            Check(hatch.Stage == stage && hatch.Family == 10 && hatch.Mark == parent.Mark &&
                hatch.Antenna == parent.Antenna && hatch.Echo == parent.Family, "inheritance");
        }
        Reject<InvalidOperationException>(() => hatch.Grow(max, NoCare));
    }

    static void Histories()
    {
        int[] wins = {0,2,10,25,45,70,100,140,186,240};
        int[] changing = {10,1,1,1,2,2,0,0,3,3};
        int n = 0;
        for (int course = 0; course < StudyHistory.Courses.Length; course++)
        for (int care = 0; care < StudyHistory.Habits.Length; care++)
        {
            Lineage prev = null;
            for (int stage = 0; stage <= 9; stage++)
            {
                Lineage p = StudyHistory.Breed(Seed, course, care, stage);
                Lineage repeat = StudyHistory.Breed(Seed, course, care, stage);
                foreach (var field in typeof(Lineage).GetFields())
                    Check(System.Collections.StructuralComparisons.StructuralEqualityComparer
                        .Equals(field.GetValue(p), field.GetValue(repeat)), "replay " + field.Name);
                Check(p.Total.SequenceEqual(repeat.Total) && p.Stage == stage, "replay totals");
                Check(p.Family == (stage == 0 ? 10 : course == 11 ? changing[stage] : course), "study route");
                Check(p.Echo == (prev?.Family ?? -1), "remember family");
                if (stage > 0)
                {
                    Check(p.Total.Sum() >= 5 * wins[stage] && p.Total.Min() >= wins[stage] / 4, "score floors");
                    Check(p.Total.Sum() - prev.Total.Sum() >= (stage == 1 ? 10 : 20), "new wins");
                    Check(p.Warm == (care % 2 == 0 ? 75 : 25), "warmth");
                    Check(p.CatchStyle == (care == 0 || care == 3 ? 1 : 0), "play");
                }
                prev = p;
                n++;
            }
        }
        var key=Seed;
        var sample=StudyHistory.Breed(key,7,0,9);
        var custom=StudyHistory.Breed(key,7,0,9,"aaaaaa");
        Check(custom.Total.Sum()-sample.Total.Sum()==300 && custom.Family==0, "extra strength blocks");
        Check(StudyHistory.Breed(key,7,0,8,"a").Total.SequenceEqual(StudyHistory.Breed(key,7,0,8).Total), "future wins");
        Check(n == 480, "12 courses, 4 care routines, 10 stages");
        Console.WriteLine($"PASS {n} replayed study snapshots, family, parent memory and training minimums");
    }

    static void FocusDial()
    {
        int[] weights = { 2500, 3571, 5333, 8000 };
        int[] points = { 300, 432, 640, 960 };
        for (int skill = 0; skill < 4; skill++)
        for (int stage = 0; stage <= 9; stage++)
        {
            int previous = 0;
            for (int step = 0; step < 4; step++)
            {
                var p = StudyHistory.FocusPreview(Seed, skill, step, 0, stage);
                Check(p.Seed == Seed && p.Stage == stage, "same birth, same stage");
                Check(p.Family == (stage == 0 || step == 0 ? 10 : skill), "mix family");
                if (stage > 0) Check(p.Weights[skill] > previous, "increasing focus");
                previous = p.Weights[skill];
                if (step == 0 || step == 3)
                    Check(p.Total.SequenceEqual(StudyHistory.Breed(Seed, step == 0 ? 10 : skill, 0, stage).Total),
                        "same balanced and specialist histories");
                if (stage != 9) continue;
                Check(p.Total.Sum() == 1200 && p.Total[skill] == points[step] &&
                    p.Weights[skill] == weights[step], "E9 share after 240 wins");
                var extra = StudyHistory.FocusPreview(Seed, skill, step, 0, stage, "a");
                Check(extra.Total.Sum() == 1250 && extra.Total[0] == p.Total[0] + 40, "manual wins during mix");
            }
        }
        Reject<ArgumentOutOfRangeException>(() => StudyHistory.FocusPreview(Seed, 4, 0, 0, 9));
        Reject<ArgumentOutOfRangeException>(() => StudyHistory.FocusPreview(Seed, 0, 4, 0, 9));
        Console.WriteLine("PASS 160 mix snapshots, 4 specialties, 4 steps, E0-E9, manual wins");
    }

    public static void Main()
    {
        ReferenceCases();
        Boundaries();
        Console.WriteLine("PASS E0-E9, 11 families, care, boundaries, overflow and invalid histories");
        Histories();
        FocusDial();
        var shapes = new Dictionary<int,int>();
        var contours = new HashSet<int>();
        for (int i = 0; i < 10000; i++)
        {
            var traits = E3(i.ToString("x32")).Grow(new long[]{30,110,60,25}, Care);
            int key = ((traits.Frame * 5 + traits.Antenna) * 5 + traits.Tail) * 4 + traits.Edge;
            shapes.TryGetValue(key, out int n);
            shapes[key] = n + 1;
            contours.Add(((key * 37 + traits.Spread + 18) * 17 + traits.Side + 8) * 31 + traits.Bend + 15);
        }
        Check(shapes.Count == 400 && shapes.Values.Max() == 38 && contours.Count == 9995, "reference population");
        Console.WriteLine($"PASS E4 same history, 10000 hatch keys: {shapes.Count} structural tuples, " +
            $"largest group {shapes.Values.Max()}, {contours.Count} tuples including spread, side, bend (not images)");
    }
}
