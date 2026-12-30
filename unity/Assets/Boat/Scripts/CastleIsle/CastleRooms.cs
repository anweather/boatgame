using System.Collections.Generic;
using UnityEngine;
using static CastleShape;

// What stands in the castle's rooms (#1823): painted folding screens, an alcove with a hanging scroll and a vase, suits of armour on their stands with a sword before them, racks of spears, tea things on a low table, cushions, chests, standing paper lamps. Laid in the keep storey by storey, always beside a wall and never in a walking line.
public static class CastleRooms
{
    static readonly Color dark = CastleColours.Dark, cedar = CastleColours.Cedar;

    public static void Scroll(CastleShape s, Vector3 at, bool onEast)
    {
        float w = 0.26f, h = 1.05f;
        Vector3 l = onEast ? V(0f, 0f, 1f) : V(1f, 0f, 0f), n = onEast ? V(-1f, 0f, 0f) : V(0f, 0f, -1f);
        s.Quad(at - l * w, at + l * w, at + l * w + V(0f, h, 0f), at - l * w + V(0f, h, 0f), CastleIsleStuff.Plaster, CastleColours.Paper, n);
        s.Quad(at - l * w * 0.75f + V(0f, 0.2f, 0f) + n * 0.01f, at + l * w * 0.75f + V(0f, 0.2f, 0f) + n * 0.01f, at + l * w * 0.75f + V(0f, 0.85f, 0f) + n * 0.01f, at - l * w * 0.75f + V(0f, 0.85f, 0f) + n * 0.01f, CastleIsleStuff.Painted, Color.white, n);
        foreach (float y in new[] { 0f, h }) s.Tube(new[] { at - l * (w + 0.05f) + V(0f, y, 0f), at + l * (w + 0.05f) + V(0f, y, 0f) }, new[] { 0.02f, 0.02f }, 5, CastleIsleStuff.Wood, dark, true);
    }

    public static void Alcove(CastleShape s, float x, float z, float floor, bool wide)
    {
        float w = wide ? 2.4f : 1.7f;
        s.Box(x - w, x, floor, floor + 0.16f, z - 0.8f, z, CastleIsleStuff.Wood, cedar, Sides.Lid);
        s.Box(x - w - 0.09f, x - w + 0.03f, floor, floor + 2.5f, z - 0.82f, z - 0.7f, CastleIsleStuff.Wood, dark, Sides.Round);
        Scroll(s, V(x - w * 0.5f, floor + 0.75f, z - 0.02f), false);
        s.Tube(new[] { V(x - w * 0.5f, floor + 0.16f, z - 0.42f), V(x - w * 0.5f, floor + 0.3f, z - 0.42f), V(x - w * 0.5f, floor + 0.46f, z - 0.42f), V(x - w * 0.5f, floor + 0.56f, z - 0.42f) }, new[] { 0.07f, 0.13f, 0.09f, 0.05f }, 9, CastleIsleStuff.Bronze, new Color(0.36f, 0.46f, 0.44f));
        for (int k = 0; k < 4; k++) s.Tube(new[] { V(x - w * 0.5f, floor + 0.5f, z - 0.42f), V(x - w * 0.5f + 0.12f * (k - 1.5f), floor + 0.95f + 0.1f * (k % 2), z - 0.46f) }, new[] { 0.01f, 0.004f }, 3, CastleIsleStuff.Wood, new Color(0.35f, 0.2f, 0.2f));
        for (int k = 0; k < 9; k++) s.Box(x - w * 0.5f + 0.3f * (CastleHash(k) - 0.5f), x - w * 0.5f + 0.3f * (CastleHash(k) - 0.5f) + 0.06f, floor + 0.7f + 0.035f * k, floor + 0.75f + 0.035f * k, z - 0.48f, z - 0.42f, CastleIsleStuff.Plaster, new Color(0.95f, 0.72f, 0.76f), Sides.All, false);
    }

    static float CastleHash(int k) => Seeded.Unit(CastleIsleRock.Seed, k, 211);

