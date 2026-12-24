using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static SaltOutdoors;

// The white salt city's hill of salt, cut in benches: its slope and faces, its ladders, the hands who cut it and the sled that brings the blocks down.
public static class SaltHill
{
    public const float HillReach = 33f, HillHigh = 27f, BenchOne = 5.9f, BenchTwo = 11.8f, BenchThree = 17.7f;
    static readonly float[] Benches = { 0f, BenchOne, BenchTwo, BenchThree, 22.4f };

    static float Slope(float d) => HillHigh * (1f - d / HillReach) * (1f - 0.1f * Mathf.Clamp01(1f - d / 4f));

    static float FaceAt(int bench) => HillReach * (1f - Benches[bench + 1] / HillHigh);

    static float Cut(float angle, int bench)
    {
        float a = Mathf.Abs(Mathf.DeltaAngle(angle, 180f + 6f * (bench - 1)));
        return 1f - Mathf.Clamp01((a - (62f - 11f * bench)) / 7f);
    }

    static float Bitten(float angle) => 0.95f * TestGround.Noise(angle / 11f, 3f, 8845) + 0.45f * TestGround.Noise(angle / 3.7f, 7f, 8847);

    public static float HillAt(float x, float z)
    {
        float dx = x - SaltGround.Hill.x, dz = z - SaltGround.Hill.y, d = Mathf.Sqrt(dx * dx + dz * dz), angle = Mathf.Atan2(dx, dz) * Mathf.Rad2Deg;
        if (angle < 0f) angle += 360f;
        return HillFrom(x, z, d - Bitten(angle) * Mathf.Clamp01(d / 7f), angle);
    }

    static float HillFrom(float x, float z, float d, float angle)
    {
        float h = Mathf.Max(0f, Slope(d) + 0.35f * TestGround.Noise(x / 5f, z / 5f, 8851) * Mathf.Clamp01(d / 6f) * Mathf.Clamp01((HillReach - d) / 4f));
        for (int b = 0; b < 4; b++)
        {
            float face = FaceAt(b);
            if (d < face || Cut(angle, b) < 0.5f) continue;
            h = Mathf.Min(h, Benches[b]);
            break;
        }
        return h;
    }

    static Vector3 OnHill(float angle, float d, float up)
    {
        float a = angle * Mathf.Deg2Rad;
        d += Bitten(angle) * Mathf.Clamp01(d / 7f);
        return new Vector3(SaltGround.Hill.x + Mathf.Sin(a) * d, Land + up, SaltGround.Hill.y + Mathf.Cos(a) * d);
    }

    public static readonly (string name, Vector3 foot, Vector3 head)[] HillLadders = MakeLadders();

    static (string, Vector3, Vector3)[] MakeLadders()
    {
        var list = new List<(string, Vector3, Vector3)>();
        foreach (var (bench, angle) in new[] { (0, 166f), (0, 196f), (1, 178f), (1, 203f), (2, 186f), (3, 194f) }) list.Add(($"a ladder on the salt hill, {list.Count + 1}", OnHill(angle, FaceAt(bench) + 1.75f, Benches[bench]), OnHill(angle, FaceAt(bench) - 0.1f, Benches[bench + 1])));
        return list.ToArray();
    }

    public static readonly (float x, float y, float z, float turn, SaltFolk.Pose pose)[] HillHands = MakeHands();

    static (float, float, float, float, SaltFolk.Pose)[] MakeHands()
    {
        var list = new List<(float, float, float, float, SaltFolk.Pose)>();
        foreach (var (bench, angle, turn, pose) in new[] { (1, 150f, -20f, SaltFolk.Pose.Bend), (1, 184f, 100f, SaltFolk.Pose.Carry), (1, 215f, 30f, SaltFolk.Pose.Bend), (2, 160f, -10f, SaltFolk.Pose.Bend), (2, 194f, 200f, SaltFolk.Pose.Stand), (3, 172f, 0f, SaltFolk.Pose.Bend), (3, 205f, 20f, SaltFolk.Pose.Bend) })
        {
            var p = OnHill(angle, FaceAt(bench - 1) - 2.9f, Benches[bench]);
            list.Add((p.x, p.y, p.z, turn, pose));
        }
        return list.ToArray();
    }

