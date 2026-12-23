using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The rookery landing's plan said in words and drawn with no Unity: `rookery-landing [<plan png>]` prints its buildings, ways and faults, and lays the cliff's height map from above with every way, building, door and stall, the lower ledges beside the higher; `rookery-landing views` prints each of the study's pictures as the kit bench's eye, aim and field of view, as JSON; `rookery-landing town <folder>` draws the key map and the flow at dawn, noon and dusk, and prints each home's walks.
[PlaceTool("rookery-landing")]
public static class RookeryLandingTool
{
    const float FromX = 176f, FromZ = 256f, Wide = 256f, Deep = 128f, Step = 0.2f;

    static Color WayColour(RookWay k) => k switch
    {
        RookWay.Quay => new Color(0.3f, 0.3f, 0.32f),
        RookWay.Street => new Color(0.98f, 0.9f, 0.7f),
        RookWay.Deck => new Color(0.7f, 0.5f, 0.3f),
        RookWay.Stair => new Color(1f, 1f, 1f),
        RookWay.Gallery => new Color(0.95f, 0.8f, 0.45f),
        RookWay.Lane => new Color(0.95f, 0.45f, 0.2f),
        RookWay.Door => new Color(0.75f, 0.68f, 0.6f),
        _ => new Color(0.85f, 0.78f, 0.66f),
    };

    static Color KindColour(string kit) => kit switch
    {
        RookeryLandingKit.NestHut => new Color(0.4f, 0.42f, 0.3f),
        RookeryLandingKit.Inn => new Color(0.95f, 0.72f, 0.15f),
        RookeryLandingKit.LedgeShop => new Color(0.3f, 0.5f, 0.7f),
        RookeryLandingKit.LiftHouse => new Color(0.6f, 0.3f, 0.6f),
        RookeryLandingKit.GannetHall => new Color(0.6f, 0.1f, 0.12f),
        _ => new Color(0.8f, 0.36f, 0.26f),
    };

    public static int Run(string[] args)
    {
        var p = RookeryLanding.Plan;
        if (args.Length > 1 && args[1] == "views") return Views();
        if (args.Length > 2 && args[1] == "town") return Town(p, args[2]);
        foreach (var b in p.buildings) Console.WriteLine($"{b.household.name}: {b.kit}, {b.wide:0.0} by {b.deep:0.0} m at {b.at.x:0.0},{b.at.y:0.0}, floor {b.floor:0.0}, front {b.front.x:0.00},{b.front.y:0.00}, door {RookeryLanding.DoorOf(b)}");
        foreach (var w in p.ways.Where(w => w.kind != RookWay.Door)) Console.WriteLine($"{w.name}: {w.kind}, {w.Narrowest * 2f:0.0} to {w.Widest * 2f:0.0} m wide, {w.Length:0} m, steepest {w.Steepest:0.00}, {w.line[0]} to {w.line[^1]}");
        foreach (var w in p.ways.Where(w => w.kind == RookWay.Door && w.Length > 4f)) Console.WriteLine($"long: {w.name} {w.Length:0.0} m");
        Console.WriteLine($"{p.buildings.Count} buildings, {p.stalls.Count} stalls, {p.boats.Count} boats");
        foreach (var f in RookeryLanding.Faults(p)) Console.WriteLine("FAULT " + f);
        if (args.Length > 1) Draw(p, args[1]);
        return 0;
    }

    static (string name, Vector3 eye, Vector3 at, float fov) Within((string house, float from, bool up) v)
    {
        var b = RookeryLanding.Plan.buildings.Find(o => o.household.name == v.house);
        float floor = v.up ? RookeryLandingKit.Storey : 0f, mid = b.wide * 0.5f;
        Vector3 W(float x, float y, float z) => CottageDress.World(b, new Vector3(x, y + floor, z));
        bool fromDoor = v.from > 0.5f;
        var eye = fromDoor ? W(mid + 0.1f, 1.62f, 1.15f) : W(mid, 1.55f, b.deep - 1.35f);
        var at = fromDoor ? W(mid - 0.15f, 1.1f, b.deep) : W(mid + 0.2f, 1.1f, 0f);
        return ($"inside-{v.house.Replace("the ", "").Replace("'s house", "").Replace("' house", "").Replace(" ", "-")}{(v.up ? "-up" : fromDoor ? "" : "-out")}", eye, at, 80f);
    }