    public static void Screen(CastleShape s, Vector3 at, float along, int leaves = 6)
    {
        const float Wide = 0.62f, High = 1.55f;
        float c = Mathf.Cos(along * Mathf.Deg2Rad), d = Mathf.Sin(along * Mathf.Deg2Rad);
        Vector3 P(float u, float v, float y) => at + V(u * c - v * d, y, u * d + v * c);
        for (int k = 0; k < leaves; k++)
        {
            float u0 = k * Wide * 0.94f, u1 = u0 + Wide * 0.94f, v0 = k % 2 == 0 ? 0f : 0.2f, v1 = 0.2f - v0;
            var look = V(d, 0f, -c);
            foreach (int e in new[] { 1, -1 }) s.Placed(P(u0, v0 - e * 0.015f, 0.03f), P(u1, v1 - e * 0.015f, 0.03f), P(u1, v1 - e * 0.015f, High), P(u0, v0 - e * 0.015f, High), new CastleShape.Rect(k * Wide, 0.05f, Wide, High), CastleIsleStuff.Painted, Color.white, look * e);
            foreach (float y in new[] { 0.03f, High }) s.Tube(new[] { P(u0, v0, y), P(u1, v1, y) }, new[] { 0.025f, 0.025f }, 4, CastleIsleStuff.Lacquer, dark);
            s.Tube(new[] { P(u0, v0, 0f), P(u0, v0, High) }, new[] { 0.025f, 0.025f }, 4, CastleIsleStuff.Lacquer, dark);
        }
        float l = leaves * Wide * 0.94f;
        Vector3 mid = s.World(P(l * 0.5f, 0.1f, 0f)), end = s.World(P(l, 0.1f, 0f)) - s.World(P(0f, 0.1f, 0f));
        s.solids.Add(new CastleSolid { x = mid.x, z = mid.z, halfX = l * 0.5f, halfZ = 0.14f, cos = end.x / l, sin = end.z / l, low = mid.y, high = mid.y + High });
    }

    public static void Armour(CastleShape s, Vector3 at, float degrees)
    {
        float c = Mathf.Cos(degrees * Mathf.Deg2Rad), d = Mathf.Sin(degrees * Mathf.Deg2Rad);
        Vector3 P(float x, float y, float z) => at + V(x * c - z * d, y, x * d + z * c);
        Color red = CastleColours.RedDeep, black = new(0.13f, 0.13f, 0.15f), gold = CastleColours.Gold;
        s.Box(at.x - 0.38f, at.x + 0.38f, at.y, at.y + 0.42f, at.z - 0.34f, at.z + 0.34f, CastleIsleStuff.Lacquer, black);
        s.solids[^1].high += 1.1f;
        foreach (float x in new[] { -0.15f, 0.15f }) s.Tube(new[] { P(x, 0.42f, -0.12f), P(x, 0.75f, -0.16f) }, new[] { 0.075f, 0.09f }, 7, CastleIsleStuff.Lacquer, black);
        for (int k = 0; k < 4; k++) s.Tube(new[] { P(0f, 0.72f + k * 0.075f, 0f), P(0f, 0.80f + k * 0.075f, 0f) }, new[] { 0.31f - k * 0.022f, 0.29f - k * 0.022f }, 9, CastleIsleStuff.Lacquer, k % 2 == 0 ? red : black);
        s.Tube(new[] { P(0f, 1.0f, 0f), P(0f, 1.2f, 0f), P(0f, 1.42f, 0f), P(0f, 1.48f, 0f) }, new[] { 0.22f, 0.25f, 0.2f, 0.1f }, 9, CastleIsleStuff.Lacquer, black, true);
        foreach (int e in new[] { -1, 1 })
        {
            for (int k = 0; k < 4; k++) s.Quad(P(e * 0.24f, 1.36f - k * 0.09f, -0.14f), P(e * 0.24f, 1.36f - k * 0.09f, 0.14f), P(e * (0.34f + 0.012f * k), 1.27f - k * 0.09f, 0.15f), P(e * (0.34f + 0.012f * k), 1.27f - k * 0.09f, -0.15f), CastleIsleStuff.Lacquer, k % 2 == 0 ? red : black, P(e, 0.2f, 0f) - at);
            s.Tube(new[] { P(e * 0.28f, 1.25f, 0f), P(e * 0.33f, 1f, -0.06f), P(e * 0.2f, 0.86f, -0.24f) }, new[] { 0.065f, 0.06f, 0.05f }, 6, CastleIsleStuff.Lacquer, black);
            s.Triangle(P(e * 0.03f, 1.82f, -0.13f), P(e * 0.1f, 1.84f, -0.12f), P(e * 0.2f, 2.14f, -0.15f), CastleIsleStuff.Gold, gold, P(0f, 0f, -1f) - at);
        }
        s.Tube(new[] { P(0f, 1.5f, 0f), P(0f, 1.66f, 0f), P(0f, 1.8f, 0f), P(0f, 1.88f, 0f) }, new[] { 0.21f, 0.155f, 0.13f, 0.03f }, 10, CastleIsleStuff.Lacquer, black, true);
        s.Quad(P(-0.1f, 1.5f, -0.12f), P(0.1f, 1.5f, -0.12f), P(0.08f, 1.65f, -0.15f), P(-0.08f, 1.65f, -0.15f), CastleIsleStuff.Lacquer, red, P(0f, 0f, -1f) - at);
    }

