using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// What the crown of the peak is planned in (PeakCrown makes the plan): a house, a way hewn or stepped, a rope bridge with its sag, a stair that goes round a stack, a net on its poles, and the plan that holds them with the floors and the cuts the rock is given for them.
public sealed class CrownHouse
{
    public string name, use, kit, stack;
    public Vector2 at, front;
    public float wide, deep, floor, eaves, rise;
    public int seed, people;
    public bool hangs;

    public Vector2 Across => new(-front.y, front.x);
    public Vector2 Door => at + front * (deep * 0.5f);
}

public readonly struct CrownWay
{
    public readonly string name;
    public readonly Vector3[] line;
    public readonly float half;
    public readonly bool door;

    public CrownWay(string name, float half, Vector3[] line, bool door = false)
    {
        this.name = name;
        this.half = half;
        this.line = line;
        this.door = door;
    }
}

public readonly struct CrownBridge
{
    public readonly string name;
    public readonly Vector3 from, to;
    public readonly float sag, half;

    public CrownBridge(string name, Vector3 from, Vector3 to, float sag, float half)
    {
        this.name = name;
        this.from = from;
        this.to = to;
        this.sag = sag;
        this.half = half;
    }

    public float Long => Vector2.Distance(new Vector2(from.x, from.z), new Vector2(to.x, to.z));

    public Vector3 At(float u) => Vector3.Lerp(from, to, u) - Vector3.up * (4f * sag * u * (1f - u));
}

public readonly struct CrownStair
{
    public readonly string name;
    public readonly Vector2 middle;
    public readonly float round, wide, from, to, low, high;

    public CrownStair(string name, Vector2 middle, float round, float wide, float from, float to, float low, float high)
    {
        this.name = name;
        this.middle = middle;
        this.round = round;
        this.wide = wide;
        this.from = from;
        this.to = to;
        this.low = low;
        this.high = high;
    }

    public int Treads => Mathf.CeilToInt((high - low) / 0.21f);

    public Vector3 At(float u, float out_ = 0f)
    {
        float a = Mathf.Lerp(from, to, u) * Mathf.Deg2Rad, r = round + out_;
        return new Vector3(middle.x + Mathf.Sin(a) * r, Mathf.Lerp(low, high, u), middle.y + Mathf.Cos(a) * r);
    }
}

public readonly struct CrownNet
{
    public readonly Vector3 from, to;
    public readonly float high;

    public CrownNet(Vector3 from, Vector3 to, float high)
    {
        this.from = from;
        this.to = to;
        this.high = high;
    }
}

public sealed class CrownPlan
{
    public readonly List<CrownStack> stacks = new();
    public readonly List<CrownHouse> houses = new();
    public readonly List<CrownWay> ways = new();
    public readonly List<CrownBridge> bridges = new();
    public readonly List<CrownStair> stairs = new();
    public readonly List<CrownNet> nets = new();
    public readonly List<(Vector2 at, float round, float level)> floors = new();
    public readonly Dictionary<string, List<CrownCut>> cuts = new();
    public Vector3 chairFrom, chairTo, kiteFrom, kiteTo, basin;
    public float basinRound;
    public Vector2 deckAt, deckWay;
    public float deckLevel, deckWide, deckOut;

    public CrownStack Of(string name) => stacks.First(s => s.name == name);
}
