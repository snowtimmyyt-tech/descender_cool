using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;
using Random = UnityEngine.Random;

namespace DescenderCool
{
    // Riding, world, game modes, ghost replay and graphics settings.
    public static partial class Extras
    {
        private const int MODES = 10;

        private static void SandboxStyle()
        {
            Riding();
            Scenery();
            Goofy();
            GameModes();
            Replay();
            GraphicsMods();
        }

        private static Mod Phys(int tab, string name, string key, string label, float value, float min, float max)
        {
            Mod m = Add(tab, name, key, true);
            if (label != null) m.Slider(label, value, min, max);
            return m;
        }

        private static float Axis(KeyCode plus, KeyCode minus) { return (Held(plus) ? 1f : 0f) - (Held(minus) ? 1f : 0f); }

        private static void Torque(Vector3 turn)
        {
            if (Body != null) Body.angularVelocity = Body.angularVelocity + turn * Time.fixedDeltaTime;
        }

        // ---------- riding ----------
        private static void Riding()
        {
            Mod accel = Phys(RIDE, "ACCELERATION", "hold W", "Extra push", 10f, 2f, 40f);
            accel.Physic = delegate { if (Body != null && Held(KeyCode.W) && !InAir) Nudge(Body.transform.forward * (accel.Value * Time.fixedDeltaTime)); };

            Mod quick = Phys(RIDE, "QUICK BRAKE", "hold S", "Brake power", 4f, 1f, 10f);
            quick.Physic = delegate
            {
                if (!Held(KeyCode.S) || InAir) return;
                float keep = Mathf.Clamp01(1f - quick.Value * Time.fixedDeltaTime);
                EachBody(delegate(Vector3 v) { return v * keep; });
            };

            Phys(RIDE, "AUTO BALANCE", "", null, 0f, 0f, 0f).Physic = delegate
            {
                if (Body == null) return;
                Vector3 tip = Vector3.Cross(Body.transform.up, Vector3.up);
                Body.angularVelocity = Body.angularVelocity * 0.92f + tip * 2.5f;
            };

            Mod com = Phys(RIDE, "CENTER OF MASS", "", "Height", -0.4f, -1f, 1f);
            Rigidbody shifted = null;
            com.Tick = delegate
            {
                if (Body == null) return;
                shifted = Body;
                shifted.centerOfMass = new Vector3(0f, com.Value, 0f);
            };
            com.Stop = delegate { if (shifted != null) shifted.ResetCenterOfMass(); shifted = null; };

            Mod hop = Phys(TRICKS, "HOP FORCE", "Space", "Hop power", 4f, 1f, 12f);
            hop.Tick = delegate { if (Pressed(KeyCode.Space) && !InAir) Nudge(Vector3.up * hop.Value); };

            Mod wheelie = Phys(TRICKS, "WHEELIE FORCE", "hold Q", "Lift", 12f, 4f, 30f);
            wheelie.Physic = delegate { if (Body != null && Held(KeyCode.Q)) Torque(Body.transform.right * -wheelie.Value); };

            Mod lean = Phys(TRICKS, "LEAN STRENGTH", "A / D", "Lean", 6f, 2f, 20f);
            lean.Physic = delegate { if (Body != null) Torque(Body.transform.forward * (-lean.Value * Axis(KeyCode.D, KeyCode.A))); };

            Mod rot = Phys(TRICKS, "ROTATION SPEED", "A / D in air", "Spin", 10f, 3f, 30f);
            rot.Physic = delegate { if (InAir) Torque(Vector3.up * (rot.Value * Axis(KeyCode.D, KeyCode.A))); };

            Mod control = Phys(TRICKS, "AIR CONTROL", "arrows in air", "Control", 8f, 2f, 24f);
            control.Physic = delegate
            {
                if (!InAir || Body == null) return;
                Torque(Body.transform.right * (control.Value * Axis(KeyCode.UpArrow, KeyCode.DownArrow)));
                Torque(Vector3.up * (control.Value * Axis(KeyCode.RightArrow, KeyCode.LeftArrow)));
            };

            Mod pump = Phys(RIDE, "PUMP STRENGTH", "dips add speed", "Pump", 0.5f, 0.1f, 2f);
            float lastY = 0f;
            pump.Physic = delegate
            {
                if (Body == null) return;
                float y = Body.velocity.y;
                if (lastY < -1f && y > lastY && !InAir) Nudge(Body.transform.forward * ((y - lastY) * pump.Value));
                lastY = y;
            };

            Mod fly = Phys(RIDE, "FLY MODE", "WASD, Space, Ctrl", "Fly speed", 20f, 5f, 60f);
            fly.Physic = delegate
            {
                Camera cam = Camera.main;
                if (cam == null || Body == null) return;
                Vector3 want = cam.transform.forward * Axis(KeyCode.W, KeyCode.S) + cam.transform.right * Axis(KeyCode.D, KeyCode.A)
                             + Vector3.up * Axis(KeyCode.Space, KeyCode.LeftControl);
                Vector3 v = want * fly.Value;
                EachBody(delegate(Vector3 old) { return v; });
            };

            Mod respawn = Phys(RIDE, "INSTANT RESPAWN", "R", null, 0f, 0f, 0f);
            Vector3 ground = Vector3.zero;
            bool known = false;
            float next = 0f;
            respawn.Tick = delegate
            {
                if (Body == null) return;
                if (Time.time > next && !InAir) { next = Time.time + 2f; ground = Body.position; known = true; }
                if (known && Pressed(KeyCode.R)) { Ride.MoveTo(ground + Vector3.up * 0.5f); Ride.Stop(); }
            };

            Mod grip = Phys(WORLD, "ICE GRIP", "", null, 0f, 0f, 0f);
            Dictionary<Collider, PhysicMaterial> was = new Dictionary<Collider, PhysicMaterial>();
            PhysicMaterial ice = null;
            grip.Tick = delegate
            {
                if (Ride.Player == null) return;
                if (ice == null)
                {
                    ice = new PhysicMaterial("ice");
                    ice.dynamicFriction = 0f; ice.staticFriction = 0f;
                    ice.frictionCombine = PhysicMaterialCombine.Minimum;
                }
                foreach (Collider c in Ride.Player.GetComponentsInChildren<Collider>())
                {
                    if (was.ContainsKey(c)) continue;
                    was[c] = c.sharedMaterial;
                    c.sharedMaterial = ice;
                }
            };
            grip.Stop = delegate
            {
                foreach (KeyValuePair<Collider, PhysicMaterial> p in was) if (p.Key != null) p.Key.sharedMaterial = p.Value;
                was.Clear();
            };
        }

