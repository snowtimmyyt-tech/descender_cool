using System;
using System.Reflection;
using UnityEngine;
using Random = UnityEngine.Random;

namespace DescenderCool
{
    // Physics mods. All are locked while other players share your room.
    public static class Ride
    {
        public static bool Boost, SuperJump, AirBrake, Hover, TimeWarp, CustomGravity;
        public static float BoostPower = 30f, JumpPower = 9f, TimeScale = 0.5f, GravityScale = 0.4f;
        public static bool Online;
        public static float Speed;

        private static GameObject player;
        private static Rigidbody body;
        private static Rigidbody[] bodies;
        private static float nextFind, nextNet;
        private static bool falling;
        private static bool gravityApplied, timeApplied, hasSpot;
        private static Vector3 gravityOriginal, spot;

        private static Type photon;
        private static bool photonSearched;

        public static Rigidbody Body { get { return body; } }

        private static void FindPlayer()
        {
            if (player != null && body != null) return;
            if (Time.unscaledTime < nextFind) return;
            nextFind = Time.unscaledTime + 1f;
            player = GameObject.Find("Player_Human");
            body = null;
            if (player == null) return;
            bodies = player.GetComponentsInChildren<Rigidbody>();
            foreach (Rigidbody r in bodies)
                if (body == null || r.mass > body.mass) body = r;
        }

        private static object Static(string name)
        {
            PropertyInfo p = photon.GetProperty(name, BindingFlags.Public | BindingFlags.Static);
            return p == null ? null : p.GetValue(null, null);
        }

        private static void CheckOnline()
        {
            if (Time.unscaledTime < nextNet) return;
            nextNet = Time.unscaledTime + 1f;
            if (!photonSearched)
            {
                foreach (Assembly a in AppDomain.CurrentDomain.GetAssemblies())
                {
                    photon = a.GetType("PhotonNetwork");
                    if (photon != null) break;
                }
                photonSearched = photon != null;
            }
            if (photon == null) { Online = false; return; }
            object inRoom = Static("inRoom"), offline = Static("offlineMode");
            Array others = Static("otherPlayers") as Array;
            Online = inRoom is bool && (bool)inRoom && !(offline is bool && (bool)offline)
                     && others != null && others.Length > 0;
        }

        public static void Update()
        {
            CheckOnline();
            FindPlayer();
            ApplyWorld();
            Speed = body == null ? 0f : body.velocity.magnitude * 3.6f;
            if (body == null || Online || Menu.Open) return;

            if (SuperJump && Input.GetKeyDown(KeyCode.J))
            {
                foreach (Rigidbody r in bodies)
                    if (r != null) r.velocity += Vector3.up * JumpPower;
                Fx.Burst(true, body.position, 7f, 45, 0.3f, 0.55f);
            }
            if (Input.GetKeyDown(KeyCode.F8))
            {
                spot = body.position; hasSpot = true;
                Menu.Toast("SPOT SAVED  -  F9 to return");
                Fx.Burst(true, spot, 4f, 30, 0.3f, 0.33f);
            }
            if (Input.GetKeyDown(KeyCode.F9)) Teleport();
        }

        private static void Teleport()
        {
            if (!hasSpot) { Menu.Toast("No spot yet  -  press F8 first"); return; }
            Vector3 delta = spot + Vector3.up * 0.5f - body.position;
            player.transform.position += delta;
            foreach (Rigidbody r in bodies)
            {
                if (r == null) continue;
                r.velocity = Vector3.zero;
                r.angularVelocity = Vector3.zero;
            }
            Fx.Burst(true, spot, 8f, 60, 0.35f, 0.8f);
        }

        public static void FixedUpdate()
        {
            if (body == null || Online) return;
            float dt = Time.fixedDeltaTime;
            bool boosting = Boost && !Menu.Open && Input.GetKey(KeyCode.B);
            bool braking = AirBrake && !Menu.Open && Input.GetKey(KeyCode.N);
            bool hovering = Hover && !Menu.Open && Input.GetKey(KeyCode.K);
            Vector3 push = Vector3.zero;
            if (boosting)
            {
                Vector3 v = body.velocity;
                Vector3 dir = v.magnitude > 2f ? v.normalized : body.transform.forward;
                push = dir * (BoostPower * dt);
                for (int i = 0; i < 3; i++)
                    Fx.Add(true, body.position - dir * 0.8f + Random3(0.2f), -dir * 4f + Random3(1.5f),
                           Color.HSVToRGB(UnityEngine.Random.Range(0.02f, 0.13f), 1f, 1f), 0.5f, 0.35f, -2f, false);
            }
            foreach (Rigidbody r in bodies)
            {
                if (r == null) continue;
                Vector3 v = r.velocity + push;
                if (braking) v = v * Mathf.Clamp01(1f - 3f * dt);
                if (hovering) v.y = Mathf.MoveTowards(v.y, 3f, 40f * dt);
                r.velocity = v;
            }
        }

        private static Vector3 Random3(float s) { return UnityEngine.Random.insideUnitSphere * s; }

        // Fireworks on a hard landing: falling fast, then suddenly not.
        public static bool Landed()
        {
            if (body == null) { falling = false; return false; }
            float y = body.velocity.y;
            if (y < -7f) falling = true;
            bool hit = falling && y > -1.5f;
            if (hit) falling = false;
            return hit;
        }

        private static void ApplyWorld()
        {
            if (CustomGravity && !Online)
            {
                if (!gravityApplied) { gravityOriginal = Physics.gravity; gravityApplied = true; }
                Physics.gravity = gravityOriginal * GravityScale;
            }
            else if (gravityApplied) { Physics.gravity = gravityOriginal; gravityApplied = false; }

            // leave timeScale 0 alone so the game's pause still works
            if (TimeWarp && !Online && !Menu.Open)
            {
                if (Time.timeScale > 0f) { Time.timeScale = TimeScale; timeApplied = true; }
            }
            else if (timeApplied)
            {
                if (Time.timeScale > 0f) Time.timeScale = 1f;
                timeApplied = false;
            }
        }
    }
}
