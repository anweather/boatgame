// What the wright says at the slip and the bench (-ship-on-the-slip, #1655), in the chalk people's way (docs/design/cities/chalk/voice.md): slow whole sentences in the order the work is done, no haste, no boast, and no praise of a ship before her launch, so the best that is said of her comes last and is three words. A price is never said, for the tallies show it. To a crew that has let her stand and grey the wright says nothing at all.
public enum SlipMoment { Sticks, Paid, NotTheWhole, StandingLow, StillBuilding, Whole, Call, Goes, Afloat, Wedge, OnYourWord, Settled }

public static class SlipWords
{
    static readonly string[] paid =
    {
        "Sound. That's keel's day, then.",
        "A frame stands on the one below it. We'll start at frame-up.",
        "From the keel up. Mind the tar, after.",
        "You'll have something to stand on, next.",
        "The name's yours to give. I only cut it.",
    };

    public static string Said(SlipMoment moment, int piece = 0, int greyed = 0) => greyed > 0 && moment != SlipMoment.Paid ? null : moment switch
    {
        SlipMoment.Sticks => piece == 0 ? "Well. Five sticks, and the keel is the first. There it is." : "The next stick's there, when you are.",
        SlipMoment.Paid => paid[System.Math.Clamp(piece, 0, paid.Length - 1)],
        SlipMoment.NotTheWhole => "That's not the whole stick. It'll keep.",
        SlipMoment.StandingLow => "I'd want to know you better, first.",
        SlipMoment.StillBuilding => "What's built in a day is mended for a year.",
        SlipMoment.Whole => "Well. She's nothing left to wait for. Put a hand up, when you're ready.",
        SlipMoment.Call => "Props. Aft first, and stand clear of her.",
        SlipMoment.Goes => "Off you go, then.",
        SlipMoment.Afloat => "She'll do.",
        SlipMoment.OnYourWord => "Your people gave. That's word enough. I'll begin; you'll pay when you can.",
        SlipMoment.Settled => "That's it paid. I never lay awake.",
        SlipMoment.Wedge => "That's the one that held her. You'd best have it.",
        _ => null,
    };
}
