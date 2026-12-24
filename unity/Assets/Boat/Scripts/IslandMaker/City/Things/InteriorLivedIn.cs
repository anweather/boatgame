using System.Collections.Generic;
using UnityEngine;
using static InteriorFit;
using static InteriorFurniture;

// What shows that people live in a cottage: the trade's things by the door, water, a broom and fuel, toys dropped where they were played with, the spinning in the light, stores, and the second room's own use.
public static class InteriorLivedIn
{
    public const float DoorReach = 2.6f;

    static readonly Dictionary<ThingKind, (float a, float b, float high, bool lean)> Sizes = new()
    {
        { ThingKind.Spade, (0.22f, 0.12f, 1.15f, true) },
        { ThingKind.Shovel, (0.28f, 0.12f, 1.25f, true) },
        { ThingKind.Hoe, (0.2f, 0.1f, 1.5f, true) },
        { ThingKind.Rake, (0.4f, 0.1f, 1.6f, true) },
        { ThingKind.Pitchfork, (0.25f, 0.1f, 1.6f, true) },
        { ThingKind.Scythe, (0.6f, 0.12f, 1.5f, true) },
        { ThingKind.Axe, (0.2f, 0.1f, 0.8f, true) },
        { ThingKind.Broom, (0.3f, 0.12f, 1.3f, true) },
        { ThingKind.Oar, (0.18f, 0.1f, 2.3f, true) },
        { ThingKind.Ladder, (0.45f, 0.1f, 2.2f, true) },
        { ThingKind.NetHeap, (0.9f, 0.7f, 0.3f, false) },
        { ThingKind.NetFloat, (0.6f, 0.3f, 0.15f, false) },
        { ThingKind.CrabPot, (0.6f, 0.45f, 0.4f, false) },
        { ThingKind.FishBasket, (0.5f, 0.4f, 0.4f, false) },
        { ThingKind.Basket, (0.48f, 0.48f, 0.4f, false) },
        { ThingKind.Sack, (0.45f, 0.35f, 0.7f, false) },
        { ThingKind.Barrel, (0.55f, 0.55f, 0.8f, false) },
        { ThingKind.Bucket, (0.32f, 0.32f, 0.3f, false) },
        { ThingKind.Anvil, (0.45f, 0.4f, 0.75f, false) },
        { ThingKind.Crock, (0.26f, 0.26f, 0.32f, false) },
        { ThingKind.PeatStack, (0.6f, 0.4f, 0.5f, false) },
        { ThingKind.WashTub, (0.7f, 0.7f, 0.35f, false) },
    };

    public static List<ThingKind> TradeThings(CottageTrade trade, System.Func<int, float> u)
    {
        var list = new List<ThingKind>();
        void Maybe(ThingKind k, float share, int n) { if (u(n) < share) list.Add(k); }
        switch (trade)
        {
            case CottageTrade.Fisher:
                list.Add(ThingKind.NetHeap);
                list.Add(ThingKind.Oar);
                Maybe(ThingKind.FishBasket, 0.6f, 1);
                Maybe(ThingKind.CrabPot, 0.5f, 2);
                Maybe(ThingKind.NetFloat, 0.4f, 3);
                break;
            case CottageTrade.Farmer:
                list.Add(ThingKind.Spade);
                list.Add(ThingKind.Pitchfork);
                list.Add(ThingKind.Sack);
                Maybe(ThingKind.Sack, 0.5f, 1);
                Maybe(ThingKind.Scythe, 0.4f, 2);
                Maybe(ThingKind.Basket, 0.5f, 3);
                break;
            case CottageTrade.Labourer:
                list.Add(ThingKind.Spade);
                list.Add(ThingKind.Hoe);
                Maybe(ThingKind.Basket, 0.5f, 1);
                break;
            case CottageTrade.Smith:
                list.Add(ThingKind.Anvil);
                list.Add(ThingKind.Bucket);
                list.Add(ThingKind.Basket);
                break;
            case CottageTrade.Miller:
                list.Add(ThingKind.Sack);
                list.Add(ThingKind.Sack);
                list.Add(ThingKind.Sack);
                Maybe(ThingKind.Basket, 0.5f, 1);
                break;
            case CottageTrade.Woodman:
                list.Add(ThingKind.Axe);
                list.Add(ThingKind.Basket);
                Maybe(ThingKind.Sack, 0.4f, 1);
                break;
            case CottageTrade.Collier:
                list.Add(ThingKind.Sack);
                list.Add(ThingKind.Sack);
                list.Add(ThingKind.Rake);
                list.Add(ThingKind.Shovel);
                break;
            case CottageTrade.Forester:
                list.Add(ThingKind.Axe);
                list.Add(ThingKind.Barrel);
                list.Add(ThingKind.Basket);
                break;
            case CottageTrade.Quarrier:
                list.Add(ThingKind.Shovel);
                list.Add(ThingKind.Bucket);
                list.Add(ThingKind.Basket);
                break;
            case CottageTrade.Alewife:
                list.Add(ThingKind.Barrel);
                list.Add(ThingKind.Barrel);
                list.Add(ThingKind.Barrel);
                list.Add(ThingKind.Crock);
                break;
        }
        return list;
    }

