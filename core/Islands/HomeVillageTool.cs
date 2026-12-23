// The starting village's new plan (C149) seen from above without the Editor: the island's ground hillshaded in the village's own frame (the sea up), the bare trodden ground, the worn ways, the pads with their cut and fill, each hut by its trade with its stilts, steps and door, the shore's canoes and racks, the game's pieces ringed in magenta, the hill path dashed, every household's things; then each household close up, inside and out; prints the huts, pads, ways, shore, households, things by kind and anything not laid; home-village [folder] [seed].
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using UnityEngine;

[PlaceTool("home-village")]
public static class HomeVillageTool
{
    public const float FromU = -46f, ToU = 40f, FromV = -36f, ToV = 60f;

    public static HomeVillageSite Site(int seed)
    {
        var p = IslandPlan.Home(seed);
        var site = HomeVillageSite.Of(seed, p.village, p.villageWay, p.villageLevel, p.villageRound, p.dockFrom, p.dockLength, (x, z) => p.Height(new Vector2(x, z)));
        site.windBlows = new WindBelts(seed).Wind(p.village);
        if (p.path != null) site.keptWays.Add(p.path.points.Select(q => new Vector2(q.x, q.z)).ToArray());
        for (int k = 0; k < 360; k++)
        {
            float a = k * 2f * Mathf.PI / 360f;
            if (Strewn.Edge(p, new Vector2(Mathf.Sin(a), Mathf.Cos(a)), IslandPlan.WashedUpAbove, out var at) && (at - p.village).magnitude < 150f) site.washUp.Add(at);
        }
        return site;
    }

    public static int Run(string[] args)
    {
        string folder = args.Length > 1 ? args[1] : "home-village";
        int seed = args.Length > 2 ? int.Parse(args[2], CultureInfo.InvariantCulture) : 1;
        Directory.CreateDirectory(folder);
        var plan = HomeVillage.Lay(Site(seed));
        Pictures(plan, folder, "THE STARTING VILLAGE", FromU, FromV, ToU, ToV);
        return 0;
    }

    public static List<Picture> Pictures(HomeVillagePlan plan, string folder, string name, float fromU, float fromV, float toU, float toV)
    {
        Directory.CreateDirectory(folder);
        Say(plan, name.ToLowerInvariant());
        var whole = Whole(plan, name, Path.Combine(folder, "plan.png"), 8f, fromU, fromV, toU, toV);
        var households = Households(plan, Path.Combine(folder, "households.png"));
        Trodden(plan, name, Path.Combine(folder, "ground.png"), 8f, fromU, fromV, toU, toV);
        return new List<Picture> { whole, households };
    }

