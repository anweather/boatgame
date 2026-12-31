using UnityEngine;

// The smithy (#1824): the forge with its bellows, an anvil on an oak stump, tools in rows on both walls, stock in its rack, what is finished hung from beams black as the coal, and a bench at the street side that is worked from within and bought from without; behind it the room the smith lives in.
public static class CastleRoomSmithy
{
    static readonly Color32 Sooty = new(46, 38, 32, 255), Iron = new(50, 48, 50, 255);
    const float Forge = 2.7f;

    public static void Lay(CastleFit f)
    {
        float u = f.U, v = f.V;
        f.gaps.Add(new CastleGap(0, u - 4.8f, 1f, 2.05f));
        f.Pane(2, u * 0.5f, u - 1f, 0.1f, 3f, 0.05f, false);
        f.Pane(1, v * 0.5f, v - 1f, 0.1f, 3f, 0.05f, false);
        f.gaps.RemoveRange(1, 2);
        f.Joists(3.45f, false, 0.8f, 0.36f, Sooty, new Color32(58, 48, 40, 255));
        f.Finish(0f, 1.5f, CastleStuff.Rubble, new Color32(146, 130, 112, 255), 0, 3);
        f.Finish(1.5f, 3.4f, CastleStuff.Rubble, new Color32(88, 76, 66, 255), 0, 3);
        Floor(f, u, v);
        Fire(f);
        Anvil(f);
        Tools(f, u, v);
        Stock(f, u, v);
        Bench(f, u, v);
        f.Lantern(u * 0.62f, 2.15f, 2.3f, 3.3f);
        f.Lantern(u - 1.6f, 2.15f, v - 1f, 3.3f);
        f.Lantern(1.3f, 2.15f, v - 1.2f, 3.3f);
        f.Is(4.5f, 2.98f, 180f, CastleRole.Smith, "hammering", 6.5f, 22.6f);
        f.Is(5.6f, 1.1f, 250f, CastleRole.Groom, "hands on the hips, standing", 7f, 22.6f);
        f.Is(u - 2.4f, v - 1.75f, 0f, CastleRole.Woman, "packing a basket, standing", 7.5f, 18f);
    }

    static void Floor(CastleFit f, float u, float v) => f.Soft(() =>
    {
        f.Use(CastleStuff.Setts, new Color32(112, 100, 86, 255));
        f.Toward(Vector3.up, CastleFit.P(0f, 0.015f, 0f), CastleFit.P(u, 0.015f, 0f), CastleFit.P(u, 0.015f, v), CastleFit.P(0f, 0.015f, v));
        for (int k = 0; k < 26; k++)
        {
            f.Use(CastleStuff.Gravel, CastleFit.Shade(new Color32(78, 68, 60, 255), 0.85f + 0.3f * f.Dice(k, 1)));
            float x = Forge + 3.4f * (f.Dice(k, 2) - 0.4f), z = 1.7f + 2.2f * f.Dice(k, 3), r = 0.2f + 0.35f * f.Dice(k, 4);
            for (int n = 0; n < 6; n++)
            {
                Vector2 a = CastleMason.Round(r * (0.7f + 0.5f * f.Dice(k * 6 + n, 5)), n * 60f), b = CastleMason.Round(r * (0.7f + 0.5f * f.Dice(k * 6 + (n + 1) % 6, 5)), n * 60f + 60f);
                f.Toward(Vector3.up, CastleFit.P(x, 0.02f, z), CastleFit.P(Mathf.Max(0.1f, x + a.x), 0.02f, z + a.y), CastleFit.P(Mathf.Max(0.1f, x + b.x), 0.02f, z + b.y));
            }
        }
    });

