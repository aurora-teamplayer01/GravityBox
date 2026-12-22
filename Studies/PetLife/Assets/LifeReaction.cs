using UnityEngine;
using static UnityEngine.Mathf;
using static AlienPet.Abyss.PetUI;

namespace AlienPet.Abyss
{
    public sealed partial class LifeGame
    {
        Vector2 snackStart;
        void SwallowSnack(float t){
            // The mouth is a point in the rotating skull, not a fixed HUD slot.
            Vector2 lips=ui.Local(world.View.WorldToScreenPoint(pet.Root.TransformPoint(pet.LipSurface())));
            if(taste==0)seedLip=lips;
            float u=Ramp(t,0,.205f);
            Vector2 at=Vector2.Lerp(snackStart,lips,u);
            at.y-=Sin(u*PI)*8;
            int mark=ui.VertexMark;
            Food(taste,at.x,at.y);
            ui.ShrinkAfter(mark,at.x,at.y,1-Ramp(t,.05f,.25f));
        }
        void Reaction(ref Pose q,float t,float side){
            switch(acting){
                case Act.Peek:
                case Act.Poke:
                    float flinch=Wave(t,0,.094f,.24f);
                    float surprise=Wave(t,.085f,.29f,.61f);
                    float study=HoldPose(t,.22f,.48f,.71f,1.14f);
                    q.tip+=contact*(.14f*study-.07f*flinch);q.roll-=12*contact*study;
                    q.squash+=-.108f*flinch+.079f*surprise;
                    q.nod+=9*surprise-6*flinch;q.gaze+=contact*study;
                    q.purse=surprise;q.gape=.64f*surprise;q.focus=surprise;
                    q.lids=Max(q.lids,flinch);q.flare=surprise;q.Beam(study*.72f);
                    break;
                case Act.Cuddle:
                    if(page==Page.Home&&!d.Reduced){Nuzzle(ref q,t);break;}
                    float love=HoldPose(t,0,.18f,.83f,1.32f);
                    float rub=Sin(t*6.63f+.27f)*love;
                    q.tip+=.132f*rub;q.lean=-4*rub;q.roll=12*rub;
                    q.squash-=.09f*love;q.nod=9*love;
                    q.Squeeze(love);q.gape=.17f*love;
                    if(!d.Reduced){
                        FloatHeart(t,side);FloatHeart(t-.31f,-side);
                    }
                    break;
                case Act.Bite:Chew(ref q,t,side);break;
                case Act.Soap:case Act.Rinse:case Act.Dry:
                    Clean(ref q,t,side);break;
                case Act.No:case Act.Miss:
                    float huff=HoldPose(t,0,.13f,.63f,1.16f);
                    float disagree=Sin(14*t)*huff;
                    q.smile-=huff*1.12f;q.purse=huff*.8f;q.gape=.22f*huff;
                    q.lids=Max(q.lids,huff*.64f);q.emotion=-huff;
                    q.cheeks=huff;q.nod=-11*huff;
                    if(acting==Act.No){
                        q.twist=24*disagree;q.gaze=-.86f*disagree;q.tip=disagree*.06f;
                        q.roll=5*disagree;
                    }else{
                        q.gaze=.62f*huff*side;q.roll=8*huff*side;q.up=-huff;
                    }
                    break;
                case Act.Hit:
                    float clap=Wave(t,0,.17f,.42f);
                    q.Beam(clap);q.flare=clap;q.nod=-10*clap;q.gape=clap*.58f;
                    break;
                case Act.Win:case Act.Joy:
                    bool win=acting==Act.Win;
                    Hop(ref q,t,side,win?40:24);
                    if(win){
                        Hop(ref q,t-.79f,-side,27);
                        FloatHeart(t-.31f,side);FloatHeart(t-1.05f,-side);
                    }
                    break;
            }
        }
        // A slow scratch keeps the cheek against the finger. On release
        // the chin comes up first, then the eyes look back at the keeper.
        Follow nuzzle;
        float nuzzleHold;
        void Nuzzle(ref Pose q,float t){
            float actualTime=t;
            bool rubbing=drag==Hugged&&p.Held;
            if(rubbing)nuzzleHold=Max(0,t-.24f);
            t-=nuzzleHold;
            float x=Clamp((p.X-px)/69,-1,1);
            float sweep=Clamp(p.DX/Max(dt*285,1),-1,1);
            float height=Clamp((420-p.Y)/72,-1,1);
            float local=1-Ramp(Abs(p.X-px),76,145);
            float turnToHand=Cos(tilt*Deg2Rad);
            var goal=new Vector4((.74f*x+.31f*sweep)*turnToHand,height,1,sweep*turnToHand)*local;
            var lean=nuzzle.To(rubbing?goal:default,rubbing?24:10,dt);
            if(rubbing&&lean.z>.5f)contact=lean.x;
            float settle=HoldPose(t,.02f,.19f,.62f,1.32f);
            float direction=Clamp(lean.x+(1-lean.z)*contact*Wave(t,0,.27f,.78f),-1,1);
            float lift=Wave(t,.34f,.7f,1.18f)*(1-lean.z);
            q.tip+=.152f*direction;
            q.lean-=7.6f*direction;q.roll+=13*direction+3*lean.w;
            q.twist-=12*direction;
            q.rise+=.061f*lean.y+.085f*lift;
            q.nod+=13*lift+7*lean.z;
            q.squash+=-.123f*Max(settle,lean.z)+.11f*lift;
            q.gape+=.21f*settle+.16f*lift;
            q.Squeeze(Max(lean.z,.94f*settle));
            q.focus+=.46f*lift;
            q.flare+=.45f*lift;
            float side=firstX<px?-1:1;
            FloatHeart(actualTime,side);FloatHeart(actualTime-.31f,-side);
        }
        void FloatHeart(float t,float side){
            if(t<=0||t>=1.14f||d.Reduced)return;
            float u=t/1.14f,alpha=Sin(u*PI);
            float x=px+side*(66+38*u+9*Sin(u*PI*2)),y=py-117-111*u;
            ui.Glow(x,y,27*alpha,Alpha(Peach,alpha*.57f));
            ui.Icon("heart",x,y,10+16*alpha,Alpha(Peach,alpha));
        }
        static void Hop(ref Pose q,float t,float side,float height){
            if(t<0||t>1.08f)return;
            float crouch=Wave(t,0,.12f,.25f),land=Wave(t,.54f,.68f,.86f);
            float fly=InverseLerp(.19f,.612f,t);
            float arc=4*fly*(1-fly);
            q.squash+=-.159f*crouch+.127f*Wave(t,.12f,.29f,.51f)-.145f*land+.04f*Wave(t,.68f,.84f,1.08f);
            q.jump+=height*arc;
            q.nod+=10*arc-9*(crouch+land);
            q.roll+=side*(8*arc-5*land);q.lean+=side*arc*4;
            q.Squeeze(Max(land,Wave(t,.21f,.4f,.6f)));
            q.gape+=.57f*arc;q.flare+=arc;
            q.Beam(Wave(t,0,.48f,1.06f)*.83f);
        }

