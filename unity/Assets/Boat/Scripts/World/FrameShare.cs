using System.Collections.Generic;

// One budget a frame on the main thread for everything that is brought in as the crew sails (islands raised, the broken rock's chunks, the crew's ship, the near isle's village, the homes of the ordinary islands, the far islands): each asks for its turn before a piece of work and hands it back after, and once the frame's milliseconds are spent the rest wait. Nobody is starved: one that has waited MostWaits frames is owed the next frame, first and alone until it has had its turn. Only shared once a new part joins it (Join: the broken cliffs, the ship made as a home, the near isle, the ordinary islands' homes); before that every turn is given at once, as the game always did. While a new game holds its player in the dark there is no such debt, but what they wait for (awaited) is never refused. Where somebody knows how long this picture has taken already (Room: Frame/PictureRoom), no more is given than it still has room for, and a picture with none does only what is owed.
public sealed class FrameShare
{
    public const double BudgetMs = 2.0, LeastMs = 0.5, DarkMs = 60.0;
    public const int MostWaits = 3;

    public static readonly FrameShare Now = new();

    sealed class Stream { public string who; public int waited, asked; }

    readonly Dictionary<string, Stream> streams = new();
    readonly HashSet<string> joined = new();
    int frame = int.MinValue, turns;
    double spent, began = double.NaN;
    Stream owed;

    public bool Shared => joined.Count > 0;

    public bool InTheDark { get; set; }

    bool Held => Shared || InTheDark;

    public System.Func<double, double, double> Room = (_, _) => BudgetMs;

    double Budget(double seconds) => InTheDark ? DarkMs : System.Math.Clamp(Room(double.IsNaN(began) ? seconds : began, SpentMs), LeastMs, BudgetMs);

    public double SpentMs => spent * 1000.0;

    public void Join(string who) => joined.Add(who);

    public void Leave(string who) => joined.Remove(who);

    void Turned(int to)
    {
        if (to == frame) return;
        if (owed != null && owed.asked != frame) owed.waited = 0;
        frame = to;
        spent = 0.0;
        turns = 0;
        owed = null;
        foreach (var s in streams.Values)
            if (s.waited >= MostWaits && (owed == null || s.waited > owed.waited)) owed = s;
    }

    public bool Begin(string who, int now, double seconds, bool awaited = false)
    {
        Turned(now);
        if (!streams.TryGetValue(who, out var s)) streams[who] = s = new Stream { who = who };
        s.asked = now;
        bool mine = !Held || InTheDark && awaited || (InTheDark || owed == s || owed == null && Room(seconds, SpentMs) > 0.0) && (turns == 0 || SpentMs < Budget(seconds));
        if (!mine)
        {
            s.waited++;
            return false;
        }
        s.waited = 0;
        if (owed == s) owed = null;
        turns++;
        began = seconds;
        return true;
    }

    public double LeftMs(double seconds) => !Held || double.IsNaN(began) ? BudgetMs : Budget(seconds) - SpentMs - (seconds - began) * 1000.0;

    public bool Left(double seconds) => LeftMs(seconds) > 0.0;

    public bool More(double seconds) => Held && !double.IsNaN(began) && Left(seconds);

    public void End(double seconds)
    {
        if (!double.IsNaN(began)) spent += seconds - began;
        began = double.NaN;
    }
}
