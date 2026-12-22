Shader "AlienPet/PetLife/Taste"
{
    SubShader {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Geometry" }
        Pass {
            Tags { "LightMode"="SRPDefaultUnlit" }
            Cull Off
            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            struct V {float4 clip:SV_POSITION; half3 n:TEXCOORD0; half2 uv:TEXCOORD1;};
            V Vert(float3 p:POSITION,float3 n:NORMAL,float2 uv:TEXCOORD0){
                V v;
                v.clip=TransformObjectToHClip(p);
                v.n=TransformObjectToWorldNormal(n);
                v.uv=uv;
                return v;
            }
            half4 Frag(V i):SV_Target{
                half3 n=normalize(i.n);
                half l=.5h+.5h*dot(n,half3(-.44,.68,-.57));
                if(i.uv.x>1.5h){
                    half hood=smoothstep(2.45h,2.51h,i.uv.x);
                    half3 top=lerp(half3(.34,.061,.013),half3(.99,.52,.10),l);
                    half3 stalk=lerp(half3(.27,.14,.05),half3(.95,.81,.47),l);
                    half d=length((i.uv-half2(2.68h,.18h))*half2(11,2.3));
                    half m=length((i.uv-half2(2.62h,-.53h))*half2(13,2.5));
                    top=lerp(top,half3(1,.88,.56),1.-smoothstep(.56h,.74h,min(d,m)));
                    return half4(lerp(stalk,top,hood),1);
                }
                half3 c=lerp(half3(.139,.001,.021),half3(.99,.126,.156),l);
                c*=.72h+.28h*smoothstep(.015,.15,abs(i.uv.y));
                c+=half3(.93,.60,.48)*pow(saturate(dot(n,half3(-.27,.53,-.804))),27);
                return half4(c*smoothstep(.018,.31,i.uv.x),1);
            }
            ENDHLSL
        }
    }
}
