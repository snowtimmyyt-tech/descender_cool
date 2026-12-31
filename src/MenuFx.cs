using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

namespace DescenderCool
{
    // The show around the menu. Level: 2 = max, 1 = low, 0 = off.
    public static class MenuFx
    {
        public static int Level = 2;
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
