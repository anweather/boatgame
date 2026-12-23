using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The hulk landing's plan drawn from above with no Unity and checked in words: `hulk-landing <plan png>` lays the water by its depth, the island, every street, row and lane by its kind, every hull to her own outline with her door, the High Planks and the boats, and prints the hulls, the ways and what lies where it should not; `hulk-landing where <hull> <x,y,z> ...` gives places in a hull's own metres as the ground's, for a picture taken from inside her; `hulk-landing town <folder>` prints how it works as a town (every home's walk to water, the children's raft, the market, work and the landing, the light, what is seen) and draws its key map and where people walk at dawn, noon and dusk.
public static class HulkLandingTool
{
    const float FromX = 232f, FromZ = 168f, Wide = 150f, Deep = 214f, Step = 0.125f;

    static Color WayColour(HulkWayKind k) => k switch
    {
        HulkWayKind.Quay => new Color(0.86f, 0.74f, 0.5f),
        HulkWayKind.Street => new Color(0.99f, 0.95f, 0.84f),
        HulkWayKind.Ring => new Color(0.95f, 0.8f, 0.72f),
        HulkWayKind.Row => new Color(0.87f, 0.84f, 0.76f),
        HulkWayKind.Squeeze => new Color(0.95f, 0.55f, 0.3f),
        HulkWayKind.Low => new Color(0.62f, 0.72f, 0.6f),
        HulkWayKind.Fire => new Color(0.9f, 0.4f, 0.3f),
        HulkWayKind.Green => new Color(0.35f, 0.8f, 0.4f),
        HulkWayKind.Bridge or HulkWayKind.Deck => new Color(0.95f, 0.85f, 0.2f),
        HulkWayKind.Gangway => new Color(1f, 0.6f, 0.1f),
        _ => new Color(0.75f, 0.72f, 0.66f),
    };

    static Color KindColour(string kit) => kit switch
    {
        HulkLandingKit.HighStern => new Color(0.38f, 0.26f, 0.34f),
        HulkLandingKit.HalfSunk => new Color(0.36f, 0.42f, 0.36f),
        HulkLandingKit.Loft => new Color(0.34f, 0.36f, 0.5f),
        HulkLandingKit.CutHull => new Color(0.55f, 0.28f, 0.16f),
        HulkLandingKit.Flagship => new Color(0.6f, 0.12f, 0.1f),
        _ => new Color(0.33f, 0.25f, 0.19f),
    };

    public static int Run(string[] args)
    {
        var p = HulkLanding.Plan;
        if (args.Length > 3 && args[1] == "where") return Where(p, args[2], args.Skip(3));
        if (args.Length > 2 && args[1] == "town") return Town(p, args[2]);
        foreach (var b in p.buildings) Console.WriteLine($"{b.household.name}: {b.kit}, {b.wide:0.0} by {b.deep:0.0} m at {b.at.x:0.0},{b.at.y:0.0}, floor {b.floor:0.00}, water {-HulkLandingGround.HeightAt(b.at.x, b.at.y):0.0} m deep");
        foreach (var w in p.ways.Where(w => w.kind != HulkWayKind.Door)) Console.WriteLine($"{w.name}: {w.kind}, {w.half * 2f:0.0} m wide, {HulkLanding.LengthOf(w.line):0} m, {w.up[0]:0.0} to {w.up[^1]:0.0} m up");
        Console.WriteLine($"{p.buildings.Count} buildings, {p.spans.Count} deck planks, {p.boats.Count} boats");
        foreach (var f in HulkLanding.Faults(p)) Console.WriteLine("FAULT " + f);
        if (args.Length > 1) Draw(p, args[1]);
        return 0;
    }

    static int Where(HulkLandingPlan p, string hull, IEnumerable<string> places)
    {
        var b = p.Hull(hull);
        var stand = HulkLanding.Stand(b, HulkSwell.Calm);
        var door = HulkLandingKit.DoorAt(b);
        Console.WriteLine($"{hull}: {b.kit}, {b.wide:0.00} by {b.deep:0.00} m, her door at {door.x:0.00},{door.y:0.00}, her deck at {HulkLandingKit.DeckOf(b):0.00}");
        foreach (var place in places)
        {
            var at = place.Split(',').Select(v => float.Parse(v, System.Globalization.CultureInfo.InvariantCulture)).ToArray();
            var w = stand.World(new Vector3(at[0], at[1], at[2]));
            Console.WriteLine(FormattableString.Invariant($"{w.x:0.00},{w.y:0.00},{w.z:0.00}"));
        }
        return 0;
    }

