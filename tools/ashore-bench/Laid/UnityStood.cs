// The few of Unity's own things the city's furniture names when it draws, so that its plain half (what stands where) is built here as it stands; none of them is ever called.
using System;
using UnityEngine;

namespace UnityEngine
{
    public class Object { }
    public sealed class GameObject : Object
    {
        public T AddComponent<T>() where T : new() => new();
    }
    public class Renderer : Object { }
    public class Transform : Object
    {
        public GameObject gameObject => null;
        public T[] GetComponentsInChildren<T>() => Array.Empty<T>();
    }
    public sealed class LODGroup : Object { }
}

public static class KitDrawn
{
    public static Transform Draw(Transform parent, string name, KitMesh mesh, bool solid) => throw new NotSupportedException();
}

public static class SmallStandIns
{
    public static void Fade(GameObject on, Renderer[] renderers, float size, float line) => throw new NotSupportedException();
}

public static class KitLevels
{
    public static void Set(LODGroup group, Renderer[][] levels, float[] lines) => throw new NotSupportedException();
}
