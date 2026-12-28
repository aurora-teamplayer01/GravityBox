using System;

namespace AlienPet.Abyss
{
    // The same gestures run both free play and graded training. The host
    // accepts the first committed move. A preview has no payment callback.
    internal abstract partial class PetArcade
    {
        public float X=195,Y=440,Size=.52f,Stretch=1,Tilt,Look,LookUp;
        // Height above the supporting surface in HUD units. Free swimmers
        // and airborne pets have no puddle attached to their bodies.
        internal virtual float FootLift=>0;
        public int Score,Progress,Goal;
        public bool Won;
        public string Hint;
        public readonly int Seed;
        public bool Reduced;
        public Action<string> Feedback;
        public Func<bool> Pay;
        public bool Started { get; private set; }
        protected bool StartMove(){
            if(Started)return true;
            if(Pay!=null && !Pay())return false;
            return Started=true;
        }

        protected PetArcade(int seed){Seed=seed;}
        protected void Cue(string name)=>Feedback?.Invoke(name);
#if UNITY_STANDALONE
        protected PetTouch Finger(float x,float y,bool down=false,bool up=false)=>
            new PetTouch{X=x,Y=y,Down=down,Held=!up,Up=up};

        public abstract PetTouch Demo(float dt);
#endif
        public abstract void Step(float dt,PetTouch p);
        public abstract void Paint(PetUI u);
        public abstract void Cancel();
    }
}
