// The island tool's `legend <shadow|dinosaurs|unicorn> <folder> [seed]` (K43 to K45): the three creatures of legend drawn without Unity. shadow.png: the nearest bird mountain from above with the giant bird's shadow at five moments, and the shadow close. dinosaurs.png: both bodies from the side beside a figure of 1.8 m, each walk in eight steps with a foot's place marked under it, and the island from above with a day's ways. unicorn.png: the nearest island with tracks from above by night at three moments, and ten prints close. `legend table <from> <to>` prints what each seed holds, `legend isles <from> <to>` each seed's island of dinosaurs.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

public static class LegendTool
{
    public static int Run(string[] args)
    {
        string what = args.Length > 1 ? args[1] : "";
        if (what == "table") return Table(args.Length > 2 ? int.Parse(args[2]) : 1, args.Length > 3 ? int.Parse(args[3]) : 20);
        if (what == "isles") return Isles(args.Length > 2 ? int.Parse(args[2]) : 1, args.Length > 3 ? int.Parse(args[3]) : 60);
        if (args.Length < 3)
        {
            Console.WriteLine("islands legend <shadow|dinosaurs|unicorn> <folder> [seed], legend table|isles [from] [to]");
            return 1;
        }
        Directory.CreateDirectory(args[2]);
        int seed = args.Length > 3 ? int.Parse(args[3]) : 1;
        string path = Path.Combine(args[2], what + ".png");
        var pic = what == "shadow" ? Shadow(seed) : what == "dinosaurs" ? Dinosaurs(seed) : Unicorn(seed);
        pic.Save(path);
        Console.WriteLine("wrote " + path);
        return 0;
    }

    static int Table(int from, int to)
    {
        var rows = Enumerable.Range(from, to - from + 1).AsParallel().AsOrdered().WithDegreeOfParallelism(4).Select(Row).ToList();
        Console.WriteLine("| seed | islands with the shadow | nearest, km | passes there in 60 h | islands of tracks | nearest, km | of its 30 nights | dinosaurs, km | land, ha | made | the ship's row, m |");
        Console.WriteLine("|---|---|---|---|---|---|---|---|---|---|---|");
        foreach (var r in rows) Console.WriteLine(r);
        return 0;
    }

    static int Isles(int from, int to)
    {
        var rows = Enumerable.Range(from, to - from + 1).AsParallel().AsOrdered().WithDegreeOfParallelism(4).Select(seed =>
        {
            var (placed, w) = LegendGrounds.WorldOf(seed);
            var p = placed.First(x => x.key == w.dinosaurKey);
            var (shape, sites) = IslandsKeptInTheCore.Settled(seed, p, w);
            var herds = new LongNecks(LegendGrounds.Range(seed, p, shape, sites));
            var best = ShipAccess.Best(shape);
            return $"| {seed} | {LegendGrounds.FromHome(p):0} | {p.recipe.EstimatedLand / 1e4f:0} | {(p.asPlaced == null ? "" : p.asPlaced.biome.name)} | {best.depth:0.0} | {best.row:0} | {string.Join(" + ", Enumerable.Range(0, herds.Herds).Select(herds.Count))} | {Enumerable.Range(0, herds.Herds).Count(herds.AtAStream)} |";
        }).ToList();
        Console.WriteLine("| seed | from home, km | land, ha | made from | anchorage, m deep | row, m | herds | at a stream |");
        Console.WriteLine("|---|---|---|---|---|---|---|---|");
        foreach (var r in rows) Console.WriteLine(r);
        return 0;
    }

