using UnityEngine;
using static UnityEngine.Mathf;

namespace AlienPet.Abyss
{
    public sealed partial class LifeGame
    {
        // Private timing stream. Looking around never advances a training
        // random sequence, modifies the pet's genes or writes to its save.
        uint reflexState;
        float NextReflex(){
            if(reflexState==0){
                reflexState=1;
                for(int i=0;i<d.Seed.Length;i++)reflexState=unchecked(reflexState*31+d.Seed[i]);
                reflexState|=1;
            }
            reflexState^=reflexState<<13;
            reflexState^=reflexState>>17;
            reflexState^=reflexState<<5;
            return (reflexState>>8)*(1f/16777216);
        }

        float blinkAt,blinkWidth,blinkClock;
        bool blinkTwice;
        float Blinking(){
            // lifeTime freezes on the glass pause screen. A pose may query
            // this twice during a retry, so never advance by dt here.
            if(blinkWidth==0||lifeTime<blinkClock||lifeTime-blinkAt>blinkWidth*(blinkTwice?2.32f:1)){
                float fatigue=d.Recovery!=0?1:1-Ramp((float)d.Need[2],8,52);
                float lonely=1-Ramp((float)d.Need[3],10,42);
                blinkAt=lifeTime+Lerp(2.05f,4.89f,NextReflex())*(1-.32f*fatigue);
                blinkWidth=.206f+.066f*NextReflex()+.17f*fatigue+.05f*lonely;
                blinkTwice=!d.Reduced&&fatigue<.51f&&NextReflex()<.15f;
            }
            blinkClock=lifeTime;
            float f=(lifeTime-blinkAt)/blinkWidth;
            if(f<0)return 0;
            if(blinkTwice&&f>1)f-=1.32f;
            // Fast closure, a moment of real contact, then slower reopening.
            return HoldPose(f,0,.29f,.49f,1);
        }

        Follow neckAim;
        Page watching;
        float glanceAt,fixation,ownerAt;
        Vector2 interest;

        // Pick something actually present in the room. The first apple is
        // centred, unlike the tray after the feeding lesson.
        Vector2 LookFor(){
            int need=Lowest();
            switch(page){
                case Page.Home:
                    if(d.Need[need]<60)return new Vector2((60+90*need-px)/155,-.81f);
                    break;
                case Page.Rest:
                    if(d.Recovery!=1)return new Vector2(need%2==0?-.64f:.64f,-.8f);
                    break;
                case Page.Kitchen:
                    if(d.Need[0]<90&&d.Opening!=6)return new Vector2(d.Guided?0:-.74f,-.83f);
                    break;
                case Page.Bath:return new Vector2((d.Bath-1)*.79f,-.85f);
                case Page.Sleep:return new Vector2(NextReflex()<.5f?-.44f:.44f,-.76f);
                case Page.Toys:return new Vector2(0,-.84f);
            }
            return new Vector2(0,.17f);
        }

        void Attend(ref Pose q,Lineage dna){
            pet.SkullLook=null;
            if(d.Reduced||d.Sleeping||(!OrbitRoom&&page!=Page.Exercise&&page!=Page.Arcade)){
                watching=Page.Age;
                return;
            }
            if(watching!=page||clock<=dt){
                watching=page;
                neckAim=default;
                ownerAt=-2;
                glanceAt=clock+.44f+.28f*NextReflex();
                fixation=0;
            }
            if(OrbitRoom){
                bool busy=Attention||drag>=0||page==Page.Home&&(roam.Walking||roam.Hunting||roam.Time<1.15f)||
                    page==Page.Toys&&(Busy||squish>0||playStep!=0)||
                    page==Page.Bath&&(Warming||bathDone)||page==Page.Sleep&&bed>0;
                if(busy){
                    fixation=0;glanceAt=clock+.56f;ownerAt=-2;
                }else if(page!=Page.Sun){
                    if(orbitDrag&&orbitMoved)ownerAt=clock;
                    if(fixation>0&&clock-glanceAt>fixation+1.06f){
                        fixation=0;
                        glanceAt=clock+1.25f+NextReflex()*1.85f;
                    }
                    if(clock>=glanceAt&&fixation==0){
                        interest=LookFor();
                        fixation=.38f+.48f*NextReflex();
                    }
                    float f=clock-glanceAt;
                    float seek=HoldPose(f,0,.058f,fixation,fixation+.074f);
                    // A glance back to the keeper before the chin lifts.
                    float owner=Max(HoldPose(f,fixation,fixation+.09f,fixation+.58f,fixation+1.06f),
                        1-Ramp(clock-ownerAt,.25f,.73f));
                    // Leave the authored invitation, hunt and need signals
                    // in charge. Don't turn the pet's body with the camera.
                    float idle=1-Ramp(Max(Abs(q.gaze),Max(q.focus,q.lids)),.18f,.72f);
                    float room=1-Ramp(Abs(DeltaAngle(0,tilt)),40,94);
                    float weight=Max(owner,seek)*room*idle;
                    if(weight>0){
                        float lens=-Sin(tilt*Deg2Rad)*1.4f;
                        var aim=Vector2.Lerp(new Vector2(0,.18f),interest,seek*(1-owner));
                        q.gaze=Lerp(q.gaze,aim.x+lens,weight);
                        q.up=Lerp(q.up,aim.y,weight);
                        q.focus+=.29f*weight;
                        q.nod+=2.8f*owner*weight;
                    }
                    if(page==Page.Kitchen&&d.Opening==5)q.gaze=0;
                }
            }
            // The shader's irises can dart immediately. Keep the separate
            // skull bearing inertial, especially for a large adult crown.
            var aimNow=new Vector4(Clamp(q.gaze,-1,1),Clamp(q.up,-1,1),0,0);
            var neck=neckAim.To(aimNow,Lerp(21,15,dna.Stage/9f),dt);
            pet.SkullLook=neck.x;
            q.nod+=2.5f*neck.y;
            q.focus+=.17f*Clamp01((aimNow-neck).sqrMagnitude);
        }
    }
}
