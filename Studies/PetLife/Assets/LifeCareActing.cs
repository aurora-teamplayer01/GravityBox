using static UnityEngine.Mathf;
using static AlienPet.Abyss.PetUI;

namespace AlienPet.Abyss
{
    public sealed partial class LifeGame
    {
        // Room acting lives in the portrait only. The fingers, lamp, blanket,
        // toy keys and reply phases already have authoritative gameplay state.
        void CareActing(ref Pose q,Lineage dna,float side){
            if(d.Reduced){
                if(page==Page.Kitchen&&drag>=0&&m.FullRefusal){
                    q.gape=0;q.purse=.8f;q.lids=Max(q.lids,.53f);
                }
                return;
            }
            EnjoyCare(ref q,side);
            float age=acting==Act.None?float.PositiveInfinity:time-actedAt;
            switch(page){
                case Page.Kitchen:MealActing(ref q,age,side,dna.CatchStyle==1);break;
                case Page.Bath:WashActing(ref q,age,side);break;
                case Page.Sun:SunActing(ref q,age,side);break;
                case Page.Sleep:BedActing(ref q,age,side);break;
                case Page.Toys:ToyActing(ref q,dna,side);break;
                case Page.Rest:
                    if(drag==1&&p.Held){
                        float trust=Ramp(travel,0,65);
                        q.tip+=.065f*q.gaze;
                        q.roll-=q.gaze*7;q.nod+=trust*8;
                        q.Squeeze(.82f*trust);
                    }else if(age>1.4f&&!p.Held&&d.Recovery!=1){
                        // Look down at the need and back at the owner.
                        int need=Lowest();
                        float ask=HoldPose(Repeat(clock,8.4f),.65f,1,1.65f,2.26f);
                        q.gaze=Lerp(q.gaze,need%2==0?-.65f:.65f,ask);
                        q.up=Lerp(q.up,-.9f,ask);q.nod-=5*ask;
                        q.purse+=.74f*ask;q.gape+=.26f*ask;
                    }
                    break;
            }
        }

        void MealActing(ref Pose q,float age,float side,bool eager){
            if(drag>=0&&p.Held){
                float near=1-Ramp(p.Distance(px,py-89),35,184);
                float look=Clamp((p.X-px)/108,-1,1);
                q.gaze=look;q.up=Clamp((py-89-p.Y)/103,-1,1);
                if(m.FullRefusal){
                    // After the third treat it pulls away before the snack reaches its lips.
                    q.gape=0;q.purse=.8f;q.cheeks=.65f;
                    q.twist=-18*look*near;q.tip=-.13f*look*near;
                    q.lids=Max(q.lids,.53f*near);q.nod+=10*near;q.smile-=.57f*near;
                    return;
                }
                // Learn the smell before tasting. Sweet foods pull the head
                // towards the hand, hot and sour ones get a cautious sniff.
                float sniff=Wave(near,.03f,.52f,.94f);
                float sniffTwice=.5f+.5f*Sin(clock*8.7f);
                float appetite=1-Ramp((float)d.Need[0],19,85);
                float want=near*(.65f+.35f*appetite);
                q.gape=.12f+.71f*want;q.purse=.52f+.48f*sniff;
                q.focus=.61f+.39f*want;q.tip+=look*.075f;
                q.rise+=.056f*want+.042f*sniff;q.nod+=6*sniff;
                q.squash+=.059f*want-.038f*sniff;
                q.flare+=.61f*want;q.Beam(.37f*want);
                switch(drag){
                    case 0:q.swell+=want*.57f;q.nod+=4*want*sniffTwice;break;
                    case 1:q.roll-=side*11*near;q.Squeeze(near*.57f);break;
                    case 2:q.twist-=look*14*near;q.gape*=.51f;q.cheeks+=sniffTwice*near;break;
                    case 3:q.gaze*=.74f;q.purse=near;q.roll+=side*8*sniff;break;
                    case 4:q.lids=Max(q.lids,.54f*near);q.smile-=.77f*near;q.nod-=8*near;break;
                    case 5:q.tip+=look*.073f;q.jump+=9*sniffTwice*want;q.Beam(want);break;
                }
            }else if(acting==Act.No&&m.FullRefusal&&age<2.11f){
                // Full belly, then a soft smile once the head shake is over.
                float rest=Wave(age,.66f,1.17f,2.1f);
                q.swell+=.94f*rest;q.squash-=.119f*rest;q.up-=.87f*rest;
                q.roll-=side*11*rest;q.Squeeze(.77f*rest);
            }else if(acting==Act.Bite&&age<2.6f){
                // Each body has its own way of catching the same morsel.
                float grab=Wave(age,0,.13f,.30f), lean=contact*grab;
                if(eager){q.rise+=.061f*grab;q.twist+=13*lean;q.tip+=.081f*lean;}
                else {q.squash-=.118f*grab;q.cheeks+=.58f*grab;q.roll-=12*lean;}
            }else if(age>1.35f&&!p.Held&&d.Need[0]<90&&d.Opening!=6){
                float t=Repeat(clock,8.9f);
                float sniff=Wave(t,1.39f,1.58f,1.82f)+.71f*Wave(t,1.74f,1.94f,2.28f);
                float want=HoldPose(t,.96f,1.32f,2.07f,2.63f);
                q.gaze=Lerp(q.gaze,-.77f,want);q.up=Lerp(q.up,-.85f,want);
                q.nod+=8*sniff;q.rise+=.063f*sniff;q.cheeks+=.53f*sniff;
                q.purse+=want;q.gape+=.32f*sniff;q.flare+=.55f*sniff;
            }
        }

