using UnityEngine;

// The nursery (#1824): the lowest ceiling in the house and the only painted walls, a whale, a bear and two birds among trees; three beds in the wall with steps and curtains, a swing from a beam, a castle one can kneel behind, a horse that rocks, chalk on the boards, and a guard before the fire.
public static class CastleRoomNursery
{
    public const float U = 13.35f, V = 10.8f, H = 3.65f;

    public static void Lay(CastleFit f)
    {
        f.gaps.Add(new CastleGap(0, 6.4f, 1.7f, 3.1f));
        f.gaps.Add(new CastleGap(3, 9.5f, 1.6f, 3.1f));
        f.gaps.Add(new CastleGap(2, 8.4f, 2.8f, H));
        f.Window(2.05f, 4.55f, 2.35f, 4.25f, 1.05f, 3.3f, f.Clear);
        f.Window(7.65f, 10.15f, 7.95f, 9.85f, 1.05f, 3.3f, f.Clear);
        var cream = new Color32(224, 204, 164, 255);
        f.Lined(H, CastleStuff.Plaster, cream);
        f.Finish(0f, H, CastleStuff.Plaster, cream, 0, 2, 3);
        for (int w = 0; w < 4; w++) f.Panels(w, 0.95f, new Color32(116, 138, 122, 255), 1, 0.5f);
        f.Joists(H, false, 0.7f, 0.34f, new Color32(140, 104, 68, 255), new Color32(198, 176, 138, 255));
        f.Doorway(0, 6.4f, 1.7f, 3.1f, CastleFit.Oak);
        f.Doorway(3, 9.5f, 1.6f, 3.1f, CastleFit.Oak);
        Pictures(f);
        Beds(f);
        Hearth(f);
        Play(f);
        Horse(f);
        Tables(f);
        f.Lantern(5.6f, 2.3f, 5.2f, H - 0.1f);
        f.Lantern(9.6f, 2.3f, 7f, H - 0.1f);
        f.Is(7.2f, 5.3f, 230f, CastleRole.Child, "playing with a canoe, on the ground", 7.5f, 21.5f);
        f.Is(5.3f, 6.6f, 100f, CastleRole.Child, "hands on the knees, on the ground", 7.5f, 21.5f);
        f.Is(9.9f, 8.7f, -70f, CastleRole.Woman, "twisting cord, on a seat", 7f, 22.8f);
        f.Is(11.2f, 4.1f, 200f, CastleRole.Child, "clapping, standing", 8f, 21f);
    }

    static void Pictures(CastleFit f)
    {
        void On(float u, float low, float cell, string[] rows) => f.Woven(u, low, cell, rows, CastlePictures.Dyed, false, CastleStuff.Plaster, 0.016f);
        f.Before(0, _ =>
        {
            On(2.6f, 1.15f, 0.12f, CastlePictures.Whale);
            On(9.3f, 1.05f, 0.115f, CastlePictures.Tree);
            On(11.3f, 1.05f, 0.12f, CastlePictures.Bear);
            On(7.4f, 2.3f, 0.07f, CastlePictures.Bird);
        });
        f.Before(2, _ =>
        {
            On(1.7f, 1.05f, 0.12f, CastlePictures.Tree);
            On(3.1f, 1.7f, 0.07f, CastlePictures.Bird);
            On(8.5f, 1.05f, 0.12f, CastlePictures.Bear);
            On(10.8f, 1.05f, 0.13f, CastlePictures.Tree);
            On(12.4f, 2f, 0.07f, CastlePictures.Bird);
        });
        f.Before(1, _ =>
        {
            On(6.1f, 1.2f, 0.1f, CastlePictures.Tree);
            On(1f, 1.5f, 0.09f, CastlePictures.Bird);
        });
    }

