using System.Collections.Generic;
using UnityEngine;

// The crew's wall in the home village (-our-shelf, WallRests): where it stands (Stands: by the way from the dock to the fire, its front to those who pass, clear of every house, thing, way and place somebody has of their own), what it is built of (Of: four posts, three boards, pegs, a low roof of leaves), what a body meets of it (Solids), and where one stands before it (Before). Plain sums of the village's plan, the same on every machine.
public static class ShelfAtHome
{
    public const string Name = "the crew's wall";
    public const float FromTheDock = 7f, FromTheFire = 8.5f, Nearest = 3.4f, Farthest = 7.5f, Every = 0.3f, Turns = 15f, FrontRoom = 1.2f, BackRoom = 0.3f, SideRoom = 0.35f, Middle = 1.3f, Fine = 0.12f, OffAWay = 0.1f, Level = 0.3f, TallerThan = 0.3f, LowerThan = 2.7f, PostThick = 0.13f, BeforeIt = 1.35f;
    public static readonly float[] Spots = { -1.05f, 0f, 1.05f };

    public readonly struct Place
    {
        public readonly Vector3 foot;
        public readonly float turn;

        public Place(Vector3 foot, float turn) => (this.foot, this.turn) = (foot, turn);

        public Quaternion Turn => Quaternion.Euler(0f, turn, 0f);

        public Vector3 World(Vector3 own) => foot + Turn * own;

        public Vector3 Own(Vector3 world) => Quaternion.Inverse(Turn) * (world - foot);

        public Vector2 Front => HomeVillageSite.Compass(turn);

        public Vector2 Flat(float x, float z) => World(new Vector3(x, 0f, z)) is var p ? new Vector2(p.x, p.z) : default;
    }

    sealed class Taken
    {
        const float Cell = 0.2f;
        readonly HashSet<Vector2Int> cells = new();

        static Vector2Int Of(Vector2 p) => new(Mathf.FloorToInt(p.x / Cell), Mathf.FloorToInt(p.y / Cell));

        public void Add(Vector2 p) => cells.Add(Of(p));

        public bool In(Place at, float x0, float x1, float z0, float z1)
        {
            for (float x = x0; x <= x1 + 1e-3f; x += Cell * 0.7f)
                for (float z = z0; z <= z1 + 1e-3f; z += Cell * 0.7f)
                    if (cells.Contains(Of(at.Flat(x, z)))) return true;
            return false;
        }
    }

    static Vector2 Flat(Vector3 v) => new(v.x, v.z);

    static Taken Built(HomeVillagePlan plan)
    {
        var taken = new Taken();
        foreach (var (recipe, corner, turn) in HomeVillageWorks.Of(plan))
        {
            var way = Quaternion.Euler(0f, turn, 0f);
            foreach (var solid in recipe.near) Fills(taken, plan, corner, way, solid);
        }
        foreach (var post in HomePosts.All) taken.Add(HomePosts.At(plan, post));
        return taken;
    }

    static void Fills(Taken taken, HomeVillagePlan plan, Vector3 corner, Quaternion way, KitSolid solid)
    {
        solid.Bounds(out var lo, out var hi);
        float ground = plan.Ground(Flat(corner + way * ((lo + hi) * 0.5f)));
        if (corner.y + hi.y - ground < TallerThan || corner.y + lo.y - ground > LowerThan || (hi - lo).magnitude > Farthest) return;
        Vector3 across = solid.turn * Vector3.right * (solid.size.x * 0.5f), up = solid.turn * Vector3.up * (solid.size.y * 0.5f), along = solid.turn * Vector3.forward * (solid.size.z * 0.5f);
        int n = Mathf.Max(1, Mathf.CeilToInt(Mathf.Max(across.magnitude, Mathf.Max(up.magnitude, along.magnitude)) / Fine));
        for (int i = -n; i <= n; i++)
            for (int j = -1; j <= 1; j++)
            {
                float share = (float)i / n;
                foreach (var own in new[] { across * share + up * j, up * share + along * j, along * share + across * j }) Fill(taken, plan, corner + way * (solid.at + own));
            }
    }

