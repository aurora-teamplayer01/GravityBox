using UnityEngine;
using static UnityEngine.Mathf;
using static AlienPet.Comic.InkShapes;

namespace AlienPet.Comic
{
    internal sealed partial class InkPet
    {
        readonly InkShapes art;
        readonly Material black,skin,glaze,cream,fin,violet;
        public readonly Transform root;
        readonly Transform face,head,body,open,grin,feelers,shadow,feet,closed;
        readonly Transform[] eyes=new Transform[2], pupils=new Transform[2], antennae=new Transform[2],
                             wings=new Transform[2], nerves=new Transform[2], tails=new Transform[6];
        readonly Transform[] toes=new Transform[7];
        readonly Transform brace,brows;
        readonly Transform[] sweat=new Transform[4], drops=new Transform[5];
        readonly Transform[] fist=new Transform[2];
        public Vector3 Mouth=>face.TransformPoint(new Vector3(0,-.24f,-.87f));
        public InkPet(Transform parent,InkShapes shapes)
        {
            art=shapes; black=art.Paint("100E18");skin=art.Paint("0E1221",1,1,.7f);
            glaze=art.Paint("151827",.8f,.95f,.5f);cream=art.Paint("FFF2CC");
            fin=art.Paint("35DED3",.33f,1,.9f);violet=art.Paint("834CD4",.72f,1,.85f);
            root=Group(parent,"COghe · Ink rig");
            shadow=Group(root,"Contact");art.Shadow(shadow,new(.06f,.006f,0),1.28f,.98f,.47f);
            art.Shadow(shadow,new(0,.008f,-.12f),.97f,.72f,.84f);
            body=Group(root,"Squash");feet=Group(body,"Mantle");
            art.Oval(feet,"Pool",new(0,.144f,0),new(.77f,.146f,.67f),skin);
            art.Oval(feet,"Rising liquid",new(0,.276f,0),new(.61f,.30f,.548f),skin);
            brace=Group(body,"Bracing on crate");
            for(int i=0;i<sweat.Length;i++){
                sweat[i]=art.Oval(brace,"Sweat",default,new(.039f,.092f,.043f),art.Paint("7CEDFF",.37f,1),55);
            }
            for(int i=0;i<drops.Length;i++)
                drops[i]=art.Oval(feet,"Splash",default,new(.033f,.08f,.038f),skin);
            for(int side=0;side<2;side++){
                float z=side==0?-.50f:.26f;
                fist[side]=Group(brace,"Push",new(.91f,.69f,z));
                art.Tube(fist[side],"Elbow",glaze,new(-.85f,-.17f,0),new(-.44f,-.31f,-.33f),new(-.20f,-.16f,-.19f),Vector3.zero,.115f,.099f);
                art.Oval(fist[side],"Palm",new(-.021f,.04f,0),new(.106f,.179f,.152f),skin,-10);
            }
            for(int i=0;i<toes.Length;i++){
                float a=2*PI*(i+.14f)/toes.Length;
                toes[i]=art.Oval(feet,"Ink lobe",new(Sin(a)*.54f,.129f,Cos(a)*.46f),new(.216f+.042f*Cos(i*7),.13f,.39f+.08f*Sin(i*13f)),skin);
                toes[i].localRotation=Quaternion.Euler(0,a*Rad2Deg,0);
            }
            head=Group(body,"Head",new(0,.92f,0));
            jelly=art.Oval(head,"Jelly",Vector3.zero,new(.825f,.825f,.825f),skin);
            face=Group(head,"Face");
            open=Group(face,"Hungry");grin=Group(face,"Grinning");closed=Group(face,"Sleep");
            MouthShapes();
            brows=Group(face,"Trying hard");
            for(int i=0;i<2;i++){
                float sign=i*2-1;
                art.Tube(brows,"Brow",black,new(sign*.014f,.33f,-.83f),new(sign*.092f,.335f,-.84f),new(sign*.26f,.483f,-.766f),new(sign*.42f,.45f,-.65f),.052f,.021f);
            }
            var shine=art.Paint("FFFFFF");
            for(int i=0;i<2;i++){
                int s=i*2-1;
                var eye=Group(face,"Lid",new(s*.239f,.28f,-.741f)); eyes[i]=eye;
                eye.localRotation=Quaternion.Euler(18,-s*16,s*10);
                art.Oval(eye,"Dark lash",Vector3.zero,new(.248f,.268f,.103f),black);
                art.Oval(eye,"Ivory",new(0,-.002f,-.017f),new(.232f,.245f,.111f),cream);
                pupils[i]=Group(eye,"Look");
                art.Oval(pupils[i],"Inky pupil",Vector3.zero,new(.091f,.115f,.037f),black);
                art.Oval(pupils[i],"Glint",new(-.031f,.047f,-.034f),new(.021f,.021f,.007f),shine);
                art.Tube(closed,"Dozing",black,new(s*.08f,.22f,-.801f),new(s*.14f,.095f,-.833f),new(s*.32f,.105f,-.788f),new(s*.41f,.23f,-.708f),.022f,.017f,14,.017f);
                BuildWing(i,s);
                BuildTentacles(i,s);
            }
            foreach(var p in new[]{new Vector2(-.623f,-.058f),new Vector2(-.525f,.042f),new Vector2(-.506f,-.108f)}){
                var pos=OnFace(p.x,p.y,.011f);
                var t=art.Oval(face,"Birthmark",pos,new(.065f,.065f,.016f),cream);
                t.localRotation=Quaternion.FromToRotation(Vector3.back,pos.normalized);
            }
            feelers=Group(head,"Antennae");
            antennae[0]=Group(feelers,"Kink",new(-.27f,.725f,0));
            var stalk=antennae[0];var k=new Vector3(-.065f,.30f,0);
            art.Tube(stalk,"Stalk",skin,new(0,-.05f,0),new(.02f,.16f,-.01f),new(-.05f,.235f,0),k,.075f,.035f);
            art.Oval(stalk,"Joint",k,Vector3.one*.036f,black);
            var t1=new Vector3(-.42f,.30f,0);
            art.Tube(stalk,"Tip",skin,k,new(-.236f,.485f,0),new(-.18f,.49f,0),t1,.037f,.046f);
            art.Oval(stalk,"Sensor",t1,Vector3.one*.112f,skin);
            antennae[1]=Group(feelers,"Curl",new(.10f,.77f,.09f));
            var tip=new Vector3(.48f,.94f,0);
            art.Tube(antennae[1],"Arch",skin,Vector3.down*.045f,new(-.118f,.46f,0),new(.006f,.93f,0),tip,.078f,.105f,23,-.044f);
            art.Oval(antennae[1],"Tip",tip,new(.213f,.177f,.184f),skin,22);
        }

