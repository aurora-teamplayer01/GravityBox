using System;
using System.IO;
using UnityEngine;

namespace AlienPet.Abyss
{
    // Opt-in player checks. All manipulation uses the same screen-space
    // controls as a real pointer. Never assign a pose or a simulated position.
    public sealed partial class AbyssStudy : MonoBehaviour
    {
        PlayerProof proof;
        void ProofInit()
        {
            string path = Environment.GetEnvironmentVariable("ABYSS_CAPTURE");
            bool perf = Environment.GetEnvironmentVariable("ABYSS_PERF") == "1";
            if (!perf && string.IsNullOrWhiteSpace(path)) return;
            Application.runInBackground = true;
            if (!perf)
            {
                path = Path.GetFullPath(path);
                Directory.CreateDirectory(path);
                Time.captureFramerate = 30;
            }
            proof = new PlayerProof(this, perf ? null : path);
        }

        bool ProofInput()
        {
            if (proof == null) return false;
            proof.Input();
            return true;
        }

        void ProofEnd() => proof?.End();

        sealed class PlayerProof
        {
            const int Warmup = 120, Frames = 400, CaptureWarmup = 36;
            const int Stretch = 2, StretchEnd = 20, Settle = 65;
            const int Press = 67, PressEnd = 89, Recover = 135;
            const int Tip = 138, TipEnd = 157, FeedAt = 177, Stress = 271;
            const int Last = 491;
            const int PreRoll = 12, Take = 174;
            static readonly Vector2 Lift = new(.72f, .99f), Squash = new(-.5f, -1.6f), Tug = new(-.82f, -.48f);
            readonly AbyssStudy app;
            readonly string folder;
            readonly bool movie, lean;
            int outputFrame;
            readonly double[] frameMs = new double[Frames];
            readonly Vector3[] initial = new Vector3[AbyssCore.Count];
            readonly Vector3[] beforeTip = new Vector3[AbyssCore.Count];
            double previous;
            int index, tick, errors, startBites, files;
            int minBonds, maxBonds, maxGroups, maxComponents;
            Vector2 fromScreen;
            float pixelsPerUnit;
            float floor, peak, extension, pulled, tipMotion;
            bool preview, done, finite, grabbed, tip, released, pressed;
            bool Perf => folder == null;
            int Expected => index == 0 ? 0 : index == 1 ? 3 : 9;
            int Start => Perf ? Warmup : CaptureWarmup;
            Shape rest, stretch, settled, prePress, flat, restored;
            readonly struct Shape
            {
                public readonly float Span, Height, Width;
                public readonly int Vertices, Sources;
                public Shape(AbyssStudy game)
                {
                    float low = float.PositiveInfinity, high = float.NegativeInfinity;
                    foreach (var p in game.core.Points)
                    {
                        low = Mathf.Min(low, p.y);
                        high = Mathf.Max(high, p.y);
                    }
                    Span = high-low;
                    Vector3 size = game.body.High-game.body.Low;
                    Height = size.y;
                    Width = size.x;
                    Vertices = game.body.VertexCount;
                    Sources = game.body.SourceCount;
                }
                public override string ToString() =>
                    $"span={Span:F3} height={Height:F3} width={Width:F3} vertices={Vertices} sources={Sources}";
            }

            public PlayerProof(AbyssStudy game, string output)
            {
                app = game;
                folder = output;
                movie = !Perf && Environment.GetEnvironmentVariable("ABYSS_MOVIE") == "1";
                lean = Environment.GetEnvironmentVariable("ABYSS_LEAN") == "1";
                preview = !Perf && !movie;
                string mode = Perf ? "perf" : movie ? "movie" : "capture";
                Debug.Log($"ABYSS_PROOF mode={mode} screen={Screen.width}x{Screen.height} " +
                          $"cap={Application.targetFrameRate} captureHz={Time.captureFramerate} fixed={Time.fixedDeltaTime:F6}");
            }

