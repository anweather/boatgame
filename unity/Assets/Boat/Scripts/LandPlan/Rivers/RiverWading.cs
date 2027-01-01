// The fresh water of a river for whoever stands or falls in it (#1756): its level over a place in the island's own metres, and how it draws them along, more the quicker it runs and hardly at all in a pool.
using UnityEngine;

public static class RiverWading
{
    public const float Over = 0.05f, Slack = 0.15f, Draws = 1.1f;

    public static bool At(RiverLand land, Vector3 at, out float level, out Vector3 flow)
    {
        level = 0f;
        flow = Vector3.zero;
        if (land.great is { } great && great.Sheltered(at)) return false;
        var here = land.At(new Vector2(at.x, at.z));
        if (!here.near || here.Deep < Over) return false;
        level = here.level;
        flow = new Vector3(here.way.x, 0f, here.way.y) * ((Slack + Draws * here.quick) * (1f - 0.9f * here.still));
        return true;
    }
}
