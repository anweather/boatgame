// The valley isle's mountains worn by thousands of years of water (#1770, -worn-valley): the file's own mountains, the creases of its squares' edges smoothed off, cut by LongAges into gullies, spurs and ledges of hard rock, then raised again as a whole by as much as was carried off (as a mountain rises when it grows lighter), so that each summit stands where the file has it; under the cliffs lies what fell from them. Flat ground, the shore, the river and its lakes, and the five places are held to the bit. Heights are worked out on every second cell of the file and laid between them.
using System;
using System.Collections.Generic;
using UnityEngine;

public sealed class WornValley
{
    public const int Every = 2, Seed = 1770, AgesSeed = 1783, Across = 433, FromWest = 216, FromNorth = 163, EdgeFrom = 4, EdgeAll = 18;
    public const int Rounds = 2;
    public const float Rough = 20f, RisesFrom = 6f, RisesAll = 80f;
    public const float ShoreFrom = 5f, ShoreAll = 14f, SteepFrom = 0.07f, SteepAll = 0.24f, RiverFrom = 28f, RiverAll = 58f, WaterFrom = 12f, WaterAll = 62f, CliffKept = 0.3f, CliffBack = 55f, CliffEnds = 120f, BeachHigh = 4.5f, PlaceRound = 38f, PlaceAll = 90f, Softest = 16f, Rises = 48f;
    public const float Bends = 9f, BendLong = 105f;
    public const float SummitRound = 36f, SummitRing = 84f, SummitStands = 22f, SummitWide = 70f, SummitLeast = 60f;
    public const float Flow = 22f, TreadFrom = 0.5f, TreadRise = 0.3f, StepsFrom = 0.85f, StepsAll = 1.2f, FlowDips = 0.05f;
    public const float CliffFrom = 1.28f, ScreeStands = 0.7f, ScreeShare = 0.22f, ScreeMost = 9f, ScreeThins = 0.16f;

    public readonly IsleFileGround before;
    public readonly int wide;
    public readonly float step;
    public readonly float[] was, share, form, scree;
    public readonly float[] worn;
    public readonly LongAges ages;
    public readonly List<Vector2> summits;
    public readonly IsleFileGround ground;

    public WornValley(IsleFileGround before, IReadOnlyList<Vector2> places, Action<AgesAsked> tuned = null)
    {
        this.before = before;
        wide = Across;
        step = before.cell * Every;
        var metres = before.Metres();
        was = Nodes(k => metres[k]);
        share = Shares(places);
        form = Smoothed(was);
        worn = form;
        for (int round = 0; round < Rounds; round++)
        {
            var asked = Asked(round);
            tuned?.Invoke(asked);
            ages = new LongAges(asked);
            worn = Raised();
        }
        summits = Summits();
        worn = Bent(worn);
        Peaked(worn);
        Stepped(worn);
        scree = Screes();
        ground = Laid(metres);
    }

    public static IsleFileGround Of(IsleFileGround before, IReadOnlyList<Vector2> places) => new WornValley(before, places).ground;

    float[] Nodes(Func<int, float> at)
    {
        var to = new float[wide * wide];
        for (int c = 0; c < to.Length; c++) to[c] = at((c / wide + FromNorth) * Every * before.w + (c % wide + FromWest) * Every);
        return to;
    }

    public Vector2 At(int c) => before.Middle((c % wide + FromWest) * Every, (c / wide + FromNorth) * Every);

    float[] Shares(IReadOnlyList<Vector2> places)
    {
        var steep = Blurred(Slopes(was), 2);
        var wet = Far(c => LookOf(c) is MadeLook.Lake or MadeLook.River);
        var sea = Far(c => LookOf(c) == MadeLook.Sea || LookOf(c) == MadeLook.Beach && was[c] < BeachHigh);
        var to = new float[wide * wide];
        GridRows.Each(wide, j =>
        {
            for (int c = j * wide; c < (j + 1) * wide; c++)
            {
                if (was[c] <= ShoreFrom || steep[c] <= SteepFrom) continue;
                var p = At(c);
                float one = RiverNoise.Ease(ShoreFrom, ShoreAll, was[c]) * RiverNoise.Ease(SteepFrom, SteepAll, steep[c]) * RiverNoise.Ease(RiverFrom, RiverAll, ValleyRiver.Away(p)) * RiverNoise.Ease(WaterFrom, WaterAll, wet[c]) * Mathf.Lerp(CliffKept, 1f, RiverNoise.Ease(CliffBack, CliffEnds, sea[c]));
                one *= RiverNoise.Ease(EdgeFrom, EdgeAll, Mathf.Min(Mathf.Min(c % wide, wide - 1 - c % wide), Mathf.Min(c / wide, wide - 1 - c / wide)));
                foreach (var at in places) one *= RiverNoise.Ease(PlaceRound, PlaceAll, (p - at).magnitude);
                to[c] = one;
            }
        });
        return to;
    }

