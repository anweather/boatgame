using System.Collections.Generic;
using UnityEngine;

// A great city's hinterland (C95, the user: "The rest of the island exists to support the city. People wouldn't build a city on an island without any supporting industry"): the island's land outside the city on a Step grid, given its uses by the city's kind (HinterlandShares) and what the island's biome can give (fields only where the biome is farmed, woods only where it grows trees), filled outward from the city by the walk over land, ragged by a broad noise (RingRag), the nearest first in the order a city needs them (Thunen's rings: gardens, then fields, pasture and woods), a quarry or a mine on the highest rough ground and the kind's own ground (the salt pans, the kelp wrack, the bird cliffs, the cap fields) where it lies; then its villages, farmsteads and fishing hamlets, spread by the farthest first, and the roads from the city's gates to them (roads to the villages, paths to the rest), each from the nearest gate or village it can be reached from, and a path to a village no road can reach. Laid (`Lay`, C96) when the island is settled, so the island cache keeps it: its farmland is D30's field patches held to the farmland's cells, and the ground is drawn by its use (`Looks`: each field plot its crop, the gardens in holdings of beds, the pasture the biome's grass or, where the biome's ground is not green, rye pasture), the woods grown with trees and the open uses kept clear of them.
public enum HinterlandUse
{
    City,
    Gardens,
    Farmland,
    Pasture,
    Woods,
    Quarry,
    Mine,
    Pans,
    Wrack,
    CapFields,
    BirdCliffs,
    Wild,
}

public enum HinterlandPlaceKind
{
    Village,
    Farmstead,
    Hamlet,
}

public sealed class HinterlandPlace
{
    public HinterlandPlaceKind kind;
    public Vector2 at;
    public Way road;
}

public sealed class FieldPlot
{
    public Vector2 a, b, c, d;
    public int crop;

    public bool Holds(Vector2 p) => Side(a, b, p) >= 0f && Side(b, c, p) >= 0f && Side(c, d, p) >= 0f && Side(d, a, p) >= 0f || Side(a, b, p) <= 0f && Side(b, c, p) <= 0f && Side(c, d, p) <= 0f && Side(d, a, p) <= 0f;

    static float Side(Vector2 from, Vector2 to, Vector2 p) => (to.x - from.x) * (p.y - from.y) - (to.y - from.y) * (p.x - from.x);

    public float Edge(Vector2 p) => Mathf.Min(Mathf.Min(BoneVillage.Segment(p, a, b), BoneVillage.Segment(p, b, c)), Mathf.Min(BoneVillage.Segment(p, c, d), BoneVillage.Segment(p, d, a)));

    public Vector2[] Corners => new[] { a, b, c, d };

    public static bool Overlap(FieldPlot x, FieldPlot y)
    {
        var xs = x.Corners;
        var ys = y.Corners;
        foreach (var poly in new[] { xs, ys })
            for (int k = 0; k < 4; k++)
            {
                var e = poly[(k + 1) % 4] - poly[k];
                var axis = new Vector2(-e.y, e.x);
                float xl = float.MaxValue, xh = float.MinValue, yl = float.MaxValue, yh = float.MinValue;
                foreach (var v in xs) { float d = Vector2.Dot(v, axis); xl = Mathf.Min(xl, d); xh = Mathf.Max(xh, d); }
                foreach (var v in ys) { float d = Vector2.Dot(v, axis); yl = Mathf.Min(yl, d); yh = Mathf.Max(yh, d); }
                float slack = axis.magnitude * 0.05f;
                if (xh <= yl + slack || yh <= xl + slack) return false;
            }
        return true;
    }
}

public sealed class VillageLaid
{
    public Vector2 at, along, middle;
    public float reach;
    public int layout, seed, unfirm, onRoads;
    public bool mirrored;
    public readonly List<VillageThing> parts = new();
    public readonly List<Way> ways = new();
}

public sealed class HinterlandShares
{
    public string kind, why;
    public bool settlements, ryeBeds;
    public readonly Dictionary<HinterlandUse, float> shares = new();

    public float Of(HinterlandUse use) => shares.TryGetValue(use, out var s) ? s : 0f;

    public HinterlandShares Own(bool ryeBeds, bool settlements)
    {
        this.ryeBeds = ryeBeds;
        this.settlements = settlements;
        return this;
    }
}

public sealed class Hinterland
{
    public const float Step = 8f, CityMargin = 16f, SteepestField = 0.3f, SteepestPasture = 0.5f, LowestPan = 3f, WrackFromSea = 60f, RingRag = 90f, RagScale = 110f;
    public const float VillageLand = 800000f, FarmsteadLand = 150000f, HamletLand = 600000f;
    public const float VillageFromCity = 450f, VillagesApart = 500f, FarmsteadsApart = 160f, HamletFromCity = 400f, HamletsApart = 500f, RockFromCity = 150f;

    public static readonly string[] TreeWords = { "oak", "pine", "palm", "mangrove", "bamboo", "ohia", "birch", "cedar", "fig", "willow", "tree", "thicket", "date" };

    public HinterlandShares shares;
    public int cells;
    public Vector2 origin;
    public HinterlandUse[] uses;
    public readonly Dictionary<HinterlandUse, float> areas = new();
    public readonly List<HinterlandPlace> places = new();
    public readonly List<VillageLaid> villages = new();
    public float land, city;

    public float Hinter => land - city;

    public float AreaOf(HinterlandUse use) => areas.TryGetValue(use, out var a) ? a : 0f;

    public HinterlandUse UseAt(Vector2 p)
    {
        int i = Mathf.RoundToInt((p.x - origin.x) / Step), j = Mathf.RoundToInt((p.y - origin.y) / Step);
        return i < 0 || j < 0 || i >= cells || j >= cells ? HinterlandUse.Wild : uses[j * cells + i];
    }

