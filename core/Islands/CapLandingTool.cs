using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The cap landing's plan drawn from above with no Unity and checked in words: `cap-landing <plan png>` lays the hand-shaped ground's hillshade, the brook and pool, every way by its kind, every building with its door, the great caps' reach, the bridges and the stalls, and prints the buildings, the ways with their steepest grade and what stands where it should not; `cap-landing homes [md]` prints who lives in each home and where one stands before its things, in the building's own frame, and writes the homes' table.
[PlaceTool("cap-landing")]
public static class CapLandingTool
{
    const float FromX = 150f, FromZ = 80f, Wide = 290f, Deep = 330f, Step = 0.25f;

    static Color WayColour(CapWay k) => k switch
    {
        CapWay.Quay => new Color(0.45f, 0.3f, 0.15f),
        CapWay.Street => new Color(0.98f, 0.94f, 0.86f),
        CapWay.Ring => new Color(0.95f, 0.85f, 0.7f),
        CapWay.Stem => new Color(0.8f, 0.72f, 0.66f),
        CapWay.Crawl => new Color(0.95f, 0.5f, 0.25f),
        CapWay.Door => new Color(0.7f, 0.62f, 0.55f),
        _ => new Color(0.86f, 0.78f, 0.68f),
    };

    static Color KindColour(string kit) => kit switch
    {
        CapLandingKit.RootHut => new Color(0.45f, 0.42f, 0.4f),
        CapLandingKit.Inn => new Color(0.95f, 0.75f, 0.2f),
        CapLandingKit.LanternWorks => new Color(1f, 0.6f, 0.15f),
        CapLandingKit.QueenHall => new Color(0.55f, 0.1f, 0.12f),
        _ => new Color(0.78f, 0.32f, 0.24f),
    };

    static int Homes(string file)
    {
        var rows = new List<string> { "# Who lives in each home", "", "Written by `dotnet run --project core/Islands -c Release -- cap-landing homes <this file>` from `CapHousehold.cs`.", "", "| Home | People | Their work, half done | Only theirs | Floors |", "|---|---|---|---|---|" };
        foreach (var b in CapLandingDrawn.Plan.buildings)
        {
            var r = CapLandingKit.Make(b);
            Console.WriteLine($"{b.household.name}: {b.kit}, {b.wide:0.0} by {b.deep:0.0} m, faces {Mathf.Repeat(Mathf.Atan2(b.front.x, b.front.y) * Mathf.Rad2Deg, 360f):0} degrees, {r.grown.Where(g => g.within).Sum(g => g.triangles.Count / 3)} triangles inside");
            foreach (var s in r.storeys) Console.WriteLine($"  {s.lo.y:0.0} m: {string.Join("; ", s.stands.Select(t => $"{t.what} {t.at.x:0.0},{t.at.z:0.0}"))}{(s.fire is { } f ? $"; fire {f.x:0.0},{f.y:0.0},{f.z:0.0}" : "")}{string.Concat(s.wanting.Select(w => "; WANTING " + w))}");
            if (CapHousehold.Of(b.household.name) is not { } who) continue;
            string children = who.children == 0 ? "" : who.children == 1 ? " and a child" : $" and {who.children} children";
            rows.Add($"| {b.household.name} | {who.grown}{children} | {CapThings.Work(who.work, false).name} | {who.own} | {r.storeys.Count} |");
        }
        if (file != null) System.IO.File.WriteAllText(file, string.Join("\n", rows) + "\n");
        return 0;
    }

    public static int Run(string[] args)
    {
        if (args.Length > 1 && args[1] == "homes") return Homes(args.Length > 2 ? args[2] : null);
        var p = CapLandingDrawn.Plan;
        if (args.Length > 1 && args[1] == "heights")
        {
            Console.WriteLine("z\\x  " + string.Join(" ", Enumerable.Range(14, 30).Select(i => $"{i * 10,4}")));
            for (int j = 41; j >= 8; j--) Console.WriteLine($"{j * 10,4}  " + string.Join(" ", Enumerable.Range(14, 30).Select(i => $"{CapLandingGround.HeightAt(i * 10f, j * 10f),4:0.0}")));
            foreach (var c in p.wild) Console.WriteLine($"wild cap at {c.at.x:0},{c.at.y:0}, reach {c.reach:0}, {c.high:0} m high");
            return 0;
        }
        foreach (var b in p.buildings) Console.WriteLine($"{b.household.name}: {b.kit}, {b.wide:0.0} by {b.deep:0.0} m at {b.at.x:0.0},{b.at.y:0.0}, floor {b.floor:0.0}");
        foreach (var w in p.ways.Where(w => w.kind != CapWay.Door)) Console.WriteLine($"{w.name}: {w.kind}, {w.half * 2f:0.0} m wide, {CapLanding.LengthOf(w.line):0} m, steepest 1 in {1f / Mathf.Max(0.001f, CapLanding.Steepest(p, w.line, out var at)):0.0} at {at}");
        for (float s = 0f; s < CapLanding.LengthOf(CapLanding.CrawlLine); s += 4f) Console.WriteLine($"the Crawl at {s:0} m: {CapLanding.At(CapLanding.CrawlLine, s, out _)}");
        foreach (var s in p.spans) Console.WriteLine($"bridge {s.from} to {s.to}: {(s.b - s.a).magnitude:0.0} m, {s.a.y:0.0} to {s.b.y:0.0} m up, 1 in {(s.b - s.a).magnitude / Mathf.Max(0.01f, Mathf.Abs(s.a.y - s.b.y)):0.0}");
        Console.WriteLine($"{p.buildings.Count} buildings, {p.stalls.Count} stalls, {p.caps.Count} caps, {p.wild.Count} wild caps");
        foreach (var f in CapLanding.Faults(p)) Console.WriteLine("FAULT " + f);
        if (args.Length > 1) Draw(p, args[1]);
        return 0;
    }