    float[] Slopes(float[] h)
    {
        var to = new float[h.Length];
        GridRows.Each(wide, j =>
        {
            for (int i = 0; i < wide; i++)
            {
                int l = Mathf.Max(i - 1, 0), r = Mathf.Min(i + 1, wide - 1), u = Mathf.Max(j - 1, 0), d = Mathf.Min(j + 1, wide - 1);
                float x = (h[j * wide + r] - h[j * wide + l]) / ((r - l) * step), y = (h[d * wide + i] - h[u * wide + i]) / ((d - u) * step);
                to[j * wide + i] = Mathf.Sqrt(x * x + y * y);
            }
        });
        return to;
    }

    float[] Blurred(float[] from, int reach)
    {
        var to = from;
        for (int pass = 0; pass < 3; pass++)
        {
            var across = to;
            var mid = new float[from.Length];
            var next = new float[from.Length];
            GridRows.Each(wide, j => Run(across, mid, j * wide, 1, reach));
            GridRows.Each(wide, i => Run(mid, next, i, wide, reach));
            to = next;
        }
        return to;
    }

    void Run(float[] from, float[] to, int first, int apart, int reach)
    {
        double sum = 0.0;
        for (int i = -reach; i <= reach; i++) sum += from[first + Mathf.Clamp(i, 0, wide - 1) * apart];
        for (int i = 0; i < wide; i++)
        {
            to[first + i * apart] = (float)(sum / (2 * reach + 1));
            sum += from[first + Mathf.Min(i + reach + 1, wide - 1) * apart] - from[first + Mathf.Max(i - reach, 0) * apart];
        }
    }

    float[] Smoothed(float[] h)
    {
        var soft = Blurred(h, Mathf.RoundToInt(Softest / step));
        var to = new float[h.Length];
        for (int c = 0; c < to.Length; c++) to[c] = Mathf.Lerp(h[c], soft[c] + Uneven(At(c), h[c]), share[c]);
        return to;
    }

    static float Uneven(Vector2 p, float high)
    {
        float sum = 0f, tall = Rough * Mathf.Clamp01(high / 60f), length = 150f;
        for (int k = 0; k < 4; k++, tall *= 0.55f, length *= 0.47f) sum += tall * RiverNoise.At(Seed + k, p.x / length + 0.37f * p.y / length, p.y / length - 0.37f * p.x / length);
        return sum;
    }

    AgesAsked Asked(int round)
    {
        var a = new AgesAsked { seed = AgesSeed, levels = 3, wide = wide, cell = Mathf.RoundToInt(step * 256f), ground = new int[wide * wide], holds = new int[wide * wide], hardStands = 640, softStands = 205, bedThick = 22 * WaterCuts.One, years = 15000, soft = 90000, creep = 500 };
        for (int c = 0; c < a.ground.Length; c++)
        {
            a.ground[c] = Mathf.RoundToInt(worn[c] * 100f) * 655;
            a.holds[c] = Mathf.RoundToInt(share[c] * 256f);
        }
        a.RainFrom(-80, 60);
        if (round > 0) a.levels = 2;
        return a;
    }

    float[] Raised()
    {
        int reach = Mathf.RoundToInt(Rises / step);
        var gone = new float[wide * wide];
        for (int c = 0; c < gone.Length; c++) gone[c] = was[c] - ages.ground[c] / (float)WaterCuts.One;
        var back = Blurred(gone, reach);
        var inward = Far(c => share[c] < 0.1f);
        var to = new float[gone.Length];
        for (int c = 0; c < to.Length; c++) to[c] = was[c] + share[c] * (back[c] * RiverNoise.Ease(RisesFrom, RisesAll, inward[c]) - gone[c]);
        return to;
    }

