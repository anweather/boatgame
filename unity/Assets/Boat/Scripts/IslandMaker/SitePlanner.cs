using System.Collections.Generic;
using UnityEngine;

// Where an island's sites go and how many it has (D28). An island's size (its land) and a seeded draw make it barren (a handful of minor sites), an outpost (a major site or more, and minor sites) or a destination (one great site, majors and minors); an island worn by its years keeps the kinds of place it would have had on its young hills, first, so nobody's home is lost; the sites suited to its biome and strangeness are tried in a seeded order and each is put on the ground it needs, clear of the others. Every island has a draw, its reason to exist: the great site, else the first major, else its best minor. The rules (SiteRules) are checked on every island the tool and the tests make.
public enum IslandProfile
{
    Barren,
    Outpost,
    Destination,
}

public sealed class IslandSite
{
    public SiteType type;
    public Vector2 at;
    public float height;
    public int rooms, levels;
    public List<string> parts = new();
    public readonly List<MouthPlace> mouths = new();

    public int Points => SiteTypes.Points(type.tier);

    public string Line() => $"{type.tier} {type.name}{(rooms > 1 ? $", {rooms} {type.roomWord}" : "")}{(levels > 1 ? $" on {levels} levels" : "")}{(parts.Count > 0 ? ": " + string.Join(", ", parts) : "")}";
}

public struct MouthPlace
{
    public Vector2 at, into;
    public float width;
}

public sealed class IslandSites
{
    public SiteGrant grant;
    public IslandProfile profile;
    public SiteSize size;
    public float land;
    public readonly List<IslandSite> sites = new();
    public IslandSite draw;
    public IslandViews views = new();
    public CityOrder order;
    public CityPlan city;

    public int Points
    {
        get
        {
            int sum = 0;
            foreach (var s in sites) sum += s.Points;
            return sum;
        }
    }

    public int Count(SiteTier tier)
    {
        int n = 0;
        foreach (var s in sites)
            if (s.type.tier == tier) n++;
        return n;
    }

    public string Why => draw == null ? "nothing" : $"{draw.type.name}: {draw.type.gives}";
}

public static class SiteRules
{
    public const int MostGreat = 1, MostMinors = 22, LeastPoints = 3, LeastBarrenMinors = 3, MostBarrenMinors = 5;
    public const float TinyLand = 25000f, SmallLand = 80000f, MediumLand = 250000f, LargeLand = 3000000f, BroadLand = 6500000f, Gap = 12f;

    public static IslandProfile ProfileOf(IslandRecipe recipe)
    {
        var size = SizeOf(recipe.EstimatedLand);
        float roll = Seeded.Plan(recipe.seed, 300);
        return roll < DestinationShare(size) ? IslandProfile.Destination : roll > 1f - BarrenShare(size) ? IslandProfile.Barren : IslandProfile.Outpost;
    }

    public static SiteSize SizeOf(float land) => land < TinyLand ? SiteSize.Tiny : land < SmallLand ? SiteSize.Small : land < MediumLand ? SiteSize.Medium : land < LargeLand ? SiteSize.Large : land < BroadLand ? SiteSize.Broad : SiteSize.Vast;

    public static int MostMajors(SiteSize size) => size == SiteSize.Tiny ? 1 : size == SiteSize.Large ? 3 : size == SiteSize.Broad ? 5 : size == SiteSize.Vast ? 8 : 2;

    public static Vector2Int Minors(IslandProfile profile, SiteSize size)
    {
        if (profile == IslandProfile.Barren) return new Vector2Int(LeastBarrenMinors, MostBarrenMinors);
        switch (size)
        {
            case SiteSize.Tiny: return new Vector2Int(5, 6);
            case SiteSize.Small: return new Vector2Int(5, 7);
            case SiteSize.Medium: return new Vector2Int(6, 9);
            case SiteSize.Large: return new Vector2Int(8, 10);
            case SiteSize.Broad: return new Vector2Int(12, 15);
            default: return new Vector2Int(17, MostMinors);
        }
    }

