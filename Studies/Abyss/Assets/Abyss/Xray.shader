Shader "AlienPet/Abyss Xray"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" "Queue"="Transparent+90" }
        Pass
        {
            Cull Off
            ZWrite Off
            Blend One OneMinusSrcAlpha
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            struct Input {
                float4 position : POSITION;
                float3 axis : NORMAL;
                float2 corner : TEXCOORD0;
                half4 tint : COLOR;
            };
            struct Varyings {
                float4 position : SV_POSITION;
                float2 corner : TEXCOORD0;
                half4 tint : COLOR;
            };
            Varyings vert(Input v)
            {
                Varyings o;
                float3 p = TransformWorldToView(TransformObjectToWorld(v.position.xyz));
                if (v.tint.a < .25h) {
                    float2 d = mul((float3x3)UNITY_MATRIX_MV, v.axis).xy;
                    float width = v.tint.r > .5h ? .014 : .008;
                    p.xy += float2(-d.y, d.x) * rsqrt(max(1e-8, dot(d,d))) * width * v.corner.y;
                } else {
                    p.xy += v.corner * (v.tint.b > .95h ? .071 : .091);
                }
                o.position = mul(UNITY_MATRIX_P, float4(p, 1));
                o.corner = v.corner;
                o.tint = v.tint;
                return o;
            }
            half4 frag(Varyings v) : SV_Target
            {
                if (v.tint.a < .25h) {
                    half a = (.87h - .58h * abs(v.corner.y)) * (v.tint.r > .5h ? 1.0h : .48h);
                    return half4(v.tint.rgb * a, a);
                }
                half r = length(v.corner);
                half core = 1 - smoothstep(.42h, .50h, r);
                half edge = 1 - smoothstep(.50h, .61h, r);
                half halo = (1-r) * (1-r) * step(r, 1);
                if (v.tint.a > .75h) {
                    half a = saturate(edge - 1 + smoothstep(.29h, .37h, r));
                    return half4(a * v.tint.rgb, a);
                }
                half glint = 1 - smoothstep(.08h, .41h, length(v.corner - half2(-.11h, .15h)));
                return half4(v.tint.rgb * (.75h*core + .54h*halo) + glint * .8h, saturate(edge + halo * .64h));
            }
            ENDHLSL
        }
    }
}
