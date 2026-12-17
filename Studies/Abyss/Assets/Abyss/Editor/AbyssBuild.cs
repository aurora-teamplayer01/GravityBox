using System;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.Build.Reporting;

namespace AlienPet.Abyss
{
    public static class AbyssBuild
    {
        [MenuItem("Gravity Box/COghe/Abyss/Create study")]
        public static void Create()
        {
            var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var lab=new GameObject("COghe • Abyss").AddComponent<AbyssStudy>();
            Shader ShaderNamed(string file) {
                var shader=AssetDatabase.LoadAssetAtPath<Shader>("Assets/Abyss/"+file+".shader");
                if(shader)foreach(var note in ShaderUtil.GetShaderMessages(shader)) Debug.Log(file+" at "+note.line+" :: "+note.message);
                if(!shader||ShaderUtil.ShaderHasError(shader))throw new InvalidOperationException(file+" import failed");
                return shader;
            }
            lab.skin=ShaderNamed("Skin");lab.habitat=ShaderNamed("Habitat");
            lab.appleShader=ShaderNamed("Apple");
            lab.fronds=ShaderNamed("Fronds");lab.xrayShader=ShaderNamed("Xray");
            lab.backdrop=AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Abyss/Chamber.png");
            if(!lab.backdrop)throw new InvalidOperationException("Missing chamber");
            if(!EditorSceneManager.SaveScene(scene,"Assets/Abyss.unity"))throw new InvalidOperationException("Scene");
        }
        [MenuItem("Gravity Box/COghe/Abyss/Build Mac")]
        public static void Mac()
        {
            Create();
            var output=Environment.GetEnvironmentVariable("ABYSS_OUTPUT")??"Builds/Abyss.app";
            PlayerSettings.SetApplicationIdentifier(UnityEditor.Build.NamedBuildTarget.Standalone,"house.suri.coghe.abyssliquid");
            var build=BuildPipeline.BuildPlayer(new[]{"Assets/Abyss.unity"},output,BuildTarget.StandaloneOSX,BuildOptions.None);
            if(build.summary.result!=BuildResult.Succeeded)throw new Exception("Abyss failed");
            Debug.Log("ABYSS_BUILD_OK "+output);
        }
    }
}
