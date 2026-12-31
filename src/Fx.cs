using System.Collections.Generic;
using UnityEngine;

namespace DescenderCool
{
    public class Particle
    {
        public bool world, star, ring;
        public Vector3 pos, vel;
        public float life, max, size, gravity;
        public Color color;
    }

    // One small particle engine for both the menu (screen space) and the 3D world.
    public static class Fx
    {
        private const int Cap = 900;
        private static readonly List<Particle> list = new List<Particle>();

        public static void Add(bool world, Vector3 pos, Vector3 vel, Color color, float life, float size, float gravity, bool star)
        {
            if (list.Count >= Cap) return;
            Particle p = new Particle();
            p.world = world; p.pos = pos; p.vel = vel; p.color = color;
            p.life = life; p.max = life; p.size = size; p.gravity = gravity; p.star = star;
            list.Add(p);
        }

        // An expanding shockwave ring. size is the final diameter.
        public static void Ring(bool world, Vector3 at, Color color, float life, float size)
        {
            int before = list.Count;
            Add(world, at, Vector3.zero, color, life, size, 0f, false);
            if (list.Count > before) list[list.Count - 1].ring = true;
        }

        public static void Burst(bool world, Vector3 at, float speed, int count, float size, float hue)
        {
            for (int i = 0; i < count; i++)
            {
                Vector3 dir = Random.onUnitSphere * Random.Range(speed * 0.3f, speed);
                if (!world) dir.z = 0f;
                Color c = Color.HSVToRGB(Mathf.Repeat(hue + Random.Range(-0.08f, 0.08f), 1f), 0.85f, 1f);
                Add(world, at, dir, c, Random.Range(0.5f, 1.3f), size, world ? 4f : 220f, i % 3 == 0);
            }
        }

        public static void Update(float dt)
        {
            for (int i = list.Count - 1; i >= 0; i--)
            {
                Particle p = list[i];
                p.life -= dt;
                if (p.life <= 0f) { list.RemoveAt(i); continue; }
                // screen space has y pointing down
                p.vel.y += (p.world ? -p.gravity : p.gravity) * dt;
                p.pos += p.vel * dt;
            }
        }

        public static void DrawWorld()
        {
            Camera cam = Camera.main;
            if (cam == null) return;
            foreach (Particle p in list)
            {
                if (!p.world) continue;
                Vector3 s = cam.WorldToScreenPoint(p.pos);
                if (s.z < 0.5f) continue;
                float t = p.life / p.max;
                float px = p.ring
                    ? Mathf.Min(p.size * Screen.height / s.z * (1f - t * t), Screen.height * 1.2f)
                    : Mathf.Clamp(p.size * Screen.height * 0.6f / s.z, 2f, 80f) * (0.4f + 0.6f * t);
                Draw.Sprite(p.ring ? Draw.Ring : p.star ? Draw.Star : Draw.Glow, s.x, Screen.height - s.y, px, Draw.Fade(p.color, t));
            }
        }

        public static void DrawScreen(float alpha)
        {
            foreach (Particle p in list)
            {
                if (p.world) continue;
                float t = p.life / p.max;
                float px = p.ring ? p.size * (1f - t * t) : p.size * (0.4f + 0.6f * t);
                Draw.Sprite(p.ring ? Draw.Ring : p.star ? Draw.Star : Draw.Glow, p.pos.x, p.pos.y, px, Draw.Fade(p.color, t * alpha));
            }
        }
    }
}
