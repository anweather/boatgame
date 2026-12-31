// The first hour told by those who are there (-first-hour, off; docs/work/reviews/first-hour): with it two of home's people stand at the dock as the first raft comes in (HomeFirstLanding), the first of them to speak says where the new mast stands and no longer sends a crew for a canoe (CrewLacks), home tells first of the village over the water, where its first parcel goes (KnownIsles.Next), and whoever has told of a shore, or is near as a job over the water is taken, says that time goes by for a crew that sits down, or by night that it is morning for who lies down by the fire (TalkRound.how). Which of the two is still to be said, by the book of what has been said and the hour; each once a game. Every player in a crew must start with the same.
public static class FirstHour
{
    public const string Flag = "-first-hour", ToldToSit = "told-to-sit", ToldOfTheNight = "told-of-the-night", OverTheWater = "bound-over-the-water";
    public const float DarkFrom = 19.5f, LightFrom = 5.5f;

    public static readonly bool On = CommandLine.Has(Flag);

    public static bool Dark(float hour) => hour >= DarkFrom || hour < LightFrom;

    public static CrewLacks Left(SpokenBook book, float hour, bool overTheWater)
    {
        if (book == null) return CrewLacks.Nothing;
        if (Dark(hour) && !book.Has(ToldOfTheNight)) return CrewLacks.Night;
        return overTheWater && !book.Has(ToldToSit) ? CrewLacks.Sitting : CrewLacks.Nothing;
    }

    public static string DeedOf(CrewLacks told) => told == CrewLacks.Night ? ToldOfTheNight : ToldToSit;

    public static CrewLacks AtTheDock(bool noMast, CrewLacks forACanoe, bool logsIn) =>
        noMast ? CrewLacks.Mast : logsIn ? forACanoe : CrewLacks.Nothing;
}
