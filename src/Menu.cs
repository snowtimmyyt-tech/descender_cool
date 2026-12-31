using UnityEngine;

namespace DescenderCool
{
    public static class Menu
    {
        public static bool Open;
        private static float anim, tabX, toastUntil, ambient, repaintDt, lastRepaint;
        private static int tab, theme = -1, row, rows, dragging = -1;
        private static bool activate;
        private static float nudge;
        private static string toast = "";
        private static readonly float[] knob = new float[16];
        private static readonly string[] Tabs = { "RIDE", "TRAILS", "WORLD", "STYLE" };
        private static readonly string[] Themes = { "NEON", "INFERNO", "ICE", "TOXIC", "RAINBOW" };
        private static readonly float[] Hues = { 0.86f, 0.05f, 0.54f, 0.30f, 0f };
        private const float W = 560f, H = 520f;
        private static float wx, wy;
        private static bool cursorWas;
        private static CursorLockMode lockWas;

        private static int Theme
        {
            get { if (theme < 0) theme = Mathf.Clamp(PlayerPrefs.GetInt("dcool.theme", 0), 0, Themes.Length - 1); return theme; }
        }

        private static float Hue
        {
            get { return Theme == 4 ? Mathf.Repeat(Time.unscaledTime * 0.12f, 1f) : Hues[Theme]; }
        }

        public static Color Accent { get { return Color.HSVToRGB(Hue, 0.85f, 1f); } }

        public static void Toast(string s) { toast = s; toastUntil = Time.unscaledTime + 2.5f; }

        public static void Toggle()
        {
            Open = !Open;
            dragging = -1;
            if (Open) { cursorWas = Cursor.visible; lockWas = Cursor.lockState; }
            else { Cursor.visible = cursorWas; Cursor.lockState = lockWas; }
        }

        // Keyboard: Q/E switch tab, arrows move and adjust, Enter toggles.
        public static void Keys()
        {
            if (!Open) return;
            if (Input.GetKeyDown(KeyCode.E)) SetTab(tab + 1);
            if (Input.GetKeyDown(KeyCode.Q)) SetTab(tab - 1);
            if (rows > 0 && Input.GetKeyDown(KeyCode.DownArrow)) row = (row + 1) % rows;
            if (rows > 0 && Input.GetKeyDown(KeyCode.UpArrow)) row = (row + rows - 1) % rows;
            if (Input.GetKeyDown(KeyCode.Return)) activate = true;
            if (Input.GetKeyDown(KeyCode.RightArrow)) nudge = 0.05f;
            if (Input.GetKeyDown(KeyCode.LeftArrow)) nudge = -0.05f;
        }

        private static void SetTab(int i)
        {
            tab = (i + Tabs.Length) % Tabs.Length;
            row = 0; dragging = -1;
            for (int k = 0; k < knob.Length; k++) knob[k] = 0f;
        }

        public static void Draw_()
        {
            Event e = Event.current;
            bool paint = e.type == EventType.Repaint;
            float now = Time.unscaledTime;
            if (paint)
            {
                repaintDt = Mathf.Min(0.05f, now - lastRepaint);
                lastRepaint = now;
                anim = Mathf.MoveTowards(anim, Open ? 1f : 0f, repaintDt * 2.8f);
            }

            float scale = Mathf.Min(Screen.height / 720f, Screen.width / 900f);
            float sw = Screen.width / scale;

            if (paint && toastUntil > now)
                global::DescenderCool.Draw.Text(new Rect(0, 30, Screen.width, 30), toast, 22, Accent, TextAnchor.MiddleCenter);

            if (anim <= 0f) return;
            GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1f));

            // overshooting "back" ease for the slide in
            float u = anim - 1f;
            float ease = 1f + 2.7f * u * u * u + 1.7f * u * u;
            wx = -W + (W + 40f) * ease;
            wy = 90f;

