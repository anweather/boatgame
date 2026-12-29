using System.Collections.Generic;
using UnityEngine;
using static CastleShape;

// The castle island's small things (#1823), after the user's highroads.py and valley.py: stone lanterns, the arched red bridge and the flat one, stepping stones, lilies, the koi, banners, low garden walls, a bench, steps cut into a way. Each draws itself into the shape it is given, in that shape's frame.
public static class CastleSmall
{
    public static void Lantern(CastleShape s, Vector3 foot, float degrees, List<(Vector3, float)> lamps)
    {
        s.Frame(foot, degrees);
        var c = CastleColours.Granite * 0.92f;
        s.Tube(new[] { V(0f, -0.3f, 0f), V(0f, 0.12f, 0f) }, new[] { 0.34f, 0.3f }, 6, CastleStuff.Rock, c, true);
        s.Tube(new[] { V(0f, 0.12f, 0f), V(0f, 0.5f, 0f), V(0f, 0.95f, 0f) }, new[] { 0.135f, 0.125f, 0.135f }, 8, CastleStuff.Rock, c);
        s.Tube(new[] { V(0f, 0.95f, 0f), V(0f, 1.08f, 0f) }, new[] { 0.2f, 0.3f }, 6, CastleStuff.Rock, c, true);
        s.Tube(new[] { V(0f, 1.08f, 0f), V(0f, 1.4f, 0f) }, new[] { 0.18f, 0.18f }, 6, CastleStuff.Paper, CastleColours.Paper);
        s.Tube(new[] { V(0f, 1.4f, 0f), V(0f, 1.46f, 0f), V(0f, 1.66f, 0f), V(0f, 1.8f, 0f), V(0f, 1.95f, 0f) }, new[] { 0.42f, 0.44f, 0.15f, 0.1f, 0.02f }, 6, CastleStuff.Rock, c, true);
        s.Solid(-0.28f, 0.28f, -0.3f, 1.8f, -0.28f, 0.28f);
        lamps.Add((s.World(V(0f, 1.25f, 0f)), 6.5f));
    }

    public static void Arch(CastleShape s, Vector3 from, Vector3 to, float half, float rise)
    {
        var d = to - from;
        float l = new Vector2(d.x, d.z).magnitude;
        s.Frame(from, Mathf.Atan2(d.z, d.x) * Mathf.Rad2Deg);
        const int Many = 14;
        float High(float t) => (to.y - from.y) * t + rise * Mathf.Sin(Mathf.PI * t);
        Color red = CastleColours.Red;
        for (int k = 0; k < Many; k++)
        {
            float a = k / (float)Many, b = (k + 1f) / Many;
            s.Quad(V(a * l, High(a), -half), V(b * l, High(b), -half), V(b * l, High(b), half), V(a * l, High(a), half), CastleStuff.Boards, CastleColours.Red * 0.86f, Vector3.up);
            s.Quad(V(a * l, High(a) - 0.16f, -half), V(b * l, High(b) - 0.16f, -half), V(b * l, High(b) - 0.16f, half), V(a * l, High(a) - 0.16f, half), CastleStuff.Wood, red * 0.6f, Vector3.down);
            foreach (float z in new[] { -half, half }) s.Quad(V(a * l, High(a) - 0.3f, z), V(b * l, High(b) - 0.3f, z), V(b * l, High(b) + 0.05f, z), V(a * l, High(a) + 0.05f, z), CastleStuff.Lacquer, red, V(0f, 0f, z));
            var step = s.Solid(a * l, b * l, High(a) - 0.5f, High(a), -half, half, High(b) - High(a));
            step.low = from.y + Mathf.Min(High(a), High(b)) - 0.35f;
        }
        foreach (float z in new[] { -half + 0.06f, half - 0.06f })
        {
            var top = new Vector3[Many + 1];
            var mid = new Vector3[Many + 1];
            var thick = new float[Many + 1];
            for (int k = 0; k <= Many; k++)
            {
                float t = k / (float)Many;
                top[k] = V(t * l, High(t) + 0.86f, z);
                mid[k] = V(t * l, High(t) + 0.45f, z);
                thick[k] = 0.055f;
            }
            s.Tube(top, thick, 6, CastleStuff.Lacquer, red);
            s.Tube(mid, thick, 4, CastleStuff.Lacquer, red);
            for (int k = 0; k <= Many; k += 2)
            {
                bool end = k == 0 || k == Many;
                float t = k / (float)Many, r = end ? 0.105f : 0.06f, y = High(t);
                s.Tube(new[] { V(t * l, y - 0.3f, z), V(t * l, y + (end ? 1.02f : 0.9f), z) }, new[] { r, r }, end ? 8 : 5, CastleStuff.Lacquer, red, true);
                if (end) s.Tube(new[] { V(t * l, y + 1.02f, z), V(t * l, y + 1.08f, z), V(t * l, y + 1.16f, z), V(t * l, y + 1.3f, z) }, new[] { 0.12f, 0.13f, 0.12f, 0.02f }, 8, CastleStuff.Bronze, CastleColours.Dark);
            }
            for (int k = 0; k < Many; k++) s.Solid(k * l / Many, (k + 1) * l / Many, Mathf.Min(High(k / (float)Many), High((k + 1f) / Many)) - 0.1f, High((k + 0.5f) / Many) + 0.86f, z - 0.05f, z + 0.05f);
        }
        foreach (float t in new[] { 0.3f, 0.7f })
            foreach (float z in new[] { -half + 0.1f, half - 0.1f }) s.Tube(new[] { V(t * l, -3f, z * 1.12f), V(t * l, High(t) - 0.2f, z) }, new[] { 0.1f, 0.09f }, 7, CastleStuff.Lacquer, red * 0.9f);
    }

