// The stilt quarter measured as a town (StiltTown; docs/design/studies/city-from-ground/quarters/stilt/town/): writes its water, mud and woods as one flat picture and its ways, buildings, places, lamps, the walkers of dawn, noon and dusk and the table of walks as one file, which tools/measure/city/town_sheets.py draws as the key map, the flow and the table. Usage: stilt-town <folder>, or stilt-town floors x,z ... (what the kit bench measures an eye's and a figure's height from there, at high and at low water).
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using UnityEngine;

[PlaceTool("stilt-town")]
public static class StiltTownTool
{
    public const float FromX = 128f, FromZ = 76f, ToX = 352f, ToZ = 316f, Step = 0.4f;

    static float[] P(Vector2 v) => new[] { R(v.x), R(v.y) };

    static float R(float v) => float.IsInfinity(v) ? -1f : Mathf.Round(v * 100f) / 100f;

    public static int Run(string[] args)
    {
        if (args.Length > 2 && args[1] == "floors")
        {
            foreach (var p in args.Skip(2).Select(a => a.Split(',').Select(n => float.Parse(n, System.Globalization.CultureInfo.InvariantCulture)).ToArray()))
            {
                float deck = TestGroundVillages.Plan(StiltQuarter.Key).DeckAt(new Vector2(p[0], p[1])), mud = StiltGround.HeightAt(p[0], p[1]);
                Console.WriteLine($"floor {p[0]} {p[1]} {Mathf.Max(deck, Mathf.Max(0f, mud)):0.00} {Mathf.Max(deck, Mathf.Max(-StiltGround.Range, mud)):0.00}");
            }
            return 0;
        }
        string into = args.Length > 1 ? args[1] : ".";
        Directory.CreateDirectory(into);
        var plan = StiltGround.Plan;
        var town = new StiltTown(plan);
        var v = TestGroundVillages.Plan(StiltQuarter.Key);
        var lamps = town.Lamps(v);
        var sheet = new FjordTownTool.Sheet(FromX, FromZ, ToX, ToZ, Step);
        for (int j = 0; j < sheet.h; j++)
            for (int i = 0; i < sheet.w; i++)
            {
                float x = FromX + (i + 0.5f) * Step, z = FromZ + (j + 0.5f) * Step, y = StiltGround.HeightAt(x, z), wood = StiltGround.Wooded(x, z);
                var c = y > 0f ? new Color(0.93f, 0.9f, 0.82f) : y > -StiltGround.Range ? new Color(0.8f, 0.83f, 0.79f) : y > -2f ? new Color(0.62f, 0.76f, 0.8f) : new Color(0.48f, 0.66f, 0.74f);
                if (wood > 0.45f) c = Color.Lerp(c, new Color(0.62f, 0.72f, 0.54f), 0.85f);
                sheet.pic.Set(i, sheet.h - 1 - j, c.r, c.g, c.b);
            }
        sheet.pic.Save(Path.Combine(into, "ground.png"));
        var used = new[] { PlaceHour.Dawn, PlaceHour.Noon, PlaceHour.Dusk }.ToDictionary(h => h.ToString().ToLowerInvariant(), h => town.Used(h));
        var (any, each) = town.Seen();
        var table = town.Table();
        var crossings = town.Crossings();
        var main = plan.ways.Where(StiltTown.Main).ToList();
        float mainLit = main.Sum(w => town.Lit(w, lamps).lit * w.Length) / main.Sum(w => w.Length);
        var data = new Dictionary<string, object>
        {
            ["bounds"] = new[] { FromX, FromZ, ToX, ToZ },
            ["ways"] = plan.ways.Select(w => new { w.name, kind = w.kind.ToString(), wide = R(w.half * 2f), length = R(w.Length), line = w.line.Select(P), lit = R(town.Lit(w, lamps).lit), dark = R(town.Lit(w, lamps).gap) }),
            ["walks"] = plan.ways.Select(w => new { w.name, points = town.nodes.Select((n, i) => (n, i)).Where(q => q.n.way == w).Select(q => new[] { R(q.n.at.x), R(q.n.at.z), R(used["dawn"][q.i]), R(used["noon"][q.i]), R(used["dusk"][q.i]) }) }),
            ["buildings"] = plan.buildings.Select(b => new { b.building.household.name, b.building.household.use, b.building.kit, standing = b.building.household.standing.ToString(), b.people, quarter = StiltTown.QuarterOf(b.way, b.building.kit), at = P(b.building.at), across = P(b.building.Across * (b.building.wide * 0.5f)), front = P(b.building.front * (b.building.deep * 0.5f)) }),
            ["places"] = plan.places.Select(p => new { p.name, kind = p.kind.ToString(), at = P(p.at), half = P(p.half), turn = R(p.turn) }),
            ["marks"] = plan.Landmarks.Select(l => new { l.name, at = P(new Vector2(l.top.x, l.top.z)), top = R(l.top.y), seen = R(each[l.name]) }),
            ["lamps"] = lamps.Select(l => new[] { R(l.x), R(l.z) }),
            ["crossings"] = crossings.Select(c => new { at = P(c.at), c.a, c.b, lit = lamps.Any(l => Vector2.Distance(new Vector2(l.x, l.z), c.at) < 7.5f) }),
            ["homes"] = town.homes.Zip(table, (h, t) => new { h.name, h.use, h.people, h.children, h.work, second = h.second ?? "", water = R(t.water), green = R(t.green), market = R(t.market), workWalk = R(t.work), landing = R(t.landing) }),
            ["numbers"] = new { buildings = plan.buildings.Count, homes = town.homes.Count, people = plan.People, metres = R(plan.ways.Sum(w => w.Length)), mainLit = R(mainLit), mainDark = R(main.Max(w => town.Lit(w, lamps).gap)), landmarkSeen = R(any), workAtHome = R(town.WorkingAtHome) },
        };
        File.WriteAllText(Path.Combine(into, "town.json"), JsonSerializer.Serialize(data));
        foreach (var (recipe, corner, _) in v.pieces)
            if (recipe.type is "minders' seat" or "jumping stage" or "rain cup" or "bench" or "inn table" or "inn fire" or "market bench" or "wash stage" or "lamp post" or "play raft") Console.WriteLine($"{recipe.type} at {corner.x:0.0}, {corner.z:0.0}");

        void Row(string name, Func<(string home, float water, float green, float market, float work, float landing), float> of)
        {
            var some = table.Where(t => of(t) > 0f).OrderBy(of).ToList();
            Console.WriteLine($"{name,-8} median {of(some[some.Count / 2]):0} m, worst {of(some[^1]):0} m ({some[^1].home})");
        }
        Row("water", t => t.water);
        Row("green", t => t.green);
        Row("market", t => t.market);
        Row("work", t => t.work);
        Row("landing", t => t.landing);
        Console.WriteLine($"{plan.buildings.Count} buildings, {town.homes.Count} homes, {plan.People} people, {plan.ways.Sum(w => w.Length):0} m; at home work {town.WorkingAtHome:0%}; main lit {mainLit:0%}; something tall seen from {any:0%} of the ways: {string.Join(", ", each.Select(e => $"{e.Key} {e.Value:0%}"))}");
        foreach (var w in plan.ways) Console.WriteLine($"{w.name,-20} lit {town.Lit(w, lamps).lit:0%}, dark run {town.Lit(w, lamps).gap:0} m, most walkers dawn {Most(used["dawn"], w)}, noon {Most(used["noon"], w)}, dusk {Most(used["dusk"], w)}");
        Console.WriteLine($"crossings with no lamp within 7.5 m: {string.Join("; ", crossings.Where(c => !lamps.Any(l => Vector2.Distance(new Vector2(l.x, l.z), c.at) < 7.5f)).Select(c => $"{c.a} and {c.b}"))}");
        return 0;

        float Most(float[] of, StiltWay w) => town.nodes.Select((n, i) => n.way == w ? of[i] : 0f).Max();
    }
}
