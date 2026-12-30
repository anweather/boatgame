using UnityEngine;

// The bakery (#1824): the oven takes the whole back of it, its mouth open on the coals and its peels leaning by; a trough of dough, a table white with flour, sacks to the beams on one side and bread to the beams on the other, and the counter in the window that is filled from within and emptied from the street.
public static class CastleRoomBakery
{
    static readonly Color32 Pale = new(166, 130, 88, 255);

    public static void Lay(CastleFit f, float yard)
    {
        float u = f.U, v = f.V;
        f.gaps.Add(new CastleGap(2, u - 0.53f, 1.1f, 2.15f));
        if (yard > 0f) f.gaps.Add(new CastleGap(0, yard, 1f, 2.05f));
        if (yard > 0f) f.Way(0, yard);
        f.Way(2, u - 0.53f);
        f.Pane(2, 1.88f, 3.5f, 0.86f, 1.56f, 0.2f, false);
        f.Finish(0f, 2.5f, CastleStuff.Plaster, new Color32(222, 208, 180, 255), 0, 1, 2, 3);
        f.Finish(2.5f, f.H, CastleStuff.Plaster, new Color32(168, 146, 114, 255), 0, 1, 2, 3);
        f.Joists(f.H, false, 0.7f, 0.34f, new Color32(66, 50, 38, 255), new Color32(96, 74, 54, 255));
        f.Soft(() =>
        {
            f.Use(CastleStuff.Flags, new Color32(178, 164, 140, 255));
            f.Toward(Vector3.up, CastleFit.P(0f, 0.015f, 0f), CastleFit.P(u, 0.015f, 0f), CastleFit.P(u, 0.015f, v), CastleFit.P(0f, 0.015f, v));
            for (int k = 0; k < 16; k++)
            {
                f.Use(CastleStuff.Flags, new Color32(198, 187, 166, 255));
                float x = 1.2f + 2.4f * f.Dice(k, 1), z = 2.8f + 2.8f * f.Dice(k, 2), r = 0.07f + 0.14f * f.Dice(k, 3);
                for (int n = 0; n < 7; n++)
                {
                    Vector2 a = CastleMason.Round(r * (0.6f + 0.6f * f.Dice(k * 7 + n, 4)), n * 51.43f), b = CastleMason.Round(r * (0.6f + 0.6f * f.Dice(k * 7 + (n + 1) % 7, 4)), n * 51.43f + 51.43f);
                    f.Toward(Vector3.up, CastleFit.P(x, 0.02f, z), CastleFit.P(x + a.x, 0.02f, z + a.y), CastleFit.P(x + b.x, 0.02f, z + b.y));
                }
            }
        });
        Oven(f, u - 1.75f);
        Kneaded(f);
        Bread(f, u, v);
        Counter(f, v);
        f.Is(2.2f, 3.35f, 0f, CastleRole.Smith, "packing a basket, standing", 3.6f, 22.6f);
        f.Is(3.9f, 3.1f, 200f, CastleRole.Child, "listening, standing", 5f, 22f);
        f.Is(2.1f, v - 1.2f, 0f, CastleRole.Woman, "talking, standing", 6f, 20f);
    }

