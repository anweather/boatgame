using System;
using System.Collections.Generic;
using UnityEngine;

// The kinds of building on the crown of the peak (docs/design/studies/city-from-ground/quarters/peak-crown/kinds.md): the swallow's nest, a plastered round house that hangs over the drop from the rim; the tower of dry stone with a room of silvered boards jettied out on top; the loft, a long workshop on struts over nothing; the byre with turf and goats on it; and the watchers' house, a roof on posts with no walls. Each in its plot's frame: x along its front, z in from the door, the floor at nought.
public static class PeakKit
{
    public const string Id = "peak-crown", Nest = "swallow's nest", Tower = "stone tower", Loft = "hanging loft", Byre = "goat byre", Watch = "watchers' house";
    public static readonly string[] Kinds = { Nest, Tower, Loft, Byre, Watch };
    public const float FloorTop = 0.04f, DoorHigh = 1.98f, DoorWide = 0.98f, Storey = 2.62f, Front = 180f;

    static float U(int seed, int k, int salt) => CrownParts.U(seed, k, salt);

    public static KitRecipe Make(SettlementBuilding h, Func<Vector2, float> below = null)
    {
        var role = h.kit switch { Watch => BuildingRole.Great, Loft => BuildingRole.Works, Byre => BuildingRole.PoorHouse, _ => BuildingRole.House };
        var r = new KitRecipe(Id, h.kit, role, h.kit == Watch, h.wide, h.deep, h.seed) { floor = FloorTop };
        var g = new Grown(r);
        var ground = below ?? (_ => -0.4f);
        switch (h.kit)
        {
            case Nest: NestOf(r, g, h); break;
            case Tower: TowerOf(r, g, h, ground); break;
            case Loft: LoftOf(r, g, h); break;
            case Byre: ByreOf(r, g, h, ground); break;
            case Watch: WatchOf(r, g, h, ground); break;
            default: throw new ArgumentException($"the crown of the peak has no kind {h.kit}: one of {string.Join(", ", Kinds)}");
        }
        return r;
    }

    public static string Said(SettlementBuilding h) => h.household.name;

    public static string[] Features(SettlementBuilding h) => new[] { h.household.use, h.kit, U(h.seed, 1, 9301) < 0.5f ? "no perch" : "a perch", h.wide > 6.2f ? "wide" : "narrow" };

    static void Entered(KitRecipe r, float middle, float face, float thick, float back, float half)
    {
        r.Door(middle, DoorWide, DoorHigh, face, FloorTop);
        r.Threshold(new Vector3(middle - DoorWide * 0.5f + 0.06f, FloorTop, face), new Vector3(middle + DoorWide * 0.5f - 0.06f, FloorTop + 1.9f, face + thick + 0.5f), face);
        r.Room(new Vector3(middle - half, FloorTop, face + thick + 0.5f), new Vector3(middle + half, FloorTop + 1.9f, back));
    }

    static void DoorFrame(KitRecipe r, Grown g, Vector3 middle, float round, float thick, int seed, bool blue)
    {
        float z = middle.z - round;
        r.Begin(KitPart.Post, CrownParts.Timber);
        foreach (float s in new[] { -1f, 1f }) r.Box(CrownParts.Timber, new Vector3(middle.x + s * (DoorWide * 0.5f + 0.09f) - 0.08f, -0.05f, z - 0.1f), new Vector3(middle.x + s * (DoorWide * 0.5f + 0.09f) + 0.08f, DoorHigh + 0.06f, z + 0.2f));
        r.Box(CrownParts.Timber, new Vector3(middle.x - DoorWide * 0.5f - 0.34f, DoorHigh, z - 0.14f), new Vector3(middle.x + DoorWide * 0.5f + 0.34f, DoorHigh + 0.17f, z + 0.22f));
        r.Box(CrownParts.OldBoard, new Vector3(middle.x - DoorWide * 0.5f, -0.12f, z - 0.34f), new Vector3(middle.x + DoorWide * 0.5f, FloorTop, z + thick + 0.05f));
        var hinge = new Vector3(middle.x + (seed % 2 == 0 ? -1f : 1f) * (DoorWide * 0.5f + 0.02f), 0f, z - 0.13f);
        float side = seed % 2 == 0 ? -1f : 1f, swing = 24f + 26f * U(seed, 4, 9302);
        var turn = Quaternion.Euler(0f, side * swing, 0f);
        for (int k = 0; k < 4; k++) CrownParts.Block(r, blue ? CrownParts.Blue : k % 3 == 1 ? CrownParts.OldBoard : CrownParts.Board, hinge + turn * new Vector3(side * (0.12f + 0.24f * k), 0.98f, -0.02f), new Vector3(0.23f, 1.86f, 0.05f), turn);
        foreach (float y in new[] { 0.4f, 1.55f }) CrownParts.Block(r, CrownParts.Timber, hinge + turn * new Vector3(side * 0.48f, y, -0.06f), new Vector3(0.9f, 0.12f, 0.04f), turn);
    }

    static void Pane(KitRecipe r, Grown g, Vector3 middle, CrownParts.Hole h, float round, float thick, int seed, bool lived)
    {
        float y = (h.low + h.high) * 0.5f, a = h.at;
        var q = Quaternion.Euler(0f, a, 0f);
        var at = CrownParts.Round(middle, a, round - thick * 0.5f, y);
        r.Begin(KitPart.Beam, CrownParts.Board);
        CrownParts.Block(r, CrownParts.Timber, CrownParts.Round(middle, a, round + 0.05f, h.low - 0.05f), new Vector3(h.wide + 0.26f, 0.08f, 0.26f), q);
        CrownParts.Block(r, CrownParts.Timber, CrownParts.Round(middle, a, round + 0.01f, h.high + 0.05f), new Vector3(h.wide + 0.22f, 0.09f, 0.16f), q);
        CrownParts.Block(r, CrownParts.Board, at, new Vector3(0.045f, h.high - h.low, 0.05f), q);
        CrownParts.Block(r, CrownParts.Board, at, new Vector3(h.wide, 0.045f, 0.05f), q);
        foreach (float s in new[] { -1f, 1f })
        {
            var leaf = q * Quaternion.Euler(0f, s * (14f + 30f * U(seed, (int)(a + s * 5f), 9303)), 0f);
            CrownParts.Block(r, U(seed, (int)a, 9304) < 0.3f ? CrownParts.Brown : CrownParts.Board, CrownParts.Round(middle, a, round + 0.06f, y) + q * new Vector3(s * h.wide * 0.5f, 0f, 0f) + leaf * new Vector3(s * h.wide * 0.26f, 0f, 0f), new Vector3(h.wide * 0.5f, h.high - h.low + 0.06f, 0.035f), leaf);
        }
        if (lived) r.Glow(SolidShape.Box, CityLooks.Glow, CrownParts.Round(middle, a, round - thick * 0.72f, y), new Vector3(h.wide, h.high - h.low, 0.03f), q);
    }