    static void Fill(Taken taken, HomeVillagePlan plan, Vector3 p)
    {
        float over = p.y - plan.Ground(Flat(p));
        if (over > TallerThan && over < LowerThan) taken.Add(Flat(p));
    }

    static string InTheWay(HomeVillagePlan plan, Taken taken, Place at)
    {
        float x = WallRests.Half + SideRoom, front = WallRests.PostsOut + FrontRoom, low = float.MaxValue, high = float.MinValue;
        if (taken.In(at, -x, x, -BackRoom, WallRests.PostsOut + 0.12f) || taken.In(at, -Middle, Middle, WallRests.PostsOut, front)) return "something built, or somebody's place";
        for (float u = -x; u <= x + 0.01f; u += x / 6f)
            for (float z = -BackRoom; z <= front + 0.01f; z += 0.35f)
            {
                if (z > WallRests.PostsOut + 0.2f && Mathf.Abs(u) > Middle) continue;
                var p = at.Flat(u, z);
                if (Stood(plan, p, z <= WallRests.PostsOut + 0.2f) is { } what) return what;
                float g = plan.Ground(p);
                (low, high) = (Mathf.Min(low, g), Mathf.Max(high, g));
                if (g < HomePosts.DryShod) return "the sea";
            }
        return high - low < Level ? null : "a slope";
    }

    static string Stood(HomeVillagePlan plan, Vector2 p, bool wall)
    {
        foreach (var q in plan.pieces) if (q.Outside(p) < 0.4f) return q.name;
        if (wall)
            foreach (var w in plan.ways) if (w.Distance(p) < w.wide * 0.5f + OffAWay) return w.name ?? "a way";
        foreach (var h in plan.huts) if (h.Outside(p) < 0.9f) return h.name;
        foreach (var s in plan.shore) if (s.Outside(p) < 0.5f) return s.name;
        foreach (var t in plan.things) if (!t.inside && t.Past(p) < 0.3f) return "somebody's things";
        return null;
    }

    public static Place? Stands(HomeVillagePlan plan, Dictionary<string, int> tried = null)
    {
        var site = plan.site;
        var taken = Built(plan);
        float dock = site.Local(site.dockFrom).y;
        var may = new List<(float cost, Place at)>();
        for (float v = FromTheFire; v <= dock - FromTheDock; v += Every)
            for (float u = Nearest; u <= Farthest; u += Every)
                foreach (float s in new[] { -1f, 1f })
                    for (int k = -2; k <= 2; k++)
                    {
                        var flat = site.At(s * u, v);
                        may.Add((u + 0.16f * Mathf.Abs(v - (dock + FromTheFire) * 0.5f) + 0.25f * Mathf.Abs(k), new Place(new Vector3(flat.x, 0f, flat.y), site.Facing - s * 90f + k * Turns)));
                    }
        may.Sort((a, b) => a.cost.CompareTo(b.cost));
        foreach (var (_, at) in may)
        {
            if (InTheWay(plan, taken, at) is not { } what) return new Place(new Vector3(at.foot.x, plan.Ground(new Vector2(at.foot.x, at.foot.z)), at.foot.z), at.turn);
            if (tried != null) tried[what] = tried.TryGetValue(what, out int n) ? n + 1 : 1;
        }
        return null;
    }

