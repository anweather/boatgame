// The islands of seeds 1 to 20 as one fingerprint each (R30): the plan's own islands (home, the wreck cay, the forest island, the squares round home and what Near hands out), home's and the wreck cay's ground, rocks, beach plants and inland plants, the island maker's layout, and with the made islands installed the islands Near hands out round home with their ground; the same seed always makes the same bytes, whoever holds the islands' world. Retaken for the Evening Door (#1625), which takes islands near it away: 1, 2, 3, 8, 11, 12, 13, 15, 16, 17, 19, 20; the other seeds' are as they were. All retaken for the shore's grass standing in companies (#1709, BeachPlants.Company); nothing else in them moved. Seeds 4 and 9 retaken for the cities joined (#1794): they alone have a great city within 8 km of home, and briefs 495, 502 and 503 changed how one is laid. A field a plan got later (Later) counts only where it holds something, so an island without it keeps its print. What a plan only tells of itself again (Told: woodsAfar, its biome, seed and weather as its far shape wants them) is no part of its print.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Security.Cryptography;
using NUnit.Framework;
using UnityEngine;

[NonParallelizable, Property("Alone", "puts the made islands in place of the hand-made ones (IslandPlan.Source), which every island fixture reads")]
public class IslandSeedsTests
{
    static readonly string[] Kept =
    {
        "",
        "626d05a5a366fbd5",
        "7ed41986a12e0a2c",
        "dbcdbea54d3ddc8e",
        "acfe0270ba615ce2",
        "34e01856f3775266",
        "0e38bc400ba7145e",
        "ee01d30e53bf98c0",
        "fd750f036460cb4c",
        "7e837ce65e15f713",
        "011f42c02ba5b982",
        "2a4585f2c95b50b8",
        "42cdf6bacfa71526",
        "89006b201ef98323",
        "1a10f9f035d6d92d",
        "b28319b3085470e0",
        "e4ab48d06f31bc41",
        "a44fec1a3be2736c",
        "f1504792214f2460",
        "732c7f690783a919",
        "8d47e307246d4519"
    };

    public static string KeptPrint(int seed) => Kept[seed];

    [Test]
    public void SeedOneMakesTheKeptIslands() => Check(1);

    [Test, Category("Long")]
    public void SeedsOneToTwentyMakeTheKeptIslands()
    {
        var said = new List<string>();
        for (int seed = 1; seed <= 20; seed++) said.Add(Check(seed, false));
        TestContext.Out?.WriteLine(string.Join(Environment.NewLine, said));
        for (int seed = 1; seed <= 20; seed++) Assert.AreEqual(Kept[seed], said[seed - 1].Split(' ')[1], "seed " + seed);
    }

    static string Check(int seed, bool assert = true)
    {
        string print = Print(seed);
        string line = seed + " " + print;
        TestContext.Out?.WriteLine(line);
        if (assert) Assert.AreEqual(Kept[seed], print, "seed " + seed);
        return line;
    }

    [Test]
    public void TheStaticsAskTheCurrentWorld()
    {
        var world = IslandWorld.Current;
        Assert.AreSame(world.Home(1), IslandPlan.Home(1));
        Assert.AreSame(world.Wreck(1), IslandPlan.Wreck(1));
        Assert.AreSame(world.Forest(1), IslandPlan.Forest(1));
        Assert.AreSame(world.For(1, 0, 0), IslandPlan.For(1, 0, 0));
        int changes = world.Changes;
        IslandPlan.Changed();
        Assert.AreEqual(changes + 1, world.Changes);
        var made = MadeIslands.Use();
        try
        {
            Assert.AreSame(made, world.Source);
            Assert.AreSame(world, made.InWorld);
        }
        finally
        {
            MadeIslands.Stop();
        }
        Assert.IsNull(IslandPlan.Source);
    }

    public static string PrintOf(IslandPlan plan)
    {
        var d = new Digest();
        d.Object(plan);
        return d.Said();
    }

    public static string Print(int seed) => Print(IslandWorld.Current, seed);

