namespace UnityEngine {
 public sealed class AudioListener : Behaviour { public static float volume { get; set; } }
 public sealed class AudioClip : Object { public float length { get { return 0; } } public static AudioClip Create(string name, int samples, int channels, int frequency, bool stream) { return null; } public bool SetData(float[] data, int offset) { return false; } }
 public sealed class AudioSource : Behaviour { public bool mute { get; set; } public AudioClip clip { get; set; } public void Play() { } }
}