    static void Fire(CastleFit f)
    {
        f.Soft(() =>
        {
            f.Use(CastleStuff.Setts, new Color32(118, 74, 58, 255));
            f.m.Box(Forge - 1.14f, Forge + 1.14f, 1f, 1.09f, 0.02f, 1.55f, CastleMason.Side.Under);
            f.Use(CastleStuff.Rubble, new Color32(34, 28, 26, 255));
            f.m.Box(Forge - 0.75f, Forge + 0.75f, 1.09f, 1.11f, 0.2f, 1.3f, CastleMason.Side.Under);
            for (int k = 0; k < 40; k++)
            {
                f.Use(k % 5 == 0 ? CastleStuff.Lamp : CastleStuff.Iron, k % 5 == 0 ? new Color32(214, 66, 14, 255) : new Color32(30, 27, 26, 255));
                Vector2 a = CastleMason.Round(0.62f * Mathf.Sqrt(f.Dice(k, 11)), 360f * f.Dice(k, 12));
                f.m.Cube(Forge + a.x, 1.1f, 0.75f + a.y * 0.75f, 0.13f, 0.05f + 0.13f * (1f - a.magnitude / 0.62f), 0.11f, CastleMason.Side.Under);
            }
            f.Use(CastleStuff.Lamp, new Color32(255, 190, 96, 255));
            f.m.Beam(CastleFit.P(Forge + 0.1f, 1.25f, 0.8f), CastleFit.P(Forge + 0.55f, 1.22f, 1.1f), 0.04f, 0.04f);
            f.Use(CastleStuff.Iron, Iron);
            f.m.Beam(CastleFit.P(Forge + 0.5f, 1.22f, 1.07f), CastleFit.P(Forge + 1.05f, 1.2f, 1.44f), 0.035f, 0.035f);
        });
        f.Fire(Forge, 1.1f, 0.75f, 0.38f, 10f);
        f.In(0.95f, 0f, 1f, 90f, () =>
        {
            f.Use(CastleStuff.Timber, CastleFit.Oak);
            foreach (float s in new[] { -0.5f, 0.5f })
                foreach (float z in new[] { -0.55f, 0.45f }) f.m.Cube(s, 0f, z, 0.1f, z < 0f ? 1.75f : 1.2f, 0.1f, CastleMason.Side.Under);
            f.Wood(CastleFit.Oak);
            f.m.Eight(k => CastleFit.P(((k & 1) == 0 ? -1f : 1f) * ((k & 4) == 0 ? 0.46f : 0.1f), 1.02f + ((k & 2) == 0 ? 0f : 0.05f), (k & 4) == 0 ? -0.6f : 0.62f));
            f.m.Eight(k => CastleFit.P(((k & 1) == 0 ? -1f : 1f) * ((k & 4) == 0 ? 0.46f : 0.1f), ((k & 4) == 0 ? 1.56f : 1.14f) + ((k & 2) == 0 ? 0f : 0.05f), (k & 4) == 0 ? -0.6f : 0.62f));
            f.Soft(() =>
            {
                f.Use(CastleStuff.Hide, new Color32(92, 58, 38, 255));
                for (int n = 0; n < 4; n++)
                {
                    float a = 1.07f + 0.12f * n, b = a + 0.12f, w = n % 2 == 0 ? 0.42f : 0.34f, x = n % 2 == 0 ? 0.34f : 0.42f;
                    f.m.Eight(k => CastleFit.P(((k & 1) == 0 ? -1f : 1f) * ((k & 4) == 0 ? (k & 2) == 0 ? w : x : 0.08f), (k & 4) == 0 ? (k & 2) == 0 ? a : b : 1.08f + 0.02f * n, (k & 4) == 0 ? -0.57f : 0.58f), CastleMason.Side.Under | CastleMason.Side.Top);
                }
                f.Use(CastleStuff.Timber, CastleFit.PaleOak);
                f.m.Beam(CastleFit.P(0f, 1.95f, -0.9f), CastleFit.P(0f, 2.15f, 0.9f), 0.07f, 0.07f);
                f.m.Beam(CastleFit.P(0f, 1.97f, -0.7f), CastleFit.P(0f, 1.6f, -0.55f), 0.025f, 0.025f);
                f.m.Beam(CastleFit.P(0f, 2.15f, 0.88f), CastleFit.P(0f, 1.5f, 0.88f), 0.02f, 0.02f);
            });
        });
    }

