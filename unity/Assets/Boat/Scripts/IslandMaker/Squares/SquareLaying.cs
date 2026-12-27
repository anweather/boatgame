using System;
using System.Collections.Generic;
using UnityEngine;

// How a square is laid out, one owner for every place (#1790), after old Madrid's: the paths feet take between its ways in are found first and kept free (Streams), a door's way to them too; then its houses close the room where the ground beside it is level (SquareRows); then each thing takes a still place, one off every path, by what the square is used for: the fountain off the middle by the way most people come, the market's stalls in rows with lanes between, kiosks by a stream of feet with their counters to it, seats with a wall or a tree behind them. No chance: the same square is laid the same.
public sealed class SquareLaid
{
    public readonly SquareSite site;
    public readonly List<SquareStream> streams = new();
    public readonly List<SquareThing> things = new();
    public readonly List<SquareOblong> room = new();
    public (Vector2 from, Vector2 to)? pipe;

    public SquareLaid(SquareSite site) => this.site = site;

    public float Still(Vector2 p)
    {
        float best = float.MaxValue;
        foreach (var s in streams) best = Mathf.Min(best, s.Off(p));
        return best;
    }

    public int Count(string kind) => things.FindAll(t => t.kind == kind).Count;
}

public static class SquareLaying
{
    public const float GreatHalf = 1.5f, LesserHalf = 0.9f, DoorHalf = 0.7f, DoorOut = 2.2f, RoundStone = 1.4f, Body = 0.45f, Rim = 0.5f, FromTheRow = 2.4f;
    public const float LargeFrom = 25f, SmallTo = 9f, StallEvery = 3.3f, BetweenThePosts = 0.3f, SeatsApart = 7f, StallLane = 3.4f, BackToBack = 0.32f, RoundLarge = 1.12f, RoundSmall = 1.32f, MiddleFree = 0.16f, StepOfSearch = 0.75f;
    public const int MostStalls = 16;

    public static readonly string[] Trades = { "fish", "bread", "wool", "crocks", "apples", "cheese", "cloth", "herbs" };
    public static readonly string[] KioskTrades = { "bread", "fish", "rope" };

    public static SquareLaid Lay(SquareSite site)
    {
        var l = new SquareLaid(site);
        Streams(l);
        SquareRows.Lay(l);
        if (site.use == SquareUse.Market) Market(l);
        else Small(l);
        ByTheMouths(l);
        AlongTheEdge(l);
        return l;
    }

    static void Streams(SquareLaid l)
    {
        var site = l.site;
        var mouths = site.mouths;
        var pairs = new List<(float far, int i, int j)>();
        for (int i = 0; i < mouths.Count; i++)
            for (int j = i + 1; j < mouths.Count; j++)
                if (mouths[i].great || mouths[j].great) pairs.Add(((mouths[i].at - mouths[j].at).magnitude, i, j));
        pairs.Sort((p, q) => p.far != q.far ? p.far.CompareTo(q.far) : (p.i * 99 + p.j).CompareTo(q.i * 99 + q.j));
        var walked = new float[mouths.Count, mouths.Count];
        for (int i = 0; i < mouths.Count; i++)
            for (int j = 0; j < mouths.Count; j++) walked[i, j] = i == j ? 0f : float.PositiveInfinity;
        float round = site.radius >= LargeFrom ? RoundLarge : RoundSmall;
        foreach (var (far, i, j) in pairs)
        {
            if (walked[i, j] <= far * round) continue;
            Path(l, mouths[i].at, mouths[j].at, mouths[i].great && mouths[j].great ? GreatHalf : LesserHalf);
            for (int a = 0; a < mouths.Count; a++)
                for (int b = 0; b < mouths.Count; b++) walked[a, b] = Mathf.Min(walked[a, b], Mathf.Min(walked[a, i] + far + walked[j, b], walked[a, j] + far + walked[i, b]));
        }
        if (l.streams.Count == 0)
            for (int i = 1; i < mouths.Count; i++) Path(l, mouths[0].at, mouths[i].at, LesserHalf);
        if (l.streams.Count == 0 && mouths.Count == 1) Path(l, mouths[0].at, Vector2.Lerp(mouths[0].at, site.at, 0.6f), LesserHalf);
        foreach (var (door, front) in site.doors)
        {
            var step = door + front * DoorOut;
            l.streams.Add(new SquareStream(door, step, DoorHalf));
            if (l.streams.Count > 1) l.streams.Add(new SquareStream(step, NearestOnStreams(l, step), DoorHalf));
        }
    }

