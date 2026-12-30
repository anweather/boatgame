using UnityEngine;

// The castle's kitchen (#1824), after Hampton Court's: whitewashed walls gone black above the fires, a brick range on white arches with cauldrons over the coals, great arched hearths with spits, a table as thick as a door, pewter on boards, and overhead whatever is drying. A hatch towards the hall is its door.
public static class CastleRoomKitchen
{
    public const float U = 13.35f, V = 15.9f, H = 5.1f;

    public static void Lay(CastleFit f)
    {
        f.gaps.Add(new CastleGap(0, 6.4f, 1.7f, 3.1f));
        f.gaps.Add(new CastleGap(3, 9.5f, 1.6f, 3.1f));
        f.Window(2.05f, 4.55f, 2.35f, 4.25f, 1.05f, 4.5f, f.Clear);
        f.Window(7.65f, 10.15f, 7.95f, 9.85f, 1.05f, 4.5f, f.Clear);
        f.Window(13.25f, 15.75f, 13.55f, 15.45f, 1.05f, 4.5f, f.Clear);
        f.Lined(H, CastleStuff.Plaster, CastleFit.Limewash);
        f.Finish(0f, 3f, CastleStuff.Plaster, new Color32(226, 216, 196, 255), 0, 2, 3);
        f.Finish(3f, 4.1f, CastleStuff.Plaster, new Color32(178, 164, 142, 255), 0, 2, 3);
        f.Finish(4.1f, H, CastleStuff.Plaster, new Color32(106, 92, 78, 255), 0, 2, 3);
        f.Joists(H, false, 0.8f, 0.5f, CastleFit.Sooty, new Color32(62, 48, 38, 255));
        Floor(f);
        f.Doorway(0, 6.4f, 1.7f, 3.1f, CastleFit.Oak);
        f.Doorway(3, 9.5f, 1.6f, 3.1f, CastleFit.Oak);
        Hearths(f);
        Range(f);
        Boards(f);
        Overhead(f);
        Stores(f);
        f.Is(5.2f, 7.35f, 0f, CastleRole.Woman, "packing a basket, standing", 5.5f, 22.5f);
        f.Is(7.4f, 9.05f, 180f, CastleRole.Man, "packing a basket, standing", 5.5f, 22.5f);
        f.Is(2.05f, 4.4f, -90f, CastleRole.Woman, "stirring a pot", 5.5f, 22.6f);
        f.Is(5.6f, 13.7f, 20f, CastleRole.Smith, "hands on the hips, standing", 5.5f, 22.6f);
        f.Is(6.6f, 3.1f, 0f, CastleRole.Woman, "packing a basket, standing", 6f, 22.4f);
        f.Is(10.4f, 6.6f, 220f, CastleRole.Child, "sweeping", 6.5f, 21f);
    }

    static void Floor(CastleFit f) => f.Soft(() =>
    {
        f.Use(CastleStuff.Flags, new Color32(170, 158, 138, 255));
        f.Toward(Vector3.up, CastleFit.P(0f, 0.014f, 0f), CastleFit.P(U, 0.014f, 0f), CastleFit.P(U, 0.014f, V), CastleFit.P(0f, 0.014f, V));
    });

    static void Hearths(CastleFit f)
    {
        f.Before(2, _ =>
        {
            foreach (float u in new[] { 3.4f, 8.6f })
                f.In(u, 0f, 0f, 0f, () => Arched(f, 1.9f, 1.05f, u > 5f));
        });
        f.Before(2, _ =>
        {
            f.In(3.4f, 0f, 0f, 0f, () =>
            {
                f.Fire(0f, 0.12f, 0.5f, 0.95f, 14f);
                Spit(f);
            });
            f.In(8.6f, 0f, 0f, 0f, () =>
            {
                f.Fire(0f, 0.12f, 0.5f, 0.6f, 9f);
                Cauldron(f, 0f, 0.75f, 0.5f, 0.42f, 1.9f);
            });
        });
        f.Soft(() =>
        {
            f.Use(CastleStuff.Timber, CastleFit.PaleOak);
            for (int k = 0; k < 24; k++) f.m.Beam(CastleFit.P(6.55f + 0.17f * (k % 6), 0.1f + 0.16f * (k / 6), V - 0.14f), CastleFit.P(6.55f + 0.17f * (k % 6), 0.1f + 0.16f * (k / 6), V - 0.86f), 0.15f, 0.15f);
        });
    }