    static string Row(int seed)
    {
        var (placed, w) = LegendGrounds.WorldOf(seed);
        var shadowed = LegendGrounds.Shadowed(placed, w);
        string passes = "", near = "";
        if (shadowed.Count > 0)
        {
            var roc = LegendGrounds.Roc(seed, shadowed[0], IslandMaker.Fitted(shadowed[0].recipe, out _));
            near = $"{LegendGrounds.FromHome(shadowed[0]):0}";
            passes = Enumerable.Range(0, (int)(60f * 3600f / LegendSettings.Default.shadowEverySeconds)).Count(k => roc.In(k) != null).ToString();
        }
        int tracked = 0;
        string moss = "", nights = "";
        foreach (var p in LegendGrounds.Mossed(placed, w))
        {
            var (shape, sites) = IslandsKeptInTheCore.Settled(seed, p, w);
            if (shape.rivers.Count == 0) continue;
            var ground = LegendGrounds.Unicorn(seed, p, shape, sites, tracked == 0);
            if (!ground.HasWater) continue;
            if (nights == "")
            {
                var on = Enumerable.Range(1, 30).Where(k => ground.On(k) != null).ToList();
                if (on.Count == 0) continue;
                moss = $"{LegendGrounds.FromHome(p):0}";
                nights = string.Join(" ", on);
            }
            tracked++;
        }
        var d = placed.First(p => p.key == w.dinosaurKey);
        var best = ShipAccess.Best(IslandMaker.Fitted(d.recipe, out _));
        return $"| {seed} | {shadowed.Count} | {near} | {passes} | {tracked} | {moss} | {nights} | {LegendGrounds.FromHome(d):0} | {d.recipe.EstimatedLand / 1e4f:0} | {(d.asPlaced == null ? "" : "made")} | {best.row:0} |";
    }

    sealed class Map
    {
        public int size;
        public float mpp;
        public Vector2 middle;
        public Color[] ground;
        public float[] heights;

        public Vector2 At(int x, int y) => middle + new Vector2((x + 0.5f - size * 0.5f) * mpp, (size * 0.5f - y - 0.5f) * mpp);

        public Vector2Int Pixel(Vector2 p) => new Vector2Int(Mathf.FloorToInt((p.x - middle.x) / mpp + size * 0.5f), Mathf.FloorToInt(size * 0.5f - (p.y - middle.y) / mpp));
    }

    static Map Drawn(IslandShape shape, int size, float half, Vector2 middle)
    {
        var m = new Map { size = size, mpp = half * 2f / size, middle = middle, ground = new Color[size * size], heights = new float[size * size] };
        System.Threading.Tasks.Parallel.For(0, size, y =>
        {
            for (int x = 0; x < size; x++)
            {
                var p = m.At(x, y);
                float h = shape.Height(p), east = shape.Height(p + new Vector2(m.mpp, 0f)), north = shape.Height(p + new Vector2(0f, m.mpp));
                var look = shape.recipe.biome.Look(shape.GroundAt(p, Mathf.Max(2f, m.mpp))).colour;
                float light = h > 0f ? Mathf.Clamp(1f + (h - north + (east - h)) / m.mpp * 0.35f, 0.55f, 1.35f) : 1f;
                m.ground[y * size + x] = new Color(look.r * light, look.g * light, look.b * light);
                m.heights[y * size + x] = h;
            }
        });
        return m;
    }

    static void Put(Picture pic, Map m, int x0, int y0, Func<int, Color> of)
    {
        for (int y = 0; y < m.size; y++)
            for (int x = 0; x < m.size; x++)
            {
                var c = of(y * m.size + x);
                bool edge = x < 1 || y < 1;
                pic.Set(x0 + x, y0 + y, edge ? 1f : c.r, edge ? 1f : c.g, edge ? 1f : c.b);
            }
    }

    static Color Times(Color c, float by) => new Color(c.r * by, c.g * by, c.b * by);

    static Picture Shadow(int seed)
    {
        const int Size = 520;
        var (placed, w) = LegendGrounds.WorldOf(seed);
        var p = LegendGrounds.Shadowed(placed, w)[0];
        var shape = IslandsKeptInTheCore.Settled(seed, p, w).shape;
        var roc = LegendGrounds.Roc(seed, p, shape);
        var pass = roc.Next(0.0);
        var map = Drawn(shape, Size, Mathf.Max(420f, shape.recipe.LandReach * 0.8f), Vector2.zero);
        var pic = new Picture(Size * 3, Size * 2);
        double[] moments = { pass.reaches - 6.0, pass.reaches + 0.45 * (pass.over - pass.reaches), pass.over, pass.over + 0.5 * (pass.leaves - pass.over), pass.leaves + 5.0 };
        for (int k = 0; k < 5; k++)
        {
            int at = k;
            Put(pic, map, k % 3 * Size, k / 3 * Size, c => Times(map.ground[c], 1f - 0.62f * pass.Shade(map.At(c % Size, c / Size), map.heights[c], moments[at])));
            pic.Number(k % 3 * Size + 10, k / 3 * Size + 10, k + 1, 4);
        }
        var close = Drawn(shape, Size, 75f, pass.CentreOnGround(pass.over, shape.Height));
        Put(pic, close, 2 * Size, Size, c => Times(close.ground[c], 1f - 0.62f * pass.Shade(close.At(c % Size, c / Size), close.heights[c], pass.over)));
        pic.Number(2 * Size + 10, Size + 10, 6, 4);
        var place = roc.Sun(pass.over);
        Console.WriteLine($"seed {seed}, {LegendGrounds.FromHome(p):0} km from home, top {roc.topHeight:0} m; passes {pass.over:0} s into the world, the sun {Mathf.Asin(place.y) * Mathf.Rad2Deg:0} degrees up; silent {pass.reaches - pass.silent:0} s and flat {pass.reaches - pass.flat:0} s before the land, {pass.leaves - pass.reaches:0} s over it, up {pass.rises - pass.leaves:0} s after; {map.mpp:0.0} m a pixel, {close.mpp:0.00} close");
        return pic;
    }

