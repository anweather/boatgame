using System.Collections.Generic;
using UnityEngine;

// The terraces of a fresh city (#1792), part of step 5: streets drawn along the hill where people are to live, one over the other, as far apart as the slope lets a row of houses each side stand (34 m), or a row of shallower ones (30 m), and none where it is too steep. On level ground they run with the nearest main way instead. A line ends where it comes near another, on wet ground, at a court or at its district's edge.
public static class FreshTerraces
{
    public const float Step = 3f, LevelUnder = 0.05f, SeedEvery = 6f, Filled = 0.7f, DenseFront = 7f, LooseFront = 10f, StoreyUp = 1f, OffItsStorey = 0.7f, Steers = 0.25f, RowsOfATown = 0.6f, RowOffATree = 2f;

    public static bool Lives(string kind) => kind is Districts.Core or Districts.Upper or Districts.Later or Districts.Poor or Districts.Works or Districts.MarketPlace or Districts.Quay or Districts.Great;

    static float Apart(Levelled l, Vector2 p) => l.read.smooth.Uphill(p, 8f).magnitude is var slope && slope < l.Recipe.terraces.twoUnder ? l.Recipe.terraces.twoRows : Levelled.Dense(l.main.districts.At(p)) ? l.Recipe.terraces.coreRow : l.Recipe.terraces.oneRow;

    public static List<FreshWay> Traced(Levelled l)
    {
        if (DikeGrid.Of(l.Recipe)) return DikeGrid.Rows(l);
        if (l.main.districts.whale != null) return RibRows.Rows(l);
        if (StemRows.Of(l)) return StemRows.Rows(l);
        if (l.main.districts.body is { } body) return body.Rows(l);
        var d = l.main.districts;
        List<FreshWay> found = new(), worth = new();
        var seeds = new List<(float order, Vector2 at)>();
        for (float y = -l.Reach + 40f; y < l.Reach - 40f; y += SeedEvery)
            for (float x = -l.Reach + 40f; x < l.Reach - 40f; x += SeedEvery)
            {
                var p = l.before.from + new Vector2(l.Reach + x, l.Reach + y);
                if (May(l, p) && !Stairways.Meets(l, p)) seeds.Add((d.fromMarket[p] + d.fromQuay[p] * 0.3f - (l.Recipe.terraces.climbs > 0f && d.SeenByShips(p) ? l.before[p] * l.Recipe.terraces.climbs : 0f), p));
            }
        seeds.Sort((a, b) => a.order != b.order ? a.order.CompareTo(b.order) : a.at.x != b.at.x ? a.at.x.CompareTo(b.at.x) : a.at.y.CompareTo(b.at.y));
        var room = new Dictionary<string, float>();
        foreach (var (_, at) in seeds)
        {
            string of = Shared(d.At(at).kind);
            room.TryGetValue(of, out float held);
            if (held >= l.Recipe.HomesIn(of) * (l.Inland ? RowsOfATown : 1f)) continue;
            float near = Off(l, found, at), apart = Apart(l, at);
            if (Storeyed(l) ? near < apart * l.Recipe.terraces.joins || Mathf.Abs(l.before[at] - StoreyBy(l, at)) > OffItsStorey : near < apart * 0.97f || near > apart * 1.35f) continue;
            var line = Drawn(l, found, at);
            if (Length(line) < l.Recipe.terraces.least) continue;
            var row = Way(l, line, found.Count);
            found.Add(row);
            l.Graded(row, l.TerraceGrade);
            if (!l.WorthLevelling(row, out float share)) continue;
            worth.Add(row);
            room[of] = held + row.Length * (l.Recipe.ground.rows == RowsOn.Uphill ? 1f : 2f) * share * Filled / (of == Districts.Core ? DenseFront : LooseFront);
        }
        return worth;
    }

    public static string Shared(string kind) => kind is Districts.MarketPlace or Districts.Quay or Districts.Great ? Districts.Core : kind;

    static FreshWay Way(Levelled l, List<Vector2> line, int k)
    {
        var w = new FreshWay { name = l.Recipe.RowName(k, l.Recipe.terraces.word), why = l.Recipe.terraces.why, rank = RoadRank.Minor, half = l.Recipe.streets.rowHalf, terrace = true };
        foreach (var p in FreshLines.Even(FreshLines.Eased(line, 3), MainWays.Every)) w.line.Add(new Vector3(p.x, l.before[p], p.y));
        return w;
    }

    static float Length(List<Vector2> line)
    {
        float sum = 0f;
        for (int k = 1; k < line.Count; k++) sum += (line[k] - line[k - 1]).magnitude;
        return sum;
    }