        // ---------- scenery and sound ----------
        private static void Scenery()
        {
            Mod day = Add(WORLD, "TIME OF DAY", "", false).Slider("Hour", 18f, 0f, 24f);
            Dictionary<Light, Quaternion> suns = new Dictionary<Light, Quaternion>();
            day.Start = delegate
            {
                foreach (Light l in Object.FindObjectsOfType<Light>())
                    if (l.type == LightType.Directional) suns[l] = l.transform.rotation;
            };
            day.Late = delegate
            {
                Quaternion q = Quaternion.Euler((day.Value - 6f) * 15f, -30f, 0f);
                foreach (Light l in suns.Keys) if (l != null) l.transform.rotation = q;
            };
            day.Stop = delegate
            {
                foreach (KeyValuePair<Light, Quaternion> p in suns) if (p.Key != null) p.Key.transform.rotation = p.Value;
                suns.Clear();
            };

            Mod sky = Add(WORLD, "SKY COLOUR", "", false).Slider("Hue", 0.75f, 0f, 1f);
            Camera painted = null;
            CameraClearFlags flags = CameraClearFlags.Skybox;
            Color background = Color.white;
            sky.Late = delegate
            {
                Camera cam = Camera.main;
                if (cam == null) return;
                if (painted != cam) { painted = cam; flags = cam.clearFlags; background = cam.backgroundColor; }
                cam.clearFlags = CameraClearFlags.SolidColor;
                cam.backgroundColor = Color.HSVToRGB(sky.Value, 0.7f, 0.9f);
            };
            sky.Stop = delegate
            {
                if (painted != null) { painted.clearFlags = flags; painted.backgroundColor = background; }
                painted = null;
            };

            Mod trees = Add(WORLD, "HIDE FOLIAGE", "", false);
            trees.Tick = delegate { foreach (Terrain t in Object.FindObjectsOfType<Terrain>()) t.drawTreesAndFoliage = false; };
            trees.Stop = delegate { foreach (Terrain t in Object.FindObjectsOfType<Terrain>()) t.drawTreesAndFoliage = true; };

            Mod storm = Add(WORLD, "STORM", "", false);
            float strike = 0f, flash = 0f;
            storm.Tick = delegate
            {
                Camera cam = Camera.main;
                if (cam == null) return;
                for (int i = 0; i < 2; i++)
                    Fx.Add(true, cam.transform.position + cam.transform.forward * 9f + Random.insideUnitSphere * 10f + Vector3.up * 3f,
                           new Vector3(5f, -14f, 0f), new Color(0.6f, 0.75f, 1f, 0.7f), 1f, 0.08f, 0f, false);
                if (Time.time > strike) { strike = Time.time + Random.Range(4f, 10f); flash = 0.3f; }
                flash -= Dt;
            };
            storm.Hud = delegate { Tint(0.02f, 0.03f, 0.1f, 0.25f); if (flash > 0f) Tint(0.8f, 0.85f, 1f, flash); };

            Mod music = Add(WORLD, "MUSIC OFF", "", false);
            List<AudioSource> muted = new List<AudioSource>();
            music.Tick = delegate
            {
                foreach (AudioSource a in Object.FindObjectsOfType<AudioSource>())
                    if (!a.mute && a.clip != null && a.clip.length > 45f) { a.mute = true; muted.Add(a); }
            };
            music.Stop = delegate { foreach (AudioSource a in muted) if (a != null) a.mute = false; muted.Clear(); };
        }