            if (paint)
            {
                DrawBackdrop(sw, now);
                DrawFrame(now);
            }
            DrawTitle(now);
            DrawTabs();
            DrawPage();
            if (paint)
            {
                global::DescenderCool.Draw.Text(new Rect(wx, wy + H - 34, W, 24),
                    "INSERT / F7 close    Q / E tabs    ARROWS + ENTER", 12, new Color(1, 1, 1, 0.5f), TextAnchor.MiddleCenter);
                Fx.DrawScreen(anim);
            }
            if (e.type == EventType.MouseUp) dragging = -1;
            if (paint) { activate = false; nudge = 0f; }
            GUI.matrix = Matrix4x4.identity;
        }

        private static void DrawBackdrop(float sw, float now)
        {
            global::DescenderCool.Draw.Box(new Rect(0, 0, sw, Screen.height), new Color(0f, 0f, 0.03f, 0.35f * anim));
            ambient += repaintDt;
            while (ambient > 0.06f)
            {
                ambient -= 0.06f;
                Color c = Color.HSVToRGB(Mathf.Repeat(Hue + Random.Range(-0.1f, 0.1f), 1f), 0.6f, 1f);
                Fx.Add(false, new Vector3(wx + Random.Range(0f, W), wy + H, 0f),
                       new Vector3(Random.Range(-25f, 25f), Random.Range(-160f, -60f), 0f),
                       c, Random.Range(1.5f, 3f), Random.Range(5f, 18f), 0f, Random.value < 0.3f);
            }
        }

        private static void DrawFrame(float now)
        {
            global::DescenderCool.Draw.Sprite(global::DescenderCool.Draw.Glow, wx + W * 0.5f, wy + H * 0.5f, W * 1.9f,
                                              global::DescenderCool.Draw.Fade(Accent, 0.22f));
            global::DescenderCool.Draw.Box(new Rect(wx, wy, W, H), new Color(0.035f, 0.035f, 0.08f, 0.95f));
            // two comets chasing each other round the border
            float per = 2f * (W + H);
            for (int c = 0; c < 2; c++)
                for (int i = 0; i < 46; i++)
                {
                    float d = Mathf.Repeat(now * 320f + c * per * 0.5f - i * 7f, per);
                    float x, y;
                    if (d < W) { x = wx + d; y = wy; }
                    else if (d < W + H) { x = wx + W; y = wy + d - W; }
                    else if (d < 2 * W + H) { x = wx + W - (d - W - H); y = wy + H; }
                    else { x = wx; y = wy + H - (d - 2 * W - H); }
                    float f = 1f - i / 46f;
                    Color col = Color.HSVToRGB(Mathf.Repeat(Hue + c * 0.15f, 1f), 0.8f, 1f);
                    global::DescenderCool.Draw.Sprite(global::DescenderCool.Draw.Glow, x, y, 6f + 18f * f,
                                                      global::DescenderCool.Draw.Fade(col, f));
                }
        }

        private static void DrawTitle(float now)
        {
            const string title = "DESCENDER COOL";
            float x = wx + (W - title.Length * 26f) * 0.5f;
            for (int i = 0; i < title.Length; i++)
            {
                Color c = Color.HSVToRGB(Mathf.Repeat(Hue + Mathf.Sin(now * 1.5f + i * 0.35f) * 0.1f, 1f), 0.6f, 1f);
                global::DescenderCool.Draw.Text(new Rect(x + i * 26f - 4f, wy + 14f + Mathf.Sin(now * 3f + i * 0.5f) * 4f, 34f, 44f),
                                                title.Substring(i, 1), 30, c, TextAnchor.MiddleCenter);
            }
            if (Ride.Online)
                global::DescenderCool.Draw.Text(new Rect(wx, wy + 56f, W, 18f), "OTHER PLAYERS HERE - RIDE MODS LOCKED",
                                                12, new Color(1f, 0.35f, 0.3f), TextAnchor.MiddleCenter);
        }

        private static void DrawTabs()
        {
            float tw = (W - 40f) / Tabs.Length, y = wy + 80f;
            if (Event.current.type == EventType.Repaint)
            {
                tabX = Mathf.Lerp(tabX, tab * tw, 1f - Mathf.Exp(-14f * repaintDt));
                global::DescenderCool.Draw.Box(new Rect(wx + 20f + tabX, y, tw, 34f), global::DescenderCool.Draw.Fade(Accent, 0.35f));
                global::DescenderCool.Draw.Box(new Rect(wx + 20f + tabX, y + 32f, tw, 3f), Accent);
            }
            for (int i = 0; i < Tabs.Length; i++)
            {
                Rect r = new Rect(wx + 20f + i * tw, y, tw, 34f);
                if (GUI.Button(r, "", GUIStyle.none)) { SetTab(i); Pop(); }
                global::DescenderCool.Draw.Text(r, Tabs[i], 15, Color.white, TextAnchor.MiddleCenter);
            }
        }

        private static void Pop()
        {
            Vector2 m = Event.current.mousePosition;
            Fx.Burst(false, new Vector3(m.x, m.y, 0f), 190f, 18, 14f, Hue);
        }

        private static void DrawPage()
        {
            int n = 0;
            if (tab == 0)
            {
                Toggle(ref n, "Rocket Boost  [hold B]", ref Ride.Boost);
                Slider(ref n, "Boost power", ref Ride.BoostPower, 5f, 80f);
                Toggle(ref n, "Super Jump  [J]", ref Ride.SuperJump);
                Slider(ref n, "Jump power", ref Ride.JumpPower, 3f, 30f);
                Toggle(ref n, "Hover  [hold K]", ref Ride.Hover);
                Toggle(ref n, "Air Brake  [hold N]", ref Ride.AirBrake);
                Hint(n, "F8 save spot    F9 teleport back");
            }
            else if (tab == 1)
            {
                Toggle(ref n, "Rainbow Trail", ref Effects.RainbowTrail);
                Toggle(ref n, "Fire Trail", ref Effects.FireTrail);
                Toggle(ref n, "Star Sparkles", ref Effects.Sparkles);
                Toggle(ref n, "Landing Explosion", ref Effects.LandingBurst);
                Toggle(ref n, "Sky Fireworks", ref Effects.Fireworks);
                Toggle(ref n, "Snowfall", ref Effects.Snow);
            }
            else if (tab == 2)
            {
                Toggle(ref n, "Custom Gravity", ref Ride.CustomGravity);
                Slider(ref n, "Gravity  x", ref Ride.GravityScale, 0.1f, 3f);
                Toggle(ref n, "Time Warp", ref Ride.TimeWarp);
                Slider(ref n, "Game speed  x", ref Ride.TimeScale, 0.1f, 2f);
                Toggle(ref n, "Custom FOV", ref Effects.CustomFov);
                Slider(ref n, "Field of view", ref Effects.Fov, 50f, 130f);
                Toggle(ref n, "Theme Fog", ref Effects.Fog);
                Slider(ref n, "Fog density", ref Effects.FogAmount, 0.002f, 0.08f);
            }
            else
            {
                Toggle(ref n, "Speedometer HUD", ref Effects.Speedo);
                Toggle(ref n, "Speed Lines", ref Effects.SpeedLines);
                Toggle(ref n, "Disco Mode (flashing)", ref Effects.Disco);
                if (Button(ref n, "Menu theme:  " + Themes[Theme]))
                {
                    theme = (Theme + 1) % Themes.Length;
                    PlayerPrefs.SetInt("dcool.theme", theme);
                    PlayerPrefs.Save();
                }
                if (Button(ref n, "PANIC - turn everything off")) AllOff();
            }
            rows = n;
        }

        private static void AllOff()
        {
            Ride.Boost = Ride.SuperJump = Ride.AirBrake = Ride.Hover = Ride.TimeWarp = Ride.CustomGravity = false;
            Effects.RainbowTrail = Effects.FireTrail = Effects.Sparkles = Effects.LandingBurst = Effects.Fireworks = false;
            Effects.Snow = Effects.SpeedLines = Effects.Disco = Effects.CustomFov = Effects.Fog = false;
            Toast("All mods off");
        }

        private static Rect Row(int n) { return new Rect(wx + 24f, wy + 130f + n * 43f, W - 48f, 37f); }

        private static bool Back(int n, Rect r)
        {
            bool hover = r.Contains(Event.current.mousePosition);
            if (hover && Event.current.type == EventType.MouseMove) row = n;
            bool hot = hover || row == n;
            if (Event.current.type == EventType.Repaint)
            {
                global::DescenderCool.Draw.Box(r, new Color(1f, 1f, 1f, hot ? 0.11f : 0.04f));
                if (hot) global::DescenderCool.Draw.Box(new Rect(r.x, r.y, 4f, r.height), Accent);
            }
            return hot;
        }

        private static void Label(Rect r, bool hot, string s)
        {
            global::DescenderCool.Draw.Text(new Rect(r.x + (hot ? 22f : 14f), r.y, r.width, r.height), s, 16, Color.white, TextAnchor.MiddleLeft);
        }

        private static bool Button(ref int n, string label)
        {
            int i = n++;
            Rect r = Row(i);
            Label(r, Back(i, r), label);
            bool clicked = GUI.Button(r, "", GUIStyle.none);
            if (clicked) Pop();
            if (activate && row == i && Event.current.type == EventType.Repaint) clicked = true;
            return clicked;
        }

        private static void Toggle(ref int n, string label, ref bool value)
        {
            int i = n;
            if (Button(ref n, label)) value = !value;
            if (Event.current.type != EventType.Repaint) return;
            knob[i] = Mathf.MoveTowards(knob[i], value ? 1f : 0f, repaintDt * 7f);
            Rect r = Row(i);
            float x = r.x + r.width - 66f, y = r.y + 8f;
            global::DescenderCool.Draw.Box(new Rect(x, y, 50f, 21f), Color.Lerp(new Color(0.2f, 0.2f, 0.28f), Accent, knob[i]));
            float cx = x + 11f + 28f * knob[i];
            if (value) global::DescenderCool.Draw.Sprite(global::DescenderCool.Draw.Glow, cx, y + 10.5f, 48f, global::DescenderCool.Draw.Fade(Accent, 0.8f));
            global::DescenderCool.Draw.Box(new Rect(cx - 8f, y + 3f, 16f, 15f), Color.white);
        }

        private static void Slider(ref int n, string label, ref float value, float min, float max)
        {
            int i = n++;
            Rect r = Row(i);
            bool hot = Back(i, r);
            Rect bar = new Rect(r.x + 230f, r.y + 15f, 200f, 7f);
            Event e = Event.current;
            if (e.type == EventType.MouseDown && new Rect(bar.x - 8f, r.y, bar.width + 16f, r.height).Contains(e.mousePosition))
            {
                dragging = i; e.Use();
            }
            if (dragging == i && Input.GetMouseButton(0))
                value = Mathf.Lerp(min, max, Mathf.Clamp01((e.mousePosition.x - bar.x) / bar.width));
            if (e.type != EventType.Repaint) return;
            if (row == i && nudge != 0f) value = Mathf.Clamp(value + nudge * (max - min), min, max);
            float t = Mathf.Clamp01((value - min) / (max - min));
            Label(r, hot, label);
            global::DescenderCool.Draw.Box(bar, new Color(0.2f, 0.2f, 0.28f));
            global::DescenderCool.Draw.Box(new Rect(bar.x, bar.y, bar.width * t, bar.height), Accent);
            global::DescenderCool.Draw.Sprite(global::DescenderCool.Draw.Star, bar.x + bar.width * t, bar.y + 3.5f, 30f, Color.white);
            global::DescenderCool.Draw.Text(new Rect(bar.x + 212f, r.y, 70f, r.height),
                                            value.ToString(max < 1f ? "0.000" : "0.0"), 14, Color.white, TextAnchor.MiddleLeft);
        }

        private static void Hint(int n, string s)
        {
            global::DescenderCool.Draw.Text(Row(n), s, 14, Accent, TextAnchor.MiddleCenter);
        }
    }
}
