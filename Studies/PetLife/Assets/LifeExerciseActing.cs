using static UnityEngine.Mathf;

namespace AlienPet.Abyss
{
    public sealed partial class LifeGame
    {
        void ExerciseActing(ref Pose q, Lineage dna, float side){
            if(page!=Page.Exercise || exercise==null || d.Reduced)return;
            var a=exercise.Watch();
            if(a.responding){
                // Reaction already supplies the impact. Let a miss turn into
                // resolve and a hit into a proud, chin-up look at the owner.
                float age=time-actedAt;
                if(acting==Act.Hit){
                    float pride=Wave(age,.14f,.33f,exercise.Won?.69f:.54f);
                    q.Squeeze(.86f*Wave(age,0,.11f,.24f));
                    q.Beam(.73f*pride);
                    q.rise+=.10f*pride;
                    q.nod+=9*pride;
                    q.roll+=side*6*pride;
                    q.swell+=pride;
                    q.gaze=a.look;q.up=a.up;
                }else if(acting==Act.Miss){
                    float rally=Ramp(age,.23f,.54f);
                    q.up=Lerp(q.up,.42f,rally);
                    q.focus+=rally;
                    q.rise+=.09f*rally;
                    q.squash-=.064f*Wave(age,0,.14f,.36f);
                    q.lids*=1-rally;
                    q.nod+=13*rally;
                }
                return;
            }

            // A retry can start before the previous huff has faded.
            if(acting==Act.Miss && time-actedAt<1.17f){
                q=default;q.smile=.23f;q.lids=Blinking();
            }
            q.gaze=a.look;q.up=a.up;
            q.focus+=.53f;
            q.twist-=a.look*9;
            float beat=lifeTime*(3.7f+.11f*dna.Curve);
            float inhale=.5f+.5f*Sin(beat);
            q.rise+=.026f*inhale;
            q.nod+=2.6f*Sin(beat-.51f);
            float load=Max(a.brace,a.lift);
            if(load>0){
                // Hold the breath beneath a weight. Repeated effort shows in
                // the cheeks while the arms stay connected to the cargo.
                q.swell+=load;
                q.cheeks+=load*(.77f+.23f*inhale);
                q.purse+=load;
                q.smile-=.68f*load;
                q.lids=Max(q.lids,.37f*load);
                q.rise-=.10f*a.brace;
                q.nod-=7*a.brace;
                q.flare+=load*.58f;
                q.blush+=load*.74f;
            }
            if(a.tracing){
                // Follow the ink with the chin. Pull back on a backstroke.
                q.roll+=side*8*a.study;
                q.tip+=.071f*a.study-.13f*a.trim;
                q.purse+=a.study;
                q.gape+=.39f*a.study;
                q.focus+=.34f*a.study;
                q.nod+=6*a.study;
            }
            q.roll+=10*a.balance;
            float rush=Max(a.air,a.swing);
            q.Beam(.79f*rush);
            q.flare+=rush;
            q.gape+=.81f*rush;
            q.rise+=.086f*rush;
            q.nod-=7*a.landing;
            q.lids=Max(q.lids,.77f*a.landing);
            q.purse+=a.landing;
            if(a.worry>0){
                q.gape+=.65f*a.worry;
                q.smile-=.84f*a.worry;
                q.roll-=side*12*a.worry;
                q.focus-=1.39f*a.worry;
                q.emotion-=a.worry;
                q.tip-=.079f*side*a.worry;
            }
        }
    }
}
