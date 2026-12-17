Shader "AlienPet/Abyss/Skin"
{
    Properties
    {
        _Kind("Surface", Float)=0
        _Gaze("Eye movement", Vector)=(0,0,0,0)
        _PetFace("Pet, look up, focus, joyful lids", Vector)=(0,0,0,0)
        _PetMouth("Gape, smile, warmth, pucker", Vector)=(0,0,0,0)
        _Rinse("Surface moisture and glint", Vector)=(0,0,0,0)
        _ExtraEyes("Eye arrangement (inherited, three, four, five)", Float)=0
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" }
        Pass
        {
            Name "Ink and ember"
            Tags {"LightMode"="SRPDefaultUnlit"}
            Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            float _AbyssMask;
            CBUFFER_START(UnityPerMaterial)
                float _Kind;
                float _ExtraEyes;
                float4 _Rinse, _Gaze, _JawCentre, _Hue, _Kin, _Morph, _PetFace, _PetMouth;
                float _Flatten, _Opening, _Liquefy, _InkFold;
                float4x4 _ToFace;
                float4 _Species, _SatelliteA, _SatelliteB;
            CBUFFER_END
            struct V
            {
                float4 position : SV_POSITION;
                float3 n:TEXCOORD0;
                float3 p:TEXCOORD1;
                float3 w:TEXCOORD2;
                float2 uv:TEXCOORD3;
                float3 local:TEXCOORD4;
            };
            V vert(float3 p:POSITION,float3 normal:NORMAL,float2 uv:TEXCOORD0){
                V v;
                v.local=p;
                v.p=mul(_ToFace,float4(p,1)).xyz;
                v.w=TransformObjectToWorld(p);
                v.n=TransformObjectToWorldNormal(normal);
                v.position=TransformWorldToHClip(v.w);
                v.uv=uv;
                return v;
            }
            float hash(float2 uv){
                float3 seed=frac(uv.xyx*float3(123.34,234.12,386.62));
                seed+=dot(seed,seed.yzx+34.567);
                return frac((seed.x+seed.y)*seed.z);
            }
            float noise(float2 uv){
                float2 i=floor(uv),f=frac(uv);
                f=f*f*(3-2*f);
                return lerp(lerp(hash(i),hash(i+float2(1,0)),f.x),lerp(hash(i+float2(0,1)),hash(i+1),f.x),f.y);
            }
            float bell(float d){return exp(-d*d);}
            float3 glossy(float3 p,float3 n,float3 v,float2 uv,float grain){
                float3 ref=reflect(-v,n);
                float edge=1-saturate(dot(v,n));
                float upper=saturate(n.y*.75+.38);
                float cool=saturate(dot(n,normalize(float3(-.75,.85,.2))));
                float3 ocean=lerp(float3(.035,.56,.72),.94*_Hue.rgb*_Hue.rgb,_Hue.w*.94);
                float3 lamp=float3(1,.31,.046);
                float3 color=float3(.003,.003,.007)+float3(.007,.008,.021)*upper;
                // Reflected viewport and a narrow brass strip above the basin.
                float speck=grain*.04;
                float window=bell((ref.y-.64+ref.x*.32+speck)*11)*smoothstep(.04,.66,ref.z);
                float stripLight=bell((ref.x+.59+ref.y*.29+speck)*21)*saturate(ref.y*2+.38);
                float hot=bell((ref.y+.48+speck)*19)*smoothstep(-.42,.94,ref.x)*(.39+.61*bell(p.y*4.));
                float3 film=.5+.5*cos(float3(0.,2.1,4.2)+26*edge+grain*1.7+p.y*4);
                color+=ocean*(pow(cool,5)*.066+.69*window*window+.16*stripLight);
                color+=lamp*(hot*.65+.04*pow(saturate(-n.y),6));
                color+=pow(edge,3)*lerp(float3(.23,.065,.025),ocean,saturate(n.y*1.2+.4))*(.25+.48*cool);
                float filmPhase=noise(uv*float2(13,7))*.6+dot(ref,float3(.35,.62,.26));
                float3 rainbow=.5+.5*cos(float3(1.,3.15,5.25)+17*filmPhase);
                float surface=bell((p.y-.096)*11.2);
                color+=pow(edge,2)*film*float3(.021,.017,.046);
                color+=rainbow*(.006+.088*surface)*bell((filmPhase-.63)*4.5);
                color+=pow(saturate(dot(ref,normalize(float3(.6,.48,-.34)))),48)*float3(.067,.09,.18);
                color+=pow(saturate(dot(ref,normalize(float3(-.154,.855,-.4)))),120)*float3(.103,.24,.31);
                color+=pow(saturate(dot(ref,normalize(float3(-.87,.26,.33)))),148)*float3(.55,.23,.135);
                color*=.77+.32*grain;
                return color;
            }
            // A shared mapping for the pupil, the lid and light on the cheek.
            // Read facial coordinates only. Shells and arms never grow eyes.
            float2 eyeUV(float3 p){
                float x=abs(p.x);
                if(_Morph.z>.01){
                    if(_Morph.x==1.)return float2((x-.367)/.263,(p.y-.096-.51*(x-.36))/.081);
                    if(_Morph.x==2.)return float2(p.x/.318,(p.y-.129)/.278);
                    if(_Morph.x==3.)return float2((x-.355)/.237,(p.y-.104-.16*(x-.36))/.085);
                    if(_Morph.x==4.)return float2((x-.36)/.168,(p.y-.118-.12*(x-.36))/.174);
                }
                return float2((x-.383)/.212,(p.y-.099-.44*(x-.36))/.108);
            }
            float3 eye(float3 skin,float3 p,float grain){
                float2 q=eyeUV(p);
                if(_Kind>1.5) q*=float2(.87,.75);
                if(_Hue.w>.5){
                    q.y+=(_Kin.y-1.5)*q.x*.19;
                    q.y*=.72+.125*_Kin.z+.14*_Kin.w;
                    q.x*=.87+.055*_Kin.y;
                }
                float dx=q.x;
                q.y+=.113-.22*dx*dx;
                bool roundEye=_Morph.z>.01 && (_Morph.x==2.||_Morph.x==4.);
                float d;
                float2 iris;
                if(roundEye){
                    q=eyeUV(p);
                    q.y/=max(.014,1.-_Gaze.y*.994);
                    d=dot(q,q);
                    iris=(q-float2(.16*_Gaze.x,.025))*1.19;
                }else{
                    float a=abs(q.y)/max(.014,1.-_Gaze.y*.994);
                    d=dx*dx+a*(.97+.16*abs(dx));
                    iris=float2((dx+.094-_Gaze.x*sign(p.x)*.295)*1.67,q.y+.1);
                }
                float r=length(iris);
                float rim=saturate(1.1-d);
                float3 gold=float3(1,.247,.006);
                float rays=sin(atan2(iris.y,iris.x)*67+grain*.8);
                float3 amber=gold*(.055+.87*bell(r*1.24)+.032*rays+.049*grain);
                amber+=float3(.47,.29,.021)*bell((r-.25)*3.6);
                float cat=abs(iris.x)*6.55+iris.y*iris.y*1.51;
                if(_Hue.w>.5){
                    if(_Kin.z<.5)cat=dot(iris,iris)*3.85;
                    else if(_Kin.z<1.5)cat=abs(iris.x)*3.5+abs(iris.y)*1.44;
                    amber=lerp(amber,amber.grb,.23*(_Kin.z/3.));
                }
                if(_Morph.z>.01){
                    if(_Morph.x==2. || _Morph.x==4.){
                        float3 opal=lerp(_Hue.rgb,float3(.9,1,1),.37);
                        amber=opal*(.29+.81*bell((r-.56)*3)+.22*rays);
                        cat=dot(iris,iris)*4.8;
                        gold=opal;
                    }else if(_Morph.x==1.)amber=amber.bgr*1.38;
                    else if(_Morph.x==3.)cat=abs(iris.x)*1.19+abs(iris.y)*3.3;
                }

                float glint=length(iris-float2(-.17,.30));
                amber*=.03+.97*smoothstep(.78,1.11,cat);
                amber*=.094+.85*saturate(.8-iris.y*.86);
                amber+=float3(1,.89,.58)*bell(glint*13.)*2.1+float3(.08,.047,.026)*bell((.46-iris.y+.23*iris.x)*12);
                float3 ring=skin*.09+float3(.001,.0003,.0002)+float3(.05,.024,.007)*bell((d-1.48)*13);
                float3 c=lerp(skin,ring,1-smoothstep(1.1,1.6,d));
                c=lerp(c,amber*(.034+smoothstep(.0,.29,rim)),1-smoothstep(.93,1.,d));
                c+=gold*.045*bell(length(q)*.64)*(1-_Gaze.y);
                float2 cheek=float2(abs(p.x)-.607,p.y-.049);
                float distance=min(length(cheek-float2(.048,0)),min(length(cheek-float2(-.014,.037)),length(cheek+float2(.008,.048))));
                c+=float3(1,.37,.036)*(1+.22*sin(_Gaze.w*3.14)+.82*_Gaze.z)*
                    (2.9*bell(distance*80)+.24*bell(distance*33)+.027*bell(distance*9));
                if(_Hue.w>.5){
                    // A stable row of phosphorescent freckles on one temple.
                    float2 b=float2(p.x*(fmod(_Kin.x,2.)*2.-1.)-.54,p.y-.25);
                    b.y-=b.x*(floor(_Kin.x/4.)-.85)*.44;
                    float dots=bell(length(b)*47.)+bell(length(b-float2(.074,-.018))*67.);
                    if(fmod(_Kin.x,4.)>=2.)dots+=bell(length(b+float2(.072,.027))*62.);
                    c+=_Hue.rgb*dots*1.73;
                }
                return c;
            }
            // The Pet Life material shares the liquid field with the studies.
            // Its lighting is analytic. The bright bands are the ceiling panels
            // and the vertical bay lights reflected in the curved black skin.
            float3 specimen(V i,float3 n,float3 v){
                float3 r=reflect(-v,n);
                float fresnel=1.-saturate(dot(v,n));
                float rim=fresnel*fresnel;
                float3 dye=_Hue.rgb*_Hue.rgb;
                // At full closure both forms reduce to the same unmarked ink.
                float gene=1.-smoothstep(.39,.96,_InkFold);
                float3 tint=lerp(float3(.03,.82,.69),dye,_Hue.w*gene);
                float upper=saturate(.52+.48*n.y);
                float3 c=lerp(float3(.002,.003,.007),float3(.015,.024,.040),upper*upper);
                float3 sky=float3(.65,.85,1.);
                float y=r.y+.25*r.x;
                float skylight=bell((y-.73)*4.7);
                float panel=bell((y-.74)*18.)+.31*bell((y-.53)*31.);
                float overhead=(.077*skylight+.72*panel)*smoothstep(-.46,.73,-r.z);
                float key=bell((r.x+.73-.13*r.y)*15.)*smoothstep(-.26,.47,r.y);
                float side=bell((r.x-.83+.17*r.y)*18.)*bell((r.y-.13)*2.45);
                float floorGlow=bell((r.y+.66)*11.)*smoothstep(-.43,.55,r.z);
                // Softer wet film around the face keeps the reflected light
                // from reading as a second eyelid or a stripe across the smile.
                float brow=1.-smoothstep(.20,.55,i.p.y);
                float face=saturate(i.uv.x)*saturate(-i.p.z*3.)*brow*(1.-smoothstep(.48,.80,abs(i.p.x)));
                float3 lamps=sky*overhead+float3(1.,.93,.75)*key*.45+float3(.45,.91,1.)*(side*.54+floorGlow*.23);
                c+=lamps*(1.-.82*face*gene);
                float3 oil=.5+.5*cos(float3(.4,2.5,4.6)+fresnel*10.+2.*r.x);
                c+=rim*(float3(.104,.17,.22)+oil*float3(.061,.047,.092));
                // Only peripheral deposits carry a strong pigment. Their
                // coordinates move with the original density samples.
                float limb=(1.-smoothstep(.10,.54,i.uv.x))*smoothstep(.04,.49,i.uv.y);
                float phase=i.uv.y*(10.+_Kin.y)+_Kin.x;
                float bands=bell(sin(phase)*4.);
                float pigment=limb*(.028+bands*.19+.16*fresnel)*(.71+.66*_Kin.w);
                if(_Species.x>.5)pigment*=.46;
                float shoulder=smoothstep(.36,.88,n.y);
                c+=tint*(pigment*gene+rim*(.27+.26*shoulder)+.021*shoulder);
                UNITY_BRANCH
                if(_Species.z>0.){
                    // Gradients live on the deposits, so the markings stretch
                    // with the arm. Peaks above 1.5 are bioluminescent pearls.
                    float pearl=smoothstep(1.32,1.82,i.uv.y);
                    float stripe=bell((i.uv.y-.72)*23.)+bell((i.uv.y-.84)*27.);
                    float trace=(stripe*.69+.028+.13*rim)*limb;
                    float3 light=lerp(tint,float3(1.,1.,.92),.19*pearl);
                    c+=light*_Species.z*(trace+pearl*(.94+.26*rim));
                    if(_Species.x==1. && limb>.01){
                        float ring=bell((n.z+.77)*33.)+.38*bell((n.z+.57)*37.);
                        c+=light*ring*limb*_Species.z*.54;
                    }
                }
                // During a leap the cheek pigment recedes into the liquid.
                float3 wet=float3(.004,.013,.024)+tint*(.25*rim+.025);
                return c+_Liquefy*(wet+sky*.28*panel);
            }

            // Eyelids and smile stay in the skull frame. The irises remain
            // round under the lids, so blinking never squashes the pupils.
            float3 specimenEyes(float3 skin,float2 p,float pixel){
                float mature=_Morph.z;
                bool single=mature>0. && _Morph.x==2.;
                bool runner=mature>0. && _Morph.x==1.;
                bool wide=mature>0. && _Morph.x==4.;
                float shut=saturate(_Gaze.y);
                float joy=saturate(_PetFace.w);
                float focus=clamp(_PetFace.z,-1.,1.);
                float soft=saturate(joy+.45*focus+.3*_PetMouth.z);
                float rise=single?.146:.115;
                float span=single?.318:(wide?.207:(runner?.273:.244));
                float tall=single?.268:(runner?.174:.207);
                float offset=.341;
                float slant=(runner?.42:.265)+(_Kin.y-1.5)*.037;
                float satellite=0.;
                UNITY_BRANCH
                if(_ExtraEyes>.5){
                    // Fold the head into mirrored sockets and shade one lens per
                    // pixel. The boundaries run through the skin between lids.
                    float ax=abs(p.x);
                    bool triple=_ExtraEyes<1.5, five=_ExtraEyes>2.5;
                    bool royal=single && five;
                    bool high=p.y>.261;
                    bool middle=triple?high:(five && high && ax<.159);
                    // Preserve a cyclops' large central eye under its crown.
                    if(royal){
                        middle=ax<.258 && p.y<.385-.58*ax;
                        high=!middle && p.y>.194;
                        offset=high?.306:.411;
                        rise=middle?.112:(high?.357:.039);
                        span=middle?.223:(high?.126:.120);
                        tall=middle?.187:.105;
                        satellite=middle?0.:1.;
                        slant=high?-.29:.26;
                    }else{
                        // A triangular third eye, a stacked pair, or an arc
                        // of three small eyes above the main expressive pair.
                        offset=high?(five?.332:.185):.322;
                        rise=high?(middle?.421:.394):.066;
                        span=high?(triple?.159:(five?.125:.138)):(runner?.231:.211);
                        tall=high?(triple?.132:.105):(runner?.142:.159);
                        satellite=high?1.:0.;
                        slant=high?-.22:slant*.80;
                    }
                    single=middle;
                    // The little eyes lead a blink slightly, but fully close
                    // in unison when asleep. No separate animator or clock.
                    shut+=satellite*.34*shut*(1.-shut);
                }
                tall*=1.+(.14*focus-.059*mature*_Kin.z)*(1.-satellite*.49);
                float x=single?p.x:(abs(p.x)-offset);
                slant=single?0.:slant*(1.-soft);
                float2 q=float2(x/span,(p.y-rise-slant*x)/tall);
                float2 iris=q-float2(_Gaze.x*(single?1.:sign(p.x))*.34,_PetFace.y*.30);
                iris.y+=.64*slant*x/tall;
                iris.x*=span/tall;
                float size=.52+.086*focus+.058*_PetMouth.z+.079*satellite;
                iris/=size;
                float opening=lerp(-.29,.41,joy)*(1.-1.73*q.x*q.x);
                float arc=(p.y-rise)/tall-opening;
                q.y=lerp(q.y,arc,smoothstep(.06,.87,shut))/max(.095,1.-shut);
                float d=dot(q,q)+((single||wide)?.045:.36)*abs(q.y*q.x);
                float aa=clamp(pixel*(12.+5.*satellite),.052,.45);
                float3 irisColor=lerp(float3(.058,.91,.76),_Hue.rgb,.19+.2*mature);
                irisColor=lerp(irisColor,_Hue.rgb,.4*satellite);
                float3 milk=lerp(float3(.50,.79,.87),float3(.99,1.,.96),saturate(.83-.42*q.y-.27*d));
                float pupil=length(iris*float2(1.+.145*_Kin.z,.93));
                float3 ink=lerp(float3(.002,.005,.013),irisColor*.095,saturate(iris.y*-.82));
                float3 ring=lerp(irisColor,float3(.003,.059,.109),smoothstep(-.55,1.,iris.y));
                float3 lens=lerp(ink,ring,smoothstep(.62-aa,.66+aa,pupil));
                lens*=1.-.80*smoothstep(.84,1.,pupil);
                float3 color=lerp(lens,milk,smoothstep(.92-aa,.96+aa,pupil));
                // Paired catchlights point toward the same light for both eyes.
                iris.x*=single?1.:sign(p.x);
                float lensLight=1.-smoothstep(.15,.24+aa,length(iris-float2(-.23,.31)));
                color+=lensLight+float3(.62,.96,1.)*bell(length(iris-float2(.26,-.23))*8.)*.77;
                float shadow=smoothstep(1.,1.52,d);
                float3 paint=skin*lerp(.14,1.,shadow);
                paint+=irisColor*.045*bell((d-1.36)*2.2);
                paint=lerp(paint,color,1.-smoothstep(.975-aa,1.+aa,d));
                float curved=(1.-smoothstep(.06,.15+aa,abs(arc)))*(1.-smoothstep(.73,.93,abs(q.x)));
                return lerp(paint,skin+float3(.45,1.,.92)*curved*(.58+.42*joy),smoothstep(.68,.96,shut));
            }

            float3 specimenGrin(float3 skin,float2 p,float pixel){
                float gape=saturate(_PetMouth.x);
                float smile=clamp(_PetMouth.y,-1.,1.);
                float happy=max(0.,smile);
                float purse=saturate(_PetMouth.w);
                float shut=saturate(_Gaze.y)*(1.-saturate(_PetFace.w));
                bool wide=_Morph.z>.01 && _Morph.y==1.;
                bool small=_Morph.z>.01 && _Morph.y==2.;
                float width=wide?.423:(small?.291:.356);
                width=lerp(width*(1.+.174*happy),.126,purse);
                float x=abs(p.x)/width;
                float curve=saturate(1.-x*x);
                // A broad laugh extends the lower jaw first, leaving a strip
                // of cheek below even the largest iris.
                float laugh=happy*gape;
                float smirk=.052*saturate(smile*4.)*(1.-shut)*(1.-gape);
                float y=p.y+(small?.342:.275)+.052*gape+.041*laugh+(.044*smile-(.141*smile+smirk)*x*x)*(1.-purse);
                float h=.008+(.151*gape-.021*laugh+.034*purse+.014+.088*happy*(1.-shut))*curve;
                float dist=abs(y)-h;
                float mask=(1.-smoothstep(.89,1.03,x))*(1.-smoothstep(-pixel,pixel,dist));
                float3 throat=float3(.017,.0008,.006)+float3(.155,.012,.031)*saturate(-y*4.);
                float tongue=1.-smoothstep(-.01,.012,y+h*.38+.195*x*x);
                throat+=float3(.86,.102,.16)*tongue*smoothstep(.032,.142,h);
                // Two upper canines and small staggered teeth along the gum.
                // The teeth emerge with the grin and disappear during a pucker.
                float row=x*(wide?3.8:3.2);
                float depth=max(0.,h-y);
                float fang=1.-smoothstep(.0,.18,abs(x-(wide?.652:.781)));
                float extension=min(.086+.070*fang+.033*_Kin.w,h*(1.15+fang*.61));
                float upper=abs(frac(row+depth*.63)-.5)+depth*(.40/max(.002,extension));
                float lower=abs(frac(row+.5)-.5)+max(0.,h+y)*6.+.24*(1.-smoothstep(.034,.104,h));
                float teeth=1.-smoothstep(.31,.43+pixel*5.,min(upper,lower+.066));
                teeth*=smoothstep(.015,.042,h)*(1.-purse)*saturate(happy*4.5+gape)*(1.-shut);
                float3 ivory=lerp(float3(1.,.96,.82),float3(.59,.74,.72),saturate(y*8.));
                float3 lip=float3(.24,.066,.087)*bell(dist*72.)*(1.-smoothstep(.87,1.,x));
                float3 paint=lerp(skin+lip,lerp(throat,ivory,teeth),mask);
                float2 cheek=(float2(abs(p.x),p.y)-float2(small?.357:.49,-.116))*float2(5.15,11.);
                float warmth=saturate(1.-dot(cheek,cheek));
                return paint+float3(.54,.054,.033)*warmth*warmth*saturate(_PetMouth.z);
            }

            float3 specimenFace(float3 paint,float2 p,float pixel){
                // A birthmark develops from a faint trace into a distinct
                // inlay. Keep it in skull space, under the eyelids, never as
                // another eye. On multi-eyed forms move it to the temples.
                UNITY_BRANCH
                if(_Kin.w>.21 && p.y>.19){
                    float adult=smoothstep(.21,1.,_Kin.w);
                    float shape=floor(_Kin.x*.25);
                    float2 q=float2(abs(p.x),p.y);
                    q.x-=(_ExtraEyes>.5?.435:0.);
                    q.y-=(_ExtraEyes>.5?.37:(_Morph.x==2.?.52:.433));
                    q/=(_ExtraEyes>.5?.57:1.)*(.60+.40*adult);
                    float u=abs(q.x);
                    float d;
                    if(shape<.5) d=abs(u+.79*abs(q.y)-.079);
                    else if(shape<1.5) d=abs(q.y+.057-u*.72)+max(0.,u-.181);
                    else if(shape<2.5) d=abs(length(float2(u,q.y-.051))-.123)+max(0.,q.y+.017);
                    else d=abs(u-.046-.29*q.y)+max(0.,abs(q.y)-.080);
                    float weight=1.-smoothstep(.008,.021+pixel*.85,d);
                    paint+=(.105+_Hue.rgb)*adult*(.79*weight+.29*bell(d*22.));
                }
                paint=specimenGrin(paint,p,pixel);
                paint=specimenEyes(paint,p,pixel);
                // The inherited spot count and side remain readable after a dye.
                float2 b=float2(p.x*(fmod(_Kin.x,2.)*2.-1.)-.576,p.y+.071);
                b.y-=b.x*(floor(_Kin.x/4.)-.85)*.44;
                float dots=bell(length(b)*39.)+bell(length(b-float2(.065,.031))*56.);
                if(fmod(_Kin.x,4.)>=2.)dots+=bell(length(b+float2(.064,.035))*58.);
                return paint+(_Hue.rgb+.08)*dots*(1.+.17*sin(_Gaze.w*3.14)+.82*_Gaze.z);
            }
            // Negative pigment tags mark secondary skulls only. Their local
            // eyes turn with the specimen and cannot project onto other limbs.
            float3 companion(float3 paint,float4 pos,float3 objectPosition,float pixel){
                float3 q=(objectPosition-pos.xyz)/max(.001,abs(pos.w));
                if(q.z>-.20 || dot(q,q)>1.57 || pos.w==0.)return paint;
                float2 p=q.xy;
                p.y-=.079;
                float blink=1.-.88*saturate(_Gaze.y);
                float eye=pos.w<0.?0.:.39;
                float2 coord=float2(abs(p.x)-eye,p.y/blink);
                float radius=pos.w<0.?.59:.273;
                float edge=length(coord);
                float white=1.-smoothstep(radius-pixel,radius+pixel,edge);
                coord.x-=.045*_Gaze.x*sign(p.x);
                float pupil=length(coord);
                float3 iris=lerp(.006+_Hue.rgb*.23,.97,smoothstep(radius*.50,radius*.66,pupil));
                iris=lerp(iris,.006,1.-smoothstep(.29*radius,.4*radius,pupil));
                iris+=bell(length(coord/radius+float2(.15,-.25))*5.);
                paint=lerp(paint,iris,white);
                if(pos.w>0.){
                    float grin=bell((q.y+.38-.69*p.x*p.x)*24.)*(1.-smoothstep(.24,.41,abs(p.x)));
                    paint+=grin*(.54*_Hue.rgb+.36);
                }
                return paint;
            }
            float4 frag(V i):SV_Target{
                if(_AbyssMask>.5)return float4(1,1,1,1);
                float3 v=normalize(GetWorldSpaceViewDir(i.w));
                float3 n=SafeNormalize(i.n);
                n=dot(n,v)<0?-n:n;
                UNITY_BRANCH
                if(_PetFace.x>.5){
                    float3 paint=specimen(i,n,v);
                    // Local coordinates follow the head even during the post-bath hop.
                    UNITY_BRANCH
                    if (_Rinse.x+_Rinse.z>0.) {
                        float rim=1.-saturate(dot(n,v));
                        float streak=saturate(1.-abs(i.p.x+.48*i.p.y-_Rinse.y)*5.);
                        float glint=saturate(dot(n,normalize(v+float3(.55,.78,-.28))));
                        float spec=glint*glint; spec*=spec; spec*=spec; spec*=spec; spec*=spec;
                        paint+=float3(.36,.90,1.)*(_Rinse.x*(.51*rim*rim+.57*spec+.015)
                            +_Rinse.z*(.48*streak*streak+.3*rim+.45*spec));
                    }
                    float face=smoothstep(.21,.62,i.uv.x)*smoothstep(.028,.305,-i.p.z)
                        *(1.-smoothstep(.05,.67,_Liquefy))*(1.-smoothstep(.04,.27,_InkFold));
                    float pixel=clamp(length(fwidth(i.p.xy))*.42,.004,.046);
                    UNITY_BRANCH
                    if(face>.001){
                        float3 features=specimenFace(paint,i.p.xy,pixel);
                        paint=lerp(paint,features,face*(1.-.47*_Flatten));
                    }
                    UNITY_BRANCH
                    if(i.uv.x<-.2 && _Species.z>.06){
                        float3 extra=companion(paint,_SatelliteA,i.local,2.*pixel);
                        extra=companion(extra,_SatelliteB,i.local,2.*pixel);
                        paint=lerp(paint,extra,smoothstep(.2,.62,-i.uv.x)*(1.-smoothstep(.01,.36,_Liquefy)));
                    }
                    return float4(max(paint,0.),1.);
                }
                float2 uv=_Kind<.5 ? i.uv : lerp(i.w.xy*.36+i.w.z*.18, i.p.xy*.41+i.p.z*.1,i.uv.x)+.5;
                float grain=noise(uv*float2(310,141))*.55+noise(uv*float2(125,66))*.45;
                float3 c=glossy(i.w,n,v,uv,grain);
                float3 flame=float3(1,.258,.035);
                float flow=noise(float2(uv.x*24,uv.y*7))*.47+.2*grain;
                float veins=bell(sin(uv.x*48+uv.y*9+flow*5)*9);
                float3 silk=float3(.082,.05,.063);
                float striae=noise(uv*float2(133,103)+flow*3.6);
                float glint=bell((striae-.55)*5.);
                float pool=bell((i.w.y-.108)*8.2);
                float oil=noise(uv*float2(26.,8.)+9*flow*.32+uv.y*8);
                c*=.59+.32*saturate(i.w.y*4);
                c+=pool*(.018+.065*pow(saturate(oil),3))*(.5+.5*sin(float3(.1,2.15,4.32)+17.9*oil));
                c+=pool*flame*bell((i.w.x-.63)*4.)*bell((oil-.51)*12.)*.31;
                c+=silk*glint*noise(uv*float2(54.,17.)+.95*flow)*.12;
                c+=float3(.027,.017,.052)*veins*(.12+saturate(i.w.y));
                // The game player uses one field in both phases. Let facial
                // pigment recede before the surface can stretch it into a slit.
                if(_Kind>1.5){
                    float edge=1.-saturate(dot(n,v));
                    float spec=dot(reflect(-v,n),normalize(float3(-.41,.72,.55)));
                    float3 ice=lerp(float3(.16,.84,1.),_Hue.rgb,_Hue.w*.90);
                    if(_Hue.w>.5){
                        float3 light=_Hue.rgb*_Hue.rgb;
                        float ridges=bell(sin(11.*i.w.y+4.*i.w.x+1.3*oil+_Kin.x)*8.);
                        float dorsal=smoothstep(.27,.78,n.y)*(.32+.68*saturate(i.w.y-.3));
                        c+=light*(.088*dorsal+.158*pow(edge,2.8)+.081*ridges*dorsal)*(.64+.63*_Kin.w);
                    }
                    float streak=bell((n.y-.53+n.x*.24)*14)*smoothstep(-.3,.9,-n.x);
                    float3 liquid=c*.77+float3(.005,.024,.041)*saturate(n.y+.6);
                    liquid+=ice*(.38*streak+.76*pow(saturate(spec),38)+.27*pow(edge,2.8));
                    liquid+=flame*pow(saturate(dot(n,normalize(float3(.48,-.6,-.69)))),24)*.23;
                    c=lerp(c,liquid,_Liquefy);
                    if(_Liquefy>=.67)return float4(max(c,0),1);
                }
                if(_Morph.z>.01 && _Liquefy<.67){
                    float arm=(1.-smoothstep(.05,.35,i.uv.x))*smoothstep(.04,.39,i.uv.y);
                    float stripeLight=bell(sin(i.uv.y*17.+oil*.9)*4.);
                    float3 ink=_Hue.rgb*_Hue.rgb;
                    if(_Morph.x==3. && _Morph.y==3.){
                        // Overlapping chevrons follow the dome from the spine to the sides.
                        float row=(i.w.y+.37*abs(i.w.x)+.075*i.w.x*i.w.x)*2.21;
                        float seam=bell((frac(row)-.5)*18.);
                        float cap=smoothstep(1.04,1.64,i.w.y)*arm;
                        float ridge=bell((frac(row)-.62)*9.);
                        c*=1.-cap*(.42*seam+.29*saturate(.5-frac(row)));
                        c+=cap*ink*(.28*ridge+.095*pow(saturate(n.y),3.));
                    }
                    float rim=pow(1.-saturate(dot(n,v)),2.);
                    c+=ink*arm*(.064+.21*stripeLight+.26*rim)*(.54+.67*_Morph.w)*(1.-smoothstep(.08,.60,_Liquefy));
                }
                if(_Kind>.5){
                    // Pigment exists only where head droplets contribute to the surface.
                    float3 p=i.p;
                    float face=smoothstep(.21,.62,i.uv.x)*smoothstep(.028,.305,-p.z);
                    float3 paint;
                    {
                        float2 delta=(p.xy-float2(0,.021));
                        float drop=clamp(-_JawCentre.y,.2,.54);
                        float along=saturate(-delta.y/(drop+.357));
                        float x=abs(delta.x-_JawCentre.x*smoothstep(0.,.86,along)*.75);
                        float seam=smoothstep(-.036,.046,-delta.y);
                        float web=bell((x+along*.45-.49+flow*.09)*18.);
                        float fire=(.14+.82*along)*bell(x*4.4);
                        float fangZone=smoothstep(.04,.12,along)*(1.-smoothstep(.81,.95,along));
                        float gate=.006+_Opening*(.186*sin(3.14159*pow(saturate(along),.78))+.017*along);
                        float bite=1.-smoothstep(gate-.005,gate+.005,x);
                        float ring=bell((x-gate)*72.);
                        float3 lips=c*.91+flame*(.39*web*along+.075*veins+.17*fire+.65*ring*(.33+along))*
                                      saturate(1.-x*1.34)+float3(.043,.007,.009)*along;
                        float3 throat=flame*(.013+.052*grain+.8*along*along*along+.24*bell((x-gate)*34.));
                        float toothline=along*11.+(delta.x>0?.38:0.);
                        float height=.29*saturate((x-gate+.082)/.082);
                        float enamel=(1.-smoothstep(height,height+.054,abs(frac(toothline)-.5)))*
                            smoothstep(.00,.018,x-gate+.076)*fangZone*smoothstep(.18,.45,_Opening);
                        throat=lerp(throat,float3(1,.78,.44)*(.75+.73*height),enamel);
                        float3 chin=lerp(lips,throat,bite);
                        paint=lerp(c,chin,seam*smoothstep(.0,.44,i.uv.y+.18));
                        if(_Morph.z>.01 && _Morph.y>0.){
                            // Heavy jaws are horizontal. The bell carries a tiny beak.
                            float width=_Morph.y==1.?.52:(_Morph.y==2.?.183:.35);
                            float f=abs(p.x)/width;
                            float y=p.y+.296-.116*f*f;
                            float gape=(_Morph.y==1.?.051+.132*_Opening:.032+.058*_Opening)*saturate(1.-f*f);
                            float dist=abs(y)-gape;
                            float glimmer=bell(dist*36.)*.27;
                            float grin=(1.-smoothstep(-.009,.008,dist))*(1.-smoothstep(.91,1.,f));
                            float3 inside=flame*(.012+.17*bell((y+.088)*16.));
                            if(_Morph.y==1.){
                                float tooth=abs(frac(p.x*9.+step(y,0.)*.48)-.5);
                                float fangs=(1.-smoothstep(-.015,.03,tooth-(.42+dist*4.4)))*smoothstep(.0,.036,gape);
                                inside=lerp(inside,float3(1.,.77,.43),fangs);
                            }
                            paint=lerp(c,inside,grin)+flame*glimmer*saturate(1.2-f);
                        }
                    }
                    paint=eye(paint,p,grain);
                    if(_Kind>1.5){
                        face*=1.-smoothstep(.05,.67,_Liquefy);
                        float2 eyePos=eyeUV(p);
                        float3 aura=(_Morph.z>.01 && (_Morph.x==1.||_Morph.x==2.||_Morph.x==4.))?_Hue.rgb:float3(.9,.30,.016);
                        paint+=aura*bell(length(eyePos)*.91)*(1.-_Gaze.y)*.28;
                    }
                    c=lerp(c,paint,face*(1.-.47*_Flatten));
                }
                return float4(max(c,0),1);
            }
            ENDHLSL
        }
    }
}
