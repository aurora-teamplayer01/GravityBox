using UnityEngine;
using static UnityEngine.Mathf;

namespace AlienPet.Abyss
{
    internal sealed partial class SpeciesBody
    {
        void Spectre(){
            float k=growth;
            var core=head+new Vector3(0,-.48f,.16f);
            int n=d.Stage>5 && branch!=2?2:1;
            for(int j=-n;j<=n;j++){
                float wind=sway+.11f*Sin(time*2.3f+.82f*j);
                var end=new Vector3((.51f*j-(.53f+.48f*Tilt)*handed+wind)*k,
                    (.23f+.245f*Abs(j)+.13f*flare)*k,.31f+.21f*Cos(j));
                Arc(core+new Vector3(j*.15f,0,.04f),core+new Vector3(.39f*j,.1f,.1f)*k,
                    end+new Vector3(handed*(.62f+.35f*Tilt)+wind,.61f,0)*k,end,.313f*k,.091f,14);
            }
            for(int s=-1;s<=1;s+=2){
                var a=OnHead(.51f*s,.07f,.06f);
                var tip=a+new Vector3((.65f+.5f*Tilt)*s+.26f*side,(.94f-.43f*Tilt)*stretch,.37f)*k;
                Arc(a,a+new Vector3(.56f*s,0,.38f)*k,tip-Vector3.up*.32f,tip,.26f*k,.06f,8);
                if(d.Stage>=4){
                    var hand=head+new Vector3((1.04f+.46f*season)*s,-.72f+s*sway+.59f*Tilt,-.07f)*k;
                    if(d.Stage>=7)Arc(core,core+new Vector3(s*.41f,.21f,0),hand+new Vector3(-.36f*s,-.22f,.26f),
                        hand,.184f*k,.075f,9);
                    Blob(hand,new Vector3(.17f,.35f,.18f)*k,.46f);
                }
            }
        }

        void Stag(){
            float k=growth;
            Blob(new Vector3(0,.76f*k,.29f),new Vector3(.66f,.59f,.91f)*k);
            Arc(head,head+Vector3.back*.09f,new Vector3(0,.89f*k,.11f),new Vector3(0,.54f*k,.18f),.29f*k,.44f*k,6);
            for(int s=-1;s<=1;s+=2){
                for(int j=-1;j<=1;j+=2){
                    var a=new Vector3(.43f*s,.76f,.24f+j*.43f)*k;
                    var p=new Vector3((.56f+.14f*j)*s,.035f,.28f+.69f*j)*k;
                    Arc(a,a+new Vector3(.13f*s,-.26f,-.12f),p+Vector3.up*.35f,p,.207f*k,.092f,5);
                }
                var baseHorn=OnHead(s*.46f,.24f,0);
                var joint=baseHorn+new Vector3((.53f+.27f*Tilt)*s,.69f*reach,.13f)*k;
                var tip=baseHorn+new Vector3((.62f+.29f*bend+.45f*Tilt)*s+sway,(1.36f+.146f*apex-.22f*Tilt)*reach,.25f)*k;
                Arc(baseHorn,baseHorn+Vector3.up*.58f*k,joint-Vector3.up*.25f*k,joint,.17f*k,.139f*k,6);
                Arc(joint,joint+Vector3.up*.24f*k,tip+Vector3.right*.32f*s*k,tip,.135f*k,.055f,7);
                int n=d.Stage<4?1:d.Stage<7?2:3;
                for(int j=0;j<n;j++){
                    float sign=j==1?-1:1;
                    var origin=joint+new Vector3(.10f*s*j,-.13f+j*.18f,.01f)*k;
                    var end=origin+new Vector3(s*sign*(.63f-.13f*j+.11f*Tilt)*span,.75f*stretch-.087f*j,.07f)*k;
                    Arc(origin,origin+new Vector3(s*sign*.51f,0,0)*k,end-Vector3.up*.24f*k,end,.11f*k,.046f,6);
                }
            }
        }

        void Watcher(){
            float k=growth;
            Blob(new Vector3(0,.33f*k,.12f),new Vector3(.96f*span,.43f,.71f)*k);
            Blob(head+new Vector3(0,-.47f,.11f),new Vector3(.61f,.53f,.53f)*k);
            for(int s=-1;s<=1;s+=2){
                var a=OnHead(.39f*s,.24f,.17f);
                var b=head+new Vector3((1.21f+.19f*bend+.26f*Tilt)*s+sway,(1.09f-.41f*Tilt)*stretch+.22f*s*side,.04f)*k;
                Arc(a,a+new Vector3(1.13f*s,-.07f,0)*k,b-Vector3.up*.41f*k,b,.154f*k,.102f*k,12);
                Companion(b,.32f*k,s,true);
                if(d.Stage>=4){
                    var p=head+new Vector3((1.51f+.19f*apex)*span*s,-.18f+sway*s-.22f*Tilt,.08f)*k;
                    Arc(head,head+new Vector3(.78f*s,-.57f,.18f)*k,p-Vector3.up*.65f*k,p,.24f*k,.07f,10);
                    Pearl(p,.138f*k);
                }
            }
            if(d.Stage>=7 && branch!=0){
                var mid=OnHead(sway,(1.44f+.45f*Tilt)*k,.2f);
                Arc(head,head+Vector3.up*.48f,mid-Vector3.up*.33f,mid,.19f*k,.092f,10);
                Pearl(mid,.227f*k);
            }
        }