    public static readonly HinterlandShares[] Kinds =
    {
        Kind("chalk", "it farms sheep and apples, wheat, barley, flax and hay, and sells grain to the cities that grow none (chalk/goods.md, region.md)", (HinterlandUse.Farmland, 0.40f), (HinterlandUse.Pasture, 0.30f), (HinterlandUse.Woods, 0.12f), (HinterlandUse.Quarry, 0.02f)).Own(ryeBeds: false, settlements: true),
        Kind("bone", "its trade is the whale; its own ground gives kelp, beach rye and sea kale and its hills are bone, and it buys grain and timber where its island grows none (bone/goods.md, materials.md)", (HinterlandUse.Gardens, 0.12f), (HinterlandUse.Farmland, 0.22f), (HinterlandUse.Pasture, 0.15f), (HinterlandUse.Woods, 0.10f), (HinterlandUse.Wrack, 0.10f), (HinterlandUse.Quarry, 0.03f)).Own(ryeBeds: true, settlements: true),
        Kind("cone", "fire, stone and glass: obsidian, pumice and sulphur, short ohia wood, fern-slope gardens; grain is bought (cone/goods.md, materials.md)", (HinterlandUse.Gardens, 0.20f), (HinterlandUse.Pasture, 0.10f), (HinterlandUse.Woods, 0.20f), (HinterlandUse.Quarry, 0.05f), (HinterlandUse.Mine, 0.03f)),
        Kind("giant", "goats on the weed meadow, thicket poles, nothing cut into the back (giant/goods.md, plan.md)", (HinterlandUse.Gardens, 0.10f), (HinterlandUse.Pasture, 0.40f), (HinterlandUse.Woods, 0.08f)),
        Kind("hulks", "it floats beside its island and buys food from the ground, stone and fuel from its own island and villages (hulks/materials.md, goods.md)", (HinterlandUse.Farmland, 0.35f), (HinterlandUse.Pasture, 0.20f), (HinterlandUse.Woods, 0.15f), (HinterlandUse.Quarry, 0.03f)),
        Kind("cliff", "eggs, guano and nets from the bird cliffs, turf gardens the guano feeds, scrub; grain and timber bought (rookery/goods.md, region.md)", (HinterlandUse.BirdCliffs, 0.15f), (HinterlandUse.Gardens, 0.15f), (HinterlandUse.Pasture, 0.20f), (HinterlandUse.Quarry, 0.02f)),
        Kind("grid", "salt from the pans in the low ground, dates and goats; grain, fruit and meat come by sea (salt/goods.md, materials.md)", (HinterlandUse.Pans, 0.30f), (HinterlandUse.Gardens, 0.10f), (HinterlandUse.Pasture, 0.10f)),
        Kind("stilt", "mangrove poles, tannin bark, nipa thatch, honey and crab; nothing is farmed on the mud (stilt/goods.md, materials.md)", (HinterlandUse.Gardens, 0.15f), (HinterlandUse.Woods, 0.35f)),
        Kind("caps", "spore flour, dyes and lantern caps from the cap fields, truffle boar in the wood; the rest bought (cap/goods.md, region.md)", (HinterlandUse.CapFields, 0.30f), (HinterlandUse.Gardens, 0.10f), (HinterlandUse.Woods, 0.20f)),
    };

    static HinterlandShares Kind(string kind, string why, params (HinterlandUse use, float share)[] uses)
    {
        var s = new HinterlandShares { kind = kind, why = why };
        foreach (var (use, share) in uses) s.shares[use] = share;
        return s;
    }

    public static HinterlandShares SharesOf(string kind)
    {
        foreach (var k in Kinds)
            if (k.kind == kind) return k;
        return Kinds[0];
    }

    public static bool Farmed(Biome b) => b.fields.Length > 0;

    public static bool Wooded(Biome b)
    {
        if (b.canopy > 0f) return true;
        foreach (var g in b.growth)
            foreach (var w in TreeWords)
                if (g.Contains(w)) return true;
        return false;
    }

    public static HinterlandShares For(CityTheme theme, Biome biome)
    {
        var want = SharesOf(theme.id);
        var s = new HinterlandShares { kind = want.kind, why = want.why, settlements = want.settlements, ryeBeds = want.ryeBeds };
        foreach (var kv in want.shares) s.shares[kv.Key] = kv.Value;
        if (!Farmed(biome)) Move(s, HinterlandUse.Farmland, HinterlandUse.Gardens);
        if (!Wooded(biome)) Move(s, HinterlandUse.Woods, HinterlandUse.Pasture);
        if (theme.uncut)
        {
            Move(s, HinterlandUse.Quarry, HinterlandUse.Wild);
            Move(s, HinterlandUse.Mine, HinterlandUse.Wild);
        }
        s.shares.Remove(HinterlandUse.Wild);
        return s;
    }

    static void Move(HinterlandShares s, HinterlandUse from, HinterlandUse to)
    {
        float v = s.Of(from);
        if (v <= 0f) return;
        s.shares.Remove(from);
        s.shares[to] = s.Of(to) + v;
    }

