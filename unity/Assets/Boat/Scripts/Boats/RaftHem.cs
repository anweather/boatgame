using System.Collections.Generic;
using UnityEngine;

// How the ragged hem of the raft's roof moves in the wind, as plain sums (#1709): each leaflet held at its root (its painting's foot, v = 0) and free at its tip, pushed the wind's way and fluttering, each at its own time by where it hangs; still in a calm, and never further than its own length lets it.
public static class RaftHem
{
    public const float Pushed = 0.03f, Flutters = 0.016f, FullWind = 9f;

    public static float Strength(Vector3 wind) => Mathf.Clamp01(new Vector2(wind.x, wind.z).magnitude / FullWind);

    public static Vector3 At(Vector3 laid, float free, Vector3 wind, float time)
    {
        float much = Strength(wind);
        if (much <= 0f || free <= 0f) return laid;
        var way = new Vector3(wind.x, 0f, wind.z).normalized;
        float hangs = laid.z * 37f + laid.x * 5f, gust = 0.6f + 0.4f * Mathf.Sin(time * 1.7f + laid.z * 2.1f), flutter = Mathf.Sin(time * (6f + 5f * much) + hangs) * 0.7f + Mathf.Sin(time * 13.7f + hangs * 1.7f) * 0.3f;
        float off = free * free * much * (Pushed * gust + Flutters * flutter);
        return laid + way * off + Vector3.up * (0.35f * Mathf.Abs(off));
    }

    public static void Swayed(IReadOnlyList<Vector3> laid, IReadOnlyList<Vector2> uvs, Vector3 wind, float time, Vector3[] into)
    {
        for (int i = 0; i < into.Length; i++) into[i] = At(laid[i], uvs[i].y, wind, time);
    }
}
