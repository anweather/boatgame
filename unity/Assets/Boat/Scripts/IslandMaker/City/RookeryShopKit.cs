using System;
using System.Collections.Generic;
using UnityEngine;
using static RookeryParts;

// The rookery landing's ledge shops and its inn (RookeryLandingKit): the counter's goods, the sign.
public static class RookeryShopKit
{
    internal static void Shop(KitRecipe r, Grown g, SettlementBuilding h, Func<Vector2, float> ground)
    {
        var f = RookeryLandingKit.Front(h, 0.95f);
        f.square = 5f;
        float middle = h.wide * 0.5f;
        string trade = h.household.use;
        var door = new FrontHole(middle, 0f, 1.7f, 2.35f, true);
        f.holes.Add(door);
        var counter = new FrontHole(middle + 0.31f * h.wide, 0.95f, 1.2f, 1.15f);
        f.holes.Add(counter);
        RookeryParts.Wall(r, g, f, RookeryLandingKit.Lowest(h, ground), trade == "guano trader" ? (x, y) => y > f.high - 0.45f ? null : U((int)(x * 9f), (int)(y * 9f), 8961) < 0.6f ? Black : RookeryParts.Deep : null);
        RookeryParts.Jambs(r, f, door, 0.55f);
        RookeryParts.Slabs(r, f, counter.at - 0.8f, counter.at + 0.8f, counter.low - 0.14f, 0.14f, 0.55f, h.seed + 4, Black, 3f);
        RookeryParts.Slabs(r, f, counter.at - 0.75f, counter.at + 0.75f, counter.low + counter.high, 0.18f, 0.2f, h.seed + 5, Black, 3f);
        RookeryParts.Brow(r, g, f, 0.55f, 0.75f, h.seed + 11);
        RookeryLandingKit.Perch(g, f, f.high + 0.78f, 0f, h.seed + 3, 0.3f);
        Goods(r, g, f, trade, counter, h.seed);
        float z = f.Z(middle, 2.6f) - 1.5f, x0 = middle - 0.44f * h.wide, x1 = middle + 0.47f * h.wide;
        foreach (float x in new[] { x0 + 0.2f, x1 - 0.2f })
        {
            RookeryParts.Pole(g, new Vector3(x, ground(new Vector2(x, z)) - 0.2f, z), new Vector3(x, 2.5f, z), 0.075f, h.seed + (int)x);
            RookeryParts.Pole(g, new Vector3(x, 2.5f, z - 0.15f), f.At(x, 3.05f, -0.1f), 0.05f, h.seed + 7);
        }
        RookeryParts.Pole(g, new Vector3(x0, 2.5f, z), new Vector3(x1, 2.52f, z), 0.065f, h.seed + 9);
        RookeryLandingKit.Thatch(g, x0 - 0.1f, x1 + 0.1f, z - 0.4f, f.Z(middle, 3f) + 0.35f, 2.52f, 3.12f, h.seed);
        Sign(r, g, new Vector3(x0 + 0.95f, 2.42f, z - 0.12f), trade, h.seed);
        RookeryParts.OilBowl(r, g, f.At(middle - 1.15f, 1.7f, 0.2f), 0.12f, 0.9f);
        float back = h.deep - 0.25f;
        RookeryLandingKit.Rooms(r, g, h, f, 0.6f, h.wide - 0.6f, back, false, 2.85f);
        RookeryLandingKit.Entered(r, f, door, 1.9f, h.wide - 1.9f, back - 1.35f, RookeryLandingKit.LeafOf(h), true);
    }

    static void Goods(KitRecipe r, Grown g, FrontForm f, string trade, FrontHole counter, int seed)
    {
        for (int k = 0; k < 3; k++)
        {
            var at = f.At(counter.at - 0.45f + 0.45f * k, counter.low + 0.02f, 0.26f);
            if (trade == "fishmonger") RookeryLandingKit.Fish(g, at + new Vector3(-0.1f, 0.05f, 0f), 0.55f, 40f * k, seed + k);
            else if (trade == "guano trader") RookeryParts.Sack(g, at, 0.3f, seed + k);
            else RookeryParts.Basket(g, at, 0.34f, seed + k, trade == "feather seller" ? RookeryParts.Feather : RookeryParts.Egg);
        }
        if (trade == "feather seller") RookeryParts.Quilt(g, f.At(f.from + 0.7f, 2.05f, 0.12f), f.At(f.from + 1.75f, 2.05f, 0.12f), 1.5f, 3);
        if (trade == "fishmonger") for (int k = 0; k < 4; k++) RookeryLandingKit.Fish(g, f.At(f.from + 0.6f + 0.32f * k, 1.6f, 0.14f), 0.62f, 90f, seed + 10 + k, true);
        if (trade == "guano trader") for (int k = 0; k < 5; k++) RookeryParts.Sack(g, f.At(f.from + 0.7f + 0.5f * (k % 3), k > 2 ? 0.55f : 0f, 0.35f), 0.52f, seed + k);
        if (trade == "egg seller") for (int k = 0; k < 3; k++) RookeryParts.Basket(g, f.At(f.from + 0.65f + 0.55f * k, 0f, 0.36f), 0.5f + 0.08f * (k % 2), seed + k);
    }