    public static KitRecipe Of(HomeVillagePlan plan, Place at)
    {
        var r = KitRecipe.Made("plain", Name, 0f, 0f);
        r.Begin(KitPart.Post, CityLooks.Drift);
        int seed = plan.site.seed;
        float Under(float x, float z) => plan.Ground(at.Flat(x, z)) - at.foot.y;
        float half = WallRests.Half + 0.06f, back = -0.09f, front = WallRests.PostsOut;
        foreach (float s in new[] { -1f, 1f })
        {
            HomeParts.Bar(r, CityLooks.TreeBark, new Vector3(s * half, Under(s * half, back) - 0.35f, back), new Vector3(s * (half - 0.03f), WallRests.RidgeUp - 0.12f, back), PostThick);
            HomeParts.Bar(r, CityLooks.TreeBark, new Vector3(s * half, Under(s * half, front) - 0.35f, front), new Vector3(s * (half - 0.02f), WallRests.EavesUp + 0.02f, front), PostThick);
            HomeParts.Bar(r, CityLooks.Drift, new Vector3(s * half, WallRests.RidgeUp - 0.16f, back - 0.16f), new Vector3(s * half, WallRests.EavesUp - 0.02f, front + 0.2f), 0.075f);
            foreach (float up in WallRests.Boards) HomeParts.Bar(r, CityLooks.Drift, new Vector3(s * (half - 0.02f), up - WallRests.Thick - 0.03f, back), new Vector3(s * (half - 0.02f), up - WallRests.Thick - 0.03f, WallRests.Deep + 0.06f), 0.05f);
            HomeParts.Bar(r, CityLooks.Rope, new Vector3(s * half, WallRests.EavesUp - 0.13f, front - 0.075f), new Vector3(s * half, WallRests.EavesUp - 0.01f, front + 0.075f), 0.045f);
        }
        foreach (float s in new[] { -1f, 1f })
            foreach (float up in new[] { WallRests.TorchUp + 0.12f, WallRests.TorchUp + 0.42f })
            {
                float z = front + WallRests.TorchOut, x = s * (half + 0.1f);
                HomeParts.Bar(r, CityLooks.Drift, new Vector3(s * half, up - 0.05f, front), new Vector3(x, up, z - 0.05f), 0.04f);
                HomeParts.Bar(r, CityLooks.Rope, new Vector3(x - 0.05f, up, z), new Vector3(x + 0.05f, up, z), 0.075f);
            }
        HomeParts.Bar(r, CityLooks.TreeBark, new Vector3(0f, Under(0f, back) - 0.35f, back), new Vector3(0f, WallRests.RidgeUp - 0.14f, back), PostThick * 0.9f);
        for (int k = 0; k < 7; k++)
        {
            float up = 0.3f + 0.262f * k, a = 0.012f * (HomeParts.U(seed, k, 6011) - 0.5f);
            HomeParts.Slat(r, k == 2 ? CityLooks.Drift : CityLooks.HullBleached, new Vector3(-WallRests.Half - 0.04f, up + a, -0.022f), new Vector3(WallRests.Half + 0.05f, up - a, -0.022f), 0.235f, 0.03f, Vector3.back);
        }
        for (int k = 0; k < WallRests.Boards.Length; k++)
            foreach (float z in new[] { 0.095f, 0.275f })
                HomeParts.Slat(r, (k + (z > 0.2f ? 1 : 0)) % 3 == 1 ? CityLooks.HullBleached : CityLooks.Drift, new Vector3(-WallRests.Half - 0.07f + 0.05f * HomeParts.U(seed, k, 6013), WallRests.Boards[k] - WallRests.Thick * 0.5f, z), new Vector3(WallRests.Half + 0.07f, WallRests.Boards[k] - WallRests.Thick * 0.5f, z), 0.172f, WallRests.Thick, Vector3.up);
        HomeParts.Slat(r, CityLooks.DarkWood, new Vector3(-WallRests.Half, WallRests.PegsUp, 0.005f), new Vector3(WallRests.Half, WallRests.PegsUp, 0.005f), 0.09f, 0.03f, Vector3.back);
        for (int k = 0; k < WallRests.Pegs; k++)
        {
            float x = WallRests.PegAt(k);
            HomeParts.Bar(r, CityLooks.HullBleached, new Vector3(x, WallRests.PegsUp - 0.01f, 0f), new Vector3(x + 0.01f * (HomeParts.U(seed, k, 6015) - 0.5f), WallRests.PegsUp + 0.035f, WallRests.PegOut + 0.02f), 0.026f);
        }
        HomeParts.Bar(r, CityLooks.Drift, new Vector3(-half - 0.2f, WallRests.RidgeUp - 0.09f, back), new Vector3(half + 0.2f, WallRests.RidgeUp - 0.07f, back), 0.085f);
        HomeParts.Bar(r, CityLooks.Drift, new Vector3(-half - 0.18f, WallRests.EavesUp + 0.06f, front), new Vector3(half + 0.2f, WallRests.EavesUp + 0.05f, front), 0.08f);
        Roof(r, half, back, front, seed);
        return r;
    }

