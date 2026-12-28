// Land that hangs over the sea or the ground, high up (the brim of an island on a stem, brief 420), for whoever asks whether rain gets to a place: whoever raises such land gives it here and takes it back when it goes. Rain comes along its own slant, so under the edge it blows in a little way. With none given it is one look at nothing.
using System.Collections.Generic;
using UnityEngine;

public interface IOverhead
{
    float Ceiling(Vector3 at);
}

public static class LandOverhead
{
    public const float None = -1f;

    static readonly List<IOverhead> all = new();

    public static bool Any => all.Count > 0;

    public static void Give(IOverhead land)
    {
        if (!all.Contains(land)) all.Add(land);
    }

    public static void Take(IOverhead land) => all.Remove(land);

    public static bool Dry(Vector3 at, Vector3 fall)
    {
        foreach (var land in all)
        {
            float over = land.Ceiling(at) - at.y;
            if (over <= 0f) continue;
            var came = at + fall * (over / Mathf.Min(fall.y, -1f));
            if (land.Ceiling(came) > at.y) return true;
        }
        return false;
    }
}
