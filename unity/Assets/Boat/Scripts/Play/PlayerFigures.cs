using UnityEngine;

// The people in place of the robot (#149, off by default; -people turns them on): which of the sailors a player's body is, and that figure's own measures, taken from its model (docs/design/studies/149-figures/people/).
public static class PlayerFigures
{
    public const string Flag = "-people";

    public static bool On = CommandLine.Has(Flag);

    public enum Figure { Man, Woman }

    public static Figure Of(int player) => (player & 1) == 0 ? Figure.Man : Figure.Woman;

    public const float NearTo = 35f, Closes = 9f;

    public static float Eyes(Figure f) => f == Figure.Man ? 1.648f : 1.539f;

    public static float Seat(Figure f) => f == Figure.Man ? 0.135f : 0.13f;

    public static float Closing(float closed, bool holds, float dt) => Mathf.MoveTowards(closed, holds ? 1f : 0f, dt * Closes);
}
