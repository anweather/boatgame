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

public static partial class SquareLaying
{
    public const float GreatHalf = 1.5f, LesserHalf = 0.9f, DoorHalf = 0.7f, DoorOut = 2.2f, RoundStone = 1.4f, Body = 0.45f, Rim = 0.5f, FromTheRow = 2.4f;
    public const float LargeFrom = 25f, SmallTo = 9f, StallEvery = 3.3f, BetweenThePosts = 0.3f, SeatsApart = 7f, StallLane = 3.4f, BackToBack = 0.32f, RoundLarge = 1.12f, RoundSmall = 1.46f, NarrowerWhenSmall = 0.72f, MiddleFree = 0.16f, StepOfSearch = 0.75f;
    public const int MostStalls = 16, MostGoods = 5;

    public static readonly string[] Trades = { "fish", "bread", "wool", "crocks", "apples", "cheese", "cloth", "herbs" };
    public static readonly string[] KioskTrades = { "bread", "fish", "rope" };

    public static SquareLaid Lay(SquareSite site)
    {
        var l = new SquareLaid(site);
        Streams(l);
        SquareRows.Lay(l);
        SquareGrounds.Lay(l);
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
        bool large = site.radius >= LargeFrom;
        float round = large ? RoundLarge : RoundSmall, great = large ? GreatHalf : GreatHalf * NarrowerWhenSmall;
        foreach (var (far, i, j) in pairs)
        {
            if (walked[i, j] <= far * round) continue;
            Path(l, mouths[i].at, mouths[j].at, mouths[i].great && mouths[j].great ? great : LesserHalf);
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
        if (Array.IndexOf(site.without, kind) >= 0) return false;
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

    public static void Put(SquareLaid l, string kind, SquareOblong on, string word = null, bool shut = false, bool late = false)
    {
        l.things.Add(new SquareThing(kind, on, l.site.seed * 97 + l.things.Count * 13 + 5, word, shut, late));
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
        if ((end - on.mid).magnitude < on.deep || Array.IndexOf(l.site.without, SquareKind.Pipe) >= 0) return;
        l.pipe = (on.mid, end);
        l.room.Add(new SquareOblong((on.mid + end) * 0.5f, end - on.mid, 0.5f, (end - on.mid).magnitude - on.deep));
    }

    static void Market(SquareLaid l)
    {
        Water(l, SquareKind.Fountain);
        if (l.site.radius >= LargeFrom) Hall(l, Along(l));
        ByTheWater(l, 3);
        Stalls(l);
        for (int k = 0; k < 3; k++) Kiosk(l, KioskTrades[k], k == 0);
        Tables(l, 2);
        Carts(l, 2);
        if (Best(l, SquareKind.Pen, p => ToTheFeet(l, p), p => Mathf.Abs(OffMiddle(l, p) - 0.8f) * 10f - Mathf.Min(6f, Clearance(l, p)), out var pen)) Put(l, SquareKind.Pen, pen);
        Trees(l, l.site.radius >= LargeFrom ? 4 : 2);
    }

    static Vector2 Along(SquareLaid l)
    {
        var best = Vector2.up;
        float most = -1f;
        foreach (var s in l.streams)
            if (s.half > LesserHalf && (s.to - s.from).magnitude > most)
            {
                most = (s.to - s.from).magnitude;
                best = (s.to - s.from).normalized;
            }
        return best;
    }

    static void Hall(SquareLaid l, Vector2 along)
    {
        var size = SquareSizes.Of(SquareKind.Hall);
        int reach = Mathf.FloorToInt(Room(l)), wide = reach * 2 + 1;
        float least = float.MaxValue;
        SquareOblong best = default;
        for (int k = 0; k < 12 * wide * wide; k++)
        {
            var front = Quaternion.Euler(0f, 0f, k / (wide * wide) * 15f) * new Vector3(along.x, along.y, 0f);
            var on = new SquareOblong(l.site.at + new Vector2(k / wide % wide - reach, k % wide - reach), new Vector2(front.x, front.y), size.x, size.y);
            float s = OffMiddle(l, on.mid);
            if (s >= least || !Fits(l, SquareKind.Hall, on)) continue;
            least = s;
            best = on;
        }
        if (least < float.MaxValue) Put(l, SquareKind.Hall, best);
    }

    static void Stalls(SquareLaid l)
    {
        var best = new List<SquareOblong>();
        for (int k = 0; k < 48; k++)
        {
            var row = StallRows(l, k / 4 * Mathf.PI / 12f, k % 4 * 0.25f);
            if (row.Count > best.Count) best = row;
        }
        best.Sort((p, q) => (p.mid - l.site.at).sqrMagnitude.CompareTo((q.mid - l.site.at).sqrMagnitude));
        for (int k = 0; k < best.Count && k < MostStalls; k++) Put(l, SquareKind.ClothStall, Leaned(l, best[k], k), Trades[k % Trades.Length], k % 5 == 3);
        int left = 0;
        foreach (var t in l.things.ToArray())
            if (t.kind == SquareKind.ClothStall && !t.shut && left < MostGoods && Seeded.Unit(t.seed, 43) <= 0.55f && Beside(l, t)) left++;
    }

    static List<SquareOblong> StallRows(SquareLaid l, float a, float shift)
    {
        var size = SquareSizes.Of(SquareKind.ClothStall);
        float r = Room(l), deep = size.y * 2f + StallLane + 0.5f;
        Vector2 way = new(Mathf.Cos(a), Mathf.Sin(a)), up = new(-way.y, way.x);
        var row = new List<SquareOblong>();
        for (float v = -r + deep * shift; v <= r; v += deep)
            foreach (int hand in new[] { -1, 1 })
                for (float u = -r; u <= r; u += StallEvery) Try(l, row, new SquareOblong(l.site.at + way * u + up * (v + hand * (size.y * 0.5f + BackToBack)), up * hand, size.x, size.y));
        row.RemoveAll(o => row.FindAll(q => (q.mid - o.mid).magnitude < StallEvery * 1.6f).Count < 2);
        return row;
    }

    static void Try(SquareLaid l, List<SquareOblong> row, SquareOblong on)
    {
        if (OffMiddle(l, on.mid) < MiddleFree || !Fits(l, SquareKind.ClothStall, on)) return;
        if (row.TrueForAll(o => !o.Meets(on, 0.15f) && !Standing(o, 1.3f).Meets(on, 0f) && !Standing(on, 1.3f).Meets(o, 0f))) row.Add(on);
    }

    static SquareOblong Leaned(SquareLaid l, in SquareOblong on, int k)
    {
        float lean = (Seeded.Unit(l.site.seed, k, 41) - 0.5f) * 10f, along = (Seeded.Unit(l.site.seed, k, 42) - 0.5f) * 0.3f;
        var turned = Quaternion.Euler(0f, 0f, lean) * new Vector3(on.front.x, on.front.y, 0f);
        var used = new SquareOblong(on.mid + on.Side * along, new Vector2(turned.x, turned.y), on.wide, on.deep);
        return Fits(l, SquareKind.ClothStall, used) ? used : on;
    }

    static bool Beside(SquareLaid l, in SquareThing t)
    {
        var goods = SquareSizes.Of(SquareKind.GoodsBeside);
        foreach (float hand in new[] { 1f, -1f })
        {
            var by = new SquareOblong(t.on.mid + t.on.Side * (hand * ((t.on.wide + goods.x) * 0.5f + 0.2f)) - t.on.front * 0.3f, t.on.front, goods.x, goods.y);
            if (!Fits(l, SquareKind.GoodsBeside, by)) continue;
            Put(l, SquareKind.GoodsBeside, by, t.word);
            return true;
        }
        return false;
    }

    static bool Kiosk(SquareLaid l, string trade, bool late)
    {
        float r = Room(l);
        bool found = Best(l, SquareKind.Kiosk, p => ToTheFeet(l, p), p =>
        {
            float others = 0f;
            foreach (var t in l.things)
                if (t.kind == SquareKind.Kiosk) others += Mathf.Max(0f, r * 0.9f - (t.on.mid - p).magnitude) * 1.5f;
            return Mathf.Abs(l.Still(p) - 2f) * 1.5f + Mathf.Abs(OffMiddle(l, p) - (l.site.use == SquareUse.Market ? 0.6f : 0.48f)) * 8f + others;
        }, out var on);
        if (found) Put(l, SquareKind.Kiosk, on, trade, false, late);
        return found;
    }
}