    static KitStorey Lit(Vector3 middle, float round, float low, float high, IEnumerable<CrownParts.Hole> holes, float outer)
    {
        var s = new KitStorey { lo = new Vector3(middle.x - round, low, middle.z - round), hi = new Vector3(middle.x + round, high, middle.z + round) };
        foreach (var h in holes)
        {
            if (h.high < low + 0.3f || h.low > high) continue;
            var at = CrownParts.Round(middle, h.at, outer - 0.2f, (h.low + h.high) * 0.5f);
            if (h.door) s.doors.Add(at);
            else s.Open((at, Mathf.Max(0.55f, h.wide)));
        }
        return s;
    }

    static void NestOf(KitRecipe r, Grown g, SettlementBuilding h)
    {
        const float thick = 0.34f;
        float R = h.wide * 0.5f, high = h.eaves;
        var m = new Vector3(R, 0f, R);
        int seed = h.seed;
        float Bulge(float a, float y)
        {
            float lump = 0.05f * Mathf.Sin(3f * a * Mathf.Deg2Rad + seed) + 0.045f * TestGround.Noise(a / 7f, y * 3.4f, seed) + 0.03f * TestGround.Noise(a / 23f, y * 1.3f, seed + 1), belly = 0.24f * Mathf.Sin(Mathf.PI * Mathf.Clamp01((y + 0.7f) / (high + 0.9f)));
            float front = Mathf.Clamp01(1f - Mathf.Abs(Mathf.DeltaAngle(a, Front)) / 40f);
            return R - 0.26f + Mathf.Lerp(belly + lump, 0.02f, front);
        }
        float left = U(seed, 2, 9305) < 0.5f ? 1f : -1f;
        var holes = new List<CrownParts.Hole>
        {
            new(Front, DoorWide, FloorTop, DoorHigh, true),
            new(left * 8f, 1.15f, 0.82f, 1.86f),
            new(left * 72f, 0.62f, 1.05f, 1.7f),
            new(left * -74f, 0.6f, 1.05f, 1.68f),
        };
        string Mud(float a, float y) => CrownParts.Plaster;
        CrownParts.Wall(g, m, -0.1f, high, Bulge, thick, holes, Mud, CrownParts.Plaster, 0.26f);
        float deep = 2.3f + 1.5f * U(seed, 5, 9307);
        const int sides = 44, rows = 13;
        g.Sheet(sides, rows, (i, j) =>
        {
            float v = j / (float)rows, a = 360f * i / sides, y = -0.1f - deep * v, s = Mathf.Sqrt(Mathf.Max(0f, 1f - Mathf.Pow(v, 1.7f)));
            var c = m + new Vector3(0f, 0f, -R * 0.62f * v * v);
            return CrownParts.Round(c, a, Mathf.Max(0.02f, Bulge(a, -0.1f) * s + 0.09f * TestGround.Noise(a / 16f, y * 2.1f, seed + 3) * (1f - v)), y);
        }, (i, j) => Mud(360f * i / sides, -0.9f - j * 0.3f), true, false);
        r.Begin(KitPart.Beam, CrownParts.Timber);
        for (int k = 0; k < 4; k++)
        {
            float a = (k - 1.5f) * 34f;
            Vector3 Under(float v) => m + new Vector3(0f, 0f, -R * 0.62f * v * v) + CrownParts.Round(Vector3.zero, a, Bulge(a, -0.1f) * Mathf.Sqrt(1f - Mathf.Pow(v, 1.7f)) + 0.1f, -0.1f - deep * v);
            g.Tube(new[] { CrownParts.Round(m, a, Bulge(a, 0f) + 0.24f, -0.14f), Under(0.2f), Under(0.42f), m + new Vector3(0.45f * R * Mathf.Sin(a * Mathf.Deg2Rad), -deep - 2.3f, -R * 1.15f) }, t => 0.13f - 0.03f * t, 7, (_, _) => CrownParts.Timber);
            CrownParts.Lashed(g, Under(0.42f), 0.15f);
            CrownParts.Pole(g, CrownParts.Round(m, a, Bulge(a, 0f) + 0.34f, -0.12f), CrownParts.Round(m, a, 0.4f, -0.16f), 0.075f);
        }
        CrownParts.Shingles(r, g, m, high - 0.1f, h.rise, R + 0.42f, seed);
        DoorFrame(r, g, m, Bulge(Front, 1f), thick, seed, U(seed, 3, 9308) < 0.16f);
        for (int k = 1; k < holes.Count; k++) Pane(r, g, m, holes[k], Bulge((holes[k].at + 360f) % 360f, 1.4f), thick, seed + k, true);
        bool balcony = U(seed, 1, 9301) >= 0.5f;
        if (balcony) Perch(r, g, m, holes[1], Bulge((holes[1].at + 360f) % 360f, 0.5f), seed);
        r.Glow(SolidShape.Dome, CityLooks.SmokeHole, m + Vector3.up * (high + h.rise + 0.1f), Vector3.one * 0.9f, Quaternion.identity);
        CrownParts.Lamp(r, g, new Vector3(m.x + DoorWide * 0.5f + 0.42f, 1.72f, m.z - Bulge(Front, 1.7f) - 0.24f), 0.25f, 0.2f);
        CrownParts.Pole(g, new Vector3(m.x + DoorWide * 0.5f + 0.42f, 2.06f, m.z - Bulge(Front, 1.7f) + 0.2f), new Vector3(m.x + DoorWide * 0.5f + 0.42f, 2.06f, m.z - Bulge(Front, 1.7f) - 0.32f), 0.028f);
        float inner = R - 0.26f - thick + 0.06f;
        Floor(g, m, FloorTop, inner + 0.2f, seed, null);
        r.storeys.Add(Lit(m, inner, FloorTop, high + 0.8f, holes, R - 0.2f));
        Entered(r, m.x, m.z - Bulge(Front, 1f), thick, m.z + inner * 0.55f, inner * 0.55f);
        PeakHome.Furnish(r, g, m, inner, FloorTop, h.household.use, seed, left, r.storeys[^1], h.household.people);
    }

