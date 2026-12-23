Shader "AlienPet/PetLife/Observatory"
{
    Properties { _MainTex ("Sky or reef", 2D) = "white" {} }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Geometry+50" }
        Pass
        {
            Tags { "LightMode"="SRPDefaultUnlit" }
            Cull Off
            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            TEXTURE2D(_MainTex); SAMPLER(sampler_MainTex);
            CBUFFER_START(UnityPerMaterial)
                float4 _Layout; // same safe-area mapping as Habitat
                float4 _Scene;  // time, heading, light pulse, 0 sun / 1 rose / 2 sea
                float4 _Pool;   // shadow x, width, strength, background dolly
            CBUFFER_END
            struct Vary { float4 clip:SV_POSITION;float2 p:TEXCOORD0; };
            Vary Vert(float3 pos:POSITION){
                Vary o;
                o.clip=TransformObjectToHClip(pos);
                float2 unit=o.clip.xy*float2(1.,_ProjectionParams.x)*_Layout.xy+_Layout.zw;
                o.p=float2(unit.x,422.-unit.y);
                return o;
            }
            half4 Frag(Vary i):SV_Target{
                float2 p=i.p;
                half3 matte=half3(.003,.012,.023);
                if(abs(p.x)>195. || p.y<96. || p.y>681.)return half4(matte,1.);
                float t=_Scene.x, light=_Scene.z;
                float2 uv=float2(p.x/390.,(388.5-p.y)/585.);
                float2 sampleUV=uv*(.956-.022*_Pool.w)+float2(.5+.018*_Scene.y,.5);
                half3 color=SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,sampleUV).rgb;
                float2 q=float2(p.x-_Pool.x,p.y-504.);
                float2 shade=q/float2(_Pool.y,12.);
                float ellipse=length(q/float2(97.,17.));
                float ring=exp2(-abs(ellipse-.66-light*.55)*23.);
                half3 rim;
                if(_Scene.w>1.5){
                    // Integrate a pair of moving caustic bands into the pool of light.
                    float u=(p.x+134.)/(p.y+40.)-.31;
                    float a=sin(u*26.+.64*t)+.65*cos(u*57.-t);
                    float b=sin(q.x*.047+t+.023*q.y)+cos(q.y*.26-t-.02*q.x);
                    float caustic=exp2(-abs(b)*7.)*exp2(-abs(q.y)*.039);
                    color*=half3(.66,.89,1.)*(.84+.13*a);
                    color+=half3(.36,.86,.97)*(.09*max(0.,a)+.14*caustic);
                    rim=half3(.19,.94,.99);
                }else{
                    bool rose=_Scene.w>.5;
                    if(rose)color=lerp(color,half3(color.r*.85+color.b*.36,color.g*.48+color.b*.09,color.b*.9+color.r*.55),.83);
                    float2 fromSun=float2(p.x,457.-p.y);
                    float x=fromSun.x*rsqrt(dot(fromSun,fromSun)+1200.);
                    float fan=1.-smoothstep(385.,463.,p.y);
                    float flare=fan*(.34+.19*sin(17.*x+.69*t)+.16*sin(31.*x-.55*t));
                    float2 halo=float2(p.x,p.y-421.)*.0069;
                    rim=rose?half3(1.,.31,.47):half3(1.,.67,.21);
                    color+=rim*(.31+light*.46)*exp2(-dot(halo,halo)*1.51)*(.44+flare);
                }
                color*=1.-_Pool.z*exp2(-dot(shade,shade));
                color+=rim*.49*light*ring;
                color*=1.-.28*smoothstep(.27,.51,abs(uv.x));
                color=lerp(color,matte,.88*smoothstep(522.,675.,p.y));
                return half4(color,1.);
            }
            ENDHLSL
        }
    }
}
