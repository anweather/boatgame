using System.Collections.Generic;

public static class Every<T> where T : UnityEngine.Object
{
    static List<T> all = new();

    public static IReadOnlyList<T> All => all;

    public static void Join(T one)
    {
        if (all.Contains(one)) return;
        var next = new List<T>(all.Count + 1);
        next.AddRange(all);
        int id = one.GetInstanceID(), at = next.Count;
        while (at > 0 && next[at - 1] != null && next[at - 1].GetInstanceID() > id) at--;
        next.Insert(at, one);
        all = next;
    }

    public static void Leave(T one)
    {
        if (!all.Contains(one)) return;
        var next = new List<T>(all);
        next.Remove(one);
        all = next;
    }
}