    static void Say(HomeVillagePlan plan, string name)
    {
        var c = CultureInfo.InvariantCulture;
        var site = plan.site;
        Console.WriteLine(string.Format(c, name + ", seed {0}: {1} huts, {2} people, {3} pads, {4} ways ({5:0} m), {6} on the shore, {7} things ({8} inside), {9} not laid", site.seed, plan.huts.Count, plan.huts.Sum(h => h.household.People), plan.pads.Count, plan.ways.Count, plan.ways.Sum(w => w.Length), plan.shore.Count, plan.things.Count, plan.things.Count(t => t.inside), plan.missed.Count));
        foreach (var p in plan.pieces)
        {
            var l = site.Local(p.at);
            Console.WriteLine(string.Format(c, "  kept  {0,-38} u {1,6:0.0} v {2,6:0.0}  world {3:0.00},{4:0.00}", p.name, l.x, l.y, p.at.x, p.at.y));
        }
        foreach (var h in plan.huts)
        {
            var l = site.Local(h.at);
            string raise = h.raise switch
            {
                HomeRaise.Stilts => string.Format(c, "on {0} stilts {1:0.00} to {2:0.00} m, steps {3:0.0} m out", h.posts.Count, h.postsHigh.Min(), h.postsHigh.Max(), (h.stepFoot - h.Door).magnitude),
                HomeRaise.Platform => string.Format(c, "on a stone platform, {0}", plan.pads[h.pad]),
                _ when h.form == HomeForm.Shed => string.Format(c, "open, on {0} posts", h.posts.Count),
                _ => h.kept ? "on the village's level round, as play has it" : "on stone footings on the level round",
            };
            Console.WriteLine(string.Format(c, "  hut   {0,-26} u {1,6:0.0} v {2,6:0.0} (x {15:0.0} z {16:0.0}, door to {17:0}) {3} {4} {5:0.0}x{6:0.0}, floor {7:0.00} (ground {8:0.00}-{9:0.00}), eaves {10:0.00} peak {11:0.00}, {12}{13}; {14}", h.name, l.x, l.y, h.form, h.walls, h.wide, h.deep, h.floor, h.groundLow, h.groundHigh, h.eaves, h.peak, raise, h.mended ? ", thatch mended" : "", h.form == HomeForm.Shed ? "the boatwright's" : h.household.ToString(), h.at.x, h.at.y, h.doorTo));
        }
        foreach (var w in plan.ways) Console.WriteLine(string.Format(c, "  way   {0,-60} {1,5:0.0} m, {2:0.0} wide, worn {3:0.00}", w.name, w.Length, w.wide, w.worn));
        foreach (var s in plan.shore)
        {
            var l = site.Local(s.at);
            Console.WriteLine(string.Format(c, "  shore {0,-50} u {1,6:0.0} v {2,6:0.0} ground {3:0.00}", s.name, l.x, l.y, s.ground));
        }
        foreach (var h in plan.huts)
        {
            var mine = plan.things.Where(t => t.hut == h.index).ToList();
            if (mine.Count == 0) continue;
            Console.WriteLine($"  {h.name}: inside " + string.Join(", ", mine.Where(t => t.inside).Select(t => ThingKinds.Words(t.kind))) + "; outside " + string.Join(", ", mine.Where(t => !t.inside).Select(t => ThingKinds.Words(t.kind) + (t.under ? " (under)" : ""))));
        }
        Console.WriteLine("  kinds: " + string.Join(", ", plan.things.GroupBy(t => t.kind).OrderByDescending(g => g.Count()).Select(g => $"{ThingKinds.Words(g.Key)} {g.Count()}")));
        foreach (var m in plan.missed) Console.WriteLine($"  not laid: {ThingKinds.Words(m.kind)} at {plan.huts[m.hut].name} ({m.why})");
    }

    static readonly Color Earth = new(0.55f, 0.43f, 0.3f), Way = new(0.47f, 0.35f, 0.24f), Piece = new(0.9f, 0.2f, 0.8f), Post = new(0.12f, 0.08f, 0.05f), Canoe = new(0.35f, 0.22f, 0.12f);

    public static Color TradeColour(HomeHut h) => h.form == HomeForm.Shed ? new Color(0.75f, 0.7f, 0.6f) : h.household.trade switch
    {
        HomeTrade.Grower => new Color(0.95f, 0.85f, 0.45f),
        HomeTrade.Fisher => new Color(0.45f, 0.7f, 0.95f),
        HomeTrade.NetMender => new Color(0.6f, 0.85f, 0.95f),
        HomeTrade.Weaver => new Color(0.95f, 0.6f, 0.75f),
        HomeTrade.Boatwright => new Color(0.95f, 0.6f, 0.3f),
        HomeTrade.Salter => new Color(0.95f, 0.95f, 0.98f),
        HomeTrade.FlaxGrower => new Color(0.6f, 0.65f, 0.95f),
        HomeTrade.RopeMaker => new Color(0.85f, 0.7f, 0.45f),
        HomeTrade.Gleaner => new Color(0.95f, 0.55f, 0.5f),
        HomeTrade.StallKeeper => new Color(0.6f, 0.9f, 0.6f),
        _ => new Color(0.8f, 0.75f, 0.95f),
    };

    public static Color ThingColour(HomeThing t) => t.kind switch
    {
        ThingKind.SleepingMat => new Color(0.85f, 0.75f, 0.45f),
        ThingKind.NetHeap or ThingKind.NetFloat or ThingKind.FishTrap or ThingKind.FishBasket or ThingKind.FishRack or ThingKind.NetFrame or ThingKind.Paddle => new Color(0.1f, 0.85f, 0.9f),
        ThingKind.Ball or ThingKind.SpinningTop or ThingKind.Doll or ThingKind.ToyBoat or ThingKind.Kite => new Color(1f, 0.2f, 0.75f),
        ThingKind.Woodpile or ThingKind.ChoppingBlock => new Color(0.5f, 0.3f, 0.12f),
        ThingKind.Stool => new Color(1f, 0.55f, 0.1f),
        _ => new Color(0.95f, 0.95f, 0.95f),
    };

