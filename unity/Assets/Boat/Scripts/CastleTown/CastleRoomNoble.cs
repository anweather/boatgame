using System.Collections.Generic;
using UnityEngine;

// The hall of one noble house (#1824): what money looks like in a town below a castle. Oak to a man's height and cloth above it, a painted ceiling one could touch from a chair, a table with a carpet on it, a harp by the fire, silver on the sideboard, and one chest too many.
public static class CastleRoomNoble
{
    public static void Lay(CastleFit f, List<(float at, float wide, float sill, float high)> front)
    {
        float u = f.U, v = f.V;
        foreach (var (at, wide, sill, high) in front)
            if (sill < 0.1f)
            {
                f.gaps.Add(new CastleGap(2, at, wide, high));
                f.Way(2, at);
            }
            else f.Pane(2, at, wide, sill, high);
        f.gaps.Add(new CastleGap(0, 5.2f, 2.6f, f.H));
        f.Finish(1.9f, f.H, CastleStuff.Plaster, new Color32(214, 196, 160, 255), 0, 1, 2, 3);
        for (int w = 0; w < 4; w++) f.Panels(w, 1.9f, CastleFit.Oak, 3, 0.6f);
        f.Joists(f.H, false, 0.6f, 0.34f, CastleFit.Oak, new Color32(196, 164, 116, 255), true);
        f.Soft(() =>
        {
            f.Wood(new Color32(126, 90, 58, 255));
            f.Toward(Vector3.up, CastleFit.P(0f, 0.01f, 0f), CastleFit.P(u, 0.01f, 0f), CastleFit.P(u, 0.01f, v), CastleFit.P(0f, 0.01f, v));
        });
        Fire(f, 5.2f);
        Table(f, u - 5.2f, 4.3f);
        Walls(f, u, v);
        Corner(f, u, v);
        f.Wheel(5.2f, 2.35f, 5f, 0.6f, 8, f.H - 0.15f);
        f.Wheel(u - 5.2f, 2.35f, 4.3f, 0.6f, 8, f.H - 0.15f);
    }

    static void Fire(CastleFit f, float x)
    {
        f.In(x, 0f, 0f, 0f, () =>
        {
            f.Hood(2.7f, 0.75f, 1.45f, f.H - 0.17f, CastleFit.PaleStone, () => f.In(0f, 2.4f, 0.68f, 0f, () => f.Shield(0f, 0f, 0.8f, CastleFit.Blue, CastleFit.Gold, 1)));
            f.Fire(0f, 0.09f, 0.36f, 0.48f, 8f);
            foreach (float s in new[] { -1f, 1f }) f.Candle(s, 1.86f, 0.84f, 0.26f);
            f.Turned(0.45f, 1.86f, 0.84f, CastleStuff.Hide, new Color32(88, 116, 146, 255), 9, (0.05f, 0f), (0.1f, 0.1f), (0.05f, 0.24f), (0.07f, 0.3f));
        });
        f.Carpet(x, 2.9f, 3.6f, 2.4f, CastleFit.Crimson, CastleFit.Blue);
        f.Chair(x - 1.5f, 2.7f, 40f, 1.4f, CastleFit.Green);
        f.Chair(x + 1.5f, 2.7f, -40f, 1.4f, CastleFit.Green);
        f.Hound(x - 0.2f, 1.95f, 80f, new Color32(150, 126, 96, 255));
        f.Is(x + 1.46f, 2.74f, -40f, CastleRole.Noble, "hands in the lap, on a seat", 9f, 22.8f);
        f.In(x + 3f, 0f, 1.5f, 200f, () => Harp(f));
        f.Stool(x + 2.75f, 2.3f, 0.46f, CastleFit.Walnut);
        f.Is(x + 2.75f, 2.3f, 190f, CastleRole.Woman, "twisting cord, on a seat", 10f, 22.7f);
    }

    static void Harp(CastleFit f) => f.Soft(() =>
    {
        f.Use(CastleStuff.Gilt, CastleFit.Gold);
        Vector3 foot = new(0f, 0.08f, 0.32f), neck = new(0f, 1.35f, 0.42f), tip = new(0f, 1.62f, -0.42f), half = Vector3.Lerp(neck, tip, 0.5f) - Vector3.up * 0.09f;
        f.m.Beam(foot, tip, 0.07f, 0.09f);
        f.m.Beam(foot, neck, 0.16f, 0.12f);
        f.m.Beam(neck, half, 0.07f, 0.1f);
        f.m.Beam(half, tip, 0.07f, 0.1f);
        f.Use(CastleStuff.Cloth, CastleFit.Linen);
        for (int k = 1; k < 13; k++) f.m.Beam(Vector3.Lerp(foot, neck, k / 13f), Vector3.Lerp(tip, neck, k / 13f) - Vector3.up * 0.06f, 0.006f, 0.006f, CastleMason.Side.Ends);
    });