    static void Path(SquareLaid l, Vector2 from, Vector2 to, float half)
    {
        foreach (var (stone, round) in l.site.stones)
        {
            var straight = new SquareStream(from, to, half);
            float need = round + RoundStone * 0.4f, off = straight.Off(stone);
            if (off >= need) continue;
            var way = (to - from).normalized;
            var side = new Vector2(way.y, -way.x);
            float hand = Vector2.Dot(stone - from, side) > 0f ? -1f : 1f;
            var by = stone + side * (hand * (round + RoundStone * 0.4f + half));
            l.streams.Add(new SquareStream(from, by, half));
            l.streams.Add(new SquareStream(by, to, half));
            return;
        }
        l.streams.Add(new SquareStream(from, to, half));
    }

    static Vector2 NearestOnStreams(SquareLaid l, Vector2 p)
    {
        var best = l.site.at;
        float least = float.MaxValue;
        foreach (var s in l.streams)
        {
            if (s.half <= DoorHalf) continue;
            var way = s.to - s.from;
            var on = s.from + way * (way.sqrMagnitude > 1e-6f ? Mathf.Clamp01(Vector2.Dot(p - s.from, way) / way.sqrMagnitude) : 0f);
            if ((on - p).magnitude >= least) continue;
            least = (on - p).magnitude;
            best = on;
        }
        return best;
    }

    public static bool Fits(SquareLaid l, string kind, SquareOblong on, bool edge = false)
    {
        var site = l.site;
        float round = SquareSizes.Round(kind);
        for (float a = -1f; a <= 1f; a += 0.5f)
            for (float f = -1f; f <= 1f; f += 0.5f)
            {
                var p = on.At(a, f);
                if (!site.level(p) || (p - site.at).magnitude > site.radius - (edge ? 0.1f : Rim)) return false;
                if (l.Still(p) < Body * 0.5f) return false;
            }
        foreach (var (stone, r) in site.stones)
            if (on.Off(stone) < r + 0.6f) return false;
        foreach (var o in site.stands)
            if (on.Meets(o, 0.6f)) return false;
        foreach (var t in l.things)
            if (on.Meets(t.on, t.kind == SquareKind.Row && !edge ? FromTheRow : Mathf.Max(round, SquareSizes.Round(t.kind)))) return false;
        foreach (var kept in l.room)
            if (on.Meets(kept, 0.05f)) return false;
        float before = SquareSizes.Before(kind);
        if (before <= 0f) return true;
        var stands = Standing(on, before);
        foreach (var t in l.things)
            if (stands.Meets(t.on, 0.05f)) return false;
        foreach (var o in site.stands)
            if (stands.Meets(o, 0.05f)) return false;
        return true;
    }

    static SquareOblong Standing(in SquareOblong on, float before) => new(on.mid + on.front * (on.deep * 0.5f + before * 0.5f), on.front, on.wide * 0.8f, before);

    public static void Put(SquareLaid l, string kind, SquareOblong on, string word = null, bool shut = false)
    {
        l.things.Add(new SquareThing(kind, on, l.site.seed * 97 + l.things.Count * 13 + 5, word, shut));
        float before = SquareSizes.Before(kind);
        if (before > 0f) l.room.Add(Standing(on, before));
    }

    static bool Best(SquareLaid l, string kind, Func<Vector2, Vector2> facing, Func<Vector2, float> score, out SquareOblong best)
    {
        best = default;
        var size = SquareSizes.Of(kind);
        float least = float.MaxValue, r = l.site.radius;
        for (float x = -r; x <= r; x += StepOfSearch)
            for (float z = -r; z <= r; z += StepOfSearch)
            {
                var p = l.site.at + new Vector2(x, z);
                if (x * x + z * z > r * r || l.Still(p) < 0.3f) continue;
                float s = score(p);
                if (s >= least) continue;
                var on = new SquareOblong(p, facing(p), size.x, size.y);
                if (!Fits(l, kind, on)) continue;
                least = s;
                best = on;
            }
        return least < float.MaxValue;
    }

