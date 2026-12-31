// How far an island being handed over has come, and what of it may be seen and stood on (brief 586): the handing over is cut in slices with frames between them, so none of an island is seen until all of it is handed over and can be stood on, whether a far shape stands in for it or nothing does. The leaves its plants wear are painted meanwhile, and it waits for them too, for without them its woods stand in other shapes and change before the eye; but no longer than LeavesWaited once all else is there, and never once it is seen. Raised at once, with no frame between, it is seen from the start.
public sealed class LandComing
{
    public const double LeavesWaited = 10.0;

    double waitsFrom = double.NaN;
    bool atOnce, gaveUp;

    public bool HandedOver { get; private set; }

    public bool Solid { get; private set; }

    public bool Stands { get; private set; }

    public bool Dressed { get; private set; }

    public bool Shown { get; private set; } = true;

    public double Waited { get; private set; }

    public bool ShownWhole => HandedOver && Stands && Shown;

    public void Begins(bool atOnce)
    {
        (HandedOver, Solid, Stands, Dressed, Shown) = (false, false, false, false, atOnce);
        (this.atOnce, gaveUp, waitsFrom, Waited) = (atOnce, false, double.NaN, 0.0);
    }

    public void AllHandedOver() => HandedOver = true;

    public void AllSolid()
    {
        Solid = HandedOver;
        if (atOnce) Stands = Dressed = Solid;
    }

    public bool GivesUpOnLeaves(bool painting, double now)
    {
        if (!Solid || Stands && Shown) return false;
        if (!painting || gaveUp)
        {
            waitsFrom = double.NaN;
            Dressed = Stands = true;
            return false;
        }
        if (double.IsNaN(waitsFrom)) waitsFrom = now;
        Waited = now - waitsFrom;
        Dressed = gaveUp = Waited >= LeavesWaited;
        Stands |= Dressed;
        return gaveUp;
    }

    public bool Changes(bool near)
    {
        bool shows = HandedOver && Stands && near && (Shown || Dressed);
        if (shows == Shown) return false;
        Shown = shows;
        return true;
    }
}
