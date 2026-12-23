using System;
using UnityEngine;

// The near village's sign to steer by, made by people who know rafts: on the isle's top a white tern 36 m high with its wings raised, spars lashed three lengths long and feathers of the village's own rope netted full of bleached flax, white to show on a dark sky and red along its leading edges and feather tips to show on a bright one, a lamp at its breast and one at each wrist and wing tip; and over the beach a red fish on two crossed spars with a lamp under it. Seen from the sea the one stands over the other only from the line through the gap in the reef, by day and by its lights: bring the fish under the tern, and the way in is dead ahead. A tern flies home to land at evening; every raft's crew steers by one.
public static class NearTern
{
    public const float Body = 13.6f, High = 36f, FishAt = 36.5f, FishUp = 8.9f;
    const int Feathers = 11;

    static float U(int k, int salt) => HomeParts.U(733, k, salt);

    static Vector3 Arm(float s, float side)
    {
        float t = s / 0.45f, u = (s - 0.45f) / 0.55f;
        var p = s < 0.45f ? Vector3.Lerp(new Vector3(0.8f, Body + 0.4f, 0f), new Vector3(6.4f, Body + 8.6f, -0.6f), t) : Vector3.Lerp(new Vector3(6.4f, Body + 8.6f, -0.6f), new Vector3(10.8f, Body + 14.6f, -2.2f), u);
        return new Vector3(p.x * side, p.y, p.z);
    }

    static void Feather(Grown g, Vector3 root, Vector3 way, float length, float wide, int seed)
    {
        const int n = 9;
        var side = new Vector3(way.y, -way.x, 0f);
        Vector3 P(int i, float across)
        {
            float t = (float)i / n, w = wide * Mathf.Sin(Mathf.PI * (0.2f + 0.72f * Mathf.Pow(t, 0.8f)));
            float ragged = i is 0 or n ? 0f : 0.07f * wide * (U(seed * 31 + i * 3 + (across > 0f ? 1 : 0), 8701) - 0.5f);
            return root + way * (length * t) + side * (across * (w * 0.5f + ragged)) + new Vector3(0f, 0f, -0.9f * Mathf.Sin(1.5f * t) * t - 0.16f * Mathf.Abs(across));
        }
        for (int i = 0; i < n; i++)
            foreach (float e in new[] { -1f, 1f })
            {
                string look = i >= n - 3 ? CityLooks.FlameDeep : i % 4 == 3 ? CityLooks.Linen : CityLooks.WhiteFeather;
                var s = g.Of(look);
                Vector3 a = P(i, 0f), b = P(i + 1, 0f), c = P(i + 1, e), d = P(i, e), face = new Vector3(0.1f * e, 0.35f, 1f).normalized;
                HomeParts.Face(s, a, b, c, face);
                HomeParts.Face(s, a, c, d, face);
            }
    }