    static bool May(Levelled l, Vector2 p)
    {
        var kind = l.main.districts.At(p)?.kind;
        return kind != null && Lives(kind) && !l.read.living.Kept(p) && l.before[p] >= l.Recipe.houses.above && !(l.Recipe.great.alone && kind == Districts.Great) && (l.read.Dry(p) || kind == Districts.Quay && l.before[p] > 0.7f) && l.read.toStream[p] > 9f && l.read.smooth.Uphill(p, 8f).magnitude < (Levelled.Dense(l.main.districts.At(p)) ? l.Recipe.terraces.coreSteepest : l.Recipe.terraces.steepest) && l.CourtAt(p, 5f) == null && !l.read.living.OnRoots(p, RowOffATree) && !l.BeforeTheShips(p) && !l.ByTheHall(p, 7f);
    }

    static float Off(Levelled l, List<FreshWay> found, Vector2 p)
    {
        float best = float.MaxValue;
        foreach (var w in l.ways)
            if (!w.stair) best = Mathf.Min(best, w.Nearest(p, out _));
        foreach (var w in found) best = Mathf.Min(best, w.Nearest(p, out _));
        foreach (var c in l.courts) best = Mathf.Min(best, c.Off(p) + 8f);
        return best;
    }

    static bool Storeyed(Levelled l) => l.Recipe.terraces.storey > 0f;

    static float StoreyBy(Levelled l, Vector2 p) => l.Recipe.houses.above + Mathf.Max(0, Mathf.RoundToInt((l.before[p] - l.Recipe.houses.above) / l.Recipe.terraces.storey)) * l.Recipe.terraces.storey + StoreyUp;

    static Vector2 KeptLevel(Levelled l, Vector2 p, Vector2 way, float at)
    {
        var up = l.read.smooth.Uphill(p, 8f);
        return (way + up.normalized * Mathf.Clamp((at - l.before[p]) / Mathf.Max(1f, up.magnitude) * Steers, -0.6f, 0.6f)).normalized;
    }

    static Vector2 Along(Levelled l, Vector2 p, Vector2 before)
    {
        bool boards = l.Recipe.ground.by == LevelledBy.Boards;
        var up = boards ? l.read.alongWater.Uphill(p, 8f) * LevelUnder : l.read.smooth.Uphill(p, 8f);
        float steep = Mathf.Clamp01((up.magnitude - LevelUnder * 0.4f) / LevelUnder);
        var level = up.sqrMagnitude > 1e-8f ? new Vector2(up.y, -up.x).normalized : Vector2.right;
        FreshWay by = null;
        float near = float.MaxValue;
        int at = 1;
        foreach (var w in l.ways)
            if (w.Nearest(p, out _, out int k, out _) is var o && o < near) (near, by, at) = (o, w, k);
        var with = by == null ? level : (by.Flat(at) - by.Flat(at - 1)).normalized;
        if (before.sqrMagnitude > 0f)
        {
            if (Vector2.Dot(level, before) < 0f) level = -level;
            if (Vector2.Dot(with, before) < 0f) with = -with;
        }
        else if (Vector2.Dot(with, level) < 0f) with = -with;
        var way = Vector2.Lerp(with, level, steep);
        if (before.sqrMagnitude > 0f) way = Vector2.Lerp(before, way, 0.45f);
        return way.sqrMagnitude > 1e-8f ? way.normalized : level;
    }

    static List<Vector2> Drawn(Levelled l, List<FreshWay> found, Vector2 at)
    {
        var line = new List<Vector2> { at };
        foreach (int hand in new[] { 1, -1 })
        {
            var p = at;
            var way = Along(l, at, Vector2.zero) * hand;
            float storey = Storeyed(l) ? StoreyBy(l, at) : 0f;
            for (float gone = 0f; gone < l.Recipe.terraces.longest * 0.5f; gone += Step)
            {
                var next = p + (Storeyed(l) ? KeptLevel(l, p, way, storey) : way) * Step;
                float near = Off(l, found, next);
                if (!May(l, next) || Stairways.Meets(l, next)) break;
                if (near < Apart(l, next) * l.Recipe.terraces.joins) break;
                if (line.Count > 12 && (hand == 1 ? line.GetRange(0, line.Count - 10) : line.GetRange(10, line.Count - 10)).Exists(q => (q - next).magnitude < l.Recipe.terraces.oneRow * 0.7f)) break;
                p = next;
                if (hand == 1) line.Add(p);
                else line.Insert(0, p);
                way = Along(l, p, way);
            }
        }
        return line;
    }
}
