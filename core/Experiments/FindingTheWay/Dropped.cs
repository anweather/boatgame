using UnityEngine;

// Two things for hands that were tried by the scripted sailors and did not earn their place (docs/research/finding-the-way/): the knotted cord, a card on a cord held in the teeth between the sea's line and the north star, each knot a height of the star; and the thrown log, a chip on a line that runs out through the fingers, a knot every two metres, while a shell empties.
public static class Dropped
{
    public const float CardHigh = 0.1f, KnotDegrees = 0.5f, FirstKnot = 0f, LogKnot = 2f, ShellSeconds = 12f;

    public static float CordLength(float starHeight) => CardHigh / (2f * Mathf.Tan(Mathf.Max(starHeight, 1f) * 0.5f * Mathf.Deg2Rad));

    public static float CardCovers(float cordLength) => 2f * Mathf.Atan(CardHigh / (2f * Mathf.Max(cordLength, 0.01f))) * Mathf.Rad2Deg;

    public static int Knot(float starHeight) => Mathf.RoundToInt((starHeight - FirstKnot) / KnotDegrees);

    public static float KnotHeight(int knot) => FirstKnot + knot * KnotDegrees;

    public static float LogRun(float speed, float seconds) => Mathf.Clamp(seconds, 0f, ShellSeconds) * speed;

    public static int LogKnots(float speed, float seconds) => Mathf.FloorToInt(LogRun(speed, seconds) / LogKnot);

    public static float SpeedOf(int knots) => (knots + 0.5f) * LogKnot / ShellSeconds;
}
