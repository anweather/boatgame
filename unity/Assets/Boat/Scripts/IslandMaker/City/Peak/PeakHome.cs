using System;
using UnityEngine;

// What stands in the rooms on the crown of the peak (docs/design/studies/city-from-ground/quarters/peak-crown/kinds.md): a hearth with its hood, a box bed with its cover, a chest, a shelf of jars, a table and stools, and the work of whoever lives there, a loom, a kite half made, a churn, bells, nets, coils of rope. Each piece is laid in its own frame, its back to the wall, turned to the middle of the room.
public static class PeakHome
{
    sealed class Spot
    {
        public KitRecipe r;
        public Grown g;
        public Vector3 at;
        public Quaternion turn;
        public int seed;

        public Vector3 P(float x, float y, float z) => at + turn * new Vector3(x, y, z);
        public void Box(string look, float x, float y, float z, float wide, float high, float deep, float yaw = 0f, float pitch = 0f) => CrownParts.Block(r, look, P(x, y, z), new Vector3(wide, high, deep), turn * Quaternion.Euler(pitch, yaw, 0f));
        public void Pole(float x0, float y0, float z0, float x1, float y1, float z1, float round, string look = CrownParts.Timber) => CrownParts.Pole(g, P(x0, y0, z0), P(x1, y1, z1), round, look);
        public void Line(float x0, float y0, float z0, float x1, float y1, float z1, float sag = 0f, float round = 0.01f, string look = CrownParts.Rope) => CrownParts.Line(g, P(x0, y0, z0), P(x1, y1, z1), sag, round, 3, look);
        public float U(int k, int salt) => CrownParts.U(seed, k, salt);
    }

    static Spot By(KitRecipe r, Grown g, Vector3 m, float round, float floor, float degrees, float in_, int seed) => new() { r = r, g = g, at = CrownParts.Round(m, degrees, round - in_, floor), turn = Quaternion.Euler(0f, degrees + 180f, 0f), seed = seed };

    static void Inside(KitRecipe r, Grown g, Action draw)
    {
        r.Within = true;
        g.within = true;
        draw();
        r.Within = false;
        g.within = false;
    }

    static string Cover(int seed) => (seed % 5) switch { 0 => CrownParts.Brown, 1 => CrownParts.Wool, 2 => CrownParts.Cloth, 3 => CrownParts.Cloth, _ => CrownParts.Wool };

    public static void Furnish(KitRecipe r, Grown g, Vector3 m, float round, float floor, string use, int seed, float left, KitStorey lit, int people)
    {
        Inside(r, g, () =>
        {
            Hearth(By(r, g, m, round, floor, -122f * left, 0.42f, seed), lit);
            Bed(By(r, g, m, round, floor, -42f * left, 0.62f, seed), people);
            Chest(By(r, g, m, round, floor, 40f * left, 0.34f, seed));
            Work(By(r, g, m, round, floor, 100f * left, 0.55f, seed), use, false);
            Shelf(By(r, g, m, round, floor, 140f * left, 0.17f, seed), 5);
            Table(new Spot { r = r, g = g, at = m + new Vector3(0.35f * left, floor, 0.25f), turn = Quaternion.Euler(0f, seed * 13f % 90f, 0f), seed = seed }, people);
            Hangs(new Spot { r = r, g = g, at = m + Vector3.up * floor, turn = Quaternion.Euler(0f, 70f * left, 0f), seed = seed }, use, round);
        });
        lit.lamp = m + new Vector3(0.2f, floor + 1.75f, 0.1f);
        CrownParts.Lamp(r, g, m + new Vector3(0.2f, floor + 1.85f, 0.1f), 0.2f, 0.7f);
    }

