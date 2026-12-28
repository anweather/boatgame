using System;
using System.Collections.Generic;
using UnityEngine;

// What a square is filled with past its market (#1790, SquareLaying): a small square's water with a lamp and seats that face it, kiosks and few stalls by its use, a handcart stood by, shade, what stands by a way in, and the seats along its edge with a wall or a tree behind them.
public static partial class SquareLaying
{
    public const string Backrest = "backrest";
    public const float UnderTheSill = 0.06f, DrawnIn = 0.36f;

    static void Small(SquareLaid l)
    {
        var site = l.site;
        bool small = site.radius < SmallTo, still = site.use == SquareUse.Quiet || site.use == SquareUse.Forecourt;
        if (!small && site.use == SquareUse.Crossing) Water(l, SquareKind.Fountain);
        if (l.Count(SquareKind.Fountain) == 0) Water(l, SquareKind.WallFountain);
        SeatsByTheStones(l, 2);
        LampsByTheWater(l);
        Few(l, small ? still ? 0 : 1 : Mathf.Clamp(Mathf.RoundToInt(site.radius / 5f) - 1, 1, 5));
        if (!small) Carts(l, site.radius >= 16f ? 2 : 1);
        SeatsBefore(l, small ? 1 : 3);
        int first = Mathf.Max(0, Array.IndexOf(KioskTrades, site.trade)), many = small || still ? 1 : site.radius >= 14f ? 3 : 2;
        if (!small || !still)
            for (int k = 0; k < many; k++) Kiosk(l, KioskTrades[(first + k) % KioskTrades.Length], k == 0);
        if (!small || !still) Tables(l, 1);
        Trees(l, small ? 1 : Mathf.Clamp(Mathf.RoundToInt(site.radius / 6f), 2, 5));
    }

    static void Few(SquareLaid l, int stalls)
    {
        SquareThing first = default;
        for (int k = 0; k < stalls; k++)
        {
            bool alone = first.kind == null;
            float beside = StallEvery * ((k + 1) / 2);
            if (!Best(l, SquareKind.ClothStall, p => alone ? ToTheFeet(l, p) : first.on.front, p => alone ? Mathf.Abs(OffMiddle(l, p) - DrawnIn) * 8f : (first.on.mid + first.on.Side * (k % 2 == 0 ? beside : -beside) - p).magnitude, out var on)) return;
            Put(l, SquareKind.ClothStall, on, k == 0 && Array.IndexOf(Trades, l.site.trade) >= 0 ? l.site.trade : Trades[(l.site.seed + k * 3) % Trades.Length], k % 3 == 1);
            if (alone) first = l.things[l.things.Count - 1];
        }
    }

    static void ByTheWater(SquareLaid l, int seats)
    {
        LampsByTheWater(l);
        SeatsBefore(l, seats);
    }

    static void LampsByTheWater(SquareLaid l)
    {
        var water = l.things.Find(t => t.kind == SquareKind.Fountain || t.kind == SquareKind.WallFountain);
        for (int k = 0; water.kind != null && k < (water.kind == SquareKind.Fountain ? 2 : 1); k++) LampBy(l, water.on.mid, water.kind == SquareKind.Fountain ? 3.9f : 2.6f);
    }

    static void LampBy(SquareLaid l, Vector2 water, float off)
    {
        if (Best(l, SquareKind.Lamp, p => (water - p).normalized, p => Mathf.Abs((p - water).magnitude - off) * 3f + OffMiddle(l, p) * 2f + BesideALamp(l, p, off * 1.5f), out var on)) Put(l, SquareKind.Lamp, on);
    }

    static float BesideALamp(SquareLaid l, Vector2 p, float far)
    {
        float s = 0f;
        foreach (var t in l.things)
            if (t.kind == SquareKind.Lamp) s += Mathf.Max(0f, far - (t.on.mid - p).magnitude) * 4f;
        return s;
    }

    static void Carts(SquareLaid l, int most)
    {
        for (int k = 0; k < most; k++)
        {
            int hand = k;
            if (!Best(l, SquareKind.HandCart, p => Aslant(ToTheFeet(l, p), hand == 0 ? 60f : -75f), p => Mathf.Abs(OffMiddle(l, p) - (l.site.use == SquareUse.Market ? 0.62f : DrawnIn)) * 10f + Mathf.Abs(Clearance(l, p) - 2.2f) * 1.5f, out var on)) return;
            Put(l, SquareKind.HandCart, on, k == 0 ? "sacks" : "crocks");
        }
    }

