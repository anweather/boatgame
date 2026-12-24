using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// What the rocks of the islands that are one solid share (briefs 421 and 440, SolidPiece): the ground's own grid beside them, nothing loose and no holes, and their pieces listed in the cliffs' four finenesses, coarse for all of it and finer only where its island says somebody comes.
public abstract class SolidCliffs : IBrokenRock, IBeddedRock
{
    public const float Sunk = 2.5f, RoomBeside = 1f;

    static readonly (CliffKey, CliffSolid)[] None = new (CliffKey, CliffSolid)[0];

    readonly float[] heights;
    readonly int n;
    readonly float step, half;

    protected SolidCliffs(float[] heights, int n, float step, float half) => (this.heights, this.n, this.step, this.half) = ((float[])heights.Clone(), n, step, half);

    public abstract float Solid(Vector3 p);
    protected abstract bool Bare(Vector2 p);
    public abstract Color32 Look(Vector3 p, Vector3 way);

    public RockChunks Chunks { get; protected set; }
    public LooseStones Stones => null;
    public IReadOnlyList<FreshScar> Scars => Array.Empty<FreshScar>();
    public IReadOnlyList<(CliffKey key, CliffSolid solid)> Standing() => None;
    public bool Hole(int i, int j) => false;
    public bool InHole(float x, float z) => false;

    public bool Changed(float x, float z)
    {
        if (Bare(new Vector2(x, z))) return true;
        float drawn = Drawn(x, z);
        return Solid(new Vector3(x, drawn + 1f, z)) > -RoomBeside || Solid(new Vector3(x, drawn + 4f, z)) > -RoomBeside;
    }

    public float TopAt(float x, float z, float from = float.MaxValue) => Drawn(x, z);
    public float StandsAt(float x, float z) => Drawn(x, z);
    public bool Seated(ref Vector3 at) => !Changed(at.x, at.z);

    public float Drawn(float x, float z)
    {
        float u = Mathf.Clamp((x + half) / step, 0f, n - 1.001f), v = Mathf.Clamp((z + half) / step, 0f, n - 1.001f);
        int i = (int)u, j = (int)v, k = j * n + i;
        return IslandPlan.Between(heights[k], heights[k + 1], heights[k + n], heights[k + n + 1], u - i, v - j);
    }

    protected float Open(Vector3 p, Vector3 way) => 1f - Mathf.Clamp01((Solid(p + way * 5f) + 5f) / 9f) * 0.4f - Mathf.Clamp01((Solid(p + way * 15f) + 14f) / 18f) * 0.4f;

    protected static Color32 Painted(float wet, float tone, byte kind, float open) => new((byte)(int)(255f * wet), (byte)(int)(255f * tone), kind, (byte)(int)(255f * open));

    public CliffPiece Piece(CliffKey key, out CliffSolid met) => SolidPiece.Of(key, Solid, Look, Under, Nowhere, out met);

    static bool Nowhere(Vector3 p) => false;

    bool Under(Vector3 local) => local.y < Drawn(local.x, local.z) - Sunk;
}

public sealed class SolidChunks : RockChunks
{
    public delegate (float low, float top) Walls(Vector2 lo, float size);

    public static readonly (float low, float top) Nothing = (0f, -1000f);

    public SolidChunks(Func<Vector3, float> rock, float half, Walls walled, Func<CliffKey, bool> reached)
    {
        var asked = Shown(half, walled).ToArray();
        for (int level = 0; level < CliffKey.Levels; level++)
        {
            var tried = asked;
            var meets = new bool[tried.Length];
            LowWork.For(0, tried.Length, k => meets[k] = GorgeSkin.Meets(rock, tried[k].Lo, tried[k].Size));
            var found = tried.Where((_, k) => meets[k]).ToList();
            List(level, found);
            if (level == CliffKey.Finest) break;
            asked = found.Where(reached).SelectMany(key => Enumerable.Range(0, 8).Select(key.Finer)).ToArray();
        }
    }

    static IEnumerable<CliffKey> Shown(float half, Walls walled)
    {
        float size = CliffKey.CellOf(CliffKey.Coarsest) * GorgeSkin.Cells;
        int m = Mathf.CeilToInt(half / size);
        var kept = new (float low, float top)[4 * m * m];
        LowWork.For(0, kept.Length, k => kept[k] = walled(new Vector2(k % (2 * m) - m, k / (2 * m) - m) * size, size));
        for (int k = 0; k < kept.Length; k++)
            for (int y = Mathf.FloorToInt((Mathf.Max(kept[k].low, -30f) - 8f) / size); y <= Mathf.FloorToInt((kept[k].top + 12f) / size); y++) yield return new CliffKey(CliffKey.Coarsest, k % (2 * m) - m, y, k / (2 * m) - m);
    }

    public static bool AtTheFeet(CliffKey key, float over, Func<Vector2, float> ground)
    {
        for (int c = 0; c < 9; c++)
        {
            float land = Mathf.Max(ground(new Vector2(key.Lo.x + key.Size * 0.5f * (c % 3), key.Lo.z + key.Size * 0.5f * (c / 3))), -4f);
            if (key.Lo.y < land + over && key.Lo.y + key.Size > land - 6f) return true;
        }
        return false;
    }

    public override int KeptTo => CliffKey.Feet;
    public override bool Solids => true;
    public override CliffKey Over(CliffKey key) => key.Coarser;
    public override float Away(CliffKey key, Vector3 eye) => key.Away(eye);
    public override float Within(CliffKey key) => GorgeChunks.DrawnWithin[key.level];
    public override float Till(CliffKey key) => GorgeChunks.DrawnTill[key.level];
}
