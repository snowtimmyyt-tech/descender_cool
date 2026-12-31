using System;
using UnityEngine;
using Random = UnityEngine.Random;

namespace DescenderCool
{
    // One hundred more, plus the sorting of every mod into its tab.
    public static partial class Extras
    {
        private const int RIDE = 0, TRICKS = 1, TRAILS = 2, AURAS = 3, WEATHER = 4, WORLD = 5, CAMERA = 6, SCREEN = 7, RIDER = 8, HUD = 9;

        private static void HundredMore()
        {
            Sort();
            MoreTrails();
            MoreAuras();
            MoreWeather();
            Skies();
            Cameras();
            Screens();
            Tricks();
            MoreReadouts();
        }

        // Earlier mods were added under four tabs; give each its proper home.
        private static void Sort()
        {
            foreach (Mod m in Mods.All)
            {
                string n = "|" + m.Name + "|";
                if ("|BACKFLIP|BARREL ROLL|TORNADO|AIR SPIN|SUPER JUMP|PARACHUTE|".Contains(n)) m.Tab = TRICKS;
                else if (m.Name.EndsWith("TRAIL") || "|RAINBOW|FIRE|SPARKLES|ICE SHARDS|GOLD DUST|WATER SPRAY|STARDUST|EMBERS|NEON PINK|".Contains(n)) m.Tab = TRAILS;
                else if ("|TWIN ORBS|LIGHTNING|SHOCKWAVE|FIREWORKS|BUBBLES|GALAXY|TOXIC CLOUD|HALO|METEORS|CONFETTI|".Contains(n)) m.Tab = AURAS;
                else if (m.Key == "weather" || "|SNOWFALL|".Contains(n)) m.Tab = WEATHER;
                else if ("|DRUNK CAM|CAMERA SHAKE|DUTCH ANGLE|UPSIDE DOWN|SPEED ZOOM|WIDE FOV|".Contains(n)) m.Tab = CAMERA;
                else if (m.Key == "filter" || "|MIDNIGHT|STARFIELD|DISCO|CODE RAIN|SPEED LINES|".Contains(n)) m.Tab = SCREEN;
                else if ("|GHOST RIDER|RAINBOW RIDER|RIDER SIZE|HEADLIGHT|DISCO TORCH|".Contains(n)) m.Tab = RIDER;
                else if (m.Tab == 3) m.Tab = HUD;
                else if (m.Tab == 2) m.Tab = WORLD;
                else m.Tab = RIDE;
            }
        }

        private static Color Hsv(float h, float s, float v) { return Color.HSVToRGB(h, s, v); }

        // ---------- 20 trails ----------
        private static void MoreTrails()
        {
            string[] names = { "RUBY", "SAPPHIRE", "EMERALD", "AMETHYST", "TOPAZ", "PEARL", "OBSIDIAN", "SUNSET", "OCEAN", "FOREST",
                               "BUBBLEGUM", "LIME", "CHERRY", "MIDNIGHT BLUE", "PHOENIX", "COMET", "AURORA", "CYBER", "ROYAL", "INFERNO" };
            float[] hues = { 0.98f, 0.6f, 0.38f, 0.77f, 0.11f, 0.55f, 0.75f, 0.04f, 0.53f, 0.3f,
                             0.9f, 0.23f, 0.95f, 0.66f, 0.07f, 0.57f, 0.42f, 0.5f, 0.72f, 0.01f };
            for (int i = 0; i < names.Length; i++)
            {
                float s = i == 5 ? 0.12f : 0.9f, v = i == 6 ? 0.25f : i == 13 ? 0.55f : 1f;
                Trail(names[i] + " TRAIL", Hsv(hues[i], s, v), Hsv(Mathf.Repeat(hues[i] + 0.07f, 1f), s * 0.6f, v),
                      0.2f + i % 4 * 0.14f, 0.7f + i % 3 * 0.4f, (i % 5 - 2) * 1.5f, i % 7 * 0.4f, i % 2 == 0);
            }
        }

        // ---------- 15 auras ----------
        private static void Dot(Vector3 offset, Color c, float size, float life, Vector3 move)
        {
            Fx.Add(true, Body.position + offset, move, c, life, size, 0f, false);
        }

