// The bone city's landing quarter's plan drawn without the Editor: from above on its own ground's hillshade, north up, its levels, ways by their kind, gardens and yards, every building by its kind with a white dot at its door; and its buildings printed; bone-landing <plan png> [houses tsv]; or how it works as a town (BoneTownSums): its key map in flat colours, where everybody walks at dawn, noon and dusk, each way as thick as it is used, and the table of every home's walks: bone-landing town <folder>.
using System;
using System.IO;
using System.Linq;
using UnityEngine;

[PlaceTool("bone-landing")]
public static class BoneLandingTool
{
    const float FromX = 100f, FromZ = 24f, ToX = 366f, ToZ = 330f, Step = 0.2f;

    static Color OfKind(string kind) => kind switch
    {
        BoneLandingKit.RibHall => new Color(1f, 0.98f, 0.9f),
        BoneLandingKit.TryWorks => new Color(0.1f, 0.1f, 0.1f),
        BoneLandingKit.Vault => new Color(0.55f, 0.6f, 0.66f),
        BoneLandingKit.Skull => new Color(0.95f, 0.85f, 0.6f),
        BoneLandingKit.KelpHut => new Color(0.62f, 0.36f, 0.62f),
        _ => new Color(0.78f, 0.27f, 0.17f),
    };

    static Color OfWay(BoneWayKind kind) => kind switch
    {
        BoneWayKind.Spine => new Color(1f, 0.97f, 0.88f),
        BoneWayKind.Road or BoneWayKind.Strand => new Color(0.93f, 0.87f, 0.74f),
        BoneWayKind.Stair => new Color(1f, 0.62f, 0.2f),
        BoneWayKind.Path => new Color(0.72f, 0.66f, 0.5f),
        _ => new Color(0.88f, 0.8f, 0.66f),
    };

    public static int Run(string[] args)
    {
        if (args.Length > 2 && args[1] == "town") return Town(args[2]);
        string into = args.Length > 1 ? args[1] : "bone-landing.png";
        var ground = TestGrounds.Of(BoneLanding.Key);
        int w = Mathf.RoundToInt((ToX - FromX) / Step), h = Mathf.RoundToInt((ToZ - FromZ) / Step);
        var pic = new Picture(w, h);
        _ = ground.Height(200f, 200f);
        System.Threading.Tasks.Parallel.For(0, h, j =>
        {
            for (int i = 0; i < w; i++)
            {
                var c = At(ground, new Vector2(FromX + (i + 0.5f) * Step, ToZ - (j + 0.5f) * Step));
                pic.Set(i, j, c.r, c.g, c.b);
            }
        });
        pic.Save(into);
        foreach (var b in BoneLanding.Houses) Console.WriteLine($"{b.name,-32} {b.kit,-15} {b.form,-13} {b.part,-8} at {b.at.x:0.0},{b.at.y:0.0} facing {b.bearing:0} floor {BoneLanding.FloorOf(b):0.0} {b.standing} {b.trade}");
        if (args.Length > 2) System.IO.File.WriteAllLines(args[2], System.Linq.Enumerable.Select(BoneLanding.Houses, b =>
        {
            var f = b.kit == BoneLandingKit.RibHouse ? BoneHouses.FrameOf(BoneLanding.Building(b)) : null;
            return FormattableString.Invariant($"{b.name}\t{b.kit}\t{b.form}\t{b.at.x:0.00}\t{b.at.y:0.00}\t{b.bearing:0.00}\t{b.wide}\t{b.deep}\t{BoneLanding.FloorOf(b):0.00}\t{f?.hand ?? 1}\t{b.high}");
        }));
        return 0;
    }

    static readonly Color[] Parts = { new(0.95f, 0.8f, 0.45f), new(0.4f, 0.4f, 0.42f), new(0.62f, 0.42f, 0.62f), new(0.95f, 0.6f, 0.2f), new(0.74f, 0.32f, 0.2f), new(0.95f, 0.92f, 0.8f) };

    static Color Flat(BoneWayKind kind) => kind switch
    {
        BoneWayKind.Spine => new Color(1f, 0.97f, 0.85f),
        BoneWayKind.Stair => new Color(1f, 0.85f, 0.45f),
        BoneWayKind.Road or BoneWayKind.Strand => new Color(0.86f, 0.78f, 0.66f),
        BoneWayKind.Lane => new Color(0.8f, 0.64f, 0.6f),
        _ => new Color(0.7f, 0.68f, 0.56f),
    };

