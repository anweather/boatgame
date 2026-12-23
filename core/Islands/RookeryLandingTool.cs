using System;
using System.Linq;
using UnityEngine;

// The rookery landing's plan said in words and drawn with no Unity: `rookery-landing [<plan png>]` prints its buildings, ways and faults, and lays the cliff's height map from above with every way, building, door and stall, the lower ledges beside the higher.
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
        foreach (var b in p.buildings) Console.WriteLine($"{b.household.name}: {b.kit}, {b.wide:0.0} by {b.deep:0.0} m at {b.at.x:0.0},{b.at.y:0.0}, floor {b.floor:0.0}, front {b.front.x:0.00},{b.front.y:0.00}, door {RookeryLanding.DoorOf(b)}");
        foreach (var w in p.ways.Where(w => w.kind != RookWay.Door)) Console.WriteLine($"{w.name}: {w.kind}, {w.Narrowest * 2f:0.0} to {w.Widest * 2f:0.0} m wide, {w.Length:0} m, steepest {w.Steepest:0.00}, {w.line[0]} to {w.line[^1]}");
        foreach (var w in p.ways.Where(w => w.kind == RookWay.Door && w.Length > 4f)) Console.WriteLine($"long: {w.name} {w.Length:0.0} m");
        Console.WriteLine($"{p.buildings.Count} buildings, {p.stalls.Count} stalls, {p.boats.Count} boats");
        foreach (var f in RookeryLanding.Faults(p)) Console.WriteLine("FAULT " + f);
        if (args.Length > 1) Draw(p, args[1]);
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
