using System;
using System.Collections.Generic;
using MelonLoader;
using UnityEngine;
using Object = UnityEngine.Object;
using Random = UnityEngine.Random;

namespace DescenderCool
{
    // Self-contained mods. Each one is isolated: if it throws, only that mod switches off.
    public static partial class Extras
    {
        private static Mod Add(int tab, string name, string key, bool physics)
        {
            Mod m = new Mod(tab, name, key, physics);
            Mods.All.Add(m);
            return m;
        }

        private static Rigidbody Body { get { return Ride.Body; } }
        private static float Dt { get { return Time.deltaTime; } }
        private static bool Pressed(KeyCode k) { return !Menu.Open && Input.GetKeyDown(k); }
        private static bool Held(KeyCode k) { return !Menu.Open && Input.GetKey(k); }

        private static void EachBody(VectorChange change)
        {
            if (Ride.Bodies == null) return;
            foreach (Rigidbody r in Ride.Bodies)
                if (r != null) r.velocity = change(r.velocity);
        }

        public static void Register()
        {
            RideMods();
            RiderMods();
            CameraMods();
            WorldMods();
            HudMods();
            MoreMods();
            FiftyMore();
            HundredMore();
            SandboxStyle();
            foreach (Mod m in Mods.All) Menu.Load(m);
        }

        public static void Update() { Run(0); }
        public static void FixedUpdate() { Run(1); }
        public static void LateUpdate() { Run(2); }
        public static void Gui() { Run(3); }

        private static void Run(int phase)
        {
            foreach (Mod m in Mods.All)
            {
                bool want = m.On && !(m.Physics && Ride.Online);
                try
                {
                    if (phase == 0 && want != m.Active)
                    {
                        m.Active = want;
                        Step edge = want ? m.Start : m.Stop;
                        if (edge != null) edge();
                    }
                    if (!m.Active) continue;
                    Step a = phase == 0 ? m.Tick : phase == 1 ? m.Physic : phase == 2 ? m.Late : m.Hud;
                    if (a != null) a();
                }
                catch (Exception e)
                {
                    m.On = m.Active = false;
                    Menu.Toast(m.Name + " failed - switched off");
                    MelonLogger.Msg(m.Name + ": " + e);
                }
            }
        }

        // ---------- ride ----------
        private static void RideMods()
        {
            Mod m = Add(0, "JETPACK", "hold U", true).Slider("Thrust", 25f, 10f, 60f);
            Mod jet = m;
            m.Physic = delegate
            {
                if (!Held(KeyCode.U) || Body == null) return;
                EachBody(delegate(Vector3 v) { return v + Vector3.up * (jet.Value * Time.fixedDeltaTime); });
                Fx.Add(true, Body.position - Vector3.up * 0.6f, Vector3.up * -4f, new Color(1f, 0.6f, 0.2f), 0.5f, 0.35f, 0f, false);
            };

            m = Add(0, "LAUNCH", "L", true).Slider("Launch power", 25f, 10f, 60f);
            Mod launch = m;
            m.Tick = delegate
            {
                if (!Pressed(KeyCode.L) || Body == null) return;
                Vector3 push = (Body.transform.forward + Vector3.up).normalized * launch.Value;
                EachBody(delegate(Vector3 v) { return v + push; });
                Effects.Shockwave(Body.position, 0.08f);
            };

            Add(0, "FEATHER FALL", "", true).Physic = delegate
            {
                EachBody(delegate(Vector3 v) { if (v.y < -4f) v.y = -4f; return v; });
            };

            m = Add(0, "STICKY TYRES", "", true).Slider("Downforce", 8f, 2f, 30f);
            Mod sticky = m;
            m.Physic = delegate
            {
                EachBody(delegate(Vector3 v) { return v - Vector3.up * (sticky.Value * Time.fixedDeltaTime); });
            };

            Add(0, "NO WOBBLE", "", true).Physic = delegate
            {
                if (Body != null) Body.angularVelocity = Body.angularVelocity * 0.9f;
            };

            m = Add(0, "BOUNCY BIKE", "", true).Slider("Bounce", 0.7f, 0.2f, 1.2f);
            Mod bounce = m;
            float fall = 0f;
            m.Physic = delegate
            {
                if (Body == null) return;
                float y = Body.velocity.y;
                if (fall < -6f && y > -1.5f)
                {
                    float up = -fall * bounce.Value;
                    EachBody(delegate(Vector3 v) { v.y = up; return v; });
                }
                fall = y;
            };

            m = Add(0, "AUTO PEDAL", "", true).Slider("Push", 6f, 2f, 20f);
            Mod pedal = m;
            m.Physic = delegate
            {
                if (Body == null || Body.velocity.magnitude < 1f) return;
                Vector3 push = Body.velocity.normalized * (pedal.Value * Time.fixedDeltaTime);
                EachBody(delegate(Vector3 v) { return v + push; });
            };

            Add(0, "TURBO WIND", "", true).Physic = delegate
            {
                Vector3 gust = new Vector3(Mathf.Sin(Time.time * 0.7f), 0f, Mathf.Cos(Time.time * 0.45f)) * (7f * Time.fixedDeltaTime);
                EachBody(delegate(Vector3 v) { return v + gust; });
            };

            m = Add(0, "HEAVY BIKE", "", true).Slider("Weight x", 2f, 0.3f, 5f);
            Mod heavy = m;
            Dictionary<Rigidbody, float> masses = new Dictionary<Rigidbody, float>();
            m.Tick = delegate
            {
                if (Ride.Bodies == null) return;
                foreach (Rigidbody r in Ride.Bodies)
                {
                    if (r == null) continue;
                    if (!masses.ContainsKey(r)) masses[r] = r.mass;
                    r.mass = masses[r] * heavy.Value;
                }
            };
            m.Stop = delegate
            {
                foreach (KeyValuePair<Rigidbody, float> p in masses)
                    if (p.Key != null) p.Key.mass = p.Value;
                masses.Clear();
            };

            m = Add(0, "SPOT BOOK", "1-4, Shift saves", true);
            Vector3[] spots = new Vector3[4];
            bool[] used = new bool[4];
            m.Tick = delegate
            {
                for (int i = 0; i < 4; i++)
                {
                    if (Body == null || !Pressed((KeyCode)((int)KeyCode.Alpha1 + i))) continue;
                    if (Input.GetKey(KeyCode.LeftShift)) { spots[i] = Body.position; used[i] = true; Menu.Toast("Saved spot " + (i + 1)); }
                    else if (used[i]) { Ride.MoveTo(spots[i] + Vector3.up * 0.5f); Ride.Stop(); Effects.Shockwave(spots[i], 0.8f); }
                }
            };
        }

