// The valley isle's floor given its own small shapes (#1770, -worn-valley with -river-to-follow): old arms of the river winding through terraces a step higher, low swells between them, and at the foot of the slopes aprons of what came down, in lobes that run out onto the level. It only ever raises: what the river has filled the valley to (RiverLand.Base) stays the lowest, so the river, its banks, its lakes and the shore are where they were.
using System;
using UnityEngine;

public sealed class ValleyFloor
{
    public const float Half = 420f, HalfEnds = 40f, RiverFrom = 9f, RiverAll = 28f, LowFrom = 4f, LowAll = 7f, GentleAll = 0.3f, GentleTo = 0.55f, ArmReach = 40f, ArmWide = 0.24f, Terrace = 1.7f, Swell = 1.7f, SwellLong = 41f, ApronHigh = 5.5f, ApronLong = 62f, SteepFrom = 0.8f;
    public const int Every = 2, Seed = 1771;

    public readonly int wide;
    public readonly float step;
    public readonly float[] raised, base_, foot, off;
    public readonly IsleFileGround ground;
    readonly IsleFileGround before;
    readonly int fromWest, fromNorth;

    public static IsleFileGround Of(IsleFileGround before, RiverLand river) => new ValleyFloor(before, river).ground;

    public ValleyFloor(IsleFileGround before, RiverLand river)
    {
        this.before = before;
        step = before.cell * Every;
        wide = 2 * Mathf.CeilToInt(Half / step) + 1;
        fromWest = before.w / 2 - wide / 2 * Every;
        fromNorth = before.h / 2 - wide / 2 * Every;
        base_ = Nodes(p => river.Base(p));
        var steep = Slopes(base_);
        foot = Foots(steep);
        off = OffTheRiver(river);
        raised = new float[wide * wide];
        GridRows.Each(wide, j =>
        {
            for (int c = j * wide; c < (j + 1) * wide; c++) raised[c] = Relief(At(c), base_[c], steep[c], foot[c], off[c]);
        });
        ground = Laid();
    }

    Vector2 At(int c) => before.Middle(fromWest + c % wide * Every, fromNorth + c / wide * Every);

    float[] Nodes(Func<Vector2, float> of)
    {
        var to = new float[wide * wide];
        GridRows.Each(wide, j =>
        {
            for (int c = j * wide; c < (j + 1) * wide; c++) to[c] = of(At(c));
        });
        return to;
    }

    float[] Slopes(float[] h)
    {
        var to = new float[h.Length];
        for (int c = 0; c < to.Length; c++)
        {
            int i = Mathf.Clamp(c % wide, 1, wide - 2), k = Mathf.Clamp(c / wide, 1, wide - 2) * wide + i;
            float x = h[k + 1] - h[k - 1], y = h[k + wide] - h[k - wide];
            to[c] = Mathf.Sqrt(x * x + y * y) / (2f * step);
        }
        return to;
    }

