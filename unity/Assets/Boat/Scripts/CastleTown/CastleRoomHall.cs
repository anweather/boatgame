using UnityEngine;

// The lord's great hall (#1824): Haddon's, with its gallery over a panelled screen, antlers on the rail and green curtains in the openings, made as long as a house of this size asks. Posts and braces bring the roof down to people, pictures hang between them from the panels to the beams, rushes lie on the flags, two long tables run up to the lord's own before the windows, and the hounds have the fire.
public static class CastleRoomHall
{
    public const float From = 15f, U = 21.65f, V = 15.4f, Rail = 3.35f, Deep = 3.4f, Step = 0.2f, StairTo = 7.5f;
    static readonly float[] Posts = { 3.4f, 7.6f, 12.1f, 16.6f };

    public static void Lay(CastleFit f)
    {
        f.gaps.Add(new CastleGap(0, 3.7f, 1.7f, 3.1f));
        f.gaps.Add(new CastleGap(0, 14.7f, 1.7f, 3.1f));
        f.gaps.Add(new CastleGap(2, 1.8f, 1.6f, 3.1f));
        f.gaps.Add(new CastleGap(3, 11.7f, 1.7f, 3.1f));
        f.gaps.Add(new CastleGap(2, 9.85f, 4.4f, 7f));
        f.Window(2.05f, 4.55f, 2.35f, 4.25f, 1.05f, 5.3f, f.Clear);
        f.Window(7.65f, 10.15f, 7.95f, 9.85f, 1.05f, 5.3f, f.Clear);
        f.Window(13.25f, 15.3f, 13.55f, 15.2f, 1.05f, 5.3f, f.Clear, 5);
        f.Lined(f.H, CastleStuff.Plaster, CastleFit.Limewash);
        for (int w = 0; w < 4; w++) f.Panels(w, 2.45f, CastleFit.Oak, 4, 0.7f);
        Roof(f);
        Hangings(f);
        Gallery(f);
        foreach (var (wall, at) in new[] { (0, 3.7f), (0, 14.7f), (2, 1.8f), (3, 11.7f) }) f.Doorway(wall, at, wall == 2 ? 1.6f : 1.7f, 3.1f, CastleFit.Walnut);
        Rushes(f);
        High(f);
        Tables(f);
        Hearth(f);
        foreach (float u in new[] { 6.4f, 11.6f }) f.Wheel(u, 3.7f, 6.4f, 0.95f, 12, 6.7f);
        f.Wheel(16f, 3.7f, 8.9f, 0.8f, 8, 6.7f);
        Company(f);
    }

    static void Roof(CastleFit f)
    {
        var dark = new Color32(96, 68, 48, 255);
        f.Soft(() =>
        {
            f.Wood(new Color32(116, 86, 58, 255));
            f.Toward(Vector3.down, CastleFit.P(0f, 7.5f, 0f), CastleFit.P(U, 7.5f, 0f), CastleFit.P(U, 7.5f, V), CastleFit.P(0f, 7.5f, V));
            f.Use(CastleStuff.Timber, dark);
            for (float z = 0.6f; z < V; z += 0.95f) f.m.Box(0f, U, 7.28f, 7.5f, z - 0.07f, z + 0.07f, CastleMason.Side.Top | CastleMason.Side.Ends);
        });
        foreach (float u in Posts)
        {
            f.Use(CastleStuff.Timber, dark);
            f.m.Box(u - 0.2f, u + 0.2f, 6.72f, 7.28f, 0f, V, CastleMason.Side.Top | CastleMason.Side.Back | CastleMason.Side.Front);
            foreach (bool near in new[] { true, false })
            {
                float wall = near ? 0f : V, s = near ? 1f : -1f;
                f.m.Box(u - 0.17f, u + 0.17f, 0f, 6.72f, Mathf.Min(wall, wall + s * 0.32f), Mathf.Max(wall, wall + s * 0.32f), CastleMason.Side.Under | CastleMason.Side.Top);
                Brace(f, u, wall + s * 0.3f, s, dark);
            }
        }
    }

    static void Brace(CastleFit f, float u, float z, float s, Color32 dark) => f.Soft(() =>
    {
        f.Use(CastleStuff.Timber, dark);
        Vector3 On(int k) => CastleFit.P(u, 3.9f + 2.75f * Mathf.Sin(k * Mathf.PI / 12f), z + s * 3.1f * (1f - Mathf.Cos(k * Mathf.PI / 12f)));
        for (int k = 0; k < 6; k++) f.m.Beam(On(k), On(k + 1), 0.22f, 0.34f, CastleMason.Side.Ends);
        f.m.Box(u - 0.22f, u + 0.22f, 3.7f, 3.95f, Mathf.Min(z - s * 0.3f, z + s * 0.14f), Mathf.Max(z - s * 0.3f, z + s * 0.14f));
    });

