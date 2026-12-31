namespace UnityEngine {
 public class Physics { public static Vector3 gravity { get; set; } }
 public class Rigidbody : Component { public Vector3 velocity { get; set; } public Vector3 angularVelocity { get; set; } public Vector3 position { get; set; } public float mass { get; set; } }
}
