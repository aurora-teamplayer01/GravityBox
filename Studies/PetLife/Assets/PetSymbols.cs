using UnityEngine;
using static UnityEngine.Mathf;
namespace AlienPet.Abyss
{
    internal sealed partial class PetUI
    {
        // The same silhouettes identify actions, the creature's thought bubbles,
        // the need gauges, the training map and the family album.
        public void Icon(string id,float x,float y,float size,Color c){
            // The ten small line icons from the selected lab board fit
            // on the shared atlas. Keep the procedural marks inside games.
            int symbol=id switch {
                "palette"=>0,"book"=>1,"settings"=>2,"bond"=>3,"barbell"=>4,
                "dna"=>5,"flag"=>6,"back"=>7,"arrow"=>8,"orbit"=>9,_=>-1
            };
            if(symbol>=0){
                if(c.a<=0)return;
                var origin=new Vector2(534+96*(symbol%5),383+90*(symbol/5));
                SpriteQuad(origin,84,84,x-size*.5f,y-size*.5f,size,size,0,c);
                return;
            }
            float u=size/24;
            Vector2 P(float a,float b)=>new(x+a*u,y+b*u);
            void D(float a,float b,float r)=>Dot(x+a*u,y+b*u,r*u,c);
            void L(float a,float b,float d,float e,float w=2.1f){
                Line(x+a*u,y+b*u,x+d*u,y+e*u,w*u,c);
                D(a,b,w*.5f);D(d,e,w*.5f);
            }
            void T(float a,float b,float d,float e,float f,float g)=>Tri(P(a,b),P(d,e),P(f,g),c);
            void R(float a,float b,float r,float w=1.8f)=>Arc(x+a*u,y+b*u,r*u,w*u,0,2*PI,c);
            switch(id){
                case "heart":D(-4.6f,-3,5.4f);D(4.6f,-3,5.4f);T(-9.2f,0,9.2f,0,0,10);break;
                case "food":case "apple":D(-3,-.3f,6.4f);D(3,-.3f,6.4f);D(-2.9f,3.6f,5.4f);D(2.9f,3.6f,5.4f);L(0,-5,3,-10);L(4,-9,7,-10,3);break;
                case "drop":D(0,2,7.2f);T(-6, -2,0,-11,6,-2);break;
                case "bolt":T(2,-11,-9,2,2,2);T(-1,11,9,-2,-2,-2);break;
                case "star":case "spark":
                    int n=id=="star"?10:8;for(int i=0;i<n;i++){
                        Vector2 Tip(int j){float a=PI*2*j/n-PI*.5f,r=j%2==0?11:n==8?3.2f:5.2f;return P(r*Cos(a),r*Sin(a));}
                        Tri(P(0,0),Tip(i),Tip(i+1),c);
                    }break;
                case "sun":D(0,0,5.4f);for(int i=0;i<8;i++){float a=PI*.25f*i;L(8*Cos(a),8*Sin(a),10*Cos(a),10*Sin(a));}break;
                case "moon":Arc(x-1*u,y+1*u,6.7f*u,5.5f*u,-.2f,PI*1.53f,c);Icon("spark",x+4*u,y-5*u,size*.42f,c);break;
                case "bubble":case "bath":R(-3,3,6);R(5,-5,4);D(6,6,2);D(-5,1,1.3f);break;
                case "ball":R(0,0,9);Arc(x-15*u,y,14*u,1.9f*u,-.63f,.63f,c);Arc(x+15*u,y,14*u,1.9f*u,PI-.63f,PI+.63f,c);break;
                case "play":T(-6,-9,9,0,-6,9);break;
                case "pause":L(-4,-7,-4,7,4);L(4,-7,4,7,4);break;
                case "check":L(-8,0,-2,6,3);L(-2,6,8,-6,3);break;
                case "close":L(-6,-6,6,6);L(6,-6,-6,6);break;
                case "plus":L(-7,0,7,0);L(0,-7,0,7);break;
                case "shield":L(0,-10,-8,-6);L(-8,-6,-7,4);L(-7,4,0,10);L(0,10,7,4);L(7,4,8,-6);L(8,-6,0,-10);D(0,-1,3);break;
                case "power":case "train":L(-11,0,11,0,3.2f);L(-7,-7,-7,7,4);L(7,-7,7,7,4);L(-11,-3,-11,3,2);L(11,-3,11,3,2);break;
                case "care":D(-6,-4,3.2f);D(6,-4,3.2f);D(0,-8,3);D(0,4,5.4f);D(-4,6,3.3f);D(4,6,3.3f);break;
                case "evolve":
                    for(int sign=-1;sign<=1;sign+=2){
                        L(-6*sign,-10,-5*sign,-6,2);
                        L(-5*sign,-6,5*sign,6,2);
                        L(5*sign,6,6*sign,10,2);
                    }
                    for(int i=-1;i<2;i+=2){L(-4,i*7,4,i*7,1.5f);L(-3,i*4,3,i*4,1.5f);}
                    break;
                case "crystal":
                    L(0,-11,8,-2);L(-8,-2,0,-11);L(-8,-2,0,11);L(8,-2,0,11);
                    L(-7,-2,7,-2,1.6f);L(0,-10,-2,-2,1.2f);L(-2,-2,0,10,1.2f);break;
                case "camera":
                    L(-10,-6,-5,-6);L(-5,-6,-3,-9);L(-3,-9,3,-9);L(3,-9,5,-6);L(5,-6,10,-6);
                    L(-10,-6,-10,8);L(10,-6,10,8);L(-10,8,10,8);R(0,1,4);D(7,-3,.9f);break;
                case "lock":R(0,-4,4.8f,2);Box(x-8*u,y-1.5f*u,u*16,u*11,2.4f*u,c);break;
                case "rotate":Arc(x,y,8*u,2*u,-1.65f,3.86f,c);T(-4,-9,1,-4,1,-12);break;
                case "drum":R(0,1,8);L(-7,1,7,1);L(-4,-5,-10,-10);L(5,-4,9,-10);break;
                case "horn":T(9,-9,9,9,-5,0);L(-10,0,0,0,3);R(-3,4,4);break;
                case "draw":L(-6,6,7,-7,5);T(-10,10,-8,3,-3,8);break;
                case "note":D(-5,6,4);L(-2,6,-2,-7);L(-2,-7,6,-9,4);L(7,-9,7,3);D(4,3,4);break;
                case "pet":D(0,2,7.4f);D(6,6,3.6f);D(-6,6,3.6f);L(-3,-3,-6,-8,1.2f);L(3,-3,7,-9,1.2f);D(-6,-8,1.8f);D(7,-9,1.8f);Dot(x-3*u,y,1.8f*u,Navy);Dot(x+3*u,y,1.8f*u,Navy);break;
                default:Icon("spark",x,y,size,c);break;
            }
        }
    }
}