    static void Hangings(CastleFit f)
    {
        var all = new[] { CastlePictures.Stag, CastlePictures.Ship, CastlePictures.Lady };
        var at = new (int wall, float u)[] { (0, 5.5f), (0, 9.85f), (0, 14.35f), (0, 19f), (2, 19f), (2, 14.35f), (2, 5.5f) };
        for (int k = 0; k < at.Length; k++)
        {
            var picture = all[k % 3];
            float cell = 3.5f / picture.Length;
            var (wall, u) = at[k];
            f.Before(wall, _ => f.Woven(f.Along(wall, u), 3.12f, cell, picture, CastlePictures.Dyed));
        }
    }

    static void Gallery(CastleFit f)
    {
        var m = f.m;
        var dark = new Color32(88, 60, 40, 255);
        f.Wood(CastleFit.Oak);
        m.Box(0f, Deep, Rail - 0.1f, Rail, 0f, V, CastleMason.Side.Left | CastleMason.Side.Back | CastleMason.Side.Front);
        f.Use(CastleStuff.Timber, dark);
        for (float z = 0.5f; z < V; z += 0.8f) m.Box(0f, Deep, Rail - 0.28f, Rail - 0.1f, z - 0.07f, z + 0.07f, CastleMason.Side.Top | CastleMason.Side.Ends);
        m.Box(Deep - 0.2f, Deep + 0.06f, Rail - 0.36f, Rail + 0.06f, 0f, V, CastleMason.Side.Back | CastleMason.Side.Front);
        Parapet(f, 0f, 14.1f);
        foreach (var (a, b) in new[] { (0f, 2.6f), (4.7f, 10.6f), (12.8f, V) }) Screen(f, a, b);
        f.In(Deep, 0f, 0f, 90f, () =>
        {
            foreach (float z in new[] { 3.65f, 11.7f })
            {
                f.Folds(-z - 1f, -z - 0.5f, 0.03f, Rail - 0.4f, CastleFit.Green, 0.05f, 0.09f, 0.1f);
                f.Folds(-z + 0.5f, -z + 1f, 0.03f, Rail - 0.4f, CastleFit.Green, 0.05f, 0.09f, 0.1f);
            }
            foreach (float z in new[] { 2.2f, 5.6f, 8.8f, 13.6f }) f.In(-z, Rail + 0.7f, 0.12f, 0f, () => f.Antlers(0f, 0f));
        });
        Stair(f);
        f.Bench(0.4f, 7.4f, 3.4f, 90f);
        f.In(1.8f, Rail, 5.4f, 70f, () => f.Stool(0f, 0f));
        f.In(1.8f, Rail, 9.6f, 110f, () => f.Stool(0f, 0f));
        f.Barrel(0.6f, 0.6f);
        f.Barrel(0.6f, 1.4f);
        for (int k = 0; k < 5; k++) f.Jug(0.4f, 0.47f, 6.2f + 0.42f * k, k % 2 == 0 ? CastleFit.Clay : CastleFit.Pewter, 0.9f);
        f.Lantern(1.7f, 2.2f, 7.6f, Rail - 0.1f);
        foreach (float z in new[] { 4f, 7.7f, 11.4f }) f.Candle(Deep, Rail + 1.12f, z, 0.2f);
    }

    static void Parapet(CastleFit f, float from, float to)
    {
        var m = f.m;
        f.Wood(CastleFit.Oak);
        m.Box(Deep - 0.08f, Deep, Rail, Rail + 1.02f, from, to, CastleMason.Side.Under);
        m.Box(Deep - 0.14f, Deep + 0.08f, Rail + 1.02f, Rail + 1.1f, from, to);
        f.Wood(CastleFit.Shade(CastleFit.Oak, 0.8f));
        for (float z = from + 0.1f; z < to; z += 0.72f) m.Box(Deep, Deep + 0.045f, Rail + 0.06f, Rail + 1.02f, z - 0.05f, z + 0.05f, CastleMason.Side.Left | CastleMason.Side.Under | CastleMason.Side.Top);
        m.Box(Deep, Deep + 0.05f, Rail + 0.62f, Rail + 0.7f, from, to, CastleMason.Side.Left | CastleMason.Side.Back | CastleMason.Side.Front);
        m.Box(-0.02f, Deep, Rail, Rail + 1.02f, from - 0.08f, from, CastleMason.Side.Under);
    }

