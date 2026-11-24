// The island tool's world for the loop prototype (D25, D36): every island of a world as the loop's rules need it (where it lies, its biome's goods, fish, beasts and wrecks, its sites and their kinds, its views and what its summit sees on other islands, where the ship lies, and its coast as distances on 48 bearings), with home, the wreck cay and the forest island, into loop.json for tools/loop.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

public static class LoopExport
{
    const int Bearings = 48;
    const float FarMost = 45000f;

    sealed class Entry
    {
        public string json, name;
        public Vector2 centre;
        public float summit;
        public readonly List<(string name, Vector3 top, float seen)> sights = new();
    }

    static string F(float v) => v.ToString("0.#", CultureInfo.InvariantCulture);

    static string Q(string s) => s == null ? "null" : "\"" + s.Replace("\\", "\\\\").Replace("\"", "\\\"") + "\"";

    static string Hex(Color c) => "#" + ((int)(Mathf.Clamp01(c.r) * 255)).ToString("x2") + ((int)(Mathf.Clamp01(c.g) * 255)).ToString("x2") + ((int)(Mathf.Clamp01(c.b) * 255)).ToString("x2");

    static string List(IEnumerable<string> items) => "[" + string.Join(",", items.Select(Q)) + "]";

    public static void Write(int seed, string folder)
    {
        Directory.CreateDirectory(folder);
        var home = IslandPlan.Home(seed);
        var wreck = IslandPlan.Wreck(seed);
        var forest = IslandPlan.Forest(seed);
        var avoid = new List<Vector3>();
        foreach (var p in new[] { home, wreck, forest }) avoid.Add(new Vector3(p.centre.x, p.centre.y, p.half));
        var placed = IslandLayout.All(seed, avoid);
        var ws = WorldSites.Make(seed, placed);
        var made = new Entry[placed.Count];
        int done = 0;
        Parallel.For(0, placed.Count, k =>
        {
            made[k] = Made(seed, placed[k], ws, k + 3);
            int n = System.Threading.Interlocked.Increment(ref done);
            if (n % 100 == 0) Console.WriteLine($"{n} of {placed.Count} islands");
        });
        var all = new List<Entry>
        {
            Hand(home, 0, "home", "Home", new[] { "flax", "coconut", "salted fish" }, new[] { "parrotfish", "reef snapper" }, "the village, where every voyage starts", "Settlement", "the village"),
            Hand(wreck, 1, "wreck", "The wreck cay", new[] { "coconut" }, new[] { "parrotfish" }, "where the game begins, wrecked", "Wreck", "the wreck"),
            Hand(forest, 2, "forest", "The forest island", new[] { "timber", "resin" }, new[] { "reef snapper" }, "tall forest, timber and resin", "Wonder", "the old shrine by the waterfall"),
        };
        all.AddRange(made);
        Far(all);
        var cities = new List<int>();
        for (int k = 0; k < placed.Count; k++)
            if (ws.GrantOf(placed[k]) == SiteGrant.City) cities.Add(k + 3);
        var sb = new StringBuilder();
        sb.Append("{\n");
        sb.Append($"\"seed\":{seed},\"around\":{F(World.Around)},\"northSouth\":{F(World.NorthSouth)},\"west\":{F(World.West)},\"south\":{F(World.South)},\"worldRadius\":{F(Horizon.WorldRadius)},\"home\":0,\"cities\":[{string.Join(",", cities)}],\n");
        sb.Append("\"islands\":[\n" + string.Join(",\n", all.Select(e => e.json)) + "\n]}\n");
        string path = Path.Combine(folder, "loop.json");
        File.WriteAllText(path, sb.ToString());
        Console.WriteLine($"wrote {all.Count} islands to {path}: {new FileInfo(path).Length / 1e6:0.0} MB, cities {string.Join(", ", cities)}");
    }

    static string Coast(Func<Vector2, float> height, Vector2 centre, float reach)
    {
        var r = new string[Bearings];
        for (int b = 0; b < Bearings; b++)
        {
            var way = IslandShape.Compass(b * 360f / Bearings);
            float last = 0f;
            for (float t = 2f; t < reach; t += Mathf.Max(2f, reach / 300f))
                if (height(centre + way * t) > 0f) last = t;
            r[b] = F(last);
        }
        return "[" + string.Join(",", r) + "]";
    }

