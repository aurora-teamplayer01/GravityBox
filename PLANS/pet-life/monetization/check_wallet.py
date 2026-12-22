"""Run the real rotating/specialist campaign schedules in temporary saves with virtual cosmetic spending."""
from collections import defaultdict
from pathlib import Path
from subprocess import check_output, run
import tempfile

ROOT = Path(__file__).resolve().parents[3]
MODEL = ROOT / 'Studies/PetLife/Assets/Model'
ABYSS = ROOT / 'Studies/AbyssPlay/Assets'
baseline = (ROOT / 'Tools/Tests/PetCampaign.cs').read_text()

def change(source, marker, replacement):
    if source.count(marker) != 1:
        raise RuntimeError('PetCampaign.cs changed. Check the schedule marker: ' + marker)
    return source.replace(marker, replacement, 1)

# Persist only through the real PetLifeModel. Offer simulation runs on temporary test saves.
probe = r"""
    int toySpent, artSpent, foodBudget, bought;
    void ShopProbe(int day) {
        var price = new[]{0,0,0,8,12,20,35,50,75,100,140};
        if (mode > 0) {
            for (int t=0; t<PetLifeModel.ToyCost.Length; t++) {
                int cost=PetLifeModel.ToyCost[t];
                if(cost>0 && d.Toys[t]==0 && d.Level>=PetLifeModel.ToyLevel[t] &&
                   cost<=d.Drops-d.Reserved) {
                    Check(m.BuyToy(t));
                    toySpent+=cost;
                }
            }
            for(int stage=3; stage<=d.Stage; stage++) {
                if ((bought & (1<<stage))!=0) continue;
                if(!TrySpend(price[stage])) break;
                artSpent+=price[stage];
                bought |= 1<<stage;
            }
        }
        Check(d.Drops==m.Total-3*(m.Total/5-d.Crystals)-toySpent-artSpent-foodBudget);
        Console.WriteLine("ROW,"+string.Join(",", mode, specialistTrace ? "power" : "rotation",
                          day,d.Stage,d.Drops,d.Crystals,toySpent,artSpent,foodBudget,d.XP,d.CampaignWins,d.TrainingWins));
    }
    static int mode;
    bool specialistTrace;
    bool TrySpend(int n) {
        if (d.Drops-d.Reserved<n) return false;
        var spend=typeof(PetLifeModel).GetMethod("Spend",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance);
        Check((bool)spend.Invoke(m,new object[]{n,false}));
        Check(d.Drops>=d.Reserved);
        return true;
    }
"""
src = change(baseline, '    void Schedule(bool specialist){',
             probe + '    void Schedule(bool specialist){ specialistTrace=specialist;')
src = change(src, '        int turn=0,xp=44,drills=0,lessons=0;', """
        ShopProbe(1);
        int turn=0,xp=44,drills=0,lessons=0;""")
src = change(src, '            if(day>1)Advance(Day);', """
            if(day>1)Advance(Day);
            // Wallet stress only. Reserve up to 4 Drops per scheduled day, without changing nutrition.
            if(mode==2 && TrySpend(4)) foodBudget+=4;""")
src = change(src, '                    days[d.Stage]=day;', '                    days[d.Stage]=day; ShopProbe(day);')
src = change(src, 'Check(d.Drops==m.Total-1074 &&', 'Check(d.Drops+toySpent+artSpent+foodBudget==m.Total-1074 &&')
src = change(src, '        var preview=PetCampaignTrial.Preview();\n        Check(preview.CanCampaign',
             '        mode=int.Parse(args[1]);\n        var preview=PetCampaignTrial.Preview();\n        Check(preview.CanCampaign')
src = src[:src.index('        var preview=PetCampaignTrial.Preview();',src.index('mode=int.Parse'))] + src[src.index('        foreach(bool specialist in new[]{false,true})new PetCampaign'):]

rows = defaultdict(list)
with tempfile.TemporaryDirectory() as scratch:
    path = Path(scratch)
    harness = path/'Wallet.cs'
    harness.write_text(src)
    exe = path/'Wallet.exe'
    run(['csc','-define:PET_CAMPAIGN_LAB','-nologo','-r:System.Numerics.dll','-out:'+str(exe),
         ABYSS/'Lineage.cs',ABYSS/'PetAnatomy.cs',*sorted(MODEL.glob('*.cs')),harness],check=True)
    for mode in range(3):
        save = path/str(mode)
        save.mkdir()
        log = check_output(['mono',exe,save,str(mode)],text=True)
        for line in log.splitlines():
            if line.startswith('ROW,'):
                _,case,route,*rest = line.split(',')
                rows[(int(case),route)].append(tuple(map(int,rest)))

print('case,route,day,stage,drops,crystals,toys,decor,extra_spend,xp,campaign_wins,training_wins')
for case in range(3):
    for route in ['rotation','power']:
        trace = rows[(case,route)]
        assert [step[1] for step in trace] == list(range(2,11))
        for step,ref in zip(trace,rows[(0,route)]):
            assert step[:2] == ref[:2] and step[3] == ref[3] and step[7:] == ref[7:]
            assert min(step) >= 0 and step[2]+sum(step[4:7]) == ref[2]
            print(case,route,*step,sep=',')
