Shader "AlienPet/Abyss/Habitat"
{
    Properties
    {
        _Chamber ("Chamber", 2D) = "black" {}
        _Grain ("Grain", 2D) = "gray" {}
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry+50" }
        Pass
        {
            Tags { "LightMode"="SRPDefaultUnlit" }
            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            TEXTURE2D(_Chamber); SAMPLER(sampler_Chamber);
            TEXTURE2D(_Grain); SAMPLER(sampler_Grain);
            CBUFFER_START(UnityPerMaterial)
                float4 _Frame;
                float4 _Foot;
                float4 _Head;
            CBUFFER_END
            struct In { float3 pos:POSITION; float2 uv:TEXCOORD0; };
            struct Vary { float4 clip:SV_POSITION; float3 position:TEXCOORD0; float2 uv:TEXCOORD1; float2 behind:TEXCOORD2; };
            Vary Vert (In i)
            {
                Vary o;
                o.clip = TransformObjectToHClip(i.pos);
                o.position = i.pos;
                o.uv = i.uv;
                // Orthographic projection onto the overscanned back plate.
                o.behind = .5 + o.clip.xy * float2(1.,_ProjectionParams.x) * (.5/1.01);
                return o;
            }

            float bell(float u) { return exp2(-u*u); }
            float2 jitter(float2 p)
            {
                float3 a=frac(p.xyx*float3(.1031,.1030,.0973));
                a+=dot(a,a.yzx+33.33);
                return frac((a.xx+a.yz)*a.zy);
            }
            float bubbles(float2 q)
            {
                float2 id=floor(q);
                float2 seed=jitter(id);
                float2 d=frac(q)-(.15+.7*seed);
                float r=lerp(.013,.070,seed.x*seed.x);
                float dist=length(d);
                float aa=max(.004,fwidth(q.y)*.65);
                float center=1-smoothstep(r-aa,r+aa,dist);
                float gloss=1-smoothstep(0.,r*.55+aa,length(d+float2(.28,-.4)*r));
                float rim=1-smoothstep(.0,.003+aa,abs(dist-r*.86));
                return (.28*rim+gloss-.11*center)*smoothstep(.24,.96,seed.y);
            }
            half3 BackPlate(float2 uv)
            {
                float aspect=_Frame.z/_Frame.w;
                // Preserve port proportions and its top edge when resizing the player.
                float2 photo=(uv-float2(.50,1.))*min(float2(aspect,1./aspect),1.)+float2(.50,1.);
                return SAMPLE_TEXTURE2D(_Chamber,sampler_Chamber,clamp(photo,.001,.999)).rgb;
            }
            half3 Chamber(float2 uv)
            {
                float t=_Frame.x;
                half3 wall=BackPlate(uv);
                float beam=uv.x-.46*uv.y;
                float bands=.55+.32*sin(22*beam+t*.31)+.22*sin(81*beam-t*.55);
                float light=smoothstep(.27,.88,uv.y)*bell((beam-.32)*3.5)*bands;
                wall=wall*(.77+.18*light)+half3(.003,.039,.046)*light;
                float2 q=float2(uv.x*_Frame.z+.009*sin(21*uv.y-t*.5),uv.y);
                float b=bubbles(q*9.-float2(0,t*.29))*.32;
                b+=bubbles(q*18.+float2(3.54,-t*.39))*.10;
                wall+=half3(.16,.84,1.)*b*smoothstep(.28,.57,uv.y)*(.43+.57*uv.x);
                // Reserve the brightest values for the animal.
                return max(0,wall*(.77+.21*smoothstep(.25,.55,uv.y)));
            }

            half3 Bench(float3 p,float tilt,float2 behind)
            {
                float2 q=p.xz;
                float t=_Frame.x;
                float lower=saturate(tilt*7.);
                float2 st=float2(q.x,lerp(q.y, -p.y-.43,lower));
                half4 grain=SAMPLE_TEXTURE2D(_Grain,sampler_Grain,st*float2(.28,.19));
                half4 pits=SAMPLE_TEXTURE2D(_Grain,sampler_Grain,st*float2(1.14,.76)+.46);
                half4 ripple=SAMPLE_TEXTURE2D(_Grain,sampler_Grain,st*float2(.105,.22)+float2(.23,.008*t));
                float worn=grain.r+.23*(pits.r-.5);
                float water=smoothstep(.29,.63,worn);
                float rust=smoothstep(.65,.82,worn+.11*(1-pits.g));
                float2 bump=(grain.ba-.5)*.62+(pits.ba-.5)*.35+(ripple.ba-.5)*.19;
                float patina=.92+.30*(pits.r-.5)+.08*(grain.g-.5);
                float wet=lerp(.34,1.,water);
                float submergence=saturate(.5+.51*grain.r+.16*(pits.g-.5));
                float u=q.x/_Frame.y;
                float sx=u+bump.x*.34+.095*(ripple.r-.5);
                float cyan=bell((sx-.61)*2.8)+.46*bell((sx+.67)*3.25);
                float gold=bell((sx+.85)*6.8);
                float3 steel=lerp(float3(.015,.050,.066),float3(.114,.038,.013),rust);
                float3 lip;
                {
                    // Rolled edge, chipped blue enamel and a fine warm metal joint.
                    float edge=bell((tilt-.32)*6.8)*(.35+1.65*wet);
                    float chip=smoothstep(.535,.83,worn+.1*abs(bump.x));
                    float3 wall=lerp(steel,float3(.088,.032,.013),chip);
                    float seam=1.-smoothstep(.007,.016,abs(p.y+.230));
                    wall=lerp(wall,float3(.210,.088,.028),seam*.85);
                    float shade=.71+.28*cyan+.43*gold;
                    float hot=bell((sx-.27)*3.69)+gold;
                    wall+=edge*(float3(.042,.20,.23)*(.39+cyan)+float3(.39,.134,.031)*hot);
                    wall*=shade*(1.-.77*smoothstep(.94,1.3,tilt));
                    wall*=1.-.74*smoothstep(.0,.26,-p.y);
                    float below=smoothstep(.26,.59,-p.y);
                    lip=patina*lerp(wall,float3(.004,.011,.016),below);
                }

                // Broad water sheen broken up only along the lamp reflections.
                float3 lit=steel*patina*(.39+.18*submergence);
                float glint=saturate(.41+.8*bump.y+.40*(ripple.r-.5)+.26*(grain.r-.5));
                float s=.060+wet*glint*glint*(.56+glint*glint*1.5);
                float3 light=float3(.067,.28,.35)*cyan+float3(.64,.24,.059)*gold;
                lit+=light*s;
                float dx=(q.x-_Head.x-.21)+bump.x*.24+(grain.r-.5)*.12;
                float glow=bell(dx*5.2)+.17*bell((dx-.16)*3.);
                float3 fire=float3(1.12,.335,.051)*glow*bell((q.y+1.56)*.86);
                lit+=fire*s;

                // Project the waving skirt of the mantle onto its puddle. The
                // reflection trails forward, while true contact fades on lift.
                float2 apron=(q-_Foot.xz-float2(0,.11))/float2(_Head.w,.9);
                float a=atan2(apron.x,-apron.y+.00001);
                float wave=.118*sin(5.*a+t*.54)+.078*sin(8.*a-t*.43)+.064*sin(3.*a+1.);
                float d=length(apron)-_Foot.w*(1.+wave)-.024*sin(9.*a+t*.41);
                float touch=1.-smoothstep(.02,.27,_Foot.y);
                float contact=(1.-smoothstep(.01,.39,d))*touch;
                float trail=bell((q.x-_Head.x*.53-_Foot.x*.47+.10+.35*bump.x)*1.49)
                           *bell((q.y-_Foot.z+.66)*.66);
                lit*=1.-.77*trail;
                lit=lerp(lit,float3(.0025,.0033,.008),.94*contact);
                // A narrow broken meniscus picks up the amber jaw and cyan port.
                float meniscus=bell((d-.132+.23*bump.y)*14.)*touch;
                lit+=meniscus*(.08+s*.85)*(light+fire+.22*float3(.019,.088,.16));
                float distanceHaze=smoothstep(.98,2.35,q.y+.18*(ripple.r-.5));
                float3 surface=lerp(lit,BackPlate(behind)*.60,distanceHaze);
                return tilt>.001?lip:surface;
            }
            half4 Frag (Vary i) : SV_Target
            {
                UNITY_BRANCH
                if(i.uv.x<1.5)return half4(Chamber(i.uv),1.);
                return half4(Bench(i.position,i.uv.y,i.behind),1.);
            }
            ENDHLSL
        }
    }
}
