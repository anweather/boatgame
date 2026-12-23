using System.Collections.Generic;
using UnityEngine;

// Which mark each island gets and where it stands (#1274, IslandMark). Give shares the kinds out over a laid world from the recipes alone, the biggest island first: each takes the kind that suits its rock (Rock), its age (AgeOf: the sea and the weather cut stacks, arches and teeth out of old islands, a young one has a flank broken off) and its seed best, of those no island within 15 km has; one left with none stands bare. Lay finds the kind its ground on a settled island: high ground for a tooth, the weather shore for a stack, the lee shoulder for trees, tried from its largest size down; it returns null, and the island is left as it was, when nothing clear holds it.
public static class IslandMarks
{
    public const float ApartKm = 15f, LeastScaleRadius = 150f, LandingBeside = 5f, SiteBeside = 12f, WayBeside = 6f, StreamBeside = 10f, ViewBeside = 14f, ShoreClear = 20f;
    public const float SmallerBy = 0.85f, FarPoints = MadePoints - 1f, MadePoints = 160f, StepsAcross = 1.3f, SeenOver = 0.28f, Tallest = 150f, Slenderest = 2.4f, LowEnough = 80f, LeastFor = 1.4f, OffMiddle = 0.6f;
    public const int Sizes = 7, Looks = 81, Salt = 12740;

    public enum Rock
    {
        Fire,
        Beds,
        Old,
        Soft,
        None,
    }

    public static Rock RockOf(Biome biome)
    {
        switch (biome.id)
        {
            case "cone":
            case "organ":
            case "ashgarden":
            case "geode": return Rock.Fire;
            case "downs":
            case "dryreef":
            case "thorn":
            case "rust": return Rock.Beds;
            case "pines":
            case "moor":
            case "jungle":
            case "bamboo":
            case "glowmoss":
            case "birdmount":
            case "ice": return Rock.Old;
            case WorldSites.GiantBiome: return Rock.None;
            default: return Rock.Soft;
        }
    }

    public static bool Bare(Biome biome) => biome.id == "downs" || biome.id == "moor" || biome.id == "thorn" || biome.id == "palms" || biome.id == "bamboo" || biome.id == "mangrove" || biome.id == "fungus";

    public static float AgeOf(IslandRecipe r)
    {
        float u = Seeded.Unit(r.seed, Salt);
        switch (r.biome.id)
        {
            case "cone":
            case "ashgarden": return Mathf.Lerp(0.05f, 0.45f, u);
            case "jungle":
            case "palms": return Mathf.Lerp(0.5f, 0.95f, u);
            default: return Mathf.Lerp(0.25f, 0.9f, u);
        }
    }

    public static float Suits(IslandRecipe r, MarkKind kind)
    {
        var rock = RockOf(r.biome);
        if (rock == Rock.None) return 0f;
        float age = AgeOf(r), old = IslandShape.Edge(0.25f, 0.7f, age), young = 1f - old;
        float Of(float fire, float beds, float hard, float soft) => rock == Rock.Fire ? fire : rock == Rock.Beds ? beds : rock == Rock.Old ? hard : soft;
        switch (kind)
        {
            case MarkKind.Tooth: return Of(1f, 0.25f, 0.8f, 0.2f) * (0.4f + 0.6f * old);
            case MarkKind.Fingers: return Of(0.8f, 0.5f, 0.6f, 0.2f) * (0.4f + 0.6f * old);
            case MarkKind.Horns: return Of(0.6f, 0.1f, 1f, 0.15f) * (0.5f + 0.5f * old);
            case MarkKind.Table: return Of(0.6f, 1f, 0.3f, 0.2f);
            case MarkKind.Broken: return Of(0.9f, 0.6f, 0.8f, 0.15f) * (0.5f + 0.5f * young);
            case MarkKind.Stack: return Of(0.6f, 0.9f, 0.7f, 0.5f) * (0.3f + 0.7f * old) * SeaCuts(r);
            case MarkKind.Stacks: return Of(0.4f, 1f, 0.6f, 0.4f) * (0.3f + 0.7f * old) * SeaCuts(r);
            case MarkKind.Arch: return Of(0.7f, 1f, 0.5f, 0.55f) * (0.3f + 0.7f * old) * SeaCuts(r);
            case MarkKind.Trees: return Bare(r.biome) ? 0.8f : 0f;
            default: return Bare(r.biome) ? (r.peak < 25f ? 0.95f : 0.6f) : 0f;
        }
    }

    static float SeaCuts(IslandRecipe r) => r.peak > LowEnough ? 0f : 1.3f * IslandShape.Edge(0.1f, 0.4f, r.cliffs + (r.reef == ReefKind.None ? 0f : 0.15f));

    public static readonly MarkKind[] Kinds = (MarkKind[])System.Enum.GetValues(typeof(MarkKind));

