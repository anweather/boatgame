using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The queen cap's hall from inside (docs/design/studies/city-from-ground/quarters/cap/inside/; the guide docs/design/cities/cap/architecture.md, people.md): the room in the oldest cap's foot where the town meets, settles its quarrels and keeps the count of the rings. Her own gills hang over it in one great vault, springing from the tuff pillar at its heart; the moss climbs the walls, thickest and brightest at the floor; what drips from the gills falls into a still round pool before the pillar; the count is a ring of small stones laid round the pool, a stone a ring of caps ever found; two steps of shelf-fungus seats go round under the walls, broken by an aisle either side; two low seats face one another across the pool for those who have quarrelled, and the keeper's between them.
public static class CapQueenHall
{
    const float Front = -Mathf.PI * 0.5f, Round = 2f * Mathf.PI;
    const string Flesh = CapGrowth.Flesh, Shelf = CapGrowth.Shelf, Puff = CapGrowth.Puff, Moss = CapGrowth.Moss, Tuff = CapGrowth.Tuff, Lilac = CapGrowth.Lilac, Dye = CapGrowth.Dye, Lantern = CapGrowth.Lantern;

    public const float Springs = 9.4f, Crown = 13.6f, PoolRound = 1.55f, SeatsIn = 2.35f, PillarBack = 3.1f;
    public const int Rings = 214;

    static Vector3 Way(float a) => new(Mathf.Cos(a), 0f, Mathf.Sin(a));

    static Vector3 Heart(WallForm w) => w.at + new Vector3(0f, CapLandingKit.FloorTop, 0f);

    static float Reach(WallForm w, float a, float y)
    {
        var p = CapGrowth.OnWall(w, a, y, -w.thick);
        return new Vector2(p.x - w.at.x, p.z - w.at.z).magnitude;
    }

    static float Off(float a, float from) => Mathf.Abs(Mathf.DeltaAngle(a * Mathf.Rad2Deg, from * Mathf.Rad2Deg));

    static bool Aisle(float a) => Off(a, Front) < 24f || Off(a, 0.12f) < 5f || Off(a, Mathf.PI - 0.12f) < 5f || Off(a, Mathf.PI * 0.5f) < 5f;

    public static List<KitRoom> Clear(WallForm w, float front)
    {
        var m = Heart(w);
        float top = m.y + 3.2f, wide = 5.2f, near = PoolRound + 0.75f;
        return new List<KitRoom>
        {
            new(new Vector3(m.x - 1.35f, m.y, front), new Vector3(m.x + 1.35f, top, m.z - near), true),
            new(new Vector3(m.x - 2.3f, m.y, m.z - 7f), new Vector3(m.x + 2.3f, top, m.z - near), true),
            new(new Vector3(m.x - wide, m.y, m.z - 3.2f), new Vector3(m.x - near - 0.5f, top, m.z + 3.2f), true),
            new(new Vector3(m.x + near + 0.5f, m.y, m.z - 3.2f), new Vector3(m.x + wide, top, m.z + 3.2f), true),
            new(new Vector3(m.x - 3f, m.y, m.z + PillarBack + 2f), new Vector3(m.x + 3f, top, m.z + PillarBack + 2.65f), true),
            new(new Vector3(m.x - 5f, m.y, m.z - 3.2f), new Vector3(m.x + 5f, top, m.z - near), true),
            new(new Vector3(m.x - 3.7f, m.y, m.z + 1.5f), new Vector3(m.x - 2.75f, top, m.z + PillarBack + 2.3f), true),
            new(new Vector3(m.x + 2.75f, m.y, m.z + 1.5f), new Vector3(m.x + 3.7f, top, m.z + PillarBack + 2.3f), true),
        };
    }