    static void Sign(KitRecipe r, Grown g, Vector3 at, string trade, int seed)
    {
        RookeryParts.Line(g, at, at - Vector3.up * 0.18f, 0f, 0.015f, 1);
        var c = at - Vector3.up * 0.5f;
        if (trade == "fishmonger") RookeryLandingKit.Fish(g, c + new Vector3(0f, 0.05f, 0f), 1f, 90f, seed);
        else if (trade == "guano trader") RookeryParts.Sack(g, c - Vector3.up * 0.3f, 0.45f, seed);
        else if (trade == "feather seller")
            for (int k = 0; k < 9; k++)
                foreach (float s in new[] { -1f, 1f })
                {
                    Vector3 p = c + new Vector3(0f, 0.3f - 0.09f * k, 0f), tip = p + new Vector3(s * 0.2f * Mathf.Sin(Mathf.PI * (k + 1.5f) / 11f), 0.12f, 0f), low = p - Vector3.up * 0.1f;
                    g.Facet(p, tip, low, RookeryParts.Feather);
                    g.Facet(p, low, tip, RookeryParts.Feather);
                }
        else if (trade == "inn")
        {
            g.Tube(new[] { c - Vector3.up * 0.28f, c - Vector3.up * 0.05f, c + Vector3.up * 0.2f }, t => 0.17f + 0.09f * t, 9, (_, j) => j == 1 ? Black : Yolk);
            g.Tube(new[] { c + new Vector3(0.22f, 0.12f, 0f), c + new Vector3(0.42f, 0.02f, 0f), c + new Vector3(0.19f, -0.16f, 0f) }, _ => 0.03f, 5, (_, _) => Yolk);
        }
        else RookeryParts.EggAt(g, c, 0.36f, trade == "egg seller" ? Yolk : RookeryParts.Egg);
        r.Begin(KitPart.Plank, Scrub);
    }

    internal static void InnOf(KitRecipe r, Grown g, SettlementBuilding h, Func<Vector2, float> ground)
    {
        var f = RookeryLandingKit.Front(h, 1.35f);
        f.square = 3.4f;
        float middle = h.wide * 0.5f;
        var door = new FrontHole(middle, 0f, 1.4f, 2.3f, true);
        f.holes.Add(door);
        f.holes.Add(new FrontHole(middle + 0.8f, RookeryLandingKit.Storey + 0.05f, 0.95f, 1.95f, true));
        var panes = new List<FrontHole>();
        foreach (float x in new[] { -0.33f, -0.2f, 0.21f, 0.34f }) panes.Add(new FrontHole(middle + x * h.wide, 1.05f, 0.6f, 0.72f));
        foreach (float x in new[] { -0.32f, -0.12f, 0.31f }) panes.Add(new FrontHole(middle + x * h.wide, RookeryLandingKit.Storey + 0.85f, 0.55f, 0.7f));
        f.holes.AddRange(panes);
        RookeryParts.Wall(r, g, f, RookeryLandingKit.Lowest(h, ground));
        foreach (var p in panes) RookeryParts.Window(r, g, f, p);
        RookeryParts.Jambs(r, f, door, 0.5f);
        RookeryParts.Slabs(r, f, f.from + 0.2f, f.to - 0.2f, RookeryLandingKit.Storey - 0.04f, 0.14f, 0.1f, h.seed + 31);
        RookeryParts.Brow(r, g, f, 0.7f, 1.05f, h.seed + 11, 0.5f);
        RookeryLandingKit.Perch(g, f, f.high + 0.95f, 0f, h.seed + 3, 0.35f);
        RookeryLandingKit.Balcony(r, g, f, middle - 0.36f * h.wide, middle + 0.36f * h.wide, RookeryLandingKit.Storey, 1.35f, h.seed);
        RookeryLandingKit.Flue(g, new Vector3(f.to - 1.5f, f.high + 0.3f, f.rock + 0.2f), 1.9f, h.seed);
        RookeryLandingKit.Flue(g, new Vector3(f.to - 2.3f, f.high + 0.3f, f.rock + 0.25f), 1.4f, h.seed + 1);
        Sign(r, g, new Vector3(middle - 1.7f, RookeryLandingKit.Storey - 0.25f, f.Z(middle, 2f) - 1.25f), "inn", h.seed);
        foreach (float s in new[] { -1f, 1f }) RookeryParts.OilBowl(r, g, f.At(middle + s * 1.15f, 1.85f, 0.22f), 0.12f, 1f);
        RookeryLandingKit.DoorSteps(r, f, door, ground);
        float back = h.deep - 0.25f;
        RookeryLandingKit.Rooms(r, g, h, f, 0.7f, h.wide - 0.7f, back, true, 2.8f);
        RookeryRooms.InnTables(r, new RoomForm { x0 = 0.7f, x1 = h.wide - 0.7f, z0 = 0.8f, z1 = back }, h.seed);
        RookeryLandingKit.Entered(r, f, door, middle - 1.3f, middle + 1.3f, back - 1.35f, RookeryLandingKit.LeafOf(h), true);
    }
}
