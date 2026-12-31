using UnityEngine;
using Random = UnityEngine.Random;

namespace DescenderCool
{
    // Fifty more: trails, weather, screen filters, physics tricks and readouts.
    public static partial class Extras
    {
        private static void FiftyMore()
        {
            Trails();
            Weathers();
            Filters();
            PhysicsTricks();
            Readouts();
        }

        // ---------- 15 trails ----------
        private static void Trail(string name, Color a, Color b, float size, float life, float gravity, float spread, bool star)
        {
            Mod m = Add(TRAILS, name, "", false);
            float next = 0f;
            m.Tick = delegate
            {
                if (Body == null || Ride.Speed < 3f || Time.time < next) return;
                next = Time.time + 0.025f;
                Vector3 at = Body.position - Body.velocity.normalized * 0.7f + Random.insideUnitSphere * 0.2f;
                Fx.Add(true, at, Random.insideUnitSphere * spread, Color.Lerp(a, b, Random.value), life, size, gravity, star);
            };
        }

        private static void Trails()
        {
            Trail("ICE TRAIL", new Color(0.7f, 0.9f, 1f), Color.white, 0.35f, 1f, 1f, 0.6f, true);
            Trail("LAVA TRAIL", new Color(1f, 0.15f, 0f), new Color(1f, 0.7f, 0f), 0.6f, 0.9f, 6f, 1f, false);
            Trail("GOLD DUST", new Color(1f, 0.75f, 0.1f), new Color(1f, 0.95f, 0.6f), 0.22f, 1.3f, 2f, 1.5f, true);
            Trail("SHADOW TRAIL", new Color(0f, 0f, 0f, 0.8f), new Color(0.2f, 0f, 0.3f, 0.8f), 0.8f, 0.8f, 0f, 0.3f, false);
            Trail("NEON PINK", new Color(1f, 0.1f, 0.6f), new Color(1f, 0.5f, 0.9f), 0.4f, 1.2f, 0f, 0f, false);
            Trail("VOLT TRAIL", new Color(0.3f, 0.7f, 1f), Color.white, 0.3f, 0.25f, 0f, 9f, true);
            Trail("SMOKE TRAIL", new Color(0.5f, 0.5f, 0.55f, 0.5f), new Color(0.8f, 0.8f, 0.8f, 0.5f), 0.9f, 1.6f, -1.2f, 0.7f, false);
            Trail("LEAF TRAIL", new Color(0.2f, 0.7f, 0.15f), new Color(0.8f, 0.6f, 0.1f), 0.2f, 1.4f, 4f, 2.5f, true);
            Trail("CANDY TRAIL", new Color(1f, 0.3f, 0.3f), new Color(0.3f, 1f, 0.9f), 0.3f, 1f, 3f, 1.5f, false);
            Trail("PLASMA TRAIL", new Color(0.55f, 0.1f, 1f), new Color(0.1f, 0.9f, 1f), 0.7f, 0.5f, 0f, 0.5f, false);
            Trail("GHOST TRAIL", new Color(1f, 1f, 1f, 0.3f), new Color(0.6f, 0.8f, 1f, 0.3f), 1.2f, 0.7f, -0.5f, 0.1f, false);
            Trail("STARDUST", new Color(0.8f, 0.7f, 1f), Color.white, 0.18f, 2f, 0f, 1.2f, true);
            Trail("PIXEL TRAIL", new Color(0f, 1f, 0.3f), new Color(1f, 1f, 0f), 0.15f, 0.9f, 0f, 2f, false);
            Trail("WATER SPRAY", new Color(0.3f, 0.6f, 1f, 0.8f), new Color(0.8f, 0.95f, 1f, 0.8f), 0.2f, 0.7f, 12f, 3.5f, false);
            Trail("EMBERS", new Color(1f, 0.4f, 0f), new Color(1f, 0.1f, 0f), 0.14f, 1.8f, -2f, 1.8f, false);
        }

        // ---------- 8 kinds of weather ----------
        private static void Weather(string name, Color a, Color b, float fall, float drift, float size, bool star)
        {
            Mod m = Add(WEATHER, name, "weather", false);
            float next = 0f;
            m.Tick = delegate
            {
                Camera cam = Camera.main;
                if (cam == null || Time.time < next) return;
                next = Time.time + 0.02f;
                Vector3 at = cam.transform.position + cam.transform.forward * 9f + Random.insideUnitSphere * 10f + Vector3.up * 3f;
                Vector3 move = new Vector3(Random.Range(-drift, drift), -fall, Random.Range(-drift, drift));
                Fx.Add(true, at, move, Color.Lerp(a, b, Random.value), 2.2f, size, 0f, star);
            };
        }

