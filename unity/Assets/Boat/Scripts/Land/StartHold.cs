using UnityEngine;

// How long a new game holds its player while the islands are made, and what it says meanwhile, as plain rules (Castaway steps it, HelmHud draws it): held until the ground under the player is there and never let go before; once it is, until what one sees from there stands too, or its far shape stands in for it, and after RestFor nothing more is waited for but the shaders' forms the first sight is drawn with, while WarmAhead says they are in hand, FormsFor at most (#1816). HiddenElsewhere is told by whoever else draws the screen dark, a town one is brought to or a saved game's city. While it holds, one line says so in plain words, another after LongFrom, and another when the ground cannot be made at all; beside it the share of the work done, which moves with the work alone and never goes back.
public sealed class StartHold
{
    public const float Least = 0.6f, RestFor = 30f, LongFrom = 120f, FormsFor = 5f, FormsForTheFirstTime = 30f;

    public const string Making = "The islands are being made.",
        Long = "The islands are still being made. This has taken more than two minutes, so something may be wrong: you can wait, or start Boat again.",
        FirstTime = "The pictures are being made ready for this computer. It takes about half a minute, and only the first time.",
        Failed = "The island could not be made. Start Boat again.";

    public float Seconds { get; private set; }
    public bool Holds { get; private set; } = true;
    public float Share { get; private set; }
    public bool FormsInHand { get; set; }
    public bool FormsAreNew { get; set; }
    public bool HiddenElsewhere { get; set; }
    public float WaitedForForms { get; private set; }
    public float SightFor { get; set; } = float.PositiveInfinity;
    bool failed, forForms;
    float grounded;

    public bool Step(float seconds, bool ground, bool seen, bool standsIn, bool cannotBeMade)
    {
        if (!Holds) return false;
        Seconds += Mathf.Max(seconds, 0f);
        failed = cannotBeMade && !ground;
        if (ground) grounded += Mathf.Max(seconds, 0f);
        bool rest = ground && Seconds >= Least && (seen || standsIn || Seconds >= RestFor || grounded >= SightFor);
        if (forForms) WaitedForForms += Mathf.Max(seconds, 0f);
        forForms = rest && FormsInHand && WaitedForForms < (FormsAreNew ? FormsForTheFirstTime : FormsFor);
        Holds = !rest || forForms;
        return Holds;
    }

    public void Worked(int done, int all)
    {
        if (all > 0) Share = Mathf.Max(Share, Mathf.Clamp01(done / (float)all));
    }

    public static string FromTheClick(double engine, double scene, double ground, double letGo)
    {
        string S(double seconds) => seconds.ToString("0.0", System.Globalization.CultureInfo.InvariantCulture);
        return $"START one can move {S(engine + letGo)} s after the click: the engine {S(engine)}, the scene {S(scene)}, the cay solid {S(ground - scene)} later, let go {S(letGo - ground)} after that";
    }

    public string Line => !Holds ? null : failed ? Failed : forForms && FormsAreNew ? FirstTime : Seconds > LongFrom ? Long : Making;
}