    public sealed class Sheet
    {
        public readonly Picture pic;
        public readonly HomeVillageSite site;
        public readonly float fromU, fromV, scale;
        public readonly int ox, oy, w, h;

        public Sheet(Picture pic, HomeVillageSite site, float fromU, float fromV, float toU, float toV, float scale, int ox = 0, int oy = 0)
        {
            this.pic = pic;
            this.site = site;
            this.fromU = fromU;
            this.fromV = fromV;
            this.scale = scale;
            this.ox = ox;
            this.oy = oy;
            w = (int)((toU - fromU) * scale);
            h = (int)((toV - fromV) * scale);
        }

        public Vector2 World(int x, int y) => site.At(fromU + (x + 0.5f) / scale, fromV + (h - y - 0.5f) / scale);

        public (int x, int y) Px(Vector2 world)
        {
            var l = site.Local(world);
            return (ox + (int)((l.x - fromU) * scale), oy + h - 1 - (int)((l.y - fromV) * scale));
        }

        public void Set(int x, int y, Color c, float a = 1f)
        {
            if (x < ox || y < oy || x >= ox + w || y >= oy + h) return;
            int k = (y * pic.width + x) * 3;
            float r = pic.rgb[k] / 255f, g = pic.rgb[k + 1] / 255f, b = pic.rgb[k + 2] / 255f;
            pic.Set(x, y, r + (c.r - r) * a, g + (c.g - g) * a, b + (c.b - b) * a);
        }

        public void Dot(Vector2 p, float radius, Color c, float a = 1f)
        {
            var (x, y) = Px(p);
            int r = Mathf.Max(1, Mathf.RoundToInt(radius * scale));
            for (int dy = -r; dy <= r; dy++)
                for (int dx = -r; dx <= r; dx++)
                    if (dx * dx + dy * dy <= r * r) Set(x + dx, y + dy, c, a);
        }

        public void Line(Vector2 a, Vector2 b, float wide, Color c, float alpha = 1f, float dash = 0f)
        {
            float len = (b - a).magnitude;
            int n = Mathf.Max(1, Mathf.CeilToInt(len * scale));
            for (int k = 0; k <= n; k++)
            {
                if (dash > 0f && (int)(k / (dash * scale)) % 2 == 1) continue;
                Dot(Vector2.Lerp(a, b, k / (float)n), wide * 0.5f, c, alpha);
            }
        }

        public void Fill(Func<Vector2, bool> inside, Vector2 centre, float reach, Color c, float a = 1f)
        {
            var (cx, cy) = Px(centre);
            int r = Mathf.CeilToInt(reach * scale) + 1;
            for (int y = cy - r; y <= cy + r; y++)
                for (int x = cx - r; x <= cx + r; x++)
                    if (inside(World(x - ox, y - oy))) Set(x, y, c, a);
        }

        public void Outline(Func<Vector2, float> outside, Vector2 centre, float reach, Color c, float wide)
        {
            var (cx, cy) = Px(centre);
            int r = Mathf.CeilToInt(reach * scale) + 2;
            float band = wide / scale;
            for (int y = cy - r; y <= cy + r; y++)
                for (int x = cx - r; x <= cx + r; x++)
                {
                    float d = outside(World(x - ox, y - oy));
                    if (d <= 0f && d > -band) Set(x, y, c);
                }
        }

        public void Box(Vector2 at, Vector2 along, Vector2 half, Color c, float a = 1f)
        {
            var front = new Vector2(-along.y, along.x);
            Fill(p => Mathf.Abs(Vector2.Dot(p - at, along)) <= half.x && Mathf.Abs(Vector2.Dot(p - at, front)) <= half.y, at, half.magnitude, c, a);
        }

        public void Text(Vector2 at, string s, Color c, int size = 2)
        {
            var (x, y) = Px(at);
            ThingsInteriorTool.Text(pic, x, y, s, size, c);
        }
    }