    static void Arched(CastleFit f, float half, float deep, bool _)
    {
        var m = f.m;
        f.Use(CastleStuff.Rubble, new Color32(44, 36, 32, 255));
        f.Sheet(-half, half, 0f, 2.3f, 0.03f);
        f.Use(CastleStuff.Setts, CastleFit.Brick);
        m.Box(-half, half, 0f, 0.1f, 0f, deep + 0.2f, CastleMason.Side.Under | CastleMason.Side.Back);
        var stone = new Color32(212, 200, 176, 255);
        f.Use(CastleStuff.Ashlar, stone);
        foreach (float s in new[] { -1f, 1f }) m.Box(s < 0f ? -half - 0.45f : half, s < 0f ? -half : half + 0.45f, 0f, 2.5f, 0f, deep, CastleMason.Side.Under | CastleMason.Side.Back | CastleMason.Side.Top);
        const int cuts = 10;
        Vector2 On(int k) => new(-half * Mathf.Cos(Mathf.PI * k / cuts), 1.45f + 0.85f * Mathf.Sin(Mathf.PI * k / cuts));
        for (int k = 0; k < cuts; k++)
        {
            Vector2 a = On(k), b = On(k + 1);
            f.Use(CastleStuff.Ashlar, stone);
            f.Toward(Vector3.forward, CastleFit.P(a.x, a.y, deep), CastleFit.P(b.x, b.y, deep), CastleFit.P(b.x, 2.5f, deep), CastleFit.P(a.x, 2.5f, deep));
            f.Use(CastleStuff.Rubble, new Color32(70, 58, 50, 255));
            f.Toward(Vector3.down, CastleFit.P(a.x, a.y, 0f), CastleFit.P(b.x, b.y, 0f), CastleFit.P(b.x, b.y, deep), CastleFit.P(a.x, a.y, deep));
            f.Use(CastleStuff.Ashlar, CastleFit.Shade(stone, k % 2 == 0 ? 1.06f : 0.9f));
            Vector2 c = new(a.x * 1.13f, 1.45f + (a.y - 1.45f) * 1.3f), d = new(b.x * 1.13f, 1.45f + (b.y - 1.45f) * 1.3f);
            f.Toward(Vector3.forward, CastleFit.P(a.x, a.y, deep + 0.03f), CastleFit.P(b.x, b.y, deep + 0.03f), CastleFit.P(d.x, d.y, deep + 0.03f), CastleFit.P(c.x, c.y, deep + 0.03f));
        }
        f.Use(CastleStuff.Ashlar, stone);
        m.Box(-half - 0.6f, half + 0.6f, 2.5f, 2.68f, 0f, deep + 0.14f, CastleMason.Side.Back);
        f.Use(CastleStuff.Plaster, new Color32(134, 118, 100, 255));
        m.Eight(k => CastleFit.P(((k & 1) == 0 ? -1f : 1f) * ((k & 2) == 0 ? half + 0.4f : half * 0.6f), (k & 2) == 0 ? 2.68f : H, (k & 4) == 0 ? 0f : (k & 2) == 0 ? deep : 0.45f), CastleMason.Side.Under | CastleMason.Side.Top | CastleMason.Side.Back);
    }

