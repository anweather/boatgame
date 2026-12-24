// When the host works out who runs which boat (NetDomains): once every Every seconds, and never while a save is being loaded (#1573), as a load takes every boat back, waits for its place to be made, and only then lays the boats; a boat given away or put to sleep in that wait is one the load cannot move.
public sealed class DomainSteps
{
    public const float Every = 1f;

    float next;

    public bool Held { get; private set; }

    public bool Due(float now)
    {
        if (Held || now < next) return false;
        next = now + Every;
        return true;
    }

    public void Hold() => Held = true;

    public void Release(float now)
    {
        Held = false;
        next = now + Every;
    }
}
