#if UNITY_STANDALONE
using UnityEngine;
namespace AlienPet.Abyss
{
    public sealed partial class LifeGame
    {
        static bool bankChecked;
        bool listenProof;
        void CheckTrainingMix(AudioListener listener){
            listenProof=qa!=null&&System.Environment.GetEnvironmentVariable("PET_AUDIO_PROOF")=="1";
            if(!listenProof)return;
            listener.gameObject.AddComponent<TrainingAudioProof>();
            if(bankChecked)return;
            bankChecked=true;
            foreach(string cue in new[]{"wash_rinse","horn_0","glass_tok","mbox_7","creature_slide"}){
                AudioClip clip=Clip(cue);
                var samples=new float[clip.samples*clip.channels];
                if(!clip.GetData(samples,0)){Debug.LogError("PET_FAIL silent clip "+cue);continue;}
                float peak=0;
                double sum=0;
                foreach(var s in samples){peak=Mathf.Max(peak,Mathf.Abs(s));sum+=s*s;}
                double db=10*System.Math.Log10(sum/samples.Length);
                float edge=Mathf.Max(Mathf.Abs(samples[0]),Mathf.Abs(samples[samples.Length-1]));
                Debug.Log($"PET_BANK {cue} RMS={db:F2}dBFS peak={peak:F3} edge={edge:F6}");
                if(peak<.01f||peak>.9f||edge>.00015f||db>-17)
                    Debug.LogError("PET_FAIL check filtered audio "+cue);
            }
        }
    }

    // Only in an opt-in desktop replay. Measure real mixer output without
    // playing test sounds into the room. No microphone or external recording.
    public sealed class TrainingAudioProof : MonoBehaviour
    {
        volatile float peak;
        volatile int buffers;
        void OnAudioFilterRead(float[] data,int channels){
            float highest=peak;
            for(int i=0;i<data.Length;i++){
                float value=System.Math.Abs(data[i]);
                if(value>highest)highest=value;
                data[i]=0;
            }
            peak=highest;
            buffers++;
        }
        void OnDestroy(){
            Debug.Log($"PET_AUDIO_MIX buffers={buffers} peak={peak:F4}");
            if(peak>=1)Debug.LogError("PET_FAIL clipped mixer output");
        }
    }
}
#endif
