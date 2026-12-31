// The valley isle's worn mountains (#1770, -worn-valley) worked out alone, in seconds: their heights before and after as raw floats, for the pictures and the measures of worn.py. dotnet run --project core/Experiments/E1770 -c Release -- worn-valley <folder> [name=value ...]
using System;
using System.IO;
using System.Linq;
using UnityEngine;

public static class WornValleyTried
{
    public static void Keep(string folder)
    {
        var before = IsleFileGround.Read(folder).Eased(true);
        var packed = WornKept.Pack(before, WornValley.Of(before, ValleyIsleDress.Of(before).places.Select(p => p.at).ToList()));
        File.WriteAllBytes(Path.Combine(folder, WornKept.Name), packed);
        Console.WriteLine($"{WornKept.Name}: {packed.Length / 1024} KB");
    }

    public static void KeepRock(string folder)
    {
        var (cliffs, asked, _) = Rock(folder, null);
        cliffs.LookAgain();
        var packed = WornRockKept.Pack(cliffs.Worked(), cliffs.heights, asked.kept.Count);
        File.WriteAllBytes(Path.Combine(folder, WornRockKept.Name), packed);
        Console.WriteLine($"{WornRockKept.Name}: {packed.Length / 1024} KB");
    }

    public static (BrokenCliffs cliffs, CliffsAsked asked, IslandPlan plan) Rock(string folder, Vector4[] choked, ValleyRock rock = ValleyRock.Broken)
    {
        var world = new IslandWorld();
        ValleyIsleDress.HandIn(world, folder, true, true, rock);
        var plan = world.Valley(1);
        int n = plan.GridPoints(out float step);
        var heights = new float[n * n];
        GridRows.Each(n, j =>
        {
            for (int i = 0; i < n; i++) heights[j * n + i] = plan.made.Shape(new Vector2(i * step - plan.half, j * step - plan.half), out _, out _, out _);
        });
        var asked = WornValleyCliffs.For(plan, new(), new(), heights, n, step);
        return (new BrokenCliffs(heights, n, step, plan.half, asked.seed, WallSets.Of(Path.Combine(folder, "../Cliffs"), asked.rock), asked.kept, default, asked.page, asked.wet, null, asked.leaves, closes: asked.closes, rounds: choked ?? asked.choked, aslant: asked.aslant), asked, plan);
    }

    public static void Run(string folder, string[] more)
    {
        var dress = ValleyIsleDress.Of(IsleFileGround.Read("unity/Assets/StreamingAssets/ValleyIsle").Eased(true));
        var eased = IsleFileGround.Read("unity/Assets/StreamingAssets/ValleyIsle").Eased(true);
        double began = Program.Spent();
        var v = new WornValley(eased, dress.places.Select(p => p.at).ToList(), a =>
        {
            foreach (var one in more.Where(m => char.IsLower(m[0])).Select(m => m.Split('='))) typeof(AgesAsked).GetField(one[0]).SetValue(a, int.Parse(one[1]));
        });
        Console.WriteLine($"worn in {(Program.Spent() - began) / 1000.0:0.00} s of work; {v.wide} wide; peak {eased.Peak:0.0} to {v.ground.Peak:0.0} m; worn share {100.0 * v.share.Count(s => s > 0.5f) / v.share.Count(_ => true):0.0}% of the square");
        foreach (var s in v.summits) Console.WriteLine($"summit {s.x:0},{s.y:0}: {eased.HeightAt(s):0.0} to {v.ground.HeightAt(s):0.0} m");
        void Put(string name, float[] f)
        {
            var b = new byte[f.Length * 4];
            Buffer.BlockCopy(f, 0, b, 0, b.Length);
            File.WriteAllBytes(Path.Combine(folder, name + ".f32"), b);
        }
        Put("was", eased.Metres());
        Put("now", v.ground.Metres());
        Put("share", v.share);
        Put("form", v.form);
        Put("scree", v.scree);
        Put("ages", v.ages.ground.Select(g => g / 65536f).ToArray());
        File.WriteAllBytes(Path.Combine(folder, "looks.u8"), Enumerable.Range(0, eased.w * eased.h).Select(k => (byte)v.ground.LookOf(k % eased.w, k / eased.w)).ToArray());
    }
}
