using System.Collections.Generic;
using UnityEngine;

// Where a city's worked ground needs a wall or a cut and where a bank of turf will do (#1783, brief 495: "fewer walls, and longer ones"): decided once, when the beds are laid, as whole lines (EarthRun), so that the ground (StreetBeds, SquareShelf) falls sheer along them and nowhere else, and City/Look/EarthworksLaid stands one unbroken wall on each. Round a square's shelf (Round) a wall stands wherever the ground falls or rises over Drop past its edge; along a main or a side street (Along), never a lane, only where the drop is over Drop and a bank of 1 in 1.5 has no room for it before a house or another street: the banks are laid first and looked at, and where one comes out steeper than Sheer it had none. Gaps under Bridges are closed, what is then shorter than Shortest is no wall but a bank, and none stands within Apart of one before it but a square's own terraces. A line's ends run out over Eases metres, the ground beside it rising to its head, and turn into the hill (EarthworksLaid). Where a square's cut would leave only a thin rib of hill before the next low ground (Thin), the rib is dug away with it.
public sealed class EarthRun
{
    public const float Skirt = 1.8f;

    public bool face, street, closed;
    public int terrace;
    public string name;
    public CityArea area;
    public CityStreet of;
    public readonly List<Vector3> line = new();
    public readonly List<Vector2> outward = new();

    public float Length
    {
        get
        {
            float sum = 0f;
            for (int k = 1; k < line.Count; k++) sum += new Vector2(line[k].x - line[k - 1].x, line[k].z - line[k - 1].z).magnitude;
            return sum;
        }
    }
}

public static class EarthRuns
{
    public const float Every = 1f, Drop = 1.2f, Shortest = 6f, ShortestCut = 14f, Bridges = 8f, Eases = 2.5f, Apart = 4f, Sheer = 1.05f, LooksTo = 5f, StreetClear = 0.6f, FromTheEdge = 0.6f, Dry = 0.4f, QuayHalf = 4.6f, QuayBehind = 5f;

    public static void Round(IslandShape shape, CityPlan plan)
    {
        shape.beds.ClearRuns(false);
        foreach (var a in plan.areas)
        {
            if (a.shelf == null) continue;
            var s = a.shelf;
            var stands = new bool[SquareShelf.Bearings];
            for (int k = 0; k < SquareShelf.Terraces; k++)
            {
                for (int b = 0; b < stands.Length; b++) stands[b] = (k == 0 || stands[b]) && Falls(shape, plan, a, b, k);
                Ring(shape, plan, a, stands, s.walled[k], k, false);
                for (int b = 0; b < stands.Length; b++) stands[b] = s.walled[k][b] > 0.5f;
            }
            for (int b = 0; b < stands.Length; b++)
            {
                stands[b] = Rises(shape, plan, a, b);
                s.shaved[b] = stands[b] ? Thin(shape, plan, a, b) : 0f;
                stands[b] &= s.shaved[b] == 0f;
            }
            Ring(shape, plan, a, stands, s.cut[0], 0, true);
            if (s.behind > 0f || shape.beds.byTheMetre) Eased(s.cut[0]);
        }
    }

    public const int EasedOver = 4;

    static void Eased(float[] weights)
    {
        var stood = (float[])weights.Clone();
        int n = weights.Length;
        for (int b = 0; b < n; b++)
            for (int d = 1; d < EasedOver && stood[b] < 1f; d++)
                weights[b] = Mathf.Max(weights[b], Mathf.Max(stood[(b + d) % n], stood[(b - d + n) % n]) * (1f - d / (float)EasedOver));
    }

    static bool Falls(IslandShape shape, CityPlan plan, CityArea a, int b, int terrace)
    {
        var way = SquareShelf.Way(b);
        float r = a.shelf.reach[b] + terrace * SquareShelf.TerraceWide, level = a.shelf.y - terrace * SquareShelf.WallHigh;
        return level > Drop && level - Beside(shape, plan, a, a.shelf.at + way * (r + 1f)) > Drop && Open(plan, a, a.shelf.at + way * r);
    }

