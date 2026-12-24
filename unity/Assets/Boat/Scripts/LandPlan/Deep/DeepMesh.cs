// One piece of the city under the sea as it is drawn (brief 361): its corners with their way, colour, stuff, how far they give to the water, and the light laid in them once, the sky's share and the lamps' (as roots of a quarter, so that a byte holds a lamp close by). Made by DeepRockMade, DeepHomesMade and DeepBell, for the game and its page alike.
using System.Collections.Generic;
using UnityEngine;

public enum DeepPart { Rock, RockFar, Home, HomeMid, HomeFar, Cloth, Rods, Bell, Ship }

public sealed class DeepMesh
{
    public DeepPart part;
    public string name;
    public int home = -1, met = -1;
    public bool alone;
    public readonly List<Vector3> at = new(), out_ = new();
    public readonly List<Color> colour = new();
    public readonly List<(byte stuff, byte gives)> stuff = new();
    public readonly List<int> faces = new();
    public Color[] light;

    public static byte Small(float v) => (byte)Mathf.Clamp(Mathf.RoundToInt(v * 255f), 0, 255);

    public static float Rooted(float v) => Mathf.Sqrt(Mathf.Clamp01(v / 4f));

    public void Lit(DeepLight l)
    {
        light = new Color[at.Count];
        LowWork.For(0, at.Count, i =>
        {
            bool thin = stuff[i].stuff is (byte)DeepStuff.Silk or (byte)DeepStuff.Kelp or (byte)DeepStuff.Net;
            var n = thin ? Vector3.up : out_[i];
            var p = part == DeepPart.RockFar ? at[i] + n * 0.35f : at[i];
            var lamp = l.Lamps(p, n, thin);
            light[i] = new Color(l.Sky(p, n), Rooted(lamp.x), Rooted(lamp.y), Rooted(lamp.z));
        });
    }

    public void Takes(DeepShape shape, Color c, DeepStuff what)
    {
        int first = at.Count;
        for (int i = 0; i < shape.at.Count; i++)
        {
            at.Add(shape.at[i]);
            out_.Add(shape.out_[i]);
            colour.Add(c);
            stuff.Add(((byte)what, 0));
        }
        foreach (int f in shape.faces) faces.Add(first + f);
    }

    public DeepMesh InOrder()
    {
        var named = new int[at.Count];
        var kept = new DeepMesh { part = part, name = name, home = home, alone = alone };
        var l = new List<Color>();
        foreach (int f in faces)
        {
            if (named[f] == 0)
            {
                kept.at.Add(at[f]);
                kept.out_.Add(out_[f]);
                kept.colour.Add(colour[f]);
                kept.stuff.Add(stuff[f]);
                if (light != null) l.Add(light[f]);
                named[f] = kept.at.Count;
            }
            kept.faces.Add(named[f] - 1);
        }
        if (light != null) kept.light = l.ToArray();
        return kept;
    }
}