        private static Vector3 Around(float angle, float radius, float height)
        {
            return new Vector3(Mathf.Cos(angle) * radius, height, Mathf.Sin(angle) * radius);
        }

        private static void Wings(Color c)
        {
            Vector3 side = Body.transform.right;
            for (int i = 1; i <= 7; i++)
            {
                float flap = Mathf.Sin(Time.time * 6f) * i * 0.07f;
                Vector3 up = Vector3.up * (0.5f + flap + i * 0.08f);
                Dot(side * (i * 0.22f) + up, c, 0.28f, 0.1f, Vector3.zero);
                Dot(side * (-i * 0.22f) + up, c, 0.28f, 0.1f, Vector3.zero);
            }
        }

        private static void MoreAuras()
        {
            Aura("ANGEL WINGS", 0.03f, delegate { Wings(new Color(1f, 1f, 1f, 0.9f)); });
            Aura("FIRE WINGS", 0.03f, delegate { Wings(new Color(1f, 0.4f, 0.05f)); });
            Aura("DEMON WINGS", 0.03f, delegate { Wings(new Color(0.7f, 0f, 0.15f)); });
            Aura("DOUBLE HELIX", 0.02f, delegate
            {
                float a = Time.time * 9f, h = Mathf.Repeat(Time.time, 1f) * 2f - 0.5f;
                Dot(Around(a, 0.8f, h), Hsv(0.55f, 0.8f, 1f), 0.2f, 0.6f, Vector3.zero);
                Dot(Around(a + 3.14f, 0.8f, h), Hsv(0.92f, 0.8f, 1f), 0.2f, 0.6f, Vector3.zero);
            });
            Aura("SATURN RING", 0.02f, delegate
            {
                float a = Time.time * 5f;
                Vector3 p = Around(a, 1.6f, 0.3f);
                p.y += Mathf.Cos(a) * 0.5f;
                Dot(p, new Color(1f, 0.85f, 0.5f), 0.22f, 0.7f, Vector3.zero);
            });
            Aura("CROWN", 0.05f, delegate
            {
                for (int i = 0; i < 5; i++)
                    Dot(Around(i * 1.257f + Time.time, 0.35f, 1.6f + (i % 2) * 0.12f), new Color(1f, 0.8f, 0.1f), 0.18f, 0.12f, Vector3.zero);
            });
            Aura("FORCE FIELD", 0.02f, delegate
            {
                for (int i = 0; i < 3; i++)
                    Dot(Random.onUnitSphere.normalized * 1.5f, new Color(0.3f, 0.8f, 1f, 0.8f), 0.2f, 0.3f, Vector3.zero);
            });
            Aura("SPIRAL RISE", 0.02f, delegate
            {
                Dot(Around(Time.time * 8f, 1f, -0.5f), Hsv(Mathf.Repeat(Time.time * 0.3f, 1f), 0.8f, 1f), 0.25f, 0.9f, Vector3.up * 2.5f);
            });
            Aura("FOUNTAIN", 0.03f, delegate
            {
                Fx.Add(true, Body.position + Vector3.up, Around(Random.Range(0f, 6.28f), 2f, 5f), new Color(0.4f, 0.75f, 1f), 1f, 0.18f, 10f, false);
            });
            Aura("GROUND RING", 0.45f, delegate { Fx.Ring(true, Body.position - Vector3.up * 0.4f, Menu.Accent, 0.8f, 4f); });
            Aura("PULSE RINGS", 0.3f, delegate { Fx.Ring(true, Body.position, Hsv(Random.value, 0.7f, 1f), 0.6f, 3f); });
            Aura("FIRE RING", 0.015f, delegate
            {
                Dot(Around(Time.time * 14f, 1.2f, -0.3f), Hsv(Random.Range(0f, 0.12f), 1f, 1f), 0.35f, 0.5f, Vector3.up);
            });
            Aura("JET FLAMES", 0.02f, delegate
            {
                Vector3 back = -Body.transform.forward;
                Vector3 side = Body.transform.right * 0.35f;
                Dot(back * 0.8f + side, new Color(0.3f, 0.6f, 1f), 0.3f, 0.2f, back * 7f);
                Dot(back * 0.8f - side, new Color(0.3f, 0.6f, 1f), 0.3f, 0.2f, back * 7f);
            });
            Aura("SPARK SHOWER", 0.04f, delegate
            {
                Fx.Add(true, Body.position, Random.insideUnitSphere * 5f, new Color(1f, 0.85f, 0.4f), 0.5f, 0.2f, 12f, true);
            });
            Aura("BEACON", 0.05f, delegate
            {
                for (int i = 1; i < 6; i++) Dot(Vector3.up * (i * 1.6f), Menu.Accent, 0.5f, 0.12f, Vector3.zero);
            });
        }