    public static bool Wanted(IslandRecipe r) => r.radius >= LeastScaleRadius && RockOf(r.biome) != Rock.None;

    public static Dictionary<int, MarkKind> Give(int worldSeed, List<PlacedIsland> placed, ICollection<int> cityKeys)
    {
        var order = placed.FindAll(p => !cityKeys.Contains(p.key) && Wanted(p.recipe));
        order.Sort((a, b) => a.recipe.EstimatedLand != b.recipe.EstimatedLand ? b.recipe.EstimatedLand.CompareTo(a.recipe.EstimatedLand) : a.key.CompareTo(b.key));
        var given = new Dictionary<int, MarkKind>();
        var held = new List<(Vector2 at, MarkKind kind)>();
        foreach (var p in order)
        {
            var best = MarkKind.Tooth;
            float most = 0f;
            foreach (var kind in Kinds)
            {
                float suits = Suits(p.recipe, kind);
                if (suits <= 0f || held.Exists(x => x.kind == kind && World.Distance(x.at, p.centre) < ApartKm * 1000f)) continue;
                suits += 0.5f * Seeded.Unit(worldSeed, p.key, Salt + 1 + (int)kind);
                if (suits <= most) continue;
                most = suits;
                best = kind;
            }
            if (most <= 0f) continue;
            given[p.key] = best;
            held.Add((p.centre, best));
        }
        return given;
    }

    sealed class Used
    {
        public IslandShape shape;
        public IslandSites sites;
        public List<Landing> landings;

        public bool Clear(Vector2 at, float r)
        {
            foreach (var s in sites.sites)
                if ((s.at - at).magnitude < s.type.radius * 1.2f + SiteBeside + r) return false;
            foreach (var v in sites.views.vantages)
                if ((v.At - at).magnitude < ViewBeside + r) return false;
            foreach (var s in sites.views.sights)
                if (s.type.place != SightPlace.Sky && (s.at - at).magnitude < ViewBeside + r) return false;
            foreach (var w in shape.ways)
                if (w.NearestWithin(at, r + w.halfWidth + Way.WidestBank + WayBeside, out _, out _)) return false;
            foreach (var river in shape.rivers)
                foreach (var q in river.plan.river)
                    if ((q.at - at).magnitude < r + q.halfWidth + StreamBeside) return false;
            foreach (var f in shape.fields)
                if ((f.at - at).magnitude < f.radius + r) return false;
            foreach (var w in shape.works)
                if ((w.at - at).magnitude < w.radius + w.rim + r) return false;
            return shape.Water == null || !shape.Water.Within(at, r);
        }

        public bool ClearOfLandings(Vector2 at, float r)
        {
            float bearing = IslandShape.Bearing(at), half = Mathf.Asin(Mathf.Clamp01(r / Mathf.Max(at.magnitude, r))) * Mathf.Rad2Deg;
            foreach (var l in landings)
            {
                if ((l.shore - at).magnitude < r + ShoreClear) return false;
                if (Mathf.Abs(Mathf.DeltaAngle(bearing, l.bearing)) < l.arc * 0.5f + half + LandingBeside) return false;
            }
            return true;
        }
    }

    public static IslandMark Lay(IslandShape shape, IslandSites sites, MarkKind kind, Vector2 weatherFrom)
    {
        shape.mark = null;
        if (sites.city != null) return null;
        var used = new Used { shape = shape, sites = sites, landings = IslandCheck.Landings(shape) };
        float reach = shape.recipe.Reach, step = Mathf.Max(IslandFarStep, 2f * reach / FarPoints), highest = 0f;
        var ground = new float[Looks * Looks];
        float cell = 2f * reach / (Looks - 1);
        Vector2 At(int k) => new Vector2(-reach + k % Looks * cell, -reach + k / Looks * cell);
        for (int k = 0; k < ground.Length; k++) highest = Mathf.Max(highest, ground[k] = shape.Height(At(k)));
        int faults = sites.views.Faults(shape).Count;
        float size = 1f;
        for (int n = 0; n < Sizes; n++, size *= SmallerBy)
        {
            var mark = IslandMark.AtSea(kind) ? OffShore(used, kind, weatherFrom, size, step, highest) : OnLand(used, kind, weatherFrom, size, step, highest, ground, At);
            if (mark == null) continue;
            shape.mark = mark;
            if (sites.views.Faults(shape).Count <= faults) return mark;
            shape.mark = null;
        }
        return null;
    }

    const float IslandFarStep = 4f;

    static Vector2 Turned(Vector2 v, float degrees)
    {
        float c = Mathf.Cos(degrees * Mathf.Deg2Rad), s = Mathf.Sin(degrees * Mathf.Deg2Rad);
        return new Vector2(v.x * c - v.y * s, v.x * s + v.y * c);
    }

