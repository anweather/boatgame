// What is known of an island's fallen rock (CliffHold) kept when stones are laid in it afterwards (briefs 601 and 619), but for the tiles that changed; and its cubes as the skin has them, a lone one gone and a hole all round shut (Tidied).
using System.Collections.Generic;

public sealed partial class CliffHold
{
    const int Never = -1;

    public CliffHold But(ICollection<(int x, int z)> changed, CliffHold first)
    {
        var again = new CliffHold(of, cell, first) { settled = settled };
        void Copy<T>(KnownTiles<T> from, KnownTiles<T> to, System.Func<int, int, int, bool> stays)
        {
            foreach (var (at, known) in from.All) if (stays(at.x, at.y, at.z)) to.Put(at.x, at.y, at.z, known);
        }
        bool Apart(int x, int y, int z) => !changed.Contains((x, z));
        Copy(rock, again.rock, Apart);
        Copy(footings, again.footings, Apart);
        var moved = settled ? null : Moved(again, changed);
        for (int turn = 0; turn < after.Length; turn++)
        {
            int by = turn + 1;
            Copy(after[turn], again.after[turn], (x, y, z) => settled || Unmoved(moved, x, y, z, by));
        }
        return again;
    }

    const int StonesReach = 2;

    HashSet<(int x, int y, int z)> Moved(CliffHold again, ICollection<(int x, int z)> changed)
    {
        var spans = new Dictionary<(int x, int z), (int lo, int hi)>();
        foreach (var (x, z) in changed)
            for (int c = 0; c < 9; c++)
            {
                var at = (x: x + c % 3 - 1, z: z + c / 3 - 1);
                if (spans.ContainsKey(at)) continue;
                int wide = UnityEngine.Mathf.RoundToInt(Side * cell);
                bool same = WedgedStones.Same(among, again.among, at.x * wide - StonesReach, at.z * wide - StonesReach, (at.x + 1) * wide + StonesReach, (at.z + 1) * wide + StonesReach, out float least, out float most);
                spans[at] = same ? (int.MaxValue, int.MinValue) : (UnityEngine.Mathf.FloorToInt((least - StonesReach) / wide), UnityEngine.Mathf.FloorToInt((most + StonesReach) / wide));
            }
        var moved = new HashSet<(int x, int y, int z)>();
        var asked = new Dictionary<(int x, int z), List<(int y, uint[] had)>>();
        foreach (var ((x, y, z), had) in rock.All)
        {
            if (!spans.TryGetValue((x, z), out var span)) continue;
            if (y >= span.lo && y <= span.hi) moved.Add((x, y, z));
            else if (changed.Contains((x, z)))
            {
                if (!asked.TryGetValue((x, z), out var column)) asked[(x, z)] = column = new List<(int, uint[])>();
                column.Add((y, had));
            }
        }
        var columns = new List<KeyValuePair<(int x, int z), List<(int y, uint[] had)>>>(asked);
        var moves = new List<int>[columns.Count];
        LowWork.For(0, moves.Length, k =>
        {
            var seenHere = new BrokenCliffs.Seen(cell >= 2f);
            var ((x, z), column) = (columns[k].Key, columns[k].Value);
            moves[k] = column.ConvertAll(t => Alike(t.had, again.Rock(x, t.y, z, seenHere)) ? int.MinValue : t.y);
        });
        for (int k = 0; k < moves.Length; k++)
            foreach (int y in moves[k])
                if (y != int.MinValue) moved.Add((columns[k].Key.x, y, columns[k].Key.z));
        var seen = new BrokenCliffs.Seen(cell >= 2f);
        foreach (var ((x, y, z), had) in footings.All)
        {
            if (!changed.Contains((x, z)) || Alike(had, again.Footed(x, y, z, seen))) continue;
            moved.Add((x, y, z));
            moved.Add((x, y + 1, z));
        }
        return moved;
    }

    static bool Alike(uint[] a, uint[] b) => ReferenceEquals(a, b) || System.MemoryExtensions.SequenceEqual(System.MemoryExtensions.AsSpan(a), b) && Empty(a) == Empty(b);

    static bool Unmoved(HashSet<(int x, int y, int z)> moved, int x, int y, int z, int by)
    {
        for (int k = -by; k <= by; k++)
            for (int j = -by; j <= by; j++)
                for (int i = -by; i <= by; i++)
                    if (moved.Contains((x + i, y + j, z + k))) return false;
        return true;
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
