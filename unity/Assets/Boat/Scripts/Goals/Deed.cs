// A deed (D23): one plain fact the game reports about what the crew did — got something, gave it, reached a place, sighted or charted an island, caught a fish, raised something from the bottom, hunted, escaped, rode out a storm, sounded a depth. Asks are made of steps that count deeds; nothing in the goals module reaches into the game, the game only tells it deeds.
public enum DeedKind
{
    Got,
    Gave,
    Reached,
    Sighted,
    Charted,
    Caught,
    Raised,
    Hunted,
    Escaped,
    Weathered,
    Sounded,
}

public readonly struct Deed
{
    public const int Anywhere = -1, AtSea = -2, AnyOne = -1;

    public readonly DeedKind kind;
    public readonly string what;
    public readonly int where, count, who;
    public readonly double when;

    public Deed(DeedKind kind, string what, int where, int count, double when, int who = AnyOne)
    {
        this.kind = kind;
        this.what = what ?? "";
        this.where = where;
        this.count = count;
        this.when = when;
        this.who = who;
    }

    public override string ToString() => $"{kind} {count} {what} at {where} ({when:0})";
}