    public static void Ground(Sheet s, HomeVillagePlan plan, bool bare)
    {
        for (int y = 0; y < s.h; y++)
            for (int x = 0; x < s.w; x++)
            {
                var p = s.World(x, y);
                float g = plan.Ground(p), d = 0.5f / s.scale + 0.25f;
                float gx = plan.Ground(p + s.site.Side * d) - plan.Ground(p - s.site.Side * d), gy = plan.Ground(p + s.site.toSea * d) - plan.Ground(p - s.site.toSea * d);
                var n = new Vector3(-gx / (2f * d), 1f, -gy / (2f * d)).normalized;
                float light = Mathf.Clamp01(Vector3.Dot(n, new Vector3(-0.5f, 0.75f, 0.45f).normalized)) * 0.7f + 0.3f;
                Color c;
                if (g < 0f) c = Color.Lerp(new Color(0.35f, 0.65f, 0.75f), new Color(0.08f, 0.25f, 0.45f), Mathf.Clamp01(-g / 4f));
                else if (g < 1.9f) c = Color.Lerp(new Color(0.88f, 0.82f, 0.62f), new Color(0.75f, 0.72f, 0.5f), Mathf.Clamp01(g - 1f));
                else c = Color.Lerp(new Color(0.4f, 0.55f, 0.28f), new Color(0.3f, 0.45f, 0.2f), Mathf.Clamp01((g - 3f) / 4f));
                if (g >= 0f) c = c * light;
                if (g > 0f && Mathf.Repeat(g, 1f) < 0.035f / Mathf.Max(0.2f, new Vector2(gx, gy).magnitude / (2f * d))) c *= 0.85f;
                if (bare && g > 0f) c = Color.Lerp(c, Earth * (0.6f + 0.4f * light), plan.Bare(p) * 0.85f);
                s.Set(s.ox + x, s.oy + y, c);
            }
    }

