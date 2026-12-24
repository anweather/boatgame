using System.Collections.Generic;
using UnityEngine;

// The three small shapes the third note adds to the city under the sea (brief 390), as its page weaves them (tools/third-note/page/seen.js): a net knotted from crossing cords with its ring and four strings, a shut door of eight leaves that lie over each other, and a length of rope. Made only where the third note is asked for.
public static class ThirdShapes
{
    const int Cords = 12, Rings = 12, Round = 96, Leaves = 8;

    public static List<(string name, DeepShape near, DeepShape far, DeepShape speck)> All()
    {
        DeepShape net = Net(), door = Door(), line = Line();
        return new() { ("net", net, net, net), ("door", door, door, door), ("line", line, line, line) };
    }

    static void Cord(DeepShape s, List<Vector3> way, float thick, float shade, float pale, int sides) => s.Tube(way, _ => thick, sides, shade, pale, _ => 0f, false);

    static List<Vector3> Way(int many, System.Func<float, Vector3> at)
    {
        var all = new List<Vector3>();
        for (int i = 0; i < many; i++) all.Add(at(i / (many - 1f)));
        return all;
    }

    static Vector3 Woven(float a, float v)
    {
        float wide = (0.06f + 0.5f * Mathf.Sqrt(Mathf.Max(0f, Mathf.Sin(Mathf.Min(1f, v * 1.02f) * Mathf.PI * 0.5f)))) * (1f - 0.55f * ThirdSung.Soft((v - 0.45f) / 0.55f));
        return new Vector3(wide * Mathf.Sin(a), v * 1.25f - 0.62f, wide * Mathf.Cos(a));
    }

    static DeepShape Net()
    {
        var s = new DeepShape { name = "net" };
        for (int k = 0; k < Cords; k++)
            foreach (float turns in new[] { 1f, -1f }) Cord(s, Way(15, u => Woven(k * 2f * Mathf.PI / Cords + turns * u * Mathf.PI, u)), 0.009f, 0.95f, 0.25f, 4);
        Cord(s, Way(25, u => Woven(u * 2f * Mathf.PI, 1f)), 0.022f, 0.9f, 0.1f, 5);
        for (int k = 0; k < 4; k++) Cord(s, new List<Vector3> { Woven(k * 1.571f, 1f), new(0f, 1.05f, 0f) }, 0.012f, 0.9f, 0.2f, 4);
        return s;
    }

    static float Leaf(float r, float a) => Mathf.Repeat(a / (2f * Mathf.PI) * Leaves + r * 1.15f + 9f, 1f);

    static Vector3 Grown(float r, float a)
    {
        float u = Leaf(r, a);
        return new Vector3(r * Mathf.Sin(a), 0.3f * (1f - r * r) + 0.085f * u * (0.25f + r) + 0.012f * Mathf.Sin(u * 34f), r * Mathf.Cos(a));
    }

    static DeepShape Door()
    {
        const float E = 0.02f;
        var s = new DeepShape { name = "door" };
        for (int i = 0; i <= Rings; i++)
            for (int k = 0; k < Round; k++)
            {
                float r = i / (float)Rings, a = k * 2f * Mathf.PI / Round, wide = Mathf.Max(r, 0.03f), u = Leaf(r, a);
                var n = Vector3.Cross(Grown(r + E, a) - Grown(Mathf.Max(0.001f, r - E), a), Grown(wide, a + E) - Grown(wide, a - E));
                s.Corner(Grown(r, a), n.y < 0f ? -n : n, 0.5f + 0.5f * u, u > 0.86f ? 0.6f : 0f, 0f);
            }
        for (int i = 0; i < Rings; i++)
            for (int k = 0; k < Round; k++)
            {
                int l = (k + 1) % Round, a = i * Round, b = a + Round;
                s.faces.AddRange(new[] { a + k, b + k, b + l, a + k, b + l, a + l });
            }
        foreach (float a in new[] { 0.5f, 2.1f })
            Cord(s, Way(13, u =>
            {
                float across = u * 2.1f - 1.05f;
                return new Vector3(across * Mathf.Sin(a), 0.4f - 0.34f * across * across, across * Mathf.Cos(a));
            }), 0.026f, 0.8f, 0.3f, 5);
        return s;
    }

    static DeepShape Line()
    {
        var s = new DeepShape { name = "line" };
        Cord(s, Way(9, u => Vector3.up * u), 0.016f, 0.9f, 0.3f, 5);
        return s;
    }
}
