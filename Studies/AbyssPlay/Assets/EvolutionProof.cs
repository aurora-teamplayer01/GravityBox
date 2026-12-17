using System;
using System.IO;
using System.Collections;
using UnityEngine;
using Object=UnityEngine.Object;

namespace AlienPet.Abyss
{
    // Opt-in offline audit. Force the same quiet pose and camera for every
    // specimen. The mask shader uses the actual skin and frond triangles.
    internal static class EvolutionProof
    {
        public static IEnumerator Run(string dir,HybridSkin skin,SpecimenLens view,Cloud cloud){
            Directory.CreateDirectory(dir);
            var count=0;
            var disconnected=0;
            var highest=0;
            var shapes=0;
            string population=Environment.GetEnvironmentVariable("ABYSS_POPULATION");
            bool peers=population=="peers", mass=population=="1"||peers;
            int n=view.surface.width;
            var read=new Texture2D(n,n,TextureFormat.RGB24,false);
            void Take(string stem,bool mask,float yaw){
                Shader.SetGlobalFloat("_AbyssMask",mask?1:0);
                view.Aim(skin,yaw);
                view.lens.Render();
                var was=RenderTexture.active;
                RenderTexture.active=view.surface;
                read.ReadPixels(new Rect(0,0,n,n),0,0,false);
                RenderTexture.active=was;
                File.WriteAllBytes(Path.Combine(dir,stem+".png"),read.EncodeToPNG());
                count++;
            }
            void Pose(string stem,int course,int number,int care,int stage,int mix=-1){
                string seed=number.ToString("x32");
                Lineage dna=mix>=0?StudyHistory.FocusPreview(seed,course,mix,care,stage)
                                   :StudyHistory.Breed(seed,course,care,stage);
                if(mix>=0)Debug.Log($"ABYSS_MIX {stem} family={dna.Family} weight={dna.Weights[course]} total={dna.Total[course]}");
                cloud.Look=.43f;
                skin.Paint(stage,1f,1f/120,dna,true);
                if(skin.Parts!=1){
                    if(disconnected++<20)Debug.LogWarning($"ABYSS_SPLIT {stem} parts={skin.Parts}");
                }
                shapes++;
                highest=Math.Max(highest,skin.Vertices);
                if(!mass){
                    int tris=0;
                    foreach(var m in skin.Root.GetComponentsInChildren<MeshFilter>())
                        tris+=(int)m.sharedMesh.GetIndexCount(0)/3;
                    Debug.Log($"ABYSS_POSE {stem} family={dna.Family} mark={dna.Mark} frame={dna.Frame} antenna={dna.Antenna} tail={dna.Tail} edge={dna.Edge} parts={skin.Parts} tris={tris} points={skin.Chains+32}");
                }
            }
            for(int i=0;i<8;i++)yield return null;
            var start=Time.realtimeSinceStartup;
            int limit=peers?10000:mass?100:10;
            foreach(int stage in peers?new[]{9}:mass?new[]{0,1,2,3,4,5,6,7,8,9}:new[]{9,3}){
                for(int family=peers?7:stage==0?10:0;family<(peers?8:11);family++){
                    for(int id=0;id<limit;id++){
                        string key=$"F{family:00}-N{id:00}-E{stage}";
                        Pose(key,family,id,0,stage);
                        Take(key+"-front",true,0);
                        Take(key+"-angle",true,43);
                        if(!mass && (stage==9 || id==0))Take(key,false,0);
                        if(peers && id%500==499)Debug.Log($"ABYSS_PEERS n={id+1} split={disconnected}");
                        if(id%12==0)yield return null;
                    }
                    Debug.Log($"ABYSS_GROUP F{family} E{stage} forms={shapes} split={disconnected} rendered={count} seconds={Time.realtimeSinceStartup-start:F1}");
                }
            }
            if(!mass){
                for(int skill=0;skill<4;skill++)for(int step=0;step<4;step++){
                    string key=$"S{skill}-P{step}-E9";
                    Pose(key,skill,0,0,9,step);
                    Take(key+"-front",true,0);
                    Take(key+"-angle",true,43);
                    Take(key,false,0);
                    yield return null;
                }
                for(int f=0;f<11;f++){
                    for(int j=6;j<=9;j++){
                        string key=$"growth-{f}-E{j}";
                        Pose(key,f,0,0,j);
                        Take(key,false,0);
                    }
                    yield return null;
                }
                foreach(int k in new[]{1,10,11}){
                    for(int i=0;i<=9;i++){
                        string key=$"route-{k}-E{i}";
                        Pose(key,k,0,0,i);
                        Take(key,false,0);
                    }
                    yield return null;
                }
                for(int i=0;i<4;i++){
                    string key="care-"+i;
                    Pose(key,7,0,i,9);
                    Take(key,false,0);
                }
            }
            Shader.SetGlobalFloat("_AbyssMask",0);
            Debug.Log($"ABYSS_POPULATION shapes={shapes} disconnected={disconnected} peakVertices={highest} images={count} seconds={Time.realtimeSinceStartup-start:F1}");
            Object.Destroy(read);
            Application.Quit(disconnected==0?0:1);
        }
    }
}