    static void Draw(CapLandingPlan p, string file)
    {
        int w = (int)(Wide / Step), h = (int)(Deep / Step);
        var pic = new Picture(w, h);
        var c = new Color[w * h];
        var bare = new CapLandingGround();
        for (int j = 0; j < h; j++)
            for (int i = 0; i < w; i++)
            {
                float x = FromX + i * Step, z = FromZ + j * Step, y = CapLandingGround.HeightAt(x, z);
                float dx = CapLandingGround.HeightAt(x + 1f, z) - CapLandingGround.HeightAt(x - 1f, z), dz = CapLandingGround.HeightAt(x, z + 1f) - CapLandingGround.HeightAt(x, z - 1f);
                float light = Mathf.Clamp(0.95f + 0.45f * (dz * 0.6f - dx * 0.5f), 0.45f, 1.3f) * (Mathf.Repeat(y, 2f) < 0.12f ? 0.85f : 1f);
                var col = y < 0f ? new Color(0.3f, 0.45f, 0.55f) : bare.Palette.Of(TestGrounds.LookAt(bare, x, z));
                c[j * w + i] = new Color(col.r * light, col.g * light, col.b * light);
            }
        void Paint(Func<float, float, bool> on, Color to, float a, float x0, float z0, float x1, float z1)
        {
            for (int j = Mathf.Max(0, (int)((z0 - FromZ) / Step)); j <= Mathf.Min(h - 1, (int)((z1 - FromZ) / Step)); j++)
                for (int i = Mathf.Max(0, (int)((x0 - FromX) / Step)); i <= Mathf.Min(w - 1, (int)((x1 - FromX) / Step)); i++)
                    if (on(FromX + i * Step, FromZ + j * Step)) c[j * w + i] = Color.Lerp(c[j * w + i], to, a);
        }
        void Line(Vector2[] line, float half, Color to, float a)
        {
            float x0 = line.Min(q => q.x) - half, x1 = line.Max(q => q.x) + half, z0 = line.Min(q => q.y) - half, z1 = line.Max(q => q.y) + half;
            Paint((x, z) => SettlementSums.Nearest(line, new Vector2(x, z), out _) < half, to, a, x0, z0, x1, z1);
        }
        var milk = new Color(0.8f, 0.86f, 0.8f);
        Line(CapLandingGround.Brook, 1.2f, milk, 0.9f);
        Paint((x, z) => Vector2.Distance(new Vector2(x, z), CapLandingGround.Pool) < 22f && CapLandingGround.HeightAt(x, z) < CapLandingGround.PoolLevel, milk, 0.9f, 150f, 230f, 220f, 300f);
        foreach (var o in p.ways) Line(o.line, o.half, WayColour(o.kind), 0.9f);
        foreach (var b in p.buildings)
        {
            Paint((x, z) => CapLanding.OffPlot(b, new Vector2(x, z)) < 0f, KindColour(b.kit), 0.95f, b.at.x - 12f, b.at.y - 12f, b.at.x + 12f, b.at.y + 12f);
            var d = CapLanding.DoorOf(b);
            Paint((x, z) => Vector2.Distance(new Vector2(x, z), d) < 0.6f, Color.white, 1f, d.x - 1f, d.y - 1f, d.x + 1f, d.y + 1f);
        }
        foreach (var k in p.caps.Concat(p.wild))
        {
            Paint((x, z) => { float d = Vector2.Distance(new Vector2(x, z), k.at + k.lean); return d < k.reach && d > k.reach - 0.5f; }, new Color(0.7f, 0.15f, 0.1f), 0.9f, k.at.x - 30f, k.at.y - 30f, k.at.x + 30f, k.at.y + 30f);
            Paint((x, z) => Vector2.Distance(new Vector2(x, z), k.at) < k.round, new Color(0.95f, 0.88f, 0.75f), 1f, k.at.x - 4f, k.at.y - 4f, k.at.x + 4f, k.at.y + 4f);
        }
        Paint((x, z) => Mathf.Abs(Vector2.Distance(new Vector2(x, z), p.QueenAt) - CapLandingKit.QueenReach) < 0.4f, new Color(0.5f, 0f, 0.1f), 0.9f, 270f, 250f, 370f, 350f);
        foreach (var s in p.spans) Line(new[] { new Vector2(s.a.x, s.a.z), new Vector2(s.b.x, s.b.z) }, 0.7f, new Color(0.25f, 0.13f, 0.05f), 0.9f);
        foreach (var (at, _) in p.stalls) Paint((x, z) => Vector2.Distance(new Vector2(x, z), at) < 1.2f, new Color(0.55f, 0.3f, 0.6f), 1f, at.x - 2f, at.y - 2f, at.x + 2f, at.y + 2f);
        for (int j = 0; j < h; j++)
            for (int i = 0; i < w; i++) pic.Set(i, h - 1 - j, c[j * w + i].r, c[j * w + i].g, c[j * w + i].b);
        pic.Save(file);
        Console.WriteLine(file);
    }
}