    public static void Below(KitRecipe r, Grown g, Vector3 m, float round, float floor, string use, int seed, float left, KitStorey lit)
    {
        Inside(r, g, () =>
        {
            if (use == "larder") for (int k = 0; k < 5; k++) Shelf(By(r, g, m, round, floor, 26f * left + 25f * k * left, 0.2f, seed + k), 6, CrownParts.Horn, 3);
            else
            {
                Hearth(By(r, g, m, round, floor, 124f * left, 0.42f, seed), lit);
                Chest(By(r, g, m, round, floor, 60f * left, 0.36f, seed));
            }
            Table(new Spot { r = r, g = g, at = m + new Vector3(0.1f * left, floor, 0.3f), turn = Quaternion.Euler(0f, seed * 17f % 90f, 0f), seed = seed }, 2);
            for (int k = 0; k < 3; k++) CrownParts.Jar(g, CrownParts.Round(m, (22f + 10f * k) * left, round - 0.32f, floor), 0.5f + 0.12f * CrownParts.U(seed, k, 9401), seed + k);
        });
        lit.lamp = m + new Vector3(0f, floor + 1.8f, 0f);
        CrownParts.Lamp(r, g, m + new Vector3(0f, floor + 1.86f, 0f), 0.2f, 0.5f);
    }

    public static void Above(KitRecipe r, Grown g, Vector3 m, float round, float floor, string use, int seed, float left, KitStorey lit, int people)
    {
        Inside(r, g, () =>
        {
            if (use != "larder") Bed(By(r, g, m, round, floor, 226f * left, 0.62f, seed + 3), Mathf.Max(1, people));
            Work(By(r, g, m, round, floor, 143f * left, 0.62f, seed), use, true);
            Shelf(By(r, g, m, round, floor, 184f * left, 0.17f, seed + 1), 4);
        });
        lit.lamp = m + new Vector3(0.3f * left, floor + 1.8f, -0.3f);
        CrownParts.Lamp(r, g, m + new Vector3(0.3f * left, floor + 1.88f, -0.3f), 0.2f, 0.8f);
    }

    static void Hearth(Spot s, KitStorey lit)
    {
        for (int k = 0; k < 7; k++)
        {
            float a = Mathf.PI * k / 6f;
            s.Box(k % 2 == 0 ? CrownParts.Stone : CrownParts.Deep, 0.42f * Mathf.Cos(a), 0.12f, 0.3f * Mathf.Sin(a), 0.2f, 0.26f, 0.2f, -k * 26f);
        }
        s.Box(CrownParts.Soot, 0f, 0.04f, 0.06f, 0.72f, 0.1f, 0.5f);
        s.g.Sheet(9, 4, (i, j) => s.P(Mathf.Lerp(-0.52f + 0.09f * j, 0.52f - 0.09f * j, i / 9f), 1.12f + 0.36f * j, -0.2f + (0.46f - 0.09f * j) * Mathf.Sin(Mathf.PI * i / 9f)), (_, j) => j == 0 ? CrownParts.Soot : CrownParts.Plaster, false, true);
        s.g.Sheet(9, 4, (i, j) => s.P(Mathf.Lerp(-0.52f + 0.09f * j, 0.52f - 0.09f * j, i / 9f), 1.12f + 0.36f * j, -0.2f + (0.44f - 0.09f * j) * Mathf.Sin(Mathf.PI * i / 9f)), (_, _) => CrownParts.Soot);
        for (int k = 0; k < 3; k++) s.Pole(-0.22f + 0.2f * k, 0.13f, -0.02f, 0.18f - 0.16f * k, 0.17f, 0.2f, 0.04f, CrownParts.Soot);
        for (int k = 0; k < 3; k++) s.g.Tube(new[] { s.P(-0.1f + 0.1f * k, 0.14f, 0.08f), s.P(-0.12f + 0.11f * k, 0.28f, 0.09f), s.P(-0.09f + 0.1f * k, 0.36f + 0.07f * (k % 2), 0.07f) }, t => 0.055f * (1f - 0.95f * t), 5, (_, _) => CrownParts.Flame);
        s.Line(0f, 1.3f, 0.08f, 0f, 0.72f, 0.08f, 0f, 0.012f, CrownParts.Soot);
        CrownParts.Jar(s.g, s.P(0f, 0.44f, 0.08f), 0.28f, 2, CrownParts.Soot);
        lit.fire = s.P(0f, 0.3f, 0.15f);
        lit.fireMost = 1.2f;
    }

