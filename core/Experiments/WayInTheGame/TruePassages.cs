using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

// The passages a crew of the game truly has (brief 536): of five worlds to each of its three nearest within a raft's reach, from every third island, at two mornings of that world's own weather, a fog waited out. How far off each land is raised from a raft's deck by its own height and trees, the world's curve and the air of that hour (the bar of LandSigns: two dots high, four wide, not lost in the air); whether it has a cloud, a lagoon under it and people; and how many scripted crews arrive.
public static class TruePassages
{
    public const float Eye = 2f, Trees = 16f, BareTop = 3f, Farthest = 40000f, RaftReach = 25000f, Birds = 1500f, Radius = WorldShapes.NewGameKm * 1000f;
    const int Nearest = 3, Mornings = 2, EachIsle = 3;

    public sealed class One
    {
        public WayPassage passage;
        public float water, raised, away, top;
        public bool otherLand;
        public PassageSigns.Settings by;
        public Told[] told;
    }

    sealed class Isle
    {
        public Vector2 centre;
        public float radius, top;
        public bool cloud, lagoon, lived;
    }

    static bool Raised(Isle p, float away, Air air)
    {
        float near = Mathf.Max(away, 1f);
        return (p.top - LandSigns.Hidden(Eye, near, Radius)) / near >= LandSigns.LeastTall && 2f * p.radius / near >= LandSigns.LeastWide && 0.4f * air.Seen(near) >= LandSigns.LeastContrast;
    }

    static float RaisedAt(Isle p, Air air, float fogged)
    {
        float low = 0f, high = Mathf.Min(Farthest, fogged);
        for (int k = 0; k < 14; k++)
        {
            float mid = 0.5f * (low + high);
            if (Raised(p, mid, air)) low = mid;
            else high = mid;
        }
        return low;
    }

    static List<Isle> Isles(int seed)
    {
        var placed = IslandLayout.All(seed, IslandWorld.Current.HandMade(seed));
        var sites = WorldSites.Make(seed, placed);
        var list = new List<Isle>();
        foreach (var plan in new[] { IslandPlan.Home(seed), IslandPlan.Forest(seed) })
        {
            var seen = new IslandSeen(plan);
            list.Add(new Isle { centre = plan.centre, radius = LandCloud.RadiusOf(seen), top = LandCloud.HighestOf(seen) + Trees, cloud = LandCloud.Of(seen, 0.75f, 1400f).Any, lived = list.Count == 0 });
        }
        var made = new Isle[placed.Count];
        Parallel.For(0, placed.Count, i =>
        {
            var p = placed[i];
            var seen = new IslandSeen(MadeIslands.Outline(p));
            var cloud = LandCloud.Of(seen, 0.75f, 1400f);
            bool green = false;
            if (cloud.Any)
            {
                var (shallow, land) = LandUnder.Shares(seen.Height, seen.centre + cloud.aside, cloud.reach * LandCloud.SeenWide);
                var under = LandUnder.Of(shallow, land);
                green = under.y > 1.6f * under.x;
            }
            bool people = sites.GrantOf(p) == SiteGrant.City || IslandMaker.Settle(IslandMaker.Fitted(p.recipe, out _), sites.GrantOf(p), sites.OrderOf(p)).sites.Any(s => s.type.kind == SiteKind.Settlement);
            made[i] = new Isle { centre = p.centre, radius = p.recipe.radius, top = p.recipe.peak + (p.recipe.biome.growth.Length > 0 ? Trees : BareTop), cloud = cloud.Any, lagoon = green, lived = people };
        });
        list.AddRange(made);
        return list;
    }

    public static string Lagoons()
    {
        var said = new StringBuilder();
        for (int seed = 1; seed <= 7; seed += 6)
            foreach (var p in IslandLayout.All(seed, IslandWorld.Current.HandMade(seed)))
            {
                var seen = new IslandSeen(MadeIslands.Outline(p));
                var cloud = LandCloud.Of(seen, 0.75f, 1400f);
                if (!cloud.Any) continue;
                var (shallow, land) = LandUnder.Shares(seen.Height, seen.centre + cloud.aside, cloud.reach * LandCloud.SeenWide);
                if (shallow > 0.12f) said.AppendLine(F("seed {0} at {1:0}, {2:0}: {3:0} m round, {4:0} m high, shallow {5:0.00}, land {6:0.00}", seed, p.centre.x, p.centre.y, p.recipe.radius, seen.peak, shallow, land));
            }
        return said.ToString();
    }