    static int Views()
    {
        const float eyes = 1.68f;
        static Vector3 On(CliffLedge k, float x, float out_, float up) => RookeryCliff.On(k, RookeryCliff.AlongAt(x), out_) + Vector3.up * up;
        static Vector3 Ground(float x, float z, float up) => new(x, Mathf.Max(0f, RookeryLanding.Height(x, z)) + up, z);
        static Vector3 Foot(float x, float out_, float y) { var q = RookeryLanding.Rock(null, RookeryCliff.AlongAt(x), y, out_); return new Vector3(q.x, y, q.z); }
        var all = new (string name, Vector3 eye, Vector3 at, float fov)[]
        {
            ("from-the-sea", new(285f, 2.6f, 2f), new(332f, 42f, 300f), 38f),
            ("up-the-cliff", new(338f, 2.2f, 243f), new(362f, 42f, 320f), 84f),
            ("landing", new(284.8f, RookeryLanding.QuayDeck + eyes, 282f), new(294f, 17f, 345f), 74f),
            ("market", Foot(249.2f, 2.5f, RookeryLanding.MarketDeck + eyes), Foot(264f, 5.2f, RookeryLanding.MarketDeck + 1.7f), 76f),
            ("gut", Foot(236.4f, 2.6f, 3.1f + eyes), Foot(222f, 2.5f, 4.6f), 70f),
            ("family", On(CliffLedge.HighGallery, 208f, 3.6f, eyes), On(CliffLedge.HighGallery, 226f, 3.6f, 1.9f), 74f),
            ("hall", On(CliffLedge.HallLedge, 381f, 11.6f, eyes), On(CliffLedge.HallLedge, 395f, 1f, 6.6f), 80f),
            ("from-the-lookout", On(CliffLedge.CountStair, 338f, 6.15f, eyes + 0.15f), new(262f, 1f, 326f), 78f),
            ("down-on-the-landing", On(CliffLedge.HighGallery, 262f, 5.1f, eyes + 0.1f), Foot(268f, 9f, 3f), 80f),
            ("stairfoot", Ground(294f, 322f, eyes), On(CliffLedge.SecondFlight, 316f, 0f, 9f), 78f),
            ("low-gallery", On(CliffLedge.LowGallery, 242f, 4.2f, eyes), On(CliffLedge.LowGallery, 262f, 2.6f, 1.6f), 70f),
            ("inn", Ground(330f, 314f, eyes), Ground(343f, 323f, 3.6f), 70f),
            ("inside-the-hall", On(CliffLedge.HallLedge, 394f, -0.9f, eyes), On(CliffLedge.HallLedge, 392f, -13f, 2.6f), 80f),
            ("green", Ground(231f, 319.5f, eyes), Ground(222f, 328f, 1.6f), 70f),
            ("basin", Ground(244.6f, 329f, eyes), Ground(237f, 337f, 1.7f), 72f),
            ("evening", Ground(328.6f, 319.6f, eyes), Ground(337f, 328f, 2.6f), 72f),
            ("beach", Ground(216f, 306f, eyes), Ground(222f, 350f, 9f), 72f),
        };
        all = all.Concat(new[] { ("the grandmother's house", 0.72f, false), ("the grandmother's house", 0f, true), ("the seven sisters' house", 0f, true), ("the net mender's house", 0.72f, false), ("the quilter's house", 0.72f, false), ("the egg counter's house", 0.72f, false), ("the inn", 0.72f, false), ("the feather seller", 0.72f, false), ("the climber's house", 0.1f, false) }.Select(Within)).ToArray();
        static string Up(Vector3 q) => $"{q.x:0.00},{q.y - (q.x < 0f || q.z < 0f || q.x > RookeryShelf.Span || q.z > RookeryShelf.Span ? 0f : Mathf.Max(0f, TestGrounds.Use(RookeryLanding.Key).Height(q.x, q.z))):0.00},{q.z:0.00}";
        Console.WriteLine("{\n" + string.Join(",\n", all.Select(v => $"\"{v.name}\": \"--eye {Up(v.eye)} --at {Up(v.at)} --fov {v.fov}{(v.name is "from-the-sea" or "up-the-cliff" ? " --reach 620" : "")}\"")) + "\n}");
        return 0;
    }

