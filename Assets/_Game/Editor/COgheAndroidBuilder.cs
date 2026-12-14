using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace GravityBox.Editor
{
    /// <summary>Builds the selected COghe catalog as a locally signed ARM64 APK.</summary>
    public static class COgheAndroidBuilder
    {
        public const string Output="Builds/Venom/Android/COghe.apk";
        public const string BundleId="com.gravityboxlab.venom";

        [MenuItem("Gravity Box/COghe/Build Android test APK")]
        public static void Build() => BuildScenes(VenomCampaignBuilder.CampaignScenePaths(), Output);

        [MenuItem("Gravity Box/COghe/Spatial pilot/Build Android test APK · 60 levels")]
        public static void BuildSpatial() => BuildScenes(VenomCampaignBuilder.SpatialScenePaths(),
            "Builds/SpatialLab/Android/COghe-Spatial.apk");

        /// <summary>Slime Trial S1–S3 only (branch claude/slime-physics-trial): its own app id, installs beside the game.</summary>
        [MenuItem("Gravity Box/COghe/Slime Trial/Build Android test APK")]
        public static void BuildSlimeTrial() => BuildScenes(VenomCampaignBuilder.SlimeScenePaths(),   // S1–S8, S1 first (the boot scene)
            "Builds/SlimeTrial/Android/COghe-SlimeTrial.apk","com.gravityboxlab.venom.slimetrial","Slime Trial");

        /// <summary>Slime Compare (Mrk 30/11/2026): Slime Trial S1–S8 (pull-and-release), then the Tap Slime rooms T1, T2, T3, T5
        /// (tap-to-assign) in one app, its own app id. The shared order exists only for the build: the definitions are put back after.</summary>
        [MenuItem("Gravity Box/COghe/Slime Trial/Build Android compare APK (S1-S8 then T1-T5)")]
        public static void BuildSlimeCompare()
        {
            var restore=VenomCampaignBuilder.ApplySlimeCompareOrder();
            try{BuildScenes(VenomCampaignBuilder.SlimeCompareScenePaths(),"Builds/SlimeCompare/Android/COghe-SlimeCompare.apk","com.gravityboxlab.venom.slimecompare","Slime Compare");}
            finally{restore();}
        }


        /// <summary>Slime campaign (Mrk 02/12/2026): S1–S20 with the product shell, Home and care (Codex, Docs/Verification/
        /// COgheSlimeProduct), S1 the boot scene, its own app id. The campaign order (key coghe.slime.campaign, Boss S10/S20,
        /// the 20-scene sequence) exists only for the build: the definitions are put back after. The build carries
        /// Resources/COgheUI/SlimeCatalog.asset (written here, from the same 20 definitions).</summary>
        [MenuItem("Gravity Box/COghe/Slime Campaign/Build Android APK (S1-S20)")]
        public static void BuildSlimeCampaign()
        {
            var restore=VenomCampaignBuilder.ApplySlimeCampaignOrder();
            try
            {
                VenomCampaignBuilder.WriteSlimeCatalog();
                BuildScenes(VenomCampaignBuilder.SlimeCampaignScenePaths(),"Builds/SlimeCampaign/Android/COghe-SlimeCampaign.apk","com.gravityboxlab.venom.slimecampaign","COghe Slime 20");
            }
            finally{restore();}
        }

        [MenuItem("Gravity Box/COghe/Build adult attribution QA APK")]
        public static void BuildAdultAttributionQa()
        {
            string version=PlayerSettings.bundleVersion;
            try
            {
                COghePrivacyBuild.AdMeasurementQaBuild=true;
                PlayerSettings.bundleVersion="1.0.8-attribution-qa";
                BuildScenes(VenomCampaignBuilder.SpatialScenePaths(), "Builds/AlienPetAttributionQA/AlienPet-attribution-qa.apk");
            }
            finally {COghePrivacyBuild.AdMeasurementQaBuild=false;PlayerSettings.bundleVersion=version;}
        }

        [MenuItem("Gravity Box/COghe/NewGraphic/Build Android A-B test APK")]
        public static void BuildNewGraphic() => BuildScenes(VenomCampaignBuilder.ViewCampaignScenePaths(), "Builds/NewGraphic/Android/COghe-NewGraphic.apk");

        [MenuItem("Gravity Box/COghe/Build Tap Campaign · Android test APK")]
        public static void BuildTap() => BuildScenes(VenomCampaignBuilder.TapCampaignScenePaths(), "Builds/COgheTapChapter/Android/COghe.apk");

        [MenuItem("Gravity Box/COghe/Onboarding/Build pilot Android test APK")]
        public static void BuildOnboarding() => BuildScenes(COgheOnboardingBuilder.ScenePaths(),
            "Builds/COgheOnboarding/Android/COghe-Learn.apk",BundleId+".onboarding","COghe Learn");

        /// <summary>Test builds carry the team's test tools (the Pause level picker); a store build is made with
        /// COGHE_STORE=1, which leaves them out.</summary>
        internal static string[] Defines()
        {
            var defines=new System.Collections.Generic.List<string>();
            if(Environment.GetEnvironmentVariable("COGHE_BENCHMARK")=="1")defines.Add("COGHE_MOBILE_BENCHMARK");
            if(Environment.GetEnvironmentVariable("COGHE_STORE")!="1")defines.Add("COGHE_TEST_TOOLS");
            if(COghePrivacyBuild.AdMeasurementQaBuild)defines.Add("ALIENPET_AD_MEASUREMENT_QA");
            return defines.ToArray();
        }
        private static void BuildScenes(string[] scenes, string output,string bundleId=BundleId,string displayName=GravityBox.Venom.AlienPetBrand.DisplayName)
        {
            if(!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.Android,BuildTarget.Android))
                throw new InvalidOperationException("Install Android Build Support for this Unity version first.");
            foreach(var scene in scenes)if(!File.Exists(scene))throw new FileNotFoundException("Generate campaign before building",scene);

            COgheAppIconBuilder.Apply();

            var platform=NamedBuildTarget.Android;
            string product=PlayerSettings.productName,identifier=PlayerSettings.GetApplicationIdentifier(platform);
            var backend=PlayerSettings.GetScriptingBackend(platform);
            var configuration=PlayerSettings.GetIl2CppCompilerConfiguration(platform);
            var architectures=PlayerSettings.Android.targetArchitectures;
            var orientation=PlayerSettings.defaultInterfaceOrientation;
            bool bundle=EditorUserBuildSettings.buildAppBundle,export=EditorUserBuildSettings.exportAsGoogleAndroidProject;
            bool customKey=PlayerSettings.Android.useCustomKeystore;
            try
            {
                PlayerSettings.productName=displayName;
                PlayerSettings.SetApplicationIdentifier(platform,bundleId);
                PlayerSettings.SetScriptingBackend(platform,ScriptingImplementation.IL2CPP);
                PlayerSettings.SetIl2CppCompilerConfiguration(platform,Il2CppCompilerConfiguration.Release);
                PlayerSettings.Android.targetArchitectures=AndroidArchitecture.ARM64;
                PlayerSettings.defaultInterfaceOrientation=UIOrientation.Portrait;
                PlayerSettings.Android.useCustomKeystore=false;
                EditorUserBuildSettings.buildAppBundle=false;
                EditorUserBuildSettings.exportAsGoogleAndroidProject=false;
                Directory.CreateDirectory(Path.GetDirectoryName(output));
                bool profile=Environment.GetEnvironmentVariable("COGHE_PROFILE")=="1";
                if(profile)output=Path.Combine(Path.GetDirectoryName(output),Path.GetFileNameWithoutExtension(output)+"-Profiler.apk");
                var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions{
                    scenes=scenes,target=BuildTarget.Android,locationPathName=output,options=profile?BuildOptions.Development:BuildOptions.None,
                    extraScriptingDefines=Defines()});
                if(report.summary.result!=BuildResult.Succeeded)
                    throw new Exception("COghe Android build failed: "+report.summary.result);
                Debug.Log("COGHE ANDROID BUILD SUCCESS: "+Path.GetFullPath(output));
            }
            finally
            {
                PlayerSettings.productName=product;
                PlayerSettings.SetApplicationIdentifier(platform,identifier);
                PlayerSettings.SetScriptingBackend(platform,backend);
                PlayerSettings.SetIl2CppCompilerConfiguration(platform,configuration);
                PlayerSettings.Android.targetArchitectures=architectures;
                PlayerSettings.defaultInterfaceOrientation=orientation;
                PlayerSettings.Android.useCustomKeystore=customKey;
                EditorUserBuildSettings.buildAppBundle=bundle;
                EditorUserBuildSettings.exportAsGoogleAndroidProject=export;
            }
        }
    }
}
