using System.Collections.Generic;
using UnityEngine;

// The city on the body that sleeps (#1794, SleepingBody): where it breathes is the market, on its brow the great house, where the hide is warm the better houses, on its wet flank the work, and at its far end the meadow. One walk runs along the line of its back, and from it the girths go down both flanks as ropes lie over a load, one every so many metres, until the hide falls too steeply or the sea reaches it.
public sealed class GirthRows
{
    public const float Step = 3f, Filled = 0.42f, FilledLater = 0.66f, HomeLong = 5.2f, PastTheCourt = 7f, HeadOff = 4f, KeepsOff = 9f, WarmFrom = 70f, WarmTo = 210f, NearTheBack = 34f, WorkHigh = 8f, WorkFrom = 60f, WorkTo = 150f, MeadowAt = 0.86f, QuayOff = 105f, QuayWithin = 60f, QuayWorth = 4f;

    readonly Districts d;
    readonly IslandRecipe body;
    public readonly List<Vector2> back = new();

    GirthRows(Districts d, IslandRecipe body)
    {
        this.d = d;
        this.body = body;
        back.AddRange(FreshLines.Even(new List<Vector2>(SleepingBody.BackOn(body)), MainWays.Every));
    }

    public static GirthRows Of(Districts d) => SleepingBody.Is(d.read.land.shape.recipe) ? new GirthRows(d, d.read.land.shape.recipe) : null;

    public static float AsAQuay(LandRead read, Vector2 shore) => !SleepingBody.Is(read.land.shape.recipe) ? 0f : QuayWorth * Mathf.Clamp01(1f - Mathf.Abs((shore - SleepingBody.OnTheIsland(read.land.shape.recipe, SleepingBody.Blowhole)).magnitude - QuayOff) / QuayWithin);

    public Vector2 Market => SleepingBody.OnTheIsland(body, SleepingBody.Blowhole);

    public Vector2 Brow => SleepingBody.OnTheIsland(body, SleepingBody.Brow);

    public Vector2 Meadow => back[(int)((back.Count - 1) * MeadowAt)];

    float Warm(Vector2 p) => SleepingBody.Warmth(body, p);

    public Vector2 WhereItIsWarm()
    {
        var best = Market;
        float most = float.MinValue;
        foreach (var p in Around(best, WarmTo))
        {
            float far = (p - Market).magnitude, off = Off(p);
            if (far < WarmFrom || off > NearTheBack || (p - Brow).magnitude < WarmFrom) continue;
            float s = Warm(p) - off * 0.004f - far * 0.0006f;
            if (s > most) (most, best) = (s, p);
        }
        return best;
    }

    public Vector2 TheWetFlank()
    {
        var best = Market;
        float least = float.MaxValue;
        foreach (var p in Around(best, WorkTo))
        {
            float far = (p - Market).magnitude;
            if (far < WorkFrom || (p - d.quay).magnitude < WorkFrom || d.read.Height(p) < d.read.WavesReach || d.read.slope[p] > d.read.Steep) continue;
            float s = Mathf.Abs(d.read.Height(p) - WorkHigh) * 0.12f + Vector2.Dot(p - Market, d.read.land.weatherFrom) / WorkTo + d.read.slope[p] * 2f - d.read.living.WorksWorth(p);
            if (s < least) (least, best) = (s, p);
        }
        return best;
    }

    static IEnumerable<Vector2> Around(Vector2 at, float to)
    {
        for (float y = -to; y <= to; y += 6f)
            for (float x = -to; x <= to; x += 6f)
                if (x * x + y * y <= to * to) yield return at + new Vector2(x, y);
    }

    float Off(Vector2 p)
    {
        float best = float.MaxValue;
        for (int k = 1; k < back.Count; k++) best = Mathf.Min(best, FreshLines.Off(p, back[k - 1], back[k]));
        return best;
    }