    static void Beds(CastleFit f)
    {
        var paint = new Color32(98, 122, 108, 255);
        f.Before(3, _ =>
        {
            for (int k = 0; k < 3; k++)
            {
                float a = 2.65f + k * 2.68f, b = a + 2.56f;
                f.Wood(paint);
                f.m.Box(a - 0.06f, a + 0.06f, 0f, 3f, 0f, 1.35f, CastleMason.Side.Under);
                f.m.Box(b - 0.02f, b + 0.12f, 0f, 3f, 0f, 1.35f, CastleMason.Side.Under);
                f.m.Box(a, b, 0f, 0.62f, 1.25f, 1.33f, CastleMason.Side.Under);
                f.m.Box(a, b, 2.45f, 3f, 1.25f, 1.33f, CastleMason.Side.Under);
                f.m.Box(a, b, 2.95f, 3.02f, 0f, 1.4f);
                f.m.Box(a, b, 0.4f, 0.55f, 0.02f, 1.3f, CastleMason.Side.Under);
                f.Wood(CastleFit.Shade(paint, 1.25f));
                f.m.Box(a + 0.4f, b - 0.4f, 0.1f, 0.5f, 1.33f, 1.35f, CastleMason.Side.Back);
                f.m.Box(a - 0.06f, b + 0.12f, 2.5f, 2.56f, 1.33f, 1.37f, CastleMason.Side.Back);
                f.Soft(() =>
                {
                    f.Use(CastleStuff.Gilt, CastleFit.Gold);
                    for (int s = 0; s < 3; s++) f.m.Drum(a + 0.7f + 0.6f * s, 1.35f, 0.09f, 0.09f, 2.72f, 2.75f, 5);
                    f.Use(CastleStuff.Cloth, CastleFit.Linen);
                    f.m.Box(a + 0.07f, b - 0.04f, 0.55f, 0.66f, 0.05f, 1.22f, CastleMason.Side.Under);
                    f.m.Loft(new[] { CastleFit.P(a + 0.36f, 0.74f, 0.3f), CastleFit.P(a + 0.36f, 0.75f, 0.65f), CastleFit.P(a + 0.36f, 0.74f, 1f) }, new[] { new Vector2(0.16f, 0.07f), new Vector2(0.22f, 0.1f), new Vector2(0.16f, 0.07f) }, 8);
                    f.Use(CastleStuff.Cloth, CastleFit.Dyes[k]);
                    f.m.Box(a + 0.75f, b - 0.05f, 0.62f, 0.76f, 0.05f, 1.23f, CastleMason.Side.Under);
                });
                f.Folds(b - 0.55f, b - 0.04f, 0.58f, 2.45f, CastleFit.Dyes[(k + 1) % 4], 0.05f, 0.085f, 1.3f);
                f.Folds(a + 0.05f, a + 0.36f, 0.58f, 2.45f, CastleFit.Dyes[(k + 1) % 4], 0.05f, 0.085f, 1.3f);
                f.Wood(CastleFit.Oak);
                f.m.Box((a + b) * 0.5f - 0.35f, (a + b) * 0.5f + 0.35f, 0f, 0.26f, 1.36f, 1.68f, CastleMason.Side.Under);
            }
        });
    }