    static Picture Unicorn(int seed)
    {
        const int Size = 520;
        var (placed, w) = LegendGrounds.WorldOf(seed);
        foreach (var p in LegendGrounds.Mossed(placed, w))
        {
            var (shape, sites) = IslandsKeptInTheCore.Settled(seed, p, w);
            if (shape.rivers.Count == 0) continue;
            var island = LegendGrounds.Unicorn(seed, p, shape, sites, true);
            var track = Enumerable.Range(1, 30).Select(k => island.On(k)).FirstOrDefault(t => t != null);
            if (track == null) continue;
            var lo = track.trail.points.Aggregate(Vector2.Min);
            var hi = track.trail.points.Aggregate(Vector2.Max);
            var map = Drawn(shape, Size, Mathf.Max(hi.x - lo.x, hi.y - lo.y) * 0.5f + 50f, (lo + hi) * 0.5f);
            var pic = new Picture(Size * 4, Size);
            double walk = track.trail.length / LegendSettings.Default.trackPace;
            Color Night(Map m, int c) => m.heights[c] > 0f ? new Color(m.ground[c].r * 0.12f, m.ground[c].g * 0.16f, m.ground[c].b * 0.2f + 0.015f) : new Color(0.012f, 0.02f, 0.045f);
            void Lit(Map m, int x0, double at, float across)
            {
                var glow = new float[Size * Size];
                foreach (var print in track.prints)
                {
                    float shown = island.Glow(print, at);
                    if (shown <= 0f) continue;
                    var c = m.Pixel(print.at);
                    int r = Mathf.CeilToInt(across);
                    for (int y = -r; y <= r; y++)
                        for (int x = -r; x <= r; x++)
                        {
                            int px = c.x + x, py = c.y + y;
                            if (px < 0 || py < 0 || px >= Size || py >= Size) continue;
                            glow[py * Size + px] = Mathf.Max(glow[py * Size + px], shown * Mathf.Clamp01(1.3f - Mathf.Sqrt(x * x + y * y) / across));
                        }
                }
                Put(pic, m, x0, 0, c =>
                {
                    var n = Night(m, c);
                    return new Color(n.r + glow[c] * 0.55f, n.g + glow[c], n.b + glow[c] * 0.82f);
                });
            }
            double[] moments = { track.begins + walk * 0.35, track.begins + walk, track.begins + walk + 150.0 };
            for (int k = 0; k < 3; k++)
            {
                Lit(map, k * Size, moments[k], 1.8f);
                pic.Number(k * Size + 10, 10, k + 1, 4);
            }
            float along = track.leavesWaterAt * 0.6f;
            var close = Drawn(shape, Size, 2.2f, track.trail.At(along));
            double when = track.begins + (along + 60f) / LegendSettings.Default.trackPace;
            var near = track.prints.Where(x => (x.at - close.middle).magnitude < 3f).ToList();
            Put(pic, close, 3 * Size, 0, c =>
            {
                var at = close.At(c % Size, c / Size);
                var n = Night(close, c);
                foreach (var print in near)
                {
                    var off = at - print.at;
                    if (!HoofPrint.Holds(new Vector2(off.x * print.forward.y - off.y * print.forward.x, off.x * print.forward.x + off.y * print.forward.y))) continue;
                    float g = Mathf.Max(0.35f, island.Glow(print, when));
                    return new Color(g * 0.55f, g, g * 0.82f);
                }
                return n;
            });
            pic.Number(3 * Size + 10, 10, 4, 4);
            Console.WriteLine($"seed {seed}, {LegendGrounds.FromHome(p):0} km from home, night {track.night}: {track.trail.length:0} m, at the water from {track.drinksAt:0} to {track.leavesWaterAt:0} m, over ground {track.climbsTo:0} m high, {track.prints.Count} prints, the draw {(track.passesTheDraw ? "passed" : "not passed")}; {map.mpp:0.0} m a pixel");
            return pic;
        }
        throw new InvalidOperationException($"seed {seed} has no island of tracks");
    }

