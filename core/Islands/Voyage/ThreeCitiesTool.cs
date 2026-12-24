// The three cities on paper (docs/design/studies/three-cities-in-the-voyage.md): `three-cities where <file.svg> [worlds]` says where each would stand on worlds 1 to 6 with its numbers and draws the chart; `three-cities dawns <world>` counts the dawns on which the peak's top would stand clear from home and the days of the world a way home takes; `three-cities play <world> [way|chapter|none]` plays the voyage with them in it.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEngine;

[PlaceTool("three-cities")]
public static class ThreeCitiesTool
{
    public static int Run(string[] args)
    {
        var files = VoyageTool.Files();
        if (args[1] == "play")
        {
            var v = new TheVoyage(int.Parse(args[2]), args.Contains("alone") ? 1 : 2, args.Contains("slow"), files, args[3] == "way" ? CitiesAside.OnTheWay : args[3] == "back" ? CitiesAside.AndBack : args[3] == "purpose" ? CitiesAside.OnPurpose : args[3] == "chapter" ? CitiesAside.OneAfterTheOther : CitiesAside.None, args.Contains("far"));
            v.Play();
            VoyageTool.Print(v);
            Console.WriteLine(v.Tally());
            if (args[3] is "back" or "purpose") Console.WriteLine($"BACK {v.seed}: {v.WentBack()}");
            return v.book.wrong.Count == 0 ? 0 : 1;
        }
        if (args[1] == "dawns")
        {
            var t = Of(int.Parse(args[2]));
            Console.WriteLine($"world {t.seed}: {Dawns(t, PaceSettings.Default)}; {Days(t, PaceSettings.Default)}");
            return 0;
        }
        return Where(args[2], args.Length > 3 ? int.Parse(args[3]) : 6);
    }

    static string Km(float metres) => $"{metres / 1000f:0.0}";

    static ThreePlaces Of(int seed)
    {
        var isles = new KnownIsles(seed, PaceSettings.Default);
        var yard = SongCities.Of(seed).First(c => CityKinds.Yard(CityKinds.Find(c.kind)).Offers(YardWork.Order));
        return new ThreePlaces(seed, isles, yard);
    }

    static int Where(string file, int worlds)
    {
        var all = new ThreePlaces[worlds];
        System.Threading.Tasks.Parallel.For(0, worlds, new System.Threading.Tasks.ParallelOptions { MaxDegreeOfParallelism = 3 }, k => all[k] = Of(k + 1));
        var home = World.HomeCentre;
        foreach (var t in all)
        {
            Console.WriteLine($"world {t.seed}; ships at {t.yard.name} ({t.yard.kind}), {Km(t.yard.FromHome)} km at {ThreePlaces.Bearing(home, t.yard.centre):0}");
            foreach (var c in t.cities) Console.WriteLine($"  city {c.name} ({c.kind}) {Km(c.FromHome)} km at {ThreePlaces.Bearing(home, c.centre):0}");
            if (t.peak != null) Console.WriteLine($"  peak: {t.peak.biome} {t.peak.placed.recipe.scale} {t.peak.half:0} m, own top {t.peak.placed.recipe.peak:0}; {Km(World.Distance(home, t.peak.centre))} km at {ThreePlaces.Bearing(home, t.peak.centre):0}; by the way from {t.peakBy.name}, x{ThreePlaces.Turn(t.peakBy.centre, t.peak.centre, home):0.00}; {t.givesWay} give way; from home {t.TopSeenFrom(home, 1.7f):0.0} deg; Door {Km(World.Distance(EveningDoorPlace.Centre, t.peak.centre))} km at {ThreePlaces.Bearing(EveningDoorPlace.Centre, t.peak.centre):0}; islands within its horizon {t.isles.isles.Count(i => World.Distance(i.centre, t.peak.centre) < WorldShapes.Now.Horizon(2400f))}, within 60 km {t.isles.isles.Count(i => World.Distance(i.centre, t.peak.centre) < Reach.TallSeenTo)}; cities {string.Join(", ", t.cities.Select(c => $"{c.name} {Km(World.Distance(c.centre, t.peak.centre))}"))}");
            else Console.WriteLine("  peak: none");
            Console.WriteLine($"  hollow: {Km(World.Distance(home, t.hollow))} km at {ThreePlaces.Bearing(home, t.hollow):0}, {Km(World.Distance(t.yard.centre, t.hollow))} from {t.yard.name}, x{ThreePlaces.Turn(t.yard.centre, t.hollow, home):0.00}, nearest shore {Km(t.isles.isles.Min(i => KnownIsles.FromShore(i, t.hollow)))}");
            var near = t.isles.isles.OrderBy(i => KnownIsles.FromShore(i, t.deep)).First();
            Console.WriteLine($"  deep: {Km(World.Distance(home, t.deep))} km at {ThreePlaces.Bearing(home, t.deep):0}, {Km(EveningDoorPlace.Off(t.deep))} from the Door, nearest shore {Km(KnownIsles.FromShore(near, t.deep))} ({near.biome}); off the way {Km(Mathf.Abs(t.deep.y - home.y))}");
        }
        foreach (var t in all) Console.WriteLine(Streets(t));
        var pace = PaceSettings.Default;
        Console.WriteLine($"horizon from 2600 {Km(WorldShapes.Now.Horizon(2600f))} km, from 2400 {Km(WorldShapes.Now.Horizon(2400f))}, from a deck {Km(WorldShapes.Now.Horizon(2.5f))}; a storm lives {Storms.Life(pace) / pace.DaySeconds:0.00} days and goes {Storms.GreatSpeed * pace.DaySeconds / 1000.0:0.0} to {Storms.LightSpeed * pace.DaySeconds / 1000.0:0.0} km a day");
        File.WriteAllText(file, Chart(all));
        return 0;
    }

