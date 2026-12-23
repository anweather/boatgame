// The bone city's landing quarter's plan drawn without the Editor: from above on its own ground's hillshade, north up, its levels, ways by their kind, gardens and yards, every building by its kind with a white dot at its door; and its buildings printed; bone-landing <plan png> [houses tsv].
using System;
using UnityEngine;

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
