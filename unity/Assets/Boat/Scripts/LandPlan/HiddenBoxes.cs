// The boxes a drawer asks an island's hills about (HillsSeen): each kept in its place with its answer, lent to the worker that looks at the hills and answered there all at once; a box added since is asked by itself when its answer is wanted.
using System;
using System.Collections.Generic;
using UnityEngine;

public interface IHides
{
    bool Hides(Vector3 lo, Vector3 hi);
    void Asks(HiddenBoxes boxes);
}

public sealed class HiddenBoxes
{
    public const int AsMany = int.MaxValue;

    IHides of;
    Vector3[] lo = Array.Empty<Vector3>(), hi = Array.Empty<Vector3>();
    bool[] hidden = Array.Empty<bool>();
    int count;
    bool lent, changed = true;
    readonly List<int> since = new();
    readonly List<int> free = new();

    public int Known(IHides hills, int wanted)
    {
        if (hills == of && wanted >= count) return count;
        if (hills != of)
        {
            of = hills;
            hills?.Asks(this);
        }
        lo = Array.Empty<Vector3>();
        hi = Array.Empty<Vector3>();
        hidden = Array.Empty<bool>();
        count = 0;
        lent = false;
        since.Clear();
        free.Clear();
        changed = true;
        return 0;
    }

    public int Add(Vector3 low, Vector3 high)
    {
        int k = free.Count > 0 ? Freed() : count++;
        if (k >= lo.Length) Grow();
        else if (lent) Own();
        lo[k] = low;
        hi[k] = high;
        since.Add(k);
        Ask(k);
        changed = true;
        return k;
    }

    public void LetGo(int k) => free.Add(k);

    public void Seen(BoxesSeen by, Vector3 eye) => by.Look(eye, lo, hi, count);

    public bool Changed()
    {
        bool was = changed;
        changed = false;
        return was;
    }

    public bool this[int k] => hidden[k];

    int Freed()
    {
        int k = free[free.Count - 1];
        free.RemoveAt(free.Count - 1);
        return k;
    }

    void Grow()
    {
        int size = Math.Max(16, lo.Length * 2);
        Array.Resize(ref lo, size);
        Array.Resize(ref hi, size);
        Array.Resize(ref hidden, size);
        lent = false;
    }

    void Own()
    {
        Vector3[] low = new Vector3[lo.Length], high = new Vector3[hi.Length];
        Array.Copy(lo, low, count);
        Array.Copy(hi, high, count);
        lo = low;
        hi = high;
        lent = false;
    }

    void Ask(int k) => hidden[k] = of != null && of.Hides(lo[k], hi[k]);

    internal (HiddenBoxes boxes, Vector3[] lo, Vector3[] hi, int count) Lend()
    {
        lent = true;
        since.Clear();
        return (this, lo, hi, count);
    }

    internal void Take(IHides from, bool[] answers)
    {
        if (from != of) return;
        if (answers.Length < hidden.Length) Array.Resize(ref answers, hidden.Length);
        hidden = answers;
        lent = false;
        foreach (int k in since) Ask(k);
        since.Clear();
        changed = true;
    }

    internal void AskAll(IHides from)
    {
        if (from != of) return;
        for (int k = 0; k < count; k++) Ask(k);
        changed = true;
    }

    internal void NoneHidden(IHides from)
    {
        if (from != of) return;
        Array.Clear(hidden, 0, hidden.Length);
        changed = true;
    }
}