    static float Middle(IEnumerable<float> all)
    {
        var s = all.OrderBy(v => v).ToList();
        return s[s.Count / 2];
    }

    static bool Sees(Vector3 eye, Vector3 at)
    {
        for (float t = 0.02f; t < 0.985f; t += 1.2f / (at - eye).magnitude)
        {
            var q = Vector3.Lerp(eye, at, t);
            if (RookeryShelf.HeightAt(q.x, q.z) > q.y) return false;
        }
        return true;
    }

    static int Town(RookPlan p, string folder)
    {
        System.IO.Directory.CreateDirectory(folder);
        var walks = new RookeryWalks(p);
        var rows = walks.Homes();
        Console.WriteLine("| Home | Water | A green | The market | Work | The landing |\n|---|---|---|---|---|---|");
        foreach (var r in rows) Console.WriteLine($"| {r.home} | {r.water:0} | {r.green:0} | {r.market:0} | {r.work:0} | {r.landing:0} |");
        var of = new (string, Func<RookeryWalks.Row, float>)[] { ("water", r => r.water), ("green", r => r.green), ("market", r => r.market), ("work", r => r.work), ("landing", r => r.landing) };
        Console.WriteLine($"| **The middle home** | {string.Join(" | ", of.Select(o => $"**{Middle(rows.Select(o.Item2)):0}**"))} |\n| **The farthest** | {string.Join(" | ", of.Select(o => $"**{rows.Max(o.Item2):0}**"))} |");
        var settlement = TestGroundVillages.Plan(RookeryLanding.Key);
        var lamps = settlement.pieces.SelectMany(o => o.recipe.glows.Where(g => g.look == CityLooks.LampFlame).Select(g => o.corner + Quaternion.Euler(0f, o.turn, 0f) * g.at)).ToList();
        foreach (var b in p.buildings) foreach (var g in RookeryLandingKit.Make(b).glows.Where(g => g.at.z < RookeryParts.Rock)) lamps.Add(CottageDress.World(b, g.at));
        Vector3 hall = RookeryCliff.On(CliffLedge.HallLedge, RookeryCliff.AlongAt(394f), 3f) + Vector3.up * 9f, stair = RookeryCliff.On(CliffLedge.FourthFlight, RookeryCliff.FlightFrom + 8f, 3f) + Vector3.up * 2f, stack = new(RookeryShelf.Stacks[0].at.x, 60f, RookeryShelf.Stacks[0].at.y);
        foreach (var kind in new[] { RookWay.Street, RookWay.Deck, RookWay.Stair, RookWay.Gallery, RookWay.Lane, RookWay.Path })
        {
            var at = p.ways.Where(w => w.kind == kind).SelectMany(w => w.line).ToList();
            float lit = at.Count(q => lamps.Any(l => Vector3.Distance(l, q) < 9f)) / (float)at.Count, seen = at.Count(q => Sees(q + Vector3.up * 1.7f, hall) || Sees(q + Vector3.up * 1.7f, stair) || Sees(q + Vector3.up * 1.7f, stack)) / (float)at.Count;
            Console.WriteLine($"{kind}: {100f * lit:0}% within 9 m of a lamp; from {100f * seen:0}% the hall, the stair or the great stack is seen");
        }
        Console.WriteLine($"{lamps.Count} lamps out of doors");
        int Birds(string type, int each) => settlement.pieces.Where(o => o.recipe.type == type).Sum(o => o.recipe.grown.Where(g => g.shown == GrownShown.Plain && g.look == "rookery.feather").Sum(g => g.triangles.Count / 3)) / each;
        Console.WriteLine($"{Birds("the cliff", 8) + Birds("a stack", 8)} birds on the cliff and the stacks, {Birds("birds on the air", 16)} on the air");
        Key(p, System.IO.Path.Combine(folder, "key-map.png"), null);
        for (int hour = 0; hour < 3; hour++) Key(p, System.IO.Path.Combine(folder, $"flow-{new[] { "dawn", "noon", "dusk" }[hour]}.png"), (walks, walks.Flow(hour)));
        return 0;
    }

