using System.Collections.Generic;
using UnityEngine;

// Where a place's own people lie asleep near this eye: whoever draws them says it each frame (Lie), and a hand that looks for a bed takes none that somebody is in (Sailor).
public static class Sleepers
{
    static readonly Dictionary<object, List<Vector3>> all = new();

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    public static void Forget() => all.Clear();

    public static void Lie(object whose, List<Vector3> at)
    {
        if (at == null || at.Count == 0) all.Remove(whose);
        else all[whose] = at;
    }

    public static void Into(List<Vector3> feet)
    {
        foreach (var l in all.Values) feet.AddRange(l);
    }
}
