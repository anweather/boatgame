// What the great storm left of the home village (S10, behind -storm-over-home), for the save and for a crew's friends: the village's own line of text (HomeVillageRuin.Text), kept here by the machine that decides, read by whoever writes the save or carries it to another machine, so none names another. A load puts the saved text in Loaded and a friend's machine gets the host's by Told. Cleared as the game starts, and always empty until the storm has begun. ComesTo is where whoever the storm takes comes to themselves, under the hill where the village sits, Blows the wind on somebody's feet at a place, SeaOver how high the sea stands over the ground there, BirdsHome what share of a roost's birds still come home to it.
public static class RuinKept
{
    public static System.Func<string> Text;
    public static System.Action<string> Told;
    public static string Loaded;
    public static System.Func<(UnityEngine.Vector3 at, float facing)?> ComesTo;
    public static System.Func<UnityEngine.Vector2, UnityEngine.Vector2> Blows;
    public static System.Func<UnityEngine.Vector2, float> SeaOver;
    public static System.Func<UnityEngine.Vector2, double, float> BirdsHome;

    public static string Saved => Loaded ?? Text?.Invoke() ?? "";

    [UnityEngine.RuntimeInitializeOnLoadMethod(UnityEngine.RuntimeInitializeLoadType.SubsystemRegistration)]
    public static void Reset()
    {
        Text = null;
        Told = null;
        Loaded = null;
        ComesTo = null;
        Blows = null;
        SeaOver = null;
        BirdsHome = null;
    }
}