        // ---------- rider looks ----------
        private static void RiderMods()
        {
            List<Renderer> hidden = new List<Renderer>();
            Mod m = Add(3, "GHOST RIDER", "invisible", false);
            m.Tick = delegate
            {
                if (Ride.Player == null) return;
                foreach (Renderer r in Ride.Player.GetComponentsInChildren<Renderer>())
                    if (r.enabled) { r.enabled = false; hidden.Add(r); }
            };
            m.Stop = delegate
            {
                foreach (Renderer r in hidden) if (r != null) r.enabled = true;
                hidden.Clear();
            };

            Dictionary<Material, Color> tints = new Dictionary<Material, Color>();
            m = Add(3, "RAINBOW RIDER", "", false);
            m.Tick = delegate
            {
                if (Ride.Player == null) return;
                Color c = Color.HSVToRGB(Mathf.Repeat(Time.time * 0.3f, 1f), 0.8f, 1f);
                foreach (Renderer r in Ride.Player.GetComponentsInChildren<Renderer>())
                {
                    Material mat = r.material;
                    if (!mat.HasProperty("_Color")) continue;
                    if (!tints.ContainsKey(mat)) tints[mat] = mat.color;
                    mat.color = c;
                }
            };
            m.Stop = delegate
            {
                foreach (KeyValuePair<Material, Color> p in tints) if (p.Key != null) p.Key.color = p.Value;
                tints.Clear();
            };

            m = Add(3, "RIDER SIZE", "", true).Slider("Size x", 1.6f, 0.4f, 3f);
            Mod size = m;
            Transform scaled = null;
            Vector3 normal = Vector3.zero;
            m.Tick = delegate
            {
                if (Ride.Player == null) return;
                if (scaled != Ride.Player.transform) { scaled = Ride.Player.transform; normal = scaled.localScale; }
                scaled.localScale = normal * size.Value;
            };
            m.Stop = delegate { if (scaled != null) scaled.localScale = normal; scaled = null; };

            Torch(Add(3, "HEADLIGHT", "", false), false);
            Torch(Add(3, "DISCO TORCH", "", false), true);
        }

        private static void Torch(Mod m, bool disco)
        {
            GameObject go = null;
            Light light = null;
            m.Tick = delegate
            {
                if (go == null)
                {
                    go = new GameObject("DescenderCoolTorch");
                    light = go.AddComponent<Light>();
                    light.type = LightType.Spot;
                    light.range = 60f;
                    light.spotAngle = 70f;
                    light.intensity = 3f;
                }
                Camera cam = Camera.main;
                if (cam == null || Body == null) return;
                go.transform.position = Body.position + Vector3.up;
                go.transform.rotation = cam.transform.rotation;
                light.color = disco ? Color.HSVToRGB(Mathf.Repeat(Time.time, 1f), 1f, 1f) : Color.white;
            };
            m.Stop = delegate { if (go != null) Object.Destroy(go); go = null; };
        }

