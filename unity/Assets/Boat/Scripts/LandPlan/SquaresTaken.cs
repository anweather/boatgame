// When a stand of plants takes anew which of its squares it draws: at once when one in the picture is not among them, and then with what lies just beside the picture, so a boat that rocks or a head that turns does not have every list made again in every frame; what is no longer needed is let go within a second. A square in the picture is always drawn.
using UnityEngine;

public sealed class SquaresTaken
{
    public const float Beside = 0.15f, LetsGoAfter = 1f;

    bool wanted, spare;
    float spareFor;

    public static Vector3 Wider(Vector3 inward, Vector3 ahead) => (inward + ahead * Beside).normalized;

    public void Begin() => wanted = spare = false;

    public void Look(bool drawn, bool inPicture, bool nearIt)
    {
        wanted |= inPicture && !drawn;
        spare |= drawn && !nearIt;
    }

    public bool Anew(float seconds)
    {
        spareFor = spare ? spareFor + seconds : 0f;
        if (!wanted && spareFor < LetsGoAfter) return false;
        spareFor = 0f;
        return true;
    }
}
