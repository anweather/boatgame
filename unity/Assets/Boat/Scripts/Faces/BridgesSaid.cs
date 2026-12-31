// How the castle town's drawbridges stand (#1824), as text (CastleBridges): what the host tells of them, whose hand turns which, and what the save holds, kept here so that neither the bridges, the net nor the save names another. A load puts the saved text in loaded; the bridges take it the next time they are stepped.
public sealed class BridgesSaid
{
    public System.Action<string> told;
    public System.Action<int, int, int> asked;
    public System.Func<string> text;
    public string loaded;

    public string Saved => loaded ?? text?.Invoke() ?? "";
}