    public static KitStorey Make(Grown g, KitRecipe r, WallForm w, int seed)
    {
        var m = Heart(w);
        var lit = new KitStorey { lo = m + new Vector3(-11f, -0.05f, -11f), hi = m + new Vector3(11f, 16f, 11f) };
        r.storeys.Add(lit);
        g.within = true;
        Floor(g, w, m, seed);
        Vault(g, w, m, seed);
        Pillar(g, w, m, seed);
        MossWalls(g, lit, w, seed);
        Pool(g, lit, m, seed);
        Count(g, m);
        Seats(g, r, w, m, seed);
        Quarrel(g, r, lit, w, m, seed);
        g.within = false;
        foreach (float s in new[] { -1f, 1f })
        {
            lit.stands.Add(("a seat for one who has quarrelled", m + new Vector3(s * (PoolRound + 1.45f), 0f, -0.15f)));
            lit.stands.Add(("the lower seats", m + new Vector3(s * 5.6f, 0f, -2.6f)));
            lit.stands.Add(("the count", m + new Vector3(s * 1.5f, 0f, -2.5f)));
        }
        lit.stands.Add(("the pool's edge", m + new Vector3(0f, 0f, -PoolRound - 0.75f)));
        lit.stands.Add(("behind the pillar", m + new Vector3(0f, 0f, PillarBack + 2.3f)));
        return lit;
    }

    static void Floor(Grown g, WallForm w, Vector3 m, int seed)
    {
        const int sides = 84, rings = 12;
        g.Sheet(sides, rings, (i, j) =>
        {
            float a = Round * i / sides;
            return m + Way(a) * ((Reach(w, a, 0.05f) + 0.3f) * (1f - j / (float)rings));
        }, (i, j) => j is 0 or 1 ? Tuff : j == 8 ? CapGrowth.WornTuff : CapGrowth.U(seed, i / 3 * 13 + j, 8401) < 0.16f ? Tuff : Lilac + (CapGrowth.U(seed, i / 2 * 7 + j, 8402) < 0.3f ? KitMesh.Worn : ""), true);
    }

    static float VaultUp(float v) => Mathf.Lerp(Crown, Springs, Mathf.Pow(v, 2.1f));

    static void Vault(Grown g, WallForm w, Vector3 m, int seed)
    {
        const int sides = 72, along = 10, blades = 104;
        var p = m + new Vector3(0f, 0f, PillarBack * 0.35f);
        Vector3 On(float a, float v, float drop)
        {
            var edge = CapGrowth.OnWall(w, a, Springs + 0.4f, -w.thick + 0.12f);
            var from = p + Way(a) * 0.55f;
            var q = Vector3.Lerp(from, new Vector3(edge.x, 0f, edge.z), v);
            return new Vector3(q.x, m.y + VaultUp(v) + 0.25f * CapGrowth.Wave(a, seed + 3, 2, 5) * v - drop, q.z);
        }
        g.Sheet(sides, along, (i, j) => On(Round * i / sides, j / (float)along, 0f), (_, _) => CityLooks.CapGill, true);
        for (int k = 0; k < blades; k++)
        {
            float a = Round * (k + 0.3f * (CapGrowth.U(seed, k, 8411) - 0.5f)) / blades, start = k % 4 == 0 ? 0.02f : k % 2 == 0 ? 0.24f : 0.5f, deep = k % 4 == 0 ? 1.05f : 0.75f;
            g.Leaf(10, 1, (i, j) =>
            {
                float t = i / 10f, v = Mathf.Lerp(start, 0.995f, t);
                return On(a + 0.02f * Mathf.Sin(4f * t + k), v, j == 0 ? -0.05f : deep * Mathf.Pow(Mathf.Max(0f, Mathf.Sin(Mathf.PI * Mathf.Clamp01(0.07f + 0.86f * t))), 0.7f));
            }, k % 4 == 0 ? CityLooks.CapRim : k % 2 == 0 ? CityLooks.CapFoot : CityLooks.CapGill);
        }
    }

