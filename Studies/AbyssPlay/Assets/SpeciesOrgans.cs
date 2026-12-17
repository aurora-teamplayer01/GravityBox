using UnityEngine;
using static UnityEngine.Mathf;

namespace AlienPet.Abyss
{
    internal sealed partial class SpeciesBody
    {
        // A heavy double knuckle, an asymmetric swimmer, a negative-space halo.
        void Titan(){
            float k=growth;
            Blob(new Vector3(0,.32f*k,.18f),new Vector3(.83f,.40f,.73f)*k);
            Blob(new Vector3(0,head.y*.62f,.23f),new Vector3(.85f*breath,.61f,.58f)*k);
            for(int s=-1;s<=1;s+=2){
                float push=branch==0 && s==handed?season:0;
                float x=s*k*(1.27f+.07f*flare+.14f*span-.15f*push);
                float r=k*(.48f+.19f*stage)*Min(1.16f,bulk)*(1+s*side*.09f+.18f*push);
                var elbow=new Vector3(s*(1+.18f*span)*k,head.y+(.41f+.28f*Tilt)*k+.2f*flare,.26f);
                var fist=new Vector3(x,r*.84f+Max(0,s*sway)*.55f+push*.55f,-.56f-.17f*push);
                Arc(head+new Vector3(.22f*s,.03f,.60f),elbow+new Vector3(-.4f*s,.47f,.13f)*k,
                    elbow+new Vector3(.36f*s,.16f,-.13f)*k,fist,.36f*k,r*.67f,7,.59f);
                if(d.Hybrid==1){
                    // The speed echo coils the forearm like a spring.
                    for(int j=0;j<3;j++){
                        float a=(time*2+j)*.3f;
                        Blob(Vector3.Lerp(fist,elbow,.26f+.19f*j)+new Vector3(.15f*s*Sin(a),0,.08f),
                            new Vector3(.47f,.17f,.48f),j==1?1.09f:.56f);
                    }
                }
                Blob(fist,new Vector3(r,r*1.04f,r*.95f),.375f);
                if(d.Stage>=3)for(int j=-1;j<=1;j++){
                    var p=fist+new Vector3(j*r*.48f,-r*.16f,-r*.79f);
                    Blob(p,new Vector3(.288f,.55f,.32f)*r,.14f);
                }
                if(d.Stage>=5){
                    var tip=elbow+new Vector3(s*(.14f+.27f*span+.21f*sail),(.63f+.29f*bend+.42f*apex+.23f*crest)*k,0);
                    Arc(elbow,elbow+Vector3.up*.24f,tip-Vector3.right*s*.15f,tip,.22f*k,.061f,7);
                    if(d.Stage>=8 && d.Hybrid!=1){
                        var tine=tip+new Vector3(-s*.53f,.26f*apex,.04f);
                        Arc(elbow,elbow+Vector3.up*.43f,tine-Vector3.up*.15f,tine,.164f*k,.06f,7);
                    }
                }
            }
        }

        void Leviathan(){
            float k=growth, s=-handed;
            var throat=head+new Vector3(.2f*s,-.24f,.24f);
            if(d.Hybrid==0){
                // A swimmer that later trained strength balances on its tail.
                var ball=new Vector3(.44f*s,.46f,.11f);
                var waist=new Vector3(.04f,sway+1.22f,.18f);
                Arc(throat,new Vector3(1.48f*s,head.y-.29f,.32f),new Vector3(1.23f*s,1.57f,.25f),waist,.45f,.3f,10);
                Arc(waist,new Vector3(-1.16f*s,.94f,.11f),new Vector3(-.9f*s,.57f,.06f),ball,.30f,.21f,10);
                Blob(ball,new Vector3(.57f,.51f,.57f),.51f);
                Arc(ball,ball+new Vector3(.58f*s,.01f,.11f),new Vector3(1.61f*s,.99f,.02f),
                    new Vector3(1.26f*s,1.24f+flare*.33f,0),.23f,.06f,9);
            }else{
                float wave=sway+.14f*bend;
                var cross=new Vector3((.75f+.27f*Tilt)*k*s,head.y-.11f+.43f*Tilt,.16f);
                for(int j=-1;j<=1;j+=2){
                    float amp=(.76f+.26f*span+.10f*flare)*k*j;
                    var p=cross+new Vector3(0,wave*j,.29f*j);
                    Arc(throat,throat+new Vector3(.53f*k*s,amp,.22f*j),p+new Vector3(-.47f*k*s,amp,0),
                        p,.34f*k,.17f*k,11);
                    var tip=new Vector3((1.33f+.26f*span-.24f*Tilt)*k*s,
                        head.y+(.47f+.37f*stage)*k*j+wave+.36f*Tilt,.05f+.28f*j);
                    Arc(p,p+new Vector3(.65f*k*s,-amp*.81f,.12f*j),tip+new Vector3(.79f*k*s,-amp*.56f,0),tip,
                        .184f*k,.074f,16);
                }
            }
            for(int j=0;j<(d.Stage>=7?3:d.Stage>=4?2:1);j++){
                var start=OnHead(.21f*s,.39f,.12f+j*.19f);
                var end=start+new Vector3((.66f+.24f*j)*s,.59f*stretch-.23f*j,.25f)*k;
                Arc(start,start+Vector3.up*.21f,end-Vector3.right*.23f*s,end,.15f*k,.047f,6);
            }
        }

