// What moves in hold the rope besides people and lines (-hold-the-rope, brief 389), as the kit's skins: the gutter that has slipped off its hook, a half of bamboo that hangs by one end; the nets on their line far off, whose threads belly as the gust reaches each, seconds before it is felt; and the blue kite that drops as it passes. The nets and the kite are the place's own (PeakHanging.Nets, Kites), which the game had only the poles and the lines of. Plain sums.
using System.Collections.Generic;
using UnityEngine;

public static class RopeShapes
{
    public const float Bellies = 1.5f, ThreadHalf = 0.02f, Drops = 9f, NetFrom = 69f, NetTo = 95.4f, NetFront = 70f;
    public const int Across = 14, Down = 6;

    static void Four(KitMesh.Skin s, Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector3 n)
    {
        int first = s.vertices.Count;
        s.vertices.AddRange(new[] { a, b, c, d, a, b, c, d });
        s.normals.AddRange(new[] { n, n, n, n, -n, -n, -n, -n });
        bool turned = Vector3.Dot(Vector3.Cross(b - a, c - a), n) < 0f;
        foreach (var (at, back) in new[] { (first, turned), (first + 4, !turned) }) s.triangles.AddRange(back ? new[] { at, at + 2, at + 1, at, at + 3, at + 2 } : new[] { at, at + 1, at + 2, at, at + 2, at + 3 });
    }

    public static List<KitMesh.Skin> Gutter()
    {
        const int parts = 8;
        const float round = 0.095f;
        KitMesh.Skin cane = new(PeakParts.Pale), dark = new(PeakParts.Dark);
        float far = RopeGround.GutterLong;
        Vector3 On(int k, float r) => new(Mathf.Cos(Mathf.PI * k / parts) * r, -Mathf.Sin(Mathf.PI * k / parts) * r, 0f);
        for (int k = 0; k < parts; k++)
        {
            var n = (On(k, 1f) + On(k + 1, 1f)).normalized;
            Four(cane, On(k, round), On(k + 1, round), On(k + 1, round) + Vector3.forward * far, On(k, round) + Vector3.forward * far, n);
            foreach (float u in new[] { 0.03f, 0.34f, 0.67f, 0.95f })
            {
                Vector3 a = On(k, round * 1.12f) + Vector3.forward * (far * u), b = On(k + 1, round * 1.12f) + Vector3.forward * (far * u);
                Four(dark, a, b, b + Vector3.forward * 0.05f, a + Vector3.forward * 0.05f, n);
            }
        }
        return new List<KitMesh.Skin> { cane, dark };
    }

    public static List<KitMesh.Skin> Kite(float size)
    {
        KitMesh.Skin cloth = new(PeakParts.Blue), cane = new(PeakParts.Cane);
        Vector3 top = new(0f, size * 0.55f, 0f), low = new(0f, -size * 0.6f, 0f), left = new(-size * 0.42f, size * 0.1f, 0.12f * size), right = new(size * 0.42f, size * 0.1f, 0.12f * size);
        Four(cloth, top, left, low, low, Vector3.back);
        Four(cloth, top, right, low, low, Vector3.back);
        Four(cane, top + Vector3.left * 0.02f, top + Vector3.right * 0.02f, low + Vector3.right * 0.02f, low + Vector3.left * 0.02f, Vector3.back);
        return new List<KitMesh.Skin> { cloth, cane };
    }

    public static (Vector3 from, Vector3 toward, float length, float size, bool blue) TheKite => PeakHanging.Kites[0];

    public static Vector3 KiteAt(RidgeGust gust, float clock)
    {
        var k = TheKite;
        var at = k.from + k.toward.normalized * k.length;
        float blows = gust.At(at.x - RopeGround.Edge.x);
        return at + new Vector3(1.1f * Mathf.Sin(clock * 0.5f) + 4f * blows, 0.8f * Mathf.Sin(clock * 0.83f) - Drops * blows, 0.6f * Mathf.Sin(clock * 0.37f));
    }

    static List<(Vector3 a, Vector3 b, float drop)> Strung()
    {
        var all = new List<(Vector3 a, Vector3 b, float drop)>();
        foreach (var n in PeakHanging.Nets)
            if (n.a.x > NetFrom && n.a.x < NetTo && n.a.z < NetFront) all.Add(n);
        return all;
    }

    static Vector3 Net((Vector3 a, Vector3 b, float drop) n, float u, float v, RidgeGust gust, float clock)
    {
        var p = Vector3.Lerp(n.a, n.b, u) - Vector3.up * (n.drop * v);
        float hump = Mathf.Sin(Mathf.PI * v) * (0.35f + 0.65f * Mathf.Sin(Mathf.PI * u)), blows = gust.At(p.x - RopeGround.Edge.x);
        p.z += hump * (Bellies * blows + 0.1f * Mathf.Sin(clock * 1.1f + u * 5f + p.x) + 0.12f * blows * Mathf.Sin(clock * 11f + u * 9f));
        p.y += hump * 0.95f * blows;
        return p;
    }

    public static void Nets(List<Vector3> at, RidgeGust gust, float clock)
    {
        at.Clear();
        foreach (var n in Strung())
        {
            for (int i = 0; i <= Across; i++)
                for (int j = 0; j < Down; j++) Strip(at, Net(n, i / (float)Across, j / (float)Down, gust, clock), Net(n, i / (float)Across, (j + 1f) / Down, gust, clock), Vector3.right);
            for (int j = 1; j < Down; j++)
                for (int i = 0; i < Across; i++) Strip(at, Net(n, i / (float)Across, j / (float)Down, gust, clock), Net(n, (i + 1f) / Across, j / (float)Down, gust, clock), Vector3.up);
        }
    }

    static void Strip(List<Vector3> at, Vector3 a, Vector3 b, Vector3 wide)
    {
        var w = wide * ThreadHalf;
        at.Add(a - w);
        at.Add(a + w);
        at.Add(b + w);
        at.Add(b - w);
    }

    public static KitMesh.Skin NetsAtRest()
    {
        var s = new KitMesh.Skin(CityLooks.Linen);
        Nets(s.vertices, new RidgeGust(), 0f);
        for (int i = 0; i < s.vertices.Count; i++) s.normals.Add(Vector3.forward);
        for (int i = 0; i < s.vertices.Count; i += 4) s.triangles.AddRange(new[] { i, i + 1, i + 2, i, i + 2, i + 3, i, i + 2, i + 1, i, i + 3, i + 2 });
        return s;
    }
}
