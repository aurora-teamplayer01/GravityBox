using static UnityEngine.Mathf;

namespace AlienPet.Abyss
{
    public sealed partial class LifeGame
    {
        // The last molt determines the habit. How COghe feels *today*
        // determines how much it wants to show it. Leave the walk, the
        // keeper's hand and the timing of all the care actions in charge.
        void Temperament(ref Pose q,Lineage dna){
            if(page!=Page.Home||clock<=0||dna.CareKind<0||d.Reduced||d.Sleeping||
               d.Recovery!=0||orbitDrag||p.Held||p.Down||drag>=0)return;
            float lively=Min(Ramp((float)d.Need[2],17,40),Ramp((float)d.Need[3],29,48));
            if(lively<=0)return;
            if(roam.Walking){
                CareStride(ref q,dna,lively);
                return;
            }

            float u,side=Abs(roam.X)>1?-Sign(roam.X):dna.Side==0?-1:1;
            bool reply=roam.Act==PauseAct.Welcome&&acting is Act.Poke or Act.Cuddle;
            if(reply){
                // Let the tongue retract or the cheek leave the finger
                // before replying. A long scratch holds the nuzzle clock.
                float t=time-actedAt;
                u=acting==Act.Poke?(t-.97f)/1.29f:(t-nuzzleHold-1.02f)/1.19f;
                if(Abs(contact)>.08f)side=Sign(contact);
                lively*=.73f;
            }else if(Attention)return;
            else if(roam.Act==PauseAct.Welcome)u=roam.Time/1.23f;
            else if(roam.Act==PauseAct.Dance){
                // A quieter encore at the end of the dance. Keep the hunt,
                // need cues, toy memory and species' grooming act intact.
                u=(roam.Time-2.35f)/1.26f;lively*=.66f;
            }else return;
            if(u<=0||u>=1)return;

            int kind=dna.CareKind;
            float affinity=kind==4?dna.CareBond:dna.CareLevel(kind);
            float w=lively*(.68f+.002f*affinity+.12f*dna.Stage/9);
            float lead=Wave(u,0,.19f,.41f);
            float show=HoldPose(u,.16f,.42f,.52f,.74f);
            float settle=Wave(u,.55f,.75f,1);
            float presence=w*HoldPose(u,0,.23f,.68f,1);
            // Leave some of the lineage's own greeting underneath. The
            // springs in AnimatePet carry these cues into the skin and fins.
            q.twist*=1-.67f*presence;
            q.roll*=1-.67f*presence;
            q.squash*=1-.72f*presence;
            q.rise*=1-.62f*presence;
            switch(kind){
                case 0: // Smell a morsel, puff the cheeks, swallow with a low bob.
                    float puff=w*HoldPose(u,.06f,.29f,.52f,.68f);
                    q.up=Lerp(q.up,-.76f*lead+.58f*settle,presence);
                    q.purse+=puff;q.cheeks=Max(q.cheeks,puff);
                    q.swell=Max(q.swell,w*Wave(u,.27f,.56f,.91f));
                    q.nod+=w*(-10*lead+12*settle);
                    q.squash+=w*(-.15f*show+.055f*settle);
                    q.rise+=w*(.078f*settle-.069f*show);
                    q.Squeeze(w*settle);
                    break;
                case 1: // Examine the flank, flick off droplets, lift the chin.
                    float shake=Sin(10*PI*(u-.54f))*HoldPose(u,.51f,.62f,.75f,.93f);
                    float check=HoldPose(u,.01f,.24f,.46f,.61f);
                    q.twist+=w*side*(-35*check+15*shake);
                    q.gaze=Lerp(q.gaze,side*check,presence);
                    q.up=Lerp(q.up,-.86f*check,presence);
                    q.focus+=w*check;q.flare+=w*settle;
                    q.tip+=w*side*(.08f*check-.1f*shake);
                    q.roll+=w*side*(11*check+9*shake);
                    q.nod+=w*(9*settle-7*check);
                    q.Squeeze(w*Abs(shake));
                    break;
                case 2: // Two elastic rebounds, with the sole still gripping the deck.
                    float bounce=show+.53f*Wave(u,.69f,.82f,1);
                    float coil=lead+.68f*Wave(u,.52f,.65f,.77f);
                    q.squash+=w*(.138f*bounce-.17f*coil);
                    q.rise+=w*(.10f*bounce-.079f*coil);
                    q.nod+=w*(9*bounce-6*coil);
                    q.up=Lerp(q.up,bounce-.64f*coil,presence);
                    q.flare+=w*bounce;q.gape+=.68f*w*bounce;
                    q.focus+=w*bounce;q.Beam(.75f*w*bounce);
                    break;
                case 3: // Turn a cheek towards the keeper, rub, then peek back.
                    float rub=w*side*(show-.69f*settle);
                    q.lean-=7*rub;q.roll+=14*rub;q.tip+=.15f*rub;
                    q.gaze=Lerp(q.gaze,0,presence);
                    q.squash-=w*.092f*show;q.nod+=w*10*settle;
                    q.Squeeze(w*show);q.blush+=presence;
                    if(lively>.6f&&(!reply||acting!=Act.Cuddle))
                        FloatHeart((u-.035f)*1.2f,side);
                    break;
                case 4: // Measured bow, then a slow fan as the eyes reopen.
                    float bow=w*Wave(u,.03f,.44f,.71f);
                    q.gaze=Lerp(q.gaze,0,presence);
                    q.nod-=14*bow;q.rise+=.061f*w*settle-.11f*bow;
                    q.squash+=.056f*w*settle-.074f*bow;
                    q.Squeeze(bow);q.flare+=w*settle;
                    break;
            }
        }

        // The previous form leaves a softer trace on every pull. Only change
        // upper-body phrasing, never the foot contacts or stride duration.
        void CareStride(ref Pose q,Lineage dna,float lively){
            float Habit(int i){
                float now=.5f*(dna.Resonance(i)+dna.CareLevel(i));
                return dna.Previous!=null&&dna.Previous.CareKind>=0 ?
                    Lerp(now,dna.Previous.CareLevel(i),.36f):now;
            }
            float stride=lively*roam.Turn;
            float lean=Wave(roam.Phase,0,.29f,.69f)*stride;
            float gather=Wave(roam.Phase,.42f,.73f,1)*stride;
            q.swell+=.0042f*Habit(0)*gather;
            q.nod+=.045f*Habit(1)*lean;
            q.rise+=.00057f*Habit(2)*(gather-lean);
            q.roll+=roam.Side*.049f*Habit(3)*(lean-gather);
        }
    }
}
