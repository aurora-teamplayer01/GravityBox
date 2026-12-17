using System;
using UnityEngine;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.SceneManagement;
using UnityEditor.Build.Reporting;
using GravityBox.Venom;
#if UNITY_ANDROID
using System.IO;
using System.Linq;
using System.Xml.Linq;
using UnityEditor.Android;
#endif
namespace AlienPet.Abyss
{
    public static class AbyssPlayBuild
    {
        internal const string EvolutionId="house.suri.coghe.abyss.evolution";
        public static void Mac()=>Build(BuildTarget.StandaloneOSX);
        public static void IOS()
        {
            if(!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.iOS,BuildTarget.iOS) ||
               EditorUserBuildSettings.activeBuildTarget!=BuildTarget.iOS ||
               Environment.GetEnvironmentVariable("ABYSS_EVOLUTION")!="1" ||
               PlayerSettings.productName!="Abyss Evolution")
                throw new BuildFailedException("iPhone build requires the isolated evolution project and iOS Build Support");
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.iOS,EvolutionId);
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.iOS,ScriptingImplementation.IL2CPP);
            PlayerSettings.SetIl2CppCompilerConfiguration(NamedBuildTarget.iOS,Il2CppCompilerConfiguration.Release);
            PlayerSettings.iOS.sdkVersion=iOSSdkVersion.DeviceSDK;
            PlayerSettings.defaultInterfaceOrientation=UIOrientation.Portrait;
            Build(BuildTarget.iOS);
        }
        public static void Android()
        {
            if(!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.Android,BuildTarget.Android) ||
               EditorUserBuildSettings.activeBuildTarget!=BuildTarget.Android)
                throw new BuildFailedException("Select Android with Android Build Support installed");
            if(Environment.GetEnvironmentVariable("ABYSS_EVOLUTION")!="1" ||
               PlayerSettings.productName!="Abyss Evolution")
                throw new BuildFailedException("Android build requires the isolated evolution project");
            // This editor runs only in the generated Android study. Use release
            // code generation for timing, with Unity's default debug signature.
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android,EvolutionId);
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android,ScriptingImplementation.IL2CPP);
            PlayerSettings.SetIl2CppCompilerConfiguration(NamedBuildTarget.Android,Il2CppCompilerConfiguration.Release);
            PlayerSettings.Android.targetArchitectures=AndroidArchitecture.ARM64;
            PlayerSettings.Android.useCustomKeystore=false;
            PlayerSettings.defaultInterfaceOrientation=UIOrientation.Portrait;
            EditorUserBuildSettings.exportAsGoogleAndroidProject=false;
            EditorUserBuildSettings.buildAppBundle=false;
            Build(BuildTarget.Android);
        }
        static void Build(BuildTarget target)
        {
            bool evolution=Environment.GetEnvironmentVariable("ABYSS_EVOLUTION")=="1";
            bool hybrid=Environment.GetEnvironmentVariable("ABYSS_PLAY_HYBRID")=="1";
            string[] scenes=new string[3];
            Shader Get(string file){
                var shader=AssetDatabase.LoadAssetAtPath<Shader>("Assets/AbyssPlay/"+file+".shader");
                if(!shader)throw new InvalidOperationException(file);
                if(ShaderUtil.ShaderHasError(shader)){
                    foreach(var message in ShaderUtil.GetShaderMessages(shader))
                        Debug.LogError($"ABYSS_SHADER {file}:{message.line} {message.message}");
                    throw new InvalidOperationException(file);
                }
                return shader;
            }
            int i=0;
            foreach(int number in new[]{1,5,6}){
                var room=EditorSceneManager.OpenScene($"Assets/_Game/Venom/SlimeTrial/COgheSlimeS{number}.unity");
                var g=UnityEngine.Object.FindFirstObjectByType<VenomCampaign>();
                if(!g || !g.Definition || g.Definition.Order!=i+1 || !COgheSlimeControl.Applies(g) ||
                    g.Definition.SceneSequence.Length!=3 || g.Definition.ProgressKey!=COgheSlimeControl.ProgressKey)
                    throw new InvalidOperationException("Unexpected room "+number);
                foreach(var go in room.GetRootGameObjects()){
                    foreach(var label in go.GetComponentsInChildren<TextMesh>(true))
                        if(label.name=="Exit label")label.text="EXIT";
                    foreach(var t in go.GetComponentsInChildren<Transform>(true))
                        if(GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject)>0)
                            throw new InvalidOperationException("Missing script "+t.name);
                    foreach(var f in go.GetComponentsInChildren<MeshFilter>(true))
                        if(!f.sharedMesh)Debug.LogWarning("PLAY MISSING MESH "+f.name);
                    foreach(var r in go.GetComponentsInChildren<Renderer>(true))
                        if(!r.sharedMaterial)Debug.LogWarning("PLAY MISSING MATERIAL "+r.name);
                }
                var a=new GameObject("Abyss comparison").AddComponent<AbyssPlay>();
                a.game=g;
                if(!hybrid)a.shell=Get("Shell");
                if(evolution)a.plate=Get("Plate");
                a.liquid=Get("Skin");a.fins=Get("Fronds");a.dots=Get("Dots");
                g.AutoAdvance=false;
                if(!AssetDatabase.IsValidFolder("Assets/Playable"))AssetDatabase.CreateFolder("Assets","Playable");
                scenes[i]="Assets/Playable/COgheSlimeS"+number+".unity";
                if(!EditorSceneManager.SaveScene(room,scenes[i])) throw new InvalidOperationException("scene");
                ++i;
            }
            if(target==BuildTarget.StandaloneOSX)
                PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Standalone,evolution?EvolutionId:hybrid?"house.suri.coghe.abyssshift":"house.suri.coghe.abyssplay");
            var output=Environment.GetEnvironmentVariable("ABYSS_OUTPUT");
            var build=BuildPipeline.BuildPlayer(scenes,output,target,BuildOptions.None);
            if(build.summary.result!=BuildResult.Succeeded)throw new Exception("Build failed");
            Debug.Log("ABYSS_PLAY_OK "+output);
        }
    }
#if UNITY_ANDROID
    // The launcher has the highest manifest priority. Keep the lab offline
    // even if a future Unity dependency requests network access by default.
    public sealed class AbyssOfflineManifest : IPostGenerateGradleAndroidProject
    {
        public int callbackOrder=>2000;
        public void OnPostGenerateGradleAndroidProject(string path)
        {
            var id=PlayerSettings.GetApplicationIdentifier(NamedBuildTarget.Android);
            if(id!=AbyssPlayBuild.EvolutionId && id!="house.suri.coghe.petlife")return;
            string file=Path.Combine(Directory.GetParent(path).FullName,"launcher/src/main/AndroidManifest.xml");
            var manifest=XDocument.Load(file);
            XNamespace android="http://schemas.android.com/apk/res/android";
            XNamespace tools="http://schemas.android.com/tools";
            var root=manifest.Root;
            root.SetAttributeValue(XNamespace.Xmlns+"tools",tools.NamespaceName);
            foreach(string permission in new[]{"android.permission.INTERNET","android.permission.ACCESS_NETWORK_STATE",
                                               "com.google.android.gms.permission.AD_ID"}){
                root.Elements("uses-permission").Where(p=>(string)p.Attribute(android+"name")==permission).Remove();
                root.Add(new XElement("uses-permission",new XAttribute(android+"name",permission),
                    new XAttribute(tools+"node","remove")));
            }
            manifest.Save(file);
        }
    }
#endif
}
