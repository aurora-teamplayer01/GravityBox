#if UNITY_STANDALONE
using System.Collections;
using System.IO;
using GravityBox.Venom;
using UnityEngine;

namespace AlienPet.Abyss
{
    public sealed partial class LifeGame
    {
        // PET_QA=<path>/[mature-][film-]gallery-slime. InitProof provides a
        // throwaway profile and 60 Hz capture. Never step the solver directly.
        int glassTick;
        void GlassProof(bool film,bool mature)
        {
            back=false;
            try{
                Check(++glassTick<=900,"S1 timeout");
                Check(lesson==0 && campaign.Definition.Id=="coghe.slime.s1" && d.Stage==(mature?PetLifeModel.MaxStage:0),"S1 profile");
                Check(!campaign.Owner.Lost,"S1 loss");
                script??=GlassSequence(film);
                Check(script.MoveNext(),"S1 did not leave the room");
                if(script.Current is PetTouch input)p=input;
                if(film && (glassTick&1)==0 && (finishAt==0 || clock<finishAt))
                    ScreenCapture.CaptureScreenshot(Path.Combine(qa,$"frame-{glassTick/2-1:D4}.png"));
            }catch(System.Exception e){StopSlimeProof(e.Message);}
        }

        // Pull against a world-space direction in the lane, projected back
        // through the same portrait coordinates and touch path as a player.
        IEnumerator GlassAim(float angle,float power,int holdFrames,bool capture)
        {
            var s=campaign.Slime;
            Check(s.Anchored && !s.Pulling,"S1 ready");
            var view=campaign.Owner.View;
            float length=Mathf.Lerp(COgheSlimeControl.DeadZone,COgheSlimeControl.MaxPull,power);
            var direction=Quaternion.Euler(0,0,angle)*Vector3.right;
            var start=s.Centre()+new Vector3(.018f,.157f,0);
            var point=ui.Local(view.WorldToScreenPoint(start));
            yield return Press(point.x,point.y);
            for(int i=1;i<=12;i++){
                var target=start-direction*(length*Mathf.SmoothStep(0,1,i/12f));
                var to=ui.Local(view.WorldToScreenPoint(target));
                yield return new PetTouch{X=to.x,Y=to.y,DX=to.x-point.x,DY=to.y-point.y,Held=true};
                point=to;
            }
            for(int i=0;i<holdFrames;i++){
                Check(s.Pulling && s.Anchored && Mathf.Abs(s.Power-power)<.002f,"S1 aim");
                if(capture && i==holdFrames-3)Shot("pull");
                yield return Press(point.x,point.y,false);
            }
            yield return Release(point.x,point.y);
        }

        IEnumerator GlassSequence(bool film)
        {
            var s=campaign.Slime;
            var owner=campaign.Owner;
            var matter=campaign.Matter;
            while(clock<.68f)yield return null;
            if(!film)Shot("start");
            while(clock<.94f)yield return null;
            string paid=null;
            if(!film){
                // Simulate the OS canceling a touch, and both possible
                // callback orders. The stale release must not cost energy.
                yield return Press(195,402);yield return Press(123,469,false);
                Check(s.Pulling,"S1 pull before OS suspend");
                OnApplicationFocus(false);
                OnApplicationPause(true);
                owner.SendMessage("OnApplicationPause",true);
                Check(!s.Pulling && owner.Paused,"S1 OS suspend");
                OnApplicationPause(false);
                yield return Release(123,469);
                Check(!owner.Paused && s.Launches==0 && d.Run==null,"S1 OS resume");
                OnApplicationFocus(true);
                yield return Press(195,402);
                owner.SendMessage("OnApplicationPause",true);
                OnApplicationPause(true);
                OnApplicationFocus(true);
                Check(!s.Pulling && !owner.Paused,"S1 OS focus before unpause");
                OnApplicationPause(false);
                yield return null;
                Debug.Log("PET_GLASS_FOREGROUND automatic resume, canceled pull, no debit");
                // A deliberately short, legal jump. Pause in flight, resume
                // and retry. The subsequent winning shot must be free.
                var trial=GlassAim(38,.35f,4,false);
                while(trial.MoveNext())yield return trial.Current;
                for(int i=0;i<5;i++)yield return null;
                Check(d.Run!=null && s.Launches==1 && s.Flying,"S1 first jump");
                paid=d.Run.Id;
                yield return Press(37,47);
                yield return Release(37,47);
                float frozen=matter.SimulationTime;
                owner.SendMessage("OnApplicationPause",true);
                OnApplicationPause(true);
                OnApplicationPause(false);
                OnApplicationFocus(true);
                // Time.deltaTime is zero inside Pause, use rendered frames.
                for(int i=0;i<8;i++)yield return null;
                Check(page==Page.Pause && owner.Paused && matter.SimulationTime==frozen,"S1 pause");
                Check(!glide.isPlaying && glide.volume==0,"S1 silent glide in pause");
                foreach(var a in trainingFx)Check(!a.isPlaying,"S1 silent jump in pause");
                yield return Press(195,420);
                yield return Release(195,420);
                for(int i=0;i<5;i++)yield return null;
                Check(page==Page.Slime && !owner.Paused && matter.SimulationTime>frozen,"S1 resume");
                yield return Press(352,47);
                yield return Release(352,47);
                Check(s.Launches==0 && !s.Pulling && !s.Flying && matter.SimulationTime<frozen,"S1 retry");
                Check(heardJumps==0 && !glide.isPlaying,"S1 retry reset sound");
                while(matter.SimulationTime<.94f)yield return null;
                Check(d.Run?.Id==paid && d.Need[2]==94 && matter.EscapedCount==0,"S1 paid retry");
                Debug.Log("PET_GLASS_RETRY pause, resume and reset passed");
            }
            // Exercise a missed pickup deterministically without changing the
            // launch or exit. This fixture exists only in the disposable QA run.
            if(MissedStar)trail.At[2]=new Vector2(-.25f,.24f);
            var aim=GlassAim(45,.33f,24,!film);
            while(aim.MoveNext()){
                Check(d.Run?.Id==paid,"S1 charged before release");
                yield return aim.Current;
            }
            for(int i=0;i<7;i++)yield return null;
            Check(s.Launches==1 && s.Flying && d.Run!=null && (film || d.Run.Id==paid),"S1 launch");
            if(!film)Shot("launch");
            while(matter.EscapedCount==0 && (SeekingPad || s.Launches<2 || s.Centre().x<owner.Outlet.position.x-.059f))yield return PilotGesture();
            if(!film)Shot("exit");
            while(!owner.Completed)yield return PilotGesture();
            Check(matter.EscapedCount==32 && d.Need[2]==94 && d.Need[0]==96,"S1 escape");
            Debug.Log($"PET_GLASS_EXIT escaped={matter.EscapedCount} shots={s.Launches} t={matter.SimulationTime:F3}");
            if(MissedStar){
                for(int k=0;k<6;k++)yield return null;
                Check(finishAt>0 && trail.Mask==3 && d.Run.Won && d.Run.Lights==3 && d.Run.Id==paid,"optional two-star clear");
                Debug.Log("PET_MISSED_PASS two stars, no exit gate or fallback");
            }
            // EndRun loads the normal Home scene with the pending bonus.
            // SlimeProof verifies that a reward can be claimed exactly once.
            while(page==Page.Slime)yield return null;
        }
    }
}
#endif