    public static float DestinationShare(SiteSize size) => size >= SiteSize.Broad ? 1f : size == SiteSize.Large ? 0.75f : size == SiteSize.Medium ? 0.4f : size == SiteSize.Small ? 0.15f : 0f;

    public static float BarrenShare(SiteSize size) => size == SiteSize.Tiny ? 0.45f : size == SiteSize.Small ? 0.25f : size == SiteSize.Medium ? 0.1f : 0f;

    public static List<string> Faults(IslandSites s)
    {
        var faults = new List<string>();
        int great = s.Count(SiteTier.Great), majors = s.Count(SiteTier.Major), minors = s.Count(SiteTier.Minor);
        if (great > MostGreat) faults.Add($"{great} great sites");
        if (great > 0 && s.profile != IslandProfile.Destination) faults.Add("a great site on an island that is not a destination");
        if (s.profile == IslandProfile.Destination && great == 0) faults.Add("a destination with no great site");
        if (majors > MostMajors(s.size)) faults.Add($"{majors} major sites on a {s.size} island");
        if (s.profile == IslandProfile.Barren && majors > 0) faults.Add("a barren island with a major site");
        var range = Minors(s.profile, s.size);
        if (minors < range.x || minors > range.y) faults.Add($"{minors} minor sites, not {range.x} to {range.y}");
        if (s.Points < LeastPoints) faults.Add($"only {s.Points} points");
        if (s.draw == null) faults.Add("no draw: nothing worth going to");
        else if (!s.draw.type.lure) faults.Add($"its draw, {s.draw.type.name}, is no reason to go");
        for (int a = 0; a < s.sites.Count; a++)
            for (int b = a + 1; b < s.sites.Count; b++)
                if ((s.sites[a].at - s.sites[b].at).magnitude < (s.sites[a].type.radius + s.sites[b].type.radius) * SitePlanner.Tightest)
                    faults.Add($"{s.sites[a].type.id} and {s.sites[b].type.id} overlap");
        return faults;
    }
}

public static class SitePlanner
{
    public const int Cells = 121, BigCells = 181;
    public const float Tightest = 0.45f, WorkReach = 1.6f;
    static readonly float[] Loosening = { 1f, 0.7f, Tightest };

    sealed class Reading
    {
        public IslandDraft draft;
        public float[] shoreDistance, slope;
        public float highest;
        public List<Vector2> landings;
        public List<SiteType> before = new();
    }

    public static List<SiteType> GreatAndMajor(IslandShape shape, SiteGrant grant) => Plan(shape, grant, null, true, false).sites.ConvertAll(s => s.type);

