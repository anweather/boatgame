// Many things asked again every so often, a share of them a frame: a round goes over them all once in the time it is given, and the next begins when it is due.
using UnityEngine;

public sealed class InTurns
{
    int at;
    float owed;

    public bool Going { get; private set; }

    public void Begin()
    {
        at = 0;
        owed = 0f;
        Going = true;
    }

    public (int from, int to) Share(int count, float step, float round)
    {
        int from = at;
        owed += round > 0f ? count * step / round : count;
        int some = Mathf.Max(1, Mathf.CeilToInt(owed));
        owed -= some;
        at = Mathf.Min(count, at + some);
        if (at == count) Going = false;
        return (from, at);
    }
}
