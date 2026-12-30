using UnityEngine;

// The castle's library (#1824): books on every wall from the floor to the ceiling, with a gallery half way up that one climbs to and a ladder for what is still too high, a desk in each window, maps, a globe. One bookcase on the inner wall does not stand quite straight; what is behind it is CastleHouseFound's.
public static class CastleRoomBooks
{
    public const float U = 13.35f, V = 15.9f, Rail = 3.5f, Walk = 0.95f, Deep = 0.34f, Ajar = 3.6f, AjarWide = 1.5f, StairTop = 11.2f, Over = 2.75f;
    const float Top = 7.3f;

    public static void Lay(CastleFit f)
    {
        f.gaps.Add(new CastleGap(0, 6.4f, 1.7f, 3.1f));
        f.gaps.Add(new CastleGap(3, 9.5f, 1.6f, 3.1f));
        f.gaps.Add(new CastleGap(3, Ajar - 0.3f, AjarWide + 0.6f, 3.1f));
        f.Window(2.05f, 4.55f, 2.35f, 4.25f, 1.05f, 5.3f, f.Clear);
        f.Window(7.65f, 10.15f, 7.95f, 9.85f, 1.05f, 5.3f, f.Clear);
        f.Window(13.25f, 15.75f, 13.55f, 15.45f, 1.05f, 5.3f, f.Clear);
        f.Lined(f.H, CastleStuff.Plaster, new Color32(188, 170, 138, 255));
        f.Finish(0f, f.H, CastleStuff.Planks, new Color32(98, 70, 50, 255), 0, 2, 3);
        f.Coffers(7.5f, 4, 5, CastleFit.Walnut, new Color32(66, 82, 92, 255), CastleFit.Gold);
        f.Doorway(0, 6.4f, 1.7f, 3.1f, CastleFit.Walnut);
        f.Doorway(3, 9.5f, 1.6f, 3.1f, CastleFit.Walnut);
        Low(f);
        High(f);
        Gallery(f);
        Stair(f);
        Middle(f);
        Desks(f);
        f.Wheel(4.6f, 3.2f, 6.2f, 0.8f, 8, 7.3f);
        f.Wheel(8.2f, 3.2f, 10.6f, 0.8f, 8, 7.3f);
        foreach (var (x, z) in new[] { (0.86f, 7.4f), (3.2f, 0.86f), (9.6f, 0.86f), (3.6f, V - 0.86f), (9.6f, V - 0.86f) }) f.Lantern(x, 2.55f, z, Rail - 0.09f);
        foreach (var (x, z) in new[] { (3.1f, 9.6f), (6.4f, 3.2f), (6.4f, V - 3.2f) }) f.Lantern(x, 4.35f, z, Top);
        f.Is(12.2f, 8.9f, 90f, CastleRole.Noble, "chin in hand, on a seat", 9f, 22.8f);
        f.Is(5.2f, 11.35f, 180f, CastleRole.Old, "chin in hand, on a seat", 8f, 22.8f);
        f.Is(9.1f, 3.6f, 200f, CastleRole.Child, "listening, standing", 9f, 20f);
    }

    static void Case(CastleFit f, float from, float to, float low, float high, int rows, int seed, float thick = 0.066f, bool tops = true) => f.In((from + to) * 0.5f, 0f, 0f, 0f, () =>
    {
        float wide = to - from - 0.02f;
        f.Shelves(wide, low, high, Deep, rows, (y, room, r) => f.Books(wide, Deep, y, room, seed * 31 + r, thick, tops && y < 1.6f || y > Rail && y < Rail + 1.5f));
        f.Wood(CastleFit.Walnut);
        f.m.Box(-wide * 0.5f, wide * 0.5f, high, high + 0.12f, 0f, Deep + 0.1f, CastleMason.Side.Back);
    });

    static void Cases(CastleFit f, int wall, float low, float high, int rows, int seed, float thick, float till = 99f) => f.Runs(wall, low + 0.1f, (a, b) =>
    {
        b = Mathf.Min(b, till);
        if (b - a < 0.6f) return;
        int many = Mathf.Max(1, Mathf.RoundToInt((b - a) / 1.45f));
        for (int k = 0; k < many; k++) Case(f, Mathf.Lerp(a, b, k / (float)many), Mathf.Lerp(a, b, (k + 1f) / many), low, high, rows, seed + k * 3 + (int)(a * 5f), thick);
    });