    public static IslandSites Plan(IslandShape shape, SiteGrant grant = SiteGrant.Own, CityPlan first = null, bool dry = false, bool minorToo = true)
    {
        HillWater.Lay(shape, grant != SiteGrant.City && !dry);
        var g = Read(shape);
        if (shape.recipe.First is { } young && shape.recipe.Years > 0) g.before = young.places;
        float P(int k) => Seeded.Plan(shape.recipe.seed, 300 + k);
        var plan = new IslandSites { land = g.draft.LandArea, grant = grant };
        plan.size = SiteRules.SizeOf(shape.recipe.EstimatedLand);
        plan.profile = SiteRules.ProfileOf(shape.recipe);
        if ((grant == SiteGrant.None || grant == SiteGrant.Wild) && plan.profile == IslandProfile.Destination) plan.profile = IslandProfile.Outpost;
        if (grant == SiteGrant.Great || grant == SiteGrant.City) plan.profile = IslandProfile.Destination;
        var biome = shape.recipe.biome;

        if (grant == SiteGrant.City)
        {
            var city = first != null ? Made(shape, SiteTypes.Find("city"), first.market, shape.Height(first.market), 9) : Put(shape, g, plan, SiteTypes.Find("city"), 1f, 9) ?? Put(shape, g, plan, SiteTypes.Find("city"), Tightest, 9) ?? AtLanding(shape, g, SiteTypes.Find("city"));
            plan.sites.Add(city);
        }
        else if (plan.profile == IslandProfile.Destination && Place(shape, g, plan, SiteTier.Great, 1, 10) == 0) plan.profile = IslandProfile.Outpost;
        if (plan.profile != IslandProfile.Barren)
        {
            int most = SiteRules.MostMajors(plan.size);
            int majors = plan.size >= SiteSize.Broad ? most / 2 + (int)(P(2) * (most - most / 2 + 1)) : plan.profile == IslandProfile.Destination ? (int)(P(2) * (most + 1)) : 1 + (int)(P(2) * most);
            majors = Mathf.Clamp(majors, plan.profile == IslandProfile.Destination ? 0 : 1, most);
            if (Place(shape, g, plan, SiteTier.Major, majors, 20) == 0 && plan.profile == IslandProfile.Outpost) plan.profile = IslandProfile.Barren;
        }
        if (!minorToo) return plan;
        var range = SiteRules.Minors(plan.profile, plan.size);
        int minors = range.x + (int)(P(4) * (range.y - range.x + 1));
        if (!plan.sites.Exists(x => x.type.tier > SiteTier.Minor)) Place(shape, g, plan, SiteTier.Minor, 1, 30, true);
        Place(shape, g, plan, SiteTier.Minor, Mathf.Min(minors, range.y) - plan.Count(SiteTier.Minor), 40);
        plan.draw = Draw(plan, biome);
        foreach (var s in plan.sites) Mouths(shape, g, s);
        return plan;
    }

    static IslandSite AtLanding(IslandShape shape, Reading g, SiteType type)
    {
        var shore = g.landings.Count > 0 ? g.landings[0] : Vector2.zero;
        var site = new IslandSite { type = type, at = shore - shore.normalized * type.radius * 0.5f, rooms = type.rooms.x, levels = type.levels.x };
        site.height = shape.Height(site.at);
        site.parts.AddRange(type.parts);
        return site;
    }

    static void Mouths(IslandShape shape, Reading g, IslandSite site)
    {
        if (site.type.mouths.y <= 0) return;
        var d = g.draft;
        float U(int k) => Seeded.Plan(shape.recipe.seed, 900 + k + (int)(site.at.x * 7f) + (int)(site.at.y * 13f));
        int want = site.type.mouths.x + (int)(U(0) * (site.type.mouths.y - site.type.mouths.x + 1));
        float reach = Mathf.Max(site.type.radius, d.step * 3f);
        var cells = new List<(float steep, int c)>();
        for (int j = 1; j < d.cells - 1; j++)
            for (int i = 1; i < d.cells - 1; i++)
            {
                int c = j * d.cells + i;
                if (d.heights[c] < 1.5f || d.grounds[c] == IslandGround.Lake || (d.At(i, j) - site.at).magnitude > reach) continue;
                cells.Add((-g.slope[c], c));
            }
        cells.Sort((a, b) => a.steep.CompareTo(b.steep));
        float width = site.type.tier == SiteTier.Great ? 8f : 5f;
        foreach (var (steep, c) in cells)
        {
            if (site.mouths.Count >= want || -steep < 0.3f) break;
            var p = d.At(c % d.cells, c / d.cells);
            bool clear = true;
            foreach (var m in site.mouths) clear &= (m.at - p).magnitude > reach * 0.5f;
            if (!clear) continue;
            int i0 = c % d.cells, j0 = c / d.cells;
            var up = new Vector2(d.heights[c + 1] - d.heights[c - 1], d.heights[c + d.cells] - d.heights[c - d.cells]);
            if (up.sqrMagnitude < 1e-6f) continue;
            site.mouths.Add(new MouthPlace { at = d.At(i0, j0), into = up.normalized, width = width });
        }
    }

    static IslandSite Draw(IslandSites plan, Biome biome)
    {
        IslandSite best = null;
        foreach (var s in plan.sites)
        {
            if (best == null || s.type.tier > best.type.tier) best = s;
            else if (s.type.tier == SiteTier.Minor && best.type.tier == SiteTier.Minor && Lure(s) > Lure(best)) best = s;
        }
        return best;
    }

