// The starting village before and after the ruining storm (S06): `home-ruin <folder> [seed]` draws before-after.png, the village from above at one scale, before it, in its eye and the morning after (thatch gold; a building torn shows its frame and floor, bare its posts, down its wreckage; the dock's boards, the canoes and the racks where the sea left them, the palms felled, the sea's reach a pale line, the wind's way an arrow), and prints each building's state and what bore on it, and where the people sat it out.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using UnityEngine;

public static class HomeRuinTool
{
    const float FromU = -46f, ToU = 40f, FromV = -40f, ToV = 60f, Scale = 9f;
    const int Head = 70;

    static readonly Color Thatch = new(0.86f, 0.72f, 0.38f), Ridge = new(0.62f, 0.48f, 0.22f), Floor = new(0.62f, 0.5f, 0.36f), Wood = new(0.24f, 0.16f, 0.1f), Board = new(0.72f, 0.58f, 0.4f), Hull = new(0.38f, 0.2f, 0.1f), Net = new(0.2f, 0.75f, 0.8f), Crown = new(0.16f, 0.42f, 0.14f), Trunk = new(0.5f, 0.42f, 0.3f), Strand = new(0.95f, 0.98f, 1f);

    public static HomeVillageRuin Ruin(int seed, out IslandPlan island, out List<(Vector2 foot, float height)> palms)
    {
        var home = island = IslandPlan.Home(seed);
        palms = PalmGroves.Place(island, seed).Select(p => (home.centre + p.Foot, p.height)).ToList();
        return HomeVillageRuin.Of(HomeVillage.Lay(HomeVillageTool.Site(seed)), new HomeRuinStorm { way = -island.villageWay, wind = RuiningStorm.WindSpeed }, palms);
    }

    public static int Run(string[] args)
    {
        string folder = args.Length > 1 ? args[1] : "home-ruin";
        int seed = args.Length > 2 ? int.Parse(args[2], CultureInfo.InvariantCulture) : 1;
        IslandWorld.Current.GrowHome(true);
        Directory.CreateDirectory(folder);
        var ruin = Ruin(seed, out _, out var palms);
        Say(ruin, seed);
        int wide = (int)((ToU - FromU) * Scale), high = (int)((ToV - FromV) * Scale);
        var pic = new Picture(wide * 3 + 32, high + Head);
        ThingsInteriorTool.Text(pic, 10, 14, $"the village before the great storm (seed {seed})", 3, Color.white);
        ThingsInteriorTool.Text(pic, wide + 26, 14, $"in its eye: {ruin.buildings.Count(b => b.first == HomeLeft.Whole)} of {ruin.buildings.Count} with a roof", 3, Color.white);
        ThingsInteriorTool.Text(pic, wide * 2 + 42, 14, $"the morning after: {ruin.Roofed} of {ruin.buildings.Count} with a roof", 3, Color.white);
        ThingsInteriorTool.Text(pic, wide + 26, 42, "gold: thatch, brown: a floor or frame open to the sky, pale line: where the sea came to", 2, Color.white);
        Draw(new HomeVillageTool.Sheet(pic, ruin.plan.site, FromU, FromV, ToU, ToV, Scale, 0, Head), ruin, palms, -1f);
        Draw(new HomeVillageTool.Sheet(pic, ruin.plan.site, FromU, FromV, ToU, ToV, Scale, wide + 16, Head), ruin, palms, ruin.storm.shape.Middle);
        Draw(new HomeVillageTool.Sheet(pic, ruin.plan.site, FromU, FromV, ToU, ToV, Scale, wide * 2 + 32, Head), ruin, palms, ruin.storm.Over);
        string path = Path.Combine(folder, "before-after.png");
        pic.Save(path);
        Console.WriteLine("wrote " + path);
        return 0;
    }

