using UnityEngine;
using Random = UnityEngine.Random;

namespace DescenderCool
{
    public static class Effects
    {
        private static float trailTimer, fireworkTimer, snowTimer, fovOriginal;
        private static bool fovApplied, fogApplied, fogWas;
        private static float fogDensityWas;
        private static Color fogColorWas;
        private static FogMode fogModeWas;

        public static void Shockwave(Vector3 at, float hue)
        {
            Fx.Burst(true, at, 9f, 55, 0.35f, hue);
            Fx.Ring(true, at, Color.HSVToRGB(hue, 0.6f, 1f), 0.7f, 6f);
        }

        public static void Update()
        {
            bool landed = Ride.Landed();
            Rigidbody b = Ride.Body;
            Camera cam = Camera.main;
            float dt = Time.deltaTime;

            if (b != null && dt > 0f)
            {
                // spawn just behind the rider so the trail does not cover them
                Vector3 at = b.position - b.velocity.normalized * 0.7f;
                trailTimer += dt;
                while (trailTimer > 0.02f)
                {
                    trailTimer -= 0.02f;
                    if (Ride.Speed < 3f) continue;
                    if (Mods.Rainbow.On)
                        Fx.Add(true, at + Random.insideUnitSphere * 0.15f, Vector3.zero,
                               Color.HSVToRGB(Mathf.Repeat(Time.time * 0.6f, 1f), 0.9f, 1f), 1.1f, 0.45f, 0f, false);
                    if (Mods.Fire.On)
                        Fx.Add(true, at + Random.insideUnitSphere * 0.3f, Random.insideUnitSphere + Vector3.up,
                               Color.HSVToRGB(Random.Range(0f, 0.13f), 1f, 1f), 0.7f, 0.4f, -3f, false);
                    if (Mods.Sparkle.On)
                        Fx.Add(true, at + Random.insideUnitSphere * 0.8f, Random.insideUnitSphere * 2f,
                               Color.HSVToRGB(Random.value, 0.35f, 1f), 0.8f, 0.25f, 2f, true);
                }
                if (Mods.Shards.On && Ride.Speed >= 3f && Random.value < 0.35f)
                    Fx.Add(true, at + Random.insideUnitSphere * 0.5f, Random.insideUnitSphere * 3f,
                           new Color(0.6f, 0.85f, 1f), 1f, 0.35f, 7f, true);
                if (Mods.Orbs.On)
                {
                    float a = Time.time * 4f;
                    Vector3 around = new Vector3(Mathf.Cos(a), Mathf.Sin(a * 0.5f) * 0.4f, Mathf.Sin(a)) * 1.3f;
                    Fx.Add(true, b.position + around, Vector3.zero, new Color(0.2f, 0.7f, 1f), 0.35f, 0.55f, 0f, false);
                    Fx.Add(true, b.position - around, Vector3.zero, new Color(1f, 0.2f, 0.35f), 0.35f, 0.55f, 0f, false);
                }
                if (Mods.Landing.On && landed) Shockwave(b.position, Random.Range(0.5f, 0.75f));
            }

            if (cam == null) return;
            Vector3 eye = cam.transform.position, fwd = cam.transform.forward;
            if (Mods.Fireworks.On)
            {
                fireworkTimer -= Time.unscaledDeltaTime;
                if (fireworkTimer <= 0f)
                {
                    fireworkTimer = Random.Range(0.35f, 0.9f);
                    Vector3 sky = eye + fwd * 28f + Random.insideUnitSphere * 12f + Vector3.up * 9f;
                    Fx.Burst(true, sky, 11f, 55, 0.8f, Random.value);
                }
            }
            if (Mods.Snow.On)
            {
                snowTimer += Time.unscaledDeltaTime;
                while (snowTimer > 0.012f)
                {
                    snowTimer -= 0.012f;
                    Vector3 p = eye + fwd * 8f + Random.insideUnitSphere * 10f + Vector3.up * 4f;
                    Fx.Add(true, p, new Vector3(Random.Range(-0.5f, 0.5f), -2f, Random.Range(-0.5f, 0.5f)),
                           new Color(0.92f, 0.96f, 1f, 0.9f), 3f, 0.08f, 0f, false);
                }
            }
        }

        public static void LateUpdate()
        {
            Camera cam = Camera.main;
            if (cam != null && Mods.Fov.On)
            {
                if (!fovApplied) { fovOriginal = cam.fieldOfView; fovApplied = true; }
                cam.fieldOfView = Mods.Fov.Value;
            }
            else if (cam != null && fovApplied) { cam.fieldOfView = fovOriginal; fovApplied = false; }

            if (Mods.Fog.On)
            {
                if (!fogApplied)
                {
                    fogWas = RenderSettings.fog; fogDensityWas = RenderSettings.fogDensity;
                    fogColorWas = RenderSettings.fogColor; fogModeWas = RenderSettings.fogMode;
                    fogApplied = true;
                }
                RenderSettings.fog = true;
                RenderSettings.fogMode = FogMode.Exponential;
                RenderSettings.fogDensity = Mods.Fog.Value;
                RenderSettings.fogColor = Color.Lerp(Menu.Accent, new Color(0.6f, 0.65f, 0.75f), 0.6f);
            }
            else if (fogApplied)
            {
                RenderSettings.fog = fogWas; RenderSettings.fogDensity = fogDensityWas;
                RenderSettings.fogColor = fogColorWas; RenderSettings.fogMode = fogModeWas;
                fogApplied = false;
            }
        }