        void Clean(ref Pose q,float t,float side){
            float a=HoldPose(t,0,.082f,.42f,.81f);
            bool dry=acting==Act.Dry;
            float shake=Sin(t*(dry?27:12))*a;
            q.twist=(dry?23:8)*shake;
            q.roll=shake*9;q.tip=shake*.111f;q.flare=a;
            q.nod=(acting==Act.Rinse?10:-5)*a;
            q.Squeeze(a);q.gape=a*.34f;q.squash=-.096f*a;
            if(dry)Hop(ref q,t-.51f,side,20);
            if(t>=.8f||d.Reduced)return;
            for(int i=0;i<6;i++){
                float u=Clamp01((t-i*.047f)/.56f);
                if(u<=0||u>=1)continue;
                float r=Sin(PI*u);
                float x=px+(i%2==0?1:-1)*(58+u*(64+4*i));
                float y=py-87-i*11-u*(125+i*4)+(dry?175:87)*u*u;
                ui.Icon(dry?"spark":acting==Act.Soap?"bubble":"drop",x,y,(dry?20:17)*r,Alpha(dry?Gold:Mint,r));
            }
        }

        void Chew(ref Pose q,float t,float side){
            if(drag>=0)return;
            float open=Wave(t,0,.125f,.265f);
            float chomp=Wave(t,.15f,.28f,.41f)+.76f*Wave(t,.39f,.51f,.65f);
            float gulp=Wave(t,.56f,.745f,.95f);
            float after=HoldPose(t,.78f,1.02f,1.31f,1.85f);
            q.gape+=open+.36f*Wave(t,.28f,.4f,.505f);
            q.squash+=.062f*open-.08f*chomp+.065f*gulp;
            q.tip+=.055f*side*Sin(14*t)*chomp;q.gaze=contact*open;
            q.nod+=-9*chomp+13*gulp;
            q.cheeks=HoldPose(t,.17f,.31f,.59f,.77f);
            q.swell=Wave(t,.66f,.83f,1.02f);
            q.lids=Max(q.lids,Max(chomp,gulp));
            q.joy=chomp;q.Beam(gulp*.54f);
            if(d.ExtraMeals>0){
                // Three increasingly round tummies, then one tiny hiccup.
                // The final grain of food lands before the belly expands.
                float round=HoldPose(t,.62f,.94f,1.53f,2.21f);
                float huff=Wave(t,1.18f,1.36f,1.59f);
                float hiccup=Wave(t,1.49f,1.61f,1.82f);
                float weight=.72f+.12f*d.ExtraMeals;
                q.swell+=weight*round;
                q.cheeks+=round*.65f;
                q.squash+=-.16f*weight*round+.15f*hiccup;
                q.nod+=-11*round+13*hiccup;
                q.roll+=side*(8*round-12*hiccup);
                q.jump+=weight*12*hiccup;
                q.gape+=.52f*huff+.28f*hiccup;
                q.Squeeze(.87f*round);
                return;
            }
            // Keep the release and contact timings fixed to the disappearing
            // snack. Flavour changes the chewing rhythm and the second beat.
            switch(taste){
                case 0: // Crisp crunch, puff out a seed and watch it go.
                    q.Beam(after*.9f);q.gape+=.34f*after;
                    q.cheeks+=.45f*chomp;q.nod+=8*Wave(t,.99f,1.21f,1.54f);
                    float blow=Wave(t,1.34f,1.62f,1.91f);
                    float watch=HoldPose(t,1.61f,1.92f,2.18f,2.56f);
                    q.purse+=blow;q.gape+=.47f*blow;
                    q.cheeks+=Wave(t,1.25f,1.47f,1.67f);
                    q.gaze+=side*watch;q.up+=.79f*watch;q.tip+=side*.064f*watch;
                    q.roll-=side*9*watch;q.nod+=5*watch;q.Beam(.7f*watch);
                    if(!d.Reduced)AppleStar(t,side);
                    break;
                case 1: // Cradle the pastry and savour it from cheek to cheek.
                    float hug=HoldPose(t,.21f,.58f,1.51f,2.29f);
                    q.Squeeze(hug);q.roll+=side*12*hug;q.gape+=after*.13f;
                    q.squash-=.112f*hug;q.swell+=.73f*hug;
                    q.cheeks+=.75f*hug;q.twist+=side*16*Sin((t-.2f)*4.1f)*hug;
                    q.tip+=side*.09f*hug;q.nod-=6*hug;q.blush+=.51f*hug;
                    break;
                case 2: // Surprised by the heat, cool off, laugh.
                    float puff=Wave(t,1.3f,1.58f,1.81f)+.79f*Wave(t,1.75f,1.98f,2.19f);
                    q.gape+=after*.89f+.56f*puff;q.purse=Max(after,puff);
                    q.blush=after;q.focus=-after;q.flare=after;
                    q.squash+=.089f*after-.115f*puff;
                    q.nod+=13*after-12*puff;q.rise=.091f*after;
                    q.cheeks+=.94f*puff;q.swell+=.66f*puff;
                    q.Squeeze(Wave(t,2.01f,2.29f,2.58f));
                    if(!d.Reduced){Steam(t-.9f,-1);Steam(t-1.08f,1);}
                    break;
                case 3: // Freeze, shiver like a jelly, then melt.
                    float chill=HoldPose(t,.66f,.86f,1.15f,1.5f);
                    float shake=Wave(t,1.06f,1.43f,1.98f);
                    float thaw=Wave(t,1.75f,2.09f,2.53f);
                    q.focus-=chill;q.tip+=.109f*Sin((t-1)*29)*shake;
                    q.roll+=Sin((t-1)*24)*shake*10;q.squash+=.09f*chill-.14f*thaw;
                    q.lids=Max(q.lids,shake);q.purse=after;q.gape+=.45f*after;
                    q.nod+=6*chill-9*thaw;q.Squeeze(.8f*thaw);
                    if(!d.Reduced)Frost(t-.82f);
                    break;
                case 4: // Pucker, spring back up and blink in disbelief.
                    float rebound=Wave(t,1.38f,1.64f,2.01f);
                    q.squash+=-.17f*after+.169f*rebound;q.purse=after;
                    q.lids=Max(q.lids,after);q.smile-=1.17f*after;
                    q.cheeks+=after;q.nod+=13*rebound-10*after;
                    q.jump+=17*rebound;q.gape+=.78f*rebound;q.focus-=rebound;
                    q.lids=Max(q.lids,Wave(t,1.94f,2.07f,2.22f));
                    q.Beam(Wave(t,1.78f,2.17f,2.52f));
                    break;
                case 5: // Follow the heart with a short, delighted twirl.
                    Hop(ref q,t-.77f,side,29);FloatHeart(t-.91f,side);
                    float sweep=HoldPose(t,.86f,1.28f,1.54f,2.22f);
                    q.gaze+=side*.81f*sweep;q.up+=.66f*sweep;
                    q.twist+=side*22*sweep;q.tip+=side*.09f*sweep;
                    q.roll-=side*10*Wave(t,1.39f,1.71f,2.21f);
                    q.Squeeze(Wave(t,1.79f,2.07f,2.47f));
                    break;
            }
        }

