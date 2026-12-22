// Shared by every Pet Life body, even when the pose melts back into
// droplets. GlassDepth/B creature.mat parameters drive analytic room lights
// here because the pet rooms have no directional light or reflection probe.
float3 classicInk(V i,float3 n,float3 v,float pixel){
    float3 r=reflect(-v,n);
    float rim=1.-saturate(dot(n,v));
    float top=saturate(.53+.47*n.y);
    float3 wet=_BaseColor.rgb*(1.-_BaseMetallic)*(.35+.65*top)
        +lerp(float3(.002,.003,.004),float3(.015,.019,.022),top*top);
    float3 sky=float3(.68,.84,1.);
    float3 key=float3(1.,.93,.79);
    float lobe=saturate(dot(r,normalize(float3(.25,.78,-.68))));
    float light=lobe*lobe; light*=light; light*=light; light*=light;
    float pin=light*light; pin*=pin;
    pin=lerp(pin,pin*pin,_BaseSmoothness);
    float width=4.+7.*_BaseSmoothness;
    float panel=bell((r.y+.24*r.x-.73)*width)*smoothstep(-.48,.78,-r.z);
    float strip=bell((r.x+.71-.12*r.y)*(width+1.))*smoothstep(-.51,.38,r.y);
    float side=bell((r.x-.82+.14*r.y)*width)*bell((r.y-.13)*2.45);
    float lower=bell((r.y+.57)*8.)*smoothstep(-.65,.78,r.z);
    wet+=sky*(.086*panel+.122*strip+.084*side+.041*lower+rim*rim*.098);
    wet+=key*(.083*light+(.68+.72*_BaseMetallic)*pin);
    // Marks catch a little light on the same black surface. Avoid washing
    // the animal in a new species hue or changing it at shell closure.
    if(_Classic>1.5){
        float tip=smoothstep(.728,.855,i.p.y);
        float bud=smoothstep(.69,.925,abs(i.p.x))*smoothstep(.086,.31,i.p.y);
        float mask=1.-smoothstep(.02,.39,max(_Liquefy,_InkFold));
        wet+=float3(.022,.50,.41)*(tip+bud*.63)*mask;
    }
    if(_Classic<.5){
        float mask=(1.-smoothstep(.06,.61,_Liquefy))*(1.-smoothstep(.04,.46,_InkFold));
        // The pigment travels with the liquid sites. Body and face samples
        // never exceed 1, even in a crouch. Keep the room reflections intact.
        float3 tint=_PetAccent.rgb*_PetAccent.rgb;
        float tip=smoothstep(1.16,1.90,i.uv.y);
        wet+=tint*tip*(.32+.32*top+.13*rim)*mask;
        if(_CareMark.x>.5){
            float d=careDistance(i.p.xy);
            float aa=max(pixel,.007);
            float visible=max(smoothstep(.50,.64,abs(i.p.x)),smoothstep(.29,.417,i.p.y));
            float mark=(1.-smoothstep(-aa,aa,d))*smoothstep(.28,.73,i.uv.x)*visible;
            float temple=smoothstep(.22,.54,abs(i.p.x));
            wet+=mark*(.014+.20*tint)*(.55+.45*_CareMark.y)*mask*temple;
        }
    }
    return wet;
}

