// Many still pieces of one material drawn as a few things (#1647): the pieces that stand in one wide square of an island share one list of corners, and the square's list of triangles is written again only when one of its pieces comes, goes or is hidden, so what is not to be seen costs neither a draw nor a triangle. Which shape of a thing is shown is its owner's to say, and which of its triangles (Keep). Plain sums; the meshes are JoinedDrawn's.
using System;
using System.Collections.Generic;
using UnityEngine;

public sealed class JoinedPieces
{
    public sealed class Group
    {
        internal readonly List<int> pieces = new();

        public Vector3 lo = Vector3.one * float.MaxValue, hi = Vector3.one * float.MinValue;
        public bool stale;

        public int Corners { get; internal set; }
        public int Wanted { get; internal set; }
        public int Most { get; internal set; }
        public IReadOnlyList<int> Pieces => pieces;
    }

    struct Piece
    {
        public int group, first;
        public int[] tris;
        public Vector3 lo, hi;
        public bool shown;
        public uint[] only;
        public int wanted;
    }

    public readonly float square;
    readonly List<Piece> pieces = new();
    readonly List<Group> groups = new();
    readonly Dictionary<(int, int), int> at = new();

    public JoinedPieces(float square) => this.square = square;

    public IReadOnlyList<Group> Groups => groups;

    public int Count => pieces.Count;

    public int GroupOf(int piece) => pieces[piece].group;

    public int FirstOf(int piece) => pieces[piece].first;

    public bool Shown(int piece) => pieces[piece].shown;

    public int Add(Vector3 lo, Vector3 hi, int corners, int[] tris)
    {
        var middle = (lo + hi) * 0.5f;
        var key = (Mathf.FloorToInt(middle.x / square), Mathf.FloorToInt(middle.z / square));
        if (!at.TryGetValue(key, out int g))
        {
            at[key] = g = groups.Count;
            groups.Add(new Group());
        }
        var group = groups[g];
        int piece = pieces.Count;
        pieces.Add(new Piece { group = g, first = group.Corners, tris = tris, lo = lo, hi = hi, wanted = tris.Length });
        group.pieces.Add(piece);
        group.Corners += corners;
        group.Most += tris.Length;
        return piece;
    }

    public void Show(int piece, bool shown)
    {
        var p = pieces[piece];
        if (p.shown == shown) return;
        p.shown = shown;
        pieces[piece] = p;
        var group = groups[p.group];
        group.Wanted += shown ? p.wanted : -p.wanted;
        group.stale = true;
    }

    public void Keep(int piece, uint[] only, int triangles)
    {
        var p = pieces[piece];
        if (p.only == only) return;
        int was = p.wanted;
        p.only = only;
        p.wanted = only == null ? p.tris.Length : triangles * 3;
        pieces[piece] = p;
        if (!p.shown) return;
        var group = groups[p.group];
        group.Wanted += p.wanted - was;
        group.stale = true;
    }

    public int Write(Group group, int[] into)
    {
        int n = 0;
        group.stale = false;
        group.lo = Vector3.one * float.MaxValue;
        group.hi = Vector3.one * float.MinValue;
        foreach (int k in group.pieces)
        {
            var p = pieces[k];
            if (!p.shown || p.wanted == 0) continue;
            n = p.only == null ? All(p, into, n) : Kept(p, into, n);
            group.lo = Vector3.Min(group.lo, p.lo);
            group.hi = Vector3.Max(group.hi, p.hi);
        }
        return n;
    }

    static int All(in Piece p, int[] into, int n)
    {
        foreach (int v in p.tris) into[n++] = p.first + v;
        return n;
    }

    static int Kept(in Piece p, int[] into, int n)
    {
        for (int t = 0; t < p.tris.Length; t += 3)
        {
            if (!SunStretches.Has(p.only, t / 3)) continue;
            for (int c = 0; c < 3; c++) into[n++] = p.first + p.tris[t + c];
        }
        return n;
    }
}
