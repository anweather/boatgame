using System.Collections.Generic;
using UnityEngine;

// The ordinary islands' streams made rivers by the river rules (#1756, -river-to-follow): each line the island maker lets water run down, the longest first, handed to RiverRules, and the island's ground wrapped in a RiverGround. A line that comes over a cliff becomes a river from the cliff's foot on. Left as they are: a great city's island, an island where nothing would live at the water (glass, salt, bones, ice), a gorge with its own falls, a line too short to walk, one whose lower part would heap a bank over lower ground, stand over its own bank or cut deep into a ridge (RiverJudge; where only its upper part would, the river begins below that), one that runs through a place somebody lives, and all past what one island's wait allows.
public static class IslandRivers
{
    public const float Shortest = 140f, MostOfAll = 2600f, FromAPlace = 22f, APlace = 45f, IntoTheSea = 16f, LeastDrop = 1.5f, HighestBank = 2.5f, BesideIt = 12f, DropBeside = 8f, Cliff = 0.42f, CliffOver = 26f;
    public const float ClearOf = 2f;
    public const float Swings = 9f, SwingsFree = 0.25f, SwingsNot = 0.75f, BeginsBelow = 10f;
    public const int MostLines = 3, Every = 6, LoweredMost = 4;

    public enum Left { No, City, Gorge, Short, Cliff, Lived, Flat, Broken, Lifeless, Enough }

    static readonly string[] north = { "downs", "moor", "pines", "thorn" }, warm = { "jungle", "palms", "bamboo", "mangrove", "birdmount", "organ" };

    public static RiverGround Of(IslandShape shape, IslandSites sites, IMadeGround ground, List<(GorgePlan line, Left why)> said = null, bool great = false)
    {
        if (sites?.city != null || shape.rivers.Count == 0) return null;
        if (CladOf(shape.recipe.biome.id) == RiverClad.Bare)
        {
            foreach (var r in shape.rivers) Tell(said, r.plan, Left.Lifeless);
            return null;
        }
        float Natural(Vector2 p) => ground.Shape(p, out _, out _, out _);
        var site = great ? GreatFallSite.Of(shape, sites, ground) : null;
        var fall = site?.Laid(shape.recipe.seed * 31 + 634, Natural);
        System.Func<Vector2, float> Height = fall != null ? fall.Carved : Natural;
        var lines = new List<Line>();
        foreach (var r in shape.rivers)
        {
            if (r.plan == site?.plan) Tell(said, r.plan, Left.No);
            else if (r.plan.HasGorge) Tell(said, r.plan, Left.Gorge);
            else if (Under(r.plan, said) is { } under) lines.Add(new Line { plan = under, way = Way(under), least = WhyNot(sites, ground, under) });
        }
        lines.Sort((x, y) => Long(y.plan).CompareTo(Long(x.plan)));
        while (true)
        {
            var taken = Taken(lines, shape.recipe.seed, Height);
            if (taken.Count == 0 && fall == null) break;
            var stills = new List<RiverStill>();
            foreach (var line in taken) stills.Add(RiverRules.Head(line.course));
            var courses = taken.ConvertAll(l => l.course);
            if (fall != null)
            {
                courses.Insert(0, fall.course);
                stills.Insert(0, RiverRules.Head(fall.course));
                stills.Add(fall.Pool());
            }
            var land = new RiverLand(shape.recipe.seed, Height, courses, stills) { great = fall, sea = p => ground.GroundAt(p) == MadeLook.Sea, clad = CladOf(shape.recipe.biome.id), biome = shape.recipe.biome.id };
            foreach (var line in taken) RiverRules.WithFalls(land, line.course);
            if (fall != null) land.walls.Add(fall.Wall());
            bool sound = true;
            foreach (var line in taken) sound &= !Begins(line, RiverJudge.Sound(land, line.course));
            if (!sound) continue;
            foreach (var line in lines) Tell(said, line.plan, line.why);
            return new RiverGround(ground, land, true);
        }
        foreach (var line in lines) Tell(said, line.plan, line.why);
        return null;
    }

    sealed class Line
    {
        public GorgePlan plan;
        public List<Vector2> way;
        public float come;
        public int lowered;
        public Left least, why;
        public RiverCourse course;
    }