    static readonly (string quarter, Color colour, string[] hulls)[] Quarters =
    {
        ("the landing", new Color(0.93f, 0.8f, 0.5f), new[] { "the inn", "the berth reeve's stern" }),
        ("the high sterns", new Color(0.62f, 0.45f, 0.68f), new[] { "the wreck finder's stern", "the pilot's stern", "the knot judge's stern", "the wreck broker's stern", "the old captain's stern" }),
        ("the smoky hulls", new Color(0.3f, 0.3f, 0.32f), new[] { "the tar boiler", "the smokehouse" }),
    };

    static Color QuarterOf(SettlementBuilding b)
    {
        foreach (var (_, colour, hulls) in Quarters)
            if (hulls.Contains(b.household.name)) return colour;
        return b.kit switch { HulkLandingKit.Flagship => new Color(0.75f, 0.16f, 0.13f), HulkLandingKit.HalfSunk => new Color(0.45f, 0.6f, 0.42f), HulkLandingKit.Loft => new Color(0.36f, 0.45f, 0.7f), _ => new Color(0.6f, 0.42f, 0.28f) };
    }

    static int Town(HulkLandingPlan p, string folder)
    {
        var town = new HulkTown(p);
        System.IO.Directory.CreateDirectory(folder);
        var walks = town.Walks();
        Console.WriteLine($"{town.People} people in {walks.Count} homes");
        Console.WriteLine("| Home | People | Works at | Water | Children's raft | Market | Work | Landing |\n|---|---|---|---|---|---|---|---|");
        foreach (var w in walks) Console.WriteLine($"| {w.home[4..]} | {HulkTown.Of(w.home).people} | {HulkTown.Of(w.home).work} | {w.water:0} | {w.raft:0} | {w.market:0} | {w.work:0} | {w.landing:0} |");
        void Said(string what, IEnumerable<float> far)
        {
            var all = far.OrderBy(v => v).ToList();
            Console.WriteLine($"{what}: middle {all[all.Count / 2]:0} m, worst {all[^1]:0} m");
        }
        Said("water", walks.Select(w => w.water));
        Said("raft", walks.Select(w => w.raft));
        Said("market", walks.Select(w => w.market));
        Said("work", walks.Where(w => HulkTown.Of(w.home).work != "home").Select(w => w.work));
        Said("landing", walks.Select(w => w.landing));
        var (main, mainLit) = town.Light(w => w.kind == HulkWayKind.Street || w.name == HulkLanding.QuayName, 7.5f);
        var (all, allLit) = town.Light(w => w.Afloat && w.name != "the island causeway", 12.5f);
        Console.WriteLine($"lamps: {HulkLanding.Lamps(p).Count()}; the quay and Hawser Street {mainLit * 100f:0}% within 7.5 m of one, the farthest {main:0.0} m; all the ways {allLit * 100f:0}% within 12.5 m, the farthest {all:0.0} m");
        var (sail, any) = town.Seen();
        Console.WriteLine($"the mark sail is seen from {sail * 100f:0}% of the ways, some landmark from {any * 100f:0}%");
        foreach (var e in town.DeadEnds()) Console.WriteLine("DEAD END " + e);
        foreach (string when in new[] { "dawn", "noon", "dusk" })
        {
            var flow = town.Flow(when);
            var by = flow.GroupBy(f => town.on[f.Key.Item1].name).Select(g => (g.Key, g.Max(f => f.Value))).OrderByDescending(g => g.Item2).Take(6);
            Console.WriteLine($"{when}: {string.Join(", ", by.Select(b => $"{b.Key} {b.Item2}"))}");
            Draw(p, System.IO.Path.Combine(folder, $"flow-{when}.png"), town, when);
        }
        Draw(p, System.IO.Path.Combine(folder, "key-map.png"), town, "key");
        return 0;
    }