    static void Bed(Spot s, int people)
    {
        float wide = people > 1 ? 1.24f : 0.86f, half = 0.94f;
        s.Box(CrownParts.OldBoard, 0f, 0.2f, 0.1f, half * 2f, 0.4f, wide);
        s.Box(CrownParts.Wool, 0f, 0.47f, 0.1f, half * 2f - 0.1f, 0.15f, wide - 0.08f);
        string cover = Cover(s.seed);
        s.g.Sheet(9, 6, (i, j) =>
        {
            float x = Mathf.Lerp(-half + 0.52f, half - 0.02f, i / 9f), z = Mathf.Lerp(-wide * 0.5f + 0.06f, wide * 0.5f + 0.06f, j / 6f), drop = j == 6 ? -0.22f : 0f;
            return s.P(x, 0.59f + 0.035f * Mathf.Sin(i * 1.7f + s.seed) * Mathf.Sin(j * 1.9f) + 0.05f * Mathf.Sin(Mathf.PI * j / 6f) + drop, z + 0.1f);
        }, (i, _) => i == 1 || i == 7 ? CrownParts.Cloth : cover, false, true);
        foreach (float z in people > 1 ? new[] { -0.28f, 0.3f } : new[] { 0f }) s.Box(CrownParts.Cloth, -half + 0.26f, 0.62f, z + 0.1f, 0.34f, 0.14f, 0.44f, 4f);
        foreach (float x in new[] { -half, half }) s.Box(CrownParts.Board, x, 0.52f, 0.1f, 0.06f, 1.02f, wide + 0.06f);
        s.r.Rest(s.P(0.2f, 0.6f, 0.1f), KitRest.Bearing(s.turn, 90f), true, people > 1 ? 2 : 1);
    }

    static void Chest(Spot s)
    {
        s.Box(CrownParts.OldBoard, 0f, 0.23f, 0f, 0.92f, 0.44f, 0.44f);
        s.Box(CrownParts.Board, 0f, 0.48f, 0f, 0.98f, 0.06f, 0.5f);
        foreach (float x in new[] { -0.3f, 0.3f }) s.Box(CrownParts.Timber, x, 0.26f, 0.23f, 0.07f, 0.5f, 0.03f);
        s.Box(Cover(s.seed + 2), -0.18f, 0.56f, 0f, 0.42f, 0.1f, 0.34f, 7f);
        CrownParts.Jar(s.g, s.P(0.28f, 0.51f, 0f), 0.24f, s.seed);
    }

    static void Shelf(Spot s, int jars, string look = null, int rows = 2)
    {
        for (int row = 0; row < rows; row++)
        {
            float y = (rows > 2 ? 0.45f : 1.15f) + 0.44f * row;
            s.Box(CrownParts.Board, 0f, y, 0f, 0.96f, 0.04f, 0.26f);
            foreach (float x in new[] { -0.4f, 0.4f }) s.Box(CrownParts.Timber, x, y - 0.1f, -0.03f, 0.05f, 0.18f, 0.18f);
            for (int k = 0; k < jars; k++)
            {
                if (s.U(k + row * 9, 9411) < 0.15f) continue;
                var p = s.P(-0.4f + 0.8f * (k + 0.5f) / jars, y + 0.02f, 0.02f);
                if (look != null) s.g.Tube(new[] { p, p + Vector3.up * 0.13f }, _ => 0.075f, 9, (_, _) => look);
                else if (s.U(k + row * 7, 9412) < 0.3f) CrownParts.Basket(s.g, p, 0.075f, 0.13f, s.seed + k);
                else CrownParts.Jar(s.g, p, 0.15f + 0.12f * s.U(k + row * 5, 9413), s.seed + k * 3 + row);
            }
        }
    }

