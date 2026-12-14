// All colours in the model are specified in display space.
// One opaque batch for the gym and a second one for the sliding training block.
Shader "AlienPet/Comic/PushGym"
{
    Properties { _BlockX("Block position",Float) = 0 }
    SubShader
    {
        Tags {"RenderPipeline"="UniversalPipeline" "Queue"="Geometry" "RenderType"="Opaque"}
        Pass
        {
            Tags { "LightMode"="SRPDefaultUnlit" }
            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial)
                float _BlockX;
            CBUFFER_END

            struct Vertex {float4 p:POSITION; float3 n:NORMAL; half4 c:COLOR; float2 data:TEXCOORD0;};
            struct Varyings
            {
                float4 clip:SV_POSITION;
                float3 pos:TEXCOORD0;
                float3 n:TEXCOORD1;
                half4 c:COLOR;
                float2 data:TEXCOORD2;
            };
            Varyings Vert(Vertex i)
            {
                Varyings o;
                o.clip=TransformObjectToHClip(i.p.xyz);
                o.pos=i.p.xyz;
                o.n=i.n;
                o.c=i.c;
                o.data=i.data;
                return o;
            }
            float softBox(float2 p, float2 size, float radius)
            {
                float2 q=abs(p)-size+radius;
                return length(max(q,0))+min(max(q.x,q.y),0)-radius;
            }
            float chevron(float2 p)
            {
                p.y=abs(p.y);
                p.x-=.104;
                float2 q=float2(p.x+p.y*.88,p.y-p.x*.88)/1.332;
                return softBox(q-float2(0,.138),float2(.064,.196),.038);
            }
            float dotTone(float2 p,float density)
            {
                float2 cell=frac(float2(p.x+p.y,p.x-p.y)*42)-.5;
                float radius=.36*density;
                float aa=min(.18,length(fwidth(p))*20);
                return (1-smoothstep(radius-aa,radius+aa,length(cell)))*saturate(2*density);
            }
            float3 coral(float3 p,float3 n,float3 v,float light,float spec)
            {
                float top=saturate(p.y*.88+.5);
                float3 c=lerp(float3(.67,.21,.18),float3(1,.47,.392),top);
                c*=.78+.25*light;
                c+=float3(.06,.1,.092)*smoothstep(.05,.55,n.y);
                c+=float3(.28,.36,.29)*smoothstep(.13,.5,n.y)*smoothstep(.78,.99,dot(v,n));
                // A small hot spot on the right shoulder, a softer highlight across the bevel.
                c+=spec*float3(.24,.43,.4)*(.26+.8*smoothstep(.21,.44,p.x));
                c+=float3(.19,.17,.12)*pow(saturate(n.x),2);
                c+=.23*pow(saturate(1-dot(n,v)),3);
                float density=1-smoothstep(.34,.56,-p.y);
                c*=1-.52*dotTone(p.xy,.94*(1-density)+.5*saturate(-n.x));
                if(n.z<-.86)
                {
                    // Two inlaid chevrons with a dark lower rebate and a bright upper bevel.
                    float2 uv=p.xy;
                    float d=min(chevron(uv+float2(.145,0)),chevron(uv-float2(.145,0)));
                    float aa=clamp(fwidth(d)*.7,.001,.008);
                    float shade=saturate(ddy(d)*(-.5)/aa+.5);
                    float edge=1-smoothstep(.009-aa,.009+aa,d);
                    float inside=1-smoothstep(-.005-aa,-.005+aa,d);
                    c=lerp(c,float3(.5,.115,.1),edge);
                    c=lerp(c,lerp(float3(.96,.46,.367),float3(1,.65,.55),top),inside);
                    c+=.45*inside*shade*smoothstep(-.033,-.005,d);
                    float groove=softBox(p.xy,float2(.472,.47),.146);
                    c-=float3(.14,.09,.08)*(1-smoothstep(.002,.009,abs(groove)));
                    c+=.24*(1-smoothstep(.002,.01,abs(groove-.011)))*saturate(p.y*4);
                }
                return c;
            }
            half4 Frag(Varyings i):SV_Target
            {
                float3 p=i.pos,n=normalize(i.n);
                float3 v=normalize(TransformWorldToObject(GetCameraPositionWS())-p);
                float3 key=normalize(float3(.66,1,-.56));
                float light=saturate(.38+.78*dot(n,key));
                float spec=pow(saturate(dot(n,normalize(v+key))),27);
                float kind=i.data.x;
                float3 c=i.c.rgb;
                float beam=p.y-.6*p.x+.15*p.z;
                float sun=(1-smoothstep(.2,.51,abs(beam-1.32)))+
                    .56*(1-smoothstep(.03,.2,abs(beam-2.15)));
                float3 gold=float3(1,.72,.38);
                if(kind<.5)
                {
                    // Soft orange wrap light on the distant walls and equipment.
                    c*=lerp(float3(.7,.58,.62),float3(1.05,1.01,.95),light);
                    c+=i.data.y*(spec+.16*pow(1-saturate(dot(v,n)),2));
                    c*=1-.19*saturate(p.y-2.4);
                    // Contact shadows of the elevated screen, cylinders, and air pipes.
                    if(p.z>2.05 && p.x<0)
                    {
                        float2 q=p.xy-float2(-1.23,1.92);
                        q.y+=.18*q.x;
                        float contact=1-smoothstep(.03,.41,softBox(q,float2(.7,.52),.135));
                        c*=1-.37*contact;
                    }
                    if(p.z>3.62)
                    {
                        c*=.72+.28*smoothstep(.12,.39,abs(p.y-3.058));
                        c*=.71+.29*smoothstep(.03,.36,abs(p.x-1.37));
                        c*=.78+.22*smoothstep(.02,.29,abs(abs(p.x-.54)-.41));
                    }
                    else if(p.y<.83&&p.x>-.22)
                    {
                        float contact=length(float2(abs(p.x-.74)-.395,p.z-2.8));
                        c*=.47+.53*smoothstep(.21,.415,contact);
                    }
                    float2 q=(p.xy-float2(2.1,2.2))*float2(.41,.43);
                    c+=float3(.40,.29,.153)*saturate(1-dot(q,q));
                    c+=.135*gold*sun;
                    c*=.65+.35*smoothstep(-.26,.26,p.y);
                    c=lerp(c,float3(1,.76,.56),.15+.27*saturate(1.5-p.y));
                    c=lerp(c,float3(.64,.48,.57),.24*saturate(p.y-2.2));
                }
                else if(kind<1.5)
                {
                    // Backlit teal glass with little trapped air bubbles.
                    float x=abs(n.x);
                    c*=.7+.26*(1-x)+.19*saturate(.5+p.y-1.5);
                    c+=.26*(1-smoothstep(.09,.23,abs(n.x-.48)));
                    float2 flow=p.xy*4.35-float2(.1,.31*_Time.y);
                    float phase=dot(floor(flow),float2(.371,.276));
                    float2 bubble=frac(flow)-.5+.5*(frac(phase*float2(2.36,1.753))-.5);
                    float size=.04+frac(phase)*.18;
                    c+=.33*(1-smoothstep(size*.45,size,length(bubble)));
                    c+=.15*gold*sun;
                    c*=.77+.23*smoothstep(.0,.17,abs(p.y-(p.x<.75?2.242:2.472)));
                    c=lerp(c,float3(1,.9,.72),.23+.4*saturate(1.7-p.y));
                }
                else if(kind<2.5)
                {
                    c=lerp(float3(1,.99,.82),float3(1,.83,.68),saturate(p.y-1.5));
                }
                else if(kind<3.5)
                {
                    float2 tile=frac(p.xz/.59);
                    c+=.034*frac(dot(floor(p.xz/.59),float2(.33,.45)));
                    c-=.12*(1-smoothstep(.001,.02,min(tile.x,tile.y)));
                    c+=.077*(1-smoothstep(.002,.023,min(1-tile.x,1-tile.y)));
                    c*=.48+.52*smoothstep(.78,1.42,abs(p.z));
                    c+=float3(.07,.1,.12)*saturate(p.x*.65);
                    c*=.56+.44*smoothstep(.32,.77,length(float2(p.x-.63,.69*(p.z-2.67))));
                    c*=.56+.44*smoothstep(.03,.46,softBox(p.xz-float2(-1.5,2.92),float2(1.31,.78),.24));
                    c+=gold*.145*sun;
                    c=lerp(c,float3(1,.805,.62),.4*smoothstep(.81,2.75,p.z));
                }
                else if(kind<5.5)
                {
                    if(kind>4.5)
                    {
                        float stripe=frac((p.x-.77*p.z+1.35*p.y)*2.72);
                        float mask=smoothstep(0,.024,stripe)*(1-smoothstep(.47,.494,stripe));
                        c=lerp(float3(.138,.124,.153),float3(1,.8,.21),mask);
                    }
                    c*=lerp(float3(.54,.58,.64),float3(1.05,1.05,1),light);
                    c+=.4*spec;
                    c+=.27*(1-smoothstep(.04,.22,abs(n.y-.78)))*saturate(-n.z);
                    c+=gold*.08*saturate(1-abs(p.x-.76));
                    float d=softBox(p.xz-float2(_BlockX-.04,.075),float2(.54,.425),.15);
                    c*=1-.28*(1-smoothstep(-.09,.16,d))-.59*(1-smoothstep(-.025,.041,d));
                    c*=1-.28*(1-smoothstep(-.24,-.19,p.y));
                }
                else if(kind<6.5) c=coral(p,n,v,light,spec);
                // Last mode is the block's reverse ink hull.
                if(kind<3.5)
                {
                    // Warm shaft fades up and out of the backlit glass on the right.
                    float2 uv=(i.clip.xy/_ScaledScreenParams.xy-.5)*float2(_ScaledScreenParams.x/_ScaledScreenParams.y,1);
                    float flare=saturate(1-length((uv-float2(.26,0))*float2(2.12,2.3)));
                    c+=float3(.29,.14,.054)*flare*flare;
                    c=lerp(c,float3(1,.851,.67),.27*smoothstep(.06,.32,uv.x));
                    c*=1-.21*smoothstep(.27,.59,length(uv));
                }
                return half4(pow(max(c,0),2.2),1);
            }
            ENDHLSL
        }
    }
}
