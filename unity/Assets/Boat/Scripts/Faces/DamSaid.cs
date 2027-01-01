// How the dam's lake and its gate stand (702), as text (DamKept): what the host tells of them, whose hands draw the wheel and which way, and what the save holds, kept here so that neither the dam, the net nor the save names another. A load puts the saved text in loaded; the dam takes it the next time it is stepped.
public sealed class DamSaid
{
    public System.Action<string> told;
    public System.Action<int, int> asked;
    public System.Func<string> text;
    public string loaded;

    public string Saved => loaded ?? text?.Invoke() ?? "";
}