    static void Table(Spot s, int people)
    {
        s.g.Tube(new[] { s.P(0f, 0.56f, 0f), s.P(0f, 0.61f, 0f) }, _ => 0.44f, 14, (i, _) => i % 5 == 0 ? CrownParts.OldBoard : CrownParts.Board);
        for (int k = 0; k < 3; k++) s.Pole(0.16f * Mathf.Cos(2.1f * k), 0.56f, 0.16f * Mathf.Sin(2.1f * k), 0.32f * Mathf.Cos(2.1f * k), 0f, 0.32f * Mathf.Sin(2.1f * k), 0.03f);
        for (int k = 0; k < Mathf.Clamp(people, 1, 3); k++)
        {
            float a = 2.1f * k + 1f, x = 0.82f * Mathf.Cos(a), z = 0.82f * Mathf.Sin(a);
            s.g.Tube(new[] { s.P(x, 0.32f, z), s.P(x, 0.38f, z) }, _ => 0.17f, 9, (_, _) => k % 2 == 0 ? CrownParts.Board : CrownParts.Wool);
            for (int l = 0; l < 3; l++) s.Pole(x, 0.33f, z, x + 0.15f * Mathf.Cos(2.1f * l), 0f, z + 0.15f * Mathf.Sin(2.1f * l), 0.018f);
            s.g.Tube(new[] { s.P(0.27f * Mathf.Cos(a), 0.61f, 0.27f * Mathf.Sin(a)), s.P(0.27f * Mathf.Cos(a), 0.66f, 0.27f * Mathf.Sin(a)) }, t => 0.06f + 0.03f * t, 8, (_, _) => k == 0 ? CrownParts.Blue : CrownParts.Clay);
        }
        s.Box(CityLooks.BreadCrust, 0.02f, 0.65f, -0.05f, 0.2f, 0.08f, 0.13f, 24f);
    }

    static void Hangs(Spot s, string use, float round)
    {
        s.Pole(-round + 0.1f, 2.25f, -0.4f, round - 0.1f, 2.25f, -0.4f, 0.045f);
        for (int k = 0; k < 6; k++)
        {
            float x = -1.4f + 0.52f * k;
            if (use is "goats" or "cheese") s.g.Tube(new[] { s.P(x, 2.05f, -0.4f), s.P(x, 1.93f, -0.4f), s.P(x, 1.8f, -0.4f) }, t => 0.09f * Mathf.Sin(Mathf.PI * (0.12f + 0.76f * t)) + 0.01f, 7, (_, _) => CrownParts.Horn);
            else if (k % 2 == 0) s.g.Tube(new[] { s.P(x, 2.2f, -0.4f), s.P(x + 0.02f, 2f, -0.4f), s.P(x, 1.84f, -0.4f) }, t => 0.05f * (1.2f - t), 5, (_, _) => CityLooks.Herb);
            else s.Line(x, 2.22f, -0.4f, x, 1.95f, -0.4f, 0f, 0.03f, CityLooks.DryLeaf);
        }
    }

