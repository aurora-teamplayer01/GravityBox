using UnityEngine;
using static UnityEngine.Mathf;

namespace AlienPet.Abyss
{
    internal sealed partial class HybridSkin
    {
        // Alien Pet's first silhouette is a low, scalloped puddle. There is no
        // separate head or jaw. These are the same 32 rest sites as the later
        // forms, reshaped into a pool, a soft mantle and a tapering dome.
        void SeedHatchling(){
            for(int i=0;i<8;i++){
                float a=i*PI/4+.13f;
                float w=.66f+.10f*Cos(3*a-.34f)+.038f*Sin(5*a);
                rest[i]=new Vector3(w*Sin(a),.196f+.048f*Cos(3*a),.022f-.94f*w*Cos(a));
            }
            rest[8]=new(-.21f,.18f,.15f);
            rest[9]=new(.17f,.17f,-.14f);
            for(int i=10;i<16;i++){
                float a=(i-10)*PI/3+.3f;
                rest[i]=new Vector3(.55f*Sin(a),.44f+.068f*Sin(2*a),-.49f*Cos(a));
            }
            // Upper sites are local to the eyes so they can follow a gesture
            // while the footprint remains attached to its support.
            void Pair(int i,float x,float y,float z){
                rest[i]=new Vector3(-x,y,z);
                rest[i+1]=new Vector3(x,y,z);
            }
            Pair(16,.39f,-.086f,.086f);
            Pair(18,.125f,.232f,.012f);
            Pair(20,.18f,.018f,.326f);
            Pair(22,.26f,.016f,-.278f);
            Pair(24,.145f,.145f,-.21f);
            Pair(26,.35f,-.164f,-.233f);
            Pair(28,.145f,-.188f,-.345f);
            Pair(30,.164f,-.341f,-.288f);
        }

        void BuildHatchling(float t,float flow,float film,TissuePose soft,float breath,float look){
            if(crown.gameObject.activeSelf)crown.gameObject.SetActive(false);
            float size=fit*1.12f;
            float fold=Clamp01(PetGesture.w);
            float gather=SmoothStep(0,1,InverseLerp(.08f,.93f,flow));
            float height=(yearling?.976f:.776f)+.025f*breath-.092f*c.Power+PetSkull.y+soft.Head.y;
            float x=.028f*Sin(t*1.28f)+lean+.06f*look+PetSkull.x+soft.Head.x-.74f*Sin(soft.GroundRoll*Deg2Rad);
            var head=new Vector3(x,height,-.09f-Reach+soft.Head.z);
            var rot=Quaternion.Euler(5+PetSkull.z+soft.Head.y*22,-9*look,
                PetSkull.w+soft.GroundRoll-soft.Head.x*28+1.8f*Cos(t));
            var press=Quaternion.Inverse(rot)*soft.Pressure;
            var face=Vector3.Lerp(head*size,c.Center,gather);
            for(int i=0;i<32;i++){
                var p=rest[i];
                Vector3 r;
                if(i<16){
                    float lag=p.y/.776f;
                    float wave=Sin(t*2.1f-i*2.4f);
                    p.x*=1+PetTorso.z+.035f*wave+Coil*.13f;
                    p.z*=1+.023f*breath+Coil*.11f;
                    p.x+=lag*(head.x*.57f+PetTorso.w*.43f);
                    p.z+=lag*head.z;
                    p.y*=1+lag*(height-.776f)+.10f*wave;
                    if(yearling){
                        // Lift the upper mantle, retaining the scalloped puddle
                        // around the foot and two chubby lobes on the front.
                        p.x*=i<8?.87f:.91f;
                        if(i>=10)p.y+=.077f;
                        if(i==1||i==7){p.x*=1.17f;p.z-=.165f;p.y+=.066f;}
                    }
                    if(soft.Active)p=soft.Pad(p);
                    p=Vector3.Lerp(p*size,c.Center*.74f,gather);
                    r=i<8?new Vector3(.77f,.48f,.752f):i<10?new Vector3(.88f,.58f,.8f):new Vector3(.796f,.68f,.729f);
                    if(i>=10)r*=1+.14f*PetTorso.x;
                }else{
                    if(press.sqrMagnitude>.0001f)p=TissuePose.Dent(p,press);
                    p.x*=1+.018f*breath;
                    if(i==26||i==27)p.x*=(yearling?1.13f:1)+.15f*PetTorso.y;
                    if(i>=28)p.y-=.048f*PetMouth.x;
                    p=face+rot*p*(size*(1-.32f*gather));
                    r=Anatomy.Size(i,0);
                }
                r*=size;
                if(fold>0){
                    p=Vector3.Lerp(p,FoldSite(i)*size,fold);
                    r=Vector3.Lerp(r,Vector3.one*(.32f*size),fold);
                }
                InkSite(i,p);
                field.Add(p,r,1-film,Anatomy.Pigment(i));
            }
            // A pair of thin liquid tips grow out of the crown. Withdraw
            // the tips into the dome before the solver takes over in flight.
            float extend=(1-SmoothStep(0,1,Max(flow/.38f,fold/.34f)))*(.41f+.59f*fanSpace);
            if(extend>.02f)Feelers(t,face,rot,size,extend,soft);

            FaceOrigin=face;
            FaceRotation=rot;
            FaceScale=Vector3.one*size;
            MouthLocal=face+rot*new Vector3(0,(yearling?-.329f:-.29f)-.035f*PetMouth.x,-.67f)*size;
            ink.SetMatrix("_ToFace",Matrix4x4.TRS(face,rot,FaceScale).inverse);
            ink.SetVector(FaceId,PetFace);
            ink.SetVector(MouthId,PetMouth);
            ink.SetVector("_Gaze",new Vector4(c.Look,ClosedEyes,c.Power,t));
        }

