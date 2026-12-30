using UnityEngine;

// The castle's armoury (#1824): swords fanned on the wall, a row of shields of the town's houses, spears in racks, harness on stands one walks between, helmets on a board, quivers and a grindstone still wet, under beams low enough to touch with a spear.
public static class CastleRoomArms
{
    public const float U = 13.35f, V = 11.7f, H = 4.5f;

    public static void Lay(CastleFit f)
    {
        f.gaps.Add(new CastleGap(0, 6.4f, 1.7f, 3.1f));
        f.gaps.Add(new CastleGap(3, 9.5f, 1.6f, 3.1f));
        f.Window(2.05f, 4.55f, 2.35f, 4.25f, 1.05f, 4f, f.Clear);
        f.Window(7.65f, 10.15f, 7.95f, 9.85f, 1.05f, 4f, f.Clear);
        f.Lined(H, CastleStuff.Ashlar, CastleFit.PaleStone);
        f.Finish(0f, H, CastleStuff.Ashlar, new Color32(196, 184, 160, 255), 0, 2, 3);
        f.Joists(H, false, 0.75f, 0.44f, new Color32(82, 58, 42, 255), new Color32(104, 78, 54, 255));
        f.Soft(() =>
        {
            f.Use(CastleStuff.Setts, new Color32(150, 104, 80, 255));
            f.Toward(Vector3.up, CastleFit.P(0f, 0.014f, 0f), CastleFit.P(U, 0.014f, 0f), CastleFit.P(U, 0.014f, V), CastleFit.P(0f, 0.014f, V));
        });
        f.Doorway(0, 6.4f, 1.7f, 3.1f, CastleFit.Oak);
        f.Doorway(3, 9.5f, 1.6f, 3.1f, CastleFit.Oak);
        Walls(f);
        Racks(f);
        foreach (var (x, z, turn) in new[] { (4.1f, 7.7f, 180f), (6f, 7.7f, 180f), (7.9f, 7.7f, 180f), (4.1f, 9.7f, 0f), (6f, 9.7f, 0f), (7.9f, 9.7f, 0f) }) Harness(f, x, z, turn, (int)(x * 3f + z));
        Bench(f);
        f.Wheel(6f, 2.75f, 5.4f, 0.75f, 8, H - 0.2f);
        f.Carpet(6f, 8.7f, 5.6f, 0.9f, CastleFit.Crimson, new Color32(70, 48, 40, 255));
        f.Is(10.9f, 6.35f, 90f, CastleRole.Smith, "hands on the hips, standing", 8f, 22.6f);
        f.Is(9.6f, 5.3f, 70f, CastleRole.Guard, "talking, standing", 8f, 22.6f);
        f.Is(2.6f, 5.2f, 0f, CastleRole.Archer, "listening, standing", 9f, 22f);
    }

    static void Walls(CastleFit f)
    {
        f.Before(2, _ =>
        {
            foreach (float u in new[] { 3.2f, 10.2f })
            {
                for (int k = 0; k < 14; k++)
                {
                    Vector2 a = CastleMason.Round(1f, k * 360f / 14f + 6f);
                    f.Sword(CastleFit.P(u + a.x * 1.2f, 2.75f + a.y * 1.2f, 0.06f), CastleFit.P(u + a.x * 0.28f, 2.75f + a.y * 0.28f, 0.06f));
                }
                f.Shield(u, 2.75f, 0.75f, CastleFit.Crimson, CastleFit.Gold, 0);
            }
            for (int k = 0; k < 4; k++) f.Shield(5.1f + k * 1.07f, 3.05f, 1f, CastleFit.Dyes[k], k % 2 == 0 ? CastleFit.Gold : CastleFit.Linen, k + 1);
            f.Soft(() =>
            {
                f.Wood(CastleFit.Oak);
                f.m.Box(4.5f, 8.9f, 1.5f, 1.56f, 0f, 0.36f);
            });
            for (int k = 0; k < 7; k++) Helm(f, 4.85f + k * 0.62f, 1.56f, 0.19f, k);
        });
        f.Before(0, _ =>
        {
            for (int k = 0; k < 4; k++) f.Shield(1.2f + k * 1.05f, 3.2f, 0.95f, CastleFit.Dyes[(k + 2) % 4], k % 2 == 0 ? CastleFit.Linen : CastleFit.Gold, k);
            for (int k = 0; k < 5; k++) Bow(f, 8.5f + k * 0.55f, 1.95f);
        });
        f.Before(3, _ =>
        {
            for (int k = 0; k < 6; k++) f.Shield(V - 1f - k * 1.18f, 3.45f, 0.9f, CastleFit.Dyes[(k * 3 + 1) % 4], k % 2 == 0 ? CastleFit.Gold : CastleFit.Linen, k);
        });
        foreach (float z in new[] { 6.1f }) f.Before(1, _ => f.Sconce(z, 2f));
        f.Before(0, _ => f.Sconce(8f, 2f));
        f.Before(3, _ => f.Sconce(V - 7.9f, 2.1f));
    }