    static void Anvil(CastleFit f) => f.In(4.5f, 0f, 2.15f, 90f, () =>
    {
        f.Use(CastleStuff.Timber, new Color32(118, 86, 56, 255));
        f.m.Drum(0f, 0f, 0.31f, 0.28f, 0f, 0.5f, 11);
        f.Soft(() =>
        {
            f.Use(CastleStuff.Iron, Sooty);
            f.m.Drum(0f, 0f, 0.31f, 0.31f, 0.34f, 0.39f, 11, 0f, false);
            f.Use(CastleStuff.Iron, Iron);
            f.m.Box(-0.13f, 0.13f, 0.5f, 0.58f, -0.2f, 0.2f, CastleMason.Side.Under);
            f.m.Box(-0.075f, 0.075f, 0.58f, 0.68f, -0.12f, 0.12f, CastleMason.Side.Under | CastleMason.Side.Top);
            f.Use(CastleStuff.Iron, new Color32(112, 112, 116, 255));
            f.m.Box(-0.085f, 0.085f, 0.68f, 0.82f, -0.3f, 0.2f);
            f.m.Loft(new[] { CastleFit.P(0f, 0.765f, 0.19f), CastleFit.P(0f, 0.77f, 0.34f), CastleFit.P(0f, 0.785f, 0.52f) }, new[] { new Vector2(0.075f, 0.05f), new Vector2(0.055f, 0.04f), new Vector2(0.008f, 0.008f) }, 9);
            f.Use(CastleStuff.Lamp, new Color32(255, 150, 60, 255));
            f.m.Beam(CastleFit.P(0.02f, 0.835f, -0.16f), CastleFit.P(-0.05f, 0.835f, 0.12f), 0.035f, 0.03f);
            f.Use(CastleStuff.Timber, CastleFit.PaleOak);
            f.m.Beam(CastleFit.P(0.36f, 0f, -0.3f), CastleFit.P(0.24f, 0.86f, -0.18f), 0.04f, 0.04f);
            f.Use(CastleStuff.Iron, Iron);
            f.m.Cube(0.37f, 0f, -0.31f, 0.22f, 0.12f, 0.12f);
        });
    });

    static void Tools(CastleFit f, float u, float v)
    {
        void Row(float from, float to, float y, int seed)
        {
            f.Wood(Sooty);
            f.m.Box(from, to, y, y + 0.09f, 0f, 0.05f, CastleMason.Side.Back);
            int k = seed;
            for (float x = from + 0.16f; x < to - 0.08f; x += 0.27f) f.Tool(x, y, k++ % 5 is var t && t == 3 ? 1 : t);
        }
        f.Before(0, _ =>
        {
            Row(4.1f, 5.9f, 2f, 0);
            Row(7.4f, u - 0.3f, 2.1f, 2);
            Row(7.4f, u - 0.3f, 1.35f, 0);
        });
        f.Before(3, _ =>
        {
            Row(0.3f, v - 2.3f, 2.25f, 1);
            Row(0.3f, v - 2.3f, 1.5f, 3);
        });
        f.Soft(() =>
        {
            for (int k = 0; k < 14; k++)
            {
                float x = 3.8f + 0.5f * k;
                if (x > u - 0.5f) break;
                f.Use(CastleStuff.Iron, Iron);
                f.m.Beam(CastleFit.P(x, 3.1f, 1.5f + 0.9f * (k % 3)), CastleFit.P(x, 2.75f - 0.2f * (k % 2), 1.5f + 0.9f * (k % 3)), 0.012f, 0.012f);
                f.In(x, 2.72f - 0.2f * (k % 2), 1.45f + 0.9f * (k % 3), 0f, () => Hook(f, k));
            }
        });
    }

    static void Hook(CastleFit f, int k)
    {
        if (k % 3 == 0) f.Tool(0f, 0f, 2);
        else if (k % 3 == 1) f.Turned(0f, -0.26f, 0.05f, CastleStuff.Iron, Iron, 9, (0.08f, 0f), (0.15f, 0.07f), (0.16f, 0.2f), (0.13f, 0.26f));
        else
            for (int n = 0; n < 7; n++) f.m.Beam(CastleFit.P(0.025f * (n % 2 * 2 - 1), -0.08f * n, 0.05f), CastleFit.P(-0.025f * (n % 2 * 2 - 1), -0.08f * n - 0.08f, 0.05f), 0.022f, 0.022f);
    }

