using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using UnityEngine;

// Tells the page what only .NET can work out, from the game's own plans. Usage: told crossing <out.json> (where the raft begins, the first trip's weather, how the two places lie in the world) | told raft <out.json> (her faces) | told begins <out.json> (the raft's parts on the beach) | told trial <crossing.json's numbers, by commas> <seconds> <out.bin> [ashore (among shoals and posts)]
public static class Program
{
    public static int Main(string[] args)
    {
        CultureInfo.DefaultThreadCurrentCulture = CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        if (args[0] == "trial")
        {
            var told = args[1].Split(',').Select(float.Parse).ToArray();
            var all = args.Length > 4 ? Trial.Ashore(told, float.Parse(args[2])) : Trial.All(told, float.Parse(args[2]));
            File.WriteAllBytes(args[3], MemoryMarshal.AsBytes(new ReadOnlySpan<float>(all.ToArray())).ToArray());
            return 0;
        }
        return args[0] == "begins" ? BeachTold.Tell(args[1]) : args[0] == "raft" ? RaftTold.Tell(args[1]) : Crossing.Tell(args[1]);
    }
}
