using System.Collections.Generic;
using UnityEngine;

// A meteor landing on the ice (W07, Ice/IceBreaks): where it lands on the ice wall's face or on its top near the edge, it bites the face (IceBreaks.BitesWall, kept in IceBreaks; IceCalvings plays its slab breaking off, its splash, cloud and ring, and the wall draws the dent and fills it back); where it lands on a piece of drifting ice, the piece shatters (IceBreaks.ShattersPiece) in a burst of ice, its fragments drifting on. Every peer runs it from the same strike at the strike's own landing time, so both see the same bite; ICE lines in the log.
public static class IceStrikes
{
    public const float Looked = 400f;

    static readonly List<IceBreaks.Bite> active = new();
    static readonly List<IceDrift.Piece> near = new();
    static readonly List<Vector3> land = new();
    static readonly List<IslandPlan> islands = new();

    public static int Bitten { get; private set; }

    public static int Shattered { get; private set; }

    public static IceBreaks.Bite? LastBite { get; private set; }

    public static IceBreaks.Shatter? LastShatter { get; private set; }

    public static void Landed(float x, float z, float burst, double world)
    {
        if (!FarFaces.Filled) return;
        if (IceWall.Line - z > IceDrift.FirstFrom + Looked) return;
        int seed = FarFaces.Islands.Seed;
        IceBreaks.Active(seed, x, Looked, world, active);
        if (IceBreaks.BitesWall(seed, x, z, burst, world, active, out var bite))
        {
            IceBreaks.Add(bite);
            Bitten++;
            LastBite = bite;
            Debug.Log($"ICE bitten by a meteor at ({x:0.0}, {z:0.0}) world {world:0.0}: {bite.width:0} m wide, {bite.depth:0} m deep, {IceBreaks.ChunkCount(bite)} chunks, filled in {IceBreaks.FillsIn(bite.depth) / 60f:0.0} min");
            return;
        }
        var seen = IceBreaks.SeenNow(seed, x, Looked, world);
        IslandPlan.Near(seed, new Vector2(x, z), Looked + 3000f, islands);
        land.Clear();
        foreach (var i in islands) land.Add(new Vector3(i.centre.x, i.centre.y, i.half));
        IceDrift.Near(seed, new Vector2(x, z), world, burst + Looked * 0.25f, land, near, seen);
        if (!IceBreaks.ShattersPiece(x, z, burst, world, near, out var shatter)) return;
        IceBreaks.Add(shatter);
        Shattered++;
        LastShatter = shatter;
        var p = shatter.piece;
        var at = new Vector3(IceDrift.XAt(p.u, world), 0f, p.z);
        MeteorLooks.IceCloud(at + Vector3.up * (0.5f * p.top), p.size * 1.4f, Mathf.Min(40f, 6f + p.top * 1.5f), 3f);
        MeteorLooks.Chips(at + Vector3.up * p.top, p.size, 1.5f);
        Debug.Log($"ICE a {p.kind} of {p.size:0.0} m shattered by a meteor at ({at.x:0.0}, {at.z:0.0}) world {world:0.0}: {(p.size < IceBreaks.GoneBelow ? "gone in the splash" : "its fragments drifting on")}");
    }
}
