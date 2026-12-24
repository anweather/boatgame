using UnityEngine;

// What the sky and the sun give a kept town's windows from outside now (TownInWorld.Light): the light from its four sides, a little from overhead and a little of the sun.
public static class TownDaylight
{
    static readonly Vector3[] ways = { Vector3.up, Vector3.forward, Vector3.back, Vector3.left, Vector3.right };
    static readonly Color[] seen = new Color[ways.Length];

    public static Color Now()
    {
        RenderSettings.ambientProbe.Evaluate(ways, seen);
        var sides = (seen[1] + seen[2] + seen[3] + seen[4]) * 0.25f;
        var sun = RenderSettings.sun;
        var day = sides + seen[0] * 0.35f + (sun != null ? sun.color.linear * (0.05f * sun.intensity) : Color.black);
        return new Color(Mathf.Max(0f, day.r) * 0.85f, Mathf.Max(0f, day.g) * 0.96f, Mathf.Max(0f, day.b) * 1.15f, 1f);
    }
}
