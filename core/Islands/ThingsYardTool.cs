// The yard plan drawn from above (C148): for the valley's fishing quarter and the five villages, each home by its trade with its door, the other buildings, the ways, the bounds and the things laid before, and the yard's things by kind (seats and tables orange, stores brown, tools blue, the fisher's gear cyan, toys magenta, hen coops and troughs yellow, washlines white; a chocked thing ringed red), with the households, the kinds and anything out of rule printed; things-yard [folder] [site ...].
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Draft;
using UnityEngine;

public static class ThingsYardTool
{
    public static int Run(string[] args)
    {
        string folder = args.Length > 1 ? args[1] : "things-yard";
        Directory.CreateDirectory(folder);
        var keys = args.Length > 2 ? args.Skip(2).ToArray() : YardSites.All;
        var all = new Dictionary<ThingKind, int>();
        foreach (var key in keys)
        {
            var site = YardSites.Of(key);
            var things = YardPlan.Lay(site);
            Print(site, things);
            foreach (var (k, n) in YardPlan.Count(things)) all[k] = all.TryGetValue(k, out int m) ? m + n : n;
            var (lo, hi) = Bounds(site);
            if (key == YardSites.Quarter)
            {
                Draw(site, things, lo, hi, 3f, Path.Combine(folder, "quarter-whole.png"));
                var first = site.homes[0].at;
                var mid = site.homes[site.homes.Count / 3].at;
                Draw(site, things, mid - new Vector2(34f, 26f), mid + new Vector2(34f, 26f), 12f, Path.Combine(folder, "quarter-close-a.png"));
                Draw(site, things, first - new Vector2(10f, 12f), first + new Vector2(58f, 40f), 12f, Path.Combine(folder, "quarter-close-b.png"));
            }
            else
            {
                Draw(site, things, lo, hi, 6f, Path.Combine(folder, $"{key}.png"));
                var busiest = site.homes.OrderByDescending(h => site.homes.Count(o => Vector2.Distance(o.at, h.at) < 25f)).First().at;
                Draw(site, things, busiest - new Vector2(30f, 22f), busiest + new Vector2(30f, 22f), 12f, Path.Combine(folder, $"{key}-close.png"));
            }
        }
        Console.WriteLine("all sites: " + string.Join(", ", all.OrderByDescending(p => p.Value).Select(p => $"{p.Key} {p.Value}")));
        return 0;
    }

    static (Vector2 lo, Vector2 hi) Bounds(YardSite site)
    {
        var lo = new Vector2(float.MaxValue, float.MaxValue);
        var hi = new Vector2(float.MinValue, float.MinValue);
        foreach (var h in site.homes) { lo = Vector2.Min(lo, h.at); hi = Vector2.Max(hi, h.at); }
        return (lo - Vector2.one * 14f, hi + Vector2.one * 14f);
    }

    public static void Print(YardSite site, List<YardThing> things)
    {
        int toys = things.Count(t => YardSizes.Toy(t.kind));
        Console.WriteLine($"== {site.key}: {site.homes.Count} homes, {things.Count} things ({toys} toys, {things.Count(t => t.chocked)} chocked)");
        foreach (var trade in site.homes.GroupBy(h => h.household.trade)) Console.WriteLine($"   {trade.Key}: {trade.Count()} homes, {trade.Sum(h => h.household.People)} people, {trade.Sum(h => h.household.children)} children");
        var missed = YardPlan.Missed(site);
        if (missed.Count > 0) Console.WriteLine("   no room for: " + string.Join(", ", missed.GroupBy(m => m.kind).OrderByDescending(g => g.Count()).Select(g => $"{g.Key} {g.Count()}")));
        Console.WriteLine("   " + string.Join(", ", YardPlan.Count(things).OrderByDescending(p => p.Value).Select(p => $"{p.Key} {p.Value}")));
        for (int i = 0; i < site.homes.Count; i++)
        {
            var mine = things.Where(t => t.home == i).ToList();
            if (site.key != YardSites.Quarter || i < 6)
                Console.WriteLine($"   {site.homes[i].name}: {site.homes[i].household}; {string.Join(", ", mine.Select(t => $"{t.kind}{(t.use == YardUse.Set ? "" : " " + t.use.ToString().ToLowerInvariant())}{(t.onWall ? " on the wall" : "")}"))}");
        }
    }

    static Color Of(ThingKind k) => k switch
    {
        ThingKind.Table or ThingKind.Bench or ThingKind.Stool or ThingKind.Chair => new Color(0.95f, 0.55f, 0.15f),
        ThingKind.Woodpile or ThingKind.Barrel or ThingKind.Bucket or ThingKind.WashTub or ThingKind.WaterButt or ThingKind.Basket or ThingKind.Sack or ThingKind.ChoppingBlock => new Color(0.55f, 0.35f, 0.18f),
        ThingKind.NetHeap or ThingKind.NetFloat or ThingKind.CrabPot or ThingKind.FishBasket or ThingKind.Oar => new Color(0.2f, 0.85f, 0.9f),
        ThingKind.HenCoop or ThingKind.Trough => new Color(0.95f, 0.85f, 0.2f),
        ThingKind.Washline => Color.white,
        _ when YardSizes.Toy(k) => new Color(0.95f, 0.2f, 0.75f),
        _ => new Color(0.25f, 0.4f, 0.95f),
    };

