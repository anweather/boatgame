using System.Collections.Generic;

// The banks of the sea by ear in Unity (-ears): the takes' banks read in the background and kept packed (BankReader); until a bank is in, what it plays is silent. Its loops are held with all the others (LoopsHeld).
public sealed class SeaBanks
{
    static readonly Dictionary<string, HeldSamples> takes = new();
    static bool asked;

    public static void Read()
    {
        if (asked) return;
        asked = true;
        var named = new HashSet<string>();
        foreach (EarSound s in System.Enum.GetValues(typeof(EarSound)))
        {
            string bank = SeaTakes.Of(s).bank;
            if (named.Add(bank)) BankReader.Ask(SeaTakes.Folder + bank, read => takes[bank] = read);
        }
    }

    public static HeldSamples Of(EarSound sound) => takes.TryGetValue(SeaTakes.Of(sound).bank, out var read) ? read : null;
}
