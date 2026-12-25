// The starting wind's strength and the first trip's gust as plain C# (B35, B39, T16): the warning's length, the gust's rise, hold and leaving, how near the dock it comes and how hard; Sky blows it in the game, Castaway says when, and the core's quick run blows the same.
public static class StartingWind
{
    public const float Warns = 8f, Holds = 4f, Rises = 0.5f;
    public const float GustAt = 120f, GustStrength = 5f, GustLeaves = 0.5f;

    public static bool Comes(float fromTheDock) => fromTheDock < GustAt;

    public static UnityEngine.Vector2 StrikesAt(UnityEngine.Vector2 raft, UnityEngine.Vector2 going) => raft + going * Warns;

    public static float Strength(double time, double strikes, float breeze, float gust, float leaves, bool felt)
    {
        if (double.IsNaN(strikes) || time < strikes) return breeze;
        float after = (float)(time - strikes), calmer = breeze * leaves;
        if (!felt) return after < Holds + Rises ? breeze : calmer;
        if (after < Rises) return UnityEngine.Mathf.Lerp(breeze, gust, after / Rises);
        if (after < Holds) return gust;
        return UnityEngine.Mathf.Lerp(gust, calmer, (after - Holds) / Rises);
    }
}