    public static Hinterland Plan(IslandShape shape, IslandSites sites)
    {
        var plan = sites.city;
        var h = new Hinterland { shares = For(plan.theme, shape.recipe.biome) };
        float reach = shape.recipe.Reach;
        h.cells = Mathf.CeilToInt(2f * reach / Step) + 1;
        h.origin = new Vector2(-reach, -reach);
        int n = h.cells, count = n * n;
        var height = new float[count];
        var steep = new float[count];
        var ground = new IslandGround[count];
        for (int j = 0; j < n; j++)
            for (int i = 0; i < n; i++)
            {
                var p = h.At(i, j);
                height[j * n + i] = shape.Height(p);
                ground[j * n + i] = shape.GroundAt(p, Step * 0.5f, false);
            }
        for (int j = 0; j < n; j++)
            for (int i = 0; i < n; i++)
            {
                int c = j * n + i;
                float dx = (height[j * n + Mathf.Min(i + 1, n - 1)] - height[j * n + Mathf.Max(i - 1, 0)]) / (2f * Step);
                float dy = (height[Mathf.Min(j + 1, n - 1) * n + i] - height[Mathf.Max(j - 1, 0) * n + i]) / (2f * Step);
                steep[c] = Mathf.Sqrt(dx * dx + dy * dy);
            }
        h.uses = new HinterlandUse[count];
        var isLand = new bool[count];
        for (int c = 0; c < count; c++)
        {
            isLand[c] = height[c] > 0f;
            h.uses[c] = HinterlandUse.Wild;
        }
        var walk = new float[count];
        for (int c = 0; c < count; c++) walk[c] = float.MaxValue;
        var front = new Queue<int>();
        foreach (var cell in CityExtent.Cells(shape, plan))
        {
            var p = CityExtent.Centre(cell);
            int i = Mathf.RoundToInt((p.x - h.origin.x) / Step), j = Mathf.RoundToInt((p.y - h.origin.y) / Step);
            if (i < 0 || j < 0 || i >= n || j >= n) continue;
            int c = j * n + i;
            if (h.uses[c] == HinterlandUse.City) continue;
            h.uses[c] = HinterlandUse.City;
            walk[c] = 0f;
            front.Enqueue(c);
        }
        while (front.Count > 0)
        {
            int c = front.Dequeue();
            int ci = c % n, cj = c / n;
            for (int dj = -1; dj <= 1; dj++)
                for (int di = -1; di <= 1; di++)
                {
                    int i = ci + di, j = cj + dj;
                    if ((di == 0 && dj == 0) || i < 0 || j < 0 || i >= n || j >= n) continue;
                    int o = j * n + i;
                    if (!isLand[o]) continue;
                    float d = walk[c] + Step * ((di != 0 && dj != 0) ? 1.4142f : 1f);
                    if (d >= walk[o]) continue;
                    walk[o] = d;
                    front.Enqueue(o);
                }
        }
        for (int c = 0; c < count; c++)
            if (h.uses[c] != HinterlandUse.City && walk[c] < CityMargin && isLand[c]) h.uses[c] = HinterlandUse.City;
        float cellArea = Step * Step;
        int landCells = 0, cityCells = 0;
        for (int c = 0; c < count; c++)
        {
            if (isLand[c]) landCells++;
            if (h.uses[c] == HinterlandUse.City && (isLand[c] || plan.theme.afloat)) cityCells++;
        }
        h.land = landCells * cellArea;
        h.city = cityCells * cellArea;
        float hinterCells = Mathf.Max(0, landCells - (plan.theme.afloat ? 0 : cityCells));
        var near = new List<int>();
        for (int c = 0; c < count; c++)
            if (isLand[c] && h.uses[c] == HinterlandUse.Wild && walk[c] < float.MaxValue) near.Add(c);
        var rank = new Dictionary<int, float>();
        foreach (int c in near) rank[c] = walk[c] + RingRag * shape.Noise(h.At(c % n, c / n) / RagScale);
        near.Sort((a, b) => rank[a] != rank[b] ? rank[a].CompareTo(rank[b]) : a.CompareTo(b));
        int Want(HinterlandUse use) => Mathf.RoundToInt(h.shares.Of(use) * hinterCells);
        bool Free(int c) => h.uses[c] == HinterlandUse.Wild;
        bool Beach(int c) => ground[c] == IslandGround.Beach;
        bool Cliff(int c) => ground[c] == IslandGround.Cliff;
        bool Water(int c) => ground[c] == IslandGround.Lake || ground[c] == IslandGround.River;
        void Rock(HinterlandUse use, int salt)
        {
            int want = Want(use);
            if (want <= 0) return;
            int best = -1;
            float most = float.MinValue;
            foreach (int c in near)
            {
                if (!Free(c) || Beach(c) || Water(c) || walk[c] < RockFromCity) continue;
                float score = height[c] + 40f * steep[c] + 0.001f * Seeded.Plan(shape.recipe.seed, salt + c % 977);
                if (score > most)
                {
                    most = score;
                    best = c;
                }
            }
            if (best < 0) return;
            int bi = best % n, bj = best / n;
            var patch = new List<int> { best };
            var seen = new HashSet<int> { best };
            for (int q = 0; q < patch.Count && patch.Count < want * 3; q++)
                for (int dj = -1; dj <= 1; dj++)
                    for (int di = -1; di <= 1; di++)
                    {
                        int i = patch[q] % n + di, j = patch[q] / n + dj;
                        if (i < 0 || j < 0 || i >= n || j >= n) continue;
                        int c = j * n + i;
                        if (!seen.Add(c) || !Free(c) || !isLand[c] || Water(c) || Beach(c)) continue;
                        patch.Add(c);
                    }
            float Off(int c) => Step * Mathf.Sqrt((c % n - bi) * (c % n - bi) + (c / n - bj) * (c / n - bj)) + RingRag * 0.5f * shape.Noise(h.At(c % n, c / n) / RagScale + new Vector2(salt, 0f));
            patch.Sort((a, b) => Off(a) != Off(b) ? Off(a).CompareTo(Off(b)) : a.CompareTo(b));
            for (int k = 0; k < Mathf.Min(want, patch.Count); k++) h.uses[patch[k]] = use;
        }
        void Ring(HinterlandUse use, System.Func<int, bool> fits)
        {
            int want = Want(use);
            foreach (int c in near)
            {
                if (want <= 0) return;
                if (!Free(c) || Water(c) || !fits(c)) continue;
                h.uses[c] = use;
                want--;
            }
        }
        Rock(HinterlandUse.Quarry, 1100);
        Rock(HinterlandUse.Mine, 1200);
        Ring(HinterlandUse.BirdCliffs, c => Cliff(c) || steep[c] > 1f);
        Ring(HinterlandUse.Pans, c => height[c] < LowestPan && steep[c] < 0.05f);
        Ring(HinterlandUse.Wrack, c => !Cliff(c) && Shore(h, isLand, c) <= WrackFromSea);
        Ring(HinterlandUse.Gardens, c => !Beach(c) && !Cliff(c) && steep[c] <= SteepestField);
        Ring(HinterlandUse.CapFields, c => !Beach(c) && !Cliff(c) && steep[c] <= SteepestPasture);
        Ring(HinterlandUse.Farmland, c => !Beach(c) && !Cliff(c) && steep[c] <= SteepestField);
        Ring(HinterlandUse.Pasture, c => !Beach(c) && !Cliff(c) && steep[c] <= SteepestPasture);
        Ring(HinterlandUse.Woods, c => !Beach(c) && !Cliff(c));
        for (int c = 0; c < count; c++)
            if (isLand[c] || h.uses[c] == HinterlandUse.City)
            {
                if (!isLand[c] && !plan.theme.afloat) continue;
                h.areas[h.uses[c]] = h.AreaOf(h.uses[c]) + cellArea;
            }
        float hinter = hinterCells * cellArea;
        var gates = Gates(plan);
        h.Spread(HinterlandPlaceKind.Village, Mathf.Max(1, Mathf.RoundToInt(hinter / VillageLand)), VillagesApart, c => walk[c] >= VillageFromCity && walk[c] < float.MaxValue && Settled(h.uses[c]) && !Beach(c) && !Cliff(c) && steep[c] <= SteepestField, walk);
        int farmsteads = Mathf.RoundToInt((h.AreaOf(HinterlandUse.Farmland) + h.AreaOf(HinterlandUse.Pasture) + h.AreaOf(HinterlandUse.Gardens) + h.AreaOf(HinterlandUse.CapFields)) / FarmsteadLand);
        h.Spread(HinterlandPlaceKind.Farmstead, farmsteads, FarmsteadsApart, c => walk[c] >= VillageFromCity * 0.5f && walk[c] < float.MaxValue && Tilled(h.uses[c]) && steep[c] <= SteepestPasture, walk);
        h.Spread(HinterlandPlaceKind.Hamlet, Mathf.Max(1, Mathf.RoundToInt(hinter / HamletLand)), HamletsApart, c => walk[c] >= HamletFromCity && walk[c] < float.MaxValue && Beach(c), walk);
        h.Roads(shape, gates);
        return h;
    }

