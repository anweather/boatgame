// Land before it is seen: how many of 300 islands of seeds 1 to 5 give a crew anything at all from 15, 20 and 30 km by day and by night, today and with the signs of LandSigns; and drawn horizons, some with land under them and some without. dotnet run --project core/Experiments/LandSignsTrial -c Release -- <numbers|draw> <folder>
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

public static class Program
{
    const float Eye = 2f, Trees = 16f, TodaysCloudWide = 2800f, TodaysCloudTop = 2200f, Gather = 24000f, Fades = 6000f;
    public const float Radius = WorldShapes.NewGameKm * 1000f;
    const string Burning = "cone";
    const int Each = 60, Bearings = 4, DrawnClouds = 4;
    static readonly float[] From = { 15000f, 20000f, 30000f };
    static readonly Air clear = Air.Of(Air.Clear, 0f, 0f, 0.2f, 0f, 0f, 0f, 0f, Color.white), damp = Air.Of(Air.Clear, 0f, 0f, 0.7f, 0f, 0f, 0f, 0f, Color.white);

    sealed class World1
    {
        public int seed;
        public List<PlacedIsland> placed;
        public WorldSites sites;
        public List<PlacedIsland> sample;
        public Dictionary<int, LandPeople> people = new();
    }

    public static int Main(string[] args)
    {
        PlanFacesFilled.Fill();
        Directory.CreateDirectory(args[1]);
        if (args[0] == "draw") Horizons.Draw(args[1], int.Parse(args[2]));
        else Numbers(args[1]);
        return 0;
    }

    static World1 Made(int seed)
    {
        var w = new World1 { seed = seed, placed = IslandLayout.All(seed, IslandWorld.Current.HandMade(seed)) };
        w.sites = WorldSites.Make(seed, w.placed);
        w.sample = w.placed.OrderBy(p => Seeded.Unit(seed, p.key, 1274)).Take(Each).ToList();
        return w;
    }

    static LandPeople PeopleOf(World1 w, PlacedIsland p)
    {
        if (w.sites.GrantOf(p) == SiteGrant.City) return LandPeople.City;
        var sites = IslandMaker.Settle(IslandMaker.Fitted(p.recipe, out _), w.sites.GrantOf(p), w.sites.OrderOf(p));
        return sites.sites.Any(s => s.type.kind == SiteKind.Settlement) ? LandPeople.Village : LandPeople.None;
    }

    static float DayCloud(float hour) => Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(9.5f, 13f, hour)) * (1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(17.5f, 19.5f, hour)));

    static bool ShowsItself(PlacedIsland p, float away, Air air)
    {
        float top = p.recipe.peak + (p.recipe.biome.growth.Length > 0 ? Trees : 0f), near = Mathf.Max(away - p.recipe.radius, 1f);
        return (top - LandSigns.Hidden(Eye, near, Radius)) / near >= LandSigns.LeastTall && 2f * p.recipe.radius / near >= LandSigns.LeastWide && 0.4f * air.Seen(near) >= LandSigns.LeastContrast;
    }

    static bool TodaysCloud(World1 w, PlacedIsland p, float away, float hour, Air air)
    {
        int yes = 0;
        for (int b = 0; b < Bearings; b++)
        {
            var eye = p.centre + IslandShape.Compass(b * 360f / Bearings + 360f * Seeded.Unit(p.key, 71)) * away;
            var apart = w.placed.Select(o => World.Distance(o.centre, eye)).Where(d => d < Gather).OrderBy(d => d).ToList();
            float edge = apart.Count > DrawnClouds ? apart[DrawnClouds] : Gather;
            float size = Mathf.Clamp(p.recipe.Reach / 450f, 0.6f, 1f), share = Mathf.SmoothStep(0f, 1f, (edge - away) / Fades) * DayCloud(hour);
            var sign = new LandSign(LandSignKind.StandingCloud, p.centre, LandSigns.CloudFoot, TodaysCloudTop, TodaysCloudWide * size, 0.35f * share);
            if (share >= 0.5f && LandSigns.Seen(sign, LandSigns.Hidden(Eye, away, Radius), away, air.Seen(away))) yes++;
        }
        return yes * 2 >= Bearings;
    }

    static void Numbers(string folder)
    {
        var worlds = Enumerable.Range(1, 5).AsParallel().AsOrdered().Select(Made).ToList();
        Parallel.ForEach(worlds.SelectMany(w => w.sample.Select(p => (w, p))).ToList(), new ParallelOptions { MaxDegreeOfParallelism = 4 }, x =>
        {
            var who = PeopleOf(x.w, x.p);
            lock (x.w.people) x.w.people[x.p.key] = who;
        });
        var all = worlds.SelectMany(w => w.sample.Select(p => (w, p))).ToList();
        var said = new StringBuilder();
        said.AppendLine($"{all.Count} islands: {all.Count(x => x.p.recipe.peak >= LandSigns.HighFrom)} of {LandSigns.HighFrom:0} m or more, {all.Count(x => x.p.recipe.reef == ReefKind.Barrier)} with a lagoon behind a reef, {all.Count(x => x.w.people[x.p.key] == LandPeople.Village)} with a settlement, {all.Count(x => x.w.people[x.p.key] == LandPeople.City)} great cities, {all.Count(x => x.p.recipe.biome.id == Burning)} smoking cones.");
        said.AppendLine();
        said.AppendLine("| air | hour | from | the island itself | its day cloud, today | anything today | standing cloud | lagoon's green | smoke or glow | anything with the three |\n|---|---|---|---|---|---|---|---|---|---|");
        var signs = new List<LandSign>();
        foreach (var (airName, air) in new[] { ("dry", clear), ("damp", damp) })
            foreach (float hour in new[] { 8f, 13f, 17f, 23f })
                foreach (float d in From)
                {
                    int itself = 0, cloud = 0, today = 0, any = 0;
                    var kinds = new int[4];
                    foreach (var (w, p) in all)
                    {
                        bool own = hour > 6f && hour < 18f && ShowsItself(p, d, air), day = TodaysCloud(w, p, d, hour, air);
                        if (own) itself++;
                        if (day) cloud++;
                        if (own || day) today++;
                        LandSigns.Of(p, w.people[p.key], p.recipe.biome.id == Burning, hour, 0.4f, 0f, signs);
                        bool some = own || day;
                        foreach (var s in signs)
                        {
                            if (!LandSigns.Seen(s, LandSigns.Hidden(Eye, d, Radius), d, air.Seen(d))) continue;
                            kinds[(int)s.kind]++;
                            some = true;
                        }
                        if (some) any++;
                    }
                    string Share(int n) => FormattableString.Invariant($"{100f * n / all.Count:0}%");
                    said.AppendLine($"| {airName} | {hour:0} | {d / 1000f:0} km | {Share(itself)} | {Share(cloud)} | {Share(today)} | {Share(kinds[0])} | {Share(kinds[1])} | {Share(kinds[2] + kinds[3])} | {Share(any)} |");
                }
        said.AppendLine();
        said.AppendLine("How far each sea bird goes from its roost, with a day of 20 minutes: " + string.Join(", ", BirdKind.All.Select(k => FormattableString.Invariant($"{k.name} {Colony.Furthest(k) / 1000f:0.0} km of its {k.range / 1000f:0.0}"))) + ".");
        File.WriteAllText(Path.Combine(folder, "numbers.md"), said.ToString());
        Console.WriteLine(said);
    }
}
