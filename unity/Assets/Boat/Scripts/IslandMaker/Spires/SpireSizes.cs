using UnityEngine;

// The three sizes of the island of spires (brief 406), each as its few numbers: how high its highest spire, how far its land goes for that height, how much of the height is the broad mountain under them, how low its crests' lowest spires, how many spires stand on its crests, in the wood at its foot and in the sea before its shore. The great one is one a world and has the city's seat; the others hold nobody, and nobody can tell from far off which is which.
public enum SpireSize
{
    Small,
    Middle,
    Great,
}

public readonly struct SpireNumbers
{
    public readonly float lowest, highest, wide, more, massif, landing, least;
    public readonly int crest, wood, sea;

    SpireNumbers(float lowest, float highest, float wide, float more, float massif, float landing, float least, int crest, int wood, int sea)
    {
        this.lowest = lowest;
        this.highest = highest;
        this.wide = wide;
        this.more = more;
        this.massif = massif;
        this.landing = landing;
        this.least = least;
        this.crest = crest;
        this.wood = wood;
        this.sea = sea;
    }

    static readonly SpireNumbers[] all =
    {
        new(150f, 400f, 1.15f, 110f, 0.3f, 34f, 0.26f, 15, 6, 4),
        new(700f, 1200f, 1.02f, 190f, 0.4f, 70f, 0.15f, 22, 11, 6),
        new(2600f, 2600f, 0.9f, 260f, 0.5f, 120f, 0.14f, 30, 18, 9),
    };

    public static SpireNumbers Of(SpireSize size) => all[(int)size];

    public float Peak(float share) => Mathf.Lerp(lowest, highest, share);

    public float Reach(float peak) => peak * wide + more;
}