    static bool Settled(HinterlandUse u) => Tilled(u) || u == HinterlandUse.Woods || u == HinterlandUse.Wild || u == HinterlandUse.Wrack;

    static bool Tilled(HinterlandUse u) => u == HinterlandUse.Farmland || u == HinterlandUse.Pasture || u == HinterlandUse.Gardens || u == HinterlandUse.CapFields;

    static float Shore(Hinterland h, bool[] isLand, int c)
    {
        int n = h.cells, ci = c % n, cj = c / n, r = Mathf.CeilToInt(WrackFromSea / Step);
        float best = float.MaxValue;
        for (int j = cj - r; j <= cj + r; j++)
            for (int i = ci - r; i <= ci + r; i++)
            {
                if (i < 0 || j < 0 || i >= n || j >= n || isLand[j * n + i]) continue;
                best = Mathf.Min(best, Step * Mathf.Sqrt((i - ci) * (i - ci) + (j - cj) * (j - cj)));
            }
        return best;
    }

    public Vector2 At(int i, int j) => origin + new Vector2(i * Step, j * Step);

    public static List<Vector2> Gates(CityPlan plan)
    {
        var gates = new List<Vector2>();
        if (plan.wall != null)
            foreach (var g in plan.wall.gates) gates.Add(g.at);
        if (gates.Count > 0) return gates;
        foreach (var s in plan.streets)
            if (s.rank == RoadRank.Major && !s.island && s.way != null && s.way.points.Count > 0)
            {
                var last = s.way.points[s.way.points.Count - 1];
                gates.Add(new Vector2(last.x, last.z));
            }
        if (gates.Count == 0) gates.Add(plan.market);
        return gates;
    }

    void Spread(HinterlandPlaceKind kind, int want, float apart, System.Func<int, bool> fits, float[] walk)
    {
        var candidates = new List<int>();
        for (int c = 0; c < uses.Length; c++)
            if ((c % cells) % 2 == 0 && (c / cells) % 2 == 0 && fits(c)) candidates.Add(c);
        for (int k = 0; k < want; k++)
        {
            int best = -1;
            float most = float.MinValue;
            foreach (int c in candidates)
            {
                var p = At(c % cells, c / cells);
                float nearest = walk[c];
                bool crowded = false;
                foreach (var o in places)
                {
                    float d = (o.at - p).magnitude;
                    crowded |= d < (o.kind == kind ? apart : FarmsteadsApart);
                    if (o.kind == kind) nearest = Mathf.Min(nearest, d);
                }
                if (crowded) continue;
                if (nearest > most)
                {
                    most = nearest;
                    best = c;
                }
            }
            if (best < 0) break;
            places.Add(new HinterlandPlace { kind = kind, at = At(best % cells, best / cells) });
        }
    }

