using UnityEngine;
using Random = UnityEngine.Random;

namespace DescenderCool
{
    // The opening and closing sequences. Everything is timed from the moment of the key press.
    public static class Cinematic
    {
        private const float Impact = 1.0f;
        private static float openedAt = -10f, closedAt = -10f;
        private static bool hit = true;

        private static readonly Color Blue = new Color(0.2f, 0.7f, 1f), Red = new Color(1f, 0.15f, 0.3f), Violet = new Color(0.75f, 0.35f, 1f);

        public static void Open() { openedAt = Time.unscaledTime; hit = false; }
        public static void Close() { closedAt = Time.unscaledTime; openedAt = -10f; }
        public static void Skip() { openedAt = Time.unscaledTime - 10f; hit = true; }

        // Seconds before the menu starts to assemble.
        public static float Wait { get { return MenuFx.Level == 2 ? Impact + 0.5f : MenuFx.Level == 1 ? 0.4f : 0f; } }

        public static bool Playing { get { return MenuFx.Level == 2 && Time.unscaledTime - openedAt < Impact + 1.1f; } }

        private static float Out(float t) { float u = 1f - Mathf.Clamp01(t); return 1f - u * u * u; }

        private static void Ring(float x, float y, float size, Color c)
        {
            Draw.Sprite(Draw.Ring, x, y, size, c);
            Draw.Sprite(Draw.Ring, x, y, size * 0.975f, Draw.Fade(c, 0.6f));
        }

        private static void Orb(float x, float y, float size, Color c)
        {
            Draw.Sprite(Draw.Glow, x, y, size * 3f, Draw.Fade(c, 0.6f));
            Draw.Sprite(Draw.Glow, x, y, size * 1.5f, c);
            Draw.Sprite(Draw.Glow, x, y, size * 0.7f, Color.white);
        }

        // A straight ray of light pointing out from a centre.
        private static void Ray(float cx, float cy, float angle, float from, float length, float thick, Color c)
        {
            float x = Mathf.Cos(angle), y = Mathf.Sin(angle);
            for (int k = 0; k < 7; k++)
            {
                float d = from + length * k / 6f;
                Draw.Sprite(Draw.Glow, cx + x * d, cy + y * d, thick * (0.4f + k / 10f), Draw.Fade(c, (k + 1) / 7f));
            }
        }

        public static void Draw_(float sw, float sh, float hubX, float hubY, bool open)
        {
            if (MenuFx.Level < 2) return;
            float cx = sw * 0.5f, cy = sh * 0.5f;
            if (!open) { Closing(cx, cy, hubX, hubY); return; }
            float p = Time.unscaledTime - openedAt;
            if (p > Impact + 1.1f) return;
            if (p < Impact) Charge(sw, sh, cx, cy, p / Impact);
            else Blast(sw, sh, cx, cy, hubX, hubY, p - Impact);
        }

        private static void Bars(float sw, float sh, float amount)
        {
            float bar = sh * 0.12f * amount;
            Draw.Box(new Rect(0f, 0f, sw, bar), new Color(0f, 0f, 0f, 1f));
            Draw.Box(new Rect(0f, sh - bar, sw, bar), new Color(0f, 0f, 0f, 1f));
            if (amount <= 0f) return;
            Draw.Box(new Rect(0f, bar, sw, 3f), Menu.Accent);
            Draw.Box(new Rect(0f, sh - bar - 3f, sw, 3f), Menu.Accent);
        }

