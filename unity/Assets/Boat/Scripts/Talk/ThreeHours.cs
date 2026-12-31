// What makes a crew sail again (-three-hours, off; docs/work/reviews/three-hours): once the village over the water has been called at, home's people tell of two shores and not of one, every second of them of the other (TaleOf), so that two friends who spoke with different people have something to settle; each shore told of has a question to it that only going there answers (WhyThere), put again when the crew is home and answered a while later (KnownShores.Asked), so that whoever has been has time to say it first; and a thing somebody left on a far shore, brought home in a hand, is known there by whoever is near (KnownHere.Two.Found).
public static class ThreeHours
{
    public const string Flag = "-three-hours";
    public const double ThinksFor = 6.0;
    public const float HopKm = 10f, AnotherLandWithin = 3f;

    public static readonly bool On = CommandLine.Has(Flag);

    public static ShoreTold TaleOf(int person, ShoreTold one, ShoreTold other) => other != null && person % 2 == 1 ? other : one;

    public static TalkSent FromBeside(int who, int to, ShoreTold one, ShoreTold other, double now) =>
        one == null || other == null ? new TalkSent(who, KnownHere.Neighbour + to, (int)TalkKind.Echo, -1, true, now)
        : new TalkSent(who, KnownHere.Neighbour + to, (int)TalkKind.Shore, (TaleOf(to, one, other) == one ? other : one).number, true, now);

    public static string KnewIt(int thing) => "knew-" + thing;
}