    static Picture Map(bool dim)
    {
        const float step = 0.25f;
        var ground = BoneLanding.Ground;
        int w = Mathf.RoundToInt((ToX - FromX) / step), h = Mathf.RoundToInt((ToZ - FromZ) / step);
        var pic = new Picture(w, h);
        for (int j = 0; j < h; j++)
            for (int i = 0; i < w; i++)
            {
                var p = new Vector2(FromX + (i + 0.5f) * step, ToZ - (j + 0.5f) * step);
                float high = ground.Height(p.x, p.y);
                var c = high < 0f ? new Color(0.42f, 0.58f, 0.66f) : high < 1.2f ? new Color(0.86f, 0.83f, 0.74f) : Color.Lerp(new Color(0.56f, 0.6f, 0.46f), new Color(0.66f, 0.66f, 0.56f), high / 28f);
                foreach (var g in BoneLanding.Gardens) if (new EarthPad(new Vector2(g.x, g.z), g.wide, g.deep, g.turn, 0f).Holds(p)) c = new Color(0.72f, 0.76f, 0.3f);
                foreach (var l in BoneLandingWays.Levels)
                    if (l.Outside(p) < 0f) c = l.name == BoneLandingWays.Green.name || l.name == BoneLandingWays.NewaGreen.name ? new Color(0.35f, 0.82f, 0.35f) : new Color(0.96f, 0.86f, 0.7f);
                foreach (var v in BoneLandingWays.All.Reverse()) if (v.Off(p, out _, out _) < v.half) c = Flat(v.kind);
                foreach (var b in BoneLanding.Houses)
                {
                    var d = p - b.at;
                    if (Mathf.Abs(Vector2.Dot(d, b.Across)) > b.wide * 0.5f || Mathf.Abs(Vector2.Dot(d, b.Front)) > b.deep * 0.5f) continue;
                    c = Parts[(int)b.part];
                    if (!b.lived) c = new Color(c.r * 0.72f, c.g * 0.72f, c.b * 0.72f);
                    if (b.wide * 0.5f - Mathf.Abs(Vector2.Dot(d, b.Across)) < 0.3f || b.deep * 0.5f - Mathf.Abs(Vector2.Dot(d, b.Front)) < 0.3f) c = new Color(c.r * 0.7f, c.g * 0.7f, c.b * 0.7f);
                }
                if (dim) c = Color.Lerp(c, new Color(0.9f, 0.89f, 0.85f), 0.62f);
                pic.Set(i, j, c.r, c.g, c.b);
            }
        return pic;
    }

    static (int x, int y) On(Vector2 p) => (Mathf.RoundToInt((p.x - FromX) / 0.25f), Mathf.RoundToInt((ToZ - p.y) / 0.25f));

