using System;
using System.Collections.Generic;
using UnityEngine;

// What hangs low where the player walks, told by whoever lays it (the home village's eaves, awnings and lamps: HomeHeadRoom): the height of its underside over a pair of feet, endless where nothing does. The player's body ducks by it (OwnDuck).
public static class Overhead
{
    static readonly Dictionary<object, Func<Vector3, float>> all = new();

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    public static void Forget() => all.Clear();

    public static void Hangs(object whose, Func<Vector3, float> low)
    {
        if (low == null) all.Remove(whose);
        else all[whose] = low;
    }

    public static float Over(Vector3 feet)
    {
        float least = float.PositiveInfinity;
        foreach (var low in all.Values) least = Mathf.Min(least, low(feet));
        return least;
    }
}