    static int Lure(IslandSite s) => (s.type.lure ? 2 : 0) + (s.type.biomes.Length > 0 ? 1 : 0);

    static int Place(IslandShape shape, Reading g, IslandSites plan, SiteTier tier, int count, int saltIndex, bool luresOnly = false)
    {
        if (count <= 0) return 0;
        var recipe = shape.recipe;
        var order = new List<(float key, SiteType type)>();
        int k = 0;
        foreach (var t in SiteTypes.All)
        {
            k++;
            if (t.tier != tier || t.work == SiteWork.City || (t.peopled && plan.grant == SiteGrant.Wild) || (shape.kept != null && t.kind == SiteKind.Settlement) || (luresOnly && !t.lure) || !t.Suits(recipe.biome, recipe.strangeness, plan.size)) continue;
            float w = t.weight * (t.biomes.Length > 0 ? 3f : 1f);
            float u = Mathf.Max(1e-6f, Seeded.Plan(recipe.seed, 400 + saltIndex * 97 + k));
            order.Add((g.before.Contains(t) ? g.before.IndexOf(t) - g.before.Count : -Mathf.Log(u) / w, t));
        }
        order.Sort((a, b) => a.key.CompareTo(b.key));
        int placed = 0;
        foreach (var (_, type) in order)
        {
            if (placed >= count || type.kind != SiteKind.Settlement || !g.before.Contains(type)) continue;
            IslandSite site = null;
            foreach (var loose in Loosening) site ??= Put(shape, g, plan, type, loose, saltIndex + placed);
            if (site == null) continue;
            plan.sites.Add(site);
            placed++;
        }
        for (int pass = 0; pass < 2 && placed < count; pass++)
            foreach (var loose in Loosening)
            {
                foreach (var (_, type) in order)
                {
                    if (placed >= count) break;
                    if (pass == 0 && plan.sites.Exists(s => s.type == type)) continue;
                    if (pass == 1 && plan.sites.FindAll(s => s.type == type).Count >= (plan.size >= SiteSize.Broad ? 4 : 2)) continue;
                    var site = Put(shape, g, plan, type, loose, saltIndex + placed + pass * 50);
                    if (site == null) continue;
                    plan.sites.Add(site);
                    placed++;
                }
                if (placed >= count) break;
            }
        return placed;
    }

    static IslandSite Put(IslandShape shape, Reading g, IslandSites plan, SiteType type, float loose, int salt)
    {
        if (type.id == SiteTypes.Spring && plan.grant != SiteGrant.City) return AtASpring(shape, plan, type, loose, salt);
        var d = g.draft;
        int best = -1;
        float bestScore = float.MinValue;
        for (int j = 1; j < d.cells - 1; j++)
            for (int i = 1; i < d.cells - 1; i++)
            {
                int c = j * d.cells + i;
                var at = d.At(i, j);
                float score = Score(type.need, g, c, at);
                if (score == float.MinValue || (shape.kept != null && shape.kept.Touches(at, type.radius * WorkReach))) continue;
                if (!Clear(plan, type, at, loose)) continue;
                if (type.need != SiteNeed.Lake && shape.Water.Within(at, Stands(type))) continue;
                if (type.radius > 15f && LandAround(shape, at, type.radius) < (type.work == SiteWork.City ? 0.6f : Wet(type.need) ? 0.3f : 0.7f)) continue;
                if (g.before.Count > 0 && type.kind == SiteKind.Settlement) score -= Gentle * SteepestRound(g, i, j);
                score += Seeded.Grain(shape.recipe.seed + salt * 7919, i, j) * 3f;
                if (score > bestScore)
                {
                    bestScore = score;
                    best = c;
                }
            }
        if (best < 0) return null;
        return Made(shape, type, d.At(best % d.cells, best / d.cells), d.heights[best], salt);
    }

    const float Gentle = 40f;

