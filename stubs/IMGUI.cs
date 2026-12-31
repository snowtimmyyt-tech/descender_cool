namespace UnityEngine {
 public enum EventType { MouseDown=0, MouseUp=1, MouseMove=2, MouseDrag=3, KeyDown=4, Repaint=7, Layout=8 }
 public sealed class Event { public static Event current { get { return null; } } public EventType type { get { return 0; } } public Vector2 mousePosition { get; set; } public void Use() { } }
 public sealed class GUIStyleState { public Color textColor { get; set; } }
 public sealed class GUIStyle {
  public GUIStyle() { } public GUIStyle(GUIStyle other) { }
  public static GUIStyle none { get { return null; } }
  public int fontSize { get; set; } public FontStyle fontStyle { get; set; } public TextAnchor alignment { get; set; }
  public bool wordWrap { get; set; } public GUIStyleState normal { get; set; }
 }
 public sealed class GUISkin { public GUIStyle label { get; set; } }
 public class GUI {
  public static Color color { get; set; } public static Matrix4x4 matrix { get; set; } public static GUISkin skin { get; set; }
  public static void DrawTexture(Rect r, Texture t) { } public static void Label(Rect r, string s, GUIStyle st) { }
  public static bool Button(Rect r, string s, GUIStyle st) { return false; }
 }
}