    public static void Spears(CastleShape s, Vector3 at, bool alongX, int many)
    {
        float l = many * 0.16f;
        Vector3 P(float u, float y, float v) => at + (alongX ? V(u, y, v) : V(v, y, u));
        foreach (float y in new[] { 0.5f, 1.5f }) s.Tube(new[] { P(-l * 0.5f - 0.1f, y, 0f), P(l * 0.5f + 0.1f, y, 0f) }, new[] { 0.03f, 0.03f }, 5, CastleIsleStuff.Wood, dark, true);
        for (int k = 0; k < many; k++)
        {
            float u = (k + 0.5f) * 0.16f - l * 0.5f;
            s.Tube(new[] { P(u, 0f, -0.08f), P(u, 2.5f, 0.02f) }, new[] { 0.018f, 0.016f }, 4, CastleIsleStuff.Wood, k % 3 == 0 ? CastleColours.RedDeep : cedar);
            s.Tube(new[] { P(u, 2.5f, 0.02f), P(u, 2.62f, 0.02f), P(u, 2.86f, 0.03f) }, new[] { 0.014f, 0.032f, 0.002f }, 4, CastleIsleStuff.Bronze, new Color(0.7f, 0.72f, 0.74f));
        }
    }

    public static void Lamp(CastleShape s, Vector3 at, List<(Vector3, float)> lamps)
    {
        s.Box(at.x - 0.16f, at.x + 0.16f, at.y, at.y + 0.04f, at.z - 0.16f, at.z + 0.16f, CastleIsleStuff.Wood, dark, Sides.Lid, false);
        s.Box(at.x - 0.13f, at.x + 0.13f, at.y + 0.12f, at.y + 0.72f, at.z - 0.13f, at.z + 0.13f, CastleIsleStuff.Paper, CastleColours.Paper, Sides.All, false);
        foreach (var (x, z) in new[] { (-0.14f, -0.14f), (0.14f, -0.14f), (0.14f, 0.14f), (-0.14f, 0.14f) }) s.Tube(new[] { at + V(x, 0f, z), at + V(x, 0.78f, z) }, new[] { 0.013f, 0.013f }, 4, CastleIsleStuff.Wood, dark);
        s.Solid(at.x - 0.15f, at.x + 0.15f, at.y, at.y + 0.75f, at.z - 0.15f, at.z + 0.15f);
        lamps.Add((s.World(at + V(0f, 0.6f, 0f)), 6f));
    }

    public static void TeaTable(CastleShape s, Vector3 at)
    {
        s.Box(at.x - 0.75f, at.x + 0.75f, at.y + 0.26f, at.y + 0.33f, at.z - 0.45f, at.z + 0.45f, CastleIsleStuff.Lacquer, new Color(0.22f, 0.09f, 0.07f));
        foreach (var (x, z) in new[] { (-0.65f, -0.36f), (0.65f, -0.36f), (0.65f, 0.36f), (-0.65f, 0.36f) }) s.Box(at.x + x - 0.04f, at.x + x + 0.04f, at.y, at.y + 0.26f, at.z + z - 0.04f, at.z + z + 0.04f, CastleIsleStuff.Wood, dark, Sides.Round, false);
        s.Tube(new[] { at + V(0f, 0.33f, 0f), at + V(0f, 0.4f, 0f), at + V(0f, 0.47f, 0f), at + V(0f, 0.5f, 0f) }, new[] { 0.06f, 0.1f, 0.07f, 0.02f }, 9, CastleIsleStuff.Bronze, new Color(0.25f, 0.24f, 0.23f), true);
        foreach (var (x, z) in new[] { (-0.4f, -0.2f), (0.4f, 0.2f), (-0.35f, 0.22f) }) s.Tube(new[] { at + V(x, 0.33f, z), at + V(x, 0.37f, z), at + V(x, 0.42f, z) }, new[] { 0.025f, 0.045f, 0.05f }, 8, CastleIsleStuff.Bronze, new Color(0.55f, 0.58f, 0.52f));
        foreach (var (x, z) in new[] { (-0.35f, -0.85f), (0.4f, -0.85f), (-0.35f, 0.85f), (0.4f, 0.85f) }) s.Box(at.x + x - 0.28f, at.x + x + 0.28f, at.y, at.y + 0.07f, at.z + z - 0.28f, at.z + z + 0.28f, CastleIsleStuff.Cloth, CastleColours.Banner * 0.8f, Sides.Lid, false);
    }

