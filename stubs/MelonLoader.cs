using System;
namespace MelonLoader {
 [AttributeUsage(AttributeTargets.Assembly)] public class MelonInfoAttribute : Attribute { public MelonInfoAttribute(Type type, string name, string version, string author, string downloadLink = null) { } }
 [AttributeUsage(AttributeTargets.Assembly, AllowMultiple = true)] public class MelonGameAttribute : Attribute { public MelonGameAttribute(string developer = null, string name = null) { } }
 public abstract class MelonBase { public virtual void OnUpdate() { } public virtual void OnLateUpdate() { } public virtual void OnGUI() { } public virtual void OnInitializeMelon() { } }
 public abstract class MelonMod : MelonBase { public virtual void OnFixedUpdate() { } }
 public static class MelonLogger { public static void Msg(string s) { } }
}
