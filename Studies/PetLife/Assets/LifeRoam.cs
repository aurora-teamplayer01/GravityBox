using UnityEngine;
using static UnityEngine.Mathf;
using static AlienPet.Abyss.PetUI;

namespace AlienPet.Abyss
{
    public sealed partial class LifeGame
    {
        // Only the Home portrait owns this clock. Each crossing has a look
        // ahead, an integer number of pulls, then a soft return to face front.
        // Neither the Slime solver nor the saved pet is advanced by a stroll.
        enum PauseAct { Welcome, Chase, Listen, Yawn, Dance, Ask, Groom, Bow }
        struct Stroll
        {
            public float X,From,To,Time,Duration,Pitch,Stride,Spread;
            public int Stop,Steps;
            public PauseAct Act=>(PauseAct)Stop;
            public bool Walking,Hunting;
            public float Side=>Sign(To-From);
            public float Phase=>Repeat(Stride,1);
            public float Turn=>HoldPose(Time,.08f,.46f,Duration-.45f,Duration);

            // A travelling contraction along the sole. The rear stays
            // planted while the front reaches. The two overlap, then the
            // front grips the deck while the back catches up. Their mean
            // carries the root and the half-difference deforms the sole.
            public void Pull(){
                float u=Clamp01((Time-.39f)/(Steps*Pitch));
                Stride=Steps*Lerp(u,SmoothStep(0,1,u),.18f);
                float phase=Phase;
                float lead=Ramp(phase,0,.74f),tail=Ramp(phase,.26f,1);
                X=Lerp(From,To,(Floor(Stride)+.5f*(lead+tail))/Steps);
                Spread=Abs(To-From)*.5f*Max(0,lead-tail)/Steps;
            }
        }
        Stroll roam;
        float HomeDepth=>page==Page.Home?roam.X*Sin(tilt*Deg2Rad):0;
        // Deck pixels to rig units at the Home camera scale. A little
        // compliance remains in the gel for larger bodies.
        float CrawlSpread=>page==Page.Home&&!d.Reduced&&clock>0?
            Min(.13f,roam.Spread/(1600*Cloud.Unit)):0;
        bool Attention=>p.Held||p.Up||p.Down||acting!=Act.None&&time-actedAt<2.32f;
        const int Stroking=1,Hugged=2;

        // Only the lab presentation grows. Keep the moving footprint and the
        // physical training creature independent of the pet's inventory.
        float PortraitBonus=>Ramp(d.Stage,0,2)*(1-Ramp(d.Stage,2,5));
        float HomeSize=>Lerp(1.58f,1.12f,Ramp(d.Stage,0,5))-.31f*Ramp(d.Stage,5,9)+.154f*PortraitBonus;
        void RoamDeck(){
            int stage=d.Stage;
            // Leave room for the wide mantle and crown at a stop, including
            // during the squash when a player pats an adult at the edge.
            factor=HomeSize;
            if(clock<=dt||roam.Duration<=0)
                roam=new Stroll{Duration=1.24f};
            if(d.Reduced){
                roam=default;
                return;
            }
            if(Attention||roam.Walking&&d.Recovery!=0){
                // Stop on the last painted foot. A tap during the hunt must
                // not resume half a tongue flick on releasing the finger.
                roam.Walking=false;roam.Time=0;roam.Duration=1.24f;roam.Stop=0;
                roam.Stride=0;
            }else{
                float pep=Ramp((float)d.Need[2],5,45);
                roam.Time+=dt*Lerp(.71f,1,pep);
                if(roam.Time>=roam.Duration){
                    roam.Time-=roam.Duration;
                    if(roam.Walking||d.Recovery!=0){
                        if(roam.Walking)roam.X=roam.To;
                        roam.Walking=false;
                        roam.Stop=roam.Stop%(int)PauseAct.Bow+1;
                        roam.Duration=roam.Act switch{
                            PauseAct.Chase=>4.25f,PauseAct.Yawn=>4.53f,
                            PauseAct.Ask=>4.15f,PauseAct.Groom=>3.86f,_=>3.62f
                        };
                    }else{
                        var dna=m.Dna;
                        float direction=Abs(roam.X)<1?(dna.Side<0?-1:1):-Sign(roam.X);
                        float edge=Lerp(83,38,Ramp(stage,0,8))-14*PortraitBonus;
                        float reach=roam.Act switch{
                            PauseAct.Listen=>.29f,PauseAct.Yawn=>.68f,
                            PauseAct.Ask=>.16f,PauseAct.Groom=>.81f,_=>1
                        };
                        roam.From=roam.X;
                        roam.To=direction*edge*reach*Lerp(.6f,1,pep);
                        roam.Steps=Max(1,CeilToInt(Abs(roam.To-roam.From)/28));
                        roam.Pitch=.535f+.012f*stage-.026f*dna.Curve;
                        roam.Duration=.39f+roam.Steps*roam.Pitch+.34f;
                        roam.Walking=true;
                    }
                }
            }
            if(roam.Walking)roam.Pull();
            else if(roam.Spread>0){
                // A finger pins the centre immediately. Let the extended
                // outside edge recoil instead of popping back in one frame.
                roam.Spread*=Exp(-26*dt);
                if(roam.Spread<.01f)roam.Spread=0;
            }
            // The pet walks along a fixed path on the deck. Seen from the
            // side this becomes a walk in depth, not a sideways moonwalk.
            px+=roam.X*Cos(tilt*Deg2Rad);
            py-=PetWorld.Rise(HomeDepth);
        }

