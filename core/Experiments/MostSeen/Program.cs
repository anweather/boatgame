// What a crew looks at in its first ten hours (brief 145): `watch <folder> <seed>` plays the five kinds of crew on one seed and writes a line a minute, what is before their eyes by the three guesses (Watch), to <folder>/<seed>.tsv; `looks <folder> <seed> <crew number> <minute> ...` draws the looks of those minutes as pictures (binary .ppm, a flat colour a thing), to check the eyes by eye.
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using UnityEngine;

public static class Program
{
    public static int Main(string[] args)
    {
        CultureInfo.DefaultThreadCurrentCulture = CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        Goods.Of(ShipPrice.Timber);
        IslandWorld.Current.GrowHome(true);
        int seed = int.Parse(args[2]);
        Directory.CreateDirectory(args[1]);
        var whole = WholeWorld.Of(seed);
        var grounds = Lands(seed, whole);
        var sky = new EveningWeather(seed, PaceSettings.Default);
        if (args[0] == "looks")
        {
            var crew = WatchedCrew.All[int.Parse(args[3])];
            var asked = args.Skip(4).Select(int.Parse).ToHashSet();
            var watch = new Watch(seed, whole, WatchedCrew.TenHours(crew.Played(whole, sky, sky)), crew.players, grounds, sky);
            watch.Shown = (m, k, v) =>
            {
                if (asked.Contains(m)) File.WriteAllBytes(Path.Combine(args[1], $"{m:000}-{k:00}.ppm"), Painted(v));
            };
            watch.All();
            return 0;
        }
        var sb = new StringBuilder();
        foreach (var crew in WatchedCrew.All)
        {
            var passed = WatchedCrew.TenHours(crew.Played(whole, sky, sky));
            Watch.Written(sb, seed, crew.name, new Watch(seed, whole, passed, crew.players, grounds, sky).All());
            Console.WriteLine($"seed {seed}: {crew.name}, {passed.Count} stretches");
        }
        File.WriteAllText(Path.Combine(args[1], $"{seed}.tsv"), sb.ToString());
        return 0;
    }

    static Func<int, Vector2, Ground> Lands(int seed, WholeWorld whole)
    {
        var laid = new Dictionary<int, Ground>();
        var placed = IslandLayout.All(seed, IslandWorld.Current.HandMade(seed)).ToDictionary(p => p.key);
        var sites = WorldSites.Make(seed, placed.Values.ToList());
        return (key, from) =>
        {
            lock (laid)
            {
                if (laid.TryGetValue(key, out var g)) return g;
                return laid[key] = key == EveningWorld.HomeKey ? Grounds.Home(seed) : key == EveningWorld.WreckKey ? Grounds.Wreck(seed) : key == EveningWorld.ForestKey ? Grounds.Forest(seed) : placed.TryGetValue(key, out var p) ? Grounds.Made(seed, p, sites, whole.isles.Find(i => i.key == key), from) : null;
            }
        };
    }

    static readonly int[] Painting = { 0x9cc8ee, 0xb4bcc4, 0xf2a65a, 0x1c2748, 0xd9dde0, 0x2f6f9f, 0x57c4c0, 0xe0876a, 0xa9793f, 0xf1e3c0, 0xc99a4b, 0x8a5a30, 0xfbf3dc, 0x6f3f1d, 0xe8443a, 0xff9ad5, 0xefe6b0, 0xecd59a, 0x86b04b, 0xc9a878, 0x8d8d8d, 0xc8cf5a, 0x5aa9e6, 0x3f8f3f, 0x1f5d33, 0x6aa23c, 0xa4c07a, 0xb5702f, 0x7f6a4a, 0xff6a00, 0xd2307a, 0xa05a3c, 0xd060a0, 0xb08fc0, 0x9f95a5, 0xc03a90, 0x5b4632, 0x4f6480, 0xffffff };

    static byte[] Painted(View v)
    {
        var head = Encoding.ASCII.GetBytes($"P6 {View.Wide} {View.High} 255\n");
        var bytes = new byte[head.Length + v.things.Length * 3];
        head.CopyTo(bytes, 0);
        for (int k = 0; k < v.things.Length; k++)
        {
            int t = (int)v.things[k];
            float shade = Mathf.Lerp(1f, 0.6f, Mathf.Clamp01(Mathf.Log(1f + v.far[k]) / 9f));
            for (int ch = 0; ch < 3; ch++) bytes[head.Length + k * 3 + ch] = (byte)(shade * (Painting[t] >> (16 - ch * 8) & 255));
        }
        return bytes;
    }
}
