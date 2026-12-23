using System;
using System.Linq;
using UnityEngine;

// The giant landing's plan drawn from above with no Unity and checked in words: `giant-landing <plan png> [whole giant png]` lays the hand-shaped giant's hillshade with a line every 2 m up, every way by its kind, every rope, every building with its door, the stalls and the boats, and prints the buildings, the ways with their steepest grade and what stands where it should not.
public static class GiantLandingTool
{
    static Color WayColour(GiantWay k) => k switch
    {
        GiantWay.Quay => new Color(0.5f, 0.34f, 0.16f),
        GiantWay.Arm => new Color(0.98f, 0.93f, 0.8f),
        GiantWay.Girth => new Color(0.93f, 0.82f, 0.62f),
        GiantWay.Spine or GiantWay.Nape => new Color(0.96f, 0.88f, 0.76f),
        GiantWay.Climb => new Color(0.95f, 0.75f, 0.6f),
        GiantWay.Fold => new Color(0.95f, 0.5f, 0.25f),
        GiantWay.Door => new Color(0.75f, 0.68f, 0.6f),
        _ => new Color(0.86f, 0.8f, 0.7f),
    };

    static Color KindColour(string kit) => kit switch
    {
        GiantLandingKit.FlankHut => new Color(0.35f, 0.45f, 0.3f),
        GiantLandingKit.Inn => new Color(0.95f, 0.75f, 0.2f),
        GiantLandingKit.Store => new Color(0.55f, 0.42f, 0.25f),
        GiantLandingKit.WellHouse => new Color(0.4f, 0.65f, 0.8f),
        GiantLandingKit.BrowHouse => new Color(0.6f, 0.12f, 0.14f),
        _ => new Color(0.62f, 0.75f, 0.72f),
    };

    public static int Run(string[] args)
    {
        var p = GiantLanding.Plan;
        foreach (var b in p.buildings) Console.WriteLine($"{b.household.name}: {b.kit}, {b.wide:0.0} by {b.deep:0.0} m at {b.at.x:0.0},{b.at.y:0.0}, floor {b.floor:0.0}, {b.floor - GiantLanding.H(GiantLanding.DoorOf(b)):0.0} m over its step");
        foreach (var w in p.ways.Where(w => w.kind != GiantWay.Door)) Console.WriteLine($"{w.name}: {w.kind}, {w.half * 2f:0.0} m wide, {CapLanding.LengthOf(w.line):0} m, {GiantLanding.H(w.line[0]):0.0} to {GiantLanding.H(w.line[^1]):0.0} m up, steepest 1 in {1f / Mathf.Max(0.001f, GiantLanding.Steepest(w.line, out var at)):0.0} at {at}");
        Console.WriteLine($"{p.buildings.Count} buildings, {p.stalls.Count} stalls, {p.boats.Count} boats, {p.ropes.Count} ropes of {p.ropes.Sum(r => CapLanding.LengthOf(r.line)):0} m");
        foreach (var f in GiantLanding.Faults(p)) Console.WriteLine("FAULT " + f);
        if (args.Length > 1) Draw(p, args[1], 90f, 70f, 280f, 250f, 0.25f);
        if (args.Length > 2) Draw(p, args[2], 20f, 60f, 550f, 400f, 0.5f);
        return 0;
    }

    static void Draw(GiantLandingPlan p, string file, float fromX, float fromZ, float wide, float deep, float step)
    {
        int w = (int)(wide / step), h = (int)(deep / step);
        var pic = new Picture(w, h);
        var c = new Color[w * h];
        var bare = new GiantLandingGround();
        _ = GiantLandingGround.HeightAt(0f, 0f);
        System.Threading.Tasks.Parallel.For(0, h, j =>
        {
            for (int i = 0; i < w; i++)
            {
                float x = fromX + i * step, z = fromZ + j * step, y = GiantLandingGround.HeightAt(x, z);
                float dx = GiantLandingGround.HeightAt(x + 1f, z) - GiantLandingGround.HeightAt(x - 1f, z), dz = GiantLandingGround.HeightAt(x, z + 1f) - GiantLandingGround.HeightAt(x, z - 1f);
                float light = Mathf.Clamp(0.95f + 0.45f * (dz * 0.6f - dx * 0.5f), 0.45f, 1.3f) * (Mathf.Repeat(y, 2f) < 0.12f ? 0.85f : 1f);
                var col = y < 0f ? new Color(0.3f, 0.45f, 0.55f) : bare.Palette.Of(TestGrounds.LookAt(bare, x, z));
                c[j * w + i] = new Color(col.r * light, col.g * light, col.b * light);
            }
        });
        void Paint(Func<float, float, bool> on, Color to, float a, float x0, float z0, float x1, float z1)
        {
            for (int j = Mathf.Max(0, (int)((z0 - fromZ) / step)); j <= Mathf.Min(h - 1, (int)((z1 - fromZ) / step)); j++)
                for (int i = Mathf.Max(0, (int)((x0 - fromX) / step)); i <= Mathf.Min(w - 1, (int)((x1 - fromX) / step)); i++)
                    if (on(fromX + i * step, fromZ + j * step)) c[j * w + i] = Color.Lerp(c[j * w + i], to, a);
        }
        void Line(Vector2[] line, float half, Color to, float a)
        {
            float x0 = line.Min(q => q.x) - half, x1 = line.Max(q => q.x) + half, z0 = line.Min(q => q.y) - half, z1 = line.Max(q => q.y) + half;
            Paint((x, z) => SettlementSums.Nearest(line, new Vector2(x, z), out _) < half, to, a, x0, z0, x1, z1);
        }
        foreach (var o in p.ways) Line(o.line, o.half, WayColour(o.kind), 0.9f);
        foreach (var r in p.ropes) Line(r.line, Mathf.Max(r.round, step), new Color(0.85f, 0.62f, 0.2f), 0.95f);
        foreach (var b in p.buildings)
        {
            float reach = 0.6f * (b.wide + b.deep);
            Paint((x, z) => GiantLanding.OffPlot(b, new Vector2(x, z)) < 0f, KindColour(b.kit), 0.95f, b.at.x - reach, b.at.y - reach, b.at.x + reach, b.at.y + reach);
            var d = GiantLanding.DoorOf(b);
            Paint((x, z) => Vector2.Distance(new Vector2(x, z), d) < 0.6f, Color.white, 1f, d.x - 1f, d.y - 1f, d.x + 1f, d.y + 1f);
        }
        foreach (var (at, _) in p.stalls) Paint((x, z) => Vector2.Distance(new Vector2(x, z), at) < 1f, new Color(0.55f, 0.3f, 0.6f), 1f, at.x - 2f, at.y - 2f, at.x + 2f, at.y + 2f);
        foreach (var o in p.boats) Paint((x, z) => Vector2.Distance(new Vector2(x, z), o.at) < 1.5f, new Color(0.9f, 0.9f, 0.85f), 1f, o.at.x - 2f, o.at.y - 2f, o.at.x + 2f, o.at.y + 2f);
        for (int j = 0; j < h; j++)
            for (int i = 0; i < w; i++) pic.Set(i, h - 1 - j, c[j * w + i].r, c[j * w + i].g, c[j * w + i].b);
        pic.Save(file);
        Console.WriteLine(file);
    }
}
