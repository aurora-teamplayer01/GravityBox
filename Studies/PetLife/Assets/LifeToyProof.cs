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
            int completed=0,frame=0;
            bool film=qa.EndsWith("volley-toy-checks");
            for(int pass=0;pass<3;pass++){
                if(pass==1)while(d.Stage<PetLifeModel.MaxStage){PrepareMolt();Check(m.Evolve(),"toy fixture growth");}
                d.Reduced=pass==2;
                var grime=GrimeProof();
                while(grime.MoveNext())yield return grime.Current;
                d.XP=PetLifeModel.FloorXP(70); // Make every toy playable, even on the newborn rig.
                for(int i=0;i<ToyNames.Length;i++){
                    d.Toys[i]=1;d.Need[3]=37;
                    int before=d.ToyPlays[i];
                    toy=i;Go(Page.Toys);yield return null;
                    int count=i==0?3:1;
                    for(int n=0;n<count;n++){
                        var input=ToyTouches(i,n);
                        while(input.MoveNext())yield return input.Current;
                        Check(toy==i&&span>0,"toy gesture "+i);
                        bool snapped=false,headHit=false,deckBounce=false;
                        float shotAt=i switch {1=>.46f,3=>.37f,4=>.87f,6=>.13f,_=>.49f};
                        while(span>0){
                            Check(clock<10&&d.ToyPlays[i]==before&&d.Need[3]==37,"early reward or stalled toy");
                            Check(pet.Vertices>0&&float.IsFinite(pet.PetSkull.sqrMagnitude+pet.PetMouth.sqrMagnitude+
                                pet.PetTorso.sqrMagnitude+pet.Root.localScale.sqrMagnitude),"invalid toy pose");
                            if(d.Reduced&&Phase>.61f)Check(pet.PetSkull.sqrMagnitude<.001f,"motion while reduced");
                            if(i==0){
                                // Unity accepts one named screenshot per frame.
                                if(pass==0&&film)
                                    ScreenCapture.CaptureScreenshot(System.IO.Path.Combine(qa,$"volley-{frame++:D4}.png"));
                                if(!headHit&&volley.Returned){
                                    headHit=true;
                                    Debug.Log($"PET_HEADER E{d.Stage} reduced={d.Reduced} pass={n} hit={volley.Hit:F3} offset={volley.ErrorX:F1} lift={volleyLift:F1} floor={volley.Floor:F3} duration={span:F3}");
                                    Check(volley.ErrorX<43&&volley.Hit<volley.Floor&&span<1.96f,"headbutt reach");
                                    if(n==2&&(!film||pass>0))Shot($"header-E{d.Stage}"+(d.Reduced?"-reduced":""));
                                }
                                deckBounce|=volley.Bounced;
                                if(!d.Reduced&&n==2&&(!film||pass>0)&&Mathf.Abs(volley.Clock-volley.Hit-.19f)<.0167f)Shot($"return-E{d.Stage}");
                            }
                            if(!snapped&&n==count-1&&Phase>=shotAt){
                                snapped=true;
                                if(!film||pass>0||i>0)Shot($"toy-{i}-E{d.Stage}"+(d.Reduced?"-reduced":""));
                            }
                            yield return null;
                        }
                        if(i==0)Check(headHit&&deckBounce,"real contact and gravity return");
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
            // Leave a hole between two owned toys. Page order can change,
            // but the gesture must keep the ID picked on touch-down.
            d.Reduced=false;d.Toys[2]=0;d.Drops=100;
            Go(Page.Shop);yield return null;
            Check(toyShelf[2]==3 && toyShelf[8]==2,"owned toys first");
            Shot("chest");yield return null;
            yield return Press(317,589);yield return Release(195,399);
            Check(page==Page.Shop&&d.Toys[2]==0&&d.Drops==100,"cancel paid drag");
            yield return Press(195,250);
            yield return Press(226,558,false);
            Check(drag==1 && page==Page.Shop,"drum pickup");
            Shot("chest-drag");yield return Press(226,558,false);
            yield return Release(317,589);
            Check(page==Page.Toys&&toy==1&&drag<0&&d.Toys[2]==0&&d.Drops==100,"drop skips store");
            yield return Press(342,699);yield return Release(342,699);
            Check(toy==3&&page==Page.Toys,"skip unowned toy");
            Shot("chest-next");yield return null;
            yield return Press(48,699);yield return Release(48,699);
            Check(toy==1&&!Busy&&d.ToyPlays[1]==last&&d.Need[3]==77,"paging gives no reward");
            Debug.Log($"PET_TOY_PASS completed={completed} E0 E10 reduced cancelled pickup paging");
        }

        IEnumerator GrimeProof(){
            d.Need[1]=30;
            Go(Page.Home);
            for(int j=0;j<12;j++)yield return null;
            Check(pet.Soil==0,"clean at threshold");
            d.Need[1]=29;
            bool itch=false,lick=false,film=d.Stage==0&&qa.EndsWith("volley-toy-checks");
            float intensity=0;
            for(int j=0;j<95;j++){
                if(film)
                    ScreenCapture.CaptureScreenshot(System.IO.Path.Combine(qa,$"grime-{j:D4}.png"));
                if(!itch&&Mathf.Abs(scratchDirt)>.7f){
                    itch=true;if(!film)Shot("itch-E"+d.Stage);
                }
                if(!lick&&lickDirt>.96f){
                    lick=true;if(!film)Shot("lick-E"+d.Stage);
                }
                intensity=Mathf.Max(intensity,pet.Soil);
                yield return null;
            }
            Check(itch==!d.Reduced&&lick==!d.Reduced&&intensity>=.69f,"grime response");
            d.Need[1]=7;
            Go(Page.Bath);
            for(int j=0;j<24;j++)yield return null;
            Check(pet.Soil>intensity,"dirt builds up");
            for(int i=0;i<3;i++){
                var gesture=WashGesture(i);
                while(gesture.MoveNext())yield return gesture.Current;
            }
            for(int j=0;j<18;j++)yield return null;
            Check(d.Need[1]==100&&pet.Soil==0&&scratchDirt==0&&lickDirt==0,"wash dirty skin");
            if(!d.Reduced){Shot("clean-E"+d.Stage);yield return null;}
            Debug.Log($"PET_SKIN_PASS E{d.Stage} reduced={d.Reduced} 30 clean, 29 dirty, 7 washed");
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