        private static void Weathers()
        {
            Weather("RAIN", new Color(0.5f, 0.65f, 1f, 0.7f), new Color(0.8f, 0.9f, 1f, 0.7f), 11f, 0.2f, 0.07f, false);
            Weather("ASH FALL", new Color(0.3f, 0.3f, 0.3f), new Color(0.65f, 0.65f, 0.65f), 1f, 0.8f, 0.1f, false);
            Weather("BLOSSOMS", new Color(1f, 0.6f, 0.75f), new Color(1f, 0.85f, 0.9f), 1.2f, 1.4f, 0.14f, true);
            Weather("FIREFLIES", new Color(0.8f, 1f, 0.2f), new Color(1f, 0.85f, 0.3f), 0f, 0.7f, 0.12f, false);
            Weather("GOLD RAIN", new Color(1f, 0.75f, 0.1f), new Color(1f, 0.95f, 0.5f), 5f, 0.3f, 0.12f, true);
            Weather("BUBBLE STORM", new Color(0.5f, 0.9f, 1f, 0.6f), new Color(1f, 0.7f, 1f, 0.6f), -1.5f, 1f, 0.25f, false);
            Weather("AUTUMN", new Color(0.9f, 0.3f, 0.05f), new Color(1f, 0.75f, 0.1f), 1.8f, 1.8f, 0.17f, true);
            Weather("SPACE DUST", new Color(0.7f, 0.5f, 1f), Color.white, 0.2f, 0.2f, 0.06f, true);
        }

        // ---------- 10 screen filters ----------
        private static void Filter(string name, Step draw)
        {
            Add(2, name, "filter", false).Hud = draw;
        }

        private static void Tint(float r, float g, float b, float a)
        {
            Draw.Box(new Rect(0f, 0f, Screen.width, Screen.height), new Color(r, g, b, a));
        }

        private static void Edges(Color c, float size)
        {
            float w = Screen.width, h = Screen.height;
            for (int i = 0; i <= 8; i++)
            {
                Draw.Sprite(Draw.Glow, w * i / 8f, 0f, size, c);
                Draw.Sprite(Draw.Glow, w * i / 8f, h, size, c);
                if (i == 0 || i == 8) continue;
                Draw.Sprite(Draw.Glow, 0f, h * i / 8f, size, c);
                Draw.Sprite(Draw.Glow, w, h * i / 8f, size, c);
            }
        }

        private static void Filters()
        {
            Filter("SEPIA", delegate { Tint(0.55f, 0.35f, 0.12f, 0.28f); });
            Filter("NIGHT VISION", delegate { Tint(0.05f, 0.9f, 0.15f, 0.25f); Edges(new Color(0f, 0.1f, 0f, 0.8f), Screen.height * 0.6f); });
            Filter("HEAT VISION", delegate { Tint(1f, 0.25f, 0f, 0.22f); });
            Filter("ICE VISION", delegate { Tint(0.4f, 0.75f, 1f, 0.15f); Edges(new Color(0.85f, 0.95f, 1f, 0.6f), Screen.height * 0.35f); });
            Filter("VAPORWAVE", delegate
            {
                Draw.Box(new Rect(0f, 0f, Screen.width, Screen.height * 0.5f), new Color(1f, 0.2f, 0.8f, 0.14f));
                Draw.Box(new Rect(0f, Screen.height * 0.5f, Screen.width, Screen.height * 0.5f), new Color(0.1f, 0.8f, 1f, 0.14f));
            });
            Filter("CINEMA BARS", delegate
            {
                float bar = Screen.height * 0.11f;
                Draw.Box(new Rect(0f, 0f, Screen.width, bar), new Color(0f, 0f, 0f, 1f));
                Draw.Box(new Rect(0f, Screen.height - bar, Screen.width, bar), new Color(0f, 0f, 0f, 1f));
            });
            Filter("VIGNETTE", delegate { Edges(new Color(0f, 0f, 0f, 0.75f), Screen.height * 0.55f); });
            Filter("SCANLINES", delegate
            {
                for (int y = 0; y < Screen.height; y += 5)
                    Draw.Box(new Rect(0f, y, Screen.width, 2f), new Color(0f, 0f, 0f, 0.22f));
            });
            Filter("TUNNEL VISION", delegate { Edges(new Color(0f, 0f, 0f, 1f), Screen.height * (0.5f + Mathf.Clamp01(Ride.Speed / 100f) * 0.5f)); });
            Filter("UNDERWATER", delegate
            {
                Tint(0f, 0.3f, 0.55f, 0.3f);
                for (int i = 0; i < 24; i++)
                {
                    float x = Mathf.Repeat(i * 167f, Screen.width) + Mathf.Sin(Time.unscaledTime * 2f + i) * 14f;
                    float y = Screen.height - Mathf.Repeat(Time.unscaledTime * (40f + i % 5 * 20f) + i * 113f, Screen.height);
                    Draw.Sprite(Draw.Ring, x, y, 8f + i % 4 * 6f, new Color(0.8f, 0.95f, 1f, 0.5f));
                }
            });
        }

        // ---------- 10 physics tricks ----------
        private static void Force(string name, string key, Step step)
        {
            Add(0, name, key, true).Physic = step;
        }

        private static void Nudge(Vector3 push)
        {
            EachBody(delegate(Vector3 v) { return v + push; });
        }