        // ---------- 12 weather ----------
        private static void MoreWeather()
        {
            Weather("BLIZZARD", Color.white, new Color(0.8f, 0.9f, 1f), 3f, 6f, 0.12f, false);
            Weather("HAIL", new Color(0.85f, 0.9f, 1f), Color.white, 16f, 0.5f, 0.11f, false);
            Weather("ACID RAIN", new Color(0.4f, 1f, 0.1f, 0.8f), new Color(0.8f, 1f, 0.2f, 0.8f), 10f, 0.3f, 0.09f, false);
            Weather("SANDSTORM", new Color(0.85f, 0.65f, 0.3f, 0.7f), new Color(0.6f, 0.45f, 0.2f, 0.7f), 0.5f, 9f, 0.14f, false);
            Weather("PINK SNOW", new Color(1f, 0.55f, 0.8f), new Color(1f, 0.8f, 0.9f), 1.5f, 0.6f, 0.12f, false);
            Weather("LANTERNS", new Color(1f, 0.6f, 0.15f), new Color(1f, 0.35f, 0.1f), -1f, 0.4f, 0.35f, false);
            Weather("PLASMA RAIN", new Color(0.7f, 0.2f, 1f), new Color(0.2f, 0.8f, 1f), 8f, 0.2f, 0.16f, false);
            Weather("RED PETALS", new Color(0.9f, 0.05f, 0.15f), new Color(1f, 0.3f, 0.3f), 1.4f, 1.5f, 0.15f, true);
            Weather("GREEN LEAVES", new Color(0.15f, 0.6f, 0.1f), new Color(0.6f, 0.85f, 0.2f), 1.7f, 1.6f, 0.17f, true);
            Weather("DIAMOND DUST", new Color(0.8f, 1f, 1f), Color.white, 0.4f, 0.4f, 0.1f, true);
            Weather("SPORES", new Color(0.5f, 1f, 0.7f, 0.7f), new Color(0.9f, 1f, 0.6f, 0.7f), -0.3f, 0.5f, 0.1f, false);
            Weather("COSMIC STORM", new Color(1f, 0.3f, 0.9f), new Color(0.3f, 0.4f, 1f), 4f, 7f, 0.2f, true);
        }

        // ---------- 10 skies: six fogs and four ambient lights ----------
        private static int fogUsers, lightUsers;
        private static bool fogWas;
        private static float densityWas;
        private static Color fogWasColor, ambientWas;
        private static FogMode modeWas;

        private static void FogPreset(string name, Color c, float density)
        {
            Mod m = Add(WORLD, name, "", false);
            m.Start = delegate
            {
                if (fogUsers++ > 0) return;
                fogWas = RenderSettings.fog; densityWas = RenderSettings.fogDensity;
                fogWasColor = RenderSettings.fogColor; modeWas = RenderSettings.fogMode;
            };
            m.Late = delegate
            {
                RenderSettings.fog = true; RenderSettings.fogMode = FogMode.Exponential;
                RenderSettings.fogColor = c; RenderSettings.fogDensity = density;
            };
            m.Stop = delegate
            {
                if (--fogUsers > 0) return;
                RenderSettings.fog = fogWas; RenderSettings.fogDensity = densityWas;
                RenderSettings.fogColor = fogWasColor; RenderSettings.fogMode = modeWas;
            };
        }

        private delegate Color ColorSource();

