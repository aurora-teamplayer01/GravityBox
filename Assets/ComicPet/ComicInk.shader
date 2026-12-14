Shader "AlienPet/Comic Ink" {
 Properties {
  _Tint("Pigment",Color)=(1,1,1,1)
  _Spec("Varnish",Float)=0
  _Stroke("Rim",Float)=1
  _Print("Print",Float)=0
  _Web("Wing",Float)=0
  _Plume("Tentacle",Float)=0
 }
 SubShader {
   Tags {"RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry"}
   Pass {
     Cull Off
     HLSLPROGRAM
     #pragma vertex vert
     #pragma fragment frag
     #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
     CBUFFER_START(UnityPerMaterial)
     float4 _Tint;
     float _Spec, _Stroke, _Print, _Web, _Plume;
     CBUFFER_END
     struct Vary { float4 p:SV_POSITION; float3 n:TEXCOORD0; float3 w:TEXCOORD1; float3 l:TEXCOORD2; };
     Vary vert(float4 p:POSITION, float3 normal:NORMAL) {
        Vary o;
        o.w=TransformObjectToWorld(p.xyz);
        o.p=TransformWorldToHClip(o.w);
        o.n=TransformObjectToWorldNormal(normal); o.l=p.xyz;
        return o;
     }
     float3 frag(Vary i):SV_Target {
        float3 n=normalize(i.n), v=normalize(_WorldSpaceCameraPos-i.w);
        n=dot(n,v)<0?-n:n;
        float face=abs(dot(n,v));
        float3 key=normalize(float3(-.5,.84,-.61));
        float l=dot(n,key);
        float top=smoothstep(-.05,.07,l);
        float light=.42+.25*saturate(l*.5+.5)+.27*top+.17*smoothstep(.62,.70,l);
        float3 c=_Tint.rgb*lerp(1,light,.8);
        c*=lerp(float3(.85,.88,1),float3(1,.99,.92),saturate(l*.7+.5));
        float3 r=reflect(-v,n);
        float rim=smoothstep(.85,.9,dot(r,normalize(float3(-.5,.35,.83))));
        float edge=smoothstep(.85,.90,dot(r,normalize(float3(.82,.3,.7))));
        float hi=dot(r,normalize(float3(-.57,.78,-.28)));
        float second=dot(r,normalize(float3(.6,.6,-.38)));

        float3 reflection=float3(.064,.121,.163)*smoothstep(.09,.58,r.y)*(.22+.53*smoothstep(.45,.55,r.y));
        reflection+=float3(.08,.17,.22)*rim+float3(.23,.11,.05)*edge;
        reflection+=float3(.02,.038,.043)*smoothstep(.88,.95,-r.y);
        reflection+=float3(.92,1,.94)*smoothstep(.938,.95,hi)+float3(.4,.66,.8)*smoothstep(.991,.995,second);
        float3 reflected=n;
        reflected.y+=.07;
        reflection+=float3(.68,.86,.9)*smoothstep(.998,.999,dot(normalize(reflected),normalize(v+float3(-.25,.23,0))));
        c+=reflection*_Spec;
        if(_Web>.5){
          float edgeDist=abs(i.l.x)-.27+.086*sin(i.l.y*13);
          c=lerp(float3(.007,.012,.045),c,smoothstep(-.17,.27,edgeDist));
          c+=float3(.08,.18,.3)*smoothstep(.93,.99,sin(edgeDist*15.));
        }
        if(_Plume>.5){
          float streak=dot(n,normalize(float3(.48,.2,-.84)));
          float gloss=smoothstep(.77,.95,face);
          c=lerp(float3(.006,.008,.031),c,gloss*.88)+.24*reflection;
          float shine=smoothstep(.967,.998,streak)*smoothstep(.24,.62,sin(i.l.y*12.+i.l.x*6.));
          c+=float3(.80,.66,.95)*shine;
        }
        // A dot screen on the shaded planes. Fade before the pattern undersamples.
        float2 xy=i.p.xy / max(4.,_ScreenParams.y/182.);
        float2 tile=frac(float2(xy.x+xy.y,xy.y-xy.x)*.7071)-.5;
        float radius=.26*saturate(.53-l);
        float dotMask=1.-smoothstep(max(0.,radius-.085),radius+.095,length(tile));
        c=lerp(c,c*.15,dotMask*_Print*saturate(radius*16.));
        c=lerp(c,float3(.002,.003,.009),_Stroke*(1-smoothstep(.24,.31,face)));
        return c;
     }
     ENDHLSL
   }
 }
}
