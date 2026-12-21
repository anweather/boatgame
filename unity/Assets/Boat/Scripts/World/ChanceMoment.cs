// A chance moment (D23, B289): its kind, its place, when its sign began on the shared clock and, for one settled at a time of its own (the freak wave's, B490: in its wave's last 15 s), when it settles, which is all that travels between players; and the budget it is kept to (no new one before quietUntil), and the bites that came to nothing since the last one that took (bitesHarmless, the bite's bag, #1341), all three saved with the game.
public enum ChanceKind { None, Lightning, ChafedLine, BigSea, Bite }

public enum ChanceEnd { None, Waiting, Happened, Passed }

[System.Serializable]
public struct ChanceMoment : System.IEquatable<ChanceMoment>
{
    public int kind;
    public long place;
    public double began;
    public double settles;

    public ChanceKind Kind => (ChanceKind)kind;

    public bool Waiting => kind != (int)ChanceKind.None;

    public bool Equals(ChanceMoment o) => kind == o.kind && place == o.place && began == o.began && settles == o.settles;
}

[System.Serializable]
public struct ChanceShared : System.IEquatable<ChanceShared>
{
    public ChanceMoment waiting;
    public double quietUntil;
    public int bitesHarmless;

    public bool Equals(ChanceShared o) => waiting.Equals(o.waiting) && quietUntil == o.quietUntil && bitesHarmless == o.bitesHarmless;
}

public readonly struct ChanceSettled
{
    public readonly ChanceMoment moment;
    public readonly ChanceEnd end;
    public readonly long tick;
    public readonly int seed;

    public ChanceSettled(ChanceMoment moment, ChanceEnd end, long tick, int seed)
    {
        this.moment = moment;
        this.end = end;
        this.tick = tick;
        this.seed = seed;
    }

    public double At => tick * ChanceBook.Tick;

    public int Which(int count) => System.Math.Min(count - 1, (int)(Seeded.Chance(seed, moment.kind, moment.place, tick, 1) * count));
}