    static void Perch(KitRecipe r, Grown g, Vector3 m, CrownParts.Hole h, float round, int seed)
    {
        const int n = 7;
        for (int k = 0; k <= n; k++)
        {
            float a = h.at + (k / (float)n - 0.5f) * 56f;
            var q = Quaternion.Euler(0f, a, 0f);
            CrownParts.Block(r, k % 3 == 0 ? CrownParts.OldBoard : CrownParts.Board, CrownParts.Round(m, a, round + 0.36f, 0.5f), new Vector3(0.36f, 0.05f, 0.62f), q);
            var p = CrownParts.Round(m, a, round + 0.62f, 0.52f);
            CrownParts.Pole(g, p, p + Vector3.up * 0.55f, 0.022f, CrownParts.Cane, 5);
            if (k % 3 == 0) CrownParts.Pole(g, CrownParts.Round(m, a, round + 0.6f, 0.46f), CrownParts.Round(m, a, round - 0.05f, -0.35f), 0.045f);
            if (k < n) CrownParts.Line(g, p + Vector3.up * 0.55f, CrownParts.Round(m, h.at + ((k + 1f) / n - 0.5f) * 56f, round + 0.62f, 1.07f), 0f, 0.026f, 2, CrownParts.Cane);
        }
        for (int k = 0; k < 3; k++) CrownParts.Jar(g, CrownParts.Round(m, h.at - 20f + 19f * k, round + 0.4f, 0.53f), 0.22f + 0.08f * U(seed, k, 9309), seed + k);
    }

    static void Floor(Grown g, Vector3 m, float y, float round, int seed, Func<float, float, bool> open)
    {
        bool was = g.within;
        g.within = true;
        int n = Mathf.RoundToInt(2f * round / 0.24f);
        for (int k = 0; k < n; k++)
        {
            float x0 = -round + 2f * round * k / n, x1 = -round + 2f * round * (k + 1f) / n - 0.012f, mid = (x0 + x1) * 0.5f, reach = Mathf.Sqrt(Mathf.Max(0f, round * round - mid * mid));
            string look = U(seed, k, 9310) < 0.3f ? CrownParts.OldBoard : CrownParts.Board;
            int parts = open == null ? 1 : Mathf.Max(1, Mathf.RoundToInt(2f * reach / 0.2f));
            for (int j = 0; j < parts; j++)
            {
                float z0 = -reach + 2f * reach * j / parts, z1 = -reach + 2f * reach * (j + 1f) / parts;
                if (open != null && open(mid, (z0 + z1) * 0.5f)) continue;
                Vector3 P(float x, float z, float up) => m + new Vector3(x, y + up, z);
                g.Facet(P(x0, z0, 0f), P(x0, z1, 0f), P(x1, z1, 0f), look);
                g.Facet(P(x0, z0, 0f), P(x1, z1, 0f), P(x1, z0, 0f), look);
                g.Facet(P(x0, z0, -0.07f), P(x1, z1, -0.07f), P(x0, z1, -0.07f), look);
                g.Facet(P(x0, z0, -0.07f), P(x1, z0, -0.07f), P(x1, z1, -0.07f), look);
            }
        }
        g.within = was;
    }

    static void Coursed(KitRecipe r, Vector3 m, float low, float high, Func<float, float> round, float thick, IReadOnlyList<CrownParts.Hole> holes, int seed)
    {
        r.Begin(KitPart.Wall, CrownParts.Stone);
        int row = 0;
        for (float y = low; y < high - 0.03f; row++)
        {
            float next = Mathf.Min(high, y + 0.2f + 0.13f * U(seed, row, 9311)), mid = (y + next) * 0.5f, R = round(mid);
            if (high - next < 0.1f) next = high;
            for (float a = 360f * U(seed, row, 9312) * 0.1f, end = a + 360f; a < end - 0.4f;)
            {
                int n = Mathf.RoundToInt(a * 3f);
                float step = (0.3f + 0.42f * U(seed + row * 5, n, 9313)) / R * Mathf.Rad2Deg;
                if (end - a - step < 4f) step = end - a;
                bool holed = false;
                foreach (var h in holes)
                {
                    float half = h.wide * 0.5f / R * Mathf.Rad2Deg;
                    if (mid < h.low - 0.05f || mid > h.high + 0.05f) continue;
                    float from = Mathf.DeltaAngle(h.at, a), to = from + step;
                    if (from < half && to > -half)
                    {
                        if (from < -half - 2f) step = -half - from;
                        else
                        {
                            step = Mathf.Max(0.5f, half - from);
                            holed = true;
                        }
                        break;
                    }
                }
                if (!holed)
                {
                    float c = a + step * 0.5f, t = U(seed + row * 7, n, 9314), proud = 0.05f * U(seed + row * 11, n, 9315);
                    r.Add(SolidShape.Box, t < 0.18f ? CrownParts.Deep : t < 0.62f ? CrownParts.Stone : t < 0.94f ? CrownParts.Pale : CityLooks.Mossed, CrownParts.Round(m, c, R - thick * 0.5f + proud, mid), new Vector3(step * Mathf.Deg2Rad * R - 0.015f, next - y - 0.015f, thick), Quaternion.Euler(0f, c, 2.5f * (t - 0.5f)));
                }
                a += step;
            }
            y = next;
        }
    }

