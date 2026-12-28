using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;

// The city under the sea made ready off the main thread (brief 361): each piece's corners in the order its shader reads them (the rock's way after its colour, as the broken cliffs have it), short faces where they fit, what a body meets apart, and where every small thing stands.
[StructLayout(LayoutKind.Sequential)]
public struct DeepRockCorner
{
    public Vector3 at;
    public Color32 colour, way, light, what;

    public static DeepRockCorner Of(in DeepCorner c)
    {
        static byte Half(uint eight) => (byte)((sbyte)eight + 128);
        return new DeepRockCorner { at = c.at, colour = c.colour, way = new Color32(Half(c.way), Half(c.way >> 8), Half(c.way >> 16), 255), light = c.light, what = c.what };
    }
}

public sealed class DeepReady
{
    public DeepPiece piece;
    public DeepRockCorner[] rock;
    public DeepCorner[] house;
    public ushort[] few;
    public int[] many;
    public Vector3[] metAt;
    public int[] metFaces;

    public int Corners { get; private set; }

    public static bool IsRock(DeepPart part) => part is DeepPart.Rock or DeepPart.RockFar;

    public DeepReady(DeepPiece p)
    {
        piece = p;
        Corners = p.corners.Length;
        if (IsRock(p.part)) rock = Array.ConvertAll(p.corners, c => DeepRockCorner.Of(c));
        else house = p.corners;
        if (Corners <= ushort.MaxValue) few = Array.ConvertAll(p.faces, f => (ushort)f);
        else many = p.faces;
        if (p.Meets) (metAt, metFaces) = Met(p);
        p.corners = null;
        p.faces = null;
    }

    static (Vector3[], int[]) Met(DeepPiece p)
    {
        var faces = new int[p.met];
        Array.Copy(p.faces, faces, p.met);
        int last = 0;
        foreach (int f in faces) last = Math.Max(last, f);
        var at = new Vector3[last + 1];
        for (int i = 0; i < at.Length; i++) at[i] = p.corners[i].at;
        return (at, faces);
    }
}

public sealed class DeepOpened
{
    public readonly DeepKept kept;
    public readonly DeepReady[] pieces;
    public readonly Matrix4x4[][] stood;
    public readonly List<(string name, DeepShape near, DeepShape far, DeepShape speck)> shapes;

    public DeepOpened(DeepKept kept)
    {
        this.kept = kept;
        pieces = new DeepReady[kept.pieces.Count];
        LowWork.For(0, pieces.Length, i => pieces[i] = new DeepReady(kept.pieces[i]));
        stood = new Matrix4x4[kept.things.Length][];
        LowWork.For(0, stood.Length, i => stood[i] = Array.ConvertAll(kept.things[i].ones, o => DeepPicked.Stood(o, DeepPicked.Kelp(kept.things[i].shape))));
        shapes = DeepShapes.All();
    }
}