        // ---------- fun ----------
        private static void Goofy()
        {
            Mod head = Add(RIDER, "BIG HEAD", "", false).Slider("Head x", 3f, 1.5f, 6f);
            Dictionary<Transform, Vector3> heads = new Dictionary<Transform, Vector3>();
            head.Start = delegate
            {
                if (Ride.Player == null) return;
                foreach (Transform t in Ride.Player.GetComponentsInChildren<Transform>())
                    if (t.name.ToLower().EndsWith("head")) heads[t] = t.localScale;
                if (heads.Count == 0) Menu.Toast("No head bone found");
            };
            head.Late = delegate { foreach (KeyValuePair<Transform, Vector3> p in heads) if (p.Key != null) p.Key.localScale = p.Value * head.Value; };
            head.Stop = delegate
            {
                foreach (KeyValuePair<Transform, Vector3> p in heads) if (p.Key != null) p.Key.localScale = p.Value;
                heads.Clear();
            };

            Mod squash = Add(RIDER, "CARTOON SQUASH", "", true);
            Transform body = null;
            Vector3 normal = Vector3.zero;
            squash.Late = delegate
            {
                if (Ride.Player == null || Body == null) return;
                if (body != Ride.Player.transform) { body = Ride.Player.transform; normal = body.localScale; }
                float k = Mathf.Clamp(Body.velocity.y * 0.03f, -0.35f, 0.35f);
                body.localScale = new Vector3(normal.x * (1f - k), normal.y * (1f + k), normal.z * (1f - k));
            };
            squash.Stop = delegate { if (body != null) body.localScale = normal; body = null; };

            List<GameObject> paint = new List<GameObject>();
            Mod painter = Add(TRAILS, "TRAIL PAINTER", "", false);
            Vector3 last = Vector3.zero;
            painter.Tick = delegate
            {
                if (Body == null || (Body.position - last).magnitude < 0.8f) return;
                last = Body.position;
                GameObject dot = Blob(PrimitiveType.Sphere, last - Vector3.up * 0.3f, Vector3.one * 0.25f, Color.HSVToRGB(Mathf.Repeat(Time.time * 0.2f, 1f), 0.9f, 1f), false);
                paint.Add(dot);
                if (paint.Count > 400) { Object.Destroy(paint[0]); paint.RemoveAt(0); }
            };
            painter.Stop = delegate { Clear(paint); };

            Mod horn = Add(RIDER, "AIRHORN", "Home", false);
            GameObject speaker = null;
            horn.Tick = delegate
            {
                if (!Pressed(KeyCode.Home)) return;
                if (speaker == null)
                {
                    speaker = new GameObject("DescenderCoolHorn");
                    AudioSource source = speaker.AddComponent<AudioSource>();
                    float[] data = new float[35000];
                    for (int i = 0; i < data.Length; i++)
                    {
                        float t = i / 44100f;
                        data[i] = (Mathf.Repeat(t * 440f, 1f) + Mathf.Repeat(t * 554f, 1f) + Mathf.Repeat(t * 659f, 1f) - 1.5f) * 0.2f;
                    }
                    AudioClip clip = AudioClip.Create("horn", data.Length, 1, 44100, false);
                    clip.SetData(data, 0);
                    source.clip = clip;
                }
                speaker.GetComponent<AudioSource>().Play();
            };
            horn.Stop = delegate { if (speaker != null) Object.Destroy(speaker); speaker = null; };
        }

