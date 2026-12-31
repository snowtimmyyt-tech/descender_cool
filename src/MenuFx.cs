using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

namespace DescenderCool
{
    // The show around the menu. Level: 2 = max, 1 = low, 0 = off.
    public static class MenuFx
    {
        private static int level = -1;

        // Read on first use: Unity is not ready for this while mods are still loading.
        public static int Level
        {
            get { if (level < 0) level = Mathf.Clamp(PlayerPrefs.GetInt("dcool.fx", 2), 0, 2); return level; }
            set { level = value; }
        }
        private static float openedAt = -10f;
        private static bool merged = true;

        private class Shard { public float x, y, vx, vy, life, max, size; public int angle; }
        private class Strike { public Vector2 at; public float time; public bool on; }
        private static readonly List<Shard> shards = new List<Shard>();
        private static readonly List<Strike> strikes = new List<Strike>();

        private static readonly Color Blue = new Color(0.2f, 0.7f, 1f), Red = new Color(1f, 0.18f, 0.3f), Violet = new Color(0.75f, 0.35f, 1f);

        public static void Opened() { openedAt = Time.unscaledTime; merged = false; }

        // The ring waits for the two orbs to collide.
        public static bool Ready { get { return Level == 0 || Time.unscaledTime - openedAt > 0.4f; } }

        public static void Closed(float cx, float cy) { if (Level > 0) Shatter(cx, cy, 50, 520f); }

        public static void Toggled(Vector2 at, bool on)
        {
            if (Level == 0) return;
            if (on) { Strike s = new Strike(); s.at = at; s.time = Time.unscaledTime; s.on = true; strikes.Add(s); }
            else Shatter(at.x, at.y, 14, 260f);
        }

        private static void Shatter(float x, float y, int count, float speed)
        {
            for (int i = 0; i < count && shards.Count < 140; i++)
            {
                float a = Random.Range(0f, 6.283f), v = Random.Range(speed * 0.3f, speed);
                Add(x, y, Mathf.Cos(a) * v, Mathf.Sin(a) * v, Random.Range(0.5f, 1.1f), Random.Range(12f, 34f));
            }
        }

        private static void Add(float x, float y, float vx, float vy, float life, float size)
        {
            Shard s = new Shard();
            s.x = x; s.y = y; s.vx = vx; s.vy = vy; s.life = s.max = life; s.size = size;
            s.angle = Random.Range(0, Draw.Shards.Length);
            shards.Add(s);
        }

        private static void Orb(float x, float y, float size, Color c)
        {
            Draw.Sprite(Draw.Glow, x, y, size * 2.6f, Draw.Fade(c, 0.55f));
            Draw.Sprite(Draw.Glow, x, y, size * 1.3f, c);
            Draw.Sprite(Draw.Glow, x, y, size * 0.6f, Color.white);
        }

        // A tilted ellipse of light running round a centre.
        private static void Streak(float cx, float cy, float rx, float ry, float tilt, float head, Color c, int length)
        {
            float ct = Mathf.Cos(tilt), st = Mathf.Sin(tilt);
            for (int i = 0; i < length; i++)
            {
                float a = head - i * 0.045f;
                float x = Mathf.Cos(a) * rx, y = Mathf.Sin(a) * ry;
                float f = 1f - (float)i / length;
                Draw.Sprite(Draw.Glow, cx + x * ct - y * st, cy + x * st + y * ct, 6f + 15f * f, Draw.Fade(c, Mathf.Min(1f, f * 1.6f)));
            }
        }

        private static float trail;
        private static Vector2 lastMouse;

