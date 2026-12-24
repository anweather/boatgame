// The diving bell one comes down in (brief 329; it hangs over the town, brief 361) and the ship's bottom above it: dark staves in iron hoops, a round bench, a lamp on a hook, a cord with a wooden grip, a thick glass in the crown, and the rope; in metres from the middle of its rim, lit by its own lamp and by the water that shines in from below.
using System.Collections.Generic;
using UnityEngine;

public static class DeepBell
{
    public const float Rim = 1.32f, High = 2.45f, Bench = 0.62f;
    public static readonly Vector3 Lamp = new(-0.48f, 1.62f, 0.38f);

    public sealed class Part
    {
        public DeepShape shape = new();
        public DeepStuff stuff;
        public Color colour;
        public bool inside, still;
    }

    static float Wide(float up) => up < 2f ? Mathf.Lerp(Rim, 0.98f, up / 2f) : 0.98f * Mathf.Sqrt(Mathf.Max(0f, 1f - (up - 2f) * (up - 2f) / ((High - 2f) * (High - 2f) * 1.02f)));

    static Vector3 Round(float a, float r, float y) => new(Mathf.Cos(a) * r, y, Mathf.Sin(a) * r);

    static void Turned(DeepShape s, IReadOnlyList<(float r, float y)> by, int sides, bool inward)
    {
        int first = s.at.Count;
        for (int j = 0; j < by.Count; j++)
        {
            var (r0, y0) = by[Mathf.Max(0, j - 1)];
            var (r1, y1) = by[Mathf.Min(by.Count - 1, j + 1)];
            for (int i = 0; i <= sides; i++)
            {
                float a = i * 2f * Mathf.PI / sides;
                var n = Round(a, y1 - y0, r0 - r1).normalized;
                s.Corner(Round(a, by[j].r, by[j].y), inward ? -n : n, 1f, 0f, 0f);
            }
        }
        for (int j = 0; j + 1 < by.Count; j++)
            for (int i = 0; i < sides; i++)
            {
                int a = first + j * (sides + 1) + i;
                s.faces.AddRange(new[] { a, a + 1, a + sides + 1, a + 1, a + sides + 2, a + sides + 1 });
            }
    }