    static Entry Made(int seed, PlacedIsland placed, WorldSites ws, int index)
    {
        var shape = IslandMaker.Fitted(placed.recipe, out _);
        var grant = ws.GrantOf(placed);
        var plan = IslandMaker.Settle(shape, grant);
        var r = shape.recipe;
        var b = r.biome;
        var anchor = ShipAccess.Best(shape);
        var sb = new StringBuilder();
        sb.Append($"{{\"id\":{index},\"key\":{placed.key},\"x\":{F(placed.centre.x)},\"z\":{F(placed.centre.y)},\"reach\":{F(r.LandReach)},\"peak\":{F(r.peak)},");
        sb.Append($"\"col\":{Q(Hex(b.Look(IslandGround.Low).colour))},\"beach\":{Q(Hex(b.beach.colour))},\"high\":{Q(Hex(b.Look(IslandGround.High).colour))},");
        sb.Append($"\"biome\":{Q(b.id)},\"name\":{Q(b.name)},\"scale\":{Q(r.scale.ToString())},\"sea\":{Q(placed.sea.ToString())},\"grant\":{Q(grant.ToString())},\"strange\":{F(r.strangeness * 100f)},");
        sb.Append($"\"oddity\":{Q(b.oddity)},\"goods\":{List(b.goods)},\"fish\":{List(b.fish)},\"hunts\":{List(b.hunts)},\"wrecks\":{List(b.wrecks)},\"signs\":{List(b.signs)},");
        sb.Append($"\"landings\":{IslandCheck.Landings(shape).Count},\"canopy\":{F(b.canopy)},");
        sb.Append($"\"draw\":{Q(plan.draw?.type.name)},");
        sb.Append("\"sites\":[" + string.Join(",", plan.sites.OrderByDescending(s => s.type.tier).Select(s => $"{{\"n\":{Q(s.type.name)},\"t\":{Q(s.type.tier.ToString())},\"kind\":{Q(s.type.kind.ToString())},\"gives\":{Q(s.type.gives)}}}")) + "],");
        sb.Append("\"views\":[" + string.Join(",", plan.views.sights.Select(v => $"{{\"n\":{Q(v.type.name)},\"id\":{Q(v.type.id)},\"tell\":{Q(v.type.tell.ToString())},\"shows\":{Q(v.type.shows.ToString())},\"way\":{Q(v.approach.ToString())},\"from\":{Q(v.vantage?.kind.ToString())},\"reached\":{(v.reached ? "true" : "false")}}}")) + "],");
        sb.Append(anchor == null ? "\"ship\":null," : $"\"ship\":{{\"row\":{F(anchor.row)},\"quay\":{(anchor.quay ? "true" : "false")},\"close\":{(anchor.close ? "true" : "false")}}},");
        sb.Append($"\"gorge\":{(shape.gorge != null ? "true" : "false")},");
        var life = IslandNature.For(r, plan.size);
        sb.Append("\"hunters\":[" + string.Join(",", life.animals.Where(a => a.Hunts).Select(a => $"{{\"n\":{Q(a.name)},\"active\":{Q(a.active.ToString())},\"tell\":{Q(a.tell)},\"body\":{Q(a.body.ToString())},\"myth\":{(a.role == LifeRole.Myth ? "true" : "false")}}}")) + "],");
        sb.Append("\"prey\":[" + string.Join(",", life.animals.Where(a => a.role == LifeRole.Prey).Select(a => Q(a.name))) + "],");
        sb.Append($"\"water\":{(shape.recipe.wetness >= 0.45f || plan.sites.Any(x => x.type.id == "spring") ? "true" : "false")},");
        sb.Append($"\"coast\":{Coast(p => shape.Height(p), Vector2.zero, shape.recipe.Reach)},FAR}}");
        var e = new Entry { json = sb.ToString(), name = b.name, centre = placed.centre, summit = r.peak + Views.Eye };
        foreach (var v in plan.views.sights)
            if (v.type.place != SightPlace.Sky && Views.SeenMetres(v.type) >= 1500f) e.sights.Add((v.type.name, new Vector3(placed.centre.x + v.top.x, v.top.y, placed.centre.y + v.top.z), Views.SeenMetres(v.type)));
        return e;
    }

    static Entry Hand(IslandPlan plan, int index, string id, string name, string[] goods, string[] fish, string oddity, string kind, string draw)
    {
        var sb = new StringBuilder();
        sb.Append($"{{\"id\":{index},\"key\":{-1 - index},\"x\":{F(plan.centre.x)},\"z\":{F(plan.centre.y)},\"reach\":{F(plan.half)},\"peak\":{F(plan.peak)},");
        sb.Append($"\"col\":\"#3f7a2c\",\"beach\":\"#dbcc9e\",\"high\":\"#56703f\",\"biome\":{Q(id)},\"name\":{Q(name)},\"scale\":\"Small\",\"sea\":\"Scattered\",\"grant\":\"None\",\"strange\":0,\"oddity\":{Q(oddity)},");
        sb.Append($"\"goods\":{List(goods)},\"fish\":{List(fish)},\"hunts\":[],\"wrecks\":{List(id == "wreck" ? new[] { "your own boat" } : Array.Empty<string>())},\"signs\":[],\"landings\":2,\"canopy\":{(id == "forest" ? "20" : "8")},");
        sb.Append($"\"draw\":{Q(draw)},\"sites\":[{{\"n\":{Q(draw)},\"t\":\"Major\",\"kind\":{Q(kind)},\"gives\":{Q(oddity)}}}],\"views\":[],\"ship\":{{\"row\":120,\"quay\":false,\"close\":false}},\"gorge\":false,\"hunters\":[],\"prey\":[],\"water\":true,");
        sb.Append($"\"coast\":{Coast(p => plan.Height(p), plan.centre, plan.half)},FAR}}");
        return new Entry { json = sb.ToString(), name = name, centre = plan.centre, summit = plan.peak + Views.Eye };
    }

    static void Far(List<Entry> all)
    {
        Parallel.For(0, all.Count, k =>
        {
            var a = all[k];
            var seen = new List<(float d, int to, string what)>();
            for (int j = 0; j < all.Count; j++)
            {
                var b = all[j];
                if (b == a || (b.centre - a.centre).magnitude > FarMost) continue;
                foreach (var s in b.sights)
                {
                    float d = (new Vector2(s.top.x, s.top.z) - a.centre).magnitude;
                    if (d > s.seen || !Views.AcrossTheSea(a.summit, s.top.y, d, Horizon.WorldRadius)) continue;
                    seen.Add((d, j, s.name));
                }
            }
            seen.Sort((x, y) => x.d.CompareTo(y.d));
            a.json = a.json.Replace("FAR", "\"far\":[" + string.Join(",", seen.Take(8).Select(x => $"{{\"to\":{x.to},\"n\":{Q(x.what)},\"km\":{F(x.d / 1000f)}}}")) + "]");
        });
    }
}
