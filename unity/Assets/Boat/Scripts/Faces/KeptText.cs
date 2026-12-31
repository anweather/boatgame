using System;
using UnityEngine;

// The texts the crew's world is kept in, a row each: whoever holds a thing gives its text, whoever writes the save or carries it to a friend's machine asks here, so neither names the other. A load puts the saved text in Loaded, which its holder takes the next time it looks (until then the save hands it on untouched); a friend's machine gets the host's by Told. Cleared as the game starts, and empty for whatever is not in play.
public sealed class KeptText
{
    public static readonly KeptText Aboard = new(), Asks = new(), Between = new(), FarTowns = new(), NewHomeDeeds = new(), Ruin = new(), Shores = new(), Song = new(), Words = new();

    static readonly KeptText[] all = { Aboard, Asks, Between, FarTowns, NewHomeDeeds, Ruin, Shores, Song, Words };

    public Func<string> Text;
    public Action<string> Told;
    public string Loaded;

    public string Saved => Loaded ?? Text?.Invoke() ?? "";

    public bool Take(out string loaded)
    {
        loaded = Loaded;
        Loaded = null;
        return loaded != null;
    }

    public static void NothingToLoad()
    {
        foreach (var kept in all) kept.Loaded = null;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    public static void Reset()
    {
        foreach (var kept in all) (kept.Text, kept.Told, kept.Loaded) = (null, null, null);
    }
}
