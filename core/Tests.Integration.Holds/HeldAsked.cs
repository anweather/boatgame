// A place of the play build by its name, `<world>/<place>`, laid as the game lays it and asked whether it holds a player (brief 601), and the answer in words: home, home-village, cay, valley, near, castle, castle-isle, dam-isle, sea-rocks, a great city's kind (chalk, cliff, cone ...), or an island's key.
using System.Collections.Generic;
using System.Linq;
using System.Text;

public static class HeldAsked
{
    public const float Fine = 0.25f;
    static readonly HashSet<string> Cities = new() { "chalk", "cliff", "cone", "giant", "hulks", "bone", "caps", "grid", "stilt" };

    public static HeldPlaces.Asked Laid(int world, string which, float cell) =>
        which == "home-village" ? HeldTowns.HomeVillage(world, cell) : which == "near" ? HeldTowns.NearVillage(world, cell) : which == "castle" ? HeldTowns.Castle(world, cell) : which == "sea-rocks" ? HeldSea.Rocks(world, cell) : which == "dam-isle" ? HeldTowns.DamIsle(world, cell) : which == "castle-isle" ? HeldTowns.CastleIsle(world, cell) : Cities.Contains(which) ? HeldTowns.City(world, which, cell)
        : HeldIsland.Asked(HeldIsland.Raised(Plan(world, which), world), $"world {world}, {which}", cell);

    public static HeldPlaces.Asked Laid(string place, float cell = Fine)
    {
        var w = place.Split('/');
        return Laid(int.Parse(w[0]), w[1], cell);
    }

    public static HeldWide Of(string place, float cell = Fine) => new(Laid(place, cell), cell);

    public static IslandPlan Plan(int world, string which)
    {
        var w = IslandWorld.Current;
        switch (which)
        {
            case "home": return w.Home(world);
            case "cay": return w.Wreck(world);
            case "valley": return w.Valley(world);
            case "near": return w.NearIsle(world);
            case "door": return w.EveningDoor(world);
        }
        int key = int.Parse(which);
        var source = MadeIslands.Use(w);
        var p = IslandLayout.All(world, w.HandMade(world)).First(q => q.key == key);
        source.Only = key;
        var found = new List<IslandPlan>();
        source.In(world, p.i, p.j, found);
        return found[0];
    }

    public static string Said(HeldWide w, int most = 25)
    {
        var said = new StringBuilder();
        said.AppendLine($"{w.whole.Said()}, {w.blocks} blocks close up");
        said.AppendLine($"  {w.held.Count} places hold, {w.held.Sum(p => p.area):0.0} m2; {w.through.Count} spots over nothing");
        foreach (var p in w.held.Take(most))
            said.AppendLine($"    ({p.at.x:0.0}, {p.at.y:0.0}, {p.at.z:0.0}) {p.area:0.0} m2, {(p.short_ > 1e6f ? "with no way out near" : $"{p.short_:0.00} m under the lowest way out")}{(p.lip is { } l ? $" from ({l.from.x:0.0}, {l.from.z:0.0}) to ({l.to.x:0.0}, {l.to.y:0.0}, {l.to.z:0.0})" : "")}{(p.wet ? ", in water" : "")}, on {p.by}{(p.enters is { } e ? $"; in from ({e.from.x:0.0}, {e.from.y:0.0}, {e.from.z:0.0}) to {e.to.y:0.0}" : "; in from the edge")}");
        foreach (var p in w.through.Take(4)) said.AppendLine($"    nothing under ({p.x:0.0}, {p.y:0.0}, {p.z:0.0})");
        var far = w.whole.NoWayUp();
        said.AppendLine($"  {far.Count} shores more than {HeldPlaces.FarFromOut:0} m from a way out of the water");
        foreach (var (at, away, cells) in far.Take(8)) said.AppendLine($"    ({at.x:0.0}, {at.y:0.0}, {at.z:0.0}) {(away > 1e6f ? "none" : $"{away:0} m")}, {cells * w.whole.asked.cell:0} m of shore");
        return said.ToString().TrimEnd();
    }
}