    static Vector2 Busiest(SquareLaid l)
    {
        var sum = Vector2.zero;
        foreach (var m in l.site.mouths)
            if (m.great) sum += (m.at - l.site.at).normalized;
        return sum.sqrMagnitude > 0.05f ? sum.normalized : l.site.uphill;
    }

    static float Room(SquareLaid l) => l.site.radius - (l.Count(SquareKind.Row) > 0 ? SquareRows.Inside : 0f);

    static float OffMiddle(SquareLaid l, Vector2 p) => (p - l.site.at).magnitude / Mathf.Max(1f, Room(l));

    static Vector2 ToTheFeet(SquareLaid l, Vector2 p)
    {
        var d = NearestOnStreams(l, p) - p;
        return d.sqrMagnitude > 1e-4f ? d.normalized : Vector2.up;
    }

    static void Water(SquareLaid l, string kind)
    {
        bool wall = kind == SquareKind.WallFountain;
        var busy = l.site.at + (wall ? l.site.uphill * l.site.radius * 0.85f : Busiest(l) * Room(l) * 0.35f);
        if (!Best(l, kind, p => wall ? (l.site.at - p).normalized : ToTheFeet(l, p), p => (p - busy).magnitude + (OffMiddle(l, p) < 0.2f ? 20f : 0f) + (wall ? Mathf.Max(0f, 0.78f - OffMiddle(l, p)) * 60f : 0f), out var on)) return;
        Put(l, kind, on);
        var end = l.site.at + l.site.uphill * (l.site.radius - 0.4f);
        if ((end - on.mid).magnitude < on.deep) return;
        l.pipe = (on.mid, end);
        l.room.Add(new SquareOblong((on.mid + end) * 0.5f, end - on.mid, 0.5f, (end - on.mid).magnitude - on.deep));
    }

    static void Market(SquareLaid l)
    {
        Water(l, SquareKind.Fountain);
        if (l.site.radius >= LargeFrom)
        {
            var along = Along(l);
            Hall(l, along);
        }
        Stalls(l);
        for (int k = 0; k < 3; k++) Kiosk(l, KioskTrades[k]);
        if (Best(l, SquareKind.Pen, p => ToTheFeet(l, p), p => Mathf.Abs(OffMiddle(l, p) - 0.8f) * 10f - Mathf.Min(6f, Clearance(l, p)), out var pen)) Put(l, SquareKind.Pen, pen);
        Trees(l, l.site.radius >= LargeFrom ? 4 : 2);
    }

    static Vector2 Along(SquareLaid l)
    {
        var best = Vector2.up;
        float most = -1f;
        foreach (var s in l.streams)
            if (s.half >= GreatHalf && (s.to - s.from).magnitude > most)
            {
                most = (s.to - s.from).magnitude;
                best = (s.to - s.from).normalized;
            }
        return best;
    }

    static void Hall(SquareLaid l, Vector2 along)
    {
        var size = SquareSizes.Of(SquareKind.Hall);
        float r = Room(l), least = float.MaxValue;
        SquareOblong best = default;
        for (int turn = 0; turn < 12; turn++)
        {
            var front = Quaternion.Euler(0f, 0f, turn * 15f) * new Vector3(along.x, along.y, 0f);
            for (float x = -r; x <= r; x += 1f)
                for (float z = -r; z <= r; z += 1f)
                {
                    var on = new SquareOblong(l.site.at + new Vector2(x, z), new Vector2(front.x, front.y), size.x, size.y);
                    float s = OffMiddle(l, on.mid);
                    if (s >= least || !Fits(l, SquareKind.Hall, on)) continue;
                    least = s;
                    best = on;
                }
        }
        if (least < float.MaxValue) Put(l, SquareKind.Hall, best);
    }

