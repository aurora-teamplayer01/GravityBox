using System;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.SceneManagement;
using UnityEditor.Build.Reporting;
using UnityEngine;
using GravityBox.Venom;
#if UNITY_ANDROID
using UnityEditor.Android;
#endif

namespace AlienPet.Abyss
{
    public static class LifeBuild
    {
        const string Id="house.suri.coghe.petlife";
        static T Get<T>(string path) where T:UnityEngine.Object {
            var o=AssetDatabase.LoadAssetAtPath<T>("Assets/"+path);
            if(!o)throw new InvalidOperationException(path);
            return o;
        }
        static void Install(VenomCampaign game=null){
            var life=new GameObject("COghe • Pet Life").AddComponent<LifeGame>();
            life.campaign=game;
            if(game){
                life.glassShader=Get<Shader>("PetLife/World/GlassHouse.shader");
                if(ShaderUtil.ShaderHasError(life.glassShader))throw new InvalidOperationException(life.glassShader.name);
                // Only the generated Pet Life copies lose the legacy Day Lab trim.
                // Keep all panes, support components and the live pull HUD.
                game.GetComponent<COgheGlassDepthStudy>().enabled=false;
                foreach(var go in game.gameObject.scene.GetRootGameObjects())
                    foreach(var r in go.GetComponentsInChildren<Renderer>(true)){
                        string id=r.name;
                        if(r.GetComponent<VenomSurfacePatch>() || id.StartsWith("Batched ") ||
                            id.EndsWith(" (back glass)") || id=="Visible slippery coating" ||
                            id=="Fan blade" || id.EndsWith(" housing") || id.EndsWith(" wind streak") ||
                            id.EndsWith(" fixed guide") || id.EndsWith(" rail stop") ||
                            id=="Door slat" || id=="Door leaf" || id=="Door pad cap" ||
                            id=="Fine rim" || id=="Exit mark" || id=="Exit label" || id=="Exit duct")
                            r.enabled=false;
                    }
            }
            life.skin=Get<Shader>("AbyssPlay/Skin.shader");
            life.fins=Get<Shader>("AbyssPlay/Fronds.shader");
            life.habitat=Get<Shader>("PetLife/World/Habitat.shader");
            life.tasteShader=Get<Shader>("PetLife/Taste.shader");
            life.shellShader=Get<Shader>("PetLife/World/Incubator.shader");
            foreach(var shader in new[]{life.skin,life.fins,life.habitat,life.tasteShader,life.shellShader})
                if(ShaderUtil.ShaderHasError(shader)){
                    foreach(var diagnostic in ShaderUtil.GetShaderMessages(shader))
                        Debug.LogError($"Shader error {diagnostic.file}({diagnostic.line}) {diagnostic.message}");
                    throw new InvalidOperationException(shader.name);
                }
        }
        public static void Build(){
            Get<Texture2D>("PetLife/Resources/PhotoStudio/Dawn.png");
            Get<Texture2D>("PetLife/Resources/PhotoStudio/Reef.png");
            var studio=Get<Shader>("PetLife/Resources/PhotoStudio/Observatory.shader");
            if(ShaderUtil.ShaderHasError(studio))throw new InvalidOperationException(studio.name);
            PetLabAtlas.Bake();
            PetEffectsImport.Bake();
            var target=Enum.Parse<BuildTarget>(Environment.GetEnvironmentVariable("PET_TARGET"));
            if(PlayerSettings.productName!="COghe"||EditorUserBuildSettings.activeBuildTarget!=target)
                throw new InvalidOperationException("Use the Pet Life build script.");
            var named=target==BuildTarget.Android?NamedBuildTarget.Android:target==BuildTarget.iOS?NamedBuildTarget.iOS:NamedBuildTarget.Standalone;
            PlayerSettings.SetApplicationIdentifier(named,Id);
            PlayerSettings.defaultInterfaceOrientation=UIOrientation.Portrait;
            if(target!=BuildTarget.StandaloneOSX){
                PlayerSettings.SetScriptingBackend(named,ScriptingImplementation.IL2CPP);
                PlayerSettings.SetIl2CppCompilerConfiguration(named,Il2CppCompilerConfiguration.Release);
            }
#if UNITY_ANDROID
            PlayerSettings.Android.targetArchitectures=AndroidArchitecture.ARM64;
            PlayerSettings.Android.useCustomKeystore=false;
            EditorUserBuildSettings.exportAsGoogleAndroidProject=false;
            EditorUserBuildSettings.buildAppBundle=false;
#if PET_PLAY_PROJECT
            PlayBuild.Configure(named);
#endif
#endif
            if(!AssetDatabase.IsValidFolder("Assets/Playable"))AssetDatabase.CreateFolder("Assets","Playable");
            var home=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
            Install();
            var scenes=new string[LifeGame.Rooms.Length+1];
            scenes[0]="Assets/Playable/COgheHome.unity";
            if(!EditorSceneManager.SaveScene(home,scenes[0]))throw new InvalidOperationException("Home");
            for(int i=0;i<LifeGame.Rooms.Length;i++){
                int code=LifeGame.Rooms[i],n=code>=111?1:code;
                var room=EditorSceneManager.OpenScene($"Assets/_Game/Venom/SlimeTrial/COgheSlimeS{n}.unity");
                var game=UnityEngine.Object.FindFirstObjectByType<VenomCampaign>();
                if(!game||game.Definition.Id!="coghe.slime.s"+n||game.Definition.Order!=(code>=111?1:i+1)||!COgheSlimeControl.Applies(game)||game.Definition.SceneSequence.Length!=10)throw new InvalidOperationException("S"+n);
                foreach(var go in room.GetRootGameObjects()){
                    foreach(var t in go.GetComponentsInChildren<Transform>(true)){
                        if(GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject)>0)throw new InvalidOperationException(t.name);
                    }
                }
                game.AutoAdvance=false;
                // Clone definitions so the ten Slime originals stay immutable.
                var definition=UnityEngine.Object.Instantiate(game.Definition);
                definition.Order=i+1;
                definition.SceneSequence=LifeGame.Rooms.Select(k=>"COgheSlimeS"+k).ToArray();
                if(code>=111){
                    definition.Id="coghe.pet.c"+(i+1);
                    definition.Title=LifeGame.CampaignTitle(i);
                    TankLayout.Expand(game,i+1);
                }
                AssetDatabase.CreateAsset(definition,$"Assets/Playable/Room{i+1}.asset");
                game.Definition=definition;
                GlassLayout.Install(game,code);
                Install(game);
                scenes[i+1]=$"Assets/Playable/COgheSlimeS{code}.unity";
                if(!EditorSceneManager.SaveScene(room,scenes[i+1]))throw new InvalidOperationException("Room");
            }
            EditorBuildSettings.scenes=scenes.Select(x=>new EditorBuildSettingsScene(x,true)).ToArray();
            EditorSceneManager.OpenScene(scenes[0]);
            var build=new BuildPlayerOptions{scenes=scenes,locationPathName=Environment.GetEnvironmentVariable("ABYSS_OUTPUT"),target=target};
#if UNITY_ANDROID && PET_PLAY_PROJECT
            build.extraScriptingDefines=PlayBuild.Defines;
#endif
            if(Environment.GetEnvironmentVariable("PET_AD_LAB")=="1")
                build.extraScriptingDefines=new[]{"PET_AD_LAB"};
            if(target==BuildTarget.iOS && Environment.GetEnvironmentVariable("PET_TRAINING_LAB")=="1")
                build.extraScriptingDefines=new[]{"PET_TRAINING_LAB"};
            if(target==BuildTarget.iOS && Environment.GetEnvironmentVariable("PET_EVOLUTION_LAB")=="1")
                build.extraScriptingDefines=new[]{"PET_EVOLUTION_LAB"};
            if(target==BuildTarget.iOS && Environment.GetEnvironmentVariable("PET_ARCADE_LAB")=="1")
                build.extraScriptingDefines=new[]{"PET_ARCADE_LAB"};
            if(target==BuildTarget.iOS && Environment.GetEnvironmentVariable("PET_MINI_LAB")=="1")
                build.extraScriptingDefines=new[]{"PET_MINI_LAB"};
            if(target==BuildTarget.iOS && Environment.GetEnvironmentVariable("PET_CAMPAIGN_LAB")=="1")
                build.extraScriptingDefines=new[]{"PET_CAMPAIGN_LAB"};
            var result=BuildPipeline.BuildPlayer(build);
            if(result.summary.result!=BuildResult.Succeeded)throw new InvalidOperationException("Build failed");
            Debug.Log("ABYSS_PLAY_OK Pet Life "+target);
        }
    }
}
