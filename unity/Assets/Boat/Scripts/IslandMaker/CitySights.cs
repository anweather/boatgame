using System.Collections.Generic;
using UnityEngine;

// What a crew walking a great city can steer by (C122, #940): from a person's eye (EyeHigh over the street) at the quay, just inside each gate, the market and every Every metres along the city's streets, is the great building in sight, and if not, any other landmark (the building types the city's plan rules name, CityPlanRules.landmarks). A landmark is in sight where at least SeenLeast metres of its height, and at least SeenDegrees of the view, show past the ground as laid, the other buildings (their recipes' far blocks) and the wall. Trees, the giant caps' stems, people, smoke and haze are left out. Laid says the solids a building stands as; Of reads a whole plan.
public sealed class CitySights
{
    public const float EyeHigh = 1.6f, Every = 25f, SeenLeast = 2f, SeenDegrees = 0.5f, Level = 1f, Thin = 0.3f, AmongHouses = 60f, March = 2f, Bin = 16f, HeightEvery = 2f, Pad = 60f, WallPiece = 2f, InsideGate = 2f;
    public const int Across = 4, SeedFrom = 83;

    public enum Spot { Street, Quay, Gate, Market }

    public sealed class View
    {
        public Spot spot;
        public Vector2 at;
        public float eye;
        public CityStreet street;
        public bool great, other;

        public bool Any => great || other;
    }

    public sealed class Body
    {
        public CityPlot plot;
        public KitRecipe recipe;
        public Vector2 mid;
        public Vector3 corner;
        public Quaternion turn;
        public float radius, top = float.MinValue, foot = float.MaxValue;
        public readonly List<KitSolid> solids = new();
        public readonly List<List<Vector3>> levels = new();
    }

    readonly CityPlan plan;
    readonly System.Func<Vector2, float> ground;
    readonly Vector2 origin;
    readonly int side;
    readonly float[] heights;
    readonly Dictionary<Vector2Int, List<int>> bins = new();
    readonly List<int> stamps = new();
    int stamp;
    public readonly List<Body> bodies = new();
    public readonly List<View> views = new();
    public Body great;
    public readonly List<Body> others = new();

    public CitySights(IslandShape shape, CityPlan plan) : this(shape.Height, plan) { }

    public CitySights(System.Func<Vector2, float> ground, CityPlan plan)
    {
        this.plan = plan;
        this.ground = ground;
        float reach = plan.radius;
        foreach (var p in plan.plots) reach = Mathf.Max(reach, (p.at - plan.centre).magnitude);
        reach += Pad;
        origin = plan.centre - Vector2.one * reach;
        side = Mathf.CeilToInt(2f * reach / HeightEvery) + 2;
        heights = new float[side * side];
        for (int k = 0; k < heights.Length; k++) heights[k] = float.NaN;
        foreach (var p in plan.plots)
        {
            var b = Laid(p);
            if (b == null) continue;
            Stand(b);
            if (p == plan.great) great = b;
            else if (System.Array.IndexOf(plan.Rules.landmarks, p.type.name) >= 0) others.Add(b);
        }
        if (plan.wall != null) Walls(plan.wall);
        if (great != null) Shown(great);
        foreach (var b in others) Shown(b);
    }

    public static CitySights Of(IslandShape shape, CityPlan plan)
    {
        var s = new CitySights(shape, plan);
        s.Look();
        return s;
    }

    public float Ground(Vector2 p)
    {
        float x = (p.x - origin.x) / HeightEvery, y = (p.y - origin.y) / HeightEvery;
        int i = Mathf.FloorToInt(x), j = Mathf.FloorToInt(y);
        if (i < 0 || j < 0 || i >= side - 1 || j >= side - 1) return ground(p);
        float fx = x - i, fy = y - j;
        return Mathf.Lerp(Mathf.Lerp(At(i, j), At(i + 1, j), fx), Mathf.Lerp(At(i, j + 1), At(i + 1, j + 1), fx), fy);
    }

    float At(int i, int j)
    {
        int k = j * side + i;
        if (float.IsNaN(heights[k])) heights[k] = ground(origin + new Vector2(i, j) * HeightEvery);
        return heights[k];
    }

    public static KitRecipe Recipe(CityPlot p)
    {
        if (p.type.kit == null || p.type.kitCity == null) return null;
        float w = p.BuildingWidth, d = p.BuildingDepth;
        int seed = Mathf.FloorToInt(Seeded.Unit(SeedFrom, Mathf.RoundToInt(p.Building.x * 4f), Mathf.RoundToInt(p.Building.y * 4f)) * 1e6f);
        return p.form >= 0 && KitBlueprints.Has(p.type.kit) ? KitBlueprints.Make(p.type.kitCity, p.type.kit, w, d, seed, p.form) : KitBuildings.Make(p.type.kitCity, p.type.kit, w, d, seed);
    }

