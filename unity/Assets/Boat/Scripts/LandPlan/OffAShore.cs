using UnityEngine;

// Where a ship is laid before a shore one is to see and land on: the nearest place to it, at least so far off, with water under the whole ship and all the way in to where one wades, asked of the land's own height; and the bearing in. Nothing when no such water is found.
public static class OffAShore
{
    public const float Deep = 3.5f, Ship = 16f, Wades = 45f, Shallows = 1.6f, Further = 20f, Most = 900f, Looks = 5f;
    public const int Round = 36;

    public static (Vector2 at, float bearing)? Of(System.Func<Vector2, float> height, Vector2 shore, float least)
    {
        for (float away = least; away <= Most; away += Further)
            for (int k = 0; k < Round; k++)
            {
                float from = 360f * k / Round;
                var at = shore + IslandPlan.Compass(from) * away;
                if (Floats(height, at) && ClearIn(height, at, shore)) return (at, Mathf.Repeat(from + 180f, 360f));
            }
        return null;
    }

    static bool Floats(System.Func<Vector2, float> height, Vector2 at)
    {
        if (height(at) > -Deep) return false;
        for (int k = 0; k < 8; k++)
            if (height(at + IslandPlan.Compass(45f * k) * Ship) > -Deep) return false;
        return true;
    }

    static bool ClearIn(System.Func<Vector2, float> height, Vector2 at, Vector2 shore)
    {
        var way = shore - at;
        float far = way.magnitude;
        for (float s = 0f; s < far - Wades; s += Looks)
            if (height(at + way * (s / far)) > -Shallows) return false;
        return true;
    }

    public static Vector2? ShoreToward(System.Func<Vector2, float> height, Vector2 centre, Vector2 toward, float reach)
    {
        var way = (toward - centre).normalized;
        for (float r = reach; r > 0f; r -= Looks)
            if (height(centre + way * r) > 0f) return centre + way * r;
        return null;
    }
}