    static void Draw(HulkLandingPlan p, string file, HulkTown town = null, string what = "plan")
    {
        int w = (int)(Wide / Step), h = (int)(Deep / Step);
        bool flat = what != "plan", flow = flat && what != "key";
        var pic = new Picture(w, h);
        var c = new Color[w * h];
        for (int j = 0; j < h; j++)
            for (int i = 0; i < w; i++)
            {
                float y = HulkLandingGround.HeightAt(FromX + i * Step, FromZ + j * Step);
                c[j * w + i] = y > 0f ? new Color(0.76f, 0.7f, 0.56f) : flat ? Color.Lerp(new Color(0.8f, 0.86f, 0.84f), new Color(0.68f, 0.79f, 0.83f), -y / 6.5f) : Color.Lerp(new Color(0.52f, 0.66f, 0.64f), new Color(0.2f, 0.34f, 0.42f), -y / 6.5f);
            }
        void Paint(Func<Vector2, bool> on, Color to, Vector2 at, float reach)
        {
            for (int j = Mathf.Max(0, (int)((at.y - reach - FromZ) / Step)); j <= Mathf.Min(h - 1, (int)((at.y + reach - FromZ) / Step)); j++)
                for (int i = Mathf.Max(0, (int)((at.x - reach - FromX) / Step)); i <= Mathf.Min(w - 1, (int)((at.x + reach - FromX) / Step)); i++)
                    if (on(new Vector2(FromX + i * Step, FromZ + j * Step))) c[j * w + i] = to;
        }
        void Line(Vector2[] line, float half, Color to)
        {
            for (int k = 1; k < line.Length; k++)
            {
                var piece = new[] { line[k - 1], line[k] };
                Paint(q => SettlementSums.Nearest(piece, q, out _) < half, to, (piece[0] + piece[1]) * 0.5f, Vector2.Distance(piece[0], piece[1]) * 0.5f + half);
            }
        }
        foreach (var o in p.ways.Where(o => !o.High && o.kind != HulkWayKind.Gangway)) Line(o.line, o.half, flow ? new Color(0.95f, 0.95f, 0.93f) : WayColour(o.kind));
        foreach (var b in p.buildings)
        {
            var form = HulkLandingKit.FormOf(b);
            Paint(q =>
            {
                var d = q - b.at;
                float x = Vector2.Dot(d, b.Across) * (b.mirrored ? -1f : 1f) + b.wide * 0.5f, z = b.deep * 0.5f - Vector2.Dot(d, b.front);
                var local = new Vector3(x, 0f, z) - new Vector3(form.stem.x, 0f, form.stem.z);
                float s = -Vector3.Dot(local, form.fore), across = Vector3.Dot(local, form.abeam);
                return s >= 0f && s <= form.length && Mathf.Abs(across) < form.Wide(s, form.side * 0.8f);
            }, flow ? new Color(0.62f, 0.62f, 0.6f) : flat ? QuarterOf(b) : KindColour(b.kit), b.at, 27f);
            var door = HulkLanding.DoorOf(b);
            Paint(q => Vector2.Distance(q, door) < 0.55f, Color.white, door, 1f);
        }
        foreach (var o in p.ways.Where(o => o.High || o.kind == HulkWayKind.Gangway)) Line(o.line, o.kind == HulkWayKind.Deck ? 0.25f : o.half, flow ? new Color(0.85f, 0.85f, 0.8f) : WayColour(o.kind));
        foreach (var (at, _, _) in p.boats) Paint(q => Vector2.Distance(q, at) < 0.9f, new Color(0.9f, 0.9f, 0.85f), at, 1f);
        void Dot(Vector2 at, float round, Color to) => Paint(q => Vector2.Distance(q, at) < round, to, at, round + 0.2f);
        if (flow)
            foreach (var ((from, to), people) in town.Flow(what)) Line(new[] { town.at[from], town.at[to] }, 0.12f + 0.035f * people, new Color(0.85f, 0.25f, 0.15f));
        if (what == "key")
        {
            foreach (var l in HulkLanding.Lamps(p))
            {
                Dot(l.at, 0.75f, new Color(0.3f, 0.2f, 0f));
                Dot(l.at, 0.55f, new Color(1f, 0.85f, 0.1f));
            }
            foreach (var o in p.places.Where(o => o.kind is HulkStandKind.Rain or HulkStandKind.Table or HulkStandKind.Bell))
            {
                Dot(o.at, 1.35f, Color.white);
                Dot(o.at, 1.1f, o.kind == HulkStandKind.Rain ? new Color(0.05f, 0.35f, 0.9f) : o.kind == HulkStandKind.Bell ? new Color(0.1f, 0.1f, 0.1f) : new Color(0.95f, 0.5f, 0.1f));
            }
            foreach (var at in new[] { new Vector2(300f, 247.7f), new Vector2(300f, 284.4f), new Vector2(290.2f, 210.6f), new Vector2(300f, 318f) }) Paint(q => Mathf.Abs(Vector2.Distance(q, at) - 4.2f) < 0.35f, Color.white, at, 5f);
            foreach (var (_, at) in HulkTown.Landmarks) Paint(q => Mathf.Abs(q.x - at.x) + Mathf.Abs(q.y - at.z) < 2.6f, Color.black, new Vector2(at.x, at.z), 3f);
            foreach (var (_, at) in HulkTown.Landmarks) Paint(q => Mathf.Abs(q.x - at.x) + Mathf.Abs(q.y - at.z) < 2f, new Color(1f, 0.95f, 0.3f), new Vector2(at.x, at.z), 3f);
        }
        for (int j = 0; j < h; j++)
            for (int i = 0; i < w; i++) pic.Set(i, h - 1 - j, c[j * w + i].r, c[j * w + i].g, c[j * w + i].b);
        pic.Save(file);
        Console.WriteLine(file);
    }
}