        private static GameObject Blob(PrimitiveType shape, Vector3 at, Vector3 size, Color color, bool solid)
        {
            GameObject g = GameObject.CreatePrimitive(shape);
            g.transform.position = at;
            g.transform.localScale = size;
            g.GetComponent<Renderer>().material.color = color;
            if (!solid) Object.Destroy(g.GetComponent<Collider>());
            return g;
        }

        private static void Clear(List<GameObject> list)
        {
            foreach (GameObject g in list) if (g != null) Object.Destroy(g);
            list.Clear();
        }

        // ---------- game modes ----------
        private static void Rain(string name, float every, float size, Color color, float height)
        {
            Mod m = Phys(MODES, name, "", null, 0f, 0f, 0f);
            List<GameObject> rocks = new List<GameObject>();
            float next = 0f;
            m.Tick = delegate
            {
                if (Body == null || Time.time < next) return;
                next = Time.time + every;
                Vector3 heading = Body.velocity; heading.y = 0f;
                Vector3 at = Body.position + heading * 1.2f + new Vector3(Random.Range(-6f, 6f), height, Random.Range(-6f, 6f));
                GameObject g = Blob(PrimitiveType.Sphere, at, Vector3.one * size, color, true);
                g.AddComponent<Rigidbody>().mass = size * 6f;
                rocks.Add(g);
                if (rocks.Count > 40) { Object.Destroy(rocks[0]); rocks.RemoveAt(0); }
            };
            m.Stop = delegate { Clear(rocks); };
        }

