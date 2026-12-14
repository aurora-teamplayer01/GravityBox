using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace AlienPet.Comic
{
    public static class ComicStudyBuild
    {
        const string Folder = "Assets/ComicPet/";
        const string Scene = Folder+"ComicStudy.unity";
        [MenuItem("Gravity Box/COghe/Comic pet study/Open study")]
        public static void Create()
        {
            if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            if(File.Exists(Scene)){EditorSceneManager.OpenScene(Scene);return;}
            var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
            var demo=new GameObject("Alien Pet • Comic Lab").AddComponent<ComicPetDemo>();
            Shader Load(string name) => AssetDatabase.LoadAssetAtPath<Shader>(Folder+name+".shader") ??
                throw new InvalidOperationException("Missing shader "+name);
            demo.inkShader=Load("ComicInk");demo.shadowShader=Load("Feather");
            demo.kitchenShader=Load("Kitchen");demo.gymShader=Load("PushGym");
            if(!EditorSceneManager.SaveScene(scene,Scene))throw new IOException("Could not save study scene");
        }

        [MenuItem("Gravity Box/COghe/Comic pet study/Build Mac")]
        public static void Mac()
        {
            if(!File.Exists(Scene))Create();
            if(!File.Exists(Scene))return;
            Build(Scene, "Alien Pet Comic");
        }

        [MenuItem("Gravity Box/COghe/Comic pet study/Build Particle Lab Mac")]
        public static void Particles() => Build(Folder+"ParticleStudy.unity", "Alien Pet Particle Lab");

        static void Build(string scenePath, string title)
        {
            string output=Environment.GetEnvironmentVariable("COMIC_PET_OUTPUT")??"Builds/ComicPet/"+title+".app";
            Directory.CreateDirectory(Path.GetDirectoryName(output));
            var result=BuildPipeline.BuildPlayer(new[]{scenePath},output,BuildTarget.StandaloneOSX,BuildOptions.None);
            if(result.summary.result!=BuildResult.Succeeded)throw new Exception("Mac build failed");
            Debug.Log("COMIC_PET_BUILD_OK "+output);
        }
    }
}