        void Manta(){
            float k=growth;
            // Late fin lobes respond to handling. A broad glider can grow
            // hooked sweepers, a high-backed kite or a true double wing.
            for(int s=-1;s<=1;s+=2){
                // Several nested ribs produce a continuous swept membrane.
                var tip=head+new Vector3(s*(1.7f+.19f*span-.12f*Tilt+.14f*sail),.94f+1.47f*sway+.43f*flare+.68f*Tilt+.47f*crest+.26f*sail*s,.61f)*k;
                for(int j=0;j<5;j++){
                    float v=j*.25f;
                    var root=head+new Vector3(.24f*s,.21f-.54f*v,.21f+.66f*v)*k;
                    var end=Vector3.Lerp(tip,root,v*(.38f+.15f*Tilt));
                    end+=new Vector3(-s*.24f*v*sail,-(.78f+.26f*Tilt-.33f*sail)*v,.29f*v)*k;
                    end.y=Max(end.y,.31f);
                    Arc(root,root+new Vector3(s*.82f,.33f-.74f*v,0)*k,
                        end+new Vector3(-s*.57f,-.05f-.38f*v,-.1f)*k,end,
                        (.26f-.04f*v)*k,(.08f+.12f*v)*k,10,1-.32f*v);
                }
                if(d.Stage>=7){
                    if(d.Tail<=1){
                        var shoulder=OnHead(.45f*s,.1f,.36f);
                        var hook=shoulder+new Vector3(s*(.51f+.21f*sail),1.48f*apex,.39f);
                        Arc(shoulder,shoulder+new Vector3(s*.12f,.82f,0),hook+Vector3.up*.14f,
                            hook,.208f*k,.074f,8);
                    }else if(d.Tail>=3){
                        var shoulder=OnHead(.29f*s,-.29f,.31f);
                        var hook=shoulder+new Vector3(s*(1.13f+.19f*sail),-.49f*apex,.41f);
                        Arc(shoulder,shoulder+new Vector3(s*.16f,-.69f,0),hook-Vector3.up*.39f,
                            hook,.215f*k,.067f,8);
                    }
                    var pennant=tip+new Vector3(-.41f*s,-.24f,.35f)*k;
                    var end=pennant+new Vector3(-.53f*s,-(.47f+.49f*apex),.76f);
                    end.y=Max(.16f,end.y);
                    Arc(pennant,pennant-Vector3.up*.72f,end+Vector3.right*s*.53f,end,.134f*k,.058f,10);
                }
                var fin=OnHead(.36f*s,-.31f,.19f);
                var pst=fin+new Vector3(.51f*s,.04f,-.95f)*k;
                Arc(fin,fin-Vector3.up*.6f*k,pst-Vector3.up*.5f*k,pst,.17f*k,.053f,9);
            }
            if(d.Stage>=4)Arc(head,head+new Vector3(0,-.18f,1),new Vector3(.86f*handed,1.24f,1.43f),
                new Vector3(.13f*handed+sway,.39f,1.86f),.32f*k,.07f,12);
        }

        void Hydra(){
            float k=growth;
            var baseNeck=new Vector3(0,.37f*k,.17f);
            Blob(baseNeck,new Vector3(.97f,.48f,.74f)*k,.41f);
            Arc(baseNeck,baseNeck+Vector3.up*.34f,head+new Vector3(.31f*side,-.57f,.22f),head,.46f*k,.33f*k,10);
            for(int s=-1;s<=1;s+=2){
                float rise=branch==0?.92f*season:branch==2?-.4f*season:.54f*s*handed*season;
                var p=new Vector3(s*(1.18f+.19f*span+.11f*Tilt)*k+sway,head.y-.56f*k+rise+.11f*crest+.12f*Sin(time*2.6f+2*s)+.24f*flare,-.24f);
                Arc(baseNeck,baseNeck+new Vector3(1.33f*s,-.25f,.07f)*k,p+new Vector3(.43f*s,-.92f,.49f)*k,
                    p,.31f*k,.215f*k,14);
                if(d.Stage>=3)Companion(p,(.39f+.14f*stage)*k,s);
                else Pearl(p,.223f,.63f);
                if(d.Stage>=5){
                    var ear=p+new Vector3(s*.53f,(.49f+.21f*apex)*stretch,.29f)*k;
                    Arc(p,p+Vector3.up*.47f*k,ear-Vector3.up*.29f,ear,.22f*k,.055f,7);
                }
            }
        }