    static void TowerOf(KitRecipe r, Grown g, SettlementBuilding h, Func<Vector2, float> ground)
    {
        const float thick = 0.42f, up = 0.09f;
        float R = h.wide * 0.5f - 0.2f, top = h.eaves;
        int seed = h.seed;
        var m = new Vector3(h.wide * 0.5f, 0f, h.deep * 0.5f);
        float low = -0.3f;
        for (int k = 0; k < 16; k++)
        {
            var p = CrownParts.Round(m, 22.5f * k, R, 0f);
            low = Mathf.Min(low, Mathf.Max(-3.4f, ground(new Vector2(p.x, p.z))) - 0.3f);
        }
        float left = U(seed, 2, 9321) < 0.5f ? 1f : -1f;
        var down = new List<CrownParts.Hole> { new(Front, DoorWide, FloorTop, DoorHigh, true), new(left * 62f, 0.5f, 1.1f, 1.68f), new(left * -48f, 0.46f, 1.15f, 1.7f) };
        var upper = new List<CrownParts.Hole> { new(20f * left, 1.2f, Storey + 0.72f, Storey + 1.62f), new(110f * left, 0.8f, Storey + 0.82f, Storey + 1.55f), new(-95f * left, 0.8f, Storey + 0.82f, Storey + 1.55f), new(Front, 0.9f, Storey + 0.8f, Storey + 1.55f) };
        float Batter(float y) => R + 0.03f + 0.045f * Mathf.Max(0f, Storey - y);
        Coursed(r, m, low, Storey - 0.16f, Batter, thick, down, seed);
        CrownParts.Wall(g, m, low, Storey - 0.16f, (_, y) => Batter(y) - 0.06f, thick - 0.1f, down, (_, _) => CrownParts.Deep, CrownParts.Pale, 0.5f, false);
        float J = R + 0.34f;
        r.Begin(KitPart.Beam, CrownParts.Timber);
        for (int k = 0; k < 14; k++)
        {
            float a = 360f * k / 14f;
            CrownParts.Block(r, CrownParts.Timber, CrownParts.Round(m, a, R + 0.02f, Storey - 0.17f), new Vector3(0.15f, 0.17f, 1.1f), Quaternion.Euler(0f, a, 0f));
        }
        CrownParts.Wall(g, m, Storey - 0.08f, top, (_, _) => J - 0.03f, 0.1f, upper, (_, _) => CrownParts.OldBoard, CrownParts.Board, 0.5f, false);
        int boards = Mathf.RoundToInt(2f * Mathf.PI * J / 0.24f);
        for (int k = 0; k < boards; k++)
        {
            float a = 360f * (k + 0.5f) / boards, y0 = Storey - 0.16f - 0.1f * U(seed, k, 9322), t = U(seed, k, 9323);
            var q = Quaternion.Euler(0f, a, 0f);
            var cuts = new List<(float a, float b)> { (y0, top) };
            foreach (var w in upper)
                if (Mathf.Abs(Mathf.DeltaAngle(a, w.at)) < w.wide * 0.5f / J * Mathf.Rad2Deg + 1f) cuts = new List<(float a, float b)> { (y0, w.low), (w.high, top) };
            foreach (var (a0, b0) in cuts) CrownParts.Block(r, t < 0.18f ? CrownParts.OldBoard : t > 0.95f ? CrownParts.Timber : CrownParts.Board, CrownParts.Round(m, a, J + 0.012f * (k % 2), (a0 + b0) * 0.5f), new Vector3(0.225f, b0 - a0, 0.045f), q);
        }
        CrownParts.Shingles(r, g, m, top - 0.12f, h.rise, J + 0.5f, seed + 3);
        DoorFrame(r, g, m, Batter(1f), thick, seed, U(seed, 3, 9324) < 0.14f);
        for (int k = 1; k < down.Count; k++) Pane(r, g, m, down[k], Batter(1.4f), thick, seed + k, true);
        for (int k = 0; k < upper.Count; k++) Pane(r, g, m, upper[k], J, 0.14f, seed + k + 9, true);
        r.Glow(SolidShape.Dome, CityLooks.SmokeHole, m + Vector3.up * (top + h.rise + 0.1f), Vector3.one * 0.85f, Quaternion.identity);
        CrownParts.Lamp(r, g, new Vector3(m.x - DoorWide * 0.5f - 0.42f, 1.74f, m.z - Batter(1.7f) - 0.28f), 0.26f, 0.2f);
        CrownParts.Pole(g, new Vector3(m.x - DoorWide * 0.5f - 0.42f, 2.08f, m.z - Batter(1.7f) + 0.2f), new Vector3(m.x - DoorWide * 0.5f - 0.42f, 2.08f, m.z - Batter(1.7f) - 0.36f), 0.03f);
        float inner = R - thick + 0.02f, from = Front + left * 62f, sweep = left * 206f;
        const int treads = 13;
        float Tread(int k) => from + sweep * (k + 0.5f) / treads;
        Floor(g, m, FloorTop, inner + 0.1f, seed, null);
        bool Hatch(float x, float z)
        {
            float far = Mathf.Sqrt(x * x + z * z), a = Mathf.Atan2(x, z) * Mathf.Rad2Deg, on = Mathf.Repeat((a - from) * left, 360f);
            return far > inner - 0.92f && on > 206f * 2f / treads && on < 206f * (treads - 0.1f) / treads;
        }
        Floor(g, m, Storey + up, J - 0.1f, seed + 5, Hatch);
        r.Within = true;
        var climb = new List<Vector3>();
        for (int k = 0; k < treads; k++)
        {
            float a = Tread(k), y = (k + 1f) * (Storey + up) / (treads + 0.0f);
            if (k == treads - 1) y = Storey + up - 0.01f;
            CrownParts.Block(r, k % 4 == 1 ? CrownParts.OldBoard : CrownParts.Board, CrownParts.Round(m, a, inner - 0.42f, y - 0.03f), new Vector3((inner - 0.3f) * Mathf.Abs(sweep) / treads * Mathf.Deg2Rad + 0.05f, 0.06f, 0.86f), Quaternion.Euler(0f, a, 0f));
            if (k > 1) CrownParts.Block(r, CrownParts.Timber, CrownParts.Round(m, a, inner - 0.05f, y - 0.14f), new Vector3(0.12f, 0.16f, 0.3f), Quaternion.Euler(0f, a, 0f));
            climb.Add(CrownParts.Round(m, a, inner - 0.42f, y));
        }
        r.climbs.Add(new KitClimb("the stair round the wall", climb));
        r.Within = false;
        var first = Lit(m, inner, FloorTop, Storey - 0.1f, down, R - 0.2f);
        var second = Lit(m, J - 0.1f, Storey + up, top + 1f, upper, J);
        r.storeys.Add(first);
        r.storeys.Add(second);
        Entered(r, m.x, m.z - Batter(1f), thick, m.z + inner * 0.3f, inner * 0.35f);
        PeakHome.Below(r, g, m, inner, FloorTop, h.household.use, seed, left, first);
        PeakHome.Above(r, g, m, J - 0.12f, Storey + up, h.household.use, seed, left, second, h.household.people);
    }