        void Eclipse(){
            float k=growth;
            var bottom=head+new Vector3(sway,-.87f*k,.14f);
            Arc(head,head+Vector3.back*.15f,bottom+Vector3.up*.25f,bottom,.52f*k,.09f*k,7);
            for(int s=-1;s<=1;s+=2){
                float wing=k*span*(1.37f+.092f*flare+.17f*Tilt);
                float curl=branch==0 && s==handed ? season : 0;
                var start=OnHead(s*.34f,-.19f,.3f);
                var elbow=head+new Vector3(wing*s,.57f*k,.35f);
                float gap=Lerp(1.08f,.16f,stage)+.15f*flare+1.35f*curl+.7f*Max(0,Tilt);
                var tip=head+new Vector3(k*gap*s+sway,k*(1.79f+.14f*bend-.33f*curl),.14f);
                Arc(start,start+new Vector3(wing*s,-.66f*k,.1f),elbow-Vector3.up*.75f*k,elbow,.33f*k,.229f*k,10);
                Arc(elbow,elbow+Vector3.up*.84f*k,tip+new Vector3((.74f-.44f*curl)*k*s,-.12f*k,0),
                    tip,.23f*k,.052f,11,1.14f);
                if(d.Stage>=5){
                    var spur=elbow+new Vector3((.29f+.12f*apex)*k*s,(.56f+.27f*apex)*k+.11f*stretch,.13f);
                    Arc(elbow,elbow+Vector3.right*.24f*s,spur-Vector3.up*.14f,spur,.132f*k,.051f,6);
                }
            }
            if(d.Stage>=3){
                var sun=head+new Vector3(sway,k*1.15f+.052f*Sin(time*2),.06f);
                Pearl(sun,(.132f+.093f*apex)*k);
                if(d.Stage>=8)for(int s=-1;s<=1;s+=2)
                    Pearl(sun+new Vector3(.39f*s,.09f*Cos(time)*s,.19f),.074f);
            }
        }

        void Kraken(){
            float k=growth;
            int n=d.Stage<4?4:d.Stage<7?6:(branch==1?8:6);
            var root=head+new Vector3(0,-.35f,.17f);
            Blob(root,new Vector3(.65f*breath,.64f,.54f)*k);
            for(int j=0;j<n;j++){
                float a=2*PI*(j+.45f)/n+.12f*bend;
                var radial=new Vector3(Sin(a),0,Cos(a)*.79f);
                float roll=Sin(3*time+1.7f*j);
                if(d.Stage>=4&&Abs(radial.x)>.8f && branch!=1){
                    float dir=Sign(radial.x);
                    var high=head+new Vector3(dir*(1.22f+.27f*roll),.92f*season+.27f*roll-.46f*Tilt,.18f)*k;
                    var elbow=new Vector3(dir*1.6f*k,head.y*.59f,.16f);
                    Arc(root,root+Vector3.down*.61f,elbow-Vector3.up*.52f,elbow,.31f*k,.21f*k,10);
                    Arc(elbow,elbow+new Vector3(.43f*dir,.62f,0)*k,high+Vector3.right*dir*.47f,high,.20f*k,.066f,12);
                    continue;
                }
                var foot=radial*((1.31f+.2f*span+.13f*roll)*k);
                foot.y=.12f*k;
                Arc(root,root+radial*.58f,foot*.48f-Vector3.up*.14f,foot,.33f*k,.17f*k,8);
                var end=foot+radial*(.21f+.23f*stretch)*k;
                end.y+=(.09f+Max(0,roll)*.66f+.48f*flare)*k;
                Arc(foot,foot+radial*.39f*k,end+radial*.26f*k,end,.161f*k,.064f,6);
            }
            if(d.Stage>=5){
                var pole=OnHead(.01f,.39f,.08f);
                var end=pole+new Vector3((.39f+.27f*sail)*handed+sway,(.89f+.29f*crest)*k,.03f);
                Arc(pole,pole+Vector3.up*k*.77f,end+Vector3.up*.41f,end,.29f*k,.078f,10);
                Pearl(end,.115f*k);
            }
        }

