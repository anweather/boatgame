using System.Collections.Generic;
using UnityEngine;

// The streams that run high after rain, told to the ear (#1749): whoever works out an island's run-off tells where each such stream lies and how loud its water is (RunOff.Rumble); the ear asks for the one it hears best. A stream is loud before its water has climbed, and farther off the more it carries, so it is heard first and seen after.
public static class RunOffHeard
{
    public const float Near = 40f, Far = 220f;

    static readonly List<(Vector2 island, Vector3[] along, float loud)> told = new();

    public static float Reach(float loud) => Mathf.Lerp(Near, Far, Mathf.Clamp01(loud));

    public static void Tell(Vector2 island, List<(Vector3[] along, float loud)> streams)
    {
        lock (told)
        {
            told.RemoveAll(t => t.island == island);
            if (streams != null) told.AddRange(streams.ConvertAll(s => (island, s.along, s.loud)));
        }
    }

    public static bool Nearest(Vector3 ear, out Vector3 at, out float share)
    {
        var best = Vector3.zero;
        float most = 0f;
        lock (told)
            foreach (var (_, along, loud) in told)
            {
                int k = Loudest(ear, along);
                float here = loud * (1f - (along[k] - ear).magnitude / Reach(loud));
                if (here <= most) continue;
                most = here;
                best = along[k];
            }
        at = best;
        share = most;
        return most > 0f;
    }

    static int Loudest(Vector3 ear, Vector3[] along)
    {
        int best = 0;
        for (int k = 1; k < along.Length; k++)
            if ((along[k] - ear).sqrMagnitude < (along[best] - ear).sqrMagnitude) best = k;
        return best;
    }
}
