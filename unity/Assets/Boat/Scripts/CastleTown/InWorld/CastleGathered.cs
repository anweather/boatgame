using System.Collections.Generic;
using UnityEngine;

// Which of the castle town's squares are drawn as one piece (691): where all of a wider square of ground is seen at one fineness it is one thing for the graphics card, four squares across where the town is seen from far off and two where it is seen in the middle; at the lines between two finenesses the squares part again, as few as must. Every square is in one piece at each fineness it is shown at, never in two and never in none, and a piece holds just the triangles its squares hold. Plain sums, a block of ground at a time.
public static class CastleGathered
{
    public const int Across = 4;

    public readonly struct Piece : System.IEquatable<Piece>
    {
        public readonly int level, wide, x, z;

        public Piece(int level, int wide, int x, int z) => (this.level, this.wide, this.x, this.z) = (level, wide, x, z);

        public bool Holds(int sx, int sz) => sx >= x && sx < x + wide && sz >= z && sz < z + wide;

        public bool Equals(Piece o) => level == o.level && wide == o.wide && x == o.x && z == o.z;

        public override bool Equals(object o) => o is Piece p && Equals(p);

        public override int GetHashCode() => System.HashCode.Combine(level, wide, x, z);

        public bool Meets(in Piece o) => level == o.level && x < o.x + o.wide && o.x < x + wide && z < o.z + o.wide && o.z < z + wide;
    }

    public static readonly int[] Widest = { 1, 2, 4, 4, 1 };

    public static int Block(int square) => Mathf.FloorToInt(square / (float)Across) * Across;

    static int Cell(int across, int along) => 1 << along * Across + across;

    static int Cells(int wide, int across, int along)
    {
        int row = (1 << wide) - 1 << across, all = 0;
        for (int k = 0; k < wide; k++) all |= row << (along + k) * Across;
        return all;
    }

    public static void Cover(IReadOnlyList<(CastlePieces.Square square, float away)> block, List<Piece> into)
    {
        int x = Block(block[0].square.x), z = Block(block[0].square.z);
        for (int level = 0; level < CastlePieces.Levels; level++)
        {
            int stands = 0, at = 0;
            for (int k = 0; k < block.Count; k++)
            {
                int cell = Cell(block[k].square.x - x, block[k].square.z - z);
                stands |= cell;
                if (System.Array.IndexOf(CastlePieces.Shown(block[k].away), level) >= 0) at |= cell;
            }
            Cover(stands, at, level, Across, x, z, 0, 0, into);
        }
    }

    static void Cover(int stands, int at, int level, int wide, int x, int z, int across, int along, List<Piece> into)
    {
        int cells = Cells(wide, across, along);
        if ((at & cells) == 0) return;
        if (wide <= Widest[level] && (at & cells) == (stands & cells))
        {
            into.Add(new Piece(level, wide, x + across, z + along));
            return;
        }
        int half = wide / 2;
        for (int k = 0; k < 4; k++) Cover(stands, at, level, half, x, z, across + (k & 1) * half, along + (k >> 1) * half, into);
    }
}
