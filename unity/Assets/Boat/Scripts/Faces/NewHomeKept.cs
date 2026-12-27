// What a crew has done for its village's new home, for the save, for its friends and for whoever lands its people (#1631, behind -new-home): the text of the deeds (RisingDeeds: who came ashore when, the timber brought, what was saved, which works were paid for), kept here by whoever holds them (NewHomeInPlay), so that the save, the network and the chapter that carries the village name none of it. Land says that households (a bit each, all of them when none are named) have come ashore at a second of the world's clock. A load puts the saved text in Loaded and a friend's machine gets the host's by Told. Where is where the village is now: nothing until its first fire is lit on the new island, then that fire's place in the world, for whatever follows home there. Cleared as the game starts, and always empty without the switch.
public static class NewHomeKept
{
    public const int Everyone = -1;

    public static System.Func<string> Text;
    public static System.Action<string> Told;
    public static System.Action<double, int> Lands;
    public static string Loaded;
    public static NewHomeAt Where;

    public static string Saved => Loaded ?? Text?.Invoke() ?? "";

    public static void Land(double world, int households = Everyone) => Lands?.Invoke(world, households);

    [UnityEngine.RuntimeInitializeOnLoadMethod(UnityEngine.RuntimeInitializeLoadType.SubsystemRegistration)]
    public static void Reset()
    {
        Text = null;
        Told = null;
        Lands = null;
        Loaded = null;
        Where = null;
    }
}

public sealed class NewHomeAt
{
    public readonly UnityEngine.Vector2 village, landing;

    public NewHomeAt(UnityEngine.Vector2 village, UnityEngine.Vector2 landing)
    {
        this.village = village;
        this.landing = landing;
    }
}