    void Roads(IslandShape shape, List<Vector2> gates)
    {
        System.Func<Vector2, float> height = shape.Height;
        var ends = new List<Vector2>(gates);
        foreach (var kind in new[] { HinterlandPlaceKind.Village, HinterlandPlaceKind.Farmstead, HinterlandPlaceKind.Hamlet })
            foreach (var place in places)
            {
                if (place.kind != kind) continue;
                var from = new List<Vector2>(ends);
                from.Sort((a, b) => (a - place.at).sqrMagnitude.CompareTo((b - place.at).sqrMagnitude));
                var wanted = kind == HinterlandPlaceKind.Village ? WayKind.Street : WayKind.Path;
                foreach (var way in wanted == WayKind.Path ? new[] { wanted } : new[] { wanted, WayKind.Path })
                {
                    foreach (var e in from)
                        if ((place.road = WayFinder.Find(height, e, place.at, way)) != null) break;
                    if (place.road != null) break;
                }
                if (kind == HinterlandPlaceKind.Village) ends.Add(place.at);
            }
    }

    public const float FieldRadius = 110f, FieldCover = 66f, GardenLong = 40f, GardenShort = 18f, Wobble = 7f, DugShare = 0.85f;

    public static readonly GroundLook RyePasture = new("rye pasture", new Color(0.55f, 0.58f, 0.33f, 1f));
    public static readonly GroundLook[] BoneBeds = { new("beach rye beds", new Color(0.60f, 0.60f, 0.38f, 1f)), new("sea kale beds", new Color(0.42f, 0.51f, 0.37f, 1f)), new("dug earth", new Color(0.42f, 0.35f, 0.26f, 1f)) };
    public static readonly GroundLook[] Beds = { new("green beds", new Color(0.34f, 0.48f, 0.22f, 1f)), new("bean rows", new Color(0.42f, 0.52f, 0.26f, 1f)), new("dug earth", new Color(0.42f, 0.35f, 0.26f, 1f)) };

    public const float VillageMargin = 22f, VillageLowest = 1.5f, VillageSteepest = 0.35f, GardenIn = 0.04f;
    public const int VillageFrom = 9700;
    public const float FarmsteadShort = BoneFarmstead.Deep * 0.5f + 2f, HamletShort = 24f, RoadFromVillage = 2f;

    public static Hinterland Lay(IslandShape shape, IslandSites sites)
    {
        var h = Plan(shape, sites);
        shape.hinterland = h;
        if (sites.city != null && sites.city.theme != null && h.shares.settlements) h.Villages(shape, sites.city);
        h.Roads(shape);
        shape.fields.Clear();
        h.Fields(shape);
        return h;
    }

    void Roads(IslandShape shape)
    {
        foreach (var place in places)
        {
            if (place.road == null) continue;
            float stop = place.kind == HinterlandPlaceKind.Farmstead ? FarmsteadShort : place.kind == HinterlandPlaceKind.Hamlet ? HamletShort : 0f;
            var pts = place.road.points;
            FromAVillage(shape, pts);
            while (stop > 0f && pts.Count > 2 && (new Vector2(pts[pts.Count - 1].x, pts[pts.Count - 1].z) - place.at).magnitude < stop) pts.RemoveAt(pts.Count - 1);
            place.road.Seal();
            place.road.laid = true;
            place.road.hinterland = true;
            shape.ways.Add(place.road);
        }
        foreach (var v in villages)
            foreach (var w in v.ways) shape.ways.Add(w);
    }

    void FromAVillage(IslandShape shape, List<Vector3> pts)
    {
        var first = new Vector2(pts[0].x, pts[0].z);
        foreach (var v in villages)
        {
            if ((v.at - first).sqrMagnitude > RoadFromVillage * RoadFromVillage) continue;
            float inside = v.reach - VillageMargin;
            while (pts.Count > 2 && (new Vector2(pts[0].x, pts[0].z) - v.middle).magnitude < inside) pts.RemoveAt(0);
            var from = new Vector2(pts[0].x, pts[0].z);
            var join = v.at;
            float best = float.MaxValue;
            foreach (var w in v.ways)
                for (int i = 1; i < w.points.Count; i++)
                {
                    var a = new Vector2(w.points[i - 1].x, w.points[i - 1].z);
                    var ab = new Vector2(w.points[i].x, w.points[i].z) - a;
                    float t = ab.sqrMagnitude > 1e-6f ? Mathf.Clamp01(Vector2.Dot(from - a, ab) / ab.sqrMagnitude) : 0f;
                    var q = a + ab * t;
                    if ((q - from).sqrMagnitude < best)
                    {
                        best = (q - from).sqrMagnitude;
                        join = q;
                    }
                }
            pts.Insert(0, new Vector3(join.x, shape.Height(join), join.y));
            return;
        }
    }