    MadeLook LookOf(int c) => before.LookOf((c % wide + FromWest) * Every, (c / wide + FromNorth) * Every);

    float[] Far(Func<int, bool> from)
    {
        const float Slant = 1.41421356f;
        var far = new float[wide * wide];
        for (int c = 0; c < far.Length; c++) far[c] = from(c) ? 0f : 1e6f;
        void Take(int c, int o, float by) => far[c] = Mathf.Min(far[c], far[o] + by * step);
        for (int c = wide + 1; c < far.Length - wide - 1; c++)
        {
            Take(c, c - 1, 1f);
            Take(c, c - wide, 1f);
            Take(c, c - wide - 1, Slant);
            Take(c, c - wide + 1, Slant);
        }
        for (int c = far.Length - wide - 2; c > wide; c--)
        {
            Take(c, c + 1, 1f);
            Take(c, c + wide, 1f);
            Take(c, c + wide + 1, Slant);
            Take(c, c + wide - 1, Slant);
        }
        return far;
    }

    List<Vector2> Summits()
    {
        int round = Mathf.RoundToInt(SummitRound / step), ring = Mathf.RoundToInt(SummitRing / step);
        var all = new List<Vector2>();
        for (int c = 0; c < was.Length; c++)
        {
            int i = c % wide, j = c / wide;
            if (was[c] < SummitLeast || share[c] < 0.5f || i < ring || j < ring || i >= wide - ring || j >= wide - ring) continue;
            bool highest = true;
            for (int o = 0; o < (2 * round + 1) * (2 * round + 1) && highest; o++)
            {
                int a = c + (o / (2 * round + 1) - round) * wide + o % (2 * round + 1) - round;
                highest = was[a] < was[c] || was[a] == was[c] && a >= c;
            }
            if (!highest) continue;
            float beside = 0f;
            for (int k = 0; k < 16; k++) beside += was[(j + Mathf.RoundToInt(ring * RiverNoise.Wave(k / 16f))) * wide + i + Mathf.RoundToInt(ring * RiverNoise.Wave(k / 16f + 0.25f))] / 16f;
            if (was[c] - beside > SummitStands) all.Add(At(c));
        }
        return all;
    }

    float[] Bent(float[] h)
    {
        var to = new float[h.Length];
        GridRows.Each(wide, j =>
        {
            for (int c = j * wide; c < (j + 1) * wide; c++)
            {
                to[c] = h[c];
                if (share[c] <= 0f) continue;
                var p = At(c);
                float by = Bends * share[c] / step;
                float x = c % wide + by * (RiverNoise.At(Seed + 31, p.x / BendLong, p.y / BendLong) + 0.45f * RiverNoise.At(Seed + 32, p.x / (0.37f * BendLong), p.y / (0.37f * BendLong)));
                float y = j + by * (RiverNoise.At(Seed + 33, p.x / BendLong, p.y / BendLong) + 0.45f * RiverNoise.At(Seed + 34, p.x / (0.37f * BendLong), p.y / (0.37f * BendLong)));
                int a = Mathf.Clamp((int)x, 0, wide - 2), b = Mathf.Clamp((int)y, 0, wide - 2), k = b * wide + a;
                float u = Mathf.Clamp01(x - a), v = Mathf.Clamp01(y - b);
                to[c] = Mathf.Lerp(Mathf.Lerp(h[k], h[k + 1], u), Mathf.Lerp(h[k + wide], h[k + wide + 1], u), v);
            }
        });
        return to;
    }

    void Peaked(float[] h)
    {
        foreach (var s in summits)
        {
            int at = 0;
            float nearest = float.MaxValue;
            for (int c = 0; c < h.Length; c++)
            {
                float d = (At(c) - s).sqrMagnitude;
                if (d < nearest) (nearest, at) = (d, c);
            }
            float lacks = was[at] - h[at];
            for (int c = 0; c < h.Length; c++)
            {
                float u = Mathf.Clamp01(1f - (At(c) - s).magnitude / SummitWide);
                if (u > 0f) h[c] += share[c] * lacks * u * (0.5f + 0.5f * u);
            }
        }
    }

