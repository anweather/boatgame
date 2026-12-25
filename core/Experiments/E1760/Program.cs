// The sand bank and the spires (#1760): `e1760 bank <out folder> [seed]` draws the bed from straight above as plain water would show it; `e1760 tell <folder> [seed] [both]` writes what the page is given (both: the spires stacked of the one good rock too) and says what it measures.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

public static class E1760Program
{
    public static int Main(string[] args)
    {
        int seed = args.Length > 2 ? int.Parse(args[2]) : 1;
        Directory.CreateDirectory(args[1]);
        if (args[0] == "bank") Above(args[1], seed);
        if (args[0] == "tell") Tell(args[1], seed, args.Contains("both"));
        if (args[0] == "spires") Spires(args[1], seed);
        return 0;
    }

    static void Tell(string folder, int seed, bool both)
    {
        var bank = new SandBank(seed);
        var field = new SpireField(bank);
        Console.WriteLine($"the spires are cut, from beds {field.spires[0].spec.strata.Thinnest:0.0} to {field.spires[0].spec.strata.Thickest:0.0} m thick, tilted {field.spires[0].spec.strata.Tilt:0.0} degrees");
        var of = OneRock.Family();
        Console.WriteLine("the family of rocks is made");
        field.Fallen(of);
        Console.WriteLine($"{field.stones.Count} stones at their feet");
        var (high, looks, n, fine) = bank.Map();
        Console.WriteLine($"the bed, {n} x {n} heights every {SandBank.Step} m and what grows every {SandBank.FineStep} m: {n * n * 2 / 1e6:0.0} MB as half floats, {looks.Length / 1e6:0.0} MB of looks");
        var halves = new byte[n * n * 2];
        for (int k = 0; k < high.Length; k++) BitConverter.TryWriteBytes(halves.AsSpan(k * 2), (Half)high[k]);
        File.WriteAllBytes(Path.Combine(folder, "bed.bin"), halves);
        File.WriteAllBytes(Path.Combine(folder, "looks.bin"), looks);
        var (off, wide, lo, step) = field.Waterline(of);
        File.WriteAllBytes(Path.Combine(folder, "off.bin"), off);
        Console.WriteLine("the water's distance from stone is known");
        var spires = Told.Spires(folder, field, of, both);
        Console.WriteLine("the spires are drawn at three finenesses");
        int scrub = Told.Scrub(folder, field);
        Console.WriteLine($"{scrub} bushes");
        var boats = Told.Boats(folder);
        float raft = Told.RaftDraft(out _), ship = ShipPlan.Draft;
        Console.WriteLine($"the raft draws {raft:0.00} m, the ship {ship:0.00} m; islands are laid out for a ship drawing {ShipAccess.Draft:0.0} m");
        int on = 0;
        float shallow = 1e9f, deep = 0f;
        var share = new int[5];
        for (int j = 0; j < n; j += 2)
            for (int i = 0; i < n; i += 2)
            {
                if (!bank.OnBank(new Vector2(i * SandBank.Step - SandBank.Half, j * SandBank.Step - SandBank.Half))) continue;
                float d = -high[j * n + i];
                on++;
                shallow = Mathf.Min(shallow, d);
                deep = Mathf.Max(deep, d);
                share[d < -SandBank.Tide ? 0 : d < 1f ? 1 : d < 3f ? 2 : d < 8f ? 3 : 4]++;
            }
        Console.WriteLine($"the bank: {on * 64f / 1e6:0.00} km2, {shallow:0.0} to {deep:0.0} m; dry even at high water {100f * share[0] / on:0.0}%, under 1 m {100f * share[1] / on:0}%, 1 to 3 m {100f * share[2] / on:0}%, 3 to 8 m {100f * share[3] / on:0}%, deeper {100f * share[4] / on:0}%");
        foreach (var (who, draws) in new[] { ("raft", raft), ("ship", ship), ("ship as islands are laid out for", ShipAccess.Draft) })
            foreach (var (when, water) in new[] { ("low", -SandBank.Tide), ("high", SandBank.Tide) })
            {
                var (enough, reached, through) = Crossed.By(bank, high, n, draws + 0.3f, water);
                Console.WriteLine($"{who}, {when} water, 0.3 m under it: {100f * enough:0}% deep enough, {100f * reached:0}% reached from the open sea, the great channel right through: {through}");
            }
        var arch = field.spires.First(s => s.spec.shape == SpireShape.Arch);
        Told.Write(folder, new { bed = new { n, step = SandBank.Step, half = SandBank.Half, fine }, tide = SandBank.Tide, off = new { n = wide, x = lo.x, z = lo.y, step }, spires, steps = Told.Steps, scrub, boats, draws = new { raft, ship }, middle = new[] { field.middle.x, field.middle.y }, each = field.spires.Select(s => new { shape = s.spec.shape.ToString(), x = s.spec.at.x, z = s.spec.at.y, s.spec.high, s.spec.round }), arch = new { x = arch.HoleAt.x, z = arch.HoleAt.y, way = new[] { arch.HoleWay.x, arch.HoleWay.y } }, channel = bank.channels[0].line.Select(p => new[] { p.x, p.y }) });
    }