        void WashActing(ref Pose q,float age,float side){
            if(Warming){
                float warmth=WarmWater;
                q.gaze=-.74f*(1-warmth);q.up=-.52f+warmth;
                q.squash-=.106f*warmth;
                q.roll+=warmth*4*Sin(time*3.1f);
                q.lids+=warmth*.76f;q.cheeks+=.65f*warmth;
                q.Beam(.78f*warmth);
                q.jump+=14*Wave(soakClock,.61f,.92f,1.16f);
                return;
            }
            if(drag>=0&&p.Held){
                float touch=washContact;
                float x=Clamp((p.X-px)/92,-1,1);
                float stroke=washStroke*touch;
                q.gaze=x;q.up=Clamp((409-p.Y)/112,-1,1);
                if(d.Bath==0){
                    // Squirm back from the soap, then giggle as it moves.
                    q.tip-=x*.09f*touch;q.roll+=x*11*touch;q.lean+=stroke*5;
                    q.gape+=.48f*touch;q.flare+=Abs(stroke)*.59f;
                    q.squash-=.068f*touch;q.Squeeze(touch*.94f);
                    q.Beam(touch*.7f);q.cheeks+=touch*(.44f+.24f*Sin(14*time));
                }else if(d.Bath==1){
                    q.up=1;q.nod+=13*touch;q.rise+=.061f*touch;
                    q.swell+=.53f*touch;q.flare+=touch*.53f;
                    q.roll-=4*x*touch;q.purse+=touch;q.gape+=.28f*touch;
                    q.lids=Max(q.lids,touch);q.cheeks+=.81f*touch;
                }else{
                    // Lean into the towel and follow the direction of wiping.
                    q.tip+=.064f*x*touch;q.twist+=11*stroke;q.roll-=10*x*touch;
                    q.squash-=.105f*touch;q.Squeeze(touch);q.blush+=.31f*touch;
                }
            }else if(bathDone){
                float ease=HoldPose(washAge,.52f,1.08f,1.66f,2.7f);
                q.Beam(.38f+.58f*ease);q.Squeeze(.94f*ease);
                q.rise+=.077f*ease;q.blush+=.7f*ease;
                q.squash-=.069f*Wave(washAge,1.3f,1.85f,2.61f);
                float proud=Wave(age,1.34f,1.8f,2.58f);
                q.twist+=side*19*proud;q.gaze-=side*.66f*proud;
                q.nod+=8*proud;q.flare+=.8f*proud;q.Beam(.7f*proud);
            }else if(age>1&&!bathDone&&!p.Held){
                float peek=HoldPose(Repeat(clock,7.1f),.23f,.5f,1.03f,1.54f);
                q.gaze=(d.Bath-1)*.9f*peek;q.up=-.88f*peek;
                q.tip+=.07f*q.gaze;q.roll-=6*q.gaze;q.focus+=peek*.7f;
            }
        }