    static void Pillar(Grown g, WallForm w, Vector3 m, int seed)
    {
        var foot = m + new Vector3(0f, -0.1f, PillarBack);
        var top = m + new Vector3(0f, Crown + 0.2f, PillarBack * 0.35f);
        g.Tube(new[] { foot, foot + new Vector3(0.05f, 0.7f, 0f), foot + new Vector3(0.1f, 2.4f, -0.1f), foot + new Vector3(0f, 5.5f, -0.5f), Vector3.Lerp(foot, top, 0.72f), Vector3.Lerp(foot, top, 0.9f), top }, t => t < 0.12f ? Mathf.Lerp(1.5f, 1.05f, t / 0.12f) : t > 0.75f ? Mathf.Lerp(0.72f, 1.5f, Mathf.Pow((t - 0.75f) / 0.25f, 1.6f)) : Mathf.Lerp(1.05f, 0.72f, (t - 0.12f) / 0.63f), 22, (_, j) => j >= 5 ? Flesh : j % 2 == 0 ? CapGrowth.WornTuff : Tuff, (a, t) => 1f + 0.05f * CapGrowth.Wave(a + 3f * t, seed, 3, 8));
        for (int k = 0; k < 150; k++)
        {
            float a = 0.42f * k, y = 0.55f + 0.0165f * k, round = Mathf.Lerp(1.17f, 1.0f, Mathf.Clamp01(y / 2.6f)) + (y < 0.9f ? 0.12f * (0.9f - y) / 0.4f : 0f);
            var at = foot + new Vector3(0.04f + 0.05f * y / 2.4f, y, -0.04f * y) + Way(a) * round;
            CapGrowth.Boulder(g, at, new Vector3(0.035f, 0.05f, 0.035f), 40f * k, k, k % 12 == 11 ? Dye : k % 3 == 0 ? Moss : Puff);
        }
    }

    static void MossWalls(Grown g, KitStorey lit, WallForm w, int seed)
    {
        for (int k = 0; k < 46; k++)
        {
            float a = Front + 0.3f + (Round - 0.6f) * (k + 0.6f * CapGrowth.U(seed, k, 8421)) / 46f, tall = 1.6f + 6.2f * Mathf.Pow(CapGrowth.U(seed, k, 8422), 1.7f);
            int beads = 7 + (int)(tall * 2.2f);
            for (int b = 0; b < beads; b++)
            {
                float v = b / (float)beads, up = 0.75f + tall * v, at = a + 0.07f * (1f - 0.5f * v) * (CapGrowth.U(seed, k * 60 + b, 8423) - 0.5f), size = Mathf.Lerp(0.34f, 0.09f, v) * (0.6f + 0.7f * CapGrowth.U(seed, k * 60 + b, 8424));
                CapGrowth.Cushion(g, (x, y, proud) => CapGrowth.OnWall(w, at + x / 8f, up + y, -w.thick - proud), size, size * 1.2f, 0.05f + 0.2f * size, seed + k * 60 + b);
            }
            if (k % 4 == 1) lit.small.Add((CapGrowth.OnWall(w, a, 1.7f, -w.thick - 1.3f), 2.8f, Moss));
        }
    }

