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
        public int ExtraMeals, Parasites;
        // The record follows permanent room IDs through map reordering.
        internal readonly byte[] BestStars=new byte[PetLifeModel.CampaignLength];
        public PetInkMix Ink=new PetInkMix();
        public bool Intro, Sound=true, Reduced;
        // 0 = unstarted or existing free-play save. Only a first hatch
        // enters the guided track. 8 records the rooms earned there.
        public int Opening;
        public bool Guided=>Opening>0 && Opening<8;
        // The modern campaign ladder starts with the v21 guided opening.
        // Older households retain their original goals and unlocked rooms.
        internal bool Paced;
        // Preserve goals and payments for profiles already past both opening molts.
        internal bool LegacyLadder;
        public double[] Need={45,45,90,45}, Credit=new double[4];
        // Point-seconds since the last molt. Care[] below records gestures,
        // separately from how long the needs stayed satisfied.
        public long CareSeconds;
        public readonly double[] CareIntegral=new double[4];
        public int[] CareAverages(){
            // Never select a trait from a scripted or last-second top-up.
            if(CareSeconds==0)return new[]{50,50,50,50};
            // The tutorial leaves hygiene at 100. Ease differences in from
            // the four-need mean during the first free minute only, so a
            // quick first molt doesn't automatically pick the bath trait.
            bool openingMinute=Stage==0 && Opening==8 && CareSeconds<60;
            double balanced=0;
            if(openingMinute)foreach(double area in CareIntegral)balanced+=area/(4*CareSeconds);
            var result=new int[4];
            for(int i=0;i<result.Length;i++){
                double mean=CareIntegral[i]/CareSeconds;
                if(openingMinute)mean=balanced+(mean-balanced)*CareSeconds/60;
                // Stabilize half-point ties across large and small Tick intervals.
                result[i]=(int)Math.Floor(Math.Max(0,Math.Min(100,mean))+0.5+1e-8);
            }
            return result;
        }
        public long[] Stats=new long[4], Care=new long[8];
        public long XP;
        public int Drops, Crystals, Reserved, Wins;
        // Wins is the number of training UNITS toward the next molt. Keep
        // actual game counts separate, including the three guided rooms.
        public int TrainingWins, CampaignWins;
        internal bool CampaignThisStage;
        internal long LastTriple, LastMission;
        // UTC days, independent of sleep and of the in-game pet day.
        internal long GiftDay=-1, EnergyDay=-1;
        internal bool GiftDoubled;
        internal int Rotation, LastRevisit=-1;
        // The original ten indices 7..16 remain stable in Lessons/Clears.
        // Migrated players also keep access to lessons they could start.
        internal long CampaignAccess;
        public int PetDay=1;
        public int Level => PetLifeModel.LevelForXP(XP);
        public int Stage => Album.Count-1;
        public int Bath, BathMask, Recovery;
        public float Sun;
        public bool Soothed, Washed, Played;
        public bool Sleeping => SleepEnd!=0;
        public int[] Toys={1,0,0,0,0,0,0,0,0}, ToyPlays=new int[9];
        public int LastToy=-1, LastSkill=-1;
        public int Favorite => Favourite(ToyPlays);
        public PetRun Run;
        public List<PetMemory> Album=new List<PetMemory>(PetLifeModel.MaxStage+1);
        // Paid and resolved, but not yet visible, unlocked or counted by Stage.
        internal PetMemory PendingMolt;
        internal long MoltEnd;
        internal int MoltSkips,MoltDrops,MoltCrystals;
        internal bool HatchReveal;
        internal bool Incubating=>PendingMolt!=null;
        internal long MoltId=>PendingMolt?.Revision??0;
        public long SleepStarted, SleepEnd, SleepId, Now, LastCare, Born;
        public long Revision;
        // Times in Unix seconds. Each need has two slots in its rolling 24-hour window.
        internal long[] XPTime=new long[8];
        // Independent of the four care credits and of each evolution's pigment.
        internal long[] TrainingXPTime=new long[4];
        // A positive dose consumes the pet day's single sunlight session.
        internal long SunStart;
        internal double SunUsed;
        internal long LastPlay;
        internal double SunCredit, SleepCredit;
        internal int[] VisitPlays=new int[9], PeriodPlays=new int[9];
        internal int BathSwirls, Lessons;
        // Same stable indices as Lessons. Only a claimed, full challenge
        // advances this record. It survives evolution and never gates care.
        internal int[] Clears=new int[31];
        // Clears and its corresponding lesson bits cannot grow: slot 17 is
        // Creativity 1 and slot 24 is Endurance 1, even after more glass rooms.
        readonly int[] addedRooms=new int[PetLifeModel.CampaignLength-PetLifeModel.FirstCampaignLength];
        internal int CampaignClears(int room)=>(uint)room>=PetLifeModel.CampaignLength?0:room<PetLifeModel.FirstCampaignLength?
            Clears[PetLifeModel.LessonIndex(1,room)]:addedRooms[room-PetLifeModel.FirstCampaignLength];
        internal void SetCampaignClears(int room,int count){
            if((uint)room>=PetLifeModel.CampaignLength || count<0)throw new ArgumentOutOfRangeException();
            if(room>=PetLifeModel.FirstCampaignLength){
                addedRooms[room-PetLifeModel.FirstCampaignLength]=count;
                return;
            }
            int index=PetLifeModel.LessonIndex(1,room);
            Clears[index]=count;
            if(count>0)Lessons|=1<<index;
            else Lessons&=~(1<<index);
        }
        // Separate from the original 31-bit lesson map. Each row is one
        // arcade tier in stable strength/agility/creativity/endurance order.
        internal readonly int[] ArcadeClears=new int[4*PetLifeModel.ArcadeTiers];
        internal readonly int[] ArcadeBest=new int[4*PetLifeModel.ArcadeTiers];
        internal readonly int[] AgilityClears=new int[PetLifeModel.AgilityGames*PetLifeModel.ArcadeTiers];
        internal readonly int[] AgilityBest=new int[PetLifeModel.AgilityGames*PetLifeModel.ArcadeTiers];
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
        public bool Won, Original, Arcade;
        // Pre-campaign paid attempts retain their original single reward.
        public bool Legacy;
        public bool Campaign=>!Legacy && Skill==1 && !Arcade;
        public int AgilityGame=-1;
        public int Lights, ArcadeScore, Booster;
        public byte AirStop, SpentBugs, Defeat; // 1 = oxygen, 2 = fish, 3 = laser
        public bool Revived;
        // Refund the actual fee even if an update changes the price mid-run.
        public int EnergyCost=PetLifeModel.TrainingCost;
        public double CleanCost;
        public bool Paired => !Arcade && !Campaign && (Skill==1?Lesson==8:Lesson==5);
    }

    internal readonly struct PetGate
    {
        public readonly int Level, XP, Min, Total, Fresh, Drops, Crystals;
        public PetGate(int level,int wins,int previous,int xp=0){
            Level=level;
            XP=xp>0?xp:checked((int)PetLifeModel.FloorXP(level));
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
        public Lineage Body=>Form.PetBody();
        public PetInkMix Ink=new PetInkMix();
        public PetMemory(){}
        internal PetMemory(PetState p,Lineage form){
            Form=form; When=p.Now; Revision=p.Revision+1;
            Stage=form.Stage; Family=form.Family; Dye=p.Dye; Ink=p.Ink.Copy();
            ToyPlays=(int[])p.PeriodPlays.Clone();
            Toy=PetState.Favourite(ToyPlays); Skill=p.LastSkill;
            Care=(long[])p.Care.Clone(); Stats=(long[])p.Stats.Clone();
            Genes=form.Freeze();
        }
    }
}
