using UnityEngine;
using Random = UnityEngine.Random;

namespace DescenderCool
{
    // Everything is drawn with IMGUI and generated textures, so no game assets or shaders are needed.
    public static class Draw
    {
        public static Texture2D Solid, Glow, Star, Disc, Ring, Hex, Capsule, CapsuleEdge, Card, CardEdge;
        public static Texture2D[] Shards;
        private static GUIStyle style;

        public static void Init()
        {
            if (Solid != null) return;
            Solid = Make(1, 0);
            Glow = Make(32, 1);
            Star = Make(32, 2);
            Disc = Shape(256, 256, 0);
            Ring = Shape(256, 256, 1);
            Hex = Shape(256, 256, 2);
            Capsule = Shape(192, 48, 3);
            CapsuleEdge = Shape(192, 48, 4);
            Card = Shape(200, 236, 5);
            CardEdge = Shape(200, 236, 6);
            // crystal shards baked at eight angles, so they can tumble without rotating the GUI
            Shards = new Texture2D[8];
            for (int i = 0; i < 8; i++) Shards[i] = Crystal(48, i * 0.3927f);
        }

        private static Texture2D Crystal(int size, float angle)
        {
            Texture2D t = new Texture2D(size, size, TextureFormat.RGBA32, false);
            t.hideFlags = HideFlags.HideAndDontSave;
            t.wrapMode = TextureWrapMode.Clamp;
            float c = Mathf.Cos(angle), s = Mathf.Sin(angle);
            for (int x = 0; x < size; x++)
                for (int y = 0; y < size; y++)
                {
                    float px = (x + 0.5f) / size * 2f - 1f, py = (y + 0.5f) / size * 2f - 1f;
                    float u = px * c + py * s, v = py * c - px * s;
                    float d = Mathf.Abs(u) / 0.95f + Mathf.Abs(v) / 0.26f;
                    float a = Mathf.Clamp01((1f - d) * 7f);
                    a *= v > 0f ? 0.55f : 0.9f;                       // two facets
                    if (Mathf.Abs(v) < 0.025f && d < 1f) a = 1f;      // bright ridge
                    t.SetPixel(x, y, new Color(1f, 1f, 1f, a));
                }
            t.Apply();
            return t;
        }

        // Anti-aliased shapes from their distance to the edge (negative means inside).
        private static Texture2D Shape(int w, int h, int kind)
        {
            Texture2D t = new Texture2D(w, h, TextureFormat.RGBA32, false);
            t.hideFlags = HideFlags.HideAndDontSave;
            t.wrapMode = TextureWrapMode.Clamp;
            for (int x = 0; x < w; x++)
                for (int y = 0; y < h; y++)
                {
                    float px = x + 0.5f - w * 0.5f, py = y + 0.5f - h * 0.5f;
                    float d;
                    if (kind <= 1) d = Mathf.Sqrt(px * px + py * py) - (w * 0.5f - 2f);
                    else if (kind == 2) d = Mathf.Max(Mathf.Abs(px) * 0.866f + Mathf.Abs(py) * 0.5f, Mathf.Abs(py)) - (w * 0.5f - 18f);
                    else if (kind >= 5)
                    {
                        const float round = 16f;
                        float qx = Mathf.Max(Mathf.Abs(px) - (w * 0.5f - round - 1f), 0f);
                        float qy = Mathf.Max(Mathf.Abs(py) - (h * 0.5f - round - 1f), 0f);
                        d = Mathf.Sqrt(qx * qx + qy * qy) - round;
                    }
                    else
                    {
                        float cx = Mathf.Max(Mathf.Abs(px) - (w - h) * 0.5f, 0f);
                        d = Mathf.Sqrt(cx * cx + py * py) - (h * 0.5f - 1.5f);
                    }
                    float a;
                    if (kind == 0 || kind == 3 || kind == 5) a = Mathf.Clamp01(0.5f - d);
                    else a = Mathf.Clamp01(2f - Mathf.Abs(d + 2f));
                    t.SetPixel(x, y, new Color(1f, 1f, 1f, a));
                }
            t.Apply();
            return t;
        }

        // Arcs, bolts and beams are chains of small glows, so no rotation is needed.
        public static void Arc(float cx, float cy, float radius, float fromDeg, float sweepDeg, float thick, Color c)
        {
            int n = Mathf.Max(1, Mathf.RoundToInt(Mathf.Abs(sweepDeg) * radius * 0.0175f / (thick * 0.45f)));
            for (int i = 0; i <= n; i++)
            {
                float a = (fromDeg + sweepDeg * i / n) * 0.0174533f;
                Sprite(Disc, cx + Mathf.Cos(a) * radius, cy + Mathf.Sin(a) * radius, thick, c);
            }
        }

