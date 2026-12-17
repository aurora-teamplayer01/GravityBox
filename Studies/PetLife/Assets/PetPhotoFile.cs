using System;
using System.IO;
using UnityEngine;
#if UNITY_IOS && !UNITY_EDITOR
using System.Runtime.InteropServices;
#endif

namespace AlienPet.Abyss
{
    // Only invoked by an explicit save. Never hand a platform picker the
    // Documents directory containing the pet's actual save slots.
    internal static class PetPhotoFile
    {
        internal static bool Busy { get; private set; }
        internal static string LastPath { get; private set; }
        const string Failed="Couldn't save photo. Try again.";

        internal static void Save(byte[] png,int stage,Action<bool,string> finished){
            if(Busy){finished?.Invoke(false,"Already saving a photo.");return;}
            LastPath=null;
            if(png==null||png.Length<8||png[0]!=137||png[1]!=80||png[2]!=78||png[3]!=71){
                finished?.Invoke(false,Failed);
                return;
            }
            Busy=true;
#if !UNITY_IOS || UNITY_EDITOR
            string message;
#endif
            try{
                string name=$"COghe-E{stage}-{DateTime.Now:yyyyMMdd-HHmmss-fff}.png";
#if UNITY_IOS && !UNITY_EDITOR
                pending=finished;
                temporary=Write(Application.temporaryCachePath,name,png);
                PetExportPNG(temporary,OnExported);
                return;
#elif UNITY_ANDROID && !UNITY_EDITOR
                message=SaveAndroid(png,name);
#else
                string folder=Environment.GetEnvironmentVariable("PET_QA");
                if(string.IsNullOrEmpty(folder)){
                    folder=Environment.GetFolderPath(Environment.SpecialFolder.MyPictures);
                    if(string.IsNullOrEmpty(folder)){
                        string home=Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
                        if(string.IsNullOrEmpty(home))throw new IOException();
                        folder=Path.Combine(home,"Pictures");
                    }
                }
                LastPath=Write(Path.Combine(folder,"COghe"),name,png);
                message="Saved to Pictures/COghe";
#endif
            }catch(Exception){
#if UNITY_IOS && !UNITY_EDITOR
                OnExported(-1);
                return;
#else
                message=Failed;
#endif
            }
#if !UNITY_IOS || UNITY_EDITOR
            Busy=false;
            finished?.Invoke(message!=Failed,message);
#endif
        }

        static string Write(string folder,string name,byte[] png){
            Directory.CreateDirectory(folder);
            string path=Path.Combine(folder,name);
            string temp=path+".part";
            var output=new FileStream(temp,FileMode.CreateNew,FileAccess.Write);
            try{
                using(output) output.Write(png,0,png.Length);
                File.Move(temp,path);
            }catch{
                File.Delete(temp);
                throw;
            }
            return path;
        }

#if UNITY_IOS && !UNITY_EDITOR
        delegate void Exported(int status);
        [DllImport("__Internal")] static extern void PetExportPNG(string path,Exported callback);
        static Action<bool,string> pending;
        static string temporary;

        [AOT.MonoPInvokeCallback(typeof(Exported))]
        static void OnExported(int status){
            var callback=pending;
            pending=null;
            if(temporary!=null){
                try{ File.Delete(temporary); }catch(Exception){ /* The OS may purge caches first. */ }
                temporary=null;
            }
            Busy=false;
            try{callback?.Invoke(status==1,status==1?"Saved to Files":status==0?"Save cancelled":Failed);}
            catch(Exception e){Debug.LogException(e);}
        }
#endif

#if UNITY_ANDROID && !UNITY_EDITOR
        static string SaveAndroid(byte[] png,string name){
            var context=UnityEngine.Android.AndroidApplication.currentContext;
            using var version=new AndroidJavaClass("android.os.Build$VERSION");
            if(version.GetStatic<int>("SDK_INT")<29){
                // Older systems require broad write permission for the shared
                // gallery. Use the app's external pictures folder instead.
                using var pictures=context.Call<AndroidJavaObject>("getExternalFilesDir","Pictures");
                LastPath=Write(pictures.Call<string>("getAbsolutePath"),name,png);
                return "Saved to app pictures";
            }
            using var resolver=context.Call<AndroidJavaObject>("getContentResolver");
            using var images=new AndroidJavaClass("android.provider.MediaStore$Images$Media");
            using var collection=images.GetStatic<AndroidJavaObject>("EXTERNAL_CONTENT_URI");
            using var values=new AndroidJavaObject("android.content.ContentValues");
            values.Call("put","_display_name",name);
            values.Call("put","mime_type","image/png");
            values.Call("put","relative_path","Pictures/COghe");
            values.Call("put","is_pending","1");
            using var uri=resolver.Call<AndroidJavaObject>("insert",collection,values);
            if(uri==null)throw new IOException();
            try{
                using var stream=resolver.Call<AndroidJavaObject>("openOutputStream",uri);
                if(stream==null)throw new IOException();
                try{
                    var bytes=new sbyte[png.Length];
                    Buffer.BlockCopy(png,0,bytes,0,png.Length);
                    stream.Call("write",bytes);
                }finally{stream.Call("close");}
                values.Call("clear");
                values.Call("put","is_pending","0");
                if(resolver.Call<int>("update",uri,values,null,null)!=1)throw new IOException();
            }catch{
                resolver.Call<int>("delete",uri,null,null);
                throw;
            }
            LastPath="Pictures/COghe/"+name;
            return "Saved to Pictures/COghe";
        }
#endif
    }
}