    static (Air air, float see) AirAt(int seed, Vector2 at, double world, WeatherCells.Systems systems, out float cover)
    {
        var m = WeatherAhead.At(seed, at, world, PaceSettings.Default, 0f, Sky.DefaultLatitude, systems);
        var seen = m.local.Seen;
        cover = Mathf.Clamp01(Mathf.Max(seen.overcast, seen.mid));
        return (Air.Of(Air.Clear, seen.Dark, seen.rainSheet, seen.humidity, 0f, 0f, 0f, Sky.Murk(seen), Color.white), m.fog > 0.1f ? m.see : Farthest);
    }

    public static List<One> Of(int seed)
    {
        var isles = Isles(seed);
        var pace = PaceSettings.Default;
        var all = new List<(Isle a, Isle b)>();
        foreach (var a in isles.Where((_, i) => i % EachIsle == 0))
            all.AddRange(isles.Where(b => b != a).Select(b => (b, water: World.Distance(a.centre, b.centre) - a.radius - b.radius)).Where(x => x.water is > 1500f and < RaftReach).OrderBy(x => x.water).Take(Nearest).Select(x => (a, x.b)));
        var made = new One[all.Count * Mornings];
        Parallel.For(0, made.Length, i =>
        {
            var (a, b) = all[i / Mornings];
            var systems = new WeatherCells.Systems();
            int morning = i % Mornings;
            double world = WeatherAhead.DayBegins(2 + 3 * morning + i % 7, pace) + pace.DaySeconds * 7.5 / 24.0;
            var way = World.Offset(a.centre, b.centre).normalized;
            Vector2 start = a.centre + way * (a.radius + WayPassage.OffTheBeach);
            var (air, see) = AirAt(seed, World.Wrap(start), world, systems, out float _);
            for (int waits = 0; waits < 40 && see < Farthest; waits++) (air, see) = AirAt(seed, World.Wrap(start), world += 60.0, systems, out float _);
            float raised = Mathf.Max(RaisedAt(b, air, see), 60f), length = World.Distance(a.centre, b.centre);
            const float each = 1200f;
            var covers = new float[Mathf.CeilToInt(length / BoatPace.Raft * Sailor.Patience / each) + 2];
            var raises = new float[covers.Length];
            for (int k = 0; k < covers.Length; k++)
            {
                var (then, sees) = AirAt(seed, World.Wrap(start + way * Mathf.Min(k * each * BoatPace.Raft, length)), world + k * each, systems, out covers[k]);
                raises[k] = Mathf.Max(RaisedAt(b, then, sees), 60f);
            }
            float Then(float[] of, float seconds)
            {
                float at = Mathf.Clamp(seconds / each, 0f, of.Length - 1.001f);
                return Mathf.Lerp(of[(int)at], of[(int)at + 1], at - (int)at);
            }
            var by = PassageSigns.Settings.Usual;
            by.landHigh = LandSigns.LeastTall;
            by.landWide = LandSigns.LeastWide;
            by.birdsOut = Birds;
            by.cloudSeen = Mathf.Min(21000f, RaisedAt(new Isle { top = 1800f, radius = b.radius }, air, see));
            by.greenSeen = by.cloudSeen * 0.6f;
            by.smokeSeen = Mathf.Min(8000f, by.cloudSeen);
            var p = new WayPassage(seed, i, new WayPassage.Between { from = a.centre, fromRadius = a.radius, to = b.centre, radius = b.radius, top = b.top, reach = raised, lagoon = b.lagoon, cloud = b.cloud, lived = b.lived, covered = t => Then(covers, t), raised = t => Then(raises, t) });
            float away = p.ToShore(p.start);
            bool other = false;
            foreach (var c in isles)
                if (c != a && c != b && World.Distance(c.centre, World.Wrap(start + way * (0.5f * away))) - c.radius < RaisedAt(c, air, see)) other = true;
            made[i] = new One { passage = p, water = away, raised = raised, away = Mathf.Max(0f, away - raised), top = b.top, by = by, otherLand = other };
        });
        Console.Error.WriteLine($"seed {seed}: {isles.Count} islands, {made.Length} passages");
        return made.ToList();
    }

    const Knows Signs = Knows.LowSun | Knows.Board | Knows.Star | Knows.Swell | Knows.Foam | Knows.Birds | Knows.Cloud | Knows.Green | Knows.Smoke, WithMark = Signs | Knows.Mark;

    static void Sail(List<One> of)
    {
        var crews = new[] { (Knows.Nothing, false), (Signs, false), (WithMark, false), (WithMark, true) };
        Parallel.For(0, of.Count, i => of[i].told = crews.Select(c => Sailor.Sail(of[i].passage, c.Item1, c.Item2, of[i].by)).ToArray());
    }

    static float Arrive(List<One> of, int crew) => 100f * of.Count(o => o.told[crew].arrived) / Mathf.Max(of.Count, 1);

