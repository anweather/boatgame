using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The cap landing's plan drawn from above with no Unity and checked in words: `cap-landing <plan png>` lays the hand-shaped ground's hillshade, the brook and pool, every way by its kind, every building with its door, the great caps' reach, the bridges and the stalls, and prints the buildings, the ways with their steepest grade and what stands where it should not.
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

    public static List<string> Faults(CapLandingPlan p)
    {
        var said = new List<string>();
        for (int i = 0; i < p.buildings.Count; i++)
            for (int k = i + 1; k < p.buildings.Count; k++)
            {
                var b = p.buildings[k];
                for (int c = 0; c < 24; c++)
                {
                    float a = 2f * Mathf.PI * c / 24f, x = Mathf.Cos(a), z = Mathf.Sin(a);
                    float reach = b.kit == CapLandingKit.QueenHall ? b.wide * 0.5f : Mathf.Pow(Mathf.Pow(Mathf.Abs(x) / (b.wide * 0.5f - 0.4f), 3f) + Mathf.Pow(Mathf.Abs(z) / (b.deep * 0.5f - 0.4f), 3f), -1f / 3f);
                    if (CapLanding.OffPlot(p.buildings[i], b.at + b.Across * (x * reach) + b.front * (z * reach)) >= 0f) continue;
                    said.Add($"{p.buildings[i].household.name} and {b.household.name} overlap");
                    break;
                }
            }
        foreach (var w in p.ways)
        {
            float length = CapLanding.LengthOf(w.line);
            foreach (var b in p.buildings)
            {
                if (w.kind == CapWay.Door && w.name == $"{b.household.name}'s path") continue;
                float worst = 9f;
                for (float s = 0f; s <= length; s += 0.4f) worst = Mathf.Min(worst, CapLanding.OffPlot(b, CapLanding.At(w.line, s, out _)) - w.half);
                if (worst < 0f) said.Add($"{b.household.name} stands {-worst:0.0} m into {w.name}");
            }
            foreach (var c in p.caps.Concat(p.wild))
                for (float s = 0f; s <= length; s += 0.4f)
                    if (Vector2.Distance(CapLanding.At(w.line, s, out _), c.at) < c.round * 1.25f + w.half)
                    {
                        said.Add($"{c.name}'s stem stands in {w.name}");
                        break;
                    }
        }
        foreach (var b in p.buildings)
            foreach (var c in p.caps.Concat(p.wild))
                if (CapLanding.OffPlot(b, c.at) < c.round * 1.2f) said.Add($"{b.household.name} stands against {c.name}'s stem");
        return said.Distinct().ToList();
    }

    public static float Steepest(Vector2[] line, out Vector2 where)
    {
        float worst = 0f, length = CapLanding.LengthOf(line);
        where = line[0];
        for (float s = 0f; s + 2f <= length; s += 1f)
        {
            var a = CapLanding.At(line, s, out _);
            var b = CapLanding.At(line, s + 2f, out _);
            float g = Mathf.Abs(CapLandingGround.HeightAt(a.x, a.y) - CapLandingGround.HeightAt(b.x, b.y)) / 2f;
            if (g > worst) (worst, where) = (g, a);
        }
        return worst;
    }

    public static int Run(string[] args)
    {
        var p = CapLanding.Plan;
        foreach (var b in p.buildings) Console.WriteLine($"{b.household.name}: {b.kit}, {b.wide:0.0} by {b.deep:0.0} m at {b.at.x:0.0},{b.at.y:0.0}, floor {b.floor:0.0}");
        foreach (var w in p.ways.Where(w => w.kind != CapWay.Door)) Console.WriteLine($"{w.name}: {w.kind}, {w.half * 2f:0.0} m wide, {CapLanding.LengthOf(w.line):0} m, steepest 1 in {1f / Mathf.Max(0.001f, Steepest(w.line, out var at)):0.0} at {at}");
        for (float s = 0f; s < CapLanding.LengthOf(CapLanding.CrawlLine); s += 4f) Console.WriteLine($"the Crawl at {s:0} m: {CapLanding.At(CapLanding.CrawlLine, s, out _)}");
        foreach (var s in p.spans) Console.WriteLine($"bridge {s.from} to {s.to}: {(s.b - s.a).magnitude:0.0} m, {s.a.y:0.0} to {s.b.y:0.0} m up, 1 in {(s.b - s.a).magnitude / Mathf.Max(0.01f, Mathf.Abs(s.a.y - s.b.y)):0.0}");
        Console.WriteLine($"{p.buildings.Count} buildings, {p.stalls.Count} stalls, {p.caps.Count} caps, {p.wild.Count} wild caps");
        foreach (var f in Faults(p)) Console.WriteLine("FAULT " + f);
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
        Paint((x, z) => Mathf.Abs(Vector2.Distance(new Vector2(x, z), CapLanding.QueenAt) - CapLandingKit.QueenReach) < 0.4f, new Color(0.5f, 0f, 0.1f), 0.9f, 270f, 250f, 370f, 350f);
        foreach (var s in p.spans) Line(new[] { new Vector2(s.a.x, s.a.z), new Vector2(s.b.x, s.b.z) }, 0.7f, new Color(0.25f, 0.13f, 0.05f), 0.9f);
        foreach (var (at, _) in p.stalls) Paint((x, z) => Vector2.Distance(new Vector2(x, z), at) < 1.2f, new Color(0.55f, 0.3f, 0.6f), 1f, at.x - 2f, at.y - 2f, at.x + 2f, at.y + 2f);
        for (int j = 0; j < h; j++)
            for (int i = 0; i < w; i++) pic.Set(i, h - 1 - j, c[j * w + i].r, c[j * w + i].g, c[j * w + i].b);
        pic.Save(file);
        Console.WriteLine(file);
    }
}
