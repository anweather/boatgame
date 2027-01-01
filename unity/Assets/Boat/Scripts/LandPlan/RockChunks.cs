// The chunks a broken rock is drawn in (#1660), as CliffStream asks for them: which there are at each fineness, which finer ones a chunk gives way to and which coarser one it came from, how far each lies from an eye and how near an eye must come before the finer ones are wanted. An island's cliffs are cut in eighths (CliffChunks); the Evening Door's cubes keep their size and change their skin (DoorChunks).
using System.Collections.Generic;
using UnityEngine;

public abstract class RockChunks
{
    static readonly CliffKey[] None = new CliffKey[0];

    readonly List<CliffKey>[] listed = new List<CliffKey>[CliffKey.Levels];
    readonly HashSet<CliffKey>[] known = new HashSet<CliffKey>[CliffKey.Levels];
    readonly Dictionary<CliffKey, CliffKey[]> finer = new();

    public abstract int KeptTo { get; }

    public abstract bool Solids { get; }

    public abstract CliffKey Over(CliffKey key);

    public abstract float Away(CliffKey key, Vector3 eye);

    public abstract float Within(CliffKey key);

    public abstract float Till(CliffKey key);

    protected void List(int level, IEnumerable<CliffKey> keys)
    {
        listed[level] = new List<CliffKey>(keys);
        listed[level].Sort((a, b) => (a.x, a.y, a.z).CompareTo((b.x, b.y, b.z)));
        known[level] = new HashSet<CliffKey>(listed[level]);
        if (level == 0) return;
        var under = new Dictionary<CliffKey, List<CliffKey>>();
        foreach (var key in listed[level])
        {
            var over = Over(key);
            if (!under.TryGetValue(over, out var some)) under[over] = some = new List<CliffKey>(8);
            some.Add(key);
        }
        lock (finer)
            foreach (var (over, some) in under) finer[over] = some.ToArray();
    }

    public void Add(IReadOnlyCollection<CliffKey> more)
    {
        for (int level = 0; level < CliffKey.Levels; level++)
        {
            var fresh = new List<CliffKey>();
            foreach (var key in more)
                if (key.level == level && !Listed(key)) fresh.Add(key);
            if (fresh.Count == 0) continue;
            fresh.AddRange(listed[level]);
            List(level, fresh);
        }
    }

    public IReadOnlyList<CliffKey> At(int level) => listed[level];

    public bool Listed(CliffKey key) => known[key.level].Contains(key);

    public CliffKey[] Under(CliffKey key) => finer.TryGetValue(key, out var some) ? some : None;

    public bool Kept(int level) => level <= KeptTo;

    public int KeptCount
    {
        get
        {
            int sum = 0;
            for (int level = 0; level <= KeptTo; level++) sum += listed[level].Count;
            return sum;
        }
    }

    public bool Holds(CliffKey over, CliffKey key)
    {
        while (key.level > over.level) key = Over(key);
        return key.Equals(over);
    }
}

public sealed class CliffChunks : RockChunks
{
    public static readonly float[] DrawnWithin = { float.MaxValue, 420f, 130f, 34f };
    public static readonly float[] DrawnTill = { float.MaxValue, 470f, 155f, 44f };
    public static readonly float[] WornWithin = { float.MaxValue, 240f, 64f, 20f };
    public static readonly float[] WornTill = { float.MaxValue, 275f, 77f, 26f };
    public const float ColumnsFinest = 24f, ColumnsTill = 31f;

    readonly bool columns;
    public readonly bool worn;

    public CliffChunks(BrokenCliffs of, int[] told)
    {
        columns = of.Columned;
        for (int level = 0, from = 0; level < CliffKey.Levels; from += 1 + 3 * told[from], level++)
        {
            var keys = new CliffKey[told[from]];
            for (int k = 0; k < keys.Length; k++) keys[k] = new CliffKey(level, told[from + 1 + 3 * k], told[from + 2 + 3 * k], told[from + 3 + 3 * k]);
            List(level, keys);
        }
    }

    public int[] Told()
    {
        var all = new List<int>();
        for (int level = 0; level < CliffKey.Levels; level++)
        {
            all.Add(At(level).Count);
            foreach (var key in At(level)) all.AddRange(new[] { key.x, key.y, key.z });
        }
        return all.ToArray();
    }

    public CliffChunks(BrokenCliffs of)
    {
        columns = of.Columned;
        worn = of.shut;
        LowWork.For(0, CliffKey.Levels, level =>
        {
            var keys = new List<CliffKey>();
            foreach (var (x, y, z) in BrokenSkin.Chunks(of, CliffKey.CellOf(level))) keys.Add(new CliffKey(level, x, y, z));
            List(level, keys);
        });
        of.ForgetLowest();
    }

    public override int KeptTo => CliffKey.Feet;

    public override bool Solids => true;

    public override CliffKey Over(CliffKey key) => key.Coarser;

    public override float Away(CliffKey key, Vector3 eye) => key.Away(eye);

    public override float Within(CliffKey key) => columns && key.level == CliffKey.Finest ? ColumnsFinest : (worn ? WornWithin : DrawnWithin)[key.level];

    public override float Till(CliffKey key) => columns && key.level == CliffKey.Finest ? ColumnsTill : (worn ? WornTill : DrawnTill)[key.level];
}
