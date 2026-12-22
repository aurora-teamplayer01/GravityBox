using UnityEngine;
using static AlienPet.Abyss.PetUI;
using static UnityEngine.Mathf;

namespace AlienPet.Abyss
{
    public sealed partial class LifeGame
    {
        int gainNeed=-1;
        float gainTime=-10;
        Page gainRoom;
        string gainText;
        Vector2 gainAnchor;
        bool newGain;
        bool InCareRoom=>page is Page.Home or Page.Rest or Page.Kitchen or Page.Bath or Page.Sun or Page.Toys;

        // Respond to a committed restoration, never a predicted reward or
        // a rise from e.g. cancelling a training round. Clip to actual gain.
        void DrawCareGain(){
            for(int i=0;i<m.PendingGain.Length;i++){
                double amount=m.PendingGain[i];
                if(amount<=0)continue;
                m.PendingGain[i]=0;
                gainTime=time;gainRoom=page;gainNeed=i;newGain=true;
                gainText=needs[i]+"  +"+(amount<.05?"<0.1":amount.ToString("0.#",System.Globalization.CultureInfo.InvariantCulture));
            }
            float age=time-gainTime;
            if(!InCareRoom||gainRoom!=page||age>=1.8f||!visible||takingPhoto||d.Sleeping)return;
            // Project once. A chew, a jump or a camera turn must not shake
            // the number that the player is trying to read.
            if(newGain){
                gainAnchor=ui.Local(world.View.WorldToScreenPoint(pet.Root.TransformPoint(pet.FaceOrigin)));
                newGain=false;
            }
            float lift=d.Reduced?0:35*Ramp(age,.06f,1.76f);
            float opacity=1-Ramp(age,1.24f,1.8f);
            float x=Clamp(gainAnchor.x,81,309);
            float y=Clamp(gainAnchor.y-98-82*Ramp(d.Stage,2,9)-lift,page==Page.Home?282:245,397);
            // Leave the moving lamp visible while sunbathing.
            if(page==Page.Sun)y=Max(311,y);
            Color tone=tones[gainNeed];
            ui.Box(x-73,y-17,146,40,20,Alpha(Navy,.37f*opacity));
            ui.Box(x-73,y-20,146,40,20,Alpha(tone,opacity));
            ui.Gradient(x-71,y-18,142,36,18,Alpha(Slate,opacity),Alpha(Navy,opacity));
            ui.Icon(symbols[gainNeed],x-51,y,23,Alpha(tone,opacity));
            ui.Text(gainText,x+12,y,16,Alpha(White,opacity),true);
            if(d.Reduced)return;
            float pop=Wave(age,0,.38f,1.13f);
            for(int side=-1;side<=1;side+=2){
                float sx=x+side*(62+18*pop),sy=Max(y-9-12*age,page==Page.Home?266:226);
                ui.Icon(side<0?"spark":"heart",sx,sy,16*pop,Alpha(tone,pop));
            }
        }

        // A small follow-through after the action's own contact animation.
        // Do not compete with a new finger drag or the next toy interaction.
        void EnjoyCare(ref Pose q,float side){
            float age=time-gainTime;
            if(!InCareRoom||gainRoom!=page||age<.3f||age>=1.8f||p.Held||d.Sleeping||gainNeed<0)return;
            float beam=Wave(age,.31f,.93f,1.77f);
            float delight=HoldPose(age,.57f,.77f,.94f,1.12f);
            q.Beam(.57f*beam);
            q.flare+=.45f*beam;
            q.Squeeze(.96f*delight);
            q.roll+=side*4*beam;
            q.nod+=5*delight;
        }
    }
}
