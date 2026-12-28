Shader "AlienPet/PetLife/Habitat"
{
    Properties
    {
        _Grain ("Brushed alloy", 2D) = "gray" {}
        [HideInInspector] _Dst ("Destination", Float) = 0
        [HideInInspector] _Write ("Write depth", Float) = 1
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry+50" }
        Pass
        {
            Tags { "LightMode"="SRPDefaultUnlit" }
            Cull Off
            Blend One [_Dst]
            ZWrite [_Write]
            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            TEXTURE2D(_Grain); SAMPLER(sampler_Grain);
            CBUFFER_START(UnityPerMaterial)
                float4 _Frame;  // elapsed, parallax, transformation, station
                float4 _Mood;   // sun center, wash, asleep, yaw
                float4 _WetFoot[4], _WetAxis;
                float4 _Foot, _EarlierFoot;   // footprint xyz and scale
                float4 _Layout; // half-screen and offset in portrait units
                float4 _Orbit;  // sine, cosine, bearing in radians, extended bay
            CBUFFER_END
            struct In
            {
                float3 p : POSITION;
                float3 n : NORMAL;
                half4 color : COLOR;
                float2 kind : TEXCOORD0;
                float2 uv : TEXCOORD1;
            };
            struct Vary
            {
                float4 clip : SV_POSITION;
                float3 p : TEXCOORD0;
                half3 n : TEXCOORD1;
                float4 data : TEXCOORD2;
                half4 color : COLOR;
                float2 screen : TEXCOORD3;
            };

            Vary Vert(In i)
            {
                Vary o;
                float t=_Frame.x, mode=i.kind.x, seed=i.kind.y;
                float3 p=i.p;
                half strength=1;
                if(mode==5 || mode==9)strength=.83+.17*sin(2.1*t+seed);
                if(mode==6)
                {
                    float life=frac(.16*t+seed);
                    p.y+=105*life;
                    p.x+=5*sin(t*1.5+seed);
                    strength=sin(life*3.141593)*(.52+.48*_Mood.y);
                }
                if(mode==8) p.x+=_Mood.x+_Mood.w*p.z;
                if(mode==10)
                {
                    float life=frac(1.27*t+seed);
                    p.y-=90*life*life;
                    strength=sin(life*3.141593);
                }
                o.clip=TransformObjectToHClip(p);
                o.screen=o.clip.xy*float2(1.,_ProjectionParams.x)*_Layout.xy+_Layout.zw;
                o.screen.y=422.-o.screen.y;
                o.p=p;
                o.n=i.n;
                o.data=float4(i.kind,i.uv);
                // Vertex colours are gamma swatches packed in Color32.
                o.color=half4(i.color.rgb*i.color.rgb,strength);
                return o;
            }

            float bell(float x){return exp2(-x*x);}
            float zone(float x,float span,float soft)
            {
                return 1.-smoothstep(span-soft,span+soft,abs(x));
            }
            half3 Backdrop(float2 p)
            {
                // Shadowed tiled bulkheads beyond the back half-cylinder.
                float x=abs(p.x+_Frame.y*12), y=p.y;
                float rib=abs(frac((x+3)/107)-.5);
                float seam=abs(frac((y+180)/216)-.5);
                float shade=saturate(.76+.18*cos(y*.021)-.16*rib);
                shade*=smoothstep(0.,.055,rib)*smoothstep(0.,.029,seam)*.83+.17;
                half3 c=half3(.068,.119,.176)*shade;
                c+=half3(.078,.14,.19)*bell((y-190.)/36.);
                c+=half3(.114,.18,.198)*bell((x-305.)/34.);
                return c;
            }

            half3 Chamber(Vary i)
            {
                float y=i.p.y, u=i.data.z, x=abs(u);
                float tilt=u-_Mood.w;
                float yc=y+.194*i.p.z;
                // A frosted inner wall and its curved overhead softbox
                // leave an unpatterned, luminous field behind the animal.
                float falloff=bell(yc*.0044-.86);
                float center=bell(tilt*1.73);
                half3 accent=i.color.rgb;
                half3 pearl=half3(.48,.69,.74);
                half3 steel=half3(.052,.115,.176);
                half3 cove=half3(.072,.215,.255)+accent*.15;
                if(_Frame.w==1) cove=half3(.52,.272,.125);
                if(_Frame.w==3) cove=half3(.117,.105,.311);
                if(_Frame.w==4) cove=half3(.354,.292,.142);
                if(_Frame.w==5) cove=half3(.125,.187,.373);
                if(_Frame.w==6) cove=half3(.037,.134,.164);
                half3 c=lerp(steel,cove,.22+.75*falloff);
                // Broad central softbox, with cool scallops by the columns.
                float flood=bell((yc-133.)*.009);
                c+=pearl*(.06+.17*falloff+.22*flood)*center;
                float side=zone(x-.39,.023,.028);
                float diagonal=tilt+.00185*yc;
                c+=half3(.074,.098,.106)*zone(diagonal+.36,.052,.024)*falloff;
                c+=half3(.061,.091,.107)*zone(diagonal+.451,.013,.013)*falloff;
                c+=half3(.038,.063,.075)*zone(diagonal-.88,.098,.053)*flood;
                c*=1.-.19*bell((yc-249.)/74.)-.085*side*falloff;
                c*=.72+.28*center;
                // Dark laminate at the edges, recess at the base and
                // narrow, slightly asymmetric reflected studio strips.
                c*=.36+.64*smoothstep(0.,64.,y);
                c*=.95-.63*smoothstep(.59,1.25,x);
                float band=abs(tilt+.18);
                c+=half3(.28,.45,.50)*bell((band-1.09)*7.6);
                c+=half3(.17,.21,.231)*zone(tilt+.754,.042,.012)*falloff;
                c+=half3(.196,.253,.311)*zone(tilt-.628,.028,.005)*falloff;
                c+=half3(.12,.21,.25)*zone(tilt-.556,.009,.005)*falloff;
                c+=half3(.067,.119,.135)*bell((tilt+.77)*4.);
                float rimLight=bell((x-.993)*6.)+.51*bell((x-.37)*5.);
                c+=accent*.14*rimLight*(.49+.51*flood);
                float lowerEdge=zone(i.data.w-.078,.025,.006);
                c*=1.-.24*lowerEdge;
                c+=half3(.163,.275,.317)*zone(i.data.w-.102,.002,.003);
                c+=accent*(.37*bell((y-11)*.078)+.17*bell((i.data.w-.955)*14));
                // A short run of calibrated marks printed on both outer
                // quadrants. Central glass is kept clear, including in yaw.
                float mark=zone(abs(frac((y-43.)*.1+.5)-.5),.053,.047);
                float major=zone(abs(frac((y-43.)*.02+.5)-.5),.023,.017);
                float rule=zone(x-(.99-.32*_Orbit.w),.043+major*.056,.014);
                c+=half3(.42,.54,.58)*mark*rule*smoothstep(16.,46.,y)*zone(y-137.,109.,11.);
                c+=half3(.083,.21,.26)*zone(x-.843,.007,.005);
                if(_Orbit.w>.5)
                {
                    // Five radial panels on the fixed outer shell, seen
                    // through the moving cutaway. A full turn is seamless.
                    float panel=frac((u+_Orbit.z)*(.79577471546)+.5);
                    float column=abs(panel-.5)-.5;
                    float joint=zone(column,.015,.004);
                    c*=1.-.37*joint;
                    c+=accent*(.14*zone(column,.003,.002)+.048*zone(column+.027,.004,.002));
                    c+=accent*.41*zone(column,.009,.003)*zone(y-286.,29.,3.);
                }
                // No fake targets in the training lane.
                if(_Frame.w==6) c=lerp(c,half3(.035,.19,.245),.59);
                if(_Frame.w==0) c+=half3(.012,.124,.155)*(.3+.7*center);
                if(_Frame.w==7) c+=half3(.065,.018,.14);
                if(_Frame.w==3) c*=half3(.54,.53,.81);
                if(_Frame.w==7)
                {
                    float wave=bell((yc-47.-_Frame.z*238.)/24.);
                    c*=1.-.60*_Frame.z;
                    c+=accent*wave*_Frame.z*.41;
                }
                return c;
            }

            half3 Plinth(float3 p,half3 n,half3 baseColor)
            {
                float2 q=p.xz;
                float2 world=float2(q.x*_Orbit.y+q.y*_Orbit.x,q.y*_Orbit.y-q.x*_Orbit.x);
                half grain=SAMPLE_TEXTURE2D(_Grain,sampler_Grain,world*float2(.002,.015)).r;
                float radius=length(q);
                float axis=q.x-.28*q.y;
                float strip=.17*zone(axis-78,23,8)+.15*bell((axis+94)/42)+.31*bell((axis-91.)/37.);
                float light=.25+.49*bell(radius*.0095)+.18*bell(q.y*.009);
                half3 surface=baseColor*(light+strip+.114*(grain-.5));
                surface+=half3(.086,.16,.178)*bell((q.y+32.)*.006);
                half3 tint=half3(.119,.816,.99);
                if(_Frame.w==1||_Frame.w==4)tint=half3(.94,.57,.14);
                if(_Frame.w==3||_Frame.w==7)tint=half3(.45,.38,1.);
                // The seam and luminous gasket follow the stage circumference.
                // Distance derivatives keep the rear lip stable at grazing angles.
                float aa=clamp(fwidth(radius)*.48,.52,6.);
                float inset=zone(radius-166.,4.1,aa);
                surface=lerp(surface,surface*.24,inset);
                surface+=tint*zone(radius-166.,1.8,aa)*(.89+_Frame.z);
                surface+=tint*bell((radius-166.)/13.)*.22;
                // Etched radial graduation around the outer bevel.
                float mark=saturate((radius-172.)*.3)*saturate((184.-radius)*.3);
                float azimuth=atan2(world.x+.001,world.y+.001);
                float scale=smoothstep(.52,.89,cos(azimuth*72.));
                surface*=1.-.43*scale*mark;
                float latch=zone(abs(azimuth)-2.55,.096,.013);
                surface=lerp(surface,half3(.92,.51,.11),mark*latch);
                surface*=1.-.28*zone(radius-131.,1.03,aa);
                if(_Orbit.w>.5)
                {
                    float service=smoothstep(186.,202.,radius);
                    float seam=1.-smoothstep(.008,.023,abs(frac(azimuth*1.59154943+.5)-.5));
                    surface*=1.-service*(.3+.18*seam);
                    surface+=tint*(.53*zone(radius-251.,2.,aa)+.12*bell((radius-250.)*.08));
                }
                if(_Frame.w==2)
                {
                    float r=length(q-float2(-135,157));
                    float ring=saturate(cos(r*.38-6.8*_Frame.x));
                    surface+=half3(.072,.127,.17)*(1.+_Mood.y)*ring*ring*bell(r/64.);
                }
                if(_Frame.w==4)
                {
                    float off=q.x-_Mood.w*q.y-_Mood.x;
                    float footprint=bell(off/47)*bell(q.y/112);
                    surface+=half3(.99,.56,.114)*footprint;
                    surface+=half3(.96,.58,.176)*bell((length(float2(off,q.y*.41))-48)*.42)*.53;
                }
                // Project the contact shadow under the current foot and soften
                // it as the pet rises. No other material samples this property.
                float2 local=q-_Foot.xz;
                float size=max(.15,_Foot.w);
                float reach=length(local/float2(64,46))/size;
                float touch=1-smoothstep(0.,34.,abs(_Foot.y));
                float shadow=1.-smoothstep(.48,1.68,reach);
                float smear=bell(local.x/(68*size))*bell((local.y+65)/106.);
                surface*=1.-smear*(.15+.53*touch);
                surface=lerp(surface,half3(.003,.011,.029),touch*shadow*.96);
                surface+=tint*.060*bell((reach-1.33)*10)*touch;
                // Soft local occlusion on porcelain. Move the penumbra out from under
                // the centre of the body to the tips actually bearing its weight.
                UNITY_BRANCH
                if (_WetAxis.w > 0. && touch>0.) {
                    float2 d=local;
                    float2 foot=float2(dot(d,_WetAxis.xy),dot(d,float2(-_WetAxis.y,_WetAxis.x)));
                    float pressure=0.;
                    [unroll] for(int j=0;j<4;j++){
                        float4 lobe=_WetFoot[j];
                        float2 radial=(foot-lobe.xy)*lobe.zw;
                        pressure=max(pressure,(1.-smoothstep(.36,1.35,dot(radial,radial)))*step(.0001,lobe.z));
                    }
                    surface=lerp(surface,half3(.002,.006,.015),pressure*touch*_WetAxis.w*.87);
                }
                if(_EarlierFoot.w>0.)
                {
                    float2 then=q-_EarlierFoot.xz;
                    float r=length(then/float2(64,46))/_EarlierFoot.w;
                    surface=lerp(surface,half3(.003,.011,.029),.85*(1.-smoothstep(.35,1.76,r)));
                }
                return surface*(.44+.56*saturate(n.y))+.36*bell((n.y-.78)*6.7);
            }

            half3 Scope(Vary i)
            {
                float2 uv=i.data.zw;
                float at=frac(.5+.5*uv.x-.42*_Frame.x);
                float pulse=.68*bell((uv.x+.16)*15.)-.39*bell((uv.x+.02)*11.);
                pulse+=.22*bell((uv.x-.38)*7.);
                if(i.data.y>.5)pulse=.37*sin(uv.x*5.+_Frame.x*1.43);
                float traceBand=zone(uv.y+.20-pulse,.056,.052);
                float highlight=zone(uv.y-.62,.081,.046)*zone(uv.x+.48,.29,.047);
                float tag=zone(uv.y-.62,.095,.032)*zone(uv.x-.66,.147,.042);
                float area=zone(uv.x,.86,.064);
                return half3(.009,.046,.07)+i.color.rgb*(area*traceBand*(.39+.61*at)+highlight*.66)+tag*half3(.87,.52,.15);
            }

            // Stamped cooling apertures and status strips are baked into
            // the frame material, avoiding dozens of tiny draw calls.
            half3 Cap(Vary i)
            {
                float azimuth=abs(i.data.z);
                if(_Orbit.w>.5)azimuth=abs(frac((i.data.z+_Orbit.z)*.318309886+.5)-.5)*3.141592654;
                float y=i.data.w;
                float slot=zone(frac(9.*azimuth)-.5,.24,.046)*zone(y-.53,.21,.051);
                float border=zone(y-.088,.032,.018)+zone(y-.912,.032,.018);
                float band=zone(y-.54,.118,.043);
                float accent=zone(azimuth-.626,.18,.011);
                half3 metal=half3(.16,.256,.34)+half3(.32,.43,.49)*bell((azimuth-.88)*3.);
                metal*=1.-.77*slot-.63*border;
                metal+=zone(y-.186,.022,.018)*half3(.49,.65,.79);
                metal=lerp(metal,half3(.03,.047,.069),accent*zone(y-.54,.27,.04));
                metal+=half3(1.,.58,.18)*band*accent;
                return metal;
            }

            half3 Props(Vary i)
            {
                half3 n=normalize(i.n);
                half3 view=half3(-_Mood.w,.191,-.982);
                half3 key=half3(-.43,.76,-.49);
                half lit=saturate(dot(n,key));
                half rim=saturate(1.-abs(dot(n,view)));
                half spec=saturate(dot(n,normalize(view+key)));
                spec*=spec;spec*=spec;spec*=spec;spec*=spec;spec*=spec;
                half cool=saturate(dot(n,half3(.69,.59,.41)));
                half3 tint=i.color.rgb;
                half3 c=tint*(half3(.223,.281,.364)+lit*half3(.95,.86,.68)+cool*half3(.08,.32,.40));
                c+=half3(.76,.77,.76)*spec*.58;
                c+=half3(.088,.21,.268)*rim*rim*(.21+cool);
                c+=half3(.13,.21,.25)*bell((n.x-.38)*9.)*saturate(-n.z);
                if(abs(i.data.x-4.)<.5)c=tint*(1.07+.4*max(0.,dot(n,view)));
                half under=1.-.86*smoothstep(19.,81.,-i.p.y);
                half depth=.59*smoothstep(130.,250.,i.p.z);
                return lerp(c,half3(.018,.069,.103),depth)*under;
            }

            half3 Emission(Vary i)
            {
                float2 coord=i.data.zw;
                float r2=dot(coord,coord);
                float mode=round(i.data.x);
                half b=.24*exp2(-9*r2)+.044*exp2(-4.5*r2);
                if(mode==6)
                {
                    float r=sqrt(r2);
                    float2 h=coord-float2(-.32,.54);
                    b=.44*bell((r-.87)*16)*(.6+.4*coord.y)+.99*exp2(-49*dot(h,h))+.046*bell(r);
                }
                if(mode==8)
                {
                    float shaft=bell(coord.x*2.07)*(.84+.16*sin(17*coord.x+_Frame.x));
                    b=.44*shaft*zone(coord.y,.79,.2);
                }
                if(mode==9)
                {
                    float2 s=abs(coord);
                    b=bell(s.x*15)*bell(s.y*2)+bell(s.y*15)*bell(s.x*2.65)+.44*exp2(-12*r2);
                }
                if(mode==10)b=.57*exp2(-4*r2);
                return i.color.rgb*b*i.color.a;
            }

            half4 Frag(Vary i) : SV_Target
            {
                float mode=round(i.data.x);
                half3 color;
                UNITY_BRANCH
                if(mode<-.5)color=Backdrop(i.screen);
                else if(mode>10.5)color=Cap(i);
                else if(mode>4.5)color=Emission(i);
                else if(mode>2.5&&mode<3.5)color=Scope(i);
                else if(mode>1.5&&mode<2.5)color=Chamber(i);
                else if(mode>.5&&mode<1.5)color=Plinth(i.p,i.n,i.color.rgb);
                else color=Props(i);
                // Dampen practical lights behind the title and bottom menus.
                half shade=(.096+.904*smoothstep(90.,251.,i.screen.y))*
                    (1.-.91*smoothstep(553.,682.,i.screen.y));
                half3 ambient=mode>4.5&&mode<10.5?half3(0.,0.,0.):half3(.003,.009,.018);
                // Keep the daylight lab visible behind the ivory Home controls.
                // Preserve dark ceilings on the instruction and timed action pages.
                if(_Frame.w==0 && _Orbit.w>.5){
                    shade=.68+.32*shade;
                    ambient+=half3(.015,.086,.095);
                    if(mode<-.5)ambient+=half3(.008,.11,.105);
                }else if(_Frame.w==6||_Frame.w==7){
                    shade=.26+.74*shade;
                }
                return half4((ambient+color*shade)*(1.-.75*_Mood.z),1);
            }
            ENDHLSL
        }
    }
}