    public static Body Laid(CityPlot p)
    {
        float w = p.BuildingWidth, d = p.BuildingDepth;
        if (w < 0.5f || d < 0.5f) return null;
        var front = Front(p);
        var b = new Body { plot = p, mid = p.Building, radius = new Vector2(w, d).magnitude * 0.5f, recipe = Recipe(p), turn = Quaternion.LookRotation(new Vector3(-front.x, 0f, -front.y)) };
        float floor = b.recipe != null && b.recipe.Rides ? -b.recipe.waterline : Mathf.Max(p.floor, 0f);
        var corner = b.mid + front * (d * 0.5f) + Beside(front) * (w * 0.5f);
        b.corner = new Vector3(corner.x, floor, corner.y);
        if (b.recipe != null && b.recipe.block.Count > 0)
            foreach (var s in b.recipe.block) b.solids.Add(s.Moved(b.turn, b.corner, s.part));
        else b.solids.Add(new KitSolid(SolidShape.Box, null, 0, new Vector3(b.mid.x, floor + p.type.floors * CitySkyline.StoreyHigh * 0.5f, b.mid.y), new Vector3(w, p.type.floors * CitySkyline.StoreyHigh, d), b.turn, 0));
        Measure(b);
        return b;
    }

    static Vector2 Front(CityPlot p) => p.front.sqrMagnitude > 1e-6f ? p.front.normalized : Vector2.up;

    static Vector2 Beside(Vector2 front) => new(front.y, -front.x);

    static void Measure(Body b)
    {
        foreach (var s in b.solids)
        {
            s.Bounds(out var lo, out var hi);
            b.top = Mathf.Max(b.top, hi.y);
            b.foot = Mathf.Min(b.foot, lo.y);
        }
    }

    void Stand(Body b)
    {
        int n = bodies.Count;
        bodies.Add(b);
        stamps.Add(0);
        var lo = Cell(b.mid - Vector2.one * b.radius);
        var hi = Cell(b.mid + Vector2.one * b.radius);
        for (int i = lo.x; i <= hi.x; i++)
            for (int j = lo.y; j <= hi.y; j++)
            {
                var c = new Vector2Int(i, j);
                if (!bins.TryGetValue(c, out var l)) bins[c] = l = new List<int>();
                l.Add(n);
            }
    }

    static Vector2Int Cell(Vector2 p) => new(Mathf.FloorToInt(p.x / Bin), Mathf.FloorToInt(p.y / Bin));

    void Walls(CityWall wall)
    {
        foreach (var run in wall.runs)
        {
            int k = 0;
            foreach (var (a, c) in run.Segments())
            {
                float foot = run.foot.Count > 0 ? Mathf.Min(run.foot[k % run.foot.Count], run.foot[(k + 1) % run.foot.Count]) : Mathf.Min(Ground(a), Ground(c));
                k++;
                float len = (c - a).magnitude;
                int pieces = Mathf.Max(1, Mathf.CeilToInt(len / WallPiece));
                for (int j = 0; j < pieces && len >= 0.1f; j++)
                {
                    var mid = Vector2.Lerp(a, c, (j + 0.5f) / pieces);
                    if (wall.gates.Exists(g => (g.at - mid).magnitude <= g.width * 0.5f)) continue;
                    var b = new Body { mid = mid, radius = len / pieces * 0.5f + wall.style.thick };
                    b.solids.Add(new KitSolid(SolidShape.Box, null, 0, new Vector3(mid.x, foot + wall.style.high * 0.5f, mid.y), new Vector3(wall.style.thick, wall.style.high, len / pieces), Quaternion.LookRotation(new Vector3(c.x - a.x, 0f, c.y - a.y)), 0));
                    Measure(b);
                    Stand(b);
                }
            }
        }
    }

    public static Body Landmark(CityPlot p)
    {
        var b = Laid(p);
        if (b != null) Shown(b);
        return b;
    }

    public void Add(Body b)
    {
        Stand(b);
        others.Add(b);
        foreach (var v in views)
            if (!v.other) v.other = Sees(v.at, v.eye, b);
    }

