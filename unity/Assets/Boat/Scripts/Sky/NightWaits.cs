using UnityEngine;

// The night waits (-first-evening, -last-boat; GLOSSARY): while a crew is at something the evening began at home, the deep hours of the night, when the village sleeps and only the stars tell the hour, go by at a third of their pace, so that slow people have as long as they need; eased in and out, never before Deep nor after Thins, and never more than Most in one night. It is a number of the sun's hours the night is behind (Behind), which the sky carries beside the first day's wait (Sky.NightWaits) and every joining player has; when the night is done it is laid into the hour's shift, which a save keeps. Whoever keeps the world steps it. Nobody is at it who has not stirred for Stirs seconds: who lies down till morning has the morning.
public sealed class NightWaits
{
    public const float Slowest = 1f / 3f, EasesOver = 15f, Deep = 23.8f, Thins = 4.4f, Most = 360f, Stirs = 45f, Moves = 0.3f, StepMost = 1f;

    public float Behind { get; private set; }
    public float Waited { get; private set; }
    public float Pace { get; private set; } = 1f;
    float still = float.PositiveInfinity;

    public static bool IsDeep(float hour) => hour >= Deep || hour < Thins;

    public void Stirred() => still = 0f;

    public float Step(float seconds, float hour, bool going, double daySeconds)
    {
        if (seconds <= 0f) return 0f;
        still += seconds;
        bool waits = going && still < Stirs && seconds <= StepMost && IsDeep(hour) && Waited < Most - EasesOver / 3f;
        Pace = Mathf.MoveTowards(Pace, waits ? Slowest : 1f, (1f - Slowest) * seconds / EasesOver);
        float held = seconds > StepMost ? 0f : (1f - Pace) * seconds;
        Waited += held;
        Behind -= (float)(held / daySeconds * 24.0);
        return held;
    }

    public bool Done(float hour, bool going) => Behind != 0f && Pace >= 1f && (!going || !IsDeep(hour));

    public float Laid()
    {
        float laid = Behind;
        (Behind, Waited, Pace) = (0f, 0f, 1f);
        return laid;
    }
}