    static void Table(CastleFit f, float x, float z)
    {
        f.Carpet(x, z, 5.6f, 3.6f, CastleFit.Blue, CastleFit.Crimson);
        f.Table(x, z, 3.8f, 1.2f, 0.78f, CastleFit.Walnut, true);
        f.Soft(() =>
        {
            f.Use(CastleStuff.Cloth, CastleFit.Crimson);
            f.m.Box(x - 1.3f, x + 1.3f, 0.78f, 0.79f, z - 0.62f, z + 0.62f, CastleMason.Side.Under);
            foreach (float s in new[] { -1f, 1f }) f.In(x, 0f, z + s * 0.61f, s < 0f ? 180f : 0f, () =>
            {
                f.Folds(-1.3f, 1.3f, 0.45f, 0.79f, CastleFit.Crimson, 0.015f, 0.2f, 0.01f);
                f.Use(CastleStuff.Gilt, CastleFit.Gold);
                f.m.Box(-1.3f, 1.3f, 0.47f, 0.51f, 0.025f, 0.04f, CastleMason.Side.Back);
            });
        });
        f.Laid(x, 0.79f, z, 2.6f, 9);
        foreach (float k in new[] { -1.2f, 0f, 1.2f })
            foreach (float s in new[] { -1f, 1f }) f.Chair(x + k, z + s * 1f, s < 0f ? 0f : 180f, 1.2f, k == 0f ? CastleFit.Crimson : CastleFit.Blue);
        f.Is(x - 1.2f, z + 0.96f, 180f, CastleRole.Noble, "chin in hand, on a seat", 10f, 22.8f);
        f.Is(x, z - 0.96f, 0f, CastleRole.Noble, "talking, on a seat", 11f, 22.7f);
        f.Is(x - 3.4f, z + 1.9f, 60f, CastleRole.Woman, "sweeping", 7f, 19f);
    }

    static void Walls(CastleFit f, float u, float v)
    {
        f.Before(0, _ =>
        {
            f.Woven(1.9f, 1.98f, 0.066f, CastlePictures.Stag, CastlePictures.Dyed, true, CastleStuff.Cloth, 0.09f);
            f.Woven(u - 2.4f, 1.98f, 0.066f, CastlePictures.Ship, CastlePictures.Dyed, true, CastleStuff.Cloth, 0.09f);
            f.Woven(u - 6.6f, 1.98f, 0.066f, CastlePictures.Lady, CastlePictures.Dyed, true, CastleStuff.Cloth, 0.09f);
            f.In(u - 4.6f, 0f, 0.05f, 0f, () => Silver(f));
            f.Chest(u - 1.3f, 0.42f, 0f, 1.5f, CastleFit.Walnut);
            f.Chest(1.2f, 0.42f, 0f, 1.3f, CastleFit.Oak);
        });
        f.Before(1, _ =>
        {
            f.Woven(v * 0.55f, 1.98f, 0.066f, CastlePictures.Stag, CastlePictures.Dyed, true, CastleStuff.Cloth, 0.09f);
            f.Sconce(v * 0.55f - 1.5f, 1.6f);
            f.Sconce(v * 0.55f + 1.5f, 1.6f);
            f.Bench(v * 0.55f, 0.35f, 2.4f, 0f, CastleFit.Walnut);
        });
        f.Before(3, _ =>
        {
            f.Woven(v * 0.5f, 1.98f, 0.066f, CastlePictures.Isle, CastlePictures.Dyed, true, CastleStuff.Cloth, 0.09f);
            f.Sconce(v * 0.5f - 1.6f, 1.6f);
            f.Cupboard(v * 0.5f, 0.02f, 0f, 1.9f, 1.5f);
        });
        foreach (var g in new List<CastleGap>(f.gaps))
            if (g.wall == 2) f.Drapes(2, (g.from + g.to) * 0.5f, g.to - g.from, 2.95f, CastleFit.Ochre, g.top < 2.6f ? 0.03f : 0.7f, 0.3f);
    }

