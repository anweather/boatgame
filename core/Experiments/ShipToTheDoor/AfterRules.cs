// The rules one crew's second half is played by, from the day its ship is launched: whether a city's people name the next city (Told), whether each far city makes a part she can wear and what it does at sea (Parts), whether the old song is kept in pieces and where (Song: heard in the city, or carried home by the one who sings it), whether what a new home needs is to be had on the way (Things), what begins the great storm (Storm), and whether the crew follows any of it (Follows). As built none of them is there.
public enum SongKept
{
    Nowhere,
    WholeInEveryCity,
    ALineACity,
    ASingerACity,
}

public enum StormBegins
{
    Never,
    OnTheClock,
    ThreeWorksOrFourCities,
    ThreeLinesHeard,
    TheSongWhole,
    TheDoorSeen,
}

public sealed class AfterRules
{
    public string name;
    public bool told, parts, things, follows = true;
    public SongKept song;
    public StormBegins storm;
    public int stormEvening, onlyOneTemper = -1;

    public const int PartCoins = 160, PartStanding = 1;

    static AfterRules All(string name, StormBegins storm, int evening = 0, bool follows = true) => new() { name = name, told = true, parts = true, things = true, song = SongKept.ASingerACity, storm = storm, stormEvening = evening, follows = follows };

    public static readonly AfterRules[] Tried =
    {
        new() { name = "as built" },
        new() { name = "as the song's sounds are made: the whole song in every city", song = SongKept.WholeInEveryCity, storm = StormBegins.TheDoorSeen },
        new() { name = "a city's people name the next city, no more", told = true },
        new() { name = "a. each far city's part for the ship", told = true, parts = true },
        new() { name = "b. the song in pieces, a line a city", told = true, song = SongKept.ALineACity, storm = StormBegins.TheDoorSeen },
        new() { name = "c. what a new home needs, had on the way", things = true },
        new() { name = "d. the singer comes home with you", told = true, things = true, song = SongKept.ASingerACity, storm = StormBegins.TheDoorSeen },
        new() { name = "a, b and c", told = true, parts = true, things = true, song = SongKept.ALineACity, storm = StormBegins.TheDoorSeen },
        All("a, c and d: the one way", StormBegins.TheDoorSeen),
        All("the one way, the storm at the song whole", StormBegins.TheSongWhole),
        All("the one way, the storm at the third line", StormBegins.ThreeLinesHeard),
        All("the one way, the storm in the eighth evening", StormBegins.OnTheClock, 8),
        All("the one way, the storm in the twelfth evening", StormBegins.OnTheClock, 12),
        All("the one way, the storm at three works or four cities", StormBegins.ThreeWorksOrFourCities),
        All("the one way, and a crew that follows none of it", StormBegins.TheDoorSeen, 0, false),
        All("the same, the storm in the twelfth evening", StormBegins.OnTheClock, 12, false),
    };
}
