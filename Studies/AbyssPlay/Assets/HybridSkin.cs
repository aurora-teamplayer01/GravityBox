using UnityEngine;
using static UnityEngine.Mathf;

namespace AlienPet.Abyss
{
    // A visual state machine. The Slime solver still sees one 32-body creature.
    // Anatomy and moving ink contribute densities to ONE extraction, so there
    // is no cut, transparent duplicate face, or change to the collision mass.
    internal sealed partial class HybridSkin
    {
        readonly Cloud c;
        readonly LiquidField field;
        readonly Material ink;
        readonly Fronds fins;
        readonly ApexPlumes apex;
        readonly Transform root, crown;
        BodyPlan plan;
        readonly Shader organMaterial;
        InkArms arms;
        BranchCrest crest;
        static readonly int EyesId=Shader.PropertyToID("_ExtraEyes");
        public int Chains=>fins.Count+(apex?.Count??0);
        public Transform Root=>root;
        readonly Vector3[] rest=new Vector3[32];
        Vector3 momentum;
        float freeFlight;
        readonly Transform power;
        readonly LineRenderer finger;
        float outside;
        public Vector3 ExitOffset {get;private set;}
        int level=-1,age,launches;
        bool falling,initial=true;
        float phase,stable,lastTime,grace,fit=1,lean,fanSpace=1,ceiling;
        public float Liquid {get;private set;}
        public bool Confined {get;private set;}
        public int Vertices=>field.VertexCount;
        public int Parts=>field.Components;

        public HybridSkin(Cloud sample,Transform parent,Shader skin,Shader ornaments,bool evolved=false){
            organMaterial=ornaments;
            c=sample;
            power=c.Game?c.Game.Slime.transform.Find("Slime pull indicator/Power"):null;
            finger=c.Game?c.Game.Slime.transform.Find("Slime pull indicator/Ghost finger")?.GetComponent<LineRenderer>():null;
            root=new GameObject("COghe • living ink").transform;
            root.SetParent(parent,false);
            root.localScale=Vector3.one*Cloud.Unit;
            ink=new Material(skin){name="Ink • living and flowing"};
            ink.SetFloat("_Kind",2);
            field=new LiquidField(root,ink){Cell=.060f,CheckConnectivity=!evolved||AbyssBudget.InspectTopology};
            crown=new GameObject("Lanterns and mantle").transform;
            crown.SetParent(root,false);
            fins=new Fronds(crown,ornaments,evolved,AbyssBudget.Mobile);
            if(evolved && !AbyssBudget.Baseline)apex=new ApexPlumes(crown,ornaments);
            foreach(var t in root.GetComponentsInChildren<Transform>(true))
                t.gameObject.layer=GameSkin.LiquidLayer;
        }

        // Test the real glass above the footprint in the local support frame.
        // A cloud can remain flat long after it has cleared a slot. Only the
        // physical room, not that residual deformation, limits the resting pose.
        void MeasureRoom(float dt){
            var up=c.Rotation*Vector3.up;
            var right=c.Rotation*Vector3.right;
            float left=.25f,side=.25f;
            ceiling=.25f;
            foreach(var patch in c.Game.Surfaces){
                if(!patch || !patch.isActiveAndEnabled)continue;
                var n=patch.Normal;
                float v=Vector3.Dot(up,n),h=Vector3.Dot(right,n);
                if(v>-.85f && Abs(h)<.85f)continue;
                var obj=patch.transform;
                if(v<-.85f){
                    Vector3 p=obj.InverseTransformPoint(c.Base);
                    if(p.z>.001f && p.z<ceiling && patch.Contains(p,Confined?.030f:.026f))ceiling=p.z;
                }else{
                    Vector3 p=obj.InverseTransformPoint(c.Base+up*.056f);
                    if(p.z<0 || p.z>.09f || !patch.Contains(p,.019f))continue;
                    if(h>0)left=Min(left,p.z);else side=Min(side,p.z);
                }
            }
            Confined=ceiling<(Confined?.081f:.074f);
            float span=level>=7 && apex!=null?.104f:plan!=null?.090f:age==2?.078f:.061f;
            float limit=Clamp01(Min(left,side)/span);
            float avoid=(Max(0,span-left)-Max(0,span-side))/Cloud.Unit;
            float ease=1-Exp(-dt*22);
            fanSpace=Lerp(fanSpace,limit,ease);
            lean=Lerp(lean,Clamp(avoid*.61f,-.42f,.42f),ease);
            float desired=Clamp((ceiling-.004f)/(level>=7 && apex!=null?.175f:plan!=null?.151f:age==2?.136f:.114f),.68f,1);
            fit=Lerp(fit,desired,ease);
        }