    static InteriorThing Loose(InteriorWork w, ThingKind k, int room, int wall, float s, string why, int n)
    {
        var (a, b, high, lean) = Sizes[k];
        if (lean)
        {
            float tip = 9f + 13f * w.U(100 + n);
            float out_ = 0.08f + high * Mathf.Sin(tip * Mathf.Deg2Rad);
            var t = Against(w, room, wall, s, a, out_, k, high, why);
            t.tipped = tip;
            t.facing += 6f * w.H(110 + n);
            t.blocks = true;
            return t;
        }
        var g = Against(w, room, wall, s, a, b, k, high, why);
        Used(g, 0.03f + 0.18f * w.U(120 + n), 30f * w.H(130 + n));
        if (k == ThingKind.Barrel || k == ThingKind.Sack) g.sunk = 0.03f;
        return g;
    }

    static int TradeNear(InteriorWork w, CottageTrade trade)
    {
        var kinds = TradeThings(trade, n => 0.5f + 0.5f * TestGround.Hash(w.c.seed, n, 1301));
        int placed = 0, n = 0;
        foreach (var k in kinds)
        {
            n++;
            if (Near(w, k, n, "by the door")) placed++;
        }
        return placed;
    }

    static bool Near(InteriorWork w, ThingKind k, int n, string why)
    {
        var (a, _, _, _) = Sizes[k];
        int room = w.doorRoom;
        var (u0, u1, _, _) = w.Room(room);
        var tries = new List<(int wall, float s)>();
        for (int step = 0; step < 14; step++)
        {
            tries.Add((0, w.d1 + 0.12f + a * 0.5f + 0.12f * step));
            tries.Add((0, w.d0 - 0.12f - a * 0.5f - 0.12f * step));
        }
        if (w.U(140 + n) < 0.5f) tries.Reverse();
        float door = (w.d0 + w.d1) * 0.5f;
        if (u1 - door < 1.8f)
            for (float s = 0.35f; s < 1.6f; s += 0.15f) tries.Add((3, s));
        if (door - u0 < 1.8f)
            for (float s = 0.3f; s < 1.4f; s += 0.15f) tries.Add((2, s));
        foreach (var (wall, s) in Walls(w, room, a, 0.15f)) tries.Add((wall, s));
        foreach (var (wall, s) in tries)
        {
            var t = Loose(w, k, room, wall, s, why, n);
            if (Vector2.Distance(t.at, new Vector2(door, 0.3f)) > DoorReach) continue;
            if (Fit(w, t)) return true;
        }
        return false;
    }

    public static void Trade(InteriorWork w, CottageHousehold hh)
    {
        int placed = TradeNear(w, hh.trade);
        Must(w, placed > 0, "the trade's things by the door");
        if (hh.trade == CottageTrade.Alewife)
        {
            foreach (var (wall, s) in Walls(w, 0, 1.4f, 0.3f))
            {
                var t = Against(w, 0, wall, s, 1.4f, 0.36f, ThingKind.Bench, Seat, "for the drinkers");
                Used(t, 0.05f + 0.1f * w.U(150), 6f * w.H(151));
                t.sunk = 0.02f;
                if (Fit(w, t)) break;
            }
        }
    }

