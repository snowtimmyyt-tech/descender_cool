namespace UnityEngine {
 public struct RaycastHit { public Vector3 point { get; set; } }
 public class Physics { public static Vector3 gravity { get; set; } public static bool Raycast(Vector3 origin, Vector3 direction, out RaycastHit hitInfo, float maxDistance) { hitInfo = new RaycastHit(); return false; } }
 public class Rigidbody : Component { public Vector3 velocity { get; set; } public Vector3 angularVelocity { get; set; } public Vector3 position { get; set; } public float mass { get; set; } }
}