    static void LoftOf(KitRecipe r, Grown g, SettlementBuilding h)
    {
        float W = h.wide, D = h.deep, high = h.eaves, middle = W * 0.5f, ridge = high + h.rise;
        int seed = h.seed;
        string use = h.household.use;
        bool openSide = use is "kites" or "rope";
        r.Begin(KitPart.Decking, CrownParts.Board);
        int planks = Mathf.RoundToInt(W / 0.27f);
        r.Within = true;
        for (int k = 0; k < planks; k++)
        {
            float x0 = 0.05f + (W - 0.1f) * k / planks, x1 = 0.05f + (W - 0.1f) * (k + 1f) / planks - 0.035f;
            r.Box(U(seed, k, 9331) < 0.25f ? CrownParts.OldBoard : CrownParts.Board, new Vector3(x0, FloorTop - 0.07f, 0f), new Vector3(x1, FloorTop, D));
        }
        r.Within = false;
        r.Begin(KitPart.Beam, CrownParts.Timber);
        foreach (float z in new[] { 0.35f, D * 0.5f, D - 0.2f }) r.Box(CrownParts.Timber, new Vector3(-0.25f, -0.28f, z - 0.1f), new Vector3(W + 0.25f, -0.05f, z + 0.1f));
        int frames = 2 * Mathf.RoundToInt(W / 4.8f) + 2;
        for (int k = 0; k < frames; k++)
        {
            float x = Mathf.Lerp(0.12f, W - 0.12f, k / (float)(frames - 1));
            r.Box(CrownParts.Timber, new Vector3(x - 0.1f, -0.5f, -1.4f), new Vector3(x + 0.1f, -0.28f, D + 0.35f));
            CrownParts.Pole(g, new Vector3(x, -0.42f, D + 0.1f), new Vector3(x + 0.2f * (U(seed, k, 9332) - 0.5f), -4.4f - 0.7f * U(seed, k, 9333), -0.4f), 0.13f);
            CrownParts.Pole(g, new Vector3(x, -0.42f, D * 0.55f), new Vector3(x, -2.9f, -0.35f), 0.1f);
            CrownParts.Lashed(g, new Vector3(x, -0.46f, D + 0.05f), 0.17f);
            foreach (float z in new[] { 0.12f, D - 0.12f })
            {
                r.Box(CrownParts.Timber, new Vector3(x - 0.09f, -0.28f, z - 0.09f), new Vector3(x + 0.09f, high, z + 0.09f));
                CrownParts.Pole(g, new Vector3(x, high - 0.05f, z), new Vector3(x, ridge - 0.08f, D * 0.5f), 0.075f);
            }
            CrownParts.Pole(g, new Vector3(x, high - 0.08f, 0.1f), new Vector3(x, high - 0.08f, D - 0.1f), 0.08f);
        }
        var doorAt = middle;
        void Boards(bool alongX, float fixed_, float from, float to, float y0, float y1, Func<float, float, bool> hole)
        {
            int n = Mathf.RoundToInt((to - from) / 0.235f);
            for (int k = 0; k < n; k++)
            {
                float a = Mathf.Lerp(from, to, k / (float)n) + 0.006f, b = Mathf.Lerp(from, to, (k + 1f) / n) - 0.006f, c = (a + b) * 0.5f, t = U(seed + (alongX ? 0 : 50) + (int)(fixed_ * 7f), k, 9334), topY = y1 + (alongX ? 0f : h.rise * (1f - Mathf.Abs(c - D * 0.5f) / (D * 0.5f)));
                string look = t < 0.2f ? CrownParts.OldBoard : t > 0.96f ? CrownParts.Timber : CrownParts.Board;
                float start = float.NaN;
                for (float y = y0; y <= topY + 0.001f; y += 0.1f)
                {
                    bool gap = y >= topY - 0.05f || hole != null && hole(c, y + 0.05f);
                    if (!gap && float.IsNaN(start)) start = y;
                    if (!gap || float.IsNaN(start)) continue;
                    float end = Mathf.Min(topY, y);
                    if (alongX) r.Box(look, new Vector3(a, start, fixed_ - 0.025f), new Vector3(b, end, fixed_ + 0.025f));
                    else r.Box(look, new Vector3(fixed_ - 0.025f, start, a), new Vector3(fixed_ + 0.025f, end, b));
                    start = float.NaN;
                }
            }
        }
        r.Begin(KitPart.Plank, CrownParts.Board);
        Boards(true, 0f, 0f, W, -0.2f, high, (x, y) => y < DoorHigh + 0.1f && Mathf.Abs(x - doorAt) < 0.75f && y > -0.05f || y > 1f && y < 1.9f && Mathf.Abs(Mathf.Abs(x - doorAt) - W * 0.33f) < 0.5f);
        Boards(true, D, 0f, W, -0.2f, high, (x, y) => y > (openSide ? 0.95f : 0.85f) && y < high - 0.45f && Mathf.Abs(Mathf.Repeat(x - 0.12f, (W - 0.24f) / (frames - 1)) - (W - 0.24f) / (frames - 1) * 0.5f) < (W - 0.24f) / (frames - 1) * 0.5f - 0.2f);
        Boards(false, 0f, 0f, D, -0.2f, high, (z, y) => y > 1.05f && y < 2f && Mathf.Abs(z - D * 0.5f) < 0.6f);
        Boards(false, W, 0f, D, -0.2f, high, (z, y) => y > 1.05f && y < 2f && Mathf.Abs(z - D * 0.5f) < 0.6f);
        r.Box(CrownParts.Timber, new Vector3(-0.06f, 0.82f, D + 0.02f), new Vector3(W + 0.06f, 0.92f, D + 0.2f));
        foreach (float s in new[] { -1f, 1f }) r.Box(CrownParts.Timber, new Vector3(doorAt + s * 0.82f - 0.08f, -0.1f, -0.1f), new Vector3(doorAt + s * 0.82f + 0.08f, DoorHigh + 0.14f, 0.1f));
        r.Box(CrownParts.Timber, new Vector3(doorAt - 1.05f, DoorHigh + 0.1f, -0.13f), new Vector3(doorAt + 1.05f, DoorHigh + 0.26f, 0.12f));
        r.Box(CrownParts.OldBoard, new Vector3(doorAt - 1f, -0.1f, -0.75f), new Vector3(doorAt + 1f, FloorTop - 0.01f, 0.02f));
        for (int k = 0; k < frames - 1; k++)
        {
            float x = Mathf.Lerp(0.12f, W - 0.12f, (k + 0.5f) / (frames - 1)), span = (W - 0.24f) / (frames - 1) - 0.34f;
            var q = Quaternion.Euler(-58f - 12f * U(seed, k, 9335), 0f, 0f);
            CrownParts.Block(r, k % 3 == 1 ? CrownParts.Brown : CrownParts.Board, new Vector3(x, high - 0.42f, D + 0.04f) + q * new Vector3(0f, -0.62f, 0f), new Vector3(span, 1.24f, 0.04f), q);
            CrownParts.Line(g, new Vector3(x, 0.95f, D + 0.1f), new Vector3(x, high - 0.75f, D + 1f), 0f, 0.02f, 1, CrownParts.Cane);
        }
        Slates(r, g, W, D, high, h.rise, seed);
        foreach (float x in new[] { doorAt - 1.25f, doorAt + 1.25f })
        {
            CrownParts.Pole(g, new Vector3(x, DoorHigh + 0.12f, 0f), new Vector3(x, DoorHigh + 0.12f, -0.4f), 0.03f);
            CrownParts.Lamp(r, g, new Vector3(x, 1.76f, -0.34f), 0.26f, 0.2f);
        }
        var lit = new KitStorey { lo = new Vector3(0f, FloorTop, 0f), hi = new Vector3(W, ridge, D) };
        lit.doors.Add(new Vector3(doorAt, 1.1f, 0.1f));
        for (int k = 0; k < frames - 1; k++) lit.Open((new Vector3(Mathf.Lerp(0.12f, W - 0.12f, (k + 0.5f) / (frames - 1)), 1.7f, D - 0.1f), 1.25f));
        r.storeys.Add(lit);
        for (int k = 0; k < frames - 1; k++) r.Glow(SolidShape.Box, CityLooks.Glow, new Vector3(Mathf.Lerp(0.12f, W - 0.12f, (k + 0.5f) / (frames - 1)), 1.6f, D - 0.12f), new Vector3(1.4f, 1.1f, 0.03f), Quaternion.identity);
        r.Door(doorAt, 1.5f, DoorHigh, 0f, FloorTop);
        r.Threshold(new Vector3(doorAt - 0.65f, FloorTop, -0.05f), new Vector3(doorAt + 0.65f, FloorTop + 1.9f, 0.5f), 0f);
        r.Room(new Vector3(doorAt - 1.2f, FloorTop, 0.5f), new Vector3(doorAt + 1.2f, FloorTop + 1.9f, D * 0.45f));
        PeakHome.Work(r, g, W, D, high, ridge, use, seed, lit);
    }