    static void Loom(Spot s, float wide)
    {
        foreach (float x in new[] { -wide * 0.5f, wide * 0.5f })
        {
            s.Pole(x, 0f, -0.15f, x, 1.86f, -0.32f, 0.05f);
            s.Pole(x, 0f, 0.42f, x, 0.72f, 0.34f, 0.045f);
            s.Pole(x, 0.3f, -0.2f, x, 0.3f, 0.4f, 0.035f);
        }
        s.Pole(-wide * 0.5f - 0.1f, 1.8f, -0.31f, wide * 0.5f + 0.1f, 1.8f, -0.31f, 0.06f);
        s.Pole(-wide * 0.5f - 0.1f, 0.7f, 0.34f, wide * 0.5f + 0.1f, 0.7f, 0.34f, 0.06f);
        s.Pole(-wide * 0.5f, 1.22f, 0.02f, wide * 0.5f, 1.22f, 0.02f, 0.025f, CrownParts.Cane);
        Vector3 top = new(0f, 1.8f, -0.25f), low = new(0f, 0.75f, 0.36f);
        for (int k = 0; k < 14; k++)
        {
            float x = Mathf.Lerp(-wide * 0.42f, wide * 0.42f, k / 13f);
            s.Line(x, top.y, top.z, x, low.y, low.z, 0f, 0.006f, CrownParts.Cloth);
        }
        string cloth = s.seed % 3 == 0 ? CrownParts.Brown : CrownParts.Cloth;
        foreach (bool turned in new[] { false, true })
            s.g.Sheet(6, 3, (i, j) => s.P(Mathf.Lerp(-wide * 0.43f, wide * 0.43f, i / 6f), Mathf.Lerp(low.y, 1.12f, j / 3f), Mathf.Lerp(low.z, 0.145f, j / 3f) + (turned ? -0.004f : 0.004f)), (i, j) => i == 0 || i == 5 ? CrownParts.Brown : cloth, false, turned);
        s.Box(CrownParts.Board, 0f, 0.42f, 0.86f, wide * 0.7f, 0.06f, 0.26f);
        foreach (float x in new[] { -wide * 0.28f, wide * 0.28f }) s.Box(CrownParts.Timber, x, 0.2f, 0.86f, 0.06f, 0.4f, 0.22f);
        CrownParts.Basket(s.g, s.P(wide * 0.5f + 0.28f, 0f, 0.5f), 0.2f, 0.24f, s.seed, CrownParts.Wool);
    }

    public static void Kite(Grown g, Vector3 at, Quaternion turn, float size, int seed, string cloth = null)
    {
        string look = cloth ?? (seed % 3 == 0 ? CrownParts.Brown : CrownParts.Cloth);
        Vector3 P(float x, float y, float z = 0f) => at + turn * new Vector3(x, y, z) * size;
        g.Leaf(6, 6, (i, j) =>
        {
            float v = j / 6f, half = v < 0.34f ? v / 0.34f : 1f - (v - 0.34f) / 0.66f, x = (i / 6f * 2f - 1f) * half * 0.42f;
            return P(x, 0.5f - v, 0.07f * half * (1f - 4f * (i / 6f - 0.5f) * (i / 6f - 0.5f)));
        }, look);
        CrownParts.Pole(g, P(0f, 0.52f, -0.01f), P(0f, -0.52f, -0.01f), 0.012f * size, CrownParts.Cane, 4);
        CrownParts.Pole(g, P(-0.43f, 0.16f, -0.01f), P(0.43f, 0.16f, -0.01f), 0.01f * size, CrownParts.Cane, 4);
        for (int k = 0; k < 5; k++)
        {
            Vector3 a = P(0.03f * Mathf.Sin(k * 1.3f), -0.52f - 0.14f * k), b = P(0.03f * Mathf.Sin(k * 1.3f + 1.3f), -0.66f - 0.14f * k);
            CrownParts.Line(g, a, b, 0f, 0.006f * size, 1);
            foreach (float s in new[] { -1f, 1f }) g.Facet(b, b + turn * new Vector3(s * 0.05f, 0.03f, 0f) * size, b + turn * new Vector3(s * 0.05f, -0.03f, 0f) * size, k % 2 == 0 ? CrownParts.Blue : CrownParts.Cloth);
        }
    }

    static void Coil(Spot s, float x, float z, float round, int rings)
    {
        for (int k = 0; k < rings; k++)
        {
            float y = 0.05f + 0.075f * k, R = round * (1f - 0.05f * (k % 2));
            var path = new Vector3[15];
            for (int i = 0; i <= 14; i++) path[i] = s.P(x + R * Mathf.Cos(2f * Mathf.PI * i / 14f), y, z + R * Mathf.Sin(2f * Mathf.PI * i / 14f));
            s.g.Tube(path, _ => 0.042f, 5, (_, _) => CrownParts.Rope, null, false);
        }
    }

