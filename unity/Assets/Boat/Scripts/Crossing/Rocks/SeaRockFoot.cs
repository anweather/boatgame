using System.Collections.Generic;
using UnityEngine;

// Where a rock at sea (SeaRockBody) stands high and how far off it is at the water, as plain sums: the top of its stone at a place (TopAt), the map of its foot the white water round it is drawn by (plan: how far off the stone is, and how high it stands there, two bytes a square), and where seals can lie on it (Perches).
public sealed class SeaRockFoot
{
    public const int PlanSide = 48;
    public const float PlanPast = 7.5f, PlanFar = 8f, PlanLow = -1.4f, PlanHigh = 2.6f;

    public readonly byte[] plan = new byte[PlanSide * PlanSide * 2];
    public readonly float planHalf, top, wide;
    readonly SeaRockBody body;
    readonly int seed;

    public SeaRockFoot(SeaRockBody body, int seed)
    {
        (this.body, this.seed, top, wide) = (body, seed, body.shape.top, body.shape.wide);
        planHalf = wide * 1.25f + PlanPast;
        Map();
    }

    public float TopAt(float x, float z, float from = float.NaN)
    {
        const float step = 0.12f;
        for (float y = float.IsNaN(from) ? top + 1.5f : from; y > SeaRockForms.Foot; y -= step)
        {
            if (!body.Solid(new Vector3(x, y, z))) continue;
            float low = y, high = y + step;
            for (int k = 0; k < 4; k++)
            {
                float mid = 0.5f * (low + high);
                if (body.Solid(new Vector3(x, mid, z))) low = mid;
                else high = mid;
            }
            return high;
        }
        return SeaRockForms.Foot;
    }

    void Map()
    {
        const int n = PlanSide;
        float cell = 2f * planHalf / n;
        var high = new float[n * n];
        var stones = new List<Vector2>();
        Vector2 At(int k) => new((k % n + 0.5f) * cell - planHalf, (k / n + 0.5f) * cell - planHalf);
        for (int k = 0; k < high.Length; k++)
        {
            var p = At(k);
            bool about = Mathf.Abs(p.x) < wide * 1.7f + 2f && Mathf.Abs(p.y) < wide * 1.7f + 2f;
            high[k] = about ? TopAt(p.x, p.y, body.Solid(new Vector3(p.x, 0.15f, p.y)) ? PlanHigh : 0.15f) : PlanLow;
            if (high[k] > 0f) stones.Add(p);
        }
        for (int k = 0; k < high.Length; k++)
        {
            var p = At(k);
            float off = PlanFar * PlanFar;
            if (high[k] > 0f) off = 0f;
            else
                foreach (var s in stones) off = Mathf.Min(off, (s - p).sqrMagnitude);
            plan[2 * k] = (byte)(255f * Mathf.Clamp01(Mathf.Max(0f, Mathf.Sqrt(off) - 0.5f * cell) / PlanFar));
            plan[2 * k + 1] = (byte)(255f * Mathf.InverseLerp(PlanLow, PlanHigh, high[k]));
        }
    }

    public List<Vector3> Perches(int many)
    {
        var all = new List<(float worth, Vector3 at)>();
        for (int k = 0; k < 400; k++)
        {
            float x = (Seeded.Unit(seed, k, 5773) - 0.5f) * 2f * wide, z = (Seeded.Unit(seed, k, 5774) - 0.5f) * 2f * wide, y = TopAt(x, z), reach = 0.7f;
            if (y < 0.5f) continue;
            float a = TopAt(x + reach, z), b = TopAt(x - reach, z), c = TopAt(x, z + reach), d = TopAt(x, z - reach), least = Mathf.Min(Mathf.Min(a, b), Mathf.Min(c, d)), most = Mathf.Max(Mathf.Max(a, b), Mathf.Max(c, d));
            all.Add((y - 2.2f * (Mathf.Max(most, y) - Mathf.Min(least, y)), new Vector3(x, y, z)));
        }
        all.Sort((p, q) => q.worth.CompareTo(p.worth));
        var some = new List<Vector3>();
        for (float apart = 1.7f; some.Count < many && apart > 0.4f; apart *= 0.8f)
            foreach (var (_, at) in all)
            {
                if (some.Count >= many) break;
                if (some.TrueForAll(s => new Vector2(s.x - at.x, s.z - at.z).magnitude > apart)) some.Add(at);
            }
        return some;
    }
}
