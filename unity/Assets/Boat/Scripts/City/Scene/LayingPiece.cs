using System.Collections.Generic;
using UnityEngine;

// One piece of a great city's laying: what it is, where it stands and from how near to how far off it is seen, what a worker makes ready of it (make) and what the drawing thread then does with it (lay, true once nothing of it is left). No piece waits for another, so they may be laid in any order and the city comes out the same (LayingOrder says which is next, LayingRound does it).
public enum LayingKind
{
    Root,
    Ground,
    Quay,
    Block,
    Plain,
    Whole,
    Solid,
    Box,
    Sign,
    Small,
}

public sealed class LayingPiece
{
    public const int NoTile = -1;

    public readonly LayingKind kind;
    public readonly Vector3 at;
    public readonly float half, from, to;
    public readonly string what;
    public int tile = NoTile;
    public string part;
    public System.Action make;
    public System.Func<bool> lay;
    public float key;
    public int was;
    public long bytes;
    public List<PackedMesh> packed;
    public PackedSolid solid;
    public volatile bool made;
    public bool begun, ready, laid;
    public System.Exception failed;

    public LayingPiece(LayingKind kind, Vector3 at, float half, float from, float to, string what) => (this.kind, this.at, this.half, this.from, this.to, this.what) = (kind, at, half, from, to, what);

    public bool Level => kind is LayingKind.Block or LayingKind.Plain or LayingKind.Whole;

    public void Make()
    {
        try
        {
            make?.Invoke();
            long all = solid != null ? solid.at.Length * 12L + solid.triangles.Length * 4L : 0L;
            if (packed != null)
                foreach (var m in packed) all += m.Bytes;
            bytes = all;
        }
        catch (System.Exception e) { failed = e; }
        made = true;
    }
}