    static void Hearth(CastleFit f)
    {
        f.In(8.4f, 0f, V, 180f, () =>
        {
            f.Hood(2.6f, 0.75f, 1.35f, H - 0.17f, new Color32(214, 202, 178, 255));
            f.Fire(0f, 0.09f, 0.36f, 0.45f, 7f);
            f.Soft(() =>
            {
                f.Use(CastleStuff.Iron, CastleFit.Black);
                foreach (float y in new[] { 0.1f, 0.78f }) f.m.Beam(CastleFit.P(-1.15f, y, 1.12f), CastleFit.P(1.15f, y, 1.12f), 0.03f, 0.03f);
                for (int k = 0; k <= 20; k++) f.m.Beam(CastleFit.P(-1.15f + 0.115f * k, 0f, 1.12f), CastleFit.P(-1.15f + 0.115f * k, 0.78f, 1.12f), 0.014f, 0.014f, CastleMason.Side.Ends);
                foreach (float s in new[] { -1.15f, 1.15f }) f.m.Beam(CastleFit.P(s, 0.78f, 1.12f), CastleFit.P(s, 0.78f, 0.7f), 0.03f, 0.03f);
                for (int k = 0; k < 3; k++)
                {
                    f.Use(CastleStuff.Cloth, k == 1 ? CastleFit.Crimson : CastleFit.Linen);
                    f.m.Beam(CastleFit.P(-0.7f + 0.5f * k, 0.8f, 1.15f), CastleFit.P(-0.7f + 0.5f * k, 0.38f, 1.17f), 0.3f, 0.02f);
                }
            });
            Boat(f, -0.8f, 1.75f, 0.8f, 0.9f, 90f);
            f.Candle(0.7f, 1.75f, 0.82f, 0.2f);
        });
        f.Chair(9.95f, 8.65f, -70f, 1.3f, CastleFit.Crimson);
        f.In(11.2f, 0f, 9.1f, 30f, () =>
        {
            f.Wood(CastleFit.Oak);
            f.m.Eight(k => CastleFit.P(((k & 1) == 0 ? -1f : 1f) * ((k & 2) == 0 ? 0.2f : 0.29f), (k & 2) == 0 ? 0.2f : 0.56f, ((k & 4) == 0 ? -1f : 1f) * ((k & 2) == 0 ? 0.4f : 0.5f)), CastleMason.Side.Top);
            f.m.Box(-0.29f, 0.29f, 0.56f, 0.84f, -0.52f, -0.47f);
            foreach (float s in new[] { -0.36f, 0.36f }) f.m.Beam(CastleFit.P(-0.38f, 0.1f, s), CastleFit.P(0.38f, 0.1f, s), 0.05f, 0.09f);
            f.Soft(() =>
            {
                f.Use(CastleStuff.Cloth, CastleFit.Linen);
                f.m.Box(-0.26f, 0.26f, 0.42f, 0.54f, -0.44f, 0.46f, CastleMason.Side.Under);
                f.Use(CastleStuff.Cloth, CastleFit.Blue);
                f.m.Box(-0.27f, 0.27f, 0.5f, 0.57f, -0.1f, 0.48f, CastleMason.Side.Under);
            });
        });
    }

    static void Boat(CastleFit f, float x, float y, float z, float size, float turn) => f.In(x, y, z, turn, () => f.Soft(() =>
    {
        f.Wood(new Color32(166, 118, 72, 255));
        f.m.Loft(new[] { CastleFit.P(0f, 0.05f, -0.2f) * size, CastleFit.P(0f, 0.04f, -0.08f) * size, CastleFit.P(0f, 0.04f, 0.08f) * size, CastleFit.P(0f, 0.06f, 0.22f) * size }, new[] { new Vector2(0.035f, 0.03f) * size, new Vector2(0.065f, 0.04f) * size, new Vector2(0.06f, 0.04f) * size, new Vector2(0.008f, 0.015f) * size }, 7);
        f.m.Beam(CastleFit.P(0f, 0.06f, 0.02f) * size, CastleFit.P(0f, 0.36f, 0.02f) * size, 0.012f, 0.012f);
        f.Use(CastleStuff.Cloth, new Color32(196, 74, 56, 255));
        foreach (float s in new[] { -1f, 1f }) f.Toward(Vector3.right * s, CastleFit.P(0.004f * s, 0.34f, 0.02f) * size, CastleFit.P(0.004f * s, 0.1f, 0.02f) * size, CastleFit.P(0.05f, 0.1f, -0.17f) * size);
    }));