    static void Screen(CastleFit f, float a, float b)
    {
        var m = f.m;
        f.Wood(CastleFit.Shade(CastleFit.Oak, 0.78f));
        m.Box(Deep - 0.16f, Deep - 0.06f, 0f, Rail - 0.36f, a, b, CastleMason.Side.Under | CastleMason.Side.Top);
        f.Wood(CastleFit.Oak);
        int many = Mathf.RoundToInt((b - a) / 0.7f);
        for (int k = 0; k <= many; k++)
        {
            float z = Mathf.Lerp(a + 0.06f, b - 0.06f, k / (float)many);
            m.Box(Deep - 0.21f, Deep - 0.01f, 0f, Rail - 0.36f, z - 0.06f, z + 0.06f, CastleMason.Side.Under | CastleMason.Side.Top);
        }
        foreach (float y in new[] { 0f, 0.95f, 1.9f }) m.Box(Deep - 0.2f, Deep - 0.02f, y, y + 0.14f, a, b, CastleMason.Side.Under);
    }

    static void Stair(CastleFit f)
    {
        const int steps = 17;
        const float near = V - 1.3f, far = V - 0.36f;
        float each = (StairTo - Deep) / steps;
        for (int k = 0; k < steps; k++)
        {
            float x = StairTo - k * each, y = Rail * (k + 1f) / (steps + 1f);
            f.Wood(CastleFit.Oak);
            f.m.Box(x - each - 0.02f, x, y - 0.06f, y, near, far, CastleMason.Side.None);
            f.Wood(CastleFit.Shade(CastleFit.Oak, 0.7f));
            f.m.Box(x - 0.03f, x, y - Rail / (steps + 1f), y - 0.06f, near, far, CastleMason.Side.Under | CastleMason.Side.Top);
        }
        f.Soft(() =>
        {
            f.Wood(CastleFit.Oak);
            f.m.Beam(CastleFit.P(StairTo, 0.05f, near), CastleFit.P(Deep, Rail - 0.05f, near), 0.07f, 0.3f);
            f.m.Beam(CastleFit.P(StairTo, 1.05f, near), CastleFit.P(Deep, Rail + 1.02f, near), 0.08f, 0.07f);
            for (int k = 0; k <= 16; k++)
            {
                float t = k / 16f, x = Mathf.Lerp(StairTo, Deep, t), y = Mathf.Lerp(0f, Rail, t);
                f.m.Box(x - 0.03f, x + 0.03f, y, y + 1.05f, near - 0.03f, near + 0.03f, CastleMason.Side.Under | CastleMason.Side.Top);
            }
        });
    }

    static void Rushes(CastleFit f) => f.Soft(() =>
    {
        f.Use(CastleStuff.Flags, new Color32(168, 156, 134, 255));
        f.Toward(Vector3.up, CastleFit.P(0f, 0.01f, 0f), CastleFit.P(U, 0.01f, 0f), CastleFit.P(U, 0.01f, V), CastleFit.P(0f, 0.01f, V));
        for (int k = 0; k < 620; k++)
        {
            Vector3 heart = CastleFit.P(0.8f + (U - 6.6f) * f.Dice(k, 11), 0f, 0.9f + (V - 1.8f) * f.Dice(k, 12));
            float r = 0.3f + 0.5f * f.Dice(k, 13), y = 0.015f + 0.005f * (k % 4), turn = 360f * f.Dice(k, 14);
            if (heart.x > 14f && Mathf.Abs(heart.z - 8.2f) < 3.2f) continue;
            if (heart.z > V - 3f && heart.x is > 7f and < 12.6f) continue;
            f.Use(CastleStuff.Straw, CastleFit.Shade(new Color32(158, 142, 98, 255), 0.93f + 0.1f * f.Dice(k, 15)));
            var edge = new Vector3[8];
            for (int n = 0; n < 8; n++)
            {
                Vector2 a = CastleMason.Round(r * (0.6f + 0.6f * f.Dice(k * 8 + n, 16)), n * 45f);
                a = new Vector2(a.x * 1.5f, a.y * 0.7f);
                float c = Mathf.Cos(turn * Mathf.Deg2Rad), s = Mathf.Sin(turn * Mathf.Deg2Rad);
                edge[n] = heart + CastleFit.P(Mathf.Clamp(a.x * c - a.y * s, 0.2f - heart.x, U - 4.9f - heart.x), y, Mathf.Clamp(a.x * s + a.y * c, 0.2f - heart.z, V - 0.2f - heart.z));
            }
            for (int n = 0; n < 8; n++) f.Toward(Vector3.up, heart + Vector3.up * y, edge[n], edge[(n + 1) % 8]);
        }
        for (int k = 0; k < 3000; k++)
        {
            float x = 0.4f + (U - 5.5f) * f.Dice(k, 1), z = 0.5f + (V - 1f) * f.Dice(k, 2), a = f.Dice(k, 3) * Mathf.PI, half = 0.10f + 0.13f * f.Dice(k, 4);
            if (CastleNoise.Rolling(new Vector2(x, z), 2.3f, 71) < 0.34f + 0.3f * f.Dice(k, 8)) continue;
            f.Use(CastleStuff.Straw, CastleFit.Shade(new Color32(172, 154, 98, 255), 0.8f + 0.5f * f.Dice(k, 5)));
            Vector3 mid = CastleFit.P(x, 0.035f + 0.015f * f.Dice(k, 6), z), way = CastleFit.P(Mathf.Cos(a), 0f, Mathf.Sin(a)), side = CastleFit.P(-way.z, 0f, way.x) * (0.007f + 0.008f * f.Dice(k, 7));
            f.Toward(Vector3.up, mid - way * half - side, mid + way * half - side * 0.4f, mid + way * half + side * 0.4f, mid - way * half + side);
        }
    });