        static Vector3 OnFace(float x,float y,float dz)=>new(x,y,-Sqrt(Max(.001f,.825f*.825f-x*x-y*y))-dz);
        // Conform every layer of the mouth to the curved head, so the fangs and tongue
        // have the right parallax even during a turn or a tilt.
        void Patch(Transform parent,string name,Material mat,float left,float right,
                   System.Func<float,float> lower,System.Func<float,float> upper,float dz)
        {
            var m=art.Grid(26,10,(u,t)=>{
                float x=Lerp(right,left,u);
                return OnFace(x,Lerp(lower(x),upper(x),t),dz);
            },false);
            art.Model(parent,name,m,mat);
        }
        void MouthShapes()
        {
            float Jaw(float x)=>-.627f+.595f*Pow(Abs(x)/.406f,3.15f);
            float Lip(float x)=>-.052f+.31f*x*x;
            Patch(open,"Lip",black,-.406f,.406f,Jaw,Lip,.012f);
            Patch(open,"Mouth",art.Paint("491F2A"),-.374f,.374f,x=>Jaw(x)+.043f,x=>Lip(x)-.025f,.021f);
            Patch(open,"Throat",art.Paint("28131F"),-.30f,.30f,x=>-.37f+2.9f*x*x,x=>Lip(x)-.027f,.027f);
            Patch(open,"Tongue",art.Paint("F55668"),-.265f,.265f,x=>Max(Jaw(x)+.048f,-.596f+2.42f*x*x),x=>-.296f-1.65f*x*x,.039f);
            Patch(open,"Tongue light",art.Paint("FF9691"),-.17f,.08f,x=>-.382f+1.7f*(x+.045f)*(x+.045f),x=>-.327f-.9f*(x+.045f)*(x+.045f),.053f);
            for(int i=0;i<2;i++){
                float x0=i==0?-.231f:.231f;
                Patch(open,"Baby fang",cream,x0-.073f,x0+.073f,x=>Lip(x)-.028f-.121f*(1-Abs(x-x0)/.073f),x=>Lip(x)-.006f,.054f);
            }
            Patch(grin,"Smile border",black,-.435f,.435f,x=>-.37f+1.76f*x*x,x=>-.12f+.40f*x*x,.011f);
            for(int i=0;i<6;i++){
                float x0=(i-3)*.126f;
                Patch(grin,"Smile",cream,x0+.004f,x0+.122f,x=>-.345f+1.62f*x*x,x=>-.154f+.56f*x*x,.023f);
            }
        }