    static void Play(CastleFit f)
    {
        f.Carpet(6.6f, 5.8f, 4.4f, 3.4f, new Color32(182, 138, 74, 255), CastleFit.Blue);
        f.In(6.3f, 0f, 6.9f, 180f, () =>
        {
            var grey = new Color32(190, 180, 160, 255);
            f.Wood(grey);
            f.m.Box(-0.6f, -0.17f, 0f, 0.42f, 0f, 0.07f, CastleMason.Side.Under);
            f.m.Box(0.17f, 0.6f, 0f, 0.42f, 0f, 0.07f, CastleMason.Side.Under);
            f.m.Box(-0.17f, 0.17f, 0.3f, 0.52f, -0.01f, 0.08f);
            f.m.Box(-0.6f, 0.6f, 0f, 0.36f, -0.8f, -0.73f, CastleMason.Side.Under);
            foreach (float s in new[] { -0.6f, 0.6f }) f.m.Box(s - 0.035f, s + 0.035f, 0f, 0.36f, -0.75f, 0f, CastleMason.Side.Under);
            foreach (float x in new[] { -0.6f, 0.6f })
                foreach (float z in new[] { 0.02f, -0.77f })
                {
                    f.Wood(grey);
                    f.m.Drum(x, z, 0.14f, 0.13f, 0f, 0.62f, 9);
                    f.Wood(new Color32(166, 66, 50, 255));
                    f.m.Drum(x, z, 0.18f, 0.01f, 0.62f, 0.92f, 9, 0f, false, true);
                }
            f.m.Drum(0f, -0.4f, 0.2f, 0.18f, 0f, 0.72f, 9);
            f.Wood(CastleFit.Blue);
            f.m.Drum(0f, -0.4f, 0.24f, 0.01f, 0.72f, 1.1f, 9, 0f, false, true);
        });
        f.Soft(() =>
        {
            for (int k = 0; k < 13; k++)
            {
                f.Wood(k % 3 == 0 ? new Color32(176, 66, 50, 255) : k % 3 == 1 ? new Color32(72, 104, 148, 255) : CastleFit.Gold);
                float x = 7.8f + 0.9f * f.Dice(k, 1), z = 4.5f + 1f * f.Dice(k, 2);
                f.In(x, k > 9 ? 0.17f : 0.03f, z, 90f * f.Dice(k, 3), () => f.m.Cube(0f, 0f, 0f, 0.14f, 0.14f, 0.14f + 0.1f * (k % 2), CastleMason.Side.Under));
            }
            for (int k = 0; k < 6; k++)
            {
                f.Wood(k % 2 == 0 ? CastleFit.Crimson : CastleFit.Blue);
                f.m.Drum(4.9f + 0.17f * k, 5.2f + 0.1f * (k % 2), 0.035f, 0.02f, 0.03f, 0.14f, 6);
                f.m.Drum(4.9f + 0.17f * k, 5.2f + 0.1f * (k % 2), 0.026f, 0.026f, 0.14f, 0.19f, 6);
            }
        });
        Boat(f, 7.05f, 0.03f, 4.85f, 1.3f, 40f);
        Boat(f, 5.4f, 0.03f, 4.6f, 1f, 200f);
        f.Soft(() =>
        {
            f.Use(CastleStuff.Straw, new Color32(178, 152, 104, 255));
            foreach (float s in new[] { -0.27f, 0.27f }) f.m.Beam(CastleFit.P(11.1f, H - 0.3f, 6.5f + s), CastleFit.P(11.1f, 0.52f, 6.5f + s), 0.025f, 0.025f);
            f.Wood(CastleFit.PaleOak);
            f.m.Cube(11.1f, 0.49f, 6.5f, 0.26f, 0.04f, 0.66f);
        });
    }