    static List<Line> Taken(List<Line> lines, int seed, System.Func<Vector2, float> height)
    {
        var taken = new List<Line>();
        float all = 0f;
        foreach (var line in lines)
        {
            line.course = null;
            while (true)
            {
                line.why = line.least != Left.No ? line.least : taken.Count >= MostLines || taken.Count > 0 && all + Long(line.way) > MostOfAll ? Left.Enough : Left.No;
                if (line.why != Left.No) break;
                line.course = new RiverCourse("stream " + (taken.Count + 1), seed * 31 + 1756 + 100 * taken.Count, Held(RiverRules.Down(line.way, height, line.come), height)) { plain = true, walled = true, finely = taken.Count == 0 };
                if (Begins(line, Perched(line.course, height))) continue;
                if (line.course.steps[0].level < LeastDrop) line.least = line.why = Left.Flat;
                break;
            }
            if (line.why != Left.No) continue;
            all += Long(line.way);
            taken.Add(line);
        }
        return taken;
    }

    static List<RiverAsked> Held(List<RiverAsked> asked, System.Func<Vector2, float> height)
    {
        for (int k = 1; k + 1 < asked.Count; k++)
        {
            var a = asked[k];
            var way = (asked[k + 1].at - asked[k - 1].at).normalized;
            var side = new Vector2(-way.y, way.x) * Swings;
            float here = height(a.at), stands = Mathf.Max(Mathf.Abs(height(a.at + side) - here), Mathf.Abs(height(a.at - side) - here)) / Swings;
            a.swing *= 1f - RiverNoise.Ease(SwingsFree, SwingsNot, stands);
            asked[k] = a;
        }
        return asked;
    }

    static bool Begins(Line line, int step)
    {
        if (step <= 0) return false;
        float from = step * RiverCourse.Every + BeginsBelow, gone = 0f;
        if (from < line.course.Length)
        {
            var at = line.course.At(from).at;
            int next = 1;
            float least = float.MaxValue;
            for (int k = 1; k < line.way.Count; k++)
            {
                Vector2 a = line.way[k - 1], ab = line.way[k] - a;
                float away = (a + ab * Mathf.Clamp01(Vector2.Dot(at - a, ab) / Mathf.Max(ab.sqrMagnitude, 1e-6f)) - at).sqrMagnitude;
                if (away < least) (least, next) = (away, k);
            }
            for (int k = 1; k < next; k++) gone += (line.way[k] - line.way[k - 1]).magnitude;
            line.way = line.way.GetRange(next, line.way.Count - next);
            line.come += gone;
        }
        else line.way.Clear();
        if (line.way.Count < 2 || Long(line.way) < Shortest || ++line.lowered > LoweredMost) (line.least, line.why, line.course) = (Left.Broken, Left.Broken, null);
        return true;
    }

    public static void Seen(IslandPlan plan)
    {
        if (plan.made is not MadeGround ground || ground.shape.rivers.Count == 0) return;
        var streams = new StreamsFromAfar();
        var lines = ground.shape.rivers.ConvertAll(r => r.plan);
        lines.Sort((a, b) => Long(b).CompareTo(Long(a)));
        float all = 0f;
        for (int k = 0; k < lines.Count; k++)
        {
            bool river = k < MostLines && CladOf(ground.shape.recipe.biome.id) != RiverClad.Bare && Long(lines[k]) >= Shortest && (k == 0 || all + Long(lines[k]) <= MostOfAll);
            if (river) all += Long(lines[k]);
            streams.Add(lines[k].river.ConvertAll(r => r.at), river);
        }
        ground.Streams = streams;
    }

    public static void Give(IslandPlan plan, IslandShape shape, IslandSites sites, bool great = false)
    {
        if (Of(shape, sites, plan.made, null, great) is not { } rivered) return;
        plan.made = rivered;
        if (plan.planted == null) return;
        foreach (var course in rivered.land.courses)
            for (int k = Every; k < course.steps.Length; k += Every)
                plan.planted.Add(course.steps[k - Every].at, course.steps[k].at, course.steps[k].half + ClearOf);
        if (rivered.land.great is { } fall)
        {
            plan.planted.rounds.Add(new PlantedIsland.Round { at = fall.Out(new Vector2(0f, 8f)), reach = 25f });
            for (int k = 1; k < fall.way.Count; k++) plan.planted.Add(fall.way[k - 1], fall.way[k], GreatFall.WayHalf + 0.5f);
        }
        foreach (var still in rivered.land.stills) plan.planted.rounds.Add(new PlantedIsland.Round { at = still.at, reach = Mathf.Max(still.half.x, still.half.y) + ClearOf });
    }