            void Check(bool ok, string label)
            {
                if (ok) return;
                errors++;
                Debug.LogError($"ABYSS_CHECK_FAILED stage={Expected} frame={tick} {label}");
            }

            void Click(int id)
            {
                var button = app.hud.Button(id);
                Check(app.hud.Hit(button) == id, "button hit area");
                app.Down(button);
                app.Up();
            }

            Vector2 ScreenPoint(Vector3 world) => app.cam.WorldToScreenPoint(world);
            void Pull(int t, int length, Vector2 delta, bool second = false)
            {
                if (t < 0 || t > length) return;
                bool lure = second && app.fins.Count > 0;
                if (t == 0)
                {
                    if (lure) Array.Copy(app.core.Points, beforeTip, beforeTip.Length);
                    fromScreen = ScreenPoint(lure ? app.fins.Point(7) : app.body.Head);
                    // Lock the scale on press so camera follow cannot shrink the stroke.
                    pixelsPerUnit = Screen.height / (2*app.cam.orthographicSize);
                    app.Down(fromScreen);
                    if (lure) tip = app.fins.Held >= 0;
                    else if (delta == Squash) pressed = app.core.Holding;
                    else if (!second) grabbed = app.core.Holding;
                }
                else if (t == length)
                {
                    app.Up();
                    released &= !app.core.Holding && app.fins.Held < 0;
                }
                else
                {
                    float k = Mathf.SmoothStep(0, 1, t / (length * .76f));
                    app.Move(fromScreen + k*pixelsPerUnit*delta);
                }
            }

            void Film(int t)
            {
                if (index == 0)
                {
                    if (t == 9) app.Down(ScreenPoint(new Vector3(-1.21f,1.51f,0)));
                    if (t == 29) app.Up();
                    Pull(t-49, 29, Squash);
                    Pull(t-109, 30, Lift);
                }
                else if (index == 1)
                {
                    if (t == 14) app.Action(4);
                    Pull(t-76, 22, Tug, true);
                    Pull(t-118, 25, Lift);
                }
                else
                {
                    if (t == 9 || t == 44) app.Action(7);
                    Pull(t-80, 23, new Vector2(-.95f, .72f));
                    Pull(t-123, 23, Squash);
                }
            }

