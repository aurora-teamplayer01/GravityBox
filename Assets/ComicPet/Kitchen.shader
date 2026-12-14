Shader "AlienPet/Comic/Kitchen"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Geometry" "RenderType"="Opaque" }
        Pass
        {
            Tags { "LightMode"="SRPDefaultUnlit" }
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            struct In
            {
                float3 p : POSITION;
                float3 n : NORMAL;
                half4 color : COLOR;
                float4 data : TEXCOORD0;
            };
            struct Vary
            {
                float4 clip : SV_POSITION;
                float3 pos : TEXCOORD0;
                half3 n : TEXCOORD1;
                half4 color : COLOR;
                float4 data : TEXCOORD2;
            };
            Vary Vert(In i)
            {
                Vary o;
                o.clip = TransformObjectToHClip(i.p);
                o.pos = i.p;
                o.n = i.n;
                o.color = i.color;
                o.data = i.data;
                return o;
            }

            float oval(float2 p, float2 r)
            {
                float2 d = p / r;
                return 1.0 - smoothstep(.82,1.08,dot(d,d));
            }

            half3 Sky(float2 p)
            {
                half3 c = lerp(half3(1,.94,.8),half3(.44,.78,1),saturate(.45+.7*p.y));
                float2 d = p - float2(.55,.12);
                float cloud = max(oval(d, float2(.2,.18)), oval(d+float2(.16,.075),float2(.155,.11)));
                cloud = max(cloud, oval(d-float2(.185,-.07),float2(.14,.12)));
                cloud = max(cloud, oval(d+float2(.005,.12),float2(.42,.072)));
                cloud = max(cloud, oval(p+float2(.34,.43),float2(.55,.16)));
                cloud = max(cloud, oval(p+float2(.42,.31),float2(.28,.27)));
                c = lerp(c, half3(1,.996,.98), cloud*.95);
                // Soft, out-of-focus foliage below the horizon.
                float tree = max(oval(p+float2(.2,.83),float2(.45,.64)),oval(p-float2(.2,-.89),float2(.36,.5)));
                c = lerp(c,half3(1,.916,.56),tree);
                float stripe = p.x-.52*p.y+.47;
                c += .105*(1-smoothstep(.062,.078,abs(stripe))) + .065*(1-smoothstep(.014,.025,abs(stripe+.12)));
                return c;
            }

            half3 Tiles(float3 p, float3 v)
            {
                float2 grid = float2(dot(p.xz,float2(.80,.60)),dot(p.xz,float2(-.60,.80))) / .97 + .25;
                float2 f = frac(grid);
                float2 w = clamp(fwidth(grid), .0002, .035);
                float2 lower = 1-smoothstep(.014-w,.014+w,f);
                float2 upper = 1-smoothstep(.014-w,.014+w,1-f);
                float2 groove = max(lower, upper);
                float2 bevel = 1-smoothstep(.009-w,.032+w,f);
                float variation=frac(dot(floor(grid),float2(.173,.931)))-.5;
                half3 c = half3(1,.84,.615) + variation * half3(.029,.051,.079);
                c *= 1-.103*smoothstep(.58,2.68,p.z);
                // Reflected highlight from the large port on the glazed worktop.
                float sx = p.x+.22*p.z;
                float glare = 1-smoothstep(.0,.9,abs(sx+1.37));
                glare = glare*(.57+.34*(1-smoothstep(.013,.13,abs(sx+1.37))))*(1-smoothstep(.7,2.3,abs(p.z+1.3)));
                glare += .18 * saturate(1 + v.x * 3.5);
                c += glare * half3(.03,.155,.27);
                c = lerp(c,half3(.78,.49,.29),.58*max(groove.x,groove.y));
                c = lerp(c,half3(1,.98,.86),.80*max(bevel.x,bevel.y));
                return c;
            }

            half4 Frag(Vary i) : SV_Target
            {
                float3 v = normalize(TransformWorldToObject(GetCameraPositionWS()) - i.pos);
                half3 n = normalize(i.n);
                half3 c;
                if (i.data.z > 1.5) c = Sky(i.data.xy);
                else if (i.data.z > .5) c = Tiles(i.pos,v);
                else
                {
                    // Colours in the model are the desired sRGB mid-tones. Compress the
                    // backdrop contrast to separate it from the sharply inked pet.
                    half3 key = half3(-.58,.73,-.36);
                    half k = dot(n,key);
                    half ao = i.color.a;
                    half3 shadow = half3(.78,.647,.56);
                    half3 base = i.color.rgb * lerp(shadow, half3(1.11,1.102,1.07), saturate(.41+.66*k));
                    base += half3(.055,.026,.004)*saturate(-n.y);
                    // Soft under-counter and shelf shadows in the static alcove.
                    float3 p = i.pos;
                    float counter = p.x > .1 ? .91 : 1.005;
                    half under = saturate((p.y-counter+.31)*3.23) * step(p.y,counter);
                    half rightShelf = saturate((p.x-.22)*3)*step(1.44,p.y)*step(p.y,2.62);
                    half shelfGap = frac((p.y-1.44)/.661);
                    ao -= .37*under + .57*rightShelf*smoothstep(.32,.87,shelfGap);
                    // Warm occlusion in the alcove between the worktop and shelves.
                    ao -= .38*saturate((p.z-2.08)*.86)*saturate(1-abs(p.y-1.955)*.56);
                    ao -= .29*smoothstep(2.59,3.05,p.z)*saturate(1-abs(p.x-.26));
                    // Cast shadows on cabinet faces from the pulls and the hanging plant.
                    float2 handleUV=float2(frac((p.x-.137)*.99)-.518,p.y-.665);
                    float2 fridgeUV=float2(p.x+1.856,p.y-1.869);
                    float2 topUV=float2(p.x-1.595,p.y-3.14);
                    float drop = saturate(1-length(handleUV*float2(3.4,9)));
                    drop+=saturate(1-length(fridgeUV*float2(5,2.8)));
                    drop+=saturate(1-length(topUV*float2(3,5.4)));
                    drop+=saturate(1-length((p.xy-float2(-1.237,2.387))*float2(2,2.4)));
                    ao -= .58*drop*(1-smoothstep(.13,.29,i.data.w));
                    ao = saturate(ao);
                    // A bounced diagonal sunlit patch on the upper rounded doors.
                    half sun = smoothstep(2.7,2.81,p.y)*smoothstep(.28,.8,p.x)
                        * (1-smoothstep(.16,.78,abs(p.x-.86*(p.y-2.7)-1.14)));
                    base += half3(.11,.093,.043)*sun;
                    half3 h = normalize(v+key);
                    half spec = pow(saturate(dot(n,h)),28) + .4 * pow(saturate(dot(n,h)),7);
                    half rim = pow(saturate(1-dot(v,n)),3);
                    c = base*lerp(half3(.49,.35,.26),half3(1,1,1),ao) + i.data.w*(spec + .37*rim);
                    c += half3(.109,.105,.06)*saturate(1-.215*distance(i.pos,float3(-1.16,2.45,2.5)));
                    c += half3(.06,.056,.04)*saturate(1-abs(i.pos.y-1.35));
                    c = lerp(c,half3(1,.865,.61),.125+.105*saturate(i.pos.z-2));
                }
                return half4(pow(max(c,0),2.2),1);
            }
            ENDHLSL
        }
    }
}