    static void Bow(CastleFit f, float u, float y) => f.Soft(() =>
    {
        f.Use(CastleStuff.Timber, new Color32(178, 138, 84, 255));
        Vector3 On(int k) => CastleFit.P(u + 0.2f * Mathf.Cos((k - 4) * 0.34f) - 0.12f, y + 0.8f * Mathf.Sin((k - 4) * 0.36f), 0.05f);
        for (int k = 0; k < 8; k++) f.m.Beam(On(k), On(k + 1), 0.028f, 0.028f, CastleMason.Side.Ends);
        f.Use(CastleStuff.Cloth, CastleFit.Linen);
        f.m.Beam(On(0), On(8), 0.008f, 0.008f, CastleMason.Side.Ends);
    });

    static void Racks(CastleFit f)
    {
        f.Before(3, _ =>
        {
            const float from = 3.4f, to = 10.9f;
            f.Wood(CastleFit.Oak);
            f.m.Box(from, to, 0f, 0.2f, 0.02f, 0.4f, CastleMason.Side.Under);
            f.m.Box(from, to, 1.65f, 1.75f, 0.02f, 0.2f);
            f.Soft(() =>
            {
                for (float u = from + 0.15f; u < to; u += 0.26f)
                {
                    int k = (int)(u * 10f);
                    float tall = 2.2f + 0.3f * f.Dice(k, 5);
                    f.Use(CastleStuff.Timber, CastleFit.Shade(CastleFit.PaleOak, 0.8f + 0.4f * f.Dice(k, 6)));
                    f.m.Beam(CastleFit.P(u, 0.2f, 0.3f), CastleFit.P(u, tall, 0.12f), 0.034f, 0.034f);
                    f.Use(CastleStuff.Iron, CastleFit.Steel);
                    if (k % 5 == 0) f.m.Loft(new[] { CastleFit.P(u, tall - 0.04f, 0.12f), CastleFit.P(u, tall + 0.1f, 0.11f), CastleFit.P(u, tall + 0.3f, 0.1f) }, new[] { new Vector2(0.02f, 0.1f), new Vector2(0.018f, 0.13f), new Vector2(0.004f, 0.01f) }, 6);
                    else f.m.Loft(new[] { CastleFit.P(u, tall - 0.04f, 0.12f), CastleFit.P(u, tall + 0.07f, 0.11f), CastleFit.P(u, tall + 0.3f, 0.1f) }, new[] { new Vector2(0.018f, 0.018f), new Vector2(0.045f, 0.012f), new Vector2(0.003f, 0.003f) }, 6);
                }
            });
        });
        foreach (var (x, z) in new[] { (12.3f, 10.8f), (11.5f, 11f), (0.8f, 11f) })
        {
            f.Barrel(x, z, 0.3f, 0.7f);
            f.Soft(() =>
            {
                for (int k = 0; k < 14; k++)
                {
                    float a = 0.2f * f.Dice(k, 21) - 0.1f, b = 0.3f * f.Dice(k, 22) - 0.15f, tall = 1.1f + 0.2f * f.Dice(k, 23);
                    f.Use(CastleStuff.Timber, CastleFit.PaleOak);
                    f.m.Beam(CastleFit.P(x + a * 0.5f, 0.6f, z + b * 0.5f), CastleFit.P(x + a * 1.8f, tall, z + b * 1.4f), 0.014f, 0.014f);
                    f.Use(CastleStuff.Cloth, k % 3 == 0 ? CastleFit.Crimson : CastleFit.Linen);
                    f.m.Beam(CastleFit.P(x + a * 1.6f, tall - 0.14f, z + b * 1.26f), CastleFit.P(x + a * 1.8f, tall, z + b * 1.4f), 0.05f, 0.05f);
                }
            });
        }
    }