        // Northern lights, shooting stars, warp streaks, a black hole and energy pulses.
        private static void Sky(float sw, float sh, float cx, float cy, float alpha, float t)
        {
            for (int band = 0; band < 3; band++)
            {
                Color c = band == 0 ? new Color(0.2f, 1f, 0.7f) : band == 1 ? Blue : Violet;
                for (int i = 0; i < 26; i++)
                {
                    float x = i * sw / 25f;
                    float y = 30f + band * 34f + Mathf.Sin(t * 0.9f + i * 0.42f + band * 2f) * 34f;
                    GUI.color = Draw.Fade(c, (0.13f + 0.07f * Mathf.Sin(t * 2f + i)) * alpha);
                    GUI.DrawTexture(new Rect(x - 40f, y - 70f, 80f, 140f), Draw.Glow);
                    GUI.color = Color.white;
                }
            }
            for (int i = 0; i < 3; i++)
            {
                float p = Mathf.Repeat(t * 0.55f + i * 0.37f, 1.6f);
                if (p > 1f) continue;
                float x = Mathf.Repeat(i * 431f + Mathf.Floor(t * 0.55f + i * 0.37f) * 197f, sw) + p * 340f;
                float y = 40f + i * 90f + p * 190f;
                for (int k = 0; k < 16; k++)
                    Draw.Sprite(Draw.Glow, x - k * 8f, y - k * 4.5f, 14f - k * 0.7f, new Color(0.85f, 0.95f, 1f, (1f - k / 16f) * alpha));
            }
            // warp streaks flying out from the hub
            for (int i = 0; i < 34; i++)
            {
                float a = i * 2.39996f;
                float p = Mathf.Repeat(t * (0.35f + i % 5 * 0.08f) + i * 0.137f, 1f);
                float from = 270f + p * p * 560f;
                for (int k = 0; k < 5; k++)
                {
                    float d = from + k * (4f + p * 9f);
                    Draw.Sprite(Draw.Disc, cx + Mathf.Cos(a) * d, cy + Mathf.Sin(a) * d, 2f + p * 2f, new Color(0.7f, 0.85f, 1f, p * (k + 1) / 6f * alpha));
                }
            }
            // black hole in the bottom right corner
            float hx = sw - 130f, hy = sh - 120f;
            Draw.Sprite(Draw.Glow, hx, hy, 260f, Draw.Fade(Violet, 0.55f * alpha));
            for (int arm = 0; arm < 4; arm++)
                for (int k = 0; k < 22; k++)
                {
                    float r = 26f + k * 3.6f;
                    float a = arm * 1.5708f + t * 2.4f + k * 0.2f;
                    Draw.Sprite(Draw.Glow, hx + Mathf.Cos(a) * r, hy + Mathf.Sin(a) * r * 0.55f, 13f - k * 0.3f,
                                Draw.Fade(arm % 2 == 0 ? Blue : Violet, (1f - k / 22f) * alpha));
                }
            Draw.Sprite(Draw.Disc, hx, hy, 40f, new Color(0f, 0f, 0f, alpha));
            Draw.Sprite(Draw.Ring, hx, hy, 46f, Draw.Fade(Color.white, alpha));
            // a pulse rolling out of the hub every few seconds
            float beat = Mathf.Repeat(t, 2.6f) / 1.1f;
            if (beat < 1f)
            {
                Draw.Sprite(Draw.Ring, cx, cy, 470f + beat * 620f, Draw.Fade(Menu.Accent, (1f - beat) * 0.8f * alpha));
                Draw.Sprite(Draw.Ring, cx, cy, 470f + beat * 480f, Draw.Fade(Violet, (1f - beat) * 0.5f * alpha));
            }
            // breathing glow down both edges
            float breathe = 0.16f + 0.08f * Mathf.Sin(t * 1.8f);
            Draw.Sprite(Draw.Glow, 0f, sh * 0.5f, sh * 0.9f, Draw.Fade(Blue, breathe * alpha));
            Draw.Sprite(Draw.Glow, sw, sh * 0.5f, sh * 0.9f, Draw.Fade(Red, breathe * alpha));
        }

        private static void Sparks(float dt)
        {
            Vector2 m = Event.current.mousePosition;
            float dx = m.x - lastMouse.x, dy = m.y - lastMouse.y;
            lastMouse = m;
            trail += dt;
            if (dx * dx + dy * dy < 4f || trail < 0.02f) return;
            trail = 0f;
            Fx.Add(false, new Vector3(m.x, m.y, 0f), new Vector3(Random.Range(-60f, 60f), Random.Range(-60f, 60f), 0f),
                   Color.HSVToRGB(Random.Range(0.5f, 0.85f), 0.65f, 1f), 0.6f, Random.Range(10f, 22f), 90f, true);
        }