float3 classicFace(float3 paint,V i,float pixel){
    float visibility=smoothstep(.12,.36,-i.p.z)*(1.-smoothstep(.05,.63,_Liquefy))
        *(1.-smoothstep(.03,.27,_InkFold))*(1.-.47*_Flatten);
    if(visibility<.001)return paint;
    float2 p=i.p.xy;
    float joy=saturate(_PetFace.w);
    float sad=saturate(-_PetMouth.y);
    float gape=saturate(_PetMouth.x);
    float surprise=saturate(gape*_PetMouth.w);
    float shut=saturate(_Gaze.y);
    float closed=smoothstep(.73,.96,shut);
    float3 outline=float3(.005,.006,.009);
    float3 white=float3(.96,.96,.92);
    float3 color=paint;

    // Preserve the release eye proportions (7.1:9.2, centres 21.6 apart).
    // The lid droops at the outer corner and curls up during a joyful blink.
    float side=sign(p.x);
    float2 q=p-float2(side*.279,.033);
    float sprout=step(1.5,_Classic);
    float width=.184+.035*surprise+.014*sprout;
    float height=width*1.296;
    float aa=max(.006,pixel);
    float lid=height*(1.05-1.65*shut-.41*sad-.36*sad*side*q.x/width);
    float d=max(length(q*float2(1.,.772))-width,q.y-lid);
    float arc=q.y-(.051-2.64*q.x*q.x)*(2.*joy-1.);
    float slit=length(float2(max(0.,abs(q.x)-width*.94),arc))-.029-.015*joy;
    d=lerp(d,slit,closed);
    float sclera=1.-smoothstep(-aa,aa,d);
    float rim=1.-smoothstep(.032-aa,.032+aa,d);
    float2 pupil=q-float2(_Gaze.x*.077-side*.009,_PetFace.y*.09-.012);
    float radius=width*(.52-.16*surprise+.031*_PetFace.z);
    float dark=1.-smoothstep(radius-aa,radius+aa,length(pupil));
    float shine=length(pupil-float2(-.35,.35)*radius);
    float glint=1.-smoothstep(.30*radius-aa,.30*radius+aa,shine);
    float3 iris=outline;
    if(_Classic>1.5){
        float edge=smoothstep(.38,.94,length(pupil)/radius);
        iris+=float3(.006,.37,.31)*edge*(1.-smoothstep(-.6,1.,pupil.y/radius));
        glint=max(glint,(1.-smoothstep(.13*radius-aa,.13*radius+aa,length(pupil+float2(-.41,.23)*radius))));
        float cheek=length((q+float2(-side*.104,.264))*float2(1.,2.));
        color+=float3(.38,.043,.035)*(.46+.54*_PetMouth.z)*bell(cheek*9.);
    }
    float3 eye=lerp(white,lerp(iris,white,glint),dark*(1.-closed));
    color=lerp(lerp(color,outline,rim),eye,sclera);

    // The release has no fixed grin. The little mouth appears only when it
    // actually tastes something, sings, protests or breaks into a smile.
    float smile=_PetMouth.y+sprout*.245*smoothstep(.01,.30,_PetMouth.y);
    float open=smoothstep(.095,.31,gape);
    float expressive=max(open,smoothstep(.36-.18*sprout,.66-.23*sprout,abs(smile)));
    if(expressive>.001){
        float2 lip=p+float2(0.,.29+.039*sprout+.035*gape);
        float w=lerp(.144+.079*abs(smile),.113,_PetMouth.w);
        float h=.019+.115*gape;
        lip.y-=smile*.057*min(1.,lip.x*lip.x/(w*w));
        float mouth=(length(float2(lip.x*(h/w),lip.y))-h);
        float tongue=1.-smoothstep(.079-aa,.079+aa,length(lip+float2(.016,h)));
        float3 inside=lerp(float3(.032,.002,.009)+sprout*float3(.09,.008,.015)*(1.-open),float3(.91,.166,.238),tongue*open);
        if(_Classic>1.5){
            float tooth=max(abs(abs(lip.x)-.088)+(.033-lip.y)*.42-.03,lip.y-.055);
            inside=lerp(inside,white,(1.-smoothstep(-aa,aa,tooth))*smoothstep(.38,.7,gape));
        }
        color=lerp(color,lerp(outline,inside,1.-smoothstep(-.009-aa,-.009+aa,mouth)),
            expressive*(1.-smoothstep(.012-aa,.012+aa,mouth)));
    }
    return lerp(paint,color,visibility);
}