    static void High(CastleFit f)
    {
        f.Wood(CastleFit.Walnut);
        f.m.Box(16.9f, U, 0f, Step, 0f, V, CastleMason.Side.Under | CastleMason.Side.Right);
        f.In(0f, Step, 0f, 0f, () =>
        {
            f.Table(18.8f, 8.2f, 1f, 7.4f, 0.8f, CastleFit.Walnut, true);
            f.Soft(() =>
            {
                f.Use(CastleStuff.Cloth, CastleFit.Linen);
                f.m.Box(18.32f, 19.28f, 0.8f, 0.812f, 4.6f, 11.8f, CastleMason.Side.Under);
                f.In(18.32f, 0f, 8.2f, -90f, () => f.Folds(-3.6f, 3.6f, 0.36f, 0.81f, CastleFit.Linen, 0.018f, 0.16f, 0.01f));
                f.Use(CastleStuff.Cloth, CastleFit.Crimson);
                f.m.Box(18.3f, 19.3f, 0.813f, 0.818f, 7.7f, 8.7f, CastleMason.Side.Under);
            });
            foreach (float z in new[] { 5.6f, 6.8f, 8.2f, 9.6f, 10.8f }) f.Chair(19.8f, z, -90f, z == 8.2f ? 2f : 1.35f, z == 8.2f ? CastleFit.Crimson : CastleFit.Blue);
            f.Roast(18.7f, 0.82f, 8.2f, 90f);
            for (int k = 0; k < 6; k++)
            {
                float z = 5.1f + k * 1.24f;
                f.Plate(19.02f, 0.82f, z, CastleFit.Gold, 0.13f);
                f.Cup(18.9f, 0.82f, z + 0.22f, CastleFit.Gold);
                f.Candle(18.65f, 0.82f, z + 0.5f, 0.3f);
            }
            f.Apples(18.65f, 0.82f, 6.5f, new Color32(168, 52, 40, 255));
            f.Loaf(18.7f, 0.82f, 9.9f, 0.15f);
            f.Jug(18.7f, 0.82f, 7.2f, CastleFit.Pewter);
        });
        f.Carpet(15.4f, 8.2f, 2.6f, 4.2f, CastleFit.Crimson, CastleFit.Blue);
        f.In(0f, Step, 0f, 0f, () => f.Before(1, _ => Canopy(f)));
    }

    static void Canopy(CastleFit f)
    {
        foreach (float z in new[] { 6.1f, 11.7f }) f.Woven(z, 2.6f, 0.15f, CastlePictures.Lady, CastlePictures.Dyed);
        foreach (float z in new[] { 1.4f, 5f, 7.2f, 10.6f, 12.8f }) f.Sconce(z, 2.1f);
    }

