using System.Collections.Generic;
using UnityEngine;

// Where an island's palms stand and each palm's own numbers (B97), from the island's plan and the world's seed (D2): palms grow in groves with gaps between, the old ones tall in the middle and the young ones round the edges, and a few alone; on the coast they lean to the sea. Each has its height, its lean and which way, its crown's reach and its clusters of coconuts, and the nearest of PalmPlan's shapes to draw it with today (shape, size and turn). None in the water, on rock or steep ground, in the village or its way to the dock, on the hill path or by the shrine. Plain arithmetic for the island's worker thread; Islands draws them and lays their shade.
public static class PalmGroves
{
    public const int Most = 240, Tries = 8, Bearings = 360;
    public const float GroveCell = 30f, Shortest = 2.2f, Tallest = 13f, CoastFrom = 4f, CoastTo = 34f, Dry = 1.25f, Steepest = 0.55f, MostRock = 0.3f, Sink = 0.15f;
    public const float BearsFrom = 5f, ApartBase = 1.6f, ApartPerHeight = 0.25f, VillageClear = 1.25f, DockWay = 60f, DockWide = 5f, PathClear = 1.5f, TopClear = 3f, WashUpClear = 2f, AboveSea = 1f;

    public struct Palm
    {
        public Vector3 at;
        public float height, lean, leanTurn, crown, coastal;
        public int coconuts, grove, number;
        public int shape;
        public float size, turn;

        public Vector2 Foot => new Vector2(at.x, at.z);
        public Vector2 LeanWay => new Vector2(Mathf.Sin(leanTurn * Mathf.Deg2Rad), Mathf.Cos(leanTurn * Mathf.Deg2Rad));
        public Vector2 Crown => Foot + LeanWay * lean;
    }

    public struct Grove
    {
        public Vector2 centre;
        public float reach, age;
        public int want, key;
        public float order;
    }

    public static bool CanStand(IslandPlan plan, Vector2 xz, out float h, out float ashore)
    {
        h = plan.Shape(xz, out _, out float rock, out ashore);
        if (h < Dry || ashore < CoastFrom || rock > MostRock) return false;
        if (InTheWay(plan, xz)) return false;
        float dx = plan.Height(xz + new Vector2(1.5f, 0f)) - plan.Height(xz - new Vector2(1.5f, 0f));
        float dz = plan.Height(xz + new Vector2(0f, 1.5f)) - plan.Height(xz - new Vector2(0f, 1.5f));
        return Mathf.Sqrt(dx * dx + dz * dz) / 3f <= Steepest;
    }

    public static bool InTheWay(IslandPlan plan, Vector2 xz)
    {
        if (plan.laid != null && plan.laid.Bare(xz - plan.centre)) return true;
        if (plan.villageRound > 0f)
        {
            var v = xz - plan.village;
            float along = Vector2.Dot(v, plan.villageWay);
            if (v.magnitude < plan.villageRound * VillageClear) return true;
            if (along > 0f && along < DockWay && (v - plan.villageWay * along).magnitude < DockWide) return true;
            if (IslandPlan.VillageStandsOn != null && IslandPlan.VillageStandsOn(plan, xz)) return true;
        }
        if (plan.path != null && (plan.path.From(xz) < HillPath.Flat + PathClear || (xz - plan.path.Top).magnitude < HillPath.Pad * TopClear)) return true;
        return false;
    }

