using UnityEngine;

// How long a new game holds its player while the islands are made, and what it says meanwhile, as plain rules (Castaway steps it, HelmHud draws it): held until the ground under the player is there and never let go before; once it is, until what one sees from there stands too; after SeenFor from the start a far island's far shape will do for it, and after RestFor nothing more is waited for. While it holds, one line says so in plain words, another after LongFrom, and another when the ground cannot be made at all; beside it the share of the work done, which moves with the work alone and never goes back.
public sealed class StartHold
{
    public const float Least = 0.6f, SeenFor = 12f, RestFor = 30f, LongFrom = 120f;

    public const string Making = "The islands are being made.",
        Long = "The islands are still being made. This has taken more than two minutes, so something may be wrong: you can wait, or start Boat again.",
        Failed = "The island could not be made. Start Boat again.";

    public float Seconds { get; private set; }
    public bool Holds { get; private set; } = true;
    public float Share { get; private set; }
    bool failed;

    public bool Step(float seconds, bool ground, bool seen, bool standsIn, bool cannotBeMade)
    {
        if (!Holds) return false;
        Seconds += Mathf.Max(seconds, 0f);
        failed = cannotBeMade && !ground;
        Holds = !(ground && Seconds >= Least && (seen || standsIn && Seconds >= SeenFor || Seconds >= RestFor));
        return Holds;
    }

    public void Worked(int done, int all)
    {
        if (all > 0) Share = Mathf.Max(Share, Mathf.Clamp01(done / (float)all));
    }

    public string Line => !Holds ? null : failed ? Failed : Seconds > LongFrom ? Long : Making;
}