    public static void Daily(InteriorWork w, CottageHousehold hh)
    {
        if (Count(w, ThingKind.Bucket) == 0) Near(w, ThingKind.Bucket, 201, "water by the door");
        bool broom = false;
        if (w.hearth != null)
        {
            var tries = new List<(int wall, float s)> { (2, 0.25f), (2, w.D - 0.25f), (0, 0.2f), (1, 0.2f) };
            foreach (var (wall, s) in tries)
                if (!broom && Fit(w, Loose(w, ThingKind.Broom, 0, wall, s, "in the corner by the hearth", 202))) broom = true;
        }
        if (!broom) Near(w, ThingKind.Broom, 203, "in the corner by the door");
        var fuel = w.c.place == FjordVillage.Key || w.c.place == MountainVillage.Key || w.c.place == TundraVillage.Key ? ThingKind.PeatStack : ThingKind.Basket;
        if (w.hearth != null)
            for (int k = 0; k < 8; k++)
            {
                float side = (k % 2 == 0 ? 1f : -1f);
                float s = w.D * 0.5f + side * (w.hearth.size.x * 0.5f + 0.35f + 0.12f * (k / 2));
                var t = Loose(w, fuel, 0, 2, s, "fuel by the hearth", 204 + k);
                if (Fit(w, t)) break;
            }
    }

    static int Count(InteriorWork w, ThingKind k) => w.things.FindAll(t => t.kind == k).Count;

    public static void Toys(InteriorWork w, CottageHousehold hh)
    {
        if (hh.children == 0) return;
        var toys = new List<ThingKind> { ThingKind.Doll, ThingKind.SpinningTop, ThingKind.Ball };
        if (hh.trade == CottageTrade.Fisher) toys.Add(ThingKind.ToyBoat);
        int count = Mathf.Min(2, hh.children);
        int start = Mathf.FloorToInt(w.U(230) * toys.Count);
        for (int i = 0; i < count; i++)
        {
            var k = toys[(start + i) % toys.Count];
            var size = k switch { ThingKind.Doll => new Vector2(0.28f, 0.12f), ThingKind.ToyBoat => new Vector2(0.36f, 0.13f), ThingKind.Ball => new Vector2(0.18f, 0.18f), _ => new Vector2(0.09f, 0.09f) };
            for (int tries = 0; tries < 30; tries++)
            {
                int room = w.two && w.U(240 + tries) < 0.4f ? 1 : 0;
                var (u0, u1, v0, v1) = w.Room(room);
                var at = new Vector2(Mathf.Lerp(u0 + 0.2f, u1 - 0.2f, w.U(250 + tries)), Mathf.Lerp(v0 + 0.2f, v1 - 0.2f, w.U(260 + tries)));
                float wallNear = Mathf.Min(Mathf.Min(at.x - u0, u1 - at.x), Mathf.Min(at.y - v0, v1 - at.y));
                if (wallNear > 0.6f && (w.table == null || Vector2.Distance(at, w.table.at) > 0.8f)) continue;
                var t = Free(w, room, at, 360f * w.U(270 + tries), size.x, size.y, k, Mathf.Min(size.x, size.y), "dropped where it was played with");
                t.blocks = false;
                if (Fit(w, t)) break;
            }
        }
    }

    public static void Spinning(InteriorWork w, CottageHousehold hh)
    {
        if (!hh.spins) return;
        var spots = new List<(int room, int wall, float s)>();
        foreach (var win in w.windows)
        {
            if (win.wall == 2) continue;
            float mid = (win.from + win.to) * 0.5f;
            int room = w.two && mid > w.P ? 1 : 0;
            if (win.wall == 3 && w.two) room = 1;
            spots.Add((room, win.wall, mid));
            spots.Add((room, win.wall, mid + 0.6f));
            spots.Add((room, win.wall, mid - 0.6f));
        }
        foreach (var (room, wall, s) in spots)
        {
            var t = Against(w, room, wall, s, 0.9f, 0.5f, ThingKind.SpinningWheel, 0.95f, "by the light");
            Used(t, 0.25f + 0.2f * w.U(280), 180f + 25f * w.H(281));
            if (Fit(w, t))
            {
                if (hh.Alone) break;
                var stool = Free(w, room, t.at - t.Front * 0.55f + t.Along * 0.1f, t.facing + 10f * w.H(282), 0.36f, 0.36f, ThingKind.Stool, Seat, "at the wheel");
                Fit(w, stool);
                break;
            }
        }
        if (w.two && w.U(283) < 0.45f)
            foreach (var (wall, s) in Walls(w, 1, 1.5f, 0.2f))
            {
                var t = Against(w, 1, wall, s, 1.5f, 1.3f, ThingKind.Loom, 1.6f, "in the chamber");
                Used(t, 0.05f, 2f * w.H(284));
                if (Fit(w, t)) break;
            }
    }