        public static void Bolt(Vector2 from, Vector2 to, float jag, Color c)
        {
            float px = from.x, py = from.y;
            for (int i = 1; i <= 6; i++)
            {
                float t = i / 6f;
                float nx = Mathf.Lerp(from.x, to.x, t) + (i < 6 ? Random.Range(-jag, jag) : 0f);
                float ny = Mathf.Lerp(from.y, to.y, t) + (i < 6 ? Random.Range(-jag, jag) : 0f);
                for (int k = 0; k < 9; k++)
                    Sprite(Glow, Mathf.Lerp(px, nx, k / 9f), Mathf.Lerp(py, ny, k / 9f), 9f, c);
                px = nx; py = ny;
            }
        }

        public static void Beam(Vector2 from, Vector2 to, Color c)
        {
            for (int i = 0; i <= 90; i++)
            {
                float x = Mathf.Lerp(from.x, to.x, i / 90f), y = Mathf.Lerp(from.y, to.y, i / 90f);
                Sprite(Glow, x, y, 22f, Fade(c, 0.6f));
                Sprite(Disc, x, y, 4f, Color.white);
            }
            Sprite(Glow, to.x, to.y, 70f, c);
        }

        // A dark capsule with a glowing edge. lit goes from 0 (idle) to 1 (on).
        public static void Pill(Rect r, string label, int size, Color accent, float lit)
        {
            Sprite(Glow, r.x + r.width * 0.5f, r.y + r.height * 0.5f, r.width * 1.2f, Fade(accent, 0.45f * lit));
            GUI.color = Color.Lerp(new Color(0.02f, 0.05f, 0.11f, 0.93f), Fade(accent, 0.95f), lit * 0.55f);
            GUI.DrawTexture(r, Capsule);
            GUI.color = Color.Lerp(Fade(accent, 0.75f), Color.white, lit);
            GUI.DrawTexture(r, CapsuleEdge);
            GUI.color = Color.white;
            // a shine sweeping across switched-on buttons
            if (lit > 0.5f && MenuFx.Level > 0)
            {
                float p = Mathf.Repeat(Time.unscaledTime * 0.9f + r.y * 0.013f, 1.8f);
                if (p < 1f) Sprite(Glow, r.x + r.height * 0.5f + p * (r.width - r.height), r.y + r.height * 0.5f, r.height * 1.3f, new Color(1f, 1f, 1f, 0.55f));
            }
            Text(r, label, size, Color.white, TextAnchor.MiddleCenter);
        }

        private static Texture2D Make(int size, int kind)
        {
            Texture2D t = new Texture2D(size, size, TextureFormat.RGBA32, false);
            t.hideFlags = HideFlags.HideAndDontSave;
            t.wrapMode = TextureWrapMode.Clamp;
            for (int x = 0; x < size; x++)
                for (int y = 0; y < size; y++)
                {
                    float a = 1f;
                    if (kind > 0)
                    {
                        float dx = (x + 0.5f) / size * 2f - 1f, dy = (y + 0.5f) / size * 2f - 1f;
                        float d = Mathf.Clamp01(1f - Mathf.Pow(dx * dx + dy * dy, 0.5f));
                        a = d * d;
                        if (kind == 2)
                        {
                            float ray = Mathf.Clamp01(1f - Mathf.Abs(dx * dy) * 18f);
                            a = Mathf.Clamp01(a * 1.5f + ray * ray * d);
                        }
                    }
                    t.SetPixel(x, y, new Color(1f, 1f, 1f, a));
                }
            t.Apply();
            return t;
        }

        public static Color Fade(Color c, float a) { return new Color(c.r, c.g, c.b, c.a * a); }

        public static void Box(Rect r, Color c)
        {
            GUI.color = c;
            GUI.DrawTexture(r, Solid);
            GUI.color = Color.white;
        }

        public static void Sprite(Texture2D tex, float x, float y, float size, Color c)
        {
            GUI.color = c;
            GUI.DrawTexture(new Rect(x - size * 0.5f, y - size * 0.5f, size, size), tex);
            GUI.color = Color.white;
        }

        public static void Text(Rect r, string s, int size, Color c, TextAnchor anchor)
        {
            if (style == null) style = new GUIStyle(GUI.skin.label);
            style.fontSize = size;
            style.fontStyle = FontStyle.Bold;
            style.alignment = anchor;
            style.wordWrap = false;
            style.normal.textColor = Color.white;
            GUI.color = new Color(0f, 0f, 0f, c.a * 0.7f);
            GUI.Label(new Rect(r.x + 1.5f, r.y + 1.5f, r.width, r.height), s, style);
            GUI.color = c;
            GUI.Label(r, s, style);
            GUI.color = Color.white;
        }
    }
}