    static void Pool(Grown g, KitStorey lit, Vector3 m, int seed)
    {
        g.Sheet(44, 5, (i, j) =>
        {
            float a = Round * i / 44f, n = 1f + 0.012f * CapGrowth.Wave(a, seed + 5, 4, 11);
            var (s, y) = new[] { (1.12f, 0f), (1.1f, 0.3f), (1.04f, 0.37f), (0.94f, 0.36f), (0.91f, 0.27f), (0.9f, 0.2f) }[j];
            return m + Way(a) * (PoolRound * s * n) + Vector3.up * y;
        }, (i, j) => j is 1 or 2 && i % 4 == 0 ? Tuff : CapGrowth.WornTuff, true);
        g.Sheet(44, 6, (i, j) => m + Way(Round * i / 44f) * (PoolRound * 0.92f * (1f - j / 6f)) + Vector3.up * (0.285f + 0.004f * Mathf.Sin(9f * j)), (_, _) => CityLooks.MilkPool, true);
        for (int k = 0; k < 3; k++)
        {
            var at = m + Way(2.1f * k + 0.4f) * (0.5f + 0.28f * k) + Vector3.up * 0.29f;
            foreach (float s in new[] { 0.09f, 0.2f }) g.Tube(Enumerable.Range(0, 19).Select(q => at + Way(Round * q / 18f) * s).ToList(), _ => 0.006f, 4, (_, _) => Puff);
        }
        for (int k = 0; k < 5; k++)
        {
            float a = 2.5f + 0.32f * k;
            CapGrowth.Little(g, m + Way(a) * (PoolRound * 1.32f), 0.2f + 0.12f * (k % 3), 0.07f + 0.02f * (k % 2), k + seed);
        }
        lit.small.Add((m + Vector3.up * 1.3f, 1.1f, CityLooks.MilkPool));
    }

    static void Count(Grown g, Vector3 m)
    {
        for (int k = 0; k < Rings; k++)
        {
            float a = Front + 0.32f + 0.0815f * k, d = PoolRound * 1.24f + 0.145f * (k * 0.0815f / Round);
            if (Off(a, Front) < 9f) continue;
            CapGrowth.Boulder(g, m + Way(a) * d + Vector3.up * 0.012f, new Vector3(0.04f, 0.028f + 0.01f * (k % 3), 0.035f), 37f * k, k, k % 50 == 49 ? Dye : k % 10 == 9 ? Puff : Tuff);
        }
    }

    static void Seats(Grown g, KitRecipe r, WallForm w, Vector3 m, int seed)
    {
        const int sides = 120;
        foreach (var (inner, outer, high) in new[] { (SeatsIn, 1.35f, 0.42f), (1.35f, -0.1f, 0.84f) })
        {
            Vector3 On(int i, float d, float y)
            {
                float a = Round * i / sides, n = 0.03f * CapGrowth.Wave(a, seed + 7, 5, 12);
                return m + Way(a) * (Reach(w, a, 0.4f) - d + n) + Vector3.up * y;
            }
            bool Open(int i, int j) => Aisle(Round * (i + 0.5f) / sides);
            g.Sheet(sides, 3, (i, j) => On(i, Mathf.Lerp(inner + 0.06f, outer, j / 3f), high), (i, j) => j == 0 ? Puff : (i / 4 + j) % 2 == 0 ? Shelf : CapGrowth.WornShelf, true, false, Open);
            g.Sheet(sides, 1, (i, j) => On(i, inner + 0.06f - 0.03f * j, high - 0.07f * j), (_, _) => Puff, true, false, Open);
            g.Sheet(sides, 2, (i, j) => On(i, inner - (j == 0 ? 0.03f : j == 1 ? 0.22f : 0.18f), j == 0 ? high - 0.07f : j == 1 ? high - 0.24f : 0f), (_, j) => j == 0 ? CityLooks.CapGill : Tuff, true, false, Open);
            for (int i = 0; i < sides; i++)
            {
                bool open = Open(i, 0), next = Open((i + 1) % sides, 0);
                if (open == next) continue;
                int e = i + 1;
                g.Leaf(3, 1, (k, j) => On(e, Mathf.Lerp(inner - 0.1f, outer, k / 3f), j == 0 ? high - 0.01f : 0f), CapGrowth.WornTuff);
            }
        }
        var c = new CapCraft(g, r, new KitStorey(), null, seed);
        for (int k = 0; k < 34; k++)
        {
            float a = Front + Round * (k + 0.5f) / 34f;
            if (Aisle(a) || Off(a, Front) < 28f) continue;
            float d = Reach(w, a, 0.4f) - (k % 2 == 0 ? SeatsIn - 0.45f : 0.9f), y = k % 2 == 0 ? 0.42f : 0.84f;
            var p = m + Way(a) * d + Vector3.up * y;
            r.rests.Add(new KitRest(p, Mathf.Atan2(-Mathf.Cos(a), -Mathf.Sin(a)) * Mathf.Rad2Deg, RestPose.Seat, 1, "seat"));
            if (CapGrowth.U(seed, k, 8431) < 0.75f) CapGrowth.Boulder(g, p + Vector3.up * 0.03f, new Vector3(0.24f, 0.07f, 0.2f), -a * Mathf.Rad2Deg, k, new[] { Dye, Puff, CityLooks.Linen, Dye + KitMesh.Worn }[k % 4]);
        }
    }

