using System.Collections.Generic;
using UnityEngine;

// A cliff's birds set loose (#1745, -true-size): a boat with somebody aboard that comes within Boat of a roost, somebody on foot within Foot, or a shout within Shout, and every bird that sits there goes up, wheels over it and comes down again bird by bird (Level: up in Rises, all of them up until Holds, down by Settles). The same roost does not go up again before Rests. By the world's clock; Colony takes the level as it takes the alarm of its hawk.
public static class BirdStartle
{
    public const float Boat = 130f, Foot = 26f, Shout = 160f, Rises = 3.5f, Holds = 24f, Settles = 70f, Rests = 240f;
    public const int Crowd = 5;

    static readonly Dictionary<int, double> since = new();

    public static float Level(double after) =>
        after < 0.0 || after > Settles ? 0f
        : after < Holds ? Mathf.SmoothStep(0f, 1f, (float)after / Rises)
        : 1f - Mathf.SmoothStep(0f, 1f, ((float)after - Holds) / (Settles - Holds));

    public static float Of(int colony, double clock) => since.TryGetValue(colony, out double at) ? Level(clock - at) : 0f;

    public static bool Hears(int colony, Vector3 roost, Vector3 from, float reach, double clock)
    {
        if ((new Vector2(roost.x, roost.z) - new Vector2(from.x, from.z)).magnitude > reach) return false;
        if (since.TryGetValue(colony, out double at) && clock >= at && clock - at < Rests) return false;
        since[colony] = clock;
        return true;
    }

    public static void Forget() => since.Clear();
}