    public static void Stores(InteriorWork w, CottageHousehold hh)
    {
        var want = new List<ThingKind>();
        if (hh.trade == CottageTrade.Fisher || w.c.standing != Standing.Low) want.Add(ThingKind.Barrel);
        int crocks = hh.Alone ? 0 : 1 + Mathf.FloorToInt(w.U(290) * 2f);
        for (int i = 0; i < crocks; i++) want.Add(ThingKind.Crock);
        if (hh.trade is CottageTrade.Farmer or CottageTrade.Labourer or CottageTrade.Miller) want.Add(ThingKind.Sack);
        int n = 0;
        foreach (var k in want)
        {
            n++;
            int room = w.two && w.U(300 + n) < 0.6f ? 1 : 0;
            bool done = false;
            foreach (var (wall, s) in Walls(w, room, Sizes[k].a, 0.3f))
            {
                var t = Loose(w, k, room, wall, s, room == 1 ? "kept in the chamber" : "kept by the wall", 310 + n);
                if (Fit(w, t))
                {
                    done = true;
                    if (k == ThingKind.Barrel) w.lay.worn.Add((t.at, 0.4f));
                    break;
                }
            }
            if (!done && room == 1)
                foreach (var (wall, s) in Walls(w, 0, Sizes[k].a, 0.3f))
                    if (Fit(w, Loose(w, k, 0, wall, s, "kept by the wall", 330 + n))) break;
        }
    }

    public static void Chamber(InteriorWork w, CottageHousehold hh)
    {
        if (!w.two) return;
        bool inChamber(ThingKind k) => w.things.Exists(t => t.room == 1 && t.kind == k);
        if (w.doorRoom == 0)
        {
            if (!inChamber(ThingKind.BoxBed) && (w.c.standing != Standing.Low || hh.old > 0 || w.U(401) < 0.5f))
                foreach (var (wall, s) in Walls(w, 1, 1.9f, 0.15f))
                {
                    var t = UseAt(Against(w, 1, wall, s, 1.9f, 1.2f, ThingKind.BoxBed, 1.6f, "the best bed, kept for the old or a guest"));
                    if (Fit(w, t, "a bed")) break;
                }
            var bed = w.things.Find(t => t.room == 1 && t.kind == ThingKind.BoxBed);
            if (bed != null && !inChamber(ThingKind.Chest)) Chest(w, bed, 1);
            if (!inChamber(ThingKind.Stool) && !hh.Alone)
                foreach (var (wall, s) in Walls(w, 1, 0.4f, 0.3f))
                {
                    var t = Against(w, 1, wall, s, 0.36f, 0.36f, ThingKind.Stool, Seat, "left in the chamber");
                    Used(t, 0.1f + 0.3f * w.U(402), 30f * w.H(403));
                    if (Fit(w, t)) break;
                }
            return;
        }
        var work = new List<ThingKind> { ThingKind.WashTub, ThingKind.Barrel, ThingKind.Sack, ThingKind.Ladder };
        int n = 0;
        foreach (var k in work)
        {
            n++;
            foreach (var (wall, s) in Walls(w, 1, Sizes[k].a, 0.25f))
                if (Fit(w, Loose(w, k, 1, wall, s, "in the outer room", 410 + n))) break;
        }
        foreach (var (wall, s) in Walls(w, 1, 1.4f, 0.3f))
        {
            var t = Against(w, 1, wall, s, 1.4f, 0.36f, ThingKind.Bench, Seat, "a work bench in the outer room");
            Used(t, 0.05f + 0.1f * w.U(420), 5f * w.H(421));
            if (Fit(w, t)) break;
        }
    }
}
