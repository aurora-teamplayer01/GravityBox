#if UNITY_STANDALONE || PET_AD_LAB || PET_PLAY_QA || (UNITY_IOS && PET_EVOLUTION_LAB)
using System;

namespace AlienPet.Abyss
{
    // Every page is a real HatchPet / GrowPet result. No species, pigment,
    // mutation or bonus reward is ever assigned to an existing player.
    internal static class LifeAtlasSamples
    {
        internal const int Families=0,Population=1,Pair=2;
        internal static readonly int[] Counts={12,100,2};
        static readonly int[] First={0,1,2,2,0,0,3,1,2,1,3,3};
#if UNITY_STANDALONE || PET_PLAY_QA
        // Reuse a generated specimen only for the disposable adult preview.
        // It has no archive. Dates and lesson stamps are sample data.
        internal static PetLifeModel Grown(int index=7,Func<long> clock=null){
            // Unlike the static atlas the home preview can sleep, rest and play.
            var lab=Make(Families,index,clock);
            var p=lab.Data;
            p.XP=PetLifeModel.FloorXP(86);p.Drops=260;p.Sound=true;
            p.Born=p.Now-87*86400;p.LastCare=p.Now;p.PetDay=88;
            int[] days={0,0,0,2,5,11,19,30,45,64,87};
            for(int j=0;j<days.Length;j++)p.Album[j].When=p.Born+days[j]*86400;
            for(int i=0;i<4;i++)p.Need[i]=93;
            for(int i=0;i<p.Toys.Length;i++)p.Toys[i]=1;
            int[] completed={4,7,5,6};
            for(int k=0;k<4;k++)for(int i=0;i<completed[k];i++){
                int slot=PetLifeModel.LessonIndex(k,i);
                p.Clears[slot]=Math.Max(1,6-i);
                p.Lessons|=1<<slot;
            }
            return lab;
        }
#endif
        internal static PetLifeModel Make(int group,int index)=>Make(group,index,()=>1217376000);
        static PetLifeModel Make(int group,int index,Func<long> clock){
            bool pair=group==Pair;
            int first=pair?index:group==Families?First[index]:index%4;
            int variant=pair?0:index;
            int second=pair?1-first:(first+1+(variant/4)%3)%4;
            // Catalog rows look up an example of each species. The population
            // is consecutive unfiltered seeds, including near matches and rares.
            for(int attempt=0;attempt<128;attempt++){
                int id=group==Population?10001+index:group==Families?20001+index*128+attempt:30001+attempt;
                var model=new PetLifeModel(null,clock,id.ToString("x32"));
                var state=model.Data;
                state.Age=4;state.Intro=true;state.Sound=false;
                int wins=0;
                for(int stage=1;stage<=PetLifeModel.MaxStage;stage++){
                    var gate=model.Goal;
                    if(stage==1)state.Stats=new long[]{1,2,1,1};
                    else for(int i=0;i<gate.Fresh;i++){
                        int n=wins+i-1;
                        int skill;
                        if(pair){
                            // Same seed, care and E10 totals. Swap the first
                            // 60 strength and 60 agility drills in time.
                            skill=n<2?first:n<77?(n%5==0?first:second):n<120?first:n%2;
                        }else{
                            int emphasis=stage<=2?first:stage<=6?second:(first+variant/12)%4;
                            skill=stage==2||n%5<3?emphasis:n%5==3?first:second;
                        }
                        int bonus=pair?2+n%2:model.Weakest(skill);
                        state.Stats[skill]+=4;
                        state.Stats[bonus]++;
                        state.LastSkill=skill;
                    }
                    wins+=gate.Fresh;
                    int options=Array.FindLastIndex(PetLifeModel.ToyLevel,x=>x<=gate.Level)+1;
                    state.PeriodPlays=new int[9];
                    state.PeriodPlays[variant%options]=stage;
                    state.Care=new long[8];
                    for(int j=0;j<8;j++)
                        state.Care[j]=1+((variant+stage*3)*(j+7)+j*stage)%11;
                    var form=model.Dna.GrowPet(state.Stats,state.Care,state.PeriodPlays);
                    if(stage==2 && group!=Population && form.Species!=index)break;
                    state.Album.Add(new PetMemory(state,form));
                }
                if(state.Stage==PetLifeModel.MaxStage)return model;
            }
            throw new InvalidOperationException("Evolution catalog could not find specimen "+index);
        }
    }
}
#endif
