// One player's hand at the chair in the hollow's Light (brief 373): it closes on what it could take there, and from then until it opens, or its owner is no longer afoot in the hall, it is told of once: a close, then an open. A hand that was closed already takes nothing.
public sealed class ChairHands
{
    bool was, on;

    public bool On => on;

    public (bool closes, bool opens) Step(bool held, bool here, bool could)
    {
        bool closes = held && !was && here && could && !on, opens = on && (!held || !here);
        was = held;
        on = closes || on && !opens;
        return (closes, opens);
    }
}