    static void Roof(KitRecipe r, float half, float back, float front, int seed)
    {
        const int courses = 4, bundles = 34;
        float from = -half - 0.34f, wide = (half + 0.34f) * 2f / bundles;
        Vector3 low = new(0f, WallRests.EavesUp + 0.07f, front + 0.34f), high = new(0f, WallRests.RidgeUp + 0.12f, back - 0.2f);
        for (int c = 0; c < courses; c++)
            for (int k = 0; k < bundles; k++)
            {
                float U(int salt) => HomeParts.U(seed, c * 64 + k, salt);
                float t0 = c / (float)courses - 0.05f * U(6017), t1 = Mathf.Min(1.02f, (c + 1.5f) / courses);
                var x = Vector3.right * (from + wide * (k + 0.5f + 0.3f * (U(6018) - 0.5f)));
                HomeParts.Bar(r, U(6020) < 0.24f ? CityLooks.HomeThatch : CityLooks.HomeStraw, x + Vector3.Lerp(low, high, t0) + Vector3.up * (0.055f + 0.02f * U(6019)), x * (1f + 0.004f * (U(6021) - 0.5f)) + Vector3.Lerp(low, high, t1), wide * (1.05f + 0.25f * U(6022)));
            }
        HomeParts.Bar(r, CityLooks.HomeStraw, high + Vector3.right * from, high - Vector3.right * from, 0.15f);
        foreach (float s in new[] { -0.8f, -0.4f, 0f, 0.4f, 0.8f }) HomeParts.Bar(r, CityLooks.Rope, high + new Vector3(s * half, 0.085f, 0.1f), high + new Vector3(s * half + 0.02f, 0.02f, -0.1f), 0.03f);
        foreach (float s in new[] { -0.72f, 0f, 0.72f }) r.canopies.Add(new KitCanopy(new Vector3(s * WallRests.Half, WallRests.EavesUp + 0.2f, 0.3f), 0.95f));
    }

    public static List<PlaceSolids.Box> Solids(Place at)
    {
        var all = new List<PlaceSolids.Box>();
        void Box(string what, Vector3 middle, Vector3 size, bool overhead = false) => all.Add(new PlaceSolids.Box(what, at.World(middle), size, at.Turn, overhead));
        float wide = WallRests.Long + 0.3f;
        Box("The crew's wall, solid", new Vector3(0f, 1.1f, -0.06f), new Vector3(wide, 2.4f, 0.14f));
        Box("The crew's boards, solid", new Vector3(0f, 0.92f, WallRests.Deep * 0.5f), new Vector3(wide, 0.9f, WallRests.Deep));
        foreach (float s in new[] { -1f, 1f }) Box("The crew's wall, a post, solid", new Vector3(s * (WallRests.Half + 0.06f), 1f, WallRests.PostsOut), new Vector3(PostThick, 2.4f, PostThick));
        Box("The crew's wall, its roof", new Vector3(0f, WallRests.EavesUp + 0.22f, 0.25f), new Vector3(wide + 0.5f, 0.12f, 1.25f), true);
        return all;
    }

    public static Vector2 Before(Place at, int spot) => at.Flat(Spots[spot], WallRests.PostsOut + BeforeIt - 0.62f);

    public static Vector2 DogLies(Place at) => at.Flat(0.55f, 0.72f);
}
