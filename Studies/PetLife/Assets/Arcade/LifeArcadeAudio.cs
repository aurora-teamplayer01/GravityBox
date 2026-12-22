using UnityEngine;

namespace AlienPet.Abyss
{
    public sealed partial class LifeGame
    {
        // Three separate buses so a ringing collection note cannot cut off
        // the grab, and a cascade of bricks never multiplies the pet voice.
        static readonly string[] Chirps={"creature_ack_1","creature_ack_2","creature_ack_3"};
        static readonly string[] Melody={"xylo_0","xylo_1","xylo_2","xylo_4","xylo_5","mbox_7"};
        static readonly string[] Effects={
            "creature_hi","creature_happy","creature_hm","creature_tada","creature_grab","creature_whoosh",
            "creature_swing","creature_pop","creature_gulp","creature_merge","balloon_pop",
            "glass_tok","drum_lo","mbox_3","wash_rinse","creature_land","mech_latch","balloon_puff"
        };
        readonly AudioSource[] arcadeVoices=new AudioSource[7];
        float lastChirp=-10,lastHit=-10,lastWin=-10;
        int arcadeNotes,arcadeChirps,arcadeFx,audioCount;
        void StartArcadeSound(){
            if(arcadeVoices[0])return;
            foreach(var group in new[]{Chirps,Melody,Effects}){
                foreach(var name in group){
                    var c=Clip(name);
                    if(!c)Debug.LogError("Missing arcade clip "+name);
                    else if(c.loadState==AudioDataLoadState.Unloaded)c.LoadAudioData();
                }
            }
            for(int i=0;i<arcadeVoices.Length;i++){
                var a=gameObject.AddComponent<AudioSource>();
                a.spatialBlend=0;a.playOnAwake=false;
                a.mute=SilentReplay;
                arcadeVoices[i]=a;
            }
            ArcadeClip("creature_hi",.48f,1.04f,0);
        }
        void QuietArcade(){
            foreach(var a in arcadeVoices)if(a)a.Stop();
        }
        void ArcadeClip(string name,float level,float pitch=1,int bus=-1){
            if(!d.Sound)return;
            var clip=Clip(name);
            if(!clip)return;
            if(bus<0)arcadeFx++;
            int channel=bus<0?3+((arcadeFx-1)&3):bus;
            // Start with the preferred voice, keep the previous note ringing.
#if UNITY_STANDALONE
            if(qa!=null&&qa.EndsWith("creature-reel"))Debug.Log($"ACT_CUE {sampleIndex} {name} {level:F2}");
#endif
            PlayEffect(arcadeVoices,ref channel,clip,level,pitch);
            audioCount++;
        }
        void ArcadeCue(string cue){
            int tone=arcadeNotes%Melody.Length;
            switch(cue){
                case "pet":
                case "grab":
                    ArcadeClip("creature_grab",.33f,1.13f);
                    if(time-lastChirp>.74f){
                        lastChirp=time;
                        ArcadeClip(Chirps[arcadeChirps++%Chirps.Length],.49f,1.06f+.035f*(arcadeChirps%3),0);
                    }
                    break;
                case "stretch":ArcadeClip("balloon_puff",.29f,1.48f);break;
                case "release":ArcadeClip(arcadeIndex==2?"creature_swing":"creature_whoosh",.36f,1.18f);break;
                case "relay":
                    ArcadeClip("mech_latch",.28f,1.12f);
                    ArcadeClip("mbox_3",.30f,1.18f);
                    arcadeGlow=1;
                    break;
                case "drum":
                    if(time-lastHit>.065f){
                        lastHit=time;ArcadeClip("drum_lo",.38f,1.18f);
                    }
                    break;
                case "hit":
                case "crack":
                    if(time-lastHit<.045f)break;
                    lastHit=time;
                    ArcadeClip(cue=="crack"||arcadeIndex==1?"glass_tok":"drum_lo",.39f,.91f+.06f*(arcadeFx%5));
                    ArcadeClip(cue=="crack"?"balloon_pop":"creature_land",.29f,1.22f);
                    React(Act.Hit);
                    break;
                case "splash":ArcadeClip("wash_rinse",.20f,1.44f);break;
                case "swim":ArcadeClip("creature_swing",.18f,1.34f);break;
                case "star":
                case "combo":
                case "link":
                    arcadeGlow=1;
                    ArcadeClip(Melody[tone],.32f,1,1+(arcadeNotes++&1));
                    ArcadeClip(arcadeIndex==3?"creature_pop":"creature_merge",.23f,1.21f+.04f*tone);
                    if(cue=="combo"&&time-lastChirp>.88f){
                        lastChirp=time;
                        ArcadeClip("creature_happy",.41f,1.08f,0);
                    }
                    React(Act.Hit);
                    break;
                case "miss":
                    arcadeNotes=0;React(Act.Miss);
                    if(time-lastChirp>.55f){
                        lastChirp=time;ArcadeClip("creature_hm",.36f,1.12f,0);
                    }
                    break;
                case "cheer":
                    if(time-lastWin<.57f)break;
                    lastWin=time;
                    if(arcade!=null&&!arcade.Won){
                        ArcadeClip("creature_gulp",.38f,1.08f);React(Act.Hit);
                    }else ArcadeClip("creature_tada",.49f,1.02f,0);
                    ArcadeClip("mbox_3",.33f);
                    break;
                case "click":ArcadeClip("mech_latch",.28f,1.15f);break;
            }
        }
    }
}