    static readonly Color Sky = new(0.86f, 0.89f, 0.9f), Earth = new(0.47f, 0.42f, 0.32f), Man = new(0.75f, 0.2f, 0.12f);

    sealed class Body
    {
        public readonly BeastMesh mesh;
        public readonly Vector3[] points, normals;
        public readonly Color[] colours;
        readonly Matrix4x4[] rows = new Matrix4x4[64];

        public Body(BeastMesh mesh)
        {
            this.mesh = mesh;
            points = new Vector3[mesh.verts.Count];
            normals = new Vector3[mesh.verts.Count];
            colours = mesh.colours.Select((c, i) => mesh.marks[i].x > 0f && mesh.marks[i].w is BeastPaint.Skin or BeastPaint.Coat ? new Color(c.r * 0.35f, c.g * 0.35f, c.b * 0.35f).gamma : c.gamma).ToArray();
        }

        public void LongNeck(LongNeckAt a)
        {
            var acts = new LongNeckActs(false);
            acts.Act(a, 40.0, LegendSettings.Default.longNeckPace, Gait.LongNeck, LongNecks.TurnOver, 0.3f, 1f, _ => 0f, _ => Vector2.up);
            acts.pose.Write(rows, 0);
            mesh.Carried(rows, 0, points, normals);
        }

        public void Raptor(RaptorActs.Now a, Gait gait)
        {
            var acts = new RaptorActs();
            acts.Act(a, 40.0, 3, gait, RaptorPack.TurnOver, 1f, _ => 0f);
            acts.pose.Write(rows, 0);
            mesh.Carried(rows, 0, points, normals);
        }
    }

    sealed class Side
    {
        public Picture pic;
        public int x0, ground, left, right, top;
        public float ppm;
        public readonly Dictionary<int, float> depth = new();
        static readonly Vector3 Sun = new Vector3(0.55f, 0.75f, 0.35f).normalized;

        float along;

        public void Draw(Body b, float from = 0f)
        {
            along = from;
            var tris = b.mesh.tris;
            for (int t = 0; t < tris.Count; t += 3) Triangle(b, tris[t], tris[t + 1], tris[t + 2]);
        }

        Vector2 Screen(Vector3 p) => new(x0 + (p.z - along) * ppm, ground - p.y * ppm);

        void Triangle(Body b, int i, int j, int k)
        {
            Vector2 a = Screen(b.points[i]), c = Screen(b.points[j]), d = Screen(b.points[k]);
            float area = (c.x - a.x) * (d.y - a.y) - (c.y - a.y) * (d.x - a.x);
            if (Mathf.Abs(area) < 1e-6f) return;
            for (int y = Mathf.Max(top, Mathf.FloorToInt(Mathf.Min(a.y, Mathf.Min(c.y, d.y)))); y <= Mathf.CeilToInt(Mathf.Max(a.y, Mathf.Max(c.y, d.y))); y++)
                for (int x = Mathf.Max(left, Mathf.FloorToInt(Mathf.Min(a.x, Mathf.Min(c.x, d.x)))); x <= Mathf.Min(right, Mathf.CeilToInt(Mathf.Max(a.x, Mathf.Max(c.x, d.x)))); x++)
                {
                    float px = x + 0.5f, py = y + 0.5f;
                    float u = ((c.x - px) * (d.y - py) - (c.y - py) * (d.x - px)) / area, v = ((d.x - px) * (a.y - py) - (d.y - py) * (a.x - px)) / area, s = 1f - u - v;
                    if (u < 0f || v < 0f || s < 0f) continue;
                    float near = u * b.points[i].x + v * b.points[j].x + s * b.points[k].x;
                    int at = y * pic.width + x;
                    if (depth.TryGetValue(at, out float was) && was >= near) continue;
                    depth[at] = near;
                    var n = (b.normals[i] * u + b.normals[j] * v + b.normals[k] * s).normalized;
                    var col = new Color(b.colours[i].r * u + b.colours[j].r * v + b.colours[k].r * s, b.colours[i].g * u + b.colours[j].g * v + b.colours[k].g * s, b.colours[i].b * u + b.colours[j].b * v + b.colours[k].b * s);
                    float light = 0.42f + 0.85f * Mathf.Max(0f, Vector3.Dot(n, Sun)) + 0.12f * n.y;
                    pic.Set(x, y, col.r * light, col.g * light, col.b * light);
                }
        }

