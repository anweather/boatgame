using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// A piece of an island's own rock from its solid (briefs 406 and 421): skinned at the piece's fineness, its corners painted by the island's own look, what lies under the ground left out, a curtain hung round it, and at the two fine sizes the same triangles as what one stands on and bumps into. For the islands of spires and the islands cut in two.
public static class SolidPiece
{
    public static Vector3 Out(Func<Vector3, float> rock, Vector3 p, float e)
    {
        float x = rock(p + Vector3.right * e) - rock(p - Vector3.right * e), y = rock(p + Vector3.up * e) - rock(p - Vector3.up * e), z = rock(p + Vector3.forward * e) - rock(p - Vector3.forward * e);
        var way = new Vector3(-x, -y, -z);
        return way.sqrMagnitude > 1e-12f ? way.normalized : Vector3.up;
    }

    public static CliffPiece Of(CliffKey key, Func<Vector3, float> rock, Func<Vector3, Vector3, Color32> look, Func<Vector3, bool> under, Func<Vector3, bool> othersFloor, out CliffSolid met)
    {
        float cell = key.Cell;
        var skin = GorgeSkin.Made(rock, key.Lo, cell);
        var piece = new CliffPiece { key = key, raw = skin.tris.Count / 3, lo = Vector3.one * float.MaxValue, hi = Vector3.one * float.MinValue };
        var part = new RockPart();
        var place = new int[skin.at.Count];
        int Placed(int v)
        {
            if (place[v] > 0) return place[v] - 1;
            var p = skin.at[v];
            var way = Out(rock, p, Mathf.Min(0.5f, cell * 0.3f));
            part.corners.Add(new CliffPiece.Corner { at = p, way = CliffPiece.Packed(way), look = look(p, way) });
            place[v] = part.corners.Count;
            return place[v] - 1;
        }
        for (int t = 0; t < skin.tris.Count; t += 3)
        {
            if (under(skin.at[skin.tris[t]]) && under(skin.at[skin.tris[t + 1]]) && under(skin.at[skin.tris[t + 2]])) continue;
            for (int c = 0; c < 3; c++) part.tris.Add(Placed(skin.tris[t + c]));
        }
        met = key.level is CliffKey.Feet or CliffKey.Near ? Solid(key, part, othersFloor) : null;
        part.curtain = part.tris.Count;
        part.Hang(cell);
        foreach (var c in part.corners) (piece.lo, piece.hi) = (Vector3.Min(piece.lo, c.at), Vector3.Max(piece.hi, c.at));
        if (part.corners.Count == 0) piece.lo = piece.hi = key.Middle;
        piece.rock = part.Done();
        piece.ground = new RockPart().Done();
        return piece;
    }

    static CliffSolid Solid(CliffKey key, RockPart part, Func<Vector3, bool> othersFloor)
    {
        var tris = new List<int>(part.tris.Count);
        var lo = Vector3.one * float.MaxValue;
        var hi = Vector3.one * float.MinValue;
        for (int t = 0; t < part.tris.Count; t += 3)
        {
            if (othersFloor((part.corners[part.tris[t]].at + part.corners[part.tris[t + 1]].at + part.corners[part.tris[t + 2]].at) / 3f)) continue;
            for (int c = 0; c < 3; c++)
            {
                tris.Add(part.tris[t + c]);
                (lo, hi) = (Vector3.Min(lo, part.corners[part.tris[t + c]].at), Vector3.Max(hi, part.corners[part.tris[t + c]].at));
            }
        }
        if (tris.Count == 0) lo = hi = key.Middle;
        return new CliffSolid { key = key, at = part.corners.Select(c => c.at).ToArray(), tris = tris.ToArray(), lo = lo, hi = hi, stones = new List<CliffStone>() };
    }
}