        public static void Overlay()
        {
            float w = Screen.width, h = Screen.height, t = Time.unscaledTime;
            Camera cam = Camera.main;
            if (Mods.Night.On) Draw.Box(new Rect(0, 0, w, h), new Color(0.01f, 0.03f, 0.16f, Mods.Night.Value));
            if (Mods.Stars.On)
                for (int i = 0; i < 70; i++)
                {
                    float twinkle = 0.3f + 0.7f * Mathf.Abs(Mathf.Sin(t * 1.3f + i));
                    Draw.Sprite(Draw.Star, Mathf.Repeat(i * 211.7f, w), Mathf.Repeat(i * 89.3f, h * 0.4f), 6f + i % 5 * 3f,
                                new Color(0.75f, 0.88f, 1f, twinkle));
                }
            if (Mods.Disco.On) Draw.Box(new Rect(0, 0, w, h), Draw.Fade(Color.HSVToRGB(Mathf.Repeat(t * 0.4f, 1f), 1f, 1f), 0.12f));
            if (Mods.Lines.On && Ride.Speed > 30f)
            {
                float a = Mathf.Clamp01((Ride.Speed - 30f) / 60f);
                for (int i = 0; i < 40; i++)
                {
                    float y = Mathf.Repeat(i * 97.3f, h);
                    float len = 80f + Mathf.Repeat(i * 53f, 220f);
                    float x = Mathf.Repeat(t * (900f + i * 23f), w * 0.3f);
                    float dist = Mathf.Abs(y / h - 0.5f) + 0.3f;
                    Draw.Box(new Rect(w * 0.25f - x - len, y, len, 2f), new Color(1f, 1f, 1f, a * dist * 0.5f));
                    Draw.Box(new Rect(w * 0.75f + x, y, len, 2f), new Color(1f, 1f, 1f, a * dist * 0.5f));
                }
            }

            Rigidbody b = Ride.Body;
            if (cam != null && b != null)
            {
                Vector3 s = cam.WorldToScreenPoint(b.position);
                if (s.z > 0.5f)
                {
                    Vector2 me = new Vector2(s.x, h - s.y);
                    if (Mods.Lightning.On)
                        for (int i = 0; i < 4; i++)
                        {
                            float a = i * 1.571f + Mathf.Floor(t * 12f) * 2.4f;
                            Vector2 end = new Vector2(me.x + Mathf.Cos(a) * h * 0.13f, me.y + Mathf.Sin(a) * h * 0.13f);
                            Draw.Bolt(me, end, 16f, new Color(0.45f, 0.75f, 1f, 0.9f));
                        }
                    if (Ride.Grappling)
                    {
                        Vector3 p = cam.WorldToScreenPoint(Ride.Anchor);
                        if (p.z > 0.5f) Draw.Beam(me, new Vector2(p.x, h - p.y), new Color(0.3f, 0.75f, 1f));
                    }
                }
            }

            if (Mods.Speedo.On && b != null)
            {
                float x = w - 140f, y = h - 140f;
                Draw.Sprite(Draw.Disc, x, y, 170f, new Color(0.02f, 0.05f, 0.12f, 0.8f));
                Draw.Arc(x, y, 80f, 135f, 270f * Mathf.Clamp01(Ride.Speed / 150f), 7f, Menu.Accent);
                Draw.Sprite(Draw.Ring, x, y, 172f, Draw.Fade(Menu.Accent, 0.8f));
                Draw.Text(new Rect(x - 80f, y - 40f, 160f, 60f), Mathf.RoundToInt(Ride.Speed).ToString(), 44, Color.white, TextAnchor.MiddleCenter);
                Draw.Text(new Rect(x - 80f, y + 18f, 160f, 20f), "KM/H", 13, Menu.Accent, TextAnchor.MiddleCenter);
            }
            if (Mods.Stats.On)
            {
                Draw.Pill(new Rect(w - 250f, 20f, 230f, 34f), "TOP SPEED  " + Mathf.RoundToInt(Ride.TopSpeed), 14, Menu.Accent, 0.4f);
                Draw.Pill(new Rect(w - 250f, 60f, 230f, 34f), "AIR  " + Ride.AirTime.ToString("0.0") + "s   BEST " + Ride.BestAir.ToString("0.0") + "s", 14, Menu.Accent, 0.4f);
            }
        }
    }
}