        void Animate(float dt){
            var game=c.Game;
            var slime=game.Slime;
            float now=game.Matter.SimulationTime;
            if(initial || lastTime>now+.001f || launches>slime.Launches){
                phase=stable=Liquid=lean=0;
                fit=fanSpace=1;
                momentum=Vector3.zero;freeFlight=0;
                initial=falling=Confined=false;
                grace=.24f;launches=0;
                fins.SetStage(level);
            }
            lastTime=now;
            if(dt<=0)return;
            if(game.Owner.Completed && game.Matter.EscapedCount==32){
                // At victory only the lens follows the ink beyond the glass.
                // Move the presentation out through the actual exit before
                // unfolding it. No simulation transform is moved.
                outside+=dt;
                var door=game.Owner.Outlet;
                var away=door.forward;
                if(Vector3.Dot(away,c.Mid-door.position)<0)away=-away;
                ExitOffset=away*(.36f*SmoothStep(0,1,Clamp01(outside/.24f)));
                Confined=false;
                fit=fanSpace=1;
                lean=0;
                if(outside>.18f)phase=MoveTowards(phase,0,dt/.39f);
                Liquid=SmoothStep(0,1,phase);
                return;
            }
            outside=0;
            ExitOffset=Vector3.zero;
            MeasureRoom(dt);
            grace=Max(0,grace-dt);
            float speed=c.Velocity.magnitude;
            bool launch=slime.Launches>launches;
            momentum=launch?c.Velocity:Vector3.Lerp(momentum,c.Velocity,1-Exp(-24*dt));
            float air=slime.Flying && c.Grips<2 && game.Matter.EscapedCount==0 ? 1:0;
            freeFlight=MoveTowards(freeFlight,air,dt*(air>0?10:19));
            launches=slime.Launches;
            // The opening fall is a short performance over clear glass.
            // Keep the pet's face visible as the particle cloud rebounds.
            if(LandingPose)grace=.08f;
            if(launch)grace=0;
            bool leave=launch || slime.Flying || Confined || game.Matter.EscapedCount>0 ||
                       (grace==0 && (speed>.16f || (c.Grips<2 && speed>.075f)));
            if(leave){
                stable=0;
                falling=true;
            }else if(falling){
                bool resting=c.Grips>=2 && c.SettledFrame && speed<.080f;
                stable=resting?stable+dt:0;
                if(stable>=.105f)falling=false;
            }
            // Pulling alone is still a normal, living pose. Losing support
            // folds the fan quickly. Rebuilding the face takes a longer beat.
            phase=MoveTowards(phase,falling?1:0,dt/(falling?(Confined?.085f:.142f):.355f));
            Liquid=Lerp(phase,SmoothStep(0,1,phase),.58f);
        }

