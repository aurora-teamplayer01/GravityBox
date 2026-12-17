Shader "AlienPet/Abyss/Nodes"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Overlay" }
        Pass
        {
            Cull Off ZWrite Off ZTest Always Blend SrcAlpha OneMinusSrcAlpha
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            struct Output{float4 p:SV_POSITION;float2 uv:TEXCOORD0;float4 color:COLOR;};
            Output vert(float3 p:POSITION,float2 uv:TEXCOORD0,float4 color:COLOR){
                Output o;o.p=TransformObjectToHClip(p);o.uv=uv;o.color=color;return o;
            }
            half4 frag(Output i):SV_Target{
                float d=length(i.uv);
                float fill=1.-smoothstep(.47,.7,d);
                return half4(lerp(float3(.01,.042,.05),i.color.rgb,fill),i.color.a*(1.-smoothstep(.80,1.,d)));
            }
            ENDHLSL
        }
    }
}