        // ---------- camera (roll and zoom only, so nothing drifts) ----------
        private static void Roll(float degrees)
        {
            Camera cam = Camera.main;
            if (cam == null) return;
            Vector3 e = cam.transform.eulerAngles;
            e.z = degrees;
            cam.transform.eulerAngles = e;
        }

        private static void CameraMods()
        {
            Add(2, "DRUNK CAM", "", false).Late = delegate { Roll(Mathf.Sin(Time.time * 1.7f) * 14f); };
            Add(2, "CAMERA SHAKE", "", false).Late = delegate { Roll(Random.Range(-2.5f, 2.5f)); };

            Mod m = Add(2, "DUTCH ANGLE", "", false).Slider("Tilt", 15f, -45f, 45f);
            Mod tilt = m;
            m.Late = delegate { Roll(tilt.Value); };

            Add(2, "UPSIDE DOWN", "", false).Late = delegate { Roll(180f); };

            m = Add(2, "SPEED ZOOM", "", false);
            float normal = 0f;
            m.Late = delegate
            {
                Camera cam = Camera.main;
                if (cam == null) return;
                if (normal == 0f) normal = cam.fieldOfView;
                cam.fieldOfView = normal + Mathf.Min(Ride.Speed * 0.35f, 40f);
            };
            m.Stop = delegate
            {
                Camera cam = Camera.main;
                if (cam != null && normal > 0f) cam.fieldOfView = normal;
                normal = 0f;
            };
        }

        // ---------- world ----------
        private static void WorldMods()
        {
            List<Light> off = new List<Light>();
            Mod m = Add(2, "LIGHTS OUT", "use headlight", false);
            m.Start = delegate
            {
                foreach (Light l in Object.FindObjectsOfType<Light>())
                    if (l.enabled && l.name != "DescenderCoolTorch") { l.enabled = false; off.Add(l); }
            };
            m.Stop = delegate
            {
                foreach (Light l in off) if (l != null) l.enabled = true;
                off.Clear();
            };

            m = Add(2, "MUTE GAME", "", false);
            float volume = 1f;
            m.Start = delegate { volume = AudioListener.volume; AudioListener.volume = 0f; };
            m.Stop = delegate { AudioListener.volume = volume; };

            m = Add(2, "EXPLODING PROPS", "", true).Slider("Blast", 600f, 100f, 2000f);
            Mod blast = m;
            float next = 0f;
            m.Physic = delegate
            {
                if (Body == null || Time.time < next) return;
                next = Time.time + 0.15f;
                foreach (Collider c in Physics.OverlapSphere(Body.position, 3f))
                {
                    Rigidbody r = c.attachedRigidbody;
                    if (r == null || Array.IndexOf(Ride.Bodies, r) >= 0) continue;
                    r.AddExplosionForce(blast.Value, Body.position, 5f, 1f);
                    Effects.Shockwave(r.position, 0.08f);
                }
            };

            m = Add(2, "EARTHQUAKE", "", true);
            float quake = 0f;
            m.Physic = delegate
            {
                if (Time.time < quake) return;
                quake = Time.time + 0.2f;
                Vector3 jolt = new Vector3(Random.Range(-1.2f, 1.2f), Random.Range(0f, 1f), Random.Range(-1.2f, 1.2f));
                EachBody(delegate(Vector3 v) { return v + jolt; });
            };
            m.Late = delegate { Roll(Random.Range(-3f, 3f)); };

            Spawner(Add(2, "RAMP SPAWNER", "P", true), KeyCode.P, false);
            Spawner(Add(2, "BOX WALL", "O", true), KeyCode.O, true);

            m = Add(2, "RANDOM GRAVITY", "", true);
            float roll = 0f;
            Vector3 original = Vector3.zero;
            m.Start = delegate { original = Physics.gravity; roll = 0f; };
            m.Tick = delegate
            {
                if (Time.time < roll) return;
                roll = Time.time + 6f;
                float k = Random.Range(0.25f, 1.8f);
                Physics.gravity = original * k;
                Menu.Toast("GRAVITY x" + k.ToString("0.0"));
            };
            m.Stop = delegate { Physics.gravity = original; };

            m = Add(2, "CHAOS MODE", "", false);
            float chaos = 0f;
            Mod last = null;
            m.Tick = delegate
            {
                if (Time.time < chaos) return;
                chaos = Time.time + 8f;
                if (last != null) last.On = false;
                Mod[] pool = { Mods.Rainbow, Mods.Fire, Mods.Fireworks, Mods.Snow, Mods.Orbs, Mods.Lightning, Mods.Stars, Mods.Night };
                last = pool[Random.Range(0, pool.Length)];
                last.On = true;
                Menu.Toast("CHAOS: " + last.Name);
            };
            m.Stop = delegate { if (last != null) last.On = false; last = null; };
        }