        public float ClosedEyes,Smile;
        public float? SkullLook;
        public TissuePose Tissue;
        public bool LandingPose;
        // Optional, visual-only pose from Pet Life. Neutral values leave the
        // original laboratory and all 32 physical contacts alone.
        public Vector4 PetSkull, PetTorso, PetGesture, PetFace, PetMouth;
        static readonly int RinseId=Shader.PropertyToID("_Rinse"),CareMarkId=Shader.PropertyToID("_CareMark");
        public Vector3 FaceOrigin { get; private set; }
        public void Polish(float wet,float sweep,float strength) => ink.SetVector(RinseId,new Vector4(wet,sweep,strength,0));
        public Vector3 MouthLocal { get; private set; }
        float maturity;
        public Quaternion FaceRotation { get; private set; }
        public Vector3 FaceScale { get; private set; }
        public float Coil, Reach;
        static readonly int FoldId=Shader.PropertyToID("_InkFold");
        static readonly int FaceId=Shader.PropertyToID("_PetFace"), MouthId=Shader.PropertyToID("_PetMouth");
        public Color Dye;
        Color lastTint;
        bool classic,yearling;
        static readonly int ClassicId=Shader.PropertyToID("_Classic"), CoatId=Shader.PropertyToID("_PlayCoat");
        partial void SetMatureEyes(Lineage lineage);
        partial void InkSite(int index,Vector3 point);
        partial void SettleBody(SpeciesBody form,ref float lift);
        partial void GlassContact(float dt);
        partial void DrawSole();
        public void Paint(int stage,float t,float dt,Lineage lineage=null,bool portrait=false){
            bool lab=PetFace.x>.5f;
            if(lab)ink.SetFloat(FoldId,PetGesture.w);
            fins.LabPet=lab;
            if(apex!=null)apex.LabPet=lab;
            if(level!=stage || plan?.dna!=lineage){
                classic=lineage?.Classic==true;
                // PetBody maps both first stages to growth grade zero. Only
                // the second has sprouts. The species roll stays sealed until E2.
                yearling=lineage?.PlayCoat==true && lineage.Stage==0 && !classic;
                ink.SetFloat(ClassicId,yearling?2:classic?1:0);
                ink.SetFloat(CoatId,lineage?.PlayCoat==true?1:0);
                SetMatureEyes(lineage);
                // Cache one pigment and one growth curve per viewed portrait.
                // The fourth component also drives the attachment of the tongue.
                maturity=1;
                var accent=Color.black;
                if(lineage?.PlayCoat==true && lineage.Stage>0){
                    maturity=SmoothStep(0,1,InverseLerp(0,8,lineage.Stage));
                    accent=Color.HSVToRGB(lineage.AccentDegrees/360f,.79f,.99f);
                }
                ink.SetVector("_PetAccent",new Vector4(accent.r,accent.g,accent.b,maturity));
                ink.SetVector(CareMarkId,lineage!=null && lineage.CareKind>=0
                    ?new Vector4(lineage.CareKind+1,lineage.CareBond*.01f,lineage.CareLevel(1)*.01f,.45f+.55f*stage/9f)
                    :Vector4.zero);
                level=stage;
                age=level==0?0:level<=5?1:2;
                Anatomy.Seed(rest,age);
                if(lineage!=null){
                    plan=new BodyPlan(lineage,lab);
                    if(classic||yearling)SeedHatchling();
                    else plan.Shape(rest,age);
                    fins.SetForm(lineage,plan.tint,plan.vein);
                    lastTint=Color.clear;
                    ink.SetVector("_Morph",plan.visage);
                    ink.SetVector("_Kin",new Vector4(lineage.Mark,lineage.Frame,lineage.Iris,plan.adult));
                }else if(plan!=null){
                    plan=null;
                    fins.SetForm(null,default,default);
                    ink.SetVector("_Hue",Vector4.zero);
                    ink.SetVector("_Kin",Vector4.zero);
                    ink.SetVector("_Morph",Vector4.zero);
                }
                if(plan?.monster!=null){
                    ink.SetFloat(EyesId,plan.monster.ExtraEyes);
                }else if(lab && plan!=null){
                    var o=plan.organs;
                    ink.SetFloat(EyesId,o.ExtraEyes);
                    fins.HideFeelers=!o.Feelers;
                    fins.PetSpines=o.Spines;
                    fins.PetBuild=o.Build;
                    fins.PetTails=o.Tails;
                    if(o.Arms>0)arms??=new InkArms(crown,organMaterial);
                    if(o.Antlers>0||o.Gills>0)crest??=new BranchCrest(crown,organMaterial);
                    arms?.Configure(plan);
                    crest?.Configure(plan);
                }
                fins.SetStage(level);
                apex?.Configure(plan?.monster==null?plan:null);
                ink.SetVector("_Species",Vector4.zero);
            }
            if(plan!=null){
                // Keep the player's ink independent of the inherited tip pigment.
                var baseTint=lineage.PlayCoat?new Color(.29f,.35f,.39f):plan.tint;
                var shade=Color.Lerp(baseTint,Dye,Dye.a);
                if(lastTint!=shade){
                    lastTint=shade;
                    ink.SetVector("_Hue",new Vector4(shade.r,shade.g,shade.b,1));
                    fins.Recolor(shade,plan.vein);
                    apex?.Recolor(shade);
                }
            }
            if(portrait){
                // The portrait is a presentation-only inspection, always taken
                // upright. Do not feed this neutral pose back to the physics.
                root.SetPositionAndRotation(c.Base,c.Rotation);
                Detail(0);
                field.Begin();
                float savedFit=fit, savedFan=fanSpace, savedLean=lean;
                fit=fanSpace=1;lean=0;
                BuildMonster(t,dt,0,0);
                DrawSole();
                fit=savedFit;fanSpace=savedFan;lean=savedLean;
                field.Build();
                ink.SetFloat("_Liquefy",PetGesture.w);
                return;
            }
            Animate(dt);
            GlassContact(dt);
            root.SetPositionAndRotation(c.Base+ExitOffset,c.Rotation);
            float flow=Liquid;
            float film=flow;
            Detail(flow);
            field.Begin();
            if(flow<1)BuildMonster(t,dt,flow,film);
            DrawSole();
            if(film>0)BuildInk(film);
            field.Build();
            ink.SetFloat("_Liquefy",flow);
            if(finger && finger.enabled){
                var offset=Vector3.up*(age==2?.068f:.047f);
                for(int i=0;i<finger.positionCount;i++)
                    finger.SetPosition(i,finger.GetPosition(i)+offset);
            }
            if(power && c.Game.Slime.Pulling && power.gameObject.activeSelf){
                // Clear the crest at high stages without moving the aim line.
                var view=c.Game.Owner.View;
                var here=view.WorldToScreenPoint(c.Mid);
                var label=view.WorldToScreenPoint(power.position);
                var direction=(label-here).normalized;
                float desired=(age==2?.137f:.118f)*view.pixelHeight/(2*view.orthographicSize);
                var box=GravityBox.Venom.COgheSlimeControl.Layout(Screen.safeArea).Play;
                label.x=Clamp(here.x+direction.x*desired,box.xMin+29*Screen.width/360f,box.xMax-29*Screen.width/360f);
                label.y=Clamp(here.y+direction.y*desired,box.yMin+9,box.yMax-25*Screen.width/360f);
                power.position=view.ScreenToWorldPoint(label);
            }
            if(flow>=1 && crown.gameObject.activeSelf)crown.gameObject.SetActive(false);
        }

