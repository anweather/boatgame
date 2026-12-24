using UnityEngine;

// Whether any sky at all is in the eye's picture (#1647), asked of its four corners: looking down at the ground every one of them looks under the sea's line, and the clouds' own passes, each the size of half the screen, would draw what is in no dot of it (CloudFeature then lays the picture kept before and begins anew when the line comes near). Every way looking further down than an angle is one round cone, so when the four corners lie in it the whole picture does. The clouds are traced a little under the line too (CloudTraced.hlsl, CloudsUnderTheHorizon), and Before is kept over that, so they are there before the line is.
public static class SkyInPicture
{
    public const float TracedUnder = 0.02f, Before = 0.05f;

    public static float Lowest(float dip) => -dip - TracedUnder - Before;

    public static bool Any(Vector3 right, Vector3 up, Vector3 forward, Vector2 tan, float lowest)
    {
        for (int k = 0; k < 4; k++)
        {
            var way = forward + right * (k % 2 == 0 ? tan.x : -tan.x) + up * (k < 2 ? tan.y : -tan.y);
            if (way.y > lowest * way.magnitude) return true;
        }
        return false;
    }
}