        private static void Charge(float sw, float sh, float cx, float cy, float p)
        {
            Draw.Box(new Rect(0f, 0f, sw, sh), new Color(0f, 0f, 0.04f, 0.85f * Mathf.Clamp01(p * 4f)));
            float shake = p * p * 11f;
            cx += Random.Range(-shake, shake);
            cy += Random.Range(-shake, shake);

            // light being sucked into the middle
            for (int i = 0; i < 80; i++)
            {
                float f = Mathf.Repeat(p * (1.4f + p) + i * 0.137f, 1f);
                Ray(cx, cy, i * 2.39996f, (1f - f) * 720f, 30f + 90f * p, 10f, Draw.Fade(i % 3 == 0 ? Violet : Blue, f * Mathf.Clamp01(p * 3f)));
            }
            for (int i = 0; i < 4; i++)
            {
                float f = Mathf.Repeat(p * 2.2f + i * 0.25f, 1f);
                Ring(cx, cy, 900f * (1f - f) + 40f, Draw.Fade(Menu.Accent, f * 0.8f));
            }

            // two orbs spiralling in, faster and bigger
            float reach = (1f - p * p * p) * 430f, a = p * p * 15f;
            for (int k = 14; k >= 1; k--)
            {
                float back = Mathf.Max(0f, p - k * 0.012f);
                float r = (1f - back * back * back) * 430f, b = back * back * 15f, f = 1f - k / 15f;
                Draw.Sprite(Draw.Glow, cx + Mathf.Cos(b) * r, cy + Mathf.Sin(b) * r * 0.6f, 90f * f, Draw.Fade(Blue, f));
                Draw.Sprite(Draw.Glow, cx - Mathf.Cos(b) * r, cy - Mathf.Sin(b) * r * 0.6f, 90f * f, Draw.Fade(Red, f));
            }
            float x = Mathf.Cos(a) * reach, y = Mathf.Sin(a) * reach * 0.6f;
            Orb(cx + x, cy + y, 40f + p * 60f, Blue);
            Orb(cx - x, cy - y, 40f + p * 60f, Red);
            if (p > 0.45f)
                for (int i = 0; i < 2; i++)
                    Draw.Bolt(new Vector2(cx + x, cy + y), new Vector2(cx - x, cy - y), 46f, Draw.Fade(Violet, (p - 0.45f) * 1.8f));
            Draw.Sprite(Draw.Glow, cx, cy, p * p * 260f, Draw.Fade(Color.white, p * p));
            Bars(sw, sh, Out(p * 3f));
        }

        private static void Blast(float sw, float sh, float cx, float cy, float hubX, float hubY, float q)
        {
            if (!hit)
            {
                hit = true;
                MenuFx.Explode(cx, cy);
                Vector3 mid = new Vector3(cx, cy, 0f);
                Fx.Burst(false, mid, 900f, 140, 24f, 0.6f);
                Fx.Burst(false, mid, 600f, 90, 20f, 0.82f);
            }
            float fade = 1f - Mathf.Clamp01((q - 0.45f) / 0.4f);
            Draw.Box(new Rect(0f, 0f, sw, sh), new Color(0f, 0f, 0.04f, 0.8f * fade));
            float shake = Mathf.Clamp01(1f - q * 2.5f) * 22f;
            cx += Random.Range(-shake, shake);
            cy += Random.Range(-shake, shake);

            // shockwaves
            for (int i = 0; i < 6; i++)
            {
                float t = (q - i * 0.055f) / 0.75f;
                if (t <= 0f || t >= 1f) continue;
                Ring(cx, cy, Out(t) * (2100f - i * 180f), Draw.Fade(i % 3 == 0 ? Color.white : i % 3 == 1 ? Blue : Violet, 1f - t));
            }
            // light rays and lightning thrown outwards
            if (q < 0.55f)
                for (int i = 0; i < 44; i++)
                    Ray(cx, cy, i * 0.1428f + q * 0.6f, 60f + Out(q * 2f) * 620f, 120f * (1f - q), 16f,
                        Draw.Fade(i % 2 == 0 ? Blue : Red, 1f - q / 0.55f));
            if (q < 0.35f)
                for (int i = 0; i < 9; i++)
                {
                    float a = i * 0.698f + Mathf.Floor(q * 20f);
                    Draw.Bolt(new Vector2(cx, cy), new Vector2(cx + Mathf.Cos(a) * 520f, cy + Mathf.Sin(a) * 340f), 34f,
                              Draw.Fade(Color.white, 1f - q / 0.35f));
                }
            Draw.Sprite(Draw.Glow, cx, cy, 900f * (1f - q), Draw.Fade(Violet, Mathf.Clamp01(1f - q * 1.6f)));

            Title(sw, cx, cy, q);
            Bars(sw, sh, fade);

            // a comet carries the energy over to where the ring builds
            float fly = (q - 0.35f) / 0.18f;
            if (fly > 0f && fly < 1f)
                for (int k = 0; k < 12; k++)
                {
                    float f = Mathf.Clamp01(fly - k * 0.035f);
                    Orb(Mathf.Lerp(cx, hubX, f), Mathf.Lerp(cy, hubY, f), 46f - k * 3f, Draw.Fade(Blue, 1f - k / 12f));
                }

            // one short flash on impact
            if (q < 0.22f) Draw.Box(new Rect(0f, 0f, sw, sh), new Color(1f, 1f, 1f, 0.7f * (1f - q / 0.22f)));
        }

