using System;
using UnityEngine;
using Random = UnityEngine.Random;

namespace DescenderCool
{
    // Ice-neon ring menu: round hub on the left, mod pills on the right, hold-V quick wheel.
    public static class Menu
    {
        public static bool Open;
        private static float anim, wheelAnim, toastUntil, repaintDt, lastRepaint, ambient, boltUntil, fps = 60f;
        private const int PerPage = 10;
        private static int page;
        private static int tab, theme = -1, cursor, picked = -1;
        private static Mod focus = Mods.Boost;
        private static bool activate, dragging, wheelHeld, cursorWas;
        private static float nudge, openedAt = -10f;
        private static Vector2 boltTo;
        private static string toast = "";
        private static CursorLockMode lockWas;
        private static readonly float[] lit = new float[256];

        private static readonly string[] Themes = { "FROST", "EMBER", "TOXIC", "PLASMA", "AURORA" };
        private static readonly float[] Hues = { 0.55f, 0.06f, 0.33f, 0.83f, 0f };
        private const float CX = 330f, CY = 370f, R = 235f;

        private static int Theme
        {
            get { if (theme < 0) theme = Mathf.Clamp(PlayerPrefs.GetInt("dcool.theme", 0), 0, Themes.Length - 1); return theme; }
        }

        private static float Hue
        {
            get { return Theme == 4 ? Mathf.Repeat(Time.unscaledTime * 0.08f, 1f) : Hues[Theme]; }
        }

        public static Color Accent { get { return Color.HSVToRGB(Hue, 0.82f, 1f); } }

        public static void Toast(string s) { toast = s; toastUntil = Time.unscaledTime + 2.5f; }

        public static void Toggle()
        {
            if (wheelHeld) { wheelHeld = false; Release(); }
            Open = !Open;
            dragging = false;
            if (Open) { Grab(); openedAt = Time.unscaledTime; Cinematic.Open(); }
            else { Release(); Cinematic.Close(); MenuFx.Closed(CX, CY); }
        }

        private static void Grab() { cursorWas = Cursor.visible; lockWas = Cursor.lockState; }
        private static void Release() { Cursor.visible = cursorWas; Cursor.lockState = lockWas; }

        // True while the mouse belongs to us.
        public static bool WantsMouse { get { return Open || wheelHeld; } }

        public static void Keys()
        {
            if (!Open)
            {
                foreach (Mod m in Mods.All) if (m.Bind != 0 && Input.GetKeyDown((KeyCode)m.Bind)) Flip(m);
                if (Input.GetKeyDown(KeyCode.V)) { wheelHeld = true; picked = -1; Grab(); }
                if (wheelHeld && !Input.GetKey(KeyCode.V))
                {
                    wheelHeld = false;
                    Release();
                    if (picked >= 0) Flip(Mods.Wheel[picked]);
                }
                return;
            }
            wheelHeld = false;
            if (Customise()) return;
            // click or Enter skips the opening
            if (Cinematic.Playing && (Input.GetMouseButton(0) || Input.GetKeyDown(KeyCode.Return)))
            {
                Cinematic.Skip();
                openedAt = Time.unscaledTime - 10f;
                return;
            }
            if (Input.GetKeyDown(KeyCode.E)) SetTab(tab + 1);
            if (Input.GetKeyDown(KeyCode.Q)) SetTab(tab - 1);
            int count = Mathf.Max(1, InTab(tab));
            int move = (Input.GetKeyDown(KeyCode.DownArrow) ? 2 : 0) - (Input.GetKeyDown(KeyCode.UpArrow) ? 2 : 0);
            if (Input.GetKeyDown(KeyCode.Tab)) move = 1;
            if (move != 0) { cursor = (cursor + move + count) % count; focus = Nth(tab, cursor); page = cursor / PerPage; }
            if (Input.GetKeyDown(KeyCode.Return)) activate = true;
            if (Input.GetKeyDown(KeyCode.RightArrow)) nudge = 0.05f;
            if (Input.GetKeyDown(KeyCode.LeftArrow)) nudge = -0.05f;
        }