    int Nearest(Vector2 p)
    {
        int at = 0;
        for (int k = 1; k < back.Count; k++)
            if ((back[k] - p).sqrMagnitude < (back[at] - p).sqrMagnitude) at = k;
        return at;
    }

    public List<Vector2> AlongTheBack(Vector2 from, Vector2 to)
    {
        int a = Nearest(from), b = Nearest(to);
        var line = new List<Vector2> { from };
        for (int k = a; k != b; k += a < b ? 1 : -1)
            if ((back[k] - from).magnitude > MainWays.Every && (back[k] - to).magnitude > MainWays.Every) line.Add(back[k]);
        line.Add(to);
        return FreshLines.Even(FreshLines.Eased(line, 5), MainWays.Every);
    }

    public List<FreshWay> Rows(Levelled l)
    {
        var asked = new List<(float order, int at, int hand)>();
        int every = Mathf.Max(1, Mathf.RoundToInt(l.Recipe.terraces.oneRow / MainWays.Every)), middle = Nearest(Market);
        for (int k = 2; k < back.Count - 2; k++)
            if ((k - middle - every / 2) % every == 0)
                foreach (int hand in new[] { 1, -1 }) asked.Add(((back[k] - Market).magnitude, k, hand));
        asked.Sort((p, q) => p.order != q.order ? p.order.CompareTo(q.order) : p.hand.CompareTo(q.hand));
        var rows = new List<FreshWay>();
        var room = new Dictionary<string, float>();
        foreach (var (_, at, hand) in asked)
        {
            var way = (back[at + 2] - back[at - 2]).normalized;
            var line = Girth(l, rows, back[at], new Vector2(way.y, -way.x) * hand);
            if (line.Count * Step < l.Recipe.terraces.least || Full(l, room, line, out string most)) continue;
            var row = new FreshWay { name = l.Recipe.RowName(rows.Count, l.Recipe.terraces.word), why = l.Recipe.terraces.why, rank = RoadRank.Minor, half = l.Recipe.streets.rowHalf, terrace = true };
            foreach (var p in FreshLines.Even(FreshLines.Eased(line, 3), MainWays.Every)) row.line.Add(new Vector3(p.x, l.before[p], p.y));
            l.Graded(row, l.TerraceGrade);
            rows.Add(row);
            room[most] = (room.TryGetValue(most, out float held) ? held : 0f) + row.Length * 2f * (most == Districts.Core ? Filled : FilledLater) / HomeLong;
        }
        return rows;
    }

    bool Full(Levelled l, Dictionary<string, float> room, List<Vector2> line, out string most)
    {
        var many = new Dictionary<string, int>();
        most = Districts.Core;
        foreach (var p in line)
        {
            string of = FreshTerraces.Shared(d.At(p).kind);
            many[of] = many.TryGetValue(of, out int n) ? n + 1 : 1;
            if (!many.TryGetValue(most, out int best) || many[of] > best) most = of;
        }
        return room.TryGetValue(most, out float held) && held >= l.Recipe.HomesIn(most);
    }

    List<Vector2> Girth(Levelled l, List<FreshWay> rows, Vector2 at, Vector2 outward)
    {
        var line = new List<Vector2>();
        for (float off = 0f; off < l.Recipe.terraces.longest * 0.5f; off += Step)
        {
            var p = at + outward * off;
            var kind = d.At(p)?.kind;
            bool may = kind != null && FreshTerraces.Lives(kind) && !(l.Recipe.great.alone && kind == Districts.Great) && l.before[p] >= l.Recipe.houses.above && d.read.smooth.Uphill(p, 8f).magnitude < l.Recipe.terraces.steepest && l.CourtAt(p, line.Count == 0 ? PastTheCourt : HeadOff) == null && !l.ByTheHall(p, 4f);
            bool crowded = off > KeepsOff && (l.ways.Exists(w => w.Within(p, KeepsOff)) || rows.Exists(w => w.Within(p, KeepsOff)));
            if (may && !crowded) line.Add(p);
            else if (line.Count > 0) break;
        }
        return line;
    }
}