    static int Perched(RiverCourse course, System.Func<Vector2, float> height)
    {
        for (int k = course.steps.Length - 1; k >= 0; k -= 6)
        {
            var s = course.steps[k];
            var side = new Vector2(-s.way.y, s.way.x) * BesideIt;
            if (s.level - Mathf.Max(height(s.at), 0f) > HighestBank || s.level - Mathf.Min(height(s.at + side), height(s.at - side)) > DropBeside && s.level > DropBeside) return k + 6;
        }
        return 0;
    }

    static RiverClad CladOf(string biome) => System.Array.IndexOf(north, biome) >= 0 ? RiverClad.North : System.Array.IndexOf(warm, biome) >= 0 ? RiverClad.Warm : RiverStrange.Of(biome);

    static Left WhyNot(IslandSites sites, IMadeGround ground, GorgePlan line)
    {
        if (Long(line) < Shortest) return Left.Short;
        if (line.river[0].bed - line.river[^1].bed < LeastDrop) return Left.Flat;
        if (Lived(sites, ground, line)) return Left.Lived;
        return Left.No;
    }

    static bool Tell(List<(GorgePlan line, Left why)> said, GorgePlan line, Left why)
    {
        said?.Add((line, why));
        return true;
    }

    static GorgePlan Under(GorgePlan line, List<(GorgePlan line, Left why)> said)
    {
        int from = 0;
        for (int k = 0; k < line.river.Count; k++)
        {
            float gone = 0f;
            for (int n = k + 1; n < line.river.Count && gone < CliffOver; n++)
            {
                gone += (line.river[n].at - line.river[n - 1].at).magnitude;
                if (gone >= CliffOver * 0.5f && line.river[k].bed - line.river[n].bed > Cliff * Mathf.Max(gone, CliffOver)) from = n;
            }
        }
        if (from == 0) return line;
        var under = new GorgePlan();
        under.river.AddRange(line.river.GetRange(from, line.river.Count - from));
        if (Long(under) >= Shortest) return under;
        Tell(said, line, Long(line) < Shortest ? Left.Short : Left.Cliff);
        return null;
    }

    public static bool Lived(IslandSites sites, IMadeGround ground, GorgePlan line)
    {
        foreach (var p in line.river)
        {
            if (sites != null && sites.sites.Exists(s => s.type.kind == SiteKind.Settlement && (s.at - p.at).magnitude < APlace)) return true;
            if (ground is not HomesLand homes) continue;
            if (Built(homes, p.at)) return true;
        }
        return false;
    }

    static bool Built(HomesLand homes, Vector2 round)
    {
        for (int k = 0; k < 9; k++)
            if (homes.Bare(round + new Vector2(k % 3 - 1, k / 3 - 1) * FromAPlace)) return true;
        return false;
    }

    static float Long(List<Vector2> line)
    {
        float sum = 0f;
        for (int k = 1; k < line.Count; k++) sum += (line[k] - line[k - 1]).magnitude;
        return sum;
    }

    public static float Long(GorgePlan line)
    {
        float sum = 0f;
        for (int k = 1; k < line.river.Count; k++) sum += (line.river[k].at - line.river[k - 1].at).magnitude;
        return sum;
    }

    static List<Vector2> Way(GorgePlan plan)
    {
        const float Apart = 12f;
        var line = new List<Vector2> { plan.river[0].at };
        for (int k = 1; k < plan.river.Count; k++)
            if (k == plan.river.Count - 1 || (plan.river[k].at - line[^1]).magnitude >= Apart) line.Add(plan.river[k].at);
        if (line.Count > 1 && plan.river[^1].bed < 0.5f) line.Add(line[^1] + (line[^1] - line[^2]).normalized * IntoTheSea);
        return line;
    }
}