    public static void Draw(Sheet s, HomeVillagePlan plan, bool labels, int only = -1)
    {
        foreach (var path in plan.site.keptWays)
            for (int i = 1; i < path.Length; i++) s.Line(path[i - 1], path[i], 1.2f, new Color(0.85f, 0.8f, 0.6f), 0.7f, 0.8f);
        foreach (var w in plan.ways)
            for (int i = 1; i < w.line.Length; i++) s.Line(w.line[i - 1], w.line[i], w.wide, Way * (1.1f - 0.3f * w.worn), 0.9f);
        foreach (var p in plan.pads)
        {
            var pad = p.pad;
            s.Fill(q => pad.Holds(q), pad.centre, pad.wide, new Color(0.62f, 0.55f, 0.45f), 0.5f);
            s.Outline(q => pad.Outside(q), pad.centre, pad.wide, new Color(0.35f, 0.33f, 0.3f), 2f);
            s.Fill(q => !pad.Holds(q) && pad.Outside(q) < 3f && plan.works.At(q.x, q.y).Cut > 0.05f, pad.centre, pad.wide, new Color(0.7f, 0.25f, 0.2f), 0.45f);
            s.Fill(q => !pad.Holds(q) && pad.Outside(q) < 3f && plan.works.At(q.x, q.y).Fill > 0.05f, pad.centre, pad.wide, new Color(0.25f, 0.4f, 0.8f), 0.4f);
        }
        foreach (var wall in plan.works.walls) s.Line(wall.from, wall.to, 0.5f, new Color(0.6f, 0.6f, 0.58f));
        foreach (var sh in plan.shore)
        {
            if (sh.kind == HomeShoreKind.Canoe)
            {
                var a = sh.Along;
                s.Fill(q => { var d = q - sh.at; float x = Vector2.Dot(d, a) / (sh.lng * 0.5f), y = Vector2.Dot(d, sh.Across) / 0.33f; return x * x + y * y <= 1f; }, sh.at, sh.lng, sh.upturned ? Canoe * 0.6f : Canoe);
                if (!sh.upturned)
                {
                    var float_ = sh.at + sh.Across * 1.7f;
                    s.Line(float_ - a * 1.2f, float_ + a * 1.2f, 0.25f, Canoe);
                    s.Line(sh.at - a * 0.8f, float_ - a * 0.8f, 0.08f, Canoe);
                    s.Line(sh.at + a * 0.8f, float_ + a * 0.8f, 0.08f, Canoe);
                }
            }
            else if (sh.kind == HomeShoreKind.NetRack) s.Line(sh.at - sh.Along * (sh.lng * 0.5f), sh.at + sh.Along * (sh.lng * 0.5f), 0.35f, new Color(0.1f, 0.8f, 0.85f));
            else s.Dot(sh.at, 0.6f, new Color(0.1f, 0.8f, 0.85f));
        }
        foreach (var h in plan.huts)
        {
            var hut = h;
            if (only >= 0 && h.index != only)
            {
                s.Fill(q => hut.Outside(q) <= 0f, h.at, Mathf.Max(h.wide, h.deep), TradeColour(h) * 0.7f, 0.6f);
                continue;
            }
            float roof = h.form == HomeForm.Shed ? 0.35f : 0.45f;
            if (only < 0) s.Fill(q => hut.Outside(q) <= 0f, h.at, Mathf.Max(h.wide, h.deep), TradeColour(h), h.form == HomeForm.Shed ? roof : 0.85f);
            else s.Fill(q => hut.Outside(q) <= 0f, h.at, Mathf.Max(h.wide, h.deep), Color.Lerp(TradeColour(h), new Color(0.85f, 0.8f, 0.7f), 0.6f), 0.9f);
            s.Outline(q => hut.Outside(q), h.at, Mathf.Max(h.wide, h.deep), new Color(0.2f, 0.15f, 0.1f), only >= 0 ? 4f : 2f);
            foreach (var p in h.posts) s.Dot(p, 0.13f, Post);
            if (h.raise == HomeRaise.Stilts) s.Line(h.Door, h.stepFoot, 0.25f, Post);
            s.Line(h.Door - h.Across * 0.5f, h.Door + h.Across * 0.5f, 0.3f, new Color(0.15f, 0.1f, 0.05f));
            if (h.HasHearth) s.Dot(h.at, only >= 0 ? 0.45f : 0.35f, new Color(0.45f, 0.42f, 0.4f));
        }
        foreach (var p in plan.pieces)
        {
            if (p.kind is HomePieceKind.Landing or HomePieceKind.CanoeLaunch or HomePieceKind.WalkInHut) { s.Dot(p.at, 0.4f, Piece); continue; }
            var piece = p;
            s.Outline(q => piece.Outside(q), p.at, p.half.magnitude + 1f, Piece, 2f);
        }
        foreach (var t in plan.things)
        {
            if (only >= 0 && t.hut != only) continue;
            var thing = t;
            var c = ThingColour(t);
            s.Box(t.at, t.Along, t.half, c, t.under ? 0.55f : 1f);
            s.Outline(q => Mathf.Max(Mathf.Abs(Vector2.Dot(q - thing.at, thing.Along)) - thing.half.x, Mathf.Abs(Vector2.Dot(q - thing.at, thing.Front)) - thing.half.y), t.at, t.half.magnitude, c * 0.4f, 1f);
        }
        if (!labels) return;
        foreach (var h in plan.huts) s.Text(h.at + plan.site.toSea * (Mathf.Max(h.wide, h.deep) * 0.5f + 1.5f) - plan.site.Side * 3f, h.name.Replace("the ", ""), Color.white);
        var lab = new (HomePieceKind kind, float u, float v)[] { (HomePieceKind.Fire, 1f, 1f), (HomePieceKind.Shelter, -6f, -1.5f), (HomePieceKind.Dock, 1.5f, 0f), (HomePieceKind.FlaxRack, -9f, 1f), (HomePieceKind.CanoeYard, -4f, 0f), (HomePieceKind.Landing, 1.5f, -1.5f), (HomePieceKind.Bell, 1f, 1f), (HomePieceKind.Gong, -5f, 1.2f), (HomePieceKind.AskBoard, -7f, 1.5f), (HomePieceKind.Stall, 2f, 1.5f), (HomePieceKind.SaltPans, -4f, -5.5f), (HomePieceKind.FlaxPlot, -4f, 6.5f) };
        foreach (var (kind, u, v) in lab)
        {
            if (!plan.Has(kind)) continue;
            var p = plan.Piece(kind);
            s.Text(p.at + plan.site.Side * u + plan.site.toSea * v, p.name.Replace("the ", "").Replace(" at the dock's foot", ""), new Color(1f, 0.85f, 1f));
        }
    }

    static Picture Whole(HomeVillagePlan plan, string name, string path, float scale, float fromU, float fromV, float toU, float toV)
    {
        int w = (int)((toU - fromU) * scale), h = (int)((toV - fromV) * scale);
        var pic = new Picture(w, h + 40);
        var s = new Sheet(pic, plan.site, fromU, fromV, toU, toV, scale, 0, 40);
        Ground(s, plan, true);
        Draw(s, plan, true);
        ThingsInteriorTool.Text(pic, 10, 10, $"{name}, SEED {plan.site.seed}: SEA UP. MAGENTA: KEPT PIECES", 3, Color.white);
        pic.Save(path);
        Console.WriteLine("wrote " + path);
        return pic;
    }