    static void Stock(CastleFit f, float u, float v)
    {
        f.Before(3, _ =>
        {
            f.Use(CastleStuff.Timber, CastleFit.Oak);
            foreach (float x in new[] { 0.35f, 2.15f })
            {
                f.m.Box(x - 0.05f, x + 0.05f, 0f, 1.2f, 0.02f, 0.1f, CastleMason.Side.Under);
                foreach (float y in new[] { 0.35f, 0.72f, 1.08f }) f.m.Box(x - 0.04f, x + 0.04f, y, y + 0.06f, 0.1f, 0.5f);
            }
            f.Soft(() =>
            {
                for (int k = 0; k < 24; k++)
                {
                    f.Use(CastleStuff.Iron, CastleFit.Shade(Iron, 0.75f + 0.5f * f.Dice(k, 21)));
                    float y = 0.43f + 0.37f * (k / 8), z = 0.14f + 0.045f * (k % 8), end = 2.3f + 0.4f * f.Dice(k, 22);
                    f.m.Beam(CastleFit.P(0.1f, y, z), CastleFit.P(end, y, z), 0.03f, 0.03f);
                }
            });
        });
        f.Barrel(0.55f, 2.3f, 0.36f, 0.72f);
        f.Soft(() =>
        {
            f.Use(CastleStuff.Water, new Color32(58, 72, 78, 255));
            f.m.Drum(0.55f, 2.3f, 0.3f, 0.3f, 0.7f, 0.735f, 10);
            f.Use(CastleStuff.Rubble, new Color32(32, 29, 28, 255));
            for (int k = 0; k < 46; k++)
            {
                Vector2 a = CastleMason.Round(0.75f * Mathf.Sqrt(f.Dice(k, 31)), 360f * f.Dice(k, 32));
                f.In(5.9f + a.x * 0.7f, Mathf.Max(0f, 0.3f - 0.42f * a.magnitude), 0.5f + a.y * 0.55f, 90f * f.Dice(k, 33), () => f.m.Cube(0f, 0f, 0f, 0.17f, 0.13f, 0.14f));
            }
            Wheel(f, u - 0.5f, 0.5f);
        });
        f.Barrel(u - 1.5f, 0.5f, 0.32f, 0.85f);
        f.Barrel(u - 2.2f, 0.45f, 0.3f, 0.8f);
        f.Stool(6.8f, 2.7f, 0.46f);
        f.In(8f, 0f, 1.9f, 0f, () =>
        {
            f.Wood(CastleFit.Oak);
            foreach (float s in new[] { -0.3f, 0.3f })
            {
                f.m.Beam(CastleFit.P(s, 0f, -0.35f), CastleFit.P(s, 0.72f, -0.05f), 0.08f, 0.08f);
                f.m.Beam(CastleFit.P(s, 0f, 0.35f), CastleFit.P(s, 0.72f, 0.05f), 0.08f, 0.08f);
            }
            f.Soft(() =>
            {
                f.Use(CastleStuff.Iron, Iron);
                f.m.Beam(CastleFit.P(-0.48f, 0.68f, 0f), CastleFit.P(0.55f, 0.68f, 0f), 0.04f, 0.04f);
                f.Use(CastleStuff.Ashlar, new Color32(170, 162, 148, 255));
                f.m.Loft(new[] { CastleFit.P(-0.08f, 0.68f, 0f), CastleFit.P(0.08f, 0.68f, 0f) }, new[] { Vector2.one * 0.4f, Vector2.one * 0.4f }, 18);
            });
        });
    }

    static void Wheel(CastleFit f, float x, float z)
    {
        for (int k = 0; k < 14; k++)
        {
            Vector2 a = CastleMason.Round(0.62f, k * 360f / 14f), b = CastleMason.Round(0.62f, (k + 1) * 360f / 14f);
            f.Use(CastleStuff.Timber, CastleFit.PaleOak);
            f.m.Beam(CastleFit.P(x, 0.68f + a.y, z + a.x * 0.98f), CastleFit.P(x, 0.68f + b.y, z + b.x * 0.98f), 0.07f, 0.09f, CastleMason.Side.Ends);
            if (k % 2 == 0) f.m.Beam(CastleFit.P(x, 0.68f, z), CastleFit.P(x, 0.68f + a.y, z + a.x), 0.045f, 0.045f);
        }
        f.m.Beam(CastleFit.P(x - 0.12f, 0.68f, z), CastleFit.P(x + 0.12f, 0.68f, z), 0.16f, 0.16f);
    }

