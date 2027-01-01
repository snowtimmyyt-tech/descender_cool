using System.Collections.Generic;
using UnityEngine;

namespace DescenderCool
{
    // Our own delegate types. The game's runtime does not have System.Action or System.Func
    // in mscorlib, and a mod that expects them there fails to load.
    public delegate void Step();
    public delegate Vector3 VectorChange(Vector3 v);

    // One entry per switch in the menu.
    public class Mod
    {
        public string Name, Key, SliderName;
        public int Tab;
        public bool On, Physics, Active, Fav;
        public int Bind;   // KeyCode chosen by the player, 0 = none
        public Step Start, Stop, Tick, Physic, Late, Hud;
        public float Value, Min, Max;

        public Mod(int tab, string name, string key, bool physics)
        {
            Tab = tab; Name = name; Key = key; Physics = physics;
        }

        public Mod Slider(string label, float value, float min, float max)
        {
            SliderName = label; Value = value; Min = min; Max = max;
            return this;
        }
    }

    public static class Mods
    {
        public static readonly string[] Tabs = { "RIDE", "TRICKS", "TRAILS", "AURAS", "WEATHER", "WORLD", "CAMERA", "SCREEN", "RIDER", "HUD", "MODES", "FAVES" };

        public static readonly Mod
            Boost = new Mod(0, "ROCKET BOOST", "hold B", true).Slider("Boost power", 30f, 5f, 80f),
            Jump = new Mod(0, "SUPER JUMP", "J", true).Slider("Jump power", 9f, 3f, 30f),
            Dash = new Mod(0, "ICE DASH", "H", true).Slider("Dash power", 14f, 5f, 40f),
            Grapple = new Mod(0, "GRAPPLE", "hold G", true).Slider("Pull power", 35f, 10f, 80f),
            Hover = new Mod(0, "HOVER", "hold K", true),
            Brake = new Mod(0, "AIR BRAKE", "hold N", true),
            Spin = new Mod(0, "AIR SPIN", "Z / X", true).Slider("Spin power", 6f, 2f, 15f),
            Rewind = new Mod(0, "REWIND", "hold T", true),
            Limiter = new Mod(0, "SPEED LIMIT", "", true).Slider("Max km/h", 60f, 10f, 200f),

            Rainbow = new Mod(1, "RAINBOW", "", false),
            Fire = new Mod(1, "FIRE", "", false),
            Sparkle = new Mod(1, "SPARKLES", "", false),
            Shards = new Mod(1, "ICE SHARDS", "", false),
            Orbs = new Mod(1, "TWIN ORBS", "", false),
            Lightning = new Mod(1, "LIGHTNING", "", false),
            Landing = new Mod(1, "SHOCKWAVE", "", false),
            Fireworks = new Mod(1, "FIREWORKS", "", false),
            Snow = new Mod(1, "SNOWFALL", "", false),

            Gravity = new Mod(2, "LOW GRAVITY", "", true).Slider("Gravity x", 0.4f, 0.1f, 3f),
            TimeWarp = new Mod(2, "TIME WARP", "", true).Slider("Game speed x", 0.5f, 0.1f, 2f),
            Fov = new Mod(2, "WIDE FOV", "", false).Slider("Field of view", 95f, 50f, 130f),
            Fog = new Mod(2, "ICE FOG", "", false).Slider("Fog density", 0.02f, 0.002f, 0.08f),
            Night = new Mod(2, "MIDNIGHT", "", false).Slider("Darkness", 0.35f, 0.1f, 0.7f),
            Stars = new Mod(2, "STARFIELD", "", false),
            Disco = new Mod(2, "DISCO", "flashing", false),

            Speedo = new Mod(3, "SPEEDOMETER", "", false),
            Stats = new Mod(3, "RUN STATS", "", false),
            Lines = new Mod(3, "SPEED LINES", "", false);

        public static readonly List<Mod> All = new List<Mod>
        {
            Boost, Jump, Dash, Grapple, Hover, Brake, Spin, Rewind, Limiter,
            Rainbow, Fire, Sparkle, Shards, Orbs, Lightning, Landing, Fireworks, Snow,
            Gravity, TimeWarp, Fov, Fog, Night, Stars, Disco,
            Speedo, Stats, Lines
        };

        // The eight entries on the hold-V quick wheel.
        public static readonly Mod[] Wheel = { Boost, Grapple, Rewind, Gravity, Orbs, Rainbow, TimeWarp, Jump };

        static Mods() { Speedo.On = true; Landing.On = true; }

        public static void AllOff() { foreach (Mod m in All) m.On = false; }
    }
}