    static void Silver(CastleFit f)
    {
        f.Cupboard(0f, 0f, 0f, 2.2f, 1.02f, CastleFit.Walnut);
        f.Wood(CastleFit.Walnut);
        foreach (float s in new[] { -1f, 1f }) f.m.Box(s * 1.04f - 0.035f, s * 1.04f + 0.035f, 1.1f, 1.9f, 0f, 0.3f, CastleMason.Side.Under | CastleMason.Side.Back);
        f.m.Box(-1.07f, 1.07f, 1.5f, 1.54f, 0f, 0.3f, CastleMason.Side.Back);
        f.m.Box(-1.12f, 1.12f, 1.88f, 1.94f, 0f, 0.34f, CastleMason.Side.Back);
        for (int k = 0; k < 7; k++)
        {
            float x = -0.9f + 0.3f * k;
            if (k % 2 == 0) f.Jug(x, 1.1f, 0.25f, k % 4 == 0 ? CastleFit.Gold : CastleFit.Pewter, 1.1f);
            else f.Cup(x, 1.1f, 0.28f, CastleFit.Gold);
            f.Dish(x, 1.68f, 0.13f, k % 3 == 0 ? CastleFit.Gold : CastleFit.Pewter);
        }
    }

    static void Corner(CastleFit f, float u, float v)
    {
        for (int k = 0; k < 5; k++)
            f.In(u * 0.5f + 0.4f + 0.02f * (k % 2), 0f, 4.6f + 0.58f * k, k % 2 == 0 ? 76f : 104f, () =>
            {
                f.Wood(CastleFit.Walnut);
                f.m.Box(-0.3f, 0.3f, 0.05f, 1.85f, -0.02f, 0.02f);
                f.Soft(() =>
                {
                    f.Use(CastleStuff.Cloth, k % 2 == 0 ? CastleFit.Green : CastleFit.Ochre);
                    foreach (float s in new[] { -1f, 1f }) f.In(0f, 0f, s * 0.022f, s < 0f ? 180f : 0f, () => f.Sheet(-0.25f, 0.25f, 0.16f, 1.76f, 0.004f));
                });
            });
        f.Carpet(4.6f, v - 2.3f, 3.4f, 2.2f, CastleFit.Green, CastleFit.Crimson);
        f.Turned(4.5f, 0f, v - 2.3f, CastleStuff.Planks, CastleFit.Walnut, 12, (0.34f, 0f), (0.1f, 0.12f), (0.08f, 0.6f), (0.3f, 0.7f), (0.55f, 0.71f), (0.55f, 0.77f));
        foreach (var (x, turn) in new[] { (3.65f, 90f), (5.35f, -90f) }) f.Chair(x, v - 2.3f, turn, 1.2f, CastleFit.Blue);
        for (int k = 0; k < 6; k++)
            f.Turned(4.28f + 0.22f * (k % 3), 0.775f, v - 2.42f + 0.24f * (k / 3), CastleStuff.Planks, k % 2 == 0 ? CastleFit.Linen : CastleFit.Black, 7, (0.03f, 0f), (0.018f, 0.03f), (0.028f, 0.09f), (0.01f, 0.12f));
        f.Lantern(u - 5.2f, 2.15f, 1.9f, f.H - 0.15f);
        f.Lantern(4.5f, 2.2f, v - 2.3f, f.H - 0.15f);
        f.Lantern(u - 1.6f, 2.2f, v - 2.4f, f.H - 0.15f);
        f.In(u - 0.5f, 0f, v - 2.6f, -90f, () =>
        {
            f.Table(0f, 0f, 1.6f, 0.7f, 0.78f, CastleFit.Walnut);
            for (int k = 0; k < 3; k++) CastleRoomBooks.Book(f, -0.5f, 0.785f + 0.055f * k, 0f, 14f * k, CastleFit.Dyes[k]);
            f.Jug(0.45f, 0.785f, 0f, new Color32(92, 120, 150, 255), 1.1f);
            f.Candle(0f, 0.785f, -0.1f, 0.26f);
        });
        f.In(1.3f, 0f, v - 1.3f, 130f, () =>
        {
            f.Table(0f, 0f, 1.3f, 0.75f, 0.78f, CastleFit.Walnut);
            CastleRoomBooks.Open(f, 0f, 0.785f, 0f, 180f);
            f.Candle(0.5f, 0.785f, -0.1f, 0.24f);
            CastleRoomBooks.Book(f, -0.45f, 0.785f, 0.05f, 20f, CastleFit.Blue);
        });
        f.Chair(1.9f, v - 1.9f, -50f, 1.25f, CastleFit.Blue);
        f.Globe(1.1f, v - 3.1f, 0.3f);
    }
}
