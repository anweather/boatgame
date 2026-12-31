// Work that failed, for whoever asks for it at every frame: said in the log once, and tried again no more than every ten seconds, until it has worked. Asked with the machine's own seconds as long as it stands failed.
public sealed class TriedAgain
{
    public const double After = 10.0;

    double from;
    bool said, waits;

    public bool Due(double seconds, out bool says)
    {
        says = !said;
        said = true;
        if (waits && seconds >= from)
        {
            waits = false;
            return true;
        }
        if (!waits) from = seconds + After;
        waits = true;
        return false;
    }

    public void Worked() => said = waits = false;
}
