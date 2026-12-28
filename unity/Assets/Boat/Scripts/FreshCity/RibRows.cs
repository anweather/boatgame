using System.Collections.Generic;
using UnityEngine;

// The streets of a city that lives in a skeleton (#1794): its main street runs from the ships in at the tail and up between the ribs to the head, and the rows leave it as ribs leave a spine, a pair every other rib, bending back toward the tail the farther out they go (Bends), none by the market, which is the widest bay. Each goes on while the ground and its district let people live there.
public static class RibRows
{
    public const float Step = 3f, Bends = 260f, KeepsOff = 13f, Filled = 0.7f, HomeLong = 6.2f, PastTheCourt = 9f, HeadOff = 5f;

    public static GreatWhale Main(FreshLand land, Vector2 quay)
    {
        GreatWhale best = null;
        foreach (var w in land.whales)
            if (best == null || (w.Tail - quay).sqrMagnitude < (best.Tail - quay).sqrMagnitude) best = w;
        return best;
    }

    public static List<Vector2> Spine(Districts d)
    {
        var line = new List<Vector2>();
        var w = d.whale;
        float far = (w.Tail - d.quay).magnitude;
        for (float t = 0f; t < far; t += MainWays.Every) line.Add(Vector2.Lerp(d.quay, w.Tail, t / far));
        line.AddRange(w.spine);
        line.Add(d.great);
        return FreshLines.Even(FreshLines.Eased(line, 5), MainWays.Every);
    }

    public static List<FreshWay> Rows(Levelled l)
    {
        var d = l.main.districts;
        var whale = d.whale;
        var asked = new List<(float order, Vector2 at, Vector2 way, int hand)>();
        for (int k = 1; k + 1 < whale.ribs.Count + 6; k += 2)
        {
            float s = whale.length * GreatWhale.FirstRib + GreatWhale.RibEvery * (k - 2 + 0.5f);
            if (s < 4f || s > whale.length) continue;
            var at = whale.At(s / whale.length);
            if (l.CourtAt(at, PastTheCourt) != null) continue;
            foreach (int hand in new[] { 1, -1 }) asked.Add(((at - d.market).magnitude, at, whale.Way(s / whale.length), hand));
        }
        asked.Sort((p, q) => p.order != q.order ? p.order.CompareTo(q.order) : p.hand.CompareTo(q.hand));
        var rows = new List<FreshWay>();
        float room = 0f;
        foreach (var (_, at, way, hand) in asked)
        {
            if (room >= l.Recipe.Homes * 1.15f) break;
            var line = Drawn(l, rows, at, way, new Vector2(way.y, -way.x) * hand);
            if (line.Count * Step < l.Recipe.terraces.least) continue;
            var row = new FreshWay { name = l.Recipe.RowName(rows.Count, l.Recipe.terraces.word), why = l.Recipe.terraces.why, rank = RoadRank.Minor, half = l.Recipe.streets.rowHalf, terrace = true };
            foreach (var p in FreshLines.Even(FreshLines.Eased(line, 3), MainWays.Every)) row.line.Add(new Vector3(p.x, l.before[p], p.y));
            l.Graded(row, l.TerraceGrade);
            rows.Add(row);
            room += row.Length * 2f * Filled / HomeLong;
        }
        return rows;
    }

    static List<Vector2> Drawn(Levelled l, List<FreshWay> rows, Vector2 at, Vector2 way, Vector2 outward)
    {
        var line = new List<Vector2> { at };
        var whales = l.read.land.whales;
        for (float off = Step; off < l.Recipe.terraces.longest * 0.5f; off += Step)
        {
            var p = at + outward * off - way * (off * off / Bends);
            var kind = l.main.districts.At(p)?.kind;
            if (kind == null || !FreshTerraces.Lives(kind) || !l.read.Dry(p) || l.CourtAt(p, HeadOff) != null || l.ByTheHall(p, 4f) || l.read.toStream[p] < 7f) break;
            if (off > KeepsOff && (l.ways.Exists(w => w.Nearest(p, out _) < KeepsOff) || rows.Exists(w => w.Nearest(p, out _) < KeepsOff))) break;
            if (whales.Exists(w => w.OnAFoot(p, l.Recipe.streets.rowHalf))) break;
            line.Add(p);
        }
        return line;
    }
}