    void Villages(IslandShape shape, CityPlan plan)
    {
        System.Func<Vector2, float> height = shape.Height;
        foreach (var place in places)
        {
            if (place.kind != HinterlandPlaceKind.Village) continue;
            int seed = Mathf.FloorToInt(Seeded.Unit(VillageFrom, Mathf.RoundToInt(place.at.x * 4f), Mathf.RoundToInt(place.at.y * 4f)) * 1e6f);
            int layout = Mathf.FloorToInt(Seeded.Unit(seed, 1) * BoneVillage.Layouts) % BoneVillage.Layouts;
            bool mirrored = Seeded.Unit(seed, 2) < 0.5f;
            var along = Arriving(place);
            VillageLaid best = null;
            int most = -1;
            for (int k = 0; k < BoneVillage.Layouts * 2 && most < int.MaxValue; k++)
            {
                int tryLayout = (layout + k / 2) % BoneVillage.Layouts;
                bool tryHand = k % 2 == 0 ? mirrored : !mirrored;
                foreach (float turn in new[] { 0f, 30f, -30f, 60f, -60f, 90f, -90f, 135f, -135f, 180f })
                {
                    float a = turn * Mathf.Deg2Rad;
                    var dir = new Vector2(along.x * Mathf.Cos(a) - along.y * Mathf.Sin(a), along.x * Mathf.Sin(a) + along.y * Mathf.Cos(a));
                    var v = Village(shape, plan, place, seed, tryLayout, tryHand, dir, out int good, out bool whole);
                    if (whole)
                    {
                        best = v;
                        most = int.MaxValue;
                        break;
                    }
                    if (good > most)
                    {
                        most = good;
                        best = v;
                    }
                }
            }
            if (best == null) continue;
            best.unfirm = best.parts.RemoveAll(p => p.piece is VillagePiece.House or VillagePiece.Hut && !Firm(shape, p.at));
            best.onRoads = best.parts.RemoveAll(p => OnARoad(p.at, Mathf.Max(p.frontage, p.depth) * 0.5f, place.at));
            villages.Add(best);
        }
    }

    static Vector2 Arriving(HinterlandPlace place)
    {
        var pts = place.road?.points;
        if (pts != null && pts.Count >= 2)
        {
            var end = new Vector2(pts[pts.Count - 1].x, pts[pts.Count - 1].z);
            for (int i = pts.Count - 2; i >= 0; i--)
            {
                var p = new Vector2(pts[i].x, pts[i].z);
                if ((p - end).sqrMagnitude > 64f) return (end - p).normalized;
            }
        }
        return place.at.sqrMagnitude > 1e-6f ? place.at.normalized : Vector2.up;
    }

    static bool Firm(IslandShape shape, Vector2 p)
    {
        float h = shape.Height(p);
        if (h < VillageLowest) return false;
        float gx = shape.Height(p + new Vector2(2f, 0f)) - shape.Height(p - new Vector2(2f, 0f));
        float gz = shape.Height(p + new Vector2(0f, 2f)) - shape.Height(p - new Vector2(0f, 2f));
        return Mathf.Sqrt(gx * gx + gz * gz) / 4f <= VillageSteepest;
    }

    VillageLaid Village(IslandShape shape, CityPlan plan, HinterlandPlace place, int seed, int layout, bool mirrored, Vector2 dir, out int good, out bool whole)
    {
        var side = new Vector2(dir.y, -dir.x) * (mirrored ? -1f : 1f);
        Vector2 World(Vector2 local) => place.at + side * local.x + dir * local.y;
        Vector2 Turned(Vector2 local) => (side * local.x + dir * local.y).normalized;
        var wind = plan.wind.sqrMagnitude > 1e-6f ? plan.wind.normalized : Vector2.up;
        var windLocal = new Vector2(Vector2.Dot(wind, side), Vector2.Dot(wind, dir));
        var vp = BoneVillage.Plan(layout, seed, windLocal);
        var v = new VillageLaid { at = place.at, along = dir, layout = layout, seed = seed, mirrored = mirrored };
        good = 0;
        int bad = 0;
        var lo = new Vector2(float.MaxValue, float.MaxValue);
        var hi = new Vector2(float.MinValue, float.MinValue);
        foreach (var p in vp.parts)
        {
            var w = new VillageThing { piece = p.piece, at = World(p.at), front = Turned(p.front), frontage = p.frontage, depth = p.depth, form = p.form, thing = p.thing };
            v.parts.Add(w);
            bool home = w.piece is VillagePiece.House or VillagePiece.Hut;
            if ((!home || Firm(shape, w.at)) && !OnARoad(w.at, Mathf.Max(w.frontage, w.depth) * 0.5f, place.at)) good += home ? 3 : 1;
            else bad++;
            lo = Vector2.Min(lo, w.at);
            hi = Vector2.Max(hi, w.at);
        }
        foreach (var st in vp.streets)
        {
            var line = new List<Vector2>();
            bool firm = true;
            foreach (var q in st.points)
            {
                var p = World(q);
                line.Add(p);
                firm &= shape.Height(p) > VillageLowest;
            }
            var way = WayFinder.Along(shape.Height, line, st.spine ? WayKind.Street : WayKind.Path);
            way.laid = true;
            way.hinterland = true;
            v.ways.Add(way);
            if (firm) good += 2;
            else bad++;
        }
        whole = bad == 0;
        v.middle = (lo + hi) * 0.5f;
        v.reach = (hi - lo).magnitude * 0.5f + VillageMargin;
        return v;
    }

    bool OnARoad(Vector2 p, float reach, Vector2 village)
    {
        foreach (var place in places)
        {
            var pts = place.road?.points;
            if (pts == null || (new Vector2(pts[0].x, pts[0].z) - village).sqrMagnitude < RoadFromVillage * RoadFromVillage) continue;
            for (int i = 1; i < pts.Count; i++)
                if (BoneVillage.Segment(p, new Vector2(pts[i - 1].x, pts[i - 1].z), new Vector2(pts[i].x, pts[i].z)) < place.road.halfWidth + reach + 0.5f) return true;
        }
        return false;
    }

    public bool InAVillage(Vector2 p)
    {
        foreach (var v in villages)
            if ((p - v.middle).sqrMagnitude < v.reach * v.reach) return true;
        return false;
    }

