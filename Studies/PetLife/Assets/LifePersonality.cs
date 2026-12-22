using UnityEngine;
using static UnityEngine.Mathf;
using static AlienPet.Abyss.PetUI;

namespace AlienPet.Abyss
{
    public sealed partial class LifeGame
    {
        void AtRest(ref Pose q,Lineage dna,float side){
            float tired=d.Recovery!=0?1:1-Ramp((float)d.Need[2],7,34);
            float sad=1-Ramp((float)d.Need[3],11,47);
            float low=Max(tired,sad);
            q.lids=Max(q.lids,.42f*tired+.16f*sad);
            q.emotion=-low*.83f;
            q.smile-=.82f*low;
            q.nod-=low*8;
            q.squash-=tired*.12f;
            if(page==Page.Home){
                HomePose(ref q,side,tired,sad);
                return;
            }
            // In the care rooms the available food, tools and owner now
            // decide where to look. Keep the album pose repeatable.
            if(page!=Page.Album||p.Held||acting!=Act.None&&time-actedAt<2.13f)return;
            float t=Repeat(clock*(.96f+.018f*dna.Curve),18.6f);
            float peek=HoldPose(t,.25f,.48f,.93f,1.55f);
            q.gaze=side*(peek*.49f-.7f*HoldPose(t,2.61f,2.76f,3.13f,3.72f));
            q.up=.45f*peek;
            q.roll=-side*(peek*10-5*Wave(t,2.63f,3.15f,3.86f));
            q.focus=peek*.85f;
        }

        void Signature(ref Pose q,Lineage dna,float side,float age){
            if(dna.Stage<1||d.Reduced)return;
            // Learned greetings and toy replies have their own timing.
            if(dna.Stage>=2&&dna.Species>=0&&(page==Page.Home&&roam.Act==PauseAct.Welcome||
                page==Page.Toys&&toy==dna.MemoryToy&&span>0))return;
            int main=dna.Main;
            float a=page==Page.Toys&&span>0?.52f*Sin(Phase*PI):
                acting==Act.Win||acting==Act.Joy?Wave(age,.37f,.91f,1.56f):0;
            if(page==Page.Home&&clock>0&&!roam.Walking&&!Attention&&d.Recovery==0){
                float at=roam.Time;
                if(roam.Act==PauseAct.Welcome)a=Max(a,Wave(at,.13f,.57f,1.23f));
                // Keep the three E9 keepsakes out of the crawl. Each comes
                // back during its own rest, with the skill it belonged to.
                if(dna.Stage==9&&roam.Act is PauseAct.Listen or PauseAct.Dance or PauseAct.Bow){
                    int i=roam.Act==PauseAct.Listen?0:roam.Act==PauseAct.Dance?1:2;
                    var past=d.Album[2+3*i];
                    a=Wave(at,.42f,1.65f,2.82f);
                    main=past.Skill>=0?past.Skill:past.Form.Main;
                    if(past.Toy>=0&&a>.02f)ui.Icon(ToyIcons[past.Toy],111+84*i,244,24*a,Alpha(ToyInk[past.Toy],a));
                }
            }
            if(a<=0)return;
            if(dna.Family==10)main=Max(d.Favorite,0)%4;
            for(int i=0;i<2;i++){
                float w=i==0?a:a*dna.Stage*.054f;
                switch(i==0?main:dna.Second){
                    case 0:q.squash-=.098f*w;q.flare+=.64f*w;q.nod+=8*w;break;
                    case 1:q.tip+=side*.095f*w;q.lean-=side*6*w;q.rise+=.064f*w;break;
                    case 2:q.twist+=side*23*w;q.roll+=side*8*w;break;
                    case 3:q.squash+=.065f*w;q.rise+=.08f*w;q.flare+=w*.42f;break;
                }
                if(dna.Family<4||dna.Family==10)break;
            }
        }

        void Dream(ref Pose q,float breath){
            float yawn=Wave(clock,.07f,.57f,1.31f), nap=Ramp(clock,.61f,1.62f);
            q.lids=Ramp(clock,0,.49f);
            q.emotion=-.5f*nap;q.purse=yawn;
            q.nod=12*yawn-9*nap;q.roll=11*nap;
            q.squash=.09f*yawn-.172f*nap+breath*.027f;
            q.gape=yawn*.93f+.10f*nap*(1+breath);
            q.smile=.34f*nap;q.blush=.31f*nap;
            if(d.Reduced||nap<.99f)return;
            float f=Repeat(clock-1.62f,2.85f)/2.85f;
            float r=Sin(PI*f)*(.89f+.11f*breath);
            float x=235+44*f+8*Sin(PI*2*f),y=437-116*f;
            ui.Arc(x,y,13*r,1.5f,0,2*PI,Alpha(Mint,.72f*r));
            ui.Dot(x-4*r,y-6*r,2*r,Alpha(White,r));
        }

        void PlayFace(ref Pose q){
            q.up=-.54f;
            if(span<=0){
                if(toy==1){q.squash=-.065f*squish;q.nod=-11*squish;}
                return;
            }
            float f=Phase,a=Sin(PI*f);
            q.Beam(a*.68f);
            switch(toy){
                case 0:
                    float sec=span-response;
                    float catchAt=Wave(sec,volley.Hit-.056f,volley.Hit+.021f,volley.Hit+.16f);
                    q.gaze=Clamp((volley.Position.x-px)/100,-1,1);
                    q.up=Clamp((py-94-volley.Position.y)/85,-1,1);
                    q.focus=1-catchAt;
                    q.lids=Max(q.lids,catchAt);q.joy=catchAt;
                    q.nod=8*q.up-12*catchAt;q.gape=.36f*a+.27f*catchAt;
                    q.tip=.045f*way*a;q.flare=catchAt;
                    break;
                case 1:case 5:case 8:
                    float beat=Sin(f*PI*(toy==5?16:6));
                    q.roll=beat*a*8;q.gaze=.65f*beat;q.gape=.27f*(1-beat)*a;
                    q.nod=-10*Abs(beat)*a;q.flare=a*.62f;
                    break;
                case 2:case 3:
                    q.cheeks=a;q.purse=a*1.3f;q.up=a;q.gape=.34f*a;
                    q.nod=8*a;q.focus=a;
                    break;
                case 4:q.Squeeze(a*1.25f);q.gape=.59f*a;q.flare=a;break;
                case 6:case 7:q.gaze=-turn*.069f;q.tip=-turn*.006f;q.focus=a;break;
            }
        }
    }
}