        Vector2 seedLip;
        void AppleStar(float t,float side){
            // Release from the last painted mouth. After launch the seed
            // travels independently, so the head can turn to follow it.
            if(t<1.54f){
                if(t>1.27f)seedLip=ui.Local(world.View.WorldToScreenPoint(pet.Root.TransformPoint(pet.MouthLocal)));
                return;
            }
            float u=(t-1.54f)/.92f;
            if(u>=1)return;
            float x=Lerp(seedLip.x,px+side*114,1-(1-u)*(1-u));
            float y=Lerp(seedLip.y,Max(264,seedLip.y-53),u)-77*Sin(u*PI);
            float star=Ramp(u,.21f,.45f)*(1-Ramp(u,.72f,1));
            float seed=Ramp(u,0,.08f)*(1-star)*(1-Ramp(u,.46f,.5f));
            if(seed>0)ui.Icon("drop",x,y,13*seed,Gold);
            if(star<=0)return;
            ui.Glow(x,y,36*star,Alpha(Gold,.63f*star));
            ui.Icon("star",x,y,(21+11*Wave(u,.27f,.43f,.58f))*star,Gold);
            ui.Icon("spark",x,y,12*star,White);
        }
        void Steam(float t,float side){
            // Three overlapping curls grow paler and thinner as they rise.
            for(int i=0;i<3;i++){
                float u=(t-.15f*i)/.91f;
                if(u<=0||u>=1)continue;
                float a=Sin(u*PI);
                float x=px+side*(65+37*u+8*Sin(2*PI*u));
                float y=py-96-122*u;
                ui.Glow(x,y,31*a,Alpha(Peach,.62f*a));
                ui.Dot(x,y,(6+11*u)*a,Alpha(White,.63f*a));
            }
        }
        void Frost(float t){
            for(int i=0;i<6;i++){
                float u=(t-i*.077f)/.81f;
                if(u<=0||u>=1)continue;
                float a=Sin(PI*u);
                float x=px+(i%2==0?1:-1)*(68+26*u+9*Cos(4*i));
                float y=py-166+13*i+68*u*u;
                ui.Glow(x,y,23*a,Alpha(Mint,.47f*a));
                ui.Icon("spark",x,y,17*a,White);
            }
        }
    }
}