        void TouchPet(){
            if(p.Down){
                // Use the snout the player actually saw, along with a forgiving
                // footprint. The empty space behind a passing pet stays free
                // to pivot the room. No mesh/collider query on the idle path.
                Vector2 face=ui.Local(world.View.WorldToScreenPoint(pet.Root.TransformPoint(pet.MouthLocal)));
                var foot=ui.Local(world.View.WorldToScreenPoint(pet.Root.position));
                float radius=Min(109,(72+3*d.Stage)*Max(1,HomeSize));
                bool bodyHit=p.In(foot.x-radius,foot.y-151*HomeSize,radius*2,151*HomeSize+21);
                if(bodyHit||p.Distance(face.x,face.y-31)<radius){
                    p.Down=false;drag=Stroking;
                    Sound(d.Need[3]<25?"creature_hmph":"creature_ack_1");
                    React(Act.Poke);
                    contact=Clamp((p.X-face.x)/62,-1,1);
                }else if(p.In(0,216,390,348)){
                    StartOrbit(false);
                    p=default;
                }
            }
            if(drag==Stroking&&(travel>=80||p.Up&&p.Distance(firstX,firstY)>=80)){
                Soothe();
                nuzzle=default;nuzzleHold=0;
                contact=Clamp((p.X-px)/68,-1,1)*Cos(tilt*Deg2Rad);
                drag=Hugged; // Finish this stroke without starting a camera drag.
            }
        }

        void Crawl(ref Pose q){
            float side=roam.Side,turning=roam.Turn;
            float look=HoldPose(roam.Time,0,.19f,roam.Duration-.48f,roam.Duration-.16f);
            // Eyes lead, the body loads against the rear grip and the
            // throat swells just after the new front contact takes weight.
            float load=Wave(roam.Time,.09f,.29f,.45f);
            float extend=Wave(roam.Phase,0,.27f,.68f);
            float gather=Wave(roam.Phase,.43f,.74f,1);
            float settle=Wave(roam.Time,roam.Duration-.46f,roam.Duration-.27f,roam.Duration);
            q.gaze=side*.86f*look;
            q.focus=.74f*look;
            q.up=-.23f*look-.16f*extend+.19f*gather;
            q.twist=-side*(32*turning+5*extend);
            q.tip=side*(.109f*extend-.051f*gather-.078f*load+.049f*settle);
            q.roll=side*(3*gather-4*extend+2*load);
            q.rise+=.054f*gather-.066f*extend-.036f*load-.028f*settle;
            q.squash+=.046f*gather-.071f*extend-.063f*load-.051f*settle;
            q.nod+=4*gather-4*extend-4*settle;
            q.swell+=.57f*gather+.28f*load;
            q.flare=.32f*turning+.34f*extend;
            q.purse=.36f*gather;
            q.Beam(.32f*settle);
        }

