// The marks tried on the islands (#1274): `sheet` draws 24 islands' outlines from 5 km before and after, by a round's name; `marks <seed> <count>` lays them on a seed's islands and says which kinds fit and that landings, sites, ways and views stand as they were.
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

public static class Marks
{
    public static List<Isle> TwentyFour()
    {
        var wanted = new List<Isle>();
        foreach (int seed in new[] { 1, 2 })
        {
            var w = World1.Of(seed);
            foreach (var kind in w.Given.GroupBy(g => g.Value).OrderBy(g => g.Key)) wanted.AddRange(kind.OrderBy(g => Seeded.Unit(seed, g.Key, 24)).Take(2).Select(g => w.Isle(w.placed.First(p => p.key == g.Key))));
        }
        return wanted.OrderBy(i => i.world.Given[i.placed.key]).ThenBy(i => i.id).Where((_, k) => k % 5 < 3).Take(24).ToList();
    }

    public static void Sheet(string folder, string round)
    {
        var isles = TwentyFour();
        const int W = 400, H = 100;
        const float From = 5000f;
        var noon = Lit.Noon();
        var sheet = new Picture((W * 2 + 16) * 2, (H + 6) * 12);
        var pics = new (Picture before, Picture after)[isles.Count];
        Work.Each(Enumerable.Range(0, isles.Count).ToList(), k =>
        {
            var i = isles[k];
            i.Make();
            int zoom = Mathf.Clamp((int)(W * 0.95f / Mathf.Max(1, Outline.Of(i.coarse, From, 200f).Width)), 1, 2);
            var before = Look.Draw(i.coarse, From, 200f, noon, W, H, zoom, 0.88f);
            i.MakeMarked();
            pics[k] = (before, Look.Draw(i.coarse, From, 200f, noon, W, H, zoom, 0.88f));
        });
        for (int k = 0; k < isles.Count; k++)
        {
            int x = k / 12 * (W * 2 + 16), y = k % 12 * (H + 6);
            Look.Paste(sheet, pics[k].before, x, y);
            Look.Paste(sheet, pics[k].after, x + W + 4, y);
            sheet.Number(x + 4, y + 4, k + 1, 3);
            var m = isles[k].mark;
            Console.WriteLine($"{k + 1}: {isles[k].world.Given[isles[k].placed.key]} {(m == null ? "NO ROOM" : $"{m.radius:0} m by {m.height:0} m, on {m.ground:0} m")}; {isles[k].Line()}");
        }
        sheet.Save(Path.Combine(folder, $"sheet-{round}.png"));
    }

    static string Print(IslandShape shape, IslandSites sites)
    {
        var landings = IslandCheck.Landings(shape).Select(l => $"{l.bearing},{l.arc},{l.shore.x:R},{l.shore.y:R}");
        var at = sites.sites.Select(s => $"{s.type.id},{s.at.x:R},{s.at.y:R},{shape.Height(s.at):R}");
        var ways = shape.ways.SelectMany(w => w.points).Select(q => $"{shape.Height(new Vector2(q.x, q.z)):R}");
        var views = sites.views.vantages.Select(v => $"{shape.Height(v.At):R}");
        return string.Join(";", landings) + "|" + string.Join(";", at) + "|" + string.Join(";", ways) + "|" + string.Join(";", views) + "|" + string.Join(";", sites.views.Faults(shape));
    }

    static readonly object birds = new();

    static (string birds, string hawk, string fish) Lives(PlacedIsland p, IslandShape shape)
    {
        var plan = MadeIslands.CoarseOf(p, shape);
        var colonies = new List<Colony>();
        lock (birds)
        {
            Colony.Forget();
            Colony.Of(plan, colonies);
        }
        string Said(bool hunter) => string.Join(";", colonies.Where(c => c.kind.hunter == hunter).Select(c => $"{c.kind.name} {c.roost.x:0.0} {c.roost.y:0.0} {c.roost.z:0.0}"));
        return (Said(false), Said(true), string.Join(";", Shoal.Of(plan).Select(x => $"{x.kind.name} {x.home.x:0.0} {x.home.y:0.0} {x.home.z:0.0}")));
    }

    public static IslandMark Laid(Isle i, IslandShape settled, MarkKind kind)
    {
        var lived = Lives(i.placed, settled);
        return IslandMarks.Lay(settled, i.sites, kind, WorldSites.WeatherFrom(i.world.seed), () => Lives(i.placed, settled) is var now && now.birds == lived.birds && now.fish == lived.fish);
    }

    public static void Tally(int seed, int count)
    {
        var w = World1.Of(seed);
        var isles = w.placed.Where(p => w.Given.ContainsKey(p.key)).OrderBy(p => Seeded.Unit(seed, p.key, 77)).Take(count).Select(w.Isle).ToList();
        var said = new ConcurrentBag<(MarkKind kind, bool laid, bool moved, bool birds, bool hawk, bool fish)>();
        Work.Each(isles, i =>
        {
            var shape = i.Settled();
            string before = Print(shape, i.sites);
            var lived = Lives(i.placed, shape);
            var mark = Laid(i, shape, w.Given[i.placed.key]);
            string after = Print(shape, i.sites);
            bool moved = after != before;
            var lives = mark == null ? lived : Lives(i.placed, shape);
            said.Add((w.Given[i.placed.key], mark != null, moved, lives.birds != lived.birds, lives.hawk != lived.hawk, lives.fish != lived.fish));
            if (moved) Console.WriteLine($"MOVED {i.Line()} by {mark?.kind} {mark?.at}: {string.Join(", ", before.Split('|').Zip(after.Split('|')).Select((x, k) => x.First == x.Second ? null : new[] { "landings", "sites", "ways", "views", "sights" }[k]).Where(x => x != null))}");
        });
        int wanted = w.placed.Count(p => IslandMarks.Wanted(p.recipe) && !w.sites.cityKeys.Contains(p.key));
        Console.WriteLine($"seed {seed}: {w.placed.Count} islands, {wanted} of medium size or more, {w.Given.Count} given a kind; of {said.Count} tried {said.Count(s => s.laid)} laid, {said.Count(s => s.moved)} moved a landing, site, way or view, {said.Count(s => s.birds)} a birds' roost ({string.Join(" ", said.Where(s => s.birds).Select(s => s.kind).Distinct())}), {said.Count(s => s.fish)} a shoal, {said.Count(s => s.hawk)} the hawk's perch ({string.Join(" ", said.Where(s => s.hawk).Select(s => s.kind).Distinct())}); " + string.Join(", ", said.GroupBy(s => s.kind).OrderBy(g => g.Key).Select(g => $"{g.Key} {g.Count(s => s.laid)}/{g.Count()}")));
    }
}
