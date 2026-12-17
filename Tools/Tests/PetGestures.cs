using System;
using System.IO;
using UnityEngine;

namespace AlienPet.Abyss
{
    // No window, save, speakers or Unity scene. Keep the real touch structure,
    // exercise controllers, toy gestures, progression and lineage code.
    internal sealed class PetUI
    {
        public static Color C(int hex,float a=1)=>new Color((hex>>16&255)/255f,(hex>>8&255)/255f,(hex&255)/255f,a);
        public static readonly Color Navy=C(0x010112),Mint=C(0x99ffcc),White=C(0xffffff),Gold=C(0xeeee00),Dim=C(0xcccccc),Lilac=C(0xeeddff);
        public static Color Alpha(Color c,float a){c.a=a;return c;}
        public void Shade(float f){}
        public void Plate(float a,float b,float c,float d,float e,Color f,Color g){}
        public void Text(string s,float x,float y,float size,Color c,bool bold=false){}
        public void Box(float x,float y,float w,float h,float r,Color c){}
        public void Dot(float x,float y,float r,Color c){}
        public void Line(float x,float y,float u,float v,float w,Color c){}
        public void Tri(Vector2 a,Vector2 b,Vector2 c,Color color){}
        public void Icon(string id,float x,float y,float size,Color c){}
        public void Glow(float x,float y,float r,Color c){}
        public void Orb(float x,float y,float r,Color c,Color rim){}
        public void Gradient(float x,float y,float w,float h,float r,Color c,Color k){}
        public void Arc(float x,float y,float radius,float width,float start,float end,Color c){}
    }

    public sealed partial class LifeGame
    {
        readonly PetLifeModel m=new PetLifeModel(null,()=>100000);
        PetState d=>m.Data;
        readonly PetUI ui=new PetUI();
        PetTouch p;
        float time,dt,firstX,firstY,travel,px,py,factor,stretch,turn,petTurn;
        int drag=-1,room,offered=-1;
        bool visible;
        static readonly Color[] tones={PetUI.Gold,PetUI.Mint,PetUI.Lilac,PetUI.White};
        static readonly Color Rim=PetUI.Dim,Peach=PetUI.Gold,Panel=PetUI.Navy;
        enum Page{Toys,Shop,Home}
        void Wallet(){}
        bool Top(string s,Page page=Page.Home)=>false;
        void Caption(string s,float y,Color c=default){}
        bool Hit(float x,float y,float w,float h){
            if(!p.Down||!p.In(x,y,w,h))return false;
            p.Down=false;
            return true;
        }
        void Say(string s,string c,bool b=true)=>Sound(c);
        void Meter(float x,float y,float w,float f,Color c,float h=7){}
        void Offer(bool isToy,int i){if(isToy)offered=i;}
        bool Round(string a,float x,float y)=>false;
        bool Button(string a,float x,float y,float w,float h,Color c)=>false;
        void Go(Page page)=>ClearToys();
        void Sound(string name,float volume=.6f){
            if(!File.Exists("Assets/_Game/Venom/Resources/COgheAudio/"+name+".ogg"))
                throw new Exception("Missing toy sound: "+name);
        }
        void Card(float x,float y,float w,float h,float r){}
        static void Require(bool valid,string message){if(!valid)throw new Exception(message);}

        void Frame(float x,float y,bool down=false,bool held=false,bool up=false){
            time+=dt;
            if(down){firstX=x;firstY=y;travel=0;}
            float dx=down?0:x-p.X,dy=down?0:y-p.Y;
            if(held)travel+=Mathf.Sqrt(dx*dx+dy*dy);
            p=new PetTouch{X=x,Y=y,DX=dx,DY=dy,Down=down,Held=held,Up=up};
            visible=true;stretch=1;px=195;turn=petTurn=0;
            Toys();
            if(p.Up)drag=-1;
            Require(visible && room==5 && factor>0 && stretch>0 && px>0 && px<390 && py>0 && py<844
                && !float.IsNaN(turn+petTurn),"Invalid toy pose");
        }

        void Tap(float x,float y){Frame(x,y,true,true);Frame(x,y,false,false,true);}
        void Drag(float x,float y,float u,float v,int steps=24){
            Frame(x,y,true,true);
            for(int i=1;i<=steps;i++)Frame(Mathf.Lerp(x,u,(float)i/steps),Mathf.Lerp(y,v,(float)i/steps),false,true);
            Frame(u,v,false,false,true);
        }
        void Wait(float seconds){for(int i=0;i<seconds/dt;i++)Frame(0,0);}
        void ShopTap(){
            offered=-1;
            p=new PetTouch{X=305,Y=243,Down=true,Held=true};
            Shop();
        }
        void Run(int fps,bool reduced){
            d.Age=1;d.Intro=true;dt=1f/fps;d.Reduced=reduced;
            d.Drops=25;
            ShopTap();
            Require(offered<0,"Horn before Lv7");
            d.XP=1900;d.Drops=7;
            ShopTap();
            Require(offered<0,"Horn without enough Drops");
            d.Drops=8;
            ShopTap();
            Require(offered==2,"Missing horn purchase");
            ClearToys();
            for(int i=0;i<9;i++){
                toy=i;d.Toys[i]=1;
                ClearToys();d.Need[3]=20;
                switch(i){
                    case 0:
                        Tap(195,600);Wait(.43f);ClearToys();Wait(2.1f);
                        Require(d.ToyPlays[i]==0 && d.Need[3]==20,"Interrupted catch awarded Joy");
                        for(int j=0;j<3;j++){
                            if(reduced)Drag(195,600,260,389);
                            else Tap(195,600);
                            Tap(195,600); // Ignore a tap during the pet's turn.
                            Wait(2.1f);
                        }
                        Require(d.Care[reduced?2:3]==1,"High/low catch did not register");
                        break;
                    case 1:Tap(127,550);Tap(270,550);break;
                    case 2:Drag(78,572,312,572,1);break;
                    case 3:Drag(180,550,188,555,fps);break;
                    case 4:Drag(110,552,290,552);Tap(195,340);break;
                    case 5:Drag(80,567,310,567);Drag(145,360,268,350);break;
                    case 6:Drag(70,560,321,578);Tap(195,568);break;
                    case 7:Drag(150,552,61,600);break;
                    case 8:Tap(85,564);Tap(85,564);Tap(195,564);Tap(308,564);break;
                }
                Wait(4f);
                Require(d.ToyPlays[i]==1 && d.LastToy==i && d.Need[3]==60,
                    ToyNames[i]+" count="+d.ToyPlays[i]+" step="+playStep+" joy="+d.Need[3]);
            }
            Console.WriteLine("Nine toy gestures and purchase gates passed at "+fps+" Hz, reduced motion "+reduced);
        }
        static void Main(){
            Console.WriteLine(PetExerciseProof.TestAll());
            foreach(int fps in new[]{15,30,60,120}){
                new LifeGame().Run(fps,false);
                new LifeGame().Run(fps,true);
            }
        }
    }
}
