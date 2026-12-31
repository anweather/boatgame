using System.Collections.Generic;
using UnityEngine;

// What whoever sails along does when they have said all they had to say (PassengerVoyage; -somebody-comes): a long way empties anybody, and nobody talks all the way: after ChatsFor things said of themselves, of each other or of the weather there comes one of these instead, then one more thing said, and so on. When a word would have been due they look where one of the crew has been looking for a while, or trail a hand in the water when she runs quietly, or sing the line their village has of the old song and hum it once more, or, on a long voyage or by night, sleep against the mast, or on their knees where the mast is somebody else's. Which it is comes from what is there and from who they are, the one they have done least first and none twice running; then comes a silence longer than any before it, and nothing is said to fill it. It lasts as long for the player as it says here, however the world hurries.
public sealed partial class PassengerVoyage
{
    public const float GazesFor = 5f, GazesWithin = 12f, GazesAside = 25f, LooksAlongFor = 16f, TrailsFor = 45f, NapsFor = 120f, NapsAfter = 300f, Longer = 1.15f, FarOff = 900f;
    public const int ChatsFor = 3;

    static readonly PassengerDoes[][] rather =
    {
        new[] { PassengerDoes.Trails, PassengerDoes.LooksAlong, PassengerDoes.Sings, PassengerDoes.Naps },
        new[] { PassengerDoes.Naps, PassengerDoes.Sings, PassengerDoes.LooksAlong, PassengerDoes.Trails },
        new[] { PassengerDoes.Sings, PassengerDoes.Trails, PassengerDoes.LooksAlong, PassengerDoes.Naps },
        new[] { PassengerDoes.LooksAlong, PassengerDoes.Trails, PassengerDoes.Naps, PassengerDoes.Sings },
    };

    readonly Dictionary<int, (float way, float seconds)> gazes = new();
    readonly Dictionary<(int, PassengerDoes), int> passed = new();
    PassengerDoes last;
    int chatted;
    float passing;

    public static bool Passes(PassengerDoes does) => does is PassengerDoes.LooksAlong or PassengerDoes.Trails or PassengerDoes.Sings or PassengerDoes.Naps;

    public static float SingsALine => FireSong.Breath + FireSong.LineSeconds(FireSong.Villages) + FireSong.Pause;

    public static float PassesFor(PassengerDoes does) => does switch { PassengerDoes.LooksAlong => LooksAlongFor, PassengerDoes.Trails => TrailsFor, PassengerDoes.Sings => SingsALine * 2f, _ => NapsFor };

    void Gazes(PassengerSeen s)
    {
        foreach (var c in s.crew)
        {
            if (!c.aboard) continue;
            var g = gazes.TryGetValue(c.id, out var known) ? known : (way: c.looks, seconds: 0f);
            gazes[c.id] = Mathf.Abs(Mathf.DeltaAngle(g.way, c.looks)) < GazesWithin ? (g.way, g.seconds + s.real) : (c.looks, 0f);
        }
    }

    float? SomebodyGazes(PassengerSeen s)
    {
        foreach (var c in s.crew)
            if (c.aboard && gazes.TryGetValue(c.id, out var g) && g.seconds > GazesFor && Mathf.Abs(Mathf.DeltaAngle(s.heading, g.way)) > GazesAside) return g.way;
        return null;
    }

    bool Fits(PassengerDoes does, PassengerOne one, PassengerSeen s) => does switch
    {
        PassengerDoes.LooksAlong => !s.Dark && SomebodyGazes(s).HasValue,
        PassengerDoes.Trails => !s.Dark && !s.railed && rough < CalmUnder && s.heel < LurchesAt * 0.5f,
        PassengerDoes.Naps => s.Dark || s.world - one.since > NapsAfter,
        _ => true,
    };

    bool PassesTheTime(int who, PassengerOne one, PassengerSeen s)
    {
        PassengerDoes? best = null;
        foreach (var does in rather[who])
            if (does != last && Fits(does, one, s) && (best is not { } b || passed.GetValueOrDefault((who, does)) < passed.GetValueOrDefault((who, b)))) best = does;
        if (best is not { } it) return false;
        if (it == PassengerDoes.LooksAlong)
        {
            float way = SomebodyGazes(s).Value * Mathf.Deg2Rad;
            (told.sightAt, told.sightHigh) = (World.Of(s.at + new Vector2(Mathf.Sin(way), Mathf.Cos(way)) * FarOff), 0f);
        }
        told.atTheMast = it == PassengerDoes.Naps && !s.railed && !s.crew.Exists(c => c.aboard && (c.on - PassengerSeats.ByTheMast).magnitude < PassengerSeats.MastWants);
        passed[(who, it)] = passed.GetValueOrDefault((who, it)) + 1;
        passing = 0f;
        last = it;
        chatted = ChatsFor - 1;
        (quiet, still) = (Mathf.Lerp(QuietFrom, QuietTo, U(3)) * Longer + PassesFor(it), 0f);
        return Does(it, s.world);
    }
}
