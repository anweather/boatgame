// What is known of an island's fallen rock (CliffHold) kept when stones are laid in it afterwards (briefs 601 and 619), but for the tiles that changed; and its cubes as the skin has them, a lone one gone and a hole all round shut (Tidied).
using System.Collections.Generic;

public sealed partial class CliffHold
{
    const int Never = -1;

    public CliffHold But(ICollection<(int x, int z)> changed, CliffHold first)
    {
        var again = new CliffHold(of, cell, first) { settled = settled };
        bool Near(int x, int z, int by)
        {
            for (int j = -by; j <= by; j++)
                for (int i = -by; i <= by; i++)
                    if (changed.Contains((x + i, z + j))) return true;
            return false;
        }
        void Copy<T>(KnownTiles<T> from, KnownTiles<T> to, int by)
        {
            foreach (var (at, known) in from.All) if (!Near(at.x, at.z, by)) to.Put(at.x, at.y, at.z, known);
        }
        Copy(rock, again.rock, 0);
        Copy(footings, again.footings, 0);
        for (int turn = 0; turn < after.Length; turn++) Copy(after[turn], again.after[turn], settled ? Never : turn + 1);
        return again;
    }

    public static uint Tidied(uint own, uint a, uint b, uint c, uint d, uint e, uint f)
    {
        uint low = a ^ b ^ c, lowTwos = a & b | c & (a ^ b), high = d ^ e ^ f, highTwos = d & e | f & (d ^ e);
        uint ones = low ^ high, both = low & high, twos = lowTwos ^ highTwos ^ both, fours = lowTwos & highTwos | both & (lowTwos ^ highTwos);
        return own & (twos | fours) | fours & (ones | twos);
    }

    public uint[] Tidied(int x, int y, int z, BrokenCliffs.Seen seen)
    {
        var own = Rock(x, y, z, seen);
        if (own == None || own == Full) return own;
        uint[] under = Rock(x, y - 1, z, seen), over = Rock(x, y + 1, z, seen);
        uint[] west = Rock(x - 1, y, z, seen), east = Rock(x + 1, y, z, seen), south = Rock(x, y, z - 1, seen), north = Rock(x, y, z + 1, seen);
        var tidy = new uint[Side * Side];
        for (int c = 0; c < tidy.Length; c++)
        {
            int i = c % Side, j = c / Side;
            uint bits = Column(own, c);
            uint a = bits << 1 | Column(under, c) >> 31, b = bits >> 1 | Column(over, c) << 31;
            uint d = i > 0 ? Column(own, c - 1) : Column(west, c + Side - 1), e = i < Side - 1 ? Column(own, c + 1) : Column(east, c - Side + 1);
            uint f = j > 0 ? Column(own, c - Side) : Column(south, c + Side * (Side - 1)), g = j < Side - 1 ? Column(own, c + Side) : Column(north, c - Side * (Side - 1));
            tidy[c] = Tidied(bits, a, b, d, e, f, g);
        }
        return tidy;
    }
}
