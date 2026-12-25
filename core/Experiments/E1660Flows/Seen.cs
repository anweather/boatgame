// Where to stand to see an island's tallest cliff that has the sea before it, and the island laid from there for the sea bench (#1660): from a raft 600, 200 and 40 m off, and from the foot looking up.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

public static class Seen
{
    public const float OnARaft = 2.6f, Standing = 1.65f;
    public const int Frames = 12;

    public static List<(string name, Vector3 eye, Vector3 at)> Eyes(BrokenCliffsIsle isle, BrokenCliffs of)
    {
        var (foot, top, o, tall) = CliffFaces.Tallest(isle, of);
        var side = new Vector3(-o.z, 0f, o.x);
        Vector3 Raft(float off, float aside)
        {
            var p = foot + o * off + side * aside;
            for (int k = 0; k < 40 && of.Drawn(p.x, p.z) > -1f; k++) p += o * 3f;
            return new Vector3(p.x, OnARaft, p.z);
        }
        var middle = foot + Vector3.up * (0.42f * tall);
        var stand = foot + o * 17f + side * 12f;
        for (int k = 0; k < 30 && of.TopAt(stand.x, stand.z) > foot.y + 3f; k++) stand += o;
        stand.y = Mathf.Max(0.6f, of.TopAt(stand.x, stand.z)) + Standing;
        var all = new List<(string, Vector3, Vector3)> { ("far", Raft(600f, 80f), middle), ("mid", Raft(200f, 35f), middle), ("near", Raft(40f, 8f), foot + Vector3.up * (0.45f * tall)), ("foot", stand, foot + side * 4f - o * 10f + Vector3.up * (0.42f * tall)), ("close", foot + o * 20f + Vector3.up * 5f, foot + Vector3.up * 7f), ("beside", foot + o * 14f + side * 22f + Vector3.up * 6f, foot + side * 16f + Vector3.up * 8f) };
        all.Add(("sixty", Raft(60f, 10f), middle));
        all.Add(("four", Raft(400f, 60f), middle));
        for (int k = 0; k < Frames; k++) all.Add(($"walk{k:00}", Raft(600f - 500f * k / (Frames - 1), 30f), middle));
        return all;
    }

    public static int Lay(BrokenCliffsIsle isle, BrokenCliffs of, string folder, string only)
    {
        var bench = new IsleBench(isle, of);
        foreach (var (name, eye, at) in Eyes(isle, of))
        {
            if (only == "all" && name is "close" or "beside" or "sixty" or "four" || only == "all" && name.StartsWith("walk") || only != "all" && !only.Split(',').Contains(name)) continue;
            bench.Lay(eye);
            bench.Write(Path.Combine(folder, name), eye, at);
            var milk = default(Vector4);
            foreach (var scar in of.scars.all) milk = MilkyFall.Nearer(milk, MilkyFall.Of(scar, Vector3.zero, eye), eye);
            File.WriteAllText(Path.Combine(folder, name, "milk.txt"), $"{IsleBench.Middle + milk.x},{IsleBench.Middle + milk.y},{milk.z},{milk.w}");
            Console.WriteLine($"{name}: {bench.rockFaces} faces of rock, from {eye} to {at}");
        }
        return 0;
    }
}
