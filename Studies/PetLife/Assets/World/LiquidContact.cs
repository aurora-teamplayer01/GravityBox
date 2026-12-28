using UnityEngine;
using static UnityEngine.Mathf;

namespace AlienPet.Abyss
{
    // Render state, in local support space. No change to the 32 simulated
    // droplets, surface grips or input targets. The desktop study can compare
    // compact lobes, while the game always uses the broad liquid footprint.
    internal struct WetContact
    {
        internal bool Enabled;
        internal float Ground, Load, Tension;
        internal Vector3 Trail;
        internal bool Compact {get;set;}
        internal bool Active=>Enabled && Ground>.001f;
        internal static WetContact Rest=>new WetContact{Enabled=true,Ground=1};
    }

    internal sealed partial class HybridSkin
    {
        internal WetContact Wet;
        internal SpeciesBody Outline=>plan?.monster;
        static readonly int ElasticContact=Shader.PropertyToID("_ElasticContact");
        float previousTension;

        partial void GlassContact(float dt){
            // The local up axis has already followed the actual wall or floor.
            // Retract on release and before the folded pose enters a gap.
            float last=Wet.Ground;
            Wet=default;
            if(!c.Game || Outline==null || !plan.dna.PlayCoat || classic || yearling ||
               c.Grips<2 || !c.SettledFrame || Confined || c.Game.Slime.Flying ||
               c.Game.Matter.EscapedCount>0 || Liquid>=.28f)return;
            float room=SmoothStep(0,1,InverseLerp(.86f,1,Min(fit,fanSpace)));
            float amount=room*(1-SmoothStep(0,1,Liquid/.28f));
            Wet=new WetContact{
                Enabled=true,Ground=Min(amount,last+dt*10f),
                Load=Clamp(c.Compression*.46f+c.Power*.28f,0,.86f)
            };
        }

        partial void SettleBody(SpeciesBody form,ref float lift){
            if(form!=null)lift-=form.Settling(Wet);
        }

        partial void AuditSole();
        partial void DrawSole(){
            float tension=Wet.Active?Wet.Tension:0;
            if(previousTension!=tension){
                ink.SetFloat(ElasticContact,tension);
                previousTension=tension;
            }
            AuditSole();
            if(!classic&&!yearling)Outline?.WetFoot(Wet);
        }
    }

    internal sealed partial class SpeciesBody
    {
        internal float Settling(WetContact state){
            FloorDrop=0;
            if(!floats || !state.Active || !d.PlayCoat)return 0;
            float amount=species switch{1=>.219f,2=>.378f,6=>.191f,9=>.296f,11=>.379f,_=>0};
            FloorDrop=amount*growth*state.Ground*(!state.Compact?1f:.094f);
            return FloorDrop;
        }
        WetContact wet;
        internal readonly Vector4[] skids=new Vector4[4];
        internal int prints;
        float press, pool, ripple;

        // The contact layer has a vertical falloff, not a second opaque mesh.
        // Deposit in the same field *before* extraction. The renderer already
        // clips this field against the deck, including both hands and digits.
        Vector3 gather;
        void Drop(Vector3 at,float rx,float ry,float rz,float amount=1, float tint=.105f){
            float contact=wet.Ground, force=mass*amount*SmoothStep(0,1,Min(1,contact*3.1f));
            if(force<=.0001f)return;
            // Draw material *up into* the body before taking it out of the
            // field. This also keeps feet from becoming flat disks midair.
            float air=1-contact;
            float gain=(1+.145f*press)*(1-air*.40f);
            float weight=Clamp01((.59f-at.y)*2);
            float trailing=Clamp01(Vector3.Dot(at,wet.Trail)*4);
            at+=wet.Trail*weight*(.74f+1.47f*trailing);
            at.y*=1-.10f*press;
            at=Vector3.Lerp(at,gather,air*.91f);
            at=tissue.Pad(at);
            field.Add(at*size,new Vector3(rx*gain,ry*(1-.18f*air),rz*(1+.082f*press-.43f*air))*(1.77f*size),
                      1.63f*force,new Vector2(0,tint));
        }