    float[] Foots(float[] steep)
    {
        const float Slant = 1.41421356f;
        var far = new float[steep.Length];
        for (int c = 0; c < far.Length; c++) far[c] = steep[c] > SteepFrom && base_[c] > LowAll ? 0f : 1e6f;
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

    float[] OffTheRiver(RiverLand river)
    {
        var far = new float[wide * wide];
        Array.Fill(far, 1e6f);
        foreach (var course in river.courses)
            for (int k = 0; k < course.steps.Length; k += 4) Nearer(far, course.steps[k]);
        foreach (var still in river.stills) Nearer(far, still.at, RiverAll + Mathf.Max(still.half.x, still.half.y), still.Out);
        return far;
    }

    void Nearer(float[] far, RiverStep s) => Nearer(far, s.at, RiverAll + s.half, p => (p - s.at).magnitude - s.half);

    void Nearer(float[] far, Vector2 at, float reach, Func<Vector2, float> away)
    {
        var origin = At(0);
        int i0 = Mathf.Max(0, Mathf.FloorToInt((at.x - reach - origin.x) / step)), i1 = Mathf.Min(wide - 1, Mathf.CeilToInt((at.x + reach - origin.x) / step)), j0 = Mathf.Max(0, Mathf.FloorToInt((origin.y - at.y - reach) / step)), j1 = Mathf.Min(wide - 1, Mathf.CeilToInt((origin.y - at.y + reach) / step));
        for (int j = j0; j <= j1; j++)
            for (int i = i0; i <= i1; i++) far[j * wide + i] = Mathf.Min(far[j * wide + i], away(At(j * wide + i)));
    }

    static readonly Vector2[][] arms =
    {
        new Vector2[] { new(80f, 66f), new(62f, 78f), new(40f, 76f), new(24f, 62f), new(20f, 42f), new(31f, 24f), new(46f, 10f), new(50f, -10f), new(38f, -28f), new(18f, -34f), new(0f, -44f), new(-8f, -62f), new(-2f, -80f), new(8f, -96f) },
        new Vector2[] { new(-4f, 66f), new(-24f, 58f), new(-36f, 42f), new(-34f, 22f), new(-20f, 8f), new(-22f, -12f), new(-38f, -26f), new(-46f, -46f) },
        new Vector2[] { new(122f, 34f), new(140f, 24f), new(150f, 6f), new(144f, -14f), new(130f, -28f), new(128f, -48f), new(138f, -66f), new(136f, -88f), new(122f, -102f) },
    };

    public static float Arms(Vector2 p)
    {
        if (Mathf.Abs(p.x - 50f) > 130f || Mathf.Abs(p.y + 10f) > 125f) return 1f;
        p += 4.5f * new Vector2(RiverNoise.At(Seed, p.x / 17f, p.y / 17f), RiverNoise.At(Seed + 1, p.x / 17f, p.y / 17f));
        float nearest = ArmReach * ArmReach;
        foreach (var arm in arms)
            for (int k = 1; k < arm.Length; k++)
            {
                Vector2 from = arm[k - 1], way = arm[k] - from;
                nearest = Mathf.Min(nearest, (p - from - way * Mathf.Clamp01(Vector2.Dot(p - from, way) / way.sqrMagnitude)).sqrMagnitude);
            }
        return Mathf.Sqrt(nearest) / ArmReach;
    }

    static float Relief(Vector2 p, float high, float steep, float toSteep, float toRiver)
    {
        float share = RiverNoise.Ease(LowFrom, LowAll, high) * (1f - RiverNoise.Ease(GentleAll, GentleTo, steep)) * RiverNoise.Ease(Half, Half - HalfEnds, Mathf.Max(Mathf.Abs(p.x), Mathf.Abs(p.y)));
        if (share <= 0f) return 0f;
        share *= RiverNoise.Ease(RiverFrom, RiverAll, toRiver);
        if (share <= 0f) return 0f;
        float terrace = Terrace * RiverNoise.Ease(ArmWide * 0.35f, ArmWide, Arms(p)), swell = Swell * RiverNoise.Ease(0.05f, 0.85f, RiverNoise.At(Seed + 2, p.x / SwellLong, p.y / SwellLong) + 0.25f * RiverNoise.At(Seed + 3, p.x / 15f, p.y / 15f));
        float lobe = 0.25f + 0.75f * RiverNoise.Ease(-0.35f, 0.5f, RiverNoise.At(Seed + 4, p.x / 38f, p.y / 38f)), out_ = Mathf.Clamp01(1f - toSteep / (ApronLong * lobe));
        return share * (terrace + swell * (1f - 0.6f * out_) + ApronHigh * lobe * out_ * out_);
    }

    float Between(float[] of, int col, int row)
    {
        int c = row / Every * wide + col / Every;
        float u = col % Every / (float)Every, v = row % Every / (float)Every;
        return Mathf.Lerp(Mathf.Lerp(of[c], of[c + 1], u), Mathf.Lerp(of[c + wide], of[c + wide + 1], u), v);
    }

    IsleFileGround Laid()
    {
        var metres = before.Metres();
        var moved = new bool[metres.Length];
        GridRows.Each((wide - 1) * Every, row =>
        {
            for (int col = 0; col < (wide - 1) * Every; col++)
            {
                int k = (row + fromNorth) * before.w + col + fromWest;
                float up = Between(raised, col, row);
                if (up <= 0f || (MadeLook)before.Looks[k] is MadeLook.Lake or MadeLook.River or MadeLook.Sea or MadeLook.Beach) continue;
                moved[k] = true;
                metres[k] = Mathf.Lerp(metres[k], Mathf.Max(Between(base_, col, row), metres[k]) + up, RiverNoise.Ease(0f, 0.4f, up));
            }
        });
        return before.Reshaped(metres, moved, (byte[])before.Looks.Clone());
    }
}