    static void Low(CastleFit f)
    {
        f.gaps.Add(new CastleGap(3, 13.4f, 5.1f, 3.3f));
        f.gaps.Add(new CastleGap(2, 0.5f, 1f, 3.3f));
        for (int w = 0; w < 4; w++)
            if (w != 1) Cases(f, w, 0.12f, 3.05f, 7, 50 + w * 40, 0.062f);
        f.gaps.RemoveRange(f.gaps.Count - 2, 2);
        Cases(f, 1, 0.12f, 3.05f, 7, 230, 0.062f);
        f.Before(3, _ =>
        {
            float c = f.Along(3, Ajar);
            f.In(c, 0f, 1.12f, -22f, () => f.In(0f, 0f, -Deep * 0.5f, 0f, () => Case(f, -AjarWide * 0.48f, AjarWide * 0.48f, 0.12f, 3.05f, 7, 77)));
            f.In(c, 0f, 0f, 0f, () => Case(f, -AjarWide * 0.5f, AjarWide * 0.5f, 2.2f, 3.05f, 2, 78));
        });
    }

    static void High(CastleFit f)
    {
        foreach (int w in new[] { 0, 2, 3 }) Cases(f, w, Rail + 0.1f, Top - 0.2f, 9, 400 + w * 40, 0.085f);
    }

    static void Gallery(CastleFit f)
    {
        var m = f.m;
        void Board(float x0, float x1, float z0, float z1)
        {
            f.Wood(CastleFit.Oak);
            m.Box(x0, x1, Rail - 0.09f, Rail, z0, z1);
        }
        float edge = Deep + Walk;
        Board(0f, U, 0f, edge);
        Board(0f, U, V - edge, V);
        Board(0f, edge, edge, StairTop);
        Board(edge, Over, StairTop - 1f, StairTop);
        Board(1.58f, Over, StairTop, V - edge);
        void Fence(Vector3 a, Vector3 b)
        {
            f.Wood(CastleFit.Walnut);
            Vector3 up = Vector3.up;
            m.Beam(a + up * 0.98f, b + up * 0.98f, 0.08f, 0.07f);
            m.Beam(a + up * 0.08f, b + up * 0.08f, 0.05f, 0.05f);
            int many = Mathf.RoundToInt((b - a).magnitude / 0.24f);
            for (int k = 0; k <= many; k++)
            {
                Vector3 p = Vector3.Lerp(a, b, k / (float)many);
                float r = k % 6 == 0 ? 0.035f : 0.02f;
                m.Box(p.x - r, p.x + r, Rail, Rail + 0.96f, p.z - r, p.z + r, CastleMason.Side.Under | CastleMason.Side.Top);
            }
        }
        Fence(CastleFit.P(edge, Rail, edge), CastleFit.P(U, Rail, edge));
        Fence(CastleFit.P(Over, Rail, V - edge), CastleFit.P(U, Rail, V - edge));
        Fence(CastleFit.P(edge, Rail, edge), CastleFit.P(edge, Rail, StairTop - 1f));
        Fence(CastleFit.P(edge, Rail, StairTop - 1f), CastleFit.P(Over, Rail, StairTop - 1f));
        Fence(CastleFit.P(Over, Rail, StairTop - 1f), CastleFit.P(Over, Rail, V - edge));
        Fence(CastleFit.P(1.6f, Rail, StairTop), CastleFit.P(1.6f, Rail, V - edge));
        Fence(CastleFit.P(0.35f, Rail, V - edge), CastleFit.P(1.6f, Rail, V - edge));
        foreach (float z in new[] { StairTop - 0.9f, V - edge }) m.Box(Over - 0.12f, Over, 0f, Rail - 0.09f, z - 0.06f, z + 0.06f, CastleMason.Side.Under | CastleMason.Side.Top);
        f.Soft(() =>
        {
            f.Wood(CastleFit.Walnut);
            for (float x = edge + 0.4f; x < U; x += 2.2f)
                foreach (float z in new[] { 0f, V })
                {
                    float s = z == 0f ? 1f : -1f;
                    m.Beam(CastleFit.P(x, Rail - 0.75f, z + s * (Deep + 0.04f)), CastleFit.P(x, Rail - 0.1f, z + s * (edge - 0.08f)), 0.08f, 0.1f);
                }
        });
    }