    static void Oven(CastleFit f, float x) => f.In(x, 0f, 0f, 0f, () =>
    {
        const float half = 1.7f, deep = 1.7f, sill = 0.92f, mouth = 0.5f;
        var brick = new Color32(158, 98, 72, 255);
        f.Use(CastleStuff.Setts, brick);
        foreach (float s in new[] { -1f, 1f })
        {
            f.m.Box(s < 0f ? -half : mouth, s < 0f ? -mouth : half, sill, 1.6f, 0f, deep, CastleMason.Side.Under | CastleMason.Side.Back);
            f.m.Box(s < 0f ? -half : 0.75f, s < 0f ? -0.75f : half, 0f, sill, 0f, deep, CastleMason.Side.Under | CastleMason.Side.Back);
        }
        f.m.Box(-0.75f, 0.75f, 0.68f, sill, 0f, deep, CastleMason.Side.Back);
        f.Use(CastleStuff.Ashlar, CastleFit.PaleStone);
        f.m.Box(-0.95f, 0.95f, sill - 0.06f, sill + 0.03f, deep - 0.2f, deep + 0.3f);
        const int cuts = 8;
        for (int k = 0; k < cuts; k++)
        {
            Vector2 a = CastleMason.Round(mouth, 180f * k / cuts), b = CastleMason.Round(mouth, 180f * (k + 1) / cuts);
            float ya = sill + 0.12f + a.y * 0.9f, yb = sill + 0.12f + b.y * 0.9f;
            f.Use(CastleStuff.Setts, brick);
            f.Toward(Vector3.forward, CastleFit.P(a.x, ya, deep), CastleFit.P(b.x, yb, deep), CastleFit.P(b.x, 1.6f, deep), CastleFit.P(a.x, 1.6f, deep));
            f.Use(CastleStuff.Rubble, new Color32(48, 38, 32, 255));
            f.Toward(Vector3.down, CastleFit.P(a.x, ya, 0.4f), CastleFit.P(b.x, yb, 0.4f), CastleFit.P(b.x, yb, deep), CastleFit.P(a.x, ya, deep));
            f.Use(CastleStuff.Setts, new Color32(184, 118, 84, 255));
            f.Toward(Vector3.forward, CastleFit.P(a.x, ya, deep + 0.02f), CastleFit.P(b.x, yb, deep + 0.02f), CastleFit.P(b.x * 1.4f, sill + 0.12f + b.y * 1.24f, deep + 0.02f), CastleFit.P(a.x * 1.4f, sill + 0.12f + a.y * 1.24f, deep + 0.02f));
        }
        f.Use(CastleStuff.Rubble, new Color32(36, 28, 24, 255));
        f.Sheet(-mouth, mouth, sill, 1.6f, 0.4f);
        f.Use(CastleStuff.Plaster, new Color32(206, 188, 156, 255));
        f.m.Loft(new[] { CastleFit.P(0f, 1.6f, 0.75f), CastleFit.P(0f, 1.95f, 0.72f), CastleFit.P(0f, 2.3f, 0.62f), CastleFit.P(0f, 2.6f, 0.45f), CastleFit.P(0f, f.H, 0.35f) }, new[] { new Vector2(1.68f, 0.93f), new Vector2(1.5f, 0.85f), new Vector2(1.1f, 0.66f), new Vector2(0.6f, 0.42f), new Vector2(0.46f, 0.32f) }, 16, false);
        f.Use(CastleStuff.Setts, brick);
        f.m.Box(-half, half, 1.58f, 1.62f, 0f, deep, CastleMason.Side.Under | CastleMason.Side.Back);
        f.Fire(0f, sill + 0.02f, 0.9f, 0.32f, 6f);
        f.Coals(0f, sill + 0.35f, deep + 0.25f, 3f);
        f.Soft(() =>
        {
            f.Use(CastleStuff.Timber, CastleFit.PaleOak);
            for (int k = 0; k < 15; k++) f.m.Beam(CastleFit.P(-0.6f + 0.24f * (k % 5) + 0.06f * (k / 5 % 2), 0.09f + 0.17f * (k / 5), 0.5f), CastleFit.P(-0.6f + 0.24f * (k % 5) + 0.06f * (k / 5 % 2), 0.09f + 0.17f * (k / 5), deep - 0.06f), 0.15f, 0.15f);
            foreach (float s in new[] { -1.15f, -1.42f })
            {
                f.m.Beam(CastleFit.P(s, 0.02f, deep + 0.35f), CastleFit.P(s, 2f, deep + 0.05f), 0.035f, 0.035f);
                f.m.Beam(CastleFit.P(s, 1.98f, deep + 0.05f), CastleFit.P(s, 2.5f, deep - 0.02f), 0.3f, 0.02f);
            }
            for (int k = 0; k < 4; k++) f.Loaf(0.7f + 0.27f * k, 1.62f, deep - 0.2f, 0.12f);
        });
    });

    static void Kneaded(CastleFit f)
    {
        f.Table(2.2f, 4.1f, 2.1f, 0.95f, 0.84f, Pale);
        f.Soft(() =>
        {
            f.Use(CastleStuff.Plaster, new Color32(232, 224, 206, 255));
            f.m.Box(1.4f, 3.1f, 0.84f, 0.846f, 3.8f, 4.4f, CastleMason.Side.Under);
        });
        for (int k = 0; k < 6; k++) f.Turned(1.45f + 0.28f * k, 0.846f, 4.25f - 0.2f * (k % 2), CastleStuff.Plaster, new Color32(226, 206, 166, 255), 9, (0.1f, 0f), (0.115f, 0.05f), (0.08f, 0.1f), (0.02f, 0.12f));
        f.Bowl(3.05f, 0.846f, 4.1f, CastleFit.Clay, 0.17f);
        f.In(0.55f, 0f, 3.9f, 90f, () =>
        {
            f.Wood(Pale);
            f.m.Eight(k => CastleFit.P(((k & 1) == 0 ? -1f : 1f) * ((k & 2) == 0 ? 0.75f : 0.86f), (k & 2) == 0 ? 0.42f : 0.82f, ((k & 4) == 0 ? -1f : 1f) * ((k & 2) == 0 ? 0.2f : 0.32f)), CastleMason.Side.Top);
            foreach (float s in new[] { -0.6f, 0.6f }) f.m.Box(s - 0.05f, s + 0.05f, 0f, 0.44f, -0.22f, 0.22f, CastleMason.Side.Under | CastleMason.Side.Top);
            f.Soft(() =>
            {
                f.Use(CastleStuff.Plaster, new Color32(228, 210, 172, 255));
                f.m.Loft(new[] { CastleFit.P(-0.75f, 0.74f, 0f), CastleFit.P(-0.3f, 0.8f, 0f), CastleFit.P(0.35f, 0.79f, 0f), CastleFit.P(0.76f, 0.73f, 0f) }, new[] { new Vector2(0.18f, 0.05f), new Vector2(0.27f, 0.1f), new Vector2(0.26f, 0.09f), new Vector2(0.16f, 0.04f) }, 9);
            });
        });
        for (int r = 0; r < 3; r++)
            for (int k = 0; k < 3 - r; k++) f.Sack(0.42f + 0.1f * r, 5.35f + 0.62f * k + 0.3f * r, 0.95f, 0.5f * r);
        f.Lantern(2.4f, 2.1f, 4.3f, f.H - 0.15f);
    }