    static void Work(Spot s, string use, bool upstairs)
    {
        switch (use)
        {
            case "weaver": Loom(s, upstairs ? 1.15f : 1.05f); break;
            case "kites":
                Kite(s.g, s.P(0f, 1.3f, -0.25f), s.turn * Quaternion.Euler(8f, 0f, 0f), 1.05f, s.seed);
                s.Box(CrownParts.Board, 0f, 0.6f, 0.2f, 1.1f, 0.05f, 0.5f);
                foreach (float x in new[] { -0.45f, 0.45f }) s.Box(CrownParts.Timber, x, 0.3f, 0.2f, 0.06f, 0.58f, 0.4f);
                for (int k = 0; k < 6; k++) s.Pole(-0.4f + 0.1f * k, 0.65f, 0.05f, -0.2f + 0.12f * k, 0.66f, 0.4f, 0.01f, CrownParts.Cane);
                CrownParts.Jar(s.g, s.P(0.4f, 0.63f, 0.22f), 0.16f, 1);
                break;
            case "goats":
            case "cheese":
                s.g.Tube(new[] { s.P(0f, 0f, 0f), s.P(0f, 0.72f, 0f) }, t => 0.24f - 0.06f * t, 10, (i, _) => i % 3 == 0 ? CrownParts.OldBoard : CrownParts.Board);
                s.Pole(0f, 0.7f, 0f, 0.06f, 1.35f, 0.02f, 0.02f, CrownParts.Cane);
                for (int k = 0; k < 4; k++) s.g.Tube(new[] { s.P(-0.52f, 0.02f + 0.13f * k, 0f), s.P(-0.52f, 0.14f + 0.13f * k, 0f) }, _ => 0.17f, 10, (_, _) => CrownParts.Horn);
                break;
            case "horns":
                s.Box(CrownParts.OldBoard, 0f, 0.3f, 0.1f, 0.5f, 0.6f, 0.4f);
                for (int k = 0; k < 6; k++)
                {
                    float x = -0.55f + 0.22f * k;
                    s.g.Tube(new[] { s.P(x, 1.5f, -0.1f), s.P(x, 1.42f, -0.1f), s.P(x, 1.34f - 0.02f * k, -0.1f) }, t => 0.03f + (0.035f + 0.01f * k) * t, 8, (_, _) => CityLooks.OldBone);
                    s.Line(x, 1.7f, -0.1f, x, 1.5f, -0.1f, 0f, 0.007f);
                }
                s.Pole(-0.7f, 1.7f, -0.1f, 0.7f, 1.7f, -0.1f, 0.03f);
                break;
            case "rope":
            case "porter":
                Coil(s, -0.3f, 0f, 0.24f, 5);
                Coil(s, 0.3f, 0.06f, 0.2f, 3);
                s.Box(CrownParts.Board, 0f, 1.5f, -0.2f, 1f, 0.12f, 0.06f);
                for (int k = 0; k < 4; k++) s.Line(-0.36f + 0.24f * k, 1.48f, -0.14f, -0.3f + 0.22f * k, 1.48f, -0.14f, 0.34f, 0.018f);
                break;
            case "nets":
                s.Pole(-0.7f, 1.9f, -0.1f, 0.7f, 1.9f, -0.1f, 0.035f);
                CrownParts.Hung(s.g, s.P(-0.62f, 1.88f, -0.08f), s.P(0.62f, 1.88f, -0.08f), 1.5f, CrownParts.Net, s.seed, 0.1f);
                for (int k = 0; k < 5; k++) CrownParts.Boulder(s.g, s.P(-0.5f + 0.24f * k, 0.08f, 0.3f), 0.07f, k, CrownParts.Cane);
                break;
            case "watch":
            case "keeper":
                s.Box(CrownParts.Board, 0f, 0.7f, 0f, 1.1f, 0.05f, 0.5f);
                foreach (float x in new[] { -0.48f, 0.48f }) s.Box(CrownParts.Timber, x, 0.35f, 0f, 0.07f, 0.68f, 0.42f);
                s.Box(CrownParts.Cloth, -0.2f, 0.73f, 0.02f, 0.46f, 0.012f, 0.34f, 9f);
                CrownParts.Jar(s.g, s.P(0.32f, 0.72f, 0f), 0.22f, 3, CrownParts.Brown);
                for (int k = 0; k < 7; k++) s.Line(-0.6f + 0.2f * k, 1.75f, -0.2f, -0.6f + 0.2f * k, 1.4f - 0.1f * (k % 3), -0.2f, 0f, 0.022f, k % 3 == 0 ? CrownParts.Brown : CrownParts.Wool);
                s.Pole(-0.72f, 1.76f, -0.2f, 0.72f, 1.76f, -0.2f, 0.025f);
                break;
            case "larder":
                for (int k = 0; k < 6; k++) s.g.Tube(new[] { s.P(-0.9f + 0.36f * k, 1.7f, 0f), s.P(-0.9f + 0.36f * k, 1.2f, 0f) }, t => 0.1f * Mathf.Sin(Mathf.PI * (0.1f + 0.8f * t)) + 0.01f, 7, (_, _) => k % 2 == 0 ? CityLooks.Russet : CrownParts.Horn);
                s.Pole(-1.1f, 1.75f, 0f, 1.1f, 1.75f, 0f, 0.04f);
                break;
            default:
                for (int k = 0; k < 4; k++) CrownParts.Jar(s.g, s.P(-0.5f + 0.34f * k, 0f, 0f), 0.62f - 0.09f * (k % 3), s.seed + k, k == 1 ? CrownParts.Brown : null);
                s.Box(CrownParts.Board, 0f, 1.15f, -0.25f, 1.1f, 0.05f, 0.24f);
                CrownParts.Gutter(s.g, s.P(-0.6f, 1f, 0.05f), s.P(0.5f, 0.86f, 0.05f), 0.06f);
                break;
        }
    }

