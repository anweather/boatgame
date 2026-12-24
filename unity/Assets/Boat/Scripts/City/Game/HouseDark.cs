// A great city's house as the light is laid into it (-dark-places, DarkRoom): the box of its walled rooms with the walls given back, the doorways on its outside, each as wide as its leaf stands open, and its windows, from the recipe it was built by, in the world.
using System.Collections.Generic;
using UnityEngine;

public sealed class HouseDark
{
    public const float ToTheWall = KitRecipe.Body + 0.15f, Beside = 0.95f, Chinks = 0.15f, LeastHigh = 2.4f, MostHigh = 3.4f, Cell = 0.4f;

    public Vector4 at, size;
    public DarkOpening[] openings;

    public static HouseDark Of(CityIndoors.Kit k, Vector3 city, System.Func<KitRoom, bool> open)
    {
        var lo = Vector3.one * float.MaxValue;
        var hi = -lo;
        foreach (var q in k.recipe.rooms)
            if (q.walled) (lo, hi) = (Vector3.Min(lo, q.lo), Vector3.Max(hi, q.hi));
        if (lo.x > hi.x) return null;
        float top = 0f;
        foreach (var b in k.recipe.block) top = Mathf.Max(top, b.at.y + b.size.y * 0.5f);
        (lo.x, lo.z, hi.x, hi.z) = (lo.x - ToTheWall, lo.z - ToTheWall, hi.x + ToTheWall, hi.z + ToTheWall);
        float high = Mathf.Clamp(top - lo.y, LeastHigh, MostHigh);
        Vector3 World(float x, float z)
        {
            var w = k.Placed(x, z);
            return new Vector3(w.x + city.x, k.corner.y + city.y + lo.y, w.y + city.z);
        }
        var middle = World((lo.x + hi.x) * 0.5f, (lo.z + hi.z) * 0.5f);
        var across = k.Placed(1f, 0f) - k.Placed(0f, 0f);
        var openings = new List<DarkOpening>();
        foreach (var t in k.recipe.thresholds)
            if (Mathf.Abs(t.hi.z - ToTheWall - lo.z) < Beside)
                openings.Add(new DarkOpening { at = World((t.lo.x + t.hi.x) * 0.5f, lo.z), wide = (t.hi.x - t.lo.x + 2f * KitRecipe.Body) * (open(t) ? 1f : Chinks), high = Mathf.Min(t.hi.y - t.lo.y, high) });
        foreach (var w in k.recipe.windows)
        {
            float low = w.at.y - w.size.y * 0.5f - lo.y, off = Mathf.Max(Mathf.Max(lo.x - w.at.x, w.at.x - hi.x), Mathf.Max(lo.z - w.at.z, w.at.z - hi.z)), inside = Mathf.Min(Mathf.Min(w.at.x - lo.x, hi.x - w.at.x), Mathf.Min(w.at.z - lo.z, hi.z - w.at.z));
            if (off > Beside || inside > Beside || low < -0.1f || low > high - 0.2f) continue;
            openings.Add(new DarkOpening { at = World(Mathf.Clamp(w.at.x, lo.x, hi.x), Mathf.Clamp(w.at.z, lo.z, hi.z)), wide = Mathf.Max(w.size.x, w.size.z), low = Mathf.Max(low, 0f), high = Mathf.Min(low + w.size.y, high) });
        }
        return new HouseDark { at = new Vector4(middle.x, middle.y, middle.z, across.x), size = new Vector4((hi.x - lo.x) * 0.5f, high, (hi.z - lo.z) * 0.5f, across.y), openings = openings.ToArray() };
    }

    public DarkBox Laid() => DarkRoom.Box(at, size, openings, Cell);
}