    public static List<Grove> Groves(IslandPlan plan)
    {
        var groves = new List<Grove>();
        if (plan.palms <= 0f) return groves;
        float reach = plan.AnchorHalf - 60f;
        var anchor = plan.Anchor;
        int cells = Mathf.CeilToInt(reach * 2f / GroveCell);
        var kept = new HashSet<int>();
        var all = new List<Laying.Cell>(Laying.Cells(plan, reach, cells, GroveCell));
        var found = new Grove?[all.Count];
        var keptBy = new bool[all.Count];
        GridRows.Each(all.Count, k =>
        {
            int cx = all[k].x, cz = all[k].z, index = all[k].index;
            var xz = anchor + new Vector2(-reach + (cx + U(plan, index, 1)) * GroveCell, -reach + (cz + U(plan, index, 2)) * GroveCell);
            if (!CanStand(plan, xz, out float h, out _)) return;
            float low = Mathf.Lerp(0.8f, 0.15f, Mathf.Clamp01((h - 2f) / 9f));
            float roll = U(plan, index, 3);
            bool grove = roll < Mathf.Clamp01(low * plan.palms);
            bool alone = !grove && roll < Mathf.Clamp01(low * plan.palms) + 0.3f * Mathf.Min(plan.palms, 1f);
            if (!grove && !alone) return;
            float spread = grove ? Mathf.Lerp(6f, 15f, U(plan, index, 4)) : 3f;
            float fill = Mathf.Lerp(0.45f, 1f, U(plan, index, 5)) * Mathf.Lerp(0.6f, 1f, Mathf.Min(plan.palms, 1f));
            int want = grove ? Mathf.Max(3, Mathf.RoundToInt(spread * spread * Mathf.PI / 17f * fill)) : 1 + (U(plan, index, 6) < 0.35f ? 1 : 0);
            found[k] = new Grove { centre = xz, reach = spread, age = U(plan, index, 7), want = want, key = index, order = U(plan, index, 8) };
            keptBy[k] = plan.Grown != null && plan.Grown.KeptBy(xz) != null;
        });
        for (int k = 0; k < all.Count; k++)
        {
            if (!found[k].HasValue) continue;
            groves.Add(found[k].Value);
            if (keptBy[k]) kept.Add(found[k].Value.key);
        }
        groves.Sort((a, b) =>
        {
            bool ka = kept.Contains(a.key), kb = kept.Contains(b.key);
            if (ka != kb) return ka ? -1 : 1;
            return a.order != b.order ? a.order.CompareTo(b.order) : a.key.CompareTo(b.key);
        });
        return groves;
    }

    public static List<Palm> Place(IslandPlan plan, int worldSeed)
    {
        if (plan.laid?.Palms(worldSeed) is { } planted) return new List<Palm>(planted);
        if (plan.cay != null) return OnTheCay(plan, worldSeed);
        return Combed(plan, worldSeed, plan.Grown == null || !plan.Finished || plan.Original != plan ? Stood(plan, worldSeed) : new List<Palm>(HomesPalms.Of(plan, worldSeed)));
    }

    static List<Palm> Combed(IslandPlan plan, int worldSeed, List<Palm> palms)
    {
        if (!WindPruned.On || plan.wind.sqrMagnitude < 1e-6f) return palms;
        float lee = Mathf.Atan2(-plan.wind.x, -plan.wind.y) * Mathf.Rad2Deg;
        for (int k = 0; k < palms.Count; k++)
        {
            var palm = palms[k];
            float blown = WindPruned.Blown(p => plan.Height(plan.centre + p), palm.Foot, plan.wind);
            if (blown <= WindPruned.Unfelt) continue;
            palm.leanTurn = Mathf.Repeat(Mathf.LerpAngle(palm.leanTurn, lee, 0.85f * PlantFields.Step(WindPruned.Unfelt, 0.45f, blown)), 360f);
            Drawn(ref palm, worldSeed);
            palms[k] = palm;
        }
        return palms;
    }

    internal static List<Palm> Stood(IslandPlan plan, int worldSeed)
    {
        var at = new List<Vector2>();
        var palms = Lay(plan, worldSeed, at);
        if (plan.Grown == null) return palms;
        var today = new List<Vector2>();
        int count = Lay(plan.Grown.old, worldSeed, today).Count;
        var numbers = new Dictionary<Vector2, int>();
        for (int k = 0; k < today.Count; k++) numbers[today[k]] = k;
        for (int k = 0; k < palms.Count; k++)
        {
            var palm = palms[k];
            palm.number = numbers.TryGetValue(at[k], out int number) ? number : count++;
            palms[k] = palm;
        }
        return palms;
    }

