using System.Collections.Generic;
using UnityEngine;

// The rock itself where the castle town's island ends in a cliff (#1824): the face from the sea to the brow in broken ledges and buttresses, laid before the ground's own smooth slope, and the walls of the ditch where it is cut through to the drop.
public sealed class CastleCliff
{
    readonly CastlePlan plan;
    readonly CastleMason m;

    public CastleCliff(CastlePlan plan, CastleMason mason)
    {
        this.plan = plan;
        m = mason;
    }

    public void Lay()
    {
        m.Set(CastleMason.Flat);
        Sheet(3.4f, 3.6f, CastleSeen.Wide);
        Sheet(9.6f, 10.2f, CastleSeen.Sky);
    }

    float Brow(float north)
    {
        float x = -470f;
        while (x < -380f && plan.land.Inland(new Vector2(x, north)) < plan.recipe.land.cliff - 1f) x += 1f;
        return x;
    }

    float Face(float north, float y, float brow)
    {
        float x = brow - 34f;
        while (x < brow + 0.6f && Mathf.Max(plan.land.High(new Vector2(x, north)), Mathf.Max(plan.land.High(new Vector2(x, north - 4f)), plan.land.High(new Vector2(x, north + 4f)))) < y) x += 0.7f;
        return Mathf.Min(x, brow + 0.6f);
    }

    void Sheet(float along, float up, CastleSeen when)
    {
        const float from = -400f, to = 400f;
        int many = Mathf.CeilToInt((to - from) / along);
        List<Vector3> last = null;
        for (int k = 0; k <= many; k++)
        {
            float north = Mathf.Lerp(from, to, k / (float)many), brow = Brow(north), top = plan.ground.High(new Vector2(brow + 1.5f, north));
            int rows = Mathf.Max(3, Mathf.RoundToInt(72f / up));
            var now = new List<Vector3>();
            for (int j = 0; j <= rows; j++)
            {
                float t = j / (float)rows, y = Mathf.Lerp(-5f, top + 0.05f, t);
                float hold = Mathf.Clamp01((1f - t) * 6f);
                now.Add(new Vector3(Face(north, y, brow) - 1.6f * Mathf.Clamp01((1f - t) * 20f) - Proud(north, y) * hold, y, north + (CastleNoise.Rolling(new Vector2(y * 3f, north), 7f, 99) - 0.5f) * 2.6f * hold));
            }
            if (last != null) Between(last, now, rows, when);
            last = now;
        }
    }

    static float Proud(float north, float y)
    {
        var at = new Vector2(north + y * 0.22f, y * 0.42f);
        float buttress = 1f - Mathf.Abs(CastleNoise.Rolling(new Vector2(north + y * 0.12f, y * 0.10f), 34f, 91) - 0.5f) * 2f;
        float blocks = Mathf.Floor(CastleNoise.Rolling(at, 11f, 95) * 5f) / 5f, small = Mathf.Floor(CastleNoise.Rolling(at, 4.6f, 97) * 4f) / 4f;
        float shelf = Mathf.Repeat(y / 17f + CastleNoise.Rolling(new Vector2(north, 0f), 40f, 93) * 1.6f, 1f) < 0.22f ? 1.8f : 0f;
        return buttress * buttress * 11f + blocks * 5.5f + small * 2.2f - shelf;
    }

    void Between(List<Vector3> a, List<Vector3> b, int rows, CastleSeen when)
    {
        for (int j = 0; j < rows; j++)
        {
            float shade = CastleNoise.Rolling(new Vector2(a[j].z, a[j].y), 14f, 101);
            byte g = (byte)(138 + shade * 48f);
            m.Use(CastleStuff.Earth, new Color32(g, (byte)(g * 0.965f), (byte)(g * 0.9f), 255), when);
            m.Three(a[j], b[j], a[j + 1]);
            m.Three(b[j], b[j + 1], a[j + 1]);
        }
    }
}