    static void Say(HomeVillageRuin r, int seed)
    {
        var c = CultureInfo.InvariantCulture;
        Console.WriteLine($"seed {seed}: {r.Text}, {r.Roofed} of {r.buildings.Count} with a roof; {r.strewn.Count(s => s.board)} boards of the dock and {r.strewn.Count(s => !s.board)} canoes, racks and nets strewn; {r.palms.Count} palms down");
        Console.WriteLine("| building | made | age | wind it felt | its strain (1 loses its thatch) | the sea over its ground | in the eye | goes, min | the wind back, its strain then | in the morning | goes further, min |");
        Console.WriteLine("|---|---|---|---|---|---|---|---|---|---|---|");
        string When(float t) => float.IsInfinity(t) ? "" : (t / 60f).ToString("0.0", c);
        foreach (var b in r.buildings)
            Console.WriteLine(string.Format(c, "| {0} | {1}, {2} | {3:0.00} | {4:0} m/s | {5:0.00} | {6} | {7} | {8} | {9:0} m/s, {10:0.00} | {11} | {12} |", b.hut.name, b.hut.walls.ToString().ToLowerInvariant(), b.hut.raise.ToString().ToLowerInvariant(), b.hut.age, b.felt * r.storm.wind, b.Strain, b.wet > 0f ? b.wet.ToString("0.0 m", c) : "dry", b.first.ToString().ToLowerInvariant() + (b.racked ? ", leaning" : ""), When(b.goesAt), b.feltBack * r.storm.wind, b.strainBack, b.left.ToString().ToLowerInvariant(), When(b.worseAt)));
        if (r.late != null) Console.WriteLine(string.Format(c, "late: one old, in {0}; {1:0} m from the far lee, {2:0.00} m/s by themselves, {3:0} s to get out; fetched with an arm under theirs in {4:0} s of the eye's {5:0}, at their own pace {6:0}, by themselves {7:0}", r.late.home.hut.name, HomeVillageRuin.Length(r.late.back), r.late.pace, r.late.getsOut, r.late.Helped - r.late.eyeFrom, r.late.eyeTo - r.late.eyeFrom, r.late.AtTheirOwnPace - r.late.eyeFrom, r.late.Alone - r.late.eyeFrom));
        Console.WriteLine(string.Format(c, "in the eye the others go {0:0} m, to a place {1:0.00} in the lee of the wind back", (r.across - r.refuge).magnitude, r.acrossLee));
        Console.WriteLine(string.Format(c, "the refuge {0:0} m from the fire, {1:0} m up, {2:0.00} in the hill's lee", (r.refuge - r.plan.site.middle).magnitude, r.plan.Ground(r.refuge), r.refugeLee));
        Console.WriteLine("| from | who | leaves, min before | in the lee, min before | comes down, min after it is overhead | on the beach |");
        Console.WriteLine("|---|---|---|---|---|---|");
        foreach (var g in r.people.GroupBy(p => p.hut))
        {
            var p = g.FirstOrDefault(x => !x.late) ?? g.First();
            Console.WriteLine(string.Format(c, "| {0} | {1} | {2:0.0} | {3:0.0} | {4:0.0} | {5:0.0} |", r.plan.huts[g.Key].name, string.Join(", ", g.GroupBy(x => x.age).Select(a => $"{a.Count()} {a.Key.ToString().ToLowerInvariant()}")), -p.leaves / 60f, -p.arrives / 60f, p.comesDown / 60f, p.back / 60f));
        }
    }

    static void Draw(HomeVillageTool.Sheet s, HomeVillageRuin r, List<(Vector2 foot, float height)> palms, float since)
    {
        bool after = since > 0f, second = since > r.storm.shape.EyeTo;
        var plan = r.plan;
        HomeVillageTool.Ground(s, plan, true);
        if (after) SeaLine(s, plan);
        else Dock(s, plan);
        foreach (var p in plan.pieces)
            if (p.kind is HomePieceKind.Fire or HomePieceKind.Seat or HomePieceKind.Bench) s.Box(p.at, p.Across, p.half, new Color(0.35f, 0.33f, 0.32f));
        if (!after)
            foreach (var shore in plan.shore) Shore(s, shore.at, shore.Along, shore.lng, shore.kind == HomeShoreKind.Canoe);
        foreach (var b in r.buildings) Building(s, b.hut, b.At(since), plan.site.seed);
        if (!after)
        {
            foreach (var p in palms.Where(p => Near(plan, p.foot))) Palm(s, p.foot, p.foot);
            return;
        }
        foreach (var t in r.strewn)
        {
            var along = HomeVillageSite.Compass(t.turn);
            if (t.board) s.Box(t.at, along, new Vector2(Mathf.Min(t.lng, 3f) * 0.5f, 0.14f), Board);
            else Shore(s, t.at, along, t.lng, t.name.Contains("canoe"));
        }
        foreach (var p in r.palms) Palm(s, p.foot, since >= p.goesAt ? p.foot + HomeVillageSite.Compass(p.turn) * p.height : p.foot);
        if (r.late != null && !second) s.Dot(r.late.who.door, 0.45f, new Color(0.95f, 0.25f, 0.2f));
        foreach (var p in r.people.Where(_ => second)) s.Dot(p.beach, 0.28f, new Color(0.95f, 0.25f, 0.2f));
        var way = second ? -r.storm.way : r.storm.way;
        var tail = plan.site.At(ToU - 10f, ToV - (second ? 14f : 5f));
        s.Line(tail, tail + way * 9f, 0.5f, Color.white);
        for (int k = -1; k <= 1; k += 2) s.Line(tail + way * 9f, tail + way * 6.5f + new Vector2(way.y, -way.x) * (k * 1.6f), 0.5f, Color.white);
    }