    public static void Planks(CastleShape s, Vector3 from, Vector3 to, float half)
    {
        var d = to - from;
        float l = new Vector2(d.x, d.z).magnitude, rise = d.y;
        s.Frame(from, Mathf.Atan2(d.z, d.x) * Mathf.Rad2Deg);
        void Beam(float low, float high, float z0, float z1, CastleStuff stuff, Color c)
        {
            s.Quad(V(0f, high, z0), V(l, high + rise, z0), V(l, high + rise, z1), V(0f, high, z1), stuff, c, Vector3.up);
            s.Quad(V(0f, low, z0), V(l, low + rise, z0), V(l, low + rise, z1), V(0f, low, z1), stuff, c * 0.8f, Vector3.down);
            foreach (float z in new[] { z0, z1 }) s.Quad(V(0f, low, z), V(l, low + rise, z), V(l, high + rise, z), V(0f, high, z), stuff, c, V(0f, 0f, z - (z0 + z1) * 0.5f));
            foreach (float x in new[] { 0f, l }) s.Quad(V(x, low + rise * x / l, z0), V(x, low + rise * x / l, z1), V(x, high + rise * x / l, z1), V(x, high + rise * x / l, z0), stuff, c, V(x - l * 0.5f, 0f, 0f));
        }
        Beam(-0.2f, 0.03f, -half, half, CastleStuff.Boards, CastleColours.Pale);
        s.Solid(0f, l, -0.4f, 0.03f, -half, half, rise);
        foreach (float z in new[] { -half + 0.08f, half - 0.08f })
        {
            Beam(0.03f, 0.17f, z - 0.08f, z + 0.08f, CastleStuff.Wood, CastleColours.Cedar);
            Beam(-0.45f, -0.2f, z - 0.12f, z + 0.12f, CastleStuff.Wood, CastleColours.Cedar);
        }
        foreach (float x in new[] { 0f, l }) s.Box(x - 0.5f, x + 0.5f, -1.4f + rise * x / l, -0.12f + rise * x / l, -half - 0.25f, half + 0.25f, CastleStuff.Stone, CastleColours.Granite, Sides.All, false);
    }

