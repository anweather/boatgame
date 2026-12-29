using System.Collections.Generic;
using UnityEngine;

// The uses a city's hinterland is put to (C95): the land walked outward from the city, its quarry and mine a patch of high steep rock, each other use taking the nearest cells that bear it until it has its share; then the villages, farmsteads and hamlets spread over it, each as far as can be from the others, and a road to each.
public sealed class HinterlandMaker
{
    const float Step = Hinterland.Step, CityMargin = 16f, SteepestField = 0.3f, SteepestPasture = 0.5f, LowestPan = 3f, WrackFromSea = 60f, RingRag = 90f, RagScale = 110f;
    const float VillageLand = 800000f, FarmsteadLand = 150000f, HamletLand = 600000f;
    const float VillageFromCity = 450f, VillagesApart = 500f, FarmsteadsApart = 160f, HamletFromCity = 400f, HamletsApart = 500f, RockFromCity = 150f, TowerPast = 2.5f;

    readonly IslandShape shape;
    readonly CityPlan plan;
    readonly Hinterland h;
    readonly int n;
    readonly float[] height, steep, walk;
    readonly IslandGround[] ground;
    readonly List<int> near = new();
    float hinterCells;

    public HinterlandMaker(IslandShape shape, CityPlan plan)
    {
        this.shape = shape;
        this.plan = plan;
        float reach = shape.recipe.Reach;
        n = Mathf.CeilToInt(2f * reach / Step) + 1;
        h = new Hinterland { shares = HinterlandShares.For(plan.theme, shape.recipe.biome), cells = n, origin = new Vector2(-reach, -reach), uses = new HinterlandUse[n * n] };
        System.Array.Fill(h.uses, HinterlandUse.Wild);
        height = new float[n * n];
        steep = new float[n * n];
        walk = new float[n * n];
        System.Array.Fill(walk, float.MaxValue);
        ground = new IslandGround[n * n];
    }

    public Hinterland Made()
    {
        Survey();
        WalkFromTheCity();
        Areas();
        Nearest();
        Rock(HinterlandUse.Quarry, 1100);
        Rock(HinterlandUse.Mine, 1200);
        Ring(HinterlandUse.BirdCliffs, c => Cliff(c) || steep[c] > 1f);
        Ring(HinterlandUse.Pans, c => height[c] < LowestPan && steep[c] < 0.05f);
        Ring(HinterlandUse.Wrack, c => !Cliff(c) && FromTheSea(c) <= WrackFromSea);
        Ring(HinterlandUse.Gardens, c => !Beach(c) && !Cliff(c) && steep[c] <= SteepestField);
        Ring(HinterlandUse.CapFields, c => !Beach(c) && !Cliff(c) && steep[c] <= SteepestPasture);
        Ring(HinterlandUse.Farmland, c => !Beach(c) && !Cliff(c) && steep[c] <= SteepestField);
        Ring(HinterlandUse.Pasture, c => !Beach(c) && !Cliff(c) && steep[c] <= SteepestPasture);
        Ring(HinterlandUse.Woods, c => !Beach(c) && !Cliff(c));
        for (int c = 0; c < n * n; c++)
            if (Land(c) || h.uses[c] == HinterlandUse.City && plan.theme.afloat) h.areas[h.uses[c]] = h.AreaOf(h.uses[c]) + Step * Step;
        Places();
        Roads(Gates(plan));
        return h;
    }

    bool Land(int c) => height[c] > 0f;

    bool Free(int c) => h.uses[c] == HinterlandUse.Wild;

    bool Beach(int c) => ground[c] == IslandGround.Beach;

    bool Cliff(int c) => ground[c] == IslandGround.Cliff;

    bool Water(int c) => ground[c] == IslandGround.Lake || ground[c] == IslandGround.River;

    int Want(HinterlandUse use) => Mathf.RoundToInt(h.shares.Of(use) * hinterCells);

    IEnumerable<int> Round(int c)
    {
        int ci = c % n, cj = c / n;
        for (int j = Mathf.Max(0, cj - 1); j <= Mathf.Min(n - 1, cj + 1); j++)
            for (int i = Mathf.Max(0, ci - 1); i <= Mathf.Min(n - 1, ci + 1); i++)
                if (i != ci || j != cj) yield return j * n + i;
    }

    void Survey()
    {
        var north = new (float y, float high)[n];
        for (int i = 0; i < n; i++) north[i] = (float.NaN, 0f);
        for (int row = 0; row < n; row++) Surveyed(row, north);
        for (int j = 0; j < n; j++)
            for (int i = 0; i < n; i++)
            {
                float dx = (height[j * n + Mathf.Min(i + 1, n - 1)] - height[j * n + Mathf.Max(i - 1, 0)]) / (2f * Step);
                float dy = (height[Mathf.Min(j + 1, n - 1) * n + i] - height[Mathf.Max(j - 1, 0) * n + i]) / (2f * Step);
                steep[j * n + i] = Mathf.Sqrt(dx * dx + dy * dy);
            }
    }