    static bool Rises(IslandShape shape, CityPlan plan, CityArea a, int b)
    {
        var way = SquareShelf.Way(b);
        float r = a.shelf.reach[b];
        return Beside(shape, plan, a, a.shelf.at + way * (r + 2.5f)) - a.shelf.y > Drop && Open(plan, a, a.shelf.at + way * r);
    }

    public const float ThinFrom = 2.5f, ThinTo = 18f, ThinStep = 0.5f, ThinOver = 0.9f, ThinToAStreet = 2.4f;

    static float Thin(IslandShape shape, CityPlan plan, CityArea a, int b)
    {
        var way = SquareShelf.Way(b);
        for (float t = ThinFrom; t <= ThinTo; t += ThinStep)
        {
            var p = a.shelf.at + way * (a.shelf.reach[b] + t);
            if (plan.plots.Exists(o => (o.Building - p).magnitude < (o.BuildingWidth + o.BuildingDepth) * 0.35f + 1f)) return 0f;
            if (Beside(shape, plan, a, p) - a.shelf.y < ThinOver || OnALowStreet(plan, p, a.shelf.y + ThinToAStreet)) return t;
        }
        return 0f;
    }

    static bool OnALowStreet(CityPlan plan, Vector2 p, float under)
    {
        foreach (var s in plan.streets)
            if (s.level && s.way.Near(p) && s.way.Nearest(p, out float y) < s.way.halfWidth && y < under) return true;
        return false;
    }

    static float Beside(IslandShape shape, CityPlan plan, CityArea a, Vector2 p)
    {
        float h = shape.Hill(p), past = float.MaxValue;
        while (true)
        {
            SquareShelf next = null;
            float off = float.MinValue;
            foreach (var o in plan.areas)
                if (o != a && o.shelf != null && o.shelf.Off(p) is var d && d < past && d > off && d < SquareShelf.Beyond) (next, off) = (o.shelf, d);
            if (next == null) return h;
            h = next.Shaped(p, off, h);
            past = off;
        }
    }

    static bool Open(CityPlan plan, CityArea a, Vector2 at)
    {
        foreach (var s in plan.streets)
            if (StreetBedLaying.Beds(plan, s) && s.way.Near(at) && s.way.Nearest(at, out _) < s.way.halfWidth + StreetClear) return false;
        foreach (var o in plan.areas)
            if (o != a && o.shelf != null && o.shelf.Off(at) < 0.5f) return false;
        return !OnTheQuay(plan, at);
    }

    public static bool OnTheQuay(CityPlan plan, Vector2 at) =>
        plan.seaward.sqrMagnitude > 0.5f && CityLines.Segment(at, plan.quay - plan.seaward * (QuayBehind - QuayHalf), plan.quayEnd) < QuayHalf;

    static void Ring(IslandShape shape, CityPlan plan, CityArea a, bool[] stands, float[] weights, int terrace, bool face)
    {
        var s = a.shelf;
        int n = SquareShelf.Bearings;
        float off = terrace * SquareShelf.TerraceWide, level = face ? s.y : s.y - terrace * SquareShelf.WallHigh;
        Vector2 At(int b) => s.at + SquareShelf.Way(b % n) * (s.reach[b % n] + off);
        var gaps = new float[n];
        for (int b = 0; b < n; b++) gaps[b] = (At(b + 1) - At(b)).magnitude;
        for (int b = 0; b < n; b++) stands[b] &= Clear(shape.beds.runs, At(b), a);
        Whole(stands, gaps, true, b => Open(plan, a, At(b)));
        for (int b = 0; b < n; b++) weights[b] = stands[b] ? 1f : 0f;
        int from = System.Array.FindIndex(stands, x => !x);
        if (from < 0)
        {
            var all = Begun(a.name, a, null, face, terrace);
            all.closed = true;
            for (int b = 0; b <= n; b++) Put(all, At(b), level, SquareShelf.Way(b % n));
            shape.beds.Ran(all);
            return;
        }
        EarthRun run = null;
        for (int i = 1; i <= n; i++)
        {
            int b = (from + i) % n;
            if (stands[b]) Put(run ??= Begun(a.name, a, null, face, terrace), At(b), level, SquareShelf.Way(b));
            else if (run != null)
            {
                shape.beds.Ran(run);
                run = null;
            }
        }
    }

