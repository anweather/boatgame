// What the machine that keeps the things still has to say (-between-two): a row for each thing, said ten times over from when it last changed, what is gone as often, and in every telling a page of all the others, so whoever missed something has it a moment later and what lies still costs next to nothing.
using System.Collections.Generic;
using UnityEngine;

public sealed class BetweenOwed
{
    public const int SaidOver = 10, NewcomerSaid = 3, RowsMost = 48, Page = 24;

    readonly Dictionary<int, float[]> rows = new();
    readonly Dictionary<int, int> owed = new(), gone = new();
    readonly List<SharedThing> says = new();
    readonly List<int> ids = new();
    int pageFrom;

    int Left(int id) => owed.TryGetValue(id, out int left) ? left : 0;

    public void Again(int id, int times) => owed[id] = Mathf.Max(Left(id), times);

    public void All(IReadOnlyList<SharedThing> things)
    {
        foreach (var x in things) Again(x.id, NewcomerSaid);
    }

    public void Back(int id) => gone.Remove(id);

    public void Gone(int id, bool tells)
    {
        rows.Remove(id);
        owed.Remove(id);
        if (tells) gone[id] = SaidOver;
    }

    public void Clear()
    {
        rows.Clear();
        owed.Clear();
        gone.Clear();
        pageFrom = 0;
    }

    public bool Stirs(IReadOnlyList<SharedThing> things)
    {
        bool stirs = gone.Count > 0;
        foreach (var x in things)
        {
            if (!rows.TryGetValue(x.id, out var row))
            {
                rows[x.id] = new float[BetweenSaid.ThingWide];
                owed[x.id] = SaidOver;
            }
            else if (BetweenSaid.Differs(row, x)) owed[x.id] = SaidOver;
            stirs |= Left(x.id) > 0;
        }
        return stirs;
    }

    void Owed(IReadOnlyList<SharedThing> things)
    {
        for (int need = SaidOver; need > 0; need--)
            foreach (var x in things)
                if (says.Count < RowsMost && Left(x.id) == need) says.Add(x);
        foreach (var x in says) owed[x.id]--;
    }

    (int from, int to) Paged(IReadOnlyList<SharedThing> things)
    {
        int from = pageFrom, i = 0;
        while (i < things.Count && things[i].id < from) i++;
        int last = Mathf.Min(things.Count, i + Page);
        for (; i < last; i++)
            if (!says.Contains(things[i])) says.Add(things[i]);
        pageFrom = last < things.Count ? things[last].id : 0;
        return (from, pageFrom == 0 ? BetweenSaid.Last : pageFrom - 1);
    }

    public float[] Tells(BetweenSaid.TellingHead head, IReadOnlyDictionary<int, int> heard, IReadOnlyList<SharedThing> things)
    {
        Stirs(things);
        says.Clear();
        Owed(things);
        (head.from, head.to) = Paged(things);
        foreach (var x in says) BetweenSaid.Row(rows[x.id], x);
        ids.Clear();
        foreach (int id in gone.Keys) ids.Add(id);
        var said = BetweenSaid.Tells(head, heard, ids, says, rows);
        foreach (int id in ids)
            if (--gone[id] <= 0) gone.Remove(id);
        return said;
    }
}