    static float Lost(List<One> of, int crew) => 100f * of.Count(o => o.told[crew].lost > 600f) / Mathf.Max(of.Count, 1);

    static string F(string how, params object[] of) => string.Format(CultureInfo.InvariantCulture, how, of);

    static string Row(string name, List<One> of)
    {
        if (of.Count == 0) return F("| {0} | 0 | | | | | | | |", name);
        var hidden = of.Where(o => o.away > 0f).ToList();
        return F("| {0} | {1} | {2:0}% | {3:0.0} km | {4:0}% | {5:0}% | {6:0}% | {7:0}% | {8:0}% |", name, of.Count, 100f * (of.Count - hidden.Count) / of.Count, hidden.Count == 0 ? 0f : hidden.Select(o => o.away / 1000f).OrderBy(x => x).ElementAt(hidden.Count / 2), Arrive(of, 0), Lost(of, 0), Lost(of, 1), Lost(of, 2), Lost(of, 3));
    }

    public static string Table()
    {
        const string Head = "| passages | how many | seen from the shore one leaves | of the rest, sailed blind (the middle) | who guesses arrives | who guesses is lost over ten minutes | with the game's signs, no mark | and the mark | two who share |\n|---|---|---|---|---|---|---|---|---|";
        var every = Enumerable.Range(1, 5).SelectMany(Of).ToList();
        Sail(every);
        var said = new StringBuilder();
        void Say(string name, Func<One, bool> which) => said.AppendLine(Row(name, every.Where(which).ToList()));
        said.AppendLine("## By how much water lies between\n").AppendLine(Head);
        foreach (var (from, to) in new[] { (0f, 4f), (4f, 8f), (8f, 12f), (12f, 25f) }) Say(F("{0:0} to {1:0} km", from, to), o => o.water >= from * 1000f && o.water < to * 1000f);
        Say("all", _ => true);
        said.AppendLine("\n## By how high the land is that one sails for\n").AppendLine(Head);
        foreach (var (name, from, to) in new[] { ("low: under 25 m with its trees", 0f, 25f), ("25 to 60 m", 25f, 60f), ("60 to 150 m", 60f, 150f), ("over 150 m", 150f, 1e6f) }) Say(name, o => o.top >= from && o.top < to);
        said.AppendLine("\n## By how much of the way no eye sees the land\n").AppendLine(Head);
        foreach (var (name, from, to) in new[] { ("none", -1f, 0.001f), ("under 1 km", 0.001f, 1f), ("1 to 3 km", 1f, 3f), ("3 to 6 km", 3f, 6f), ("over 6 km", 6f, 99f) }) Say(name, o => o.away / 1000f > from - 0.0005f && o.away / 1000f <= to);
        said.AppendLine("\n## By how far off the land is raised that morning\n").AppendLine(Head);
        foreach (var (name, from, to) in new[] { ("under 3 km: haze, rain or a very low island", 0f, 3f), ("3 to 7 km", 3f, 7f), ("7 to 12 km", 7f, 12f), ("over 12 km", 12f, 99f) }) Say(name, o => o.raised >= from * 1000f && o.raised < to * 1000f);
        said.AppendLine("\n## Both at once\n").AppendLine(Head);
        Say("over 8 km of water, raised under 5 km", o => o.water > 8000f && o.raised < 5000f);
        Say("over 8 km of water, raised further out", o => o.water > 8000f && o.raised >= 5000f);
        Say("under 8 km of water, raised under 5 km", o => o.water <= 8000f && o.raised < 5000f);
        Say("under 8 km of water, raised further out", o => o.water <= 8000f && o.raised >= 5000f);
        var blind = every.Where(o => o.away > 0f).ToList();
        said.AppendLine(F("\nOf {0} passages {1} are hidden at the start; on {2:0}% of those another island is in sight half way. {3:0}% have a cloud over the land sailed for, {4:0}% a plain green under it, {5:0}% people. Land is raised at {6:0.0} km in the middle, a tenth of them under {7:0.0}. The cover is over 0.7 on {8:0}% of the mornings.",
            every.Count, blind.Count, 100f * blind.Count(o => o.otherLand) / Mathf.Max(blind.Count, 1), 100f * every.Count(o => o.passage.cloud) / every.Count, 100f * every.Count(o => o.passage.lagoon) / every.Count, 100f * every.Count(o => o.passage.lived) / every.Count,
            every.Select(o => o.raised / 1000f).OrderBy(x => x).ElementAt(every.Count / 2), every.Select(o => o.raised / 1000f).OrderBy(x => x).ElementAt(every.Count / 10), 100f * every.Count(o => o.passage.Overcast(0f) > 0.7f) / every.Count));
        return said.ToString();
    }
}