        // Juvenile mantle. Soft shoulders feed staggered lobes. The rear is
        // deep, the front has a small off-centre notch like the birth shape.
        void Sole(float x,float z,float width,float depth,float height,int n,float phi=0){
            Vector3 foot=new(x,0,z);
            float w=width*pool, h=Max(.18f,height)*(1+.085f*press)*(!wet.Compact?1f:.92f), r=depth*pool;
            if(!floats || d.Stage==1)gather=foot+Vector3.up*(height*1.29f);
            bool deep=!wet.Compact;
            if(prints<4)skids[prints++]=new Vector4((x+wet.Trail.x)*size,(z+wet.Trail.z)*size,w*size,r*size);
            float chin=deep?.807f:.91f;
            Drop(foot+new Vector3(w*.048f,h*chin,r*.087f),w*.567f,h*(deep?.906f:1.17f),r*.622f);
            Drop(foot+new Vector3(-w*.102f,h*.50f,-r*.044f),w*.695f,h*.604f,r*.606f);
            float swing=phi+.041f*Sin(.88f*ripple+x);
            for(int i=0;i<n;i++){
                float a=swing+(.51f+i+.092f*Sin(3.4f*i+side))*2*PI/n;
                float t=ripple-i*2.25f+side+.32f*x;
                float front=Max(0,Cos(a));
                float variation=.075f*Sin(a*3-.33f)+.075f*Sin(t)+.021f*Sin(t*1.81f);
                float margin=(deep?.757f:.632f)+variation;
                float curve=.389f+.057f*Cos(i*2.67f+.29f+side)+.038f*Sin(t+.19f);
                float fat=deep?.487f:.675f;
                float y=.28f+variation*.18f+.073f*Cos(t)+.081f*front;
                Vector3 delta=new(Sin(a)*w,0,-Cos(a)*r);
                Vector3 point=foot+delta*margin+Vector3.up*h*y;
                Drop(point,Max(.134f,curve*w),Max(.112f,h*fat*(.92f+variation)),Max(.149f,curve*r));
                if((deep && i%2==0) || (!deep && (i==0||i==n-1) && width>.78f)){
                    // A fine meniscus only on lobes that touch first.
                    Vector3 tip=foot+delta*(margin+(deep?.305f:.206f))+Vector3.up*(.064f+.018f*Sin(t));
                    Drop(tip,Max(.166f,.28f*w),Max(.115f,.407f*h),Max(.169f,.305f*r));
                }
            }
        }

        // Connect a hovering body to its puddle along the natural centre of
        // gravity. The upper edge moves with the body's tissue. The lower edge
        // follows the previous stride instead of bobbing up and down.
        void Flow(Vector3 start,Vector3 end,float radius,float curve){
            start=tissue.Flex(start,head);
            const int count=7;
            for(int i=0;i<=count;i++){
                float u=i/(float)count;
                var p=Vector3.Lerp(start,end,u);
                p.x+=Sin(PI*u)*(curve+.056f*Sin(ripple-.92f*u));
                p.z+=.071f*Sin(PI*u);
                float r=radius*(1.07f-.32f*Sin(PI*u)+.18f*u);
                Drop(p,r,Max(r,.169f),r*.91f);
            }
        }