        void BuildWing(int i,int s)
        {
            var wing=wings[i]=Group(head,"Fin socket",new(s*.55f,-.035f,.125f));
            Vector3 Membrane(float u,float t){
                float x=.885f*u;
                float top=.055f+.452f*Sin(u*1.81f)+.076f*Sin(PI*u);
                float bot=-.4f+.899f*u-.148f*Abs(Sin(PI*u*2))-.156f*Sin(PI*u)-.32f*Pow(1-Abs(Sin(PI*u*2)),2)*Sin(u*PI);
                float y=Lerp(bot,top,t);
                return new Vector3(s*x,y,.05f-.16f*Sin(PI*u)-.12f*Sin(PI*t)*Sin(u*PI));
            }
            var mat=art.Paint("51F1E7",.18f,0,1);
            mat.SetFloat("_Web",1);
            art.Model(wing,"Aqua web",art.Grid(30,9,Membrane,false),mat);
            art.Tube(wing,"Leading edge",skin,new(0,.04f,.04f),new(s*.29f,.407f,-.138f),new(s*.58f,.65f,-.10f),new(s*.885f,.498f,.05f),.081f,.015f);
            art.Tube(wing,"Ridge",fin,new(0,0,-.03f),new(s*.25f,.367f,-.16f),new(s*.6f,.63f,-.16f),new(s*.86f,.495f,.016f),.058f,.011f);
            for(int n=0;n<2;n++){
                float u=n*.5f;
                var edging=art.Grid(20,1,(v,h)=>Membrane(u+.5f*v,0)+new Vector3(0,.021f*h-.01f,-.007f),false);
                art.Model(wing,"Ink edging",edging,black);
            }
            art.Tube(wing,"Fold",glaze,new(0,-.16f,-.03f),new(s*.18f,.125f,-.16f),new(s*.38f,.187f,-.148f),new(s*.44f,.005f,-.11f),.051f,.013f);
            var nervesRoot=nerves[i]=Group(wing,"Star capillaries");
            var glow=art.Paint("FFE0FF",.36f);
            var purple=art.Paint("AC4EFF",.38f);
            // One trunk splits over each membrane. Stagger the ends to leave clear gaps in silhouette.
            for(int j=0;j<5;j++){
                var end=j switch {
                    0=>new Vector3(.39f,-.073f,-.27f),
                    1=>new Vector3(.27f,.148f,-.335f),
                    2=>new Vector3(.54f,.09f,-.303f),
                    3=>new Vector3(.49f,.32f,-.274f),
                    _=>new Vector3(.695f,.32f,-.185f)
                };
                end.x*=s;
                Vector3 p0=new(.025f*s,-.1f,-.263f),
                    p1=new(.15f*s,-.042f,-.307f),
                    p2=end+new Vector3(-s*.079f,j%2==0?.116f:-.064f,-.046f);
                art.Tube(nervesRoot,"Vein",purple,p0,p1,p2,end,.023f,.012f,12);
                var offset=Vector3.back*.016f;
                art.Tube(nervesRoot,"Iridescence",glow,p0+offset,p1+offset,p2+offset,end+offset,.011f,.004f,12);
                art.Oval(nervesRoot,"Nerve",end,new(.038f,.039f,.018f),purple);
                art.Oval(nervesRoot,"Light",end+offset*.8f,Vector3.one*.028f,glow);
            }
            var bend=new Vector3(s*.346f,.687f,.164f);
            art.Tube(nervesRoot,"Frond",violet,new(0,.11f,.09f),new(s*.19f,.44f,.1f),new(s*.412f,.382f,.13f),bend,.054f,.037f,17,.047f);
            art.Tube(nervesRoot,"Frond curl",violet,bend,new(s*.31f,.859f,.16f),new(s*.18f,.833f,.10f),new(s*.193f,.716f,.074f),.037f,.013f);
            art.Oval(nervesRoot,"Frond tip",new(s*.193f,.716f,.074f),Vector3.one*.03f,glow);
        }
        void BuildTentacles(int i,int s)
        {
            // A continuous sweep through a long S bend into a return curl.
            var plume=art.Paint("9B60EE",.9f,1,.62f);
            plume.SetFloat("_Plume",1);
            for(int j=0;j<3;j++){
                var t=tails[i*3+j]=Group(head,"Nebula tail",new(s*(.08f+.169f*j),-.41f,.22f-.18f*j));
                var a=new Vector3(0,0,0);
                float span=.62f+.324f*j, length=1.97f-.30f*j+(s<0?.04f:0);
                var b=new Vector3(.71f+.09f*j,-1.09f+j*.195f,-.18f);
                var d=new Vector3(span*s,-length,.036f);
                var c=d+new Vector3(-s*.56f,.43f,.074f);
                var e=d+(d-c)*.80f;
                var f=d+new Vector3(.41f*s,-.72f,-.20f);
                var g=d+new Vector3(.04f*s,-.72f,-.24f);
                var h1=g+(g-f)*.79f;
                var h2=g+new Vector3(-.45f*s,.34f,-.08f);
                var h3=g+new Vector3(-.20f*s,.31f,-.1f);
                var shape=art.Grid(12,44,(u,k)=>{
                    bool curl=k>.5f,tip=k>.8f;
                    var p0=tip?g:curl?d:a;var p1=tip?h1:curl?e:b;
                    var p2=tip?h2:curl?f:c;var p3=tip?h3:curl?g:d;
                    float h=tip?(k-.8f)*5:curl?(k-.5f)/.3f:k*2,w=1-h;
                    Vector3 pos=w*w*w*p0+3*w*w*h*p1+3*w*h*h*p2+h*h*h*p3;
                    var dir=(w*w*(p1-p0)+2*h*w*(p2-p1)+h*h*(p3-p2)).normalized;
                    var side=Vector3.Cross(dir,Vector3.forward).normalized;
                    float width=(.188f+.04f*Cos(k*PI*4f)-.095f*k)*(1-.12f*j)*(1-.96f*SmoothStep(0,1,Max(0,k-.69f)/.31f));
                    return pos+(Sin(u*PI*2)*side+Cos(u*PI*2)*Vector3.Cross(side,dir))*width;
                });
                art.Model(t,"Curl",shape,j==1?glaze:plume);
            }
        }
        public void Pose(float time,float hunger,float joy,float adult,float age,bool sleepy,bool gym,float effort,float turn,Vector2 look)
        {
            float wave=Sin(time*3.47f),breath=wave*.026f, eat=joy*Sin(joy*PI*3);
            float squish=breath+eat*.13f-effort*.1f-(sleepy?.19f:0);
            float shift=adult*adult*(2.41f+.085f*wave)+Max(0,joy*Sin(joy*PI*2))*.24f;
            body.localPosition=new(0,shift,0);
            brace.gameObject.SetActive(gym);
            brows.gameObject.SetActive(gym||adult>.67f);
            head.localPosition=new(gym?-.105f:0,.88f,0);
            head.localScale=new(1.015f,1,.99f);
            body.localScale=new(1-squish*.51f,1+squish,1-squish*.51f);
            if(gym)for(int i=0;i<2;i++){
                var hand=fist[i];
                hand.localPosition=new(.815f/body.localScale.x,.58f/body.localScale.y,i==0?-.47f:.26f);
            }
            feet.localScale=new Vector3(gym?1.18f:1,1,1)*(1-adult*.92f);
            shadow.localScale=Vector3.one*(1-.36f*adult);
            head.localRotation=Quaternion.Euler(0,turn,4*Sin(time*1.65f)-effort*12);
            face.localRotation=Quaternion.Euler(9+hunger*10+look.y*3,gym?-27:-7-8*hunger-5*look.x,3+hunger*8);
            feelers.localRotation=Quaternion.Euler(0,5,6*wave+(gym?22f+effort*4:0));
            float blink=1-SmoothStep(0,1,Clamp01((Abs(Repeat(time+.81f,3.56f)-1.78f)-.012f)*14));
            for(int i=0;i<2;i++){
                int s=i*2-1;
                eyes[i].gameObject.SetActive(!sleepy);
                eyes[i].localScale=new(1,Max(.046f,1-blink)*Lerp(1,.78f,effort),1);
                float x=Clamp(.043f*look.x+.016f*hunger-.017f*s,-.087f,.087f), y=.048f*look.y+.03f*hunger+.052f*adult;
                pupils[i].localPosition=new(x,y,-.128f+.75f*(x*x+y*y));
                antennae[i].localRotation=Quaternion.Euler(13*Sin(time*3+i),0,10*Sin(time*3.1f+i)-s*(sleepy?57:0));
                float size=.002f+age*(.716f+1.245f*adult);
                wings[i].localScale=new(size,size*(.95f+.07f*wave),size);
                wings[i].localRotation=Quaternion.Euler(0,s*(Sin(time*5)*13+5),s*(7*wave+9*hunger-29*(sleepy?1:0)));
                wings[i].gameObject.SetActive(age>.01f);
                nerves[i].gameObject.SetActive(adult>.02f);
                nerves[i].localScale=Vector3.one*Max(.001f,adult);
                for(int j=0;j<3;j++){
                    var t=tails[i*3+j];t.gameObject.SetActive(adult>.02f);t.localScale=Vector3.one*Max(.001f,adult);
                    t.localRotation=Quaternion.Euler(Sin(time*3+j)*8,0,4*Sin(time*2+1.8f*j)+s*(j*1.8f-3));
                }
            }
            for(int i=0;i<toes.Length;i++){
                var scale=toes[i].localScale;scale.y=.128f+.016f*Sin(time*5+i);
                scale.z=.38f+.045f*Sin(time*3.8f+i*2);toes[i].localScale=scale;
            }
            for(int j=0;j<sweat.Length;j++){
                float t=Repeat(time*1.6f+j*.28f,1f);
                var dot=sweat[j];
                dot.localPosition=new(-.75f-.34f*t,1.62f+Sin(PI*t)*.41f+j*.094f,-.37f);
                dot.localScale=new Vector3(.048f,.112f,.049f)*effort*Sin(t*PI);
            }
            for(int j=0;j<drops.Length;j++){
                float t=Repeat(time*.84f+j*.233f,1);
                var drop=drops[j];
                int s=(j%2==0?-1:1);
                drop.localPosition=new(s*(.76f+t*.229f),.16f+Sin(PI*t)*(.39f-.04f*j),-.21f);
                drop.localRotation=Quaternion.Euler(0,0,s*(t*122-55));
                drop.localScale=new Vector3(.034f,.076f,.036f)*(gym||sleepy?0:Sin(PI*t)*1.13f);
            }
            bool hungry=hunger>.28f&&!sleepy&&!gym;
            open.gameObject.SetActive(hungry);grin.gameObject.SetActive(!hungry);closed.gameObject.SetActive(sleepy);
        }
    }
}