    static void Shown(Body b)
    {
        var front = Front(b.plot);
        var side = Beside(front);
        float w = b.plot.BuildingWidth, d = b.plot.BuildingDepth;
        var solids = b.solids;
        if (b.recipe != null && b.recipe.near.Count > 0)
        {
            solids = new List<KitSolid>();
            foreach (var s in b.recipe.near) solids.Add(s.Moved(b.turn, b.corner, s.part));
        }
        var cells = new Dictionary<(int, int, int), Vector3>();
        foreach (var s in solids)
        {
            var size = s.size;
            if (Mathf.Max(size.x, size.z) < Thin) continue;
            int nx = Steps(size.x), ny = Steps(size.y), nz = Steps(size.z);
            for (int i = 0; i <= nx; i++)
                for (int j = 0; j <= ny; j++)
                    for (int k = 0; k <= nz; k++)
                    {
                        var local = new Vector3(i / (float)nx - 0.5f, j / (float)ny - 0.5f, k / (float)nz - 0.5f) * 0.98f;
                        if (!Within(s.shape, local)) continue;
                        var q = s.at + s.turn * Vector3.Scale(local, size);
                        var off = new Vector2(q.x, q.z) - b.mid;
                        float u = Mathf.Clamp01(Vector2.Dot(off, side) / w + 0.5f), v = Mathf.Clamp01(Vector2.Dot(off, front) / d + 0.5f);
                        int level = Mathf.FloorToInt((q.y - b.corner.y) / Level);
                        if (level < 0) continue;
                        cells[(level, Mathf.Min(Across - 1, (int)(u * Across)), Mathf.Min(Across - 1, (int)(v * Across)))] = q;
                    }
        }
        foreach (var kv in cells)
        {
            while (b.levels.Count <= kv.Key.Item1) b.levels.Add(new List<Vector3>());
            b.levels[kv.Key.Item1].Add(kv.Value);
        }
    }

    static int Steps(float size) => Mathf.Clamp(Mathf.CeilToInt(size / Level), 1, 40);

    static bool Within(SolidShape shape, Vector3 p) => shape switch
    {
        SolidShape.Prism => Mathf.Abs(p.x) <= 0.5f * (0.5f - p.y) + 1e-3f,
        SolidShape.Pyramid or SolidShape.Thatch => Mathf.Max(Mathf.Abs(p.x), Mathf.Abs(p.z)) <= 0.5f * (0.5f - p.y) + 1e-3f,
        SolidShape.Cone or SolidShape.RoundThatch => new Vector2(p.x, p.z).magnitude <= 0.5f * (0.5f - p.y) + 1e-3f,
        SolidShape.Round or SolidShape.Smooth => new Vector2(p.x, p.z).magnitude <= 0.5f,
        SolidShape.Dome => 4f * (p.x * p.x + p.z * p.z) + (p.y + 0.5f) * (p.y + 0.5f) <= 1f,
        _ => true,
    };

    public bool Clear(Vector3 eye, Vector3 to, Body target)
    {
        var from = new Vector2(eye.x, eye.z);
        var flat = new Vector2(to.x, to.z) - from;
        float len = flat.magnitude;
        if (len < 1e-3f) return true;
        var way = flat / len;
        stamp++;
        float ends = len;
        for (float t = 0f; t < ends; t += March)
        {
            var p = from + way * t;
            float y = Mathf.Lerp(eye.y, to.y, t / len);
            if (t > 0f && (target == null || (p - target.mid).magnitude > target.radius) && Ground(p) > y) return false;
            if (!bins.TryGetValue(Cell(p), out var l)) continue;
            foreach (int n in l)
            {
                if (stamps[n] == stamp) continue;
                stamps[n] = stamp;
                var b = bodies[n];
                if (b == target || b.top <= Mathf.Min(eye.y, to.y)) continue;
                float near = Vector2.Dot(b.mid - from, way);
                if (Mathf.Abs(way.x * (b.mid.y - from.y) - way.y * (b.mid.x - from.x)) > b.radius || near < -b.radius || near > len + b.radius) continue;
                foreach (var s in b.solids)
                    if (Hits(s, eye, to)) return false;
            }
        }
        return true;
    }