        // A broad reconstruction kernel rounds the 4x4x4 seed lattice in
        // free flight. Return to the original support at solid contact or in
        // a slit. A tapered meniscus trails the rear surface along momentum.
        void BuildInk(float film){
            var v=Quaternion.Inverse(c.Rotation)*momentum;
            v.z=0;
            float round=freeFlight*SmoothStep(0,1,InverseLerp(.15f,1.35f,v.magnitude))*
                        SmoothStep(0,1,InverseLerp(.58f,.88f,Min(c.Radii.x,c.Radii.y)))*
                        (1-SmoothStep(0,1,InverseLerp(1.28f,1.68f,Max(c.Radii.x,c.Radii.y))));
            if(Confined || c.Game.Matter.EscapedCount>0 || round<=.001f){
                GameSkin.Deposit(c,field,film,Vector2.zero);
                return;
            }
            Vector3 dir=v.normalized;
            float radius=c.Game.Matter.Profile.SkinSupport/Cloud.Unit;
            // Keep a real contribution from each point. Relax only the cubic
            // corners in the surface samples, never the Rigidbody positions.
            float wide=1+.54f*round;
            for(int j=0;j<c.Points.Length;j++){
                var p=c.Points[j]-c.Center;
                float along=Vector3.Dot(p,dir);
                float rear=SmoothStep(0,1,InverseLerp(.06f,-.73f,along));
                var radial=p-dir*along;
                var sample=c.Center+p-round*(radial*(.245f+.26f*rear)+dir*(.145f*along+.20f*rear));
                field.Add(sample,Vector3.one*(radius*wide),film/(1+1.67f*round),Vector2.zero);
            }
            float length=1.82f*round;
            if(dir.y>.01f)length=Min(length,(c.Center.y-.12f)/dir.y);
            // Keep the tail on this side of any glass behind the launch.
            var back=c.Rotation*(-dir);
            foreach(var patch in c.Game.Surfaces){
                if(!patch || !patch.isActiveAndEnabled)continue;
                float facing=-Vector3.Dot(patch.Normal,back);
                if(facing<.2f)continue;
                float d=patch.DistanceInside(c.Mid)/facing;
                if(d<0 || d>length*Cloud.Unit+.01f)continue;
                var at=patch.transform.InverseTransformPoint(c.Mid+back*d);
                if(patch.Contains(at,.006f))length=Min(length,Max(0,(d-.007f)/Cloud.Unit));
            }
            float tail=SmoothStep(0,1,InverseLerp(.93f,1.43f,length));
            if(tail<=.001f)return;
            Vector3 side=new Vector3(-dir.y,dir.x,0);
            for(int j=0;j<=9;j++){
                float t=j/9f;
                var p=c.Center-dir*Lerp(.56f,length,t)+side*(.112f*t*t);
                var width=Lerp(.56f,.16f,t);
                field.Add(p,Vector3.one*width,film*tail*.66f,Vector2.zero);
            }
        }

