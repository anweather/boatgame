using UnityEngine;

// The stream that runs high after rain, in the ear (#1749): the one heard best (RunOffHeard) lends the world's running-water loop its place and how far it carries, and says how loud it is; nought when none runs.
public static class StreamsHigh
{
    public const float Level = 0.8f;

    public static float Loud(AudioSource source, Vector3 ear)
    {
        if (!RunOffHeard.Nearest(ear, out var at, out float share)) return 0f;
        source.maxDistance = RunOffHeard.Far;
        source.transform.position = at;
        return Level * share * Truly.Share("Stream");
    }
}
