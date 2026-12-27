using System;
using UnityEngine;

// How the floats of the net set by the home village's dock lie on the water (459): each at its own place, as high as the sea stands there now, with every wave and flood in it, tipped as the water slopes under it, and on the sand where the sea has drawn back from under it.
public static class NetFloatsRide
{
    public const float Sits = 0.02f, Across = 0.35f, SteepestTip = 0.84f, Aground = 0.03f;

    public static (Vector3 at, Quaternion turn) Lies(Vector2 rest, Func<Vector2, float> sea, float ground)
    {
        float here = sea(rest), lies = ground + Aground;
        if (here + Sits <= lies) return (new Vector3(rest.x, lies, rest.y), Quaternion.identity);
        float aside = sea(rest + new Vector2(Across, 0f)) - here, ahead = sea(rest + new Vector2(0f, Across)) - here;
        var slope = Vector2.ClampMagnitude(new Vector2(aside, ahead) / Across, SteepestTip);
        return (new Vector3(rest.x, here + Sits, rest.y), Quaternion.FromToRotation(Vector3.up, new Vector3(-slope.x, 1f, -slope.y).normalized));
    }
}
