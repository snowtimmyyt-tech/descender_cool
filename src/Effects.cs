using UnityEngine;

namespace DescenderCool
{
    public static class Effects
    {
        public static bool RainbowTrail, FireTrail, Sparkles, LandingBurst = true, Fireworks, Snow;
        public static bool SpeedLines, Disco, Speedo = true, CustomFov, Fog;
        public static float Fov = 90f, FogAmount = 0.02f;

        private static float trailTimer, fireworkTimer, snowTimer, fovOriginal;
        private static bool fovApplied, fogApplied, fogWas;
        private static float fogDensityWas;
        private static Color fogColorWas;
        private static FogMode fogModeWas;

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
                    if (RainbowTrail)
                        Fx.Add(true, at + Random.insideUnitSphere * 0.15f, Vector3.zero,
                               Color.HSVToRGB(Mathf.Repeat(Time.time * 0.6f, 1f), 0.9f, 1f), 1.1f, 0.45f, 0f, false);
                    if (FireTrail)
                        Fx.Add(true, at + Random.insideUnitSphere * 0.3f, Random.insideUnitSphere + Vector3.up,
                               Color.HSVToRGB(Random.Range(0f, 0.13f), 1f, 1f), 0.7f, 0.4f, -3f, false);
                    if (Sparkles)
                        Fx.Add(true, at + Random.insideUnitSphere * 0.8f, Random.insideUnitSphere * 2f,
                               Color.HSVToRGB(Random.value, 0.35f, 1f), 0.8f, 0.25f, 2f, true);
                }
                if (LandingBurst && landed) Fx.Burst(true, at, 9f, 70, 0.35f, Random.value);
            }

            if (cam == null) return;
            Vector3 eye = cam.transform.position, fwd = cam.transform.forward;
            if (Fireworks)
            {
                fireworkTimer -= Time.unscaledDeltaTime;
                if (fireworkTimer <= 0f)
                {
                    fireworkTimer = Random.Range(0.35f, 0.9f);
                    Vector3 sky = eye + fwd * 28f + Random.insideUnitSphere * 12f + Vector3.up * 9f;
                    Fx.Burst(true, sky, 11f, 55, 0.8f, Random.value);
                }
            }
            if (Snow)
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
            if (cam != null && CustomFov)
            {
                if (!fovApplied) { fovOriginal = cam.fieldOfView; fovApplied = true; }
                cam.fieldOfView = Fov;
            }
            else if (cam != null && fovApplied) { cam.fieldOfView = fovOriginal; fovApplied = false; }

            if (Fog)
            {
                if (!fogApplied)
                {
                    fogWas = RenderSettings.fog; fogDensityWas = RenderSettings.fogDensity;
                    fogColorWas = RenderSettings.fogColor; fogModeWas = RenderSettings.fogMode;
                    fogApplied = true;
                }
                RenderSettings.fog = true;
                RenderSettings.fogMode = FogMode.Exponential;
                RenderSettings.fogDensity = FogAmount;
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
            if (Disco) Draw.Box(new Rect(0, 0, w, h), Draw.Fade(Color.HSVToRGB(Mathf.Repeat(t * 0.4f, 1f), 1f, 1f), 0.12f));
            if (SpeedLines && Ride.Speed > 30f)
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
            if (Speedo && Ride.Body != null)
            {
                float x = w - 250f, y = h - 140f;
                Draw.Box(new Rect(x, y, 220f, 90f), new Color(0.03f, 0.03f, 0.07f, 0.7f));
                Draw.Text(new Rect(x, y + 4f, 220f, 55f), Mathf.RoundToInt(Ride.Speed).ToString(), 46, Color.white, TextAnchor.MiddleCenter);
                Draw.Text(new Rect(x, y + 52f, 220f, 18f), "KM/H", 13, Menu.Accent, TextAnchor.MiddleCenter);
                Draw.Box(new Rect(x + 10f, y + 76f, 200f * Mathf.Clamp01(Ride.Speed / 150f), 6f),
                         Color.HSVToRGB(Mathf.Clamp(0.33f - Ride.Speed / 450f, 0f, 0.33f), 1f, 1f));
            }
        }
    }
}