    static void Quarrel(Grown g, KitRecipe r, KitStorey lit, WallForm w, Vector3 m, int seed)
    {
        var c = new CapCraft(g, r, lit, null, seed);
        foreach (float s in new[] { -1f, 1f })
        {
            g.at = m + new Vector3(s * (PoolRound + 0.72f), 0f, -0.15f);
            g.turn = Quaternion.Euler(0f, -90f * s, 0f);
            CapGrowth.Boulder(g, new Vector3(0f, 0.12f, 0f), new Vector3(0.3f, 0.26f, 0.26f), 0f, 4, Tuff);
            CapGrowth.Boulder(g, new Vector3(0f, 0.36f, 0f), new Vector3(0.28f, 0.09f, 0.25f), 0f, 5, s < 0f ? Dye : CityLooks.Woad);
            c.Seat(new Vector3(0f, 0.44f, 0f), 0f);
        }
        g.at = m + new Vector3(0f, 0f, PillarBack - 1.32f);
        g.turn = Quaternion.Euler(0f, 180f, 0f);
        CapGrowth.Boulder(g, new Vector3(0f, 0.1f, 0f), new Vector3(0.46f, 0.3f, 0.3f), 0f, 6, Tuff);
        CapGrowth.Boulder(g, new Vector3(0f, 0.38f, 0.02f), new Vector3(0.4f, 0.09f, 0.26f), 0f, 7, Dye);
        c.Seat(new Vector3(0f, 0.46f, 0f), 0f);
        c.Bowl(new Vector3(0.68f, 0f, 0.05f), 0.17f, 0.16f, Tuff, Puff);
        (g.at, g.turn) = (Vector3.zero, Quaternion.identity);
        var hooks = new[] { (-2.5f, 1.2f, 4.6f), (2.7f, 0.4f, 5.1f), (-3.4f, -2.2f, 5.6f), (3.3f, -2.6f, 4.9f), (-1.2f, -3.4f, 6f), (1.5f, 4.6f, 5.4f), (-3.9f, 3.6f, 5f), (4.2f, 2.9f, 5.8f), (0.4f, -0.4f, 6.6f) };
        for (int k = 0; k < hooks.Length; k++)
        {
            var (x, z, y) = hooks[k];
            float off = new Vector2(x, z).magnitude / 6.2f, up = VaultUp(Mathf.Clamp01(off)) - 0.3f;
            c.Hung(m + new Vector3(x, up, z), up - y, 0.3f + 0.06f * (k % 3));
        }
        for (int k = 0; k < 5; k++) lit.small.Add((m + Way(1.256f * k + 0.5f) * 3.4f + Vector3.up * 7.9f, 2.6f, k % 2 == 0 ? Lantern : Moss));
        lit.lamp = m + new Vector3(0f, 2.6f, -0.4f);
        for (int k = 0; k < 8; k++)
        {
            float a = Mathf.PI * 0.5f + 0.5f * (k - 3.5f);
            var p = m + new Vector3(0f, 0f, PillarBack) + Way(a) * 1.72f;
            CapGrowth.Little(g, p, 0.35f + 0.3f * CapGrowth.U(seed, k, 8441), 0.13f, k + 20, k % 3 == 0 ? Lantern : null);
        }
    }
}