    static void Horse(CastleFit f) => f.In(9.2f, 0f, 2.6f, 215f, () =>
    {
        f.Use(CastleStuff.Hide, new Color32(196, 184, 160, 255));
        f.m.Loft(new[] { CastleFit.P(0f, 0.68f, -0.36f), CastleFit.P(0f, 0.7f, -0.12f), CastleFit.P(0f, 0.69f, 0.16f), CastleFit.P(0f, 0.72f, 0.34f) }, new[] { Vector2.one * 0.12f, Vector2.one * 0.165f, Vector2.one * 0.155f, Vector2.one * 0.11f }, 9);
        f.m.Loft(new[] { CastleFit.P(0f, 0.74f, 0.3f), CastleFit.P(0f, 0.98f, 0.45f), CastleFit.P(0f, 1.12f, 0.5f) }, new[] { Vector2.one * 0.11f, Vector2.one * 0.08f, Vector2.one * 0.075f }, 8);
        f.m.Loft(new[] { CastleFit.P(0f, 1.13f, 0.46f), CastleFit.P(0f, 1.08f, 0.6f), CastleFit.P(0f, 1f, 0.72f) }, new[] { Vector2.one * 0.07f, Vector2.one * 0.066f, Vector2.one * 0.048f }, 8);
        foreach (float s in new[] { -0.1f, 0.1f })
            foreach (float z in new[] { -0.3f, 0.3f }) f.m.Beam(CastleFit.P(s, 0.62f, z), CastleFit.P(s * 1.9f, 0.14f, z * 1.35f), 0.065f, 0.065f);
        f.Soft(() =>
        {
            f.Use(CastleStuff.Fleece, new Color32(92, 62, 42, 255));
            for (int k = 0; k < 5; k++) f.m.Beam(CastleFit.P(0f, 1.18f - 0.07f * k, 0.44f - 0.03f * k), CastleFit.P(0f, 1.06f - 0.07f * k, 0.32f - 0.03f * k), 0.05f, 0.07f);
            f.m.Loft(new[] { CastleFit.P(0f, 0.74f, -0.44f), CastleFit.P(0f, 0.62f, -0.6f), CastleFit.P(0f, 0.36f, -0.62f) }, new[] { Vector2.one * 0.03f, Vector2.one * 0.055f, Vector2.one * 0.02f }, 6);
            f.Use(CastleStuff.Hide, CastleFit.Crimson);
            f.m.Loft(new[] { CastleFit.P(0f, 0.74f, -0.14f), CastleFit.P(0f, 0.72f, 0f), CastleFit.P(0f, 0.74f, 0.14f) }, new[] { new Vector2(0.17f, 0.15f), new Vector2(0.18f, 0.155f), new Vector2(0.17f, 0.15f) }, 9);
            f.Wood(CastleFit.Oak);
            foreach (float s in new[] { -0.19f, 0.19f })
                for (int k = 0; k < 8; k++)
                {
                    Vector3 On(int i) => CastleFit.P(s, 0.04f + 0.02f * (i - 4) * (i - 4) * 0.6f, (i - 4) * 0.17f);
                    f.m.Beam(On(k), On(k + 1), 0.05f, 0.08f, CastleMason.Side.Ends);
                }
        });
    });

    static void Tables(CastleFit f)
    {
        f.Table(3.4f, 2.6f, 1.5f, 0.9f, 0.52f, CastleFit.PaleOak);
        foreach (var (x, z) in new[] { (2.6f, 1.75f), (4f, 3.5f), (3f, 3.45f) }) f.Stool(x, z, 0.3f, CastleFit.PaleOak);
        CastleRoomBooks.Open(f, 3.1f, 0.525f, 2.6f, 10f);
        f.Bowl(3.8f, 0.525f, 2.75f, CastleFit.Clay, 0.11f);
        f.Cup(3.9f, 0.525f, 2.4f, CastleFit.Clay);
        f.Before(1, _ => f.In(6.1f, 0f, 0.05f, 0f, () => f.Shelves(1.9f, 0.05f, 1.1f, 0.42f, 2, (y, _, r) =>
        {
            for (int k = 0; k < 5; k++)
            {
                float u = -0.75f + 0.37f * k;
                if ((k + r) % 3 == 0) Boat(f, u, y, 0.22f, 0.85f, 90f);
                else if ((k + r) % 3 == 1) f.Turned(u, y, 0.22f, CastleStuff.Hide, CastleFit.Dyes[k % 4], 9, (0.03f, 0f), (0.11f, 0.08f), (0.11f, 0.13f), (0.03f, 0.21f));
                else f.Turned(u, y, 0.22f, CastleStuff.Fleece, new Color32(150, 112, 74, 255), 9, (0.09f, 0f), (0.11f, 0.1f), (0.06f, 0.18f), (0.085f, 0.25f), (0.03f, 0.33f));
            }
        }, new Color32(116, 138, 122, 255))));
        f.Drapes(1, 3.3f, 2.5f, 3.32f, CastleFit.Blue, 0.5f, 0.17f);
        f.Drapes(1, 8.9f, 2.5f, 3.32f, CastleFit.Blue, 0.5f, 0.17f);
        f.Chest(12.3f, 0.45f, 0f, 1.3f, new Color32(150, 74, 56, 255), 0.44f, true);
        f.Before(0, _ => f.Sconce(8.1f, 2f));
        f.Before(2, _ => f.Sconce(f.Along(2, 6.4f), 2f));
    }
}