        private static void Ambient(string name, ColorSource color)
        {
            Mod m = Add(WORLD, name, "", false);
            m.Start = delegate { if (lightUsers++ == 0) ambientWas = RenderSettings.ambientLight; };
            m.Late = delegate { RenderSettings.ambientLight = color(); };
            m.Stop = delegate { if (--lightUsers == 0) RenderSettings.ambientLight = ambientWas; };
        }

        private static void Skies()
        {
            FogPreset("RED FOG", new Color(0.55f, 0.08f, 0.05f), 0.025f);
            FogPreset("GREEN FOG", new Color(0.12f, 0.45f, 0.15f), 0.025f);
            FogPreset("PURPLE FOG", new Color(0.35f, 0.12f, 0.55f), 0.025f);
            FogPreset("SUNSET HAZE", new Color(1f, 0.5f, 0.2f), 0.012f);
            FogPreset("BLACK FOG", new Color(0f, 0f, 0f), 0.035f);
            FogPreset("WHITE OUT", new Color(0.92f, 0.94f, 0.98f), 0.05f);
            Ambient("RED GLOW", delegate { return new Color(1f, 0.15f, 0.1f); });
            Ambient("BLUE GLOW", delegate { return new Color(0.2f, 0.35f, 1f); });
            Ambient("GOLD GLOW", delegate { return new Color(1f, 0.75f, 0.25f); });
            Ambient("PARTY LIGHT", delegate { return Hsv(Mathf.Repeat(Time.time * 0.2f, 1f), 0.8f, 1f); });
        }

        // ---------- 10 cameras ----------
        private delegate float Amount();

        private static void Lens(string name, Amount fov)
        {
            Mod m = Add(CAMERA, name, "", false);
            float was = 0f;
            m.Late = delegate
            {
                Camera cam = Camera.main;
                if (cam == null) return;
                if (was == 0f) was = cam.fieldOfView;
                cam.fieldOfView = fov();
            };
            m.Stop = delegate
            {
                Camera cam = Camera.main;
                if (cam != null && was > 0f) cam.fieldOfView = was;
                was = 0f;
            };
        }

        private static void Cameras()
        {
            Lens("TELEPHOTO", delegate { return 35f; });
            Lens("FISHEYE", delegate { return 140f; });
            Lens("PULSE ZOOM", delegate { return 80f + Mathf.Sin(Time.time * 5f) * 12f; });
            Lens("BREATHING", delegate { return 75f + Mathf.Sin(Time.time * 1.2f) * 6f; });
            Lens("VERTIGO", delegate { return 100f - Mathf.Clamp(Ride.Speed * 0.6f, 0f, 55f); });
            Add(CAMERA, "SPIN CAM", "", false).Late = delegate { Roll(Mathf.Repeat(Time.time * 45f, 360f)); };
            Add(CAMERA, "SIDEWAYS", "", false).Late = delegate { Roll(90f); };
            Add(CAMERA, "LEAN CAM", "A / D", false).Late = delegate { Roll(Held(KeyCode.A) ? 14f : Held(KeyCode.D) ? -14f : 0f); };
            Add(CAMERA, "SPEED SHAKE", "", false).Late = delegate
            {
                float k = Mathf.Clamp01((Ride.Speed - 20f) / 80f) * 3f;
                if (k > 0f) Roll(Random.Range(-k, k));
            };
            bool falling = false;
            float thump = 0f;
            Add(CAMERA, "LANDING THUMP", "", false).Late = delegate
            {
                if (Body == null) return;
                if (Body.velocity.y < -5f) falling = true;
                if (falling && Body.velocity.y > -1.5f) { falling = false; thump = 1f; }
                if (thump <= 0f) return;
                thump -= Dt * 3f;
                Roll(Random.Range(-7f, 7f) * Mathf.Max(0f, thump));
            };
        }

        // ---------- 15 screen effects ----------
        private static void Wash(string name, Color c)
        {
            Filter(name, delegate { Tint(c.r, c.g, c.b, c.a); });
            Mods.All[Mods.All.Count - 1].Tab = SCREEN;
        }

        private static void Screen_(string name, Step draw)
        {
            Add(SCREEN, name, "", false).Hud = draw;
        }