    static void Slates(KitRecipe r, Grown g, float W, float D, float high, float rise, int seed)
    {
        const float over = 0.55f;
        int n = Mathf.RoundToInt((W + 2f * over) / 0.3f);
        foreach (float s in new[] { -1f, 1f })
            for (int row = 0; row < 4; row++)
                for (int k = 0; k < n; k++)
                {
                    float t = U(seed + row * 13 + (int)s, k, 9341), v0 = row / 4f - 0.03f - 0.03f * t, v1 = (row + 1.25f) / 4f, x = Mathf.Lerp(-over, W + over, (k + 0.5f) / n);
                    Vector3 P(float v, float lift)
                    {
                        float z = Mathf.Lerp(D * 0.5f + over, 0f, Mathf.Min(1f, v));
                        return new Vector3(x, high - rise * over / (D * 0.5f) + (rise + rise * over / (D * 0.5f)) * v + lift, D * 0.5f + s * z);
                    }
                    CrownParts.Between(r, t < 0.2f ? CrownParts.OldBoard : t > 0.97f ? CrownParts.Turf : CrownParts.Board, P(v0, 0.12f), P(Mathf.Min(1.02f, v1), 0.06f), 0.285f, 0.035f);
                }
        r.Box(CrownParts.Timber, new Vector3(-over, high + rise + 0.05f, D * 0.5f - 0.13f), new Vector3(W + over, high + rise + 0.16f, D * 0.5f + 0.13f));
        foreach (float s in new[] { -1f, 1f })
            foreach (float v in new[] { 0.22f, 0.7f })
            {
                float z = D * 0.5f + s * (D * 0.5f + over) * (1f - v), y = high - rise * over / (D * 0.5f) + (rise + rise * over / (D * 0.5f)) * v + 0.17f;
                CrownParts.Pole(g, new Vector3(-over + 0.1f, y, z), new Vector3(W + over - 0.1f, y, z), 0.045f);
                for (int k = 0; k < W / 1.3f; k++) CrownParts.Boulder(g, new Vector3(0.3f + 1.3f * k + 0.5f * U(seed, k + (int)(v * 50f), 9342), y + 0.08f, z + s * 0.12f), 0.13f + 0.07f * U(seed, k, 9343), seed + k);
            }
    }

