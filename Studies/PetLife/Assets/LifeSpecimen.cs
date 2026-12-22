using UnityEngine;
using static UnityEngine.Mathf;
using static AlienPet.Abyss.PetUI;

namespace AlienPet.Abyss
{
    public sealed partial class LifeGame
    {
        Follow inkPose;
        Vector4 symbiosis;

        // Four channels drive the foot, neck, tongue and direction of the curl.
        // Only the portrait uses this layer. Contact and physics remain in Slime.
        void Specimen(ref Pose q,Lineage dna,float t,float side){
            float fan=0,reach=0,tasteReach=0;
            if(d.Sleeping || d.Reduced){
                inkPose=default;symbiosis=default;
                pet.Coil=pet.Reach=0;
                return;
            }
            if(signal!=null){
                fan=Beat(4.13f,4.62f,5.14f)+Beat(6.7f,7.32f,8.2f);
            }else if(page==Page.Hatch){
                float surge=Beat(.97f,1.50f,2.21f);
                fan=Beat(.42f,.8f,1.62f)+Beat(1.62f,1.87f,2.16f);
                reach=.21f*surge;
                q.rise+=.087f*surge;q.roll+=side*10*surge;
                q.smile+=surge;q.gape+=.18f*surge;
                tasteReach=.64f*Beat(2.07f,2.37f,2.83f);
                ArrivalExpression(ref q,ref fan,ref reach,ref tasteReach,ref side);
            }else if(Performing){
                float snap=Beat(6.04f,6.62f,7.34f);
                reach=(.19f+.085f*dna.Stage/9)*snap;
                fan=Max(Beat(1.03f,1.5f,1.94f),Beat(7.09f,7.73f,8.13f));
                q.nod+=8*snap-7*fan;
                q.smile+=.54f*snap;
                q.roll+=side*(6*snap-5*fan);
                q.swell+=.95f*fan;
                tasteReach=Beat(6.25f,6.79f,7.36f);
            }else if(page==Page.Evolve&&hold>0){
                fan=Ramp(hold,.04f,.88f);
                q.squash-=.13f*fan;q.rise-=.08f*fan;
                q.up=fan;q.focus+=fan;q.gape=.36f*fan;
                q.flare=fan;q.smile+=.84f*fan;
            }else if(acting!=Act.None&&t<2.31f){
                switch(acting){
                    case Act.Poke:
                        // Pull the snout away, sniff, then snap into a grin.
                        float recoil=Wave(t,0,.11f,.28f),snap=Wave(t,.14f,.39f,.79f);
                        fan=recoil+.48f*snap;
                        reach=-.10f*recoil+.285f*snap;
                        q.smile+=snap;q.gape+=.56f*snap;
                        q.purse*=1-snap;q.flare+=snap;
                        if(Abs(contact)>.08f)side=Sign(contact);
                        tasteReach=.71f*Wave(t,.37f,.61f,.96f);
                        break;
                    case Act.Cuddle:
                        fan=Wave(t,0,.29f,1.04f);
                        reach=.145f*HoldPose(t,0,.25f,.69f,1.3f);
                        q.swell+=fan*.64f;break;
                    case Act.Bite:
                        if(drag>=0)break;
                        fan=Wave(t,.02f,.22f,.52f);
                        reach=.236f*Wave(t,0,.138f,.38f);
                        q.smile+=.78f*fan;
                        if(taste==0||taste==1||taste==5) tasteReach=.88f*Wave(t,.85f,1.19f,1.64f);
                        if(taste==2)tasteReach=Wave(t,.77f,1.36f,1.84f);
                        break;
                    case Act.Dry:case Act.Win:case Act.Joy:
                        fan=Wave(t,.08f,.19f,.37f)+Wave(t,.47f,.68f,.96f);
                        q.smile+=fan;reach=.11f*fan;
                        if(acting==Act.Win)tasteReach=.64f*Wave(t,.94f,1.21f,1.55f);
                        break;
                }
            }else if(page==Page.Home&&!p.Held&&d.Recovery==0){
                HomeSpecimen(ref q,ref fan,ref reach,ref tasteReach);
                if(roam.Hunting&&Abs(roam.X)>1)side=-Sign(roam.X);
            }
            if(dna.Stage>=2&&dna.Species>=0&&signal==null)
                Instinct(ref q,dna,t,side,ref fan,ref reach);
            q.gape=Max(q.gape,.67f*tasteReach);
            q.smile+=tasteReach*.56f;
            q.purse*=1-tasteReach;
            symbiosis=inkPose.To(new Vector4(Clamp01(fan),reach,tasteReach,side),30,dt);
            pet.Coil=symbiosis.x;
            pet.Reach=symbiosis.y;
        }
    }
}
