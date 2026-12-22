using System.Collections.Generic;
using UnityEngine;

// A meteor landing on the ice as plain rules (W07; IceStrikes shows it): near the wall it bites the wall, else it shatters the drifting piece it lands on, as the seed and the world's clock say; the bites and shatters counted and the last of each kept.
public static class IceStruck
{
    public enum Struck { Nothing, Bitten, Shattered }

    public const float Looked = 400f;

    static readonly List<IceBreaks.Bite> active = new();
    static readonly List<IceDrift.Piece> near = new();
    static readonly List<Vector3> land = new();
    static readonly List<IslandPlan> islands = new();

    public static int Bitten { get; private set; }

    public static int Shattered { get; private set; }

    public static IceBreaks.Bite? LastBite { get; private set; }

    public static IceBreaks.Shatter? LastShatter { get; private set; }

    public static Struck Landed(int seed, float x, float z, float burst, double world)
    {
        if (IceWall.Line - z > IceDrift.FirstFrom + Looked) return Struck.Nothing;
        IceBreaks.Active(seed, x, Looked, world, active);
        if (IceBreaks.BitesWall(seed, x, z, burst, world, active, out var bite))
        {
            IceBreaks.Add(bite);
            Bitten++;
            LastBite = bite;
            return Struck.Bitten;
        }
        var seen = IceBreaks.SeenNow(seed, x, Looked, world);
        IslandPlan.Near(seed, new Vector2(x, z), Looked + 3000f, islands);
        land.Clear();
        foreach (var i in islands) land.Add(new Vector3(i.centre.x, i.centre.y, i.half));
        IceDrift.Near(seed, new Vector2(x, z), world, burst + Looked * 0.25f, land, near, seen);
        if (!IceBreaks.ShattersPiece(x, z, burst, world, near, out var shatter)) return Struck.Nothing;
        IceBreaks.Add(shatter);
        Shattered++;
        LastShatter = shatter;
        return Struck.Shattered;
    }
}