    void Surveyed(int row, (float y, float high)[] north)
    {
        const float beside = Step * 0.5f;
        var (was, high) = (new Vector2(float.NaN, float.NaN), 0f);
        for (int i = 0; i < n; i++)
        {
            var p = h.At(i, row);
            int c = row * n + i;
            height[c] = shape.HeightBySide(p, out float inland, out bool lake);
            if (lake || height[c] < 0f && inland <= 0f)
            {
                ground[c] = shape.GroundAt(p, height[c], inland, lake, beside, false);
                continue;
            }
            Vector2 left = p - new Vector2(beside, 0f), right = p + new Vector2(beside, 0f);
            float west = left.x == was.x ? high : shape.Height(left);
            (was, high) = (right, shape.Height(right));
            Vector2 under = p - new Vector2(0f, beside), over = p + new Vector2(0f, beside);
            float south = under.y == north[i].y ? north[i].high : shape.Height(under);
            north[i] = (over.y, shape.Height(over));
            float gx = high - west, gz = north[i].high - south;
            ground[c] = shape.GroundOnLand(p, height[c], Mathf.Sqrt(gx * gx + gz * gz) / (2f * beside), false);
        }
    }

    void WalkFromTheCity()
    {
        var front = new Queue<int>();
        foreach (var cell in CityExtent.Cells(shape, plan))
        {
            var p = CityExtent.Centre(cell);
            int i = Mathf.RoundToInt((p.x - h.origin.x) / Step), j = Mathf.RoundToInt((p.y - h.origin.y) / Step);
            if (i < 0 || j < 0 || i >= n || j >= n || h.uses[j * n + i] == HinterlandUse.City) continue;
            h.uses[j * n + i] = HinterlandUse.City;
            walk[j * n + i] = 0f;
            front.Enqueue(j * n + i);
        }
        while (front.Count > 0)
        {
            int c = front.Dequeue();
            foreach (int o in Round(c))
            {
                if (!Land(o)) continue;
                float d = walk[c] + Step * (o % n != c % n && o / n != c / n ? 1.4142f : 1f);
                if (d >= walk[o]) continue;
                walk[o] = d;
                front.Enqueue(o);
            }
        }
        for (int c = 0; c < n * n; c++)
            if (walk[c] < CityMargin && Land(c)) h.uses[c] = HinterlandUse.City;
    }

    void Areas()
    {
        int land = 0, city = 0;
        for (int c = 0; c < n * n; c++)
        {
            if (Land(c)) land++;
            if (h.uses[c] == HinterlandUse.City && (Land(c) || plan.theme.afloat)) city++;
        }
        h.land = land * (Step * Step);
        h.city = city * (Step * Step);
        hinterCells = Mathf.Max(0, land - (plan.theme.afloat ? 0 : city));
    }

