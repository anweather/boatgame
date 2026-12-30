using System;
using System.Collections.Generic;

// What somebody in a far town says to a crew that comes again (D67, brief 417), drafts for the user: rows with the visit they wait for and what must be so by the crew's book and the day; the first that holds and was never said is said, AVisit of them a visit, each once in a world. Who has come five times is known by their step. What is asked is said as a thing one lacks, never as a task. A question about another far town (ofAnother, #1568, only with -asks-that-send) is put to a crew that has not been there, and what they say to it once it has: the city in the cave wonders about the one above the clouds. The other way round it is not asked, for that would tell where the way through the mountain comes out. Under the sea nobody speaks: as many small lamps as one has come times (LampsMost at most) swim round the bell.
public sealed class VisitLine
{
    public string id, words;
    public FarTown town;
    public int from = 1;
    public bool ofAnother;
    public Func<CityBook, double, bool> holds;
}

public static class CityVisits
{
    public const int AVisit = 2, LampsMost = 5;
    public const double LongAwayDays = 20.0;

    static bool Lacks(CityBook b, FarTown t, Brought x) => b.Count(t, x) == 0;

    static bool Given(CityBook b, FarTown t, TownGift g) => b.Of(t).given.ContainsKey(g);

    static VisitLine P(string id, int from, Func<CityBook, double, bool> holds, string words) => new() { town = FarTown.Peak, id = id, from = from, holds = holds, words = words };

    static VisitLine H(string id, int from, Func<CityBook, double, bool> holds, string words) => new() { town = FarTown.Hollow, id = id, from = from, holds = holds, words = words };

    static VisitLine Another(VisitLine line)
    {
        line.ofAnother = true;
        return line;
    }

    public static readonly VisitLine[] All =
    {
        P("five", 5, (_, _) => true, "You didn't wait for a hand this time. Both feet. I saw."),
        P("rope", 2, (b, _) => b.Of(FarTown.Peak).deeds.Contains("rope"), "You held her, the lot of you. She tells it shorter than it was."),
        P("long", 2, (b, _) => b.Of(FarTown.Peak).awayDays >= LongAwayDays, "That was a grey hour and a half. I'd begun to ask the cap."),
        P("again", 2, (b, _) => !Lacks(b, FarTown.Peak, Brought.Fish), "You again. That knot was slack last time. Show me. It holds."),
        P("cloth", 3, (b, _) => !Lacks(b, FarTown.Peak, Brought.Salt), "That long blue one on the Lip is yours. Blue's for what you want back."),
        P("fire", 2, (b, _) => b.Enough(FarTown.Peak, Brought.Fish), "We burn what was in your fish. Did it show, from the floor?"),
        P("early", 3, (b, _) => Given(b, FarTown.Peak, TownGift.Kite), "And the blue one? Early, isn't she. She can't help it."),
        P("bench", 5, (b, _) => !Lacks(b, FarTown.Peak, Brought.Timber), "Your end of the log is cold when you're away. Nobody else sits there."),
        P("kite", 1, (b, _) => Given(b, FarTown.Peak, TownGift.Kite), "Let her stand by your own door. Look up, sleep, look again."),
        P("salt", 2, (b, _) => Lacks(b, FarTown.Peak, Brought.Salt), "Blue runs, in our wet. Salt would hold it. There's none up here."),
        P("timber", 4, (b, _) => Lacks(b, FarTown.Peak, Brought.Timber), "On the Lip one stands. Nothing long enough to sit on ever came up."),
        P("hooks", 2, (b, _) => Lacks(b, FarTown.Peak, Brought.Fish), "Eight hooks. I dust them. Breathe first."),

        H("five", 5, (_, _) => true, "Five knots on my cord for you. Sit, that chair's been yours since the third."),
        Another(H("washed", 1, (b, _) => b.Of(FarTown.Hollow).said.Contains("wash") && b.Of(FarTown.Peak).visits > 0, "In the cloud? By hand? Then that's why their blue runs. We'd guessed at tears.")),
        Another(H("wash", 2, (b, _) => b.Of(FarTown.Peak).visits == 0, "They live over the rain, up on the roof. So what do they wash in? We argue it.")),
        H("chair", 2, (b, _) => b.Of(FarTown.Hollow).deeds.Contains("chair"), "You carried him out into the Light. He says you walk like a boat."),
        H("long", 2, (b, _) => b.Of(FarTown.Hollow).awayDays >= LongAwayDays, "We counted the lamps every night, and yours was always the one missing."),
        H("step", 2, (_, _) => true, "I heard you on the quay. The left foot is heavier."),
        H("leaf", 2, (b, d) => CityMarks.Of(b, FarTown.Hollow, d).palmHigh is > 0f and < 1.8f, "It has a leaf. The little ones whisper to it, so it's shy."),
        H("shade", 3, (b, d) => CityMarks.Of(b, FarTown.Hollow, d).palmHigh >= 1.8f, "One can sit under it now. So that's what they're for."),
        H("gate", 2, (b, _) => !Lacks(b, FarTown.Hollow, Brought.Timber), "Somebody burns a lamp at the gate for you, all night. We say so often."),
        H("red", 5, (b, _) => !Lacks(b, FarTown.Hollow, Brought.Cloth), "At noon the Light comes through your red. Everybody goes and stands in it."),
        H("lid", 1, (b, _) => Given(b, FarTown.Hollow, TownGift.LidLamp), "It has a lid. Say what you like with it, and nobody has to hear."),
        H("cake", 2, (b, _) => Given(b, FarTown.Hollow, TownGift.SaltCake), "Salt. We sweep it up. They'd give their blue for it, up on the roof."),
        H("box", 2, (b, _) => Lacks(b, FarTown.Hollow, Brought.Nut), "We keep a box of earth by the lamp. In case it's true, what they say about green."),
        H("white", 4, (b, _) => Lacks(b, FarTown.Hollow, Brought.Cloth), "We have white, and nearly white. Is it true you own a red?"),
        H("board", 2, (b, _) => Lacks(b, FarTown.Hollow, Brought.Timber), "That table was a ship, and it's all the ship we have. Sit. It's only soup."),
    };

    public static VisitLine Next(CityBook book, FarTown town, double day, bool ofAnother = false)
    {
        var t = book.Of(town);
        if (t.spoken >= AVisit) return null;
        foreach (var l in All)
            if (l.town == town && (ofAnother || !l.ofAnother) && t.visits >= l.from && !t.said.Contains(l.id) && l.holds(book, day)) return l;
        return null;
    }

    public static VisitLine Says(CityBook book, FarTown town, double day, bool ofAnother = false)
    {
        var l = Next(book, town, day, ofAnother);
        if (l != null) book.Says(town, l.id);
        return l;
    }

    public static int Lamps(CityBook book) => book.Enough(FarTown.Deep, Brought.Flame) ? Math.Min(book.Of(FarTown.Deep).visits, LampsMost) : 0;
}
