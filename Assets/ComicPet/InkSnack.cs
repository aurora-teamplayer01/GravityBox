using UnityEngine;
using static UnityEngine.Mathf;
using static AlienPet.Comic.InkShapes;

namespace AlienPet.Comic
{
    internal sealed class InkSnack
    {
        public readonly Transform root,apple,dish;
        readonly Transform[] trail=new Transform[13], lines=new Transform[3], spark=new Transform[11];
        readonly Transform shade;
        public static readonly Vector3 Perch=new(.603f,2.01f,-.98f);
        static readonly Vector3 Start=new(.53f,.46f,-1.33f);
        public InkSnack(Transform parent,InkShapes art)
        {
            root=Group(parent,"Feed");
            dish=Group(root,"Bowl",new(.51f,.008f,-1.37f));
            art.Shadow(dish,new(.06f,0,0),.98f,.75f,.56f);
            art.Shadow(dish,new(0,.004f,0),.61f,.50f,.7f);
            var cream=art.Paint("FFE2B5",.24f);
            var line=art.Paint("261623");
            var curves=new Vector2[]{new(0,.016f),new(.35f,.016f),new(.469f,.045f),new(.538f,.14f),new(.56f,.277f),new(.55f,.292f),new(.521f,.294f),new(.504f,.273f),new(.49f,.17f),new(.421f,.111f),new(.3f,.08f),new(.001f,.074f)};
            Mesh Profile(Vector2[] points)=>art.Grid(60,points.Length-1,(u,v)=>{
                var xy=points[RoundToInt(v*(points.Length-1))];return new(Sin(u*PI*2)*xy.x,xy.y,Cos(u*PI*2)*xy.x);
            });
            art.Model(dish,"Vanilla ceramic",Profile(curves),cream);
            art.Model(dish,"Rim",Profile(new Vector2[]{new(.561f,.267f),new(.567f,.278f),new(.55f,.297f),new(.531f,.295f)}),line);
            art.Model(dish,"Apricot stripe",Profile(new Vector2[]{new(.492f,.07f),new(.526f,.11f)}),art.Paint("F49648",.2f));
            apple=Group(root,"Apple");
            shade=art.Shadow(dish,new(0,.086f,0),.52f,.45f,.40f);
            var fruit=art.Grid(42,28,(u,v)=>{
                float a=2*PI*u,b=(v-.5f)*PI;
                float r=.321f*Cos(b)*(1+.20f*Sin(b))*(1+.035f*Sin(5*a));
                return new(Sin(a)*r,.351f*Sin(b)-.131f*Pow(Max(0,Sin(b)),10)+.042f*Pow(Max(0,-Sin(b)),12),Cos(a)*r);
            });
            art.Model(apple,"Candy skin",fruit,art.Paint("F72939",.54f,1,1));
            art.Tube(apple,"Stem",art.Paint("7E4227",0,1),new(0,.196f,0),new(-.009f,.34f,0),new(-.04f,.49f,0),new(-.147f,.54f,0),.029f,.034f);
            art.Model(apple,"Leaf",art.Grid(18,8,(u,v)=>{
                float s=Sin(PI*u);
                return new(.37f*u-.018f,.337f+.19f*u+.29f*(v-.5f)*s,.18f*(v-.5f)*s-.045f*s);
            },false),art.Paint("86CF41",.13f,.6f,1));
            art.Tube(apple,"Stem",art.Paint("315123"),new(-.01f,.326f,-.01f),new(.105f,.421f,-.056f),new(.19f,.479f,-.049f),new(.345f,.528f,-.014f),.013f,.004f);
            for(int i=0;i<trail.Length;i++){
                var t=trail[i]=Group(root,"Guide");
                art.Oval(t,"Paper",default,Vector3.one*.034f,art.Paint("FFF4DA"));
                art.Oval(t,"Dot",new(0,.006f,-.018f),Vector3.one*.026f,line);
            }
            for(int i=0;i<3;i++){
                var t=lines[i]=Group(root,"Look!",new(-.019f+.091f*i,2.136f-.083f*i,-.88f));
                t.localRotation=Quaternion.Euler(0,0,-16-22*i);
                art.Oval(t,"Ink",default,new(.041f,.108f,.02f),line);
                art.Oval(t,"Paper",new(0,0,-.011f),new(.025f,.089f,.02f),art.Paint("FFFADE"));
            }
            for(int i=0;i<spark.Length;i++){
                var t=spark[i]=Group(root,"Pop");
                var mat=art.Paint(i%3==0?"FFE053":i%3==1?"FFF9DC":"FF6D72");
                art.Oval(t,"Ray",default,new(.026f,.106f,.024f),mat);
                art.Oval(t,"Ray",default,new(.067f,.024f,.024f),mat);
            }
        }
        public void Tick(float time,Vector3 point,float size,bool guide,float happy,Vector3 start)
        {
            apple.localPosition=point;
            apple.localRotation=Quaternion.Euler(8,Sin(time*2.8f)*8,-10+Sin(time*2)*6);
            apple.localScale=Vector3.one*Max(.0001f,size);
            shade.localScale=new(.47f*size,1,.45f*size);
            for(int i=0;i<trail.Length;i++){
                float u=Repeat((i+time*1.95f)/trail.Length,1)*.87f;
                var t=trail[i];
                t.localPosition=Vector3.Lerp(Start,point,u)+new Vector3(.425f*Sin(u*PI),0,0);
                t.gameObject.SetActive(guide);
            }
            foreach(var t in lines)t.gameObject.SetActive(guide);
            for(int i=0;i<spark.Length;i++){
                float a=i*2*PI/spark.Length;
                var t=spark[i];t.gameObject.SetActive(happy>0);
                t.localPosition=start+new Vector3(Sin(a),Cos(a),-.55f)*(1.48f-.83f*happy);
                t.localRotation=Quaternion.Euler(0,0,110*happy);
                t.localScale=Vector3.one*Max(.001f,Sin(happy*PI));
            }
        }
    }
}
