// What a crew has done for its village's new home as whoever lands its people and follows home asks it (#1631, behind -new-home); the text of its deeds is KeptText.NewHomeDeeds. Land says that households (a bit each, all of them when none are named) have come ashore at a second of the world's clock. Where is where the village is now: nothing until its first fire is lit on the new island, then that fire's place in the world, for whatever follows home there. Cleared as the game starts, and always empty without the switch.
public static class NewHomeKept
{
    public const int Everyone = -1;

    public static System.Action<double, int> Lands;
    public static NewHomeAt Where;

    public static void Land(double world, int households = Everyone) => Lands?.Invoke(world, households);

    [UnityEngine.RuntimeInitializeOnLoadMethod(UnityEngine.RuntimeInitializeLoadType.SubsystemRegistration)]
    public static void Reset()
    {
        Lands = null;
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
