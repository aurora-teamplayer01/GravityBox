using System;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace AlienPet.Abyss
{
    // Built once in the disposable Unity project. Only the individual game
    // illustrations and props are shipped. No baked text, costs or screens.
    internal static class PetLabAtlas
    {
        const string FileName="Assets/PetLife/Resources/LabTools.png";
        static Texture2D Source(string name,int width,int height,string path=null){
            var t=new Texture2D(2,2,TextureFormat.RGBA32,false);
            if(!t.LoadImage(File.ReadAllBytes(path??Environment.GetEnvironmentVariable(name))) ||
               t.width!=width || t.height!=height)
                throw new InvalidDataException("Invalid source for "+name);
            return t;
        }
        static void TrainingCards(Texture2D atlas,string name,int width,int height,int columns,int rows,
            int w,int h,Func<int,Vector2> origin){
            var folder=Path.GetDirectoryName(Environment.GetEnvironmentVariable("PET_LAB_PROPS"));
            var src=Source(name,width,height,Path.Combine(folder,name+".png"));
            var tile=new Color[w*h];
            float cellW=width/(float)columns,cellH=height/(float)rows;
            // Six-pixel bleed on the source keeps the painted seams out of
            // every rounded corner. Downsample here, never in the player.
            for(int i=0;i<columns*rows;i++){
                float left=i%columns*cellW+6,bottom=(rows-1-i/columns)*cellH+6;
                for(int y=0;y<h;y++)for(int x=0;x<w;x++){
                    float u=(left+(x+.5f)/w*(cellW-12))/width;
                    float v=(bottom+(y+.5f)/h*(cellH-12))/height;
                    tile[x+y*w]=src.GetPixelBilinear(u,v);
                }
                var o=origin(i);
                atlas.SetPixels((int)o.x,atlas.height-(int)o.y-h,w,h,tile);
            }
            UnityEngine.Object.DestroyImmediate(src);
        }
        public static void Bake(){
            var plate=Source("PET_LAB_ART",1536,1024);
            var props=Source("PET_LAB_PROPS",1374,1145);
            var atlas=new Texture2D(LabSheet.SheetWidth,LabSheet.SheetHeight,TextureFormat.RGBA32,false);
            atlas.SetPixels32(new Color32[atlas.width*atlas.height]);
            void Art(int x,int y,int w,int h){
                var corner=LabSheet.PlateOrigin(x,y);
                atlas.SetPixels((int)corner.x,atlas.height-(int)corner.y-h,w,h,
                    plate.GetPixels(x,plate.height-y-h,w,h));
            }
            Art(526,235,234,216);Art(777,235,234,216);
            Art(526,533,234,224);Art(777,533,234,224);
            Art(1028,205,505,373);
            // The Home avatar has gone. Fit both rows of 3x symbols in the
            // old avatar strip below the incubator, without another texture.
            var icons=Source("PET_STATION_SYMBOLS",480,180);
            atlas.SetPixels(528,atlas.height-560,480,180,icons.GetPixels());
            UnityEngine.Object.DestroyImmediate(icons);
            for(int y=0;y<16;y++)for(int x=0;x<16;x++)atlas.SetPixel(x,y,Color.white);
            TrainingCards(atlas,"TrainingCards",1942,809,4,2,LabSheet.CardWidth,LabSheet.CardHeight,LabSheet.CardOrigin);
            TrainingCards(atlas,"LessonCards",1915,821,7,3,LabSheet.LessonExtent,LabSheet.LessonExtent,LabSheet.LessonOrigin);
            // The original sheet has different row heights. Keep aspect
            // and leave a transparent gutter even on narrow phone displays.
            int[] rows={7,245,476,698,927,1144};
            int[] columns={0,229,456,688,909,1138,1374};
            const int n=LabSheet.IconExtent;
            var pixels=new Color[n*n];
            for(int i=0;i<30;i++){
                int c=i%6,r=i/6;
                int l=columns[c],right=columns[c+1],top=rows[r],bottom=rows[r+1];
                if(r==1){if(c==1)right=447;if(c==2)l=447;}
                if(r==2&&c==4)right=1132; // leave the neighbouring music box out of the top
                if(r==3){if(c==2)right=675;if(c==3)l=675;}
                if(r==4){if(c==2)right=658;if(c==3)l=658;if(c==3)right=920;if(c==4)l=920;}
                float size=Mathf.Max(right-l,bottom-top);
                for(int y=0;y<n;y++)for(int x=0;x<n;x++){
                    float u=(l+right)*.5f+((x+.5f)/n-.5f)*size;
                    float v=(top+bottom)*.5f-((y+.5f)/n-.5f)*size;
                    pixels[y*n+x]=u<l||u>=right||v<top||v>=bottom?Color.clear:
                        props.GetPixelBilinear(u/props.width,1-v/props.height);
                }
                var o=LabSheet.PropOrigin(i);
                atlas.SetPixels((int)o.x,atlas.height-(int)o.y-n,n,n,pixels);
            }
            atlas.Apply(false);
            File.WriteAllBytes(FileName,atlas.EncodeToPNG());
            UnityEngine.Object.DestroyImmediate(atlas);
            UnityEngine.Object.DestroyImmediate(plate);
            UnityEngine.Object.DestroyImmediate(props);
            AssetDatabase.ImportAsset(FileName,ImportAssetOptions.ForceSynchronousImport);
            var importer=(TextureImporter)AssetImporter.GetAtPath(FileName);
            importer.npotScale=TextureImporterNPOTScale.None;
            importer.wrapMode=TextureWrapMode.Clamp;
            importer.filterMode=FilterMode.Bilinear;
            importer.mipmapEnabled=false;
            importer.alphaIsTransparency=true;
            importer.textureCompression=TextureImporterCompression.Uncompressed;
            importer.SaveAndReimport();
        }
    }
}
