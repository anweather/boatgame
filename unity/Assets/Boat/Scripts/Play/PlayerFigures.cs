using UnityEngine;

// The people in place of the robot (#149, -people, one of the new parts everybody has, D66): which person a player's body is (PeoplePicked, by the world's seed; -people <name> makes everyone's first player that one, for a look at them), and each model's own measures (docs/design/studies/149-figures/people/).
public static class PlayerFigures
{
    public const string Flag = "-people";

    public static bool On = CommandLine.Has(Flag);

    public static readonly (string model, float eyes, float seat)[] Measures =
    {
        ("man", 1.648f, 0.135f),
        ("woman", 1.539f, 0.130f),
        ("fisher", 1.730f, 0.146f),
        ("cook", 1.570f, 0.132f),
        ("weaver", 1.628f, 0.133f),
        ("grower", 1.460f, 0.120f),
        ("old-man", 1.563f, 0.135f),
        ("old-woman", 1.428f, 0.118f),
        ("boy", 1.140f, 0.093f),
        ("girl", 1.229f, 0.104f),
        ("ice-cutter", 1.722f, 0.146f),
        ("sled-maker", 1.512f, 0.124f),
        ("boatwright", 1.706f, 0.143f),
        ("healer", 1.507f, 0.123f),
        ("grower-south", 1.624f, 0.133f),
        ("child-3", 1.067f, 0.091f),
    };

    public static string Chosen { get; set; } = NameAfter(CommandLine.Given);

    public static string NameAfter(string[] given)
    {
        int at = System.Array.IndexOf(given, Flag);
        return at >= 0 && at + 1 < given.Length && given[at + 1].Length > 0 && given[at + 1][0] != '-' ? given[at + 1].Replace('-', ' ') : null;
    }

    public static PersonRow Of(PeopleRows rows, int seed, int player) => PeoplePicked.Player(rows, seed, player, player == 0 ? Chosen : null);

    public const float NearTo = 35f, Closes = 9f;

    static (string model, float eyes, float seat) Measure(string model)
    {
        foreach (var m in Measures)
            if (m.model == model) return m;
        return Measures[0];
    }

    public static float Eyes(string model) => Measure(model).eyes;

    public static float Seat(string model) => Measure(model).seat;

    public static float Closing(float closed, bool holds, float dt) => Mathf.MoveTowards(closed, holds ? 1f : 0f, dt * Closes);
}