    static float Wide(MarkKind kind) => kind == MarkKind.Table || kind == MarkKind.Broken ? 1.7f : kind == MarkKind.Horns ? 1.6f : kind == MarkKind.Fingers ? 1.6f : kind == MarkKind.Trees ? 1f : kind == MarkKind.GreatTree ? 0.7f : 0.95f;

    static float Tall(MarkKind kind) => kind == MarkKind.Table ? 0.75f : kind == MarkKind.Broken ? 0.95f : 1f;

    static IslandMark OnLand(Used used, MarkKind kind, Vector2 weatherFrom, float size, float step, float highest, float[] ground, System.Func<int, Vector2> at)
    {
        var shape = used.shape;
        var r = shape.recipe;
        bool trees = IslandMark.OfTrees(kind);
        float least = step * StepsAcross / IslandMark.FinestShare(kind), radius = Mathf.Max(Mathf.Clamp(r.radius * 0.13f, 30f, 120f) * Wide(kind), least * LeastFor) * size;
        if (radius < least) return null;
        float height = Mathf.Clamp(0.55f * highest + 22f, 30f, 130f) * Tall(kind) * Mathf.Lerp(1f, size, 0.5f);
        IslandMark best = null;
        float most = float.MinValue;
        for (int k = 0; k < ground.Length; k++)
        {
            var p = at(k);
            float h = ground[k];
            if (h < 2f || h < highest * 0.35f || shape.Inland(p, out _) < radius * 0.6f + ShoreClear) continue;
            float lee = -Vector2.Dot(p, weatherFrom) / Mathf.Max(r.radius, 1f);
            float score = h / Mathf.Max(highest, 1f) + (trees ? 0.3f : -0.2f) * lee - OffMiddle * p.magnitude / Mathf.Max(r.radius, 1f) + 0.05f * Seeded.Unit(r.seed, k, Salt + 40);
            if (score <= most || !used.Clear(p, radius) || !Dry(shape, p, radius)) continue;
            most = score;
            best = new IslandMark { kind = kind, at = p, axis = kind == MarkKind.Horns || kind == MarkKind.Fingers ? new Vector2(-weatherFrom.y, weatherFrom.x) : weatherFrom, radius = radius, ground = h, height = height };
        }
        if (best == null) return null;
        if (!trees) best.height = Mathf.Max(best.height, Mathf.Min(Mathf.Min(highest * (1f + SeenOver) - best.ground, Tallest), best.radius * Slenderest));
        else best.height = kind == MarkKind.GreatTree ? Mathf.Clamp(best.height * 1.1f, 46f, 80f) : Mathf.Clamp(best.radius * 0.7f, 30f, 44f);
        best.seed = r.seed;
        return best;
    }

    static bool Dry(IslandShape shape, Vector2 at, float r)
    {
        for (int k = 0; k < 12; k++)
            if (shape.Height(at + IslandShape.Compass(k * 30f) * r) < 1f) return false;
        return true;
    }

    static IslandMark OffShore(Used used, MarkKind kind, Vector2 weatherFrom, float size, float step, float highest)
    {
        var shape = used.shape;
        var r = shape.recipe;
        float reach = r.Reach, wide = kind == MarkKind.Stack ? 0.7f : 1.6f;
        float least = step * StepsAcross / IslandMark.FinestShare(kind), radius = Mathf.Max(Mathf.Clamp(r.radius * 0.13f, 34f, 110f) * wide, least * LeastFor) * size;
        if (radius < least) return null;
        float height = Mathf.Clamp(highest * (1f + SeenOver) + 14f, 38f, 110f) * Mathf.Lerp(1f, size, 0.5f);
        for (int k = 0; k < 45; k++)
        {
            var way = Turned(weatherFrom, (k % 2 == 0 ? 1f : -1f) * ((k + 1) / 2) * 5f);
            float shore = reach;
            while (shore > 0f && shape.Height(way * shore) <= 0f) shore -= 4f;
            float off = shore + radius + (kind == MarkKind.Arch ? -radius * 0.25f : Mathf.Max(12f, radius * 0.4f));
            if (shore <= 0f || off + radius > reach - 10f) continue;
            var at = way * off;
            if (!used.Clear(at, radius) || !used.ClearOfLandings(at, radius) || (kind != MarkKind.Arch && !Sea(shape, at, radius))) continue;
            return new IslandMark { kind = kind, at = at, axis = way, radius = radius, ground = 0f, height = height };
        }
        return null;
    }

    static bool Sea(IslandShape shape, Vector2 at, float r)
    {
        for (int k = 0; k < 12; k++)
            if (shape.Height(at + IslandShape.Compass(k * 30f) * r) > 0f) return false;
        return true;
    }
}
