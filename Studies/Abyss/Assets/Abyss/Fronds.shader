Shader "AlienPet/Abyss/Fronds"
{
    Properties
    {
        _LabPet ("Liquid lab specimen", Float) = 0
        _Kind ("Surface", Float) = 0
        _Age ("Maturity", Float) = 0
        _Depth ("Depth write", Float) = 1
        _Tint ("Mantle", Vector) = (0,0,0,0)
        _Vein ("Veins", Vector) = (0,0,0,0)
        _Rays ("Mature ribs", Float) = 0
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" }
        Pass
        {
            Name "Living membranes"
            Tags { "LightMode"="SRPDefaultUnlit" }
            Blend One OneMinusSrcAlpha
            ZWrite [_Depth]
            Cull Off

            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float4 _Tint, _Vein;
                float _Kind, _Age, _Depth, _Rays, _LabPet;
            CBUFFER_END
            float _AbyssMask;

            struct Vary
            {
                float4 clipPosition:SV_POSITION;
                float3 world:TEXCOORD0;
                float3 normal:TEXCOORD1;
                float2 uv:TEXCOORD2;
            };
            Vary vert(float3 p:POSITION,float3 normal:NORMAL,float2 uv:TEXCOORD0)
            {
                Vary v;
                v.world=TransformObjectToWorld(p);
                v.normal=TransformObjectToWorldNormal(normal);
                v.clipPosition=TransformWorldToHClip(v.world);
                v.uv=uv;
                return v;
            }
            float hash21(float2 p)
            {
                float3 v=frac(float3(p.xyx)*float3(.1031,.1030,.0973));
                v+=dot(v,v.yzx+33.33);
                return frac((v.x+v.y)*v.z);
            }
            float veinNoise(float2 uv)
            {
                float2 k=floor(uv);
                float2 u=frac(uv);
                u=u*u*(3.-2.*u);
                return lerp(lerp(hash21(k), hash21(k+float2(1,0)),u.x),
                            lerp(hash21(k+float2(0,1)), hash21(k+1.),u.x),u.y);
            }
            float3 varnish(float3 n,float3 view,float3 world)
            {
                float3 r=reflect(-view,n);
                float fresnel=pow(1.-saturate(dot(view,n)),3.);
                float3 dark=float3(.0022,.0037,.011);
                float3 c=dark+float3(.009,.014,.030)*saturate(n.y+.15);
                c+=float3(.009,.006,.016)*saturate(.5-n.y);
                float glow=dot(r,normalize(float3(-.62,.81,.56)));
                float soft=dot(r,normalize(float3(.34,.66,-.53)));
                float gold=dot(r,normalize(float3(.85,.21,.55)));
                c+=float3(.017,.10,.17)*smoothstep(.57,.945,glow);
                c+=float3(.30,.72,1.0)*smoothstep(.93,.997,glow);
                c+=float3(.067,.061,.18)*smoothstep(.61,.992,soft);
                c+=float3(.78,.90,1.)*smoothstep(.969,.999,soft);
                c+=float3(.17,.047,.012)*smoothstep(.79,.976,gold);
                c+=float3(.50,.33,.17)*smoothstep(.972,.994,gold);
                c+=float3(.028,.11,.16)*fresnel;
                float turquoise=exp2(-134.*pow(abs(r.y-.62+r.x*.32),2.))*smoothstep(.04,.68,r.z);
                float rim=exp2(-360.*pow(abs(r.x+.54+r.y*.31),2.))*saturate(r.y*2.+.35);
                float pin=exp2(-390.*pow(abs(r.y+.46),2.))*saturate(r.x);
                c+=float3(.03,.53,.70)*(1.33*turquoise+.52*rim)+float3(.79,.26,.033)*pin;
                float horizon=smoothstep(.34,.87,-r.y)*(1.-smoothstep(.13,.99,world.y));
                c+=horizon*float3(.105,.037,.010);
                return c;
            }
            float lumin(float2 q,float2 center)
            {
                float2 v=(q-center)*float2(3.3,1.);
                float d=length(v);
                return 3.48*exp2(-d*d*7120.)+.90*exp2(-d*d*1360.);
            }
            // Keep the narrowest luminous capillaries smaller than a pixel
            // without letting a rib vanish on thin triangles near the crest.
            float traced(float coordinate,float width)
            {
                float f=max(.0005,fwidth(coordinate));
                float t=abs(frac(coordinate+.5)-.5);
                float variance=width*width+.24*f*f;
                return exp2(-t*t/variance)*width*rsqrt(variance);
            }
            float4 membrane(Vary v,float3 n,float3 eye)
            {
                // Ribs and capillaries are evaluated in fixed fin coordinates.
                // A rippling or dragged ray carries its markings with the skin.
                float a=v.uv.x;
                float u=v.uv.y;
                float rays=_Age>6.?6.:(_Age>1.?4.:2.);
                if(_Tint.w>.5)rays=_Rays;
                float w=a*rays;
                float warp=sin(u*3.14159)*(.19*sin(7.7*a+2.7*u)-.17*sin(a*2.6+u*1.2));
                float run=w+warp;
                float ridge=abs(frac(run+.5)-.5);
                float width=.008+.013*(1.-u);
                float core=traced(run,width);
                float vein=exp2(-17.*ridge);
                float crease=cos(6.28318*run);
                float2 q=float2(run*3.65,u*6.3);
                float marble=veinNoise(q*.91)+.20*veinNoise(q*2.71);
                float network=veinNoise(q*1.74+marble*1.04);
                float bend=(marble-.61)*.08+.024*network;
                float fork=traced(run+.83*(u-.51)+bend,.008);
                float twig=traced(run-.94*(u-.36)+.056*sin(q.y*3.+a)+bend,.006);
                float strands=traced(network+marble*.39,.037);
                float alignment=saturate(abs(dot(n,eye)));
                float pulse=.88+.12*cos(_Time.y*2.3-5.5*u+w*.21);
                float lift=smoothstep(.08,.69,u);
                float mainLighting=saturate(.18+.18*crease+.46*marble+.12*alignment);
                float3 c=lerp(float3(.003,.010,.028),float3(.004,.156,.18),mainLighting*lift);
                c+=float3(.002,.011,.023)*marble;
                c+=float3(.004,.072,.093)*pow(1.-alignment,2.);
                float rayStrength=smoothstep(.08,.54,u)*(1.-smoothstep(.69,1.,u)*.69);
                float glow=vein*rayStrength;
                c+=float3(.012,.26,.28)*glow;
                c+=float3(.095,1.42,1.33)*pulse*core*rayStrength;
                c+=pulse*float3(.01,.32,.35)*(fork+.76*twig)*rayStrength*smoothstep(.22,.70,marble);
                c+=float3(.014,.097,.11)*strands*smoothstep(.32,.80,marble)*lift;
                // A thin amber reflection catches on the lower, lamp-lit edge.
                float amber=smoothstep(.60,1.,a)*smoothstep(.39,.94,u);
                c+=float3(.38,.112,.012)*amber*(.35+.58*strands+.52*vein+.56*fork);
                float dst=min(1.-u,min(a,1.-a)*1.3);
                float border=1.-smoothstep(0.,max(.003,fwidth(dst)*1.6),dst);
                float sheen=exp2(-75.*dst);
                float3 edge=lerp(float3(.28,.78,.84),float3(1.,.61,.19),smoothstep(.56,.88,a));
                if(_Tint.w>.5){
                    float3 dye=_Tint.rgb*_Tint.rgb;
                    float3 filament=_Vein.rgb*_Vein.rgb;
                    float3 jewel=lerp(dye,filament,.62*smoothstep(.44,.98,a));
                    c=float3(.004,.008,.023)+jewel*(.32*mainLighting*lift+.18*glow+.19*pow(1.-alignment,2.));
                    c+=(.13+jewel)*strands*.085*lift;
                    c+=(.095+filament)*rayStrength*pulse*(1.68*core+.41*(fork+.77*twig)*smoothstep(.25,.70,marble));
                    c+=amber*float3(.35,.10,.009)*(.34+.26*strands+.47*vein);
                    edge=.23+jewel*.80;
                    // Older membranes develop light organs on each distal rib.
                    // Ellipse sizes live in UV space so they move with the fin.
                    if(_Age>=5.){
                        float band=.815+.043*cos(a*15.5);
                        float2 pit=float2((ridge-.42)*.49,(u-band)*1.56);
                        float d=length(pit);
                        float halo=exp2(-420.*d*d);
                        float centre=exp2(-2800.*d*d);
                        float ripe=smoothstep(4.,9.,_Age)*pulse;
                        c+=ripe*(halo*filament*.66+centre*float3(1.28,.91,.58));
                        if(_Age>8.){
                            float wire=traced(u-.95+.009*sin(run*6.28),.004);
                            c+=wire*(.104+.35*jewel);
                        }
                    }
                }
                c+=edge*lift*(border*.50+.32*sheen);
                if(_Age>6.&&v.world.x<-.1){
                    float markings=lumin(v.uv,float2(.578,.711))
                                   +lumin(v.uv,float2(.603,.768))
                                   +lumin(v.uv,float2(.614,.700));
                    c+=markings*float3(1.88,.654,.064);
                }
                float opacity=saturate(.74+.18*vein+.20*border+.10*marble-.135*lift);
                return float4(c*opacity,opacity);
            }
            // Match the strip lights reflected in the liquid skull. Spines
            // carry pigment only as narrow deposits that follow their flex.
            float strip(float d){return exp(-d*d);}
            float4 inkLimbs(Vary v)
            {
                float3 n=SafeNormalize(v.normal);
                float3 eye=GetWorldSpaceNormalizeViewDir(v.world);
                float fres=1.-saturate(abs(dot(n,eye)));
                float3 r=reflect(-eye,n);
                float tilt=r.y+.25*r.x;
                float panel=(strip((tilt-.74)*13.)+.44*strip((tilt-.53)*26.))*smoothstep(-.46,.73,-r.z);
                float edge=strip((r.x+.73-.13*r.y)*11.)*smoothstep(-.26,.47,r.y);
                float side=strip((r.x-.83+.17*r.y)*14.)*strip((r.y-.13)*2.45);
                float3 coat=float3(.003,.005,.011)+float3(.011,.019,.035)*saturate(.46+.54*n.y);
                coat+=float3(.65,.85,1.)*(.82*panel+.095*strip((tilt-.73)*4.7));
                coat+=float3(1.,.93,.75)*edge*.54+float3(.45,.91,1.)*side*.48;
                bool crest=_Kind>3.5;
                float u=crest?v.uv.x:v.uv.y;
                float3 tint=_Tint.rgb*_Tint.rgb;
                float3 vein=lerp(tint,_Vein.rgb*_Vein.rgb,.28*smoothstep(.48,.99,u));
                float film=fres*fres;
                coat+=film*(float3(.10,.17,.23)+.36*vein);
                float glint=smoothstep(.36,1.,u);
                // The black infant feelers end in rounded translucent beads.
                // Later spines develop a fine hairline following the keel.
                if(crest){
                    float streak=strip(v.uv.y*9.);
                    float split=traced(u*4.2+.34*abs(v.uv.y),.034);
                    coat+=vein*(.045+.55*streak+.13*split)*smoothstep(.12,.58,u);
                    coat+=glint*glint*(.21+.37*vein)*.58;
                    // A luminous seam follows the moving keel, ending in
                    // two inlaid bands as the outer pair matures.
                    float enamel=smoothstep(6.,9.,_Age);
                    float flank=abs(v.uv.y);
                    float slash=strip((u-.74+.17*flank)*42.)+.60*strip((u-.84+.13*flank)*55.);
                    coat+=enamel*(.23+vein)*(.78*slash+.32*streak*glint+.71*smoothstep(.83,1.,u));
                }else{
                    float rim=strip((fres-.27)*6.1);
                    coat+=tint*(.035+.21*rim)*glint;
                }
                return float4(coat,1.);
            }
            float4 frag(Vary v):SV_Target
            {
                if(_AbyssMask>.5){
                    if(_Kind>2.5 && _Kind<3.5)discard;
                    return float4(1,1,1,1);
                }
                if(_LabPet>.5)return inkLimbs(v);
                if(_Kind>3.5){
                    float3 n=SafeNormalize(v.normal);
                    float3 eye=GetWorldSpaceNormalizeViewDir(v.world);
                    float fres=1.-saturate(abs(dot(n,eye)));
                    float u=v.uv.x, side=abs(v.uv.y);
                    float edge=smoothstep(.68,.98,side);
                    float quill=1.-smoothstep(.032,.095+fwidth(side),side);
                    float shell=smoothstep(.07,.56,u);
                    float3 tone=lerp(_Tint.rgb,_Vein.rgb,.62*smoothstep(.41,.99,u));
                    float3 col=float3(.004,.007,.021)+tone*(.032+.11*shell+.17*edge);
                    float light=saturate(dot(n,normalize(float3(-.36,.73,-.51))));
                    col+=float3(.38,.6,.82)*pow(light,19.);
                    col+=tone*(.72*fres*fres+.7*quill*shell+.21*edge);
                    // Bands of volcanic horn, scalloped plates, or luminous
                    // ocelli. No textures, scrolling highlights or extra pass.
                    if(_Rays<.5 || abs(_Rays-6.)<.5 || abs(_Rays-5.)<.5){
                        float ring=traced(u*6.2+side*.29,.038);
                        col*=.42+.48*ring+.39*edge;
                        col+=tone*(.55*ring+.24*edge)*shell;
                    }else if(abs(_Rays-3.)<.5 || abs(_Rays-9.)<.5){
                        float scute=traced(u*3.8+side*.48,.041);
                        col=col*(.39+.40*edge)+tone*(.57*scute+.15*side*side);
                    }else if(abs(_Rays-2.)<.5 || abs(_Rays-7.)<.5){
                        float2 spot=float2((u-.66)*7.,side*1.63);
                        float pupil=dot(spot,spot);
                        col=col*(.38+.62*smoothstep(.65,.84,pupil));
                        col+=tone*exp2(-8.*pupil)+_Vein.rgb*exp2(-9.*abs(pupil-.81));
                    }
                    col+=lerp(tone,1.,.52)*smoothstep(.78,1.,u)*1.54;
                    return float4(col,1);
                }
                if(_Kind>2.5){
                    // Additive local falloff, independent of camera bloom.
                    float d=length(v.uv-.5)*2.;
                    float3 glow=_Tint.w>.5?.43*_Tint.rgb*_Tint.rgb:float3(.008,.36,.32);
                    return float4(glow*exp2(-5.85*d)*(1.-smoothstep(.68,1.,d)),0.);
                }
                float3 eye=GetWorldSpaceNormalizeViewDir(v.world);
                float3 n=SafeNormalize(v.normal);
                if(dot(n,eye)<0)n=-n;
                if(_Kind>.5&&_Kind<1.5)return membrane(v,n,eye);
                float3 c=varnish(n,eye,v.world);
                if(_Tint.w>.5){
                    float3 dye=_Tint.rgb*_Tint.rgb;
                    c+=dye*(.016+.23*pow(1.-saturate(dot(n,eye)),3.));
                }
                if(_Kind>1.5){
                    float u=v.uv.y;
                    float fresnel=pow(1.-saturate(dot(n,eye)),1.7);
                    float phase=u*5.+_Time.y*2.5;
                    float body=smoothstep(.26,.70,u)*(.92+.08*sin(phase));
                    float inner=sin(u*15.+n.x*7.+.52*sin(n.z*19.+_Time.y*.93)+sin(phase));
                    float caustic=veinNoise(float2(v.uv.x*18.,v.uv.y*8.)+inner*.46);
                    float shine=exp2(-130.*pow(abs(caustic-.61),2.));
                    float spec=pow(saturate(dot(n,normalize(float3(-.56,.45,-.61)))),29.);
                    c*=.56;
                    c+=float3(.0,.40,.31)*body*(.35+caustic);
                    c+=float3(.14,.94,.77)*shine*smoothstep(.22,.66,u);
                    c+=float3(.13,.84,.73)*fresnel*smoothstep(.09,.36,u);
                    c+=float3(.92,1.,.97)*spec+float3(.15,1.04,.65)*smoothstep(.52,.83,u);
                    c+=float3(1.72,1.,.27)*smoothstep(.68,.92,u);
                    if(_Tint.w>.5){
                        float3 dye=_Tint.rgb*_Tint.rgb;
                        c*=.25+.75*dye;
                        c+=dye*(.76*body+.73*shine+.44*fresnel);
                        c+=float3(.94,.88,.58)*smoothstep(.71,.93,u);
                    }
                }
                return float4(c,1.);
            }
            ENDHLSL
        }
    }
}
