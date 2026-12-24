// What the page may ask, one question a method, the same on the page (Program) and in the maker and its tests: a world begun, an island made, its rockfalls, the sea still and at a moment, a passage.
using System;
using System.Collections.Generic;
using UnityEngine;

public static class Asked
{
    static WorldHeld world;
    static readonly Dictionary<int, PassageTold.Ground> grounds = new();
    static readonly Func<float, float, float>[] madeGood = new Func<float, float, float>[2];
    static PassageTold passages;
    static IsleTold last;

    public static void File(string name, byte[] bytes)
    {
        if (name.EndsWith(".walls")) RockfallTold.Walls(name.Substring(0, name.Length - 6), bytes);
        else if (name == "valley.ground") WorldHeld.ValleyGround = ThinGround.Read(bytes);
        else if (name == "door.ground") WorldHeld.DoorGround = ThinGround.Read(bytes);
        else if (name == "raft-speeds.txt") madeGood[0] = PassageTold.MadeGood(System.Text.Encoding.UTF8.GetString(bytes), "as built");
        else if (name == "ship-speeds.txt") madeGood[1] = PassageTold.MadeGood(System.Text.Encoding.UTF8.GetString(bytes), "the ship");
        else throw new ArgumentException($"nothing takes the file {name}");
    }

    public static string Begin(int seed)
    {
        world = new WorldHeld(seed);
        grounds.Clear();
        passages = new PassageTold(world, grounds, madeGood);
        return world.Told();
    }

    public static string Island(int key, int day, int most)
    {
        last = IsleTold.Of(world, key, day, most);
        return last.told;
    }

    public static IslePicture Made => last.picture;

    public static byte[] Picture() => last.picture.rgba;

    public static byte[] Heights() => last.picture.HeightBytes();

    public static void Ground(int key, float reach, int n, byte[] heights)
    {
        var g = new PassageTold.Ground { centre = CentreOf(key), reach = reach, n = n, heights = new short[n * n] };
        Buffer.BlockCopy(heights, 0, g.heights, 0, heights.Length);
        grounds[key] = g;
    }

    static Vector2 CentreOf(int key)
    {
        if (world.byKey.TryGetValue(key, out var p)) return p.centre;
        foreach (var (k, _, plan) in world.Handed())
            if (k == key) return plan.centre;
        throw new ArgumentException($"world {world.seed} has no island {key}");
    }

    public static string Rockfall(int key) => RockfallTold.Of(world, key);

    public static string Still() => SeaTold.Still(world);

    public static string Creatures() => SeaTold.Creatures(world);

    public static string Winds(double at) => SeaTold.Winds(world, at);

    public static string Day(double at) => SeaTold.Day(world, at);

    static Vector2[] Points(double[] xz)
    {
        var points = new Vector2[xz.Length / 2];
        for (int k = 0; k < points.Length; k++) points[k] = new Vector2((float)xz[k * 2], (float)xz[k * 2 + 1]);
        return points;
    }

    public static int[] Wants(double[] xz) => passages.Wants(Points(xz));

    public static string Passage(double[] xz, int boat, double depart) => passages.Told(Points(xz), boat, depart);
}
