// How far an island being handed over has come, and what of it may be seen and stood on (brief 586): the handing over is cut in slices with frames between them, so none of an island is seen until all of it is handed over and can be stood on, whether a far shape stands in for it or nothing does. Raised at once, with no frame between, it is seen from the start.
public sealed class LandComing
{
    public bool HandedOver { get; private set; }

    public bool Stands { get; private set; }

    public bool Shown { get; private set; } = true;

    public bool ShownWhole => HandedOver && Stands && Shown;

    public void Begins(bool atOnce) => (HandedOver, Stands, Shown) = (false, false, atOnce);

    public void AllHandedOver() => HandedOver = true;

    public void AllSolid() => Stands = HandedOver;

    public bool Changes(bool near)
    {
        bool shows = HandedOver && Stands && near;
        if (shows == Shown) return false;
        Shown = shows;
        return true;
    }
}
