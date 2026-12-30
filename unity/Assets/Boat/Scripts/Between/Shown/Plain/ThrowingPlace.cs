// A place on home's beach to throw things about alone or with friends (-between-two): somewhere flat near the village where the buckets, the basket and the eggs lie, a hoop hung between two posts seven metres on, and behind it the sea, so what misses floats and comes home with the waves. What goes through the hoop makes it swing and a bell in it ring; nothing is counted.
using System.Collections.Generic;
using UnityEngine;

public sealed class ThrowingPlace
{
    public const float Off = 7f, HoopHigh = 2f, HoopWide = 0.95f, PostsApart = 1.7f, Low = 0.9f, High = 3.2f, SeaWithin = 26f, From = 14f, To = 90f, TrunksOff = 2.6f, Swings = 2.6f, Level = 0.9f;
    const int Bearings = 32;

    public Vector3 stand, hoop;
    public Vector2 way;

    static Vector2 Toward(int k) => new(Mathf.Sin(k * 2f * Mathf.PI / Bearings), Mathf.Cos(k * 2f * Mathf.PI / Bearings));

    static bool Free(Vector2 at, System.Func<Vector2, float> height, System.Func<Vector2, bool> taken, IReadOnlyList<BetweenSites.Trunk> trunks)
    {
        if (height(at) is < Low or > High || taken(at)) return false;
        foreach (var k in trunks)
            if ((new Vector2(k.foot.x, k.foot.z) - at).magnitude < TrunksOff) return false;
        return true;
    }

    static bool SeaBehind(Vector2 hoop, Vector2 way, System.Func<Vector2, float> height)
    {
        for (float s = 2f; s <= SeaWithin; s += 2f)
            if (height(hoop + way * s) < -0.4f) return true;
        return false;
    }

    public static ThrowingPlace Near(Vector2 village, System.Func<Vector2, float> height, System.Func<Vector2, bool> taken, IReadOnlyList<BetweenSites.Trunk> trunks)
    {
        for (float r = From; r <= To; r += 4f)
            for (int k = 0; k < Bearings; k++)
                if (Thrown(village + Toward(k) * r, height, taken, trunks) is { } found) return found;
        return null;
    }

    static ThrowingPlace Thrown(Vector2 stand, System.Func<Vector2, float> height, System.Func<Vector2, bool> taken, IReadOnlyList<BetweenSites.Trunk> trunks)
    {
        if (!Free(stand, height, taken, trunks)) return null;
        for (int w = 0; w < Bearings; w++)
        {
            Vector2 way = Toward(w), hoop = stand + way * Off;
            if (!Free(hoop, height, taken, trunks) || !Free(stand + way * (Off * 0.5f), height, taken, trunks) || Mathf.Abs(height(hoop) - height(stand)) > Level || !SeaBehind(hoop, way, height)) continue;
            return new ThrowingPlace { stand = new Vector3(stand.x, height(stand), stand.y), hoop = new Vector3(hoop.x, height(hoop) + HoopHigh, hoop.y), way = way };
        }
        return null;
    }

    public bool Through(Vector3 from, Vector3 to)
    {
        float before = (from.x - hoop.x) * way.x + (from.z - hoop.z) * way.y, after = (to.x - hoop.x) * way.x + (to.z - hoop.z) * way.y;
        if (before == after || before > 0f == after > 0f) return false;
        return (Vector3.Lerp(from, to, before / (before - after)) - hoop).magnitude < HoopWide * 0.5f;
    }

    public static float Swung(double since) => since is < 0.0 or > Swings ? 0f : Mathf.Sin((float)since * 7f) * (1f - (float)since / Swings) * 28f;
}
