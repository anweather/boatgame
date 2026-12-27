using System;
using UnityEngine;

// The shape of the great storm that ruins the village (S06, #1648), by its hour at a place: seconds since its wall struck there. A wall, a rise to its height, the height in a few great pushes with a lull between each two, a still eye, the wall of the wind that comes back from the other side, a second and shorter height, and a tail that dies away to rain. Every length is a number here (the pace holds them, RuiningStorm.ShapeOf); a pure sum of the hour (D2), shared by the weather, the village's ruin and whoever draws or sounds it. Blow is the wind as a share of the storm's own, Roar what is heard of it, which leads every rise of the wind by RoarLeads or less.
public enum StormPart
{
    Before,
    Rise,
    Height,
    Eye,
    SecondHeight,
    Tail,
    After,
}

public struct StormShape : IEquatable<StormShape>
{
    public const float Edge = 50f, LightLeads = 80f, LightStays = 30f, RoarLeads = 75f, RoarHeardFrom = 5f, RoarNears = 1.5f, WindDiesAt = 0.75f, RainFrom = 0.45f;

    public float rise, height, eye, second, tail, wall, lull;
    public int pushes, pushesAfter;

    public static StormShape Default => new() { rise = 180f, height = 300f, eye = 180f, second = 240f, tail = 420f, wall = 0.8f, lull = 0.65f, pushes = 3, pushesAfter = 2 };

    public readonly float EyeFrom => rise + height;

    public readonly float EyeTo => EyeFrom + eye;

    public readonly float Middle => EyeFrom + eye * 0.5f;

    public readonly float SecondTo => EyeTo + second;

    public readonly float Over => SecondTo + tail;

    public readonly StormPart PartAt(float since) =>
        since < 0f ? StormPart.Before : since < rise ? StormPart.Rise : since < EyeFrom ? StormPart.Height : since < EyeTo ? StormPart.Eye : since < SecondTo ? StormPart.SecondHeight : since < Over ? StormPart.Tail : StormPart.After;

    public readonly bool Back(float since) => since > Middle;

    public readonly float Blow(float since)
    {
        if (since < Middle) return Smooth(-Edge * 0.5f, Edge * 0.5f, since) * Risen(since) * (1f - Smooth(EyeFrom - Edge, EyeFrom, since));
        float strikes = Smooth(EyeTo, EyeTo + Edge, since);
        if (since < SecondTo) return strikes * Pushing(since - EyeTo, second, pushesAfter);
        return strikes * (1f - Smooth(SecondTo, SecondTo + tail * WindDiesAt, since));
    }

    readonly float Risen(float since) => since < rise ? Mathf.Lerp(wall, 1f, Smooth(0f, rise, since)) : Pushing(since - rise, height - Edge, pushes);

    readonly float Pushing(float into, float whole, int many)
    {
        if (many < 2 || whole <= 0f) return 1f;
        float each = whole / (2 * many - 1), turn = each * 0.4f, deep = 0f;
        for (int k = 0; k < many - 1; k++)
        {
            float from = (2 * k + 1) * each;
            deep = Mathf.Max(deep, Smooth(from - turn * 0.5f, from + turn * 0.5f, into) * (1f - Smooth(from + each - turn * 0.5f, from + each + turn * 0.5f, into)));
        }
        return 1f - (1f - lull) * deep;
    }

    public readonly float PushFrom(int push) => push < pushes
        ? rise + 2 * push * (height - Edge) / (2 * pushes - 1)
        : EyeTo + 2 * (push - pushes) * second / (2 * pushesAfter - 1);

    public readonly float Open(float since) => Smooth(EyeFrom - LightLeads, EyeFrom + LightStays, since) * (1f - Smooth(EyeTo - LightStays, EyeTo + LightLeads, since));

    public readonly float Rain(float since)
    {
        if (since < Middle) return Smooth(-Edge * 0.5f, Edge * 0.5f, since) * (1f - Smooth(EyeFrom - Edge, EyeFrom, since));
        return Smooth(EyeTo, EyeTo + Edge, since) * (1f - Smooth(SecondTo + tail * RainFrom, Over, since));
    }

    public readonly float Holds(float since) => Smooth(-Edge * 0.5f, Edge * 0.5f, since) * (1f - Smooth(SecondTo + tail * 0.5f, Over, since));

    public readonly float Roar(float since)
    {
        float most = Blow(since);
        for (float ahead = RoarHeardFrom; ahead < RoarLeads; ahead += RoarHeardFrom) most = Mathf.Max(most, Blow(since + ahead) * (1f - Mathf.Pow(ahead / RoarLeads, RoarNears)));
        return most;
    }

    public readonly bool Equals(StormShape o) => rise == o.rise && height == o.height && eye == o.eye && second == o.second && tail == o.tail && wall == o.wall && lull == o.lull && pushes == o.pushes && pushesAfter == o.pushesAfter;

    public override readonly bool Equals(object o) => o is StormShape s && Equals(s);

    public override readonly int GetHashCode() => HashCode.Combine(rise, height, eye, second, tail, HashCode.Combine(wall, lull, pushes, pushesAfter));

    public static float Smooth(float a, float b, float x)
    {
        float t = Mathf.Clamp01((x - a) / Mathf.Max(b - a, 1e-3f));
        return t * t * (3f - 2f * t);
    }
}