    public static string Print(IslandWorld world, int seed)
    {
        var d = new Digest();
        d.Object(world.Home(seed));
        d.Object(world.Wreck(seed));
        d.Object(world.Forest(seed));
        for (int j = -2; j <= 2; j++)
            for (int i = -2; i <= 2; i++) d.Object(world.For(seed, i, j));
        var near = new List<IslandPlan>();
        world.Near(seed, world.Home(seed).DockHead, 20000f, near);
        foreach (var p in near) d.Object(p);
        foreach (var p in new[] { world.Home(seed), world.Wreck(seed) }) Ground(d, world.Options, seed, p);
        var avoid = world.HandMade(seed);
        foreach (var p in IslandLayout.All(seed, avoid))
        {
            d.Int(p.key); d.Int(p.i); d.Int(p.j); d.Int(p.k); d.Object(p.centre); d.Int((int)p.sea); d.Int(p.recipe.seed);
        }
        Made(d, world, seed);
        return d.Said();
    }

    static void Ground(Digest d, IslandOptions options, int seed, IslandPlan p)
    {
        var heights = BeachPlants.Heights(p, out int n, out float step);
        d.Object(heights);
        var rocks = IslandRocks.Build(options, p, heights, n, step, null);
        d.Object(rocks.rocks);
        d.Object(rocks.verts);
        var beach = BeachPlants.Build(options, p, heights, n, step, null);
        d.Object(beach);
        var layers = GroundLayers.Make(heights, n, step, p.half, GroundLayers.WeatherFrom(seed), p.seed);
        d.Object(layers.rgba);
        d.Object(InlandPlants.Build(options, p, heights, n, step, layers, null, beach, null));
    }

    static void Made(Digest d, IslandWorld world, int seed)
    {
        MadeIslands.Use(world);
        try
        {
            var near = new List<IslandPlan>();
            world.Near(seed, world.Home(seed).DockHead, 7000f, near);
            foreach (var p in near)
            {
                d.Object(p);
                if (p.made == null) continue;
                for (int j = -8; j <= 8; j++)
                    for (int i = -8; i <= 8; i++) d.Float(p.Height(p.centre + new Vector2(i, j) * (p.half / 8f)));
            }
        }
        finally
        {
            MadeIslands.Stop(world);
        }
    }

    sealed class Digest
    {
        readonly IncrementalHash hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        readonly byte[] four = new byte[4];
        static readonly HashSet<string> Later = new() { "spared", "cityGround", "streetsByTheMetre", "living", "taken", "rockAfar" };
        static readonly HashSet<string> Told = new() { "round", "woodsAfar" };
        readonly HashSet<object> seen = new(ReferenceEqualityComparer.Instance);

        public void Int(int v)
        {
            BitConverter.TryWriteBytes(four, v);
            hash.AppendData(four);
        }

        public void Float(float v) => Int(BitConverter.SingleToInt32Bits(v));

        public void Object(object o)
        {
            switch (o)
            {
                case null: Int(-1); return;
                case float f: Float(f); return;
                case int i: Int(i); return;
                case bool b: Int(b ? 1 : 0); return;
                case Enum e: Int(Convert.ToInt32(e)); return;
                case byte[] bytes: Int(bytes.Length); hash.AppendData(bytes); return;
                case string s: var text = System.Text.Encoding.UTF8.GetBytes(s); Int(text.Length); hash.AppendData(text); return;
                case Delegate: return;
            }
            var type = o.GetType();
            if (!type.IsValueType && !seen.Add(o)) { Int(-2); return; }
            if (o is IEnumerable list)
            {
                int count = 0;
                foreach (var x in list) { Object(x); count++; }
                Int(count);
                return;
            }
            if (type.Namespace != null && type.Namespace.StartsWith("System")) return;
            foreach (var field in type.GetFields(BindingFlags.Public | BindingFlags.Instance))
            {
                if (field.FieldType.IsInterface || Told.Contains(field.Name)) continue;
                var held = field.GetValue(o);
                if (Later.Contains(field.Name) && (held is null or false)) continue;
                Object(held);
            }
        }

        public string Said() => Convert.ToHexString(hash.GetHashAndReset()).Substring(0, 16).ToLowerInvariant();
    }
}
