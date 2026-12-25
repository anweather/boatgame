// The patches changed since they were last taken (#1674): a thing's patches mark here each one whose wetness, heat, burning or breaking changed, once however often, and what follows them (the ship's drawing, the watch for a first smoke) takes them in their order and starts afresh. All are marked at first.
using System.Collections.Generic;

public sealed class PatchChanges
{
    readonly int count;
    readonly ulong[] marked;

    public PatchChanges(int count)
    {
        this.count = count;
        marked = new ulong[(count + 63) / 64];
        MarkAll();
    }

    public void Mark(int i) => marked[i >> 6] |= 1UL << i;

    public void MarkAll()
    {
        System.Array.Fill(marked, ulong.MaxValue);
        if ((count & 63) != 0) marked[^1] = (1UL << count) - 1;
    }

    public List<int> Take(List<int> into)
    {
        into.Clear();
        for (int word = 0; word < marked.Length; word++)
        {
            ulong left = marked[word];
            if (left == 0) continue;
            marked[word] = 0;
            for (int i = word << 6; left != 0; i++, left >>= 1)
                if ((left & 1) != 0) into.Add(i);
        }
        return into;
    }
}
