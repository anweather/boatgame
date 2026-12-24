using UnityEngine;

// The turf before the crack (brief 441): where the edge is eaten in underneath, a crack runs through the grass a step or two behind it. In front of it the turf gives way, never at once: first it sinks a hand, and stays sunk, and whoever steps back behind the crack then is safe; whoever stays goes down with it into the water and washes up as the game does it (D24, D27). Lying down it holds longer. Everywhere else the edge holds for good. Held is how long somebody has weighed on it (Weighs a second), kept by whoever keeps the world.
public static class TurfAtTheLip
{
    public const float Sinks = 0.11f, SinksFrom = 0.6f, SunkBy = 1.4f, GoesAt = 4.2f, Lying = 0.35f;

    public static bool Loose(TiltIsle isle, Vector2 at) => isle.BeforeTheCrack(at);

    public static float Weighs(TiltIsle isle, Vector2 at, bool lies) => !Loose(isle, at) ? 0f : lies ? Lying : 1f;

    public static float Sunk(float held) => Sinks * TiltIsle.Smooth(SinksFrom, SunkBy, held);

    public static bool Gone(float held) => held >= GoesAt;
}
