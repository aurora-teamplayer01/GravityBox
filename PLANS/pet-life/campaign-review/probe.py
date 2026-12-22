"""Counterfactual economy only. Run with python3, csc and mono from a Pet Life checkout.

Reuse real needs, naps, credits, evolution gates and the nightly test schedule.
Patch in-memory source strings, compile in a disposable directory, never load a save.
Abort if the baseline no longer matches. No Unity, physics, user behaviour or level locks
are simulated. Each C is proxied by room four. Seven/ten only are negative
controls. In mix, all replays stand for distinct objectives, never a retry.
"""
from pathlib import Path
import subprocess
import tempfile

root = Path(__file__).resolve().parents[3]
model = root / 'Studies/PetLife/Assets/Model'
test = root / 'Tools/Tests/PetTrainingEconomy.cs'


def once(source, old, new):
    if source.count(old) != 1:
        raise RuntimeError('Pet Life baseline changed, review probe: ' + old[:80])
    return source.replace(old, new)


def simulated_model():
    s = (model / 'PetLifeModel.cs').read_text()
    s = once(s, 'p.XP+=10; whole--;', 'p.XP+=2; whole--;')
    # The original scripted set moves to the *completed care tutorial*.
    a = s.index('            p.Drops+=lesson==2?3:1;')
    b = s.index('            p.Opening++;', a)
    s = s[:a] + '            p.XP+=8;\n' + s[b:]
    s = once(s, 'if(p.Opening==7)p.Opening=8;', '''
            if(p.Opening==7){
                p.Opening=8;
                for(int i=0;i<4;i++)p.Stats[i]+=i==1?2:1;
                p.Wins++;p.Crystals++;p.Drops+=5;p.Reserved+=3;
            }''')
    s = once(s, 'public bool Reward(', '''
        internal string Policy;
        internal int CampaignClears, AtLastMolt, CampaignXP=24;
        internal long NextBonus, NextMission;
        public bool Reward(''')
    s = once(s, 'if(Data.XP<g.XP', '''if(Data.Stage>=1 && CampaignClears==AtLastMolt)return false;
                if(Data.XP<g.XP''')
    s = once(s, 'p.Reserved=p.Wins=0;', 'AtLastMolt=CampaignClears; p.Reserved=p.Wins=0;')
    a = s.index('            p.LastSkill=run.Skill;')
    b = s.index('            int earned=0;', a)
    s = s[:a] + '''
            if(!run.Arcade && run.Skill==1 && run.Lesson==3){
                int prize=20;
                if(Policy=="mix" && CampaignClears>=7){
                    prize=p.Now>=NextMission ? 20 : 8;
                    if(prize==20)NextMission=p.Now+Day;
                }
                if(Policy=="sevenOnly" && CampaignClears>=4)prize=0;
                if(Policy=="tenOnly" && CampaignClears>=7)prize=0;
                if(prize>0)CampaignClears++;
                p.XP+=prize;
                CampaignXP+=prize;
                UnlockFreeToys();
                p.Run=null;
                LastTrainingXP=0;
                return Save();
            }
            p.LastSkill=run.Skill;
            // The first drill of the opening path supplies both E2 units.
            int sets=p.Stage==1 || Policy=="double" ? 2 : 1;
            if(p.Stage>=2 && Policy!="base5" && Policy!="double" && p.Now>=NextBonus){
                sets=3; NextBonus=p.Now+Day;
            }
            for(int i=0;i<sets;i++){
                p.Stats[run.Skill]+=4;
                p.Stats[i==0 ? bonus : Weakest(run.Skill)]++;
            }
            // Wins stands in for fresh training units only, not completed games.
            p.Wins+=sets;
            p.Drops+=5*sets;
''' + s[b:]
    return once(s, 'p.Crystals++;\n                p.Reserved=Math.Min(Goal.Drops,p.Reserved+3);',
                'p.Crystals+=sets; p.Reserved=Math.Min(Goal.Drops,p.Reserved+3*sets);')