    static void Bench(CastleFit f, float u, float v)
    {
        float x = u - 2.4f, z = v - 1.05f;
        f.Wood(new Color32(132, 98, 64, 255));
        f.m.Cube(x, 0.8f, z, 3.4f, 0.11f, 0.85f);
        f.Use(CastleStuff.Timber, CastleFit.Oak);
        foreach (float s in new[] { -1.5f, 1.5f })
            foreach (float d in new[] { -0.3f, 0.3f }) f.m.Cube(x + s, 0f, z + d, 0.13f, 0.8f, 0.13f, CastleMason.Side.Under | CastleMason.Side.Top);
        f.m.Cube(x, 0.2f, z, 3f, 0.05f, 0.6f);
        for (int k = 0; k < 6; k++) f.Turned(x - 1.2f + 0.48f * k, 0.25f, z, CastleStuff.Iron, Iron, 9, (0.09f, 0f), (0.17f, 0.08f), (0.18f, 0.22f), (0.15f, 0.21f));
        f.Soft(() =>
        {
            f.Use(CastleStuff.Iron, Iron);
            f.m.Box(x + 1.2f, x + 1.42f, 0.91f, 1.12f, z - 0.36f, z - 0.18f);
            f.m.Beam(CastleFit.P(x + 1.31f, 1f, z - 0.6f), CastleFit.P(x + 1.31f, 1f, z - 0.2f), 0.035f, 0.035f);
            for (int k = 0; k < 5; k++)
                f.In(x - 1.35f + 0.44f * k, 0.93f, z + 0.12f, 0f, () =>
                {
                    f.Use(CastleStuff.Iron, k % 2 == 0 ? CastleFit.Steel : Iron);
                    if (k % 2 == 0) f.m.Beam(CastleFit.P(-0.12f, 0f, -0.18f), CastleFit.P(0.1f, 0f, 0.2f), 0.05f, 0.012f);
                    else
                        for (int n = 0; n < 6; n++)
                        {
                            Vector2 a = CastleMason.Round(0.09f, -30f + n * 42f), b = CastleMason.Round(0.09f, 12f + n * 42f);
                            f.m.Beam(CastleFit.P(a.x, 0f, a.y), CastleFit.P(b.x, 0f, b.y), 0.03f, 0.02f);
                        }
                });
        });
        f.Bowl(x + 0.85f, 0.91f, z + 0.15f, CastleFit.Oak, 0.15f);
        f.Candle(x + 1.55f, 0.91f, z + 0.2f, 0.2f);
    }

    public static void Home(CastleFit f)
    {
        f.gaps.Add(new CastleGap(2, f.U - 4.38f, 1f, 2.05f));
        f.Way(2, f.U - 4.38f);
        f.Pane(0, f.U * 0.5f, 0.9f, 1.1f, 0.9f);
        f.Finish(0f, f.H, CastleStuff.Plaster, new Color32(206, 186, 150, 255), 0, 1, 2, 3);
        f.Joists(f.H, false, 0.8f, 0.34f, new Color32(74, 54, 40, 255), new Color32(120, 92, 62, 255));
        f.In(1.2f, 0f, 0.05f, 0f, () => f.Housed(0f, 0f, 0f, 1.7f, 2.1f, 2.4f, CastleFit.Blue, CastleFit.Linen));
        f.Table(f.U - 3f, 1.4f, 1.3f, 0.8f);
        f.Laid(f.U - 3f, 0.765f, 1.4f, 1.2f, 2);
        f.Stool(f.U - 3.9f, 1.3f);
        f.Stool(f.U - 2.1f, 1.5f);
        f.Cupboard(f.U - 0.05f, 1.4f, -90f, 1.6f, 1.7f, CastleFit.Oak);
        f.Chest(3.6f, 0.4f, 0f, 1.1f);
        f.Carpet(3.4f, 1.6f, 1.6f, 1.2f, CastleFit.Green, CastleFit.Crimson);
        f.Lantern(f.U - 4.4f, 2.1f, 1.4f, f.H - 0.15f);
        f.Before(0, _ => f.In(f.U - 2.6f, 0f, 0.02f, 0f, () => f.Shelves(1.8f, 1.4f, 2.4f, 0.26f, 2, (y, _, r) =>
        {
            for (int k = 0; k < 6; k++) f.Jug(-0.72f + 0.28f * k, y, 0.14f, k % 2 == 0 ? CastleFit.Clay : CastleFit.Pewter, 0.75f);
        }, CastleFit.Oak)));
    }
}