        private static void GameModes()
        {
            Rain("BOULDER DODGE", 1.2f, 1.8f, new Color(0.35f, 0.28f, 0.22f), 12f);
            Rain("AVALANCHE", 0.12f, 0.9f, new Color(0.93f, 0.95f, 1f), 9f);

            Mod lava = Phys(MODES, "LAVA RISING", "", "Rise speed", 1.5f, 0.5f, 6f);
            GameObject floor = null;
            float level = 0f;
            lava.Tick = delegate
            {
                if (Body == null) return;
                if (floor == null)
                {
                    level = Body.position.y - 40f;
                    floor = Blob(PrimitiveType.Cube, Vector3.zero, new Vector3(600f, 0.5f, 600f), new Color(1f, 0.25f, 0f), false);
                }
                level += lava.Value * Dt;
                floor.transform.position = new Vector3(Body.position.x, level, Body.position.z);
                if (Body.position.y < level) { lava.On = false; Menu.Toast("THE LAVA GOT YOU"); }
            };
            lava.Stop = delegate { if (floor != null) Object.Destroy(floor); floor = null; };

            Mod police = Phys(MODES, "POLICE CHASE", "", "Cop speed", 9f, 4f, 30f);
            GameObject cop = null;
            float began = 0f;
            police.Tick = delegate
            {
                if (Body == null) return;
                if (cop == null)
                {
                    cop = Blob(PrimitiveType.Capsule, Body.position - Body.transform.forward * 25f, new Vector3(1f, 1.2f, 1f), new Color(0.1f, 0.2f, 1f), false);
                    began = Time.time;
                }
                cop.transform.position = Vector3.MoveTowards(cop.transform.position, Body.position, police.Value * Dt);
                Color c = Mathf.Repeat(Time.time * 4f, 1f) < 0.5f ? new Color(1f, 0.1f, 0.1f) : new Color(0.1f, 0.3f, 1f);
                Fx.Add(true, cop.transform.position + Vector3.up * 1.5f, Vector3.zero, c, 0.15f, 1f, 0f, false);
                if ((cop.transform.position - Body.position).magnitude < 1.2f)
                {
                    police.On = false;
                    Menu.Toast("BUSTED after " + Mathf.RoundToInt(Time.time - began) + " s");
                }
            };
            police.Stop = delegate { if (cop != null) Object.Destroy(cop); cop = null; };

            Mod survive = Phys(MODES, "SURVIVAL", "stay moving", null, 0f, 0f, 0f);
            float health = 100f, alive = 0f;
            survive.Start = delegate { health = 100f; alive = 0f; };
            survive.Tick = delegate
            {
                if (Body == null || Menu.Open) return;
                alive += Dt;
                health = Mathf.Clamp(health + (Ride.Speed > 20f ? 8f : -12f) * Dt, 0f, 100f);
                if (health <= 0f) { survive.On = false; Menu.Toast("SURVIVED " + Mathf.RoundToInt(alive) + " s"); }
            };
            survive.Hud = delegate
            {
                float x = Screen.width * 0.5f - 150f;
                Draw.Box(new Rect(x, 120f, 300f, 14f), new Color(0f, 0f, 0f, 0.6f));
                Draw.Box(new Rect(x, 120f, health * 3f, 14f), Color.HSVToRGB(health / 300f, 1f, 1f));
            };

            Mod attack = Phys(MODES, "TRICK ATTACK", "60 s of airtime", null, 0f, 0f, 0f);
            float left = 60f, points = 0f, best = 0f;
            attack.Start = delegate { left = 60f; points = 0f; };
            attack.Tick = delegate
            {
                if (Menu.Open) return;
                left -= Dt;
                if (InAir) points += Dt * (100f + Body.angularVelocity.magnitude * 60f);
                if (left > 0f) return;
                best = Mathf.Max(best, points);
                attack.On = false;
                Menu.Toast("SCORE " + Mathf.RoundToInt(points) + "   BEST " + Mathf.RoundToInt(best));
            };
            attack.Hud = delegate
            {
                Draw.Pill(new Rect(Screen.width * 0.5f - 130f, 150f, 260f, 38f), Mathf.CeilToInt(left) + " s    " + Mathf.RoundToInt(points), 18, Menu.Accent, 0.6f);
            };
        }

