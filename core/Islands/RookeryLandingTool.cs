using System;
using System.Linq;
using UnityEngine;

// The rookery landing's plan said in words and drawn with no Unity: `rookery-landing [<plan png>]` prints its buildings, ways and faults, and lays the cliff's height map from above with every way, building, door and stall, the lower ledges beside the higher; `rookery-landing views` prints each of the study's pictures as the kit bench's eye, aim and field of view, as JSON.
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
        foreach (var b in p.buildings) Console.WriteLine($"{b.household.name}: {b.kit}, {b.wide:0.0} by {b.deep:0.0} m at {b.at.x:0.0},{b.at.y:0.0}, floor {b.floor:0.0}, front {b.front.x:0.00},{b.front.y:0.00}, door {RookeryLanding.DoorOf(b)}");
        foreach (var w in p.ways.Where(w => w.kind != RookWay.Door)) Console.WriteLine($"{w.name}: {w.kind}, {w.Narrowest * 2f:0.0} to {w.Widest * 2f:0.0} m wide, {w.Length:0} m, steepest {w.Steepest:0.00}, {w.line[0]} to {w.line[^1]}");
        foreach (var w in p.ways.Where(w => w.kind == RookWay.Door && w.Length > 4f)) Console.WriteLine($"long: {w.name} {w.Length:0.0} m");
        Console.WriteLine($"{p.buildings.Count} buildings, {p.stalls.Count} stalls, {p.boats.Count} boats");
        foreach (var f in RookeryLanding.Faults(p)) Console.WriteLine("FAULT " + f);
        if (args.Length > 1) Draw(p, args[1]);
        return 0;
    }

    static int Views()
    {
        const float eyes = 1.68f;
        static Vector3 On(CliffLedge k, float x, float out_, float up) => RookeryCliff.On(k, RookeryCliff.AlongAt(x), out_) + Vector3.up * up;
        static Vector3 Ground(float x, float z, float up) => new(x, Mathf.Max(0f, RookeryLanding.Height(x, z)) + up, z);
        static Vector3 Foot(float x, float out_, float y) { var q = RookeryLanding.Rock(null, RookeryCliff.AlongAt(x), y, out_); return new Vector3(q.x, y, q.z); }
        var all = new (string name, Vector3 eye, Vector3 at, float fov)[]
        {
            ("from-the-sea", new(285f, 2.6f, 2f), new(320f, 41f, 300f), 35f),
            ("up-the-cliff", new(338f, 2.2f, 243f), new(362f, 42f, 320f), 84f),
            ("landing", new(284.8f, RookeryLanding.QuayDeck + eyes, 282f), new(294f, 17f, 345f), 74f),
            ("market", Foot(246.5f, 3.9f, RookeryLanding.MarketDeck + eyes), Foot(268f, 4.2f, RookeryLanding.MarketDeck + 1.9f), 68f),
            ("gut", Foot(236.4f, 2.6f, 3.1f + eyes), Foot(222f, 2.5f, 4.6f), 70f),
            ("family", On(CliffLedge.HighGallery, 210.5f, 6.9f, eyes), On(CliffLedge.HighGallery, 229f, 2.4f, 1.3f), 70f),
            ("hall", On(CliffLedge.HallLedge, 372f, 7f, eyes), On(CliffLedge.HallLedge, 394f, 0f, 7f), 74f),
            ("from-the-lookout", On(CliffLedge.CountStair, 337.5f, 4.9f, eyes), new(262f, 6f, 312f), 74f),
            ("down-on-the-landing", On(CliffLedge.HighGallery, 262f, 5.1f, eyes + 0.1f), Foot(268f, 9f, 3f), 80f),
            ("stairfoot", Ground(294f, 322f, eyes), On(CliffLedge.SecondFlight, 316f, 0f, 9f), 78f),
            ("low-gallery", On(CliffLedge.LowGallery, 242f, 4.2f, eyes), On(CliffLedge.LowGallery, 262f, 2.6f, 1.6f), 70f),
            ("inn", Ground(330f, 314f, eyes), Ground(343f, 323f, 3.6f), 70f),
            ("inside-the-hall", On(CliffLedge.HallLedge, 394f, 4.5f, eyes), On(CliffLedge.HallLedge, 394f, -8f, 2.4f), 76f),
            ("beach", Ground(216f, 306f, eyes), Ground(222f, 350f, 9f), 72f),
        };
        static string Up(Vector3 q) => $"{q.x:0.00},{q.y - (q.x < 0f || q.z < 0f || q.x > RookeryLandingGround.Span || q.z > RookeryLandingGround.Span ? 0f : Mathf.Max(0f, TestGrounds.Use(RookeryLanding.Key).Height(q.x, q.z))):0.00},{q.z:0.00}";
        Console.WriteLine("{\n" + string.Join(",\n", all.Select(v => $"\"{v.name}\": \"--eye {Up(v.eye)} --at {Up(v.at)} --fov {v.fov}\"")) + "\n}");
        return 0;
    }

    static void Draw(RookPlan p, string file)
    {
        int w = (int)(Wide / Step), h = (int)(Deep / Step);
        var pic = new Picture(w, h);
        var bare = new RookeryLandingGround();
        for (int j = 0; j < h; j++)
            for (int i = 0; i < w; i++)
            {
                float x = FromX + i * Step, z = FromZ + j * Step, y = RookeryLandingGround.HeightAt(x, z);
                float dx = RookeryLandingGround.HeightAt(x + 0.5f, z) - RookeryLandingGround.HeightAt(x - 0.5f, z), dz = RookeryLandingGround.HeightAt(x, z + 0.5f) - RookeryLandingGround.HeightAt(x, z - 0.5f);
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