            public void Input()
            {
                if (done) return;
                if (tick == 0)
                {
                    if (movie) app.hud.Visible(true);
                    Click(index);
                    if (!preview) Click(5);
                    if (lean && Expected != 0)
                    {
                        app.hud.Show(app.stage,AbyssCore.Count+app.fins.Count,app.xray,app.muted,app.folded);
                        Click(8);
                    }
                    if (movie) app.hud.Visible(false);
                }
                if (movie) { Film(tick-PreRoll); return; }
                if (preview) return;
                int frame = tick - Start;
                if (frame < 0) return;
                if (Perf)
                {
                    // Intervals include rendering, presentation and any frame limiter wait.
                    double now = Time.realtimeSinceStartupAsDouble;
                    if (frame > 0) frameMs[frame-1] = (now - previous)*1000;
                    previous = now;
                    if (frame == Frames) return;
                }
                if (frame == 0)
                {
                    startBites = app.bites;
                    finite = released = true;
                    grabbed = tip = pressed = false;
                    floor = float.PositiveInfinity;
                    peak = extension = pulled = tipMotion = 0;
                    minBonds = int.MaxValue;
                    maxBonds = maxGroups = maxComponents = 0;
                    Array.Copy(app.core.Points, initial, initial.Length);
                }
                if (Perf)
                {
                    // Preserve the interaction mix of the original 400 frame benchmark.
                    Pull(frame-2, 16, Lift);
                    Pull(frame-44, 15, Tug, true);
                    if (frame == 80) Click(4);
                    if (Expected == 9 && frame == 164) Click(7);
                    if (frame >= 194 && frame < 376)
                    {
                        int phase=(frame-194)%91;
                        Pull(phase,25,Lift);
                        Pull(phase-43,24,Tug,true);
                    }
                    return;
                }

                Pull(frame-Stretch, StretchEnd-Stretch, Lift);
                Pull(frame-Press, PressEnd-Press, Squash);
                Pull(frame-Tip, TipEnd-Tip, Tug, true);
                if (frame == 166 || frame == 174) Click(3);
                if (frame == FeedAt)
                {
                    if (Expected==3)
                    {
                        app.Down(ScreenPoint(app.fruit));
                        Check(app.hand==Grab.Food,"apple grab");
                        app.Move(ScreenPoint(app.body.Mouth));
                        app.Up();
                        Check(app.feeding==0,"apple drop");
                    }
                    else Click(4);
                }
                if (frame == FeedAt+3) Click(4);
                if (Expected==0)
                {
                    if (frame==235) app.Down(ScreenPoint(new Vector3(-1.21f,1.51f,0)));
                    if (frame==251) app.Up();
                }
                if (Expected == 9 && frame == 235) Click(7);

                int stress = frame-Stress;
                if (stress == 0)
                {
                    app.front = true;
                    if (Expected!=0) Click(8);
                }
                if (stress == 16)
                {
                    Check(app.fins.Count==(Expected==0?0:lean?16*index:16*(index-1)), "alternate budget");
                    app.Down(ScreenPoint(app.body.Head));
                    Check(app.core.Holding,"stress grip");
                }
                if (stress == 18) app.Move(new Vector2(-Screen.width,Screen.height*2));
                if (stress == 35)
                {
                    Check(app.core.Holding, "offscreen drag lost");
                    app.Up();
                }
                if (stress == 81)
                {
                    if (Expected!=0) Click(8);
                    app.front=false;
                }
                // Rapid direction reversals after the ordinary pull, squash,
                // feed and off-screen stress test.
                int sweep = frame-368;
                if (sweep == 0) {
                    fromScreen=ScreenPoint(app.body.Head);
                    pixelsPerUnit=Screen.height/(2*app.cam.orthographicSize);
                    app.Down(fromScreen);
                    Check(app.hand==Grab.Body, "grip during sweep");
                } else if (sweep > 0 && sweep <= 60) {
                    float a=sweep*Mathf.PI/15;
                    app.Move(fromScreen+pixelsPerUnit*new Vector2(1.78f*Mathf.Sin(a),1.83f*Mathf.Sin(1.5f*a)));
                } else if (sweep==61) app.Up();
                if (frame==Last) Check(Mathf.Abs(new Shape(app).Height-rest.Height)<.15f*rest.Height,"settle after reversals");
            }

            void Shoot(string tag)
            {
                string file = Path.Combine(folder, $"{tag}-{Expected}.png");
                ScreenCapture.CaptureScreenshot(file);
                files++;
                Debug.Log($"ABYSS_POSE {tag} E{app.stage} core={app.core.Center:F3} radii={app.core.Radii:F3} " +
                          $"head={app.body.Head:F3} apple={app.radius:F3} held={app.fins.Held} " +
                          $"bites={app.bites} xray={app.xray} folded={app.folded} {new Shape(app)} shot={file}");
            }

            static bool Valid(Vector3 v) => !float.IsNaN(v.sqrMagnitude) && !float.IsInfinity(v.sqrMagnitude);