    static EarthRun Begun(string name, CityArea a, CityStreet s, bool face, int terrace) => new() { name = name, area = a, of = s, street = s != null, face = face, terrace = terrace };

    static void Put(EarthRun run, Vector2 at, float level, Vector2 outward)
    {
        run.line.Add(new Vector3(at.x, level, at.y));
        run.outward.Add(outward.normalized);
    }

    public static bool Clear(List<EarthRun> runs, Vector2 at, CityArea own)
    {
        foreach (var r in runs)
        {
            if (own != null && r.area == own) continue;
            for (int k = 1; k < r.line.Count; k++)
                if (CityLines.Segment(at, new Vector2(r.line[k - 1].x, r.line[k - 1].z), new Vector2(r.line[k].x, r.line[k].z)) < Apart) return false;
        }
        return true;
    }

    public static void Whole(bool[] stands, float[] gaps, bool round, System.Func<int, bool> may = null, float least = Shortest)
    {
        Runs(stands, gaps, round, false, (from, count, length) =>
        {
            if (length > Bridges || !round && (from == 0 || from + count == stands.Length)) return;
            for (int i = 0; i < count; i++)
                if (may != null && !may((from + i) % stands.Length)) return;
            for (int i = 0; i < count; i++) stands[(from + i) % stands.Length] = true;
        });
        Runs(stands, gaps, round, true, (from, count, length) =>
        {
            if (length >= least) return;
            for (int i = 0; i < count; i++) stands[(from + i) % stands.Length] = false;
        });
    }

    static void Runs(bool[] stands, float[] gaps, bool round, bool which, System.Action<int, int, float> each)
    {
        int n = stands.Length, first = round ? System.Array.FindIndex(stands, x => x != which) : 0;
        if (first < 0) return;
        var found = new List<(int from, int count, float length)>();
        for (int i = 0; i < n;)
        {
            int at = (first + i) % n, count = 0;
            if (stands[at] != which)
            {
                i++;
                continue;
            }
            float length = 0f;
            while (i < n && stands[(first + i) % n] == which)
            {
                if (count++ > 0) length += gaps[(first + i - 1) % n];
                i++;
            }
            found.Add((at, count, length));
        }
        foreach (var (from, count, length) in found) each(from, count, length);
    }

    struct Side
    {
        public StreetBed bed;
        public int side;
        public bool face;
        public bool[] stands;
        public float worth;
    }

    public static void Along(IslandShape shape, CityPlan plan)
    {
        shape.beds.ClearRuns(true);
        var sides = new List<Side>();
        foreach (var bed in shape.beds.All)
        {
            var s = bed.street;
            if (bed.carried || s.rank == RoadRank.Lane || s.kind is CityStreetKind.Lane or CityStreetKind.Gallery || bed.path.Count < 2 || bed.Length < Shortest) continue;
            int n = Mathf.CeilToInt(bed.Length / Every) + 1;
            for (int side = 0; side < 2; side++) Looked(shape, plan, bed, side, n, sides);
        }
        sides.Sort((a, b) => b.worth.CompareTo(a.worth));
        foreach (var d in sides) Stands(shape, plan, d);
    }

    static void Looked(IslandShape shape, CityPlan plan, StreetBed bed, int side, int n, List<Side> sides)
    {
        var up = new Side { bed = bed, side = side, face = true, stands = new bool[n] };
        var down = new Side { bed = bed, side = side, face = false, stands = new bool[n] };
        for (int i = 0; i < n; i++)
        {
            float over = Sheerest(shape, plan, bed, Mathf.Min(i * Every, bed.Length), side);
            up.stands[i] = over > Drop;
            down.stands[i] = over < -Drop;
            if (over > Drop) up.worth += over;
            if (over < -Drop) down.worth -= over;
        }
        if (up.worth > 0f) sides.Add(up);
        if (down.worth > 0f) sides.Add(down);
    }