    public static void Hill(Func<string, float, float, SaltYard> New, SaltQuarterPlan p)
    {
        var c = SaltGround.Hill;
        var y = New("the salt hill", c.x, c.y);
        var ds = new SortedSet<float> { 0f, 1.2f, 2.6f };
        for (float d = 4.4f; d < HillReach; d += 1.85f) ds.Add(d);
        for (int b = 0; b < 4; b++)
        {
            float f = FaceAt(b);
            ds.RemoveWhere(d => Mathf.Abs(d - f) < 0.8f);
            ds.Add(f - 0.02f);
            ds.Add(f + 0.42f);
        }
        ds.Add(HillReach);
        var reach = ds.Reverse().ToArray();
        const int n = 96;
        string Look(int i, int j)
        {
            float a = 360f * i / n, d = reach[j];
            bool cut = false;
            for (int b = 0; b < 4; b++) cut |= Mathf.Abs(d - (FaceAt(b) + 0.42f)) < 0.01f && Cut(a, b) > 0.5f;
            float gully = TestGround.Noise(a / 7f, d / 26f, 8853) + 0.4f * TestGround.Noise(a / 2.4f, d / 9f, 8855);
            return cut ? (TestGround.Hash(i, j, 8857) > 0.55f ? Block : Pillar) : gully > 0.42f ? Old : d > HillReach - 5f && gully > 0.05f ? Rose : gully < -0.35f ? Block : Pillar;
        }
        new Grown(y.r).Sheet(n, reach.Length - 1, (i, j) =>
        {
            float a = 2f * Mathf.PI * i / n, off = Bitten(360f * i / n), d = reach[j] + off * Mathf.Clamp01(reach[j] / 7f), x = c.x + Mathf.Sin(a) * d, z = c.y + Mathf.Cos(a) * d;
            return y.W(x, Land + HillFrom(x, z, reach[j], 360f * i / n) - (j == 0 ? 0.1f : 0f), z);
        }, Look, true, true);
        LaddersAndShoots(New, p);
        OnTheBenches(New);
        var top = OnHill(180f, 0.4f, HillAt(c.x, c.y));
        var flag = New("the hill's flag", top.x, top.z);
        SaltParts.Bar(flag.r, Grey, flag.W(c.x, Land + HillHigh * 0.86f, c.y + 1f), flag.W(c.x, Land + HillHigh + 3.4f, c.y + 1f), 0.12f);
        SaltParts.Awning(flag.r, flag.W(c.x, Land + HillHigh + 3.3f, c.y + 1f), flag.W(c.x - 2.6f, Land + HillHigh + 2.9f, c.y + 0.7f), flag.W(c.x - 2.4f, Land + HillHigh + 2.3f, c.y + 0.7f), flag.W(c.x, Land + HillHigh + 2.3f, c.y + 1f), Deep, 0.25f, 4);
        foreach (var (x, z, turn) in new[] { (252.4f, 308.6f, 0f), (249f, 310f, 30f), (227.6f, 309.6f, 0f), (222.8f, 311f, 0f), (262f, 309.4f, 0f) })
        {
            var b = New("baskets at the hill's foot", x, z);
            for (int i = 0; i < 4; i++) SaltParts.Basket(b.r, b.W(x + 0.8f * (i % 2), Land, z + 0.75f * (i / 2)), 0.7f, 0.46f, i == 2 ? null : Pillar, (int)x + i);
            SaltParts.Heap(b.r, b.W(x + 2.1f, Land, z + 0.6f), 0.95f, 0.8f, Pillar, (int)x, false, 11);
        }
        var scale = New("the yard's scales", 233.6f, 303.4f);
        SaltThings.Put(scale.r, "the yard's scales", 0f, Datum + Land, 0f, 160f, SaltTradeThings.Trade("scales", 3));
        foreach (var (x, z) in new[] { (257f, 303.6f), (217f, 303f) }) Sled(New, x, z, x > 240f ? 80f : -70f);
    }

