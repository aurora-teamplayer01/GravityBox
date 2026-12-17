Shader "AlienPet/Abyss/Apple"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" }
        Pass
        {
            Tags { "LightMode"="SRPDefaultUnlit" }
            Cull Off
            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Input { float3 pos:POSITION; float3 normal:NORMAL; float3 info:TEXCOORD0; };
            struct Vary
            {
                float4 clip:SV_POSITION;
                float3 pointOS:TEXCOORD0;
                float3 normal:TEXCOORD1;
                float3 info:TEXCOORD2;
            };
            Vary Vert(Input i)
            {
                Vary o;
                o.clip = TransformObjectToHClip(i.pos);
                o.pointOS = i.pos;
                o.normal = TransformObjectToWorldNormal(i.normal);
                o.info = i.info;
                return o;
            }

            float2 hash22(float2 xy)
            {
                float3 p = frac(xy.xyx*float3(.1031,.103,.0973));
                p += dot(p,p.yzx+33.33);
                return frac((p.xx+p.yz)*p.zy);
            }
            float glint(float3 n, float3 h, float gloss)
            {
                return pow(saturate(dot(n,normalize(h))),gloss);
            }
            half4 Frag(Vary i) : SV_Target
            {
                float3 p = i.pointOS;
                float3 n = normalize(i.normal);
                float3 v = GetWorldSpaceNormalizeViewDir(TransformObjectToWorld(p));
                if (dot(n,v)<0) n = -n;
                float key = saturate(dot(n, normalize(float3(-.56,.86,-.2))));
                float edge = pow(1-saturate(dot(n,v)),2.2);
                float3 c;
                if (i.info.z > 1.5)
                {
                    // Pale midrib, paired curling secondary veins, thin backlit margins.
                    float u = i.info.x, w = abs(i.info.y);
                    float q = (u-.078*w-.07*w*w)*6;
                    float vein = 1-smoothstep(.01,.068+fwidth(q),abs(frac(q+.5)-.5));
                    float rib = 1-smoothstep(0.,.1+fwidth(w),w);
                    c = lerp(float3(.031,.070,.007),float3(.21,.30,.043),key);
                    c += float3(.24,.205,.058)*saturate(.35*vein+rib+smoothstep(.875,1,w));
                    c += glint(n,float3(-.15,.82,-.56),20)*float3(.19,.34,.29);
                }
                else if (i.info.z > .5)
                {
                    c = lerp(float3(.044,.012,.004),float3(.28,.11,.027),key);
                    c += smoothstep(.966,.999,i.info.x)*float3(.19,.12,.053);
                }
                else
                {
                    // Lenticels follow local coordinates as the apple tilts.
                    float2 st = (p.xy + p.z*float2(.19,-.31))*18;
                    float2 cell = hash22(floor(st));
                    float2 d = frac(st)-(.19+.62*cell);
                    float pixel = max(fwidth(st.x),fwidth(st.y));
                    float aa = min(.33,pixel*.4);
                    float spot = (1-smoothstep(.013,.099+aa,length(d))) * cell.y / (1.+3.*aa);
                    float gloss = lerp(cell.y,.5,smoothstep(.11,.75,pixel));
                    float cap = smoothstep(.08,.99,p.y);
                    float blush = (.12+.88*key)*(.45+.55*cap);
                    float stripe = sin(p.x*37+p.z*11+sin(47*p.x+5*p.y));
                    c = float3(.047,.0028,.0038)+blush*float3(.84,.026,.014);
                    c *= .948+.044*gloss+.028*stripe;
                    c += spot*float3(.337,.121,.047)*(.11+blush);
                    // Warm amber from the jaw, cool porthole on the opposite flank.
                    float jaw = saturate(-n.x-.04);
                    c += float3(.66,.154,.013)*jaw*jaw*(.09+edge);
                    c += float3(.038,.12,.17)*saturate(n.x+.29)*(.07+edge);
                    float keyGloss = glint(n,float3(-.43,.75,-.6),156);
                    float panel = glint(n,float3(.27,.93,-.29),47);
                    c += (.78+.22*gloss)*(
                        float3(.94,.83,.79)*keyGloss +
                        float3(.114,.053,.046)*glint(n,float3(-.32,.81,-.58),23) +
                        float3(.35,.62,.87)*panel);
                    c *= .26+.74*smoothstep(.02,.34,length(p.xz));
                }
                c += edge * float3(.15,.32,.43)*saturate(n.y+.22);
                #if defined(UNITY_COLORSPACE_GAMMA)
                    c = LinearToSRGB(c);
                #endif
                return half4(c,1);
            }
            ENDHLSL
        }
    }
}
