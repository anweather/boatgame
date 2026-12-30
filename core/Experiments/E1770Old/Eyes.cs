// The same places to look from on an island today and worn (#1770), said as the ashore bench takes them: a raft 600 m off the landing's shore, the beach looking up, and each land's own highest view.
using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

public static class EyesTold
{
    public static (IslandShape was, IslandShape now, PlacedIsland placed) Both(int seed, int key)
    {
        IslandShape Made(bool on, out PlacedIsland p)
        {
            IslandWorld.Current.OldLand = on;
            var placed = IslandLayout.All(seed, IslandWorld.Current.HandMade(seed));
            var w = WorldSites.Make(seed, placed);
            p = placed.Find(x => x.key == key);
            return IslandMaker.Fitted(p.recipe, out _);
        }
        var was = Made(false, out _);
        return (was, Made(true, out var at), at);
    }

    static string N(params float[] v) => string.Join(":", Array.ConvertAll(v, x => x.ToString("0.0", CultureInfo.InvariantCulture)));

    public static Vector3 Top(IslandShape s)
    {
        var best = Vector3.zero;
        float reach = s.recipe.OwnLandReach;
        for (float z = -reach; z <= reach; z += 8f)
            for (float x = -reach; x <= reach; x += 8f)
                if (s.Height(new Vector2(x, z)) is var h && h > best.y) best = new Vector3(x, h, z);
        return best;
    }

    public static void Said(int seed, int key)
    {
        var (was, now, _) = Both(seed, key);
        Vector3 topWas = Top(was), topNow = Top(now);
        var shore = IslandCheck.Landings(was)[0].shore;
        var outward = (shore - new Vector2(topNow.x, topNow.z)).normalized;
        var raft = shore + outward * 600f;
        var beach = shore - outward * 2f;
        float up = Mathf.Max(8f, topNow.y * 0.4f);
        string sea = $"at{N(raft.x, 2.2f, raft.y)}>{N(topNow.x, up, topNow.z)}", sand = $"at{N(beach.x, Mathf.Max(was.Height(beach), 0.2f) + 1.7f, beach.y)}>{N(topNow.x, Mathf.Max(12f, topNow.y * 0.75f), topNow.z)}";
        string High(Vector3 top) => $"at{N(top.x + outward.x * 3f, top.y + 7f, top.z + outward.y * 3f)}>{N(shore.x, 0f, shore.y)}";
        Console.WriteLine($"{sea} {sand} {High(topWas)} {High(topNow)}");
    }
}