def experiment():
    s = test.read_text()
    s = once(s, 'PetTrainingEconomy(){', '''
    readonly string order;
    readonly bool specialist;
    int next, drills, openingSport, cPlayed=1;
    PetTrainingEconomy(string rules,string schedule,bool focus,int sport=0){
        order=schedule;specialist=focus;openingSport=sport;''')
    s = once(s, 'd.Age=4;', 'd.Age=4;m.Policy=rules;')
    s = once(s, 'Require(m.NoticeHunger()', '''
        Require(m.Total==0 && d.XP==24 && d.Crystals==0 && d.Drops==0 && d.Need[0]==24,"first 3");
        Require(m.NoticeHunger()''')
    s = once(s, 'Require(m.Play(0)&&m.Evolve(),"E1");',
             'Require(m.Play(0)&&d.XP==30&&m.Evolve(),"E1");')
    s = once(s, 'm.Begin(0)&&m.Win()', 'm.Total==5&&d.XP==50&&m.BeginArcade(sport,0)&&m.Win()')
    s = once(s, 'd.Stage==2&&d.XP==30', 'd.Stage==2&&m.Dna.SpeciesSkill==sport&&m.Total==15&&d.XP==50')
    s = once(s, 'if(d.Wins<g.Fresh', 'if(m.CampaignClears==m.AtLastMolt || d.Wins<g.Fresh')
    s = s[:s.index('    void Win(){')] + '''
    void Win(){
        bool c=order[next++%order.Length]=='C';
        int sport=specialist?openingSport:(drills+1)%4;
        double energy=d.Need[2];
        var stats=(long[])d.Stats.Clone();
        int xp=d.XP, wallet=d.Drops, gems=d.Crystals, units=d.Wins;
        int expected=(m.Policy=="sevenOnly" && cPlayed>=4)||(m.Policy=="tenOnly" && cPlayed>=7) ? 0 :
            m.Policy=="mix" && cPlayed>=7 && d.Now<m.NextMission ? 8 : 20;
        Require(m.CanTrain && (c?m.Begin(1,3):m.BeginArcade(sport,0)) && m.Win() && m.Reward(),"proxy");
        Require(d.Need[2]==energy-6,"fee");
        if(c)Require(d.XP==xp+expected && stats.SequenceEqual(d.Stats) && d.Drops==wallet &&
                     d.Crystals==gems && d.Wins==units,"XP only");
        if(!c)drills++;else cPlayed++;
        trainingXP+=m.LastTrainingXP;
        wins++;
    }
''' + s[s.index('    bool AwaitingEvolution()'):]
    s = s[:s.index('        // Control group.')] + '''
        int cxp=m.CampaignXP;
        int care=d.XP-cxp-trainingXP;
        Require(care>=6 && care%2==0,"sources");
        Console.WriteLine($"{m.Policy},{order},{(specialist?"strength":"rotate")},{days[3]},{days[6]},{days[9]},{d.Stage},{cPlayed},{m.CampaignClears},{drills+1},{cxp},{trainingXP},{care},{100.0*cxp/d.XP:f1},{m.Total},{d.Stats.Min()},{d.Level},{missed}");
    }
    public static void Main(){
        CultureInfo.CurrentCulture=CultureInfo.InvariantCulture;
        Console.WriteLine("policy,pattern,drill_choice,E3_day,E6_day,E9_day,stage_at_stop,C_after_intro,credited_C_after_intro,T_after_intro,xp_campaign,xp_drills,xp_care,campaign_percent,total_stats,min_stat,level,days_short_of_target");
        foreach(var rule in new[]{"base5","double","first3","mix","sevenOnly","tenOnly"}){
            for(int s=0;s<4;s++)new PetTrainingEconomy(rule,"CT",false,s);
            foreach(var seq in new[]{"CT","CTCT","CCCT","CTTT","CCTCCT","CCCC","TTTT"}){
                foreach(bool focus in new[]{false,true})
                    new PetTrainingEconomy(rule,seq,focus).Simulate(seq.Length,SleepPlan.Nightly);
            }
        }
    }
}
'''
    return s


if __name__ == '__main__':
    with tempfile.TemporaryDirectory() as tmp:
        folder = Path(tmp)
        (folder / 'PetLifeModel.cs').write_text(simulated_model())
        (folder / 'Probe.cs').write_text(experiment())
        abyss = root / 'Studies/AbyssPlay/Assets'
        subprocess.run(['csc', '-nologo', '-r:System.Numerics.dll', '-out:Probe.exe',
                        abyss / 'Lineage.cs', abyss / 'PetAnatomy.cs',
                        model / 'PetState.cs', model / 'PetArchive.cs',
                        'PetLifeModel.cs', 'Probe.cs'], cwd=tmp, check=True)
        subprocess.run(['mono', 'Probe.exe'], cwd=tmp, check=True)
