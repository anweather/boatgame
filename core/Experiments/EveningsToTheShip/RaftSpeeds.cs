// How fast the raft sails with what she has been given, from the speeds RaftTrial measured in the game's own water (raft-speeds.txt): the made-good speed of the rig at the wind's level and angle; a rig measured only apart (laden, or with a steering oar) takes the product of the two shares.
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

    static Dictionary<string, Func<float, float, float>> Read() => File.ReadAllLines(RaftTrial.File_).Skip(1).Select(l => l.Split('|')).Where(f => f[0] != RaftTrial.Oars).GroupBy(f => f[0]).ToDictionary(g => g.Key, g => BoatWay.MadeGood(g.Select(f => f[2].Split(' ').Select(k => float.Parse(k, CultureInfo.InvariantCulture) * Passage.MetresAKnot).ToArray()).ToArray()));

    static readonly Lazy<float[]> oars = new(() => File.ReadAllLines(RaftTrial.File_).Select(l => l.Split('|')).First(f => f[0] == RaftTrial.Oars)[2].Split(' ').Select(k => float.Parse(k, CultureInfo.InvariantCulture) * Passage.MetresAKnot).ToArray());

    public static float Rowed(float level)
    {
        int l = Mathf.Min((int)Mathf.Max(0f, level), oars.Value.Length - 2);
        return Mathf.Lerp(oars.Value[l], oars.Value[l + 1], level - l);
    }

    static float Of(string rig, float level, float off) => rigs.Value[rig](level, off);

    static float Over(string rig, float level, float off) => Of(rig, level, off) / Mathf.Max(0.05f, Of("as built", level, off));

    public static float MetresASecond(bool sail, bool board, bool oar, bool laden, float level, float off)
    {
        float v = Of(sail && board ? "woven sail and leeboard" : sail ? "woven sail" : board ? "leeboard" : "as built", level, off);
        if (oar) v *= Over("steering oar", level, off);
        if (laden) v *= Over("420 kg aboard", level, off);
        return v;
    }
}