    void Fields(IslandShape shape)
    {
        int seed = shape.recipe.seed;
        var patches = new List<FieldPatch>();
        for (int c = 0; c < uses.Length; c++)
        {
            if (uses[c] != HinterlandUse.Farmland) continue;
            var p = At(c % cells, c / cells);
            if (InAVillage(p)) continue;
            bool held = false;
            foreach (var f in patches)
                if ((f.at - p).sqrMagnitude < FieldCover * FieldCover)
                {
                    held = true;
                    break;
                }
            if (held) continue;
            int k = patches.Count;
            patches.Add(new FieldPatch { at = p, radius = FieldRadius, turn = Seeded.Plan(seed, 1300 + k) * Mathf.PI, seed = seed + 1301 + k * 7919, plotLong = Mathf.Lerp(34f, 64f, Seeded.Plan(seed, 1400 + k)), only = this });
        }
        plots.Clear();
        var near = new Dictionary<long, List<int>>();
        foreach (var f in patches)
        {
            float reach = f.radius * 1.35f;
            int rows = Mathf.CeilToInt(reach / f.plotShort);
            for (int row = -rows; row <= rows; row++)
            {
                var first = f.Cell(f.at + Turned(f, new Vector2(0f, (row + 0.5f) * f.plotShort)));
                int columns = Mathf.CeilToInt((reach * 1.3f) / first.width);
                for (int column = -columns; column <= columns; column++)
                {
                    var cell = new FieldPatch.PlotCell(row, column, first.width, first.slant, 0f, 0f);
                    int crop = (int)(float)(Seeded.Grain(f.seed, column * 31 + 7, row) * 1000f);
                    if (Lays(f, cell, 0f, 1f, crop, near)) continue;
                    Lays(f, cell, 0f, 0.5f, crop, near);
                    Lays(f, cell, 0.5f, 1f, (crop + 397) % 1000, near);
                }
            }
        }
        Index();
        if (plots.Count > 0) shape.fields.Add(new FieldPatch { at = Vector2.zero, radius = 1e5f, only = this, plotted = true });
    }

    bool Lays(FieldPatch f, FieldPatch.PlotCell cell, float u0, float u1, int crop, Dictionary<long, List<int>> near)
    {
        var plot = new FieldPlot { a = f.Corner(cell, u0, 0f), b = f.Corner(cell, u1, 0f), c = f.Corner(cell, u1, 1f), d = f.Corner(cell, u0, 1f), crop = crop };
        float i0 = Mathf.Lerp(u0, u1, FieldPatch.CornerIn), i1 = Mathf.Lerp(u0, u1, 1f - FieldPatch.CornerIn), mid = (u0 + u1) * 0.5f;
        if (!f.Inside(f.Corner(cell, mid, 0.5f))) return false;
        foreach (var (u, v) in new[] { (mid, 0.5f), (i0, FieldPatch.CornerIn), (i1, FieldPatch.CornerIn), (i0, 1f - FieldPatch.CornerIn), (i1, 1f - FieldPatch.CornerIn) })
            if (UseAt(f.Corner(cell, u, v)) != HinterlandUse.Farmland) return false;
        if (InAVillage(plot.a) || InAVillage(plot.b) || InAVillage(plot.c) || InAVillage(plot.d) || Overlaps(plot, near)) return false;
        plots.Add(plot);
        foreach (long key in Keys(plot)) (near.TryGetValue(key, out var l) ? l : near[key] = new List<int>()).Add(plots.Count - 1);
        return true;
    }

    static Vector2 Turned(FieldPatch f, Vector2 q)
    {
        float c = Mathf.Cos(f.turn), s = Mathf.Sin(f.turn);
        return new Vector2(q.x * c - q.y * s, q.x * s + q.y * c);
    }

    public const float PlotCell = 16f;
    public readonly List<FieldPlot> plots = new();
    public int[] plotStart, plotIndex;
    public Vector2 plotOrigin;
    public int plotAcross;

    IEnumerable<long> Keys(FieldPlot p)
    {
        var lo = Vector2.Min(Vector2.Min(p.a, p.b), Vector2.Min(p.c, p.d));
        var hi = Vector2.Max(Vector2.Max(p.a, p.b), Vector2.Max(p.c, p.d));
        for (int j = Mathf.FloorToInt(lo.y / PlotCell); j <= Mathf.FloorToInt(hi.y / PlotCell); j++)
            for (int i = Mathf.FloorToInt(lo.x / PlotCell); i <= Mathf.FloorToInt(hi.x / PlotCell); i++)
                yield return ((long)i << 32) ^ (uint)j;
    }

    bool Overlaps(FieldPlot p, Dictionary<long, List<int>> near)
    {
        var seen = new HashSet<int>();
        foreach (long key in Keys(p))
            if (near.TryGetValue(key, out var l))
                foreach (int k in l)
                    if (seen.Add(k) && FieldPlot.Overlap(p, plots[k])) return true;
        return false;
    }

    void Index()
    {
        plotOrigin = origin;
        plotAcross = Mathf.CeilToInt(cells * Step / PlotCell) + 1;
        int n = plotAcross * plotAcross;
        var lists = new List<int>[n];
        for (int k = 0; k < plots.Count; k++)
        {
            var p = plots[k];
            var lo = Vector2.Min(Vector2.Min(p.a, p.b), Vector2.Min(p.c, p.d)) - plotOrigin;
            var hi = Vector2.Max(Vector2.Max(p.a, p.b), Vector2.Max(p.c, p.d)) - plotOrigin;
            for (int j = Mathf.Max(0, Mathf.FloorToInt(lo.y / PlotCell)); j <= Mathf.Min(plotAcross - 1, Mathf.FloorToInt(hi.y / PlotCell)); j++)
                for (int i = Mathf.Max(0, Mathf.FloorToInt(lo.x / PlotCell)); i <= Mathf.Min(plotAcross - 1, Mathf.FloorToInt(hi.x / PlotCell)); i++)
                    (lists[j * plotAcross + i] ??= new List<int>()).Add(k);
        }
        plotStart = new int[n + 1];
        var all = new List<int>();
        for (int c = 0; c < n; c++)
        {
            plotStart[c] = all.Count;
            if (lists[c] != null) all.AddRange(lists[c]);
        }
        plotStart[n] = all.Count;
        plotIndex = all.ToArray();
    }

