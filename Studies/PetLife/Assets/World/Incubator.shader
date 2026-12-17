Shader "AlienPet/PetLife/Incubator"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Geometry" }
        Pass
        {
            Tags { "LightMode"="SRPDefaultUnlit" }
            Cull Off
            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial)
                float4 _Pulse, _Glow;
            CBUFFER_END
            struct Shard {
                float4 clip:SV_POSITION;
                float3 local:TEXCOORD0;
                float3 n:TEXCOORD1;
                float3 seam:TEXCOORD2;
            };
            float3 Rotate(float3 p,float3 axis,float s,float c){
                return c*p+s*cross(axis,p)+(1.-c)*dot(axis,p)*axis;
            }
            Shard Vert(float3 pos:POSITION,float3 n:NORMAL,float2 uv:TEXCOORD0,float4 pivot:TEXCOORD1){
                float seed=pivot.w;
                float dt=max(0.,_Pulse.y-.067*seed);
                float power=1.+.19*_Pulse.z;
                float split=smoothstep(2.61,2.95,_Pulse.x);
                float3 dir=normalize(pivot.xyz);
                float3 push=dir*(split*(1.+3.*seed));
                // Bring front pieces to the side, leaving the middle clear.
                float speed=power*(116.+115.*seed);
                float side=dir.x<0.?-1.:1.;
                push+=dt*float3(speed*(dir.x+.32*side),154.+speed*dir.y*.85,dir.z*speed*.64);
                push.y-=dt*dt*328.;
                float3 axis=normalize(float3(dir.z+.36,side*.45,dir.x));
                float s,c;
                sincos((seed-.43)*dt*18.+dt*side*3.,s,c);
                float fade=1.-smoothstep(.17+.14*seed,.73+.36*seed,dt);
                float3 p=pivot.xyz+push+Rotate(pos-pivot.xyz,axis,s,c)*fade;
                // Melt flakes on contact with the platform.
                float rest=smoothstep(-106.,-54.,pivot.y+push.y);
                p=lerp(float3(pivot.x+push.x,-76.,pivot.z+push.z),p,rest);
                p.y=max(p.y,-76.);
                Shard o;
                o.local=pos/float3(61.,78.,61.);
                o.n=TransformObjectToWorldNormal(Rotate(n,axis,s,c));
                o.seam=float3(uv,seed);
                o.clip=TransformObjectToHClip(p);
                return o;
            }
            float spot(float x){return exp2(-x*x);}
            half4 Frag(Shard i):SV_Target{
                float t=_Pulse.x;
                float3 n=normalize(i.n),v=UNITY_MATRIX_V[2].xyz;
                float rim=1.-abs(dot(v,n));
                float3 r=reflect(-v,n);
                float3 p=i.local;
                float3 glow=lerp(float3(.12,.98,.9),_Glow.rgb,.68);
                float3 core=float3(.005,.014,.041);
                float top=saturate(.5+.5*n.y);
                float3 col=lerp(core,float3(.065,.134,.225),top*top);
                float wave=(p.y+.11*sin(p.x*5.+p.z*3.)+.09*p.x)*9.;
                float pattern=pow(saturate(.5+.5*cos(wave)),7.);
                float grow=smoothstep(1.31,1.8,t);
                col+=glow*(.09*pattern+.18*rim+.03)*grow;
                col+=float3(.55,.79,1.)*(.85*spot((r.y+.28*r.x-.63)*14.)+.21*spot((r.y+.28*r.x-.67)*4.3))*smoothstep(-.43,.43,-r.z);
                col+=float3(.91,.88,.69)*(.45*spot((r.x+.75)*16.)*smoothstep(-.45,.48,r.y));
                col+=glow*(.37*spot((r.x-.87)*15.)+.44*rim*rim);
                // A travelling rift lights up the shared tile edges from the
                // tip down. Screen derivatives keep the fissures legible.
                float2 uv=min(i.seam.xy,1.-i.seam.xy);
                float2 dist=uv/max(fwidth(i.seam.xy),.001);
                float edge=min(dist.x,dist.y);
                float onset=1.78+.49*(1.-p.y)+.15*i.seam.z;
                float open=smoothstep(onset-.09,onset+.09,t);
                float flare=smoothstep(2.61,2.94,t)*(1.-smoothstep(2.97,3.28,t));
                float3 hot=lerp(glow,float3(1.,.72,.27),.54*open);
                col*=1.-.22*spot(edge*1.45)*grow;
                col+=hot*(.78*spot(edge/(2.3+3.7*flare))+.13*spot(edge*.094))*open;
                col+=float3(1.,.97,.76)*(1.-smoothstep(.28+flare,.96+1.8*flare,edge))*open;
                col+=glow*(.105*_Pulse.w+.21*spot((p.y-.28)*6.)*grow)+hot*flare*.24;
                return half4(col,1.);
            }
            ENDHLSL
        }
    }
}