        private const int Faves = 11;
        private static bool binding;
        private static bool Shows(Mod m, int t) { return t == Faves ? m.Fav : m.Tab == t; }
        private static int InTab(int t) { int n = 0; foreach (Mod m in Mods.All) if (Shows(m, t)) n++; return n; }

        public static void Load(Mod m)
        {
            m.Fav = PlayerPrefs.GetInt("dcool.fav." + m.Name, 0) == 1;
            m.Bind = PlayerPrefs.GetInt("dcool.bind." + m.Name, 0);
        }

        // With the menu open: F4 favourites the selected mod, F5 then any key binds it (Delete clears).
        private static bool Customise()
        {
            if (binding)
            {
                for (int k = 8; k < 330; k++)
                {
                    if (!Input.GetKeyDown((KeyCode)k)) continue;
                    binding = false;
                    focus.Bind = k == (int)KeyCode.Delete || k == (int)KeyCode.Escape ? 0 : k;
                    PlayerPrefs.SetInt("dcool.bind." + focus.Name, focus.Bind);
                    PlayerPrefs.Save();
                    Toast(focus.Bind == 0 ? "Key cleared" : focus.Name + " bound to " + (KeyCode)k);
                    break;
                }
                return true;
            }
            if (Input.GetKeyDown(KeyCode.F5)) { binding = true; Toast("Press a key for " + focus.Name); return true; }
            if (Input.GetKeyDown(KeyCode.F4))
            {
                focus.Fav = !focus.Fav;
                PlayerPrefs.SetInt("dcool.fav." + focus.Name, focus.Fav ? 1 : 0);
                PlayerPrefs.Save();
                Toast(focus.Name + (focus.Fav ? " added to FAVES" : " removed from FAVES"));
                return true;
            }
            return false;
        }

        private static Mod Nth(int t, int i)
        {
            foreach (Mod m in Mods.All) if (Shows(m, t) && i-- == 0) return m;
            return Mods.All[0];
        }

        private static void SetTab(int i)
        {
            tab = (i + Mods.Tabs.Length) % Mods.Tabs.Length;
            cursor = 0; page = 0; if (InTab(tab) > 0) focus = Nth(tab, 0); dragging = false;
        }

        private static void Flip(Mod m)
        {
            m.On = !m.On;
            Toast(m.Name + (m.On ? "  ON" : "  OFF") + (m.On && m.Key.Length > 0 ? "   (" + m.Key + ")" : ""));
        }

        public static void Draw_()
        {
            Event e = Event.current;
            bool paint = e.type == EventType.Repaint;
            float now = Time.unscaledTime;
            if (paint)
            {
                repaintDt = Mathf.Min(0.05f, now - lastRepaint);
                if (now > lastRepaint) fps = Mathf.Lerp(fps, 1f / (now - lastRepaint), 0.05f);
                lastRepaint = now;
                anim = Mathf.MoveTowards(anim, Open && Time.unscaledTime - openedAt >= Cinematic.Wait ? 1f : 0f, repaintDt * 3f);
                wheelAnim = Mathf.MoveTowards(wheelAnim, wheelHeld ? 1f : 0f, repaintDt * 6f);
            }

            float scale = Mathf.Min(Screen.height / 720f, Screen.width / 1180f);
            foreach (Mod m in Mods.All) if (m.Name == "BIG MENU" && m.On) { scale *= m.Value; break; }
            GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1f));
            float sw = Screen.width / scale, sh = Screen.height / scale;

            if (paint && toastUntil > now)
                global::DescenderCool.Draw.Pill(new Rect(sw * 0.5f - 160f, 22f, 320f, 36f), toast, 15, Accent, 0.35f);

            if (wheelAnim > 0f && !Open) DrawWheel(sw, sh, now);