    static void Stalls(SquareLaid l)
    {
        var size = SquareSizes.Of(SquareKind.Stall);
        float r = Room(l);
        List<SquareOblong> best = null;
        for (int turn = 0; turn < 12; turn++)
            for (int shift = 0; shift < 4; shift++)
            {
                float a = turn * Mathf.PI / 12f, deep = size.y * 2f + StallLane + 0.5f;
                Vector2 way = new(Mathf.Cos(a), Mathf.Sin(a)), up = new(-way.y, way.x);
                var row = new List<SquareOblong>();
                for (float v = -r + deep * shift * 0.25f; v <= r; v += deep)
                    foreach (int hand in new[] { -1, 1 })
                        for (float u = -r; u <= r; u += StallEvery)
                        {
                            var mid = l.site.at + way * u + up * (v + hand * (size.y * 0.5f + BackToBack));
                            var on = new SquareOblong(mid, up * hand, size.x, size.y);
                            if (OffMiddle(l, mid) < MiddleFree || !Fits(l, SquareKind.Stall, on)) continue;
                            if (row.TrueForAll(o => !o.Meets(on, 0.15f) && !Standing(o, 1.3f).Meets(on, 0f) && !Standing(on, 1.3f).Meets(o, 0f))) row.Add(on);
                        }
                row.RemoveAll(o => row.FindAll(q => (q.mid - o.mid).magnitude < StallEvery * 1.6f).Count < 2);
                if (best == null || row.Count > best.Count) best = row;
            }
        if (best == null) return;
        best.Sort((p, q) => (p.mid - l.site.at).sqrMagnitude.CompareTo((q.mid - l.site.at).sqrMagnitude));
        for (int k = 0; k < best.Count && k < MostStalls; k++)
        {
            float lean = (Seeded.Unit(l.site.seed, k, 41) - 0.5f) * 10f, along = (Seeded.Unit(l.site.seed, k, 42) - 0.5f) * 0.3f;
            var turned = Quaternion.Euler(0f, 0f, lean) * new Vector3(best[k].front.x, best[k].front.y, 0f);
            var used = new SquareOblong(best[k].mid + best[k].Side * along, new Vector2(turned.x, turned.y), size.x, size.y);
            bool leans = used.At(0f, 0f) != best[k].mid && Fits(l, SquareKind.Stall, used);
            Put(l, SquareKind.Stall, leans ? used : best[k], Trades[k % Trades.Length], k % 5 == 3);
        }
        int left = 0;
        foreach (var t in l.things.ToArray())
        {
            if (t.kind != SquareKind.Stall || t.shut || left >= 5 || Seeded.Unit(t.seed, 43) > 0.55f) continue;
            var goods = SquareSizes.Of(SquareKind.Goods);
            foreach (float hand in new[] { 1f, -1f })
            {
                var by = new SquareOblong(t.on.mid + t.on.Side * (hand * (size.x * 0.5f + goods.x * 0.5f + 0.2f)) - t.on.front * 0.3f, t.on.front, goods.x, goods.y);
                if (!Fits(l, SquareKind.Goods, by)) continue;
                Put(l, SquareKind.Goods, by, t.word);
                left++;
                break;
            }
        }
    }

    static bool Kiosk(SquareLaid l, string trade)
    {
        float r = Room(l);
        bool found = Best(l, SquareKind.Kiosk, p => ToTheFeet(l, p), p =>
        {
            float others = 0f;
            foreach (var t in l.things)
                if (t.kind == SquareKind.Kiosk) others += Mathf.Max(0f, r * 0.9f - (t.on.mid - p).magnitude) * 1.5f;
            return Mathf.Abs(l.Still(p) - 2f) * 1.5f + Mathf.Abs(OffMiddle(l, p) - 0.6f) * 8f + others;
        }, out var on);
        if (found) Put(l, SquareKind.Kiosk, on, trade);
        return found;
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

    static float Clearance(SquareLaid l, Vector2 p)
    {
        float best = 99f;
        foreach (var t in l.things) best = Mathf.Min(best, t.on.Off(p));
        return best;
    }

    static float Shade(SquareLaid l, Vector2 p)
    {
        float s = Mathf.Abs(OffMiddle(l, p) - 0.7f) * 6f;
        foreach (var t in l.things)
            if (t.kind == SquareKind.TreeBench || t.kind == SquareKind.Tree) s += Mathf.Max(0f, l.site.radius * 0.8f - (t.on.mid - p).magnitude);
        return s;
    }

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
            if (!Best(l, SquareKind.Stall, p => ToTheFeet(l, p), p =>
            {
                float beside = 0f;
                foreach (var t in l.things)
                    if (t.kind == SquareKind.Stall) beside = Mathf.Abs((t.on.mid - p).magnitude - StallEvery) * 2f;
                return Mathf.Abs(OffMiddle(l, p) - 0.55f) * 8f + beside;
            }, out var on)) return;
            Put(l, SquareKind.Stall, on, l.site.trade ?? Trades[l.site.seed % Trades.Length], k == 1);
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
}
