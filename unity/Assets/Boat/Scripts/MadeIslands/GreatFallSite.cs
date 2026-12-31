// Where a world's great fall is (634, -great-fall): of the peaty islands (moor, then wet pine wood) two to three hours' sail from home by the ship, the nearest whose river has a flat reach long enough to gather water and then drops far enough for a fall and the gorge it has left. Asked of the world's seed alone, so it is the same in every game of that world, and of nobody but such an island. Its river's course is asked for here, from its head to the sea.
using System.Collections.Generic;
using UnityEngine;

public sealed class GreatFallSite
{
    public const float Nearest = 14000f, Farthest = 50000f, Smallest = 200f, Lowest = 25f, Peaty = 0.7f, GathersFor = 70f, GorgeLeast = 34f, GorgeMost = 170f, GorgeBest = 60f, Runs = 0.02f, StepEvery = 4f, HalfAbove = 3.2f, FlatWithin = 5f, Steepest = 0.17f, StraightTo = 95f, AheadFor = 44f, Within = 1.4f, RunsOffLeast = 6f;
    public const int Tries = 12;

    public readonly GorgePlan plan;
    public readonly List<RiverAsked> asked;

    GreatFallSite(GorgePlan plan, List<RiverAsked> asked) => (this.plan, this.asked) = (plan, asked);

    static readonly Dictionary<int, int> chosen = new();

    public static List<PlacedIsland> Could(int seed, IReadOnlyList<PlacedIsland> placed, Vector2 home, System.Func<PlacedIsland, bool> free)
    {
        var all = new List<PlacedIsland>();
        foreach (var p in placed)
        {
            float off = (p.centre - home).magnitude;
            if (off > Nearest && off < Farthest && p.recipe.radius > Smallest && p.recipe.peak > Lowest && TornFall.Peat(p.recipe.biome.id) >= Peaty && free(p)) all.Add(p);
        }
        float Rank(PlacedIsland p) => (p.centre - home).magnitude + (p.recipe.biome.id == "moor" ? 0f : Farthest);
        all.Sort((a, b) => Rank(a).CompareTo(Rank(b)) is var by && by != 0 ? by : a.key.CompareTo(b.key));
        return all;
    }

    public static int KeyOf(MadeIslands source, int seed)
    {
        lock (chosen)
            if (chosen.TryGetValue(seed, out int known)) return known;
        int found = 0;
        foreach (var p in Could(seed, source.PlacedIn(seed), IslandPlan.Home(seed).centre, q => source.GrantOf(seed, q) != SiteGrant.City))
        {
            var (shape, sites) = source.SettledOf(seed, p);
            if (Of(shape, sites, GroundOf(shape)) == null) continue;
            found = p.key;
            break;
        }
        lock (chosen) chosen[seed] = found;
        return found;
    }

    public static (Vector2 at, float bearing)? Before(MadeIslands source, int seed, float least)
    {
        if (!IslandWorld.Current.GreatFalls || !IslandWorld.Current.TornFalls || KeyOf(source, seed) is not (var key and not 0)) return null;
        var p = source.PlacedIn(seed).Find(q => q.key == key);
        var (shape, sites) = source.SettledOf(seed, p);
        var great = Of(shape, sites, GroundOf(shape)).Laid(shape, shape.Height);
        float High(Vector2 at) => shape.Height(at - p.centre);
        foreach (var shore in new Vector2?[] { p.centre + great.way[0], p.centre + great.course.At(great.course.Length).at, OffAShore.ShoreToward(High, p.centre, p.centre + great.way[0], p.recipe.Reach) })
            if (shore is { } s && OffAShore.Of(High, s, least) is { } lies) return lies;
        return null;
    }

    public static bool Is(MadeIslands source, int seed, PlacedIsland p) => IslandWorld.Current.GreatFalls && IslandWorld.Current.TornFalls && TornFall.Peat(p.recipe.biome.id) >= Peaty && p.recipe.radius > Smallest && KeyOf(source, seed) == p.key;

    public static MadeGround GroundOf(IslandShape shape)
    {
        float half = Mathf.Ceil(shape.recipe.Reach / 8f) * 8f;
        new IslandPlan { half = half, radius = shape.recipe.radius }.GridPoints(out float step);
        return new MadeGround(shape, half, step);
    }

    public static GreatFallSite Of(IslandShape shape, IslandSites sites, IMadeGround ground)
    {
        var could = new List<(float cost, GorgePlan plan, List<Vector2> line, int lip, float gorge)>();
        float Height(Vector2 p) => ground.Shape(p, out _, out _, out _);
        foreach (var river in shape.rivers)
        {
            if (river.plan.HasGorge || IslandRivers.Lived(sites, ground, river.plan)) continue;
            var line = Line(river.plan);
            for (int lip = (int)(GathersFor / StepEvery); lip < line.Count; lip++)
            {
                if (!Fits(line, lip, Height, out float gorge)) continue;
                could.Add((Mathf.Abs(gorge - GorgeBest) + 0.15f * Mathf.Abs(lip * StepEvery - 100f), river.plan, line, lip, gorge));
            }
        }
        could.Sort((a, b) => a.cost.CompareTo(b.cost) is var by && by != 0 ? by : a.lip.CompareTo(b.lip));
        for (int k = 0; k < Mathf.Min(could.Count, Tries); k++)
        {
            var site = new GreatFallSite(could[k].plan, Asked(could[k].line, could[k].lip, could[k].gorge, Height));
            if (Falls(site.Course(SeedOf(shape)))) return site;
        }
        return null;
    }

