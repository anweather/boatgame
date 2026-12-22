using System;
using System.Collections.Generic;
using UnityEngine;

// The lull before a great storm's rogue (#1521, behind -rogue-lull): the rogue robs its neighbours as it gathers, so over the last Begins to Full seconds before its peak the sea's own waves near its length (within Width of it, as a share) stand lower, to Floor of their height, within Inner lengths of its path (from where it rises to Beyond a length past its focus) and fading out to Outer lengths, and come back over Returns seconds after it peaks. A pure function of the rogue's place, way, length and peak time, in + - * / and sqrt alone, so every machine has the same lull. RogueLulls holds the lulls of the rogues raised here; the sea multiplies each wave by the share (SeaWaves.Share, SeaWaves.hlsl SeaLull), the foam's breaking too.
public readonly struct RogueLull : IEquatable<RogueLull>
{
    public const string Flag = "-rogue-lull";
    public const double Floor = 0.5, Begins = 40.0, Full = 28.0, Returns = 20.0, Inner = 1.5, Outer = 3.0, Beyond = 1.0, Width = 0.45;

    public readonly double FromX, FromZ, ToX, ToZ, Length, Peak;

    public RogueLull(double focusX, double focusZ, double wayX, double wayZ, double startRadius, double length, double peakSeconds)
    {
        double n = Math.Sqrt(wayX * wayX + wayZ * wayZ);
        double ux = n > 1e-9 ? wayX / n : 0.0, uz = n > 1e-9 ? wayZ / n : 1.0;
        FromX = focusX + ux * startRadius;
        FromZ = focusZ + uz * startRadius;
        ToX = focusX - ux * Beyond * length;
        ToZ = focusZ - uz * Beyond * length;
        Length = length;
        Peak = peakSeconds;
    }

    public double Depth(double seconds)
    {
        double t = seconds - Peak;
        return (1.0 - Floor) * Smooth(-Begins, -Full, t) * (1.0 - Smooth(0.0, Returns, t));
    }

    public bool Over(double seconds) => seconds >= Peak + Returns;

    public double FromPath(double x, double z)
    {
        double abX = ToX - FromX, abZ = ToZ - FromZ, apX = x - FromX, apZ = z - FromZ;
        double ab = abX * abX + abZ * abZ;
        double u = ab > 1e-9 ? Math.Max(0.0, Math.Min(1.0, (apX * abX + apZ * abZ) / ab)) : 0.0;
        double dx = apX - abX * u, dz = apZ - abZ * u;
        return Math.Sqrt(dx * dx + dz * dz);
    }

    public double Near(double x, double z) => 1.0 - Smooth(Inner * Length, Outer * Length, FromPath(x, z));

    public double OfLength(double wavelength) => 1.0 - Smooth(0.0, Width, Math.Abs(wavelength / Length - 1.0));

    public double ShareAt(double x, double z, double seconds, double wavelength) => 1.0 - Depth(seconds) * Near(x, z) * OfLength(wavelength);

    public static double Smooth(double a, double b, double x)
    {
        double t = Math.Max(0.0, Math.Min(1.0, (x - a) / (b - a)));
        return t * t * (3.0 - 2.0 * t);
    }

    public bool Equals(RogueLull o) => FromX == o.FromX && FromZ == o.FromZ && ToX == o.ToX && ToZ == o.ToZ && Length == o.Length && Peak == o.Peak;

    public override bool Equals(object o) => o is RogueLull l && Equals(l);

    public override int GetHashCode() => HashCode.Combine(FromX, FromZ, Length, Peak);
}

public sealed class RogueLulls
{
    public static readonly bool On = CommandLine.Has(RogueLull.Flag);
    public static readonly RogueLulls Here = new();
    public const int MostDrawn = 2, Packed = MostDrawn * 3;

    readonly List<RogueLull> raised = new();
    readonly RogueLull[] now = new RogueLull[MostDrawn];
    readonly double[] depthNow = new double[MostDrawn];

    public int Count { get; private set; }

    public int Raised => raised.Count;

    public void Add(RogueLull lull)
    {
        if (!raised.Contains(lull)) raised.Add(lull);
    }

    public void Clear()
    {
        raised.Clear();
        Count = 0;
    }

    public void Step(double seconds)
    {
        raised.RemoveAll(l => l.Over(seconds));
        Count = 0;
        foreach (var l in raised)
        {
            if (Count >= MostDrawn) break;
            double d = l.Depth(seconds);
            if (d <= 0.0) continue;
            now[Count] = l;
            depthNow[Count] = d;
            Count++;
        }
    }

    public float ShareAt(Vector2 world, float k)
    {
        double share = 1.0, wavelength = 2.0 * Math.PI / Math.Max(k, 1e-6f);
        for (int i = 0; i < Count; i++)
            share *= 1.0 - depthNow[i] * now[i].Near(world.x, world.y) * now[i].OfLength(wavelength);
        return (float)share;
    }

    public void Pack(Vector4[] into)
    {
        Array.Clear(into, 0, Packed);
        for (int i = 0; i < Count; i++)
        {
            var l = now[i];
            into[i * 3] = new Vector4((float)l.FromX, (float)l.FromZ, (float)l.ToX, (float)l.ToZ);
            into[i * 3 + 1] = new Vector4((float)(RogueLull.Inner * l.Length), (float)(RogueLull.Outer * l.Length), (float)depthNow[i], (float)l.Length);
            into[i * 3 + 2] = new Vector4((float)RogueLull.Width, 0f, 0f, 0f);
        }
    }
}