        // A spray of crystals when the tab changes.
        public static void Swept(float x, float y) { if (Level > 0) Shatter(x, y, 24, 420f); }

        // Behind the menu: storm clouds, ripples, drifting crystals.
        public static void Back(float sw, float sh, float cx, float cy, float alpha)
        {
            if (Level == 0 || alpha <= 0f) return;
            float t = Time.unscaledTime;
            int clouds = Level == 2 ? 14 : 6;
            for (int i = 0; i < clouds; i++)
            {
                float x = Mathf.Repeat(i * 263f + t * (9f + i % 4 * 5f), sw + 400f) - 200f;
                float y = Mathf.Repeat(i * 157f, sh) + Mathf.Sin(t * 0.4f + i) * 40f;
                Color c = i % 3 == 0 ? Violet : i % 3 == 1 ? Blue : new Color(0.15f, 0.2f, 1f);
                Draw.Sprite(Draw.Glow, x, y, 300f + i % 5 * 70f, Draw.Fade(c, 0.3f * alpha));
            }
            // ripples spreading under the hub
            for (int i = 0; i < 4; i++)
            {
                float p = Mathf.Repeat(t * 0.4f + i * 0.25f, 1f);
                float w = 300f + p * 900f;
                GUI.color = Draw.Fade(Menu.Accent, (1f - p) * 0.9f * alpha);
                GUI.DrawTexture(new Rect(cx - w * 0.5f, cy + 200f - w * 0.14f, w, w * 0.28f), Draw.Ring);
                GUI.color = Color.white;
            }
            if (Level < 2) return;
            Sky(sw, sh, cx, cy, alpha, t);
            // short lightning forks in the sky
            float slot = Mathf.Floor(t * 1.6f);
            if (t * 1.6f - slot < 0.2f)
            {
                float x = Mathf.Repeat(slot * 397f, sw);
                Vector2 top = new Vector2(x, 0f), mid = new Vector2(x + Mathf.Sin(slot) * 90f, sh * 0.2f);
                Draw.Bolt(top, mid, 22f, Draw.Fade(Blue, 0.7f * alpha));
                Draw.Bolt(mid, new Vector2(mid.x - 70f, sh * 0.34f), 16f, Draw.Fade(Violet, 0.6f * alpha));
            }
            for (int i = 0; i < 12; i++)
            {
                float x = Mathf.Repeat(i * 173f + 90f, sw);
                float y = sh - Mathf.Repeat(t * (18f + i % 5 * 9f) + i * 131f, sh + 80f);
                GUI.color = new Color(0.6f, 0.75f, 1f, 0.7f * alpha);
                float size = 26f + i % 4 * 11f;
                GUI.DrawTexture(new Rect(x - size * 0.5f, y - size * 0.5f, size, size), Draw.Shards[(i + (int)(t * 3f)) % Draw.Shards.Length]);
                GUI.color = Color.white;
            }
        }