    static void Key(RookPlan p, string file, (RookeryWalks walks, Dictionary<int, float> used)? flow)
    {
        const float step = 0.2f, spread = 2.4f;
        int w = (int)(Wide / step), h = (int)(190f / step);
        var pic = new Picture(w, h);
        var c = new Color[w * h];
        static Vector2 Spread(Vector3 q)
        {
            float up = Mathf.Max(0f, q.y - 4.5f);
            return new Vector2(q.x, q.z + spread * Mathf.Min(up, 20f) + 1.1f * Mathf.Max(0f, up - 20f));
        }
        for (int j = 0; j < h; j++)
            for (int i = 0; i < w; i++)
            {
                float x = FromX + i * step, z = FromZ + j * step, y = RookeryShelf.HeightAt(x, z), s = RookeryCliff.AlongAt(x);
                bool shelf = y > 0f && y < 5.5f && z < RookeryCliff.Foot(s).y + 3f;
                c[j * w + i] = y <= 0f && z < 345f ? new Color(0.55f, 0.7f, 0.78f) : shelf ? x < 252f ? new Color(0.93f, 0.87f, 0.7f) : new Color(0.8f, 0.8f, 0.8f) : new Color(0.97f, 0.96f, 0.93f);
            }
        void Dot(Vector2 at, float round, Color to, float a = 1f)
        {
            for (int j = Mathf.Max(0, (int)((at.y - round - FromZ) / step)); j <= Mathf.Min(h - 1, (int)((at.y + round - FromZ) / step)); j++)
                for (int i = Mathf.Max(0, (int)((at.x - round - FromX) / step)); i <= Mathf.Min(w - 1, (int)((at.x + round - FromX) / step)); i++)
                    if (Vector2.Distance(new Vector2(FromX + i * step, FromZ + j * step), at) < round) c[j * w + i] = Color.Lerp(c[j * w + i], to, a);
        }
        void Line(Vector3 a, Vector3 b, float half, Color to)
        {
            Vector2 q0 = Spread(a), q1 = Spread(b);
            int n = Mathf.Max(1, Mathf.CeilToInt(Vector2.Distance(q0, q1) / 0.3f));
            for (int k = 0; k <= n; k++) Dot(Vector2.Lerp(q0, q1, k / (float)n), half, to);
        }
        foreach (var o in p.ways)
        {
            var to = flow != null ? new Color(0.83f, 0.83f, 0.83f) : WayOnKey(o);
            for (int k = 1; k < o.line.Length; k++) Line(o.line[k - 1], o.line[k], Mathf.Max(0.5f, (o.halves[k] + o.halves[k - 1]) * 0.5f), to);
        }
        if (flow is { } f)
        {
            float most = f.used.Values.Max();
            foreach (var (l, people) in f.used.OrderBy(u => u.Value))
            {
                float share = people / most;
                Line(f.walks.points[f.walks.links[l].a], f.walks.points[f.walks.links[l].b], 0.35f + 3.2f * share, Color.Lerp(new Color(0.95f, 0.75f, 0.35f), new Color(0.75f, 0.12f, 0.1f), Mathf.Sqrt(share)));
            }
        }
        foreach (var b in p.buildings)
        {
            var mid = new Vector3(b.at.x, b.floor, b.at.y);
            var at = Spread(mid);
            float half = flow != null ? 1.6f : 2.2f;
            var to = flow != null ? new Color(0.45f, 0.42f, 0.4f) : QuarterColour(b);
            for (int j = (int)((at.y - half - FromZ) / step); j <= (int)((at.y + half - FromZ) / step); j++)
                for (int i = (int)((at.x - b.wide * 0.42f - FromX) / step); i <= (int)((at.x + b.wide * 0.42f - FromX) / step); i++)
                    if (i >= 0 && j >= 0 && i < w && j < h) c[j * w + i] = to;
        }
        if (flow == null)
        {
            foreach (var q in RookeryWalks.Waters) { Dot(Spread(q), 1.7f, Color.white); Dot(Spread(q), 1.3f, new Color(0.1f, 0.35f, 0.85f)); }
            foreach (var q in RookeryWalks.Greens) Dot(Spread(q), 4f, new Color(0.35f, 0.7f, 0.25f), 0.85f);
            foreach (var (q, _) in p.stalls) Dot(Spread(q), 0.9f, new Color(0.95f, 0.65f, 0.1f));
            foreach (var o in TestGroundVillages.Plan(RookeryLanding.Key).pieces) foreach (var g in o.recipe.glows.Where(g => g.look == CityLooks.LampFlame)) Dot(Spread(o.corner + Quaternion.Euler(0f, o.turn, 0f) * g.at), 0.55f, new Color(1f, 0.85f, 0.1f));
            Dot(RookeryLanding.Weigh, 2.6f, new Color(0.85f, 0.35f, 0.1f));
            Dot(RookeryLanding.Slip, 2.6f, new Color(0.35f, 0.3f, 0.55f));
            Dot(Spread(p.Way(RookeryLanding.CountName).line[0]), 2.4f, new Color(0.8f, 0.1f, 0.5f));
        }
        for (int j = 0; j < h; j++)
            for (int i = 0; i < w; i++) pic.Set(i, h - 1 - j, c[j * w + i].r, c[j * w + i].g, c[j * w + i].b);
        pic.Save(file);
        Console.WriteLine(file);
    }

