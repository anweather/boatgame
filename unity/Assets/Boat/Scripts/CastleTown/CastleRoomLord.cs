using UnityEngine;

// The lord's chamber (#1824), after the king's at Chambord: red cloth with gilt bands from the panels to the painted joists, and a black oak bed on two steps with a roof, walls of curtain and a lamp of its own, a room inside the room. A fire with two chairs at it, a bath behind a screen, a desk in the window.
public static class CastleRoomLord
{
    public const float U = 13.35f, V = 10.8f, H = 4.35f;

    public static void Lay(CastleFit f)
    {
        f.gaps.Add(new CastleGap(0, 6.4f, 1.7f, 3.1f));
        f.gaps.Add(new CastleGap(3, 9.5f, 1.6f, 3.1f));
        f.gaps.Add(new CastleGap(2, 7.6f, 3.1f, 4.2f));
        f.Window(2.05f, 4.55f, 2.35f, 4.25f, 1.05f, 3.85f, f.Clear);
        f.Window(7.65f, 10.15f, 7.95f, 9.85f, 1.05f, 3.85f, f.Clear);
        f.Lined(H, CastleStuff.Plaster, new Color32(150, 60, 52, 255));
        f.Finish(1.1f, H, CastleStuff.Plaster, new Color32(150, 60, 52, 255), 0, 2, 3);
        for (int w = 0; w < 4; w++)
        {
            f.Panels(w, 1.1f, CastleFit.Walnut, 2, 0.55f);
            f.Banded(w, 1.18f, H - 0.24f, CastleFit.Crimson, 1.15f);
        }
        f.Joists(H, false, 0.62f, 0.42f, CastleFit.Oak, new Color32(168, 132, 86, 255), true);
        f.Doorway(0, 6.4f, 1.7f, 3.1f, CastleFit.Walnut);
        f.Doorway(3, 9.5f, 1.6f, 3.1f, CastleFit.Walnut);
        f.Before(3, _ => f.In(f.Along(3, 4.3f), 0f, 0.06f, 0f, () =>
        {
            f.Housed(0f, 0f, 0f, 2.7f, 2.75f, 3.35f, CastleFit.Crimson, new Color32(196, 156, 84, 255));
            f.Candle(-1.05f, 0.9f, 0.22f, 0.2f);
        }));
        f.Carpet(7.4f, 5.4f, 5.2f, 3.8f, CastleFit.Blue, CastleFit.Crimson);
        Hearth(f);
        Bath(f);
        Desk(f);
        Beside(f);
        Middle(f);
        f.Wheel(7.2f, 2.72f, 5.6f, 0.62f, 8, H - 0.2f);
        f.Is(8.85f, 8.5f, -40f, CastleRole.Woman, "twisting cord, on a seat", 9f, 22.8f);
        f.Is(6.1f, 8.5f, 40f, CastleRole.Noble, "hands on the knees, on a seat", 18f, 22.8f);
        f.Is(3.6f, 6.9f, 230f, CastleRole.Woman, "packing a basket, standing", 8f, 18f);
    }

    static void Hearth(CastleFit f)
    {
        f.In(7.6f, 0f, V, 180f, () =>
        {
            f.Hood(2.9f, 0.8f, 1.6f, H - 0.2f, new Color32(214, 204, 184, 255), () => f.In(0f, 2.75f, 0.72f, 0f, () => f.Shield(0f, 0f, 0.95f, CastleFit.Crimson, CastleFit.Gold, 0)));
            f.Fire(0f, 0.09f, 0.4f, 0.55f, 9f);
            f.Turned(-1.1f, 2f, 0.86f, CastleStuff.Hide, new Color32(72, 102, 140, 255), 9, (0.05f, 0f), (0.1f, 0.1f), (0.05f, 0.24f), (0.07f, 0.3f));
            f.Candle(-0.7f, 2f, 0.86f, 0.24f);
            f.Candle(1f, 2f, 0.86f, 0.24f);
            f.Soft(() =>
            {
                f.Use(CastleStuff.Timber, CastleFit.PaleOak);
                for (int k = 0; k < 6; k++) f.m.Beam(CastleFit.P(1.75f, 0.08f + 0.14f * (k / 3), 0.2f + 0.16f * (k % 3)), CastleFit.P(2.4f, 0.08f + 0.14f * (k / 3), 0.22f + 0.16f * (k % 3)), 0.13f, 0.13f);
            });
        });
        f.Chair(8.9f, 8.45f, -40f, 1.45f, CastleFit.Green);
        f.Chair(6.05f, 8.45f, 40f, 1.45f, CastleFit.Green);
        f.Stool(7.5f, 8.2f, 0.42f, CastleFit.Walnut);
        f.Cup(7.52f, 0.42f, 8.2f, CastleFit.Gold);
        f.Hound(7.5f, 9.3f, 80f, new Color32(186, 166, 134, 255));
    }

