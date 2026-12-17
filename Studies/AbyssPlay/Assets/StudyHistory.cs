using System;

namespace AlienPet.Abyss
{
    // Sample histories for the art study. These feed wins and care into the real
    // classifier, never assign a family, and do not touch gameplay saves.
    internal static class StudyHistory
    {
        public static readonly string[] Courses =
        {
            "Strength", "Agility", "Creativity", "Endurance",
            "Strength + Agility", "Strength + Creativity", "Strength + Endurance",
            "Agility + Creativity", "Agility + Endurance", "Creativity + Endurance",
            "Even mix", "Changing focus"
        };
        public static readonly string[] Habits = { "Sun & toss", "Sleep & roll", "Sun & roll", "Sleep & toss" };

        // Cumulative wins from PLANS/pet-life/balance.cjs. Even training completes
        // a full rotation before each molt, including four wins at E1.
        static readonly int[] Wins = { 0, 2, 10, 25, 45, 70, 100, 140, 186, 240 };
        static readonly string[] Rotation = { "0", "1", "2", "3", "01", "02", "03", "12", "13", "23", "0123" };
        static readonly int[] Focus = { -1, 1, 1, 1, 2, 2, 0, 0, 3, 3 };

        // Reproduce a training history, never overwrite the classifier weights.
        // At E9 the selected skill has ~25%, 36%, 53% or 80% of the 35/65 mix.
        public static Lineage FocusPreview(string seed, int skill, int step, int care, int stage, string practices="")
        {
            if (skill < 0 || skill > 3) throw new ArgumentOutOfRangeException(nameof(skill));
            if (step < 0 || step > 3) throw new ArgumentOutOfRangeException(nameof(step));
            return Replay(seed, step == 0 ? 10 : skill, care, stage, practices, step);
        }

        public static Lineage Breed(string seed, int course, int care, int stage, string practices="")
            => Replay(seed, course, care, stage, practices, 3);

        static Lineage Replay(string seed, int course, int care, int stage, string practices, int step)
        {
            if (course < 0 || course >= Courses.Length) throw new ArgumentOutOfRangeException(nameof(course));
            if (care < 0 || care >= Habits.Length) throw new ArgumentOutOfRangeException(nameof(care));
            if (stage < 0 || stage >= Wins.Length) throw new ArgumentOutOfRangeException(nameof(stage));
            Lineage pet = Lineage.Birth(seed);
            var scores = new long[4];
            int wins = 0;
            int WeakestBesides(int skill)
            {
                int weakest = skill == 0 ? 1 : 0;
                for (int j = 0; j < 4; j++)
                    if (j != skill && scores[j] < scores[weakest]) weakest = j;
                return weakest;
            }
            void Win(int primary)
            {
                int assist = WeakestBesides(primary);
                scores[primary] += 4;
                scores[assist]++;
            }
            for (int i = 1; i <= stage; i++)
            {
                string rotation = Rotation[course == 11 ? Focus[i] : course];
                int goal = course == 10 ? (Wins[i] + 3) / 4 * 4 : Wins[i];
                // A primary win contributes 4 of 5 points. Space either 9/20
                // or 2/3 of wins across the timeline, including early stages.
                if (step == 1 || step == 2)
                {
                    if (i == 1) goal = 4;
                    int count = step == 1 ? 9 : 2, period = step == 1 ? 20 : 3;
                    for (; wins < goal; wins++)
                        Win(wins * count % period < count ? course : WeakestBesides(course));
                }
                else for (; wins < goal; wins++) Win(rotation[wins % rotation.Length] - '0');
                // A manual practice block belongs only to the selected period.
                // Keep the order of the extra wins to resolve secondary points.
                foreach (char entry in practices)
                {
                    int block=entry-'A';
                    if(block/4==i-1)for(int j=0;j<10;j++)Win(block%4);
                }

                // One representative effective visit per period. High tossers
                // also throw food, and sunny pets are washed in circular strokes.
                int sun = care == 0 || care == 2 ? 1 : 0;
                int high = care == 0 || care == 3 ? 1 : 0;
                pet = pet.Grow(scores, new long[] { 20 * sun, 20 * (1 - sun),
                    high, 1 - high, high, 1 - high, sun, 1 - sun });
            }
            return pet;
        }
    }
}
