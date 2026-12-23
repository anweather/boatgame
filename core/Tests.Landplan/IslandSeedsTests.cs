// The islands of seeds 1 to 20 as one fingerprint each (R30): the plan's own islands (home, the wreck cay, the forest island, the squares round home and what Near hands out), home's and the wreck cay's ground, rocks, beach plants and inland plants, the island maker's layout, and with the made islands installed the islands Near hands out round home with their ground; the same seed always makes the same bytes, whoever holds the islands' world. Retaken for the Evening Door (#1625), which takes islands near it away: 1, 2, 3, 8, 11, 12, 13, 15, 16, 17, 19, 20; the other seeds' are as they were.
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
        "94e6a140927133af",
        "ac7a50a7572b63f4",
        "15b9725689b99ef5",
        "da5c10d2079dc03e",
        "ffcc4936339c459c",
        "57efe7c2d9ab736e",
        "a00354fe1411520f",
        "23bfa8e38c5e2cf2",
        "ab8bc27d763f5452",
        "837a7ac2aa5127fa",
        "f2273a76db72b183",
        "dda3e4b3810479cf",
        "83bd8b77cd0c7d97",
        "ce0d7bcd4f2a91de",
        "a43036831d2f63bd",
        "72936bb4d3e4c7ec",
        "8d6546dc4410fe15",
        "9bcb233de077a6b4",
        "881771897aaf4ea5",
        "98a3955655621977"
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
                if (field.FieldType.IsInterface) continue;
                Object(field.GetValue(o));
            }
        }

        public string Said() => Convert.ToHexString(hash.GetHashAndReset()).Substring(0, 16).ToLowerInvariant();
    }
}