        void HomePose(ref Pose q,float side,float tired,float sad){
            roam.Hunting=false;
            if(clock<=0)return;
            if(Attention){
                if(!d.Reduced&&drag==Stroking&&p.Held){
                    float trust=Ramp(travel,6,80);
                    q.Squeeze(.76f*trust);q.tip+=.08f*trust*Clamp((p.X-px)/65,-1,1);
                    q.nod+=7*trust;
                }
                return;
            }
            if(roam.Walking){Crawl(ref q);return;}
            float t=d.Reduced?Repeat(clock,4):roam.Time;
            float bright=1-Max(sad,tired);
            if(Abs(roam.X)>1)side=-Sign(roam.X);
            if(roam.Act==PauseAct.Yawn||tired>.63f&&roam.Stop%2!=0){
                // Eyes close, jaw drops, a slow nod and a startled recovery.
                float yawn=Wave(t,.34f,1.26f,2.24f);
                float nod=Wave(t,1.59f,2.44f,3.08f),start=Wave(t,2.52f,2.81f,3.3f);
                q.gape=.87f*yawn;q.purse=yawn;q.lids=Max(q.lids,yawn+nod);
                q.nod+=13*yawn-9*nod+7*start;
                q.rise+=.095f*yawn-.10f*nod;
                q.squash+=.066f*yawn-.085f*nod;
                q.roll+=side*9*nod;q.focus=start;
            }else if(sad>.5f&&roam.Stop%2!=0){
                // Pout, glance back at the owner, then soften into a smile.
                float pout=HoldPose(t,.27f,.95f,1.64f,2.28f),peek=Wave(t,1.48f,2.16f,2.88f);
                q.twist+=side*28*pout;q.gaze=side*(peek-.92f*pout);
                q.cheeks=pout;q.purse=pout;q.smile-=.7f*pout;
                q.nod-=8*pout;q.roll=side*11*peek;
                q.Beam(.82f*Wave(t,2.16f,2.81f,3.62f));
            }else if(tired>.63f){
                float breath=Wave(t,.04f,.62f,1.21f);
                q.lids=Max(q.lids,.87f*breath);q.purse=.56f*breath;
                q.gape=.34f*breath;q.rise+=.046f*breath;q.swell=.67f*breath;
            }else if(roam.Act==PauseAct.Chase&&!d.Reduced){
                roam.Hunting=true;
                HoverMote(ref q,side,t);
            }else if(roam.Act==PauseAct.Listen){
                // Follow a noise, then wag the whole crown on the reply.
                float listen=HoldPose(t,.18f,.48f,1.12f,1.62f);
                float answer=Wave(t,1.32f,1.75f,2.05f)+.8f*Wave(t,1.97f,2.28f,2.79f);
                q.up=.64f*listen;q.gaze=side*.73f*listen;q.focus=listen;
                q.roll=side*(11*listen-8*answer);q.gape=.45f*answer;
                q.flare=answer;q.rise+=.062f*listen;q.squash-=.081f*answer;
                q.Squeeze(.77f*answer);
            }else if(roam.Act==PauseAct.Dance){
                float fun=HoldPose(t,.36f,.92f,2.08f,2.85f);
                float sway=side*Sin(6*t)*fun;
                q.tip=.131f*sway;q.roll=11*sway;q.twist=-16*sway;
                q.squash+=.05f*Cos(12*t)*fun;q.Squeeze(.84f*fun);
                q.flare=fun;q.gape=(.36f+.17f*Sin(12*t))*fun;
            }else if(roam.Act==PauseAct.Ask){
                // Glance at the real low gauge and back at the player.
                int need=Lowest();
                float glance=HoldPose(t,.22f,.56f,1.48f,1.98f);
                float plea=Wave(t,1.71f,2.41f,3.38f);
                float target=Clamp((60+90*need-px)/104,-1,1);
                q.gaze=glance*target;q.up=-.92f*glance+.48f*plea;
                q.nod+=6*plea-8*glance;q.roll=-target*9*glance;
                q.purse=plea;q.gape=.44f*plea;q.focus=plea;
                q.swell=Wave(t,.75f,1.04f,1.51f);
                q.Beam(.51f*plea);
            }else if(roam.Act==PauseAct.Groom){
                // Check a shoulder, give the fins a shake and settle.
                float inspect=HoldPose(t,.19f,.64f,1.01f,1.62f);
                float shake=HoldPose(t,1.35f,1.66f,2.06f,2.63f);
                float flick=shake*Sin(18*t);
                q.twist=-side*32*inspect+14*flick;q.tip=.081f*flick;
                q.gaze=side*inspect;q.up=-.84f*inspect;
                q.roll=7*flick;q.flare=shake;q.squash-=.051f*shake;
                q.Squeeze(shake);q.Beam(.56f*Wave(t,2.33f,2.76f,3.32f));
            }else if(roam.Act==PauseAct.Bow){
                float bow=Wave(t,.43f,1.12f,1.69f),proud=Wave(t,1.05f,1.9f,2.63f);
                q.rise+=.073f*proud-.11f*bow;q.squash+=.046f*proud-.121f*bow;
                q.nod+=8*proud-13*bow;q.Squeeze(bow);
                q.flare=proud;q.Beam(.77f*proud);q.gape=.29f*proud;
            }else{
                float hello=Wave(t,.05f,.52f,1.23f);
                q.gaze=side*.43f*hello;q.roll=-side*9*hello;q.up=.46f*hello;
                q.Beam(.65f*bright*hello);q.rise+=.063f*hello;
            }
        }