    static void Spit(CastleFit f) => f.Soft(() =>
    {
        f.Use(CastleStuff.Iron, CastleFit.Black);
        foreach (float s in new[] { -1.45f, 1.45f }) f.m.Beam(CastleFit.P(s, 0.1f, 1.12f), CastleFit.P(s, 1.15f, 0.92f), 0.05f, 0.05f);
        f.m.Beam(CastleFit.P(-1.8f, 0.92f, 0.95f), CastleFit.P(1.62f, 0.92f, 0.95f), 0.03f, 0.03f);
        f.m.Beam(CastleFit.P(-1.8f, 0.92f, 0.95f), CastleFit.P(-1.8f, 0.7f, 0.95f), 0.03f, 0.03f);
        f.Use(CastleStuff.Hide, new Color32(156, 84, 42, 255));
        foreach (float u in new[] { -0.8f, -0.1f, 0.6f }) f.m.Loft(new[] { CastleFit.P(u - 0.24f, 0.92f, 0.95f), CastleFit.P(u - 0.06f, 0.94f, 0.95f), CastleFit.P(u + 0.12f, 0.93f, 0.95f), CastleFit.P(u + 0.25f, 0.92f, 0.95f) }, new[] { Vector2.one * 0.05f, Vector2.one * 0.14f, Vector2.one * 0.12f, Vector2.one * 0.03f }, 9);
        f.Use(CastleStuff.Iron, new Color32(70, 66, 64, 255));
        f.m.Box(-1.1f, 0.9f, 0.12f, 0.17f, 0.95f, 1.22f);
    });

    static void Cauldron(CastleFit f, float x, float y, float z, float r, float hook)
    {
        f.Turned(x, y - r, z, CastleStuff.Iron, new Color32(58, 54, 52, 255), 12, (r * 0.45f, 0f), (r * 0.92f, r * 0.45f), (r, r * 0.85f), (r * 0.78f, r * 1.3f), (r * 0.9f, r * 1.42f));
        f.Soft(() =>
        {
            f.Use(CastleStuff.Hide, new Color32(168, 118, 66, 255));
            f.m.Drum(x, z, r * 0.78f, r * 0.78f, y + r * 0.2f, y + r * 0.26f, 12);
            if (hook <= y) return;
            f.Use(CastleStuff.Iron, CastleFit.Black);
            foreach (float s in new[] { -1f, 1f }) f.m.Beam(CastleFit.P(x + s * r * 0.85f, y + r * 0.4f, z), CastleFit.P(x, y + r * 1.4f, z), 0.022f, 0.022f);
            f.m.Beam(CastleFit.P(x, y + r * 1.4f, z), CastleFit.P(x, hook + 0.3f, z), 0.03f, 0.03f);
        });
    }

    static void Range(CastleFit f)
    {
        var m = f.m;
        const float from = 0.35f, to = 8.1f, deep = 1.15f, high = 0.86f;
        int many = 5;
        f.Use(CastleStuff.Plaster, new Color32(228, 220, 204, 255));
        float each = (to - from) / many;
        for (int k = 0; k <= many; k++)
        {
            float z = from + k * each;
            m.Box(0f, deep, 0f, high - 0.12f, Mathf.Max(from, z - 0.24f), Mathf.Min(to, z + 0.24f), CastleMason.Side.Under | CastleMason.Side.Left | CastleMason.Side.Top);
        }
        m.Box(0f, deep, 0.6f, high - 0.12f, from, to, CastleMason.Side.Left | CastleMason.Side.Top);
        f.Use(CastleStuff.Iron, new Color32(34, 28, 26, 255));
        m.Quad(CastleFit.P(0.2f, 0f, to), CastleFit.P(0.2f, 0f, from), CastleFit.P(0.2f, 0.6f, from), CastleFit.P(0.2f, 0.6f, to));
        f.Use(CastleStuff.Setts, new Color32(164, 90, 64, 255));
        m.Box(-0.01f, deep + 0.05f, high - 0.12f, high, from, to, CastleMason.Side.Left);
        for (int k = 0; k < many; k++)
        {
            float z = from + (k + 0.5f) * each, r = 0.2f + 0.05f * (k * 2 % 3);
            f.Soft(() =>
            {
                f.Use(CastleStuff.Iron, new Color32(26, 22, 20, 255));
                m.Box(0.32f, 0.88f, high, high + 0.006f, z - 0.3f, z + 0.3f, CastleMason.Side.Under);
                for (int c = 0; c < 12; c++)
                {
                    f.Use(CastleStuff.Lamp, c % 3 == 0 ? new Color32(236, 98, 26, 255) : new Color32(160, 34, 10, 255));
                    m.Cube(0.36f + 0.48f * f.Dice(c, k + 30), high + 0.006f, z - 0.25f + 0.5f * f.Dice(c, k + 40), 0.09f, 0.035f, 0.07f, CastleMason.Side.Under);
                }
                f.Use(CastleStuff.Iron, CastleFit.Black);
                for (int c = 0; c < 3; c++)
                {
                    Vector2 a = CastleMason.Round(r * 1.05f, c * 120f + 30f);
                    m.Beam(CastleFit.P(0.6f + a.x, high, z + a.y), CastleFit.P(0.6f + a.x * 0.8f, high + 0.24f, z + a.y * 0.8f), 0.03f, 0.03f);
                }
            });
            if (k % 2 == 0) Cauldron(f, 0.6f, high + 0.22f + r, z, r * 1.25f, 0f);
            else f.Turned(0.6f, high + 0.22f, z, CastleStuff.Gilt, CastleFit.Copper, 11, (r * 1.1f, 0f), (r * 1.25f, 0.16f), (r * 1.3f, 0.18f));
        }
        for (int k = 0; k < 4; k++) f.Jug(0.18f, high, from + (k + 1) * each, k % 2 == 0 ? CastleFit.Clay : new Color32(140, 122, 88, 255), 1f);
        f.Coals(0.6f, high + 0.12f, (from + to) * 0.5f, 5f);
        f.Before(3, _ =>
        {
            for (int k = 0; k < 9; k++) f.Pan(V - 0.9f - k * 0.84f, 1.95f, 0.14f + 0.055f * (k * 2 % 3));
            f.Soft(() =>
            {
                f.Wood(CastleFit.Oak);
                f.m.Box(V - to, V - from, 2.42f, 2.5f, 0f, 0.08f);
            });
        });
    }