    public static void Lay(KitRecipe r, Func<float, float, float> ground)
    {
        float top = ground(0f, 0f);
        Vector3 On(float x, float z, float up = -0.4f) => new(x, ground(x, z) - top + up, z);
        var g = new Grown(r);
        r.Begin(KitPart.Post, CityLooks.Drift);
        HomeParts.Bar(r, CityLooks.TreeBark, On(0f, 0f), new Vector3(0f, Body + 0.6f, 0f), 0.62f);
        foreach (float s in new[] { -1f, 1f })
        {
            HomeParts.Bar(r, CityLooks.Drift, On(s * 5.2f, -4.4f), new Vector3(s * 0.2f, Body - 0.6f, -0.2f), 0.42f);
            HomeParts.Bar(r, CityLooks.Drift, On(s * 7.4f, -1f), Arm(0.45f, s) + Vector3.back * 0.35f, 0.36f);
            Vector3 was = Arm(0f, s);
            for (int k = 1; k <= 8; k++)
            {
                var next = Arm(k / 8f, s);
                HomeParts.Bar(r, CityLooks.Drift, was, next, 0.46f - 0.035f * k);
                r.Add(SolidShape.Round, k % 4 == 0 ? CityLooks.FlameDeep : CityLooks.Rope, was, Vector3.one * (0.6f - 0.03f * k), Quaternion.identity);
                was = next;
            }
            int own = (int)s;
            g.Leaf(8, 3, (i, j) =>
            {
                float t = i / 8f, angle = Mathf.Lerp(-38f, 74f, Mathf.Pow(t, 0.9f)) * Mathf.Deg2Rad;
                return Arm(t, own) + new Vector3(Mathf.Cos(angle) * own, Mathf.Sin(angle), 0f) * (j / 3f * Mathf.Lerp(4.2f, 6.2f, Mathf.Sin(Mathf.PI * t))) + Vector3.back * 0.12f;
            }, CityLooks.WhiteFeather);
            g.Leaf(8, 1, (i, j) =>
            {
                float t = i / 8f;
                var along = (Arm(Mathf.Min(1f, t + 0.06f), own) - Arm(Mathf.Max(0f, t - 0.06f), own)).normalized;
                return Arm(t, own) + new Vector3(-along.y * own, along.x * own, 0f) * ((j - 0.3f) * Mathf.Lerp(1.7f, 2.4f, t)) + Vector3.forward * 0.42f;
            }, CityLooks.FlameDeep);
            for (int k = 0; k < Feathers; k++)
            {
                float t = (k + 0.4f) / Feathers, angle = Mathf.Lerp(-38f, 74f, Mathf.Pow(t, 0.9f)) * Mathf.Deg2Rad, length = Mathf.Lerp(6.2f, 9.6f, Mathf.Sin(Mathf.PI * (0.15f + 0.62f * t))) * (k == Feathers - 1 ? 0.8f : 1f);
                var way = new Vector3(Mathf.Cos(angle) * s, Mathf.Sin(angle), 0f);
                Feather(g, Arm(t, s) + Vector3.forward * (0.12f + 0.05f * (k % 2)), way, length, 2.7f, k + (s > 0f ? 20 : 0));
                HomeParts.Bar(r, CityLooks.Drift, Arm(t, s), Arm(t, s) + way * (length * 0.86f) + Vector3.back * 0.5f, 0.09f, SolidShape.Box);
            }
            foreach (var (p, x, z) in new[] { (Arm(1f, s), 13.5f, -9f), (Arm(1f, s), 12.5f, 7.5f), (Arm(0.45f, s), 9.5f, 6f) })
            {
                HomeParts.Bar(r, CityLooks.Linen, p, On(s * x, z, 0.1f), 0.075f, SolidShape.Box);
                HomeParts.Bar(r, CityLooks.TreeBark, On(s * x, z), On(s * (x + 0.3f), z, 0.7f), 0.16f);
            }
            HomeParts.Lamp(r, Arm(0.45f, s) + Vector3.forward * 0.8f, 0.6f, 740 + (int)s, 1.8f);
            HomeParts.Lamp(r, Arm(1f, s) + Vector3.forward * 0.6f, 0.4f, 744 + (int)s, 1.8f);
        }
        g.Tube(new[] { new Vector3(0f, Body - 3.4f, -5.2f), new Vector3(0f, Body - 1.6f, -2.6f), new Vector3(0f, Body - 0.2f, 0f), new Vector3(0f, Body + 1.1f, 2f), new Vector3(0f, Body + 2.1f, 3.3f), new Vector3(0f, Body + 2.4f, 4.3f) },
            t => t < 0.75f ? 0.35f + 1.25f * Mathf.Sin(Mathf.PI * Mathf.Clamp01(t / 0.86f)) : Mathf.Lerp(1f, 0.72f, (t - 0.75f) * 4f), 12, (i, j) => (i + j) % 5 == 0 ? CityLooks.Linen : CityLooks.WhiteFeather);
        foreach (float s in new[] { -0.55f, 0.55f }) Feather(g, new Vector3(s * 0.6f, Body - 2.6f, -3.6f), new Vector3(s * 0.7f, -1f, 0f).normalized, 4.6f, 1.2f, 50 + (int)(s * 4f));
        r.Add(SolidShape.Cone, CityLooks.HullTar, new Vector3(0f, Body + 2.25f, 5.9f), new Vector3(0.62f, 2.4f, 0.62f), Quaternion.Euler(94f, 0f, 0f));
        foreach (float s in new[] { -1f, 1f }) HomeParts.Ball(r, CityLooks.BlackGlass, new Vector3(s * 0.58f, Body + 2.7f, 4.2f), new Vector3(0.34f, 0.46f, 0.46f));
        HomeParts.Lamp(r, new Vector3(0f, Body - 0.4f, 2.4f), 1f, 748, 3.2f);
        for (int k = 0; k < 10; k++)
        {
            float a = 36f * k + 18f;
            if (Mathf.Abs(Mathf.DeltaAngle(a, 14f)) < 24f) continue;
            var p = HomeParts.Way(a) * 3.1f;
            HomeParts.Stone(r, On(p.x, p.z, 0.12f), new Vector3(0.62f, 0.34f, 0.42f), a, 750 + k, k % 3 == 0 ? CityLooks.OldCoral : CityLooks.Coral);
        }
        StiltParts.Slat(r, CityLooks.Drift, On(-1.7f, 4.6f, 0.44f), On(1.3f, 5f, 0.44f), 0.46f, 0.09f, Vector3.up);
        foreach (float x in new[] { -1.3f, 0.95f }) HomeParts.Stone(r, On(x, 4.8f, 0.16f), new Vector3(0.24f, 0.28f, 0.24f), 30f, 762, CityLooks.Coral);
        for (int k = 0; k < 7; k++) NearInsides.Hank(r, new Vector3(-0.42f, 1.9f - 0.02f * k, 0f) + HomeParts.Way(50f * k) * 0.42f, 0.7f, 0.18f, k % 3 == 0 ? CityLooks.HomeStraw : CityLooks.Linen, 765 + k);
    }

