// What a save holds of the hens that are out in the dark at home (-first-evening): how they stand now (said, HensOutSaid), kept here from one day's animals to the next, and the text of a save that was opened, until the village's animals take it. Empty with no evening begun, and then a save has no line of it.
public sealed class HensKept
{
    public static readonly HensKept Now = new();

    public HensOutSaid said = new();
    public string loaded;

    public string Saved => loaded ?? said.Text;

    [UnityEngine.RuntimeInitializeOnLoadMethod(UnityEngine.RuntimeInitializeLoadType.SubsystemRegistration)]
    static void Reset() => (Now.said, Now.loaded) = (new HensOutSaid(), null);
}
