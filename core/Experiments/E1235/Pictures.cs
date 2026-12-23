// Experiment #1235's pictures: each mouth from above, today beside shaped, and from the boat's eye 300 m off, the middle of the 1280 by 720 picture cut out and drawn four times as large.
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

public static class Pictures
{
    const int Tile = 300, CropWide = 240, CropHigh = 60, Larger = 4, Gap = 6;

    static Color Of(IslandGround ground, float h) => ground switch
    {
        IslandGround.Beach => new Color(0.93f, 0.87f, 0.65f),
        IslandGround.River or IslandGround.Lake => new Color(0.25f, 0.5f, 0.6f),
        IslandGround.Cliff => new Color(0.5f, 0.47f, 0.43f),
        IslandGround.Road => new Color(0.6f, 0.5f, 0.38f),
        IslandGround.Reef => new Color(0.75f, 0.68f, 0.6f),
        _ when h <= 0f => Color.Lerp(new Color(0.45f, 0.8f, 0.8f), new Color(0.06f, 0.28f, 0.48f), Mathf.Clamp01(-h / 8f)),
        _ => Color.Lerp(new Color(0.27f, 0.45f, 0.2f), new Color(0.4f, 0.52f, 0.33f), Mathf.Clamp01(h / 80f)),
    };

    static Color Flat(IslandGround ground, float h) => h <= 0f && ground != IslandGround.River ? BakedGround.Sea : Of(ground, h);

    public static float Today(IslandShape shape, Vector2 p, out Color c, out int mark)
    {
        float h = shape.Height(p);
        c = Flat(h < 0f ? IslandGround.Deep : shape.GroundAt(p), h);
        mark = 0;
        return h;
    }

    public static float Shaped(MouthTrial t, Vector2 p, out Color c, out int mark)
    {
        float was = t.shape.Height(p), h = t.Height(p, was, out var laid);
        var ground = h < 0f ? IslandGround.Deep : laid ?? t.GroundAt(p);
        c = Flat(ground, h);
        mark = h <= 0f || !t.Touches(p) || laid == null ? 0 : ground == IslandGround.River ? 2 : laid == IslandGround.Beach && h > was ? 1 : 0;
        return h;
    }

    public static void Draw(string folder, List<(int world, IslandShape shape, MouthTrial trial)> all)
    {
        var spits = all.Where(a => a.trial.kind == MouthKind.Spit).GroupBy(a => a.world).Select(g => g.First()).Take(10).ToList();
        var fans = all.Where(a => a.trial.kind == MouthKind.Fan).GroupBy(a => a.world).Select(g => g.First()).OrderBy(a => spits.Any(s => s.world == a.world)).Take(5).ToList();
        var names = new StringWriter();
        Above(folder, "above-spits-1.png", spits.Take(5).ToList(), names);
        Above(folder, "above-spits-2.png", spits.Skip(5).ToList(), names);
        Above(folder, "above-fans.png", fans, names);
        foreach (var (name, up) in new[] { ("raft", 1.9f), ("ship", 3.9f), ("nest", 14.9f) }) Eye(folder, $"eye-300m-{name}.png", spits.Take(5).ToList(), up, 300f, names);
        Eye(folder, "eye-150m-ship.png", spits.Take(5).ToList(), 3.9f, 150f, names);
        Eye(folder, "eye-75m-ship.png", spits.Take(5).ToList(), 3.9f, 75f, names);
        File.WriteAllText(Path.Combine(folder, "pictures.txt"), names.ToString().Replace("\r\n", "\n"));
    }

    static void Above(string folder, string name, List<(int world, IslandShape shape, MouthTrial trial)> rows, StringWriter names)
    {
        if (rows.Count == 0) return;
        const float half = 50f;
        var pic = new Picture(rows.Count * (Tile + Gap), 2 * Tile + Gap);
        for (int k = 0; k < rows.Count; k++)
        {
            var (world, shape, t) = rows[k];
            names.WriteLine($"{name}, column {k + 1}: world {world}, {shape.recipe.biome.id}, {half * 2f:0} m across, north up, the wind's way the white line; today above, shaped below");
            for (int y = 0; y < Tile; y++)
                for (int x = 0; x < Tile; x++)
                {
                    var p = t.mouth + new Vector2((x + 0.5f) / Tile * 2f - 1f, 1f - (y + 0.5f) / Tile * 2f) * half;
                    float h = shape.Height(p), g = t.Height(p);
                    var a = Of(shape.GroundAt(p), h) * Light(shape.Height, p, h);
                    var b = Of(t.GroundAt(p), g) * Light(t.Height, p, g);
                    pic.Set(k * (Tile + Gap) + x, y, a.r, a.g, a.b);
                    pic.Set(k * (Tile + Gap) + x, Tile + Gap + y, b.r, b.g, b.b);
                }
            for (int s = 0; s <= 40; s++)
                for (int row = 0; row < 2; row++) pic.Dot(k * (Tile + Gap) + 40 + (int)(t.wind.x * (s - 20)), row * (Tile + Gap) + 40 - (int)(t.wind.y * (s - 20)), s > 32 ? 3 : 1, 1f, 1f, 1f);
        }
        pic.Save(Path.Combine(folder, name));
    }

    static float Light(System.Func<Vector2, float> height, Vector2 p, float h)
    {
        if (h <= 0f) return 1f;
        float gx = height(p + new Vector2(1f, 0f)) - h, gy = height(p + new Vector2(0f, 1f)) - h;
        return Mathf.Clamp(1f + (gx - gy) * 0.8f, 0.6f, 1.25f);
    }

    static void Eye(string folder, string name, List<(int world, IslandShape shape, MouthTrial trial)> rows, float up, float off, StringWriter names)
    {
        if (rows.Count == 0) return;
        var pic = new Picture(2 * CropWide * Larger + Gap, rows.Count * (CropHigh * Larger + Gap));
        for (int k = 0; k < rows.Count; k++)
        {
            var (world, shape, t) = rows[k];
            names.WriteLine($"{name}, row {k + 1}: world {world}, {shape.recipe.biome.id}, from {off:0} m off the mouth and {up:0.0} m up, {CropWide} by {CropHigh} pixels of the 1280 by 720 picture, four times as large; today on the left, shaped on the right");
            var today = new BakedGround((Vector2 p, out Color c, out int m) => Today(shape, p, out c, out m), t.mouth, 1f);
            var shaped = new BakedGround((Vector2 p, out Color c, out int m) => Shaped(t, p, out c, out m), t.mouth, 1f, today);
            for (int side = 0; side < 2; side++)
            {
                var eye = new BoatEye(t.mouth + t.seaward * off, t.mouth, up, 0f, CropWide * 0.5f * off / BoatEye.Focal);
                eye.See(side == 0 ? today : shaped, 250f);
                int low = BoatEye.High / 2 + (int)(up / off * BoatEye.Focal) + 12;
                for (int y = 0; y < CropHigh * Larger; y++)
                    for (int x = 0; x < CropWide * Larger; x++)
                    {
                        int at = (low - CropHigh + y / Larger) * BoatEye.Wide + BoatEye.Wide / 2 - CropWide / 2 + x / Larger;
                        pic.Set(side * (CropWide * Larger + Gap) + x, k * (CropHigh * Larger + Gap) + y, eye.r[at], eye.g[at], eye.b[at]);
                    }
            }
        }
        pic.Save(Path.Combine(folder, name));
    }
}