    static void Stands(IslandShape shape, CityPlan plan, Side d)
    {
        int n = d.stands.Length;
        var gaps = new float[n];
        float edge = d.face ? d.bed.half + StreetBeds.Shoulder : d.bed.half;
        var at = new Vector3[n];
        var outward = new Vector2[n];
        for (int i = 0; i < n; i++)
        {
            var mid = Spot(d.bed, Mathf.Min(i * Every, d.bed.Length), d.side, out outward[i]);
            at[i] = mid + new Vector3(outward[i].x, 0f, outward[i].y) * edge;
        }
        for (int i = 0; i < n; i++) gaps[i] = i + 1 < n ? new Vector2(at[i + 1].x - at[i].x, at[i + 1].z - at[i].z).magnitude : 0f;
        bool May(int i) => Clear(shape.beds.runs, new Vector2(at[i].x, at[i].z), null) && !OnAnother(plan, d.bed.street, new Vector2(at[i].x, at[i].z) + outward[i] * 0.4f);
        for (int i = 0; i < n; i++) d.stands[i] &= May(i);
        Whole(d.stands, gaps, false, May, d.face && shape.beds.byTheMetre ? ShortestCut : Shortest);
        var on = d.bed.walls[d.side] ??= new float[n];
        EarthRun run = null;
        for (int i = 0; i <= n; i++)
        {
            bool stands = i < n && d.stands[i];
            if (stands)
            {
                on[i] = 1f;
                Put(run ??= Begun(d.bed.street.name, null, d.bed.street, d.face, 0), new Vector2(at[i].x, at[i].z), at[i].y, outward[i]);
                continue;
            }
            if (run == null) continue;
            for (int e = 0; e < Mathf.CeilToInt(Eases / Every); e++)
            {
                float share = (e + 0.4f) * Every / Eases;
                on[i - 1 - e] = Mathf.Min(on[i - 1 - e], share);
                on[i - run.line.Count + e] = Mathf.Min(on[i - run.line.Count + e], share);
            }
            if (d.side == 0)
            {
                run.line.Reverse();
                run.outward.Reverse();
            }
            shape.beds.Ran(run);
            run = null;
        }
    }

    public static Vector3 Spot(StreetBed bed, float along, int side, out Vector2 outward)
    {
        int k = 1;
        while (k < bed.path.Count - 1 && bed.along[k] < along) k++;
        Vector3 a = bed.path[k - 1], b = bed.path[k];
        float span = bed.along[k] - bed.along[k - 1], t = Mathf.Clamp01((along - bed.along[k - 1]) / Mathf.Max(1e-4f, span));
        Vector2 Of(int j) => j < 1 || j >= bed.path.Count ? Vector2.zero : new Vector2(bed.path[j].x - bed.path[j - 1].x, bed.path[j].z - bed.path[j - 1].z).normalized;
        var own = Of(k);
        var way = t < 0.5f ? Vector2.Lerp((Of(k - 1) + own) * 0.5f, own, t * 2f) : Vector2.Lerp(own, (own + Of(k + 1)) * 0.5f, t * 2f - 1f);
        way = way.sqrMagnitude > 1e-4f ? way.normalized : own;
        outward = new Vector2(way.y, -way.x) * (side == 1 ? 1f : -1f);
        return Vector3.Lerp(a, b, t);
    }

    static float Sheerest(IslandShape shape, CityPlan plan, StreetBed bed, float along, int side)
    {
        var mid = Spot(bed, along, side, out var outward);
        Vector2 at = new(mid.x, mid.z);
        if (OnAnother(plan, bed.street, at + outward * (bed.half + FromTheEdge))) return 0f;
        float before = mid.y, over = 0f;
        for (float off = FromTheEdge; off <= LooksTo; off += 0.5f)
        {
            var p = at + outward * (bed.half + off);
            float h = shape.Height(p);
            if (h < Dry) return 0f;
            if (OnAnother(plan, bed.street, p)) return over;
            if (Mathf.Abs(h - before) > Sheer * 0.5f && Mathf.Abs(h - mid.y) > Mathf.Abs(over)) over = h - mid.y;
            before = h;
        }
        return over;
    }

    static bool OnAnother(CityPlan plan, CityStreet s, Vector2 at)
    {
        foreach (var o in plan.streets)
            if (o != s && o.level && o.way.Near(at) && o.way.Nearest(at, out _) < o.way.halfWidth + 0.2f) return true;
        foreach (var a in plan.areas)
            if (a.shelf != null && a.shelf.Off(at) < 0.3f) return true;
        return false;
    }
}