    static float SteepestRound(Reading g, int i, int j)
    {
        int n = g.draft.cells;
        float most = 0f;
        for (int k = 0; k < 25; k++) most = Mathf.Max(most, g.slope[Mathf.Clamp(j + k / 5 - 2, 0, n - 1) * n + Mathf.Clamp(i + k % 5 - 2, 0, n - 1)]);
        return most;
    }

    static bool Clear(IslandSites plan, SiteType type, Vector2 at, float loose)
    {
        foreach (var s in plan.sites)
            if ((s.at - at).magnitude < (s.type.radius + type.radius) * loose + SiteRules.Gap * loose) return false;
        return true;
    }

    static float Stands(SiteType type) => type.radius * (type.work switch
    {
        SiteWork.Crag => 1.1f * Earthwork.Ripple,
        SiteWork.Knoll => 1.6f * Earthwork.Ripple,
        SiteWork.Platform => 0.9f * Earthwork.Ripple + 0.4f,
        SiteWork.MarketTown => 0.7f * Earthwork.Ripple + 0.5f,
        _ => 1f,
    });

    static IslandSite AtASpring(IslandShape shape, IslandSites plan, SiteType type, float loose, int salt)
    {
        foreach (var at in shape.Water.Springs(shape))
            if ((shape.kept == null || !shape.kept.Touches(at, type.radius * WorkReach)) && Clear(plan, type, at, loose)) return Made(shape, type, at, shape.Height(at), salt);
        return null;
    }

    public static void ClearTheGorge(IslandShape shape, IslandSites plan, IslandSite gorge)
    {
        if (plan.grant == SiteGrant.City) return;
        foreach (var spring in plan.sites.FindAll(s => s.type.id == SiteTypes.Spring && (s.at - gorge.at).magnitude < (s.type.radius + gorge.type.radius) * Tightest))
        {
            int at = plan.sites.IndexOf(spring);
            plan.sites.RemoveAt(at);
            foreach (var p in shape.Water.Springs(shape))
                if ((shape.kept == null || !shape.kept.Touches(p, spring.type.radius * WorkReach)) && Clear(plan, spring.type, p, Tightest))
                {
                    spring.at = p;
                    break;
                }
            plan.sites.Insert(at, spring);
        }
    }

    static IslandSite Made(IslandShape shape, SiteType type, Vector2 p, float height, int salt)
    {
        float U(int k) => Seeded.Plan(shape.recipe.seed, 700 + salt * 13 + k);
        var site = new IslandSite
        {
            type = type,
            at = p,
            height = height,
            rooms = type.rooms.x + (int)(U(1) * (type.rooms.y - type.rooms.x + 1)),
            levels = type.levels.x + (int)(U(2) * (type.levels.y - type.levels.x + 1)),
        };
        site.rooms = Mathf.Min(site.rooms, type.rooms.y);
        site.levels = Mathf.Min(site.levels, type.levels.y);
        site.parts.AddRange(type.parts);
        for (int m = 0; m < type.maybeParts.Length; m++)
            if (U(10 + m) < 0.5f) site.parts.Add(type.maybeParts[m]);
        return site;
    }

    static bool Wet(SiteNeed need) => need == SiteNeed.Shallows || need == SiteNeed.Shore || need == SiteNeed.Landing || need == SiteNeed.Lake || need == SiteNeed.Cliff;

    static float LandAround(IslandShape shape, Vector2 at, float radius)
    {
        int land = 0, n = 0;
        for (int r = 1; r <= 2; r++)
            for (int a = 0; a < 12; a++)
            {
                float t = a * Mathf.PI / 6f;
                var p = at + new Vector2(Mathf.Cos(t), Mathf.Sin(t)) * radius * r * 0.4f;
                n++;
                if (shape.Height(p) > 0f) land++;
            }
        return land / (float)n;
    }

