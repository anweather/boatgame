using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using UnityEngine;

// The pass through broken ledges kept in a file (704), for working it out takes a quarter of a minute: the ground's heights on its grid, the seat, what was left there, and the rock's skin in quarters at three finenesses, each corner with its place, its way, its bed's tone, how near the ground, how open and how much sky it sees. `node tools/ledges-page/keep.mjs` writes it anew; the game only reads it.
public sealed class LedgesKept
{
    public const string FolderName = "Ledges", FileName = "pass.bin";
    public const float Fine = 0.002f, GridFine = 0.004f;
    public const int Mark = 70401;

    public sealed class Piece
    {
        public Vector3[] at, normal;
        public Color32[] told;
        public int[] tris;
    }

    public int seed;
    public float[] bare;
    public Vector3 seat, left;
    public Piece[][] levels;

    static short Short(float v, float by) => (short)Mathf.Clamp(Mathf.RoundToInt(v / by), -32767, 32767);

    static byte Byte(float v) => (byte)Mathf.Clamp(Mathf.RoundToInt(v * 255f), 0, 255);

    public static Piece[] Quartered(LedgesSkin skin, Vector2 about)
    {
        var of = new List<int>[] { new(), new(), new(), new() };
        for (int t = 0; t < skin.tris.Count; t++)
        {
            var first = skin.verts[skin.tris[t / 3 * 3]];
            of[(first.x > about.x ? 1 : 0) + (first.z > about.y ? 2 : 0)].Add(skin.tris[t]);
        }
        return System.Array.ConvertAll(of, corners => PieceOf(skin, corners));
    }

    static Piece PieceOf(LedgesSkin skin, List<int> corners)
    {
        var own = new Dictionary<int, int>();
        var from = new List<int>();
        var tris = new int[corners.Count];
        for (int k = 0; k < tris.Length; k++)
        {
            if (own.TryAdd(corners[k], from.Count)) from.Add(corners[k]);
            tris[k] = own[corners[k]];
        }
        Color32 Said(int v)
        {
            var c = skin.told[v];
            return new Color32(Byte(c.r), Byte(c.g), Byte(c.b), Byte(c.a));
        }
        return new Piece { at = from.ConvertAll(v => skin.verts[v]).ToArray(), normal = from.ConvertAll(v => skin.normals[v]).ToArray(), told = from.ConvertAll(Said).ToArray(), tris = tris };
    }

    public void Write(Stream into)
    {
        using var packed = new GZipStream(into, System.IO.Compression.CompressionLevel.Optimal);
        using var w = new BinaryWriter(packed);
        w.Write(Mark);
        w.Write(seed);
        w.Write(bare.Length);
        foreach (float h in bare) w.Write(Short(h, GridFine));
        foreach (var p in new[] { seat, left })
            for (int k = 0; k < 3; k++) w.Write(p[k]);
        w.Write(levels.Length);
        foreach (var level in levels)
            foreach (var piece in level) Write(w, piece);
    }

    static void Write(BinaryWriter w, Piece piece)
    {
        w.Write(piece.at.Length);
        w.Write(piece.tris.Length);
        for (int axis = 0; axis < 3; axis++)
            foreach (var p in piece.at) w.Write(Short(p[axis], Fine));
        for (int axis = 0; axis < 3; axis++)
            foreach (var n in piece.normal) w.Write((sbyte)Mathf.RoundToInt(n[axis] * 127f));
        foreach (var c in piece.told)
        {
            w.Write(c.r);
            w.Write(c.g);
            w.Write(c.b);
            w.Write(c.a);
        }
        int before = 0;
        foreach (int t in piece.tris)
        {
            w.Write(t - before);
            before = t;
        }
    }

    public static LedgesKept Read(Stream from)
    {
        using var packed = new GZipStream(from, CompressionMode.Decompress);
        using var r = new BinaryReader(packed);
        if (r.ReadInt32() != Mark) return null;
        var kept = new LedgesKept { seed = r.ReadInt32(), bare = new float[r.ReadInt32()] };
        for (int k = 0; k < kept.bare.Length; k++) kept.bare[k] = r.ReadInt16() * GridFine;
        Vector3 Place() => new(r.ReadSingle(), r.ReadSingle(), r.ReadSingle());
        (kept.seat, kept.left) = (Place(), Place());
        kept.levels = new Piece[r.ReadInt32()][];
        for (int l = 0; l < kept.levels.Length; l++)
        {
            kept.levels[l] = new Piece[4];
            for (int q = 0; q < 4; q++) kept.levels[l][q] = PieceFrom(r);
        }
        return kept;
    }

    static Piece PieceFrom(BinaryReader r)
    {
        int many = r.ReadInt32(), corners = r.ReadInt32();
        var piece = new Piece { at = new Vector3[many], normal = new Vector3[many], told = new Color32[many], tris = new int[corners] };
        for (int axis = 0; axis < 3; axis++)
            for (int k = 0; k < many; k++) piece.at[k][axis] = r.ReadInt16() * Fine;
        for (int axis = 0; axis < 3; axis++)
            for (int k = 0; k < many; k++) piece.normal[k][axis] = r.ReadSByte() / 127f;
        for (int k = 0; k < many; k++) piece.told[k] = new Color32(r.ReadByte(), r.ReadByte(), r.ReadByte(), r.ReadByte());
        int before = 0;
        for (int k = 0; k < corners; k++) piece.tris[k] = before += r.ReadInt32();
        return piece;
    }

    public static LedgesKept Read(string folder)
    {
        string file = folder == null ? null : Path.Combine(folder, FolderName, FileName);
        if (file == null || !File.Exists(file)) return null;
        using var from = File.OpenRead(file);
        return Read(from);
    }
}
