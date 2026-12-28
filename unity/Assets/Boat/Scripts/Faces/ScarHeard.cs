// The names a fresh scar's sounds are asked for by (#1661), and who last struck what shakes a cliff: a gong's or a bell's stroke is told here with its place and the world's clock, and the cliffs near it drop pebbles for a while.
using UnityEngine;

public static class ScarHeard
{
    public const string Crack = "Cliff: crack", Pebble = "Cliff: pebble", Block = "Cliff: block";

    public static double StruckAt { get; private set; } = double.NegativeInfinity;

    public static Vector3 StruckBy { get; private set; }

    public static void Struck(Vector3 at, double clock) => (StruckBy, StruckAt) = (at, clock);
}
