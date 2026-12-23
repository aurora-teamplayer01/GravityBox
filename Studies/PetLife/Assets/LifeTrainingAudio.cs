using UnityEngine;
using static UnityEngine.Mathf;

namespace AlienPet.Abyss
{
    public sealed partial class LifeGame
    {
        // Physics owns the move. These voices only observe it, so a cancelled
        // drag, the tutorial ghost and an airborne refusal never sound like a jump.
        AudioSource[] trainingFx;
        AudioSource glide;
        int fxIndex;
        int heardJumps,heardPads,heardLandings;
        float heardFixture=-1;
        float lastImpact=-10,lastGrip=-10,lastStretch=-10,lastChatter=-10;
        float glideGain,slideTime,slideTail;
        bool heldBody,stretchedBody,atOutlet;
        Vector3 lastSurface,priorVelocity;

        AudioSource TrainingSource(){
            var a=gameObject.AddComponent<AudioSource>();
            a.playOnAwake=false;a.spatialBlend=0;
            a.mute=SilentReplay;
            return a;
        }

        void PrepareTrainingAudio(){
            if(!d.Sound||trainingFx!=null)return;
            trainingFx=new AudioSource[8];
            for(int i=0;i<trainingFx.Length;i++)trainingFx[i]=TrainingSource();
            if(!campaign)return;
            glide=TrainingSource();glide.loop=true;glide.volume=0;glide.clip=Clip("creature_slide");
            foreach(var name in new[]{"glass_tok","creature_grab","creature_land","creature_splat",
                "creature_whoosh","creature_pop","tube_in","balloon_puff","xylo_4"})Clip(name);
            foreach(var name in Chirps)Clip(name);
        }

        void TrainingSound(string clip,float gain=.4f,float pitch=1f){
            if(!d.Sound||loading||page==Page.Pause)return;
            PrepareTrainingAudio();
            var c=Clip(clip);
            if(!c){Debug.LogError("No training sound "+clip);return;}
            PlayEffect(trainingFx,ref fxIndex,c,gain,pitch);
#if UNITY_STANDALONE
            if(qa!=null)Debug.Log($"PET_SFX {skill}.{lesson} {clip} t={time:F3} gain={gain:F2} pitch={pitch:F2}");
#endif
        }

        // Let note tails finish instead of stopping a live waveform to reuse
        // its source. If the pool is saturated avoid piling on more voices.
        static void PlayEffect(AudioSource[] pool,ref int cursor,AudioClip clip,float gain,float pitch){
            for(int i=0;i<pool.Length;i++){
                var a=pool[cursor];
                cursor=(cursor+1)%pool.Length;
                if(a.isPlaying)continue;
                a.clip=clip;
                a.volume=Min(.59f,gain)*.88f;
                a.pitch=Clamp(pitch,.74f,1.14f);
                a.Play();
                return;
            }
        }

        void QuietTraining(){
            if(trainingFx!=null)foreach(var a in trainingFx)a.Stop();
            if(glide){glide.Stop();glide.volume=0;}
            glideGain=slideTime=slideTail=0;
            heldBody=stretchedBody=false;
            priorVelocity=lastSurface=default;
        }

        void ResetGlassAudio(){
            QuietTraining();
            heardJumps=heardPads=heardLandings=0;heardFixture=-1;
            atOutlet=false;
            lastImpact=lastGrip=lastStretch=lastChatter=-10;
        }

        // Use tangential body speed, not particle jitter or downward speed in
        // free fall. Allow two frames to distinguish a glide from an impact.
        void SlideGlass(float speed){
            slideTime=speed>.16f?slideTime+dt:0;
            float speed01=InverseLerp(.12f,1.75f,speed);
            float target=slideTime>=.032f?Lerp(.10f,.24f,speed01):0;
            glideGain=MoveTowards(glideGain,target,dt*(target>0?4f:2.5f));
            glide.volume=glideGain;
            // Across narrow joints the speed can dip briefly. Keep the silent
            // loop position for a moment so the next pane doesn't reattack.
            if(glideGain<=0){
                if(glide.isPlaying && (slideTail-=dt)<=0)glide.Stop();
                return;
            }
            slideTail=.09f;
            glide.pitch=MoveTowards(glide.pitch,.86f+.36f*speed01,dt*3);
            if(glide.isPlaying)return;
            glide.Play();
#if UNITY_STANDALONE
            if(qa!=null)Debug.Log($"PET_SFX {skill}.{lesson} creature_slide t={time:F3} speed={speed:F2}");
#endif
        }