        void SunActing(ref Pose q,float age,float side){
            // The reward hop gets the first beat, then settle back in the sun.
            float settle=Ramp(age,.67f,1.26f);
            float x=(195+109*beam-px)/105;
            float warm=1-Ramp(Abs(x),.23f,.55f);
            float soak=warm*Ramp(clock,0,.57f)*settle;
            float breathe=.5f+.5f*Sin(clock*2.06f);
            q.gaze=x;q.up=.71f;q.nod+=3*settle+6*soak;
            q.roll+=side*7*soak-4*Clamp(x,-1,1)*settle;
            q.squash+=.061f*soak-.034f*(1-warm)*settle;
            q.rise+=.067f*soak;q.swell+=.54f*soak*breathe;
            q.flare+=.6f*soak;q.Squeeze(.95f*soak);
            q.gape+=.22f*soak*breathe;q.purse+=.47f*(1-warm);
            // Alternate between reaching for the wandering pool of light
            // and stretching out, face up, directly in its centre.
            float lift=Wave(Repeat(clock,5.8f),1.17f,2.54f,4.35f)*soak;
            float reach=Clamp(x,-1,1)*(1-warm)*settle;
            q.tip+=.084f*reach;q.twist+=reach*16;
            q.rise+=lift*.056f;q.nod+=lift*5;q.squash+=lift*.064f;
            q.roll-=side*lift*13;q.blush+=.52f*soak;q.gape+=.33f*lift;
            q.flare+=.52f*lift;q.cheeks+=.42f*lift;
            if(drag==1&&p.Held)q.lean+=Clamp(p.DX/Max(1,dt*450),-1,1)*6;
        }

        void BedActing(ref Pose q,float age,float side){
            if(d.Sleeping){
                // A little dream every few breaths, without breaking closed eyes.
                float t=Repeat(clock,13.9f);
                float twitch=Wave(t,4.5f,4.68f,5.1f)-.52f*Wave(t,4.96f,5.17f,5.64f);
                q.tip+=side*.075f*twitch;q.twist+=side*8*twitch;
                q.cheeks+=.62f*Abs(twitch);q.flare+=.62f*Abs(twitch);
                q.Beam(Wave(t,5.16f,5.82f,7.31f)*.65f);
                // A sleepy replay of a familiar toy, or a crescent for
                // a newborn. The snore bubble already rises on the right.
                float dream=HoldPose(t,2.6f,3.57f,5.85f,7.28f);
                if(dream>0){
                    int memory=d.Favorite;
                    float y=383-6*Sin(t*2)-12*(t-2.6f);
                    ui.Dot(120,y+43,4*dream,Alpha(Lilac,.67f*dream));
                    ui.Dot(103,y+30,7*dream,Alpha(Lilac,.64f*dream));
                    ui.Dot(83,y,27*dream,Alpha(Navy,.82f*dream));
                    ui.Arc(83,y,27*dream,1.7f,0,2*PI,Alpha(Lilac,.72f*dream));
                    ui.Icon(memory<0?"moon":ToyIcons[memory],83,y,33*dream,Alpha(memory<0?Lilac:ToyInk[memory],dream));
                }
                float snuggle=Wave(t,8.51f,9.57f,11.32f);
                q.twist-=14*snuggle;q.roll-=14*snuggle;q.rise-=.06f*snuggle;
                q.squash-=.045f*snuggle;q.swell+=.57f*snuggle;q.blush+=.35f*snuggle;
            }else if(age>1.2f){
                float cosy=Ramp(bed,0,1);
                float doze=Wave(Repeat(clock,6.8f),1.37f,2.26f,2.91f)*(1-cosy);
                q.up=Lerp(q.up,-.58f,cosy);
                q.lids=Max(q.lids,.7f*cosy+.86f*doze);
                q.nod-=8*doze+5*cosy;q.roll+=side*9*cosy;
                q.squash-=.073f*cosy+.067f*doze;
                q.rise-=.057f*doze;q.Beam(.58f*cosy);
                float nestle=Wave(cosy,.16f,.76f,1);
                q.purse+=doze;q.gape+=.56f*doze;
                q.lids=Max(q.lids,nestle);q.squash-=.072f*nestle;
                q.tip+=side*.091f*nestle;q.twist+=side*13*nestle;q.cheeks+=.57f*nestle;
                if(blanket){
                    float peep=HoldPose(Repeat(clock,5.1f),.5f,.86f,1.34f,1.79f);
                    q.lids*=1-.88f*peep;q.gaze*=1-peep;
                    q.up-=.36f*peep;q.squash+=.049f*peep;
                }
            }
        }

