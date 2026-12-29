// What the great storm left of the home village (S10, behind -storm-over-home) and does to whoever is there; the village's own line of text is KeptText.Ruin. Cleared as the game starts, and always empty until the storm has begun. ComesTo is where whoever the storm takes comes to themselves, under the hill where the village sits, Blows the wind on somebody's feet at a place, SeaOver how high the sea stands over the ground there, BirdsHome what share of a roost's birds still come home to it.
public static class RuinKept
{
    public static System.Func<(UnityEngine.Vector3 at, float facing)?> ComesTo;
    public static System.Func<UnityEngine.Vector2, UnityEngine.Vector2> Blows;
    public static System.Func<UnityEngine.Vector2, float> SeaOver;
    public static System.Func<UnityEngine.Vector2, double, float> BirdsHome;

    [UnityEngine.RuntimeInitializeOnLoadMethod(UnityEngine.RuntimeInitializeLoadType.SubsystemRegistration)]
    public static void Reset()
    {
        ComesTo = null;
        Blows = null;
        SeaOver = null;
        BirdsHome = null;
    }
}