    public static void Work(KitRecipe r, Grown g, float W, float D, float high, float ridge, string use, int seed, KitStorey lit)
    {
        Spot At(float x, float z, float yaw) => new() { r = r, g = g, at = new Vector3(x, PeakKit.FloorTop, z), turn = Quaternion.Euler(0f, yaw, 0f), seed = seed + (int)(x * 3f) };
        Inside(r, g, () =>
        {
            float a = W * 0.2f, b = W * 0.8f;
            if (use == "weaver")
            {
                foreach (float x in new[] { a * 0.85f, W * 0.5f, W - a * 0.85f }) Loom(At(x, D - 1f, 180f), 1.75f);
                for (int k = 0; k < 4; k++) CrownParts.Hung(g, new Vector3(0.7f + 0.55f * k, high - 0.1f, D * 0.42f), new Vector3(1.15f + 0.55f * k, high - 0.1f, D * 0.42f), 0.9f, k % 3 == 0 ? CrownParts.Brown : CrownParts.Cloth, seed + k, 0.03f);
                for (int k = 0; k < 3; k++) CrownParts.Basket(g, new Vector3(0.5f, PeakKit.FloorTop, 0.6f + 0.55f * k), 0.25f, 0.34f, k, CrownParts.Wool);
            }
            else if (use == "dyer")
            {
                for (int k = 0; k < 3; k++)
                {
                    var p = new Vector3(1.1f + 1.5f * k, PeakKit.FloorTop, D - 1.1f);
                    g.Tube(new[] { p, p + Vector3.up * 0.7f }, t => 0.52f + 0.05f * t, 14, (i, _) => i % 4 == 0 ? CrownParts.Timber : CrownParts.OldBoard, null, false);
                    g.Sheet(14, 1, (i, j) => p + new Vector3(0.54f * j * Mathf.Cos(2f * Mathf.PI * i / 14f), 0.58f, 0.54f * j * Mathf.Sin(2f * Mathf.PI * i / 14f)), (_, _) => k == 1 ? CrownParts.Blue : CityLooks.Woad, true, true);
                }
                for (int k = 0; k < 6; k++) CrownParts.Hung(g, new Vector3(0.5f + 0.95f * k, high - 0.05f, 1.6f), new Vector3(1.2f + 0.95f * k, high - 0.05f, 1.6f), 1.05f + 0.2f * (k % 2), k % 2 == 0 ? CrownParts.Blue : CityLooks.Woad, seed + k, 0.04f);
            }
            else if (use == "kites")
            {
                for (int k = 0; k < 5; k++) Kite(g, new Vector3(1f + (W - 2f) * k / 4f, high - 0.15f + 0.25f * (k % 2), D * 0.36f), Quaternion.Euler(-62f, 8f * k, 0f), 1.5f, seed + k);
                var t = At(W * 0.5f, D - 1.3f, 0f);
                t.Box(CrownParts.Board, 0f, 0.74f, 0f, W * 0.55f, 0.06f, 1f);
                foreach (float x in new[] { -W * 0.24f, W * 0.24f }) t.Box(CrownParts.Timber, x, 0.36f, 0f, 0.1f, 0.72f, 0.8f);
                Kite(g, t.P(0.3f, 0.82f, 0f), Quaternion.Euler(90f, 70f, 0f), 1.7f, 3);
                for (int k = 0; k < 9; k++) CrownParts.Pole(g, new Vector3(0.3f + 0.05f * k, PeakKit.FloorTop, D - 0.5f - 0.05f * k), new Vector3(0.24f + 0.03f * k, 2.7f, D - 0.35f), 0.016f, CrownParts.Cane, 5);
            }
            else if (use == "nets")
            {
                for (int k = 0; k < 4; k++) CrownParts.Hung(g, new Vector3(0.6f + 1.7f * k, high + 0.2f, D * 0.4f), new Vector3(2f + 1.7f * k, high + 0.2f, D * 0.4f), 1.35f + 0.25f * (k % 2), CrownParts.Net, seed + k, 0.12f);
                for (int k = 0; k < 7; k++) CrownParts.Boulder(g, new Vector3(0.6f + 0.3f * (k % 4), 0.12f, D - 0.6f - 0.3f * (k / 4)), 0.12f, k, CrownParts.Cane);
                At(b, D - 0.9f, 180f).Box(CrownParts.Board, 0f, 0.44f, 0f, 1.6f, 0.07f, 0.36f);
            }
            else
            {
                Coil(At(a, D - 0.9f, 0f), 0f, 0f, 0.42f, 8);
                Coil(At(a + 1.1f, D - 0.8f, 0f), 0f, 0f, 0.36f, 5);
                Coil(At(b, D - 0.9f, 0f), 0f, 0f, 0.4f, 6);
                var s = At(W * 0.5f, D * 0.55f, 90f);
                s.Pole(0f, 0f, -1.6f, 0f, 1.2f, -1.6f, 0.07f);
                s.Pole(0f, 0f, 1.6f, 0f, 1.2f, 1.6f, 0.07f);
                for (int k = 0; k < 3; k++) s.Line(0f, 1f + 0.08f * k, -1.6f, 0f, 1f + 0.08f * k, 1.6f, 0.05f, 0.03f);
                for (int k = 0; k < 5; k++) s.Box(k % 2 == 0 ? CrownParts.Board : CrownParts.OldBoard, 0.9f, 0.06f + 0.06f * k, 1.4f - 0.05f * k, 0.24f, 0.05f, 1.1f, 3f * k);
            }
        });
        lit.lamp = new Vector3(W * 0.5f, 1.95f, D * 0.5f);
        CrownParts.Lamp(r, g, new Vector3(W * 0.5f, 2.05f, D * 0.5f), 0.26f, high - 2.2f);
    }
}