    public static void Fish(KitRecipe r, Func<float, float, float> ground)
    {
        var g = new Grown(r);
        float foot = ground(0f, FishAt), y = foot + FishUp;
        r.Begin(KitPart.Post, CityLooks.Drift);
        foreach (float s in new[] { -1f, 1f })
        {
            Vector3 a = new(s * 2.45f, ground(s * 2.45f, FishAt) - 0.7f, FishAt), b = new(-s * 0.55f, y - 0.55f, FishAt + 0.12f * s);
            HomeParts.Bar(r, CityLooks.TreeBark, a, b, 0.34f);
            for (int k = 0; k < 5; k++)
                r.Add(SolidShape.Round, k % 2 == 0 ? CityLooks.FlameDeep : CityLooks.SaltWhite, Vector3.Lerp(a, b, 0.24f + 0.08f * k), new Vector3(0.44f, 0.34f, 0.44f), Quaternion.FromToRotation(Vector3.up, b - a));
            for (int k = 0; k < 7; k++) HomeParts.Stone(r, new Vector3(s * 2.45f, a.y + 0.74f, FishAt) + HomeParts.Way(51f * k) * 0.56f, new Vector3(0.24f, 0.2f, 0.2f), 40f * k, 770 + k, CityLooks.Coral);
        }
        Vector3 On(float t) => new(-2.5f + 5f * t, y + 0.12f * Mathf.Sin(3.1f * t), FishAt);
        float Half(float t) => 0.16f + 0.86f * Mathf.Pow(Mathf.Sin(Mathf.PI * Mathf.Clamp01(0.06f + 0.9f * t)), 0.8f);
        g.Sheet(10, 12, (i, j) =>
        {
            float a = 6.2832f * i / 10f, h = Half(j / 12f);
            return On(j / 12f) + new Vector3(0f, Mathf.Sin(a) * h, Mathf.Cos(a) * h * 0.34f);
        }, (i, j) => j is 10 ? CityLooks.SaltWhite : i is 6 or 7 or 8 ? CityLooks.Coral : CityLooks.FlameDeep, true, true);
        foreach (float e in new[] { -1f, 1f }) HomeParts.Face(g.Of(CityLooks.FlameDeep), On(0.03f), On(0f) + new Vector3(-1.5f, e * 1.25f, 0f), On(0f) + new Vector3(-0.75f, e * 0.1f, 0f), Vector3.forward);
        HomeParts.Face(g.Of(CityLooks.FlameDeep), On(0.3f) + Vector3.up * 0.75f, On(0.42f) + Vector3.up * 1.65f, On(0.72f) + Vector3.up * 0.8f, Vector3.forward);
        foreach (float z in new[] { -0.26f, 0.26f }) HomeParts.Ball(r, CityLooks.BlackGlass, On(0.9f) + new Vector3(0f, 0.16f, z), new Vector3(0.26f, 0.28f, 0.14f));
        HomeParts.Lamp(r, new Vector3(0f, y - 0.75f, FishAt), 0.7f, 780, 2.2f);
        for (int k = 0; k < 9; k++)
        {
            if (k == 4) continue;
            float u = -1.6f + 0.4f * k, l = 0.5f + 0.35f * U(k, 8707), up = y - 1.35f - 1.6f * Mathf.Abs(u) / 2f;
            HomeParts.Bar(r, CityLooks.Rope, new Vector3(u * 0.5f, up, FishAt), new Vector3(u * 0.5f, up - l, FishAt), 0.018f, SolidShape.Box);
            r.Add(SolidShape.Dome, k % 3 == 1 ? CityLooks.FlameDeep : CityLooks.Coral, new Vector3(u * 0.5f, up - l, FishAt), new Vector3(0.15f, 0.18f, 0.15f), Quaternion.identity);
        }
    }
}
