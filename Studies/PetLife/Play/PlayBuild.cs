#if UNITY_ANDROID && PET_PLAY_PROJECT
using System;
using System.IO;
using System.Xml.Linq;
using System.Linq;
using UnityEngine;
using UnityEditor;
using UnityEditor.Android;
using UnityEditor.Build;

namespace AlienPet.Abyss
{
    // Only staged into the disposable Android Play project.
    public sealed class PlayBuild : IPostGenerateGradleAndroidProject
    {
        static string Read(string key)=>Environment.GetEnvironmentVariable(key)??throw new BuildFailedException("Missing "+key);
        static string Mode=>Read("PET_PLAY_MODE");
        public static string[] Defines=>Mode=="qa"?new[]{"PET_PLAY","PET_PLAY_QA"}:new[]{"PET_PLAY"};
        public static void Configure(NamedBuildTarget platform){
            bool bundle=Mode!="qa";
            if(Mode!="qa" && Mode!="production" && Mode!="internal")
                throw new BuildFailedException("Unexpected Play mode");
            bool side=Mode=="qa" && Environment.GetEnvironmentVariable("PET_SIDE_APK")=="1";
            PlayerSettings.SetApplicationIdentifier(platform,side?"com.gravityboxlab.venom.pettest":"com.gravityboxlab.venom");
            PlayerSettings.productName=side?"Alien Pet Test":"Alien Pet: Escape Puzzle";
            PlayerSettings.companyName="Gravity Box Lab";
            PlayerSettings.bundleVersion=Read("PET_PLAY_VERSION");
            PlayerSettings.Android.bundleVersionCode=int.Parse(Read("PET_PLAY_CODE"));
            PlayerSettings.Android.minSdkVersion=AndroidSdkVersions.AndroidApiLevel26;
            PlayerSettings.Android.targetSdkVersion=(AndroidSdkVersions)36;
            PlayerSettings.Android.forceInternetPermission=true;
            PlayerSettings.Android.useCustomKeystore=bundle;
            EditorUserBuildSettings.development=false;
            EditorUserBuildSettings.buildAppBundle=bundle;
            if(bundle){
                PlayerSettings.Android.keystoreName=Read("ALIEN_PET_KEYSTORE");
                PlayerSettings.Android.keyaliasName=Read("ALIEN_PET_KEY_ALIAS");
                PlayerSettings.Android.keystorePass=Read("ALIEN_PET_STORE_PASSWORD");
                PlayerSettings.Android.keyaliasPass=Read("ALIEN_PET_KEY_PASSWORD");
                foreach(var k in new[]{"KEYSTORE","KEY_ALIAS","STORE_PASSWORD","KEY_PASSWORD"})
                    Environment.SetEnvironmentVariable("ALIEN_PET_"+k,null);
            }
            var icon=AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/PetLifeIcon.png");
            if(!icon)throw new BuildFailedException("Missing production app icon");
            PlayerSettings.SetIcons(NamedBuildTarget.Unknown,new[]{icon},IconKind.Any);
            foreach(var kind in new[]{AndroidPlatformIconKind.Legacy,AndroidPlatformIconKind.Round}){
                var slots=PlayerSettings.GetPlatformIcons(platform,kind);
                foreach(var slot in slots)slot.SetTexture(icon);
                PlayerSettings.SetPlatformIcons(platform,kind,slots);
            }
        }

        public int callbackOrder=>1001;
        public void OnPostGenerateGradleAndroidProject(string path){
            var main=Path.Combine(path,"src/main");
            var src=Path.GetFullPath("PetServices");
            var dest=Path.Combine(main,"java/house/suri/pet");
            Directory.CreateDirectory(dest);
            foreach(var file in Directory.GetFiles(src,"*.java"))File.Copy(file,Path.Combine(dest,Path.GetFileName(file)),true);
            Directory.CreateDirectory(Path.Combine(main,"res/values"));
            File.Copy(Path.Combine(src,"pet_google.xml"),Path.Combine(main,"res/values/pet_google.xml"),true);

            var filePath=Path.Combine(main,"AndroidManifest.xml");
            var doc=XDocument.Load(filePath);
            var root=doc.Root;
            XNamespace a="http://schemas.android.com/apk/res/android",tools="http://schemas.android.com/tools";
            root.SetAttributeValue(XNamespace.Xmlns+"tools",tools.NamespaceName);
            XElement Replace(XElement parent,string kind,string key){
                foreach(var e in parent.Elements(kind).Where(e=>(string)e.Attribute(a+"name")==key).ToArray())e.Remove();
                var node=new XElement(kind,new XAttribute(a+"name",key));
                parent.Add(node);return node;
            }
            var app=root.Element("application");
            void Meta(string key,string value)=>Replace(app,"meta-data",key).SetAttributeValue(a+"value",value);
            foreach(var key in new[]{"firebase_data_collection_default_enabled","firebase_analytics_collection_enabled",
                "google_analytics_adid_collection_enabled","google_analytics_default_allow_analytics_storage",
                "google_analytics_default_allow_ad_storage","google_analytics_default_allow_ad_user_data",
                "google_analytics_default_allow_ad_personalization_signals","google_analytics_automatic_screen_reporting_enabled"})
                Meta(key,"false");
            Meta("com.google.android.gms.ads.APPLICATION_ID",Read("PET_PLAY_APP"));
            Meta("com.google.android.gms.ads.DELAY_APP_MEASUREMENT_INIT","true");
            foreach(var p in new[]{"com.google.firebase.provider.FirebaseInitProvider","com.google.android.gms.ads.MobileAdsInitProvider"})
                Replace(app,"provider",p).SetAttributeValue(tools+"node","remove");
            foreach(var p in new[]{"com.google.android.gms.permission.AD_ID","android.permission.ACCESS_ADSERVICES_AD_ID",
                "android.permission.ACCESS_ADSERVICES_ATTRIBUTION","android.permission.ACCESS_ADSERVICES_TOPICS",
                "android.permission.ACCESS_ADSERVICES_CUSTOM_AUDIENCE"})
                Replace(root,"uses-permission",p).SetAttributeValue(tools+"node","remove");
            var portrait=Replace(root,"uses-feature","android.hardware.screen.portrait");
            portrait.SetAttributeValue(a+"required","false");portrait.SetAttributeValue(tools+"replace","android:required");
            doc.Save(filePath);
        }
    }
}
#endif
