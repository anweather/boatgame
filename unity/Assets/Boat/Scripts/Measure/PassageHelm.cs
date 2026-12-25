using System;
using UnityEngine;

// The passage measurer's helm kept off the land (B365): the heading nearest the one wanted that no land crosses within the look ahead, never closer to the wind than the boat can sail; on a beat the other tack when this one runs at land and that one is clear. Headings in degrees, 0 toward +z, 90 toward +x.
public static class PassageHelm
{
    public const float LookFor = 2.5f, SwingBy = 10f, SwingMost = 150f, LookStep = 20f;

    public static float Look(float speed) => Hurry.Ahead(speed) * LookFor;

    public static Vector2 Way(float heading) => new(Mathf.Sin(heading * Mathf.Deg2Rad), Mathf.Cos(heading * Mathf.Deg2Rad));

    public static bool Clear(Func<Vector2, float> height, Vector2 at, float heading, float look)
    {
        var way = Way(heading);
        for (float d = LookStep; d <= look; d += LookStep)
            if (height(at + way * d) > Hurry.Shallow) return false;
        return true;
    }

    public static bool Sailable(float heading, float windFrom, float beat) => Mathf.Abs(Mathf.DeltaAngle(windFrom, heading)) >= beat - 0.01f;

    public static float Heading(Func<Vector2, float> height, Vector2 at, float wanted, float windFrom, float beat, float look, float drift = 0f)
    {
        bool ClearOf(float h) => Clear(height, at, h, look) && (Mathf.Abs(drift) < 1f || Clear(height, at, h + drift, look));
        if (ClearOf(wanted)) return wanted;
        for (float s = SwingBy; s <= SwingMost; s += SwingBy)
            foreach (float h in new[] { wanted + s, wanted - s })
                if (Sailable(h, windFrom, beat) && ClearOf(h)) return Mathf.Repeat(h, 360f);
        return wanted;
    }

    public static bool TackAway(Func<Vector2, float> height, Vector2 at, float windFrom, float beat, float tack, float look, float drift = 0f)
    {
        float here = windFrom + tack * beat, there = windFrom - tack * beat;
        bool hereClear = Clear(height, at, here, look) && Clear(height, at, here + drift, look);
        return !hereClear && Clear(height, at, there, look) && Clear(height, at, there - drift, look);
    }
}
