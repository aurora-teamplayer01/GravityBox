Shader "AlienPet/PetLife/Signal"
{
    Properties
    {
        [HideInInspector] _Dst ("Blend", Float) = 0
        [HideInInspector] _Write ("Depth", Float) = 1
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Geometry+50" "RenderType"="Opaque" }
        Pass
        {
            Tags { "LightMode"="SRPDefaultUnlit" }
            Cull Off
            Blend One [_Dst]
            ZWrite [_Write]
            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial)
                float _Dst, _Write;
                half4 _Light;
            CBUFFER_END
            struct In { float3 p:POSITION; float3 n:NORMAL; float3 kind:TEXCOORD0; half4 color:COLOR; };
            struct Vary { float4 clip:SV_POSITION; half3 n:TEXCOORD0; half3 kind:TEXCOORD1; half3 rgb:COLOR; };
            Vary Vert(In i) {
                Vary o;
                o.clip=TransformObjectToHClip(i.p);
                o.n=TransformWorldToViewDir(TransformObjectToWorldNormal(i.n));
                o.kind=i.kind;
                o.rgb=i.color.rgb*i.color.rgb;
                return o;
            }
            half4 Frag(Vary i):SV_Target {
                half f=i.kind.x;
                if(_Dst>0.5h){
                    half v=saturate(1-dot(i.kind.yz,i.kind.yz));
                    return half4(i.rgb*f*v*v*v,1);
                }
                if(f>2.5h)return half4(i.rgb,1);
                if(f>1.5h)return half4(i.rgb*1.32h+.015h,1);
                half3 n=normalize(i.n);
                half front=saturate(n.z);
                half key=saturate(dot(n,half3(-.52,.65,.55))*.66h+.39h);
                half rim=1-front;
                half wrap=saturate(dot(n,half3(.83,.34,-.44)));
                half3 light=half3(.24,.29,.4)+key*half3(.91,.86,.75);
                half3 c=i.rgb*light;
                half shine=saturate(dot(n,half3(-.294,.368,.882)));
                half spec=pow(shine,lerp(26,104,f));
                half3 edge=lerp(half3(.29,.84,1),half3(1,.48,.15),_Light.x);
                c+=edge*wrap*wrap*(.1h+.65h*f);
                c+=half3(.94,.99,1)*spec*(.014h+.59h*f);
                c+=half3(.45,.85,1)*rim*rim*(.035h+.29h*f)*saturate(.7h+n.y);
                // Softboxes and a dark reflected horizon on polished alloy.
                half metal=smoothstep(.77h,1.h,f);
                half3 reflection=reflect(half3(0,0,-1),n);
                half band=abs(reflection.y-.23h);
                c+=metal*(.54h*smoothstep(.78h,.95h,abs(reflection.x))+.25h*smoothstep(.21h,.85h,reflection.y));
                c*=1-.36h*metal*(1-smoothstep(.02h,.21h,band));
                c+=_Light.y*half3(1,.56,.24)*saturate(.72h-n.y);
                return half4(c,1);
            }
            ENDHLSL
        }
    }
}
