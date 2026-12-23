// The five kinds of crew whose eyes are counted (brief 145), each played through its first ten hours of story by the program of the three studies before (../FirstEvenings, ../EveningsToTheShip, ../ShipToTheDoor) on the game's own rules with its fog left in: one careful player, two, four, two in a hurry and two who wander.
using System.Collections.Generic;

public sealed class WatchedCrew
{
    public const double Hours = 10.0;

    public string name;
    public Temper temper;
    public int players;

    public static readonly WatchedCrew[] All =
    {
        new() { name = "one player", temper = Temper.Careful, players = 1 },
        new() { name = "two players", temper = Temper.Careful, players = 2 },
        new() { name = "four players", temper = Temper.Careful, players = 4 },
        new() { name = "two in a hurry", temper = Temper.Greedy, players = 2 },
        new() { name = "two who wander", temper = Temper.Wandering, players = 2 },
    };

    public EveningCrew Played(WholeWorld whole, EveningWeather near, EveningWeather far)
    {
        EveningCrew.StopsAt = Hours * 3600.0;
        var crew = new EveningCrew(whole.RaftsSea(), near, temper, players, WayRules.Tried[23].rules);
        crew.PlayToTheDoor(whole, WayRules.Tried[23], AfterRules.Tried[0], far);
        return crew;
    }

    public static List<Passed> TenHours(EveningCrew crew) => crew.passed.FindAll(p => p.played < Hours * 3600.0);
}
