using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

namespace DescenderCool
{
    public static partial class Extras
    {
        private static void MoreMods()
        {
            FlipMods();
            TravelMods();
            AuraMods();
            MoreHud();
        }

        private static bool InAir { get { return Body != null && Mathf.Abs(Body.velocity.y) > 2f; } }

        private static void FlipMods()
        {
            Mod m = Add(0, "BACKFLIP", "hold F", true).Slider("Flip speed", 6f, 2f, 12f);
            Mod flip = m;
            m.Physic = delegate { if (Held(KeyCode.F) && Body != null) Body.angularVelocity = Body.transform.right * -flip.Value; };

            m = Add(0, "BARREL ROLL", "hold M", true).Slider("Roll speed", 6f, 2f, 12f);
            Mod barrel = m;
            m.Physic = delegate { if (Held(KeyCode.M) && Body != null) Body.angularVelocity = Body.transform.forward * barrel.Value; };

            Add(0, "TORNADO", "spins in air", true).Physic = delegate { if (InAir) Body.angularVelocity = Vector3.up * 9f; };

            Add(0, "PARACHUTE", "hold Space", true).Physic = delegate
            {
                if (!Held(KeyCode.Space) || Body == null) return;
                EachBody(delegate(Vector3 v) { if (v.y < -2f) v.y = -2f; return v; });
                Fx.Add(true, Body.position + Vector3.up * 2.2f, Vector3.zero, new Color(0.9f, 0.4f, 1f), 0.25f, 1.2f, 0f, false);
            };
        }

        private static void TravelMods()
        {
            Mod m = Add(0, "BLINK", "Y", true).Slider("Distance m", 12f, 4f, 40f);
            Mod blink = m;
            m.Tick = delegate
            {
                if (!Pressed(KeyCode.Y) || Body == null) return;
                Vector3 dir = Body.velocity.magnitude > 2f ? Body.velocity.normalized : Body.transform.forward;
                Vector3 from = Body.position;
                Vector3 to = from + dir * blink.Value + Vector3.up;
                Effects.Shockwave(from, 0.8f);
                Ride.MoveTo(to);
                Effects.Shockwave(to, 0.55f);
            };

            m = Add(0, "AUTO CHECKPOINT", "Backspace", true);
            Vector3 safe = Vector3.zero;
            bool have = false;
            float next = 0f;
            m.Tick = delegate
            {
                if (Body == null) return;
                if (Time.time > next && !InAir) { next = Time.time + 6f; safe = Body.position; have = true; }
                if (have && Pressed(KeyCode.Backspace))
                {
                    Ride.MoveTo(safe + Vector3.up * 0.5f);
                    Ride.Stop();
                    Effects.Shockwave(safe, 0.33f);
                }
            };
        }

        // ---------- particle auras ----------
        private static void Aura(string name, float every, Step spawn)
        {
            Mod m = Add(AURAS, name, "", false);
            float next = 0f;
            m.Tick = delegate
            {
                if (Body == null || Time.time < next) return;
                next = Time.time + every;
                spawn();
            };
        }