    static string Streets(ThreePlaces t)
    {
        var currents = new SeaCurrents(new WindBelts(t.seed), t.isles.isles.Select(i => (i.centre, i.half)));
        float Carried(Vector2 a, Vector2 b)
        {
            var way = World.Offset(a, b);
            float sum = 0f;
            const int Steps = 200;
            for (int k = 0; k < Steps; k++) sum += Vector2.Dot(currents.At(World.Wrap(a + way * ((k + 0.5f) / Steps))), way.normalized) / Steps;
            return sum;
        }
        return $"world {t.seed}: the sea's own currents carry a boat, on the middle of the straight way, home to the Door {Carried(World.HomeCentre, EveningDoorPlace.Centre):0.00} m/s, " + string.Join(", ", t.cities.Select(c => $"home from {c.name} {Carried(c.centre, World.HomeCentre):0.00}"));
    }

    const int DawnsLooked = 24;
    const float FewClouds = 0.35f, FarAir = 45000f;

    static string Dawns(ThreePlaces t, PaceSettings pace)
    {
        var systems = new[] { new WeatherCells.Systems(), new WeatherCells.Systems() };
        var seen = new List<int>();
        var half = World.HomeCentre + World.Offset(World.HomeCentre, t.peak.centre) * 0.5f;
        for (int day = 1; day <= DawnsLooked; day++)
        {
            bool clear = true;
            foreach (var (at, own) in new[] { (World.HomeCentre, systems[0]), (half, systems[1]) })
            {
                double weather = pace.Weather(WeatherAhead.DayBegins(day, pace) + 6.2 / 24.0 * pace.DaySeconds);
                WeatherCells.Now(t.seed, weather, pace, at, own, WeatherAhead.Near, 0f);
                var drifted = WeatherCells.Steering(t.seed) * 8f;
                var l = WeatherCells.At(t.seed, at, new Vector2((float)(drifted.x * weather), (float)(drifted.y * weather)), own);
                clear &= l.overcast < FewClouds && Air.ReachIn(l.humidity) > FarAir;
            }
            if (clear) seen.Add(day);
        }
        return $"the top stands clear from home on {seen.Count} of {DawnsLooked} dawns, first on day {(seen.Count == 0 ? 0 : seen[0])}";
    }

    static string Days(ThreePlaces t, PaceSettings pace)
    {
        var sea = new VoyageSea(t.seed, pace);
        var said = new List<string>();
        foreach (var (name, boat, a, b) in new[] { ("raft from the yard", AskBoat.Raft, t.yard.centre, World.HomeCentre), ("ship from the peak's city", AskBoat.Ship, t.peakBy.centre, World.HomeCentre) })
        {
            var way = World.Offset(a, b);
            double world = 20 * pace.DaySeconds, from = world;
            for (float gone = 0f; gone < way.magnitude;)
            {
                float speed = Mathf.Max(0.5f, sea.Speed(boat, World.Wrap(a + way.normalized * gone), way.normalized, world).metres);
                gone += speed * 60f;
                world += 60.0;
            }
            said.Add($"{name} {(world - from) / pace.DaySeconds:0.0} days of the world");
        }
        return string.Join(", ", said);
    }

    const float Panel = 760f, Tall = 520f, Shows = 62000f;