    static void Tables(CastleFit f)
    {
        foreach (float z in new[] { 4.4f, 8.6f })
        {
            for (int k = 0; k < 3; k++)
            {
                float x = 5.6f + k * 3.1f;
                f.Table(x, z, 3.05f, 0.95f, 0.76f, null, true);
                foreach (float s in new[] { -0.82f, 0.82f }) f.Bench(x, z + s, 2.95f);
                f.Laid(x, 0.765f, z, 2.9f, k + (int)z);
            }
        }
        f.Before(0, _ =>
        {
            foreach (float u in new[] { 6.6f, 11.1f, 17.8f }) f.Sconce(u, 2f);
        });
        f.Before(2, _ =>
        {
            foreach (float u in new[] { 1.4f, 7.9f }) f.Sconce(u, 2f);
        });
        f.Cupboard(19f, 0.05f, 0f, 1.8f, 1.2f);
        for (int k = 0; k < 4; k++) f.Jug(18.4f + k * 0.4f, 1.28f, 0.3f, k % 2 == 0 ? CastleFit.Pewter : CastleFit.Gold, 1.1f);
    }

    static void Hearth(CastleFit f)
    {
        f.In(9.85f, 0f, V, 180f, () =>
        {
            f.Hood(4.1f, 1.05f, 2.05f, 7.1f, CastleFit.PaleStone, () =>
            {
                f.In(0f, 3.55f, 0.94f, 0f, () => f.Shield(0f, 0f, 1.5f, CastleFit.Crimson, CastleFit.Gold, 0));
                foreach (float s in new[] { -1.05f, 1.05f }) f.In(s, 3.35f, 0.94f, 0f, () => f.Shield(0f, 0f, 0.9f, CastleFit.Blue, CastleFit.Gold, 2));
            });
            f.Fire(0f, 0.09f, 0.5f, 0.85f, 15f);
            foreach (float s in new[] { -1.5f, 1.5f }) f.Candle(s, 2.46f, 0.95f, 0.26f);
            f.Soft(() =>
            {
                f.Use(CastleStuff.Timber, CastleFit.PaleOak);
                for (int k = 0; k < 9; k++) f.m.Beam(CastleFit.P(2.75f, 0.09f + 0.15f * (k / 3), 0.28f + 0.17f * (k % 3)), CastleFit.P(3.55f, 0.09f + 0.15f * (k / 3), 0.3f + 0.17f * (k % 3)), 0.14f, 0.14f);
            });
        });
        f.Hound(10.45f, 12.8f, 230f, new Color32(112, 88, 64, 255));
        f.Hound(8.65f, 13f, 110f, new Color32(84, 78, 74, 255));
        f.Hound(11.65f, 12.2f, 330f, new Color32(132, 106, 78, 255), true);
        f.Chair(6.95f, 12.7f, 35f, 1.3f, CastleFit.Green);
        f.Bench(13.55f, 13.1f, 1.7f, -62f);
        f.Soft(() =>
        {
            f.Use(CastleStuff.Fleece, new Color32(176, 160, 134, 255));
            f.m.Loft(new[] { CastleFit.P(8.85f, 0.01f, 13.2f), CastleFit.P(9.85f, 0.02f, 13f), CastleFit.P(11.15f, 0.01f, 12.8f) }, new[] { new Vector2(0.3f, 0.02f), new Vector2(0.75f, 0.03f), new Vector2(0.35f, 0.02f) }, 10);
        });
    }

    static void Company(CastleFit f)
    {
        f.Is(19.75f, 8.2f, -90f, CastleRole.Noble, "drinking, on a seat", 7f, 22.8f, Step);
        f.Is(19.75f, 6.8f, -90f, CastleRole.Noble, "talking, on a seat", 7f, 22.8f, Step);
        f.Is(19.75f, 9.6f, -90f, CastleRole.Noble, "chin in hand, on a seat", 7f, 22.6f, Step);
        f.Is(4.95f, 3.58f, 0f, CastleRole.Man, "eating, on a seat", 7f, 22.6f);
        f.Is(6.15f, 5.22f, 180f, CastleRole.Guard, "talking, on a seat", 7f, 22.6f);
        f.Is(8.95f, 3.58f, 0f, CastleRole.Old, "nodding, on a seat", 7f, 22.6f);
        f.Is(11.55f, 5.22f, 180f, CastleRole.Man, "drinking, on a seat", 7f, 22.6f);
        f.Is(5.35f, 9.42f, 180f, CastleRole.Woman, "talking, on a seat", 7f, 22.6f);
        f.Is(8.15f, 7.78f, 0f, CastleRole.Man, "clapping, on a seat", 7f, 22.8f);
        f.Is(10.75f, 9.42f, 180f, CastleRole.Guard, "eating, on a seat", 7f, 22.6f);
        f.Is(13.90f, 6.4f, 60f, CastleRole.Woman, "a jar on the head, standing", 11f, 22.8f);
        f.Is(7.00f, 12.65f, 35f, CastleRole.Old, "hands on the knees, on a seat", 8f, 22.8f);
    }
}