        private static void AuraMods()
        {
            Aura("BUBBLES", 0.06f, delegate
            {
                Fx.Add(true, Body.position + Random.insideUnitSphere, Vector3.up, new Color(0.6f, 0.95f, 1f, 0.8f), 1.4f, 0.3f, -0.5f, false);
            });
            Aura("GALAXY", 0.02f, delegate
            {
                float a = Time.time * 7f;
                for (int arm = 0; arm < 3; arm++)
                {
                    float t = a + arm * 2.094f;
                    Vector3 at = Body.position + new Vector3(Mathf.Cos(t), Mathf.Sin(t * 0.3f) * 0.5f, Mathf.Sin(t)) * 1.8f;
                    Fx.Add(true, at, Vector3.zero, Color.HSVToRGB(0.6f + arm * 0.13f, 0.7f, 1f), 0.45f, 0.25f, 0f, true);
                }
            });
            Aura("TOXIC CLOUD", 0.04f, delegate
            {
                Fx.Add(true, Body.position - Vector3.up * 0.3f + Random.insideUnitSphere * 0.4f, Random.insideUnitSphere,
                       new Color(0.4f, 1f, 0.2f, 0.45f), 1.2f, 0.7f, -1f, false);
            });
            Aura("HALO", 0.02f, delegate
            {
                float a = Time.time * 12f;
                Fx.Add(true, Body.position + new Vector3(Mathf.Cos(a) * 0.5f, 1.5f, Mathf.Sin(a) * 0.5f), Vector3.zero,
                       new Color(1f, 0.85f, 0.25f), 0.35f, 0.2f, 0f, false);
            });
            Aura("METEORS", 0.18f, delegate
            {
                Vector3 at = Body.position + new Vector3(Random.Range(-18f, 18f), Random.Range(10f, 16f), Random.Range(-18f, 18f));
                for (int i = 0; i < 5; i++)
                    Fx.Add(true, at + Vector3.up * (i * 0.5f), new Vector3(4f, -16f, 0f), new Color(1f, 0.55f - i * 0.08f, 0.1f), 1f, 0.7f - i * 0.1f, 0f, false);
            });

            bool was = false;
            Add(1, "CONFETTI", "on landing", false).Tick = delegate
            {
                if (Body == null) return;
                if (Body.velocity.y < -6f) was = true;
                if (!was || Body.velocity.y < -1.5f) return;
                was = false;
                for (int i = 0; i < 90; i++)
                    Fx.Add(true, Body.position + Vector3.up, Random.insideUnitSphere * 7f + Vector3.up * 4f,
                           Color.HSVToRGB(Random.value, 0.85f, 1f), 1.6f, 0.18f, 8f, false);
            };

            Mod rain = Add(1, "CODE RAIN", "", false);
            rain.Hud = delegate
            {
                for (int i = 0; i < 46; i++)
                {
                    float x = i * Screen.width / 46f;
                    float head = Mathf.Repeat(Time.unscaledTime * (130f + i % 7 * 45f) + i * 97f, Screen.height + 260f);
                    for (int k = 0; k < 12; k++)
                        Draw.Sprite(Draw.Disc, x, head - k * 16f, 5f, new Color(0.25f, 1f, 0.45f, 0.7f * (1f - k / 12f)));
                }
            };
        }

        // ---------- HUD ----------
        private static void KeyCap(float x, float y, float w, string label, bool down)
        {
            Draw.Pill(new Rect(x, y, w, 34f), label, 14, Menu.Accent, down ? 1f : 0f);
        }

        private static void MoreHud()
        {
            Add(3, "KEY DISPLAY", "", false).Hud = delegate
            {
                float x = 230f, y = Screen.height - 100f;
                KeyCap(x + 52f, y, 48f, "W", Input.GetKey(KeyCode.W));
                KeyCap(x, y + 40f, 48f, "A", Input.GetKey(KeyCode.A));
                KeyCap(x + 52f, y + 40f, 48f, "S", Input.GetKey(KeyCode.S));
                KeyCap(x + 104f, y + 40f, 48f, "D", Input.GetKey(KeyCode.D));
            };

            Mod m = Add(3, "TRIP METER", "", false);
            float trip = 0f;
            m.Tick = delegate { if (Body != null) trip += Body.velocity.magnitude * Dt; };
            m.Hud = delegate { Draw.Pill(new Rect(20f, 64f, 210f, 34f), "TRIP " + (trip / 1000f).ToString("0.00") + " km", 14, Menu.Accent, 0.3f); };

            m = Add(3, "SPEED GRAPH", "", false);
            float[] log = new float[80];
            int head = 0;
            float next = 0f;
            m.Tick = delegate
            {
                if (Time.time < next) return;
                next = Time.time + 0.1f;
                log[head] = Ride.Speed;
                head = (head + 1) % log.Length;
            };
            m.Hud = delegate
            {
                float x = Screen.width - 270f, y = 190f;
                Draw.Box(new Rect(x, y - 80f, 250f, 86f), new Color(0.02f, 0.05f, 0.11f, 0.7f));
                for (int i = 0; i < log.Length; i++)
                {
                    float v = log[(head + i) % log.Length];
                    Draw.Box(new Rect(x + 5f + i * 3f, y - Mathf.Clamp(v * 0.5f, 1f, 74f), 2f, Mathf.Clamp(v * 0.5f, 1f, 74f)), Menu.Accent);
                }
            };

            m = Add(3, "SESSION CLOCK", "", false);
            m.Hud = delegate
            {
                int s = (int)Time.unscaledTime;
                Draw.Pill(new Rect(Screen.width * 0.5f - 80f, Screen.height - 46f, 160f, 32f),
                          (s / 60).ToString("00") + ":" + (s % 60).ToString("00"), 15, Menu.Accent, 0.2f);
            };
        }
    }
}