    static void Bread(CastleFit f, float u, float v)
    {
        f.Before(1, wide => f.In(v * 0.53f, 0f, 0.02f, 0f, () => f.Shelves(3.6f, 0.35f, 2.55f, 0.42f, 5, (y, _, r) =>
        {
            for (int k = 0; k < 12; k++)
            {
                if (f.Dice(k, r + 5) < 0.14f) continue;
                float x = -1.65f + 0.3f * k;
                if (r % 2 == 0) f.Loaf(x, y, 0.21f, 0.125f);
                else
                    f.Soft(() =>
                    {
                        f.Use(CastleStuff.Straw, CastleFit.Shade(new Color32(190, 136, 76, 255), 0.85f + 0.3f * f.Dice(k, r)));
                        f.m.Loft(new[] { CastleFit.P(x, y + 0.05f, 0.03f), CastleFit.P(x, y + 0.06f, 0.14f), CastleFit.P(x, y + 0.06f, 0.3f), CastleFit.P(x, y + 0.05f, 0.41f) }, new[] { Vector2.one * 0.02f, Vector2.one * 0.055f, Vector2.one * 0.055f, Vector2.one * 0.02f }, 7);
                    });
            }
        }, Pale)));
        for (int k = 0; k < 7; k++) f.HungFrom(0.7f + 0.6f * k, f.H - 0.18f, 6.1f, k % 2 == 0 ? 2 : 1, 0.7f);
        f.Soft(() =>
        {
            foreach (float z in new[] { 2.9f, 5f })
            {
                f.Use(CastleStuff.Straw, new Color32(160, 128, 80, 255));
                f.m.Drum(4f, z, 0.16f, 0.26f, 2.3f, 2.52f, 10, 0f, false, true);
                f.m.Beam(CastleFit.P(4f, 2.52f, z), CastleFit.P(4f, f.H - 0.15f, z), 0.015f, 0.015f);
            }
        });
        f.Before(3, _ =>
        {
            f.Sconce(v - 3f, 1.95f);
            f.In(v - 7.3f, 0f, 0.02f, 0f, () => f.Shelves(1.2f, 1.2f, 2.2f, 0.26f, 2, (y, _, r) =>
            {
                for (int k = 0; k < 4; k++) f.Jug(-0.42f + 0.28f * k, y, 0.14f, k % 2 == 0 ? CastleFit.Clay : new Color32(190, 170, 134, 255), 0.75f);
            }, Pale));
        });
    }

    static void Counter(CastleFit f, float v)
    {
        f.Wood(new Color32(146, 110, 72, 255));
        f.m.Box(0.1f, 3.7f, 0.8f, 0.88f, v - 0.62f, v + 0.2f);
        f.m.Box(0.1f, 3.7f, 0.1f, 0.8f, v - 0.55f, v - 0.5f, CastleMason.Side.Under);
        for (int k = 0; k < 3; k++)
        {
            float x = 0.55f + 1.05f * k;
            f.Turned(x, 0.88f, v - 0.28f, CastleStuff.Straw, new Color32(156, 122, 76, 255), 10, (0.2f, 0f), (0.27f, 0.17f), (0.24f, 0.165f));
            for (int n = 0; n < 5; n++)
            {
                Vector2 a = CastleMason.Round(n == 4 ? 0f : 0.13f, n * 90f + 20f);
                f.Loaf(x + a.x, 0.98f + (n == 4 ? 0.09f : 0f), v - 0.28f + a.y, 0.1f);
            }
        }
        f.Soft(() =>
        {
            f.Use(CastleStuff.Gilt, CastleFit.Gold);
            float x = 3.3f, z = v - 0.3f;
            f.m.Drum(x, z, 0.09f, 0.02f, 0.88f, 0.91f, 8);
            f.m.Beam(CastleFit.P(x, 0.9f, z), CastleFit.P(x, 1.35f, z), 0.025f, 0.025f);
            f.m.Beam(CastleFit.P(x - 0.22f, 1.33f, z), CastleFit.P(x + 0.22f, 1.33f, z), 0.02f, 0.02f);
            foreach (float s in new[] { -0.2f, 0.2f })
            {
                f.m.Beam(CastleFit.P(x + s, 1.33f, z), CastleFit.P(x + s, 1.08f, z), 0.008f, 0.008f);
                f.m.Drum(x + s, z, 0.03f, 0.09f, 1.05f, 1.08f, 9, 0f, false, true);
            }
        });
    }
}