        void ToyActing(ref Pose q,Lineage dna,float side){
            // Reply takes over from the player's hand. Synchronise with the
            // toy's own clock so low FPS never desynchronises face and sound.
            if(playWait>0){
                float t=1.64f-playWait;
                float again=Wave(t,.83f,1.16f,1.61f);
                q.up+=.63f*again;q.focus+=again;q.Beam(.6f*again);
                if(toy==4){
                    // After the spin the eyes wobble to a stop.
                    float woozy=way*Sin(t*10)*again;
                    q.gaze-=woozy;q.tip+=.09f*woozy;q.roll+=14*woozy;
                    q.purse+=again;q.gape+=.46f*again;
                }else if(toy==7||toy==8){
                    // Admire the finished drawing, or take a bow.
                    q.gaze+=(toy==7?-way*.72f:0)*again;
                    q.nod-=13*again;q.squash-=.11f*again;q.Squeeze(.74f*again);
                }else {
                    q.roll-=side*11*again;q.gape+=.24f*again;
                }
                return;
            }
            float f=Phase;
            if(span<=0){
                if(Handling||squish>0){
                    float intent=Handling?1:squish;
                    // A released touch has no screen coordinates on mobile.
                    float at=Handling?p.X:toy==6?originX:firstX;
                    q.gaze=Clamp((at-px)/116,-1,1)*intent;
                    q.focus+=.8f*intent;q.nod-=4*intent;
                    switch(toy){
                        case 0: // Prepare differently for a low roll and a high throw.
                            float loft=Ramp(firstY-p.Y,8,80);
                            q.squash-=.093f+.07f*loft;q.flare+=.56f;q.purse+=.65f;
                            q.up+=.83f*loft;q.nod+=10*loft;break;
                        case 1:q.lean-=7*q.gaze;q.tip+=.07f*q.gaze;break;
                        case 2:q.cheeks+=.73f*squish;q.purse+=intent;q.gape+=.36f*squish;break;
                        case 3:
                            q.cheeks+=keyTurn;q.purse=1;q.gape+=.24f;q.swell+=.92f*keyTurn;
                            q.lids=Max(q.lids,.76f*keyTurn);q.squash+=.078f*keyTurn;break;
                        case 4:q.twist+=Clamp((p.X-firstX)/5,-15,15);break;
                        case 5:
                            if(playStep==0)q.roll+=8*Cos(2*PI*keyTurn);
                            else{q.Squeeze(.89f*intent);q.tip+=.076f*q.gaze;}
                            break;
                        case 6:q.gaze=turn*.045f;q.up=.94f;q.nod+=8;q.flare+=squish;break;
                        case 7:q.purse+=.78f;q.tip+=.054f*q.gaze;q.roll-=7*q.gaze;break;
                        case 8:q.gape+=.43f*squish;q.roll-=8*q.gaze;break;
                    }
                }else if(toy==4&&playStep==1){
                    q.gaze=.61f*Sin(twist*.24f);q.roll-=7*q.gaze;q.gape+=.34f;
                }else if(!p.Held){
                    float invite=Wave(Repeat(clock,6.4f),.56f,1.06f,1.85f);
                    q.up+=invite*.74f;q.roll-=side*9*invite;q.Beam(.65f*invite);
                }
                return;
            }
            switch(toy){
                case 0:
                    float elapsed=span-response;
                    float brace=Wave(elapsed,volley.Push-.24f,volley.Push-.06f,volley.Push+.04f);
                    float spring=Wave(elapsed,volley.Push-.045f,volley.Push+.06f,volley.Hit);
                    float impact=Wave(elapsed,volley.Hit-.028f,volley.Hit+.045f,volley.Hit+.136f);
                    float land=Wave(elapsed,volley.Land-.03f,volley.Land+.053f,volley.Land+.22f);
                    q.twist+=way*(dna.CatchStyle==1?10:6)*(brace-land);
                    q.squash+=-.14f*brace+.055f*spring-.09f*impact-.18f*land;
                    q.cheeks+=.62f*impact;q.flare+=spring;q.Squeeze(.74f*land);
                    q.lean+=way*5*(brace-land);q.swell+=land*.74f;
                    q.roll-=way*5*spring;q.rise-=.032f*impact;
                    break;
                case 1: // Wind up towards the free drum before hitting it.
                    float hand=phrase[1]==0?1:-1;
                    float lift=Wave(f,.07f,.29f,.445f);
                    float drum=Wave(f,.32f,.46f,.64f);
                    float ring=Wave(f,.46f,.62f,.89f);
                    q.gaze=hand*HoldPose(f,.06f,.21f,.51f,.74f);
                    q.twist+=hand*14*(drum-lift);
                    q.nod=12*lift-13*drum+6*ring;
                    q.tip+=hand*(.117f*drum-.07f*lift);
                    q.squash+=.108f*lift-.12f*drum+.076f*ring;
                    q.Squeeze(.94f*drum);q.gape+=.49f*ring;break;
                case 2:
                    float keyTime=3*f;
                    HornPose(ref q,phrase[Min(2,(int)keyTime)],Repeat(keyTime,1));break;
                case 3: // Unpuff, track the floating bubble, duck as it pops.
                    float pop=Wave(f,.82f,.94f,1);
                    float blow=1-Ramp(f,.01f,.24f);
                    q.gaze=.78f*Sin(2*PI*f);q.up=1.38f*Sin(PI*f)-.61f;
                    q.purse=blow;q.cheeks=keyTurn*blow;q.swell+=.65f*blow;
                    q.gape+=.37f*Sin(f*PI);q.roll-=10*q.gaze;
                    q.lids=Max(q.lids,pop);q.focus-=.9f*pop;q.squash-=.12f*pop;
                    q.rise-=.09f*pop;break;
                case 4:
                    float stop=Wave(f,.71f,.9f,1);
                    q.tip-=way*.102f*stop;q.roll+=way*14*stop;q.focus-=stop;
                    q.gaze=-way*stop;q.swell+=.75f*Sin(PI*f);
                    q.squash-=.14f*stop;q.nod-=8*stop;break;
                case 5: // Music box has a long rocking phrase over eight chimes.
                    float lullaby=Sin(PI*f);
                    float sway=Sin(f*PI*4)*lullaby;
                    q.gaze=side*sway;q.nod=7*lullaby;q.tip+=side*.103f*sway;
                    q.twist+=side*14*sway;q.roll=-side*10*sway;
                    q.Squeeze(.98f*lullaby);q.gape=.17f*lullaby;
                    q.swell+=.75f*Abs(sway);q.rise+=.061f*lullaby;break;
                case 6:
                    float trace=Clamp(turn/24,-1,1);
                    q.gaze=trace;q.up=.87f;q.nod+=6;q.gape+=.31f;
                    q.tip=.067f*trace;q.lean-=6*trace;q.twist+=11*trace;
                    q.flare+=Abs(trace);q.lids=Max(q.lids,.74f*Abs(trace));break;
                case 7:
                    if(strokeN>0){
                        var point=doodle[Min(strokeN-1,FloorToInt(strokeN*f))];
                        q.gaze=(195-point.x)/141;q.up=Clamp((493-point.y)/154,-1,0);
                        q.purse+=.79f;q.roll-=5*q.gaze;q.nod+=6*q.up;
                        q.tip=.068f*q.gaze;q.twist+=11*q.gaze;q.swell+=.63f*Sin(f*PI);
                    }
                    break;
                case 8: // Conduct the actual picked instrument, in the user's order.
                    float beat=f*6,part=Repeat(beat,1);
                    int voice=phrase[Min(5,(int)beat)%3];
                    float accent=Wave(part,0,.23f,.93f);
                    q.gaze=(voice-1)*.74f*accent;
                    if(voice==0){
                        q.nod=-13*accent;q.Squeeze(.84f*accent);
                        q.squash-=.17f*accent;q.twist-=12*accent;
                    }else if(voice==1)HornPose(ref q,1,part);
                    else {
                        q.nod=9*accent;q.up+=accent;q.gape=.88f*accent;
                        q.roll-=side*9*accent;q.flare+=accent;q.Beam(accent);
                    }
                    break;
            }
        }

        static void HornPose(ref Pose q,int key,float phase){
            float breath=HoldPose(phase,0,.19f,.58f,.97f);
            float pitch=key-1;
            q.gaze=pitch*.83f*breath;q.up=(.16f+.61f*pitch)*breath;
            q.nod=(5+7*pitch)*breath;q.tip+=.065f*pitch*breath;
            q.purse=breath;q.gape=(.51f-.22f*pitch)*breath;
            q.cheeks=(.82f-.31f*pitch)*breath;q.swell+=.53f*breath;
            q.flare+=breath*(.55f+.38f*pitch);q.Beam(.38f*breath);
        }
    }
}