        void GlassSounds(){
            if(!d.Sound||page!=Page.Slime||d.Opening==4||loading||campaign.Owner.Paused)return;
            var slime=campaign.Slime;
            var matter=campaign.Matter;
            if(heardJumps>slime.Launches)ResetGlassAudio();
            PrepareTrainingAudio();
            bool released=slime.Launches>heardJumps;
            bool bounced=slime.Bounces>heardPads;
            bool landed=slime.Landings>heardLandings;
            heardJumps=slime.Launches;heardPads=slime.Bounces;heardLandings=slime.Landings;

            if(slime.Pulling && !heldBody && time-lastGrip>.23f){
                TrainingSound("creature_grab",.37f,1.15f);
                lastGrip=time;
            }
            heldBody=slime.Pulling;
            if(!heldBody)stretchedBody=false;
            else if(!stretchedBody&&slime.Power>.46f&&time-lastStretch>.25f){
                TrainingSound("balloon_puff",.23f,1.28f);
                stretchedBody=true;lastStretch=time;
            }
            if(released){
                float power=slime.History.Count==0?.5f:slime.History[^1].Power;
                TrainingSound("creature_whoosh",.41f+.23f*power,1.19f-.24f*power);
                if(time-lastChatter>.72f){
                    TrainingSound(Chirps[(heardJumps-1)%Chirps.Length],.47f,1.02f+.16f*power);
                    lastChatter=time;
                }
            }
            if(matter.EscapedCount>0||campaign.Owner.Completed||campaign.Owner.Lost){
                if(!atOutlet&&!campaign.Owner.Lost)TrainingSound("tube_in",.43f,1.18f);
                atOutlet=true;
                SlideGlass(0);return;
            }
            if(heardJumps==0)return; // settle silently on the spawn shelf

            // Contact sounds follow the physical impulse, independent of the
            // number of touching particles or which seals have been lit.
            if(circuit && circuit.Free){
                foreach(var u in circuit.Free.Units){
                    if(u.HitTime<=heardFixture || u.Hits==0)continue;
                    heardFixture=u.HitTime;
                    if(matter.SimulationTime-u.HitTime>.15f)continue;
                    if(u.Kind==FreeKind.Spring){
                        TrainingSound("creature_pop",.44f,1.18f);
                        TrainingSound("xylo_4",.32f,1.36f);
                    }else if(u.Kind==FreeKind.Rotor){
                        TrainingSound("glass_tok",.32f,.89f);
                        TrainingSound("xylo_4",.29f,.99f+.067f*Min(5,u.Chain));
                    }else if(u.Kind==FreeKind.Bounce){
                        TrainingSound("creature_pop",.43f,1.03f+.07f*Min(u.Chain,5));
                        TrainingSound("xylo_4",.33f,.93f+.105f*Min(u.Chain,5));
                    }else if(u.Kind==FreeKind.Brittle){
                        TrainingSound("glass_tok",.6f,u.Hits==1?1.3f:.78f);
                        if(u.Hits>1){
                            TrainingSound("creature_splat",.42f,.8f);
                            TrainingSound("xylo_4",.28f,1.6f);
                        }
                    }
                    lastImpact=time;
                }
            }
            // Support includes nearby candidates. Match the physics controller's
            // contact tolerance and combine all 32 nodes into one surface cue.
            float reach=matter.Profile.ParticleRadius+.004f;
            float speed=0,impact=0;
            Vector3 surface=default;
            for(int i=0;i<matter.Bodies.Length;i++){
                if(!campaign.Motion.Support(i,out _,out var point,out var n)||
                   (matter.Bodies[i].position-point).sqrMagnitude>reach*reach)continue;
                surface+=n;
                impact=Max(impact,-Vector3.Dot(priorVelocity,n));
                speed=Max(speed,Vector3.ProjectOnPlane(cloud.Velocity,n).magnitude);
            }
            surface.Normalize();
            bool fresh=surface!=Vector3.zero&&Vector3.Dot(lastSurface,surface)<.65f;
            if(bounced){
                TrainingSound("creature_pop",.51f,1.25f);
                TrainingSound("xylo_4",.35f,1.05f+.045f*(heardPads%3));
                lastImpact=time;
            }else if(!released&&time-lastImpact>.115f&&(landed||fresh&&impact>.24f)){
                float weight=InverseLerp(.22f,2.9f,impact);
                TrainingSound("glass_tok",.37f+.34f*weight,1.24f-.29f*weight);
                TrainingSound(weight>.63f?"creature_splat":"creature_land",.27f+.19f*weight,1.19f-.2f*weight);
                lastImpact=time;
            }
            SlideGlass(released||bounced?0:speed);
            lastSurface=surface;priorVelocity=cloud.Velocity;
        }
    }
}