    static List<Palm> OnTheCay(IslandPlan plan, int worldSeed)
    {
        var palms = new List<Palm>();
        for (int k = 0; k < CayPlan.Trees.Length; k++)
        {
            var tree = CayPlan.Trees[k];
            var foot = plan.cay.Local(new Vector2(tree.side, tree.ahead));
            var palm = Make(plan, worldSeed, k, foot, plan.Height(plan.centre + foot), CoastFrom, tree.height, Mathf.Clamp01(tree.height / Tallest), 0);
            palm.leanTurn = plan.cay.Bearing(tree.swing);
            palm.lean = tree.height * Mathf.Lerp(0.2f, 0.36f, V(plan, k, 6));
            palm.number = k;
            Drawn(ref palm, worldSeed);
            palms.Add(palm);
        }
        return palms;
    }

    static List<Palm> Lay(IslandPlan plan, int worldSeed, List<Vector2> at)
    {
        var palms = new List<Palm>();
        var near = new Dictionary<long, List<int>>();
        var landings = new Vector2?[Bearings];
        var looked = new bool[Bearings];
        GridRows.Each(Bearings, b => landings[b] = Landing(plan, b));
        for (int b = 0; b < Bearings; b++) looked[b] = true;
        int most = MostOf(plan);
        var groves = Groves(plan);
        var tried = new Tried[groves.Count][];
        void Try(int g)
        {
            var grove = groves[g];
            var these = tried[g] = new Tried[grove.want * Tries];
            for (int t = 0; t < these.Length; t++)
            {
                int salt = grove.key * 64 + t;
                float r = grove.reach * Mathf.Sqrt(V(plan, salt, 1)), a = V(plan, salt, 2) * Mathf.PI * 2f;
                var xz = grove.centre + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * r;
                bool stands = CanStand(plan, xz, out float h, out float ashore) && !ByALanding(plan, xz - plan.Anchor, landings, looked);
                var tr = new Tried { stands = stands };
                if (stands)
                {
                    float edge = grove.reach > 0f ? r / grove.reach : 0f;
                    float age = 1f / (1f + Mathf.Exp(-5f * (grove.age * 0.6f + 0.2f + (V(plan, salt, 3) - 0.5f) * 0.8f - 0.3f * edge * edge - 0.35f)));
                    float height = Mathf.Lerp(Shortest, Tallest, age);
                    tr.height = height;
                    tr.h = h;
                    tr.ashore = ashore;
                    tr.age = age;
                    tr.salt = salt;
                    tr.grove = g;
                    tr.xz = xz;
                }
                these[t] = tr;
            }
        }
        var stood = new List<Tried>();
        for (int g = 0; g < groves.Count && palms.Count < most; g++)
        {
            if (g % TriedAtOnce == 0) GridRows.Each(Mathf.Min(TriedAtOnce, groves.Count - g), k => Try(g + k));
            var grove = groves[g];
            int made = 0;
            for (int t = 0; t < grove.want * Tries && made < grove.want && palms.Count < most; t++)
            {
                var tr = tried[g][t];
                if (!tr.stands) continue;
                var xz = tr.xz;
                var foot = xz - plan.centre;
                if (!Apart(palms, near, foot, tr.height)) continue;
                var palm = new Palm { at = new Vector3(foot.x, 0f, foot.y), height = tr.height };
                stood.Add(tr);
                Cell(near, palm.Foot).Add(palms.Count);
                palms.Add(palm);
                at.Add(xz);
                made++;
            }
        }
        var whole = new Palm[palms.Count];
        GridRows.Each(whole.Length, k =>
        {
            var tr = stood[k];
            whole[k] = Make(plan, worldSeed, tr.salt, tr.xz - plan.centre, tr.h, tr.ashore, tr.height, tr.age, tr.grove);
            whole[k].number = k;
        });
        return new List<Palm>(whole);
    }

    const int TriedAtOnce = 64;