    static Vector2 Aslant(Vector2 way, float degrees)
    {
        var turned = Quaternion.Euler(0f, 0f, degrees) * new Vector3(way.x, way.y, 0f);
        return new Vector2(turned.x, turned.y);
    }

    public const float SitsOut = 0.78f;

    static void Tables(SquareLaid l, int most)
    {
        var late = l.things.Find(t => t.late);
        var by = late.kind != null ? late.on.mid + late.on.front * 1.5f : l.site.at;
        for (int k = 0; k < most; k++)
        {
            if (!Best(l, SquareKind.Table, p => Aslant(ToTheFeet(l, p), 90f), p => Mathf.Abs((p - by).magnitude - 3f), out var on)) return;
            Put(l, SquareKind.Table, on);
        }
    }

    static void SeatsByTheStones(SquareLaid l, int most)
    {
        int before = l.Count(SquareKind.WallBench);
        foreach (var (stone, round) in l.site.stones)
            for (int ring = 0; ring < 3; ring++) RoundIt(l, stone, round + 1.6f + 0.8f * ring, before + most);
    }

    static void RoundIt(SquareLaid l, Vector2 at, float off, int until)
    {
        var size = SquareSizes.Of(SquareKind.WallBench);
        for (int k = 0; k < 24 && l.Count(SquareKind.WallBench) < until; k++)
        {
            var way = Aslant(l.site.uphill, k * 15f);
            var on = new SquareOblong(at + way * off, -way, size.x, size.y);
            if (l.things.Exists(t => t.kind == SquareKind.WallBench && (t.on.mid - on.mid).magnitude < 3.2f) || !Fits(l, SquareKind.WallBench, on)) continue;
            Put(l, SquareKind.WallBench, on, Backrest);
        }
    }

    static void SeatsBefore(SquareLaid l, int most)
    {
        var size = SquareSizes.Of(SquareKind.WallBench);
        var water = l.things.Find(t => t.kind == SquareKind.Fountain);
        var seen = new List<(Vector2 at, float off)>();
        if (water.kind != null) seen.Add((water.on.mid, water.on.deep * 0.5f + 1.9f));
        foreach (var (stone, round) in l.site.stones) seen.Add((stone, round + 2.3f));
        int put = 0;
        foreach (var (at, off) in seen)
            for (int k = 0; k < 24 && put < most; k++)
            {
                var way = Aslant(l.site.uphill, k * 15f);
                var on = new SquareOblong(at + way * (off + 0.8f * (k % 2)), -way, size.x, size.y);
                if (l.things.Exists(t => t.kind == SquareKind.WallBench && (t.on.mid - on.mid).magnitude < 3.2f) || !Fits(l, SquareKind.WallBench, on)) continue;
                Put(l, SquareKind.WallBench, on, Backrest);
                put++;
            }
    }

    static void ByTheMouths(SquareLaid l)
    {
        bool notices = false, trough = false;
        foreach (var m in l.site.mouths)
        {
            var side = new Vector2(m.inward.y, -m.inward.x);
            foreach (float hand in new[] { 1f, -1f })
            {
                bool Try(string kind, float in_, float out_, Vector2 facing, string word = null)
                {
                    var size = SquareSizes.Of(kind);
                    for (float past = 0f; past < 3f; past += 0.5f)
                    {
                        var on = new SquareOblong(m.at + m.inward * (in_ + past) + side * (hand * (m.half + out_ + past * 0.6f)), facing, size.x, size.y);
                        if (!Fits(l, kind, on)) continue;
                        Put(l, kind, on, word);
                        return true;
                    }
                    return false;
                }
                if (m.great && hand > 0f) Try(SquareKind.Lamp, 1.2f, 0.7f, -side);
                else if (m.great && !notices) notices = Try(SquareKind.Notices, 2f, 1f, side);
                else if (!trough && l.site.use != SquareUse.Quiet && l.site.use != SquareUse.Forecourt) trough = Try(SquareKind.Trough, 2.2f, 1.8f, side * -hand);
            }
        }
    }