    static void LaddersAndShoots(Func<string, float, float, SaltYard> New, SaltQuarterPlan p)
    {
        foreach (var (name, foot, head) in HillLadders)
        {
            var l = New("salt ladder", foot.x, foot.z);
            SaltParts.Ladder(l.r, l.W(foot.x, foot.y, foot.z), l.W(head.x, head.y, head.z), 0.62f, 0.95f);
            p.climbs.Add((name, foot, head));
        }
        foreach (var (bench, angle) in new[] { (1, 157f), (2, 170f), (3, 178f) })
        {
            Vector3 a = OnHill(angle, FaceAt(bench - 1) - 0.3f, Benches[bench] + 0.35f), b = OnHill(angle + (bench == 1 ? -2f : 3f), FaceAt(bench - 1) + (bench == 1 ? 6.4f : 4.4f), Benches[bench - 1] + 0.5f);
            var s = New("salt shoot", a.x, a.z);
            s.r.Begin(KitPart.Plank, Palm);
            SaltParts.Slat(s.r, Grey, s.W(a.x, a.y, a.z), s.W(b.x, b.y, b.z), 0.8f, 0.06f, Vector3.up);
            var side = Vector3.Cross((b - a).normalized, Vector3.up).normalized * 0.4f;
            foreach (float e in new[] { -1f, 1f }) SaltParts.Slat(s.r, Palm, s.W(a.x, a.y + 0.12f, a.z) + side * e, s.W(b.x, b.y + 0.12f, b.z) + side * e, 0.05f, 0.26f, Vector3.up);
            SaltParts.Heap(s.r, s.W(b.x, b.y - 0.55f, b.z) + (b - a).normalized * 0.9f, 1.3f, 0.95f, Pillar, bench, false, 14);
        }
    }

    static void OnTheBenches(Func<string, float, float, SaltYard> New)
    {
        for (int k = 0; k < 16; k++)
        {
            int bench = 1 + k % 3;
            float angle = 180f + (k % 2 == 0 ? -1f : 1f) * (12f + 34f * U(k, 3, 8861)) * (1f - 0.16f * bench);
            var at = OnHill(angle, FaceAt(bench - 1) - 1.4f - 2.2f * U(k, 5, 8861), Benches[bench]);
            if (HillLadders.Any(l => Vector2.Distance(new Vector2(l.head.x, l.head.z), new Vector2(at.x, at.z)) < 1.8f || Vector2.Distance(new Vector2(l.foot.x, l.foot.z), new Vector2(at.x, at.z)) < 1.8f) || HillHands.Any(h => Vector2.Distance(new Vector2(h.x, h.z), new Vector2(at.x, at.z)) < 1.1f)) continue;
            var b = New("on the bench", at.x, at.z);
            if (k % 3 == 0) SaltParts.Heap(b.r, b.W(at.x, at.y, at.z), 0.8f, 0.7f, Pillar, k, false, 9);
            else SaltParts.Basket(b.r, b.W(at.x, at.y, at.z), 0.72f, 0.46f, k % 3 == 1 ? Pillar : null, k);
        }
    }

    public static void Sled(Func<string, float, float, SaltYard> New, float x, float z, float turn)
    {
        var y = New("salt sled", x, z);
        var by = Quaternion.Euler(0f, turn, 0f);
        Vector3 L(float a, float up, float b) => y.W(x, Land + up, z) + by * new Vector3(a, 0f, b);
        y.r.Begin(KitPart.Beam, Palm);
        foreach (float a in new[] { -0.5f, 0.5f })
        {
            SaltParts.Bar(y.r, Grey, L(a, 0.09f, -1f), L(a, 0.09f, 1f), 0.14f);
            SaltParts.Bar(y.r, Grey, L(a, 0.09f, 1f), L(a, 0.42f, 1.42f), 0.12f);
        }
        for (int k = 0; k < 6; k++) y.r.Add(SolidShape.Box, k % 2 == 0 ? Palm : Grey, L(0f, 0.22f, -0.95f + 0.36f * k), new Vector3(1.2f, 0.06f, 0.3f), by);
        for (int k = 0; k < 4; k++) SaltParts.Basket(y.r, L(-0.28f + 0.56f * (k % 2), 0.25f, -0.55f + 0.7f * (k / 2)), 0.56f, 0.4f, Pillar, k);
        SaltParts.Bar(y.r, Rope, L(0f, 0.4f, 1.4f), L(0.3f, 0.03f, 2.6f), 0.04f);
    }
}
