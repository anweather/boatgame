using UnityEngine;

// What a crew mate would say with each thing a hurry tells and passes (C83, the user: "Wind's backing", "Dawn coming up"), kept for the log only since B501 (the user: no words on the screen while hurried): a few short lines for each kind, in plain sailors' words, the one picked by the world's seed, the kind and the minute of the world it is told in, so every machine seated aboard logs the same line at the same moment.
public static class HurryLines
{
    public enum Kind
    {
        Sign,
        Dawn,
        Dusk,
        Backing,
        Veering,
        Freshening,
        Easing,
    }

    public static readonly string[][] Lines =
    {
        new[] { "Weather's on the way.", "Sky's changing. Keep an eye on it.", "Something's brewing out there." },
        new[] { "Dawn coming up.", "Light's coming.", "Sun's on its way up." },
        new[] { "Sun's going down.", "Dusk coming on.", "Light's going." },
        new[] { "Wind's backing.", "Wind's coming round against the sun." },
        new[] { "Wind's veering.", "Wind's coming round with the sun." },
        new[] { "Wind's freshening.", "Wind's picking up." },
        new[] { "Wind's easing.", "Wind's dropping off." },
    };

    public const double Minute = 60.0;
    const int Salt = 8303;

    public static Kind KindOf(Hurry.Why told, float hour, float levelWas, float fromWas, float level, float from)
    {
        if (told == Hurry.Why.Sign) return Kind.Sign;
        if (told == Hurry.Why.Light) return hour < 12f ? Kind.Dawn : Kind.Dusk;
        float turn = Mathf.DeltaAngle(fromWas, from);
        if (float.IsNaN(levelWas) || Mathf.Abs(turn) >= Hurry.WindTurnTold) return turn < 0f ? Kind.Backing : Kind.Veering;
        return level >= levelWas ? Kind.Freshening : Kind.Easing;
    }

    public static string Say(int seed, Kind kind, double world)
    {
        var lines = Lines[(int)kind];
        int minute = (int)System.Math.Floor(world / Minute);
        int i = Mathf.Min(lines.Length - 1, (int)(Seeded.Unit(seed, Salt + (int)kind, minute) * lines.Length));
        return lines[i];
    }
}