    void Stepped(float[] h)
    {
        var steep = Blurred(Slopes(h), 2);
        GridRows.Each(wide, j =>
        {
            for (int c = j * wide; c < (j + 1) * wide; c++)
            {
                float how = share[c] * RiverNoise.Ease(StepsFrom, StepsAll, steep[c]);
                if (how <= 0f) continue;
                var p = At(c);
                how *= Mathf.Clamp01(0.85f + 0.8f * RiverNoise.At(Seed + 21, p.x / 85f, p.y / 85f));
                float beds = (h[c] + FlowDips * p.x - 0.6f * FlowDips * p.y + 5f * RiverNoise.At(Seed + 22, p.x / 60f, p.y / 60f)) / Flow, bed = Mathf.Floor(beds), up = beds - bed;
                float stepped = up < TreadFrom ? up * TreadRise / TreadFrom : TreadRise + (up - TreadFrom) * (1f - TreadRise) / (1f - TreadFrom);
                h[c] += how * Flow * (stepped - up);
            }
        });
    }

    float[] Screes()
    {
        var slope = Slopes(worn);
        var lies = new float[worn.Length];
        var tall = new float[worn.Length];
        var most = new float[worn.Length];
        var order = new int[worn.Length];
        for (int c = 0; c < order.Length; c++) (order[c], lies[c]) = (c, float.MinValue);
        var keys = Array.ConvertAll(order, c => -worn[c]);
        Array.Sort(keys, order);
        foreach (int c in order)
        {
            int i = c % wide, j = c / wide;
            if (i == 0 || j == 0 || i == wide - 1 || j == wide - 1 || share[c] <= 0f) continue;
            bool cliff = slope[c] > CliffFrom;
            if (!cliff && tall[c] > 3f)
            {
                most[c] = Mathf.Max(most[c], Mathf.Min(tall[c] * ScreeShare, ScreeMost));
                lies[c] = worn[c] + most[c];
            }
            for (int k = 0; k < 9; k++)
            {
                int o = c + (k / 3 - 1) * wide + k % 3 - 1;
                if (o == c || worn[o] >= worn[c]) continue;
                float far = (k & 1) == 1 ? step : step * 1.41421356f;
                if (cliff) tall[o] = Mathf.Max(tall[o], tall[c] + worn[c] - worn[o]);
                if (lies[c] <= worn[c]) continue;
                most[o] = Mathf.Max(most[o], most[c] - ScreeThins * far);
                lies[o] = Mathf.Max(lies[o], Mathf.Min(lies[c] - ScreeStands * far, worn[o] + most[o]));
            }
        }
        var to = new float[worn.Length];
        for (int c = 0; c < to.Length; c++) to[c] = Mathf.Max(lies[c] - worn[c], 0f) * share[c];
        return Blurred(to, 1);
    }

    float Between(float[] from, int x, int y)
    {
        int i = x / Every, j = y / Every, c = j * wide + i;
        float u = (x - i * Every) / (float)Every, v = (y - j * Every) / (float)Every;
        return Mathf.Lerp(Mathf.Lerp(from[c], from[c + 1], u), Mathf.Lerp(from[c + wide], from[c + wide + 1], u), v);
    }

    IsleFileGround Laid(float[] metres)
    {
        int w = before.w;
        var high = new float[worn.Length];
        for (int c = 0; c < high.Length; c++) high[c] = worn[c] + scree[c];
        var slope = Slopes(high);
        var moved = new bool[metres.Length];
        var looks = (byte[])before.Looks.Clone();
        GridRows.Each((wide - 1) * Every, row =>
        {
            for (int col = 0; col < (wide - 1) * Every; col++)
            {
                int k = (row + FromNorth * Every) * w + col + FromWest * Every;
                float held = Between(share, col, row);
                if (held <= 0f || metres[k] <= ShoreFrom || (MadeLook)looks[k] is MadeLook.Lake or MadeLook.River) continue;
                moved[k] = true;
                metres[k] = Mathf.Lerp(metres[k], Between(high, col, row), RiverNoise.Ease(0f, 0.35f, held));
                var look = (MadeLook)looks[k];
                if (held < 0.1f || look is MadeLook.Sea or MadeLook.Lake or MadeLook.River or MadeLook.Beach) continue;
                looks[k] = (byte)(Between(slope, col, row) > CliffFrom ? MadeLook.Cliff : look == MadeLook.Cliff ? MadeLook.High : look);
            }
        });
        return before.Reshaped(metres, moved, looks);
    }
}
