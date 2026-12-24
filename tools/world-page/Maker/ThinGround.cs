// The ground of an island the game keeps in a file (the valley isle, the Evening Door), thinned to a grid of heights and a picture for the page, so that the page need not fetch the whole file: written by the maker (Thin), read on the page as the ground the islands' plan is handed.
using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public sealed class ThinGround : IMadeGround
{
    public const int Points = 220;

    public readonly float half;
    public readonly int n;
    public readonly short[] heights;
    public readonly byte[] looks;
    readonly Color[] colours;

    ThinGround(float half, int n, short[] heights, byte[] looks, Color[] colours)
    {
        this.half = half;
        this.n = n;
        this.heights = heights;
        this.looks = looks;
        this.colours = colours;
        foreach (short h in heights) Peak = Mathf.Max(Peak, h * 0.1f);
    }

    public float Peak { get; } = 1f;

    static int LookCount => Enum.GetValues(typeof(MadeLook)).Length;

    public static ThinGround Of(IMadeGround from, float half)
    {
        var heights = new short[Points * Points];
        var looks = new byte[Points * Points];
        var colours = new Color[LookCount];
        for (int k = 0; k < colours.Length; k++) colours[k] = from.Look((MadeLook)k);
        for (int k = 0; k < heights.Length; k++)
        {
            var at = At(k % Points, k / Points, half, Points);
            heights[k] = (short)Mathf.RoundToInt(from.Shape(at, out _, out _, out _) * 10f);
            looks[k] = (byte)from.GroundAt(at);
        }
        return new ThinGround(half, Points, heights, looks, colours);
    }

    static Vector2 At(int i, int j, float half, int n) => new((i + 0.5f) / n * 2f * half - half, half - (j + 0.5f) / n * 2f * half);

    public byte[] Written()
    {
        using var to = new MemoryStream();
        using (var w = new BinaryWriter(to))
        {
            w.Write(half);
            w.Write(n);
            foreach (var c in colours)
            {
                w.Write(c.r);
                w.Write(c.g);
                w.Write(c.b);
            }
            foreach (short h in heights) w.Write(h);
            w.Write(looks);
        }
        return to.ToArray();
    }

    public static ThinGround Read(byte[] bytes)
    {
        using var r = new BinaryReader(new MemoryStream(bytes));
        float half = r.ReadSingle();
        int n = r.ReadInt32();
        var colours = new Color[LookCount];
        for (int k = 0; k < colours.Length; k++) colours[k] = new Color(r.ReadSingle(), r.ReadSingle(), r.ReadSingle(), 1f);
        var heights = new short[n * n];
        for (int k = 0; k < heights.Length; k++) heights[k] = r.ReadInt16();
        return new ThinGround(half, n, heights, r.ReadBytes(n * n), colours);
    }

    public float Shape(Vector2 local, out float coral, out float rock, out float ashore)
    {
        coral = rock = ashore = 0f;
        return HeightIn(heights, n, half, local);
    }

    public static float HeightIn(short[] heights, int n, float half, Vector2 local)
    {
        float x = Mathf.Clamp((local.x + half) / (2f * half) * n - 0.5f, 0f, n - 1.001f), y = Mathf.Clamp((half - local.y) / (2f * half) * n - 0.5f, 0f, n - 1.001f);
        int i = (int)x, j = (int)y, k = j * n + i;
        float u = x - i, v = y - j;
        return 0.1f * Mathf.Lerp(Mathf.Lerp(heights[k], heights[k + 1], u), Mathf.Lerp(heights[k + n], heights[k + n + 1], u), v);
    }

    public MadeLook GroundAt(Vector2 local)
    {
        int i = Mathf.Clamp((int)((local.x + half) / (2f * half) * n), 0, n - 1), j = Mathf.Clamp((int)((half - local.y) / (2f * half) * n), 0, n - 1);
        return (MadeLook)looks[j * n + i];
    }

    public MadeLook UnderAt(Vector2 local, out float sand)
    {
        sand = 0f;
        return GroundAt(local);
    }

    public Vector3 WayAt(Vector2 local) => Vector3.zero;

    public Color Look(MadeLook look) => colours[(int)look];

    public Color Look(MadeLook look, Vector2 local) => Look(look);

    public Color LookAt(Vector2 local) => Look(GroundAt(local));

    public Color Stone(IslandRocks.Kind kind) => Look(MadeLook.Cliff);

    public IReadOnlyList<WornPath> WornPaths(int seed) => Array.Empty<WornPath>();
}