    static void ByreOf(KitRecipe r, Grown g, SettlementBuilding h, Func<Vector2, float> ground)
    {
        float W = h.wide, D = h.deep, high = h.eaves, middle = W * 0.5f;
        int seed = h.seed;
        const float thick = 0.5f;
        void Stones(Vector3 a, Vector3 b, float gap0, float gap1)
        {
            var way = (b - a).normalized;
            float l = Vector3.Distance(a, b);
            var q = Quaternion.LookRotation(way, Vector3.up);
            int row = 0;
            for (float y = -0.6f; y < high - 0.02f; row++)
            {
                float next = Mathf.Min(high, y + 0.24f + 0.12f * U(seed, row, 9351));
                for (float x = -0.1f * (row % 2); x < l;)
                {
                    int n = Mathf.RoundToInt(x * 9f);
                    float step = 0.34f + 0.4f * U(seed + row, n + (int)(a.x * 3f + a.z * 7f), 9352), mid = x + step * 0.5f;
                    if (y > DoorHigh - 0.1f || mid < gap0 || mid > gap1)
                    {
                        if (y < DoorHigh - 0.1f && x < gap0 && x + step > gap0) step = gap0 - x;
                        float t = U(seed + row * 3, n, 9353);
                        r.Add(SolidShape.Box, t < 0.3f ? CrownParts.Deep : t < 0.8f ? CrownParts.Stone : CrownParts.Pale, a + way * (x + step * 0.5f) + Vector3.up * ((y + next) * 0.5f), new Vector3(thick, next - y - 0.015f, Mathf.Max(0.05f, step - 0.015f)), q * Quaternion.Euler(3f * (t - 0.5f), 0f, 0f));
                    }
                    x += step;
                }
                y = next;
            }
        }
        r.Begin(KitPart.Wall, CrownParts.Stone);
        Stones(new Vector3(0f, 0f, thick * 0.5f), new Vector3(W, 0f, thick * 0.5f), middle - 0.6f, middle + 0.6f);
        Stones(new Vector3(0f, 0f, D - thick * 0.5f), new Vector3(W, 0f, D - thick * 0.5f), 99f, 99f);
        Stones(new Vector3(thick * 0.5f, 0f, thick), new Vector3(thick * 0.5f, 0f, D - thick), 99f, 99f);
        Stones(new Vector3(W - thick * 0.5f, 0f, thick), new Vector3(W - thick * 0.5f, 0f, D - thick), 99f, 99f);
        r.Box(CrownParts.Timber, new Vector3(middle - 0.9f, DoorHigh - 0.02f, -0.06f), new Vector3(middle + 0.9f, DoorHigh + 0.2f, thick + 0.05f));
        int nx = 14, nz = 9;
        float Roof(float x, float z) => high + 0.1f + h.rise * Mathf.Pow(Mathf.Max(0f, 1f - Mathf.Pow(Mathf.Abs(2f * z / D - 1f), 2.2f)), 0.8f) + 0.07f * TestGround.Noise(x * 1.7f, z * 1.7f, seed);
        g.Sheet(nx, nz, (i, j) =>
        {
            float x = Mathf.Lerp(-0.4f, W + 0.4f, i / (float)nx), z = Mathf.Lerp(-0.4f, D + 0.4f, j / (float)nz);
            return new Vector3(x, Roof(x, Mathf.Clamp(z, 0f, D)) - (z < 0f || z > D ? 0.12f : 0f), z);
        }, (i, j) => U(seed + i, j, 9354) < 0.2f ? CityLooks.OldThatch : CrownParts.Turf, false, false);
        g.Sheet(nx, nz, (i, j) =>
        {
            float x = Mathf.Lerp(-0.4f, W + 0.4f, i / (float)nx), z = Mathf.Lerp(-0.4f, D + 0.4f, j / (float)nz);
            return new Vector3(x, Roof(x, Mathf.Clamp(z, 0f, D)) - 0.3f, z);
        }, (_, _) => CrownParts.OldBoard, false, true);
        foreach (float z in new[] { -0.42f, D + 0.42f }) CrownParts.Pole(g, new Vector3(-0.45f, high + 0.02f, z), new Vector3(W + 0.45f, high + 0.02f, z), 0.1f);
        foreach (float x in new[] { -0.4f, W + 0.4f })
            for (int j = 0; j < 8; j++)
            {
                float z = Mathf.Lerp(-0.4f, D + 0.4f, j / 8f), z1 = Mathf.Lerp(-0.4f, D + 0.4f, (j + 1f) / 8f);
                CrownParts.Between(r, CrownParts.OldBoard, new Vector3(x, Roof(x, Mathf.Clamp(z, 0f, D)) - 0.16f, z), new Vector3(x, Roof(x, Mathf.Clamp(z1, 0f, D)) - 0.16f, z1), 0.07f, 0.3f);
            }
        PeakLife.Goat(g, new Vector3(W * 0.36f, Roof(W * 0.36f, D * 0.55f) - 0.03f, D * 0.55f), 40f + seed, seed, false);
        if (seed % 2 == 0) PeakLife.Goat(g, new Vector3(W * 0.74f, Roof(W * 0.74f, D * 0.4f) - 0.03f, D * 0.4f), 210f, seed + 1, true);
        r.Within = true;
        g.within = true;
        r.Box(CityLooks.DryLeaf, new Vector3(thick, -0.1f, thick), new Vector3(W - thick, FloorTop, D - thick));
        r.Box(CrownParts.Timber, new Vector3(W * 0.62f, 0f, D - 1.35f), new Vector3(W - thick, 0.5f, D - 1.25f));
        r.Box(CityLooks.DryLeaf, new Vector3(W * 0.62f, 0f, D - 1.25f), new Vector3(W - thick, 0.62f, D - thick));
        PeakLife.Goat(g, new Vector3(W * 0.3f, FloorTop, D * 0.6f), 120f, seed + 2, true);
        for (int k = 0; k < 3; k++) CrownParts.Jar(g, new Vector3(W - thick - 0.3f, FloorTop, thick + 0.4f + 0.36f * k), 0.42f, seed + k);
        r.Within = false;
        g.within = false;
        r.Box(CrownParts.Pale, new Vector3(middle - 0.6f, -0.2f, -0.5f), new Vector3(middle + 0.6f, FloorTop - 0.01f, thick));
        var lit = new KitStorey { lo = new Vector3(thick, FloorTop, thick), hi = new Vector3(W - thick, high + h.rise, D - thick) };
        lit.doors.Add(new Vector3(middle, 1.1f, thick * 0.6f));
        lit.lamp = new Vector3(middle, 1.7f, D * 0.6f);
        CrownParts.Lamp(r, g, new Vector3(middle, 1.7f, D * 0.6f), 0.22f, 0.4f);
        r.storeys.Add(lit);
        r.Door(middle, 1.2f, DoorHigh, 0f, FloorTop);
        r.Threshold(new Vector3(middle - 0.5f, FloorTop, -0.05f), new Vector3(middle + 0.5f, FloorTop + 1.85f, thick + 0.4f), 0f);
        r.Room(new Vector3(middle - 0.8f, FloorTop, thick + 0.4f), new Vector3(middle + 0.8f, FloorTop + 1.85f, D * 0.5f));
    }

