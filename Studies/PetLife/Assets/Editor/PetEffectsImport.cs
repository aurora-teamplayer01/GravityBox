using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace AlienPet.Abyss
{
    // Bake the tone and the short fades once, in the isolated Pet Life import.
    // Keep the release assets and the streamed music untouched.
    sealed class PetEffectsImport : AssetPostprocessor
    {
        const string Source="Assets/PetDryAudio/";
        const string Output="Assets/_Game/Venom/Resources/COgheAudio/";
        public override uint GetVersion()=>2;
        void OnPreprocessAudio(){
            if(!assetPath.StartsWith(Source,StringComparison.Ordinal) &&
                !(assetPath.StartsWith(Output,StringComparison.Ordinal) && assetPath.EndsWith(".wav")))return;
            var importer=(AudioImporter)assetImporter;
            var config=importer.defaultSampleSettings;
            config.loadType=AudioClipLoadType.DecompressOnLoad;
            config.compressionFormat=AudioCompressionFormat.PCM;
            importer.defaultSampleSettings=config;
        }
        // SetData on an imported AudioClip only mutates the editor's live
        // instance. Write a real source asset before the player build instead.
        internal static void Bake(){
            var files=Directory.GetFiles(Source,"*.ogg").Concat(Directory.GetFiles(Source,"*.wav")).ToArray();
            if(files.Length==0)throw new InvalidOperationException("Missing Pet Life sound bank");
            int changed=0;
            foreach(string file in files){
                var clip=AssetDatabase.LoadAssetAtPath<AudioClip>(file);
                if(!clip)throw new InvalidOperationException("Cannot import "+file);
                var pcm=new float[clip.samples*clip.channels];
                if(!clip.GetData(pcm,0))throw new InvalidOperationException("Cannot read "+file);
                string key=Path.GetFileNameWithoutExtension(file);
                Shape(pcm,clip.channels,clip.frequency,key);
                var bytes=Wave(pcm,clip.channels,clip.frequency);
                string path=Output+key+".wav";
                if(File.Exists(path) && bytes.AsSpan().SequenceEqual(File.ReadAllBytes(path)))continue;
                File.WriteAllBytes(path,bytes);
                changed++;
            }
            if(changed!=0)AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
            Debug.Log($"PET_EFFECTS_BAKED cues={files.Length} updated={changed}");
        }
        static byte[] Wave(float[] samples,int channels,int rate){
            using var buffer=new MemoryStream();
            using var w=new BinaryWriter(buffer);
            int length=samples.Length*2;
            w.Write(0x46464952); w.Write(36+length); w.Write(0x45564157); // RIFF WAVE
            w.Write(0x20746d66); w.Write(16); w.Write((short)1); w.Write((short)channels);
            w.Write(rate); w.Write(rate*channels*2); w.Write((short)(channels*2)); w.Write((short)16);
            w.Write(0x61746164); w.Write(length);
            foreach(float sample in samples)w.Write((short)Mathf.RoundToInt(Mathf.Clamp(sample,-1,1)*32767));
            return buffer.ToArray();
        }
        internal static void Shape(float[] pcm,int channels,int rate,string key){
            // A cascade of two one-poles rolls off splash hiss, the music-box
            // overtones and glass transients. Soft onset and longer release
            // remove non-zero boundaries on drums, notes and sliding loops.
            bool noise=key.StartsWith("wash_",StringComparison.Ordinal)||key.StartsWith("balloon_",StringComparison.Ordinal);
            bool bell=key.StartsWith("mbox_",StringComparison.Ordinal)||key=="glass_tok";
            float cutoff=noise?3250:bell?3850:6200;
            float gain=key.StartsWith("horn_",StringComparison.Ordinal)?.38f:
                key=="wash_rinse"||key=="top_whirr"?.49f:bell||noise||key.StartsWith("drum_",StringComparison.Ordinal)?.65f:.82f;
            float a=1f-(float)Math.Exp(-2*Math.PI*cutoff/rate);
            int attack=Math.Max(1,rate/700),tail=Math.Max(1,rate/110);
            int count=pcm.Length/channels;
            for(int c=0;c<channels;c++){
                float x=0,y=0;
                for(int i=0,j=c;i<count;i++,j+=channels){
                    x+=a*(pcm[j]-x); y+=a*(x-y);
                    float fade=Math.Min(1f,Math.Min((float)i/attack,(float)(count-1-i)/tail));
                    pcm[j]=y*gain*fade*fade*(3-2*fade);
                }
            }
        }
    }
}
