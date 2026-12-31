// Just enough of the names of Unity and of what draws for a great city's own sums (CitySums, CityFurniture) to be compiled into the weighing with no Unity: nothing here does anything. The buildings' tiles, the ground's cuts and the cobbles' pictures, which the city hands to the card and lets go as it is laid, are left out, so what is weighed is what the city keeps once it stands.
using System;
using System.Collections.Generic;
using UnityEngine;

namespace UnityEngine
{
    public class Component
    {
        public GameObject gameObject;

        public T[] GetComponentsInChildren<T>() => Array.Empty<T>();
    }

    public class Transform : Component { }

    public class Renderer : Component { }

    public class LODGroup : Component { }

    public class GameObject
    {
        public T AddComponent<T>() where T : new() => new();
    }
}

public static class GameClock
{
    static readonly System.Diagnostics.Stopwatch clock = System.Diagnostics.Stopwatch.StartNew();

    public static double WorkerSeconds => clock.Elapsed.TotalSeconds;
}

public static class KitDrawn
{
    public static Transform Draw(Transform all, string name, KitMesh mesh, bool solid) => new();
}

public static class KitLevels
{
    public static void Set(LODGroup on, Renderer[][] levels, float[] to) { }
}

public static class SmallStandIns
{
    public static void Fade(GameObject on, Renderer[] drawn, float size, float line) { }
}

public static class CityHouses
{
    public sealed class Tiled { }

    public static Tiled TilesOf(CityBlocks blocks, bool grained = false) => new();
}

public static class CityGround
{
    public sealed class Cut { }

    public static Color32[] CobblesWorked(string theme, CityPaving.Surface surface) => null;

    public static IEnumerable<Cut> CutUp(CityPaving.Skin skin) => Array.Empty<Cut>();

    public static void QuaysUnderfoot(CityPlan plan, CityUnderfoot underfoot, Func<Vector2, float> ground) { }
}