    static void Middle(CastleFit f)
    {
        f.Turned(7.6f, 0f, 4.9f, CastleStuff.Planks, CastleFit.Walnut, 12, (0.34f, 0f), (0.1f, 0.12f), (0.08f, 0.6f), (0.3f, 0.7f), (0.62f, 0.71f), (0.62f, 0.77f));
        foreach (var (x, z, turn) in new[] { (6.75f, 4.6f, 72f), (8.5f, 5.2f, 250f) }) f.Chair(x, z, turn, 1.25f, CastleFit.Blue);
        f.Candle(7.6f, 0.775f, 4.9f, 0.26f);
        f.Apples(7.35f, 0.775f, 5.15f, new Color32(150, 66, 48, 255));
        f.Jug(7.85f, 0.775f, 5.05f, CastleFit.Pewter, 0.9f);
        f.Cup(7.4f, 0.775f, 4.6f, CastleFit.Gold);
        f.Cup(7.95f, 0.775f, 4.7f, CastleFit.Gold);
        f.Bench(10.6f, 7f, 1.8f, -90f, CastleFit.Walnut);
        f.Carpet(10.4f, 3.3f, 2.4f, 2.2f, CastleFit.Green, CastleFit.Crimson);
        f.Chest(4.4f, 0.45f, 0f, 1.3f, CastleFit.Oak);
    }

    static void Bath(CastleFit f)
    {
        f.In(11.4f, 0f, 9.75f, 180f, () =>
        {
            f.Wood(CastleFit.PaleOak);
            f.m.Ring(0f, 0f, 0.7f, 0.77f, 0f, 0.72f, 16, 0f, 0f, 360f, CastleMason.Side.Under);
            f.Soft(() =>
            {
                f.Use(CastleStuff.Water, new Color32(116, 146, 150, 255));
                f.m.Drum(0f, 0f, 0.71f, 0.71f, 0.5f, 0.56f, 16);
                f.Use(CastleStuff.Gilt, CastleFit.Copper);
                foreach (float y in new[] { 0.14f, 0.56f }) f.m.Drum(0f, 0f, 0.785f, 0.785f, y, y + 0.05f, 16, 0f, false);
                f.Use(CastleStuff.Cloth, CastleFit.Linen);
                f.m.Beam(CastleFit.P(-0.78f, 0.5f, 0.1f), CastleFit.P(-0.62f, 0.75f, 0.1f), 0.5f, 0.02f);
                f.m.Beam(CastleFit.P(-0.79f, 0.2f, 0.1f), CastleFit.P(-0.79f, 0.52f, 0.1f), 0.5f, 0.02f);
            });
            f.Stool(1.1f, 0.3f);
            f.Jug(1.1f, 0.44f, 0.3f, CastleFit.Copper, 1.1f);
        });
        for (int k = 0; k < 4; k++)
            f.In(9.95f + 0.02f * (k % 2), 0f, 8.95f + 0.46f * k, k % 2 == 0 ? 78f : 102f, () =>
            {
                f.Wood(CastleFit.Walnut);
                f.m.Box(-0.24f, 0.24f, 0.05f, 1.75f, -0.02f, 0.02f);
                f.Soft(() =>
                {
                    f.Use(CastleStuff.Cloth, k % 2 == 0 ? new Color32(192, 154, 88, 255) : CastleFit.Green);
                    foreach (float s in new[] { -1f, 1f }) f.In(0f, 0f, s * 0.022f, s < 0f ? 180f : 0f, () => f.Sheet(-0.2f, 0.2f, 0.15f, 1.66f, 0.004f));
                });
            });
    }