        void Mantis(){
            float k=growth;
            var hip=new Vector3(sway,.67f*k,.18f);
            Arc(head,head+Vector3.up*-.49f,hip+Vector3.up*.45f,hip,.35f*k,.28f*k,9);
            for(int s=-1;s<=1;s+=2){
                var knee=new Vector3((1.03f+.35f*Tilt)*s,1.12f,.35f)*k;
                var ankle=new Vector3((1.34f-.30f*Tilt)*s,.04f,.04f)*k;
                Arc(hip,hip+Vector3.right*.37f*k*s,knee,knee,.23f*k,.13f*k,6);
                Arc(knee,knee+Vector3.right*.19f*s,ankle+Vector3.up*.35f,ankle,.15f*k,.071f,7);
                var wrist=new Vector3((1.29f+.17f*span+.19f*Tilt)*s,head.y/k-.34f+s*sway+.37f*season*s*side,-.22f)*k;
                Arc(head,wrist*.6f,wrist-Vector3.up*.27f,wrist,.24f*k,.15f*k,7);
                var claw=wrist+new Vector3(s*(-.39f+.16f*flare+.25f*Tilt),(1.39f-.29f*Tilt)*stretch,.14f)*k;
                Arc(wrist,wrist+new Vector3(.72f*s,.68f,.15f)*k,claw+Vector3.right*.56f*s*k,
                    claw,.265f*k,.052f,12,1.08f);
                if(d.Stage>=4)Arc(wrist,wrist+Vector3.up*.25f,wrist+new Vector3(-.6f*s,.37f,.03f)*k,
                    wrist+new Vector3(-s*(.24f+.18f*flare),.8f,0)*k,.144f*k,.06f,8);
            }
        }

        void Behemoth(){
            float k=growth;
            Blob(new Vector3(0,.87f*k,.43f),new Vector3(1.35f*span,.93f*reach,1.06f)*k,.32f);
            int n=d.Stage<4?1:d.Stage<7?2:2+d.Crest%2;
            for(int j=-n;j<=n;j++){
                float h=(1-Abs(j)*(.14f-.051f*Tilt-.036f*crest)+.15f*apex)*k;
                var p=new Vector3(j*.41f*k,1.45f*h,.47f);
                Blob(p,new Vector3(.32f*k,(.61f-.22f*Tilt)*h,.74f*k),.24f+.1f*Abs(j));
                if(d.Stage>=7){
                    float fork=(j%2==0?.18f:-.21f)*sail;
                    var tip=p+new Vector3((.21f+.12f*crest)*j,
                        (.76f+.54f*apex-.25f*Tilt+fork)*h,.28f+.18f*crest);
                    Arc(p,p+Vector3.up*.41f,p+new Vector3(.09f*j,.61f*h,.14f),tip,.224f*k,.065f,9);
                }
            }
            for(int s=-1;s<=1;s+=2){
                for(int j=-1;j<=1;j+=2){
                    var p=new Vector3(s*(1.02f-.19f*j),.29f,.24f+.57f*j)*k;
                    Blob(p,new Vector3(.45f,.47f,.53f)*k,.35f);
                }
                var baseHorn=OnHead(s*.56f,-.05f,.13f);
                var tip=baseHorn+new Vector3((.99f+.36f*Tilt)*s*span,(.99f-.34f*Tilt)*stretch+.44f*bend+.28f*sail,-.08f)*k;
                Arc(baseHorn,baseHorn+new Vector3(.85f*s,-.4f,0)*k,tip+new Vector3(.15f*s,-.56f,0)*k,
                    tip,.32f*k,.061f,11);
            }
        }
    }
}