    public static bool Hits(KitSolid s, Vector3 a, Vector3 b)
    {
        var back = Quaternion.Inverse(s.turn);
        var p = back * (a - s.at);
        var q = back * (b - s.at);
        p = new Vector3(p.x / Mathf.Max(s.size.x, 1e-3f), p.y / Mathf.Max(s.size.y, 1e-3f), p.z / Mathf.Max(s.size.z, 1e-3f));
        q = new Vector3(q.x / Mathf.Max(s.size.x, 1e-3f), q.y / Mathf.Max(s.size.y, 1e-3f), q.z / Mathf.Max(s.size.z, 1e-3f));
        var d = q - p;
        float t0 = 0f, t1 = 1f;
        bool Cut(float at, float by, float most)
        {
            if (Mathf.Abs(by) < 1e-9f) return at <= most;
            float t = (most - at) / by;
            if (by > 0f) t1 = Mathf.Min(t1, t);
            else t0 = Mathf.Max(t0, t);
            return t0 <= t1;
        }
        if (!Cut(p.y, d.y, 0.5f) || !Cut(-p.y, -d.y, 0.5f) || !Cut(p.z, d.z, 0.5f) || !Cut(-p.z, -d.z, 0.5f) || !Cut(p.x, d.x, 0.5f) || !Cut(-p.x, -d.x, 0.5f)) return false;
        if (s.shape == SolidShape.Box) return true;
        if (s.shape is SolidShape.Prism or SolidShape.Pyramid or SolidShape.Thatch or SolidShape.Cone or SolidShape.RoundThatch)
        {
            if (!Cut(p.x + 0.5f * p.y, d.x + 0.5f * d.y, 0.25f) || !Cut(-p.x + 0.5f * p.y, -d.x + 0.5f * d.y, 0.25f)) return false;
            if (s.shape == SolidShape.Prism) return true;
            return Cut(p.z + 0.5f * p.y, d.z + 0.5f * d.y, 0.25f) && Cut(-p.z + 0.5f * p.y, -d.z + 0.5f * d.y, 0.25f);
        }
        for (int k = 0; k <= 8; k++)
            if (Within(s.shape, Vector3.Lerp(p, q, Mathf.Lerp(t0, t1, k / 8f)))) return true;
        return false;
    }

    public static float Need(float away) => Mathf.Max(SeenLeast, away * Mathf.Tan(SeenDegrees * Mathf.PI / 180f));

    public bool Sees(Vector2 at, float eye, Body b)
    {
        if (b == null || b.levels.Count == 0) return false;
        float away = Mathf.Max((b.mid - at).magnitude, 1f);
        if (away <= b.radius) return true;
        float need = Need(away);
        var from = new Vector3(at.x, eye, at.y);
        float seen = 0f;
        for (int k = b.levels.Count - 1; k >= 0 && seen + (k + 1) * Level >= need; k--)
        {
            foreach (var p in b.levels[k])
                if (Clear(from, p, b))
                {
                    seen += Level;
                    break;
                }
            if (seen >= need) return true;
        }
        return false;
    }

    View Stood(Spot spot, Vector2 at, float floor, CityStreet street = null)
    {
        var v = new View { spot = spot, at = at, street = street, eye = Mathf.Max(floor, Ground(at)) + EyeHigh };
        v.great = Sees(at, v.eye, great);
        foreach (var b in others)
            if (v.other = Sees(at, v.eye, b)) break;
        return v;
    }

    public static IEnumerable<(Vector2 at, float floor, CityStreet street)> Walk(CityStreet s, float every)
    {
        if (s.way == null) yield break;
        float left = every * 0.5f;
        var pts = s.way.points;
        for (int k = 1; k < pts.Count; k++)
        {
            var a = new Vector2(pts[k - 1].x, pts[k - 1].z);
            var b = new Vector2(pts[k].x, pts[k].z);
            float len = (b - a).magnitude;
            while (left <= len && len > 0f)
            {
                yield return (Vector2.Lerp(a, b, left / len), Mathf.Lerp(pts[k - 1].y, pts[k].y, left / len), s);
                left += every;
            }
            left -= len;
        }
    }

    public static IEnumerable<(Vector2 at, float floor, CityStreet street)> Walk(CityPlan plan)
    {
        foreach (var s in plan.streets)
            foreach (var w in Walk(s, Every))
                if (!s.island || plan.plots.Exists(q => (q.at - w.at).sqrMagnitude < AmongHouses * AmongHouses)) yield return w;
    }

    public void Look()
    {
        views.Clear();
        views.Add(Stood(Spot.Quay, plan.quayEnd, CityPlans.Freeboard));
        views.Add(Stood(Spot.Quay, plan.quay, CityPlans.Freeboard));
        views.Add(Stood(Spot.Market, plan.market, float.MinValue));
        if (plan.wall != null)
            foreach (var g in plan.wall.gates) views.Add(Stood(Spot.Gate, g.at - g.outward * (plan.wall.style.Inner + InsideGate), float.MinValue));
        foreach (var (at, floor, street) in Walk(plan)) views.Add(Stood(Spot.Street, at, floor, street));
    }

    public float Share(System.Func<View, bool> seen)
    {
        int all = 0, yes = 0;
        foreach (var v in views)
        {
            if (v.spot != Spot.Street) continue;
            all++;
            if (seen(v)) yes++;
        }
        return all == 0 ? 0f : yes / (float)all;
    }
}