    static void Desk(CastleFit f)
    {
        f.In(13.2f, 0f, 3.3f, -90f, () =>
        {
            f.Table(0f, 0f, 1.5f, 0.8f, 0.78f, CastleFit.Walnut);
            CastleRoomBooks.Open(f, 0f, 0.785f, 0.05f, 180f);
            f.Candle(-0.55f, 0.785f, -0.15f, 0.26f);
            f.Cup(0.5f, 0.785f, 0.1f, CastleFit.Gold);
            CastleRoomBooks.Book(f, 0.5f, 0.785f, -0.2f, 20f, CastleFit.Crimson);
        });
        f.Chair(12.2f, 3.3f, 90f, 1.4f, CastleFit.Blue);
        f.Drapes(1, 3.3f, 2.5f, 3.9f, new Color32(168, 128, 66, 255), 0.5f, 0.2f);
        f.Drapes(1, 8.9f, 2.5f, 3.9f, new Color32(168, 128, 66, 255), 0.5f, 0.2f);
    }

    static void Beside(CastleFit f)
    {
        f.Chest(3.85f, 4.3f, 90f, 1.9f, CastleFit.Oak, 0.5f);
        f.Soft(() =>
        {
            f.Use(CastleStuff.Cloth, new Color32(70, 92, 128, 255));
            f.m.Box(3.62f, 4.1f, 0.575f, 0.68f, 3.7f, 4.25f, CastleMason.Side.Under);
            f.Use(CastleStuff.Cloth, CastleFit.Linen);
            f.m.Box(3.66f, 4.06f, 0.68f, 0.74f, 3.75f, 4.15f, CastleMason.Side.Under);
        });
        f.Cupboard(2.6f, 0.05f, 0f, 1.9f, 2.3f);
        f.Table(0.7f, 6.75f, 0.7f, 0.9f, 0.74f, CastleFit.Walnut);
        f.Candle(0.6f, 0.745f, 6.6f, 0.28f);
        f.Bowl(0.7f, 0.745f, 6.95f, new Color32(188, 200, 204, 255), 0.17f);
        f.Before(0, _ =>
        {
            f.In(10.4f, 0f, 0.05f, 0f, () =>
            {
                f.Cupboard(0f, 0f, 0f, 2.2f, 1.05f, CastleFit.Oak);
                f.Soft(() =>
                {
                    f.Use(CastleStuff.Gilt, CastleFit.Gold);
                    f.m.Box(-0.52f, 0.52f, 1.5f, 2.9f, 0.04f, 0.1f, CastleMason.Side.Back);
                    f.Use(CastleStuff.Iron, new Color32(146, 158, 164, 255));
                    f.Sheet(-0.42f, 0.42f, 1.6f, 2.8f, 0.105f);
                });
                foreach (float s in new[] { -0.85f, 0.85f }) f.Candle(s, 1.13f, 0.3f, 0.3f);
                for (int k = 0; k < 4; k++) f.Turned(-0.4f + 0.24f * k, 1.13f, 0.3f, CastleStuff.Hide, CastleFit.Dyes[k], 8, (0.04f, 0f), (0.065f, 0.07f), (0.02f, 0.13f), (0.028f, 0.17f));
            });
            f.Sconce(4.4f, 2.1f);
            f.Sconce(8.1f, 2.1f);
        });
        f.Before(2, _ =>
        {
            f.In(f.Along(2, 3.2f), 0f, 0f, 0f, () => f.Woven(0f, 1.3f, 0.12f, CastlePictures.Lady, CastlePictures.Dyed, true, CastleStuff.Cloth, 0.1f));
            f.Sconce(f.Along(2, 9.6f), 2.1f);
        });
        f.Chest(3.2f, V - 0.4f, 180f, 1.4f, CastleFit.Walnut);
    }
}