    static void Boards(CastleFit f)
    {
        f.Wood(CastleFit.PaleOak);
        f.m.Cube(6.4f, 0.76f, 8.2f, 4.6f, 0.13f, 1.25f);
        f.Wood(CastleFit.Oak);
        foreach (float x in new[] { 4.4f, 8.4f })
            foreach (float z in new[] { 7.75f, 8.65f }) f.m.Cube(x, 0f, z, 0.17f, 0.76f, 0.17f, CastleMason.Side.Under | CastleMason.Side.Top);
        f.m.Cube(6.4f, 0.18f, 8.2f, 4f, 0.05f, 0.95f);
        for (int k = 0; k < 5; k++) f.Bowl(4.8f + 0.8f * k, 0.23f, 8.2f, k % 2 == 0 ? CastleFit.Clay : new Color32(196, 178, 142, 255), 0.22f);
        const float y = 0.89f;
        f.Roast(4.9f, y, 8.4f, 20f);
        f.Apples(5.7f, y, 8.55f, new Color32(172, 58, 40, 255), 0.17f);
        f.Bowl(6.35f, y, 8.5f, new Color32(204, 188, 154, 255), 0.21f);
        for (int k = 0; k < 6; k++) f.Turned(7.1f + 0.24f * (k % 3), y, 8.42f + 0.25f * (k / 3), CastleStuff.Straw, new Color32(206, 170, 112, 255), 10, (0.09f, 0f), (0.1f, 0.07f), (0.112f, 0.085f), (0.02f, 0.1f));
        for (int k = 0; k < 3; k++) f.Loaf(8.25f, y, 7.9f + 0.29f * k, 0.13f);
        f.Jug(4.4f, y, 7.9f, CastleFit.Clay, 1.2f);
        f.Candle(6.2f, y, 7.95f, 0.2f);
        f.Soft(() =>
        {
            f.Use(CastleStuff.Leaf, new Color32(112, 138, 64, 255));
            for (int k = 0; k < 5; k++) f.m.Loft(new[] { CastleFit.P(5.3f + 0.21f * k, y, 7.86f), CastleFit.P(5.3f + 0.21f * k, y + 0.09f, 7.86f), CastleFit.P(5.3f + 0.21f * k, y + 0.17f, 7.86f) }, new[] { Vector2.one * 0.06f, Vector2.one * 0.1f, Vector2.one * 0.03f }, 7);
            f.Use(CastleStuff.Iron, CastleFit.Steel);
            f.m.Box(6.7f, 6.98f, y, y + 0.008f, 7.86f, 7.92f);
        });
        f.Table(11.9f, 6.1f, 0.9f, 2.6f, 0.86f, CastleFit.PaleOak);
        for (int k = 0; k < 4; k++) f.Bowl(11.8f, 0.865f, 5.2f + 0.58f * k, k % 2 == 0 ? CastleFit.Pewter : CastleFit.Clay, 0.2f);
        f.Table(6.9f, 3.9f, 2.6f, 1.05f, 0.84f, CastleFit.PaleOak, true);
        for (int k = 0; k < 8; k++) f.Turned(5.95f + 0.3f * (k % 4), 0.845f, 3.72f + 0.32f * (k / 4), CastleStuff.Straw, new Color32(212, 178, 120, 255), 10, (0.1f, 0f), (0.115f, 0.08f), (0.125f, 0.095f), (0.02f, 0.115f));
        f.Bowl(7.75f, 0.845f, 3.8f, new Color32(214, 202, 176, 255), 0.22f);
        f.Jug(7.95f, 0.845f, 4.2f, CastleFit.Pewter);
        f.Barrel(9.2f, 3.4f, 0.4f, 0.55f, 0f, CastleFit.Oak);
        f.Turned(9f, 0f, 4.4f, CastleStuff.Straw, new Color32(156, 122, 76, 255), 10, (0.3f, 0f), (0.38f, 0.3f), (0.34f, 0.29f));
        for (int k = 0; k < 6; k++) f.Loaf(8.85f + 0.2f * (k % 3), 0.22f + 0.05f * (k / 3), 4.3f + 0.2f * (k / 3), 0.12f);
        f.Stool(5.2f, 4f);
        f.Sack(4.6f, 1.7f, 1.05f);
        f.Stool(9.4f, 9.4f);
        f.Stool(3.6f, 9.2f);
    }

