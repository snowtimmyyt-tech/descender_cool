using System;
using System.Reflection;
using UnityEngine;
using Random = UnityEngine.Random;

namespace DescenderCool
{
    // Physics mods. All are locked while other players share your room.
    public static class Ride
    {
        public static bool Online, Grappling;
        public static Vector3 Anchor;
        public static float Speed, TopSpeed, AirTime, BestAir;

        private static readonly Vector3[] history = new Vector3[400];
        private static int head, stored;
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
        public static Rigidbody[] Bodies { get { return body == null ? null : bodies; } }
        public static GameObject Player { get { return player; } }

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
            if (body == null) { Grappling = false; return; }
            TopSpeed = Mathf.Max(TopSpeed, Speed);
            if (Mathf.Abs(body.velocity.y) > 2.5f) AirTime += Time.deltaTime;
            else { BestAir = Mathf.Max(BestAir, AirTime); AirTime = 0f; }
            if (Online || Menu.Open) { Grappling = false; return; }

            if (Mods.Jump.On && Input.GetKeyDown(KeyCode.J))
            {
                Kick(Vector3.up * Mods.Jump.Value);
                Effects.Shockwave(body.position, 0.55f);
            }
            if (Mods.Dash.On && Input.GetKeyDown(KeyCode.H))
            {
                Kick(Heading() * Mods.Dash.Value);
                Effects.Shockwave(body.position, 0.5f);
            }
            UpdateGrapple();
            if (Input.GetKeyDown(KeyCode.F8))
            {
                spot = body.position; hasSpot = true;
                Menu.Toast("SPOT SAVED  -  F9 to return");
                Effects.Shockwave(spot, 0.33f);
            }
            if (Input.GetKeyDown(KeyCode.F9))
            {
                if (!hasSpot) Menu.Toast("No spot yet  -  press F8 first");
                else { MoveTo(spot + Vector3.up * 0.5f); Stop(); Effects.Shockwave(spot, 0.8f); }
            }
        }

        private static void UpdateGrapple()
        {
            if (!Mods.Grapple.On || !Input.GetKey(KeyCode.G)) { Grappling = false; return; }
            if (!Input.GetKeyDown(KeyCode.G)) return;
            Camera cam = Camera.main;
            RaycastHit hit;
            // start past the rider so the ray does not catch them
            if (cam != null && Physics.Raycast(cam.transform.position + cam.transform.forward * 8f, cam.transform.forward, out hit, 150f))
            {
                Anchor = hit.point;
                Grappling = true;
                Effects.Shockwave(Anchor, 0.55f);
            }
        }

        private static Vector3 Heading()
        {
            Vector3 v = body.velocity;
            return v.magnitude > 2f ? v.normalized : body.transform.forward;
        }

        private static void Kick(Vector3 push)
        {
            foreach (Rigidbody r in bodies)
                if (r != null) r.velocity += push;
        }

        public static void Stop()
        {
            foreach (Rigidbody r in bodies)
            {
                if (r == null) continue;
                r.velocity = Vector3.zero;
                r.angularVelocity = Vector3.zero;
            }
        }

        public static void MoveTo(Vector3 target)
        {
            player.transform.position += target - body.position;
        }

        public static void FixedUpdate()
        {
            if (body == null || Online) { stored = 0; return; }
            float dt = Time.fixedDeltaTime;
            bool keys = !Menu.Open;

            if (Mods.Rewind.On && keys && Input.GetKey(KeyCode.T))
            {
                if (stored > 0)
                {
                    head = (head + history.Length - 1) % history.Length;
                    stored--;
                    MoveTo(history[head]);
                    Stop();
                    Fx.Add(true, body.position, Vector3.zero, new Color(0.5f, 0.8f, 1f), 0.6f, 0.4f, 0f, true);
                }
                return;
            }
            if (Mods.Rewind.On)
            {
                history[head] = body.position;
                head = (head + 1) % history.Length;
                stored = Mathf.Min(stored + 1, history.Length);
            }
            else stored = 0;

            Vector3 push = Vector3.zero;
            if (Mods.Boost.On && keys && Input.GetKey(KeyCode.B))
            {
                Vector3 dir = Heading();
                push = dir * (Mods.Boost.Value * dt);
                for (int i = 0; i < 3; i++)
                    Fx.Add(true, body.position - dir * 0.8f + Random3(0.2f), -dir * 4f + Random3(1.5f),
                           Color.HSVToRGB(Random.Range(0.5f, 0.62f), 0.8f, 1f), 0.5f, 0.35f, -2f, false);
            }
            if (Grappling) push += (Anchor - body.position).normalized * (Mods.Grapple.Value * dt);

            bool braking = Mods.Brake.On && keys && Input.GetKey(KeyCode.N);
            bool hovering = Mods.Hover.On && keys && Input.GetKey(KeyCode.K);
            float limit = Mods.Limiter.Value / 3.6f;
            foreach (Rigidbody r in bodies)
            {
                if (r == null) continue;
                Vector3 v = r.velocity + push;
                if (braking) v = v * Mathf.Clamp01(1f - 3f * dt);
                if (hovering) v.y = Mathf.MoveTowards(v.y, 3f, 40f * dt);
                if (Mods.Limiter.On && v.magnitude > limit) v = v.normalized * limit;
                r.velocity = v;
            }
            if (Mods.Spin.On && keys)
            {
                float turn = (Input.GetKey(KeyCode.X) ? 1f : 0f) - (Input.GetKey(KeyCode.Z) ? 1f : 0f);
                if (turn != 0f) body.angularVelocity = Vector3.up * (turn * Mods.Spin.Value);
            }
        }

        private static Vector3 Random3(float s) { return Random.insideUnitSphere * s; }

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
            if (Mods.Gravity.On && !Online)
            {
                if (!gravityApplied) { gravityOriginal = Physics.gravity; gravityApplied = true; }
                Physics.gravity = gravityOriginal * Mods.Gravity.Value;
            }
            else if (gravityApplied) { Physics.gravity = gravityOriginal; gravityApplied = false; }

            // leave timeScale 0 alone so the game's pause still works
            if (Mods.TimeWarp.On && !Online && !Menu.Open)
            {
                if (Time.timeScale > 0f) { Time.timeScale = Mods.TimeWarp.Value; timeApplied = true; }
            }
            else if (timeApplied)
            {
                if (Time.timeScale > 0f) Time.timeScale = 1f;
                timeApplied = false;
            }
        }
    }
}