    static void Helm(CastleFit f, float x, float y, float z, int kind)
    {
        f.Turned(x, y, z, CastleStuff.Iron, CastleFit.Shade(CastleFit.Steel, 0.8f + 0.1f * (kind % 4)), 11, (0.14f, 0f), (0.15f, 0.1f), (0.13f, 0.2f), (0.08f, 0.28f), (0.01f, kind % 2 == 0 ? 0.36f : 0.3f));
        f.Soft(() =>
        {
            f.Use(CastleStuff.Iron, CastleFit.Black);
            f.m.Box(x - 0.09f, x + 0.09f, y + 0.1f, y + 0.13f, z + 0.1f, z + 0.152f);
            f.Use(CastleStuff.Iron, CastleFit.Steel);
            f.m.Box(x - 0.012f, x + 0.012f, y + 0.02f, y + 0.22f, z + 0.12f, z + 0.165f);
            if (kind % 3 != 0) return;
            f.Use(CastleStuff.Cloth, CastleFit.Dyes[kind % 4]);
            f.m.Loft(new[] { CastleFit.P(x, y + 0.3f, z), CastleFit.P(x, y + 0.42f, z - 0.06f), CastleFit.P(x, y + 0.36f, z - 0.24f) }, new[] { Vector2.one * 0.02f, Vector2.one * 0.05f, Vector2.one * 0.015f }, 6);
        });
    }

    static void Harness(CastleFit f, float x, float z, float turn, int kind) => f.In(x, 0f, z, turn, () =>
    {
        var m = f.m;
        var steel = CastleFit.Shade(CastleFit.Steel, kind % 3 == 0 ? 0.62f : 1.02f);
        f.Wood(CastleFit.Walnut);
        m.Drum(0f, 0f, 0.42f, 0.4f, 0f, 0.12f, 10);
        f.Soft(() =>
        {
            f.Use(CastleStuff.Iron, steel);
            foreach (float s in new[] { -1f, 1f })
            {
                m.Loft(new[] { CastleFit.P(s * 0.12f, 0.17f, 0.1f), CastleFit.P(s * 0.12f, 0.15f, 0.24f) }, new[] { new Vector2(0.055f, 0.05f), new Vector2(0.03f, 0.025f) }, 7);
                m.Loft(new[] { CastleFit.P(s * 0.12f, 0.14f, 0f), CastleFit.P(s * 0.125f, 0.42f, -0.01f), CastleFit.P(s * 0.125f, 0.6f, 0.02f), CastleFit.P(s * 0.12f, 0.95f, 0f) }, new[] { Vector2.one * 0.055f, Vector2.one * 0.075f, Vector2.one * 0.066f, Vector2.one * 0.098f }, 8);
                m.Loft(new[] { CastleFit.P(s * 0.2f, 1.5f, 0f), CastleFit.P(s * 0.31f, 1.47f, 0f), CastleFit.P(s * 0.36f, 1.36f, 0f) }, new[] { new Vector2(0.09f, 0.1f), new Vector2(0.12f, 0.12f), new Vector2(0.09f, 0.09f) }, 8);
                m.Loft(new[] { CastleFit.P(s * 0.34f, 1.4f, 0f), CastleFit.P(s * 0.37f, 1.14f, 0f), CastleFit.P(s * 0.3f, 0.92f, 0.16f) }, new[] { Vector2.one * 0.06f, Vector2.one * 0.05f, Vector2.one * 0.055f }, 7);
            }
            m.Drum(0f, 0f, 0.27f, 0.175f, 0.86f, 1.12f, 11, 0f, false, true);
            m.Drum(0f, 0f, 0.175f, 0.235f, 1.12f, 1.38f, 11, 0f, false);
            m.Drum(0f, 0f, 0.235f, 0.12f, 1.38f, 1.56f, 11);
            f.Use(CastleStuff.Gilt, CastleFit.Gold);
            m.Drum(0f, 0f, 0.18f, 0.18f, 1.1f, 1.14f, 11, 0f, false);
            if (kind % 2 != 0) return;
            f.Use(CastleStuff.Cloth, CastleFit.Dyes[kind % 4]);
            m.Drum(0f, 0f, 0.3f, 0.21f, 0.72f, 1.1f, 11, 0f, false);
        });
        Helm(f, 0f, 1.54f, 0f, kind);
        if (kind % 2 == 0) f.Sword(CastleFit.P(0.3f, 0.98f, 0.22f), CastleFit.P(0.34f, 0.14f, 0.34f));
        else f.In(-0.36f, 0.72f, 0.24f, -20f, () => f.Shield(0f, 0f, 0.8f, CastleFit.Dyes[kind % 4], CastleFit.Gold, kind));
    });