    static string Chart(ThreePlaces[] all)
    {
        var s = new StringBuilder();
        int rows = (all.Length + 1) / 2;
        s.Append($"<svg xmlns='http://www.w3.org/2000/svg' width='{2 * Panel}' height='{rows * Tall + 80f}' font-family='Georgia, serif' font-size='13'><rect width='100%' height='100%' fill='#f3ecdc'/>");
        for (int k = 0; k < all.Length; k++) One(s, all[k], k % 2 * Panel, k / 2 * Tall);
        float y = rows * Tall + 30f, x = 24f;
        foreach (var (fill, name) in new[] { ("#2c4a9a", "the peak, and how far its top is over the sea's edge and still drawn (60 km)"), ("#a4471f", "the hollow"), ("#0c8a83", "the deep"), ("#444", "a great city"), ("#c79a2b", "the Evening Door and its quiet water") })
        {
            s.Append($"<circle cx='{x}' cy='{y - 4f}' r='7' fill='{fill}'/><text x='{x + 13f}' y='{y}'>{name}</text>");
            x += 30f + name.Length * 6.6f;
        }
        return s.Append("</svg>").ToString();
    }

    static void One(StringBuilder s, ThreePlaces t, float left, float top)
    {
        var home = World.HomeCentre;
        float scale = Panel / (2f * 78000f);
        (float x, float y) P(Vector2 at) => (left + Panel * 0.5f + World.Offset(home, at).x * scale, top + Tall * 0.5f - (at.y - home.y) * scale + 12f);
        s.Append($"<svg x='{left}' y='{top}' width='{Panel}' height='{Tall}' viewBox='{left} {top} {Panel} {Tall}'>");
        s.Append($"<rect x='{left + 6f}' y='{top + 6f}' width='{Panel - 12f}' height='{Tall - 12f}' fill='#e4ecec' stroke='#8a8069'/>");
        void Ring(Vector2 at, float metres, string stroke, string fill = "none", string dash = "4 4")
        {
            var (x, y) = P(at);
            s.Append($"<circle cx='{x:0.0}' cy='{y:0.0}' r='{metres * scale:0.0}' fill='{fill}' stroke='{stroke}' stroke-dasharray='{dash}'/>");
        }
        void Line(Vector2 a, Vector2 b, string stroke, string dash)
        {
            var (x, y) = P(a);
            var (u, v) = P(b);
            s.Append($"<line x1='{x:0.0}' y1='{y:0.0}' x2='{u:0.0}' y2='{v:0.0}' stroke='{stroke}' stroke-dasharray='{dash}'/>");
        }
        void Mark(Vector2 at, float r, string fill, string name, float dx = 9f, float dy = 4f)
        {
            var (x, y) = P(at);
            s.Append($"<circle cx='{x:0.0}' cy='{y:0.0}' r='{r}' fill='{fill}' stroke='#fff'/><text x='{x + dx:0.0}' y='{y + dy:0.0}' fill='{fill}' stroke='#e4ecec' stroke-width='3' paint-order='stroke' font-weight='bold'>{name}</text>");
        }
        Ring(EveningDoorPlace.Centre, EveningDoorPlace.Quiet, "#c79a2b", "#f6edcd");
        if (t.peak != null) Ring(t.peak.centre, Reach.TallSeenTo, "#2c4a9a");
        foreach (var i in t.isles.isles)
        {
            var (x, y) = P(i.centre);
            s.Append($"<circle cx='{x:0.0}' cy='{y:0.0}' r='{Mathf.Max(0.9f, i.half * scale):0.0}' fill='#b9b08f'/>");
        }
        Line(home, t.yard.centre, "#a4471f", "2 3");
        if (t.peak != null) Line(home, t.peakBy.centre, "#2c4a9a", "2 3");
        Line(home, EveningDoorPlace.Centre, "#0c8a83", "2 3");
        foreach (var c in t.cities) Mark(c.centre, 5f, "#444", c.name);
        Mark(home, 6f, "#111", "home", -14f, 20f);
        Mark(EveningDoorPlace.Centre, 6f, "#c79a2b", "the Evening Door", -40f, 20f);
        Mark(t.hollow, 7f, "#a4471f", "the hollow", 9f, -5f);
        Mark(t.deep, 7f, "#0c8a83", "the deep", -10f, -11f);
        if (t.peak != null) Mark(t.peak.centre, 9f, "#2c4a9a", "the peak", 11f, 4f);
        s.Append($"<text x='{left + 20f}' y='{top + 32f}' font-size='18'>World {t.seed}</text>");
        float bar = 20000f * scale;
        s.Append($"<line x1='{left + 20f}' y1='{top + Tall - 24f}' x2='{left + 20f + bar:0}' y2='{top + Tall - 24f}' stroke='#333' stroke-width='2'/><text x='{left + 26f + bar:0}' y='{top + Tall - 20f}'>20 km</text></svg>");
    }
}