    static int Town(string folder)
    {
        Directory.CreateDirectory(folder);
        var plan = TestGroundVillages.Plan(BoneLanding.Key);
        var key = Map(false);
        void Dot(Picture pic, Vector2 p, int r, Color c)
        {
            var (x, y) = On(p);
            pic.Dot(x, y, r, c.r, c.g, c.b);
        }
        foreach (var (r, corner, _) in plan.pieces.Where(p => p.recipe.type is "the rib wall" or "the tail gate" or "the hill gate" or "watchtower" or "coastal tower")) Dot(key, new Vector2(corner.x, corner.z), r.type == "the rib wall" ? 4 : r.type.EndsWith("gate") ? 12 : 9, r.type.EndsWith("gate") ? new Color(0.95f, 0.75f, 0.2f) : new Color(0.25f, 0.22f, 0.2f));
        foreach (var l in BoneTownSums.Lamps(plan)) Dot(key, new Vector2(l.x, l.z), 2, new Color(1f, 0.95f, 0.1f));
        foreach (var w in BoneTownWorks.Water) Dot(key, w, 7, new Color(0.1f, 0.4f, 0.95f));
        foreach (var w in new[] { BoneTownSums.FishLanding, BoneTownSums.Boiling, BoneTownSums.Store, BoneTownSums.Beach }) Dot(key, w, 6, new Color(0.05f, 0.05f, 0.05f));
        Dot(key, new Vector2(BoneTownWorks.SeaGateX - BoneTownWorks.SeaGateHalf, BoneTownWorks.SeaGateZ), 7, Color.white);
        Dot(key, new Vector2(BoneTownWorks.SeaGateX + BoneTownWorks.SeaGateHalf, BoneTownWorks.SeaGateZ), 7, Color.white);
        key.Save(Path.Combine(folder, "key-map.png"));
        foreach (BoneHour hour in Enum.GetValues(typeof(BoneHour)))
        {
            var pic = Map(true);
            var flow = BoneTownSums.Flow(hour);
            foreach (var (a, b, _, people) in flow.OrderBy(f => f.people))
                for (float t = 0f; t <= 1f; t += 0.1f) Dot(pic, Vector2.Lerp(a, b, t), Mathf.Clamp(Mathf.RoundToInt(1f + people * 0.22f), 1, 22), Color.Lerp(new Color(0.98f, 0.72f, 0.3f), new Color(0.62f, 0.08f, 0.1f), people / 60f));
            pic.Save(Path.Combine(folder, $"flow-{hour.ToString().ToLowerInvariant()}.png"));
        }
        var homes = BoneTownSums.Homes;
        using var o = new StreamWriter(Path.Combine(folder, "walks.md"));
        string N(float v) => v.ToString("0", System.Globalization.CultureInfo.InvariantCulture);
        o.WriteLine($"{homes.Length} homes, {homes.Sum(h => h.home.grown)} grown and {homes.Sum(h => h.home.children)} children; {homes.Count(h => h.work < 0.1f)} work at home.\n");
        o.WriteLine("| To (metres, by the ways) | The middle home | The worst |\n|---|---|---|");
        foreach (var (what, of) in new (string, Func<BoneTownSums.Needs, float>)[] { ("fresh water", h => h.water), ("a children's green", h => h.green), ("the market", h => h.market), ("work, for those who go out", h => h.work), ("the landing", h => h.landing) })
        {
            var some = homes.Where(h => what[0] != 'w' || h.work > 0.1f).Where(h => !what.Contains("children") || h.home.children > 0).OrderBy(of).ToList();
            o.WriteLine($"| {what} | {N(of(some[some.Count / 2]))} | {N(of(some[^1]))} ({some[^1].house.name}) |");
        }
        bool Main(BoneWay w) => w.kind is BoneWayKind.Spine or BoneWayKind.Stair;
        o.WriteLine($"\nA lamp within 7.5 m on {N(100f * BoneTownSums.Lit(plan, Main, 7.5f))}% of the main way, within 12.5 m on {N(100f * BoneTownSums.Lit(plan, _ => true, 12.5f))}% of all the ways. The hall, the skull or the sea gate is seen from {N(100f * BoneTownSums.Seen())}% of them.\n");
        o.WriteLine("| The busiest stretch, people passing | dawn | noon | dusk |\n|---|---|---|---|");
        foreach (var w in BoneLandingWays.All) o.WriteLine($"| {w.name} | {BoneTownSums.Busiest(BoneHour.Dawn, w.name)} | {BoneTownSums.Busiest(BoneHour.Noon, w.name)} | {BoneTownSums.Busiest(BoneHour.Dusk, w.name)} |");
        o.WriteLine("\n| Home | People | Trade | Water | Green | Market | Work | Landing |\n|---|---|---|---|---|---|---|---|");
        foreach (var h in homes) o.WriteLine($"| {h.house.name} | {h.home.grown} and {h.home.children} | {h.house.trade} | {N(h.water)} | {N(h.green)} | {N(h.market)} | {(h.work < 0.1f ? "home" : N(h.work))} | {N(h.landing)} |");
        return 0;
    }

    static Color At(ITestGround ground, Vector2 p)
    {
        float height = ground.Height(p.x, p.y);
        if (height < 0f) return Color.Lerp(new Color(0.3f, 0.5f, 0.58f), new Color(0.12f, 0.26f, 0.36f), -height / 4f);
        float light = Mathf.Clamp(1f + 1.3f * (ground.Height(p.x + 0.6f, p.y) - ground.Height(p.x - 0.6f, p.y) - ground.Height(p.x, p.y + 0.6f) + ground.Height(p.x, p.y - 0.6f)) / 1.2f, 0.5f, 1.35f);
        var c = Color.Lerp(new Color(0.42f, 0.43f, 0.28f), new Color(0.68f, 0.66f, 0.56f), height / 28f);
        if (Mathf.Repeat(height, 2f) < 0.05f) light *= 0.8f;
        foreach (var g in BoneLanding.Gardens)
            if (new EarthPad(new Vector2(g.x, g.z), g.wide, g.deep, g.turn, 0f).Holds(p)) c = new Color(0.5f, 0.6f, 0.25f);
        foreach (var l in BoneLandingWays.Levels)
            if (l.Outside(p) < 0f) c = l.name == BoneLandingWays.Green.name ? new Color(0.45f, 0.62f, 0.4f) : new Color(0.86f, 0.8f, 0.68f);
        foreach (var v in BoneLandingWays.All)
            if (v.Off(p, out _, out _) < v.half) c = OfWay(v.kind);
        foreach (var b in BoneLanding.Houses)
        {
            if (Vector2.Distance(p, b.Door) < 0.55f) return Color.white;
            var d = p - b.at;
            float x = Mathf.Abs(d.x * b.Front.y - d.y * b.Front.x), z = Mathf.Abs(Vector2.Dot(d, b.Front));
            if (x > b.wide * 0.5f || z > b.deep * 0.5f) continue;
            c = OfKind(b.kit);
            light = x < 0.25f ? 0.5f : 1f;
        }
        return new Color(c.r * light, c.g * light, c.b * light);
    }
}