    public static void Chest(CastleShape s, Vector3 at, float half = 0.6f)
    {
        s.Box(at.x - half, at.x + half, at.y, at.y + 0.85f, at.z - 0.28f, at.z + 0.28f, CastleIsleStuff.Wood, new Color(0.38f, 0.20f, 0.12f), Sides.Lid);
        foreach (float y in new[] { 0.28f, 0.57f }) s.Box(at.x - half - 0.01f, at.x + half + 0.01f, at.y + y - 0.012f, at.y + y + 0.012f, at.z - 0.29f, at.z + 0.29f, CastleIsleStuff.Bronze, new Color(0.15f, 0.14f, 0.13f), Sides.Round, false);
        foreach (float x in new[] { -half * 0.5f, half * 0.5f }) s.Box(at.x + x - 0.06f, at.x + x + 0.06f, at.y + 0.4f, at.y + 0.46f, at.z - 0.31f, at.z - 0.28f, CastleIsleStuff.Gold, CastleColours.Gold, Sides.All, false);
    }

    public static void Furnish(CastleShape s, List<(Vector3, float)> lamps)
    {
        for (int l = 0; l < 4; l++)
        {
            float a = CastleKeep.HalfA[l] - 0.45f, b = CastleKeep.HalfB[l] - 0.45f, y = CastleKeep.Floor(l);
            if (l < 3)
                foreach (var (x, z) in new[] { (-a + 0.5f, -b + 0.5f), (a - 0.5f, -b + 0.5f), (a - 0.5f, b - 0.5f), (-a + 0.5f, b - 0.5f) }) Lamp(s, V(x, y, z), lamps);
            if (l == 0)
            {
                Armour(s, V(a - 0.6f, y, -2.6f), 270f);
                Armour(s, V(a - 0.6f, y, 0f), 270f);
                Armour(s, V(a - 0.6f, y, 2.6f), 270f);
                Spears(s, V(-3.2f, y, -b + 0.25f), true, 12);
                Spears(s, V(3.2f, y, -b + 0.25f), true, 12);
                Chest(s, V(-4.6f, y, b - 0.4f), 0.8f);
                Chest(s, V(4.8f, y, b - 0.4f), 0.8f);
            }
            if (l == 1)
            {
                Screen(s, V(a - 0.75f, y, -1.8f), 90f);
                TeaTable(s, V(a - 2.5f, y, 0f));
                Alcove(s, a, b, y, true);
                Chest(s, V(-3f, y, -b + 0.4f));
                Screen(s, V(-a + 0.75f, y, 1.8f), 270f);
            }
            if (l == 2)
            {
                Screen(s, V(a - 0.6f, y, -1.8f), 90f);
                Armour(s, V(-a + 0.6f, y, 0f), 90f);
                Chest(s, V(3.4f, y, -b + 0.4f), 0.7f);
            }
            if (l == 3)
            {
                Lamp(s, V(-a + 0.45f, y, -b + 0.45f), lamps);
                Lamp(s, V(a - 0.45f, y, -b + 0.45f), lamps);
                foreach (float x in new[] { -1.1f, 1.1f }) s.Box(x - 0.3f, x + 0.3f, y, y + 0.07f, -1.7f, -1.1f, CastleIsleStuff.Cloth, CastleColours.Banner * 0.8f, Sides.Lid, false);
            }
        }
    }
}
