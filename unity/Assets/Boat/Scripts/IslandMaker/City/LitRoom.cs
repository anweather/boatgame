using UnityEngine;

// A room of a building as the light finds it (KitStorey): its box, lit on its own faces, with the doors the day comes in by.
public static class LitRoom
{
    public static void Add(KitRecipe r, Vector3 lo, Vector3 hi, params Vector3[] doors)
    {
        var s = new KitStorey { lo = lo, hi = hi, faces = true };
        s.doors.AddRange(doors);
        r.storeys.Add(s);
    }
}
