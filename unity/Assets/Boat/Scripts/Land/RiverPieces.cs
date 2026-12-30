// A river's stones, wood and walls of rock (#1756, RiverThings) as they are drawn: in squares, at three finenesses, the small left out farther off; the middle one is also what one stands on.
using System.Collections.Generic;
using UnityEngine;

public static class RiverPieces
{
    public sealed class Piece
    {
        public Vector2 corner;
        public readonly List<Vector3> at = new(), normal = new();
        public readonly List<Vector4> tint = new(), more = new();
        public readonly List<int> tris = new();

        public void Empty()
        {
            at.Clear();
            normal.Clear();
            tint.Clear();
            more.Clear();
            tris.Clear();
        }
    }

    public static List<Piece> Made(RiverThings of, int level)
    {
        var by = new SortedDictionary<long, Piece>();
        Piece At(Vector3 p)
        {
            int i = Mathf.FloorToInt(p.x / RiverThings.Square), j = Mathf.FloorToInt(p.z / RiverThings.Square);
            long key = ((long)(j + 4096) << 32) | (uint)(i + 4096);
            if (!by.TryGetValue(key, out var piece)) by[key] = piece = new Piece { corner = new Vector2(i, j) * RiverThings.Square };
            return piece;
        }
        foreach (var s in of.stones)
        {
            float wide = Mathf.Max(s.size.x, s.size.z);
            if (level == 1 && wide < RiverThings.MiddleLeast || level == 2 && wide < RiverThings.FarLeast) continue;
            int cut = level == 0 ? wide > 0.75f ? 2 : 1 : level == 1 && wide > 1f ? 1 : 0;
            RiverStoneShape.Into(At(s.at), s, cut, of.rock);
        }
        foreach (var wall in of.land.walls) RiverStoneShape.Into(At(new Vector3(wall.line[wall.line.Count / 2].x, 0f, wall.line[wall.line.Count / 2].y)), wall, of.rock, level);
        foreach (var face in of.banks.faces)
            for (int k = 0; k + 1 < face.Count; k += RiverBankShape.Columns)
            {
                int last = Mathf.Min(k + RiverBankShape.Columns, face.Count - 1);
                RiverBankShape.Into(At(new Vector3(face[(k + last) / 2].at.x, 0f, face[(k + last) / 2].at.y)), face, k, last, level, of.land.seed + 160);
            }
        foreach (var s in of.banks.turves)
            if (level < 2) RiverBankShape.Turf(At(s.at), s, level == 0 ? 2 : 1);
        if (level == 0)
        {
            foreach (var s in of.banks.stones) RiverStoneShape.Into(At(s.at), s, s.size.x > 0.2f ? 1 : 0, of.rock);
            foreach (var root in of.banks.roots) RiverBankShape.Into(At(root.from), root);
            foreach (var track in of.tracks) RiverLifeShape.Into(At(new Vector3(track.at.x, 0f, track.at.y)), track, of.land);
        }
        foreach (var t in of.trunks)
            if (level == 0 || t.thick > (level == 1 ? 0.07f : 0.25f)) RiverStoneShape.Into(At((t.from + t.to) * 0.5f), t, level);
        return new List<Piece>(by.Values);
    }
}
