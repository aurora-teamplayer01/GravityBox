using UnityEngine;
using static UnityEngine.Mathf;

namespace AlienPet.Abyss
{
    internal sealed partial class SpeciesBody
    {
        // Preserve a hint of the species colour. Warmth shifts gold toward
        // orange and ice toward turquoise. Expressive dye remains optional.
        Color CarePigment(float speciesHue){
            float hue=d.CareKind switch{0=>36,1=>188,2=>91,3=>326,_=>248};
            hue+=.085f*DeltaAngle(hue,speciesHue*360)+d.Hue*.58f+Tilt*4;
            hue+=DeltaAngle(hue,26)*(d.Warm-50)*.0038f;
            float saturation=d.CareKind==4?.52f:.94f-.0014f*d.CareLevel(1);
            return Color.HSVToRGB(Repeat(hue/360,1),saturation,.73f+.0027f*d.CareBond);
        }

        // Grow from the skull in its own local frame. Site() supplies the
        // existing spring, curl, dissolve and egg fold for every new lobe.
        void CareAnatomy(){
            int kind=d.CareKind;
            float affinity=(kind<4?d.Resonance(kind):d.CareBond)*.01f;
            float length=(.63f+.37f*stage)*(.78f+.44f*affinity);
            float pulse=(breath-1)*.36f+flare*.07f;
            // Titans and Behemoths carry their shoulders above their heads.
            // Grow the distinguishing traits clear of the forelimbs.
            float ridge=species is 0 or 5 ? .65f*stage : 0;
            if(kind==4){
                float height=.69f+length*(.32f+.24f*stage)+pulse;
                // Balanced pets keep their two arched feelers until the diadem
                // opens. They replace its outer lobes rather than growing beside them.
                if(d.PlayCoat && d.Stage<=2)return;
                if(d.Stage==9){
                    // The three buds of the earlier diadem open into a
                    // five-point fan. Lift the cap away from the forehead.
                    height+=.31f*length;
                    Arc(OnHead(0,.54f,-.19f),OnHead(0,.84f,-.18f),OnHead(0,height-.25f,-.21f),
                        OnHead(0,height,-.23f),.187f,.094f,5,2.35f);
                }else Blob(OnHead(0,height-.23f,-.16f),new(.18f,.30f,.18f),1.1f);
                Pearl(OnHead(0,height,-.16f),.10f+length*.065f,2.6f);
                if(d.Stage<3)return;
            }
            for(int s=-1;s<=1;s+=2){
                float f=length*(1+.035f*s*side);
                float wave=sway*s*.48f+pulse;
                switch(kind){
                    case 0: // broad jowls growing into curled rams' horns
                        Blob(OnHead(s*.78f,-.21f,-.21f),new(.27f+.22f*f,.24f+.12f*f,.37f),.42f);
                        var horn=OnHead(s*(.78f+.52f*f),.28f+ridge,-.19f-ridge*.65f);
                        Arc(OnHead(s*.55f,.32f,0),OnHead(s*.82f,.60f+.6f*f+ridge*1.4f,.10f-ridge),
                            OnHead(s*(.95f+.54f*f),.54f+.24f*f+ridge,.08f-ridge),horn,.215f,.15f,6,1.35f);
                        if(d.Stage>=3)Arc(horn,horn+new Vector3(0,-.22f,-.1f),
                            horn+new Vector3(-s*.2f,-.25f,-.3f),horn+new Vector3(-s*.24f,.02f,-.38f),.15f,.044f,4,2.1f);
                        break;
                    case 1: // a fan of pearly gills trailing under the jaw
                        for(int i=0;i<(d.Stage<3?1:d.Stage<7?2:3);i++){
                            float x=.90f+f*(.65f-.25f*i)+wave;
                            float y=.13f-f*(.55f+.37f*i)+ridge;
                            var drop=OnHead(s*x,y,-.07f-.13f*i-ridge*1.7f);
                            Arc(OnHead(s*.66f,.30f-.16f*i,.05f),OnHead(s*x,.73f-.22f*i+ridge*1.7f,.08f-ridge),
                                OnHead(s*(x+.18f),y+.38f,-.01f-ridge*1.45f),drop,.16f,.052f,5,1.84f);
                            Pearl(drop,.11f+.03f*f,2.55f);
                        }
                        break;
                    case 2: // long swept blades with shorter trailing barbs
                        for(int i=0;i<(d.Stage<3?1:d.Stage<7?2:3);i++){
                            float x=.67f+f*(.55f+.26f*i);
                            float y=.54f+f*(1.04f-.54f*i)+wave;
                            Arc(OnHead(s*.56f,.40f-.23f*i,-.03f),
                                OnHead(s*.95f,.59f-.18f*i,-.08f),OnHead(s*x,y-.42f,.09f),
                                OnHead(s*(x+.08f),y,.31f),.205f-.03f*i,.026f,6,1.62f);
                        }
                        break;
                    case 3: // springy, double-lobed feelers
                        var bud=OnHead(s*(.70f+f*.53f+wave),.36f+f*(.59f+wave),-.045f);
                        Arc(OnHead(s*.53f,.19f,0),OnHead(s*.99f,.01f,0),
                            OnHead(s*1.22f,.42f,0),bud,.143f,.091f,5,1.15f);
                        float r=.14f+.102f*f;
                        Blob(bud,new(r,r*1.24f,r),1.48f);
                        if(d.Stage>=3)Pearl(bud+new Vector3(-s*r*1.04f,r*.62f,.015f),r*.81f,2);
                        if(d.Stage>=6)Pearl(bud+new Vector3(s*r*.88f,r*.85f,.015f),r*.83f,2);
                        break;
                    default:
                        var tip=OnHead(s*(.38f+.21f*f),.77f+(d.Stage==9?.50f:.23f)*f+wave,-.14f);
                        if(d.PlayCoat){
                            float curl=.21f*(1-stage);
                            Arc(OnHead(s*.28f,.41f,-.09f),OnHead(s*.28f,.88f+curl,-.14f),
                                tip+new Vector3(-s*curl,curl,.025f),tip,.12f,.055f,6,1.25f);
                        }else Arc(OnHead(s*.32f,.48f,-.09f),OnHead(s*.44f,.62f,-.14f),
                            tip-Vector3.up*.18f,tip,.125f,.055f,3,1.25f);
                        Pearl(tip,.093f+.033f*f,2.16f);
                        if(d.Stage==9){
                            var fan=OnHead(s*(.64f+.46f*f),.65f+.24f*f+wave,-.1f);
                            Arc(OnHead(s*.49f,.43f,-.08f),OnHead(s*.77f,.42f,-.1f),
                                fan-Vector3.up*.2f,fan,.138f,.062f,4,1.96f);
                            Pearl(fan,.115f,2.6f);
                        }
                        break;
                }
            }
        }
    }
}