        // Giant letters slam down one by one, then lift away.
        private static void Title(float sw, float cx, float cy, float q)
        {
            const string title = "DESCENDER COOL";
            float leave = Mathf.Clamp01((q - 0.8f) / 0.3f);
            float step = Mathf.Min(62f, sw / 16f);
            for (int i = 0; i < title.Length; i++)
            {
                float t = (q - 0.04f - i * 0.022f) / 0.14f;
                if (t <= 0f) continue;
                float land = Out(t);
                int size = 64 + Mathf.RoundToInt((1f - land) * 8f) * 12;   // whole steps keep the font cache small
                float x = cx + (i - (title.Length - 1) * 0.5f) * step * (1f + (1f - land) * 0.8f);
                float y = cy - (1f - land) * 160f - leave * leave * 420f;
                string letter = title.Substring(i, 1);
                Rect r = new Rect(x - 90f, y - 90f, 180f, 180f);
                float alpha = Mathf.Clamp01(t * 2f) * (1f - leave);
                Draw.Sprite(Draw.Glow, x, y, 130f, Draw.Fade(i < 9 ? Blue : Violet, 0.45f * alpha));
                Draw.Text(new Rect(r.x - 4f, r.y, r.width, r.height), letter, size, Draw.Fade(Red, 0.8f * alpha), TextAnchor.MiddleCenter);
                Draw.Text(new Rect(r.x + 4f, r.y, r.width, r.height), letter, size, Draw.Fade(Blue, 0.8f * alpha), TextAnchor.MiddleCenter);
                Draw.Text(r, letter, size, Draw.Fade(Color.white, alpha), TextAnchor.MiddleCenter);
            }
        }

        // The menu collapses into a point and pops.
        private static void Closing(float cx, float cy, float hubX, float hubY)
        {
            float t = (Time.unscaledTime - closedAt) / 0.55f;
            if (t >= 1f) return;
            if (t < 0.55f)
            {
                float u = t / 0.55f;
                for (int i = 0; i < 3; i++) Ring(hubX, hubY, (1f - u) * (900f - i * 220f) + 10f, Draw.Fade(Menu.Accent, u));
                for (int i = 0; i < 40; i++) Ray(hubX, hubY, i * 0.157f, (1f - u) * 520f, 90f, 12f, Draw.Fade(Violet, u));
                Orb(hubX, hubY, 20f + u * 90f, Violet);
            }
            else
            {
                float u = (t - 0.55f) / 0.45f;
                Ring(hubX, hubY, Out(u) * 1500f, Draw.Fade(Color.white, 1f - u));
                Draw.Box(new Rect(0f, hubY - 3f * (1f - u), cx * 2f, 6f * (1f - u)), Draw.Fade(Color.white, 1f - u));
                Orb(hubX, hubY, 110f * (1f - u), Blue);
            }
        }
    }
}