    static Color WayOnKey(RookStreet o) => o.kind switch
    {
        RookWay.Quay or RookWay.Street => new Color(0.75f, 0.15f, 0.12f),
        RookWay.Deck => new Color(0.95f, 0.5f, 0.15f),
        RookWay.Stair => new Color(0.55f, 0.1f, 0.35f),
        RookWay.Gallery => new Color(0.95f, 0.75f, 0.3f),
        RookWay.Lane => new Color(0.35f, 0.35f, 0.35f),
        _ => new Color(0.62f, 0.56f, 0.48f),
    };

    static Color QuarterColour(SettlementBuilding b) => b.kit == RookeryLandingKit.GannetHall ? new Color(0.55f, 0.05f, 0.1f) : b.kit == RookeryLandingKit.LiftHouse ? new Color(0.5f, 0.3f, 0.6f) : b.kit is RookeryLandingKit.LedgeShop or RookeryLandingKit.Inn ? new Color(0.2f, 0.45f, 0.65f)
        : b.floor < 5f ? new Color(0.45f, 0.42f, 0.3f) : b.floor < 15f ? new Color(0.65f, 0.6f, 0.5f) : new Color(0.35f, 0.55f, 0.55f);

    static void Draw(RookPlan p, string file)
    {
        int w = (int)(Wide / Step), h = (int)(Deep / Step);
        var pic = new Picture(w, h);
        var bare = new RookeryLandingGround();
        for (int j = 0; j < h; j++)
            for (int i = 0; i < w; i++)
            {
                float x = FromX + i * Step, z = FromZ + j * Step, y = RookeryShelf.HeightAt(x, z);
                float dx = RookeryShelf.HeightAt(x + 0.5f, z) - RookeryShelf.HeightAt(x - 0.5f, z), dz = RookeryShelf.HeightAt(x, z + 0.5f) - RookeryShelf.HeightAt(x, z - 0.5f);
                float light = Mathf.Clamp(1f - 0.1f * dz - 0.12f * dx, 0.35f, 1.25f);
                var col = y < 0f ? new Color(0.25f, 0.42f, 0.5f) : y < 5f ? bare.Palette.Of(TestGrounds.LookAt(bare, x, z)) : Color.Lerp(new Color(0.55f, 0.53f, 0.48f), new Color(0.95f, 0.93f, 0.86f), y / 70f);
                col = new Color(col.r * light, col.g * light, col.b * light);
                var at = new Vector2(x, z);
                foreach (var o in p.ways)
                    if (o.Off(new Vector3(x, 0f, z), 999f) < 0f) col = WayColour(o.kind);
                foreach (var b in p.buildings)
                {
                    if (RookeryLanding.OffPlot(b, at) < 0f) col = Color.Lerp(col, KindColour(b.kit), 0.85f);
                    var d = RookeryLanding.DoorOf(b);
                    if (Vector2.Distance(at, new Vector2(d.x, d.z)) < 0.5f) col = Color.white;
                }
                foreach (var (s, _) in p.stalls) if (Vector2.Distance(at, new Vector2(s.x, s.z)) < 0.9f) col = new Color(0.9f, 0.8f, 0.3f);
                foreach (var (b, _, _) in p.boats) if (Vector2.Distance(at, b) < 1f) col = new Color(0.15f, 0.12f, 0.1f);
                pic.Set(i, h - 1 - j, col.r, col.g, col.b);
            }
        pic.Save(file);
        Console.WriteLine(file);
    }
}
