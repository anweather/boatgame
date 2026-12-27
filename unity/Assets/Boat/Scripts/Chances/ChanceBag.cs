// The chance moments dealt from a bag (experiment #1341, off by default, -chance-bag): each sign of a kind that passed harmless raises the next one's odds by step times its start, and the start is lower times the kind's own odds, so a crew sees about the same strikes as without it but fewer long runs of harmless signs; still fixed by the seed and the moment's place and tick. The bite's count travels with the book's shared state and is saved with it (ChanceShared.bitesHarmless), so the bite is ready to turn on; the other kinds' counts are the book's own, neither shared nor saved.
public readonly struct ChanceBag
{
    public const string Flag = "-chance-bag";
    public static bool On = CommandLine.Has(Flag);

    public readonly float lower, step;

    public ChanceBag(float lower, float step)
    {
        this.lower = lower;
        this.step = step;
    }

    public float Times(int harmless) => lower * (1f + step * harmless);

    public static readonly ChanceBag Lightning = new(0.232f, 1f);
    public static readonly ChanceBag ChafedLine = new(0.355f, 1f);
    public static readonly ChanceBag BigSea = new(0.997f, 1f);
    public static readonly ChanceBag Bite = new(0.467f, 1f);

    public static ChanceBag Of(ChanceKind kind) => kind switch
    {
        ChanceKind.Lightning => Lightning,
        ChanceKind.ChafedLine => ChafedLine,
        ChanceKind.BigSea => BigSea,
        ChanceKind.Bite => Bite,
        _ => new(1f, 0f),
    };
}