    public static void Boulder(CastleShape s, Vector3 at, Vector3 size, int seed, Color c, bool firm = true, bool fine = false)
    {
        int round = fine ? 10 : 7, high = fine ? 6 : 4;
        s.Frame(at, Seeded.Unit(CastleIsleRock.Seed, seed, 181) * 360f);
        float turned = Seeded.Unit(CastleIsleRock.Seed, seed, 182) * 6.28f, tilt = 0.5f * Seeded.Unit(CastleIsleRock.Seed, seed, 184);
        Vector3 P(float a, float b)
        {
            var n = V(Mathf.Cos(a) * Mathf.Cos(b), Mathf.Sin(b), Mathf.Sin(a) * Mathf.Cos(b));
            float r = 1f;
            for (int k = 0; k < 5; k++)
            {
                float w = k * 2.39996f + turned, up = 0.75f - 0.33f * k + tilt;
                var cut = V(Mathf.Cos(w), up, Mathf.Sin(w)).normalized;
                float to = Vector3.Dot(n, cut), flat = 0.72f + 0.2f * Seeded.Unit(CastleIsleRock.Seed, seed * 7 + k, 186);
                if (to > flat) r = Mathf.Min(r, Mathf.Lerp(1f, flat / to, 0.85f));
            }
            return V(n.x * size.x, n.y * size.y, n.z * size.z) * r;
        }
        int first = s.at.Count;
        for (int j = 0; j <= high; j++)
            for (int i = 0; i <= round; i++)
            {
                float a = i * 2f * Mathf.PI / round, b = Mathf.Lerp(-0.7f, 0.5f * Mathf.PI, j / (float)high);
                Vector3 p = P(a, b), n = Vector3.Cross(P(a, Mathf.Min(b + 0.12f, 1.5f)) - P(a, Mathf.Min(b, 1.38f) - 0.12f), P(a + 0.12f, Mathf.Min(b, 1.4f)) - P(a - 0.12f, Mathf.Min(b, 1.4f)));
                if (Vector3.Dot(n, p) < 0f) n = -n;
                if (j == high) n = V(0.1f * Mathf.Sin(turned), 1f, 0.1f * Mathf.Cos(turned));
                s.Corner(p, n, new Vector2(p.x + p.z * 0.6f, p.y + p.z * 0.5f), CastleStuff.Rock, c);
            }
        for (int j = 0; j < high; j++)
            for (int i = 0; i < round; i++)
            {
                int p = first + j * (round + 1) + i;
                s.Tri(p, p + 1, p + round + 2);
                if (j + 1 < high) s.Tri(p, p + round + 2, p + round + 1);
            }
        if (firm) s.Solid(-size.x * 0.72f, size.x * 0.72f, -size.y, size.y * 0.85f, -size.z * 0.72f, size.z * 0.72f);
    }

    public static void Stepping(CastleShape s, Vector3 at, float r, int seed)
    {
        s.Frame(at, Seeded.Unit(CastleIsleRock.Seed, seed, 185) * 360f);
        var ring = new Vector3[9];
        for (int k = 0; k < 9; k++) ring[k] = V(Mathf.Cos(k * Mathf.PI / 4.5f), 0f, Mathf.Sin(k * Mathf.PI / 4.5f)) * (r * (0.88f + 0.2f * Seeded.Unit(CastleIsleRock.Seed, seed * 11 + k, 187)));
        var c = CastleColours.Granite * 0.95f;
        for (int k = 0; k < 9; k++)
        {
            Vector3 a = ring[k], b = ring[(k + 1) % 9];
            s.Triangle(V(0f, 0f, 0f), a, b, CastleStuff.Rock, c, Vector3.up);
            s.Quad(a - V(0f, 1.8f, 0f), b - V(0f, 1.8f, 0f), b, a, CastleStuff.Rock, c * 0.85f, a + b);
        }
        s.Solid(-r * 0.86f, r * 0.86f, -1.8f, 0f, -r * 0.86f, r * 0.86f);
    }

    public static void Banner(CastleShape s, Vector3 foot, float degrees, float high = 5.4f)
    {
        s.Frame(foot, degrees);
        s.Post(0f, 0f, -0.3f, high, 0.055f, CastleStuff.Wood, CastleColours.Dark, 6, 0.04f, true);
        s.Tube(new[] { V(0f, high - 0.35f, 0f), V(0.95f, high - 0.35f, 0f) }, new[] { 0.022f, 0.022f }, 4, CastleStuff.Wood, CastleColours.Dark);
        s.Tube(new[] { V(0f, high, 0f), V(0f, high + 0.12f, 0f), V(0f, high + 0.24f, 0f) }, new[] { 0.05f, 0.09f, 0.01f }, 6, CastleStuff.Gold, CastleColours.Gold);
        const int Many = 5;
        float low = high - 4.1f, top = high - 0.38f;
        for (int k = 0; k < Many; k++)
        {
            float a = k / (float)Many, b = (k + 1f) / Many, ya = Mathf.Lerp(low, top, a), yb = Mathf.Lerp(low, top, b), za = 0.12f * Mathf.Sin(a * 5f), zb = 0.12f * Mathf.Sin(b * 5f);
            s.Placed(V(0.06f, ya, za), V(0.9f, ya, za * 1.7f), V(0.9f, yb, zb * 1.7f), V(0.06f, yb, zb), new CastleShape.Rect(0f, a, 1f, b - a), CastleStuff.Cloth, CastleColours.Banner, Vector3.back);
        }
    }

