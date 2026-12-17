Shader "AlienPet/Abyss/Specimen"
{
    SubShader {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Background" "RenderType"="Opaque" }
        Pass {
            ZWrite Off Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            float _AbyssMask;
            struct V { float4 p:SV_POSITION; float2 uv:TEXCOORD0; };
            V vert(float3 p:POSITION) {
                V o; o.uv=p.xy+.5; o.p=TransformObjectToHClip(p);return o;
            }
            float glow(float x){return exp2(-x*x);}
            float rand(float2 p){float3 b=frac(p.xyx*.1031);b+=dot(b,b.yzx+33.33);return frac((b.x+b.y)*b.z);}
            float4 frag(V v):SV_Target{
                if(_AbyssMask>.5)return float4(0,0,0,1);
                float2 p=v.uv-float2(.5,.50);
                float3 dark=float3(.0028,.0091,.0168);
                float beam=glow(length(p*float2(2.73,1.83)));
                float arc=length(p*float2(1.,1.05));
                float3 c=dark+float3(.015,.088,.093)*beam;
                c+=float3(.008,.057,.071)*glow((p.x+p.y*.17)*6.)*smoothstep(-.22,.57,p.y);
                c+=float3(.016,.043,.046)*glow((arc-.38)*352.)*saturate(.65+p.y);
                float2 q=p*24.;
                float2 cell=floor(q);
                float rn=rand(cell);
                float star=length(frac(q)-.22-.55*float2(rn,rand(cell+5.)));
                c+=float3(.092,.26,.22)*glow(star*31.)*step(.83,rn)*(.6+.4*sin(_Time.y+rn*79.));
                // A few concentric ripples and a soft contact patch keep the pool grounded.
                float2 pool=(p+float2(0,.348))*float2(1,5.9);
                float d=length(pool);
                float ring=glow((d-.332)*208.)+.27*glow((d-.356)*293.);
                c+=float3(.031,.18,.163)*(ring*(.31+.58*cos(14.*pool.x))+.55*glow(d*3.1));
                c*=1.-.938*glow(length(pool*float2(4.24,6.48)));
                c=lerp(dark,c,smoothstep(.498,.395,max(abs(p.x),abs(p.y))));
                return float4(c,1);
            }
            ENDHLSL
        }
    }
}