    static void AlongTheEdge(SquareLaid l)
    {
        var size = SquareSizes.Of(SquareKind.WallBench);
        int most = Mathf.Clamp(Mathf.RoundToInt(l.site.radius * 0.45f), 3, 12), put = 0;
        foreach (var t in l.things.ToArray())
        {
            if (put >= most || t.kind != SquareKind.Row || t.seed % 3 != 0) continue;
            if (t.word == null)
            {
                var under = new SquareOblong(t.on.At(0f, 1f) + t.on.front * (size.y * 0.5f + UnderTheSill), t.on.front, size.x, size.y);
                if (l.Still(under.mid) < Body || l.things.Exists(o => o.kind != SquareKind.Row && o.on.Meets(under, 0.3f))) continue;
                Put(l, SquareKind.WallBench, under);
                put++;
                continue;
            }
            var on = new SquareOblong(t.on.At(t.seed % 2 == 0 ? 0.5f : -0.5f, 1f) - t.on.front * BetweenThePosts, t.on.front, size.x, size.y);
            if (l.Still(on.mid) < Body) continue;
            Put(l, SquareKind.WallBench, on);
            put++;
        }
        for (int k = 0; k < 72 && put < most; k++)
        {
            float a = Mathf.PI * (0.5f + (k % 2 == 0 ? k / 2 : -(k + 1) / 2) / 36f);
            var way = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
            if (l.things.Exists(t => t.kind == SquareKind.WallBench && (t.on.mid - l.site.at - way * l.site.radius).magnitude < SeatsApart)) continue;
            for (float r = l.site.radius - size.y * 0.5f - 0.15f; r > l.site.radius * 0.35f; r -= 0.4f)
            {
                var on = new SquareOblong(l.site.at + way * r, -way, size.x, size.y);
                if (!Backed(l, on) || !Fits(l, SquareKind.WallBench, on, true)) continue;
                Put(l, SquareKind.WallBench, on);
                put++;
                var tree = SquareSizes.Of(SquareKind.Tree);
                foreach (float hand in new[] { 1f, -1f })
                {
                    var shade = new SquareOblong(l.site.at + way * (r - 0.5f) + on.Side * (hand * (size.x * 0.5f + tree.x * 0.5f + 0.55f)), -way, tree.x, tree.y);
                    if (!Fits(l, SquareKind.Tree, shade)) continue;
                    Put(l, SquareKind.Tree, shade);
                    break;
                }
                break;
            }
        }
    }

    static bool Backed(SquareLaid l, in SquareOblong on)
    {
        var behind = on.At(0f, -1f) - on.front * 0.7f;
        if ((behind - l.site.at).magnitude > l.site.radius) return true;
        foreach (var t in l.things)
            if ((t.kind == SquareKind.Row && t.word != null || t.kind == SquareKind.Tree || t.kind == SquareKind.WallFountain || t.kind == SquareKind.GardenWall) && t.on.Off(behind) < 0.4f) return true;
        foreach (var o in l.site.stands)
            if (o.Off(behind) < 0.4f) return true;
        return false;
    }

    static void Trees(SquareLaid l, int most)
    {
        for (int k = 0; k < most; k++)
        {
            bool ring = Best(l, SquareKind.TreeBench, _ => l.site.uphill, p => Shade(l, p), out var on);
            if (ring) Put(l, SquareKind.TreeBench, on);
            else if (Best(l, SquareKind.Tree, _ => l.site.uphill, p => Shade(l, p), out on)) Put(l, SquareKind.Tree, on);
        }
    }

    static float Shade(SquareLaid l, Vector2 p)
    {
        float s = Mathf.Abs(OffMiddle(l, p) - 0.7f) * 6f;
        foreach (var t in l.things)
            if (t.kind == SquareKind.TreeBench || t.kind == SquareKind.Tree) s += Mathf.Max(0f, l.site.radius * 0.8f - (t.on.mid - p).magnitude);
        return s;
    }

    static float Clearance(SquareLaid l, Vector2 p)
    {
        float best = 99f;
        foreach (var t in l.things) best = Mathf.Min(best, t.on.Off(p));
        return best;
    }
}
