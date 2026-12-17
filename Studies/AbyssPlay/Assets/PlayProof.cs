using System;
using System.Collections.Generic;
using GravityBox.Venom;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace AlienPet.Abyss
{
    // Opt-in evidence in the actual Player. Replays SlimeTrialProofTests.S1MissThenFix
    // and SlimeTrialRooms.S5Squeeze/S6SingleBank at normal fixed-step physics.
    // No direct calls to Step, no changes to bodies, colliders or exit state.
    internal sealed class PlayProof
    {
        static readonly string[] Rooms = { "S1", "S5", "S6" };
        static readonly Vector2[][] Shots = {
            new [] { new Vector2(40,.55f), new Vector2(90,.7f) },
            new [] { new Vector2(10,.4f), new Vector2(0,.7f), new Vector2(60,.8f), new Vector2(-10,.5f) },
            new [] { new Vector2(20,.3f) }
        };

        readonly VenomCampaign game;
        readonly Action<string> capture;
        readonly HashSet<string> saved = new();
        readonly int index, fps, hold;
        readonly bool hybrid;
        const float MonsterLimit=.05f, LiquidLimit=.95f;
        float lastWeight, maxWeightStep, freeGrip, launchDelay=-1, returnDelay=-1;
        float tunnelWeight=1, bounceWeight=-1;
        int flyingFrames, liquidFrames, tightFrames, tunnelFrames;
        string Room => Rooms[index];
        COgheSlimeControl Slime => game.Slime;
        float Now => game.Matter.SimulationTime;
        static int passed, failed;
        int frame, dragFrame, shot, tail;
        bool done, retry;
        int edgeTick;
        float started, sent, still, height, speed, tunnelMin = float.MaxValue, resting;
        Vector2 start, end;
        uint trajectory=2166136261u;

        public static void Start(VenomCampaign campaign, Action<string> capture)
        {
            if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("ABYSS_PLAY_QA"))) return;
            var ticker=campaign.gameObject.AddComponent<PlayProofTicker>();
            ticker.Test=new PlayProof(campaign,capture);
        }

        public PlayProof(VenomCampaign campaign, Action<string> capture)
        {
            game=campaign;
            this.capture=capture;
            index=Array.FindIndex(Rooms,r=>SceneManager.GetActiveScene().name=="COgheSlime"+r);
            if (index<0) {
                Debug.LogError("ABYSS_PLAY_INVALID_SCENE "+SceneManager.GetActiveScene().name);
                done=true;
                Application.Quit(2);
                return;
            }
            if(index==0) passed=failed=0;
            retry=index==0 && Environment.GetEnvironmentVariable("ABYSS_PLAY_RETRY")=="1";
            hybrid=Environment.GetEnvironmentVariable("ABYSS_PLAY_HYBRID")=="1";
            fps=(Environment.GetEnvironmentVariable("ABYSS_PLAY_MOVIE")=="1" &&
                Environment.GetEnvironmentVariable("ABYSS_PLAY_FPS")!="60") ||
                Environment.GetEnvironmentVariable("ABYSS_PLAY_FPS")=="30" ? 30 : 60;
            Time.captureFramerate=fps;
            Application.runInBackground=true;
            hold=fps*16/120;
            Debug.Log($"ABYSS_PLAY_BEGIN {Room} captureHz={fps} fixed={Time.fixedDeltaTime:F6} size={Screen.width}x{Screen.height}");
        }

        void Save(string tag)
        {
            if(!saved.Add(tag))return;
            Debug.Log($"ABYSS_PLAY_CAPTURE {Room}-{tag} frame={frame} t={Now:F3} h={height:F4} escaped={game.Matter.EscapedCount}");
            if(hybrid)Debug.Log($"ABYSS_PLAY_PHASE {Room}-{tag} shot={shot} weight={AbyssPlay.LiquidWeight:F3} "+
                $"confined={AbyssPlay.Confined} flying={Slime.Flying} speed={speed:F3} freeGrip={freeGrip:F3}");
            capture?.Invoke(Room+"-"+tag);
        }

        // Sample the actual renderer after its LateUpdate. All conditions below
        // describe one simulation tick, including the matching screenshot.
        void ObserveHybrid(Vector3 centre)
        {
            float w=AbyssPlay.LiquidWeight;
            bool confined=AbyssPlay.Confined;
            if(frame>1)maxWeightStep=Mathf.Max(maxWeightStep,Mathf.Abs(w-lastWeight));
            lastWeight=w;
            if(confined)tightFrames++;
            bool landed=!Slime.Flying && !Slime.Pulling && Slime.Anchored && !confined;
            freeGrip=landed ? freeGrip+Time.deltaTime : 0;
            if(shot==0 && landed && Now-started>=1f && speed<.03f && w<=MonsterLimit)Save("monster");
            if(shot<=1 && (dragFrame>0 || Slime.Flying) && w>.2f && w<.8f && !saved.Contains("liquid"))
                Save("melt");
            if(shot==0 || game.Matter.EscapedCount>0)return;

            if(Slime.Flying){
                flyingFrames++;
                if(w>=LiquidLimit){
                    liquidFrames++;
                    if(!saved.Contains("liquid")){
                        launchDelay=Now-sent;
                        Save("liquid");
                    }
                }
            }
            if(index==0 && shot==1 && landed && centre.x>=.235f && saved.Contains("liquid")){
                if(w>.2f && w<.8f)Save("reform");
                if(w<=MonsterLimit && speed<.03f && !saved.Contains("reformed")){
                    returnDelay=freeGrip;
                    Save("reformed");
                }
            }
            if(index==1 && centre.x>-.08f && centre.x<.115f && height<.045f){
                tunnelWeight=Mathf.Min(tunnelWeight,w);
                if(confined)tunnelFrames++;
            }
            if(index==2 && Slime.Bounces>0 && bounceWeight<0)bounceWeight=w;
        }

        string HybridCheck()
        {
            if(!saved.Contains("monster"))return "no settled monster";
            if(!saved.Contains("melt"))return "no launch transition";
            if(!saved.Contains("liquid"))return "no liquid flight";
            if(index==0 && (!saved.Contains("reform") || !saved.Contains("reformed")))return "no wall recovery";
            if(index==1 && (tunnelFrames==0 || tunnelWeight<.9f))return "not liquid in low tunnel";
            if(index==2 && bounceWeight<.9f)return "not liquid at bounce";
            return null;
        }

        void Report(bool success,string reason)
        {
            if(tail>0)return;
            tail=1;
            if(hybrid){
                string error=HybridCheck();
                if(success && error!=null){success=false;reason=error;}
                Debug.Log($"ABYSS_PLAY_HYBRID {Room} pass={success} liquidDelay={launchDelay:F3} recovery={returnDelay:F3} "+
                    $"liquidFrames={liquidFrames} flyingFrames={flyingFrames} maxStep={maxWeightStep:F3} confined={tightFrames} "+
                    $"confinedInTunnel={tunnelFrames} minTunnel={(index==1?tunnelWeight:-1):F3} bounce={bounceWeight:F3}");
            }
            if (success)passed++;else failed++;
            string line=$"ABYSS_PLAY_RESULT {Room} pass={success} reason={reason} elapsed={Now-started:F3} launches={Slime.Launches} "+
                $"escaped={game.Matter.EscapedCount} bounces={Slime.Bounces} rest={resting:F4} "+
                $"lowestInTunnel={(index==1?tunnelMin:0):F4} trajectory={trajectory:X8} frames={frame}"+
                $" lost={game.Owner.Lost} cancel={Slime.LastCancel} failure={game.Failure}";
            if(success)Debug.Log(line);else Debug.LogError(line);
            Save(success?"won":"failed");
        }

        void Advance()
        {
            ++tail;
            if(hybrid && game.Owner.Completed && tail==Mathf.RoundToInt(fps*.78f)){
                Save("returned");
                if(AbyssPlay.LiquidWeight>.05f){
                    Debug.LogError("ABYSS_PLAY_RETURN_MISSING "+Room);
                    failed++;passed--;
                }
            }
            if (tail<fps*(hybrid?1.04f:.55f))return;
            done=true;
            if(index<Rooms.Length-1)SceneManager.LoadScene("COgheSlime"+Rooms[index+1]);
            else{
                Debug.Log($"ABYSS_PLAY_DONE passed={passed} failed={failed}");
                Application.Quit(failed==0&&passed==Rooms.Length ? 0:1);
            }
        }

        void Begin()
        {
            Vector2 input=shot<Shots[index].Length ? Shots[index][shot] :
                (shot==4 ? new Vector2(0,.72f) : new Vector2(-12,.85f));
            if(index==1 && shot>=4){
                // Near the rim a horizontal retry can hit the glass under
                // the opening. Aim from the actual landing, not the ledge's
                // nominal start. Only the test player issues this gesture.
                var p=game.Root.InverseTransformPoint(Slime.Centre());
                var hole=game.Root.InverseTransformPoint(game.Owner.Outlet.position);
                float dx=Mathf.Max(.018f,hole.x-p.x);
                float dy=hole.y-p.y;
                float speed=COgheSlimeControl.SpeedFor(.78f);
                float flight=dx/speed;
                float angle=Mathf.Atan2(dy+4.9f*flight*flight,dx)*Mathf.Rad2Deg;
                input=new Vector2(Mathf.Clamp(angle,-60,75),.78f);
            }
            float a=input.x*Mathf.Deg2Rad;
            float length=Mathf.Lerp(COgheSlimeControl.DeadZone+.0005f,COgheSlimeControl.MaxPull,input.y);
            var play=COgheSlimeControl.Layout(new Rect(0,0,Screen.width,Screen.height)).Play;
            start=play.center;
            if(!Slime.ToLane(start,out var w)){Report(false,"lane");return;}
            end=game.Owner.View.WorldToScreenPoint(w-game.Root.TransformDirection(new Vector3(Mathf.Cos(a),Mathf.Sin(a),0)*length));
            game.BeginPointer(start);
            if(!Slime.Pulling){Report(false,"press");return;}
            dragFrame=1;
            still=0;
        }

        void Drag()
        {
            game.MovePointer(Vector2.Lerp(start,end,(float)dragFrame/hold));
            if(dragFrame++<hold)return;
            if(shot==0)Save("aim");
            game.EndPointer(end);
            dragFrame=0;
            shot++;
            sent=Now;
        }

        void Mix(float metres)
        {
            // Include every rigidbody centre at each rendered frame in the hash,
            // quantized to 0.1 mm. Compare only between runs at the same cadence.
            unchecked { trajectory=(trajectory^(uint)Mathf.RoundToInt(metres*10000f))*16777619u; }
        }

        bool Sample()
        {
            float low=float.MaxValue, high=float.MinValue;
            speed=0;
            foreach(var b in game.Matter.Bodies)
            {
                Vector3 p=game.Root.InverseTransformPoint(b.position);
                if(!float.IsFinite(p.sqrMagnitude))return false;
                Mix(p.x);Mix(p.y);Mix(p.z);
                low=Mathf.Min(low,p.y); high=Mathf.Max(high,p.y);
                speed+=b.linearVelocity.magnitude;
            }
            speed/=CohesiveOrganism.ParticleCount;
            height=high-low+2*game.Matter.Profile.ParticleRadius;
            return float.IsFinite(speed);
        }

        void Observe()
        {
            var centre=game.Root.InverseTransformPoint(Slime.Centre());
            if(hybrid)ObserveHybrid(centre);
            if(game.Matter.EscapedCount>0)Save("exit");
            if(shot==0)return;
            if(index==1){
                if(centre.x>-.56f && centre.x<-.50f)Save("slit");
                if(centre.x>-.08f && centre.x<.115f){
                    tunnelMin=Mathf.Min(height,tunnelMin);
                    if(centre.x>=.0f)Save("tunnel");
                }
                if(shot==3 && centre.y>-.135f)Save("step");
            }else{
                if(!hybrid && shot==1 && Now-sent>=.113f)Save("flight");
                if(index==2 && Slime.Bounces>0)Save("bounce");
            }
        }

        // Deliberately let go over the lower chrome. A pre-existing pull must
        // still launch, while a new press there cannot start a shot.
        void EdgeAndRetry()
        {
            if(edgeTick==0 && (Now<.85f || !Slime.Anchored)){
                if(frame>fps*5)Report(false,"not ready for edge test");
                return;
            }
            var hud=COgheSlimeControl.Layout(new Rect(0,0,Screen.width,Screen.height));
            if(edgeTick==0){
                start=new Vector2(hud.Play.center.x,hud.Play.yMin+40*hud.Unit);
                end=start-new Vector2(26,52)*hud.Unit;
                if(Slime.AllowsPointer(end)){Report(false,"edge not outside play");return;}
                game.BeginPointer(start);
                if(!Slime.Pulling){Report(false,"edge press refused");return;}
            }else if(edgeTick<=hold){
                game.MovePointer(Vector2.Lerp(start,end,(float)edgeTick/hold));
                if(edgeTick==hold) game.EndPointer(end);
            }else if(edgeTick>=2*hold){
                if(Slime.Launches!=1 || Slime.Cancels!=0 || Slime.Refusals!=0){
                    Report(false,"released outside play area");return;
                }
                if(!Slime.PressHud(hud.Retry.center) || Slime.Launches!=0 ||
                    game.Matter.EscapedCount!=0 || !game.Owner.CanControl){
                    Report(false,"HUD retry failed");return;
                }
                Debug.Log("ABYSS_PLAY_RETRY S1 edgeLaunch=True retry=True");
                retry=false;
                frame=0;
                trajectory=2166136261u;
                return;
            }
            edgeTick++;
        }

        public void Tick()
        {
            if(done)return;
            if(tail>0){Advance();return;}
            ++frame;
            if(game.Owner==null || Slime==null){
                if(frame>fps*4){
                    Debug.LogError("ABYSS_PLAY_NOT_INITIALISED "+Room);
                    done=true; Application.Quit(2);
                }
                return;
            }
            if(retry){EdgeAndRetry();return;}
            if(frame==1)started=Now;
            if(!Sample()){Report(false,"invalid position or speed");return;}
            if(hybrid && !(AbyssPlay.LiquidWeight>=0 && AbyssPlay.LiquidWeight<=1)){
                Report(false,"invalid liquid weight");return;
            }
            if(game.Owner.Lost || frame>fps*25){Report(false,"loss or timeout");return;}
            if(game.Owner.Completed){
                bool ok=game.Matter.EscapedCount==CohesiveOrganism.ParticleCount &&
                    Slime.Launches==shot && shot>=Shots[index].Length && shot<=Shots[index].Length+(index==1?2:0) && Slime.Cancels==0 && Slime.Refusals==0 &&
                    !game.Progress.Completed.Contains(game.Definition.Id) &&
                    (index!=0 || saved.Contains("wall")) &&
                    (index!=1 || (tunnelMin<.045f && tunnelMin<resting && saved.Contains("tunnel"))) &&
                    (index!=2 || Slime.Bounces>=1);
                Report(ok,ok?"complete":"missing physical evidence");return;
            }
            Observe();
            if(dragFrame>0){Drag();return;}
            if(shot>0 && Now-sent>.08f && Slime.Launches!=shot){Report(false,"launch refused");return;}
            if(shot>=Shots[index].Length){
                // A short shot can leave the body gripping the upper ledge.
                // Re-aim only from there, through the normal pointer path.
                if(index==1 && shot<6 && Now-sent>1.55f && Slime.Anchored && game.Matter.EscapedCount==0 &&
                    (!hybrid || AbyssPlay.Confined || freeGrip>=1.1f)){
                    Vector3 p=game.Root.InverseTransformPoint(Slime.Centre());
                    if(p.x>.45f && p.x<1f && p.y>=-.20f){
                        Save("retry"+shot);
                        Debug.Log($"ABYSS_PLAY_RECOVERY {Room} from={p} next={shot+1}");
                        Begin();return;
                    }
                }
                if(Now-sent>5)Report(false,"exit timeout");
                return;
            }
            float wait=Now-(shot==0?started:sent);
            if(wait<(shot==0?.60f:.30f))return;
            bool anchored=Slime.Anchored;
            still=anchored && speed<.03f ? still+Time.deltaTime : 0;
            if(shot==0 && anchored && !saved.Contains("idle")){resting=height;Save("idle");}
            // In a slit individual particles can keep moving even after the
            // body grips. As in SlimeTrialTests.Settle, cap the wait but never
            // issue an unanchored launch.
            if(!anchored || still<(shot==0?.25f:.50f) && wait<4.6f)return;
            // Leave the original A/B replay timings alone. In hybrid mode give
            // a free landing time to unfold, without waiting for a monster in a slit.
            if(hybrid && wait<4.6f && (shot==0 ? wait<1.1f : !AbyssPlay.Confined && freeGrip<1.1f))return;
            if(shot==1 && index==0){
                if(game.Root.InverseTransformPoint(Slime.Centre()).x<.235f){Report(false,"wall not reached");return;}
                Save("wall");
            }
            Begin();
        }
    }

    [DefaultExecutionOrder(31990)]
    internal sealed class PlayProofTicker : MonoBehaviour
    {
        public PlayProof Test;
        void LateUpdate()=>Test?.Tick();
    }
}
