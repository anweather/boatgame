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

        public int burnsFrom, burnsTo;

        public void Empty()
        {
            at.Clear();
            normal.Clear();
            tint.Clear();
            more.Clear();
            tris.Clear();
            burnsFrom = burnsTo = 0;
        }
    }

    public sealed class Lot
    {
        public Vector2 corner;
        internal readonly List<RiverLies> stones = new(), turves = new(), bankStones = new();
        internal readonly List<RiverWall> walls = new();
        internal readonly List<(List<RiverBankColumn> face, int first, int last)> faces = new();
        internal readonly List<RiverRoot> roots = new();
        internal readonly List<RiverTrack> tracks = new();
        internal readonly List<RiverTrunk> trunks = new();
    }

    public static List<Lot> Sorted(RiverThings of)
    {
        var by = new SortedDictionary<long, Lot>();
        Lot At(float x, float z)
        {
            int i = Mathf.FloorToInt(x / RiverThings.Square), j = Mathf.FloorToInt(z / RiverThings.Square);
            long key = ((long)(j + 4096) << 32) | (uint)(i + 4096);
            if (!by.TryGetValue(key, out var lot)) by[key] = lot = new Lot { corner = new Vector2(i, j) * RiverThings.Square };
            return lot;
        }
        foreach (var s in of.stones) At(s.at.x, s.at.z).stones.Add(s);
        foreach (var wall in of.land.walls)
            if (!wall.inTheCliffs) At(wall.line[wall.line.Count / 2].x, wall.line[wall.line.Count / 2].y).walls.Add(wall);
        foreach (var face in of.banks.faces)
            for (int k = 0; k + 1 < face.Count; k += RiverBankShape.Columns)
            {
                int last = Mathf.Min(k + RiverBankShape.Columns, face.Count - 1);
                At(face[(k + last) / 2].at.x, face[(k + last) / 2].at.y).faces.Add((face, k, last));
            }
        foreach (var s in of.banks.turves) At(s.at.x, s.at.z).turves.Add(s);
        foreach (var s in of.banks.stones) At(s.at.x, s.at.z).bankStones.Add(s);
        foreach (var root in of.banks.roots) At(root.from.x, root.from.z).roots.Add(root);
        foreach (var track in of.tracks) At(track.at.x, track.at.y).tracks.Add(track);
        foreach (var t in of.trunks) At((t.from.x + t.to.x) * 0.5f, (t.from.z + t.to.z) * 0.5f).trunks.Add(t);
        return new List<Lot>(by.Values);
    }

    public static Piece Made(RiverThings of, Lot lot, int level)
    {
        var piece = new Piece { corner = lot.corner };
        foreach (var s in lot.stones)
        {
            float wide = Mathf.Max(s.size.x, s.size.z);
            if (level == 1 && wide < RiverThings.MiddleLeast || level == 2 && wide < RiverThings.FarLeast) continue;
            int cut = level == 0 ? wide > 0.75f ? 2 : 1 : level == 1 && wide > 1f ? 1 : 0;
            if (s.great)
            {
                GreatBlockShape.Into(piece, of.land.great, s, 3 - level);
                continue;
            }
            RiverStoneShape.Into(piece, s, cut, of.rock);
        }
        foreach (var wall in lot.walls)
            if (wall.great != null)
            {
                GreatFallShape.Into(piece, wall.great, of.land, level);
                OldFireShape.Into(piece, wall.great.old, of.rock, level);
            }
            else RiverWallShape.Into(piece, wall, of.rock, level);
        foreach (var (face, first, last) in lot.faces) RiverBankShape.Into(piece, face, first, last, level, of.land.seed + RiverBanks.FaceSeed);
        foreach (var s in lot.turves)
            if (level < 2) RiverBankShape.Turf(piece, s, level == 0 ? 2 : 1);
        if (level == 0)
        {
            foreach (var s in lot.bankStones) RiverStoneShape.Into(piece, s, s.size.x > 0.2f ? 1 : 0, of.rock);
            foreach (var root in lot.roots) RiverBankShape.Into(piece, root);
            foreach (var track in lot.tracks) RiverLifeShape.Into(piece, track, of.land);
        }
        foreach (var t in lot.trunks)
            if (level == 0 || t.thick > (level == 1 ? 0.07f : 0.25f)) RiverStoneShape.Into(piece, t, level);
        return piece;
    }
}
