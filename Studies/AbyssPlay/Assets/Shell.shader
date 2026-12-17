Shader "AlienPet/Abyss/Shell"
{
    Properties
    {
        _Kind("Surface", Float)=0
        _Gaze("Eye movement", Vector)=(0,0,0,0)
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" }
        Pass
        {
            Name "Ink and ember"
            Tags {"LightMode"="SRPDefaultUnlit"}
            Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial)
                float _Kind;
                float4 _Gaze;
            CBUFFER_END
            struct V
            {
                float4 position : SV_POSITION;
                float3 n:TEXCOORD0;
                float3 p:TEXCOORD1;
                float3 w:TEXCOORD2;
                float2 uv:TEXCOORD3;
            };
            V vert(float3 p:POSITION,float3 normal:NORMAL,float2 uv:TEXCOORD0){
                V v;
                v.p=p;
                v.w=TransformObjectToWorld(p);
                v.n=TransformObjectToWorldNormal(normal);
                v.position=TransformWorldToHClip(v.w);
                v.uv=uv;
                return v;
            }
            float hash(float2 uv){
                float3 seed=frac(uv.xyx*float3(123.34,234.12,386.62));
                seed+=dot(seed,seed.yzx+34.567);
                return frac((seed.x+seed.y)*seed.z);
            }
            float noise(float2 uv){
                float2 i=floor(uv),f=frac(uv);
                f=f*f*(3-2*f);
                return lerp(lerp(hash(i),hash(i+float2(1,0)),f.x),lerp(hash(i+float2(0,1)),hash(i+1),f.x),f.y);
            }
            float bell(float d){return exp(-d*d);}
            float3 glossy(float3 p,float3 n,float3 v,float2 uv,float grain){
                float3 ref=reflect(-v,n);
                float edge=1-saturate(dot(v,n));
                float upper=saturate(n.y*.75+.38);
                float cool=saturate(dot(n,normalize(float3(-.75,.85,.2))));
                float3 ocean=float3(.035,.56,.72);
                float3 lamp=float3(1,.31,.046);
                float3 color=float3(.003,.003,.007)+float3(.007,.008,.021)*upper;
                // Reflected viewport and a narrow brass strip above the basin.
                float speck=grain*.04;
                float window=bell((ref.y-.64+ref.x*.32+speck)*11)*smoothstep(.04,.66,ref.z);
                float stripLight=bell((ref.x+.59+ref.y*.29+speck)*21)*saturate(ref.y*2+.38);
                float hot=bell((ref.y+.48+speck)*24)*smoothstep(-.42,.94,ref.x);
                float3 film=.5+.5*cos(float3(0.,2.1,4.2)+26*edge+grain*1.7+p.y*4);
                color+=ocean*(pow(cool,5)*.066+.69*window*window+.16*stripLight);
                color+=lamp*(hot*.65+.04*pow(saturate(-n.y),6));
                color+=pow(edge,3)*lerp(float3(.23,.065,.025),ocean,saturate(n.y*1.2+.4))*(.25+.48*cool);
                float filmPhase=noise(uv*float2(13,7))*.6+dot(ref,float3(.35,.62,.26));
                float3 rainbow=.5+.5*cos(float3(1.,3.15,5.25)+17*filmPhase);
                float surface=bell((p.y-.096)*11.2);
                color+=pow(edge,2)*film*float3(.021,.017,.046);
                color+=rainbow*(.006+.088*surface)*bell((filmPhase-.63)*4.5);
                color+=pow(saturate(dot(ref,normalize(float3(.6,.48,-.34)))),48)*float3(.067,.09,.18);
                color+=pow(saturate(dot(ref,normalize(float3(-.154,.855,-.4)))),120)*float3(.103,.24,.31);
                color+=pow(saturate(dot(ref,normalize(float3(-.87,.26,.33)))),148)*float3(.55,.23,.135);
                color*=.77+.32*grain;
                return color;
            }
            float3 eye(float3 skin,float3 p,float grain){
                float2 q=float2((abs(p.x)-.383)/.212,(p.y-.099-.44*(abs(p.x)-.36))/.108);
                float dx=q.x;
                q.y+=.113-.22*dx*dx;
                float a=abs(q.y)/max(.014,1.-_Gaze.y*.994);
                float d=dx*dx+a*(.97+.16*abs(dx));
                float2 iris=float2((dx+.094-_Gaze.x*sign(p.x)*.295)*1.67,q.y+.1);
                float r=length(iris);
                float rim=saturate(1.1-d);
                float3 gold=float3(1,.247,.006);
                float rays=sin(atan2(iris.y,iris.x)*67+grain*.8);
                float3 amber=gold*(.055+.87*bell(r*1.24)+.032*rays+.049*grain);
                amber+=float3(.47,.29,.021)*bell((r-.25)*3.6);
                float cat=abs(iris.x)*6.55+iris.y*iris.y*1.51;
                float glint=length(iris-float2(-.17,.30));
                amber*=.03+.97*smoothstep(.78,1.11,cat);
                amber*=.094+.85*saturate(.8-iris.y*.86);
                amber+=float3(1,.89,.58)*bell(glint*13)*2.1+float3(.08,.047,.026)*bell((.46-iris.y+.23*iris.x)*12);
                float3 ring=skin*.09+float3(.001,.0003,.0002)+float3(.05,.024,.007)*bell((d-1.48)*13);
                float3 c=lerp(skin,ring,1-smoothstep(1.1,1.6,d));
                c=lerp(c,amber*(.034+smoothstep(.0,.29,rim)),1-smoothstep(.93,1.,d));
                c+=gold*.045*bell(length(q)*.64)*(1-_Gaze.y);
                float2 cheek=float2(abs(p.x)-.668,p.y-.049);
                float distance=min(length(cheek-float2(.048,0)),min(length(cheek-float2(-.014,.037)),length(cheek+float2(.008,.048))));
                c+=float3(1,.37,.036)*(1+.22*sin(_Gaze.w*3.14)+.82*_Gaze.z)*
                    (2.9*bell(distance*80)+.24*bell(distance*33)+.027*bell(distance*9));
                return c;
            }
            float4 frag(V i):SV_Target{
                float3 v=normalize(GetWorldSpaceViewDir(i.w));
                float3 n=normalize(i.n);
                n=dot(n,v)<0?-n:n;
                float2 uv=i.uv;
                float grain=noise(uv*float2(310,141))*.55+noise(uv*float2(125,66))*.45;
                float3 c=glossy(i.w,n,v,uv,grain);
                float3 flame=float3(1,.258,.035);
                float flow=noise(float2(uv.x*24,uv.y*7))*.47+.2*grain;
                float veins=bell(sin(uv.x*48+uv.y*9+flow*5)*9);
                float3 silk=float3(.082,.05,.063);
                float striae=noise(uv*float2(133,103)+flow*3.6);
                float glint=bell((striae-.55)*5.);
                if(_Kind<.5){
                    float pool=bell((i.w.y-.086)*11);
                    float oil=noise(uv*float2(26.,8.)+9*flow*.32+uv.y*8);
                    c*=.75+.16*saturate(i.p.y*3);
                    c+=pool*(.019+.072*pow(saturate(oil),3))*(.5+.5*sin(float3(.1,2.15,4.32)+17.9*oil));
                    c+=pool*flame*bell((i.w.x-.63)*4.)*bell((oil-.51)*12.)*.31;
                    float brush=noise(uv*float2(54.,17.)+.95*flow);
                    c+=.073*flame*veins*bell((uv.x-.44)*8)*bell((uv.y-.33)*5);
                    c+=silk*glint*brush*.11;
                }
                else if(_Kind<1.5){
                    c+=float3(.021,.016,.041)*veins*(.08+saturate(i.p.y));
                    c+=float3(.032,.04,.084)*glint*pow(saturate(i.p.y+.31),3)*.24;
                    if(i.p.z<-.08){
                        c*=1-.65*smoothstep(.0,.34,-i.p.y);
                        c+=flame*.19*bell(i.p.x*13)*bell(i.p.y*8);
                        c=eye(c,i.p,grain);
                    }
                }else if(_Kind<2.5){
                    float seam=exp(-uv.x*33);
                    float thin=bell((uv.x-.005)*235);
                    float root=pow(saturate(uv.y),3.4);
                    float2 p=float2(uv.x*(1.-.45*uv.y),uv.y);
                    float m=noise(p*float2(6.,4.))*.6+noise(p*float2(23,14))*.085;
                    float branch=abs(noise(float2(p.x*7+m,p.y*3-m))-.52);
                    float vein=bell(branch*30)+.54*bell((noise(p*float2(17.,12.)+m)-.54)*26);
                    float channel=p.x-.095+uv.y*.31+.23*m;
                    float cord=bell((channel-.373)*50)+.7*bell((channel-.582)*44)+.39*bell((channel-.706)*54);
                    float halo=bell((channel-.373)*14)+.44*bell((channel-.582)*15);
                    float heat=(.039+1.15*uv.y*uv.y)*exp(-uv.x*2.94);
                    float3 coal=lerp(float3(.047,.013,.019),float3(.014,.009,.024),uv.x);
                    c=c*.37+coal*(.13+.64*grain)*smoothstep(.0,.3,uv.y);
                    c+=flame*(.20*heat+.07*root+.75*seam+.4*thin+(.52*vein+.66*cord+.22*halo)*heat)*(.25+uv.y);
                    c+=float3(.094,.014,.005)*grain*heat;
                }else if(_Kind<3.5){
                    c=flame*(.006+.023*grain+.51*pow(saturate(uv.y),3)+.35*pow(2*abs(.5-uv.x),3));
                }else{
                    c=float3(1,.731,.454)*(.48+.65*abs(dot(n,v)))*(.31+.82*uv.y);
                }
                return float4(max(c,0),1);
            }
            ENDHLSL
        }
    }
}