    public static void Hanging(CastleShape s, Vector3 at, List<(Vector3, float)> lamps, float r = 0.24f)
    {
        s.Frame(at);
        s.Tube(new[] { V(0f, 0.3f, 0f), V(0f, 0f, 0f) }, new[] { 0.012f, 0.012f }, 3, CastleStuff.Wood, CastleColours.Dark);
        s.Tube(new[] { V(0f, 0f, 0f), V(0f, -0.05f, 0f), V(0f, -0.2f, 0f), V(0f, -0.42f, 0f), V(0f, -0.58f, 0f), V(0f, -0.63f, 0f) }, new[] { r * 0.5f, r * 0.62f, r, r, r * 0.62f, r * 0.5f }, 9, CastleStuff.Paper, new Color(0.95f, 0.72f, 0.55f), true);
        lamps?.Add((at + V(0f, -0.35f, 0f), 6f));
    }

    public static void Bench(CastleShape s, Vector3 at, float degrees)
    {
        s.Frame(at, degrees);
        s.Box(-1f, 1f, 0.36f, 0.44f, -0.3f, 0.3f, CastleStuff.Cloth, CastleColours.Banner, Sides.All);
        foreach (float x in new[] { -0.8f, 0.8f }) s.Box(x - 0.05f, x + 0.05f, -0.1f, 0.36f, -0.24f, 0.24f, CastleStuff.Wood, CastleColours.Cedar, Sides.Round, false);
    }

    public static void GardenWall(CastleShape s, Vector3 from, Vector3 to, float high = 1.75f)
    {
        var d = to - from;
        float l = new Vector2(d.x, d.z).magnitude;
        int n = Mathf.Max(1, Mathf.CeilToInt(l / 5f));
        for (int k = 0; k < n; k++)
        {
            Vector3 a = Vector3.Lerp(from, to, k / (float)n), b = Vector3.Lerp(from, to, (k + 1f) / n);
            float y = Mathf.Min(a.y, b.y), w = l / n;
            s.Frame(new Vector3(a.x, Mathf.Max(a.y, b.y), a.z), Mathf.Atan2(d.z, d.x) * Mathf.Rad2Deg);
            float under = y - Mathf.Max(a.y, b.y) - 0.5f;
            s.fitted = 1.8f;
            s.Box(0f, w, under, 0.42f, -0.26f, 0.26f, CastleStuff.Stone, CastleColours.Granite, Sides.Round | Sides.Top);
            s.fitted = 1f;
            s.Box(0f, w, 0.42f, high, -0.17f, 0.17f, CastleStuff.Plaster, CastleColours.Lime, Sides.Round);
            foreach (int e in new[] { -1, 1 })
            {
                s.Quad(V(-0.05f, high - 0.04f, e * 0.48f), V(w + 0.05f, high - 0.04f, e * 0.48f), V(w + 0.05f, high + 0.27f, 0f), V(-0.05f, high + 0.27f, 0f), CastleStuff.Tile, CastleColours.Slate, V(0f, 1f, e));
                s.Quad(V(-0.05f, high - 0.12f, e * 0.48f), V(w + 0.05f, high - 0.12f, e * 0.48f), V(w + 0.05f, high - 0.04f, e * 0.48f), V(-0.05f, high - 0.04f, e * 0.48f), CastleStuff.Edge, CastleColours.Slate, V(0f, 0f, e));
            }
            s.Box(-0.05f, w + 0.05f, high + 0.22f, high + 0.38f, -0.09f, 0.09f, CastleStuff.Ridge, CastleColours.Ridge, Sides.Lid, false);
        }
    }

    public static void Steps(CastleShape s, CastleIsleWay w, System.Func<int, bool> barred)
    {
        for (int k = 2; k < w.at.Length - 2; k++)
        {
            float grade = (w.high[k + 1] - w.high[k - 1]) / (w.at[k + 1] - w.at[k - 1]).magnitude;
            if (Mathf.Abs(grade) < 0.17f || barred(k)) continue;
            int many = Mathf.Abs(grade) > 0.24f ? 2 : 1;
            for (int j = 0; j < many; j++)
            {
                float at = k + j / (float)many;
                Vector2 mid = Vector2.Lerp(w.at[k], w.at[k + 1], at - k), l = w.Left(k) * (w.half - 0.06f);
                s.Frame(new Vector3(mid.x, w.HighAt(at) + 0.045f, mid.y), Mathf.Atan2(l.y, l.x) * Mathf.Rad2Deg);
                float half = l.magnitude;
                s.Box(-half, half, -0.26f, 0f, -0.11f, 0.11f, CastleStuff.Rock, CastleColours.Granite * (0.86f + 0.2f * Seeded.Unit(CastleIsleRock.Seed, k * 3 + j, 191)), Sides.Lid, false);
            }
        }
    }
}