    static Color TradeColour(YardTrade t) => t switch
    {
        YardTrade.Fisher => new Color(0.35f, 0.5f, 0.75f),
        YardTrade.Farmer => new Color(0.55f, 0.6f, 0.3f),
        YardTrade.Smith => new Color(0.35f, 0.35f, 0.35f),
        YardTrade.Miller or YardTrade.Baker => new Color(0.8f, 0.75f, 0.6f),
        YardTrade.Woodman => new Color(0.45f, 0.35f, 0.25f),
        YardTrade.Quarryman => new Color(0.6f, 0.6f, 0.65f),
        YardTrade.Gentry => new Color(0.8f, 0.7f, 0.85f),
        _ => new Color(0.75f, 0.5f, 0.45f),
    };

    public static void Draw(YardSite site, List<YardThing> things, Vector2 lo, Vector2 hi, float scale, string path)
    {
        int w = Mathf.CeilToInt((hi.x - lo.x) * scale), h = Mathf.CeilToInt((hi.y - lo.y) * scale);
        var pic = new Picture(w, h);
        Vector2 World(int x, int y) => new(lo.x + (x + 0.5f) / scale, hi.y - (y + 0.5f) / scale);
        for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                var p = World(x, y);
                float g = site.height(p.x, p.y);
                float e = site.height(p.x + 0.5f, p.y + 0.5f) - g;
                float shade = Mathf.Clamp01(0.62f - e * 1.6f);
                if (g < site.water(p.x, p.y)) pic.Set(x, y, 0.2f, 0.35f, 0.55f);
                else pic.Set(x, y, 0.32f * shade + 0.1f, 0.45f * shade + 0.12f, 0.28f * shade + 0.08f);
            }
        void Fill(Func<Vector2, bool> inside, Vector2 a, Vector2 b, float reach, Color c)
        {
            int x0 = Mathf.FloorToInt((Mathf.Min(a.x, b.x) - reach - lo.x) * scale), x1 = Mathf.CeilToInt((Mathf.Max(a.x, b.x) + reach - lo.x) * scale);
            int y0 = Mathf.FloorToInt((hi.y - Mathf.Max(a.y, b.y) - reach) * scale), y1 = Mathf.CeilToInt((hi.y - Mathf.Min(a.y, b.y) + reach) * scale);
            for (int y = Mathf.Max(0, y0); y <= Mathf.Min(h - 1, y1); y++)
                for (int x = Mathf.Max(0, x0); x <= Mathf.Min(w - 1, x1); x++)
                    if (inside(World(x, y))) pic.Set(x, y, c.r, c.g, c.b);
        }
        void Capsule(Vector2 a, Vector2 b, float r, Color c) => Fill(p => YardSite.ToSegment(p, a, b) <= r, a, b, r, c);
        foreach (var (line, half) in site.ways)
            for (int i = 1; i < line.Length; i++) Capsule(line[i - 1], line[i], half, new Color(0.72f, 0.64f, 0.48f));
        foreach (var (at, reach, _) in site.laid) Capsule(at, at, reach, new Color(0.3f, 0.3f, 0.28f));
        foreach (var line in site.bounds)
            for (int i = 1; i < line.Length; i++) Capsule(line[i - 1], line[i], 0.6f / scale + 0.05f, new Color(0.25f, 0.15f, 0.08f));
        foreach (var b in site.buildings) Fill(p => b.Outside(p) <= 0f, b.at, b.at, Mathf.Max(b.wide, b.deep), new Color(0.5f, 0.5f, 0.5f));
        foreach (var home in site.homes)
        {
            var b = YardPlan.Building(home);
            Fill(p => b.Outside(p) <= 0f, b.at, b.at, Mathf.Max(b.wide, b.deep), TradeColour(home.household.trade));
            var (d0, d1) = YardPlan.DoorWay(home);
            Capsule(d0, d1, 0.15f, new Color(1f, 1f, 1f));
        }
        foreach (var t in things)
        {
            var (a, b, r) = t.Body;
            var c = Of(t.kind);
            if (t.kind == ThingKind.Washline)
            {
                Capsule(a, b, Mathf.Max(0.04f, 0.6f / scale), c);
                Capsule(a, a, 0.12f, c);
                Capsule(b, b, 0.12f, c);
                continue;
            }
            float drawn = Mathf.Max(r, 0.9f / scale);
            if (t.chocked) Capsule(a, b, drawn + 0.12f, new Color(1f, 0.1f, 0.1f));
            Capsule(a, b, drawn, c);
        }
        pic.Save(path);
        Console.WriteLine($"   wrote {path} ({w}x{h})");
    }
}