    static void Dummy(CastleFit f) => f.In(9.7f, 0f, 9.1f, 200f, () =>
    {
        f.Wood(CastleFit.Oak);
        f.m.Beam(CastleFit.P(-0.4f, 0.06f, 0f), CastleFit.P(0.4f, 0.06f, 0f), 0.12f, 0.12f);
        f.m.Beam(CastleFit.P(0f, 0.06f, -0.4f), CastleFit.P(0f, 0.06f, 0.4f), 0.12f, 0.12f);
        f.m.Cube(0f, 0f, 0f, 0.1f, 1.8f, 0.1f);
        f.m.Beam(CastleFit.P(-0.55f, 1.35f, 0f), CastleFit.P(0.55f, 1.35f, 0f), 0.09f, 0.09f);
        f.Use(CastleStuff.Straw, new Color32(182, 154, 100, 255));
        f.m.Loft(new[] { CastleFit.P(0f, 0.8f, 0f), CastleFit.P(0f, 1f, 0f), CastleFit.P(0f, 1.3f, 0f), CastleFit.P(0f, 1.5f, 0f) }, new[] { Vector2.one * 0.16f, Vector2.one * 0.21f, Vector2.one * 0.24f, Vector2.one * 0.1f }, 10);
        f.m.Loft(new[] { CastleFit.P(0f, 1.55f, 0f), CastleFit.P(0f, 1.68f, 0f), CastleFit.P(0f, 1.82f, 0f) }, new[] { Vector2.one * 0.1f, Vector2.one * 0.14f, Vector2.one * 0.06f }, 9);
    });

    static void Bench(CastleFit f)
    {
        f.Table(12.1f, 6.1f, 0.9f, 2.4f, 0.88f);
        Helm(f, 12.1f, 0.885f, 6.7f, 1);
        f.Sword(CastleFit.P(11.9f, 0.9f, 5.2f), CastleFit.P(12.3f, 0.9f, 6.2f));
        f.Candle(12.3f, 0.885f, 5.1f, 0.2f);
        f.Before(1, _ =>
        {
            for (int k = 0; k < 5; k++) f.Tool(5.1f + k * 0.45f, 1.7f, k);
        });
        f.Soft(() =>
        {
            f.Wood(CastleFit.Oak);
            foreach (float s in new[] { -0.3f, 0.3f })
            {
                f.m.Beam(CastleFit.P(10.2f + s, 0f, 1f), CastleFit.P(10.2f + s, 0.72f, 1.3f), 0.08f, 0.08f);
                f.m.Beam(CastleFit.P(10.2f + s, 0f, 1.7f), CastleFit.P(10.2f + s, 0.72f, 1.4f), 0.08f, 0.08f);
            }
            f.m.Beam(CastleFit.P(9.7f, 0.68f, 1.35f), CastleFit.P(10.75f, 0.68f, 1.35f), 0.04f, 0.04f);
            f.Use(CastleStuff.Ashlar, new Color32(170, 162, 148, 255));
            f.m.Loft(new[] { CastleFit.P(10.12f, 0.68f, 1.35f), CastleFit.P(10.28f, 0.68f, 1.35f) }, new[] { Vector2.one * 0.42f, Vector2.one * 0.42f }, 18);
        });
        f.Chest(2.2f, 0.5f, 0f, 1.5f, null, 0.6f, true);
        f.Chest(4f, 0.45f, 0f, 1.3f, CastleFit.Walnut);
        f.Stool(11f, 7.6f);
        f.In(8.6f, 0f, 2.9f, 205f, () =>
        {
            f.Chest(0f, 0f, 0f, 1.3f, CastleFit.PaleOak, 0.5f, true);
            for (int k = 0; k < 6; k++) f.Sword(CastleFit.P(-0.5f + 0.19f * k, 0.95f + 0.05f * (k % 3), 0.12f), CastleFit.P(-0.42f + 0.15f * k, 0.2f, -0.05f));
        });
        f.Barrel(7.2f, 2.4f, 0.32f, 0.8f);
        Helm(f, 7.2f, 0.8f, 2.4f, 3);
        f.Table(6.2f, 4.3f, 3.2f, 1f, 0.84f, CastleFit.Oak, true);
        for (int k = 0; k < 3; k++) f.Sword(CastleFit.P(5.1f, 0.86f, 4f + 0.22f * k), CastleFit.P(6.2f, 0.86f, 4.05f + 0.22f * k));
        Helm(f, 6.8f, 0.845f, 4.2f, 3);
        Helm(f, 7.3f, 0.845f, 4.5f, 2);
        f.Lantern(6.2f, 1.9f, 3.2f, H - 0.2f);
        Dummy(f);
        f.Bench(9.7f, 10.9f, 1.9f);
    }
}
