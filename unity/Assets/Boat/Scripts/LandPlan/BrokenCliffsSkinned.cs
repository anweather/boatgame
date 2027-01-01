// The near skins the second look for hollows walks (BrokenCliffsWedged), made once and made again only where the rock has changed (brief 722): a stone laid asks for the nine tiles round it anew, but most of their chunks have no new stone by them and the same rock standing in them, and a chunk's skin is made of nothing else. So each skin is kept with the stones it was made among and what stood in it; while both are the same it is taken as it was.
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public sealed partial class BrokenCliffs
{
    sealed class Skinned
    {
        public WedgedStones among;
        public ulong[] stood;
        public WalkedColumns.Solid solid;
    }

    const float StonesReach = 4f;

    Dictionary<(int x, int y, int z), Skinned> skinned;
    Dictionary<(int x, int z), (float lo, float hi)> spansNear;

    public int SkinsAsked { get; private set; }
    public int SkinsMade { get; private set; }

    void SkinsLetGo() => (skinned, spansNear) = (null, null);

    List<(int x, int y, int z)> NearChunks(HashSet<(int x, int z)> wanted)
    {
        spansNear ??= BrokenSkin.Spans(this, 1f);
        var spans = new Dictionary<(int x, int z), (float lo, float hi)>();
        foreach (var at in wanted)
            if (spansNear.TryGetValue(at, out var span)) spans[at] = span;
        return BrokenSkin.Chunks(this, 1f, spans);
    }

    bool SameStonesBy((int x, int y, int z) at, WedgedStones then)
    {
        float size = BrokenSkin.Size(1f);
        return WedgedStones.Same(then, wedged, Mathf.FloorToInt(at.x * size - StonesReach), Mathf.FloorToInt(at.z * size - StonesReach), Mathf.CeilToInt((at.x + 1) * size + StonesReach), Mathf.CeilToInt((at.z + 1) * size + StonesReach));
    }

    Skinned SkinnedNow((int x, int y, int z) at, Skinned had)
    {
        var stood = BrokenSkin.Stood(this, 1f, at.x, at.y, at.z);
        if (had != null && stood.AsSpan().SequenceEqual(had.stood) && SameStonesBy(at, had.among)) return new Skinned { among = wedged, stood = had.stood, solid = had.solid };
        var (corners, tris) = CliffPiece.Underfoot(this, new CliffKey(CliffKey.Near, at.x, at.y, at.z));
        var solid = new WalkedColumns.Solid(Rock, tris.Length);
        solid.Mesh(corners, tris);
        return new Skinned { among = wedged, stood = stood, solid = solid };
    }

    Dictionary<(int x, int z), List<WalkedColumns.Solid>> WholeSkinsOver(List<Look> looks, Dictionary<(int x, int z), List<WalkedColumns.Solid>> kept)
    {
        var wanted = new HashSet<(int x, int z)>(looks.SelectMany(l => ChunksUnder(l, 0f)).Where(at => !kept.ContainsKey(at)));
        if (wanted.Count == 0) return kept;
        foreach (var at in wanted) kept[at] = new List<WalkedColumns.Solid>();
        skinned ??= new Dictionary<(int x, int y, int z), Skinned>();
        var asked = NearChunks(wanted);
        var now = new Skinned[asked.Count];
        LowWork.For(0, now.Length, k => now[k] = SkinnedNow(asked[k], skinned.GetValueOrDefault(asked[k])));
        SkinsAsked += now.Length;
        for (int k = 0; k < now.Length; k++)
        {
            if (skinned.GetValueOrDefault(asked[k])?.solid != now[k].solid) SkinsMade++;
            skinned[asked[k]] = now[k];
            kept[(asked[k].x, asked[k].z)].Add(now[k].solid);
        }
        return kept;
    }
}
