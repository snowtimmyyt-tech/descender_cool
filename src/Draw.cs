using UnityEngine;

namespace DescenderCool
{
    // Everything is drawn with IMGUI and generated textures, so no game assets or shaders are needed.
    public static class Draw
    {
        public static Texture2D Solid, Glow, Star;
        private static GUIStyle style;

        public static void Init()
        {
            if (Solid != null) return;
            Solid = Make(1, 0);
            Glow = Make(32, 1);
            Star = Make(32, 2);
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