    public static bool ByALanding(IslandPlan plan, Vector2 foot, Vector2?[] landings, bool[] looked)
    {
        float d = foot.magnitude;
        if (d < 1e-3f) return false;
        float at = Mathf.Repeat(Mathf.Atan2(foot.x, foot.y), Mathf.PI * 2f) / (Mathf.PI * 2f) * Bearings;
        float wide = (d > WashUpClear ? Mathf.Asin(WashUpClear / d) : Mathf.PI) / (Mathf.PI * 2f) * Bearings;
        int from = Mathf.FloorToInt(at - wide), to = Mathf.CeilToInt(at + wide);
        for (int k = from; k <= to; k++)
        {
            int b = ((k % Bearings) + Bearings) % Bearings;
            if (!looked[b])
            {
                looked[b] = true;
                landings[b] = Landing(plan, b);
            }
            if (landings[b].HasValue && (landings[b].Value - foot).sqrMagnitude < WashUpClear * WashUpClear) return true;
        }
        return false;
    }

    public static int MostOf(IslandPlan plan) => Laying.Most(plan, Most);

    public static Vector2? Landing(IslandPlan plan, int bearing)
    {
        float a = bearing * 2f * Mathf.PI / Bearings;
        var way = new Vector2(Mathf.Sin(a), Mathf.Cos(a));
        var anchor = plan.Anchor;
        bool Land(float d) => plan.Height(anchor + way * d) >= AboveSea;
        float r = Laying.Inward(plan.RaysFrom, plan.RaysBeyond, Land);
        if (r <= 0f) return null;
        return way * r;
    }

    public static float Apart(float a, float b) => ApartBase + ApartPerHeight * (a + b) * 0.5f;

    struct Tried
    {
        public Vector2 xz;
        public float h, ashore, height, age;
        public int salt, grove;
        public bool stands;
    }

    public static readonly float ApartMost = Apart(Tallest, Tallest);

    static long Key(int i, int j) => ((long)i << 32) ^ (uint)j;

    static List<int> Cell(Dictionary<long, List<int>> near, Vector2 foot)
    {
        long key = Key(Mathf.FloorToInt(foot.x / ApartMost), Mathf.FloorToInt(foot.y / ApartMost));
        if (!near.TryGetValue(key, out var list)) near[key] = list = new List<int>();
        return list;
    }

    static bool Apart(List<Palm> palms, Dictionary<long, List<int>> near, Vector2 foot, float height)
    {
        int ci = Mathf.FloorToInt(foot.x / ApartMost), cj = Mathf.FloorToInt(foot.y / ApartMost);
        for (int dj = -1; dj <= 1; dj++)
            for (int di = -1; di <= 1; di++)
            {
                if (!near.TryGetValue(Key(ci + di, cj + dj), out var list)) continue;
                foreach (int k in list)
                {
                    var p = palms[k];
                    float d = Apart(p.height, height);
                    if ((p.Foot - foot).sqrMagnitude < d * d) return false;
                }
            }
        return true;
    }

    static Palm Make(IslandPlan plan, int worldSeed, int salt, Vector2 foot, float h, float ashore, float height, float age, int grove)
    {
        var xz = plan.centre + foot;
        float coastal = 1f - Mathf.Clamp01((ashore - CoastFrom) / (CoastTo - CoastFrom));
        var sea = Seaward(plan, xz);
        float swing = (V(plan, salt, 4) - 0.5f) * 70f * Mathf.Deg2Rad;
        var toSea = new Vector2(sea.x * Mathf.Cos(swing) - sea.y * Mathf.Sin(swing), sea.x * Mathf.Sin(swing) + sea.y * Mathf.Cos(swing));
        float any = V(plan, salt, 5) * Mathf.PI * 2f;
        var way = toSea * (coastal * 1.6f) + new Vector2(Mathf.Sin(any), Mathf.Cos(any)) * (1f - coastal);
        if (way.sqrMagnitude < 1e-6f) way = new Vector2(Mathf.Sin(any), Mathf.Cos(any));
        float leanTurn = Mathf.Repeat(Mathf.Atan2(way.x, way.y) * Mathf.Rad2Deg, 360f);
        float young = Mathf.Clamp01((height - Shortest) / 3f);
        float share = (Mathf.Lerp(0.04f, 0.14f, V(plan, salt, 6)) + coastal * Mathf.Lerp(0.08f, 0.22f, V(plan, salt, 7)) + age * 0.04f) * Mathf.Lerp(0.5f, 1f, young);
        float crown = Mathf.Max(PalmPlan.CrownReach(height) * Mathf.Lerp(0.82f, 1.18f, V(plan, salt, 8)), 2f);
        int coconuts = height < BearsFrom ? 0 : Mathf.Min(4, 1 + Mathf.FloorToInt(V(plan, salt, 9) * (age > 0.85f ? 2.5f : 4f)));
        var palm = new Palm
        {
            at = new Vector3(foot.x, h - Sink, foot.y),
            height = height,
            lean = height * share,
            leanTurn = leanTurn,
            crown = crown,
            coastal = coastal,
            coconuts = coconuts,
            grove = grove,
        };
        Drawn(ref palm, worldSeed);
        return palm;
    }

