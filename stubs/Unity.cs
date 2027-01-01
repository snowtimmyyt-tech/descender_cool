// Compile-time stubs: signatures only. Not shipped, never loaded by the game.
using System;
namespace UnityEngine {
 public enum KeyCode { None=0, Delete=127, Home=278, F4=285, F5=286, R=114, LeftControl=306, Backspace=8, Space=32, A=97, D=100, F=102, M=109, S=115, W=119, Tab=9, Return=13, Escape=27, Alpha1=49, LeftShift=304, I=105, L=108, O=111, P=112, U=117, Y=121, B=98, E=101, G=103, H=104, J=106, K=107, N=110, Q=113, T=116, V=118, X=120, Z=122, UpArrow=273, DownArrow=274, RightArrow=275, LeftArrow=276, Insert=277, F7=288, F8=289, F9=290 }
 public enum LightType { Spot=0, Directional=1, Point=2 } public enum PrimitiveType { Sphere=0, Capsule=1, Cylinder=2, Cube=3 }
 public enum TextureFormat { RGBA32=4 } public enum TextureWrapMode { Repeat=0, Clamp=1 }
 public enum HideFlags { None=0, HideAndDontSave=61 } public enum CursorLockMode { None=0, Locked=1, Confined=2 }
 public enum FogMode { Linear=1, Exponential=2, ExponentialSquared=3 }
 public class Object {
  public HideFlags hideFlags { get; set; } public string name { get; set; }
  public static void Destroy(Object o) { } public static T[] FindObjectsOfType<T>() where T : Object { return null; }
  public static bool operator ==(Object a, Object b) { return false; }
  public static bool operator !=(Object a, Object b) { return false; }
  public override bool Equals(object o) { return false; } public override int GetHashCode() { return 0; }
 }
 public struct Vector2 { public float x, y; public Vector2(float x, float y) { this.x=x; this.y=y; } }
 public struct Vector3 {
  public float x, y, z;
  public Vector3(float x, float y, float z) { this.x=x; this.y=y; this.z=z; }
  public float magnitude { get { return 0; } } public Vector3 normalized { get { return this; } }
  public static Vector3 one { get { return new Vector3(); } } public static Vector3 Cross(Vector3 a, Vector3 b) { return a; } public static Vector3 MoveTowards(Vector3 a, Vector3 b, float d) { return a; }
  public static Vector3 zero { get { return new Vector3(); } } public static Vector3 up { get { return new Vector3(); } }
  public static Vector3 operator +(Vector3 a, Vector3 b) { return a; }
  public static Vector3 operator -(Vector3 a, Vector3 b) { return a; }
  public static Vector3 operator -(Vector3 a) { return a; }
  public static Vector3 operator *(Vector3 a, float d) { return a; }
  public static Vector3 operator *(float d, Vector3 a) { return a; }
 }
 public struct Matrix4x4 { public static Matrix4x4 Scale(Vector3 v) { return new Matrix4x4(); } public static Matrix4x4 TRS(Vector3 p, Quaternion q, Vector3 s) { return new Matrix4x4(); } public static Matrix4x4 identity { get { return new Matrix4x4(); } } }
 public struct Color {
  public float r, g, b, a;
  public Color(float r, float g, float b, float a) { this.r=r; this.g=g; this.b=b; this.a=a; }
  public Color(float r, float g, float b) { this.r=r; this.g=g; this.b=b; this.a=1; }
  public static Color white { get { return new Color(); } }
  public static Color operator *(Color c, float f) { return c; } public static Color Lerp(Color x, Color y, float t) { return x; }
  public static Color HSVToRGB(float h, float s, float v) { return new Color(); }
 }
 public struct Rect {
  public Rect(float x, float y, float w, float h) { }
  public float x { get { return 0; } set { } } public float y { get { return 0; } set { } }
  public float width { get { return 0; } set { } } public float height { get { return 0; } set { } }
  public bool Contains(Vector2 p) { return false; }
 }
 public struct Mathf {
  public static int CeilToInt(float f) { return 0; } public static float Sin(float f) { return 0; } public static float Cos(float f) { return 0; } public static float Sqrt(float f) { return 0; } public static float Floor(float f) { return 0; } public static float Atan2(float y, float x) { return 0; }
  public static float Max(float a, float b) { return 0; } public static int Max(int a, int b) { return 0; } public static int Min(int a, int b) { return 0; } public static float Exp(float f) { return 0; }
  public static float Pow(float f, float p) { return 0; } public static float Abs(float f) { return 0; }
  public static float Min(float a, float b) { return 0; } public static float Clamp(float v, float a, float b) { return 0; }
  public static int Clamp(int v, int a, int b) { return 0; } public static float Clamp01(float v) { return 0; }
  public static float Lerp(float a, float b, float t) { return 0; } public static float Repeat(float t, float l) { return 0; }
  public static float MoveTowards(float c, float t, float d) { return 0; } public static int RoundToInt(float f) { return 0; }
 }
 public sealed class Random {
  public static float Range(float a, float b) { return 0; } public static int Range(int a, int b) { return 0; } public static float value { get { return 0; } }
  public static Vector3 onUnitSphere { get { return new Vector3(); } } public static Vector3 insideUnitSphere { get { return new Vector3(); } }
 }
 public class Time {
  public static float time { get { return 0; } } public static float deltaTime { get { return 0; } }
  public static float unscaledTime { get { return 0; } } public static float unscaledDeltaTime { get { return 0; } }
  public static float fixedDeltaTime { get { return 0; } set { } } public static float timeScale { get { return 0; } set { } }
 }
 public class Input { public static bool GetKey(KeyCode k) { return false; } public static bool GetKeyDown(KeyCode k) { return false; } public static bool GetMouseButton(int b) { return false; } }
 public sealed class Cursor { public static bool visible { get; set; } public static CursorLockMode lockState { get; set; } }
 public sealed class Screen { public static int width { get { return 0; } } public static int height { get { return 0; } } }
 public sealed class PlayerPrefs { public static int GetInt(string k, int d) { return 0; } public static void SetInt(string k, int v) { } public static void Save() { } }
 public class Texture : Object { public TextureWrapMode wrapMode { get; set; } }
 public sealed class Texture2D : Texture { public Texture2D(int w, int h, TextureFormat f, bool mip) { } public void SetPixel(int x, int y, Color c) { } public void Apply() { } }
 public class Component : Object { public Transform transform { get { return null; } } }
 public struct Quaternion {
  public static Quaternion identity { get { return new Quaternion(); } }
  public static Quaternion Euler(float x, float y, float z) { return new Quaternion(); }
  public static Quaternion LookRotation(Vector3 f) { return new Quaternion(); }
  public static Quaternion operator *(Quaternion a, Quaternion b) { return a; }
 }
 public class Transform : Component { public Vector3 position { get; set; } public Vector3 forward { get; set; } public Vector3 right { get; set; } public Vector3 up { get; set; } public Vector3 localScale { get; set; } public Vector3 eulerAngles { get; set; } public Quaternion rotation { get; set; } }
 public sealed class Material : Object { public Color color { get; set; } public bool HasProperty(string n) { return false; } }
 public enum ShadowQuality { Disable=0, HardOnly=1, All=2 }
 public sealed class QualitySettings : Object { public static ShadowQuality shadows { get; set; } public static float shadowDistance { get; set; } public static int antiAliasing { get; set; } public static int vSyncCount { get; set; } public static bool softParticles { get; set; } public static int masterTextureLimit { get; set; } public static float lodBias { get; set; } }
 public class Renderer : Component { public bool enabled { get; set; } public Material material { get; set; } }
 public sealed class Light : Behaviour { public LightType type { get; set; } public float range { get; set; } public float spotAngle { get; set; } public float intensity { get; set; } public Color color { get; set; } }
 public sealed class GameObject : Object {
  public Transform transform { get { return null; } }
  public GameObject() { } public GameObject(string n) { }
  public static GameObject Find(string n) { return null; } public static GameObject CreatePrimitive(PrimitiveType t) { return null; }
  public T AddComponent<T>() where T : Component { return null; } public T GetComponent<T>() { return default(T); }
  public T[] GetComponentsInChildren<T>() { return null; }
 }
 public class Behaviour : Component { public bool enabled { get; set; } }
 public enum CameraClearFlags { Skybox=1, SolidColor=2 }
 public sealed class Camera : Behaviour { public CameraClearFlags clearFlags { get; set; } public Color backgroundColor { get; set; } public static Camera main { get { return null; } } public float fieldOfView { get; set; } public Vector3 WorldToScreenPoint(Vector3 p) { return p; } }
 public sealed class RenderSettings : Object {
  public static bool fog { get; set; } public static float fogDensity { get; set; }
  public static Color fogColor { get; set; } public static Color ambientLight { get; set; } public static FogMode fogMode { get; set; }
 }
}
