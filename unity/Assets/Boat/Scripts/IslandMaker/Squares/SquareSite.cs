using System;
using System.Collections.Generic;
using UnityEngine;

// A square before anything stands in it, as plain numbers any place can hand over (#1790): its round, what it is used for, where its ways come in, what stands by it already and which ground is level. SquareLaying fills it; it names no city and draws nothing.
public static class SquareUse
{
    public const string Market = "market", Crossing = "crossing", Forecourt = "forecourt", Gate = "gate", Quiet = "quiet", Quay = "quay";
    public static readonly string[] All = { Market, Crossing, Forecourt, Gate, Quiet, Quay };
}

public static class SquareKind
{
    public const string Fountain = "fountain", WallFountain = "wall fountain", Kiosk = "kiosk", ClothStall = "stall", TreeBench = "tree bench", WallBench = "wall bench", Tree = "tree", Trough = "trough", Notices = "notice post", Lamp = "lamp", Row = "row house", Arch = "arch", Hall = "market hall", Pipe = "water pipe", GoodsBeside = "goods", Pen = "pen", GardenWall = "garden wall", BackYard = "back yard", HandCart = "handcart", Table = "table";
    public static readonly string[] All = { Fountain, WallFountain, Kiosk, ClothStall, TreeBench, WallBench, Tree, Trough, Notices, Lamp, Row, Arch, Hall, Pipe, GoodsBeside, Pen, GardenWall, BackYard, HandCart, Table };
}

public readonly struct SquareMouth
{
    public readonly Vector2 at, inward;
    public readonly float half;
    public readonly bool great;

    public SquareMouth(Vector2 at, Vector2 inward, float half, bool great)
    {
        this.at = at;
        this.inward = inward;
        this.half = half;
        this.great = great;
    }
}

public readonly struct SquareOblong
{
    public readonly Vector2 mid, front;
    public readonly float wide, deep;

    public SquareOblong(Vector2 mid, Vector2 front, float wide, float deep)
    {
        this.mid = mid;
        this.front = front.sqrMagnitude > 1e-6f ? front.normalized : Vector2.up;
        this.wide = wide;
        this.deep = deep;
    }

    public Vector2 Side => new(front.y, -front.x);

    public Vector2 At(float across, float forward) => mid + Side * (across * wide * 0.5f) + front * (forward * deep * 0.5f);

    public float Off(Vector2 p)
    {
        var d = p - mid;
        float x = Mathf.Max(0f, Mathf.Abs(Vector2.Dot(d, Side)) - wide * 0.5f), y = Mathf.Max(0f, Mathf.Abs(Vector2.Dot(d, front)) - deep * 0.5f);
        return Mathf.Sqrt(x * x + y * y);
    }

    public bool Meets(in SquareOblong o, float apart)
    {
        if ((mid - o.mid).magnitude > (wide + deep + o.wide + o.deep) * 0.5f + apart) return false;
        foreach (var way in new[] { front, Side, o.front, o.Side })
            if (Mathf.Abs(Vector2.Dot(mid - o.mid, way)) > Reach(way) + o.Reach(way) + apart) return false;
        return true;
    }

    float Reach(Vector2 way) => Mathf.Abs(Vector2.Dot(front, way)) * deep * 0.5f + Mathf.Abs(Vector2.Dot(Side, way)) * wide * 0.5f;
}

public sealed class SquareSite
{
    public string name, use, trade;
    public Vector2 at, uphill = Vector2.up;
    public float radius;
    public int seed;
    public bool rows = true;
    public string[] without = Array.Empty<string>();
    public Func<Vector2, bool> level = _ => true;
    public SquareForm form;

    public float Off(Vector2 p) => form != null ? form.Off(p) : (p - at).magnitude - radius;

    public Vector2 Rim(float turn, float inset)
    {
        var way = new Vector2(Mathf.Cos(turn), Mathf.Sin(turn));
        return at + way * (form != null ? form.Reach(way, inset) : radius - inset);
    }

    public IEnumerable<float> Turns(float from, float to)
    {
        yield return from;
        if (form != null)
        {
            var own = form.rim.ConvertAll(p => from + Mathf.Repeat(Mathf.Atan2(p.y - at.y, p.x - at.x) - from, Mathf.PI * 2f));
            own.Sort();
            foreach (float a in own)
                if (a > from + 0.02f && a < to - 0.02f) yield return a;
        }
        yield return to;
    }
    public readonly List<SquareMouth> mouths = new();
    public readonly List<SquareOblong> stands = new();
    public readonly List<(Vector2 at, Vector2 front)> doors = new();
    public readonly List<(Vector2 at, float round)> stones = new();
}

public readonly struct SquareStream
{
    public readonly Vector2 from, to;
    public readonly float half;

    public SquareStream(Vector2 from, Vector2 to, float half)
    {
        this.from = from;
        this.to = to;
        this.half = half;
    }

    public float Off(Vector2 p)
    {
        var way = to - from;
        float t = way.sqrMagnitude > 1e-6f ? Mathf.Clamp01(Vector2.Dot(p - from, way) / way.sqrMagnitude) : 0f;
        return (p - from - way * t).magnitude - half;
    }
}

public readonly struct SquareThing
{
    public readonly string kind, word;
    public readonly SquareOblong on;
    public readonly int seed;
    public readonly bool shut, late;

    public SquareThing(string kind, SquareOblong on, int seed, string word = null, bool shut = false, bool late = false)
    {
        this.kind = kind;
        this.on = on;
        this.seed = seed;
        this.word = word;
        this.shut = shut;
        this.late = late;
    }
}