    public static List<Part> Parts()
    {
        var all = new List<Part>();
        Part New(DeepStuff stuff, Color c, bool inside)
        {
            var p = new Part { stuff = stuff, colour = c, inside = inside };
            all.Add(p);
            return p;
        }
        Color wood = new(0.36f, 0.24f, 0.15f), iron = new(0.2f, 0.2f, 0.2f), rope = new(0.62f, 0.52f, 0.36f);
        var profile = new List<(float, float)>();
        for (int i = 0; i <= 16; i++)
        {
            float up = High * i / 16f;
            profile.Add((Mathf.Max(0.13f, Wide(up)), up));
        }
        Turned(New(DeepStuff.Stave, wood, true).shape, profile, 40, true);
        var outer = profile.ConvertAll(p => (p.Item1 + 0.09f, p.Item2 + 0.05f * p.Item2 / High));
        Turned(New(DeepStuff.Stave, wood * 0.9f, false).shape, outer, 40, false);
        Turned(New(DeepStuff.Iron, iron, true).shape, new List<(float, float)> { (Rim - 0.03f, 0.14f), (Rim - 0.035f, -0.03f), (Rim + 0.13f, -0.03f), (Rim + 0.14f, 0.14f) }, 40, false);
        foreach (float up in new[] { 0.95f, 1.78f }) Turned(New(DeepStuff.Iron, iron, false).shape, new List<(float, float)> { (Wide(up) + 0.09f, up + 0.05f), (Wide(up) + 0.125f, up + 0.04f), (Wide(up) + 0.13f, up - 0.04f), (Wide(up) + 0.09f, up - 0.05f) }, 40, false);
        Turned(New(DeepStuff.Iron, iron * 1.2f, true).shape, new List<(float, float)> { (Wide(1.45f) - 0.005f, 1.49f), (Wide(1.45f) - 0.03f, 1.48f), (Wide(1.45f) - 0.03f, 1.41f), (Wide(1.45f) - 0.005f, 1.4f) }, 40, true);
        float back = Wide(Bench) - 0.01f;
        Turned(New(DeepStuff.Oak, wood * 1.5f, true).shape, new List<(float, float)> { (back, Bench), (back - 0.36f, Bench), (back - 0.375f, Bench - 0.02f), (back - 0.36f, Bench - 0.055f), (back, Bench - 0.055f) }, 40, false);
        for (int i = 0; i < 6; i++)
        {
            float a = i * Mathf.PI / 3f + 0.3f;
            New(DeepStuff.Oak, wood * 1.2f, true).shape.Tube(new[] { Round(a, back - 0.28f, Bench - 0.05f), Round(a, Wide(0.2f) - 0.02f, 0.22f) }, _ => 0.03f, 6, 1f, 0f, _ => 0f, false);
        }
        New(DeepStuff.Iron, iron, true).shape.Tube(new[] { Lamp + Vector3.up * 0.62f, Lamp + Vector3.up * 0.2f }, _ => 0.008f, 5, 1f, 0f, _ => 0f, false);
        for (int i = 0; i < 5; i++)
        {
            float a = i * 2f * Mathf.PI / 5f;
            New(DeepStuff.Iron, iron * 1.6f, true).shape.Tube(new[] { Lamp + Round(a, 0.03f, 0.2f), Lamp + Round(a, 0.085f, 0.1f), Lamp + Round(a, 0.085f, -0.09f) }, _ => 0.007f, 4, 1f, 0f, _ => 0f, false);
        }
        var foot = New(DeepStuff.Iron, iron * 1.6f, true).shape;
        foot.Egg(Lamp + Vector3.down * 0.11f, new Vector3(0.095f, 0.03f, 0.095f), 10, 4, 1f, 0f, 0f);
        New(DeepStuff.Glow, new Color(1f, 0.72f, 0.36f), true).shape.Egg(Lamp + Vector3.down * 0.01f, new Vector3(0.024f, 0.07f, 0.024f), 8, 7, 1f, 0f, 0f);
        New(DeepStuff.Glow, new Color(0.3f, 0.75f, 0.8f), true).still = true;
        all[^1].shape.Egg(new Vector3(0f, High - 0.06f, 0f), new Vector3(0.17f, 0.05f, 0.17f), 14, 4, 1f, 0f, 0f);
        New(DeepStuff.Iron, iron, true).shape.Tube(Ringed(new Vector3(0f, High - 0.09f, 0f), 0.18f), _ => 0.025f, 5, 1f, 0f, _ => 0f, false);
        New(DeepStuff.Kelp, new Color(0.62f, 0.2f, 0.14f), true).shape.Tube(new[] { new Vector3(0.52f, 2.2f, 0.3f), new Vector3(0.53f, 1.75f, 0.31f), new Vector3(0.52f, 1.32f, 0.3f) }, _ => 0.011f, 5, 1f, 0f, _ => 0f, false);
        New(DeepStuff.Oak, wood * 1.7f, true).shape.Tube(new[] { new Vector3(0.52f, 1.34f, 0.23f), new Vector3(0.52f, 1.32f, 0.3f), new Vector3(0.52f, 1.34f, 0.37f) }, _ => 0.022f, 7, 1f, 0f, _ => 0f);
        New(DeepStuff.Kelp, rope, false).shape.Tube(new[] { new Vector3(0f, High - 0.05f, 0f), new Vector3(0f, High + 0.6f, 0f), new Vector3(0f, High + 6f, 0f), new Vector3(0f, High + 16f, 0f) }, _ => 0.045f, 8, 1f, 0f, _ => 0f, false);
        for (int i = 0; i < 4; i++)
        {
            float a = i * Mathf.PI / 2f + 0.4f;
            New(DeepStuff.Kelp, rope, false).shape.Tube(new[] { Round(a, Wide(1.78f) + 0.12f, 1.8f), Round(a, 0.62f, High + 0.15f), new Vector3(0f, High + 0.7f, 0f) }, _ => 0.028f, 6, 1f, 0f, _ => 0f, false);
            var weight = New(DeepStuff.Iron, iron * 0.8f, false).shape;
            weight.Egg(Round(a + 0.785f, Rim + 0.17f, 0.16f), new Vector3(0.12f, 0.19f, 0.12f), 8, 6, 1f, 0f, 0f);
        }
        return all;
    }

