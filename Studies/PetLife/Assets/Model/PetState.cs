using System;
using System.Collections.Generic;

namespace AlienPet.Abyss
{
    // The order in these arrays is part of the on-disk format and matches Lineage.Grow.
    // Needs: food, hygiene, energy, joy. Stats: strength, agility, creativity, endurance.
    // Care: sun, sleep, high catch, low catch, distant food, close food, swirls, strokes.
    internal sealed class PetState
    {
        public string Seed;
        public int Age, Dye, PreviousDye;
        public bool Intro, Sound=true, Reduced;
        // 0 = unstarted or existing free-play save. Only a first hatch
        // enters the guided track. 8 records the rooms earned there.
        public int Opening;
        public bool Guided=>Opening>0 && Opening<8;
        // Preserve goals and payments for profiles already past both opening molts.
        internal bool LegacyLadder;
        public double[] Need={45,45,90,45}, Credit=new double[4];
        public long[] Stats=new long[4], Care=new long[8];
        public int XP, Drops, Crystals, Reserved, Wins;
        public int Level => XP<10?1:XP<30?2:3+(XP-30)/40;
        public int Stage => Album.Count-1;
        public int Bath, BathMask, Recovery;
        public float Sun;
        public bool Soothed, Washed, Played;
        public bool Sleeping => SleepEnd!=0;
        public int[] Toys={1,0,0,0,0,0,0,0,0}, ToyPlays=new int[9];
        public int LastToy=-1, LastSkill=-1;
        public int Favorite => Favourite(ToyPlays);
        public PetRun Run;
        public List<PetMemory> Album=new List<PetMemory>(10);
        public long SleepEnd, SleepId, Now, LastCare, Born;
        public long Revision;
        // Times in Unix seconds. Each need has two slots in its rolling 24-hour window.
        internal long[] XPTime=new long[8];
        // Independent of the four care credits and of each evolution's pigment.
        internal long[] TrainingXPTime=new long[4];
        internal long SunStart;
        internal double SunUsed;
        internal long LastPlay;
        internal double SunCredit, SleepCredit;
        internal int[] VisitPlays=new int[9], PeriodPlays=new int[9];
        internal int BathSwirls, Lessons;
        // Same stable indices as Lessons. Only a claimed, full challenge
        // advances this record. It survives evolution and never gates care.
        internal int[] Clears=new int[31];
        internal static int Favourite(int[] counts){
            int best=-1;
            for(int i=0;i<counts.Length;i++)
                if(counts[i]>0 && (best<0 || counts[i]>counts[best]))best=i;
            return best;
        }
    }

    internal sealed class PetRun
    {
        public string Id;
        public int Skill, Lesson, Bonus;
        public bool Won, Original;
        public int Lights;
        public double CleanCost;
        public bool Paired => Skill==1?Lesson==8:Lesson==5;
    }

    internal readonly struct PetGate
    {
        public readonly int Level, XP, Min, Total, Fresh, Drops, Crystals;
        public PetGate(int level,int wins,int previous){
            Level=level;
            XP=30+40*(level-3);
            Min=wins/4;
            Total=wins*5;
            // Each transformation requires its own training, even if the
            // player banked resources at an earlier stage.
            Fresh=Crystals=wins-previous;
            Drops=3*Crystals;
        }
    }

    // A memory stores the inputs *and* resolved genes. Replaying never reads the
    // player's current scores, dyes or habits and cannot redistribute rewards.
    internal sealed class PetMemory
    {
        public long When, Revision;
        public int Stage, Family, Dye, Toy, Skill;
        public long[] Stats, Care;
        public int[] ToyPlays, Genes;
        public Lineage Form;
        public PetMemory(){}
        internal PetMemory(PetState p,Lineage form){
            Form=form; When=p.Now; Revision=p.Revision+1;
            Stage=form.Stage; Family=form.Family; Dye=p.Dye;
            ToyPlays=(int[])p.PeriodPlays.Clone();
            Toy=PetState.Favourite(ToyPlays); Skill=p.LastSkill;
            Care=(long[])p.Care.Clone(); Stats=(long[])p.Stats.Clone();
            Genes=form.Freeze();
        }
    }
}
