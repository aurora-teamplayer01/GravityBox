using UnityEngine;
using UnityEngine.UI;
using static UnityEngine.Mathf;

namespace AlienPet.Abyss
{
    // Top-left pixel coordinates shared by the editor packer and the HUD.
    public static class LabSheet
    {
        public const int SheetWidth=1024,SheetHeight=2048,IconExtent=160;
        public const int CardWidth=248,CardHeight=206,LessonExtent=88;
        public static Vector2 CardOrigin(int i)=>new(4+i%4*256,1404+i/4*212);
        public static Vector2 LessonOrigin(int i)=>new(8+i%11*92,1832+i/11*96);
        public static Vector2 PropOrigin(int i)=>new(12+i%6*168,562+i/6*168);
        public static Vector2 PlateOrigin(float x,float y){
            if(x<1024)return new Vector2(x-512,y-222);
            return new Vector2(x-512,y-198);
        }
    }

    internal sealed partial class PetUI
    {
        static readonly Vector4 PaperUV=new Vector4(6f/LabSheet.SheetWidth,6f/LabSheet.SheetHeight,0,0);
        public static readonly Color InkUI=C(0x182244),IvoryUI=C(0xfffbeb),AquaUI=C(0x73f6dd),
            HoneyUI=C(0xffd350),GrapeUI=C(0xd9a4ff);
        static readonly Color Frost=C(0xffffff);

        // Use the same reusable vertices for solid shapes and their decal.
        // Local UVs survive the squeeze, stroke and drag transforms.
        void SpriteQuad(Vector2 origin,float sw,float sh,float x,float y,float w,float h,float radius,Color tint=default){
            int from=VertexMark;
            Box(x,y,w,h,radius,tint==default?Frost:tint);
            float sx=(sw-1)/(w*LabSheet.SheetWidth),sy=(sh-1)/(h*LabSheet.SheetHeight);
            float u=(origin.x+.5f)/LabSheet.SheetWidth,v=1-(origin.y+.5f)/LabSheet.SheetHeight;
            for(int k=from;k<sheet.points.Count;k++){
                var vertex=sheet.points[k];var pos=Local(vertex.position);
                vertex.uv0=new Vector4(u+Clamp(pos.x-x,0,w)*sx,v-Clamp(pos.y-y,0,h)*sy);
                sheet.points[k]=vertex;
            }
        }
        public void Art(float sx,float sy,float sw,float sh,float x,float y,float w,float h,float radius)=>
            SpriteQuad(LabSheet.PlateOrigin(sx,sy),sw,sh,x,y,w,h,radius);
        // A tighter, centred crop for the portrait on a challenge path.
        // A little more sky keeps the cake and the weight visible on wide cards.
        public void TrainingArt(int i,float x,float y,float w,float h,float radius){
            float sh=Min(LabSheet.CardHeight,LabSheet.CardWidth*h/w),sw=sh*w/h;
            float focus=i==0||i==1||i==5?.28f:.50f;
            var offset=new Vector2((LabSheet.CardWidth-sw)*.5f,(LabSheet.CardHeight-sh)*focus);
            SpriteQuad(LabSheet.CardOrigin(i)+offset,sw,sh,x,y,w,h,radius);
        }
        public void LessonArt(int i,float x,float y,float size,bool unlocked){
            SpriteQuad(LabSheet.LessonOrigin(i),LabSheet.LessonExtent,LabSheet.LessonExtent,
                x,y,size,size,11,unlocked?White:C(0xb4c0d1));
        }
        public void Badge(string id,float x,float y,float size){
            int i=id switch{
                "feed" or "apple"=>0,"pie"=>1,"candy"=>2,"icecream"=>3,"lemon"=>4,"cake"=>5,
                "wash"=>6,"shower"=>7,"towel"=>8,"rest" or "moon"=>9,"bed"=>10,"sun"=>11,
                "play" or "ball"=>12,"drums"=>13,"horn"=>14,"bubbles"=>15,"top"=>16,"musicbox"=>17,
                "lantern"=>18,"twin"=>19,"band"=>20,"book"=>21,"settings"=>22,"heart"=>23,
                "crystal"=>24,"drop"=>25,"bolt"=>26,"train"=>27,"evolve"=>28,"star"=>29,_=>-1
            };
            if(i<0){Icon(id,x,y,size,InkUI);return;}
            if(size>0)SpriteQuad(LabSheet.PropOrigin(i),LabSheet.IconExtent,LabSheet.IconExtent,x-size*.5f,y-size*.5f,size,size,0);
        }
        // A pearl rim, soft coloured bevel and short contact shadow. These
        // are vertex gradients on the same canvas, not layered UI objects.
        public void Enamel(float x,float y,float w,float h,float r,Color tint){
            float lip=Min(6,h*.10f);
            r=Min(r,Min(w,h)*.5f);
            if(h>=46)Box(x-1,y+lip+3,w+2,h+1,r+1,C(0x08233a,.11f));
            Box(x,y+lip+1,w,h,r,C(0x08233a,.21f));
            Color edge=Color.Lerp(tint,InkUI,.33f);
            if(tint==HoneyUI)edge=C(0xd18b15);
            if(tint==GrapeUI)edge=C(0x8e47b7);
            if(tint==AquaUI)edge=C(0x1fabac);
            Gradient(x,y+lip,w,h,r,tint,edge);
            Gradient(x,y,w,h,r,Color.Lerp(tint,Frost,.92f),Color.Lerp(tint,InkUI,.16f));
            Gradient(x+2,y+2,w-4,h-4,r-2,Color.Lerp(tint,Frost,.22f),Color.Lerp(tint,InkUI,.12f));
            var tone=tint==IvoryUI?C(0xeee9dc):tint;
            Gradient(x+4,y+3,w-8,h-7,r-4,Color.Lerp(tint,Frost,.55f),tone);
            if(h>=48&&h<100&&w>100)
                Gradient(x+9,y+4,w-18,h*.39f,r*.63f,Alpha(Frost,.30f),Alpha(Frost,0));
        }
        public void LiftedTitle(string name,float x,float y,float size){
            Text(name,x,y,size,Frost,true);
        }
    }
}