    static void Stair(CastleFit f)
    {
        const int steps = 17;
        float from = V - 0.36f, to = StairTop + 0.02f, each = (from - to) / steps;
        for (int k = 0; k < steps; k++)
        {
            float z = from - (k + 1) * each, y = Rail * (k + 1f) / (steps + 1f);
            f.Wood(CastleFit.Oak);
            f.m.Box(0.02f, 1.5f, y - 0.05f, y, z, z + each + 0.02f);
            f.Wood(CastleFit.Shade(CastleFit.Oak, 0.7f));
            f.m.Box(0.02f, 1.46f, y - Rail / (steps + 1f), y - 0.05f, z + each - 0.03f, z + each, CastleMason.Side.Under | CastleMason.Side.Top);
        }
        f.Soft(() =>
        {
            f.Wood(CastleFit.Walnut);
            f.m.Beam(CastleFit.P(1.53f, 0f, from), CastleFit.P(1.53f, Rail, to), 0.06f, 0.26f);
            f.m.Beam(CastleFit.P(1.53f, 0.98f, from), CastleFit.P(1.53f, Rail + 0.98f, to), 0.07f, 0.06f);
            for (int k = 0; k <= 14; k++)
            {
                float z = Mathf.Lerp(from, to, k / 14f), y = Mathf.Lerp(0f, Rail, k / 14f);
                f.m.Box(1.51f, 1.55f, y, y + 0.98f, z - 0.02f, z + 0.02f, CastleMason.Side.Under | CastleMason.Side.Top);
            }
        });
    }

    static void Middle(CastleFit f)
    {
        f.Carpet(6.2f, 9.2f, 6.4f, 5.4f, CastleFit.Crimson, CastleFit.Blue);
        f.Table(5.4f, 10.2f, 3.2f, 1.35f, 0.78f, CastleFit.Walnut);
        f.Chair(5.2f, 11.4f, 180f, 1.4f, CastleFit.Green);
        f.Chair(6.4f, 8.9f, 10f, 1.25f, CastleFit.Green);
        f.In(4.7f, 0.785f, 10.2f, 90f, () => Map(f, 1.2f));
        for (int k = 0; k < 5; k++) Book(f, 6.3f + 0.05f * f.Dice(k, 3), 0.785f + 0.055f * k, 10.35f, 12f * k, CastleFit.Dyes[k % 4]);
        Open(f, 5.45f, 0.785f, 10.55f, 180f);
        f.Candle(5.9f, 0.785f, 10.5f, 0.24f);
        f.Candle(4.2f, 0.785f, 9.8f, 0.2f);
        f.Globe(9.7f, 6.2f, 0.42f);
        f.Table(8.6f, 12.4f, 1.1f, 0.9f, 1.02f, CastleFit.Oak);
        f.In(8.6f, 1.03f, 12.4f, 0f, () => Map(f, 0.95f));
        f.Turned(3.1f, 0f, 6.6f, CastleStuff.Straw, new Color32(150, 116, 72, 255), 9, (0.2f, 0f), (0.24f, 0.5f), (0.22f, 0.48f));
        f.Soft(() =>
        {
            f.Use(CastleStuff.Cloth, new Color32(222, 204, 160, 255));
            for (int k = 0; k < 6; k++)
            {
                Vector2 a = CastleMason.Round(0.1f, k * 60f);
                f.m.Beam(CastleFit.P(3.1f + a.x * 0.5f, 0.1f, 6.6f + a.y * 0.5f), CastleFit.P(3.1f + a.x * 1.6f, 0.95f, 6.6f + a.y * 1.6f), 0.06f, 0.06f);
            }
            f.Wood(CastleFit.PaleOak);
            foreach (float s in new[] { -0.24f, 0.24f }) f.m.Beam(CastleFit.P(4.3f + s, 0f, 1.35f), CastleFit.P(4.3f + s * 0.85f, Rail - 0.35f, 0.42f), 0.06f, 0.05f);
            for (int k = 1; k < 10; k++) f.m.Beam(CastleFit.P(4.06f, 0.32f * k, 1.35f - 0.095f * k), CastleFit.P(4.54f, 0.32f * k, 1.35f - 0.095f * k), 0.035f, 0.035f);
        });
        for (int k = 0; k < 4; k++) Book(f, 7.6f + 0.02f * k, 0.03f + 0.055f * k, 6.9f, 20f * k, CastleFit.Dyes[(k + 1) % 4]);
        f.Hound(7.5f, 8.2f, 250f, new Color32(150, 122, 88, 255));
    }