    static bool Near(HomeVillagePlan plan, Vector2 p) => (p - plan.site.middle).magnitude < HomeVillageRuin.PalmsWithin;

    static void SeaLine(HomeVillageTool.Sheet s, HomeVillagePlan plan)
    {
        for (int y = 0; y < s.h; y++)
            for (int x = 0; x < s.w; x++)
            {
                float g = plan.Ground(s.World(x, y));
                if (g > 0f && g < HomeVillageRuin.SeaReach) s.Set(s.ox + x, s.oy + y, new Color(0.45f, 0.42f, 0.36f), 0.35f);
                if (Mathf.Abs(g - HomeVillageRuin.SeaReach) < 0.02f) s.Set(s.ox + x, s.oy + y, Strand, 0.8f);
            }
    }

    static void Dock(HomeVillageTool.Sheet s, HomeVillagePlan plan)
    {
        var site = plan.site;
        s.Box(site.dockFrom + site.toSea * (site.dockLength * 0.5f), site.Side, new Vector2(HomeVillageSite.DockWide * 0.5f, site.dockLength * 0.5f), Board);
        s.Box(site.DockHead, site.Side, new Vector2(HomeVillageSite.HeadHalfWide, HomeVillageSite.HeadLong * 0.5f), Board);
    }

    static void Shore(HomeVillageTool.Sheet s, Vector2 at, Vector2 along, float lng, bool canoe)
    {
        if (canoe) s.Fill(q => { var d = q - at; float x = Vector2.Dot(d, along) / (lng * 0.5f), y = Vector2.Dot(d, new Vector2(-along.y, along.x)) / 0.4f; return x * x + y * y <= 1f; }, at, lng, Hull);
        else s.Line(at - along * (lng * 0.5f), at + along * (lng * 0.5f), 0.4f, Net);
    }

    static void Palm(HomeVillageTool.Sheet s, Vector2 foot, Vector2 crown)
    {
        s.Line(foot, crown, 0.35f, Trunk);
        for (int k = 0; k < 7; k++) s.Line(crown, crown + HomeVillageSite.Compass(k * 51.4f) * 1.9f, 0.4f, Crown);
    }

    static void Building(HomeVillageTool.Sheet s, HomeHut h, HomeLeft left, int seed)
    {
        float reach = Mathf.Max(h.wide, h.deep);
        if (left == HomeLeft.Down)
        {
            for (int k = 0; k < 16; k++)
            {
                float U(int n) => Seeded.Unit(seed, h.index * 40 + k, 15290 + n);
                var at = h.World(new Vector2((U(0) - 0.5f) * (h.wide + 2f), (U(1) - 0.5f) * (h.deep + 2f)));
                s.Line(at, at + HomeVillageSite.Compass(U(2) * 360f) * (1f + U(3) * 1.8f), 0.18f, k % 3 == 0 ? Thatch * 0.8f : Wood);
            }
            return;
        }
        if (left == HomeLeft.Whole)
        {
            s.Fill(q => h.Outside(q) <= 0.4f, h.at, reach, Thatch);
            s.Outline(q => h.Outside(q) - 0.4f, h.at, reach, Ridge, 2f);
            if (h.Round) s.Dot(h.at, 0.4f, Ridge);
            else s.Line(h.World(new Vector2(-h.wide * 0.5f, 0f)), h.World(new Vector2(h.wide * 0.5f, 0f)), 0.35f, Ridge);
            return;
        }
        if (left == HomeLeft.Torn)
        {
            s.Fill(q => h.Outside(q) <= 0f, h.at, reach, Floor);
            s.Outline(q => h.Outside(q), h.at, reach, Wood, 3f);
            for (int k = 0; k < 8; k++) s.Line(h.at, h.World(new Vector2(Mathf.Sin(k * Mathf.PI / 4f) * h.wide * 0.5f, Mathf.Cos(k * Mathf.PI / 4f) * h.deep * 0.5f)), 0.14f, Wood);
            return;
        }
        s.Fill(q => h.Outside(q) <= 0f, h.at, reach, Floor * 0.8f, 0.45f);
        for (int k = 0; k < 10; k++)
        {
            float a = k * Mathf.PI / 5f;
            var p = new Vector2(Mathf.Sin(a) * h.wide * 0.5f, Mathf.Cos(a) * h.deep * 0.5f);
            if (!h.Round) p = new Vector2(Mathf.Clamp(p.x * 1.4f, -h.wide * 0.5f, h.wide * 0.5f), Mathf.Clamp(p.y * 1.4f, -h.deep * 0.5f, h.deep * 0.5f));
            s.Dot(h.World(p), 0.24f, Wood);
        }
    }
}