        void Swarm(){
            float k=growth;
            int n=d.Stage<4?3:d.Stage<7?5:6+branch;
            for(int j=0;j<n;j++){
                float a=j*2*PI/n+time*(.72f+.12f*bend);
                float spread=1.35f+.12f*span+.125f*flare+.22f*Tilt;
                float r=(.27f+.10f*Cos(j*1.67f+time*1.22f))*k;
                var offset=new Vector3(spread*Cos(a),(1.19f-.12f*Tilt)*Sin(a)+.32f*Tilt*Cos(a),.45f*Cos(2*a))*k;
                // Keep satellites on their original path as the host settles.
                var p=head+offset+Vector3.up*FloorDrop;
                if(j<2)Companion(p,r,j==0?-1:1,true);
                // The orbiters are miniature bodies, not luminous beads.
                // Keep their cores in the birth coat. Only their tails light up.
                else Pearl(p,r,d.PlayCoat || j%2==0?.71f:2);
                if(d.Stage>=4){
                    var trail=new Vector3(-Sin(a),Cos(a),.18f)*k;
                    Arc(p,p-trail*.26f,p-trail*.39f-offset*.11f,p-trail*.67f-offset*.19f,.58f*r,.052f,5);
                }
            }
        }

        void Signature(){
            // Changes local anatomy. A second discipline never resets the
            // primary one. No points or temporary buffs are consulted here.
            float k=growth;
            for(int s=-1;s<=1;s+=2){
                var a=OnHead(.41f*s,.29f,.18f);
                switch(d.Hybrid){
                    case 0 when species!=1:
                        var jaw=OnHead(.66f*s,-.24f,.12f);
                        Blob(jaw,new Vector3(.25f,.31f,.37f)*k,.46f);
                        Arc(jaw,jaw+Vector3.back*.26f,OnHead(s*.84f,-.35f,-.45f),
                            OnHead(s*.77f,.04f,-.56f),.142f*k,.055f,6);
                        break;
                    case 1 when species!=0:
                        var plume=a+new Vector3(.57f*s,.49f*stretch,.72f)*k;
                        Arc(a,a+Vector3.up*.35f*k,plume-Vector3.forward*.34f,plume,.16f*k,.052f,7);
                        break;
                    case 2:
                        var fan=OnHead(.72f*s,.08f,.16f);
                        for(int j=0;j<3;j++){
                            var end=fan+new Vector3(.44f*s,(.55f-.38f*j)*stretch,.22f+.14f*j)*k;
                            Arc(fan,fan+Vector3.right*s*.21f,end-Vector3.forward*.17f,end,.108f*k,.05f,5);
                        }
                        break;
                    case 3:
                        for(int j=0;j<3;j++){
                            var plate=OnHead(s*(.48f-.09f*j),.36f+j*.076f,.17f*j);
                            Blob(plate,new Vector3(.21f,.25f+.08f*j,.31f)*k,.35f+.14f*j);
                        }
                        break;
                }
            }
            float angle=time*1.73f;
            switch(d.Mutation){
                case 1:
                    var buddy=OnHead(.76f*handed,.62f,.04f);
                    if(left.w==0)Companion(buddy,.33f*k,-1);
                    else {
                        // The two available face frames are already in use.
                        // Pair the pearls, keeping the existing faces intact.
                        for(int s=-1;s<=1;s+=2)Pearl(OnHead(.49f*s,.65f,.06f),.19f*k);
                    }
                    break;
                case 2:
                    var h=OnHead(0,.59f,-.33f);
                    Pearl(h,.165f*k);
                    break;
                case 3:
                    for(int j=0;j<3;j++){
                        float b=angle+2*PI*j/3;
                        Pearl(head+new Vector3(1.14f*Cos(b),.81f+.27f*Sin(b),.91f*Sin(b)),.104f*k);
                    }
                    break;
                case 4:
                    for(int s=-1;s<=1;s+=2){
                        var baseFin=OnHead(s*.49f,-.22f,0);
                        var tip=baseFin+new Vector3(s*.66f,-.62f*stretch,-.34f)*k;
                        Arc(baseFin,baseFin-Vector3.up*.43f,tip-Vector3.right*.22f*s,tip,.17f*k,.049f,7);
                    }
                    break;
                case 5:
                    for(int s=-1;s<=1;s+=2){
                        var a=OnHead(s*.48f,.27f,.18f);
                        var ear=a+new Vector3(.31f*s,.66f+.17f*flare,-.08f)*k;
                        Arc(a,a+Vector3.up*.24f,ear-Vector3.right*.12f*s,ear,.157f*k,.05f,6);
                        Pearl(ear,.113f*k);
                    }
                    break;
                case 6:
                    for(int j=0;j<20;j++){
                        float b=2*PI*j/20;
                        Pearl(head+new Vector3(1.06f*Cos(b),.26f+1.04f*Sin(b),.47f),.116f);
                    }
                    break;
            }
        }
    }
}
