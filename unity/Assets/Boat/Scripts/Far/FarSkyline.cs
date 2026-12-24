using UnityEngine;

// An island's outline as the eye sees it over the sea's line (#1672): the far shape's own triangles, from a distance and a side, their tops in the screen's pixels in columns a quarter of a pixel wide counted from the island's middle, the world's curve taken off and what the sea hides left out; and how far one outline has moved from another, the fewest pixels either way, up or across, that take every edge of each onto the other. Plain sums for a worker.
public sealed class FarSkyline
{
    public const int Fine = 4;
    public const float Every = 0.25f, MostMoved = 64f, NearestSeen = 50f;

    public readonly float[] tops;
    public readonly int middle;
    public readonly float highest;

    FarSkyline(float[] tops, int middle)
    {
        this.tops = tops;
        this.middle = middle;
        foreach (float t in tops) highest = Mathf.Max(highest, t);
    }

    public static float PixelOf(float fieldOfView, float rows) => 2f * Mathf.Tan(fieldOfView * 0.5f * Mathf.Deg2Rad) / rows;

    public static float Over(IWorldShape world, float eye, float top, float away, float pixel)
    {
        float drop = world.Drop(away, top);
        float line = away > world.Horizon(eye) ? world.HorizonDip(eye) : (eye + drop) / away;
        return ((top - eye - drop) / away + line) / pixel;
    }

    public static FarSkyline Of(ForestFar.Shape shape, float half, float away, Vector2 toEye, IWorldShape world, float eye, float pixel)
    {
        int middle = Mathf.CeilToInt(half * 1.5f / Mathf.Max(away - half * 1.42f, away * 0.2f) / pixel * Fine) + Fine;
        var tops = new float[middle * 2 + 1];
        var side = new Vector2(toEye.y, -toEye.x);
        var across = new float[shape.verts.Length];
        var up = new float[shape.verts.Length];
        for (int k = 0; k < across.Length; k++)
        {
            var v = shape.verts[k];
            float d = away - (v.x * toEye.x + v.z * toEye.y);
            across[k] = (v.x * side.x + v.z * side.y) / Mathf.Max(d, NearestSeen) / pixel * Fine + middle;
            up[k] = d < NearestSeen ? 0f : Over(world, eye, v.y, d, pixel);
        }
        for (int t = 0; t < shape.tris.Length; t += 3)
        {
            Edge(shape.tris[t], shape.tris[t + 1]);
            Edge(shape.tris[t + 1], shape.tris[t + 2]);
            Edge(shape.tris[t + 2], shape.tris[t]);
        }
        return new FarSkyline(tops, middle);

        void Edge(int a, int b)
        {
            if (up[a] <= 0f && up[b] <= 0f) return;
            if (across[a] > across[b]) (a, b) = (b, a);
            float wide = across[b] - across[a];
            int from = Mathf.Max(0, Mathf.RoundToInt(across[a])), to = Mathf.Min(tops.Length - 1, Mathf.RoundToInt(across[b]));
            for (int c = from; c <= to; c++)
            {
                float y = wide < 1e-3f ? Mathf.Max(up[a], up[b]) : Mathf.Lerp(up[a], up[b], Mathf.Clamp01((c - across[a]) / wide));
                if (y > tops[c]) tops[c] = y;
            }
        }
    }

    float At(int column)
    {
        int c = column + middle;
        return c >= 0 && c < tops.Length ? tops[c] : 0f;
    }

    static bool Within(FarSkyline a, FarSkyline b, float by)
    {
        int slack = Mathf.CeilToInt(by * Fine), most = Mathf.Max(a.middle, b.middle);
        for (int c = -most; c <= most; c++)
        {
            float top = a.At(c), low = float.MaxValue, high = 0f;
            for (int k = c - slack; k <= c + slack; k++)
            {
                float t = b.At(k);
                low = Mathf.Min(low, t);
                high = Mathf.Max(high, t);
            }
            if (top > high + by || top < low - by) return false;
        }
        return true;
    }

    public static float Moved(FarSkyline a, FarSkyline b)
    {
        for (float by = 0f; by < MostMoved; by += Every)
            if (Within(a, b, by) && Within(b, a, by)) return by;
        return MostMoved;
    }
}