        private static void Screens()
        {
            Wash("RED TINT", new Color(1f, 0f, 0f, 0.18f));
            Wash("BLUE TINT", new Color(0f, 0.25f, 1f, 0.18f));
            Wash("GREEN TINT", new Color(0f, 1f, 0.2f, 0.15f));
            Wash("PURPLE TINT", new Color(0.55f, 0f, 1f, 0.18f));
            Wash("PINK TINT", new Color(1f, 0.25f, 0.7f, 0.17f));
            Wash("GOLDEN HOUR", new Color(1f, 0.62f, 0.1f, 0.2f));
            Wash("MOONLIGHT", new Color(0.15f, 0.22f, 0.55f, 0.3f));
            Wash("NOIR DIM", new Color(0f, 0f, 0f, 0.35f));
            Screen_("FIRE EDGES", delegate { Edges(Hsv(Random.Range(0.02f, 0.1f), 1f, 1f), Screen.height * 0.28f); });
            Screen_("FROST EDGES", delegate { Edges(new Color(0.8f, 0.95f, 1f, 0.8f), Screen.height * 0.3f); });
            Screen_("NEON FRAME", delegate
            {
                Color c = Hsv(Mathf.Repeat(Time.unscaledTime * 0.25f, 1f), 0.85f, 1f);
                float w = Screen.width, h = Screen.height;
                Draw.Box(new Rect(8f, 8f, w - 16f, 4f), c); Draw.Box(new Rect(8f, h - 12f, w - 16f, 4f), c);
                Draw.Box(new Rect(8f, 8f, 4f, h - 16f), c); Draw.Box(new Rect(w - 12f, 8f, 4f, h - 16f), c);
            });
            Screen_("HEARTBEAT", delegate
            {
                float beat = Mathf.Pow(Mathf.Abs(Mathf.Sin(Time.unscaledTime * 2.6f)), 8f);
                Edges(new Color(1f, 0.05f, 0.1f, 0.15f + beat * 0.5f), Screen.height * 0.4f);
            });
            Screen_("RADAR", delegate
            {
                float x = 110f, y = Screen.height * 0.4f, a = Time.unscaledTime * 2.5f;
                Draw.Sprite(Draw.Disc, x, y, 150f, new Color(0f, 0.15f, 0.05f, 0.7f));
                Draw.Sprite(Draw.Ring, x, y, 150f, new Color(0.3f, 1f, 0.5f, 1f));
                Draw.Sprite(Draw.Ring, x, y, 80f, new Color(0.3f, 1f, 0.5f, 0.5f));
                for (int k = 0; k < 16; k++)
                    Draw.Sprite(Draw.Glow, x + Mathf.Cos(a) * k * 4.4f, y + Mathf.Sin(a) * k * 4.4f, 9f, new Color(0.4f, 1f, 0.6f, 0.9f));
            });
            Screen_("HEX GRID", delegate
            {
                for (int row = 0; row < 6; row++)
                    for (int col = 0; col < 10; col++)
                        Draw.Sprite(Draw.Hex, col * Screen.width / 9f + row % 2 * 70f, row * Screen.height / 5f, 90f,
                                    Draw.Fade(Menu.Accent, 0.08f + 0.1f * Mathf.Abs(Mathf.Sin(Time.unscaledTime + col + row))));
            });
            Screen_("SPEED RINGS", delegate
            {
                if (Ride.Speed < 25f) return;
                for (int i = 0; i < 3; i++)
                {
                    float p = Mathf.Repeat(Time.unscaledTime * 1.6f + i / 3f, 1f);
                    Draw.Sprite(Draw.Ring, Screen.width * 0.5f, Screen.height * 0.5f, Screen.width * (0.4f + p), new Color(1f, 1f, 1f, (1f - p) * 0.35f));
                }
            });
        }

        // ---------- 10 tricks ----------
        private static void Twist(string name, string key, KeyCode hold, Amount right, Amount up, Amount forward)
        {
            Add(TRICKS, name, key, true).Physic = delegate
            {
                if (Body == null) return;
                if (hold == KeyCode.None) { if (!InAir) return; }
                else if (!Held(hold)) return;
                Transform t = Body.transform;
                Body.angularVelocity = t.right * right() + Vector3.up * up() + t.forward * forward();
            };
        }

