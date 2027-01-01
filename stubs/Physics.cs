namespace UnityEngine {
 public struct RaycastHit { public Vector3 point { get; set; } }
 public class Physics { public static Vector3 gravity { get; set; } public static Collider[] OverlapSphere(Vector3 p, float r) { return null; } public static bool Raycast(Vector3 origin, Vector3 direction, out RaycastHit hitInfo, float maxDistance) { hitInfo = new RaycastHit(); return false; } }
 public enum PhysicMaterialCombine { Average=0, Multiply=1, Minimum=2, Maximum=3 }
 public class PhysicMaterial : Object { public PhysicMaterial(string name) { } public float dynamicFriction { get; set; } public float staticFriction { get; set; } public PhysicMaterialCombine frictionCombine { get; set; } }
 public class Collider : Component { public PhysicMaterial sharedMaterial { get; set; } public Rigidbody attachedRigidbody { get { return null; } } }
 public class Rigidbody : Component { public Vector3 centerOfMass { get; set; } public void ResetCenterOfMass() { } public void AddExplosionForce(float force, Vector3 position, float radius, float upwards) { } public Vector3 velocity { get; set; } public Vector3 angularVelocity { get; set; } public Vector3 position { get; set; } public float mass { get; set; } }
}
