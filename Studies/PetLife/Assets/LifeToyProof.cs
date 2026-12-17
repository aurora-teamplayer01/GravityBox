#if UNITY_STANDALONE
using System.Collections;
using UnityEngine;

namespace AlienPet.Abyss
{
    public sealed partial class LifeGame
    {
        // PET_QA only. Exercise the same touches as a player on a disposable
        // profile, including the interval when a second touch must not pay.
        IEnumerator ToyProof(){
            Time.captureFramerate=30;
            d.Age=4;d.Intro=true;
            int completed=0;
            for(int pass=0;pass<3;pass++){
                if(pass==1)while(d.Stage<9){PrepareMolt();Check(m.Evolve(),"toy fixture growth");}
                d.Reduced=pass==2;
                d.XP=2700; // Make every toy playable, even on the newborn rig.
                for(int i=0;i<ToyNames.Length;i++){
                    d.Toys[i]=1;d.Need[3]=37;
                    int before=d.ToyPlays[i];
                    toy=i;Go(Page.Toys);yield return null;
                    int count=i==0?3:1;
                    for(int n=0;n<count;n++){
                        var input=ToyTouches(i,n);
                        while(input.MoveNext())yield return input.Current;
                        Check(toy==i&&span>0,"toy gesture "+i);
                        bool snapped=false;
                        float shotAt=i switch {1=>.46f,3=>.37f,4=>.87f,6=>.13f,_=>.49f};
                        while(span>0){
                            Check(clock<10&&d.ToyPlays[i]==before&&d.Need[3]==37,"early reward or stalled toy");
                            Check(pet.Vertices>0&&float.IsFinite(pet.PetSkull.sqrMagnitude+pet.PetMouth.sqrMagnitude+
                                pet.PetTorso.sqrMagnitude+pet.Root.localScale.sqrMagnitude),"invalid toy pose");
                            if(d.Reduced&&Phase>.61f)Check(pet.PetSkull.sqrMagnitude<.001f,"motion while reduced");
                            if(!snapped&&n==count-1&&Phase>=shotAt){
                                snapped=true;
                                Shot($"toy-{i}-E{d.Stage}"+(d.Reduced?"-reduced":""));
                            }
                            yield return null;
                        }
                        if(n==count-1)Check(snapped&&playWait>0,"missing toy response "+i);
                    }
                    yield return Press(190,593);yield return Release(190,593);
                    while(playWait>0){Check(clock<11,"toy cooldown");yield return null;}
                    Check(!Busy&&!Handling&&playStep==0&&d.ToyPlays[i]==before+1&&d.Need[3]==77,"single reward "+i);
                    completed++;
                }
            }
            // Leave mid-reply. No ceremony, additional joy or held gesture
            // may carry over to the next visit.
            int last=d.ToyPlays[1];
            toy=1;Go(Page.Toys);
            var tapping=ToyTouches(1,0);
            while(tapping.MoveNext())yield return tapping.Current;
            Check(span>0,"interruptible reply");
            yield return Press(350,48);yield return Release(350,48);
            Check(page==Page.Home&&!Handling&&!Busy&&playStep==0&&d.ToyPlays[1]==last&&d.Need[3]==77,"interrupted reply");
            Debug.Log($"PET_TOY_PASS completed={completed} E0 E9 reduced cancelled");
        }

        IEnumerator ToyTouches(int index,int round){
            PetTouch Slide(float x,float y,float dx){
                var touch=Press(x,y,false);touch.DX=dx;return touch;
            }
            switch(index){
                case 0:
                    yield return Press(195,600);
                    yield return Release(round==1?120:237,round==0?600:470);
                    break;
                case 1:
                    yield return Press(115,578);yield return Release(115,578);
                    yield return Press(275,579);yield return Release(275,579);
                    break;
                case 2:
                    yield return Press(293,575);yield return Slide(97,575,-196);yield return Release(97,575);
                    break;
                case 3:
                    yield return Press(195,578);
                    for(int j=0;j<30;j++)yield return Press(195,578,false);
                    yield return Release(195,578);
                    break;
                case 4:
                    yield return Press(125,551);yield return Slide(246,551,121);yield return Release(246,551);
                    yield return Press(195,390);yield return Release(195,390);
                    break;
                case 5:
                    yield return Press(126,590);yield return Slide(240,590,114);yield return Slide(125,590,-115);
                    yield return Release(125,590);yield return Press(150,400);
                    yield return Slide(227,400,77);yield return Release(227,400);
                    break;
                case 6:
                    yield return Press(70,579);yield return Slide(320,579,250);
                    yield return Slide(195,579,-125);yield return Release(195,579);
                    break;
                case 7:
                    yield return Press(44,597);
                    for(int j=1;j<=22;j++)yield return Slide(44+6*j,588+40*Mathf.Sin(.3f*j),6);
                    yield return Release(176,599);
                    break;
                case 8:
                    for(int j=0;j<3;j++){
                        float x=85+110*((j+2)%3);
                        yield return Press(x,565);yield return Release(x,565);
                    }
                    break;
            }
        }
    }
}
#endif