        void Detail(float flow){
            if(plan==null||AbyssBudget.Baseline)return;
            // Preserve the dense sample grid for narrow passages. While
            // standing, the ribbons rather than the volume supply the detail.
            float pitch=AbyssBudget.Economy?.081f:AbyssBudget.Mobile?.074f:.068f;
            field.Cell=Lerp(pitch,.060f,SmoothStep(0,1,InverseLerp(.03f,.65f,flow)));
            if(flow>.85f)apex?.Fold();
        }

        void BuildMonster(float t,float dt,float flow,float film){
            float pull=c.Power;
            var soft=Tissue;
            // The real glass solver controls the skin entirely in flight or
            // underneath a low shelf. Never expand the shell through a wall.
            if(soft.Active&&c.Game){
                float freedom=(1-SmoothStep(0,1,InverseLerp(.03f,.55f,flow)))*
                    InverseLerp(.93f,1,fanSpace)*InverseLerp(.96f,1,fit);
                soft.Head*=freedom;soft.Fringe*=freedom;soft.Compress*=freedom;
            }
            float breath=soft.Active?soft.Breath:Sin(2.28f*t);
            float look=SkullLook??c.Look;
            if(classic||yearling){
                BuildHatchling(t,flow,film,soft,breath,look);
                return;
            }
            // The eyes stay at a fixed separation throughout the gaze and
            // crouch. They sink into the liquid before it becomes a thin sheet.
            float lift=plan?.lift??Anatomy.Lift(age);
            float fold=PetGesture.w;
            var form=plan?.monster;
            float levelLift=lift;
            SettleBody(form,ref levelLift);
            float height=levelLift+.022f*breath-.108f*pull+PetSkull.y+(form?.Hover(t)??0)+soft.Head.y;
            float sway=Sin(1.28f*t);
            float headX=(plan?.offset??0)+(age==2?.068f:.102f)+.043f*sway+.052f*look+lean+PetSkull.x+soft.Head.x;
            float bend=Sin(soft.GroundRoll*Deg2Rad)*Min(lift,1.42f);
            headX-=bend;
            float mirror=plan!=null && plan.dna.Stance==0?-1:1;
            var rot=Quaternion.Euler(-4+1.8f*Sin(t*1.45f)+PetSkull.z+soft.Head.y*22,
                (-12+6*PetFace.x)*mirror-10*look+3*sway,-3*mirror-3*look+1.8f*Cos(t)+PetSkull.w-soft.Head.x*31+soft.GroundRoll);
            float gather=SmoothStep(0,1,InverseLerp(.08f,.93f,flow));
            float size=fit*1.12f;
            var head=Vector3.Lerp(new Vector3(headX,height,(plan?.depth??-.069f)-Reach+soft.Head.z)*size,c.Center,gather);
            var press=Quaternion.Inverse(rot)*soft.Pressure;
            var proportions=plan?.face??Vector3.one;
            var scale=proportions*size;
            float mouth=age==1?.58f+.053f*Sin(3*t):.02f;
            if(plan!=null)mouth=plan.bite+.034f*Sin(3*t);
            mouth+=pull*.19f;
            float neck=height/lift;
            float mass=1-film;
            // In the nursery, anatomy replaces the generic puddle and throat.
            // The skull sites are shared. The original 32 sites reunite in the
            // egg and in flight, regardless of what the adult looks like.
            float egg=SmoothStep(0,1,InverseLerp(.40f,.86f,fold));
            if(form!=null){
                form.Draw(field,ink,head/size,rot,size,mass*(1-egg),flow,fold,fanSpace,t,PetGesture,PetTorso,Coil,soft);
                // Species replace the lower sixteen sites with custom organs.
                // Carry those colour samples on the soft core beneath the skull.
                for(int j=0;j<16;j++){
                    var anchor=Vector3.Lerp(head*.51f,soft.Pad(rest[j])*size,.64f);
                    if(egg>0){
                        var site=FoldSite(j)*size;
                        field.Add(site,Vector3.one*(.32f*size),mass*egg,Vector2.zero);
                        anchor=Vector3.Lerp(anchor,site,egg);
                    }
                    InkSite(j,anchor);
                }
            }
            for(int i=form!=null?16:0;i<32;i++){
                Vector3 p=rest[i];
                if(i<10){
                    p.x*=1+.018f*Sin(t*2.16f+i)+PetTorso.z;
                    p.x+=PetTorso.w*Clamp01(p.y/lift);
                    if(Coil>0){
                        float wave=Sin(t*7.9f+i*2.37f);
                        p.x*=1+Coil*(.19f+.13f*wave);
                        p.z*=1+Coil*(.09f+.12f*wave);
                        p.y+=Coil*.092f*(1+wave);
                    }
                    p.z*=1+.022f*Cos(t*2.11f+i);
                    if(soft.Active)p=soft.Pad(p);
                    p*=size;
                }else if(i<16){
                    p.x+=.029f*Sin(t*1.75f+p.y*3)+lean*p.y/height;
                    p.x+=PetSkull.x*Clamp01(p.y/lift)*.78f+PetTorso.w*.45f;
                    p.z-=Reach*p.y/lift;
                    if(soft.Active){
                        float w=Clamp01(p.y/lift);
                        p.x+=(soft.Head.x-bend)*w;
                        p.z+=soft.Head.z*w;
                        p=soft.Pad(p);
                    }
                    p.y*=neck;
                    p*=size;
                }else{
                    if(i<28&&press.sqrMagnitude>.0001f)p=TissuePose.Dent(p,press);
                    p.x*=1+.015f*breath;
                    if(i>=26 && i<28)p.x*=1+.102f*PetTorso.y;
                    if(i>=28){
                        p.x+=Sign(p.x)*(mouth*.037f+.023f*PetMouth.y);
                        p.y-=.067f*PetMouth.x;
                    }
                    p=head+rot*(p*size*(1-.32f*gather));
                }
                if(i<16)p=Vector3.Lerp(p,c.Center*.74f,gather);
                var r=Anatomy.Size(i,age)*size;
                if(plan!=null)r=plan.Radius(i,r);
                if(i<10)r.y*=1+.5f*gather;
                // One continuous skin. Swallowing sends a travelling volume
                // down the throat, while an evolution draws every site into one drop.
                if(i>=10&&i<16)r*=1+.14f*PetTorso.x;
                if(fold>0){
                    p=Vector3.Lerp(p,FoldSite(i)*size,fold);
                    r=Vector3.Lerp(r,Vector3.one*(.32f*size),fold);
                }
                InkSite(i,p);
                field.Add(p,r,mass,Anatomy.Pigment(i));
                // Wet the underside of a wide foot all the way into the centre.
                // A broad toe can otherwise lose contact after grid sampling.
                if(i<8 && plan!=null)
                    field.Add(Vector3.Lerp(p,c.Center*.74f*gather,.40f),r*.81f,.83f*mass*(1-fold),Vector2.zero);
            }
            if(plan!=null && form==null && flow<.80f){
                float massLeft=fold>0?1-SmoothStep(0,1,InverseLerp(.43f,.93f,fold)):1;
                plan.Sculpt(field,head,rot,size,mass*massLeft*(1-SmoothStep(0,1,flow/.80f)),flow,fanSpace,t,PetGesture);
            }
            if(flow<.51f){
                for(int j=28;j<=30;j+=2){
                    var center=(rest[j]+rest[j+1])*.5f+Vector3.back*(j==28?.324f:.253f);
                    field.Add(head+rot*(center*size),Vector3.Scale(new Vector3(.204f,.276f,.209f),scale),
                        -.53f*(1-fold)*(1-SmoothStep(0,1,flow*2)),Vector2.one);
                }
            }
            float blink=PetFace.x>0?0:Pow(Max(0,Cos(t*1.57f+.72f)),270);
            if(PetFace.x>0){
                ink.SetVector(FaceId,PetFace);
                ink.SetVector(MouthId,PetMouth);
                FaceOrigin=head;
                FaceRotation=rot;
                FaceScale=scale;
                float gape=PetMouth.x,smile=PetMouth.y;
                float drop=Lerp(.329f,plan!=null&&plan.visage.z>.01f&&plan.visage.y==2?.342f:.275f,maturity)
                    +.052f*gape+.041f*Max(0,smile)*gape+.044f*smile*(1-PetMouth.w);
                MouthLocal=head+rot*Vector3.Scale(scale,new Vector3(0,-drop,-.65f));
            }
            // Retract all appendages at their common parent. Pulling each
            // toward the old skull leaves it suspended above the folded body.
            var gesture=PetGesture;
            gesture.w=0;
            gesture.y=Clamp(gesture.y+.58f*soft.Fringe.x,-1,1);
            gesture.z=Clamp01(gesture.z+.26f*soft.Fringe.y);
            fins.PetGesture=gesture;
            if(apex!=null)apex.PetGesture=gesture;
            ink.SetMatrix("_ToFace",Matrix4x4.TRS(head,rot,scale).inverse);
            ink.SetVector("_JawCentre",new Vector4(0,-.346f,-.77f,0));
            ink.SetVector("_Gaze",new Vector4(c.Look,Max(ClosedEyes,blink),pull,t));
            ink.SetFloat("_Opening",mouth+Smile);
            float visible=1-SmoothStep(0,1,InverseLerp(0,.92f,flow));
            if(form!=null||visible<.015f){
                if(crown.gameObject.activeSelf)crown.gameObject.SetActive(false);
                return;
            }
            if(!crown.gameObject.activeSelf){
                crown.gameObject.SetActive(true);
                fins.SetStage(level);
            }
            // Fold the ribs and tuck luminous organs into the skull, rather
            // than scaling the face by the height of a deformed physics box.
            float fan=(.34f+.66f*fanSpace)*(1-.25f*pull)*(1-.73f*flow);
            var localHead=head/size;
            crown.localScale=Vector3.one*(visible*size*Max(.001f,1-fold));
            crown.localPosition=head*(1-visible)+BodyPlan.FoldCenter*(size*fold);
            if(dt>0){
                int n=Clamp(CeilToInt(dt*120),1,10);
                for(int i=0;i<n;i++)fins.Step(dt/n,localHead,proportions,rot,Vector3.zero,fan,0,default);
            }
            fins.Draw(localHead,proportions,rot,Vector3.zero,fan,0,default);
            apex?.Draw(plan,localHead,rot,fan,t,dt);
            if(plan!=null && fold<.99f){
                if(arms!=null)arms.PetInertia=soft.LegacyDrag;
                if(crest!=null)crest.PetInertia=soft.LegacyDrag;
                if(plan.organs.Arms>0)arms.Draw(plan,localHead,rot,fan,t,dt,PetGesture,lastTint);
                if(plan.organs.Antlers>0||plan.organs.Gills>0)crest.Draw(plan,localHead,rot,fan,t,dt,PetGesture,lastTint);
            }
        }

        static Vector3 FoldSite(int i){
            float ring=i*2.399963f;
            float h=(i+.5f)/16f-1, a=.40f*Sqrt(1-h*h);
            return BodyPlan.FoldCenter+new Vector3(a*Cos(ring),h*.53f,a*Sin(ring));
        }

        public Vector3 LipSurface(){
            // Only used during a tasting gesture. Find the surface of this
            // frame’s freshly built field along the face normal.
            var z=FaceRotation*Vector3.forward*FaceScale.z;
            float lo=-.68f,hi=.41f;
            for(int i=0;i<8;i++){
                float f=(lo+hi)*.5f;
                if(field.Sample(MouthLocal+z*f)>.48f)hi=f;else lo=f;
            }
            return MouthLocal+z*hi;
        }
        public void Dispose(){
            arms?.Dispose();
            crest?.Dispose();
            apex?.Dispose();
            fins.Dispose();
            field.Dispose();
            Object.Destroy(ink);
        }
    }
}