    static void Overhead(CastleFit f)
    {
        for (int row = 0; row < 3; row++)
        {
            float x = 4.2f + 2.3f * row;
            f.Soft(() =>
            {
                f.Use(CastleStuff.Timber, CastleFit.Sooty);
                f.m.Beam(CastleFit.P(x, 3.35f, 4.2f), CastleFit.P(x, 3.35f, 12.2f), 0.06f, 0.06f);
                foreach (float z in new[] { 4.6f, 8.2f, 11.8f }) f.m.Beam(CastleFit.P(x, 3.35f, z), CastleFit.P(x, H - 0.25f, z), 0.03f, 0.03f);
            });
            for (int k = 0; k < 15; k++) f.HungFrom(x, 3.33f, 4.5f + 0.52f * k, (int)(f.Dice(k, row + 60) * 5f), 0.9f + 0.4f * f.Dice(k, row + 70));
        }
        f.Lantern(9.8f, 2.6f, 8.2f, H - 0.2f);
        f.Lantern(4.2f, 2.45f, 2.6f, H - 0.2f);
    }

    static void Stores(CastleFit f)
    {
        f.Before(0, _ =>
        {
            f.In(3.1f, 0f, 0.03f, 0f, () => f.Shelves(4f, 0.9f, 2.7f, 0.36f, 4, (y, _, r) =>
            {
                for (float u = -1.8f; u < 1.85f; u += 0.3f)
                    if (r == 3 || f.Dice((int)(u * 10f) + 40, r) < 0.35f) f.Jug(u, y, 0.19f, f.Dice((int)(u * 9f), r + 9) < 0.5f ? CastleFit.Clay : new Color32(176, 158, 120, 255), 0.85f);
                    else f.Soft(() =>
                    {
                        f.Use(CastleStuff.Hide, CastleFit.Pewter);
                        for (int k = 0; k < 3; k++) f.m.Drum(u, 0.19f, 0.09f, 0.135f, y + 0.035f * k, y + 0.035f * k + 0.03f, 9);
                    });
            }, CastleFit.Oak));
            f.In(3.1f, 0f, 0.3f, 0f, () => f.Table(0f, 0f, 4f, 0.6f, 0.84f, CastleFit.Oak));
            f.In(10.6f, 0f, 0.35f, 0f, () =>
            {
                f.Use(CastleStuff.Ashlar, CastleFit.PaleStone);
                f.m.Box(-1.2f, 1.2f, 0f, 0.62f, -0.3f, 0.45f, CastleMason.Side.Under | CastleMason.Side.Back);
                f.m.Box(-1.25f, 1.25f, 0.62f, 0.82f, -0.34f, -0.24f, CastleMason.Side.Back);
                foreach (float s in new[] { -1.2f, 1.1f }) f.m.Box(s - 0.02f, s + 0.12f, 0.62f, 0.8f, -0.3f, 0.48f);
                f.m.Box(-1.2f, 1.2f, 0.62f, 0.8f, 0.38f, 0.5f);
                f.Use(CastleStuff.Water, new Color32(96, 122, 126, 255));
                f.Toward(Vector3.up, CastleFit.P(-1.1f, 0.74f, -0.25f), CastleFit.P(1.1f, 0.74f, -0.25f), CastleFit.P(1.1f, 0.74f, 0.38f), CastleFit.P(-1.1f, 0.74f, 0.38f));
            });
        });
        for (int k = 0; k < 4; k++) f.Turned(9.7f + 0.42f * k, 0.82f, 0.12f, CastleStuff.Hide, CastleFit.Pewter, 9, (0.1f, 0f), (0.14f, 0.03f), (0.1f, 0.05f));
        f.Sack(0.55f, 11.3f);
        f.Sack(0.6f, 11.95f, 1.1f);
        f.Sack(1.15f, 11.6f, 0.9f, 0f, false);
        foreach (float z in new[] { 12.8f, 13.6f, 14.4f }) f.Barrel(0.48f, z, 0.36f, 0.95f);
        f.Barrel(1.25f, 14.6f, 0.3f, 0.8f);
        f.Barrel(12.6f, 11.7f, 0.42f, 0.7f, 0f, CastleFit.Oak);
        f.Barrel(12.5f, 12.6f, 0.34f, 0.9f);
        f.Turned(9.3f, 0f, 12.9f, CastleStuff.Timber, new Color32(128, 96, 64, 255), 10, (0.42f, 0f), (0.38f, 0.1f), (0.38f, 0.72f));
        f.Soft(() =>
        {
            f.Use(CastleStuff.Iron, CastleFit.Steel);
            f.m.Box(9.2f, 9.36f, 0.72f, 0.92f, 12.88f, 12.9f);
            f.Use(CastleStuff.Timber, CastleFit.PaleOak);
            f.m.Beam(CastleFit.P(9.28f, 0.92f, 12.89f), CastleFit.P(9.28f, 1.12f, 12.89f), 0.03f, 0.03f);
        });
        foreach (var (x, z) in new[] { (10.6f, 1.6f), (11.5f, 1.7f), (12.3f, 1.4f) })
        {
            f.Turned(x, 0f, z, CastleStuff.Straw, new Color32(156, 122, 76, 255), 10, (0.27f, 0f), (0.34f, 0.3f), (0.3f, 0.29f));
            f.Soft(() =>
            {
                f.Use(CastleStuff.Leaf, x < 11f ? new Color32(120, 146, 70, 255) : x < 12f ? new Color32(204, 118, 48, 255) : new Color32(190, 160, 104, 255));
                for (int k = 0; k < 8; k++)
                {
                    Vector2 a = CastleMason.Round(k == 7 ? 0f : 0.19f, k * 52f);
                    f.m.Loft(new[] { CastleFit.P(x + a.x, 0.24f, z + a.y), CastleFit.P(x + a.x, 0.33f, z + a.y), CastleFit.P(x + a.x, 0.41f, z + a.y) }, new[] { Vector2.one * 0.06f, Vector2.one * 0.1f, Vector2.one * 0.03f }, 6);
                }
            });
        }
        f.Hound(3.6f, 11.6f, 20f, new Color32(120, 92, 66, 255));
    }
}