    static void Trodden(HomeVillagePlan plan, string name, string path, float scale, float fromU, float fromV, float toU, float toV)
    {
        int w = (int)((toU - fromU) * scale), h = (int)((toV - fromV) * scale);
        var pic = new Picture(w, h + 40);
        var s = new Sheet(pic, plan.site, fromU, fromV, toU, toV, scale, 0, 40);
        var clock = System.Diagnostics.Stopwatch.StartNew();
        var map = HomeVillageGround.Of(plan);
        Console.WriteLine($"ground map {map.width} x {map.height} at {map.texel} m in {clock.ElapsedMilliseconds} ms");
        var grass = new Color(0.3f, 0.45f, 0.2f);
        for (int y = 0; y < s.h; y++)
            for (int x = 0; x < s.w; x++)
            {
                var p = s.World(x, y);
                float g = plan.Ground(p);
                var m = map.At(p);
                Color c = g < 0f ? new Color(0.2f, 0.45f, 0.6f) : g < 1.9f ? new Color(0.82f, 0.76f, 0.58f) : grass;
                c = Color.Lerp(c, new Color(0.15f, 0.32f, 0.1f), m.b * (1f - m.r) * 0.6f);
                c = Color.Lerp(c, Earth, Mathf.SmoothStep(0.3f, 0.7f, m.r));
                c *= 1f - 0.22f * m.g;
                c *= 1f - 0.3f * m.b * m.r;
                c *= 1f - 0.25f * m.a;
                s.Set(s.ox + x, s.oy + y, c);
            }
        foreach (var hut in plan.huts)
        {
            var hh = hut;
            s.Outline(q => hh.Outside(q), hut.at, Mathf.Max(hut.wide, hut.deep), new Color(0.15f, 0.1f, 0.05f), 2f);
        }
        foreach (var t in HomeVillageGround.Tucked(plan)) s.Dot(t.at, t.size * 0.4f, t.kind == HomeVillageGround.TuckKind.Fern ? new Color(0.1f, 0.6f, 0.2f) : t.kind == HomeVillageGround.TuckKind.Flowering ? new Color(0.8f, 0.4f, 0.6f) : new Color(0.35f, 0.7f, 0.1f));
        ThingsInteriorTool.Text(pic, 10, 10, $"{name}'S GROUND: TRODDEN, WORN, DAMP, DRIP; TUCKED PLANTS GREEN DOTS", 3, Color.white);
        pic.Save(path);
        Console.WriteLine("wrote " + path);
    }

    static Picture Households(HomeVillagePlan plan, string path)
    {
        const float scale = 26f, span = 15f;
        int cell = (int)(span * scale), cols = 4;
        var huts = plan.huts.ToList();
        int rows = (huts.Count + cols - 1) / cols;
        var pic = new Picture(cols * cell, rows * (cell + 60) + 40);
        ThingsInteriorTool.Text(pic, 10, 10, "THE HOUSEHOLDS, INSIDE AND OUT: MATS SAND, FISHING GEAR CYAN, TOYS PINK, STOOLS ORANGE, WOOD BROWN, THE REST WHITE; PALE UNDER A FLOOR", 2, Color.white);
        for (int i = 0; i < huts.Count; i++)
        {
            var hut = huts[i];
            var l = plan.site.Local(hut.at);
            int ox = (i % cols) * cell, oy = 40 + (i / cols) * (cell + 60);
            var s = new Sheet(pic, plan.site, l.x - span * 0.5f, l.y - span * 0.5f, l.x + span * 0.5f, l.y + span * 0.5f, scale, ox, oy + 60);
            Ground(s, plan, true);
            Draw(s, plan, false, hut.index);
            ThingsInteriorTool.Text(pic, ox + 6, oy + 6, hut.name.Replace("the ", ""), 3, Color.white);
            string who = hut.form == HomeForm.Shed ? "the boatwright's canoe shed" : hut.household.ToString();
            ThingsInteriorTool.Text(pic, ox + 6, oy + 26, who.Length > 46 ? who.Substring(0, 46) : who, 2, new Color(0.85f, 0.85f, 0.85f));
            ThingsInteriorTool.Text(pic, ox + 6, oy + 42, $"{hut.raise} {hut.walls}, {plan.things.Count(t => t.hut == hut.index && t.inside)} INSIDE, {plan.things.Count(t => t.hut == hut.index && !t.inside)} OUTSIDE", 2, new Color(0.85f, 0.85f, 0.85f));
        }
        pic.Save(path);
        Console.WriteLine("wrote " + path);
        return pic;
    }
}