    public static void Map(CastleFit f, float size) => f.Soft(() =>
    {
        var rows = CastlePictures.Isle;
        float cell = size / rows[0].Length;
        for (int r = 0; r < rows.Length; r++)
            for (int k = 0; k < rows[r].Length;)
            {
                int end = k;
                while (end < rows[r].Length && rows[r][end] == rows[r][k]) end++;
                f.Use(CastleStuff.Cloth, CastleFit.Shade(CastlePictures.Dyed(rows[r][k]), 1.12f));
                float x0 = (k - rows[r].Length * 0.5f) * cell, x1 = (end - rows[r].Length * 0.5f) * cell, z = (rows.Length * 0.5f - r) * cell;
                f.Toward(Vector3.up, CastleFit.P(x0, 0.006f, z - cell), CastleFit.P(x1, 0.006f, z - cell), CastleFit.P(x1, 0.006f, z), CastleFit.P(x0, 0.006f, z));
                k = end;
            }
        f.Use(CastleStuff.Cloth, new Color32(222, 204, 160, 255));
        foreach (float s in new[] { -1f, 1f }) f.m.Beam(CastleFit.P(s * size * 0.52f, 0.025f, -size * 0.4f), CastleFit.P(s * size * 0.52f, 0.025f, size * 0.4f), 0.05f, 0.05f);
    });

    public static void Book(CastleFit f, float x, float y, float z, float turn, Color32 tint) => f.In(x, y, z, turn, () => f.Soft(() =>
    {
        f.Use(CastleStuff.Cloth, CastleFit.Linen);
        f.m.Box(-0.12f, 0.12f, 0.008f, 0.045f, -0.16f, 0.16f, CastleMason.Side.Under | CastleMason.Side.Top);
        f.Use(CastleStuff.Hide, tint);
        f.m.Box(-0.13f, 0.13f, 0.045f, 0.054f, -0.17f, 0.17f);
        f.m.Box(-0.135f, -0.125f, 0f, 0.054f, -0.17f, 0.17f);
    }));

    public static void Open(CastleFit f, float x, float y, float z, float turn) => f.In(x, y, z, turn, () => f.Soft(() =>
    {
        foreach (float s in new[] { -1f, 1f })
        {
            f.Use(CastleStuff.Cloth, new Color32(232, 222, 196, 255));
            f.Toward(Vector3.up, CastleFit.P(0f, 0.03f, -0.16f), CastleFit.P(s * 0.22f, 0.045f, -0.16f), CastleFit.P(s * 0.22f, 0.045f, 0.16f), CastleFit.P(0f, 0.03f, 0.16f));
            f.Use(CastleStuff.Cloth, new Color32(96, 82, 70, 255));
            for (int k = 0; k < 6; k++) f.Toward(Vector3.up, CastleFit.P(s * 0.03f, 0.048f, -0.12f + k * 0.042f), CastleFit.P(s * 0.19f, 0.05f, -0.12f + k * 0.042f), CastleFit.P(s * 0.19f, 0.05f, -0.108f + k * 0.042f), CastleFit.P(s * 0.03f, 0.048f, -0.108f + k * 0.042f));
        }
        f.Use(CastleStuff.Hide, new Color32(112, 54, 40, 255));
        f.m.Box(-0.24f, 0.24f, 0f, 0.012f, -0.18f, 0.18f, CastleMason.Side.Under);
    }));

    static void Desks(CastleFit f)
    {
        foreach (float z in new[] { 8.9f, 14.5f })
        {
            f.In(13.25f, 0f, z, -90f, () =>
            {
                f.Table(0f, 0f, 1.35f, 0.75f, 0.78f, CastleFit.Walnut);
                Open(f, -0.1f, 0.785f, 0.12f, 180f);
                Book(f, 0.42f, 0.785f, 0f, 30f, CastleFit.Blue);
                f.Candle(-0.5f, 0.785f, -0.1f, 0.22f);
            });
            f.Chair(12.25f, z, 90f, 1.2f, CastleFit.Crimson);
        }
        f.Before(1, _ =>
        {
            foreach (float z in new[] { 6.1f, 11.7f }) f.Woven(z, 3.5f, 0.1f, CastlePictures.Isle, CastlePictures.Dyed);
            foreach (float z in new[] { 1.3f, 4.95f, 7.3f, 10.5f, 12.9f }) f.In(z, 0f, Deep, 0f, () => f.Sconce(0f, 2.3f));
        });
        f.Drapes(1, 3.3f, 2.5f, 5.35f, CastleFit.Crimson, 3.2f, 0.2f);
        f.Drapes(1, 8.9f, 2.5f, 5.35f, CastleFit.Crimson, 3.2f, 0.2f);
        f.Drapes(1, 14.5f, 2.5f, 5.35f, CastleFit.Crimson, 3.2f, 0.2f);
    }
}