            if (anim > 0f)
            {
                const float ox = 0f;   // the ring bursts into place where the orbs collide
                if (paint)
                {
                    global::DescenderCool.Draw.Box(new Rect(0, 0, sw, sh), new Color(0f, 0.01f, 0.05f, 0.4f * anim));
                    try { MenuFx.Back(sw, sh, CX + ox, CY, anim); }
                    catch (Exception x) { EffectsFailed(x); }
                    Flakes(sw, sh);
                }
                float pop = Mathf.Max(0.05f, Open ? Intro(0f, 2.6f) : anim);
                Zoom(scale, CX, CY, pop);
                if (paint) DrawHub(CX + ox, CY, now);
                DrawFooter(CX + ox, CY);
                GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1f));
                DrawPanel(CX + ox + R + 55f + (Open ? 0f : (1f - anim) * 900f), now);   // slides away on close
                DrawTabs(CX + ox + R + 55f + 388f + (Open ? 0f : (1f - anim) * 900f));
                if (paint)
                {
                    if (boltUntil > now)
                        global::DescenderCool.Draw.Bolt(new Vector2(CX + ox + R * 0.8f, CY), boltTo, 13f, global::DescenderCool.Draw.Fade(Accent, 0.9f));
                }
            }
            if (paint)
            {
                try { MenuFx.Front(sw, sh, CX, CY, R, Open ? anim : 0f, repaintDt, Open); }
                catch (Exception x) { EffectsFailed(x); }
                Fx.DrawScreen(1f);
                try { Cinematic.Draw_(sw, sh, CX, CY, Open); }
                catch (Exception x) { EffectsFailed(x); }
            }
            if (e.type == EventType.MouseUp) dragging = false;
            if (paint) { activate = false; nudge = 0f; }
            GUI.matrix = Matrix4x4.identity;
        }

        private static void EffectsFailed(Exception e)
        {
            MenuFx.Level = 0;
            MelonLoader.MelonLogger.Msg("Menu effects switched off: " + e);
        }

        // 0 to 1 with a little overshoot, starting `delay` seconds after the orbs collide.
        private static float Intro(float delay, float speed)
        {
            float wait = Cinematic.Wait;
            float u = Mathf.Clamp01((Time.unscaledTime - openedAt - wait - delay) * speed) - 1f;
            return 1f + 2.7f * u * u * u + 1.7f * u * u;
        }

        // Scales everything drawn afterwards around a point.
        private static void Zoom(float scale, float px, float py, float k)
        {
            GUI.matrix = Matrix4x4.TRS(new Vector3(px * scale * (1f - k), py * scale * (1f - k), 0f), Quaternion.identity,
                                       new Vector3(scale * k, scale * k, 1f));
        }

        private static void Flakes(float sw, float sh)
        {
            ambient += repaintDt;
            while (ambient > 0.09f)
            {
                ambient -= 0.09f;
                Fx.Add(false, new Vector3(Random.Range(0f, sw), -10f, 0f),
                       new Vector3(Random.Range(-20f, 20f), Random.Range(70f, 150f), 0f),
                       Color.HSVToRGB(Hue, 0.25f, 1f), Random.Range(3f, 5f), Random.Range(4f, 12f), 0f, Random.value < 0.4f);
            }
        }

        private static void DrawHub(float cx, float cy, float now)
        {
            Color a = Accent, soft = global::DescenderCool.Draw.Fade(Accent, 0.35f);
            Texture2D disc = global::DescenderCool.Draw.Disc, ring = global::DescenderCool.Draw.Ring, glow = global::DescenderCool.Draw.Glow;

            global::DescenderCool.Draw.Sprite(glow, cx, cy, R * 3.1f, global::DescenderCool.Draw.Fade(a, 0.4f));
            global::DescenderCool.Draw.Sprite(disc, cx, cy, R * 2f, new Color(0.015f, 0.05f, 0.13f, 0.94f));
            // drifting mist inside the hub
            for (int i = 0; i < 7; i++)
            {
                float t = now * (0.25f + i * 0.04f) + i * 0.9f;
                global::DescenderCool.Draw.Sprite(glow, cx + Mathf.Cos(t) * R * 0.55f, cy + Mathf.Sin(t) * R * 0.55f, R * 0.8f,
                                                  global::DescenderCool.Draw.Fade(a, 0.16f));
            }
            global::DescenderCool.Draw.Sprite(ring, cx, cy, R * 2f, a);
            global::DescenderCool.Draw.Sprite(ring, cx, cy, R * 1.72f, soft);
            // segmented outer band, slowly turning
            for (int i = 0; i < 6; i++)
                global::DescenderCool.Draw.Arc(cx, cy, R + 12f, now * 14f + i * 60f + (1f - Intro(0f, 1.2f)) * 420f, 44f, 7f, global::DescenderCool.Draw.Fade(a, 0.85f));
            for (int i = 0; i < 3; i++)
                global::DescenderCool.Draw.Arc(cx, cy, R - 17f, -now * 40f + i * 120f - (1f - Intro(0f, 1f)) * 700f, 30f, 4f, Color.white);
            for (int i = 0; i < 48; i++)
            {
                float t = i * 0.1309f;
                global::DescenderCool.Draw.Sprite(disc, cx + Mathf.Cos(t) * (R - 30f), cy + Mathf.Sin(t) * (R - 30f), i % 4 == 0 ? 5f : 2.5f, soft);
            }

            // hex core with clock, speed and frame rate
            global::DescenderCool.Draw.Sprite(global::DescenderCool.Draw.Hex, cx, cy + 14f, 270f, a);
            global::DescenderCool.Draw.Text(new Rect(cx - 100f, cy - 78f, 120f, 26f), DateTime.Now.ToString("HH:mm"), 20, Color.white, TextAnchor.MiddleRight);
            global::DescenderCool.Draw.Text(new Rect(cx + 28f, cy - 78f, 90f, 26f), Mathf.RoundToInt(fps) + " FPS", 13, new Color(0.45f, 1f, 0.65f), TextAnchor.MiddleLeft);
            Wheel(cx, cy + 6f, now);
            global::DescenderCool.Draw.Text(new Rect(cx - 90f, cy + 58f, 180f, 36f), Mathf.RoundToInt(Ride.Speed) + " KM/H", 24, Color.white, TextAnchor.MiddleCenter);
            global::DescenderCool.Draw.Text(new Rect(cx - 90f, cy + 98f, 180f, 20f), Ride.Online ? "ONLINE - MODS LOCKED" : "SOLO RIDE", 12,
                                            Ride.Online ? new Color(1f, 0.4f, 0.35f) : new Color(0.45f, 1f, 0.85f), TextAnchor.MiddleCenter);

            const string title = "DESCENDER COOL";
            global::DescenderCool.Draw.Pill(new Rect(cx - 130f, cy - R - 66f, 260f, 40f), "", 15, a, 0.3f);
            for (int i = 0; i < title.Length; i++)
            {
                float drop = (1f - Intro(i * 0.035f, 3f)) * -90f;
                float bob = Mathf.Sin(now * 3f + i * 0.5f) * 2.5f;
                Color c = Color.HSVToRGB(Mathf.Repeat(Hue + Mathf.Sin(now * 2f + i * 0.4f) * 0.09f, 1f), 0.4f, 1f);
                global::DescenderCool.Draw.Text(new Rect(cx - 119f + i * 17f, cy - R - 66f + drop + bob, 17f, 40f),
                                                title.Substring(i, 1), 18, c, TextAnchor.MiddleCenter);
            }
            // live speed arc round the core
            if (Ride.Speed >= 1f) global::DescenderCool.Draw.Arc(cx, cy, R - 46f, 140f, 260f * Mathf.Clamp01(Ride.Speed / 150f) * Intro(0.1f, 1.5f), 8f, Color.white);
        }

        // Little spinning bike wheel as the emblem.
        private static void Wheel(float x, float y, float now)
        {
            global::DescenderCool.Draw.Sprite(global::DescenderCool.Draw.Ring, x, y, 88f, Color.white);
            float spin = now * (1.5f + Ride.Speed * 0.1f);
            for (int i = 0; i < 6; i++)
                for (int k = 1; k < 9; k++)
                {
                    float t = spin + i * 1.047f;
                    global::DescenderCool.Draw.Sprite(global::DescenderCool.Draw.Disc, x + Mathf.Cos(t) * k * 4.6f, y + Mathf.Sin(t) * k * 4.6f, 3f, Accent);
                }
            global::DescenderCool.Draw.Sprite(global::DescenderCool.Draw.Glow, x, y, 36f, Color.white);
        }

        private static bool Click(Rect r)
        {
            if (!GUI.Button(r, "", GUIStyle.none)) return false;
            Vector2 m = Event.current.mousePosition;
            Fx.Burst(false, new Vector3(m.x, m.y, 0f), 170f, 14, 13f, Hue);
            Fx.Ring(false, new Vector3(m.x, m.y, 0f), Accent, 0.45f, 130f);
            return true;
        }

        // A rail of tabs down the right-hand side of the panel.
        private static void DrawTabs(float x)
        {
            for (int i = 0; i < Mods.Tabs.Length; i++)
            {
                Rect r = new Rect(x + (1f - Intro(0.1f + i * 0.035f, 3.2f)) * 500f, 134f + i * 42f, 130f, 36f);
                if (Click(r)) { SetTab(i); MenuFx.Swept(r.x + r.width * 0.5f, r.y + r.height * 0.5f); }
                if (Event.current.type != EventType.Repaint) continue;
                int on = 0;
                foreach (Mod m in Mods.All) if (Shows(m, i) && m.On) on++;
                if (i == tab) r.x -= 6f;
                global::DescenderCool.Draw.Pill(r, on > 0 ? Mods.Tabs[i] + "  " + on : Mods.Tabs[i], 12, Accent, i == tab ? 1f : 0f);
            }
        }

        private static void DrawFooter(float cx, float cy)
        {
            bool paint = Event.current.type == EventType.Repaint;
            Rect look = new Rect(cx - 205f, cy + R + 26f, 150f, 34f);
            Rect off = new Rect(cx - 45f, cy + R + 26f, 110f, 34f);
            Rect show = new Rect(cx + 75f, cy + R + 26f, 130f, 34f);
            if (Click(show)) { MenuFx.Level = (MenuFx.Level + 2) % 3; PlayerPrefs.SetInt("dcool.fx", MenuFx.Level); PlayerPrefs.Save(); }
            if (Click(look))
            {
                theme = (Theme + 1) % Themes.Length;
                PlayerPrefs.SetInt("dcool.theme", theme);
                PlayerPrefs.Save();
            }
            if (Click(off)) { Mods.AllOff(); Toast("ALL MODS OFF"); MenuFx.Closed(cx, cy); }
            if (!paint) return;
            global::DescenderCool.Draw.Pill(look, "THEME: " + Themes[Theme], 12, Accent, 0.15f);
            global::DescenderCool.Draw.Pill(show, MenuFx.Level == 2 ? "FX: MAX" : MenuFx.Level == 1 ? "FX: LOW" : "FX: OFF", 12, Accent, MenuFx.Level * 0.2f);
            global::DescenderCool.Draw.Pill(off, "ALL OFF", 14, new Color(1f, 0.2f, 0.2f), 0.6f);
        }

        private static void DrawPanel(float x, float now)
        {
            bool paint = Event.current.type == EventType.Repaint;
            const float y = 190f, w = 172f, h = 40f, gap = 12f;
            if (paint)
            {
                Rect card = new Rect(x - 18f + (1f - Intro(0f, 3f)) * 600f, y - 58f, w * 2f + gap + 36f, 500f);
                global::DescenderCool.Draw.Box(new Rect(card.x + 16f, card.y - 4f, card.width - 32f, 3f), Accent);
                GUI.color = new Color(0.02f, 0.06f, 0.14f, 0.82f);
                GUI.DrawTexture(card, global::DescenderCool.Draw.Card);
                GUI.color = global::DescenderCool.Draw.Fade(Accent, 0.6f);
                GUI.DrawTexture(card, global::DescenderCool.Draw.CardEdge);
                GUI.color = Color.white;
                global::DescenderCool.Draw.Text(new Rect(x + 4f, y - 40f, 200f, 24f), Mods.Tabs[tab] + " MODS", 18, Color.white, TextAnchor.MiddleLeft);
                if (tab == Faves && InTab(tab) == 0)
                    global::DescenderCool.Draw.Text(new Rect(x, y, w * 2f + gap, 30f), "Select a mod and press F4 to add it here", 13, Accent, TextAnchor.MiddleCenter);
                global::DescenderCool.Draw.Text(new Rect(x, y + 406f, w * 2f + gap, 20f), "F4 favourite    F5 bind a key", 11, new Color(1f, 1f, 1f, 0.6f), TextAnchor.MiddleCenter);
                global::DescenderCool.Draw.Text(new Rect(x + w, y - 40f, w + gap - 4f, 24f), InTab(tab) + " mods", 13, Accent, TextAnchor.MiddleRight);
                global::DescenderCool.Draw.Box(new Rect(x, y - 12f, w * 2f + gap, 2f), Accent);
            }
            int i = 0, index = 0;
            foreach (Mod m in Mods.All)
            {
                if (!Shows(m, tab)) { index++; continue; }
                if (i / PerPage != page) { i++; index++; continue; }
                int slot = i % PerPage;
                Rect r = new Rect(x + (slot % 2) * (w + gap), y + (slot / 2) * (h + gap), w, h);
                r.x += (1f - Intro(0.05f + slot * 0.04f, 3.2f)) * 560f;   // fly in one by one
                bool hover = r.Contains(Event.current.mousePosition);
                bool clicked = Click(r);
                if (paint && activate && cursor == i) clicked = true;
                if (clicked)
                {
                    Flip(m);
                    MenuFx.Toggled(new Vector2(r.x + w * 0.5f, r.y + h * 0.5f), m.On);
                    focus = m; cursor = i;
                    boltTo = new Vector2(r.x, r.y + h * 0.5f);
                    boltUntil = now + 0.25f;
                }
                if (paint)
                {
                    lit[index] = Mathf.MoveTowards(lit[index], m.On ? 1f : 0f, repaintDt * 6f);
                    Rect d = hover || cursor == i ? new Rect(r.x - 4f, r.y - 2f, r.width + 8f, r.height + 4f) : r;
                    global::DescenderCool.Draw.Pill(d, m.Name, m.Name.Length > 13 ? 11 : 13, Accent, lit[index]);
                    global::DescenderCool.Draw.Sprite(global::DescenderCool.Draw.Disc, d.x + 17f, d.y + d.height * 0.5f, 8f,
                                                      m.On ? new Color(0.35f, 1f, 0.6f) : new Color(1f, 1f, 1f, 0.22f));
                }
                i++; index++;
            }
            int pages = (i + PerPage - 1) / PerPage;
            float below = y + (PerPage / 2) * (h + gap);
            Rect back = new Rect(x, below, 56f, 30f);
            Rect next = new Rect(x + w * 0.5f, below, w + gap, 30f);
            if (pages > 1)
            {
                if (Click(next)) { page = (page + 1) % pages; cursor = page * PerPage; focus = Nth(tab, cursor); }
                if (Click(back)) { page = (page + pages - 1) % pages; cursor = page * PerPage; focus = Nth(tab, cursor); }
                if (paint) global::DescenderCool.Draw.Pill(back, "<", 14, Accent, 0.25f);
                if (paint) global::DescenderCool.Draw.Pill(next, "PAGE " + (page + 1) + " / " + pages + "  >", 12, Accent, 0.25f);
            }
            Settings(x, below + 40f, w * 2f + gap);
        }

        private static void Settings(float x, float y, float w)
        {
            Event e = Event.current;
            Mod m = focus;
            Rect bar = new Rect(x + 16f, y + 66f, w - 32f, 6f);
            if (m.SliderName != null)
            {
                if (e.type == EventType.MouseDown && new Rect(bar.x - 8f, bar.y - 14f, bar.width + 16f, 34f).Contains(e.mousePosition))
                {
                    dragging = true; e.Use();
                }
                if (dragging && Input.GetMouseButton(0))
                    m.Value = Mathf.Lerp(m.Min, m.Max, Mathf.Clamp01((e.mousePosition.x - bar.x) / bar.width));
            }
            if (e.type != EventType.Repaint) return;

            global::DescenderCool.Draw.Box(new Rect(x, y, w, 88f), new Color(0.02f, 0.05f, 0.11f, 0.85f));
            global::DescenderCool.Draw.Box(new Rect(x, y, 3f, 88f), Accent);
            string title = m.Name + (m.Key.Length > 0 ? "   [" + m.Key + "]" : "");
            global::DescenderCool.Draw.Text(new Rect(x + 16f, y + 8f, w, 22f), title, 14, Color.white, TextAnchor.MiddleLeft);
            if (m.SliderName == null)
            {
                global::DescenderCool.Draw.Text(new Rect(x + 16f, y + 40f, w, 22f), "No settings  -  click to switch on or off", 12, Accent, TextAnchor.MiddleLeft);
                return;
            }
            if (nudge != 0f) m.Value = Mathf.Clamp(m.Value + nudge * (m.Max - m.Min), m.Min, m.Max);
            float t = Mathf.Clamp01((m.Value - m.Min) / (m.Max - m.Min));
            global::DescenderCool.Draw.Text(new Rect(x + 16f, y + 34f, w - 32f, 22f), m.SliderName + "  " + m.Value.ToString(m.Max < 1f ? "0.000" : "0.0"), 13, Accent, TextAnchor.MiddleLeft);
            global::DescenderCool.Draw.Box(bar, new Color(0.15f, 0.2f, 0.32f));
            global::DescenderCool.Draw.Box(new Rect(bar.x, bar.y, bar.width * t, bar.height), Accent);
            global::DescenderCool.Draw.Sprite(global::DescenderCool.Draw.Glow, bar.x + bar.width * t, bar.y + 3f, 40f, Accent);
            global::DescenderCool.Draw.Sprite(global::DescenderCool.Draw.Disc, bar.x + bar.width * t, bar.y + 3f, 16f, Color.white);
        }

        // Hold V, point at a mod, let go.
        private static void DrawWheel(float sw, float sh, float now)
        {
            float cx = sw * 0.5f, cy = sh * 0.5f;
            if (Event.current.type != EventType.Repaint) return;
            Vector2 mouse = Event.current.mousePosition;
            float dx = mouse.x - cx, dy = mouse.y - cy;
            picked = -1;
            if (wheelHeld && dx * dx + dy * dy > 60f * 60f)
                picked = Mathf.RoundToInt(Mathf.Repeat(Mathf.Atan2(dy, dx) * 57.2958f + 90f, 360f) / 45f) % 8;

            global::DescenderCool.Draw.Sprite(global::DescenderCool.Draw.Glow, cx, cy, 620f * wheelAnim, global::DescenderCool.Draw.Fade(Accent, 0.3f));
            global::DescenderCool.Draw.Sprite(global::DescenderCool.Draw.Disc, cx, cy, 116f * wheelAnim, new Color(0.02f, 0.05f, 0.12f, 0.92f));
            global::DescenderCool.Draw.Sprite(global::DescenderCool.Draw.Ring, cx, cy, 118f * wheelAnim, Accent);
            global::DescenderCool.Draw.Arc(cx, cy, 70f * wheelAnim, now * 90f, 110f, 5f, Accent);
            global::DescenderCool.Draw.Text(new Rect(cx - 60f, cy - 15f, 120f, 30f), "QUICK", 15, Color.white, TextAnchor.MiddleCenter);
            for (int i = 0; i < 8; i++)
            {
                float a = (i * 45f - 90f) * 0.0174533f;
                float px = cx + Mathf.Cos(a) * 190f * wheelAnim, py = cy + Mathf.Sin(a) * 160f * wheelAnim;
                Mod m = Mods.Wheel[i];
                float grow = i == picked ? 1.15f : 1f;
                global::DescenderCool.Draw.Pill(new Rect(px - 66f * grow, py - 19f * grow, 132f * grow, 38f * grow), m.Name, 12,
                                                Accent, m.On ? 1f : i == picked ? 0.5f : 0f);
                if (i == picked)
                    global::DescenderCool.Draw.Bolt(new Vector2(cx, cy), new Vector2(px, py), 9f, global::DescenderCool.Draw.Fade(Accent, 0.8f));
            }
        }
    }
}