    static Vector3[] Ringed(Vector3 c, float r)
    {
        var line = new Vector3[21];
        for (int i = 0; i <= 20; i++) line[i] = c + Round(i * Mathf.PI / 10f, r, 0f);
        return line;
    }

    public static Color LightOn(Vector3 p, Vector3 n, bool inside)
    {
        if (!inside) return new Color(0.85f, 0f, 0f, 0f);
        var to = Lamp - p;
        float m = Mathf.Max(to.magnitude, 0.05f), faces = 0.25f + 0.75f * Mathf.Max(0f, Vector3.Dot(to / m, n)), k = 0.42f * faces / (m * m + 0.16f), below = Mathf.Clamp01(0.55f - 0.32f * p.y) * (0.6f - 0.4f * n.y);
        return new Color(Mathf.Clamp01(below * 0.7f), Mathf.Sqrt(Mathf.Clamp01(k / 4f)), Mathf.Sqrt(Mathf.Clamp01(0.55f * k / 4f)), Mathf.Sqrt(Mathf.Clamp01(0.22f * k / 4f)));
    }

    public static float Hull(Vector3 p)
    {
        float s = p.x / 8.2f, wide = 2.3f * Mathf.Sqrt(Mathf.Max(0f, 1f - s * s * (s > 0f ? 1f : 0.75f)));
        float deep = 1.75f - 0.35f * s * s, y = (0.5f - p.y) / (deep + 0.5f), across = wide * Mathf.Sqrt(Mathf.Clamp01(1f - y * y * y * y));
        float body = Mathf.Max(Mathf.Max(Mathf.Abs(p.z) - across, -deep - p.y), Mathf.Abs(p.x) - 8.2f) * 0.75f;
        float keel = Mathf.Max(Mathf.Max(Mathf.Abs(p.z) - 0.13f, -deep - 0.28f - p.y), Mathf.Abs(p.x + 0.4f) - 7.4f), rudder = Mathf.Max(Mathf.Max(Mathf.Abs(p.z) - 0.09f, Mathf.Abs(p.x + 8.5f) - 0.55f), -1.5f - p.y);
        return Mathf.Min(body, Mathf.Min(keel, rudder));
    }

    public static DeepMesh Made()
    {
        var m = new DeepMesh { part = DeepPart.Bell, name = "divingbell" };
        var light = new List<Color>();
        foreach (var part in Parts())
        {
            for (int i = 0; i < part.shape.at.Count; i++) light.Add(LightOn(part.shape.at[i], part.shape.out_[i], part.inside));
            var c = part.colour;
            c.a = part.inside ? 0f : 1f;
            m.Takes(part.shape, c, part.stuff);
        }
        m.light = light.ToArray();
        return m;
    }

    public static DeepMesh Ship()
    {
        var m = new DeepMesh { part = DeepPart.Ship, name = "ship" };
        var skin = DeepSkin.Of(Hull, new Vector3(-9.6f, -2.6f, -3f), new Vector3Int32(80, 14, 26), 0.24f);
        m.light = new Color[skin.at.Count];
        for (int i = 0; i < skin.at.Count; i++)
        {
            float weed = DeepSums.Eased(0f, 0.5f, DeepSums.Mottle(skin.at[i], 0.9f, 33001));
            m.at.Add(skin.at[i]);
            m.out_.Add(skin.out_[i]);
            m.colour.Add(Color.Lerp(new Color(0.4f, 0.27f, 0.17f), new Color(0.3f, 0.36f, 0.2f), weed * 0.7f));
            m.stuff.Add(((byte)DeepStuff.Oak, 0));
            m.light[i] = new Color(0.42f + 0.2f * skin.out_[i].y, 0f, 0f, 0f);
        }
        m.faces.AddRange(skin.faces);
        return m;
    }
}