    public int PlotAt(Vector2 p)
    {
        if (plotStart == null) return -1;
        var q = p - plotOrigin;
        int i = Mathf.FloorToInt(q.x / PlotCell), j = Mathf.FloorToInt(q.y / PlotCell);
        if (i < 0 || j < 0 || i >= plotAcross || j >= plotAcross) return -1;
        int c = j * plotAcross + i;
        for (int k = plotStart[c]; k < plotStart[c + 1]; k++)
            if (plots[plotIndex[k]].Holds(p)) return plotIndex[k];
        return -1;
    }

    public HinterlandUse UseNear(Vector2 p) => UseAt(p + (new Vector2(Mathf.Sin(p.y * 0.11f + 2f * Mathf.Sin(p.x * 0.07f)), Mathf.Sin(p.x * 0.13f + 2f * Mathf.Sin(p.y * 0.05f))) + 0.6f * new Vector2(Mathf.Sin(p.y * 0.37f + p.x * 0.11f), Mathf.Sin(p.x * 0.41f - p.y * 0.09f))) * (Wobble / 1.6f));

    public bool Looks(IslandShape shape, IslandGround g, Vector2 p, out Color colour)
    {
        colour = default;
        var biome = shape.recipe.biome;
        if (g == IslandGround.Field)
        {
            if (!shape.FieldAt(p, out int crop, out _)) return false;
            var crops = biome.Crops;
            colour = crops[crop % crops.Length].colour;
            return true;
        }
        if (g != IslandGround.Low && g != IslandGround.Mid && g != IslandGround.High) return false;
        bool village = InAVillage(p);
        if (!village && WholeGarden(p, shape.recipe.seed, out int holding))
        {
            var beds = shares.ryeBeds ? BoneBeds : Beds;
            float held = holding / 1000f;
            colour = Color.Lerp(beds[0].colour, beds[1].colour, held / DugShare);
            if (held > DugShare) colour = Color.Lerp(beds[1].colour, beds[2].colour, 0.6f);
            return true;
        }
        if (!village && !OpenNear(p)) return false;
        if (Green(biome.Look(g).colour)) return false;
        colour = RyePasture.colour;
        return true;
    }

    public const float OpenReach = 1.6f;

    public bool OpenNear(Vector2 p)
    {
        float fi = (p.x - origin.x) / Step, fj = (p.y - origin.y) / Step;
        int ci = Mathf.FloorToInt(fi), cj = Mathf.FloorToInt(fj), r = Mathf.CeilToInt(OpenReach);
        float open = 0f, all = 0f;
        for (int j = cj - r + 1; j <= cj + r; j++)
            for (int i = ci - r + 1; i <= ci + r; i++)
            {
                float d = Mathf.Sqrt((i - fi) * (i - fi) + (j - fj) * (j - fj));
                if (d >= OpenReach) continue;
                float w = 1f - IslandShape.Edge(0f, OpenReach, d);
                all += w;
                if (i >= 0 && j >= 0 && i < cells && j < cells && Tilled(uses[j * cells + i])) open += w;
            }
        return all > 0f && open > all * 0.5f;
    }

    public static bool Green(Color c) => c.g > c.r && c.g > c.b * 1.15f && c.g > 0.25f;

    public static int Garden(Vector2 p, int seed)
    {
        Holding(p, seed, out int column, out int row);
        return (int)(Seeded.Grain(seed + 1501, column, row) * 1000f);
    }

    static void Holding(Vector2 p, int seed, out int column, out int row)
    {
        float turn = Seeded.Plan(seed, 1500) * Mathf.PI, cs = Mathf.Cos(turn), sn = Mathf.Sin(turn);
        var q = new Vector2(p.x * cs + p.y * sn, -p.x * sn + p.y * cs);
        row = Mathf.FloorToInt(q.y / GardenShort);
        column = Mathf.FloorToInt((q.x + row * GardenLong * 0.37f) / GardenLong);
    }

    public static Vector2 HoldingCorner(int column, int row, int seed, float u, float v)
    {
        float turn = Seeded.Plan(seed, 1500) * Mathf.PI, cs = Mathf.Cos(turn), sn = Mathf.Sin(turn);
        float qy = (row + v) * GardenShort, qx = (column + u) * GardenLong - row * GardenLong * 0.37f;
        return new Vector2(qx * cs - qy * sn, qx * sn + qy * cs);
    }

    public bool WholeGarden(Vector2 p, int seed, out int holding)
    {
        Holding(p, seed, out int column, out int row);
        holding = (int)(Seeded.Grain(seed + 1501, column, row) * 1000f);
        foreach (var (u, v) in new[] { (0.5f, 0.5f), (GardenIn, GardenIn), (1f - GardenIn, GardenIn), (GardenIn, 1f - GardenIn), (1f - GardenIn, 1f - GardenIn) })
            if (UseAt(HoldingCorner(column, row, seed, u, v)) != HinterlandUse.Gardens) return false;
        return true;
    }

    public bool Treed(Vector2 p) => (UseNear(p) is HinterlandUse.Woods or HinterlandUse.Wild) && !InAVillage(p);

    public bool Open(Vector2 p) => (UseNear(p) is HinterlandUse.Farmland or HinterlandUse.Gardens or HinterlandUse.Pasture or HinterlandUse.CapFields or HinterlandUse.Pans) || InAVillage(p);

    public int Count(HinterlandPlaceKind kind)
    {
        int k = 0;
        foreach (var p in places)
            if (p.kind == kind) k++;
        return k;
    }
}
