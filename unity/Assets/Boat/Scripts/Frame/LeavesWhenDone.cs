// What is let go while workers still have it in hand (an island one is carried away from): a thing nobody works at goes at once, any other is put out of sight and goes in the first look at which its work is done, so the game never stands still for it. One wanted again before that is let go wholly first, whatever is left to wait for.
using System;
using System.Collections.Generic;

public sealed class LeavesWhenDone<T>
{
    readonly Func<T, bool> busy;
    readonly Action<T> hide, drop;
    readonly List<(long key, T thing)> leaving = new();

    public LeavesWhenDone(Func<T, bool> busy, Action<T> hide, Action<T> drop) => (this.busy, this.hide, this.drop) = (busy, hide, drop);

    public int Left => leaving.Count;

    public void Go(long key, T thing)
    {
        if (!busy(thing))
        {
            drop(thing);
            return;
        }
        hide(thing);
        leaving.Add((key, thing));
    }

    public void Look()
    {
        for (int i = 0; i < leaving.Count; i++)
        {
            if (busy(leaving[i].thing)) continue;
            Out(i);
            return;
        }
    }

    public void AtOnce(long key)
    {
        for (int i = leaving.Count - 1; i >= 0; i--)
            if (leaving[i].key == key) Out(i);
    }

    public void All()
    {
        while (leaving.Count > 0) Out(leaving.Count - 1);
    }

    void Out(int i)
    {
        var thing = leaving[i].thing;
        leaving.RemoveAt(i);
        drop(thing);
    }
}