        void KrakenSoles(){
            int n=d.Stage<4?4:d.Stage<7?6:(branch==1?8:6);
            for(int j=0;j<n;j++){
                float a=2*PI*(j+.45f)/n+.12f*bend;
                if(d.Stage>=4 && Abs(Sin(a))>.8f && branch!=1)continue;
                float length=(1.31f+.2f*span+.13f*Sin(3*time+1.7f*j))*growth;
                float x=Sin(a)*length,z=Cos(a)*.79f*length;
                gather=new Vector3(x*.84f,.164f,z*.84f);
                Drop(new Vector3(x*.82f,.093f,z*.82f),.388f*growth*pool,.172f,.394f*growth*pool);
                Drop(new Vector3(x*.984f,.056f,z*.984f),.29f*growth*pool,.121f,.325f*growth*pool);
            }
        }
        internal void WetFoot(WetContact state){
            prints=0;
            if(!state.Active || !d.PlayCoat || close>.20f || fold>.64f || mass<=0)return;
            wet=state;
            press=Clamp(wet.Load+tissue.Compress*.56f,-.23f,1);
            pool=!wet.Compact?1.058f:.906f;
            ripple=time*2.34f+.85f*side;
            float k=growth, s=-handed;
            bool broad=!wet.Compact;
            gather=head+new Vector3(0,-.15f,.16f);
            if(d.Stage==1){
                Sole(0,-.02f,.94f,.88f,.285f,6,.31f);
                return;
            }
            switch(species){
                case 0: // Titan: a planted fist spreads. A raised fist leaves the deck.
                    Sole(0,-.09f,1.06f*k,1.03f*k,.301f*k,6,.15f);
                    for(int j=-1;j<=1;j+=2){
                        float push=branch==0 && j==handed?season:0;
                        if(push>.30f)continue;
                        float x=j*k*(1.27f+.07f*flare+.14f*span-.15f*push);
                        Sole(.978f*x,-.803f-.17f*push,.81f*k,.931f*k,.256f*k,5,.27f*j);
                    }
                    break;
                case 1: // Leviathan: let the low bend of its body pour back.
                    float bx=(d.Hybrid==0?.44f:.069f*k)*s;
                    if(d.Hybrid!=0)
                        Flow(head+new Vector3(.47f*s,-.33f,.29f),new Vector3(bx,.19f,0),.203f*k,.061f*s);
                    Sole(bx,.0f,1.032f*k,.741f*k,.27f*k,6,.15f);
                    Drop(new Vector3(bx+.76f*s*k,.11f,-.12f),.424f*k,.173f,.326f*k);
                    Drop(new Vector3(bx+1.074f*s*k,.064f,-.26f),.275f*k,.105f,.219f*k);
                    break;
                case 2: // Eclipse: hold a waist beneath the crescent.
                    float ex=(.18f*handed+.07f*side)*k;
                    Flow(head+new Vector3(sway,-.515f*k,.12f),new Vector3(ex,.12f,.08f),.158f*k,.154f*handed);
                    Sole(ex,.08f,(broad?1.02f:.801f)*k,.782f*k,.233f*k,5,.34f);
                    Drop(new Vector3(ex-.549f*k*handed,.09f,-.134f),.391f*k,.138f,.392f*k);
                    break;
                case 3: // Kraken: sticky web beneath the grounded tentacles.
                    Sole(0,.092f,.924f*k,.852f*k,.325f*k,5,.126f);
                    KrakenSoles();
                    break;
                case 4: // Mantis: keep the negative space between the legs.
                    for(int j=-1;j<=1;j+=2){
                        float x=(1.34f-.30f*Tilt)*j*k;
                        Sole(x,-.04f*k,.483f*k,.691f*k,.226f*k,4,.28f*j);
                        Drop(new Vector3(x-.204f*j*k,.092f,-.437f*k),.247f*k,.132f,.304f*k);
                        Drop(new Vector3(x-.34f*j*k,.082f,-.55f*k),.19f*k,.125f,.25f*k,1.0f,1.838f);
                    }
                    if(broad){
                        Flow(new Vector3(sway,.67f*k,.18f),new Vector3(0,.2f,.11f),.26f*k,.056f);
                        Sole(0,.09f,.80f*k,.71f*k,.28f*k,5,.04f);
                    }
                    break;
                case 5: // Behemoth: low, wide and weight bearing.
                    Sole(0,.08f,1.41f*k,1.18f*k,.277f*k,8,.05f);
                    for(int j=-1;j<=1;j+=2)Sole(1.21f*j*k,-.498f*k,.65f*k,.77f*k,.253f*k,4,.2f*j);
                    break;
                case 6: // Spectre: a wind-swept tail follows the floating wisps.
                    float sx=-(.53f+.48f*Tilt)*handed*k;
                    Flow(head+new Vector3(0,-.45f,.16f),new Vector3(sx,.173f,.405f),.154f*k,.316f*k*handed);
                    Sole(sx,.385f,.778f*k,.724f*k,.225f*k,5,.67f*handed);
                    Drop(new Vector3(sx-.60f*handed*k,.125f,.49f),.418f*k,.177f,.281f*k);
                    break;
                case 7: // Stag: the four limbs keep their own contacts.
                    for(int j=-1;j<=1;j+=2)for(int i=-1;i<=1;i+=2){
                        float x=(.56f+.14f*i)*j*k,z=(.28f+.69f*i)*k;
                        Sole(x,z,.438f*k,.659f*k,.223f*k,4,.301f*j);
                        Drop(new Vector3(x+.075f*j*k,.122f*k,z-.408f*k),.155f*k,.112f*k,.201f*k,1,1.768f);
                    }
                    if(broad)Sole(0,.18f,.99f*k,.93f*k,.29f*k,6);
                    break;
                case 8:Sole(0,.06f,1.302f*span*k,1.15f*k,.333f*k,6,.11f);break;
                case 9: // Manta: two converging currents swept back along the wings.
                    float tail=.292f*handed*k;
                    Flow(head+new Vector3(.022f,-.187f,.35f),new Vector3(tail,.186f,.562f),(broad?.365f:.174f)*k,-.15f*handed);
                    Sole(tail,.503f,(broad?1.193f:.911f)*k,.892f*k,.247f*k,5,.398f);
                    for(int j=-1;j<=1;j+=2){
                        float x=(broad?.691f:.542f)*j*k;
                        Drop(new Vector3(x,.14f,.133f),.418f*k,.17f,.422f*k);
                        Drop(new Vector3(x+.26f*j*k,.102f,-.057f),.257f*k,.126f,.326f*k);
                    }
                    break;
                case 10:Sole(0,.1f,1.44f*k,1.14f*k,.34f*k,5,.24f);break;
                case 11:
                    Flow(head+new Vector3(0,-.33f,.17f),new Vector3(.173f*handed,.17f,.21f),(broad?.226f:.141f)*k,.211f*handed);
                    Sole(.173f*handed,.21f,(broad?.93f:.727f)*k,.716f*k,.22f*k,5,.33f);
                    Drop(new Vector3(.564f*handed*k,.102f,.32f),.358f*k,.145f,.357f*k);
                    break;
            }
        }
    }
}