        void Feelers(float t,Vector3 head,Quaternion rot,float size,float extend,TissuePose soft){
            float alert=Clamp(PetGesture.x*.48f+PetGesture.z*.52f+soft.Fringe.y*.3f,-1,1);
            float sway=.105f*PetGesture.y+.096f*soft.Fringe.x;
            for(int side=-1;side<=1;side+=2){
                float flick=.083f*Sin(t*2.7f+side)+.038f*Sin(t*4.3f+side*2.7f);
                var start=new Vector3(side*.25f,.28f,-.024f);
                var arc=new Vector3(sway+side*(.07f+flick),1.06f+.14f*alert,.07f);
                var tip=new Vector3(sway+side*(.49f+flick),.793f+.046f*side+.145f*alert+.64f*flick,.01f);
                if(yearling){
                    // Two supple fin buds foreshadow the next molt. No new
                    // rigid bodies. Like the feelers these fold before flight.
                    float flap=.075f*Sin(t*3.3f+side*.4f)+.15f*alert;
                    for(int k=0;k<6;k++){
                        float f=k*.2f;
                        var sprout=new Vector3(side*(.45f+f*.45f),
                            .08f+f*(.32f+flap)-.069f*Sin(f*PI),.12f+.07f*f);
                        float r=Lerp(.274f,.129f,f);
                        field.Add(head+rot*sprout*size,new Vector3(r,r*.87f,.152f)*size,
                            1.15f*extend,Vector2.zero);
                    }
                    tip.y+=.059f;
                    tip.x+=side*.056f;
                }
                for(int i=0;i<=13;i++){
                    float u=i/13f;
                    var p=Vector3.Lerp(Vector3.Lerp(start,arc,u),Vector3.Lerp(arc,tip,u),u);
                    // Thin tips like the Play menu. Keep the kernel supported
                    // even when a low shelf and mobile grid coincide.
                    float r=Max(Lerp(.14f,.082f,u)*size,1.35f*field.Cell);
                    if(yearling && i==13)r=.158f*size;
                    field.Add(head+rot*Vector3.Lerp(start,p,extend)*size,Vector3.one*r,1.22f*extend,Vector2.zero);
                }
            }
        }
    }
}
