// Where the mountain stands in a world, from how far it is seen and what is seen from its top, by the game's own far view (brief 312).
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class PeakSights
{
    public const float DeckEye = 2.5f;

    public static float SeenFrom(IWorldShape shape, float eye) => shape.Horizon(eye) + shape.Horizon(CloudPeakGround.Summit);

    static float Hidden => SeenFrom(WorldShapes.Now, DeckEye);

    static readonly string[] Winds = { "N", "NNE", "NE", "ENE", "E", "ESE", "SE", "SSE", "S", "SSW", "SW", "WSW", "W", "WNW", "NW", "NNW" };

    public static string Way(Vector2 off)
    {
        float b = CloudPeakGround.Bearing(off);
        return $"{b:000} {Winds[Mathf.RoundToInt(b / 22.5f) % 16]}";
    }

    public static (Vector2 at, List<PlacedIsland> placed, WorldSites sites) Of(int seed)
    {
        var placed = IslandLayout.All(seed, Horizon.Avoid(seed));
        var sites = WorldSites.Make(seed, placed);
        return (CloudPeakPlace.Choose(seed, Hidden, placed, sites) ?? throw new Exception($"no place in world {seed}"), placed, sites);
    }

    public static void Place(int seed)
    {
        for (int s = 1; s <= 12; s++)
        {
            var p = IslandLayout.All(s, Horizon.Avoid(s));
            var w = WorldSites.Make(s, p);
            var fit = CloudPeakPlace.Candidates(Hidden, p, w);
            var at = CloudPeakPlace.Choose(s, Hidden, p, w);
            Console.WriteLine($"world {s}: {fit.Count} squares will do; " + (at is { } a ? $"it stands at {a.x / 1000f:0}, {a.y / 1000f:0} km, {World.Distance(a, World.HomeCentre) / 1000f:0} km from home toward {Way(World.Offset(World.HomeCentre, a))}" : "NONE"));
        }
        Console.WriteLine("how far off its top comes over the curve, and how much of it the air leaves:");
        foreach (var (name, shape) in new[] { ("the game's world, 2,000 km", WorldShapes.Of(WorldShapes.NewGameKm)), ("the earth", WorldShapes.Earth) })
            foreach (float eye in new[] { 2.5f, 12f, 300f, 2250f, 2400f, 2600f })
                Console.WriteLine($"  {name}, eye {eye:0.0} m: horizon {shape.Horizon(eye) / 1000f:0} km, the top at {PeakSights.SeenFrom(shape, eye) / 1000f:0} km");
        foreach (float km in new[] { 150f, 100f, 60f, 25f, 8f, 2f })
        {
            float d = km * 1000f, hidden = WorldShapes.Now.Drop(Mathf.Max(0f, d - WorldShapes.Now.Horizon(2.5f)), 0f);
            string air = string.Join(", ", new[] { 0.2f, 0.5f, 0.8f }.Select(h => $"{Mathf.Exp(-d / Air.ReachIn(h)):0.00}"));
            float over = Mathf.Max(0f, CloudPeakGround.Summit - hidden);
            Console.WriteLine($"  from {km:0} km: the sea hides {hidden:0} m of it, {over:0} m stand over the line, {Mathf.Atan(over / d) * Mathf.Rad2Deg:0.0} degrees, {ViewSums.PixelsOver(WorldShapes.Now, CloudPeakGround.Summit, d, 2.5f, 60f, 1080f):0} pixels of 1080; the air leaves {air} in dry, fair and damp air; the cloud's floor {(1500f > hidden ? "over" : "under")} the line");
        }
    }

    public static void FirstEvening()
    {
        var pace = PaceSettings.Default;
        double hour = pace.DaySeconds / 24.0;
        Console.WriteLine("the first evening and the first dawn at home, by the world's own damp: the reach of the air, and what it leaves of a mountain 40, 60 and 105 km off (0.2 is noticed, 0.02 is hardly there)");
        for (int s = 1; s <= 6; s++)
        {
            var at = new WeatherCells.Systems();
            var said = new List<string>();
            foreach (var (name, h) in new[] { ("evening", 18.0), ("dawn", 30.2), ("second dawn", 54.2) })
            {
                var m = WeatherAhead.At(s, World.HomeCentre, WeatherAhead.DayBegins(0, pace) + h * hour, pace, 0f, Sky.DefaultLatitude, at);
                float reach = Air.ReachIn(m.local.humidity);
                said.Add($"{name} {reach / 1000f:0} km: {string.Join(" ", new[] { 40f, 60f, 105f }.Select(km => $"{Mathf.Exp(-km * 1000f / reach):0.00}"))}");
            }
            Console.WriteLine($"  world {s}: {string.Join("; ", said)}");
        }
        foreach (float km in new[] { 30f, 40f, 50f, 60f, 80f })
        {
            float hidden = WorldShapes.Now.Drop(km * 1000f - WorldShapes.Now.Horizon(DeckEye), 0f), over = Mathf.Max(0f, CloudPeakGround.Summit - hidden);
            Console.WriteLine($"  from {km:0} km {over:0} m stand over the line, {Mathf.Atan(over / (km * 1000f)) * Mathf.Rad2Deg:0.0} degrees");
        }
    }

    public static void From(int seed)
    {
        var (at, placed, sites) = Of(seed);
        var shape = WorldShapes.Now;
        Console.WriteLine($"world {seed}: from the top at {at.x / 1000f:0}, {at.y / 1000f:0} km, the eye at 2,400 m, the horizon {shape.Horizon(2400f) / 1000f:0} km off");
        int over = 0, clear = 0, fair = 0;
        var rows = new List<(float off, string line)>();
        foreach (var p in placed)
        {
            float off = World.Distance(at, p.centre), top = p.recipe.peak + 16f;
            if (off > shape.Horizon(2400f) + shape.Horizon(top)) continue;
            over++;
            float dry = Mathf.Exp(-off / Air.ClearReach), some = Mathf.Exp(-off / Air.ReachIn(0.5f));
            if (dry >= Horizon.Noticed) clear++;
            if (some >= Horizon.Noticed) fair++;
            var grant = sites.GrantOf(p);
            if (grant == SiteGrant.City || grant == SiteGrant.Great || p.key == sites.dinosaurKey || off < 30000f)
                rows.Add((off, $"{off / 1000f,4:0} km {Way(World.Offset(at, p.centre))}  {sites.names[p.key]}{(grant == SiteGrant.City ? $", the city ({sites.ThemeOf(p.key).id})" : p.key == sites.dinosaurKey ? ", the dinosaurs' island" : grant == SiteGrant.Great ? ", a great site" : "")}, {p.recipe.biome.name}, {top:0} m high; the air leaves {dry:0.00} clear, {some:0.00} fair"));
        }
        foreach (var (name, spot, top) in new[] { ("home", World.HomeCentre, 300f), ("the Evening Door", EveningDoorPlace.Centre, 150f) })
        {
            float off = World.Distance(at, spot);
            rows.Add((off, $"{off / 1000f,4:0} km {Way(World.Offset(at, spot))}  {name}: {(off <= shape.Horizon(2400f) + shape.Horizon(top) ? "its top over the curve" : "under the curve")}; the air leaves {Mathf.Exp(-off / Air.ClearReach):0.00} clear"));
        }
        foreach (var r in rows.OrderBy(r => r.off)) Console.WriteLine("  " + r.line);
        Console.WriteLine($"  islands over the curve {over} of {placed.Count}; {clear} to be made out in the clearest air, {fair} in fair air; the ice wall {(World.North - at.y) / 1000f:0} km north, the sand coast {(at.y - World.South) / 1000f:0} km south");
    }
}