        void HoverMote(ref Pose q,float side,float t){
            float fly=HoldPose(t,.08f,.55f,2.11f,2.49f);
            float u=InverseLerp(.08f,2.49f,t);
            // Project the lure on the same world axis as the crawl. At
            // 180° the hunt should now point back into the room as well.
            float along=side*(124-151*u+15*Sin(3*PI*u));
            float x=along*Cos(tilt*Deg2Rad);
            float y=350-41*Sin(PI*u)+15*Sin(3*PI*u)-4*d.Stage
                -PetWorld.Rise((roam.X+along)*Sin(tilt*Deg2Rad));
            if(fly>0){
                float dart=Ramp(t,1.62f,2.22f);
                if(dart>0){
                    var mouth=ui.Local(world.View.WorldToScreenPoint(pet.Root.TransformPoint(pet.MouthLocal)));
                    x=Lerp(x,mouth.x-px+side*22*Cos(tilt*Deg2Rad),dart);
                    y=Lerp(y,mouth.y+16,dart);
                }
                ui.Glow(px+x,y,25*fly,Alpha(Gold,.64f*fly));
                ui.Dot(px+x,y,3.6f*fly,White);
                q.gaze=along*.01f*fly;q.up=Lerp(.91f,-.59f,dart)*fly;
                q.focus=fly;q.tip=along*.0008f*fly;
            }
            float sniff=Wave(t,2.34f,2.82f,3.05f)+.6f*Wave(t,2.95f,3.16f,3.38f);
            float sneeze=Wave(t,3.25f,3.43f,3.93f);
            q.nod+=9*sniff-14*sneeze;q.rise+=.08f*sniff-.13f*sneeze;
            q.squash+=.039f*sniff-.13f*sneeze;q.Squeeze(sneeze);
            q.gape+=.71f*sneeze;q.purse=sniff;
        }

        void HomeSpecimen(ref Pose q,ref float fan,ref float reach,ref float tongueReach){
            if(clock<=0||Attention)return;
            if(roam.Walking){
                fan=.12f*roam.Turn+.24f*Wave(roam.Phase,.31f,.62f,.96f);
                reach=.122f*Wave(roam.Phase,0,.28f,.73f)-.046f*Wave(roam.Time,.08f,.32f,.47f);
            }else if(roam.Hunting){
                float t=roam.Time;
                float prowl=HoldPose(t,.25f,.97f,1.64f,2.09f);
                float snap=Wave(t,1.75f,2.13f,2.64f);
                fan=prowl+.6f*snap;
                q.squash+=.10f*snap-.123f*prowl;q.nod+=8*snap;
                q.gape+=.63f*snap;q.smile+=snap;q.flare+=snap;
                reach=.28f*snap-.075f*prowl;
                tongueReach=.92f*Wave(t,1.84f,2.16f,2.69f);
            }
        }
    }
}