        // ---------- ghost replay ----------
        private static void Replay()
        {
            List<Vector3> run = new List<Vector3>();
            Mod record = Add(MODES, "GHOST RECORD", "on, ride, off", false);
            record.Start = delegate { run.Clear(); };
            record.Physic = delegate { if (Body != null && run.Count < 30000) run.Add(Body.position); };

            Mod play = Add(MODES, "GHOST PLAY", "race your run", false);
            GameObject ghost = null;
            int frame = 0;
            play.Start = delegate { frame = 0; if (run.Count == 0) { Menu.Toast("Record a run first"); play.On = false; } };
            play.Physic = delegate
            {
                if (run.Count == 0) return;
                if (ghost == null) ghost = Blob(PrimitiveType.Capsule, run[0], new Vector3(0.7f, 0.8f, 0.7f), new Color(0.4f, 0.9f, 1f), false);
                ghost.transform.position = run[frame];
                Fx.Add(true, run[frame], Vector3.zero, new Color(0.4f, 0.9f, 1f, 0.6f), 0.5f, 0.4f, 0f, false);
                frame = (frame + 1) % run.Count;
            };
            play.Stop = delegate { if (ghost != null) Object.Destroy(ghost); ghost = null; };
        }

        // ---------- graphics settings ----------
        private static void Quality(string name, Step apply, Step remember, Step restore)
        {
            Mod m = Add(SCREEN, name, "setting", false);
            m.Start = remember;
            m.Tick = apply;
            m.Stop = restore;
        }

        private static void GraphicsMods()
        {
            ShadowQuality shadows = ShadowQuality.All;
            float distance = 0f, bias = 0f;
            int aa = 0, vsync = 0, mips = 0;
            bool soft = false;
            Quality("SHADOWS OFF", delegate { QualitySettings.shadows = ShadowQuality.Disable; },
                    delegate { shadows = QualitySettings.shadows; }, delegate { QualitySettings.shadows = shadows; });
            Quality("FAR SHADOWS", delegate { QualitySettings.shadowDistance = 400f; },
                    delegate { distance = QualitySettings.shadowDistance; }, delegate { QualitySettings.shadowDistance = distance; });
            Quality("MAX ANTI-ALIAS", delegate { QualitySettings.antiAliasing = 8; },
                    delegate { aa = QualitySettings.antiAliasing; }, delegate { QualitySettings.antiAliasing = aa; });
            Quality("VSYNC OFF", delegate { QualitySettings.vSyncCount = 0; },
                    delegate { vsync = QualitySettings.vSyncCount; }, delegate { QualitySettings.vSyncCount = vsync; });
            Quality("SOFT PARTICLES", delegate { QualitySettings.softParticles = true; },
                    delegate { soft = QualitySettings.softParticles; }, delegate { QualitySettings.softParticles = soft; });
            Quality("POTATO TEXTURES", delegate { QualitySettings.masterTextureLimit = 3; },
                    delegate { mips = QualitySettings.masterTextureLimit; }, delegate { QualitySettings.masterTextureLimit = mips; });
            Quality("HIGH DETAIL", delegate { QualitySettings.lodBias = 4f; },
                    delegate { bias = QualitySettings.lodBias; }, delegate { QualitySettings.lodBias = bias; });

            List<Canvas> hidden = new List<Canvas>();
            Mod hud = Add(SCREEN, "HIDE GAME HUD", "for screenshots", false);
            hud.Tick = delegate
            {
                foreach (Canvas c in Object.FindObjectsOfType<Canvas>())
                    if (c.enabled) { c.enabled = false; hidden.Add(c); }
            };
            hud.Stop = delegate { foreach (Canvas c in hidden) if (c != null) c.enabled = true; hidden.Clear(); };

            Add(HUD, "BIG MENU", "", false).Slider("Menu size x", 1.1f, 0.6f, 1.3f);
        }
    }
}
