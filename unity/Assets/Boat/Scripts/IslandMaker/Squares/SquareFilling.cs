using System;
using System.Collections.Generic;
using UnityEngine;

// What a square is filled with past its market (#1790, SquareLaying): a small square's water, kiosks and few stalls by its use, shade, what stands by a way in, and the seats along its edge with a wall or a tree behind them.
public static partial class SquareLaying
{
    static void Small(SquareLaid l)
    {
        var site = l.site;
        bool small = site.radius < SmallTo;
        if (!small && site.use == SquareUse.Crossing) Water(l, SquareKind.Fountain);
        if (l.Count(SquareKind.Fountain) == 0) Water(l, SquareKind.WallFountain);
        if (site.use == SquareUse.Crossing || site.use == SquareUse.Quay || site.use == SquareUse.Gate)
        {
            int first = Array.IndexOf(KioskTrades, site.trade), many = site.radius >= 14f ? 3 : small ? 1 : 2;
            for (int k = 0; k < many; k++) Kiosk(l, KioskTrades[(Mathf.Max(0, first) + k) % KioskTrades.Length]);
        }
        Trees(l, small ? 1 : site.use == SquareUse.Quiet || site.use == SquareUse.Forecourt ? 3 : 1);
        if (site.use == SquareUse.Quiet || site.use == SquareUse.Quay) Few(l, small ? 1 : 2);
    }

    static void Few(SquareLaid l, int stalls)
    {
        for (int k = 0; k < stalls; k++)
        {
            var other = l.things.Find(t => t.kind == SquareKind.ClothStall);
            bool alone = other.kind == null;
            if (!Best(l, SquareKind.ClothStall, p => ToTheFeet(l, p), p => Mathf.Abs(OffMiddle(l, p) - 0.55f) * 8f + (alone ? 0f : Mathf.Abs((other.on.mid - p).magnitude - StallEvery) * 2f), out var on)) return;
            Put(l, SquareKind.ClothStall, on, l.site.trade ?? Trades[l.site.seed % Trades.Length], k == 1);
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
        int most = Mathf.Clamp(Mathf.RoundToInt(l.site.radius * 0.3f), 2, 8), put = 0;
        foreach (var t in l.things.ToArray())
        {
            if (put >= most || t.kind != SquareKind.Row || t.word == null || t.seed % 3 != 0) continue;
            var on = new SquareOblong(t.on.At(t.seed % 2 == 0 ? 0.5f : -0.5f, 1f) - t.on.front * BetweenThePosts, t.on.front, size.x, size.y);
            if (l.Still(on.mid) < Body) continue;
            Put(l, SquareKind.WallBench, on);
            put++;
        }
        float last = -99f;
        for (int k = 0; k < 72 && put < most; k++)
        {
            float a = k * Mathf.PI / 36f;
            if ((a - last) * l.site.radius < SeatsApart) continue;
            var way = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
            for (float r = l.site.radius - size.y * 0.5f - 0.15f; r > l.site.radius * 0.35f; r -= 0.4f)
            {
                var on = new SquareOblong(l.site.at + way * r, -way, size.x, size.y);
                if (!Backed(l, on) || !Fits(l, SquareKind.WallBench, on, true)) continue;
                Put(l, SquareKind.WallBench, on);
                last = a;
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
            if ((t.kind == SquareKind.Row && t.word != null || t.kind == SquareKind.Tree || t.kind == SquareKind.WallFountain) && t.on.Off(behind) < 0.4f) return true;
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