    static float Score(SiteNeed need, Reading g, int c, Vector2 at)
    {
        var d = g.draft;
        var ground = d.grounds[c];
        float h = d.heights[c], slope = g.slope[c], shore = g.shoreDistance[c];
        bool land = ground >= IslandGround.Beach && ground != IslandGround.Lake;
        switch (need)
        {
            case SiteNeed.Summit:
                return land && h > g.highest * 0.55f ? h : float.MinValue;
            case SiteNeed.Slope:
                return land && ground != IslandGround.Beach && slope > 0.08f && slope < 0.9f ? -Mathf.Abs(slope - 0.3f) * 20f : float.MinValue;
            case SiteNeed.Flat:
                return land && ground != IslandGround.Beach && slope < 0.15f ? shore * 0.05f - slope * 30f : float.MinValue;
            case SiteNeed.Shore:
                return ground == IslandGround.Beach ? 0f : float.MinValue;
            case SiteNeed.Landing:
                if (!land || shore > 140f) return float.MinValue;
                float near = float.MaxValue;
                foreach (var l in g.landings) near = Mathf.Min(near, (l - at).magnitude);
                return near < 220f ? -near * 0.1f - slope * 20f : float.MinValue;
            case SiteNeed.Cliff:
                return land && (ground == IslandGround.Cliff || slope > 0.55f) ? slope * 5f : float.MinValue;
            case SiteNeed.Lake:
                return ground == IslandGround.Lake ? 0f : float.MinValue;
            case SiteNeed.Shallows:
                return !land && ground != IslandGround.Lake && h > -5f && h < -0.3f && shore < 0f && shore > -160f ? shore * 0.02f : float.MinValue;
            case SiteNeed.Inland:
                return land && ground != IslandGround.Beach && shore > 25f ? Mathf.Min(shore, 120f) * 0.05f : float.MinValue;
            default:
                return land ? 0f : float.MinValue;
        }
    }

    static Reading Read(IslandShape shape)
    {
        var d = new IslandDraft(shape, IslandRecipe.Big(shape.recipe.scale) ? BigCells : Cells);
        int n = d.cells;
        var g = new Reading { draft = d, shoreDistance = new float[n * n], slope = new float[n * n], highest = d.Highest, landings = new List<Vector2>() };
        foreach (var l in IslandCheck.Landings(shape)) g.landings.Add(l.shore);
        var queue = new Queue<int>();
        var landDist = new float[n * n];
        var seaDist = new float[n * n];
        for (int c = 0; c < n * n; c++)
        {
            bool land = d.heights[c] > 0f;
            landDist[c] = land ? float.MaxValue : 0f;
            seaDist[c] = land ? 0f : float.MaxValue;
        }
        Spread(n, d.step, landDist, queue);
        Spread(n, d.step, seaDist, queue);
        for (int c = 0; c < n * n; c++)
        {
            g.shoreDistance[c] = d.heights[c] > 0f ? landDist[c] : -seaDist[c];
            int i = c % n, j = c / n;
            if (i == 0 || j == 0 || i == n - 1 || j == n - 1) continue;
            float gx = d.heights[c + 1] - d.heights[c - 1], gz = d.heights[c + n] - d.heights[c - n];
            g.slope[c] = Mathf.Sqrt(gx * gx + gz * gz) / (2f * d.step);
        }
        return g;
    }

    static void Spread(int n, float step, float[] dist, Queue<int> queue)
    {
        queue.Clear();
        for (int c = 0; c < n * n; c++)
            if (dist[c] == 0f) queue.Enqueue(c);
        while (queue.Count > 0)
        {
            int c = queue.Dequeue(), i = c % n, j = c / n;
            for (int dj = -1; dj <= 1; dj++)
                for (int di = -1; di <= 1; di++)
                {
                    int x = i + di, y = j + dj;
                    if ((di == 0 && dj == 0) || x < 0 || y < 0 || x >= n || y >= n) continue;
                    int o = y * n + x;
                    float next = dist[c] + step * ((di != 0 && dj != 0) ? 1.414f : 1f);
                    if (next < dist[o])
                    {
                        dist[o] = next;
                        queue.Enqueue(o);
                    }
                }
        }
    }
}
