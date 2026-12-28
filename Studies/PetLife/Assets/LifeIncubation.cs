using static AlienPet.Abyss.PetUI;
using static UnityEngine.Mathf;

namespace AlienPet.Abyss
{
    public sealed partial class LifeGame
    {
        int eggLabelStage=-1,eggSecond=-1;
        string eggHint,eggClock;
        float eggPatAt=-1;

        static string EggTime(int seconds)=>(seconds/60).ToString("00")+":"+(seconds%60).ToString("00");

        string IncubationHint(){
            if(eggLabelStage!=d.Stage){
                eggLabelStage=d.Stage;
                eggHint="Incubation   ·   "+EggTime(PetLifeModel.IncubationTime(d.Stage+1))+"   ·   Runs offline";
            }
            return eggHint;
        }

        // The illustrated egg is already on the evolution card. Keep it here
        // until an explicit hatch and never preview the pending recipe.
        void Incubation(){
            Title("Incubator");
            MoltLabels(m.Goal);
            int left=m.IncubationLeft;
            bool ready=left==0;
            if(Hit(80,168,230,240)){
                eggPatAt=time;
                Sound("creature_hi",.36f);
            }
            float pat=Clamp01((time-eggPatAt)/.72f);
            float nudge=d.Reduced?0:Sin(6*PI*pat)*2*(1-pat);
            IncubatorWindow(ready,nudge);
            if(pat<1)Stars(195,287,pat,HoneyUI);
            if(!d.Reduced){
                float pulse=.5f+.5f*Sin(clock*(ready?4:2));
                ui.Glow(195,282,82+10*pulse,Alpha(ready?HoneyUI:Mint,.09f+.16f*pulse));
            }
            ui.Station(12,455,366,362,22);
            if(left!=eggSecond){
                eggSecond=left;
                eggClock=EggTime(left);
            }
            ui.Text(ready?"Ready to hatch!":"Growing inside",195,495,25,LabelUI,true);
            if(ready){
                ui.Badge("evolve",195,546,49);
            }else{
                ui.Text(eggClock,195,546,36,SignalUI,true);
            }
            Meter(38,585,314,1-left/(float)PetLifeModel.IncubationTime(d.Stage+1),SignalUI,10);
            ui.Text(ready?"A new shape is waiting.":"The timer keeps going offline.",195,624,16,SubUI,true);
            if(ready){
                EvolutionSeal("Hatch now",39,659,312,66);
                if(Hit(39,659,312,66) && m.Hatch()){
#if PET_PLAY
                    PetLive.Metrics.Event("pet_evolution","stage",d.Stage,"pet_level",d.Level);
#endif
                    album=d.Stage;
                    BeginReveal(false);
                    return;
                }
            }else if(CanWatchMolt){
                if(MoltVideoButton(659)){
                    StartReward(RewardSlot.Molt);
                    return;
                }
            }else{
                ui.Badge("heart",195,677,33);
                ui.Text("Tap the egg to say hello!",195,712,16,SignalUI,true);
            }
            if(Button("Open album",39,741,312,58))Go(Page.Album);
        }
    }
}