    static void Spires(string folder, int seed)
    {
        var field = new SpireField(new SandBank(seed));
        System.Threading.Tasks.Parallel.For(0, field.spires.Count, new() { MaxDegreeOfParallelism = 4 }, k =>
        {
            var s = field.spires[k];
            var skin = s.Drawn(0.9f);
            var rays = new Rays(skin.at, skin.tris, new List<int>(new int[skin.Triangles]));
            float far = 40f + 1.9f * s.spec.high, a = 0.7f + k;
            new Picture { eye = new Vector3(far * Mathf.Sin(a), 10f, far * Mathf.Cos(a)), look = new Vector3(0f, s.spec.high * 0.46f, 0f), lens = 34f, wide = 420, high = 560, each = 1, skies = 3, sunHigh = 38f, sunFrom = a * Mathf.Rad2Deg + 65f, paint = (_, _, _, _) => new Glow(0.3f, 0.3f, 0.3f) }.Draw(rays, Path.Combine(folder, $"spire-{k}.png"));
            Console.WriteLine($"{k} {s.spec.shape} {s.spec.high:0} m, {s.falls.Count} breaks, {skin.Triangles} triangles {skin.at.Count} corners");
        });
    }

    static void Above(string folder, int seed)
    {
        var bank = new SandBank(seed);
        var (high, looks, n, fine) = bank.Map();
        Console.WriteLine($"{bank.heads.Count} coral heads");
        using var f = File.Create(Path.Combine(folder, $"bank-{seed}.ppm"));
        f.Write(System.Text.Encoding.ASCII.GetBytes($"P6 {n - 1} {n - 1} 255\n"));
        for (int j = n - 2; j >= 0; j--)
            for (int i = 0; i < n - 1; i++)
            {
                float d = Mathf.Max(0f, -high[j * n + i]), g = looks[(j * 2 * fine + i * 2) * 2] / 255f, c = looks[(j * 2 * fine + i * 2) * 2 + 1] / 255f;
                var bed = Vector3.Lerp(Vector3.Lerp(new Vector3(0.78f, 0.74f, 0.64f), new Vector3(0.06f, 0.09f, 0.035f), g), new Vector3(0.12f, 0.09f, 0.05f), c);
                foreach (var (sand, open, k) in new[] { (bed.x, 0.006f, 0.315f), (bed.y, 0.09f, 0.043f), (bed.z, 0.17f, 0.0225f) }) f.WriteByte((byte)(255f * Mathf.Pow(Mathf.Clamp01(Mathf.Lerp(open, sand, Mathf.Exp(-k * 2.1f * d))), 0.4545f)));
            }
    }
}
