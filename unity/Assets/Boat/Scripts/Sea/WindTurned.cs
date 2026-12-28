using System;
using UnityEngine;

// Who turns the wind at a place after the weather and the high ground have had their say: a chasm that leads it along itself (brief 421, -cut-isles). Nobody, unless somebody is handed in; then nothing is asked.
public static class WindTurned
{
    public delegate Vector3 TurnsWind(Vector3 at, Vector3 open, Vector3 here);

    public static TurnsWind By;

    public static float Share(Vector3 at, Vector3 open, float here)
    {
        float strong = open.magnitude;
        return By == null || strong < 1e-4f ? here : By(at, open, open * here).magnitude / strong;
    }

    public static Vector3 At(Vector3 at, Vector3 open, Vector3 here) => By == null ? here : By(at, open, here);
}