            void Observe(int frame)
            {
                var c = app.core;
                var f = app.fins;
                finite &= Valid(c.Center) && Valid(c.Radii) && Valid(app.body.Head) &&
                          Valid(app.body.Foot) && Valid(app.body.Mouth) && Valid(app.body.Scale) &&
                          Valid(new Vector3(c.PeakBond, f.MaxStretch, c.Lowest));
                if (!app.xray)
                {
                    var size = app.body.High - app.body.Low;
                    finite &= Valid(size) && size.x>0 && size.y>0 && size.z>0 &&
                              app.body.VertexCount>0 && app.body.SourceCount>=AbyssCore.Count;
                }
                if (app.radius > 0) finite &= Valid(app.fruit);
                maxGroups = Mathf.Max(c.Groups, maxGroups);
                if(app.body.Components>=0) {
                    if(app.body.Components!=1&&maxComponents<=1)
                        Check(false,$"surface fragments={app.body.Components} actionFrame={frame}");
                    maxComponents=Mathf.Max(maxComponents,app.body.Components);
                }
                minBonds = Mathf.Min(c.Bones, minBonds);
                maxBonds = Mathf.Max(c.Bones, maxBonds);
                floor = Mathf.Min(c.Lowest, floor);
                peak = Mathf.Max(peak, c.PeakBond);
                extension = Mathf.Max(extension, f.MaxStretch);
                for (int i = 0; i < f.Count; i++) finite &= Valid(f.Point(i));
                for (int i = 0; i < initial.Length; i++)
                {
                    finite &= Valid(c.Points[i]);
                    if (frame < (Perf?18:StretchEnd))
                        pulled = Mathf.Max(pulled, Vector3.Distance(c.Points[i], initial[i]));
                    if (!Perf && tip && frame>=Tip && frame<TipEnd)
                    {
                        // Use only motion along the pull, independent of the animation
                        // of the lure itself and any camera pan or zoom.
                        Vector2 displacement = c.Points[i] - beforeTip[i];
                        tipMotion = Mathf.Max(tipMotion, Vector2.Dot(displacement, Tug.normalized));
                    }
                }
                if (frame==0) rest = new Shape(app);
            }

            void Timing()
            {
                double total = 0;
                int over20 = 0, over33 = 0, over50 = 0;
                foreach (double ms in frameMs)
                {
                    total += ms;
                    if (ms > 20) over20++;
                    if (ms > 1000.0/30) over33++;
                    if (ms > 50) over50++;
                }
                Array.Sort(frameMs);
                double P(int n) => frameMs[(n*Frames+99)/100-1];
                Debug.Log($"ABYSS_PERF E{Expected} warm={Warmup} n={Frames} seconds={total*.001:F3} " +
                          $"fps={1000*Frames/total:F2} avgMs={total/Frames:F3} p50={P(50):F3} p95={P(95):F3} " +
                          $"p99={P(99):F3} worst={P(100):F3} over20={over20} over33={over33} over50={over50}");
            }

            void VerifyFlow()
            {
                // The particles can trade places as liquid flows. Compare spans of
                // the whole cloud and the drawn surface, not each ID's home position.
                Check(stretch.Span > rest.Span*1.05f, "particle span did not stretch");
                Check(stretch.Height > rest.Height*1.04f, "surface did not stretch");
                Check(Mathf.Abs(settled.Span-rest.Span)<.15f*rest.Span &&
                      Mathf.Abs(settled.Height-rest.Height)<.15f*rest.Height, "did not settle after stretch");
                Check(pressed && flat.Span < .92f*prePress.Span, "particle span did not compress");
                Check(flat.Height < .95f*prePress.Height, "surface did not flatten");
                Check(restored.Span-flat.Span > .55f*(prePress.Span-flat.Span) &&
                      restored.Height-flat.Height > .55f*(prePress.Height-flat.Height), "weak rebound");
                Check(Mathf.Abs(restored.Span-rest.Span)<.15f*rest.Span &&
                      Mathf.Abs(restored.Height-rest.Height)<.15f*rest.Height, "did not settle after press");
                if (app.fins.Count > 0)
                    Check(tipMotion>.015f,"tip pull did not transfer to body particles");
                Debug.Log($"ABYSS_FLOW E{Expected} rest[{rest}] stretch[{stretch}] settled[{settled}] " +
                          $"beforePress[{prePress}] pressed[{flat}] recovered[{restored}] tipTransfer={tipMotion:F4}");
            }