        private static void OnLanding(string name, Step act)
        {
            bool falling = false;
            Add(0, name, "", true).Physic = delegate
            {
                if (Body == null) return;
                if (Body.velocity.y < -5f) falling = true;
                if (!falling || Body.velocity.y < -1.5f) return;
                falling = false;
                act();
            };
        }

        private static void PhysicsTricks()
        {
            Force("AIR FLOAT", "", delegate { if (InAir) Nudge(Vector3.up * (5f * Time.fixedDeltaTime)); });
            Force("WAVE RIDE", "", delegate { Nudge(Vector3.up * (Mathf.Sin(Time.time * 4f) * 12f * Time.fixedDeltaTime)); });

            float next = 0f;
            Force("PULSE BOOST", "every 3s", delegate
            {
                if (Body == null || Time.time < next || Body.velocity.magnitude < 2f) return;
                next = Time.time + 3f;
                Nudge(Body.velocity.normalized * 6f);
                Effects.Shockwave(Body.position, 0.55f);
            });

            OnLanding("LANDING BOOST", delegate { Nudge(Body.velocity.normalized * 7f); });
            OnLanding("LANDING HOP", delegate { Nudge(Vector3.up * 6f); });

            Force("AIR STEER", "A / D in air", delegate
            {
                if (!InAir) return;
                float turn = (Held(KeyCode.D) ? 1f : 0f) - (Held(KeyCode.A) ? 1f : 0f);
                if (turn != 0f) Nudge(Body.transform.right * (turn * 9f * Time.fixedDeltaTime));
            });

            Force("AIR DIVE", "hold S in air", delegate
            {
                if (InAir && Held(KeyCode.S)) Nudge(Vector3.up * (-25f * Time.fixedDeltaTime));
            });

            Force("DRAG CHUTE", "", delegate
            {
                EachBody(delegate(Vector3 v) { return v * (1f - 0.35f * Time.fixedDeltaTime); });
            });

            Force("NITRO", "hold Left Ctrl", delegate
            {
                if (Body == null || !Held(KeyCode.LeftControl)) return;
                Vector3 dir = Body.velocity.magnitude > 2f ? Body.velocity.normalized : Body.transform.forward;
                Nudge(dir * (55f * Time.fixedDeltaTime));
                Fx.Add(true, Body.position - dir, -dir * 6f, new Color(0.2f, 0.5f, 1f), 0.4f, 0.6f, 0f, false);
            });

            Mod m = Add(0, "BULLET AIR", "slow-mo jumps", true);
            bool slowed = false;
            m.Tick = delegate
            {
                if (Time.timeScale <= 0f) return;
                if (InAir && !Menu.Open) { Time.timeScale = 0.5f; slowed = true; }
                else if (slowed) { Time.timeScale = 1f; slowed = false; }
            };
            m.Stop = delegate { if (slowed && Time.timeScale > 0f) Time.timeScale = 1f; slowed = false; };
        }

        // ---------- 7 readouts ----------
        private static void Readout(Mod m, int row, VoidText text)
        {
            m.Hud = delegate
            {
                Draw.Pill(new Rect(Screen.width - 250f, 210f + row * 40f, 230f, 34f), text(), 14, Menu.Accent, 0.3f);
            };
        }

        private delegate string VoidText();

        private static void Readouts()
        {
            Readout(Add(3, "REAL CLOCK", "", false), 0, delegate { return System.DateTime.Now.ToString("HH:mm:ss"); });
            Readout(Add(3, "FPS COUNTER", "", false), 1, delegate { return Mathf.RoundToInt(1f / Mathf.Max(0.001f, Time.unscaledDeltaTime)) + " FPS"; });
            Readout(Add(3, "POSITION", "", false), 2, delegate
            {
                if (Body == null) return "NO RIDER";
                Vector3 p = Body.position;
                return "X " + Mathf.RoundToInt(p.x) + "  Y " + Mathf.RoundToInt(p.y) + "  Z " + Mathf.RoundToInt(p.z);
            });
            Readout(Add(3, "MPH", "", false), 3, delegate { return Mathf.RoundToInt(Ride.Speed * 0.621f) + " MPH"; });
            Readout(Add(3, "CLIMB RATE", "", false), 4, delegate { return "VERT " + (Body == null ? "0.0" : Body.velocity.y.ToString("0.0")) + " m/s"; });

            int jumps = 0;
            bool up = false;
            Mod m = Add(3, "JUMP COUNTER", "", false);
            m.Tick = delegate
            {
                if (Body == null) return;
                if (!up && Body.velocity.y > 3f) { up = true; jumps++; }
                else if (up && Body.velocity.y < 0.5f) up = false;
            };
            Readout(m, 5, delegate { return "JUMPS " + jumps; });

            float best = 20f;
            m = Add(3, "RECORD ALERT", "new top speed", false);
            m.Tick = delegate
            {
                if (Ride.Speed < best + 5f) return;
                best = Ride.Speed;
                Menu.Toast("NEW RECORD  " + Mathf.RoundToInt(best) + " KM/H");
            };
        }
    }
}