        public void Figure(float z)
        {
            void Box(float from, float to, float low, float high)
            {
                for (int y = ground - Mathf.RoundToInt(high * ppm); y < ground - Mathf.RoundToInt(low * ppm); y++)
                    for (int x = x0 + Mathf.RoundToInt((z + from) * ppm); x < Mathf.Max(x0 + Mathf.RoundToInt((z + to) * ppm), x0 + Mathf.RoundToInt((z + from) * ppm) + 2); x++) pic.Set(x, y, Man.r, Man.g, Man.b);
            }
            Box(-0.14f, -0.02f, 0f, 0.85f);
            Box(0.02f, 0.14f, 0f, 0.85f);
            Box(-0.2f, 0.2f, 0.8f, 1.48f);
            Box(-0.1f, 0.1f, 1.52f, 1.8f);
        }
    }

    static Side Panel(Picture pic, int left, int top, int width, int height, float ppm, float middle)
    {
        int ground = top + height - 26;
        for (int y = top; y < top + height; y++)
            for (int x = left; x < left + width; x++)
            {
                var c = y >= ground ? Earth : Sky;
                bool edge = x == left || y == top;
                pic.Set(x, y, edge ? 1f : c.r, edge ? 1f : c.g, edge ? 1f : c.b);
            }
        return new Side { pic = pic, x0 = left + Mathf.RoundToInt(width * middle), ground = ground, left = left, right = left + width - 1, top = top, ppm = ppm };
    }

    static readonly Trail Straight = new(new List<Vector2> { Vector2.zero, new(0f, 400f) });

    static Picture Dinosaurs(int seed)
    {
        const int Wide = 1920, Tall = 470, Step = 210, Isle = 900;
        var pic = new Picture(Wide, Tall + Step * 2 + Isle);
        var big = new Body(LongNeckBody.Make(LongNeckBody.Level.Near));
        var little = new Body(RaptorBody.Make(LongNeckBody.Level.Near));
        var poses = new (float neck, float lying, LongNeckDoing doing)[] { (0.95f, 0f, LongNeckDoing.Browsing), (LongNecks.NeckDrinking, 0f, LongNeckDoing.Drinking), (LongNecks.NeckLying, 1f, LongNeckDoing.Lying) };
        for (int k = 0; k < 3; k++)
        {
            var side = Panel(pic, k * 480, 0, 480, Tall, k == 0 ? 11.4f : 10.4f, k == 0 ? 0.55f : 0.45f);
            big.LongNeck(new LongNeckAt { heading = Vector2.up, neck = poses[k].neck, lying = poses[k].lying, doing = poses[k].doing, since = 900f, until = 900f });
            side.Draw(big);
            side.Figure(k == 0 ? 16f : 9.5f);
            if (k == 0) Console.WriteLine($"the long-neck's head {big.points.Max(p => p.y):0.0} m up, {big.points.Max(p => p.z) - big.points.Min(p => p.z):0.0} m long as it stands, {big.mesh.verts.Count} points, {big.mesh.Tris} triangles");
        }
        var small = Panel(pic, 3 * 480, 0, 480, Tall, 105f, 0.4f);
        little.Raptor(new RaptorActs.Now { heading = Vector2.up, sinceClick = 9f }, Gait.RaptorTrot);
        small.Draw(little);
        small.Figure(2.1f);
        Console.WriteLine($"the raptor {little.points.Max(p => p.y):0.0} m tall, {little.points.Max(p => p.z) - little.points.Min(p => p.z):0.0} m long, {little.mesh.verts.Count} points, {little.mesh.Tris} triangles");
        for (int row = 0; row < 2; row++)
            for (int k = 0; k < 8; k++)
            {
                var gait = row == 0 ? Gait.LongNeck : Gait.RaptorTrot;
                float gone = 60f + k * gait.stride / 8f;
                var side = Panel(pic, k * 240, Tall + row * Step, 240, Step, row == 0 ? 5.4f : 56f, row == 0 ? 0.47f : 0.48f);
                if (row == 0) big.LongNeck(new LongNeckAt { heading = Vector2.up, neck = LongNecks.NeckWalking, doing = LongNeckDoing.Walking, gone = gone, at = Straight.At(gone), trail = Straight });
                else little.Raptor(new RaptorActs.Now { heading = Vector2.up, sinceClick = 9f, walking = true, gone = gone, at = Straight.At(gone), trail = Straight }, gait);
                side.Draw(row == 0 ? big : little, gone);
                for (int f = 0; f < gait.phase.Length; f++)
                {
                    var foot = gait.At(f, gone, Straight, 1f);
                    if (foot.down && foot.at.x > 0f) pic.Dot(side.x0 + Mathf.RoundToInt((foot.at.y - gone) * side.ppm), side.ground + 12, 4, 1f, 0.9f, 0.2f);
                }
            }
        Ways(seed, pic, Tall + Step * 2, Isle);
        return pic;
    }

