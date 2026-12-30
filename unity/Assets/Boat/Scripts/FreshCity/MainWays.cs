using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Step 4 of a fresh city (#1792): the main ways, before any house and before any levelling: the easiest way for feet and carts from each place to the next and out to the fields, round a hill sooner than over it, over a stream square to it and only where it must; a way already trodden is easier than a new one, so the second runs along the first as far as it helps. Their points lie on the ground as it is.
public sealed class FreshWay
{
    public string name, why;
    public RoadRank rank;
    public CityStreetKind kind = CityStreetKind.Street;
    public float half;
    public float climbs;
    public bool beaten, main, bridge, terrace, outward, stair, ring;
    public readonly WayLine line = new();

    public float Length
    {
        get
        {
            float sum = 0f;
            for (int k = 1; k < line.Count; k++) sum += (Flat(k) - Flat(k - 1)).magnitude;
            return sum;
        }
    }

    public Vector2 Flat(int k) => line.Flat(k);

    public float Nearest(Vector2 p, out float y, out int at, out float share)
    {
        float best = line.Nearest(p, out int stretch, out share);
        at = stretch + 1;
        y = stretch < 0 ? 0f : Mathf.Lerp(line[stretch].y, line[stretch + 1].y, share);
        return Mathf.Sqrt(best);
    }

    public bool Within(Vector2 p, float reach) => line.Within(p, reach);

    public float Nearest(Vector2 p, out float y) => Nearest(p, out y, out _, out _);
}

public sealed class FreshBridge
{
    public Vector2 from, to;
    public float y;
    public FreshWay on;
}

public sealed class MainWays
{
    public const float Trodden = 0.55f, StreamDear = 26f, Every = 4f, BridgeOver = 1.6f, DeepestCut = 8f, CutLeft = 3f;
    public const int TrodLeast = 5;

    public readonly Districts districts;
    public readonly List<FreshWay> all = new();
    public readonly List<FreshBridge> bridges = new();
    public static readonly string[] Places = { "quay", "market", "great house", "ford", "fields", "works", "thing", "city" };

    public CityRecipe Recipe => districts.read.Recipe;
    readonly LandField trodden;
    readonly bool[] byAStem;
    bool following;

    public MainWays(Districts d)
    {
        districts = d;
        trodden = d.read.land.worn.Like();
        byAStem = ByAStem(d.read);
        foreach (var w in Recipe.ways)
        {
            if ((w.from == "ford" || w.to == "ford") && !d.hasFord || w.afterLife && !d.read.living.Any) continue;
            if (Lay(w, Place(w.from), Place(w.to)) && w.whyByMarket != null && all[all.Count - 1].Within(d.market, 30f)) all[all.Count - 1].why = w.whyByMarket;
        }
        foreach (var old in d.read.living.ForASquare(d))
        {
            Vector2 from = d.read.living.WayFrom(d), to = LivingAsked.UnderIt(old, from);
            if (!Walkable(from, to) || !Lay(d.read.living.WayTo(old), from, to)) continue;
            under = old;
            break;
        }
        Bridges();
    }

    public readonly GreatTree under;

    bool Walkable(Vector2 from, Vector2 to)
    {
        if (DikeGrid.Of(Recipe) || LashedGround.Of(Recipe)) return true;
        var land = districts.read.land.worn;
        return Walked(new WayRecipe(), land.CellOf(from), land.CellOf(to), out _) is { } cells && Steepest(cells) < LivingAsked.CartsClimb;
    }

    static bool[] ByAStem(LandRead read)
    {
        var g = read.land.worn;
        var by = new bool[g.v.Length];
        foreach (var c in read.caps)
        {
            float off = c.Round + GreatCap.KeepsWays;
            int low = g.CellOf(c.At - new Vector2(off, off)), wide = Mathf.CeilToInt(off * 2f / g.cell) + 1;
            for (int k = 0; k < wide * wide; k++)
            {
                int x = low % g.wide + k % wide, y = low / g.wide + k / wide;
                if (x < g.wide && y < g.wide && (g.At(y * g.wide + x) - c.At).magnitude - c.Round < GreatCap.KeepsWays) by[y * g.wide + x] = true;
            }
        }
        return by;
    }

    float Cost(int a, int b, float step)
    {
        var read = districts.read;
        float own = districts.Cost(a, b, step);
        if (own == float.MaxValue) return own;
        foreach (var w in read.land.whales)
            if (w.OnAFoot(read.land.worn.At(b), 3f)) own += step * StreamDear;
        if (byAStem[b]) own += step * StreamDear;
        if (read.toStream.v[b] < 2f) own += step * StreamDear / 4f;
        if (read.living.Any) own *= read.living.Through(read.land.worn.At(b), b) * (following && read.living.Trod(a) && read.living.Trod(b) ? read.living.living.life.TrackFollowed : 1f);
        return trodden.v[b] > 0.5f && trodden.v[a] > 0.5f ? own * Trodden : own;
    }

    Vector2 Place(string name) => name switch { "quay" => districts.quay, "market" => districts.market, "great house" => districts.great, "ford" => districts.ford, "fields" => districts.fields, "thing" => districts.thing, "city" => districts.joins, _ => districts.works };

    bool Lay(WayRecipe asked, Vector2 from, Vector2 to)
    {
        if (DikeGrid.Of(Recipe)) return Straight(asked, asked.to == null ? DikeGrid.PathOff(districts, from, to) : DikeGrid.Path(districts, from, to));
        if (asked.by == WayBy.Spine && districts.whale != null) return Straight(asked, RibRows.Spine(districts));
        if (asked.by == WayBy.Spine && districts.body != null) return Straight(asked, districts.body.AlongTheBack(from, to));
        var h = districts.read.land.worn;
        int start = h.CellOf(from), end = h.CellOf(to);
        var cells = Walked(asked, start, end, out float dear);
        if (cells == null) return false;
        bool beaten = false;
        if (districts.read.living.Any && asked.by == WayBy.Cart) (cells, beaten) = ByATrack(asked, cells, dear);
        int first = 0;
        while (first < cells.Count - 1 && trodden.v[cells[first]] > 0.5f && trodden.v[cells[first + 1]] > 0.5f) first++;
        int last = cells.Count - 1;
        while (last > first && trodden.v[cells[last]] > 0.5f && trodden.v[cells[last - 1]] > 0.5f) last--;
        if (last - first < 2) return false;
        var line = cells.GetRange(first, last - first + 1).ConvertAll(c => h.At(c));
        if (first == 0) line[0] = from;
        else line[0] = OnAWay(line[0]);
        if (last == cells.Count - 1) line[line.Count - 1] = to;
        else line[line.Count - 1] = OnAWay(line[line.Count - 1]);
        var way = new FreshWay { name = asked.name, beaten = beaten, why = asked.why + (beaten ? districts.read.living.living.life.Beaten : ""), main = asked.main, rank = asked.main ? RoadRank.Major : RoadRank.Minor, half = asked.main ? Recipe.streets.mainHalf : Recipe.streets.sideHalf, outward = asked.to is "fields" or "city" or "thing", stair = asked.by == WayBy.Stair, kind = asked.by == WayBy.Stair ? CityStreetKind.Lane : CityStreetKind.Street };
        foreach (var p in FreshLines.Even(districts.read.living.Eased(line, 5, way.half), Every)) way.line.Add(new Vector3(p.x, h[p], p.y));
        if (districts.read.living.Any && way.outward && !way.stair && Dug(way, Recipe.ground.cartGrade) > DeepestCut) (way.stair, way.climbs) = (true, Gentlest(way));
        all.Add(way);
        Trod(way);
        return true;
    }

    float Gentlest(FreshWay way)
    {
        float grade = Recipe.ground.cartGrade;
        while (grade < Recipe.ground.stairGrade && Dug(way, grade) > CutLeft) grade += 0.05f;
        return Mathf.Min(grade, Recipe.ground.stairGrade);
    }

    static float Dug(FreshWay way, float grade)
    {
        float along = 0f, dug = 0f;
        for (int k = 1; k < way.line.Count; k++)
        {
            along += (way.Flat(k) - way.Flat(k - 1)).magnitude;
            dug = Mathf.Max(dug, way.line[k].y - way.line[0].y - along * grade);
        }
        return dug;
    }

    List<int> Walked(WayRecipe asked, int start, int end, out float dear)
    {
        var h = districts.read.land.worn;
        var came = new int[h.v.Length];
        var far = h.Walked(new[] { (start, 0f) }, asked.by == WayBy.Stair ? (a, b, step) => Stairways.Cost(districts.read, a, b, step) : Cost, came, float.MaxValue, c => c == end);
        dear = far.v[end];
        if (dear == float.MaxValue) return null;
        var cells = new List<int>();
        for (int c = end; c != start; c = came[c]) cells.Add(c);
        cells.Add(start);
        cells.Reverse();
        return cells;
    }

    (List<int> cells, bool beaten) ByATrack(WayRecipe asked, List<int> plain, float dear)
    {
        following = true;
        var by = Walked(asked, plain[0], plain[plain.Count - 1], out _);
        following = false;
        float cost = 0f;
        int trod = 0;
        for (int k = 1; k < by.Count; k++)
        {
            cost += Cost(by[k - 1], by[k], Step(by[k - 1], by[k]));
            if (districts.read.living.Trod(by[k])) trod++;
        }
        bool noWorse = cost < dear * districts.read.living.living.life.TrackNoWorse && Steepest(by) < Steepest(plain) + districts.read.living.living.life.TrackNoSteeper;
        return noWorse && trod > TrodLeast ? (by, true) : (plain, false);
    }

    float Step(int a, int b) => (districts.read.land.worn.At(a) - districts.read.land.worn.At(b)).magnitude;

    float Steepest(List<int> cells)
    {
        float most = 0f;
        for (int k = 1; k < cells.Count; k++) most = Mathf.Max(most, Mathf.Abs(districts.read.land.worn.v[cells[k]] - districts.read.land.worn.v[cells[k - 1]]) / Step(cells[k - 1], cells[k]));
        return most;
    }

    void Trod(FreshWay way)
    {
        var h = districts.read.land.worn;
        foreach (var p in way.line.Points)
            for (int dy = -1; dy <= 1; dy++)
                for (int dx = -1; dx <= 1; dx++) trodden.v[h.CellOf(new Vector2(p.x + dx * h.cell, p.z + dy * h.cell))] = 1f;
    }

    bool Straight(WayRecipe asked, List<Vector2> line)
    {
        bool On(Vector2 p) => all.Exists(w => w.Within(p, 1f));
        while (line.Count > 1 && On(line[0]) && On(line[1])) line.RemoveAt(0);
        while (line.Count > 1 && On(line[line.Count - 1]) && On(line[line.Count - 2])) line.RemoveAt(line.Count - 1);
        if (line.Count < 3) return false;
        var way = new FreshWay { name = asked.name, why = asked.why, main = asked.main, rank = asked.main ? RoadRank.Major : RoadRank.Minor, half = asked.main ? Recipe.streets.mainHalf : Recipe.streets.sideHalf, outward = asked.to == "fields", kind = CityStreetKind.Street };
        foreach (var p in line) way.line.Add(new Vector3(p.x, districts.read.land.worn[p], p.y));
        all.Add(way);
        Trod(way);
        return true;
    }

    Vector2 OnAWay(Vector2 p)
    {
        var best = p;
        float least = 14f;
        foreach (var w in all)
            foreach (var q in w.line.Points)
            {
                float d = (new Vector2(q.x, q.z) - p).magnitude;
                if (d < least) (least, best) = (d, new Vector2(q.x, q.z));
            }
        return best;
    }

    void Bridges()
    {
        var read = districts.read;
        foreach (var w in all)
            for (int k = 1; k < w.line.Count; k++)
                foreach (var (s, j) in Crossed(w.Flat(k - 1), w.Flat(k)))
                {
                    float half = FreshLand.Half(s, j) + 3.5f;
                    var way = (w.Flat(Mathf.Min(k + 1, w.line.Count - 1)) - w.Flat(Mathf.Max(0, k - 2))).normalized;
                    var at = read.land.Station(s, j);
                    if (bridges.Exists(b => (Vector2.Lerp(b.from, b.to, 0.5f) - at).magnitude < 16f)) continue;
                    bridges.Add(new FreshBridge { from = at - way * half, to = at + way * half, on = w, y = Mathf.Max(FreshLand.Bed(s, j) + BridgeOver, Mathf.Max(read.Height(at - way * half), read.Height(at + way * half))) });
                }
    }

    IEnumerable<(StreamBed, int)> Crossed(Vector2 a, Vector2 b)
    {
        var land = districts.read.land;
        foreach (var s in land.streams.all)
            for (int k = 1; k < s.many; k++)
                if (FreshLines.Cross(a, b, land.Station(s, k - 1), land.Station(s, k), out _)) yield return (s, k);
    }
}