        // In front of the menu: orbit streaks, rim lightning, orbs, shards and the pointer beam.
        public static void Front(float sw, float sh, float cx, float cy, float radius, float alpha, float dt, bool open)
        {
            float t = Time.unscaledTime;
            if (Level > 0 && alpha > 0f)
            {
                Streak(cx, cy, radius + 38f, radius * 0.38f, 0.45f, t * 2.6f, Draw.Fade(Blue, alpha), Level == 2 ? 36 : 18);
                Streak(cx, cy, radius + 38f, radius * 0.38f, -0.45f, -t * 2.2f, Draw.Fade(Red, alpha), Level == 2 ? 36 : 18);
                if (Level == 2)
                {
                    Streak(cx, cy, radius * 0.45f, radius + 30f, 0.2f, t * 1.8f, Draw.Fade(Violet, alpha * 0.8f), 30);
                    float step = Mathf.Floor(t * 9f);
                    float a = step * 2.39f;
                    Draw.Bolt(new Vector2(cx + Mathf.Cos(a) * radius, cy + Mathf.Sin(a) * radius),
                              new Vector2(cx + Mathf.Cos(a + 0.6f) * radius, cy + Mathf.Sin(a + 0.6f) * radius),
                              14f, new Color(0.7f, 0.88f, 1f, 0.85f * alpha));
                }
            }

            // intro: red and blue orbs spiral together and burst
            float since = t - openedAt;
            if (Level > 0 && open && since < 0.4f)
            {
                float p = since / 0.4f, reach = (1f - p * p) * 260f, a = p * 7f;
                float dx = Mathf.Cos(a) * reach, dy = Mathf.Sin(a) * reach * 0.6f;
                Streak(cx, cy, reach + 1f, reach * 0.6f + 1f, 0f, a, Blue, 24);
                Streak(cx, cy, reach + 1f, reach * 0.6f + 1f, 0f, a + 3.1416f, Red, 24);
                Orb(cx + dx, cy + dy, 46f + p * 30f, Blue);
                Orb(cx - dx, cy - dy, 46f + p * 30f, Red);
            }
            else if (Level > 0 && open && !merged)
            {
                merged = true;
                Vector3 mid = new Vector3(cx, cy, 0f);
                Fx.Ring(false, mid, Violet, 0.6f, 900f);
                Fx.Ring(false, mid, Color.white, 0.4f, 560f);
                Fx.Burst(false, mid, 620f, 90, 20f, 0.8f);
            }
            if (Level > 0 && open && since >= 0.4f && since < 0.9f)
                Orb(cx, cy, (0.9f - since) * 340f, Violet);

            // switching a mod on: two orbs fly in from both sides
            for (int i = strikes.Count - 1; i >= 0; i--)
            {
                Strike s = strikes[i];
                float p = (t - s.time) / 0.28f;
                if (p >= 1f)
                {
                    Vector3 at = new Vector3(s.at.x, s.at.y, 0f);
                    Fx.Ring(false, at, Violet, 0.5f, 260f);
                    Fx.Burst(false, at, 300f, 26, 14f, 0.8f);
                    strikes.RemoveAt(i);
                    continue;
                }
                float gap = (1f - p) * 150f, lift = Mathf.Sin(p * 3.1416f) * 60f;
                Orb(s.at.x - gap, s.at.y - lift, 24f, Blue);
                Orb(s.at.x + gap, s.at.y + lift, 24f, Red);
            }

            for (int i = shards.Count - 1; i >= 0; i--)
            {
                Shard s = shards[i];
                s.life -= dt;
                if (s.life <= 0f) { shards.RemoveAt(i); continue; }
                s.vy += 420f * dt;
                s.x += s.vx * dt; s.y += s.vy * dt;
                GUI.color = new Color(0.65f, 0.82f, 1f, s.life / s.max);
                int frame = (s.angle + (int)(s.life * 14f)) % Draw.Shards.Length;
                GUI.DrawTexture(new Rect(s.x - s.size * 0.5f, s.y - s.size * 0.5f, s.size, s.size), Draw.Shards[frame]);
                GUI.color = Color.white;
            }

            if (Level == 2 && open && alpha >= 1f) Sparks(dt);

            // laser pointer to the mouse
            if (Level > 0 && open && alpha >= 1f)
            {
                Vector2 m = Event.current.mousePosition;
                Vector2 from = new Vector2(sw * 0.82f, sh + 20f);
                for (int i = 0; i <= 40; i++)
                {
                    float f = i / 40f;
                    Draw.Sprite(Draw.Glow, Mathf.Lerp(from.x, m.x, f), Mathf.Lerp(from.y, m.y, f), 16f - 9f * f, Draw.Fade(Menu.Accent, 0.55f));
                }
                Draw.Sprite(Draw.Ring, m.x, m.y, 24f + Mathf.Sin(t * 8f) * 4f, Menu.Accent);
                Draw.Sprite(Draw.Glow, m.x, m.y, 26f, Color.white);
            }
        }
    }
}
