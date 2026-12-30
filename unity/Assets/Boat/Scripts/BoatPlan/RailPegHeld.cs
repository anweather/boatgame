// Where one boat's peg is, as every machine has it (#129, behind -find-the-way): the machine that runs her sets it, a copy asks her runner and is told, and one who comes later is told the same byte. Taking it out of its cut and setting it in another are the same ask. Plain, so two players and a late friend are tested without a network.
public sealed class RailPegHeld
{
    public int Cut { get; private set; }

    public byte Told => (byte)Cut;

    public bool Set(int cut)
    {
        if (!RailPegPlan.IsCut(cut)) cut = RailPegPlan.InTheLoop;
        if (cut == Cut) return false;
        Cut = cut;
        return true;
    }

    public bool Ask(int cut, bool runHere, System.Action<int> askRunner)
    {
        if (runHere) return Set(cut);
        askRunner?.Invoke(cut);
        return false;
    }
}