    static bool Falls(RiverCourse course)
    {
        var fall = course.falls[0];
        float Under(float gone) => fall.foot - course.At(fall.lip * RiverCourse.Every + gone).level;
        return fall.High > GreatFall.High - Within && fall.High < GreatFall.High + Within && Under(12f) < Within * 1.5f && Under(30f) < RunsOffLeast;
    }

    static List<Vector2> Line(GorgePlan plan)
    {
        var to = new List<Vector2> { plan.river[0].at };
        float left = StepEvery;
        for (int k = 1; k < plan.river.Count; k++)
        {
            Vector2 a = plan.river[k - 1].at, b = plan.river[k].at;
            float length = (b - a).magnitude, on = 0f;
            while (length - on >= left)
            {
                on += left;
                to.Add(Vector2.Lerp(a, b, on / length));
                left = StepEvery;
            }
            left -= length - on;
        }
        var way = (to[to.Count - 1] - to[Mathf.Max(to.Count - 4, 0)]).normalized;
        for (int k = 0; k < 5; k++) to.Add(to[to.Count - 1] + way * StepEvery);
        return to;
    }

    static bool Fits(List<Vector2> line, int lip, System.Func<Vector2, float> height, out float gorge)
    {
        gorge = 0f;
        float top = height(line[lip]) - 0.6f, foot = top - GreatFall.High;
        if (foot < 1.5f || height(line[lip - (int)(GathersFor / StepEvery)]) > top + 7f) return false;
        for (int k = lip + 3; k < line.Count; k++)
        {
            gorge = (k - lip) * StepEvery;
            if (gorge > GorgeMost) return false;
            if (height(line[k]) < foot + 0.8f - gorge * Runs) break;
            if (k == line.Count - 1) return false;
        }
        if (gorge < GorgeLeast) return false;
        var way = (line[Mathf.Min(lip + 8, line.Count - 1)] - line[lip - 4]).normalized;
        var side = new Vector2(-way.y, way.x);
        for (int k = lip + 5; k <= lip + (int)(AheadFor / StepEvery) && k + 2 < line.Count; k++)
            if (Vector2.Dot((line[k + 2] - line[k - 2]).normalized, way) < GreatFall.StillAhead) return false;
        for (int k = -1; k <= 1; k += 2)
            foreach (float off in new[] { 12f, 22f })
                if (Mathf.Abs(height(line[lip] + side * (k * off)) - top) > FlatWithin) return false;
        return true;
    }

    static List<RiverAsked> Asked(List<Vector2> line, int lip, float gorge, System.Func<Vector2, float> height)
    {
        var way = (line[Mathf.Min(lip + 7, line.Count - 1)] - line[lip - 5]).normalized;
        Vector2 at = line[lip];
        float top = height(at) - 0.6f, foot = top - GreatFall.High;
        var asked = new List<RiverAsked>();
        var natural = RiverRules.Down(line, height);
        float Gone(Vector2 p) => Vector2.Dot(p - at, way);
        int last = lip * (int)StepEvery / (int)RiverRules.Every;
        for (int k = 0; k < last - 1; k++)
        {
            var a = natural[k];
            float before = (a.at - at).magnitude;
            if (before < 24f) continue;
            asked.Add(new RiverAsked(a.at.x, a.at.y, Mathf.Max(a.level, top + before * 0.006f), Mathf.Min(RiverRules.HalfAfter(140f + k * RiverRules.Every), HalfAbove), 0.7f));
        }
        void Straight(float ahead, float level, float half, float falls = 0f)
        {
            var p = at + way * ahead;
            asked.Add(new RiverAsked(p.x, p.y, level, half, 0f, false, falls));
        }
        Straight(-17f, top + 0.14f, HalfAbove);
        Straight(-9f, top + 0.05f, 4.6f);
        Straight(0f, top, GreatFall.Half / 0.8f, GreatFall.High);
        Straight(9f, foot - 0.01f, 5f);
        Straight(20f, foot - 0.05f, 4.2f);
        float down = foot - 0.1f, slope = Runs;
        for (int k = last + 1; k < natural.Count; k++)
        {
            var a = natural[k];
            float gone = Gone(a.at);
            if (gone < 32f) continue;
            down = Mathf.Min(foot - slope * gone, Mathf.Min(down - 0.03f, a.level));
            bool sandy = a.sandy;
            asked.Add(new RiverAsked(a.at.x, a.at.y, down, sandy ? 3.6f : 3.4f, gone < StraightTo ? 0f : 0.6f, sandy));
        }
        for (int k = asked.Count - 2; asked[k].falls <= 0f; k--)
        {
            var a = asked[k];
            a.level = Mathf.Min(a.level, asked[k + 1].level + Steepest * (asked[k + 1].at - a.at).magnitude);
            asked[k] = a;
        }
        return asked;
    }

    static int SeedOf(IslandShape shape) => shape.recipe.seed * 31 + 634;

    public GreatFall Laid(IslandShape shape, System.Func<Vector2, float> height) => new(SeedOf(shape), Course(SeedOf(shape)), height);

    RiverCourse Course(int seed)
    {
        var course = new RiverCourse("great fall", seed, asked) { plain = true, finely = true };
        var fall = course.falls[0];
        fall.bent = true;
        course.falls[0] = fall;
        return course;
    }
}