        private static void Tricks()
        {
            Amount no = delegate { return 0f; };
            Amount plus = delegate { return 6f; };
            Amount minus = delegate { return -6f; };
            Twist("FRONTFLIP", "hold Up", KeyCode.UpArrow, plus, no, no);
            Twist("SPIN LEFT", "hold Left", KeyCode.LeftArrow, no, minus, no);
            Twist("SPIN RIGHT", "hold Right", KeyCode.RightArrow, no, plus, no);
            Twist("AUTO BACKFLIP", "in air", KeyCode.None, minus, no, no);
            Twist("AUTO FRONTFLIP", "in air", KeyCode.None, plus, no, no);
            Twist("AUTO 360", "in air", KeyCode.None, no, plus, no);
            Twist("AUTO BARREL", "in air", KeyCode.None, no, no, plus);
            Twist("CORKSCREW", "in air", KeyCode.None, minus, plus, no);
            Twist("FLAIR", "in air", KeyCode.None, no, plus, minus);
            Twist("WOBBLE", "in air", KeyCode.None, delegate { return Mathf.Sin(Time.time * 9f) * 4f; }, no, delegate { return Mathf.Cos(Time.time * 7f) * 4f; });
        }

        // ---------- 8 readouts ----------
        private static void Panel(string name, int row, VoidText text, Step tick)
        {
            Mod m = Add(HUD, name, "", false);
            m.Tick = tick;
            m.Hud = delegate { Draw.Pill(new Rect(20f, 140f + row * 40f, 210f, 34f), text(), 14, Menu.Accent, 0.3f); };
        }

        private static void MoreReadouts()
        {
            Mod big = Add(HUD, "BIG SPEED", "", false);
            big.Hud = delegate
            {
                Draw.Text(new Rect(Screen.width * 0.5f - 200f, Screen.height - 190f, 400f, 120f), Mathf.RoundToInt(Ride.Speed).ToString(), 96, Menu.Accent, TextAnchor.MiddleCenter);
            };
            Add(HUD, "SPEED BAR", "", false).Hud = delegate
            {
                float k = Mathf.Clamp01(Ride.Speed / 150f);
                Draw.Box(new Rect(0f, Screen.height - 8f, Screen.width, 8f), new Color(0f, 0f, 0f, 0.6f));
                Draw.Box(new Rect(0f, Screen.height - 8f, Screen.width * k, 8f), Hsv(0.33f * (1f - k), 1f, 1f));
            };

            Panel("AIR TIMER", 0, delegate { return "AIRTIME " + Ride.AirTime.ToString("0.00") + " s"; }, null);
            float sum = 0f;
            int count = 0;
            Panel("AVG SPEED", 1, delegate { return "AVG " + (count == 0 ? 0 : Mathf.RoundToInt(sum / count)) + " KM/H"; },
                  delegate { if (Ride.Speed > 2f) { sum += Ride.Speed; count++; } });
            float top = 0f, drop = 0f;
            bool air = false;
            Panel("DROP HEIGHT", 2, delegate { return "LAST DROP " + drop.ToString("0.0") + " m"; }, delegate
            {
                if (Body == null) return;
                if (InAir) { if (!air) { air = true; top = Body.position.y; } top = Mathf.Max(top, Body.position.y); }
                else if (air) { air = false; drop = Mathf.Max(0f, top - Body.position.y); }
            });
            int landings = 0;
            bool fall = false;
            Panel("LANDINGS", 3, delegate { return "LANDINGS " + landings; }, delegate
            {
                if (Body == null) return;
                if (Body.velocity.y < -5f) fall = true;
                if (fall && Body.velocity.y > -1.5f) { fall = false; landings++; }
            });
            Panel("HEADING", 4, delegate { return "HEADING " + (Camera.main == null ? 0 : Mathf.RoundToInt(Camera.main.transform.eulerAngles.y)) + " deg"; }, null);
            Panel("DATE", 5, delegate { return DateTime.Now.ToString("ddd d MMM yyyy"); }, null);
        }
    }
}
