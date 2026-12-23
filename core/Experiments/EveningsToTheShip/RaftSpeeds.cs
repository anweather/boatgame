// How many times as fast the raft sails with what she has been given, from the speeds RaftTrial measured in the game's own water (raft-speeds.txt): the made-good speed of the rig at the wind's level and angle over the bare raft's; a rig measured only apart (a leeboard under a woven sail, laden) takes the product.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using UnityEngine;

public static class RaftSpeeds
{
    public const float LadenFromKg = 250f;
    static readonly Lazy<Dictionary<string, Func<float, float, float>>> rigs = new(Read);

    static Dictionary<string, Func<float, float, float>> Read() => File.ReadAllLines(RaftTrial.File_).Skip(1).Select(l => l.Split('|')).GroupBy(f => f[0]).ToDictionary(g => g.Key, g => BoatWay.MadeGood(g.Select(f => f[2].Split(' ').Select(k => float.Parse(k, CultureInfo.InvariantCulture) * Passage.MetresAKnot).ToArray()).ToArray()));

    public static float Of(string rig, float level, float off) => rigs.Value[rig](level, off) / Mathf.Max(0.05f, rigs.Value["as built"](level, off));

    public static float Times(bool sail, bool board, bool oar, bool laden, float level, float off)
    {
        float times = sail && board ? Of("woven sail and leeboard", level, off) : sail ? Of("woven sail", level, off) : board ? Of("leeboard", level, off) : 1f;
        if (oar) times *= Of("steering oar", level, off);
        if (laden) times *= Of("420 kg aboard", level, off);
        return times;
    }
}
