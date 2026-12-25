using UnityEngine;

// The far view's keys (B443): a far shape keyed by its island's centre as it lies in the eye's round, and a thing drawn beside it (a great city's skyline) keyed by that centre wrapped into the world's first round, so it meets its island's far shape whatever round the eye is in.
public static class FarKeys
{
    public static long Of(Vector2 centre) => ((long)Mathf.RoundToInt(centre.x) << 32) ^ (uint)Mathf.RoundToInt(centre.y);

    public static long Beside(Vector2 centre) => Of(World.Wrap(centre));
}
