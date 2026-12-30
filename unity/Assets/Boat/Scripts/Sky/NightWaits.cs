using System.Globalization;
using UnityEngine;

// The night waits (-first-evening, -last-boat; GLOSSARY): while a crew is at something the evening began at home, the deep hours of the night, when the village sleeps and only the stars tell the hour, go by at a third of their pace, so that slow people have as long as they need; eased in and out, never before Deep nor after Thins, and never more than Most in one night. Nobody is at it who has not stirred for Stirs seconds, but for whoever watches the boat come by their lamps: who lies down till morning has the morning. How many of the sun's hours the night is behind (Behind, nought or less) is given back in the deep hours of the nights after, while nobody is at the evening's doings: a little faster, and more while everybody lies down and the world is hurried. Whoever keeps the world steps it. The sky alone carries it, beside the first day's wait (Sky.NightWaits, which every joining player has): it is never laid into the hour's shift, for the weather's plans are kept by that, and a fog bank would be gone between one frame and the next and every plan be made again. A village's day, laid at midnight by the sun as it then was, is laid again before anybody is up when the night has moved it (MadeAgain). A save holds it (Text); one opened without the night's wait has it laid into its shift as it loads (Loaded).
public sealed class NightWaits
{
    public const float Slowest = 1f / 3f, EasesOver = 15f, Deep = 23.8f, Thins = 4.4f, Most = 360f, Stirs = 45f, Moves = 0.3f, StepMost = 1f;
    public const float Quicker = 1.5f, WhileAllSleep = 3f, HurriedStepMost = 6f, HurriedFrom = 2f, MostBehind = 48f, RemadeAfter = 0.35f, RemadeBy = 5.4f, RemadeOver = 0.2f;

    public static readonly bool Wanted = CommandLine.Has("-last-boat") || CommandLine.Has("-first-evening");
    public static readonly NightWaits Kept = new();

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void Reset() => Kept.Read("");

    public float Behind { get; private set; }
    public float Waited { get; private set; }
    public float Pace { get; private set; } = 1f;
    float still = float.PositiveInfinity;

    public static float PlansShift(float hourShift) => Wanted ? hourShift : 0f;

    public static (double behind, double lag, float shift) VillagesDay(double behind, float hourShift) => (behind, Wanted ? behind : 0.0, PlansShift(hourShift));

    public static bool MadeAgain(float hour, double madeBehind, double behind) => hour >= Thins + RemadeAfter && hour < RemadeBy && System.Math.Abs(behind - madeBehind) * 24.0 > RemadeOver;

    public static bool IsDeep(float hour) => hour >= Deep || hour < Thins;

    public void Stirred() => still = 0f;

    public float Step(float seconds, float hour, bool going, double daySeconds, bool hurried = false)
    {
        if (seconds <= 0f) return 0f;
        still += seconds;
        bool deep = IsDeep(hour);
        if (!deep && Pace <= 1f + 1e-6f && Pace >= 1f - 1e-6f) Waited = 0f;
        bool waits = going && !hurried && still < Stirs && seconds <= StepMost && deep && Waited < Most - EasesOver / 3f;
        bool gives = !waits && deep && Behind < 0f && !(going && still < Stirs);
        float to = waits ? Slowest : gives ? hurried ? WhileAllSleep : Quicker : 1f, by = seconds / EasesOver * (Pace > 1f || to > 1f ? WhileAllSleep - 1f : 1f - Slowest);
        Pace = Mathf.MoveTowards(Pace, to, by);
        float held = Pace < 1f ? seconds > StepMost ? 0f : (1f - Pace) * seconds : seconds > HurriedStepMost ? 0f : -Mathf.Min((Pace - 1f) * seconds, (float)(-Behind / 24.0 * daySeconds));
        Waited += Mathf.Max(held, 0f);
        Behind = Mathf.Min(0f, Behind - (float)(held / daySeconds * 24.0));
        return held;
    }

    public static string Written(float behind) => behind == 0f ? "" : behind.ToString("0.#####", CultureInfo.InvariantCulture);

    public string Text => Written(Behind);

    public void Read(string text)
    {
        (Behind, Waited, Pace, still) = (Told(text), 0f, 1f, float.PositiveInfinity);
    }

    static float Told(string text) => float.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out float behind) && behind is < 0f and > -MostBehind ? behind : 0f;

    public static (float shift, float behind) Loaded(bool wanted, float shift, string text) => wanted ? (shift, Told(text)) : (shift + Told(text), 0f);
}