    void Nearest()
    {
        var rank = new Dictionary<int, float>();
        for (int c = 0; c < n * n; c++)
        {
            if (!Land(c) || !Free(c) || walk[c] == float.MaxValue) continue;
            near.Add(c);
            rank[c] = walk[c] + RingRag * shape.Noise(h.At(c % n, c / n) / RagScale);
        }
        near.Sort((a, b) => rank[a] != rank[b] ? rank[a].CompareTo(rank[b]) : a.CompareTo(b));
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

    void Rock(HinterlandUse use, int salt)
    {
        int want = Want(use);
        if (want <= 0) return;
        int best = Rockiest(salt);
        if (best < 0) return;
        var patch = Patch(best, want * 3);
        int bi = best % n, bj = best / n;
        float Off(int c) => Step * Mathf.Sqrt((c % n - bi) * (c % n - bi) + (c / n - bj) * (c / n - bj)) + RingRag * 0.5f * shape.Noise(h.At(c % n, c / n) / RagScale + new Vector2(salt, 0f));
        patch.Sort((a, b) => Off(a) != Off(b) ? Off(a).CompareTo(Off(b)) : a.CompareTo(b));
        for (int k = 0; k < Mathf.Min(want, patch.Count); k++) h.uses[patch[k]] = use;
    }

    int Rockiest(int salt)
    {
        int best = -1;
        float most = float.MinValue;
        foreach (int c in near)
        {
            if (!Free(c) || Beach(c) || Water(c) || walk[c] < RockFromCity) continue;
            float score = height[c] + 40f * steep[c] + 0.001f * Seeded.Plan(shape.recipe.seed, salt + c % 977);
            if (score <= most) continue;
            most = score;
            best = c;
        }
        return best;
    }

    List<int> Patch(int from, int most)
    {
        var patch = new List<int> { from };
        var seen = new HashSet<int> { from };
        for (int q = 0; q < patch.Count && patch.Count < most; q++)
            foreach (int c in Round(patch[q]))
                if (seen.Add(c) && Free(c) && Land(c) && !Water(c) && !Beach(c)) patch.Add(c);
        return patch;
    }

    float FromTheSea(int c)
    {
        int ci = c % n, cj = c / n, r = Mathf.CeilToInt(WrackFromSea / Step);
        float best = float.MaxValue;
        for (int j = Mathf.Max(0, cj - r); j <= Mathf.Min(n - 1, cj + r); j++)
            for (int i = Mathf.Max(0, ci - r); i <= Mathf.Min(n - 1, ci + r); i++)
                if (!Land(j * n + i)) best = Mathf.Min(best, Step * Mathf.Sqrt((i - ci) * (i - ci) + (j - cj) * (j - cj)));
        return best;
    }

    static bool Settled(HinterlandUse u) => Hinterland.Tilled(u) || u == HinterlandUse.Woods || u == HinterlandUse.Wild || u == HinterlandUse.Wrack;

    void Places()
    {
        float hinter = hinterCells * (Step * Step);
        bool From(int c, float city) => walk[c] >= city && walk[c] < float.MaxValue;
        Spread(HinterlandPlaceKind.Village, Mathf.Max(1, Mathf.RoundToInt(hinter / VillageLand)), VillagesApart, c => From(c, VillageFromCity) && Settled(h.uses[c]) && !Beach(c) && !Cliff(c) && steep[c] <= SteepestField);
        int farmsteads = Mathf.RoundToInt((h.AreaOf(HinterlandUse.Farmland) + h.AreaOf(HinterlandUse.Pasture) + h.AreaOf(HinterlandUse.Gardens) + h.AreaOf(HinterlandUse.CapFields)) / FarmsteadLand);
        Spread(HinterlandPlaceKind.Farmstead, farmsteads, FarmsteadsApart, c => From(c, VillageFromCity * 0.5f) && Hinterland.Tilled(h.uses[c]) && steep[c] <= SteepestPasture);
        Spread(HinterlandPlaceKind.Hamlet, Mathf.Max(1, Mathf.RoundToInt(hinter / HamletLand)), HamletsApart, c => From(c, HamletFromCity) && Beach(c));
    }

    void Spread(HinterlandPlaceKind kind, int want, float apart, System.Func<int, bool> fits)
    {
        var candidates = new List<int>();
        for (int c = 0; c < h.uses.Length; c++)
            if (c % n % 2 == 0 && c / n % 2 == 0 && fits(c)) candidates.Add(c);
        for (int k = 0; k < want; k++)
        {
            int best = -1;
            float most = float.MinValue;
            foreach (int c in candidates)
            {
                float off = FromOthers(c, kind, apart);
                if (off <= most) continue;
                most = off;
                best = c;
            }
            if (best < 0) break;
            h.places.Add(new HinterlandPlace { kind = kind, at = h.At(best % n, best / n) });
        }
    }

    float FromOthers(int c, HinterlandPlaceKind kind, float apart)
    {
        var p = h.At(c % n, c / n);
        float nearest = walk[c];
        foreach (var o in h.places)
        {
            float d = (o.at - p).magnitude;
            if (d < (o.kind == kind ? apart : FarmsteadsApart)) return float.MinValue;
            if (o.kind == kind) nearest = Mathf.Min(nearest, d);
        }
        return nearest;
    }

    void Roads(List<Vector2> ends)
    {
        foreach (var kind in new[] { HinterlandPlaceKind.Village, HinterlandPlaceKind.Farmstead, HinterlandPlaceKind.Hamlet })
            foreach (var place in h.places)
            {
                if (place.kind != kind) continue;
                var from = new List<Vector2>(ends);
                from.Sort((a, b) => (a - place.at).sqrMagnitude.CompareTo((b - place.at).sqrMagnitude));
                if (kind == HinterlandPlaceKind.Village) place.road = RoadTo(place.at, from, WayKind.Street);
                place.road ??= RoadTo(place.at, from, WayKind.Path);
                if (kind == HinterlandPlaceKind.Village) ends.Add(place.at);
            }
    }

    float OffTheTowers(Vector2 p)
    {
        if (plan.wall != null)
            foreach (var t in plan.wall.towers)
                if ((t.at - p).magnitude < t.wide * 0.5f + CityWallCliffTops.CliffBack + TowerPast) return -1f;
        return shape.Height(p);
    }

    Way RoadTo(Vector2 at, List<Vector2> from, WayKind kind)
    {
        foreach (var e in from)
            if (WayFinder.Find(OffTheTowers, e, at, kind) is { } way) return way;
        return null;
    }

    public static List<Vector2> Gates(CityPlan plan)
    {
        var gates = new List<Vector2>();
        if (plan.wall != null)
            foreach (var g in plan.wall.gates) gates.Add(g.at);
        if (gates.Count > 0) return gates;
        foreach (var s in plan.streets)
            if (s.rank == RoadRank.Major && !s.island && s.way != null && s.way.points.Count > 0) gates.Add(CityStreetEnds.End(s, false));
        if (gates.Count == 0) gates.Add(plan.market);
        return gates;
    }
}
