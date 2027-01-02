// What is made of an island's blocks of rock on the workers and waits to be taken up, the nearest to the eye first (CliffsLater): one place a block, filled once and emptied once.
using System.Collections.Generic;
using System.Threading;
using UnityEngine;

public sealed class NearestMade
{
    public readonly IReadOnlyList<CliffKey> keys;
    readonly RockChunks chunks;
    readonly object[] made;

    public NearestMade(RockChunks chunks, IReadOnlyList<CliffKey> keys)
    {
        this.chunks = chunks;
        this.keys = keys;
        made = new object[keys.Count];
    }

    public IReadOnlyList<object> All => made;

    public void Put(int at, object one) => Volatile.Write(ref made[at], one);

    public float Away(int at, Vector3 eye) => chunks.Away(keys[at], eye);

    public int Nearest(Vector3 eye, ref float least)
    {
        int which = -1;
        for (int k = 0; k < made.Length; k++)
        {
            if (Volatile.Read(ref made[k]) == null) continue;
            float away = Away(k, eye);
            if (away >= least) continue;
            least = away;
            which = k;
        }
        return which;
    }

    public object Taken(int at)
    {
        var one = made[at];
        made[at] = null;
        return one;
    }
}