    static void Ways(int seed, Picture pic, int y0, int size)
    {
        var (placed, w) = LegendGrounds.WorldOf(seed);
        var p = placed.First(x => x.key == w.dinosaurKey);
        var (shape, sites) = IslandsKeptInTheCore.Settled(seed, p, w);
        var range = LegendGrounds.Range(seed, p, shape, sites);
        var herds = new LongNecks(range);
        var pack = new RaptorPack(range, herds);
        const long Day = 3;
        for (int part = 0; part < 2; part++)
        {
            var points = new List<Vector2>();
            for (int h = 0; h < herds.Herds; h++)
                for (int m = 0; m < herds.Count(h); m++)
                    foreach (var leg in herds.RoundsOf(h, m, Day).legs) points.AddRange(leg.trail.points);
            foreach (var leg in pack.RoundsOf(0, Day).legs) points.AddRange(leg.trail.points);
            var lo = points.Aggregate(Vector2.Min);
            var hi = points.Aggregate(Vector2.Max);
            var map = part == 0 ? Drawn(shape, size, shape.recipe.LandReach * 0.85f, Vector2.zero) : Drawn(shape, size, Mathf.Max(hi.x - lo.x, hi.y - lo.y) * 0.5f + 40f, (lo + hi) * 0.5f);
            int x0 = part * (size + 20);
            Put(pic, map, x0, y0, c => map.ground[c]);
            void Dot(Vector2 at, int r, Color c)
            {
                var q = map.Pixel(at);
                if (q.x > r && q.y > r && q.x < size - r && q.y < size - r) pic.Dot(x0 + q.x, y0 + q.y, r, c.r, c.g, c.b);
            }
            void Line(Trail t, int r, Color c)
            {
                for (float s = 0f; s <= t.length; s += map.mpp) Dot(t.At(s), r, c);
            }
            var inks = new[] { new Color(1f, 0.85f, 0.2f), new Color(0.35f, 0.9f, 1f), new Color(1f, 0.6f, 0.85f) };
            foreach (int c in range.stands) Dot(range.wide.At(c), 3, new Color(0.04f, 0.16f, 0.05f));
            for (int h = 0; h < herds.Herds; h++)
            {
                for (int m = 0; m < herds.Count(h); m++)
                    foreach (var leg in herds.RoundsOf(h, m, Day).legs) Line(leg.trail, part, inks[h]);
                foreach (int c in herds.StandsOf(h, Day)) Dot(range.wide.At(c), 5, inks[h]);
                Dot(herds.WaterOf(h), 7, new Color(0.1f, 0.3f, 1f));
            }
            foreach (var leg in pack.RoundsOf(0, Day).legs) Line(leg.trail, part, new Color(1f, 0.15f, 0.1f));
            Dot(pack.lair, 7, new Color(1f, 0.15f, 0.1f));
            foreach (var l in range.landings) Dot(l, 6, Color.white);
            if (range.anchor.HasValue) Dot(range.anchor.Value, 6, new Color(0f, 0f, 0f));
            if (part == 0) Console.WriteLine($"seed {seed}: {shape.recipe.Line()}, {LegendGrounds.FromHome(p):0} km from home; herds of {string.Join(", ", Enumerable.Range(0, herds.Herds).Select(herds.Count))}; {map.mpp:0.0} m a pixel");
        }
    }
}