        private static void Spawner(Mod m, KeyCode key, bool wall)
        {
            List<GameObject> spawned = new List<GameObject>();
            m.Tick = delegate
            {
                if (!Pressed(key) || Body == null) return;
                Vector3 f = Body.transform.forward;
                f.y = 0f;
                f = f.normalized;
                Quaternion face = Quaternion.LookRotation(f);
                Vector3 side = new Vector3(f.z, 0f, -f.x);
                for (int i = 0; i < (wall ? 15 : 1); i++)
                {
                    GameObject box = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    if (wall)
                    {
                        box.transform.position = Body.position + f * 10f + side * ((i % 5 - 2) * 0.8f) + Vector3.up * (i / 5 * 0.8f);
                        box.transform.rotation = face;
                        box.transform.localScale = new Vector3(0.75f, 0.75f, 0.75f);
                        box.AddComponent<Rigidbody>().mass = 0.5f;
                    }
                    else
                    {
                        box.transform.position = Body.position + f * 7f;
                        box.transform.rotation = face * Quaternion.Euler(-20f, 0f, 0f);
                        box.transform.localScale = new Vector3(3f, 0.2f, 4f);
                    }
                    spawned.Add(box);
                }
            };
            m.Stop = delegate
            {
                foreach (GameObject g in spawned) if (g != null) Object.Destroy(g);
                spawned.Clear();
            };
        }

        // ---------- HUD ----------
        private static void HudMods()
        {
            Mod m = Add(3, "RUN TIMER", "I", false);
            float started = 0f, total = 0f;
            bool running = false;
            m.Tick = delegate
            {
                if (!Pressed(KeyCode.I)) return;
                if (running) total = Time.time - started; else started = Time.time;
                running = !running;
            };
            m.Hud = delegate
            {
                float t = running ? Time.time - started : total;
                Draw.Pill(new Rect(Screen.width * 0.5f - 100f, 70f, 200f, 36f), t.ToString("0.00") + " s", 18, Menu.Accent, running ? 0.7f : 0.2f);
            };

            Add(3, "CROSSHAIR", "grapple aim", false).Hud = delegate
            {
                Draw.Sprite(Draw.Ring, Screen.width * 0.5f, Screen.height * 0.5f, 22f, Menu.Accent);
                Draw.Sprite(Draw.Disc, Screen.width * 0.5f, Screen.height * 0.5f, 4f, Color.white);
            };

            Add(3, "COMPASS", "", false).Hud = delegate
            {
                Camera cam = Camera.main;
                if (cam == null) return;
                string[] names = { "N", "NE", "E", "SE", "S", "SW", "W", "NW" };
                float yaw = cam.transform.eulerAngles.y;
                for (int i = 0; i < 8; i++)
                {
                    float d = Mathf.Repeat(i * 45f - yaw + 180f, 360f) - 180f;
                    if (Mathf.Abs(d) > 90f) continue;
                    Draw.Text(new Rect(Screen.width * 0.5f + d * 3f - 25f, 40f, 50f, 24f), names[i], 16, Menu.Accent, TextAnchor.MiddleCenter);
                }
            };

            Add(3, "ALTITUDE", "", false).Hud = delegate
            {
                if (Body != null) Draw.Pill(new Rect(20f, Screen.height - 60f, 190f, 34f), "ALT " + Mathf.RoundToInt(Body.position.y) + " m", 14, Menu.Accent, 0.3f);
            };

            m = Add(3, "G-METER", "", false);
            float g = 1f;
            Vector3 lastVel = Vector3.zero;
            m.Physic = delegate
            {
                if (Body == null) return;
                g = Mathf.Lerp(g, (Body.velocity - lastVel).magnitude / Time.fixedDeltaTime / 9.81f, 0.15f);
                lastVel = Body.velocity;
            };
            m.Hud = delegate
            {
                Draw.Pill(new Rect(20f, Screen.height - 100f, 190f, 34f), g.ToString("0.0") + " G", 14, Menu.Accent, Mathf.Clamp01(g / 4f));
            };

            m = Add(3, "STUNT SCORE", "", false);
            float score = 0f, air = 0f;
            m.Tick = delegate
            {
                if (Body == null) return;
                if (Mathf.Abs(Body.velocity.y) > 2.5f) air += Dt;
                else
                {
                    if (air > 0.6f) { float won = Mathf.Floor(air * air * 100f); score += won; Menu.Toast("AIR +" + won); }
                    air = 0f;
                }
            };
            m.Hud = delegate
            {
                Draw.Pill(new Rect(20f, 20f, 210f, 36f), "SCORE " + score, 17, Menu.Accent, 0.4f);
            };
        }
    }
}
