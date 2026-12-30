// Which islands flax grows on, asked of the game once a world and kept in the ignored .cache folder, since raising every island within reach to look takes a minute; under the fingerprint of the island maker and of the flax's own rule, so a change to either asks again.
using System;
using System.Collections.Concurrent;
using System.IO;
using UnityEngine;

public static class FlaxKept
{
    static readonly ConcurrentDictionary<string, bool> kept = new();

    public static Func<IslandPlan, bool> Of(int seed)
    {
        string root = IslandsKeptInTheCore.Root();
        string folder = Path.Combine(root, ".cache", "asks-that-send-you-out", IslandsKeptInTheCore.FingerprintOf(root) + File.ReadAllText(Path.Combine(root, "unity", "Assets", "Boat", "Scripts", "Land", "Flax.cs")).Length);
        Directory.CreateDirectory(folder);
        return plan => kept.GetOrAdd($"{seed} {Chart.KeyOf(plan.centre)}", key =>
        {
            string file = Path.Combine(folder, key + ".txt");
            if (File.Exists(file)) return File.ReadAllText(file) == "1";
            bool grows = Flax.Stands(plan).Count > 0;
            File.WriteAllText(file, grows ? "1" : "0");
            return grows;
        });
    }
}
