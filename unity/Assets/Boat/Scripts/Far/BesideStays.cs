using System.Collections.Generic;
using UnityEngine;

// How much is left of what is drawn beside a far shape (a great city's skyline, -skyline-stays, #1820) once the island itself is shown: all of it while the thing it stands for is not whole there yet, then it goes over Fades seconds, never sooner than the far shape itself does; its lights give way by as much as the thing's own lamps have come, so no lamp burns twice. What never comes is waited for no longer than Longest, what was whole before this was handed over is never covered by it, and nobody stands among its crossed walls: within CloseBy of a building it goes too (a save loaded in the city, a crew who sail on past the houses' place).
public sealed class BesideStays
{
    public const string Flag = "-skyline-stays";

    public static bool On => CommandLine.Has(Flag);

    public const float Fades = 2f, Longest = 300f, CloseBy = 200f;

    public float Left { get; private set; }
    public float Lights { get; private set; }

    float waited;

    public static float Standing(bool drawn, bool whole, int shown, int all) => whole ? 1f : drawn && all > 0 ? Mathf.Clamp01(shown / (float)all) : 0f;

    public static bool TooClose(IReadOnlyList<Vector2> buildings, Vector2 eye)
    {
        for (int i = 0; i < buildings.Count; i++)
            if ((buildings[i] - eye).sqrMagnitude < CloseBy * CloseBy) return true;
        return false;
    }

    public void Step(bool islandShown, float farLeft, float standing, float seconds)
    {
        if (!islandShown)
        {
            Left = Lights = 1f;
            waited = 0f;
            return;
        }
        waited = standing < 1f ? waited + seconds : 0f;
        bool waits = standing < 1f && waited < Longest;
        Left = Mathf.Max(farLeft, Mathf.MoveTowards(Left, waits ? 1f : 0f, seconds / Fades));
        Lights = Left * (1f - Mathf.Clamp01(standing));
    }
}