            void Verify()
            {
                Check(app.hand == Grab.None && !app.core.Holding && app.fins.Held<0, "held at end");
                Check(app.stage == Expected && app.fins.Count == 16 * Mathf.Max(0,index-(lean?1:0)), "stage or secondary node count");
                Check(finite && maxGroups == 1 && minBonds > 0, "nonfinite pose, invalid surface or disconnected core");
                Check(floor >= -.001f && extension <= 1.02f, "floor penetration or chain constraint");
                Check(grabbed && released && pulled > .1f, "body drag and release");
                if (!Perf) VerifyFlow();
                Check(app.fins.Count == 0 || tip, "lure drag");
                Check(!app.xray && (index != 2 || app.folded), "overlay or fin state");
                Check(app.bites - startBites == 1, "apple should register exactly once");
                Debug.Log($"ABYSS_QA E{Expected} finite={finite} nodes={AbyssCore.Count}+{app.fins.Count+app.body.Arm.Count} components={(maxComponents>0 ? maxComponents.ToString() : "n/a")} " +
                          $"maxGroups={maxGroups} bonds={minBonds}-{maxBonds} peakBond={peak:F3} maxChain={extension:F3} " +
                          $"floorMm={1000*floor:F3} drag={grabbed} displacement={pulled:F3} " +
                          $"lure={(app.fins.Count == 0 ? "visual" : tip.ToString())} released={released} bites={app.bites-startBites}");
            }

            public void End()
            {
                if (done) return;
                if (movie)
                {
                    if (tick>=PreRoll) ScreenCapture.CaptureScreenshot(Path.Combine(folder,$"take-{outputFrame++:D4}.png"));
                    if (++tick<PreRoll+Take) return;
                    if (++index<3) {tick=0;return;}
                    done=true;
                    Debug.Log($"ABYSS_MOVIE frames={outputFrame}");
                    Application.Quit(errors==0 ? 0 : 1);
                    return;
                }
                if (preview)
                {
                    if (++tick < 21) return;
                    Check(app.stage == Expected, "preview selector");
                    Shoot("idle");
                    tick = 0;
                    if (++index == 3) { index = 0; preview = false; }
                    return;
                }
                int frame = tick++ - Start;
                if (frame < 0) return;
                if (!Perf || frame < Frames) Observe(frame);
                if (Perf)
                {
                    if (frame < Frames) return;
                    Timing();
                }
                else
                {
                    switch (frame)
                    {
                        case StretchEnd-1: stretch = new Shape(app); Shoot("stretch"); break;
                        case Settle: settled = new Shape(app); Shoot("settled"); break;
                        case Press-1: prePress = new Shape(app); break;
                        case PressEnd-1: flat = new Shape(app); Shoot("pressed"); break;
                        case Recover: restored = new Shape(app); Shoot("recovered"); break;
                        case TipEnd-1: Shoot(index == 0 ? "squash" : "lure"); break;
                        case 170: Check(app.xray, "X-ray on"); Shoot("xray"); break;
                        case FeedAt+12: Shoot("feed"); break;
                        case FeedAt+29: Shoot("bite"); break;
                        case 257: if (Expected == 0) {Check(app.printLife>.01f,"ink print"); Shoot("touch");} break;
                        case 258: if (Expected == 9) Shoot("folded"); break;
                        case Stress+15: Shoot("front-alt"); break;
                        case Stress+33: Shoot("offscreen"); break;
                    }
                    if (frame < Last) return;
                }
                Verify();
                tick = 0;
                if (++index < 3) return;
                done = true;
                Debug.Log($"ABYSS_PROOF_DONE errors={errors} screenshots={files}");
                Application.Quit(errors == 0 ? 0 : 1);
            }
        }
    }
}
