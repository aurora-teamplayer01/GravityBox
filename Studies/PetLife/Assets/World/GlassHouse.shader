Shader "AlienPet/PetLife/GlassHouse"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry+50" }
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
                float4 _Light; // pilot light, approach, escape, tension
                float4 _Foot;  // contact xz, body height, radius in solve units
                float4 _Bay;   // half extents, centre y, outlet side
                float4 _Pulse; // rebound strips in mechanism order
                float4 _Wind;  // fan rotor, time, motor
                float4 _AirDrift; // keep the glass still under a travelling fan
                float4 _Bore;  // outlet xy, open, radius
            CBUFFER_END
            struct In {
                float3 p:POSITION;
                float3 n:NORMAL;
                half4 color:COLOR;
                float2 kind:TEXCOORD0;
                float2 uv:TEXCOORD1;
            };
            struct Vary {
                float4 clip:SV_POSITION;
                float4 p:TEXCOORD0;
                half3 n:TEXCOORD1;
                half3 color:COLOR;
                float4 detail:TEXCOORD2;
            };
            Vary Vert(In i) {
                Vary o;
                // Radial fields are thin markings, behind the pet and its
                // trajectory. UV1 is the signed leading edge relative to
                // the stroke, with its reverse drawn on polarity change.
                if(i.kind.x==10.){
                    bool vortex=i.n.z<0.;
                    float2 pos=i.p.xy+(vortex?1.:sign(_Wind.w))*i.uv;
                    // Reverse the winding of the whole spiral, including
                    // the arrowheads, in clockwise fields.
                    if(vortex && _Wind.w<0.)pos.y=-pos.y;
                    float gain=1.;
                    if(i.kind.y>0.){
                        float phase=frac(_Wind.z+i.p.z);
                        gain=saturate(6.*min(phase,1.-phase));
                        pos+=i.n.xy*((phase-.5)*i.kind.y);
                    }
                    i.p.xy=float2(_Wind.x*pos.x-_Wind.y*pos.y,_Wind.y*pos.x+_Wind.x*pos.y);
                    i.p.z=0.;
                    half3 ink=vortex?half3(.34,1.,.8):
                        (_Wind.w<0.?half3(.43,.93,1.):half3(1.,.59,.28));
                    float value=i.color.r*gain*saturate(1.8*abs(_Wind.w));
                    i.color.rgb=lerp(half3(.28,.48,.52),ink,value);
                    i.kind.x=4.;
                }
                o.clip=TransformObjectToHClip(i.p);
                o.p=float4(i.p,i.kind.x);
                o.n=i.n;
                float pulse=0.;
                if(i.kind.x==6.)pulse=_Pulse[clamp((int)abs(i.kind.y)-2,0,3)];
                o.detail=float4(i.uv,i.kind.y,pulse);
                o.color=i.color.rgb*i.color.rgb;
                return o;
            }
            float fog(float u){ return exp2(-u*u); }
            float band(float u,float radius,float blur){
                return 1.-smoothstep(radius-blur,radius+blur,abs(u));
            }
            half3 Studio(float3 p){
                float x=abs(p.x), y=abs(p.y-_Bay.z+22.);
                float rib=abs(frac((x+12.)/154.)-.5);
                float seam=abs(frac((y+90.)/200.)-.5);
                float level=.31+.46*band(rib,.46,.018)*band(seam,.48,.023);
                float rim=fog((x-_Bay.x-56.)*.017)*fog(y*.0023);
                float top=fog((y-_Bay.y-73.)*.021)*fog(x*.003);
                float shade=.28+.72*fog((y-_Bay.y+90.)*.003);
                return (half3(.018,.044,.074)*level+half3(.024,.082,.109)*rim+half3(.029,.062,.084)*top)*shade;
            }
            half3 Glass(float3 p){
                float x=abs(p.x)-_Bay.x+300., y=p.y-_Bay.z, edge=_Bay.y-abs(y);
                float2 uv=float2(p.x,y)*float2(300.,400.)/_Bay.xy;
                // The far wall is frosted towards its edges. The central
                // flight lane stays quiet behind the ballistic preview.
                float halo=fog(uv.y*.0024)*fog(uv.x*.004);
                float lit=fog((uv.x+64.)*.0035)*fog((uv.y+78.)*.0032);
                half3 c=half3(.025,.105,.142)+half3(.081,.176,.175)*halo+half3(.061,.108,.105)*lit;
                float seam=fog((x-269.)*.05);
                float panel=band(x-223.,5.,2.7);
                float shade=1.-.57*fog((x-300.)*.022)-.41*fog(edge*.026);
                c*=shade*(1.-.083*panel);
                float streak=band(x-215.,2.,1.)+.46*band(x-203.,6.,2.);
                float diag=p.x+.38*y+50.;
                float window=band(diag,22.,4.)+.45*band(diag-35.,4.,3.);
                c+=half3(.060,.10,.104)*(streak*(.3+.7*fog(y*.0038))+window*smoothstep(95.,358.,y));
                c+=half3(.069,.192,.193)*(seam+.55*fog((x-284.)*.32)+.8*fog(edge*.034));
                // Etched ruler, masked at the port. Major tick every 5.
                float h=abs(p.y-_Bore.y+10.);
                float clear=1.-step(0.,p.x*_Bay.w)*band(h,_Bore.w+58.,4.);
                float marks=band(frac(.5+y/20.)-.5,.046,.041);
                float major=band(frac(.5+y/100.)-.5,.044,.015);
                c+=half3(.25,.43,.42)*marks*clear*band(x-255.+major*5.,6.+major*5.,1.1)*band(y,_Bay.y-86.,3.);
                float2 path=p.xy-_Bore.xy+float2(0.,10.);
                float shine=fog(path.x*.013)*fog(path.y*.015);
                half3 mint=half3(.18,1.,.76);
                c+=_Bore.z*mint*shine*(.28+.12*_Light.x+.30*_Light.y+.17*_Light.z);
                // Two recessed directional optics behind the aperture.
                // An elliptical reflection follows the projected lip of the
                // side port. The sleeve itself retains a circular bore.
                float mouth=length(path/float2(.34*_Bore.w,_Bore.w));
                c=lerp(c,half3(.021,.109,.127),.79*band(mouth,.97,.062));
                c+=mint*band(mouth-1.,.064,.039)*.87;
                c+=mint*fog((mouth-1.)*6.)*.24;
                // Advance towards the opening. _Light.x is static in reduced motion.
                float arrow=path.x*_Bay.w+.79*abs(path.y)+21.*(1.-_Light.x);
                float mark=band(arrow+37.,4.4,1.2)+band(arrow+59.,4.4,1.2);
                c=lerp(c,half3(.69,1.,.88),_Bore.z*mark*band(path.y,18.,1.2)*(.83+.17*_Light.x));
                return c;
            }
            half3 Metal(Vary i){
                float3 p=i.p.xyz;
                half3 n=normalize(i.n);
                half3 key=half3(-.43,.76,-.49);
                half3 view=half3(0.,.104,-.995);
                half sun=saturate(dot(n,key));
                half rim=1.-abs(dot(view,n));
                half shine=saturate(dot(n,normalize(key+view)));
                shine*=shine;shine*=shine;shine*=shine;shine*=shine;
                half cool=saturate(dot(n,half3(.73,.56,.39)));
                half3 c=i.color*(half3(.21,.27,.33)+sun*half3(.99,.95,.81)+cool*half3(.11,.32,.38));
                c+=half3(.09,.23,.27)*rim*rim*(.27+cool)+.56*shine;
                if(i.p.w==4.)return i.color*(1.18+.12*_Light.x+.12*_Light.w);
                float sleeve=(p.x-_Bore.x)*_Bay.w;
                if(sleeve>29. && sleeve<70. && abs(p.y-_Bore.y)<_Bore.w+8.)
                    c+=half3(.13,.29,.34)*(band(sleeve-42.,2.,.87)+band(sleeve-58.,2.,.87));
                if(i.p.w==3.)return c*(.35+.65*band(frac(p.x/12.)-.5,.22,.06));
                if(i.p.w==1. && n.y>.8){
                    half3 enamel=half3(.30,.48,.55)+half3(.19,.21,.19)*fog(p.x*.003);
                    float seam=band(frac((p.x+48.)/96.)-.5,.011,.009);
                    c=enamel*(.68+.23*fog(p.z*.018)-.15*seam);
                    c+=half3(.09,.32,.32)*fog((abs(p.z)-88.)*.16);
                    float2 d=p.xz-_Foot.xy;
                    float width=clamp(_Foot.w*39.,21.,54.);
                    float contact=fog(d.x/width)*fog(d.y/34.);
                    float grounded=1.-smoothstep(32.,134.,abs(_Foot.z-p.y));
                    c*=1.-contact*(.31+.63*grounded);
                }
                return c;
            }
            // Recessed ink on the slick faces; rubber spring ribs remain
            // distinct from no-grip glass even with colour perception reduced.
            half3 Panel(Vary i){
                float2 p=i.p.xy;
                float2 uv=i.detail.xy;
                half3 c=Metal(i);
                if(i.p.w==7.){
                    float u=i.detail.z>0.?uv.x:uv.y;
                    if(i.n.y>.8)u=i.p.z*.01;
                    float stripes=band(frac((p.x+p.y+i.p.z*.19)/30.)-.5,.09,.047);
                    c=half3(.27,.19,.63)+half3(.23,.31,.46)*(stripes+.43*fog(u*4.));
                    return lerp(c,half3(.72,.72,1.),smoothstep(.72,.98,abs(u)));
                }
                float2 axis=i.detail.z>0.?uv:uv.yx;
                float edge=max(abs(axis.x),abs(axis.y));
                float along=i.detail.z>0.?p.y:p.x;
                float gloss=band(p.x-.42*p.y-135.*floor((p.x-.42*p.y)/135.+.5),9.,4.);
                if(i.p.w==6.){
                    float rib=abs(frac(along/33.)-.5);
                    float coil=band(abs(axis.x)-(.25+.8*rib),.11,.07);
                    float stripes=band(rib,.091,.042);
                    float inset=1.-smoothstep(.58,.86,abs(axis.x));
                    c=lerp(c,half3(.072,.22,.13),.84*inset);
                    c+=half3(.43,.77,.15)*lerp(stripes,coil,inset);
                    c+=half3(.23,.44,.08)*smoothstep(.57,.87,abs(axis.x));
                    return c+half3(.36,.45,.32)*i.detail.w;
                }
                float etched=band(frac((p.x+p.y)/41.)-.5,.067,.039);
                float border=smoothstep(.72,.98,edge);
                c+=half3(.085,.052,.19)*(1.-edge)+half3(.092,.10,.12)*gloss;
                c+=half3(.21,.22,.42)*border*(.58+.65*etched);
                return c;
            }
            half3 Flow(Vary i){
                float2 p=i.p.xy;
                float2 v=abs(i.detail.z)>1.5?i.detail.yx:i.detail.xy;
                float along=(abs(i.detail.z)>1.5?p.y:p.x)*sign(i.detail.z);
                float u=along-158.75*_Wind.z;
                float lane=abs(v.y);
                float rays=band(lane-.58,.023,.023)+band(lane-.79,.015,.015);
                float trace=band(frac((u+102.*v.y)/158.75)-.5,.21,.035);
                float arrow=band(frac((u+lane*38.)/105.83333)-.5,.026,.016);
                float vane=arrow*band(lane,.31,.055);
                half3 c=Glass(i.p.xyz+_AirDrift.xyz);
                return c+_Wind.w*(half3(.012,.073,.21)*(1.-lane)+half3(.17,.44,.63)*(rays*(.13+.57*trace)+vane));
            }
            half3 Rotor(Vary i){
                float2 uv=i.detail.xy;
                float r=length(uv);
                float2 p=float2(dot(uv,_Wind.xy),dot(uv,float2(-_Wind.y,_Wind.x)));
                float2 a=abs(p);
                float blade=smoothstep(-.022,.022,.1+.18*r-abs(min(a.x,a.y)-.11*r));
                half3 c=half3(.012,.043,.073)+half3(.08,.40,.69)*blade;
                c+=half3(.18,.28,.32)*band(r-.77,.06,.026);
                c=lerp(c,half3(.03,.09,.14),smoothstep(.85,.87,r));
                c+=half3(.36,.67,.71)*band(r-.93,.024,.021);
                c=lerp(c,half3(.02,.06,.09),band(r,.3,.028));
                c=lerp(c,half3(1.,.53,.13),band(r,.19,.02));
                return c;
            }
            // In the accelerator, two moving bands mark the direction. The
            // open ends and fading edges distinguish this from a physical rail.
            half3 Accelerator(Vary i){
                float2 uv=i.detail.xy;
                float2 p=uv*_Wind.xy;
                float strength=saturate(abs(_Wind.w)*1.6);
                float2 edge=_Wind.xy-abs(p);
                float side=band(edge.y-6.,3.,1.8);
                float nearEnd=smoothstep(0.,29.,edge.x);
                float chevron=p.x/119.+abs(p.y)*.006*sign(_Wind.w)-_Wind.z;
                float pair=abs(frac(chevron)-.5);
                float mark=band(pair-.073,.031,.016)*band(uv.y,.34,.076);
                float dashPhase=frac((p.x/119.-_Wind.z)*sign(_Wind.w));
                float dash=band(edge.y-19.,2.1,1.6)*smoothstep(.12,.88,dashPhase);
                half3 c=Glass(i.p.xyz);
                c+=half3(.016,.047,.19)*(1.-abs(uv.y))*(.2+.8*strength);
                c+=half3(.27,.62,.96)*nearEnd*(side*.54+strength*(dash+.88*mark));
                return c;
            }

            // Viscous amber brake. Soft trapped bubbles drift back to the top
            // of their cells. Sparse tabs stop the edge reading as a solid wall.
            half3 Viscous(Vary i){
                float2 p=i.detail.xy*_Wind.xy;
                float2 d=_Wind.xy-abs(p);
                float rim=min(d.x,d.y);
                float tile=d.x<d.y?p.y:p.x;
                float tabs=band(rim-4.,2.6,1.7)*band(frac(tile/44.)-.5,.29,.045);
                float2 grid=p/70.;
                grid.x+=.12*sin(grid.y*2.+_Wind.z*1.5707963);
                grid.y+=.31*floor(grid.x)-_Wind.z;
                float2 cells=frac(grid)-.5;
                float size=.145+.064*sin(dot(floor(grid),float2(4.6,2.3561945)));
                float bubble=band(length(cells)-size,.017,.018);
                float glint=band(length(cells+float2(.31,-.52)*size),.038,.017);
                half3 c=lerp(Glass(i.p.xyz),half3(.57,.265,.08),.39+.11*fog(rim*.032));
                return c+half3(.95,.55,.16)*(.77*tabs+smoothstep(1.,17.,rim)*(.35*bubble+.45*glint));
            }
            half4 Frag(Vary i):SV_Target {
                // The surface tag is constant on each triangle. Restore its
                // integer value before exact lamp / enamel comparisons.
                i.p.w=round(i.p.w);
                UNITY_BRANCH
                if(i.p.w<0.)return half4(Studio(i.p.xyz),1.);
                if(i.p.w==2.)return half4(Glass(i.p.xyz),1.);
                if(i.p.w==8.)return half4(Flow(i),1.);
                if(i.p.w==9.)return half4(Rotor(i),1.);
                if(i.p.w==11.)return half4(Accelerator(i),1.);
                if(i.p.w==12.)return half4(Viscous(i),1.);
                if(i.p.w>=5.)return half4(Panel(i),1.);
                return half4(Metal(i),1.);
            }
            ENDHLSL
        }
    }
}