    public static Vector2 Seaward(IslandPlan plan, Vector2 xz)
    {
        const float d = 2f;
        plan.Shape(xz + new Vector2(d, 0f), out _, out _, out float e);
        plan.Shape(xz - new Vector2(d, 0f), out _, out _, out float w);
        plan.Shape(xz + new Vector2(0f, d), out _, out _, out float n);
        plan.Shape(xz - new Vector2(0f, d), out _, out _, out float s);
        var down = new Vector2(w - e, s - n);
        if (down.sqrMagnitude < 1e-6f) down = new Vector2(plan.Height(xz - new Vector2(d, 0f)) - plan.Height(xz + new Vector2(d, 0f)), plan.Height(xz - new Vector2(0f, d)) - plan.Height(xz + new Vector2(0f, d)));
        if (down.sqrMagnitude < 1e-6f) down = xz - plan.centre;
        return down.sqrMagnitude > 1e-6f ? down.normalized : Vector2.up;
    }

    public static float LeanShare(int worldSeed, int shape) => PalmPlan.Lean(PalmPlan.Seed(worldSeed, shape), 1f);

    public static Palm Barren(Vector3 at, float height, float lean, float leanTurn, float coastal, int number, int worldSeed)
    {
        var palm = new Palm { at = at, height = height, lean = lean, leanTurn = Mathf.Repeat(leanTurn, 360f), coastal = coastal, crown = Mathf.Max(PalmPlan.CrownReach(height), 2f), number = number };
        Drawn(ref palm, worldSeed);
        return palm;
    }

    static void Drawn(ref Palm p, int worldSeed)
    {
        float want = p.height > 0f ? p.lean / p.height : 0f, best = float.MaxValue;
        for (int s = 0; s < PalmPlan.Shapes; s++)
        {
            float cost = Mathf.Abs(LeanShare(worldSeed, s) - want) / 0.3f + Mathf.Abs(Mathf.Log(p.height / PalmPlan.Height(s))) * 0.5f;
            if (cost < best)
            {
                best = cost;
                p.shape = s;
            }
        }
        p.size = p.height / PalmPlan.Height(p.shape);
        var mesh = PalmPlan.LeanWay(PalmPlan.Seed(worldSeed, p.shape));
        float meshTurn = Mathf.Atan2(mesh.x, mesh.z) * Mathf.Rad2Deg;
        p.turn = Mathf.Repeat(p.leanTurn - meshTurn, 360f);
    }

    public static PalmPlan.Standing Stands(Palm p) => new PalmPlan.Standing
    {
        foot = p.Foot,
        crown = p.Crown,
        footReach = PalmPlan.FootReach * Mathf.Clamp(p.height / 7.5f, 0.6f, 1.4f),
        crownReach = p.crown,
    };

    public static List<PalmPlan.Standing> Shade(List<Palm> palms)
    {
        var standing = new List<PalmPlan.Standing>(palms.Count);
        foreach (var p in palms) standing.Add(Stands(p));
        return standing;
    }

    static float U(IslandPlan plan, int index, int salt) => Seeded.Unit(plan.seed * 41 + salt * 7919, 2600000 + index);

    static float V(IslandPlan plan, int index, int salt) => Seeded.Unit(plan.seed * 43 + salt * 104729, 3100000 + index);
}