    static void WatchOf(KitRecipe r, Grown g, SettlementBuilding h, Func<Vector2, float> ground)
    {
        float R = h.wide * 0.5f - 0.7f, eaves = h.eaves;
        var m = new Vector3(h.wide * 0.5f, 0f, h.deep * 0.5f);
        int seed = h.seed;
        const int posts = 9;
        r.Begin(KitPart.Floor, CrownParts.Pale);
        for (int ring = 0; ring < 3; ring++)
        {
            float r1 = R + 0.55f - ring * 0.42f, y = -0.02f + 0.16f * ring;
            const int n = 30;
            for (int k = 0; k < n; k++) CrownParts.Block(r, U(seed + ring, k, 9361) < 0.3f ? CrownParts.Stone : CrownParts.Pale, CrownParts.Round(m, 360f * (k + 0.5f * (ring % 2)) / n, r1 - 0.4f, y - 0.35f), new Vector3(2f * Mathf.PI * r1 / n - 0.02f, 0.7f, 0.84f), Quaternion.Euler(0f, 360f * (k + 0.5f * (ring % 2)) / n, 0f));
        }
        const float floor = 0.31f;
        float I = R - 0.85f;
        g.Sheet(36, 4, (i, j) => CrownParts.Round(m, 10f * i, I * (1f - j / 4f), floor), (i, j) => U(seed + i / 2, j, 9362) < 0.4f ? CrownParts.OldBoard : CrownParts.Board, true, true);
        r.Begin(KitPart.Post, CrownParts.Timber);
        for (int k = 0; k < posts; k++)
        {
            float a = Front + 360f * (k + 0.5f) / posts, a1 = a + 360f / posts;
            Vector3 p = CrownParts.Round(m, a, R - 0.35f, floor - 0.1f), top = CrownParts.Round(m, a, R - 0.5f, eaves + 0.35f), next = CrownParts.Round(m, a1, R - 0.5f, eaves + 0.35f);
            CrownParts.Pole(g, p, top, 0.17f, CrownParts.Timber, 9);
            CrownParts.Pole(g, top, next, 0.12f);
            CrownParts.Pole(g, Vector3.Lerp(p, top, 0.68f), Vector3.Lerp(top, next, 0.24f), 0.07f);
            CrownParts.Pole(g, Vector3.Lerp(p, top, 0.68f), Vector3.Lerp(top, CrownParts.Round(m, a - 360f / posts, R - 0.5f, eaves + 0.35f), 0.24f), 0.07f);
            CrownParts.Pole(g, top, m + Vector3.up * (eaves + h.rise - 0.15f), 0.09f);
            if (k != posts - 1 && k % 3 != 1)
            {
                Vector3 s0 = Vector3.Lerp(CrownParts.Round(m, a, R - 0.75f, floor + 0.42f), CrownParts.Round(m, a1, R - 0.75f, floor + 0.42f), 0.12f), s1 = Vector3.Lerp(CrownParts.Round(m, a, R - 0.75f, floor + 0.42f), CrownParts.Round(m, a1, R - 0.75f, floor + 0.42f), 0.88f);
                CrownParts.Between(r, CrownParts.Board, s0, s1, 0.42f, 0.07f);
                foreach (float t in new[] { 0.1f, 0.9f }) CrownParts.Between(r, CrownParts.Timber, Vector3.Lerp(s0, s1, t) - Vector3.up * 0.04f, Vector3.Lerp(s0, s1, t) - Vector3.up * 0.43f, 0.3f, 0.12f);
                r.Rest(Vector3.Lerp(s0, s1, 0.5f), a + 180f / posts + 180f, false, 2);
            }
            if (k % 2 == 0) CrownParts.Lamp(r, g, Vector3.Lerp(top, next, 0.5f) - Vector3.up * 0.55f, 0.3f, 0.25f);
        }
        CrownParts.Shingles(r, g, m, eaves + 0.18f, h.rise, R + 0.95f, seed, 0.3f, v => v < 0.55f ? v * 0.62f : 0.341f + (v - 0.55f) * 1.464f);
        g.Sheet(24, 3, (i, j) => CrownParts.Round(m, 15f * i, j == 0 ? 0.02f : j == 1 ? 1.35f : 1.35f, floor + (j == 2 ? 0.1f : 0.86f)), (i, j) => j == 0 ? CrownParts.Pale : CrownParts.Stone, true, false);
        g.Sheet(24, 1, (i, j) => CrownParts.Round(m, 15f * i, j == 0 ? 1.05f : 0.02f, floor + 0.875f), (_, _) => CrownParts.Brown, true, true);
        for (int k = 0; k < 26; k++)
        {
            float a = 360f * U(seed, k, 9363), d = Mathf.Sqrt(U(seed, k, 9364));
            CrownParts.Boulder(g, CrownParts.Round(m, a, d, floor + 0.9f), 0.025f + 0.05f * U(seed, k, 9365), k, k % 4 == 0 ? CrownParts.Pale : k % 4 == 1 ? CrownParts.Stone : CrownParts.Turf);
        }
        for (int k = 0; k < 9; k++) CrownParts.Boulder(g, CrownParts.Round(m, 200f + 13f * k, 0.72f + 0.07f * U(seed, k, 9366), floor + 0.92f), 0.075f, k, CrownParts.Wool);
        CrownParts.Line(g, m + Vector3.up * (eaves + h.rise - 0.3f), m + Vector3.up * (floor + 1.72f), 0f, 0.02f, 2);
        CrownParts.Boulder(g, m + Vector3.up * (floor + 1.62f), 0.1f, 4, CrownParts.Pale);
        for (int k = 0; k < 5; k++) CrownParts.Jar(g, CrownParts.Round(m, 60f + 14f * k, I - 0.15f, floor), 0.42f + 0.16f * U(seed, k, 9367), seed + k);
        r.Glow(SolidShape.Dome, CrownParts.Flame, m + Vector3.up * (floor + 2.2f), Vector3.one * 0.3f, Quaternion.identity);
        r.Door(m.x, 1.6f, 2.4f, 0.6f, floor);
        r.Threshold(new Vector3(m.x - 0.6f, 0f, 0f), new Vector3(m.x + 0.6f, 2f, 1.8f), 0.6f);
        r.Room(new Vector3(m.x - 1.4f, floor, 1.8f), new Vector3(m.x + 1.4f, floor + 1.9f, 2.9f), false);
    }
}
